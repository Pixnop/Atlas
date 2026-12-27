# Changelog
All notable changes to this project will be documented in this file.
The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

[Unreleased]: https://github.com/Pixnop/Atlas/compare/v0.16.1...HEAD
[0.16.1]: https://github.com/Pixnop/Atlas/compare/v0.16.0...v0.16.1
[0.16.0]: https://github.com/Pixnop/Atlas/compare/v0.15.1...v0.16.0
[0.15.1]: https://github.com/Pixnop/Atlas/compare/v0.15.0...v0.15.1
[0.15.0]: https://github.com/Pixnop/Atlas/compare/v0.14.1...v0.15.0
[0.14.1]: https://github.com/Pixnop/Atlas/compare/v0.14.0...v0.14.1
[0.14.0]: https://github.com/Pixnop/Atlas/compare/v0.13.1...v0.14.0
[0.13.1]: https://github.com/Pixnop/Atlas/compare/v0.13.0...v0.13.1
[0.13.0]: https://github.com/Pixnop/Atlas/compare/v0.12.1...v0.13.0
[0.12.1]: https://github.com/Pixnop/Atlas/compare/v0.12.0...v0.12.1
[0.12.0]: https://github.com/Pixnop/Atlas/compare/v0.11.0...v0.12.0
[0.11.0]: https://github.com/Pixnop/Atlas/compare/v0.10.0...v0.11.0
[0.10.0]: https://github.com/Pixnop/Atlas/compare/v0.9.1...v0.10.0
[0.9.1]: https://github.com/Pixnop/Atlas/compare/v0.9.0...v0.9.1
[0.9.0]: https://github.com/Pixnop/Atlas/compare/v0.8.0...v0.9.0
[0.8.0]: https://github.com/Pixnop/Atlas/compare/v0.7.0...v0.8.0
[0.7.0]: https://github.com/Pixnop/Atlas/compare/v0.6.0...v0.7.0
[0.6.0]: https://github.com/Pixnop/Atlas/compare/v0.5.0...v0.6.0
[0.5.0]: https://github.com/Pixnop/Atlas/compare/v0.4.1...v0.5.0
[0.4.1]: https://github.com/Pixnop/Atlas/compare/v0.4.0...v0.4.1
[0.4.0]: https://github.com/Pixnop/Atlas/compare/v0.3.0...v0.4.0
[0.3.0]: https://github.com/Pixnop/Atlas/compare/v0.2.0...v0.3.0
[0.2.0]: https://github.com/Pixnop/Atlas/compare/v0.1.0...v0.2.0
[0.1.0]: https://github.com/Pixnop/Atlas/releases/tag/v0.1.0

## [Unreleased]

### Added

- `ITestPlayer.SelectHotbarSlot(slot)` sends a numbered hotbar selection through the
  player's connection and returns whether that slot is active after dispatch. Scenarios
  can exercise the server's active-slot events and a mod's veto while stacks stay put.

### Documentation

- The `IClientObservations` docs say what a `RollbackWorld` restore sends for an entity in a
  reloaded column that the player tracked, measured on 1.22.3 over 20 restores. The player got
  a departure every time. In 14 restores its reason was `Death`, which is what the engine sends
  for an unloaded entity; the entity was not sent again, and `KnowsEntity` stayed false although
  the entity was still in the world. In the other 6, a tracking pass sent a departure with reason
  `OutOfRange` and then the entity again as packet 33, once before the restore returned. The
  docs used to say the restore does not send the entities again. The advice stands: an absence
  assertion right after a restore says nothing about the restored world.
- A green `dotnet test` run can, rarely, keep the last class's scratch directory: by default
  vstest kills a test host still alive 100 ms after the session ends, and a host that has not
  finished its exit delete by then never does. Atlas's own CI saw it once. The README, the
  `AtlasClassLifetime` remarks and CONTRIBUTING say so, and that
  `VSTEST_TESTHOST_SHUTDOWN_TIMEOUT=1000` gives the delete time at no cost when the host exits
  sooner. This qualifies the 0.17.0 line that the variable is no longer needed for a scenario
  project.
- The rc.2 advice to wait for the test host to exit, or retry the count, before reading a scratch
  directory left after `dotnet test` as a leak is withdrawn. The one to three directories it
  rested on belonged to another Atlas suite running on the same machine, and vstest closes the
  test host before `dotnet test` reports. The README says to count only the directories of your
  own run, which `atlas-run.json` names.

## [0.17.0-rc.2] - 2026-12-05

The second release candidate of 0.17.0, from the Chart, Manifold, Nimbus and Pulse suites' reports
on rc.1, and the start of tracking Vintage Story 1.23 pre-releases (tracked, not supported until
1.23.0: the supported range stays 1.21.0 to 1.22.7). No public type or member changes. One
behaviour is stricter (a token prefix in another case fails the boot), a second is new (a staged
mod that the 1.23 loader disables for its side fails the boot), and the package now switches off an
analyzer hint rc.1 brought.

### Added

- **Atlas is tracked against Vintage Story 1.23.0-pre.2.** All but one engine test, the staging
  scenarios and the samples pass there with the build made against the 1.22 API. The engine
  touchpoints that changed in 1.23 (the dummy client's network queues, particle decoding, schematic
  placement, entity position reads, the world generation seed and the signal that the server's
  assets build is done) are resolved at run time, so there is no separate build for 1.23.
- **A boot fails with an `AtlasSetupException` when a mod Atlas staged is absent from the mod list
  because its declared side excludes the server.** The exception names the mod. The side is read
  from `modinfo.json` (folder or zip) or from the `ModInfo` attribute of a dll, without loading
  anything. The check runs on every game version; in practice it fires on 1.23 and later, where the
  loader disables such a mod without an error, while 1.21 and 1.22 still load it and boot normally.
- **CI: pre-release legs.** The weekly compatibility sweep has its own pre-release job, which runs
  the engine suite and the samples on the pinned 1.23 pre-release (bumped by hand) from one build
  made against the release API, then builds the solution against the pre-release. Pull requests
  also build against it in a job that is not required. These legs are advisory: they never fail the
  sweep and never block the pull request, and a missing pre-release verdict is reported in the log
  and the step summary.
- **CI: the `setup-vintage-story` action picks the download channel from the version.** A version
  containing `-pre` or `-rc` is fetched from `gamefiles/pre/`, any other from `gamefiles/stable/`.
  The `-pre` location is verified; the `-rc` one is not yet.

### Changed

- **The xUnit1033 hint is switched off by the package.** Since rc.1 `AtlasScenarioBase` implements
  `IClassFixture<AtlasClassLifetime>`, so the xUnit analyzer suggested a constructor argument on
  every scenario class, one that does not apply. `Pixnop.Atlas.XUnit` now ships
  `Atlas.XUnit.globalconfig` (severity none for xUnit1033) in `build` and `buildTransitive`, and
  its targets add it to the compilation of every project that references the package, directly or
  through another project. The rule is off for the whole project, so a test class of your own
  that takes a class fixture loses the hint too. The file sets `global_level = -100`, below the
  default, so a `.editorconfig` of your own, or a `.globalconfig` at the default level, that sets
  `dotnet_diagnostic.xUnit1033.severity` wins: that is how to turn the hint back on. The
  `.editorconfig` line the rc.1 notes suggested is no longer needed.
- **`WorldOptions.Seed` and `[AtlasWorld(Seed)]` are the world generation seed.** Identical seeds
  still give identical terrain. On 1.23 the engine's `World.Seed`, which feeds the calendar, the
  weather and client randomness, is random per world, as on a real 1.23 server, and Atlas reads the
  configured seed from `SeedWorldgen` there. A mod that seeds its own generation from
  `WorldManager.Seed` gets a different value per world on 1.23 and has to read `SeedWorldgen` to
  stay deterministic. Before 1.23 both are the same number.

### Fixed

- **A data file token prefix in another case fails the boot.** A seeded file that holds
  `{{ATLAS:port:web}}` or `{{Atlas:port:web}}` now fails with an `AtlasSetupException` naming the
  file and the text and saying the prefix must be lowercase, where rc.1 copied it as it was and a
  mod that falls back to a default port on a value it cannot parse ran on a port the scenario never
  asked for. Only `{{atlas:port:NAME}}` is a token. A file that is not UTF-8 and holds the prefix
  in any case fails as not UTF-8, as the lowercase prefix already did in rc.1. The byte scan of a
  large binary stays cheap: it looks for the two braces with a vectorized search and compares the
  rest only where they are found (256 MB of ordinary bytes in about 40 ms). A misspelt word
  (`{{atlsa:`) cannot be told from ordinary `{{word:` text and is still copied as it is.

### Documentation

- `Required` and `Count` count only the entries logged before the world was ready (`Tick` null):
  an entry a background loop logs later is not counted, so a `Required` rule on a warning that may
  come late fails the boot on the runs where it does. Leave `Required` and `Count` off such a rule
  and look for the entry in `World.BootDiagnostics` instead.
- `DataFilePort`: the port is free when drawn, not reserved. Two processes can in principle draw
  the same number (about one immediate repeat in 5000 draws on Linux), and the mod binds it a few
  seconds later, so a scenario that needs an address that refuses connections should not rely on
  it staying free. `World` is null in a scenario class's constructor, so code that needs the port
  opens lazily, for example `private int Port => World.DataFilePort("pulse");`.
- `ChunkSends.WasSentMapChunk(cx, cz)` is keyed by overworld column: a dimension column the
  overworld's streaming already served reads `true`, so a test of a dimension's map chunks needs a
  column the overworld never streamed. The record is a set: a chunk sent again is not observable
  as a second send.
- Right after `dotnet test` returns, the test host may still be deleting the last scratch folders
  for a few seconds (1 to 3 seen in the Chart suite, gone once the test host exits): a script that
  counts them should wait for the test host to exit, or retry.
- `JoinPlayer` throws `AtlasSetupException`, not `ArgumentException`, for a name already joined;
  the docs of both overloads say so.
- The `[Atlas] game` line goes to stderr and is information; `[assembly:
  AtlasRequireCompiledGameVersion]` is the guard. In a `dotnet test` run the line is in the TRX
  output and in the console with `--logger "console;verbosity=normal"`; a plain `dotnet test`
  console does not show it, `atlas run --parallel` shows a worker's stderr only when the worker
  crashes, fails or times out, and `atlas run` prints it without `--parallel`.
- One engine test still fails on 1.23.0-pre.2: the boat dismount. The 1.23 boat seat exits 0.9
  blocks forward of the seat and can refuse to unmount, so `ITestPlayer.Dismount()` can return
  false there and a player lands farther from the boat than before. The XML doc of `Dismount()`
  and the README say so.
- On 1.23 the player data files (`playerdata`, `playergroups`, `playersbanned`,
  `playerswhitelisted`) are read as strict JSON, so data files seeded through `[AtlasDataFiles]`
  must be valid JSON: a file that does not parse stops the server. The loader also ignores entries
  in a mod folder whose name starts with a dot.
- The README has a "Vintage Story 1.23" subsection and a 1.23.0-pre.2 row in the compatibility
  table (pre-release, tracked).

## [0.17.0-rc.1] - 2026-10-05

The first release candidate of 0.17.0, built from the asks of the Stratum, Nimbus, Pulse, Chart and
Manifold suites: test players that walk, look, ride and join on a role, the server's record of the
chunks it sent a player, free ports in data files, the game version in the output, a failing
scenario's own engine errors marked, and a scenario class's server released when the class ends.
Two public interfaces gain members, so a class of your own that implements `IWorldSession` or
`ITestPlayer` has to add them, and a seeded data file that holds `{{atlas:` can now fail a boot
that 0.16.1 accepted. Both are under Changed, with every other behaviour a suite may notice.

### Added

- **`ITestPlayer.WalkTo(BlockPos)`** (#169, from the Manifold suite): walks the player in a
  straight line to the middle of a block, one 0.2 block step per tick (6 blocks a second, about
  `5n` ticks for `n` blocks), through the collision pass the server runs for a player that walks.
  Each step goes to the player's `IRemotePhysics.HandleRemotePhysics`, the call the engine makes
  for every position packet a real client sends, so `Block.OnEntityCollide` fires for the block a
  step runs into, which `TeleportTo` never does, and `Entity.CollidedHorizontally` stops the walk.
  The player stays on the step before the blockage, up to 0.2 blocks short of it, and the
  `Task<EntityPos>` completes with a copy of the position reached. A blockage is not an exception:
  compare the result with the destination. The call takes the first step itself, the task
  completes one tick after the last so the per-tick callbacks have seen the player where it
  stopped, and the player ends at rest. `ArgumentNullException`, `ArgumentException` (a
  destination in another dimension) and `InvalidOperationException` (a mounted player, or one
  with no remote-physics behavior) are thrown from the call, before the player moves.
- **The limits of `WalkTo`.** It is a straight line and nothing smarter: no step up onto a block,
  no slide along a wall, no way around, no gravity, and no push out of a block the player starts
  inside. A step that touches the floor is not a blockage. Walk between positions at the same
  height: a destination one block lower put the feet 0.06 blocks into the floor after the first
  step and the walk stopped on the second, and a higher one leaves the player in the air at the
  block's side. A player with `Entity.Controls.NoClip` is not collision-tested at all: it walks
  through a wall, `OnEntityCollide` never fires, and the engine's own movement carries the walk
  one step (0.2 blocks) past the destination. `Block.OnEntityInside` is not affected: it fires
  every tick the player's box overlaps a block, one with no collision box (a pressure plate's
  shape) included, which the walk goes through. Measured with the same figures on 1.21.7, 1.22.3
  and 1.22.7: a 5 block walk into a solid block fired `OnEntityCollide` twice (the engine's pass
  tests the block twice) and a teleport into the same wall fired it 0 times, so assert that it
  fired, not an exact count. The walk registers the entity in the chunk each step ends in, as
  `TeleportTo` does.
- **`ITestPlayer.LookAt(BlockPos, BlockFacing? = null)`** (#169): sets the server-side block
  selection that `IPlayer.CurrentBlockSelection` returns and that commands, items and block
  callbacks read (face `Up` when `null`, hit point the middle of the face), and turns the player
  toward it. The server traces the selection again every tick, from the player's eye along its
  yaw and pitch, so a selection written into `Entity.BlockSelection` is gone one tick later: it
  read `null` after 1, 2 and 3 ticks on all three versions, where after `LookAt` the face read
  `up` at once and still after 33 ticks. The aim is what keeps it, for a block in reach (the
  picking range, 100 blocks for the creative player of the default world) and in sight; out of
  reach or hidden, it lasts until the next tick, so run the command that reads it first. Ask for
  a face the player can see, since the server reports the face the line of sight meets. The
  player does not move but its yaw and pitch change, and moving it afterwards with `TeleportTo`
  or `WalkTo` leaves it aimed at the old spot, so call `LookAt` again. Before 1.22 a headless
  player's `Entity.Pos` stays at the origin and the trace starts there, so `LookAt` copies the
  server-side position into it.
- **`ITestPlayer.Mount(Entity)` and `ITestPlayer.Dismount()`** (#169): `Mount` seats the player in
  the first free seat of the entity's `IMountable` through `EntityAgent.TryMount`, the call a
  right click makes, so the seat's own rules apply. It returns whether the player sits on the
  entity afterwards: `false` for an entity with no seats, a full one or a seat that refuses, and
  `true`, without moving it, when the player already sits on one of its seats. It does not move
  the player (unchanged five ticks after mounting a vanilla raft, which has two seats).
  `Dismount` is `TryUnmount` and returns `true` when the player is not mounted afterwards, one
  that never was included. It does move the player, by the seat's own rule: a boat's seat looks
  around the player's position, not the boat's (four blocks each way), for the nearest block
  middle with a floor and room, and puts the player there 0.1 blocks above the floor. A player in
  the middle of a block stayed and rose 0.1, one on a block corner (where `TeleportTo` puts a
  player) moved half a block on each axis, and one far from the boat was not taken to it.
- **`JoinPlayer(string name, JoinOptions options)`** and the new record **`JoinOptions`** (#193,
  from the Stratum suite): `Role` (`string?`) is the code of the role the player arrives on, and
  `null` keeps the engine's pick, the highest-privilege role; `CollectItems` (`bool`, `true` by
  default) set to `false` turns off the pickup of items on the ground. `JoinPlayer(name)` joins
  as before. The engine puts a dummy-socket player back on the highest role when it creates the
  record, when it handles the join request and in its own `PlayerJoin` handler, so the role is
  lowered by a `PlayerJoin` handler that the call subscribes for its own length, the recipe the
  `JoinPlayer` docs already gave, and it has that recipe's limits. Handlers subscribed earlier, a
  mod's own among them, still see the joiner on the highest role. The role holds only until the
  engine next reads the player's record: a mod granting or revoking a privilege for it, a rejoin
  and the commands listed in `ITestPlayer.ExecuteCommand` put it back, and a `PlayerNowPlaying`
  handler doing so makes the call return the player on the highest role. Read the role the player
  has with `player.Player.Role`. A role the server does not have throws `ArgumentException`
  (`ParamName` is `"options"`) naming the configured roles, before the name is claimed: the
  engine logs an exception from a `PlayerJoin` handler and skips it, which would leave the player
  an admin without a failure. The check reads the set `IServerPlayer.SetRole` reads
  (`ServerConfig.RolesByCode`), so a role a mod appended to the public roles list alone is
  refused too.
- **`CollectItems = false`** sets `IServerPlayer.ItemCollectMode` to 1, "collect only while
  sneaking", on the first pass that sees the player's entity. A test player never sneaks unless a
  scenario sets `Entity.Controls.Sneak`, so the pickup stays off until then. A default player
  picks up eight drops within 1 or 2 ticks on 1.22.3 and 1.22.7 and after 32 or 33 ticks on
  1.21.7, where `EntityItem.CanCollect` holds every item for a second (1.22 holds only an item a
  player dropped); with `CollectItems = false` an idle item stays on the ground on all three. It
  covers items on the ground, not what a mod gives the player directly (`TryGiveItemStack`,
  `ITestPlayer.GiveItem`). A test player has no physics and stays where it is put, and the height
  it joined at is the terrain height only near the spawn, so stand it on the terrain at the spot
  (the join scatters players about 45 blocks around the spawn, and 96 blocks out clears it) and
  drop the item at the entity's server-side position, or the item can land out of reach and "it
  stayed on the ground" is true under any setting.
- **`TestPlayerExtensions.WithRole(this ITestPlayer, string role)`** (#193): puts the player on a
  role and returns an `IDisposable` that puts back the role it found, for one refusal or one
  command as a restricted player. It is `player.Player.SetRole(role)` with the way back kept, so
  the role lasts until the engine next reads the player's record, and disposing restores the role
  it found whatever the player holds by then. Disposing twice does nothing, nested scopes each put
  back their own role (dispose the inner one first), and a role that is null, empty or not
  configured throws with the player's role untouched. It is an extension method, so a class that
  implements `ITestPlayer` has nothing new to carry for it.
- **`ITestPlayer.ChunkSends`** (from the Chart suite): an `IChunkSendRecord` with
  `WasSentChunk(int cx, int cy, int cz)` and `WasSentMapChunk(int cx, int cz)`, the server's own
  record of the chunks and map chunks it sent a test player and has not unloaded for it since,
  read from the engine's `ConnectedClient.ChunkSent` and `MapChunkSent`. `cy` carries the
  dimension as `IWorldManagerAPI.HasChunk` does: block y divided by 32, plus 1024 times the
  dimension. It is server data, not a view of what a client holds (`ITestPlayer.Client` is that),
  and it matched the packets the server sent on all three versions after a join, a 700 block
  move, a dimension force-send and a rollback restore. A position outside the world answers
  `false`, where `HasChunk` can fold it onto another chunk and answer `true`. What an entry does
  not mean: a map chunk sent by a forced send (`ResendMapChunk`, or the one `SendChunk` and
  `BroadcastChunk` add) makes no entry, so `WasSentMapChunk` stays `false` for a column the player
  holds; the slices of a dimension other than the overworld are never unloaded for a player, so
  once recorded they stay; and a `RollbackWorld` capture runs `/chunk unload false`, which turns
  unloading off for the rest of the class, so no entry leaves (600 ticks after a 700 block move,
  nothing had dropped on all three versions) and a restore re-sends nothing.
- **`{{atlas:port:NAME}}` in data files** seeded with `[AtlasDataFiles]` (#186, from the Pulse
  suite): replaced with a free loopback port when the host seeds its files, the same number in
  every file that names it and a different one for each name. `IWorldSession.DataFilePort(string
  name)` returns it, and throws `ArgumentException` (`ParamName` is `"name"`) for a name no seeded
  file used, listing the names that were. `NAME` is made of letters, digits, `_`, `.` and `-` and
  is case-sensitive. The token is resolved in any UTF-8 file, whatever its extension, and the
  file keeps its BOM and line endings; a file with no `{{atlas:` in its bytes is copied byte for
  byte, found through a 64 KiB window so a large file without it is never read whole. The port
  belongs to the host: every scenario that runs on it reads the same number, a `RollbackWorld`
  restore keeps it, and a new host (`FreshWorld`, `RestartWorld`, a rollback that degrades to a
  recycle) seeds again and draws again, so read it in the scenario instead of holding it across
  one. The draw is an ephemeral TCP port from the system, probed on UDP, up to 20 tries. It is
  free when drawn and nothing holds it afterwards, so a mod that binds late can in principle lose
  it to another process: 20,000 back-to-back draws on Linux 6.18 gave 4 immediate repeats, about
  1 in 5000, much rarer than a frozen port meeting the test platform's own ephemeral ports, which
  turned three CI runs of the Pulse suite red in September. A port that has to stay fixed,
  because something outside the test must know it, stays a number in the fixture, below 32768 as
  the 0.16.0 notes said. `ConfigScenarios` in the samples shows the token.
- **`Until(predicate, description, timeoutTicks = 600)`** (#186, from the Stratum suite): an
  extension method on `IWorldSession` (class `WorldSessionExtensions`, `Atlas.Api`). It is the
  same wait as `IWorldSession.Until`, and its `ScenarioTimeoutException` quotes the description:
  `Until predicate "the lever is down" still false after 600 ticks (timeoutTicks is 600; pass a
  larger value to wait longer)`. `TicksWaited` is unchanged. A call with a string as its second
  argument reaches the extension; one with a tick count there (`Until(p, 100)`,
  `Until(p, timeoutTicks: 100)`) or with nothing reaches the interface's own `Until` and keeps
  its message. A null predicate, a null or blank description and a `timeoutTicks` below 1 throw
  before the task is returned. Only the wait's own timeout is reworded: a timeout the predicate
  raises from another wait, and any other exception, pass through unchanged.
- **The game version in the output** (from the Stratum suite). The first boot of a process writes
  one line to stderr, next to the `[Atlas] staged mod` lines and before the server starts, naming
  the game version and install the server runs on and the version the scenarios were compiled
  against: `[Atlas] game 1.21.7 from '/opt/vs/1.21.7' (scenarios compiled against 1.22.7)`. It is
  written once per distinct line in a process, comes out of `dotnet test` (read it with
  `--logger "console;verbosity=normal"` or from the TRX run output), `atlas run` and
  `atlas run --worker`, and stays in the worker's captured stderr under `atlas run --parallel`, as
  the staged mod lines do. A boot refused after the install checks (the compiled version
  requirement below, mod staging, a data file token, strict boot diagnostics) has written it
  already; a refusal from the install checks that run before it (no install found, a stale
  `VintagestoryAPI` copy, a missing pdb) has not. The line names a version, not a build: a fork
  rebuilt at the same version cannot be told from vanilla.
- **`[assembly: AtlasRequireCompiledGameVersion]`** (`Atlas.XUnit`): a scenario assembly that
  declares it refuses to boot on an install whose game version is not the one it was compiled
  against. The boot throws `AtlasSetupException` before the server starts, naming both versions
  and the install. Without the attribute nothing fails, so a build run on another install (the
  cross-install run, #49) keeps working: samples built on 1.22.7 and run on 1.21.7 printed the
  line above and passed 12 of 12. The versions are compared as the strings the game reports
  (`GameVersion.ShortGameVersion`), exactly, so `1.22.3` and `1.22.7` differ. An assembly that
  carries no compiled version fails the boot too, and says what stamps it.
- **The compiled version is stamped by the build.** `build/Atlas.E2E.targets`, which
  `Pixnop.Atlas.XUnit` ships as both `build` and `buildTransitive`, now has a target,
  `AtlasStampCompiledGameVersion` (after `ResolveAssemblyReferences`, before `CoreCompile`), that
  writes `obj/<config>/<tfm>/<project>.AtlasGameVersion.g.cs` in a C# project that references
  `VintagestoryAPI` itself, with
  `[assembly: AssemblyMetadata("Atlas.CompiledGameVersion", GameVersion.ShortGameVersion)]`. A
  project that gets the package through a scenario project it references is stamped too, which is
  harmless. The compiler bakes in the const of the referenced API, so the stamp is the version the
  project was compiled against. The assembly reference cannot say it: `VintagestoryAPI.dll` is
  1.0.0.0 on 1.20 and 1.21 and carries the game version only from 1.22 on. The MSBuild property
  `<AtlasStampGameVersion>false</AtlasStampGameVersion>` opts out, for a project that writes the
  attribute itself or whose API reference does not expose the field as a const (the build would
  otherwise fail to compile the generated file). A project whose `VintagestoryAPI` reference
  carries an `Aliases` metadata other than `global` gets no stamp, because the generated
  `global::` reference does not resolve there, and its boot line reads `(scenarios carry no
  compiled game version: the build stamped none, see the Atlas build targets)`.
- **`BootDiagnosticEntry.Tick`** (`long?`, an `init` property; from the Nimbus suite): the harness
  tick the entry was recorded at, the unit of `World.CurrentTick`, or `null` for an entry logged
  before the world was ready. `World.BootDiagnostics.Where(e => e.Tick is null)` keeps only the
  boot's entries, which the list otherwise mixes with what scenarios caused. The tick belongs to
  the host and restarts at 0 when a new host boots. An entry logged earlier in the same tick as a
  mark has the mark's tick too, so to isolate a scenario's own entries count the list before and
  after, which is exact where a tick is not.
- **`Required` and `Count` on `AllowedBootDiagnostic` and `[AtlasAllowBootDiagnostic]`** (from the
  Nimbus suite): a rule that allows an expected boot message can now also ask for it, so a mod
  that stops logging it, or logs it twice, is news instead of being swallowed. `Required` fails
  the boot when the rule matches no entry; `Count` fails it when the rule matches a number other
  than the one given, and implies `Required`. `Count` is `int?` on the record (`null` for no
  constraint) and `int` on the attribute (`0` for no constraint, since an argument cannot be
  null); a `Count` below 1 on the record, or a negative one on the attribute, throws
  `AtlasSetupException` under strict mode, naming the value and where the rule is declared (for a
  record built in code, only the value), because a rule that must match nothing allows nothing.
  Each rule counts the entries it matches on its own (an entry two rules match counts for both),
  among the entries the boot logged, and the entries it did match stay allowed. An unmet rule
  throws the `AtlasBootDiagnosticsException` an unallowed entry throws, its message naming the
  rule and where it is declared. Only `StrictBootDiagnostics` reads the rules: without it nothing
  is checked and a typo in one is not caught. An assembly-level rule asks for its entry only of a
  class that loads the assembly's mods: on a class with `ExcludeAssemblyMods = true` it still
  allows what it matches but its `Required` and `Count` are not enforced, since the mod that logs
  the entry is absent. A class-level rule is enforced on its class either way. The record gets
  both as `init` properties, so its constructor and `Deconstruct` are unchanged.
- **`PassTimingStats.MeanMicroseconds`** (#173, from the Stratum suite): the mean per-pass busy
  time of a `MeasureTicks` window in microseconds, from a stopwatch Atlas runs around each
  `Process()` call. The engine's own samples are whole milliseconds, so `MeanMs` reads 0 for a
  light mod on an idle world and a mean of floored passes can sit most of a millisecond under the
  truth. `MinMs`, `MedianMs`, `P95Ms`, `MaxMs`, `MeanMs` and `TotalMs` stay the engine's samples,
  so they stay comparable with the engine's numbers. The stopwatch alone reads 33.1 ms for an
  idle world, because the engine ends each pass by sleeping off the rest of its tick budget
  inside `Process()`; while a window is open Atlas takes out the sleep the engine asked for,
  worked out from the engine's own sample of the pass the way the engine works it out, and holds
  each pass inside the millisecond that sample gives. It covers all of `Process()` (the server
  systems, the mods' tick listeners, the main-thread work the engine queued) and not what Atlas
  does between two passes. Measured through `MeasureTicks(150)` on 1.21.7, 1.22.3 and 1.22.7: an
  idle world read 100 to 135 microseconds where `MeanMs` read 0, a 300 microsecond spin per pass
  read 418 to 432, and a 1.5 ms spin read 1.6 ms where `MeanMs` read 1.0. The figure reads high
  by what the operating system adds to the engine's `Thread.Sleep` (a median of 52 to 62
  microseconds on Linux 6.18), so compare two figures from one machine, a mod against vanilla or
  before against after, rather than reading one as the exact cost of a pass. A system that rounds
  sleeps up further, as Windows can, would read higher still; that was not measured.
- **`AtlasClassLifetime`** (`Atlas.XUnit`, #182): the class fixture `AtlasScenarioBase` now
  declares, which tells Atlas a scenario class has ended. It is public only because xUnit builds
  class fixtures from public types; it has no public member besides its parameterless
  constructor, and a scenario class neither constructs it nor takes it as a parameter. What it
  does is under Changed.
- **`atlas-run.json` and `ATLAS_RUN_ID`** (#182): every scratch directory
  `<temp>/atlas/<32 hex>` now holds a witness file that says which run made it: camelCase JSON,
  one property per line, with `runId`, `processId` (the process that hosts the server, the test
  host under `dotnet test`), `testAssembly` (its simple name, `null` for a host no scenario class
  owns) and `processStartedUtc`. The process id and start time together name one process even
  after the system reuses the id, so a script can tell a folder a dead run left from one a live
  run uses. The run id is generated once per process; setting the environment variable
  `ATLAS_RUN_ID` gives every process that inherits it that value instead (a CI job number, say),
  for the folders of several test projects or of the workers of `atlas run --parallel`, which
  otherwise each generate their own. The value is trimmed, and a blank one is ignored, so the id
  is generated as if the variable were not set. The file is written when the boot first touches
  the directory, so a folder kept after a failed boot has it, values are written without HTML
  escaping (`build+12` stays `build+12`; quotes, backslashes and control characters are still
  escaped as JSON), and a failure to write it never fails a boot. The folder name is
  unchanged, so a script that looks for the 32 hex folders keeps working, and
  `grep -l <run id> <temp>/atlas/*/atlas-run.json` finds the folders of one run.
- Wiki sections for the new members, with recipes for reaching an engine system by its type name,
  for describing an entity's arrivals in a failure message and for a dimension's slices that are
  never unloaded. They go out with the release.

### Changed

- **`IWorldSession` gains `DataFilePort(string)` and `JoinPlayer(string, JoinOptions)`, and
  `ITestPlayer` gains `ChunkSends`, `WalkTo`, `LookAt`, `Mount` and `Dismount`.** They are
  additions to public interfaces, so a class of your own implementing either, a test double for
  instance, has to add them; Atlas's own implementations are internal and the only ones in the
  repository. No other public interface gains a member: `IClientObservations` gains nothing, and
  the described `Until` and `WithRole` are extension methods so that they add none to carry.
  `IChunkSendRecord` is a new interface that Atlas implements; a test double of `ITestPlayer` has
  to return one from `ChunkSends`. `BootDiagnosticEntry` gains `Tick`,
  `AllowedBootDiagnostic` gains `Required` and `Count`, and `PassTimingStats` gains
  `MeanMicroseconds`: they show in `ToString` and in record equality (two entries that differ only
  in their tick are different, and two windows that match on every engine figure differ if their
  microsecond means do), and the constructors and `Deconstruct` are unchanged.
  `AtlasScenarioBase` now implements `IClassFixture<AtlasClassLifetime>`; a scenario class with
  its own constructor or its own `IClassFixture` declarations is unaffected. The xUnit analyzer
  may show its xUnit1033 hint (an Info suggestion to add an `AtlasClassLifetime` constructor
  argument) on scenario classes: it does not apply, and
  `dotnet_diagnostic.xUnit1033.severity = none` in `.editorconfig` silences it.
- **A seeded data file that contains `{{atlas:` now fails the boot unless it holds a valid port
  token.** Until now it was copied as it was. The boot throws an `AtlasSetupException` naming the
  file and the text it found, so a typo such as `{{atlas:prot:web}}` no longer reaches the mod as
  text. A file that holds the prefix and is not UTF-8 fails the same way, naming the file, a
  binary one whose bytes happen to hold the eight characters included. Only files seeded with
  `[AtlasDataFiles]` are read for tokens. A suite that seeded such a text as plain data has to
  change; a file with no `{{atlas:` is untouched, so a suite that froze its ports keeps working
  until it moves to the token.
- **A scenario class's server is released when the class ends, not at the next class or at
  process exit** (#182). Under `dotnet test`, vstest kills the test host 100 ms after the session
  ends and releasing a server takes about a second, so the last class's scratch directory
  survived a green run. xUnit disposes `AtlasClassLifetime` after the last test of the class, and
  that releases the class's server inside the run: **`VSTEST_TESTHOST_SHUTDOWN_TIMEOUT` is no
  longer needed for a scenario project.** The 0.16.0 advice to set it (`30000`) applies to 0.16.x
  and earlier, and leaving it set does no harm. Measured on a two-class probe project without the
  variable: 1 directory left in 5 of 5 runs before (1.22.3), 0 left in 20 runs after (10 on
  1.22.3, 5 on 1.21.7, 5 on 1.22.7), with the probe's wall time unchanged at 16 to 18 s. The
  directory is not deleted at the release but at the next class's boot or at process exit,
  because `atlas fixture` and the workers of `atlas run --parallel` read the world save out of it
  after the run; a failed class or a crashed host keeps its directory as before. The per-class
  isolation summary on stderr, and the `class-summary` event of the CLI's worker mode, now arrive
  at the class end. A class marked dead (a scenario outran its watchdog) keeps its host live
  until the next hand-off, as before, since its game thread may be stuck and a release would wait
  out the 30 s join. The release is best effort and never fails a class: when it fails it writes one
  `[Atlas] releasing the server at the end of its class failed: ...` line to stderr and leaves the
  host for the next hand-off or the process exit to retry. It relies on classes running one after
  another, which Atlas test assemblies already require. A CLI from 0.15.1 on works against the
  0.17 harness (`atlas fixture` and `atlas run --parallel 2` left 0 directories). A test process
  that is killed before it exits can still leave the directory of the class it was running, on
  any version.
- **`JoinPlayer` checks its arguments and claims the name from the call itself.** The method is
  no longer `async`: a `null` name (`ArgumentNullException`, from `JoinPlayer(name)` too), a
  `null` `options` (`ArgumentNullException`), an unknown role (`ArgumentException`) and a name
  already joined (`AtlasSetupException`) throw before the call returns a task, the way
  `WaitForPosition`'s checks do, where 0.16.1 faulted the task for a duplicate name. An assertion
  that wraps the call in a lambda is unaffected; one that stores the task first and asserts on it
  later sees the exception at the call. Only the join itself runs in the task.
- **The count line of the `[Atlas] server log:` block changed, and the scenario's own errors are
  marked** (#186). The block of a failing scenario now reads
  `[Atlas] N error(s) logged by the engine since the boot, K of them since this scenario started
  (marked *):`, or `..., none of them since this scenario started:`, and a marked entry starts
  with `* ` where the others start with two spaces. The list is the class host's, so it holds the
  errors of the scenarios that ran before on the same host; the marked ones were logged since
  this scenario's body started. When more than 5 errors were logged, the ones since the scenario
  started take the places first and the list stays in logging order, so an error the scenario
  caused is no longer cut by earlier ones; if it caused more than 5, the first 5 of its own are
  listed and the rest, every older error and any of its own past the fifth, are counted in the
  `and N more, see the log` line. The report of a failed boot, which has no scenario, and its
  header are unchanged. A script that matched the old count line has to change, and one that
  reads entries by their two-space indent misses the marked ones.
- **`atlas run` writes control characters of scenario-supplied text as visible escapes.** A
  failure message, a stack trace, test output or a display name that carried an escape sequence
  reached the terminal raw. Every line of the `atlas run` report, sequential or parallel, now goes
  through the escape the TRX has used since 0.16.0, so a control character appears as `\uXXXX`,
  as do a lone surrogate half and U+FFFE or U+FFFF. The console also escapes DEL and the C1 range
  (U+007F to U+009F), which XML 1.0 allows and the TRX keeps, because a terminal acts on them:
  U+009B is a one character CSI that can clear the screen with no escape character in it. Tab,
  line feed and carriage return are left as they are. A side effect: ANSI colour sequences in a
  test's output, which start with the escape character (U+001B), now print as text
  (`\u001B[31m`) instead of colouring the terminal. In a sequential run the server is hosted in
  the CLI process, so what a mod writes to the console itself is not part of the report and is
  not escaped.
- **The failure of the scenarios that follow a watchdog abandonment names `TimeoutMs`.** The
  `ServerCrashedException` message keeps its first part (`'<class>' host was abandoned after a
  scenario exceeded its N ms watchdog; the game thread may still be stuck running it.`) and adds
  that this limit is the `TimeoutMs` of the `[AtlasScenario]` or `[AtlasTheory]` attribute, to be
  raised for a scenario that legitimately runs longer.
- **`AtlasBootDiagnosticsException`'s message can carry a second section** listing the unmet
  `[AtlasAllowBootDiagnostic]` rules after the entries no rule allows; a boot with only unmet
  rules has that section alone. The two closing lines about the kept scratch folder and the
  engine's log are unchanged.
- **Your build gains a generated file and an assembly attribute.** In a C# project that
  references `VintagestoryAPI` itself, `Pixnop.Atlas.XUnit`'s targets write
  `<project>.AtlasGameVersion.g.cs` under `obj/` and compile it, as described under Added;
  `<AtlasStampGameVersion>false</AtlasStampGameVersion>` opts out. Nothing fails because of it
  unless the assembly declares `[assembly: AtlasRequireCompiledGameVersion]`.
- **Every pass of every host is timed by a stopwatch,** two `Stopwatch.GetTimestamp()` reads
  around `ServerMain.Process()`, whether or not a `MeasureTicks` window is open. Only a window
  reads the result.
- **A project that generates its `modinfo.json` at build is staged as a folder mod,** as long as
  the file is in the project's build output when its build ends. Atlas generates nothing, and its
  staging target runs after `ResolveProjectReferences`, which builds the referenced project
  first, as the new scenarios under a real msbuild show. A target of the mod project that writes
  the file to `$(OutDir)` after `Build` works (a template named `modinfo.template.json`, say), and
  so does a copy written under `obj/` and added as a `None` item with `CopyToOutputDirectory`
  before `AssignTargetPaths`; both were built twice with a different `Version` to show the staged
  file follows the build. One pitfall: a checked-in template literally named `modinfo.json` next
  to the project hides the generated copy, because the project folder's file is copied over the
  build output's, so keep the template under another name. This is documentation and tests, with
  no change in what a project is staged as.
- **Docs, corrected or added.** `[AtlasDataFiles]` now recommends the token, and the advice to
  freeze a port below 32768 applies only to a port that has to stay fixed. A plain `dotnet test`
  shows no `[Atlas] staged mod` line, and `--logger "console;verbosity=normal"` shows it, not only
  `detailed` (stdout and stderr behave alike, and the default and `minimal` verbosity show
  none); `AtlasSetupException` and `AtlasModsAttribute` say so.
  `AllowedBootDiagnostic.MessagePattern` is matched after the `[Mod]` prefix moved to
  `SourceHint` (or was dropped, once the source is verified), there is no literal option, so an
  exact text goes through `Regex.Escape` (an attribute argument is a constant, so escape it once
  and paste the result), a mod logging through `Mod.Logger` has a `Source` while one writing its
  own bracket through `api.Logger` reads `"unknown"`, and there is no filter on `SourceHint`.
  `CommandResult` says how to tell the `RequiresPlayer` refusal from an error without a code: both
  have `Status` `Error` and an empty `ErrorCode`, and only `Raw.StatusMessage` differs, which for
  the refusal is the literal `Caller must be player` (the same on 1.20.12, 1.21.7, 1.22.3 and
  1.22.7), with no other mark to read. The cases in `ITestPlayer.ExecuteCommand` that put a
  demoted player back on the highest role are now an XML list, with a pointer to `WithRole` and
  `JoinOptions.Role`, and `ITestPlayer.TeleportTo` points at `WalkTo` where it said a walk was
  planned (#169).

### Fixed

- The scratch directory of the last class of a green `dotnet test` run no longer survives vstest
  killing the test host 100 ms after the session ends (#182, reported from the Stratum suite,
  where a run that went 49 of 49 green left `TestMods/randomtickprobe` behind). See the release
  of a class's server under Changed.

## [0.16.1] - 2026-10-05

Fixes on 0.16.0 from the reports of the suites that tested its release candidates. No new public
type or member. Two changes can fail a run that 0.16.0 let through, and two change the form of the
`[Atlas] staged mod` lines; all four are under Changed.

### Changed

- **A scenario class whose first boot fails is not booted again,** whatever the cause: strict
  boot diagnostics, a mod path that does not exist, a staged mod the engine did not bind, an
  engine that dies while booting. The scenario that ran the boot sees the boot's own exception.
  Every later scenario of the class fails at once with a `ServerCrashedException` that carries
  the boot's exception as its inner exception, where each used to boot the server again and fail
  again with the original exception type. Its message reads `'<class>' did not boot. Its host
  failed to boot for an earlier scenario, and a class whose boot failed is not booted again, so
  this scenario fails at once with the same failure:` followed by the boot's exception type and
  message. A transient first-boot failure therefore fails the whole class instead of one
  scenario. A boot that fails after the class booted once (a `FreshWorld` recycle, a
  `RestartWorld` replacement) still fails its own scenario only, and the next scenario boots as
  before.
- **The staged-build check compares every managed dll at the root of a folder or zip mod,** not
  only the mod's own: the engine loads all of them when it loads the mod, whether the mod uses
  them or not. The libraries are compared once the mod's own dll verified, each by module version
  id with the assembly of its name the test process holds, and each gets its own line,
  `[Atlas] staged mod '<modid>': dependency '<name>' verified (MVID ..., loaded from '...')`
  (with ` for <class>` after the modid, as on the mod's own line). A different build fails the
  boot with an `AtlasSetupException` naming the staged file, the loaded copy and both ids. This
  can fail a boot 0.16.0 accepted, for example a test project that references a library at
  another build than the copy the mod ships. The check tells which build runs, not whether it is
  current: when the test project does not reference a library, the process holds only the staged
  copy, so a stale build in the staged folder is compared with itself and reads `verified` with
  its own module version id. Keeping the staged folder current is the staging step's job (an
  `AtlasMod` `ProjectReference` stages the project's build output). A library the game ships itself (the install's root or `Lib` folder, or
  the .NET runtime's folder) is left alone and gets no line; the game's own mods under the
  install's `Mods` folder are not exempt. A library whose name the process holds no assembly of
  when the world is ready gets `dependency '<name>' skipped, not loaded when the world was ready`
  instead, a fallback that should be rare. A mod whose own line is `skipped` gets no library
  lines. A folder mod that ships many libraries prints one more line each per boot.
- **The `[Atlas] staged mod` lines of every boot after the first in a process** (a later class,
  but also a `FreshWorld` recycle or a `RestartWorld` replacement in the same class) named the
  first boot's scratch folder as the copy they were loaded from, a folder that may be gone by
  then (an assembly is bound once per process). Such a line, the mod's own or a library's, now
  ends `, bound by an earlier boot of this process, so that path may be gone` inside its closing
  parenthesis. The prefix and `verified (MVID ..., loaded from` are unchanged; a script anchored
  on the closing `')` no longer matches when the note is there.
- **`CommandResult.Message` documents whose text it holds.** It is the engine's text, for
  success and failure alike. Atlas writes its own sentence only for a non-success the engine gave
  no message for (an unknown command, a legacy command, an error without a message);
  `Raw.StatusMessage`, `Status` and `ErrorCode` tell the two apart. The value is unchanged; the
  0.16.0 doc said it was empty in that case.

### Fixed

- **Strict boot diagnostics:** one unallowed entry in a class of N scenarios booted N identical
  servers and kept N scratch folders (about 100 folders and 2.3 GB in a tmpfs `/tmp` for the
  Nimbus suite). One boot runs and one folder is kept.
- **A failed boot points at its log.** `AtlasBootDiagnosticsException`'s message ends with two
  lines, `The scratch folder is kept: <path>` and `The engine's log: <path>/Logs/server-main.log`.
  Every scenario of a class whose first boot failed once the engine was running, whatever the
  exception, prints the `[Atlas] server log:` block: the log's path and the engine's Error and
  Fatal entries, if any. A boot that fails after the class booted once prints no such block; its
  message names the folder and the log only when it is a strict boot diagnostics failure.
- **Count agreement in messages:** "1 entry ... was logged" in the strict boot failure; the tick
  wait timeout and the rollback chunk check no longer say "1 ticks" or "1 chunks", and the `Say`
  timeout says `Say(1 char)`, not `Say(1 chars)`.
- **`World.Until` and `World.WaitForPosition` timeouts name their bound:** the message ends with
  "(timeoutTicks is N; pass a larger value to wait longer)". The text before it is unchanged
  apart from the count agreement above. Atlas's own waits keep the plain message.
- **`atlas run --parallel --trx`** (also the sequential case, `--parallel 1`) wrote the run's
  start and finish as every result's `startTime` and `endTime`. Each result has its own now: the
  end time is when the run read the test's result from its worker, and the start time is that
  minus the test's duration, so both include a little transport latency. A carriage return in
  message, stack trace and output text is kept, written as `&#xD;`, instead of being read back
  as a line feed (0.16.0 wrote it as a line break), so a CRLF in a message reads back as CRLF.
  The escaping of characters XML forbids is unchanged.

## [0.16.0] - 2026-10-03

### Added

- `IClientObservations.EntityArrivals()` and `HasReceivedEntity(entityId)` (#172): every entity
  the server sent a test player, over packet 33 (an entity entering the tracked range), 34 (a
  spawn) and 40 (the join list), as `ReceivedEntity` records with the entity id, its type, the
  `EntityArrivalPath`, and the `Tick` and `Sequence` of arrival. Assert with `HasReceivedEntity`,
  the union of the paths: a vanilla bug in the spawn queue makes packet 34 reach only the first
  third of the clients and packet 33 delivers the entity to the others, packet 40 differs between
  1.21.x and 1.22.x, and an entity can arrive twice. An arrival usually comes within about ten
  passes (1 to 6 after a spawn, 0 to 9 after a return into range), but slower rounds happen (29
  to 38 passes in 3 rounds out of 20 on one run), so an absence assertion needs a generous window
  and a positive control. A fork can use other paths. One that batches the entities entering a
  range into packet 40, as Stratum does, never sends packet 33, sends a player's own entity twice
  through 40 and puts every connected player's entity in one packet 40;
  `EntityArrivalPath.JoinList` is the path of those entities. The wiki's Client-Side Testing page
  has the path map and a recipe for asserting an absence.
- `IClientObservations.PlayerData()`, `HasReceivedPlayerData(playerUid)`, `GroupListings()` and
  `GroupUpdates()`: the player world-data packets as `ReceivedPlayerData` (with `IsDeparture` and
  `IsSelf`), the full player-groups listings (packet 49) as `ReceivedGroupListing` and the
  single-group updates (packet 50) as `ReceivedGroupUpdate`, each with `Tick` and `Sequence`; the
  two group records carry `ReceivedPlayerGroup` entries.
- `IClientObservations.EntityDepartures()` and `KnowsEntity(entityId)` (#193): the entities the
  server told a test player are gone (packet 36), as `ReceivedEntityDeparture` records with the
  entity id, the engine's reason (`EnumDespawnReason?`, null when the packet carries none), and
  the `Tick` and `Sequence` of the packet; and whether the client currently holds an entity (it
  arrived and has not departed since). **`KnowsEntity` is not reset by `Clear()`, unlike the
  other stores.** It belongs to no capture window: `Clear()` and a rollback restore apply the
  entity packets they drop to it and leave it otherwise alone, so a `Clear()` before the event
  under test cannot make an entity the client still holds look absent, which would let a hide
  assertion pass for the wrong reason. It is not what `HasReceivedEntity` answers, which stays
  true after a departure.
- What a departure looks like depends on who sends packet 36. On the engine's despawn path, the
  engine flushes its despawn queue in its 100 ms update (1.22.7 holds the flush back for up to 15
  updates while spawns are queued, so wait for the packet rather than a fixed number of ticks),
  and every client then gets one packet listing the queued entities it tracks: empty (6 bytes,
  no record) for a client that tracked none of them, 6 bytes of header plus about 6 per id
  otherwise (12 bytes for one entity, 30 for four; an id is a varint, so a large one costs more).
  The tracking pass usually sends a client that tracked the entity a second packet with its id
  and the reason `OutOfRange` a few passes later (four to six on 1.22.3), but not always: one
  1.21.7 run saw none within 40 passes, and 3 despawn rounds out of 8 on 1.22.7 gave a single
  packet with ids. Do not count on two. The first packet's reason is the entity's own despawn
  reason, `Death` when it has none, so a despawn asked for with another reason can read as
  `Death`: assert on the entity and on `KnowsEntity`, not on the reason or the number of records.
  On Stratum, which hides entities itself, the departure is its own packet 36 and nothing else:
  `/vanish` sends one packet listing the entities hidden in that pass, with the reason `Unload`,
  stamped at the tick the command returns (so `KnowsEntity` is already false at the first poll of
  a `World.Until`), and no second packet followed in 60 passes. The "then `OutOfRange`" second
  packet describes the engine's despawn path only.
- Other things the engine does with departures. An entity that moves out of a client's range is
  reported as `OutOfRange` in the same pass. A client that moves about 150 blocks or more away
  from entities is not told they are gone (reported at 140 blocks, not at 170 and beyond): move
  the entity, not the observer. A dimension change alone is not a departure, because the engine
  tracks entities by coordinates; a transit that also moves the entity far away gives the
  witness a departure with the reason `OutOfRange` and a new arrival on return.
- `IClientObservations.UnreadPackets` and `UnreadBytes` (#186): how many packets of the decoded
  kinds a test player holds that no read has decoded, and their serialized size in bytes, so a
  scenario that never reads can assert a bound. Reading them drains nothing, decodes nothing and
  allocates nothing. A read, `Clear()` and a rollback restore bring them to zero.
- **`UnreadBytes` is the serialized size of the unread packets only.** A parked packet also holds
  the engine's message object and a list slot, about 75 bytes over its serialized size, so the
  memory a player holds is larger: `Clear()` freed 96 bytes per 19 byte chat line and 383 per 311
  byte one on 1.22.3 (4,000 parked packets each), and 121 bytes per 47 byte packet in the Pulse
  suite's scene. `UnreadPackets` follows the heap more closely when packets are small; with large
  packets `UnreadBytes` is the closer of the two. There is no fixed per-packet or per-minute
  figure, since it depends on the entities near the player and the mods sending on channels (100
  hens near the spawn parked 1,643 packets in 1,800 passes on 1.22.3, 44 bytes each, 72 KB a
  minute).
- **Both counters read 0 right after `JoinPlayer`** and hold the join's packets a pass or two
  later (21 to 22 packets and 264 to 277 KB at the second tick in a world without mods; 22 to 28
  packets and about 279 KB in the Pulse suite's scene, one of them a single 247 KB mod-channel
  packet), so "0 unread after the join" passes for the wrong reason, and a player that never
  reads holds about 0.28 MB from its first ticks.
- `IWorldSession.CurrentTick`: the harness tick count, the unit of `Tick`. It restarts at 0 when
  a new host boots, as after `RestartWorld`.
- `IWorldSession.SaveNow()` (#171): runs the engine's world save and completes once it is written
  out. It waits until the engine is ready to autosave, runs `/autosavenow`, requires its
  completion message and waits again. Unlike the `RollbackWorld` capture, it leaves the timed
  autosave on and the chunk unloader running, and it marks no extra chunk for saving.
  `GameWorldSave` handlers run once, on the game thread, and that pass blocks the game thread for
  21 to 49 ms. The engine announces the save in every player's chat ("Saving game world...."), so
  call `Client.Clear()` before the save when asserting on chat.
- `IWorldSession.PositionOf(entity)` and `WaitForPosition(entity, arrived, timeoutTicks = 600)`
  (#171): a copy of an entity's server-side position that reads right on every supported game
  version, and a wait over it that returns the position of the first tick where the predicate
  held. The predicate can test the dimension.
- `CommandResult.Status` (#173) exposes the engine's `EnumCommandStatus`; legacy commands report
  `UnknownLegacy` after they ran, which is why `Ok` stays false for them.
  `CommandResult.ErrorCode` (#193) is the engine's error code (`"nosuchcommand"`,
  `"noprivilege"`, ...), the same value as `Raw.ErrorCode` but never null (a success reads
  empty). Both are body properties: the constructor and `Deconstruct` are unchanged.
- `PassTimingStats.MeanMs` and `TotalMs` (#173): the mean and total of the per-pass busy times
  of a `MeasureTicks` window, the same figure as the engine's own `tickTimeTotal / ticksTotal`
  over the same passes, without the engine's two-second bucket reset.
- `AtlasMod` on a folder mod (#171, #170): a tagged `ProjectReference` whose project has a
  `modinfo.json` in its build output or next to its project file is staged as
  `atlas-mods/<assembly name>`, assembled from the project's build output with the project
  folder's `assets/` and `modinfo.json` copied over it (the project's copy wins on a file both
  hold). Two mod projects no longer collide on their shared `net10.0` output folder name, and
  `assets/` can stay at the project root. The dll, pdb and xml files of other tagged mods are left
  out of a folder mod's copy, so a mod built on another mod still loads. Two tagged folder mods
  with the same assembly name fail the build with `ATLAS002`, naming the projects. A mod without a
  `modinfo.json` stays a bare dll, as before.
- A failing scenario's output names `server-main.log` and lists the Error and Fatal entries the
  engine logged since the boot (#186). The lines start with `[Atlas] server log:` and `[Atlas] N
  error(s) logged by the engine since the boot:`; an entry is one line cut at 200 characters, and
  entries past the fifth are counted (`and N more, see the log`). The block covers the class
  host's boot to now, so a later failing scenario of the same class lists the engine errors of an
  earlier one too.

### Changed

- **`IWorldSession` gains `CurrentTick`, `SaveNow`, `PositionOf` and `WaitForPosition`, and
  `IClientObservations` gains `EntityArrivals`, `HasReceivedEntity`, `EntityDepartures`,
  `KnowsEntity`, `PlayerData`, `HasReceivedPlayerData`, `GroupListings`, `GroupUpdates`,
  `UnreadPackets` and `UnreadBytes`.** They are additions to public interfaces, so a class of
  your own implementing either has to add them. `PassTimingStats` gains `MeanMs` and `TotalMs`,
  and `CommandResult` gains `Status` and `ErrorCode`: they show in `ToString` (and, for
  `PassTimingStats`, take part in record equality), and the constructors and `Deconstruct` are
  unchanged.
- **A test player's connection is now emptied on every server pass.** A tick listener takes the
  packets out of the dummy client's receive buffer as they arrive and stamps the ones Atlas
  decodes with the pass. Decoding still happens when the scenario reads `player.Client`. This
  is what makes `Tick` an arrival tick, exact to one pass. **A side reader that inspects that
  buffer by reflection no longer sees anything**: its absence assertions pass for the wrong
  reason, and its positive control fails at once. Move such readers to `IClientObservations`.
- Packets Atlas does not decode (chunks, entity positions, attribute bulks and the rest) are
  dropped as they arrive, so a scenario that never reads holds only the decoded kinds until a
  read or `Clear()` (#185). Mod-channel packets are kept, the game's own channels included,
  since `Packets<T>` can read any of them: a long scenario that never reads should still call
  `Clear()` from time to time. Packet 36 is one of the decoded kinds, so the despawn packets
  wait for a read too, the empty ones included. `Clear()` applies the entity packets it drops to
  `KnowsEntity` without resetting it, and a message still queued at a `Clear()` takes a sequence
  number.
- The listener runs inside the server pass, so inside a `MeasureTicks` window. It was measured
  at about 1 microsecond per pass for three players on 1.21.7 and 1.22.3, with no change in
  `BusyTime` or `AllocatedBytes` beyond noise.
- A packet that fails to decode no longer hides the packets behind it: the read throws once,
  naming the packet, its `Tick` and `Sequence`, and the next read succeeds.
- **`ITestPlayer.TeleportTo` now completes with the player registered in the target chunk**
  (#192): `Entity.InChunkIndex3d` matches the position and the chunk's entity list holds the
  player. The engine alone leaves it on the old chunk for 20 to 30 ticks, and random-tick
  candidates read it. Atlas registers the entity through the engine's `UpdateEntityChunk`, which
  costs no tick and no wait. A teleport to a position where no chunk exists (above or below the
  world, or a mini-dimension chunk nothing created) leaves the index as it was and still
  completes; a destination whose chunk is only not loaded yet is waited for, as before. On
  Stratum, a returning player's entity took 14 to 39 passes to reach an observer in 8 returns out
  of 20 with the first release candidate, and 8 to 13 passes in all 40 returns with the last one.
  This change is the likely cause, the comparison does not isolate it, and the advice on waiting
  stays.
- `AtlasMod` references to folder mods put `atlas-mods/<assembly name>` in the manifest instead of
  the build output folder. A tagged project with a `modinfo.json` only next to its project file, a
  bare dll until now, becomes a folder mod. A hand-written target that stages each mod under that
  name can be deleted; kept, it copies over the folder Atlas has already assembled. A folder mod
  listed both in `AtlasMods` by its build output and as a tagged reference is no longer
  deduplicated as one path: it is two copies of one mod id, and the engine loads only one. List a
  mod one way.
- **Two different mod paths with the same file or folder name now fail the boot** with an
  `AtlasSetupException` naming the name and both paths, before anything is copied. Until now two
  folders of the same name (two build outputs both called `net10.0`, say) were merged, and the
  engine refused the result with an error that said nothing about staging; two dll or zip files
  were staged as one, the later path winning, with a green boot. A dll mod listed in `AtlasMods`
  by the copy next to the test assembly and also tagged `<AtlasMod>true</AtlasMod>` is such a
  pair: list it one way. The same path given twice is still staged once.
- **The `[Atlas] staged mod` line changed form.** It names the scenario class whose boot it is,
  by its full name, on verified and skipped lines alike, and a verified line gives the path of
  the assembly the engine bound (#186). 0.15.1 wrote
  `[Atlas] staged mod '<id>': verified (MVID ...)`, and 0.16.0 writes
  `[Atlas] staged mod '<id>' for <Namespace.Class>: verified (MVID ..., loaded from '...')`. The
  skipped line gained the same words: `[Atlas] staged mod '<id>' for <Namespace.Class>: skipped,
  <reason>` where it was `[Atlas] staged mod '<id>': skipped, <reason>`. A script that filtered
  the old form has to change. The line is still on stderr: pass
  `--logger "console;verbosity=detailed"` or read the TRX output to see it.
- Known limitation, now documented and with a setting: **under `dotnet test`, the last class's
  scratch directory can survive a green run (#182).** vstest kills the test host 100 ms after the
  session ends and releasing the server takes about 0.9 s. Set
  `VSTEST_TESTHOST_SHUTDOWN_TIMEOUT=30000` (milliseconds) to give it time, at about 0.5 to 0.9 s
  per test project at the end of the run: on a sample suite, four runs out of four left one
  directory each without it and three out of three left none with it, and on Stratum's suite 24
  consecutive runs left none. It has to be an environment variable: vstest reads it in its own
  process, and a `.runsettings` `EnvironmentVariables` entry only reaches the test host. The
  README recommends it in the Quickstart and no longer says a green class's directory is always
  deleted at teardown.
- The four packages' `PackageReleaseNotes` carry the version's `CHANGELOG.md` section (cut under
  nuget.org's 35,000 character limit, with a pointer to the release page) instead of only a link
  to the releases page.
- XML docs: `AtlasDataFiles` says to keep frozen fixture ports below 32768 and why (#186);
  `ITestPlayer.TeleportTo` says it never fires `Block.OnEntityCollide` while
  `Block.OnEntityInside` fires every tick the player overlaps the block (#169);
  `AtlasScenario.TimeoutMs` states the 60 s default, that it starts once the class host is ready,
  and that `World.Until` has its own tick bound; `JoinPlayer` says why it takes no role and points
  to the `PlayerJoin` recipe (#193).

### Fixed

- A joined test player retained memory for the whole scenario (#185). The UDP queue that all
  test players of a host share was never read and grew by a packet per pass, about 13 to 18 MB
  over 3000 passes with 100 moving entities nearby. It is now emptied on every pass, and in the
  same run the unread TCP messages went from 3.6 MB to 0.5 MB.
- Reading `player.Client` no longer throws `NullReferenceException` when a block cube particle
  packet is queued, after `SpawnCubeParticles` for example.
- On 1.22 and later, a test player's restored-world hook is removed when the player is kicked,
  leaves or is removed by a rollback, instead of staying registered until the host is disposed.
- A second build the engine refused no longer leaves a green boot with the mod silently absent
  (#170): when the engine refuses a staged build because an assembly of the same name is already
  loaded, the boot fails with an `AtlasSetupException` naming the staged file, the loaded
  assembly's path and MVID, and the wiki recipe for running two builds.
- `RollbackWorld` leaves the restored test players registered in the chunks they stand in, instead
  of in no chunk's entity list with a stale index for about 24 passes (#192).
- `atlas fixture` and the workers of `atlas run --parallel` no longer leave the scratch directory
  of the host they harvest behind (#182). The registry sweeps those hosts when the process exits,
  with the usual keep rules: a failed class or a crashed host keeps its directory. The fix is on
  the harness side, so it works with any CLI version.
- `atlas run --parallel --trx` no longer crashes after the summary (exit 134, truncated report)
  when a scenario's text holds a character XML 1.0 forbids. Characters below U+0020 other than
  tab, line feed and carriage return, and U+FFFE and U+FFFF, appear in the report as a visible
  `\uXXXX` escape (U+007F to U+009F are legal in XML 1.0 and stay as they are); a lone surrogate
  arrives as U+FFFD, the worker protocol having replaced it; in message and output text a carriage
  return comes out as a line break (a line feed on Linux), and in an attribute such as a test name
  it is kept as `&#xD;`. Every text node and attribute of the report goes through the same
  escape, test names and data rows included. The report is written to a temporary file and moved
  into place, and the exit code is the run's own (a report that cannot be written is reported and
  makes the exit code at least 1). The escape cannot be undone: a message that already holds the six
  characters `\u0012` reads the same.
- `PassTimingStats`, `TickMeasurement` and `SpawnedParticles` print their numbers with the
  invariant culture (`MeanMs = 0.005` under fr-FR, not `0,005`), as do the two `[Atlas]` teardown
  messages that print a timeout in seconds. Equality, hash codes and the public shape are
  unchanged.
- A watchdog failure names `TimeoutMs` on `[AtlasScenario]` or `[AtlasTheory]` and the value in
  force, says that `World.Until` keeps its own `timeoutTicks` bound whatever `TimeoutMs` says, and
  is reported with the time the scenario ran (about `TimeoutMs`) instead of 1 ms.

## [0.15.1] - 2026-09-30

### Fixed

- Staging one build of a mod while another build with the same `AssemblyVersion` sits next to
  the test assembly (put there by a `ProjectReference`) no longer runs the class against the
  wrong build with nothing said (#170). The engine binds the copy next to the test assembly and
  ignores the staged file. After the mods load, Atlas now compares each staged code mod's dll (a
  bare dll, or the dlls at the root of a folder or zip mod) with the assembly the engine bound,
  by module version id, and fails the boot with an `AtlasSetupException` that names the mod,
  the path it was staged from, the path the engine loaded and both ids. A byte-identical copy at
  another path still boots. Source-only and content-only mods have no dll to compare and are
  exempt.

### Changed

- The staged-build check reports what it did: at each boot it writes one
  `[Atlas] staged mod '<modid>': ...` line per staged mod to stderr, `verified (MVID ...)` or
  `skipped, ...` with the reason. A plain `dotnet test` run hides stderr; pass
  `--logger "console;verbosity=detailed"` or read the TRX output to see it.
- The `ITestPlayer.Client` docs now say what a read does (#173). Every member drains the
  player's dummy connection and keeps only the highlight, particle, mod-channel and chat packets
  Atlas decodes, dropping the rest, so a position a raw reader saved before any read goes stale;
  a recipe shows how to keep a raw peek next to `player.Client`. Reads return everything since
  the join or the last `Clear`, and `Clear` empties the buffer too. `ITestPlayer.ExecuteCommand`
  is documented to return a command's final result, never `Deferred`, and lists which commands
  put a downgraded test player back on the highest-privilege role.
- The README notes that `dotnet tool update` refuses to go down from a release candidate: to
  go back to a stable CLI, uninstall it and install the stable.

## [0.15.0] - 2026-09-24

### Added

- `ITestPlayer.ExecuteCommand(command)` runs a server command with the joined player as the
  caller: its real role and privileges, its position and its entity. `IWorldSession.ExecuteCommand`
  runs as the console, which a `RequiresPlayer` precondition refuses, so suites had been building
  that caller by hand. Unlike `Say`, it skips the chat and network round trip and returns the
  `CommandResult`, with the same `Deferred` handling as the console path.
- `IClientObservations.Chat()` returns every chat line the server sent a test player with its
  `EnumChatType` and group id (`ReceivedChatLine`), so a test can tell a join/leave notice from a
  player message without reading the connection by reflection. `ChatLines()` stays, as the text
  of those lines.
- When strict boot diagnostics fail because a dependency dll listed in `[assembly: AtlasMods(...)]`
  was loaded as a mod of its own (the engine's "declared as code mod" error), the failure message
  now says so and points to the wiki's Mod Staging page: stage the dll next to the mod instead.

### Changed

- `ITestPlayer` and `IClientObservations` each gain a member (`ExecuteCommand`, `Chat`). A class
  of your own that implements either interface has to add it.

### Fixed

- `IWorldSession.Ticks` and `IWorldSession.Until`: a game thread abandoned by a previous host's
  bounded shutdown could keep delivering ticks to the next host, inflating its tick count,
  completing `Ticks(n)` early, or evaluating an `Until` predicate off the game thread. Ticks from
  any thread other than the one that owns the host are now ignored.

## [0.14.1] - 2026-09-23

### Added

- `Pixnop.Atlas.XUnit` now brings `xunit.assert`, so `Assert` compiles in a test project that
  references Atlas without the `xunit` package. On 0.14.0 such a project failed with
  `CS0103: The name 'Assert' does not exist in the current context`. If you use the
  source-only `xunit.assert.source` package, the compiled `Assert` types now come in as well
  and the build fails with `CS0121` errors and `CS0436` warnings; keep the source build with
  `<PackageReference Include="xunit.assert" Version="2.9.3" ExcludeAssets="compile;runtime" />`.
- A `net10.0` project that references xUnit v3 (any `xunit.v3.*` package, directly or through
  another package) now fails the build with `ATLAS001`, which says Atlas runs on xUnit v2 and
  lists the v3 packages it found. The same project used to fail with `CS0433` (`FactAttribute`
  defined in both xUnit versions), and nothing in that message pointed at the cause. The
  `xunit3` template targets `net8.0` by default, so there the `NU1202` below shows up first.

### Fixed

- On a test project that did not target `net10.0`, the package installed without a warning
  but also without `Pixnop.Atlas` and `Pixnop.Atlas.Bridge`, and the build then failed with
  `CS0246: The type or namespace name 'Atlas' could not be found`. The package's MSBuild
  targets sat at the root of `build/` and `buildTransitive/`, which NuGet reads as "any
  framework", while its dependencies are declared for `net10.0` only. The targets now live
  under `net10.0` folders and restore stops up front with `NU1202`, naming `net10.0`. The
  test project needs `net10.0` even when the mod itself targets `net8.0` for Vintage Story
  1.21.
- The README Quickstart did not compile when copied as written: its project file had no
  `<ImplicitUsings>` and its scenario used `Task` without `using System.Threading.Tasks;`
  (`CS0246`). It now shows the project file `dotnet new xunit` creates plus the two entries
  Atlas needs (the package reference and the `VintagestoryAPI` reference), and CI builds and
  runs it against the freshly packed packages on every pull request to `main`.
- The install instructions (README Quickstart, NuGet page, wiki Getting Started) now give the
  steps that were missing, each with what goes wrong without it. Start from
  `dotnet new xunit -n MyMod.Tests`, which is xUnit v2 (2.9.3 or newer; an older `xunit` pin,
  such as an older SDK template's, fails restore with `NU1107`). Pass `-n`, or the project
  takes the folder's name, and a project named after a package it references (`Xunit`,
  `Pixnop.Atlas`, `Pixnop.Atlas.XUnit`) fails restore with `NU1108: Cycle detected`. Keep
  Atlas in its own test project rather than the mod's: added to a `net10.0` mod's own project
  file it now compiles, but `dotnet test` finds nothing to run. Reference the mod from the
  tests, never the other way round (`MSB4006`, a circular dependency). The wiki's
  Troubleshooting page has an entry for each of these errors.
- `IWorldSession.Until` could call its predicate twice on the tick where it turned true exactly
  at its timeout: a predicate with side effects saw an extra call, and one that threw on that
  call faulted a wait that had already succeeded.
- `IWorldSession.Until` could call its predicate twice, or corrupt its list of pending waits,
  when a game thread left over from a previous host's shutdown still delivered ticks. It
  showed up as an occasional failure in Atlas's own E2E runs.

## [0.14.0] - 2026-09-23

### Added

- `IWorldSession.BootDiagnostics`, a read-only list of every engine log entry at `Warning` level
  or above recorded since the start of the boot (a malformed asset, a wrong-typed property, a
  recipe ingredient that does not resolve, a mod's own startup warning), each entry carrying its
  level, source and, when the message names one, the asset it is about (from a Discord report: a
  mod author's "does it boot clean" check could only ever be "does it boot at all", since a
  failed asset load reached `server-main.log` and nowhere else); the engine's "Server overloaded"
  tick warning is left out, since it only reflects machine load. Opt into
  `[AtlasWorld(StrictBootDiagnostics = true)]` to fail the class's boot outright, with every
  offending entry named, instead of reading the list; off by default, so an existing suite's boot
  behavior is unchanged.
- `IWorldSession.MeasureTicks(count)`: runs a window of ticks while measuring what the game
  thread did, and returns a `TickMeasurement` (pass count, per-pass busy-time statistics -
  min/median/p95/max, excluding the engine's own pacing sleep - total wall time and game-thread
  allocated bytes). Answers a recurring field request (a mod author profiling code paths
  through a live Atlas host) as a supported, honestly documented feature rather than an
  unsupported side effect: the XML docs and docs/specs/2026-09-23-tick-timing.md say plainly
  what it measures, what it cannot see (it cannot attribute cost to a specific mod, method or
  line), and how noisy it is on real hardware. `Ticks`/`Until` pacing is unchanged.
- `IWorldSession.BootDiagnostics`' `BootDiagnosticEntry.SourceHint`: the `"[name] "`-shaped prefix
  a message started with, kept when `Source` could not be verified against a real mod. When
  `Source` reads `"unknown"`, `SourceHint` still reaches the rendered message:
  `AtlasBootDiagnosticsException` (and anywhere else Atlas renders a `BootDiagnosticEntry` for a
  human) prints `Source` as `"unknown, hint {SourceHint}"` in that case (e.g. `Error [unknown,
  hint MyMod.Shared.dll] ...`).
- `[AtlasAllowBootDiagnostic(messagePattern, Level = ..., Source = ...)]` (`Atlas.XUnit`,
  assembly or class, stackable): lets `[AtlasWorld(StrictBootDiagnostics = true)]` ignore a
  specific, deliberate entry (a mod's own by-design warning, say) instead of being all-or-nothing.
  A matched entry still shows up in `BootDiagnostics`; only the strict check ignores it.
  `Level` accepts `Warning`, `Error` or `Fatal` by name, matched case-insensitively (`"warning"`
  works, not only `"Warning"`), but only against those member names: a numeric string, even one
  that lands on a real member (like `"8"` for `Error`), a comma-separated list, and a level below
  `Warning` all fail fast, and the exception names the attribute, the rejected value, the class or
  assembly the rule is declared on, and the three accepted values. The check still runs only for a
  class with strict mode on.
- `AtlasWorldAttribute.ExcludeAssemblyMods`: boots a class without the assembly-wide
  `[AtlasMods(...)]` set (a vanilla baseline, or a narrower set via the same class's own `Mods`),
  for telling a mod's own boot diagnostics apart from what a clean engine already logs. Off by
  default; an existing suite's mod set is unchanged.

- How `BootDiagnosticEntry.Source` is attributed: Atlas subscribes to every loaded mod's own
  `Mod.Logger` from the start of the boot, so `Source` names a mod only when the entry came
  through that mod's logger, and reads `"unknown"` otherwise (a mod logging through `api.Logger`,
  for example). The one exception is an entry the engine logs while it is still building the mod
  list, before any mod code runs, which is attributed by the mod it names, but only when that name
  matches a mod that ended up in the final loaded list: a container that fails to load entirely (a
  dll whose `ModInfo` never even parses) never reaches that list, so the entry stays `"unknown"`,
  its file name kept as `SourceHint` (there is no mod id to attribute it to). A `"[name] "` prefix
  the message starts with stays available as `SourceHint` whenever `Source` reads `"unknown"` (it
  is `null` once `Source` is verified).
- The cost of recording is documented: one delegate call per `Mod.Logger` call and one lock per
  recorded entry. Boots with and without recording showed no difference beyond run-to-run noise
  on the development machine; no reproducible benchmark is committed.

### Fixed

- A class host whose boot threw (a `StrictBootDiagnostics` failure, or any other boot crash) was
  never disposed or joined: the next scenario class started booting while the failed engine was
  still tearing down, which could surface as an unrelated `NullReferenceException` or a doubled
  log entry on that next boot (issue #8's shutdown hazard). The failed host is now disposed
  before the exception reaches the caller, so the next boot always starts clean.
- `JoinPlayer` could fail intermittently with `InvalidOperationException: Collection was
  modified` from its internal inventory wait. The wait read
  `IPlayerInventoryManager.Inventories`, which copies the engine's unlocked inventory list on
  every call, and since 0.13.0 a throwing predicate faults its wait. The wait now checks the
  list's `Count` through `PlayerInventoryManager.Inventories`, which cannot throw. A scenario's
  own `Until` predicate still faults on any exception.

## [0.13.1] - 2026-09-09

### Fixed

- Every `JoinPlayer` against a recent Stratum server (stable `v1.22.7-stratum.2` and indev)
  failed with "did not finish joining the world within the tick bound", while the same scenarios
  passed on vanilla 1.22.7. Stratum's first-packet gate (`ServerMain.cs`, 2026-08-24) no longer
  creates the `ConnectedClient` on the connection event: it creates it on the first
  `NetworkMessageType.Data` message, and only when that packet is a `ServerQuery` (15) or a
  `LoginTokenQuery` (33). Anything else has its connection shut down with nothing logged.
  `DummyClientConnector` opened the handshake with the identification packet (1), so the join
  was dropped before the server had a chance to look at it and the wait could only time out. The
  connector now sends the login token query first and the identification second, which is the
  order the real client uses on every connection, singleplayer over the same dummy socket
  included (`ClientMain.Connect`). Vanilla answers the query with a `LoginTokenAnswer` (77) that
  `ClientObservations` dequeues and ignores, since it carries none of the four sub-messages that
  class dispatches on, so nothing changes there.

## [0.13.0] - 2026-09-06

### Added

- `samples/`: a README explaining what each of the three sample projects demonstrates, a
  `ConfigScenarios` scenario asserting the same command from a joined test player's chat
  (`Say` plus `Client.ChatLines()`) next to the console-caller version, and an
  `IsolationScenarios` pair showing that two scenarios writing the same block pass in either
  order under `RollbackWorld = true`, with no test orderer. The samples are the runnable
  documentation, and until now they covered neither test players nor world isolation.

- `CONTRIBUTING.md`, a pull request template and a bug report form: build environment, the
  three test commands, branch and commit conventions, the changelog expectation, and the
  release steps including the three places the pinned package version has to be bumped.

- The NuGet packages carry an icon, and their page on nuget.org now reads as a page written for
  nuget.org. The repository README was packed as-is, so its logo, its LICENSE link and its eight
  links into `docs/` and `.github/` all pointed at paths that do not exist there. A short
  `docs/nuget-readme.md` with absolute URLs is packed instead: what Atlas is, requirements, the
  install line, a first scenario, and links back to the README, the wiki, the changelog and the
  Mod DB page.

### Changed

- Breaking: `atlas fixture` and worker mode now need a scenario assembly rebuilt against this
  release's harness. The CLI calls `Atlas.XUnit` by compiled signature instead of locating its
  members by name, and that needs the friend grant only this release's `Atlas.XUnit` carries. An
  assembly built against an older harness prints one line naming the harness version found, the
  version of the tool that met it and what the runtime threw, then exits 2: update the tool or
  rebuild the test project. `atlas stage` is unaffected, having called `Atlas` this way since
  0.11.0, the release that introduced it. That one line replaces three different endings for the
  same case: a raw `MissingMethodException` or `TypeLoadException` out of `atlas stage`, exit 1
  out of `atlas fixture`, and, in worker mode, silence, with the `class-summary` events simply
  never arriving. The tool still ships no harness copy of its own, so the assembly's own harness
  version is still the one that runs.

- **The XML documentation shipped in the packages now matches the code it describes.**
  `ScenarioTimeoutException` listed `Ticks` among its throwers, which a fixed tick wait cannot be,
  and said nothing about `TicksWaited` meaning the host's tick count for a watchdog timeout;
  `AtlasSetupException` covered only install, mods and staging, not the declaration errors, the
  calls that cannot proceed or the engine drift that also raise it. `Ticks` and `Until`
  did not document the argument exceptions they throw, nor that `Until` first evaluates its
  predicate on the tick after the call; `Say` deferred its completion guarantee to internal
  remarks a consumer cannot read; `JoinPlayer` documented one of its four `AtlasSetupException`
  causes, neither the `ScenarioTimeoutException` its own inventory wait can raise nor the engine's
  player-name rule; `ExecuteCommand` did not say it has no tick bound of its own.
  `EntitySimulationTicks` pointed at a repo path and `AtlasModsAttribute` at an internal type,
  neither followable from IntelliSense. `WorldOptions` and `DataFileSeed` now say which attribute
  writes them, and `[AtlasScenario]` states the `AtlasScenarioBase` requirement and what a
  watchdog timeout costs the rest of the class. No behavior changed.

- The shipped assemblies report the release version. `AssemblyVersion` and `FileVersion` were
  pinned to `0.1.0.0` in `Directory.Build.props` while only the package version moved with the
  tag, so every dll published since 0.1.0 claimed to be 0.1.0.0 and a consumer inspecting an
  installed `Atlas.dll` could not tell which release it came from. Both now derive from
  `Version`, the one property a release tag overrides.

- `[AtlasScenario]` no longer dates its rollback behavior by internal design stage. The
  mini-dimension coverage, the mod cooperation contract and player-aware rollback all say
  "since 0.8.0", the release they shipped in, instead of "stage 3" and "stage 2", which name
  sections of a spec no consumer has. Documentation only.

- `VsInstall.Locate`'s `AtlasSetupException` now ends with the sentence the CLI has always
  printed: `VINTAGE_STORY must point at a Vintage Story install containing VintagestoryLib.dll
  (current value: '<unset>'); the embedded server cannot boot without it.` That message is the
  first thing a consumer sees when running `dotnet test` with the variable unset or pointing at
  the wrong directory. It had two owners, the engine's and the CLI's, and they had drifted apart;
  the engine's half was the shorter one, and both now read from a single constant.

### Fixed

- An exception thrown by an `Until` predicate now faults that wait, on the tick it was thrown,
  with the predicate's own exception. The tick loop called the predicate unguarded, and the
  bridge registers that loop as an engine tick listener with no error handler, so the exception
  went up into `ServerMain.Process`, which caught and merely logged it: the waiter was neither
  removed nor completed, every later tick threw again at the same place, and the scenario hung
  until its watchdog reported a timeout instead of the real fault. Waiters registered before the
  throwing one were skipped for as long as it repeated. A predicate that dereferences something
  the server just dropped (a kicked player, a despawned entity) is the everyday way to hit this.

## [0.12.1] - 2026-09-04

### Fixed

- `ScratchSweepTests.Scratch_Should_BeDeletedOnHandOff_When_ANestedClassEndsGreen` kept flaking
  on CI after #103 (six `System.TimeoutException` failures across the 1.21.7, 1.22.0, 1.22.2 and
  1.22.7 lanes, the last one at exactly 3 min 30 s with the widened bound). The bound was never
  the cause: `HostRegistry.GetOrCreateAsync` handed a class back a cached host that a later
  `ServerHost` boot had superseded. Every boot calls `BridgeRendezvous.Reset()`, which nulls the
  process-wide `TickFired` event and re-points the engine's statics (`ServerMain.Logger`,
  `ClassRegistry`) at the new server, so a host booted while another is live (every
  direct-`ServerHost` engine test does this) leaves the earlier host pumping but tickless: every
  tick wait on it hangs forever, tick-counted timeouts included, and the rollback capture runs
  outside the scenario watchdog (or, when the engine logs first, it crashes with an NRE attributed
  to the wrong class). The registry only reuses a cached host when the same class asks again
  in-process, which happens in exactly one place: the flaking test's nested run of
  `IsolationActivityScenarios` after `NestedRunnerTests` had run that class nested and left its
  restart replacement live. The three failing TRX timelines share the order `NestedRunnerTests`,
  then only direct-host classes (`WorldSaveTests`, `EntitySimulationTickTests`,
  `ClientObservationTests`), then the flake, and each failure lasted exactly the bound plus
  `RunnerDisposal`'s 30 s idle grace, while passing lanes ran the same test in 11 to 13 s; xunit
  v2 orders test classes randomly per run, hence the intermittency. The registry now disposes and
  reboots a cached host whose boot another host superseded (`ServerHost.IsSuperseded`, the
  rendezvous identity of its own boot), exactly as for an owner change; `SupersededHostTests` pins
  the behavior. No bound changed.

### Changed

- CI uploads the kept scratch directories' `server-main.log` files (the post-mortem artifact the
  issue #83 sweep preserves for red classes) as an artifact when an E2E lane fails; until now they
  stayed on the runner and were lost with it.

## [0.12.0] - 2026-09-04

### Added

- `ITestPlayer.Client`, a client-side assertion surface with no client process (issue #100,
  tier 2, from a consumer mod's field request: its server side drives a thermal overlay through
  `HighlightBlocks(player, slot 7, ...)`, `SpawnParticles(...)` and a protobuf `OverlayPacket`
  on its own mod channel, none of which a server-only harness could observe). The test
  player's dummy connection already receives every packet a real client would; Atlas now
  drains it through the engine's own `DummyTcpNetClient.ReadMessage()` on each read and
  decodes with the engine's own serializer: `Highlights(slot)` (positions and colors of the
  latest highlight packet for the slot, an empty highlight clears it, mirroring the client),
  `Particles()` (the provider rebuilt as a client would, with position, velocity, quantity
  and color lifted for `SimpleParticleProperties`), `Packets<T>(channel)` (mod-channel
  messages resolved through the server's own channel registry and deserialized with the
  game's protobuf-net, `T` matched by full name so the ModLoader's own copy of the mod dll is
  fine), `ChatLines()` and `Clear()`. Records expose the raw packed `Color` plus a decoded
  `Rgba`, because the engine's two renderers read the int differently (highlights:
  `ColorFromRgba`, red in the lowest byte; particles: `ToRgba(a, r, g, b)`, red in bits 16 to
  23, both decompile-verified on 1.21.7/1.22.0/1.22.7). Observations are cleared on a
  `RollbackWorld` restore (same event-bus hook a cooperating mod uses). TCP channels only.
  Full contract, tap point and engine symbol table in docs/specs/2026-07-17-client-observations.md.

- `ITestPlayer.Say(message)` (issue #100): sends a chat line the way a real client's chat
  box does, over the same dummy connection the join sequence uses. First consumer feedback
  on 0.12.0-rc.1's `ITestPlayer.Client` (the same consumer mod): a scenario driving a command through
  `IWorldSession.ExecuteCommand` gets the command's return value, but its synthetic console
  caller carries no player, so any reply the handler routes through the calling player
  (`args.Caller.Player.SendMessage`, or the engine's own status-message echo, which targets
  the same) had nowhere to land - `ChatLines()` stayed empty and the reply path was
  untestable. `Say` runs the exact packet a real client sends
  (`Packet_Client { Id = 4, Chatline }`, decompile-verified byte-identical on
  1.21.7/1.22.3/1.22.7), so the server's real chat/command dispatch runs with the joined
  player behind it and routes replies back through `Client.ChatLines()` like any other
  capture. Waits internally before returning, in two parts: polls the engine's own
  background packet-parsing thread's inbound queue down to zero (a cross-thread race whose
  latency is wall-clock, not tick, bounded - a fixed-tick wait here measured flaky under a
  loaded test run against 1.21.7), then a fixed 2 ticks for the game-thread-only dispatch
  pass, which is genuinely tick-bounded. A caller reading `Client` right after
  `await player.Say(...)` sees the reply with no further wait; full measurement in the
  timing section of docs/specs/2026-07-17-client-observations.md.

### Fixed

- `ScratchSweepTests.Scratch_Should_BeDeletedOnHandOff_When_ANestedClassEndsGreen` (the issue
  #83 sweep E2E added in #85) flaked on CI under runner load with `System.TimeoutException`
  around 2 min 30 s, five times across several VS lanes, always green on rerun and locally.
  Root cause: its nested-runner boot (one real embedded server, the same shape
  `TheoryNestedRunnerTests` already budgets 3 minutes for) was bounded to 2 minutes for no
  stated reason, tighter than that precedent; under CI load the boot was still in flight at 2
  minutes, and `RunnerDisposal`'s own 30 s idle-wait grace before giving up padded the
  observed failure to the reported 2:30. Bounded to 3 minutes to match
  `TheoryNestedRunnerTests`, the smallest change that removes the tight bound without loosening
  a real signal.

- Atlas builds against Vintage Story 1.22.4 through 1.22.7 again (the 1.22.4 API annotated
  the inventory indexer as nullable, which the compile treated as errors: a guarded read in
  `TestPlayer.GiveItem` and null-forgiving reads in the rollback tests). The per-push CI
  matrix gains a 1.22.7 lane (latest stable); 1.22.4 through 1.22.6 join the weekly sweep.
  Caught by an on-demand sweep the day the gap was noticed: all four versions verdicted
  "incompatible (API)" on what turned out to be seven nullability diagnostics.

## [0.11.0] - 2026-07-16

### Added

- `atlas diff --json-tests`: an opt-in flag (implies `--json`) adding a per-test `tests` array
  to the diff's JSON document, one entry per merged test identity with `{test, baseline:
  {outcome, durationMs} | null, candidate: {outcome, durationMs} | null, stdout?}` (issue #94,
  from a differential-CI consumer's evaluation of migrating off their hand-rolled `diff_trx.py`: their
  differential pipeline feeds a markdown job summary and a history dashboard, which need
  outcome, duration and per-test stdout, not just the diff categories the plain `--json`
  payload already carried). The TRX reader now also extracts `Output/StdOut`; duplicate names
  within a report merge worst-outcome-first exactly like the category diff, and the kept
  attempt's stdout survives that merge outright (no fallback to the losing attempt's stdout,
  unlike the failure message). `v` stays `1`: purely additive, and the field is omitted
  entirely (not an empty array) unless the flag is given, so the default `--json` payload is
  unchanged. Full contract in docs/specs/2026-07-14-diff-command.md.

- `atlas stage <path/to/test-output-or-assembly.dll>`: an explicit pre-stage entry point for
  the engine-assembly auto-staging preflight (issue #95, from a differential-CI consumer's field feedback on
  0.10.0's issue #49 mechanism). Auto-staging behaves exactly as documented on a repointed
  `VINTAGE_STORY`: the module initializers re-stage the test-output copy on disk, but when
  engine types were already JITted before any Atlas code ran, THAT run still fails fast (the
  rerun goes green). `run-parity.sh`, a differential-CI consumer's own script, runs each
  install exactly once, so it cannot absorb the fail-then-rerun and kept a per-install rebuild
  instead. `atlas stage` runs the identical decision (same `EngineStaging`/`EngineStager` core
  the module initializers use, zero duplicated logic) explicitly, before anything can bind the
  copy, so a one-shot script now reads `atlas stage out/ && VINTAGE_STORY=... dotnet test
  out/ --no-build` and boots green on the first try. Prints one line per file (pair): staged,
  already identical, or nothing to stage; exits 0 for staged-or-noop, 2 (the CLI's usage/setup
  bucket) for the core's defined failure cases (an unwritable output, an install without its
  pdb, a diverged copy already bound, the Newtonsoft direction refusal). The CLI project does
  not ship its own copy of Atlas.dll (that would shadow a scenario's own copy during `atlas
  run`'s default probing, the exact version hazard `ScenarioAssemblyResolver` exists to avoid):
  it compiles against Atlas.dll (`InternalsVisibleTo`, reference excluded from the packed
  tool's own output and dependencies) and resolves the real bytes from the stage target's own
  directory at run time. That loader deliberately loads by bytes rather than by path, so
  `Assembly.Location` reads empty and Atlas's own module initializer (which runs a redundant
  best-effort staging pass the instant anything in the Atlas module is touched) treats "the
  assembly's own directory" as unresolvable and skips it, leaving this command's explicit call
  as the only one that ever touches the target directory. Never loads VintagestoryAPI.dll or
  VintagestoryLib.dll itself, proven by staging garbage, non-PE bytes cleanly in the E2E suite.

## [0.10.0] - 2026-07-15

### Added

- `atlas diff baseline.trx candidate.trx`: first-class differential comparison of two TRX
  runs (issue #88, 0.10.0 roadmap, from a differential-CI consumer's field pattern: the same suite runs
  against vanilla and against a fork, and the outcome comparison was hand-rolled scripts
  until now). Comparison is keyed by test name exactly as the TRX reports it (theory rows
  carry their arguments in the name, so every row diffs on its own; duplicate names, one per
  rerun attempt, merge worst-outcome-first) and buckets every change into new failures
  (failed in candidate; passed, skipped or absent in baseline), fixed (failed to passed),
  vanished (present to absent), new tests, still failing, and notable duration shifts
  between two passing runs (conservative on purpose: at least 2x AND at least 500 ms apart,
  both directions reported, informational only). The console report is a summary line plus
  compact per-category listings (empty categories print nothing); `--json` replaces it with
  a stable machine shape versioned like the worker protocol (`v: 1` first, additive
  evolution, category keys always present). Exit codes gate differential CI directly: 0 no
  regressions, 1 at least one regression (a new failure or a vanished test, nothing else), 2
  usage or unreadable input. Works on the TRX Atlas writes (`atlas run --parallel --trx`)
  and tolerates any spec-conforming TRX including plain `dotnet test --logger trx`; no
  server, assembly or `VINTAGE_STORY` involved. Full contract in
  docs/specs/2026-07-14-diff-command.md.

- `IWorldSession.EntitySimulationTicks`, a monotonic counter of the embedded server's
  real entity-simulation ticks, so entity-tick-frequency probes can assert exact counts
  instead of ratios (issue #79, from a differential-CI consumer's field report: a counting
  EntityBehavior on spawned straw dummies observed non-constant ratios between
  `World.Ticks(n)` and actual entity ticks, about half on some runs and 100 percent on
  others, forcing the suite onto ratio assertions). The investigation (decompiles of
  1.20.12/1.21.7/1.22.3 plus the Stratum patches, and instrumented live runs on both
  flavors, written up in docs/specs/2026-07-14-tick-contract.md) found the variance was
  never pump pacing: one Atlas tick is one fire of a 1ms game-tick listener, at most one
  per `ServerMain.Process()` pass, and at the engine's default 33.33ms pacing, passes,
  Atlas ticks and entity-simulation ticks (a separate 20ms-stride server system) all run
  1:1 on both vanilla and Stratum. The half-counts were Stratum's distance-band entity
  throttle keyed on the engine's randomized new-player spawn (`spawnRadius`, 50 blocks on
  default playstyles): a probe anchored to world spawn lands at a random 0-55 blocks from
  the anchor player and straddles the fork's 32-block near/mid band boundary run by run
  (measured: 25.5 blocks -> 150/150 ticks, 50.8 blocks -> 75/150). The new counter reads
  the engine's own record of the entity-simulation system's last tick (the public
  `millisecondsSinceStart` stamp of the `ServerSystemEntitySimulation` entry in the
  internal `ServerMain.Systems` array, symbols verified identical on 1.20.12, 1.21.7 and
  1.22.3 and untouched by Stratum), sampled by the pump once per pass, which observes
  every fire exactly once (systems tick at most once per pass and every fire strictly
  advances the stamp). Reads run on the game thread in the same turn as probe reads, so
  `Assert.Equal(counterDelta, probeTicks)` is exact for an unthrottled entity on every
  supported engine, and it holds on Stratum too once the probe is anchored to
  `player.Entity.Pos` instead of world spawn (both proven in E2E on vanilla and the
  fork). On an engine whose tick machinery drifted the counter degrades at boot behind a
  one-time warning and only reading the property throws, with the drifted symbols named.
  The spec also pins, for the first time, what `await World.Ticks(n)` guarantees and does
  not; `Ticks(n)` semantics are deliberately unchanged.

- Engine-assembly auto-staging at launch (issue #49, option 2): a prebuilt test assembly now
  runs against whichever install `VINTAGE_STORY` points at, without a rebuild. The 0.8.0
  preflight fail-fasted on a diverged test-output `VintagestoryAPI.dll`, and cross-VERSION
  mixes never even reached it: the game thread's own JIT loads `VintagestoryLib` against the
  stale copy and kills the whole testhost with a raw `TypeLoadException` (measured: a
  1.22.3-built output pointed at 1.21.7 dies on `ServerMain.PlaySoundAt` with no Atlas frame
  executed). In-process redirection is measurably impossible, not just late:
  `AssemblyLoadContext.Default.LoadFromAssemblyPath(installCopy)` defers to the default
  binder, which prefers the app-path copy for a colliding simple name (measured on .NET 10:
  it returns the test-output assembly). So Atlas now rewrites the test-output copy itself,
  dll AND pdb as a unit, through same-directory temp files and atomic renames, from module
  initializers that run before anything can bind it: Atlas.XUnit's fires at xUnit DISCOVERY
  (instantiating the `[AtlasScenario]` discoverer, measured to precede the first engine-type
  JIT), Atlas's own covers direct `ServerHost` flows, and both stage the assembly's own
  directory too, which is the scenario directory under `atlas run` (where the app base is
  the CLI's own bin, so the CLI needed no change). The boot preflight moved from the game
  thread to `StartAsync`, on a thread that can still surface an error before that JIT, and
  now verifies instead of failing: staging already happened, was a no-op (identical copies,
  the documented rebuild flow, byte-for-byte unchanged behavior), or the boot throws an
  `AtlasSetupException` naming both file identities and the remedies for the genuinely
  impossible cases: a diverged copy already bound because engine types were JITted before
  any Atlas code ran (the output is still re-staged so a plain re-run recovers), an
  unwritable test output, an install shipping no `VintagestoryAPI.pdb`. Field motivation
  from the issue #49 thread: a consumer's differential CI (vanilla and the Stratum fork
  on every push) rebuilt the test assembly once per install under the single-VINTAGE_STORY
  constraint, doubling its CI time; auto-staging removes the per-install rebuild. The staging
  set covers the second game-provided file too, direction-aware: the output's
  `Newtonsoft.Json.dll` (the BUILD-time install's game build) is left alone when it is the
  same-or-newer build than the target's (the measured-green mix: the newer build is a
  superset for the older engine), and an OLDER build, which the newer engine cannot run (it
  binds members its own build added: `JToken.WriteTo(JsonWriter)` on 1.22.3 killed every boot
  in measurement, 90/105 scenarios plus all samples), is refused up front with both file
  versions and the remedies named, plus the same on-disk re-stage, because the VSTest host
  binds that assembly at process start, before any trigger could ever swap it in-process. So
  the supported prebuilt pattern is: build against the newest engine you target, run
  everywhere older; the full engine E2E suite built once on 1.22.3 runs 105/105 on 1.21.7 AND
  1.20.12 without a rebuild, and the per-push `prebuilt-cross-install` CI lane proves the
  samples crossing 1.22.3 -> 1.21.7 -> 1.21.7 (idempotence) -> 1.22.3 from one build, with
  byte-identity asserts on the staged copy. The pure decision core (`EngineStaging`) and the
  thin IO/reflection shell (`EngineStager`) replace `VsInstall.VerifyApiCopyMatchesInstall`;
  `ApiCopySync` keeps the shared identity/compare primitives.

### Fixed

- `EngineCompat` now resolves `EnumClientState.Playing` from the loaded engine by name instead
  of comparing joined clients against the compiled-in value: 1.22 inserted `Admitted` into the
  enum, shifting `Playing` from 3 (1.20.x/1.21.x) to 4, and the C# compiler bakes enum values
  into the referencing assembly's IL exactly like the `GameVersion` consts the shim already
  reads from metadata at run time. A prebuilt Atlas therefore misread the join lifecycle on the
  other engine line: on the first issue #49 cross-install engine run (1.22.3-built suite on
  1.21.7), all 33 join-dependent scenarios timed out in `WaitForPlaying`, comparing that
  engine's `Queued` against Playing, while every join-free scenario passed (72/105). The value
  is boot-validated like every shim member (a fork that renames the state fails fast with the
  symbol and game version named), and the compat source rule gains its corollary: engine enum
  members whose positions shift across supported versions are compile-time constants too, and
  must go through `EngineCompat`. Same-version runs are byte-for-byte unaffected.

- `WorldSession.SpawnEntity` now reaches `Entity.Pos`/`ServerPos` through `EngineCompat`
  instead of direct member access: 1.22 turned both FIELDS into properties
  (`ServerPos => Pos`, one shared instance), so the same source compiles on every supported
  version but the emitted IL binds to exactly one shape, and a prebuilt binary dies with
  `MissingMethodException: get_ServerPos()` on the other engine line (the four failures left
  on the issue #49 cross-install engine run after the enum fix took it from 33 down to 4).
  `EngineCompat.ServerPosOf`/`PosOf` resolve the member shape once per process (property
  preferred, public-field fallback, boot-validated fail-fast with the missing member and game
  version named). `SidedPos`, a property on every supported version, stays the documented
  surface for SPAWNED entities (the one engine-test assert reading `Entity.Pos` moved to it);
  the new accessors exist for the pre-registration window where `SidedPos` is unusable (it
  dereferences `entity.World`, unset until `SpawnEntity`, on pre-1.22 engines).

## [0.9.1] - 2026-07-14

### Fixed

- `JoinPlayer` no longer hands the world back to the scenario while the engine's background
  server-assets build can still be enumerating live game content (issue #84, from
  a differential-CI consumer's field report: a scenario that joined a player and immediately ran a
  2048-SetBlock burst, under a staged source mod that lengthens the build, hit "Collection was
  modified" inside `BuildServerAssetsPacket` on a TyronThreadPool thread, and an unhandled
  pool-thread exception kills the whole testhost process, twice in a row on a 4-core CI
  runner). After the join reaches the Playing state, `JoinPlayer` now waits for the exact
  completion signal the issue #46 dispose-time guard already reads from the other end of the
  host lifecycle (the private `ServerMain.serverAssetsPacket` box: `packet` assigned by
  non-dedicated builds, Atlas's case, or `Length` bumped by dedicated ones), awaited on the
  game-thread tick scheduler so the pump keeps processing while the build finishes, and
  bounded at 1800 ticks (~60 s at the engine's nominal tick pace, mirroring the dispose-side
  bound) with an engine-drift `AtlasSetupException` on expiry. On the supported engines
  (verified by decompile on 1.20.12, 1.21.7 and 1.22.3) the build is queued at boot by
  `ServerMain.Launch()` and `HandleRequestJoin` itself blocks on the same signal, so a
  completed join normally settles the check instantly: the guard costs two cached-reflection
  reads per join and only actually waits when a mod kicked the player mid-join before the
  join's own wait ran (or on engine forks that defer the build to the first join, the field
  report's case). The probe reflection now has a single owner (`ServerAssetsBuildProbe`, its
  pure signal shape in `AssetsBuildSignal`) shared by both guards, and an engine whose signal
  layout drifted degrades exactly like the dispose side: skip the wait behind a one-time
  warning. The faulty enumeration itself is vanilla engine code (reported upstream at
  StratumServer/Stratum#151); Atlas closes the window scenarios could race it from.

- Scratch directories no longer accumulate until they exhaust the temp filesystem (issue
  #83, from a differential-CI consumer's field report: a day of repeated local runs piled up 722
  directories, 1.7 GB, under /tmp/atlas on a 16 GB tmpfs, at which point the ENGINE's own
  disk guard ("Disk space is below 400 megabytes... Will kill server now") failed every
  subsequent boot with a message that never mentions Atlas). The registry now sweeps a
  disposed host's scratch directory (world save, logs, staged mods), but only when nothing
  argues for keeping it: no scenario of the owning class has failed so far, the host did
  not crash, its game thread joined within the teardown bound, and `ATLAS_KEEP_SCRATCH` is
  not set (set it to 1 to keep everything while debugging). Anything red keeps its scratch
  untouched, because server-main.log in there is the documented post-mortem artifact the
  0.9.0 engine-crash fail-fast points users at; an abnormal process death keeps everything
  too (the sweep only runs on orderly teardowns). Multi-host classes sweep per host under
  the same green-so-far rule (a FreshWorld recycle mid-class, a completed RestartWorld
  restart once its save is harvested), the `atlas fixture` harvest path never sweeps (the
  fixture is copied out of the scratch after disposal), and deletion is best-effort by
  design: a short bounded retry covers the engine releasing file handles a beat after
  stop, and a delete that still fails logs one stderr line instead of failing any test.
  Applies to `dotnet test` and the atlas CLI (sequential, worker and parallel modes)
  alike: they share the registry. The keep-or-delete decision and the retry loop live in
  pure cores (ScratchRetention, ScratchCleanup, the AssetsBuildSettle pattern) with unit
  coverage; the E2E regressions run guinea pig classes through the full pipeline and
  assert a green class's scratch is gone after hand-off while a failing class's survives
  with its server-main.log.

## [0.9.0] - 2026-07-13

### Added

- Supported game-version floor lowered from 1.22.0 to 1.21.0, with 1.20.x compatible
  best-effort (issue #15, measured in docs/specs/2026-07-12-pre-122-compat.md). The entire
  compile-level gap below 1.22 is the server exit lifecycle, now owned by one runtime shim
  (`EngineCompat`): it installs the exit-state holder into whichever field the loaded engine
  has (`ServerMain.exitState` on 1.22+, `ServerMain.exit` before), adapts `Stop` between the
  1.22 `Stop(string, EnumExitMode, ...)` and the pre-1.22
  `Stop(string, string = null, EnumLogType = Notification)` shapes, and reads
  `GameVersion.NetworkVersion`/`ShortGameVersion` from the loaded assembly's metadata instead
  of the compile-time constants (which the C# compiler bakes into Atlas's IL, so a prebuilt
  Atlas on an older engine would otherwise have every test-player join kicked by the server's
  network-version check). The shim is boot-validated fail-fast: an engine whose layout
  drifted refuses to boot with an `AtlasSetupException` naming the game version and the
  missing symbol, and 1.19.x or older is rejected up front citing the floor (their boot API
  changes shape beyond what reflection can bridge). On 1.22.x the shim binds the modern
  members directly: zero behavior change, proven by the unchanged E2E suites. Also fixes the
  one measured pre-1.22 runtime difference: server-side entity positions are now read and
  written through `SidedPos`/`ServerPos` (pre-1.22 keeps `Pos` and `ServerPos` as two
  separate instances and only maintains `ServerPos` for headless joins; 1.22 unified them, so
  the fix is a no-op there) in `ITestPlayer.Position`, `TeleportTo`'s dimension check,
  `SpawnEntity` and the player-rollback position capture/restore. Honest matrix: 1.21.7 and
  1.20.12 verified live with the full engine E2E suite plus samples (rebuilt against each
  install's own dlls, the documented flow); 1.21.7 joins the per-push CI matrix, 1.20.12
  stays on the weekly sweep; the prebuilt-NuGet-binary-on-old-engine path is designed for but
  has no CI lane yet; 1.19.x and older stay unsupported.

- `[AtlasTheory]`: the theory-style counterpart to `[AtlasScenario]`. Combine with
  `[InlineData]`, `[MemberData]` or any other xUnit `DataAttribute` and each data row runs as
  its own scenario on the embedded server's game thread, with the row's values in its display
  name and rows passing/failing independently. The per-scenario settings (`FreshWorld`,
  `RollbackWorld`, `RestartWorld`, `StrictIsolation`, `TimeoutMs`) mirror `[AtlasScenario]`
  exactly and apply per row (each row is a full scenario of its own, with the same isolation
  mutual exclusions). All of xUnit's own theory behavior is inherited, not
  reimplemented: serializable rows are pre-enumerated at discovery time into one test case each
  (so they appear individually in VS Test Explorer), non-serializable data falls back to
  xUnit's standard runtime-enumerating test case, and a theory with no data fails with xUnit's
  own "No data found for ..." error. Rows run sequentially like every other scenario of a
  class, and `atlas run --parallel` keeps a theory's rows together with their class's worker.

### Changed

- Isolation summaries close the two observability gaps of the Manifold 3c validation
  (issue #71). The per-class summary is now emitted whenever the class ran ANY isolation mode:
  FreshWorld-only classes, previously silent, report their recycle count and measured cost
  ("2 FreshWorld recycle(s) (14.2 s total)"; the recycle is measured in the registry the same
  way restarts are). And the lazy first capture of a rollback class is its own line item
  instead of being folded into the rollback count, so N rollback scenarios no longer read as
  N-1 restores: the summary starts with e.g. "1 capture (1.2 s), 3 rollback(s) succeeded
  (0.4 s total)" and the arithmetic is self-explanatory; successful restores now carry their
  measured total too. Consumer-visible in the worker protocol: the `class-summary` event fires
  for FreshWorld-only classes as well and its `summary` string uses the new wording, but the
  event's fields and `v` (still 1) are unchanged, per the additive rules; the worker-protocol
  spec documents the widened emission rule and wording.

- Test players now reach `EnumClientState.Playing` (issue #74). Behavior change: `JoinPlayer`
  completes the engine's own join sequence by sending the real `ClientLoaded`/`PlayerReady`
  packets (26/29) after the inventory wait, so the SERVER runs its own transition instead of
  test players sitting one state short of visible. Joined players are now seen by everything
  that filters on `ConnectedClient.IsPlayingClient` or counts Playing players (Stratum's
  distance-based throttling, `GetPlayersAround`/`NearestPlayer`, playing-count broadcasts),
  and the engine's `PlayerNowPlaying` (and, on 1.22+, `PlayerReady`) events fire exactly as
  for a real client. Observable side effects of the higher fidelity: the join is announced in
  chat, the server streams world updates to the player's inert dummy buffers, natural entity
  spawning considers test players, and test players become valid interaction targets. The
  packets were originally skipped as out of scope, not because of a technical constraint; the
  decompiled 1.20.12/1.21.7/1.22.3 handlers confirmed none exists (every post-transition
  engine path is dummy-socket-safe or `IsSinglePlayerClient`-guarded), so Playing is the
  default with no opt-out. A player kicked by a mod DURING the join keeps today's behavior:
  `JoinPlayer` returns, the player never reaches `Playing`, and the kick is observed via
  `ITestPlayer.IsConnected`. A joined player that stays registered without reaching `Playing`
  now fails fast with an actionable `AtlasSetupException` (engine drift diagnosis).

### Fixed

- World rollback no longer races the engine's chunk thread on the shared savegame database
  connection. Playing test players (see above) keep chunk streaming active between scenarios,
  and the chunk thread's single-row reads (`ServerSystemSupplyChunks.TryLoadMapChunk` and
  friends) take no lock at all: the connection's `transactionLock` only serializes transaction
  blocks against each other, so a rollback transaction from the game thread made those reads
  throw mid-flight on 1.22.x ("Execute requires the command to have a transaction object when
  the connection ... is in a pending local transaction"), which the engine escalates to a full
  server shutdown; under CPU contention (4-core CI runners) this was deterministic. Capture
  reads and the restore's database phase now run inside the engine's own suspend window
  (`ServerMain.Suspend(true)`, the exact convention the engine's autosave uses for main-thread
  database access: it pauses every server thread and waits for each acknowledgment), with a
  guaranteed resume; a suspend that cannot be acquired in time degrades the rollback
  fail-closed to a full host recycle. `Suspend` is public and identical on 1.20.12, 1.21.7 and
  1.22.3, so the fix needs no new reflection and protects the pre-1.22 database layer too
  (same shared connection, different timing).

- The game-thread pump now notices an ENGINE-initiated shutdown and fails fast. When the
  engine stops itself (its reaction to an unhandled exception in one of its server threads:
  "Caught unhandled exception in thread '...'", stop reason "Exception during Process"),
  `ServerMain.Process()` becomes a silent sleep loop, and the pump previously spun on it
  forever: any engine crash became a job-timeout hang instead of a red test. The pump now
  watches the engine's public `stopped` flag (set first thing by every `Stop` since at least
  1.20.12), and a stop Atlas did not request is recorded as a host crash: pending tick waiters
  are faulted with the real cause, the scenario fails promptly with a `ServerCrashedException`
  whose message points at the server logs (the engine keeps the stop reason and the failing
  thread's stack only there), and teardown proceeds. Atlas's own stop paths are unaffected:
  they cancel the pump before ever calling the engine's `Stop`.

## [0.8.0] - 2026-07-11

### Added

- Isolation summaries and restart costs beyond stderr (issue #66, from the Manifold 0.7.0
  dogfooding). RestartWorld's cost is no longer invisible: the restart (shutdown + harvest +
  boot) is measured in the registry, attached to the requesting scenario's own test output
  ("[Atlas] world restarted: ... (cost 7.1 s, paid outside the scenario's reported
  duration).", the same channel degrade reports use, so it lands in the IDE test explorer,
  the TRX per-test output and `atlas run`), and accumulated into the per-class isolation
  summary ("2 restart(s) (14.1 s total)"); degraded rollbacks get the same treatment, their
  summary breakdown now carrying the total fallback-recycle cost. The per-class summaries
  themselves now travel beyond stderr: worker mode emits a new additive `class-summary`
  protocol event (documented in the worker-protocol spec; `v` stays 1) between the class's
  last test event and its class-end, fed by a reflection-installed harness sink plus a
  graceful final-host shutdown before the stream closes; `atlas run --parallel` prints each
  observed summary live, repeats them under an "Isolation summaries:" section in its final
  summary, and stores them as the aggregated TRX's run-level output
  (ResultSummary/Output/StdOut). Plain `dotnet test` and `atlas run` keep their stderr line
  unchanged.

- Mini-dimension support and mod-cooperation hooks for world rollback (issue #48, stage 3 of
  the snapshot/rollback design). Rollback now covers EVERY dimension: capture records loaded
  chunk columns as (X, Z, Dimension) triples (the database rows were dimension-keyed all
  along), marks loaded mini-dimension chunks dirty before the forced save so the engine's
  dimension-aware reload always finds complete columns, discards non-zero-dimension columns
  through the engine's own per-chunk unload helper (never persisting, and never firing
  column-unloaded events the engine itself does not emit for mini-dimensions), and reloads
  them via the public `LoadChunkColumnForDimension` with a dimension-aware completion check.
  Boot-time pregenerated mini-dimensions no longer disqualify rollback (the issue #48
  acceptance bar): the `MiniDimensionChunksLoaded` degrade reason is no longer produced (the
  enum member is kept, like `PlayersJoined` in stage 2, so recorded summaries and logs keep
  their meaning). New mod-cooperation contract for mods whose in-memory state is keyed to
  SaveGame data (registries, allocators, generated-marker stores): Atlas pushes two engine
  event-bus events synchronously on the game thread, `atlas:rollback:captured` (once per
  capture, after the snapshot is in memory) and `atlas:rollback:restored` (every restore,
  after the database and SaveGame globals are restored and BEFORE any chunk column reloads,
  so chunk-loaded handlers and ticks never observe desynced mod state), with versioned
  `TreeAttribute` payloads (`version` = 1, `generation`, `restoreCount`). The event name plus
  payload shape is the whole contract: cooperating mods reference only VintagestoryAPI and
  rebuild their state from `api.WorldManager.SaveGame` exactly as at boot; the listener is
  inert outside Atlas runs. A throwing handler degrades the rollback fail-closed under the
  new `ModHookFailed` reason ("mod rollback hook failed") and fails the scenario under
  `StrictIsolation`. Mods that cooperate through neither lifecycle events nor the hook remain
  a documented hard boundary (use `FreshWorld`); no unsound detection heuristics were added.
  Also ships the restore-cost instrumentation the spec asked for: every restore logs one
  stderr line with the measured duration and the dirty-columns-at-restore ratio (the numbers
  that would justify the deliberately deferred dirty-column filtering optimization).

- Player-aware world rollback (issue #47, stage 2 of the snapshot/rollback design):
  `[AtlasScenario(RollbackWorld = true)]` now works on classes with joined test players. The
  snapshot captures, per joined player, the playerdata blob the forced save wrote (restored
  verbatim into the database) plus the live state a reset needs; a rollback resets the live,
  still-connected player in place: position, watched attributes (health, saturation, custom mod
  trees, merged key-by-key so behaviors that cached sub-tree references keep working),
  inventories (the swapped-inventories duplicate-items case), world player data (game mode,
  move speed, picking range, spawn, hotbar slot, deaths) and per-player moddata. Players that
  joined AFTER the snapshot was captured are removed by the rollback, so the world returns
  exactly to its captured population; their engine-side identity caches and playerdata rows are
  purged and their joined-name claims released, so the same name can rejoin as a brand-new
  player (the rollback waits for the release, so an immediate rejoin never hits the
  duplicate-name guard). Restore ordering is player-safe by construction: post-capture players
  are removed while the world is still live, the database is restored before the in-memory
  unload (so any player-adjacent column the engine re-requests already reads snapshot bytes),
  and live players are reset in the same game-thread turn as the unload, before a single tick
  is pumped. The stage 1 guards are gone: capture no longer refuses joined players, and the
  players-joined setup error in the rollback path is removed (the `PlayersJoined` degrade
  reason is kept so already-recorded summaries and logs keep their meaning, but it is no longer
  produced); rollbacks on player-hosting classes count as plain successes in the per-class
  isolation summary. Not reset, documented boundary: a player's animation/interaction state
  (test players are headless) and the host-scoped privileges/role data, which is not world
  state. `RestartWorld` still rejects joined players: their connections die with the host.

## [0.7.0] - 2026-07-11

### Added

- `[AtlasScenario(RestartWorld = true)]`: restart-same-world isolation (issue #54), completing
  the isolation trilogy: `FreshWorld = true` recycles the host for a brand-new world (strongest
  isolation, one full boot); `RollbackWorld = true` restores the same host's world snapshot
  without a reboot (fastest, no restart); `RestartWorld = true` restarts the server for real
  and carries the world over, for scenarios asserting on what actually persists. Before the
  scenario runs, the class host is shut down gracefully (the engine's shutdown persists the
  world save), the save is harvested, and a replacement host boots against it in a fresh
  scratch directory (the harvested file is deleted once the replacement is up). The scenario
  then runs on a genuinely restarted server whose world survived a real save/load round trip,
  so persistence scenarios (SaveGame moddata, manifests, whatever a mod writes for reload) are
  finally writable. Costs one full boot, same as `FreshWorld`: the boot IS the round trip under
  test. Semantics: the three world flags are mutually exclusive (any combination is a setup
  error resolved before any boot); `StrictIsolation` with `RestartWorld` is a setup error too
  (a restart either works or fails the scenario hard, so there is no silent degrade to be
  strict about); a failed harvest fails the scenario with an `AtlasSetupException` and a
  replacement boot crash surfaces as-is, never a silent fallback; a class-level
  `[AtlasWorld(SaveFile = ...)]` composes naturally, the restart carrying forward the CURRENT
  world state (mutations included), not the original fixture; joined test players do not
  survive a restart (their connections die with the host), so requesting one with players
  joined fails the scenario instead of silently dropping them. The per-class isolation summary
  line now also reports `N restart(s)`.

- `atlas --version` (or `atlas version`): prints the package version (the informational version
  without the `+sha` build metadata) and exits 0; needs no scenario assembly and no VINTAGE_STORY.

- Rollback degrades are now visible in the standard workflow (issue #53). When a
  `[AtlasScenario(RollbackWorld = true)]` request cannot be honored and falls back to a full
  host recycle, the degrade is attached to the scenario's own test output, with the classified
  reason (players joined, mini-dimension chunks loaded, engine drift, or a generic
  capture/restore failure), the one-line failure detail and the measured cost of the fallback
  recycle. That output travels inside the test result, so it shows up in the IDE test explorer,
  in the TRX report's per-test StdOut and under `atlas run` (which now prints non-empty test
  output indented beneath the PASS/FAIL line); the one-line stderr warning remains. Previously
  the stderr line was the only signal, invisible at normal `dotnet test` verbosity, so a suite
  could silently pay full recycles everywhere (e.g. a fixture pregenerating mini-dimensions at
  boot poisoning every rollback) while the author believed rollback was active.

- `[AtlasScenario(RollbackWorld = true, StrictIsolation = true)]`: opt-in strict mode for
  suites that treat the rollback speedup as a contract. A degraded rollback FAILS the scenario
  with an `AtlasIsolationException` carrying the degrade reason instead of silently recycling.
  The host is still recycled before the failure surfaces, so later scenarios of the class keep
  running on a clean world: strictness changes visibility, not safety. A genuine server crash
  during the rollback attempt is never re-labelled and keeps surfacing as
  `ServerCrashedException`. Setting `StrictIsolation` without `RollbackWorld` is a setup error
  (only a rollback request can degrade, so there is nothing to be strict about).

- Per-class isolation summary: when a scenario class hands its host off (to the next class, the
  fixture harvest or process exit), Atlas prints one stderr line with the class's isolation
  outcomes, e.g. `[Atlas] isolation summary for MyMod.Tests.MyScenarios: 2 rollback(s)
  succeeded, 1 degraded to a full host recycle (mini-dimension chunks loaded x1), 0 FreshWorld
  recycle(s).` Classes that never requested rollback isolation stay silent. This is the honest
  place to see the isolation cost, which per-test durations hide (the restore or recycle happens
  outside the timed test body).

- `atlas fixture <Scenarios.dll> --scenario <substring> --out <fixture.vcdbs> [--force]`: builds
  the prebuilt world save that `[AtlasWorld(SaveFile = "fixtures/myworld.vcdbs")]` boots against,
  turning what used to be folklore (run a builder scenario, then harvest the save its graceful
  teardown wrote from the host's scratch data path) into a first-class command. The builder is an
  ordinary `[AtlasScenario]` whose side effect is building the world (place blocks, run commands,
  seed data): `--scenario` must select exactly ONE scenario by display-name substring (zero or
  several matches is a usage error listing the candidates, exit 2), the run uses the same
  in-process mechanics as `atlas run --filter`, and after the scenario passes and the host tears
  down gracefully the persisted save is copied to `--out` (parent directories created; an
  existing file is only overwritten with `--force`). A failing builder writes nothing and exits 1,
  so a broken builder can never silently produce a half-built fixture.

- `IWorldSession.PlaceSchematic(path, origin)`, plus an `EnumReplaceMode` overload: loads a
  block schematic (`.json`, e.g. a worldedit export) and places it with its minimum X/Y/Z
  corner at the given position, returning the placed block count. This makes "how do I load a
  prebuilt structure in a test" first-class next to the world-fixtures story:
  `[AtlasWorld(SaveFile = ...)]` loads a whole prebuilt world, `PlaceSchematic` stamps a single
  prebuilt structure into the running one. Paths resolve like every other fixture path
  (absolute, or relative to the test assembly's directory), a missing or malformed file fails
  with `AtlasSetupException` carrying the resolved path and the engine's error, and placement
  mirrors the engine's worldedit import: blocks, decors, block entities (with their saved
  data) and any entities stored in the schematic.

- Fail-fast preflight for a stale test-output `VintagestoryAPI.dll` copy (issue #49, option 1):
  before the embedded server boots, Atlas compares the test output's copy byte-for-byte
  (size + SHA-256) against the `VINTAGE_STORY` install's copy and fails with a clear
  `AtlasSetupException` naming both files (size, short hash, assembly version) and both remedies
  (rebuild against the target install, or copy the install's dll AND pdb over the local ones).
  This is the multi-install trap of differential runs: repointing `VINTAGE_STORY` at a different
  install without rebuilding loads the target's `VintagestoryLib` against the stale local
  `VintagestoryAPI` and dies deep into boot with a cryptic `MissingFieldException`. A version
  check would not catch it (forks rebuild the API at the same assembly version), so the
  comparison is content-based. Consumers that do not copy the dll (`Private=false`) are
  unaffected: the check skips silently when no local copy exists.

### Fixed

- In-process `AssemblyRunner` disposal race (issue #59): everywhere Atlas drives xunit's
  `AssemblyRunner` in-process (`atlas run`, the worker mode and the engine's own nested-runner
  E2E test), disposal now waits (bounded, 30 s) for the runner to report `Idle` plus a short
  grace, and LEAKS the runner instead of disposing it if it never idles. xunit.runner.utility
  2.x disposes the runner's completion events while its worker thread can still be heading into
  its final `WaitOne()` (AssemblyRunner.cs:263); the worker then dies with an unhandled
  `ObjectDisposedException` on a pool thread, which kills the whole process. That is how one
  flaky nested run sank an entire green CI leg: a leaked event in a finishing process is
  harmless, a disposed-while-awaited event is a process kill.

## [0.6.0] - 2026-07-07

### Added

- World rollback (issue #2, stage 1): `[AtlasScenario(RollbackWorld = true)]` restores the class
  host's world to its snapshot before the scenario runs, in the same lifecycle slot where
  `FreshWorld = true` recycles the whole host today, but without rebooting the server (measured
  at roughly 25x faster than a recycle on the baseline superflat world). The snapshot is
  captured lazily, once per host, at the class's first rollback-enabled scenario, so classes
  that never opt in pay nothing. A rollback restores blocks, block entities, chunk-stored
  entities, chunk moddata, savegame data and the calendar (dimension 0); it does NOT restore mod
  in-memory state that ignores chunk/entity lifecycle events, nor in-memory map chunk state
  (height maps, map moddata). Fail closed: if capture or restore fails for any reason (including
  engine internals drifting in a future game version), Atlas logs a one-line warning to stderr
  and falls back to the full host recycle, so the scenario still gets its clean world. Guard
  rails: requesting a rollback on a class that has joined test players fails the scenario with
  `AtlasSetupException` (player state would not be rolled back; players + rollback is a later
  stage), and combining `RollbackWorld` with `FreshWorld` is a setup error.

- `atlas run --worker`: worker execution mode for the CLI, stage 1 of the multi-process
  parallelization design (issue #1). `--worker` runs the assembly exactly like plain `run`
  (one process, sequential, same exit codes) but reports exclusively as line-delimited JSON
  events on stdout: `run-start`, `class-start`, `test-pass`/`test-fail`/`test-skip`,
  `class-end`, `error`, `run-end`, every line versioned with `v: 1`. All human and engine
  chatter (the embedded server logs to the console) is rerouted to stderr, and a fail-safe
  guarantees the stream always ends with a well-formed `run-end` even when the run crashes.
  `--classes <A,B>` (worker mode only; a usage error without `--worker`) restricts the run to
  the given scenario classes by exact fully qualified name, and `--list --worker` emits one
  `discovered` event per scenario without booting anything: together they are the seam the
  stage 2 orchestrator (`--parallel N`) will drive. The protocol contract is documented in
  docs/specs/2026-07-06-worker-protocol.md.

- `atlas run --parallel [N]`: multi-process orchestration over the assembly's scenario classes,
  stage 2 of the parallelization design (issue #1). The orchestrator discovers the classes
  without booting anything, then drains a greedy per-class queue with N worker subprocesses
  (each one `atlas run <dll> --worker --classes <class>`: one live server per worker, one class
  per dispatch, workers pull the next class as they free up). N defaults to
  min(max(1, cores / 2), class count). Results stream back over the stage 1 JSONL protocol and
  print live per test; the final summary adds per-class wall clocks and the speedup versus the
  sum of class times (what running them back to back would have cost). A worker that dies
  without a well-formed `run-end`, exits nonzero without a failing scenario, or outlives
  `--worker-timeout <seconds>` (default 600 per class; the whole worker process tree is killed)
  is translated into a synthesized failed class carrying a stderr tail for forensics, and the
  queue keeps draining: a crashed worker can fail its class, never shorten the test list.
  `--trx <path>` writes one aggregated VSTest-style TRX report covering every class, so CI
  artifact upload and TRX tooling keep working without `dotnet test`. `--parallel` is
  incompatible with `--worker` and `--list`; `--worker-timeout` and `--trx` require it.

## [0.5.0] - 2026-07-06

### Added

- `atlas run` CLI facade (issue #3): a `dotnet tool` (package `Pixnop.Atlas.Cli`, command
  `atlas`) that executes the Atlas scenarios of a compiled test assembly without VSTest,
  through the same in-process xunit runner the engine's own nested E2E tests use. One process,
  sequential, embedded server booted exactly as under `dotnet test`. `atlas run
  path/to/Scenarios.dll` streams per-scenario PASS/FAIL lines with durations and a summary,
  and exits non-zero on any failure (an empty run counts as a failure, so a typo'd filter
  cannot go green in CI); `--filter <substring>` selects scenarios by display name (ordinal,
  case-insensitive); `--list` prints the discovered scenarios without booting anything.
  `VINTAGE_STORY` is validated up front with the same check as the engine's boot, so a missing
  install fails fast at the CLI boundary. Building block for future multi-process
  parallelization (issue #1).

- Prebuilt world saves: `[AtlasWorld(SaveFile = "fixtures/myworld.vcdbs")]` (or
  `WorldOptions.SaveFile`) boots the scenario class against a copy of the given save instead of
  generating a fresh world. Any file name works (the copy is renamed to the engine's pinned save
  name), the fixture itself is never written to, and each test class gets its own pristine copy,
  so tests cannot corrupt the fixture or each other. `Seed`, `WorldType` and `PlayStyle` are
  ignored when a save is supplied; the savegame carries its own world configuration. A missing
  fixture fails the boot with an `AtlasSetupException` naming the path.

- `ITestPlayer.IsConnected`: first-class "was the player dropped by the server" signal. `false`
  once the server has removed the player (kick, ban); test players never leave on their own, so
  a `false` value always means the server ended the connection. Kicks issued from a background
  thread settle a few ticks late (see the zombie-kick fix below), so wait with
  `await world.Until(() => !player.IsConnected)` rather than asserting right after the kick.

### Fixed

- Kicked test players no longer linger as zombies (kick-on-join left the player in
  `AllOnlinePlayers` with `ConnectionState == Admitted`, a still-ticking half-despawned entity,
  and per-tick "Exception thrown while calculating near heat source strength" warnings). Root
  cause: mods that kick from a thread-pool thread (e.g. after an HTTP check inside a PlayerJoin
  handler, a pattern seen in a consumer mod) crash the engine's own teardown -
  `ServerMain.FrameProfiler` is `[ThreadStatic]`, so off the game thread `DespawnEntity` dies on
  a `NullReferenceException` after the PlayerDisconnect event fired but before the client and
  entity registries were cleaned - and the kicking mod's own `catch` usually swallows the crash.
  A real TCP client self-heals because its socket close re-runs the teardown on the game thread;
  Atlas's dummy socket has no close semantics, so Atlas now supplies that second run itself
  (`KickedPlayerCleanup`): when a dropped test player is still registered, the teardown is
  re-run on the game thread, the player's TCP socket slot is released, and the joined-name claim
  is freed so the scenario can rejoin under the same name.

- Missing-pdb preflight: a `VintagestoryAPI.dll` copied into the test output without its
  `VintagestoryAPI.pdb` used to kill every scenario at server boot with an opaque
  `TypeInitializationException` (`NullReferenceException` in `LoggerBase..cctor` - the game's
  logger derives source paths from pdb debug info in its static constructor). The boot now fails
  fast with an `AtlasSetupException` naming the directory and the fix, and `Atlas.E2E.targets`
  additionally warns at build time when the dll lands in the output without its pdb.

- Pre-boot data path seeding: `[AtlasDataFiles(...)]` (assembly- or class-level, repeatable)
  copies fixture files or directory trees into the embedded server's scratch data path before
  `ServerMain` launches, so mods that read their config once in `StartServerSide` via
  `api.LoadModConfig` see the seeded file instead of booting unconfigured. Point a fixture folder
  at a data-path subfolder (`[AtlasDataFiles("fixtures/ModConfig", TargetPath = "ModConfig")]`)
  or lay the fixture tree out like the data path and overlay it onto the root
  (`[AtlasDataFiles("fixtures/serverdata")]`). Assembly-level seeds apply first, then
  class-level, so class-level files win on a name collision; missing sources and target paths
  escaping the data path fail the boot with `AtlasSetupException`. `samples/SampleConfigMod` plus
  `ConfigScenarios` in `samples/Sample.Scenarios` demonstrate the end-to-end pattern.

## [0.4.1] - 2026-07-04

### Fixed

- The embedded server now pins the process current directory to the Vintage Story install at
  boot (issue #32). The engine's mod loader scans mod dlls with Mono.Cecil's default assembly
  resolver, whose search path is the current directory: a test run launched from a directory
  holding no `VintagestoryAPI.dll` copy failed every base-game mod's ModInfo scan, loaded zero
  mod systems, and crashed the boot in `selectPlayStyle`. Atlas resolves consumer mod paths
  against the test assembly's location, never the current directory, so nothing else observes
  the change.

## [0.4.0] - 2026-07-04

### Added

- Concurrent test players (issue #26): `JoinPlayer` can now be called multiple times on the same
  world, one call per distinct player name, and the joined players coexist and act independently
  (own connection, own inventory). Internally, each player rides its own dummy TCP socket: the
  engine's packet loop iterates whatever socket array is installed, so Atlas grows the array by
  one slot per player instead of multiplexing one slot; the single dummy UDP server the engine
  hard-wires every singleplayer-type client to is shared. Joining twice under the same name still
  throws `AtlasSetupException` up front - the server would treat the duplicate as the same
  account reconnecting and kick the first player mid-scenario.

### Changed

- Breaking: `IWorldSession.ExecuteCommand` now returns `Task<CommandResult>` instead of `void`
  (issue #25). `CommandResult` carries `Ok`, the localization-resolved `Message`, and the
  engine's raw `TextCommandResult` as an escape hatch. Commands run as the engine's own console
  caller (admin role, every privilege); deferred (async-parsing) commands are followed to their
  final result; an unknown command completes with `Ok = false` instead of throwing, so scenarios
  can assert on intentional failures. Scenarios that drove a fixture mod through commands no
  longer need the SaveGame side channel to read outcomes, and a slashless command now throws
  `ArgumentException` instead of being silently misparsed by the engine's dispatch.

## [0.3.0] - 2026-07-04

### Added

- Headless test players (issue #4, single-player-slot scope): `IWorldSession.JoinPlayer(name)`
  joins a real, world-present `EntityPlayer` over the same in-memory dummy-network mechanism the
  game's own singleplayer client uses, bypassing auth the same way singleplayer does. Returns
  `ITestPlayer`: `Entity`/`Player` escape hatches, `Position`, `Stats`, `GiveItem(code, quantity)`
  (into the active hotbar slot, with quantity and stack-size validation), and `TeleportTo(pos)`
  (dimension-aware; completes only once the engine's chunk-load-dependent teleport has actually
  applied, via the engine's own teleport callback). A rejected or timed-out join surfaces as an
  actionable `AtlasSetupException` (naming the join step and likely causes) and releases the
  player slot for a retry. A second `JoinPlayer` on the same world throws `AtlasSetupException`
  naming the remedies (`FreshWorld = true`, or join once and share the player): the dummy-network
  mechanism claims a single, fixed-size socket slot on the embedded server; concurrent multiple
  test players needs its own spike to multiplex several dummy connections into that slot.
- `IEntityStats` + `IWorldSession.StatsOf(entity)`: read-only `Health`, `MaxHealth`, `Saturation`,
  and a generic typed `Attribute<T>(path)` reader over an entity's watched-attribute tree, for any
  entity (not just players).

### Fixed

- (Internal, discovered while adding `JoinPlayer`) A headless test player's dummy UDP connection
  never sends real UDP traffic, which the engine's own delayed UDP-check background task
  interprets as "client never sent UDP" and reacts to accordingly; on a short-lived scenario, that
  reaction could race the scenario's own teardown and crash the test process from a thread Atlas
  does not control. Marking the connection's `ServerDidReceiveUdp` flag once, right after join,
  avoids the reaction entirely.
- The `<AtlasMod>true</AtlasMod>` ProjectReference sugar now stages folder mods correctly.
  `WriteAtlasModManifest` used to always write the tagged reference's bare resolved dll path,
  which only works for mods carrying an assembly-level `ModInfo` attribute; mods discovered via
  a `modinfo.json` copied next to the dll (no assembly attribute - the common csproj layout, and
  Manifold's case) were rejected by the game's ModLoader with a confusing "no ModInfo attribute"
  error even though the dll had a ModSystem. The target now checks for a sibling `modinfo.json`
  next to each tagged reference's resolved output and writes that reference's output directory
  instead of the dll path when found.
- `ModStager.Stage` (and `StageBridge`) now trim trailing directory separators before deriving
  the staged file/folder name. A path with a trailing separator made `Path.GetFileName` return
  an empty string, which silently flattened the source folder's contents straight into the
  staging root instead of nesting them under a mod folder. A path that still yields an empty
  name after trimming now throws `AtlasSetupException` naming the offending path, instead of
  flattening silently.

## [0.2.0] - 2026-07-04

### Added

- Project wiki: the full documentation (getting started, writing scenarios, mod staging,
  architecture, CI recipes, compatibility, troubleshooting, roadmap) now lives on the
  [GitHub wiki](https://github.com/Pixnop/Atlas/wiki). The in-repo `docs/wiki/*.md` files are
  retired to pointer stubs.
- `WorldArea`: a `Cuboidi` paired with the dimension it lives in, with an implicit conversion
  back to `Cuboidi` for call sites that only need the bounds.
- `IWorldSession.EntitiesIn(WorldArea)`: dimension-aware entity query, using the dimension
  carried by the area instead of always querying dimension 0.
- MSBuild staging sugar: a test project can reference its mod-under-test as an ordinary
  `ProjectReference` tagged `<AtlasMod>true</AtlasMod>` instead of hand-writing a relative
  path into `[assembly: AtlasMods(...)]`. `build/Atlas.E2E.targets` (shipped as
  `buildTransitive` by `Pixnop.Atlas.XUnit`) writes the resolved output path of every tagged
  reference into `atlas-mods.generated.txt` next to the test assembly at build time;
  `AttributeMapper` reads it when present and appends its paths after the ones declared via
  attributes.

### Changed

- `BlockPosExtensions.Area(radius)` now returns a `WorldArea` (inheriting the source
  `BlockPos`'s dimension) instead of a bare `Cuboidi`. `IWorldSession.EntitiesIn(Cuboidi)` is
  kept, documented as dimension 0, and implemented as `EntitiesIn(new WorldArea(area, 0))`.

### Fixed

- Staging `AtlasBridge.dll` into the embedded server's mod folder surfaced file system
  failures (locked file, permissions, missing source) as an opaque host crash. The copy now
  rethrows as `AtlasSetupException`, naming the source and destination paths and carrying
  the file system error as the inner exception, so setup failures read as setup failures.
- When `server.Stop()` itself threw during teardown after a game-thread crash, the original
  crash was wrapped in an `AggregateException(original, stopFailure)`, burying the root
  cause. The original exception is now kept as the sole crash (one level deep under
  `ServerCrashedException`, the same shape as every other crash) and the stop failure is
  logged to stderr instead.
- `IWorldSession.SpawnEntity` silently spawned every entity in dimension 0, whatever the
  given `BlockPos`'s dimension: the engine's `EntityPos.SetPos(BlockPos)` does not propagate
  dimension on its own. Entities now spawn in the dimension of the position they are given.

## [0.1.0] - 2026-07-03

### Added

- NuGet packages: `Pixnop.Atlas.Bridge`, `Pixnop.Atlas`, and `Pixnop.Atlas.XUnit`
  (dependency chain Bridge <- Atlas <- Atlas.XUnit). `Pixnop.Atlas.XUnit` ships
  `build/Atlas.E2E.targets` as a `buildTransitive` MSBuild target, so out-of-repo consumers
  get the Newtonsoft.Json shadowing fix and the `VintageStoryPath` environment fallback
  automatically, with no manual relative `<Import>`.

- In-process embedded Vintage Story server engine (`Atlas`): game-thread bootstrap and
  pump, `AssemblyResolve` hooking against a `VINTAGE_STORY` install, scratch data path per
  server instance.
- `Atlas.Bridge`: harness `ModSystem` capturing `ICoreServerAPI` and rendezvousing it with
  the engine across the mod loader's assembly load context.
- Mod staging (`ModStager`): folder, `.zip`, and `.dll` mod paths resolved relative to the
  test assembly output directory, staged alongside `Atlas.Bridge.dll`.
- `GameThreadScheduler`: custom `SynchronizationContext` pinning scenario code and its
  `await` continuations to the game thread.
- `IWorldSession` author-facing API: `Spawn`, `Calendar`, `BlockAt`, `BlockEntityAt<T>`,
  `EntitiesIn` (dimension 0), `SetBlock`, `SpawnEntity`, `ExecuteCommand`, `Ticks`, `Until`,
  and the raw `Api` escape hatch.
- `BlockPosExtensions`: `Offset` and `Area` helpers for building positions and cuboids.
- Exception types: `AtlasSetupException`, `ScenarioTimeoutException`,
  `ServerCrashedException`.
- `Atlas.XUnit` adapter: `[AtlasScenario]`, `[AtlasWorld]`, `[assembly: AtlasMods(...)]`,
  `AtlasScenarioBase`, a custom xUnit test case discoverer/runner/invoker, and an
  off-thread `Watchdog` enforcing `TimeoutMs` independently of xUnit's own timeout path.
- World lifecycle: one server and world per test class fixture, sequential scenario
  execution within a class, `FreshWorld = true` per-scenario opt-out, fixed seed (424242)
  and superflat/creative defaults.
- `samples/SampleMod` and `samples/Sample.Scenarios`: end-to-end sample mod and scenarios
  compiling against `Atlas.XUnit` alone, doubling as living documentation.
- `build/Atlas.E2E.targets`: shared MSBuild fix copying the game's own `Newtonsoft.Json.dll`
  over the test SDK's transitive copy for E2E consumers.
- `Atlas.Pure.Tests`: unit tests of the engine's pure logic (scheduler, ticks, mod staging,
  attribute mapping, watchdog) against a fake pump, no Vintage Story install required.
- `Atlas.Engine.Tests`: E2E smoke tests against a real embedded server.
- CI (`ci.yml`): build and pure-test job on every push/PR, plus an E2E job that downloads
  the Vintage Story server and runs the sample scenarios.
- README, wiki documentation (architecture, getting started, writing scenarios), and this
  changelog.
