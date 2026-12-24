# Stun and rescue shots in the X1 Intro

Vile fires two `$16` stun shots from the enemy projectile pool. Zero later
fires two `$1C` rescue shots from the player weapon pool, reusing `$1228`
after the first shot retires. All sample numbers below refer to [clip 6](6.json).
Submission means bit 7 at `+$0E` is set on an occupied record.

## Vile's stun shots

`$83:D725` allocates a round with the previous occupant's fractional
coordinates and animation bytes. `$81:B3E3` initializes assembly `$52`
and returns. Both updates keep the sprite hidden. The first movement
at `$81:B444` tests the previous position against the 64-pixel lifetime
margin at `$82:806E`. After movement, `$82:80B4` tests the smaller draw
window with margins of 32 pixels horizontally and 16 vertically.

| Clip 6 | First stun shot, `$1428` | Second stun shot, `$1468` |
| --- | --- | --- |
| Allocated, then initialized while hidden | 692–693 | 792–793 |
| First movement and submission | 694 | 794 |
| Submitted | 694–1547 | 794–927 |
| Attached to X | 781–1547 | Never |
| Hidden after leaving the draw window | — | 928–945 |
| Slot free | 1548 | 946 |

The shots overlap in time. At 794 the first follows X and the second
begins moving independently. Zero's first impact frees the attached
round at 1548. Its ID and position survive in the vacant record.

[The stun audit](../../../tools/parity/x1_intro_stun.py) matched 1,010
occupied records in the continuous replay. Of these, 988 have the
submission bit set and 22 are hidden. The comparison checks the slot,
fractional position, pending status, attachment and visibility. Clip 6
now also checks the selected animation and frame after allocation.

The initial script at `$AF:C755` holds images 53 and 54 for two ticks
each. The hidden initialization consumes no ticks. The contact path at
`$81:B47B` selects `$AF:C75D` and advances it immediately. This leaves
one visible update of image 55 at contact. Images 56, 57 and 55 then
repeat for two updates each. Keeping the flight animation attached to
the player previously left a small round sprite on X.

Assembly `$52` uses eleven 8 × 8 pieces per shock image, with three
source tiles AC, C0 and C1. The existing Vile sheet stores the three
tiles mirrored. The renderer reverses that orientation when applying
each part's native flags. The assembly test reads the 33 records from
the X1 ROM through the frame table at `$8D:9533`.

## Zero's rescue shots

* In USA revision 1, `$88:A744` calls `$82:833E`, which scans eight weapon
  records at `$1228` with stride 64. It writes type `$1C`, owner, facing
  and the integer position 22 pixels forward and 3 up. The fractions
  survive reuse. In this recording both shots retain X = 192/256 and Y = 0.
* `$81:A5CA` initializes assembly `$0E`. `$81:A632` interprets the five
  two-tick entries at `$AF:AB41`. `$81:A658` starts `$AF:AB52`, moves five
  pixels per update and advances the image timer on the first flight tick.
* Armor receiver `$86:CF3B` and projectile `$86:C046` give integer X centers
  of 7372 and 7348 at the first contact, with half widths 8 and 19.
  Inclusive overlap is four pixels. The midpoint is X = 7366. The vertical
  overlap covers the shot, so Y stays 420. This uses the same geometry as
  the existing full-charge controller. On the following update `$81:A6BC`
  copies the saved integer contact from `+$33/+$35`, clears enemy shots
  via `$84:A290` and starts the impact sequence at `$AF:AB60`. The terminal
  bit advances the controller to retirement before `$81:A705` frees it.
* `$82:80B4` rejects the second round at the right edge plus 32. It occupies
  the hidden retirement slot for one update.

| Clip 6 | First shot | Second shot |
| --- | --- | --- |
| Allocated, no submission | 1504 | 1935 |
| First movement | 1515 | 1946 |
| Submitted | 1505–1574 | 1936–1978 |
| Last occupied sample | 1574 | 1979 |
| Slot free | 1575 | 1980 |

The first hit selects phase 8 on 1547. Sample 1548 uses X = 7366.75.
The music transfer holds the state from 1549 through 1565. The second
shot travels past the rising armor. It reaches X = 7539.75 when camera
left is 7251.

## Checks

[IntroRescueShotTests](../../../XSharp.Tests/IntroRescueShotTests.cs)
uses the recorded logic transitions in [rescue.csv](rescue.csv)
and checks allocation, fractional position, hidden states, transfer hold,
retirement and reuse. A separate test varies the target position.
[The rescue audit](../../../tools/parity/x1_intro_rescue_shot.py)
compares the weapon slot, position, pending flag,
visibility, controller phase, step, image and timer. It ignores stale
animation bytes only on the allocation update. The continuous replay
matched 116 occupied samples, including 113 submissions. The two
allocations and the second shot's last occupied sample account for
the three hidden records.

[IntroRescueShot.Sync](../../../XSharp.Enemies.X1/Enemies/Functional/IntroRescue.cs)
selects the actual `Blast` cell from the controller on each initialized
update. Assembly `$0E` anchors the seven images near the tail of the
shot. The former single centered crop displaced the projectile even on
updates with the correct flight image. The impact reuses cells 0 and 1.

## Normal-speed video checks

[The layer tests](../../../tools/parity/test_x1_intro_portrait_pixels.py)
compare the supplied sheet cells at the recorded actor positions with
the following video sample in RGB555. The assembly comparison and the
replay trace check pose selection separately. All 3,107 inputs and the
initial state of clip 6 passed the tracked fields with transfer timing.

In [the replay report](slot-replay.json), the `level` SHA-256 on a run
takes precedence over the top-level hash. The new `transfers0` and
`transfers6` runs used the current level, whose manifest adds stage
music command 17. The remaining runs retain their historical level
hash. The continuous and isolated runs compare identically on the
3,107 common updates, including the actor roster.

| Actor | Submitted | With exposed pixels | Pixels checked |
| --- | ---: | ---: | ---: |
| Rescue shots | 113 | 102 | 26,490 |
| Stun shots and attached electricity | 988 | 972 | 154,658 |

The drawing window extends beyond the visible screen. In addition to
screen clipping, two overlapping effects matter. The first attached
shock covers part of the second flying round in 15 samples. Zero's
first blast covers part of the shock in another 12. The test uses
the occupied slots and actual opaque pixels to resolve these overlaps.
It checks the front layer independently. These counts measure source
art against native video, with no claim of end-to-end GPU equivalence.
