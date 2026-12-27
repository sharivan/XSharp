# Diagnostic replay of local BK2 recordings

The opt-in runner reads the installed movies, launches one muted XSharp process
per recording, then compares the resulting JSON lines offline. Every replay
uses the existing **partial** savestate importer. Every row declares
`complete=false`, `assisted=false` and a nonempty `unmapped` list. A successful
export shows that the controller consumed all inputs in order. It cannot
register a [verified movie](verified-movies.md).

## Running on Windows

Build the Release hosts in a checkout with the standard sandbox assets. The
sandbox output supplies the X1, X2 and X3 asset packages and native sound
tree. `--content-root` and `--host` can select existing builds. Keep traces
outside Git. They contain the input history and detailed private observations.
Choose a new output directory for each run.

```powershell
dotnet build tests/XSharp.LevelSmoke -c Release
dotnet build XSharp.LevelSandbox -c Release
$movies = 'C:/Program Files/BizHawk/Movies'
$out = Join-Path $env:TEMP ('xsharp-scene-' + [guid]::NewGuid().ToString('N'))
python -B tools/parity/run_movie_scene.py --movies $movies --output $out
```

For one movie, replace `--movies $movies` with `--movie (Join-Path $movies 'Iceless.bk2')`.
The runner starts the existing Windows DX9 host with no console on the
session desktop, where D3D9 can access the display. The host uses a hidden,
nonactivating window. It sends engine errors to stderr and disables error
dialogs for its own process. A private desktop can prevent D3D9 initialization.
The host still needs its normal device and asset initialization. The managed
logic loop calls the existing update and completion phases without drawing,
display pacing, screenshots, or emulator input. XSharp constructs its eight
sound channels with output muted and verifies the mute before and after the
run. The child process receives isolated profile settings. The runner does
not edit the user's configuration.

The managed BK2 decoder selects the game and stage from the embedded core
state. The runner uses original object slots, strict X1 or the corresponding
X2/X3 preset, and native camera bounds for X2. Checkpoint selection reads
X1 `$1F81`, X2 `$1FB4` or X3 `$1FB5`. An interrupted initial load uses
checkpoint zero. The X1 highway package provides only entries 0 and 1.
Its last segment uses entry 1, as in the existing X1 replay tool. The
comparison still reports any difference against the captured checkpoint.
For an explicit level and checkpoint the LevelSmoke host continues to accept
its usual two positional arguments followed by `--trace-movie=<path>` and
`--trace-output=<new.jsonl[.gz]>` and its standard asset options.

Up to 1,200 startup ticks can prepare the standing host before import.
Frame zero is observed immediately after the single BK2 import. There is
no capture stream, later alignment, input offset, movie join, or replacement
of gameplay clocks. Unsupported starts fail the case. A stalled, skipped,
duplicated or changed input also fails. The loop follows the input cursor
through the final completion callback, even when several inputs share
one gameplay counter. The API `MovieSceneTrace.Replay` accepts an already
initialized scripted engine, the original BK2 path and a caller-owned stream.

### X2 checkpoint startup

During READY, X2 USA `$00:98B7` dispatches the small-object pool at
`$00:D008`, advances the camera and checks the banner at `$1CF8`. The
ordinary pass at `$00:98FF` calls `$00:CE73` and runs X before projectiles
and enemies. On X2 stages 1–8 with original object slots, camera placements
keep their enemy reservations pending until X enters simulation. This
prevents enemies from advancing through READY and firing into the arrival
beam. Teleport delay `+$64` controls world contact at `$08:C31D`. It grants
no extra damage immunity in this implementation.

`X2ReadyDefersCameraEnemiesUntilPlayerActivation` checks the queue boundary.
`MovieStartupWaitsForX2TeleportLandingWithoutUsingMovieInput` checks a
camera-local landing. Set `XSHARP_TEST_ROM_X2` to the supported USA image
for `OriginalX2ReadyAndGameplayUseDifferentActorPasses`. These checks cover
startup before import. Exact movie timing still requires comparison after
frame zero.

## Reading the results

`report.json` lists every recording. `compared` means a complete diagnostic
trace met a digest-checked low-WRAM stream. `managed-only` retains the checked
input timeline and actor counts when the raw reference is absent. `failed`
retains the host failure, `missing` indicates absent output, and `invalid`
indicates conflicting or malformed evidence. A failed, missing or invalid
launch gives the batch a nonzero exit code after it has written the report.
A matching manifest alone cannot supply missing native frames. A private
`<stem>.failure.json` stores the full stderr exception stack and the last
4,096 characters of stdout. The aggregate report keeps a short reason.
Keep the detailed failure receipts private since stacks can include local paths.

When the managed decoder accepts the archive, `launches[].movieStart`
records its start type. A digest-matched failure receipt carries the same
field into `movies[]` on an offline recheck. Older hosts and failures
before decoding can omit it. The decoder checks both startup flags against
the archive members. A missing `StartsFromSavestate` flag alone is
inconclusive.

| `movieStart` | Meaning for scene traces |
| --- | --- |
| `CoreState` | An embedded state exists. Stage routing also requires a supported state decoder. |
| `PowerOn` | The BizHawk recording starts at power-on. The host cannot replay reset and title logic into gameplay. |
| `SaveRam` | Save RAM alone supplies no running core state. |
| `InputsOnly` | The recording has no identified starting state. |
| `XSharpSnapshot` | The recording contains an XSharp snapshot. |

Only a supported `CoreState` can select a stage. For example, the
7,600-input X2 power-on recording contributes 7,601 expected states,
zero observed and zero compared. It stays `failed`. The
[X2 reset study](native-code/x2/x2-boot-scheduler.md) covers part of startup.
The [first title demonstration](native-attract-inputs/x2-playback.md)
uses the built-in input reader. Neither establishes the timing of a
player-controlled path from reset into gameplay.

The [coverage inventory](movie-coverage.json) provides retained X1 sources
and pins other available recordings by SHA-256. To include private captures,
repeat `--captures <root>` on either command. Under each root, the reader
looks in a movie stem, raw BK2 SHA-256 or game/stem directory for
`scene.bin` or `scene-memory.bin`, optionally gzip-compressed. For a single
capture, pass its directory containing `metadata.json`. The reference must
start at zero and supply exactly 8,192 bytes per observation. Recheck an
existing batch without starting any host using the following command.

```powershell
python -B tools/parity/compare_movie_scene.py --movies $movies --traces $out --output "$out/recheck.json"
```

Each metric counts equal, different and unavailable observations separately.
Counts include frame zero. Positions, velocity, health and camera coordinates
use signed 16.16 integers, positive Y downward. The player speed comparison
uses stored controller velocity. Physical velocity is retained separately.
A cleared player slot supplies no player match. Controller families only
cover reviewed locomotion states. Image and timer observations cover the
reviewed pose selectors. Atlas ticks and native countdowns can differ.
`motionCameraHealthRng` combines position, controller velocity, camera
position, health and RNG only. The reader also checks the recorded controller
keys independently against the BK2 log.

## Additional global comparisons

The host samples `other.globals` from the live engine and session. It does
not query the original savestate for these observations. Frame zero follows
the partial import, which seeds some clocks and inventory values. An initial
match can therefore reflect initialization alone. The reader scores every
later sample without applying any frame shifts or corrections. Missing
observations remain unavailable, including when rechecking older traces.

| Metric | X1 | X2 | X3 |
| --- | --- | --- | --- |
| `logicCounter` | `$0B9C` | `$09CC` | `$09CC` |
| `taskCounter` | — | — | `$09CB` |
| `brightness` | `$B3` | `$B4` | `$B4` |
| `readyRemaining` slot | `$1CE8` | `$1CF8` | `$1CF8` |
| `resourceKey` | `$1F08..0A` | — | — |
| `lives` | `$1F80` | `$1FB3` | `$1FB4` |
| `healthCapacity` | `$1F9A` | `$1FD1` | `$1FD2` |
| `heartTankCount` | `$1F9C` | `$1FD3` | `$1FD4` |
| `armorMask` | `$1F99` | `$1FD0` | `$1FD1` |
| `chipMask` and `rideArmorMask` | — | — | `$1FD7` high and low nibbles |
| `subTanks` start | `$1F83` | `$1FB6` | `$1FB7` |
| `weaponMask` first flag | `$1F88` | `$1FBB` | `$1FBC` |

X2 needs a unique active gameplay clock source in the player layout.
The brightness comparison uses the low four intensity bits on unpaused
managed updates. It excludes forced blank, the presentation delay and
rendered pixels. The READY countdown requires a recognized active HUD
record and reviewed stage task. The X1 object, background and palette
selectors require a matching stage and idle transfer flags.

The life-cycle and pause-open reviews for [X1](native-code/x1/x1-pause-open.md),
[X2](native-code/x2/x2-pause-open.md) and [X3](native-code/x3/x3-pause-open.md)
describe the inventory layout. Capacity uses 16.16. Heart ownership compares
counts only. Armor compares occupied native part bits. Sub-tanks use four
ordered slots with `-1` for unowned. Weapon ownership compares bit 6 of eight
Maverick slots to session membership of their native IDs. X2 and X3
`weaponEnergy` compares reduced fractions in slot order for identical nonempty
ownership with a known managed scale for every owned weapon. It retains
the low fractional byte and excludes first-use flags.

For an active player, `selectedWeaponOffset` covers the buster and eight
Maverick slots at player `+$33`. The finite managed `invincibilityTimer`
is compared with the `+$6B` countdown. This measures a timer only and
leaves damage acceptance and immunity sources unresolved. When the host
reports a native buster controller, `chargeClock`, `chargePhase` and
`chargePaletteTimer` compare `+$57`, `+$58` and `+$5A`. X1 uses a countdown.
X2 and X3 use a counter. Older traces can still supply READY and finite
invincibility observations. All metrics remain partial diagnostics.

## Managed entities

Each managed entity key names a factory slot and generation. Reuse creates
a new key even for a same-class replacement. X and the camera have their
own domains. The remaining registry includes invisible sprites, dormant
placements, logical entities, pending spawns and removals. The census counts
observations rather than distinct actors. The linked coordinate check uses
occupied 64-byte enemy records in X1 `$0E68..$1227`, X2 `$0D18..$10D7` and
X3 `$0D58..$10D7`. A link only records a candidate address. Other pools,
inactive bytes, identity equivalence, actor-specific state, all render
overrides, trigger semantics, and remaining globals still require review.
These diagnostics never compare rendered pixels.

## Focused tests

```powershell
dotnet test XSharp.Tests -c Release --filter FullyQualifiedName~MovieSceneTraceTests
python -B -m unittest discover -s tools/parity -p "test_*movie_scene.py" -v
```

The synthetic tests exercise the real movie cursor and completion observer,
mock host updates and process launches, synthetic low WRAM and compressed
JSON lines. They do not start an emulator or prove live movie parity.
