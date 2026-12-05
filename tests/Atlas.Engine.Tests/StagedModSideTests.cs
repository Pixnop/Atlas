using Atlas.Internal.Bootstrap;

namespace Atlas.Engine.Tests;

/// <summary>Covers the staged-mod side rule: Vintage Story 1.23 disables a mod whose modinfo side
/// does not include the server before it loads, logging at Notification level only, so Atlas
/// fails the boot with an actionable message instead of booting green without the mod. Earlier
/// engines still load such a mod, and a loaded mod is never reported.</summary>
[Trait("Category", "E2E")]
public class StagedModSideTests
{
    private const string ClientOnlyMod = "../../../../ClientOnlyFixtureMod";

    [Fact]
    public async Task StartAsync_Should_FailWithAnActionableMessage_When_AStagedModIsDisabledForItsClientOnlySide()
    {
        await using ServerHost host = new(new WorldOptions(), [ClientOnlyMod], TestPaths.OwnOutputDirectory);

        Exception? thrown = await Record.ExceptionAsync(() => host.StartAsync());

        if (!DisablesClientOnlyMods(EngineCompat.ShortGameVersion))
        {
            Assert.Null(thrown);
            return;
        }

        AtlasSetupException ex = Assert.IsType<AtlasSetupException>(thrown);
        Assert.Contains("ClientOnlyFixtureMod", ex.Message, StringComparison.Ordinal);
        Assert.Contains("'Client'", ex.Message, StringComparison.Ordinal);
        Assert.Contains("Universal", ex.Message, StringComparison.Ordinal);
    }

    // The 1.23 loader's side rule; earlier engines keep a client-only content mod in the mod list.
    private static bool DisablesClientOnlyMods(string shortGameVersion)
        => Version.TryParse(shortGameVersion.Split('-')[0], out Version? v) && v.CompareTo(new Version(1, 23)) >= 0;
}
