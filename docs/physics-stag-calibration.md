# Stag Final Climb physics calibration

The active physics reference is `Stag Final Climb.bk2`. This 2026-11-08 milestone
corrects six player-motion discrepancies from the [baseline](physics-stag-gator-parity.md).
The full scene remains divergent. No new enemy or autonomous native CPU pacing
is implemented by this milestone.

## Continuous measurements

Both runs execute all 3,487 original inputs from the explicit frame-zero adapter.

| Measurement | Autonomous | Native-cadence diagnostic |
| --- | ---: | ---: |
| Matching player position/velocity prefix | 0Ã¢â‚¬â€œ215 | 0Ã¢â‚¬â€œ363 |
| First stored velocity difference | 216 | 1178 |
| First player position difference | 216 | 1177 |
| Matching camera-position prefix | 0Ã¢â‚¬â€œ215 | 0Ã¢â‚¬â€œ825 |
| First RNG seed / call-count difference | 216 / 216 | 223 / 223 |
| 20-update XSharp restoration from 1055 | Passed | Passed |
| Whole-scene acceptance | False | False |

Reports: [autonomous](parity/stag-six-corrections-autonomous.json) and
[diagnostic](parity/stag-six-corrections-cadence-diagnostic.json). The diagnostic
explicitly supplies held logic updates from the independent native counter at
216, 254, 763, 768, 1276, 1323, 1328, 2041 and 2616. It isolates physics but
cannot certify autonomous pacing. Original and engine state/animation IDs are
not numerically equated. The previously observed stored-speed mismatch at 364 is now corrected. Initial dust and unsupported scene controllers already prevent full-scene
acceptance at the start.

## Contact acquired during horizontal floor adjustment

On 130, the unmodified X2 USA collision code resolves a platform overlap while
preserving the movement-produced fractional Y byte. `$08:D261` writes integer Y;
`$08:D199` records floor bit `04` in `$0A03`. On 131, the player consumes the
contact, enters landing and immediately dispatches walking for current Right.

XSharp reached the same position on 130 but lost the contact: horizontal floor
adjustment resolved the overlap before the vertical sweep, bypassing the latch
normally acquired by its vertical callback. Post-motion acquisition, already
used for ladder tops, now covers the selected deferred flat-world-floor policy.
It reuses the serialized latch and retains incoming fall speed for that update.
Slope and solid-sprite support do not acquire this new flat-world path.

`stag-platform-contact.json` checks native 126Ã¢â‚¬â€œ137 motion and contact. It first
failed at acquisition. The first full rerun moved the next player mismatch from
131 to 211 and passed a 20-update restoration from pending-contact frame 130.

## Newly pressed Dash preempts a walking jump

At 211, Left was held while Dash and Jump were newly pressed. Executed native
instructions show `$08:BBB8..BBC1` selecting dash `$14/00`, initialization entering
`$14/01`, and `$08:B9C8` passing into `$08:BA14`. That path sets air speed `0375`,
prepares `VY=0553`, stores zero VX and performs no ordinary displacement. The next
update moves with dash-inherited speed.

XSharp instead launched an immediate full-walking jump and retained walking speed.
The immediate-walking selection now excludes a newly accepted dash request. An
already-held Dash keeps its separate behavior. The X2 walking-jump policy selects
this path; other presets retain their previous selection. The same fixture
checks native 208Ã¢â‚¬â€œ215. Additional tests cover both directions and new/held Dash.

The native animation adapter still differs at 211: intermediate dash/animation
work is not fully represented by its resolved-state input. Correct movement does
not establish animation/graphics-work parity.

## Inclusive final floor pixel

On 343, center and left foot probes miss. The right point at X `2720` (`0AA0`),
offset `+6`, Y `981` (`03D5`), reads collision `3B`. `$08:D261` changes Y from
`03C5.51` to `03BF.51`, preserving fraction `51` during the six-pixel correction.
The native floor code tests center/left/right through `$08:CE10..CE46`.

XSharp's half-open down detector omitted that last integer column and acquired
contact a frame later with another fraction. `UseInclusiveWorldFloorProbes`
extends only the world-down detector's right edge by one pixel. X2 enables it;
common/legacy/X1/X3 retain their previous probes. Body, side/up and solid-sprite
down detectors keep their sizes. The collider derives this from its owner,
without another serialized contact-phase field.

`stag-right-floor-probe.json` first reproduced the 343 Y failure, then passed
native 340Ã¢â‚¬â€œ347 motion/contact. Profile regressions verify the probe boundary.
All **799** core/content/replay/ROM tests pass, including earlier floor/ladder/wall
cases. Neither continuous run enters the engine's dying state.

## Landing against a wall retains stored speed

On 363, native falling completes with floor/right contact `05`. On 364,
`$08:BE74` prepares walking VX `0178`; `$08:97ED..97F7` observes the old
right contact and requests idle without ordinary motion. Idle clears speed
on 365. Selecting idle from a side-collision callback instead loses that
intermediate walking speed. The X2 controller now owns this transition,
including current-input dispatch after landing. The fixture checks 360â€“366.

## Dash support loss requests falling before movement

On 826, `$08:9CCF..9CD8` sees the absent previous floor contact, requests
falling and returns. Coordinates and stored velocities stay unchanged until
falling initializes on 827. The existing original support-loss path now also
covers dash, cleaning its dash spark at that transition. The regression checks
824â€“832 without changing other profiles' support-loss policy.

## A downward sweep resolves the whole initial floor overlap

On 1055, the first downward step after rising beside a platform integrates
Y to `0561.1B`. `$08:D261` resolves it fully to `055F.1B`, retaining fraction
`1B` and incoming fall speed. XSharp previously left one pixel for the following
update's floor adjustment. Its deferred world-floor collision callback now
finishes that initial overlap before preserving the requested fraction. The
regression checks 1052â€“1058; a 20-update snapshot replay from 1055 also passes.

The complete diagnostic now matches player position/speed through **1176**;
position first differs on 1177 and stored speed on 1178. This does not extend
the autonomous matching prefix beyond 215. Native instructions at 1177 show
an additional downward floor probe/snap; that rule remains under investigation.

## Preserved evidence and reproduction

All six instrumented full original replays retain frame-CSV SHA-256
`4A064AC42BCF037AF03D0CC8962D24E50D3BF0DBD704B8D6F3FFD1EFCF88A007`.
Source records pin movie/ROM/core/settings, raw observations and fixture hashes.
Callbacks only read memory/registers. Writes can report the following PC;
pre-instruction callbacks record the executing PC and P/M/X context.

| Window | Source record | Native data |
| --- | --- | --- |
| 125Ã¢â‚¬â€œ133 | [contact](parity/stag-platform-contact-source.json) | [writes](parity/stag-platform-contact-writes.csv) |
| 209Ã¢â‚¬â€œ213 | [priority](parity/stag-control-priority-source.json) | [instructions](parity/stag-control-priority-instructions.csv), [writes](parity/stag-control-priority-writes.csv) |
| 342Ã¢â‚¬â€œ345 | [right foot](parity/stag-platform-right-probe-source.json) | [instructions/probes](parity/stag-platform-right-probe-instructions.csv), [writes](parity/stag-platform-right-probe-writes.csv) |

Fixtures retain native 16-pixel collision IDs from stage 4, extracted through
`MMXCore.LoadLevel/LoadLevelLayout`, `sceneLayout -> mapping -> pCollisions`.
Constant integer X/Y offsets localize the test world; no per-frame correction is
used. Git attributes preserve checksum-pinned fixture/source bytes.

Capture with `--trace-player-control FIRST LAST --trace-floor FIRST LAST`.
The executed subset covers player/controller and collision ranges when D or X
identifies the player. Scratch/probe fields retain raw meanings and require
instruction context. Run the comparison host with the original full scene/RNG
capture and `--verify-state-at 343`; add `--reference-cadence 1` only for the
declared diagnostic. The exporter accepts repeated `--extra-capture` directories,
requires identical movie/ROM/full frame-trace provenance and preserves each
window's sibling layout. Portable archives in the shared progress manifest retain
these windows, full scene/RNG data, comparison reports, source and fixtures.

## Remaining boundaries

- **216, autonomous:** derive held logic updates from the engine's optional native
  workload simulation. The native joypad-lag flag alone is insufficient.
- **223, diagnostic RNG:** an extra call uses direct page `$0F58`, dispatch `1F`,
  stacked return `$02:BC12` before RTL increment. The pinned MegaED X catalog
  identifies it as Morgun. Its translation belongs in `feature/new-enemies`.
- **1177/1178, diagnostic physics:** native floor snap acquires support below the
  feet; inspect its enable conditions and wall-slide exit before porting it.
- Initial dust, unported actors/controllers, native animation work, pixels and
  audio remain pending. The health CSV is a raw byte, including a transient high
  bit; it must not be treated as certified hit-point semantics in another project.

The symbol catalog and measured progress are synchronized with HunterBaseStudio
and the internal MegaEDX API used by the level importer. Studio replay UI,
native-state conversion and an X2 level codec there remain pending. See the
[shared research register](x2-runtime-research.md).
