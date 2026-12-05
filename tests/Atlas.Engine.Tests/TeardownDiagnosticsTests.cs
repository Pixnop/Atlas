using System.Reflection;
using Vintagestory.Server;

namespace Atlas.Engine.Tests;

/// <summary>
/// Proves the teardown diagnostics fire (the swallowed Vintage Story shutdown
/// NullReferenceException of issue #8 is logged with its stack, and an expired game-thread join
/// logs the abandoned-teardown warning), and that teardown itself is safe against the boot's
/// background assets build. Every test deliberately exercises its host's teardown, so each
/// builds its own host and nothing is shared.
/// </summary>
[Trait("Category", "E2E")]
public class TeardownDiagnosticsTests
{
    [Fact]
    public async Task DisposeAsync_Should_NotCrashProcess_When_DisposedDuringBootAssetsBuild()
    {
        // Deterministic repro of the process-killing boot race: ServerMain.Launch() queues
        // BuildServerAssetsPacket on the engine's thread pool; that build reads the statics
        // ServerMain.ClassRegistry and ServerMain.Logger, and its only outer catch handles
        // ThreadAbortException. ServerMain.Dispose() nulls both statics. Disposing a host
        // immediately after boot used to land Dispose inside the still-running build (1-3s bare,
        // wider under coverage instrumentation): the build NRE'd on the nulled registry, its
        // catch NRE'd again on the nulled logger, and the unhandled pool-thread exception killed
        // the whole xUnit testhost. Five back-to-back boot/dispose cycles keep landing teardown
        // inside that window; the fix (ServerHost waits for the build's completion signal before
        // letting Dispose run) must keep the process alive through all of them.
        for (int i = 0; i < 5; i++)
        {
            ServerHost host = TestHosts.New();
            await host.StartAsync();
            await host.DisposeAsync();

            Assert.Null(host.CrashException);
        }
    }

    [Fact]
    public async Task DisposeAsync_Should_LogSwallowedShutdownNre_When_EngineDisposeThrows()
    {
        string stderr = await Stderr.CaptureAsync(async () =>
        {
            await using ServerHost host = TestHosts.New();
            await host.StartAsync();

            // Induce the issue #8 shutdown NRE the same way on every engine: null the static
            // ServerMain.Logger (what an overlapping lifecycle's Dispose does), so the engine's own
            // teardown dereferences it (ServerSystemMonitor.Dispose reads server.api.Logger, the
            // same code on 1.21 to 1.23). Nulling a field of the server instead is version
            // specific: serverAssetsPacket.Dispose() was the first statement of ServerMain.Dispose()
            // before 1.23 and is guarded there. The logger is also read by the boot's background
            // packet build, so the wait below first lets that build settle; nulled earlier, the
            // build would turn into an unhandled process crash instead of the shutdown NRE under test.
            await host.RunOnGameThreadAsync(async (api, ticks) =>
            {
                // The build's completion signal, read through the same probe the host's own
                // waits use, so this test cannot drift away from what Atlas actually polls. A
                // timeout here (ScenarioTimeoutException) means the packet was still being built.
                // The budget matches WorldSession.AssetsBuildSettleTimeoutTicks.
                ServerAssetsBuildProbe probe = ServerAssetsBuildProbe.TryCreate((ServerMain)api.World)!;
                Assert.NotNull(probe);
                await ticks.WaitUntilAsync(probe.IsBuilt, timeoutTicks: 1800);

                // The build logs once more after publishing the packet; let that call finish.
                await ticks.WaitTicksAsync(5);

                FieldInfo logger = typeof(ServerMain).GetField("Logger", BindingFlags.Public | BindingFlags.Static)!;
                logger.SetValue(null, null);
            });
        });

        Assert.Contains("shutdown NRE (issue #8)", stderr);
        Assert.Contains("NullReferenceException", stderr);
    }

    [Fact]
    public async Task DisposeAsync_Should_WarnAboutAbandonedGameThread_When_JoinTimesOut()
    {
        ServerHost? host = null;
        try
        {
            string stderr = await Stderr.CaptureAsync(async () =>
            {
                host = new ServerHost(
                    new WorldOptions(),
                    Array.Empty<string>(),
                    TestPaths.OwnOutputDirectory,
                    gameThreadJoinTimeout: TimeSpan.FromMilliseconds(100));
                await host.StartAsync();

                // No wedge needed: even a healthy teardown outlives the shortened join, because
                // the engine's Stop() polls its own server threads in 500ms steps (its first
                // liveness check alone sits past this timeout). Scheduling wedge work instead
                // would race the pump: cancellation can win before the work is ever drained, and
                // a task that never ran never completes.
                await host.DisposeAsync();
            });

            Assert.Contains("game thread did not exit within", stderr);
            Assert.Contains("abandoned", stderr);

            // The abandoned engine may still be writing under the scratch path, so the dispose
            // must not delete it from under the thread (issue #182).
            Assert.True(Directory.Exists(host!.DataPath), "an abandoned host must keep its scratch");
        }
        finally
        {
            // The join gave up by design, so wait out the real teardown here: the abandoned
            // thread's late ServerMain.Dispose() nulls process-wide engine statics, and letting
            // it land under the next test's host would recreate the very issue #8 hazard the
            // warning exists to flag.
            if (host?.GameThread is { } thread)
            {
                await Task.Run(() => thread.Join(TimeSpan.FromSeconds(60)));
                ScratchCleanup.DeleteBestEffort(host.DataPath);
            }
        }
    }
}
