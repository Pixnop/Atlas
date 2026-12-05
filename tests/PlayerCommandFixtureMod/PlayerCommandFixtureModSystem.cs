using System.Globalization;
using Vintagestory.API.Common;
using Vintagestory.API.MathTools;
using Vintagestory.API.Server;

[assembly: ModInfo(
    "Atlas Player Command Fixture",
    "playercommandfixture",
    Version = "0.1.0",
    Side = "Server",
    Description = "Test fixture for a command run with a joined test player as caller: reports the caller the handler sees and its position, checks a privilege a downgraded caller lacks, and defers argument parsing to a later continuation.")]

namespace PlayerCommandFixtureMod;

/// <summary>Registers <c>/callerfx &lt;op&gt; [word]</c>, a <c>RequiresPlayer</c> command driven by
/// <c>ITestPlayer.ExecuteCommand</c> and <c>IWorldSession.ExecuteCommand</c> tests. Five ops:
/// <c>whoami</c> reports the caller's player name and uid, <c>admin</c> succeeds only for a
/// caller holding <see cref="Privilege.controlserver"/> (a joined test player is admin by
/// default; downgrading to <c>suplayer</c> removes it), <c>pos</c> reports the caller's own
/// position, <c>looking</c> reports the block the caller's server-side selection names (the
/// coordinates and the face, or <c>none</c>), and <c>deferred</c> reads its one word through
/// <see cref="DeferredEchoArgParser"/>, which always reports <see cref="EnumParseResult.Deferred"/>
/// and resolves from a later continuation, the same async-parsed shape a real player-lookup
/// argument takes. It also
/// registers <c>/legacyfx</c> through the engine's obsolete <c>RegisterCommand</c> overload, which
/// runs its handler, which sets the world-config flag <c>legacyfxran</c>, and then reports
/// <see cref="EnumCommandStatus.UnknownLegacy"/>. The mod
/// references only VintagestoryAPI, like a shipping mod.</summary>
public sealed class PlayerCommandFixtureModSystem : ModSystem
{
    public override bool ShouldLoad(EnumAppSide forSide) => forSide == EnumAppSide.Server;

    public override void StartServerSide(ICoreServerAPI api)
    {
        api.ChatCommands.Create("callerfx")
            .WithDescription("Atlas caller fixture: whoami | admin | pos | looking | deferred <word>.")
            .RequiresPrivilege(Privilege.chat)
            .RequiresPlayer()
            .WithArgs(api.ChatCommands.Parsers.Word("op"), new DeferredEchoArgParser("word"))
            .HandleWith(HandleCommand);

#pragma warning disable CS0618 // The legacy overload is the whole point of this command.
        api.RegisterCommand(
            "legacyfx",
            "Atlas legacy command fixture: runs, then reports UnknownLegacy.",
            string.Empty,
            (player, groupId, args) => api.World.Config.SetBool("legacyfxran", true),
            Privilege.chat);
#pragma warning restore CS0618
    }

    private static TextCommandResult HandleCommand(TextCommandCallingArgs args)
    {
        switch ((string)args[0])
        {
            case "whoami":
                IPlayer player = args.Caller.Player ?? throw new InvalidOperationException("whoami needs a player caller");
                return TextCommandResult.Success($"{player.PlayerName}:{player.PlayerUID}");
            case "admin":
                return args.Caller.HasPrivilege(Privilege.controlserver)
                    ? TextCommandResult.Success("admin ok")
                    : TextCommandResult.Error("missing controlserver", "noprivilege");
            case "pos":
                Vec3d pos = args.Caller.Pos ?? throw new InvalidOperationException("pos needs a positioned caller");
                return TextCommandResult.Success(string.Format(
                    CultureInfo.InvariantCulture, "{0:F3},{1:F3},{2:F3}", pos.X, pos.Y, pos.Z));
            case "looking":
                BlockSelection? selection = args.Caller.Player?.CurrentBlockSelection;
                return TextCommandResult.Success(selection == null
                    ? "none"
                    : $"{selection.Position.X},{selection.Position.Y},{selection.Position.Z}:{selection.Face.Code}");
            case "deferred":
                return TextCommandResult.Success($"echo:{args[1]}");
            default:
                return TextCommandResult.Error($"unknown op '{args[0]}'");
        }
    }
}
