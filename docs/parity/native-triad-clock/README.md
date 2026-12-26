# Charged Triad Thunder in X3

Measure the cast from the visit that launches the field, then align both
clocks on their first floor observation. The four controls give
882 [CPU visits](native.csv) and
893 [managed visits](managed.csv).
Each timeline cell lists CPU / C# and starts at zero.

| Trial | Floor | First ground pose | Flag $20 | Field enabled | Flag $40 | Flag $80 | Action exits | Field retires |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| ground | 0 / 0 | 1 / 0 | 24 / 24 | 25 / 25 | 84 / 84 | 210 / 210 | 211 / 211 | 212 / 212 |
| air | 28 / 28 | 29 / 28 | 52 / 52 | 53 / 53 | 112 / 112 | 238 / 238 | 239 / 239 | 240 / 240 |
| edge5 | 0 / 6 | 1 / 6 | 24 / 30 | 25 / 31 | 84 / 90 | 210 / 216 | 211 / 217 | 212 / 218 |
| edge6 | 2 / 7 | 3 / 7 | 26 / 31 | 27 / 32 | 86 / 91 | 212 / 217 | 213 / 218 | 214 / 219 |

## Contact and action order

The CPU runs the player before the weapon scan and publishes terrain
contact afterwards. At the first contact, $09D8+$2B already has bit 2.
The falling action sees the floor snapshot at +$5E on the following
visit. That visit selects $22 and consumes its first animation tick.
The field and its two arcs can see each newly written marker later on
the same visit. $04:A305 acts on the prior negative marker. Action exit
leaves the field in routine $0A until the next scan.

On the managed side, the field reads Landed after player physics.
Its first ground pose has clock zero. Compare the next visit to the CPU
visit that has just consumed the first animation tick. From contact + 1
up to the earlier exit, 840 aligned visits give 0 unequal values
across pose, marker and contact enable. See the [per-case report](comparison.json)
for the clock changes relative to contact. Each arc's first visible
visit is compared to the first CPU arc step $02 after initialization.
No target takes damage in this test.

## Vertical movement

Both positions use 256 units per pixel. Add 1136 pixels to the managed Y
to align the standing rows at 1439 and 303. Differences below are C#
minus CPU at the same visit. Gap is the integer starting row difference
before the CPU floor check. For an airborne launch the trial sets the
managed Y to 303.75 minus the gap. A CPU probe may snap to the floor at
launch. Initial velocities intentionally reflect each launch path.

| Trial | Gap, px | First different Y | Launch ΔY | ΔY at CPU contact | Maximum absolute ΔY |
| --- | ---: | ---: | ---: | ---: | ---: |
| ground | 0 | none | 0 | 0 | 0 |
| air | 97 | 1 | 0 | -64 | 1472 |
| edge5 | 5 | 0 | -1280 | -1280 | 1280 |
| edge6 | 6 | 1 | 0 | -1152 | 1152 |

The CPU installs zero speed on its first action-$72 visit after launch.
It then accelerates by 64 per visit up to 1472. Managed BeginTriadCast
cancels ascent at launch. Compare the raw motion rows even when both
clocks reach the floor on the same visit. Their velocity signs differ.
The CPU uses negative downward speed and can keep a stored speed after
the floor correction without integrating that speed again.

The adjacent 5- and 6-pixel controls bracket a terrain threshold.
On this stage-01 column, the separate CPU test varies the gap from 0
through 7 pixels with velocity $FF80 and descriptor $B404. The player
pass sets $1F2E=$80. At $04:C185 this selects a reach of six, resolving
gaps 0..5. With $1F2E clear, gaps 0..3 resolve. A nonzero +$2F disables
the extra reach. This control isolates a CPU condition. Different
managed launch order, floor geometry and contact rules also influence
the two-host comparison.

## Setup and limits

The CPU fixture in [test_x3_dispatch_boundaries.py](../../../tools/parity/test_x3_dispatch_boundaries.py)
uses the pinned USA image, stage 01 foreground, X=2495 and a fixed
camera at (2304,1280). The fall or idle action is initialized once
before the charged request. Each ordinary scan covers $00:D98B through
$00:DA07. It does not replay a whole stage or a button sequence.
The [assembly review](../native-code/x3/x3-shared-04a6bf.md) describes the
player dispatch and both equipment paths.

The first .NET 9 measurement linked the fixture and game test sources
into a temporary XSharp.Tests assembly against the project DLLs from
the device-free build. It ran only the four selected xUnit cases.
The fixture uses the production X3 player profile, a flat floor
in LadderGapPhysicsTests, three free slots and the same weapon registration
as X3SpecialWeaponSlotTests. X starts at 72. Airborne trials initiate a
jump and reposition before firing. Only the 97-pixel trial equips the
X3 helmet. The field updates after Player.Tick, then the two sides in
part order. This is an isolated controller comparison. It does not
establish complete scene scheduling, arc collisions or rendering parity.

The native CSV has a header. The managed CSV columns are
`case tick x y vy landed waiting pose marker casting damage removed shake energy left right`. CPU left and right are routine/substate
words. Managed left and right are visibility flags. CPU shake counts
requests and managed shake reports ongoing activity. Neither column
equivalence nor a visual comparison is implied.

Run `python -B tools/parity/native_triad_clock.py` to replay CPU evidence
against the recorded managed observations. Add `--compare-managed` to
measure the same fixture in a temporary test project. Use `--write`
with that option to update the record. The [regression tests](../../../tools/parity/test_native_triad_clock.py)
also check timing, measurements and the separate terrain controls.
