# B162 · X2 USA Morph Moth scrap contacts

The report identifies a corridor, an orange door and several pieces at
different heights. It supplies no world coordinates, scene dump or actor
list. Keep the candidates separate. The tests here use the actual
[Garakuta Robot](../native-code/x2/x2-actor-garakuta-robot.md) actor
and a controlled placement. They establish one way **the same graphic**
can be harmless or deal damage. Attribution of the screenshot remains open.

## The first HP change

Start with [stage 01 marker 112](../native-placements/x2.md#stage-01)
at (3856,1680), selector 3/$16. Use the stage foreground, a fixed camera,
RNG seed 7638 and an unarmored player with 16 HP, descriptor `$06:A153`
and anchor (3936,1695). Visit zero initializes the body at `$0D18`.
The clock is the visit number modulo 256. The visits include weapons,
enemy projectiles, enemies and the late small-object dispatcher. X's
position and the clock are controlled independently of the player loop.

Move X onto the grounded actor at (3862,1695) on visit 13. The actor
uses descriptor `$C491` and calls `$08:D752` from `$07:A467`.
At `$08:D963` the active direct page supplies damage 1. At `$08:D9E9`,
D=`$0D18`, M8/X16, `$09FF` first changes from 16 to 15. At
`$08:D9FF` that byte becomes `$8F`, with the high bit requesting a HUD
refresh. `$0A62` is 1 and `$0A7B` is `$8E`. The four damaging piece
controls below produce the same writes with their own direct pages.

In a separate run leave X in place and request an ordinary Spin Wheel
at 14. Layer breaks occur at 81 and 92. Moving X onto (3895,1695)
only on either break keeps 16 HP. Both weapon results branch around
body contact. The body has 6 then 10 HP for the new layer.

## Two uses of each pose

After the selected break, vacate the wheel slot and clear its outstanding
`$1F1E` request. Move X to (3780,1668) while the native repair steps run.
Make each contact control on its own fork. The two layers are separate
runs. The second retains the wheel through the second break.

| Layer | Group $1F pose | Late effect slot | Returning slot / subtype | Descriptor | First damaging visit | Piece anchor | X anchor |
|---|---|---|---|---|---:|---|---|
| 1 | 9 | $1858 | $1318 / 0 | $DE26 | 175 | (3980,1758) | (3982,1726) |
| 1 | 10 | $1838 | $1358 / 1 | $DE30 | 176 | (3865,1757) | (3873,1744) |
| 2 | 11 | $18B8 | $1318 / 2 | $DE3A | 171 | (3963,1757) | (3965,1729) |
| 2 | 12 | $1898 | $1358 / 3 | $DE44 | 172 | (3814,1757) | (3819,1745) |

* Late selector `$2B` runs at `$01:F068` in 32-byte slots. Its two
  attempts on each break use poses 10 then 9, or 12 then 11. At 104
  and 112 in the first branch and 132 in the second, place X both at
  each moving effect anchor and at the corresponding mirrored contact
  center. Only the distant body reaches the contact routine. All eight
  trials retain 16 HP.
* Enemy projectile `$04` runs at `$07:E509` in 64-byte slots.
  The two allocations occur at 173/174 or 169/170. Initialization
  follows one visit later and cannot debit X. The following home step
  advances the piece toward the owner, then calls `$08:D752` from
  `$07:E5C4`. The first damaging visits above are these home steps.
  The actor reclaims both slots on 257 or 242, respectively.

Visual group and pose identify the submitted frame. The late effect and
the returning projectile need different collision policies even with
the same pair. Pixel placement and the camera view in the report still
need a matching scene.

## Bounds, width and priority

For a left-facing piece, the local centers are (+2,−33), (+8,−14),
(+2,−29), (+5,−13), in subtype order. Right facing negates the X offset.
The half sizes are (4,4), (6,7), (6,6), (6,6). The tested player uses
center (0,−1), half size (6,14). The 64 isolated projectile controls
include all four exact summed edges and exclude one pixel beyond each
edge, for all four subtypes and both facings.

An X difference from the owner of at least two pixels branches from
`$07:E5AD` over the width change. The first home steps enter contact
with M16/X16, so the status word `+$0E=$8000` passes the gate despite a
zero low byte. The ordinary descriptor comparison restores M8 before
damage. If a gate blocks comparison, the instruction at `$08:D797`
instead consumes the byte at `$08:D799` as the high immediate and falls
through to `$08:D79A`. In the visit 175 controls, setting `$0A62`,
`$0A60` or the high neighbor `$1F1E` to 1 leaves A=0 at
`$08:D7A3` and scans nine empty weapon slots. Clearing the full status
word skips those slots too. Both `$0000` and `$FFFF` as the word read at
`$06:30A5` give the same result here. These are controlled device inputs.
No value is inferred for that bus read in other contexts. A Y-test
entry on visit 207 reaches M8/X16 and returns directly on a blocked gate.

The protected body still hurts X before the odd-clock presentation
test at `$07:A474`. Visit 175 at (3871,1695) gives D=`$0D18`, body HP
127 and final presentation byte 1. At 207, X at (3864,1683) takes one
point from `$1358`. Clearing only its low status byte transfers the
debit to `$0D18`. At 256 both pieces and the body overlap X at
(3834,1663). The winner is `$1318`, then `$1358` if the first gate is
disabled, then `$0D18` if both are disabled. Each case has one HP debit.

## Scope and repetition

The [stage directory](../native-placements/x2.md#stage-01) places
Garakuta at indices 47, 58, 98, 105, 111, 112, 119 and 126.
The rightmost initial X is 4176. The [boss corridor](b166-moth-corridor.md)
has an ordinary door at X=4856. A door alone cannot place the report at
marker 112. The [first Pararoid room](b96-moth-finish.md) separately
records player contact with the released body on +959.

With the approved X2 USA image, run
`python tools/parity/test_x2_moth_scraps.py -v`.
The [probe](../../../tools/parity/native_x2_moth_scraps.py) keeps
the controlled inputs distinct from the [contact assertions](../../../tools/parity/test_x2_moth_scraps.py).
The test does not replay a player's route or establish which entity
the engine displayed in the reported scene.
