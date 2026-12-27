# Overdrive Ostrich's sand machine and storm

The machine and its storm occupy different object pools. The machine is
visible in the foreground maps. Its receiver has no OBJ image. The storm
uses a high-priority BG3 page and the existing exported palette program.

## Receiver and terrain

[Actor $46](../parity/native-code/x2/x2-actor-46.md) is type 3, subtype
zero, at event 73 in the stage 07 package. The centered receiver has
half extents of 48 pixels. The first update initializes 10 HP and returns.
The next updates scan for a player weapon. Class $17 at $06:F47C has 36
deflections among the first 38 columns. The two damage values are 16 for
Shoryuken ($04) and 127 for the [released vehicle](../parity/native-code/x2/x2-pool-f90d-25.md)
($25). An ordinary shot from the vehicle is a separate attack.
The machine owns no links to nearby item placements.

The first update after a lethal hit starts a 120-count
[horizontal shake](../parity/native-code/x2/x2-shared-08df87.md).
It adds three pixels on even counts below 120. The seven stage programs
at $04:E4B2..E507 execute on counts 120, 122, 124, 126, 128, 130 and 132.
Two columns disappear, the base becomes map IDs 15 through 22, then
five rows disappear from bottom to top. The operation is local to those
64 cells. On the last command, each of three row-one drops consumes its
own roll before requesting a slot. Both region bursts still run that
update. On the next visit $08:F78C increments $1F53 and releases the
receiver.

## Stage display

The [checkpoint routine](../parity/native-code/x2/x2-additional-checkpoints-07.md)
at $00:9E20 submits lists $76 and $74 after the common $20 setup.
[Stage jobs](../parity/native-stage-jobs/x2.md) identify the streams.
Both direct map descriptors use the same 2048-byte source. All 1024
entries use palette 1, high priority and horizontal mirroring.
The tile indices run from 1 to 64. The second transfer replaces
characters 0 through 63. Character 64 still comes from byte 512 of
the common stream loaded at VRAM word $0100. The build verifies the
joined resource and only writes it under the intermediate output path.

[Type 1 $32](../parity/native-code/x2/x2-pool-f653-32.md) occupies one
small-effect slot at event 56. Its palette, scroll and screen enable
share that record. The original placement remains available for camera
admission while integer X and Y become scroll counters. The visible
scroll uses their low bytes. Every retained call adds four to X and
subtracts two from Y, even outside the active interval.

| Player X | Action |
| --- | --- |
| Below 1472 | Release and rearm the placement |
| 1472 through 2559 | Continue scrolling with BG3 hidden |
| 2560 through 5311 | Show BG3, advance program $21 and request cue $74 on global phase 0 modulo 128 |
| 5312 through 7391 | Continue scrolling with BG3 hidden |
| 7392 and above | Release permanently |

The completion byte wins over both boundaries. The active plane uses
the three live colors in entries 5..7. Transparent pixels leave the
world unchanged. The compositor follows the existing half-add overlay
path before the HUD. Its eight-bit rounding and backdrop behavior still
need comparison with the original five-bit color math.

## Regression coverage

`X2SandMachineTests` exercises registration, the 38 weapon columns,
the two damage amounts, initial delays, explosion cadence, all seven
foreground writes with unchanged neighbors, the three drops and the
deferred end of the storm. `X2OstrichSandTests` checks the decoded page,
the live slot order, both sides of each X boundary, camera re-entry,
cue timing and importing a unique active scroll record with fractions.
A different event, subtype, location, stage, source revision or ambiguous
record cannot assume ownership of the palette controller.

The attack probes isolate the receiver. Collision ejection, movie inputs,
foreground transfer timing and framebuffer comparison still require
independent integration checks. No game recording was used by these tests.
