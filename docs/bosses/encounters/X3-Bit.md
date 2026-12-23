# Bit in the X3 Maverick rooms

The level keeps event $46 at room offset (160,160). The X3 bosses module
uses the existing event in stages 01 through 08. The officer has no
separate map. The player must finish crossing the entrance before the
session can admit the officer. See [stage variants](../../levels/native-stage-variants.md)
for inventory, retries, the last-hit column and the Doppler I decision.

## X3 USA evidence

- $07:8F43 dispatches the controller. $07:8F85 tests admission. $07:8FC7
  and $07:900E start the room lock and the drop from (208,-32) at +3.
  $07:9053 uses selectors 4, 6 and 0. $07:90E5 fills 32 HP in steps
  spaced two updates apart. Music switches to $1A.
- $07:9116 and $07:91AF drive combat. Selector 2 releases on flag $40,
  then selector 3 recovers. Below 16 HP a second throw follows a 40-tick
  pause. The jump count is 3 + (random & 3). $07:93FD starts at -7.
  Gravity adds 1/4. On descent the vertical test at $02:DAB8 admits
  offsets from -24 through +23. Selector 1 precedes the +/-4 dash.
- $07:941E and $07:943C use event $2A. The ring ($39:AA8F) captures
  X and counts six input edges in 30-tick windows ($39:AC3C).
  The flame ($39:AC7A) follows the dash. The fireball ($39:ACE0) holds
  for 20 ticks and turns periodically. See $02:E11F and $06:E18E.
- $06:E3E7, $06:EA49 and $06:E87B identify the health, contact and
  resistance data. $07:9187 distinguishes retreat from destruction.
  $07:939B and $07:93F2 update the officer result. The retreat uses
  the alternating movement at $05:A9CB. The room restores the stage
  music and the original Maverick registration on both paths.

The build reads the existing graphics via load 16 ($08:9145), the
palette at $0C:EE48, 23 pose records from $0D:AE1D, the animation
script at $3F:C36B and messages $38 through $3A via $39:C1BC.
The test compares the palette, pose records, script, dialogue bytes
and all 38 resistance entries to the supplied USA ROM.

## Regression coverage and limits

The two headless LevelSmoke cases use the installed levels and four
acquired weapons. They position X before the entrance, cross by input
with invulnerability enabled and check the dialogue, health fill, three
attack types, session result, projectiles, exit and final boss reference.
Buffalo uses a synthetic lethal hit to exercise retreat. Hornet applies
29 setup damage and fires a real Frost Shield at close range for the last
three HP. These checks cover room integration, not a controller-only
playthrough or a frame-by-frame match.

Retry dialogue currently uses the saved encounter instead of a separate
$1FB2 presentation flag. The destruction uses the shared boss explosion.
Fireball trails, live capture and escape timing, sound timing and full
movie parity still need verification. [Byte](X3-Byte.md) shares the room
lifetime and has a separate controller and admission rules.
