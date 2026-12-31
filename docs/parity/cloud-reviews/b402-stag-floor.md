# X2 B402 · Flame Stag at floor contact

**The original leaves six rows without body pixels above the first solid
row.** In the Volcano the first admitted landing puts the origin at
Y663.5. The collision edge is 687 and the lowest opaque body pixel is
681. In the rematch those values are 1447.5, 1471 and 1465. Body pose 52
ends at origin +18 while the terrain box reaches origin +24. Both
measurements use the integer part of the origin.

XSharp `12d90e3ea87b48a14846a9298e24379a6834dbf2` matches these results in the isolated
body, terrain and atlas controls. A six-row separation in this pose alone
does not justify moving the body or changing the hotspot. If a local
recording shows more space, compare the first floor bit, submitted pose,
draw origin and foreground separately. The tests measure the body OBJ
plane and the material map. They leave the visible background edge,
explosion coverage, display latency and final renderer output open.

## Controlled defeat

Use the [two Stag rooms](../../../tools/parity/test_x2_bank04_stag.py)
and [defeat harness](../../../tools/parity/test_x2_boss_victory.py)
on X2 USA `637079014421563283cded6aeaa0604597b2e33c`. The tests place a vulnerable
one-HP body 80 pixels below the camera top at the real event X (3456 or
1408). Visit 0 launches the ordinary buster at the center of the standing
hurtbox and enters the lethal receiver. After the hit put X one pixel
left of, level with or one pixel right of the boss's horizontal coordinate.
Supply the player floor flag either throughout or from visit 101. Hold
the camera fixed at (3328,480) or (1280,1264) and advance the body slot.
No recorded player input or uninterrupted boss fight is claimed.

- t1 selects script `$14`, clears the provisional launch speeds and enters
  the common freeze. The script pointer at `$2F:C1A5` is relative to
  `$2F:C17D` and resolves to `$2F:C2DD` (file `$17C2DD`). The first
  animation tick is on t1. Pose 51 lasts through t5. At t6 the opaque
  bottom rises eight pixels **while the origin stays fixed**. At t20
  the flags change from `$1E` to `$9E` and the last step repeats.
- t61 releases the freeze. From t62 the speed loses 64 units of 1/256
  pixel per visit. The body passes through `$08:CD5E` before the
  terminal speed clamp. At t88 the center and both sides miss. At t89
  the center sees `$3B` and corrects Y by +2, keeping the fraction.
  The contact byte reports floor in both player cases.
- With X grounded, t89 admits the explosion request. Otherwise the
  body remains on the same integer Y while the speed and fraction
  continue changing. The request then waits until t101. On the blocked
  visits `$04:C2F6` submits the held image without advancing the
  animation or the shared effect.

The next table gives Y before correction, center probe Y, resulting
origin Y, signed upward speed after the visit, floor bit, effect
registration, terrain edge and last body row. `X floor` gives the
first supplied player floor visit, with 0 meaning throughout.
All coordinates are world pixels.

| Stage | X floor | Visit | Pose | Before | Probe | Origin | Up | Floor | Register | Edge | Opaque |
|---|---|---|---|---:|---:|---:|---:|---:|---:|---:|---:|
| 4 | 0 | 5 | 51 | — | — | 560 | 0 | 0 | 0 | 584 | 586 |
| 4 | 0 | 6 | 52 | — | — | 560 | 0 | 0 | 0 | 584 | 578 |
| 4 | 0 | 62 | 52 | 560.25 | 588 | 560.25 | -0.25 | 0 | 0 | 584 | 578 |
| 4 | 0 | 88 | 52 | 654.5 | 682 | 654.5 | -6.75 | 0 | 0 | 678 | 672 |
| 4 | 0 | 89 | 52 | 661.5 | 689 | 663.5 | 0 | 1 | 1 | 687 | 681 |
| 4 | 0 | 90 | 52 | 663.75 | 691 | 663.75 | 0 | 1 | 0 | 687 | 681 |
| 4 | 101 | 89 | 52 | 661.5 | 689 | 663.5 | -7 | 1 | 0 | 687 | 681 |
| 4 | 101 | 90 | 52 | 670.75 | 698 | 663.75 | -7.25 | 1 | 0 | 687 | 681 |
| 4 | 101 | 101 | 52 | 672 | 700 | 663 | 0 | 1 | 1 | 687 | 681 |
| 12 | 0 | 88 | 52 | 1438.5 | 1466 | 1438.5 | -6.75 | 0 | 0 | 1462 | 1456 |
| 12 | 0 | 89 | 52 | 1445.5 | 1473 | 1447.5 | 0 | 1 | 1 | 1471 | 1465 |
| 12 | 101 | 89 | 52 | 1445.5 | 1473 | 1447.5 | -7 | 1 | 0 | 1471 | 1465 |

## What sets the two heights

[Body defeat](../native-code/x2/x2-shared-04c250.md) starts at
`$04:C250` (file `$024250`) with DB=6, D=`$0D18` and M/X=8/8.
The common terrain entry `$08:CD5E` is at file `$044D5E`.
The [floor sampler](../native-code/x2/x2-terrain-slopes.md) uses
descriptor +6 and +8. The standing, airborne, dash and carry descriptors
at `$06:D044/D04E/D058/D062` (first file offset `$035044`)
share the terrain half. Its center is (0,5), radii (10,19), inset 6.
The nominal bottom offset is 5+19. Here the four-pixel lookahead
moves the probe to origin +28. It does not move the resting edge.
All 64 boundary controls distinguish a miss at floor−29 from
a hit at floor−28 and confirm the retained fraction (0 or 193).

```asm
04:C29C  JSL $00D98D    ; integrate Q8 motion with gravity $40
04:C2A0  JSL $08CD5E    ; D becomes zero, X holds the body base
08:CE01  ADC $0008,Y    ; byte A, word indexes, add radius to offset
08:CE04  STA $2A,X      ; nominal foot offset 24
08:CE12  JSR $D14E      ; add lookahead, then fetch raw material
08:D15D  STA $2E,X      ; retain the unmasked material
04:C2B1  LDA $0A03      ; after the speed clamp, byte A and indexes
04:C2B4  ORA $0A04
04:C2B7  AND #$04
04:C2B9  BEQ $C2F6      ; player airborne, submit only
04:C2BB  LDA $2B
04:C2BD  AND #$04
04:C2BF  BEQ $C2F6      ; body airborne, submit only
```

The two load sets at `$2A:B869` and `$2A:BF06` both select resource
`$5D` from `$23:9471` (file `$119471`). Execute its native worker,
follow eight transfers totaling 8,032 bytes into the private OBJ page
and read group `$58` through `$0D:9C98`. The pose-51 and pose-52
assembly records start at file `$081A2C` and `$081A85`. Run the CPU
queue at `$00:D25A` to the packed list and execute the CX4 OAM command
on the instruction probe. Each check reserves 16 slots and submits just
this body. Check every packed entry, clipping and line budgets before
counting the union of nonzero four-bit color indices. The last row of
pose 52 contains **one** opaque pixel. The measurement includes that pixel.

| Pose | Facing | Assembly | Parts | Opaque pixels | Relative X | Relative Y | Last row pixels | Cut and hotspot |
|---|---|---|---:|---:|---|---|---:|---|
| 51 | Left | `10:9A2C` | 22 | 1,079 | -23…15 | -29…26 | 18 | 39×56 at 23,29 |
| 51 | Right | `10:9A2C` | 22 | 1,079 | -16…22 | -29…26 | 18 | 39×56 at 23,29 |
| 52 | Left | `10:9A85` | 21 | 1,040 | -18…24 | -30…18 | 1 | 43×49 at 18,30 |
| 52 | Right | `10:9A85` | 21 | 1,040 | -25…17 | -30…18 | 1 | 43×49 at 18,30 |

## XSharp comparison

The 12 cases compare 1,176 body visits, 1,092 individual terrain
lookups and 108 CPU/CX4 display submissions. The compiled
`FlameStagControl` starts from the matching accepted hit. Its
`FlameStagTerrain.Resolve` callback uses a two-material flat floor
(0 above, `$3B` at and below the threshold). Every sampled coordinate,
order and value matches the original placed map. The comparison includes
pre-correction and final Q8 positions, speed, gravity, orientation,
ground bit, effect request, pose and animation flags.

The compiled `FlameStagAtlas` sheet matches the source image by hash.
Poses 51 and 52 are outside the temporary crop corrections. The test uses
`FrameSequence.AddFrame`, the atlas hotspots, the transparent key
`5C8BB1` and `Box.Mirror`. A texture-free sheet performs the same
origin subtraction as the two backends. All four sets of opaque coordinates
match by digest. In source, `SyncPosition` takes the Q8 actor origin,
`Entity.PixelOrigin` rounds down and `Animation.DrawOrigin` then adds
the animation offset. Check that offset and actual stage composition
before inferring a rendering discrepancy. The controlled pair covers
X2 only. It changes neither decoded-byte coverage nor full-game parity.

## Regeneration

[Evidence](b402-stag-floor.json) keeps aggregate measurements.
Case rows give stage, relative player X, player floor visit, visit count,
submission count, sampler count and trace digest. Boundary rows give stage,
descriptor, gap, starting fraction, center probe Y, material, attempts,
floor bit, final Y and final fraction. Drawing rows give pose, facing,
source, part and opacity counts, X and Y extrema, last row count, digest,
width, height and hotspot XY. Sample rows give the three case inputs,
visit, pose, pre- and post-contact Y in Q8, upward Q8 speed, gravity,
center sample Y and material, floor and registration bits, edge, opaque
bottom and flags. The coordinates absent during the freeze are null.

```sh
cd tools/parity
python -B native_x2_stag_floor.py --verify
python -B -m unittest test_x2_stag_floor
python -B native_x2_stag_floor.py --verify --rom
python -B native_x2_stag_floor.py --verify --build "$TRUSTED_BUILD"
```

Set `XSHARP_TEST_ROM_X2` for the boundary controls or full replay.
The last command needs the source revision in local history and trusted
Release assemblies with the embedded sheet and portable symbols for
11 checked source files. Use `--write --build` with the same inputs
for regeneration. The image, sheet, tile data and OAM stay out of the report.
