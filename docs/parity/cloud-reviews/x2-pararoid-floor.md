# X2 · What reaches the screen during S-38 assembly

## First room

The B164 antenna is part of the parasite's smaller image. Only its
upper rows survive in front of the parking position. The body changes
from the early object list to the list behind the chassis. The upper
part of the arm still uses its own place in that list. Switching the
whole arm to a different plane would also move it relative to the floor.

This is a controlled route starting at reset. The test selects stage 01,
checkpoint 1 in the stage initializer and supplies directional input
and shots. It uses an isolated Linux BizHawk 2.11 instance, BSNES v115+,
normal speed, zero frameskip and muted output. The image is 256 × 224
at 8:7. Sample numbers below label the **producer**. Its object command
appears in the next video buffer.

Two runs, continuously playing and paused between updates, matched
all 2,270 consecutive video buffers, WRAM, VRAM, OAM, CGRAM and pad
records. The X11 frontend reported two BadMatch warnings in each run.
Neither run reported a core hash mismatch. This validates repeatability
of the original reference. The part-by-part comparison below uses a
smaller selection.

| Producer | Pose | Opaque points | Visible points | Visible rows |
|---:|---:|---:|---:|---|
| 1438 | B9 | 45 | 45 | 88–103 |
| 1716 | B1 | 401 | 383 | 168–190 |
| 1776 | C7 | 68 | 20 | 146–149 |
| 1781 | C8 | 68 | 50 | 140–149 |
| 1788 | C9 | 68 | 62 | 136–149 |

At 1716 the higher priority BG1 tiles hide the bottom 18 points.
The neighboring odd producers, 1715 and 1717, omit the landing image.
At 1774 and 1775 both submit it. The transition has ended the timed
blink. At 1776 the center covers 43 of the smaller pose's points and the upper guard covers five.
The contact gate changes later, as shown by the
[body checks](x2-pararoid-player.md).

The comparison selects 1403–1404, 1438, 1510, 1583, 1656, 1678,
1714–1717, 1774–1777, 1781, 1788–1789, 1913, 1972–1994, 2012, 2040
and 2099. It matches the seven linked roles and the active parasite
and cover entries to the next OAM. An inactive cover's retained draw
byte alone cannot qualify a cell. All 2,087 assigned cells match.
The scanline test reaches 35 fetch requests on rows 189–190 of the
display after 1990 and rows 188–189 after 1994. The comparison keeps
the pixels admitted by the hardware limit.

Among positions where a reconstructed part wins the object comparison,
94,250 give OBJ priority 2 and 37,074 give higher priority BG1. The
RGB555 prediction agrees with the sampled output at all 131,324 points.
At 1776, (183,188) shows the side plate in OAM cell 50 over the rear
arm in 56. Across the selection there are 994 points with distinguishable
colors in that order. The separate [assembly order checks](x2-pararoid-presentation.md)
also exercise a turn and both facings.

## Draws in the packaged stage

The [stage test](../../../XSharp.Tests/X2PararoidStageCompositionTests.cs)
enters the first room from checkpoint 1 under ordinary input. On landing
the submitted image has 401 opaque pixels and the upper foreground hides
18. It then checks both actor passes and the foreground atlas after a turn.
The clock below starts when input resumes. It is local to XSharp.

| Update | Facing | Seven parts, opaque | Plate over rear arm, different inks | Still visible | Sample point, plate / arm |
|---:|---|---:|---:|---:|---|
| 0 | Left | 2,981 | 50 | 4 | (183,188), 14 / 15 |
| 264 | Right | 3,199 | 33 | 33 | (230,151), 2 / 15 |

The expected masks combine separately decoded cells at the measured
displacements in a 128 × 128 window centered on the chassis. The test
compares palette indices across that window before the floor, then
counts visible overlaps after the foreground and upper actors. This
checks the two sampled combinations in the host, including the turn.
It does not equate elapsed input ticks with the original producer numbers.

## An earlier chassis slot

The type-three pass at $00:D1C1 walks increasing addresses. A recycled
slot below the parent waits for the next scan. It subsequently runs
before the parasite. The [second room control](https://github.com/sharivan/XSharp/blob/af338172/docs/parity/cloud-reviews/b164-pararoid-return.md)
moves only the marker's initial record in the aligned approach.

| Parent | Chassis | First chassis visit | Center and feet admitted | Parasite admitted |
|---|---|---:|---:|---:|
| $0D18 | $0D58 | 2198 | 2388 | 2389 |
| $0DD8 | $0D18 | 2199 | 2389 | 2389 |

On a turn the first arrangement shows the previous direction of the
parasite for one visit. The second shows the new direction immediately.
The seven parts retain their order in both cases. The CPU checks distinguish
a submitted command from a visible pixel. With the earlier chassis, the
center can still be entirely below the floor when the antenna appears.

The managed controls use a real pool, a recycled first slot, an unlimited
pool and the preexisting unnumbered case. The chassis and children keep
their claims until retirement. The original retries a mandatory allocation
in place. Under extreme slot pressure the host defers creation until it
can reach the seventh child. The two covers are optional. Old unnumbered
saves keep the ordinary ordering.

These are original display samples and isolated engine controls. The
remaining displays, a simultaneous overlap with every damage receiver,
legacy recycled cover flags and the complete movie scene still require
comparison in the game.
