# Diagnostic replay of local BK2 recordings

The opt-in runner reads the installed movies, launches one muted XSharp process
per recording, then compares the resulting JSON lines offline. Every replay
uses the existing **partial** savestate importer. Every row declares
`complete=false`, `assisted=false` and a nonempty `unmapped` list. A successful
export shows that the controller consumed all inputs in order. It cannot
register a [verified movie](verified-movies.md).

## Original X2 and X3 memory on Linux

On 29 December the 16 savestate recordings produced 44,178 samples including
the initial states. Each sample has 8,192 bytes of low WRAM. BizHawk 2.11
with BSNES v115+ reported no lag after the inputs. Each run logged a Waterbox
hash warning and two X11 BadMatch warnings. Rechecking the core, inputs and
recording-specific evidence gave the following results.

| Scope | Samples | Historic comparison |
| --- | ---: | --- |
| Fourteen X2 and X3 recordings | 31,248 | The complete low WRAM stream for each recording has the expected digest. |
| Basic Movements | 6,843 | The published player trace agrees from input one. The initial state and full WRAM stream have no earlier digest. |
| Sea Canthller | 6,087 | The 6,087 scene rows, 4,418 calls and 15 snapshot records agree with the original references. The new low WRAM stream has no earlier digest. |

Use `tools/parity/linux_wram_reference.py --capture --sea-memory` with a fresh
private `--output`, the local `--movies`, `--emulator`, `--cx4`, `--x2` and
`--x3` paths. Omit `--capture` to check a completed directory offline. The
Sea Canthller observer checks the exit sequence and the player and body
records against the additional memory samples. Keep its files private.
The two [reset runs](x2-opening-entry.md#power-on-reference-on-linux-29-december)
are separate. These checks establish the original observations. Engine state,
rendering, hidden actors and display order still need independent comparisons.

## Running the logical host without a graphics device

Build `XSharp.Tests` in Release with its local resources. Keep that build and
the stage packages unchanged during a batch. For example, in a shell with the
private paths set, run

```sh
python tools/parity/run_packaged_movie_scene.py \
    --movies "$XSHARP_TEST_MOVIES" --output "$PRIVATE/new-traces"
```

Use `--movie` instead of `--movies` for one recording. The runner validates
each input against the inventory and launches an isolated, muted test host
for each supported start. It checks the input hash again at the end.
The host writes one compressed trace from sample zero through the last input.
The parent can compare against `--captures` after all launches have finished.
The optional capture directory and expected fields never enter the replay.
Keep all outputs, including the build manifest, failure receipts and partial
files, outside Git.

An input without an initial stage state gets a failure receipt. It needs a
separate startup path. Passing the logical replay does not exercise the DX9
composition, sound device, or every original field. Review the missing data
and first differences in the private report before changing gameplay.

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

### Single-stage inventory import

For a demo or level-test session the importer reads reserve lives and heart
ownership separately from the HP capacity. A heart can be owned while its
two timed HP increments are still pending. An ordinary capacity follows the
live heart count on subsequent reloads. A different starting capacity keeps
the explicit override. The importer retains the [X1 packed reserve bytes](native-code/x1/x1-sub-tanks.md),
including gaps. X2 and X3 require compact owned slots with at most 14 units
each. Unsupported layouts or out-of-range lives retain the existing partial
import path. This inventory extension does not replace campaign progress.

The high equipment nibble identifies collected sub-tank placements. The
meter order is independent. The importer uses the type, position and subtype
from the matching package’s native item events to suppress an already
collected placement. It leaves unrelated authored coordinates alone. Imported
meter IDs identify slots in this single-stage session. They do not establish
which item was picked up first in another stage. The importer records acquired
armor parts and X3 chips for the current game.

For registered X1 Maverick weapons the importer reads [the eight 8.8 energy words](native-code/x1/x1-pool-f336-01.md)
and the [equipped weapon offset](native-code/x1/x1-pause-open.md). Missing
weapon controllers stay unavailable. Older X1 traces lack the energy values.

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

### Optional X2 player animation diagnostics

Append `--trace-x2-animation` to the Python command to observe the sprite-00
animation script and graphics requests separately from the displayed pose.
The switch only reaches X2 processes. An explicit LevelSmoke invocation
also needs `--original-object-slots`. The observer shares the normal player
weapon controller. It reads successful buster allocations before weapon
dispatch, without changing the selected factories, the renderer, the actor
inventory or the number of simulation updates.

The optional `x2PlayerAnimation` report covers idle starts on the default
graphics page. Unsupported starts keep their ordinary trace and a reason.
The `compared` mode checks the script, flags, timer, image, cached frame
and dispatch against the digest-checked low WRAM. A matching, separately
pinned graphics CSV enables `transferQueue`, including order and every
descriptor's VRAM increment, destination word, source address and byte
count. Without low WRAM, `queue-only` compares those requests alone and
`managed-only` records counts. Repeated display states reuse the latest
script state without adding transfers. An extra dispatch is a difference
even if it would have emitted an empty queue.

These measurements do not certify displayed pixels, graphics completion
times or scene parity. The original `image` and `imageTimer` metrics still
come from the managed presentation. The observer never drives that pose,
executes DMA or feeds a reference clock back into the engine.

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

## Graphics layers

The player and each sprite now carry `draw` when present in a live render
queue. The observer reads the queue once per state, records the group,
layer and zero-based order, and leaves a missing submission null.
The older `layers` list describes simultaneous animations on a single actor.

The player metric `playerObjPriority` and the mapped actor metric
`objPriority` compare bits 4 and 5 of the live attribute at slot +$11.
For X this is $0BB9 in X1 or $09E9 in X2 and X3. The world queues 0 and
1 correspond to OBJ2 and OBJ3. A sprite submitted in the rear pass of
queue 0 reports layer -2 (OBJ0) or -1 (OBJ1), retaining source order.
The original scene preference at +$A2
can differ during a transition. Sibling sort keys describe a separate
ordering within each queue. See [source evidence](cloud-reviews/sprite-priority.md).

Measure X when active and dispatched. For ordinary sprites require a
unique active match, an initialized phase and the native draw request
(+$0E bit 7). Pending, invisible, retired and unsubmitted sprites cannot
contribute an equality. Diagnostics distinguish unavailable visits from
differences and preserve their first frames. Historical clips retain
their original six-field scope. A reviewed timeline can additionally
pin `playerObjPriority` once all states have complete evidence.

The desktop X1 clip report exposes `playerLayers`. X2 reports
`scene.layers` for X and matched objects. The
[five X1 routes](cloud-reviews/x1-port-replay.md) have separate priority
counts for each pool. `actorComparison.sameLayerOrder` records pairs
of matched sprites with equal native priority. Its desktop counterpart
is `SameLayerOrder`. A difference also makes an X2 clip diverge.
The [packing order and X3 examples](cloud-reviews/object-order.md)
describe the six active lists and where to insert the player.
This diagnostic leaves the original tile masks and
per-piece OAM order unmapped. [Full verification](verified-movies.md)
requires an independent plane inventory and a separate digest for the
complete composition at frame zero and every input.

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
| `taskCounter` | `$0B9B` | — | `$09CB` |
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

On X1 the scheduler at `$80:80A1` waits for the NMI signal and increments
`$0B9B` at `$80:80A6` before the task scan. Partial playback seeds this
byte at import. The host counts new scans after transfer and continuation
checks, including READY while the gameplay clock is held. This exposes any
unmodeled stalls. Input-only playback and older traces lack the phase.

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
Maverick slots to session membership of their native IDs. For all three games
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

For the standard constrained X1 camera in [foreground phase 2](native-code/x1/x1-camera-scroll.md),
`requestedBounds` compares the live engine constraints with the requested
origin limits at `$1E5E/$1E60/$1E68/$1E6E`. `bounds` compares the effective
limits at `$1E56/$1E58/$1E5A/$1E5C` with the current vertical follow edges
and horizontal pin. A released horizontal pair uses the engine constraints.
Both metrics use world edges in 16.16 and add the 256 by 224 viewport to
the maximum origin. A missing follow sample leaves the effective limits
unavailable. `x1PreviousScroll` compares `$1E6A/$1E6C` to the previous
camera position, seeded once on import and then saved before movement.

The [X1 buster](native-code/x1/x1-buster-charge.md) also exposes the release
level (`x1ChargePaletteLevel`, `+$5B`), the next palette offset
(`x1ChargePaletteIndex`, `+$82`) and the cue flag (`x1ChargeCue`, `+$87`
bit 6). These values do not measure rendered colors or sound output. The
idle countdown and palette offset survive a release. On the next hold,
the first update resets the countdown and the transition into phase 4
resets the palette offset. The importer retains valid dormant values for
initialized players with an idle level and timer.

For the X1 idle, start, walk, rise and fall handlers, `x1Facing` compares
the applied `+$11` bit 6 with the managed horizontal direction (1 left,
4 right). With the buster selected on both sides, `x1BusterShooting`
compares the firing selector at `+$6F` (zero for firing, `$22` for the
ordinary row) and `x1ChargedBusterActive` compares nonzero charged
ownership at `+$7D`. Ownership can outlast the firing pose. This last
comparison is independent of locomotion and does not identify a projectile
or count normal shots.

## Controller and pose observations

The active dispatcher and the stored player state have separate comparisons.
In the X3 Catfish recording on the way to the heart tank, updates 49 and 50
retain `WALL_SLIDE` while the new kick owns the first two visits. The managed
kick age selects `WALL_JUMP` independently of the reference bytes. Keep the
retained label in `rawStateFamily`, including when it differs.

For X2, `x2Scene` identifies a pose selected by an active capsule or Giga
Crush controller. Followers use the same image and duration. Queuing the
celebration retains the previous wait cell until the next player dispatch.
Reading this field never advances the animation. Comparing the pose identifier
and timer does not verify the composed pixels.

## Managed entities

Each managed entity key names a factory slot and generation. Reuse creates
a new key even for a same-class replacement. X and the camera have their
own domains. The remaining registry includes invisible sprites, dormant
placements, logical entities, pending spawns and removals. Counts refer
to observations across frames.

The comparator rejects duplicate live indices, mismatched declared indices,
references to missing trigger owners, player aliases, reversed generations and
type changes within a generation. The generation may increase by more than
one between observations. These checks establish consistency inside the
managed trace. The native actor census still needs its own identity evidence.

The original `observations` census keeps its camera-event links and historical
64-byte enemy ranges in X1 `$0E68..$1227`, X2 `$0D18..$10D7` and X3
`$0D58..$10D7`. A linked position in that census does not verify identity.

With a verified low-WRAM source, `actorComparison` also checks the address
and dispatcher selector in each reviewed pool at frame zero and after
every input. This includes X3's first enemy slot at `$0D18`. The per-game
profiles in `tools/parity/movie_scene_actors_x*.py` define the ranges and
fields. X2 uses all nine non-player ranges in `X2SceneMemory`. Its optional
enemy dispatcher reports regular and hostile projectile owners separately
from the shared pools. Older traces lack these owners and some controller
fields. Run a new export for those observations.

For each occupied slot, the report records one of five outcomes.

| Outcome | Condition |
| --- | --- |
| `unlinked` | No eligible managed actor claims the address. |
| `ambiguous` | Multiple actors claim it or one actor claims conflicting addresses. |
| `unmappedSelector` | No reviewed managed dispatcher ID is available in the pool. |
| `selectorMismatch` | Managed and native dispatcher IDs differ. |
| `matched` | One eligible actor claims the address with the same dispatcher ID. |

Pending spawns and live actors outside removal are eligible even when
invisible or logical. Links to inactive native records count separately
as `emptyLinked`. No positional search, timeline shift or tolerance is used.
A selector can cover several variants and different generations. Only the
reported fields on matched observations have been compared. A comparison
is `unavailable` when either side lacks an applicable value. Some fields
apply to a single controller phase, so field totals can differ.

For example, active camera locks overwrite marker coordinates. X2 and X3
palette programs preserve their instruction and duration clocks separately
from sprite animation. The X2 profiles also inspect selected Scriver,
Aclanda, Disk Boy, Hanged Reploid and Garakuta Robot fields, including the
repair state of the hidden robot and the separate owner links of its parts.
An actor's draw request is compared only where the adapter establishes
its meaning. No rendered pixels or complete actor lifecycles are verified.

For detailed offline inspection, `compare(..., actor_observer=callback)`
passes a record for each occupied or linked slot. A record includes the
frame, pool, address, outcome and any field comparisons. The ordinary
report retains bounded counters and first examples per pool. Discard
callback results if the reader raises, since the digest and final lengths
are verified at the end of the stream. Whole-scene parity remains false.

## Focused tests

```powershell
dotnet test XSharp.Tests -c Release --filter "FullyQualifiedName~MovieSceneTraceTests|FullyQualifiedName~MovieSceneActor|FullyQualifiedName~MovieInventory|FullyQualifiedName~X2MovieAnimation"
python -B -m unittest discover -s tools/parity -p "test_*movie_scene.py" -v
python -B -m unittest discover -s tools/parity -p "test_movie_scene_actors*.py" -v
```

The synthetic tests exercise the real movie cursor and completion observer,
mock host updates and process launches, synthetic low WRAM and compressed
JSON lines. They do not start an emulator or prove live movie parity.
