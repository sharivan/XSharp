# X3 USA Parasitic Bomb

Blast Hornet grants slot 2. The selection records at $06:B38D and
$06:B398 dispatch to attacks $08 and $11. The weapon costs one point
($06:B356) with no extra charged debit ($06:B36C). The high byte at
$1FBE retains the ownership bit even at zero energy. Gravity Beetle
checks that bit at load time to select directory 15 in the
[shared stage package](../../levels/native-stage-variants.md).

## Normal projectile and carrier

* $01:96EA launches a single horizontal shot at three pixels per update.
  $06:B925 has half extents 13 by 12. On a $80 response,
  $01:974E restores mode two and spends one visit without motion.
  With byte A and index registers, horizontal speed keeps its sign.
  The shot stays gated. See the [contact controls](../cloud-reviews/b167-x3-bomb.md).
* $04:CEDC reads attack column 8. $04:D00E links the special receivers
  instead of subtracting their response byte from HP. $02:DE63 tests
  the link. Carrier bit 6 selects the full integer position copy.
  $01:9761 changes the attack to $1E, issues command $3B and selects
  the wrapping sequence. An eligible second receiver can already
  take damage on that visit using the $06:B925 box. Images
  4 through 12 take three ticks each. The end marker hands off to
  selector 2 with the 16 by 16 half extents at $06:B92F.
* $82 (receiver 03) seeks for up to 180 updates. $01:9927 compares
  horizontal and vertical distances separately in enemy slot order.
  $84 (04 and 05) stays in place. $86 (06) rolls with acceleration
  32/256. Both use the 240 counters at $06:B939.
* The engine holds the captured actor and its owned parts during the
  link. On removal the host follows its ordinary break path.

## Charged weapon

$04:B753 checks held charge and a whole energy point. Four targeting
records can occupy the corners at $06:BA62. $01:B025 excludes targets
already held by another cursor. $01:AD8B closes the last gap when either
axis is within five pixels. $01:AE1C launches a bee after the lock delay.
Each successful allocation spends energy separately. $01:AEB5 gates
damage on reaching the cursor. $06:BA5A and $06:BA5E describe the boxes.

The X3 package reads the 49 poses in assembly 6, the VRAM transfers
at $05:DFDC, palette $0C:AFC0, animation scripts at $3F:8459 and the
two 32-direction tables at $06:E10E. The build validates the combined
payload against a fixed digest. No ROM is needed during play.

## Verification scope

Run LevelSmoke on X3/01 checkpoint 0 with --parasitic-bomb and repeat
with --original-object-slots. Scripted input exercises attachment,
suppressed updates, the 27-tick wrap, the three carrier paths, four
cursors, a single charged hit and release against controlled receivers.
The source tests verify selectors, pose data, box bytes and velocities.
This is functional coverage. Native movie timing, additional small
effects, reflected bee physics, pose-dependent launch delays and the
full receiver roster still need comparison.
