# Toxic Seahorse, two BG1 motors and the underwater room

The following measurements use the USA X3 image with SHA-1
`b226f7ec59283b05c1e276e2f433893f45027cac`. The route starts in the
intro and reaches stage 04 via the stage selector. The later runs resume
states created on that route, with controller input only. No RAM edits,
palette substitution, layer isolation or frame resizing were used. The
private BizHawk 2.11 BSNESv115+ captures use the supplied CX4, a 100%
throttled clock, output mute, no turbo, no frame skipping and consecutive
256 × 224 frames. A second pass pauses before sampling every frame.
The checks compare decoded RGBA, controller rows and the per-frame
SHA-256 of WRAM, VRAM, CGRAM, OAM and APURAM.

## Two separate jobs at the wall

The [motor group](../native-x3-current-motors/README.md) manages two
destructible receivers, the current and the delayed map changes. Both
receivers are already present at the checkpoint. Their masks and map
patches are independent. A broken housing uses maps 13–16 and clears
the propeller cells. Only the other assembly still references maps 17–20.
Replacing the cells on a timer would undo that destruction.

The missing job was [actor $02/00](../native-code/x3/x3-actor-02.md),
event 81 at (3968, 1152). It occupies a primary slot. It checks the camera
rather than its own location and is not a visible sprite. A duplicate
releases immediately. Camera left in [3584, 4096) advances the job,
otherwise it switches to exit and frees the placement on the next visit.

The stage map pointer at $06:8B0C leads to $19:8000. The four foreground
maps at $19:8088 contain $0C10–$0C1E and $8C11. They use palette 3, low
BG1 priority and a vertical flip for the last cell. Both propellers use
these cells. Script $05:DB49 selects six records via $05:880A. Each copies
480 bytes to VRAM word $1100 from $3E:9100 + $200 × page. The build
reconstructs the affected cells before atlas deduplication. It emits no
ROM data to the source tree. The loader uploads only the selected
foreground atlas and reapplies the active page on a resource change.

The paired sequence covers 25801–25950. The game allocates slot $0E18
at 25885 as camera left first reaches 3712. It initializes the timer to
four at 25886. The first command appears at 25888, the VRAM change at
25890. Samples 25887 and 25889 repeat their previous $09CC. A prior
command still becomes visible if the next visit is busy. The actor
defers the timer when $1F38 is nonzero. During the sampled 50 logic
updates, the other transfers include the body at $6000 and the arm at
$6300. XSharp tracks changed player images and walking shots. The test
also feeds the observed queue work to the timer independently. Other
producers do not yet share a global DMA counter.

The second approach follows the lower channel. Between 25652 and 25800
we decode the 4 bpp BG1 cells from the corresponding VRAM, skip color
zero and clip to the viewport. The scroll belongs to the previous
distinct $09CC visit, even when a displayed image repeats. Use WRAM
$B5/$B7 and SNES line Y+1. All 91,806 opaque color samples match the
BG1/BG3 blend, including all six pages.

| Page | Upper propeller | Lower propeller |
| --- | --- | --- |
| 0 | 4,227 | 10,728 |
| 1 | 2,950 | 8,820 |
| 2 | 2,769 | 9,747 |
| 3 | 2,816 | 10,180 |
| 4 | 6,000 | 15,863 |
| 5 | 4,988 | 12,718 |

The test applies each original stage patch in the device-free engine
and uploads all six pages again. The motor hit and delayed write are
separate CPU tests. The paired wall samples use intact motors.

## Door, control and palette

The lower entrance has 48 pixels of clearance at X 4064–4127. With a
boarded Frog on the original foreground at (4000, 1439), 92 slot visits
holding Right, Right+Jump or Right+Dash reach at most X 4049, 4049 or
4050. None reaches the selector at X 4128. These three CPU approaches
do not establish a mounted room entrance. The paired runs enter on foot.

The room is at (4352, 1280). The player holds Right throughout 26101–27000.

| Frame | Observation |
| --- | --- |
| 26182 | $3D:F8A2 changes object selector 8 to 12, sets bit 0 of $1F5F and requests player action $1E. |
| 26182–26189 | Eight waits for the worker. $0040 stays nonzero. |
| 26190–26192 | The scatter task publishes $400, $400 and $140 bytes to VRAM words $7000, $7200 and $7400. |
| 26193 | The task clears $0040 after the actor has visited. |
| 26194 | $3D:F8D6 initializes (4480, 1536) and velocity (0, −2). |
| 26266 | The 72nd step ends at Y=1392. X is still at (4379, 1455). The release request is $80. |
| 26267–26269 | Action goes to idle, then walking startup, then X moves one pixel right. |
| 26297 | Combat admission after the separate countdown. |
| 26411–27000 | X stays at 4585 for 590 video frames against the exit. The room bit stays set. |

The preloaded sheet in the current package does not require a separate
map snapshot for object set 12. Its load time still belongs to the
presentation. The CPU regression uses eight measured worker waits and
executes the original scatter and retirement code. $01:E0AE checks the
room bit before attempting contact. $3D:FBDD clears it only in the final
cleanup following the explosions. The managed door regression exercises
contact before admission, during the fight, at disappearance, immediately
before retirement and on release.

The body uses selector $39, OBJ3, palette 4, queue 6. Both $30 shots add
two to the selector. The flip bits vary. The missile and the round shot
use OBJ3, palette 5, queue 0. The palette starts at $0C:E5E8 and matches
CGRAM bytes $1A0–$1BF. The normal water pass halves each sum in five-bit
space with BG3 index 14 ($1840) before expansion.

| Frame | Projectile | OAM entries | Pixels matching the blended color |
| --- | --- | --- | --- |
| 26400 | Missile | 16–17 | 230/230 |
| 26460 | Missile | 16–17 | 230/230 |
| 26580 | Sphere | 16 | 116/116 |
| 26640 | Sphere | 16–18 | 348/348 |

The tests exercise both relative insertion orders, both palette selectors,
the 15 opaque colors and a submerged pixel for each shot. The automated
coverage includes the entry hold, cancellation, independent input locks
and the final door release. These are partial checks of the original and
the engine. No movie is qualified by these samples.

## Paired samples

The two wall routes branch before the room. The frame numbers below are
local to each route. Every comparison matched for all 1,200 paired
frames. SHA-256 covers data rows with LF, excluding the memory header,
or concatenated RGBA bytes in display order. The five memory columns
are WRAM, VRAM, CGRAM, OAM and APURAM.

```text
25801–25950
pad.tsv       c9bb4a5a1fb1da677368daa684b1bc031db7f66e545191f507ab874d244d5e9a
domains.csv   4eab609211583069f3a355129648f09c189d366abf30cae87c1c94cd0b8f8aab
rgba          858cb14ff650d49902795db4066f3a587c8bd53b8fafdc9507da076ca6db1055

25651–25800
pad.tsv       2cda6d9fddbff25cd1e01e8664062979e4bdafe8ce9eb31ef76e5354f2932bfd
domains.csv   381f96b9528ba21db168f272b0ab913afb7f501c4d315dfcd8ca92cab9370b02
rgba          fef208b324528e1f35b3f36eb93f22a951407001393f27df031adbbdbd0678c6

26101–27000
pad.tsv       5f94251b36439002a7c59c068093f37b8243142251eb4767e63e31e77986535e
domains.csv   d07df897e389164bb66b4a4d6c36f25f2d1ab8d96b647818bc6fcdd9423a55d4
rgba          0abe3a0bb1ce3c5fde1fe2e01e141d25b8cd2596f08eb6ebc756f101ca37169f
```

The frame comparisons are capture evidence. The regular automated checks
in [test_x3_water_room.py](../../../tools/parity/test_x3_water_room.py)
and the managed propeller, Hotareeca, motor and door tests exercise the
specific routines and port behavior without requiring private screenshots.
