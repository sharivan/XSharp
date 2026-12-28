# X3 USA · Crush Crawfish · stage 06

## Original reference

The inputs reach the stage through the title and stage select from power-on.
The driver reads memory to decide which buttons to press and does not write
memory. Checks below restart from states reached with that controller path.
Use BizHawk 2.11, BSNESv115+, NTSC, the private CX4 firmware, muted output,
normal clock, no turbo, frame skip or fast-forward. The 256 × 224 output is
8:7. Every update was captured, then checked again while paused between
consecutive advances. These are tests of the reference path. There is no
claim of full XSharp movie parity.

| Inclusive frames | Input SHA-256 | Memory log SHA-256 | Decoded RGBA sequence SHA-256 |
|---|---|---|---|
| 18601–19200 | `8067ab67424ad99c9b7397a719074ebac2c276c7ed6dd2fd64d9e34e318c8f2c` | `a99733ffb48176501846be0dd903fa03cc49f84a66a18d38fb70ce8dc6e02744` | `096f616629a6328c95aeb716ff5e41f18ed14f4b89ef7c1f5f47290c02ed4cfa` |
| 22501–22950 | `f9e23bb807fd0c0c28531f60a8c0683770a644b8c58e82db897d190774207b7f` | `c38874ff3dd1fef40db840d59ccfef529464a74c44dc57fb62de0b9d8ea63671` | `920b486d5353e56fbec4d27ea3c15bd1b86fa4e6859ce019e11da0e330b95fab` |

Digests cover UTF-8 LF input (frame, tab, button string), domain CSV rows
without the header (frame then BizHawk hashes in the order below), and
row-major RGBA8 pixels, all concatenated in frame order.

Both runs of each interval agree on every input, WRAM, VRAM, CGRAM, OAM,
APURAM and every pixel. ROM, states, captured frames and generated graphics
remain private. The original CPU tests use the local USA image. Timings in
this note identify observations, never conditions in the game code.

## B147 · ledge and shaft

Enemy `$2D/01` owns this sequence. The X3 event is placed at (1440,928).
At 18674 the actor selects the approach while the player is still airborne.
The camera is pinned to left 1280, top 768. The 144-visit countdown at
`$07:F434` pauses while the integer X coordinate is less than 1311.
The pilot and the chassis take distinct paths through `$04:D24B`.

* On foot, action `$66` cancels velocity, lets gravity settle X, selects
  direction on a separate visit, then approaches 1312. From 1316 + 110/256
  on this run the last two steps are 1314 + 246/256 and 1313 + 126/256.
  At 18694 the player faces right. The stored X velocity stays at −376/256
  during the hold. Applying that velocity again or snapping X to the exact
  integer target would change the result.
* Mounted, the original drives chassis action `$26` followed by `$28`.
  CPU fixtures check all three tested models, the first direction decision,
  the 304/256 step and the release at `$04:D169`. The fixture translates
  the target onto supported ground. The video interval above is on foot.
* The drop begins at 18818 and raises the camera's bottom scroll limit
  to 1632. Impacts occur at 18842, 18890 and 18933. Each is followed on
  the next visit by a floor change, with sixteen small effects and sixteen
  fragments. The fourth landing at 18987 enters guard mode and releases
  the player. Normal input resumes after the idle transition.
* A reused enemy slot can retain byte `+$2F` and the Y fraction. The
  preceding Helit left 1 and 32/256 here. The first probe lacks the
  four-pixel lookahead until `$04:C622` clears the flag. The CPU tests
  separately exercise a fresh slot. The 24 visits in this recording
  are not a universal timer.

The body has OBJ priority 2 and queue 8. The mace and links are in queue 4.
The falling pieces use queue 4, priority 2, palette 6 and the tile set
starting at OBJ tile `$1D0`. The 1024 bytes at VRAM byte offset `$FA00`
and palette at CGRAM `$1C0` are checked against the source used by the
build. The generated private resource has SHA-256
`3cebe3d16b4f7887aa8ece13e5074e5f2ba7e21e509cb946b140de12e7361e4d`.

## B148 · stationary guard

The enemy at (4480,2208) is the other placement `$2D/02`. Its 31 HP and
damage row `$0F` are independent of the entrance guard. On lethal contact
at 22725 it switches to action `$0C`, leaves the last animation clock
running and starts a 64-visit wait. The observed throw selector continues
through poses 10, 11 and 12. No new throw starts.

| Frame | Observed update |
|---|---|
| 22726, 22742, 22758, 22774 | Five effects each at X 4448 through 4512, step 16, Y 2240 through 2247. |
| 22789 | Counter reaches zero. The hatch is still solid. |
| 22790 | Stage patch 6 at `$05:EC9A` replaces the four `$268` cells from X 4448 to 4496 at Y 2224 with `$266,$267,$266,$267`. |
| 22791 | Destruction emits four pieces, poses 26–29, and a small explosion. |

The floor bursts use OBJ priority 3 and palette 2. Byte `+$12` is inherited
from the small effect slot. For example the first group uses 6,6,6,6,0 and
the second uses 255,2,0,0,0. Queue order must be checked independently of
priority. Adjacent tiles and the row beneath the patch are preserved.
The guard that falls at the ledge does not open this hatch when defeated.
