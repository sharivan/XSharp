# Crystal Snail contact and shell presentation (B73–B76)

## Capture near the side walls

The original six-shot probe launches the two opposing fans through one another. Their fast, medium and slow paths cross on visits 11–12, 18–19 and 27–29. Each occupied slot follows its isolated control through visit 108. No shot cancels its opposite.

The fast pair reaches the wall on visit 32. $02:DA29 checks X at the new shot center before the terrain routine moves that center back inside the arena. The west shot checks at X=5400 and clips to 5402. The east shot checks at 5608 and clips to 5605. In both directions X is captured at separations 13 and 14. Separations 15 and 16 are clear. Checking only the clipped center used to catch X at 15. On a miss, visit 33 selects the wall response. Visit 34 places the splash eight pixels toward the surface at 5394 or 5613. The impact retires on visit 59 and vacates the slot on 60.

Only the first accepted shot owns the player. The other shots continue moving. The previous capture hid X on visit six. The trap now leaves X visible in the held pose, including the damage image at visit ten without enabling ordinary damage recovery. During a bounce $02:DB82 takes the preceding integer Y before moving the shot. The player's stored fraction and the shot's fraction have separate owners. The original starts the two vertical shakes at 36 and 53. The release checks cover interruption as well as the ordinary escape counter.

## Published orientation and plume

The three shell bands are a single displayed page. $07:BE4C publishes the finished angle before $07:BE58 subtracts the next rate. On spin-up the source marker changes at ages two and three. The completed plume page is visible at three through five. The controller now presents the previous complete angle and the plume together. Both facings have separate rotation checks.

The local resource builder obtains two 48 by 48 pages from the verified source. Both rotating poses pivot at (24, 24). Direct poses retain the seven- and five-pixel offsets in the source cuts. During the five-rebound terrain test, the final aligned page displays zero while the next stored angle is 504. The following taller contact box moves the center from Y=686 to 681, keeping the bottom at 703. The stage and rematch use the same rule.

The detached shell is a different object. $07:BFC0 replaces the integer coordinates but retains both bytes of fractional position from its reserved slot. With a clear slot or one previously at fractions (81, 192), the first upward visit, floor contact and rebound differ. At age 45 both touch Y=686 with respective fractions 64 and zero. At 46 both rebound to Y=684. Small trail particles use the separate small-object pool and retain their own fractions.

## Verification limits

`test_x2_crystal_snail_display.py` runs the X2 USA routines against the local source. `X2CrystalSnailCaptureTests`, `X2CrystalSnailProjectileTests` and `X2CrystalSnailTerrainTests` exercise the managed actor, projectiles, resource pages and both rooms. These tests do not reproduce a full player recording or certify the final composited image. Keep B73–B76 in testing for the complete trap colors, transparency, layer order and rotated pixels in an uninterrupted encounter.
