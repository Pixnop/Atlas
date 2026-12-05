using System.Globalization;

namespace Atlas.Api;

/// <summary>World configuration for a scenario class. Defaults are deterministic and fast.</summary>
/// <remarks>A scenario class does not build this record itself: it declares
/// <c>[AtlasWorld(Seed = ..., WorldType = ..., PlayStyle = ..., SaveFile = ...)]</c> and the
/// xUnit adapter maps the attribute onto these four properties. <see cref="WorldName"/> has no
/// attribute counterpart, so for scenario classes it is always <c>"Atlas"</c>.</remarks>
public sealed record WorldOptions
{
    /// <summary>The default world seed. Internal, and the single owner of the value:
    /// <c>AtlasWorldAttribute</c> initialises its own <c>Seed</c> from it, so a scenario class
    /// that declares no attribute and one that declares an empty one cannot disagree. A const
    /// is inlined at its use site, so this owns the value without growing the public
    /// surface.</summary>
    internal const int DefaultSeed = 424242;

    /// <summary>The default play style; see <see cref="DefaultSeed"/> for why it lives here.</summary>
    internal const string DefaultPlayStyle = "creativebuilding";

    /// <summary>The default world type; see <see cref="DefaultSeed"/> for why it lives here.</summary>
    internal const string DefaultWorldType = "superflat";

    /// <summary>The world generation seed; identical seeds produce identical terrain.</summary>
    /// <remarks>On Vintage Story 1.23 and later <c>World.Seed</c> is not this value: it is random
    /// per world and feeds the calendar, the weather and client randomness, as on a real server.
    /// The configured seed is the world generation seed (<c>SeedWorldgen</c> there). Before 1.23
    /// both are the same number.</remarks>
    public string Seed { get; init; } = DefaultSeed.ToString(CultureInfo.InvariantCulture);

    /// <summary>Play style for the world.</summary>
    public string PlayStyle { get; init; } = DefaultPlayStyle;

    /// <summary>Type of world to create.</summary>
    public string WorldType { get; init; } = DefaultWorldType;

    /// <summary>Name of the world.</summary>
    public string WorldName { get; init; } = "Atlas";

    /// <summary>Path to a prebuilt world save (<c>.vcdbs</c>) to load instead of generating a
    /// fresh world. Absolute, or relative to the same base directory as mod paths (for scenario
    /// classes, the test assembly's directory).</summary>
    /// <remarks>The fixture is copied into the host's scratch data path before the server boots,
    /// so its file name does not matter and the fixture itself is never written to: every test
    /// class gets a pristine copy. When set, <see cref="Seed"/>, <see cref="WorldType"/> and
    /// <see cref="PlayStyle"/> are ignored; the savegame carries its own world configuration.</remarks>
    public string? SaveFile { get; init; }

    /// <summary>Whether the boot fails, with every offending entry named, when the engine logged
    /// at least one <c>Warning</c>-or-above entry between the start of the boot and the world
    /// becoming ready (the engine's tick-overload warning excepted, and every entry matched by
    /// <see cref="AllowedBootDiagnostics"/> excepted too; see
    /// <see cref="IWorldSession.BootDiagnostics"/>). Off by default: those entries are still
    /// recorded and readable through <see cref="IWorldSession.BootDiagnostics"/>, they just do
    /// not fail anything on their own.</summary>
    public bool StrictBootDiagnostics { get; init; }

    /// <summary>Entries <see cref="StrictBootDiagnostics"/> ignores even though they are at
    /// <c>Warning</c> level or above: declared with <c>[AtlasAllowBootDiagnostic(...)]</c>
    /// (<c>Atlas.XUnit</c>), assembly-level rules then class-level ones. Has no effect when
    /// <see cref="StrictBootDiagnostics"/> is off, and never removes anything from
    /// <see cref="IWorldSession.BootDiagnostics"/>: a matched entry still shows up there, only
    /// strict mode stops failing on it.</summary>
    public IReadOnlyList<AllowedBootDiagnostic> AllowedBootDiagnostics { get; init; } = [];
}
