# X3 surface jump from fall

A fresh Jump at X=2664 with no wall or floor contact exposes two different
decisions. One is whether to admit the jump. The other is when the impulse
first moves the player. Each row starts in fall with zero vertical speed.
The CPU uses X3 USA stage 04. The managed run uses the X3 physics profile
on a translated copy of the tested collision cells.

## Which heights admit a jump?

Holding Jump produces a rise at 32 of 67 sampled starting
heights on the CPU and 58 in C#. The scan covers every integer
Y from 936 to 1000, with additional controls at 912 and 1024. Ranges below
include both ends.

| Observation on the first visit | Initial Y, pixels |
| --- | --- |
| CPU surface selection followed by a rise | 944–975 |
| C# rise | 944–1000, 1024 |
| C# inner mask has both WATER and SHIFT1 | 944–992 |
| C# surface predicate true with only WATER | 993–1000, 1024 |
| C# rise outside CPU window with both bits | 976–992 |

The CPU checks exact material $0E at Y+16 and then, if needed, Y.
At this X, the original cells start at Y=960 for $0E and Y=976 for $0D.
This explains the two halves of the CPU interval. The marker used by
PlayerWaterEffects and the range used for color math have different jobs.
See the [action $48 trace](../native-code/x3/x3-shared-0493d9.md).

The C# fixture observes two sources of extra admissions.

1. The inner collider can still overlap a surface cell when both sampled
   points are below it. The raw mask is 48 at Y=976 through Y=992.
2. `CollisionFlags.WATER_SURFACE` combines WATER (16) and SHIFT1 (32).
   `SpriteCollider.TouchingWaterSurface` checks for any common bit.
   With only WATER present its result is true and
   `CollisionFlagsExtensions.IsWaterSurface` is false. The Y=1024
   trial isolates this from overlap with the $0E row.

Checking both mask bits alone would still leave the first group. These
measurements apply to this falling route with no wall latch, no fresh
ground contact and player +$3C clear. Other actions can bypass the test.

## Timing at Y=950

On the CPU, $04:8570 selects action $48 at t=0. The first visit to $04:93D9
initializes a two-count timer and consumes its first count at t=1.
The next visit clears +$55 and takes $04:A6FE. Holding Jump moves the player
up for the first time at t=3. In Player.cs, surface contact can enter the
ordinary GroundJumpPhysics preparation on the press visit. In these runs
it produces the same 1363-subpixel impulse at t=0 and the first rise at t=1.
The managed first step uses water gravity 33. The first native step consumes
64. With a one-visit tap both launches are canceled before any rise.

Numbers in paired cells are CPU / C#. Vertical velocity and displacement
use 256 units per pixel and increase downwards. The CPU action column is
action/phase and the delay is the raw +$4E byte.

| Held Jump | CPU action | Delay | Velocity | Y change since start |
| ---: | --- | ---: | ---: | ---: |
| 0 | `$48/$00` | 0 | 0 / -1363 | 0 / 0 |
| 1 | `$48/$01` | 1 | 0 / -1330 | 0 / -1330 |
| 2 | `$06/$00` | 0 | -1363 / -1297 | 0 / -2627 |
| 3 | `$06/$02` | 0 | -1299 / -1233 | -1299 / -3860 |
| 4 | `$06/$02` | 0 | -1235 / -1169 | -2534 / -5029 |
| 5 | `$06/$02` | 0 | -1171 / -1105 | -3705 / -6134 |
| 6 | `$06/$02` | 0 | -1107 / -1041 | -4812 / -7175 |

| One-visit tap | CPU action | Delay | Velocity | Y change since start |
| ---: | --- | ---: | ---: | ---: |
| 0 | `$48/$00` | 0 | 0 / -1363 | 0 / 0 |
| 1 | `$48/$01` | 1 | 0 / 33 | 0 / 33 |
| 2 | `$06/$00` | 0 | -1363 / 66 | 0 / 99 |
| 3 | `$08/$02` | 0 | 64 / 99 | 64 / 198 |
| 4 | `$08/$02` | 0 | 97 / 132 | 161 / 330 |
| 5 | `$08/$02` | 0 | 130 / 165 | 291 / 495 |
| 6 | `$08/$02` | 0 | 163 / 198 | 454 / 693 |

The no-input trial at Y=950 and the controls outside the window also
measure gravity. The CPU starts in $08/00, loading the ordinary fall
row before the final terrain pass can publish water gravity. This initial
state matters for the first downward step. The dry control at Y=912
checks the same fall with no nearby water.

## Selected cases

The first three managed columns show the raw inner mask, the surface
property and the extension method at t=0. The CPU samples column counts the material
comparisons for the surface jump. The last column measures displacement
through t=6. A dash means the event did not occur in these seven visits.

| Trial | CPU samples | Mask | Property | Method | First upward speed | First rise | First unequal Y | Final change in Y |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| hold912 | 2 | 0 | 0 | 0 | – / – | – / – | – | 1792 / 1792 |
| hold943 | 2 | 0 | 0 | 0 | – / – | – / – | 1 | 1141 / 1482 |
| hold944 | 1 | 48 | 1 | 1 | 2 / 0 | 3 / 1 | 1 | -4812 / -7020 |
| hold950 | 1 | 48 | 1 | 1 | 2 / 0 | 3 / 1 | 1 | -4812 / -7175 |
| hold959 | 1 | 48 | 1 | 1 | 2 / 0 | 3 / 1 | 1 | -4812 / -7299 |
| hold960 | 2 | 48 | 1 | 1 | 2 / 0 | 3 / 1 | 1 | -4812 / -7392 |
| hold975 | 2 | 48 | 1 | 1 | 2 / 0 | 3 / 1 | 1 | -4812 / -7485 |
| hold976 | 2 | 48 | 1 | 1 | – / 0 | – / 1 | 0 | 1141 / -7485 |
| hold992 | 2 | 48 | 1 | 1 | – / 0 | – / 1 | 0 | 1141 / -7485 |
| hold993 | 2 | 16 | 1 | 0 | – / 0 | – / 1 | 0 | 1141 / -7485 |
| hold994 | 2 | 16 | 1 | 0 | – / 0 | – / 1 | 0 | 1141 / -7485 |
| hold1000 | 2 | 16 | 1 | 0 | – / 0 | – / 1 | 0 | 1141 / -7485 |
| hold1024 | 2 | 16 | 1 | 0 | – / 0 | – / 1 | 0 | 1141 / -7485 |
| tap950 | 1 | 48 | 1 | 1 | 2 / 0 | – / – | 1 | 454 / 693 |
| none950 | 0 | 48 | 1 | 1 | – / – | – / – | 0 | 1141 / 924 |

Across all 69 paired trials, 430 out of 483
post-update Y coordinates differ. This count describes a targeted sample of
boundary and gravity controls. The [per-case data](comparison.json) retain the unequal visits and
source fingerprints. [Native rows](native.csv) have a header.
[Managed rows](managed.csv) use `case,tick,x,y,vy,surface,underwater,floor,press,held,jump,rise,fall,mask,exact`.
Mask, surface, underwater and floor describe the pre-update managed
collider. The three state flags and velocities follow player physics.

## Reproduction and scope

The native run calls $00:D957 including the final terrain pass at $04:B58A.
It keeps the camera at (2560,832), supplies the mapped buttons at +$37 and
+$3B and resets output cursors between visits. All other pools start empty.
CPU flags mark the samples and launch instructions actually executed.

The .NET 9 case calls LadderGapPhysicsTests.WaterPlayer for its asset-free
test setup, captures MegaManX3 physics, clears saved floor contact, selects
Fall, resets velocity and supplies two neutral input samples. Its three
adjacent tile columns at X=112,128,144 and rows at Y=224 for the marker
and Y=240..320 for water map to the verified native cells by adding
(2528,736). The fixture's original floor at Y=128 is above the path.
Each Tick pushes input, runs OnThink and performs physics. The recording
used the same XSharp.Tests sources and fixture against prebuilt matching
assemblies in a reduced .NET project. A fresh full run is available
through the shared comparison tool.

Use the pinned image through XSHARP_TEST_ROM_X3 and run
`python -B tools/parity/native_surface_jump.py` from the repository root.
Add `--compare-managed` to repeat the managed measurement or
`--compare-managed --write` to record a fresh comparison.
No full stage route, PPU output, wall jump or other title is claimed.
