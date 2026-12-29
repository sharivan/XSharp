# B73. X inside Crystal Snail's trap

**X still has a display record when the crystal has finished growing.** A stage-six left-wall control keeps both records on every sampled growth visit. It also exposes separate differences in how the player moves with the crystal and which camera axis shakes.

## First differences to check

The source comparison uses XSharp snapshot `999a448e`.

| First visit | Native CPU | XSharp source |
|---:|---|---|
| 31 | A queued $96 changes X to action $16 and selects player script $6D. | `Player.cs` lines 5437–5451 save the prior pose and stop animation. `CrystalSnailShot.cs` lines 218–225 enter capture with no dedicated player pose request. |
| 36 | The crystal is at growth age five. Both the player and trap pass the CPU display check. | `CrystalSnailShot.cs` line 221 requests `hidden: shot.Age >= 5`. `Player.cs` lines 5463–5472 set visibility false for this request. This can leave the shell empty. |
| 42, jump branch | Player Y is 666 + 33/256 and trap Y is 667 + 16/256. The player follows the previous integer height. | `CrystalSnailShot.cs` lines 186–197 and 218–221 use the advanced projectile position for the player Y. |
| 55, jump branch | The camera adds three to **Y** while X stays at 5376. | `CrystalSnailShot.cs` lines 31 and 203–207 return a horizontal offset from an otherwise similar duration, amplitude and divider. |

The [CPU tests](../../../tools/parity/test_x2_snail_capture.py) check submission order, attributes, origins and frame selectors. They stop before the coprocessor request. They establish neither final sprite priority nor transparency, blending or which pixels survive clipping. The player and trap can be traced independently before investigating those later stages.

## Reproducing the room

Use the existing stage-six exposed-idle fixture, native foreground and boss slot. Supply boss X 5558, Y 681, hurt countdown 24, seed 1, player (5398,687) and camera (5376,512). The separate facing controls use X 5424 and boss X 5584 at the same Y. The player display flag and stage attribute are initialized by $08:9573. Then the controlled position, active state and speed limits are applied. The key $30 pair is checked through an independent room-load callback. Timing starts at the first $00:CE73 pass. Every visit uses the default input mapper and the player, projectile, actor, foreground, camera and small-object passes. The room-entry trip and video timing are outside the control.

* Visit 7 reserves three $0B projectiles in ascending slot order at (5521,681). The directions are 3, 2 and 1. The projectile scan has already run.
* On 30, $1318 reaches (5411,674). Its zero-damage contact sets the room latch to 8 and requests $96. X still has 16 HP and the previous pose.
* On 31, X accepts action $16. $02:DB1E copies the player facing and integer position into $1318, changes its descriptor to $06:A153 and uses script 1 on sheet $30.
* On 41, the previous floor flag selects hold with 50 presses left. The other two shots are still separate records.

## CPU display order

From visits 31 through 41 the native packer receives $1318, $1358, $1398, $0D18 and $09D8 in that order. The player record follows the three traps and boss. The probe mirrors only the count at $6620 between stores. It checks the 16-byte record offsets and stops before $00:D29D. Clearing only player +$0E on a fork removes the final record and leaves the trap record unchanged.

| Object | Sheet | Frame selectors | Packed low flags | Low index | Mirrored bit |
|---|---|---|---|---|---|
| X | $00 | $33 on 31–38, $34 from 39 through 41 | $22 | $00 | $40 right or zero left |
| Capturing trap | $30 | $07 on 31, $08 on 32–33, $09 on 34–35, $0A on 36–37, $0B on 38–41 | $2A | $48 | follows X |

The flags include the palette selection. These controls compare bytes in the submission header, without reading out color values.

## Jump and camera response

Hold Jump on 22–27. The same volley captures X on 30. X and the trap both show integer Y 666 on 31 while retaining fractions 33 and 208. At 41 the previous floor flag is clear, so the trap arms two bounces. During bounce $02:DBAD copies the trap's old integer Y into X before $02:DBB2 advances the trap. The player fraction stays 33. This includes the visit that enters hold.

On 54 and 62 the previous terrain result requests a vertical shake via $08:DFA9. The timer is 30 before the same visit's camera update and 29 afterward. Amplitude is three, divider one. The first visit toggles the phase without adding an offset. The next adds three to the foreground Y. The controlled room camera stays at X 5376 throughout. The tests stop after both contacts and make no inference about final screen composition.

## Escape and injury

An edge means a nonzero newly mapped word. Two simultaneous new buttons spend one count. Holding both spends nothing on the next visit. An edge in either byte counts. On each accepted press only the trap shifts one pixel right in this room, then X is sampled again on the next pass.

Alternating raw $8000 and $4000 on 42–91 gives 50 fresh edges. On 91 the room latch clears and $88 is queued while X still has action $16. On 92 X falls, the trap requests nine fragments and sets retirement mode four. The trap still reaches the display list that visit. Its record disappears on 93. X enters landing on 94.

For the damage control relocate only the boss X before 42. At distances +11, +12, +21 and +22 from X, the damaging receivers are respectively $C628, $C61E, $C61E and none. A four-point hit leaves 12 HP and queues $8E. The active trap sees action $0E on 43 and clears the latch with 50 presses still available. The burst is on 44. X has already moved upward while the trap stays at Y 687. No escape request overwrites hurt.

A four-HP variant is different. The lethal request $8C selects player death on 43 and sets $1F26 **before** the projectile scan. The held scheduler resubmits the positive slot without advancing its release check through 45. A direct active-scan control on this same state reaches the normally skipped zero-HP release. The five-HP variant follows ordinary hurt. A forced stage exit also releases the latch. Breakup capacity affects only the number of fragments, with zero, one, eight and nine free slots all reaching retirement.

See the [annotated path](../native-code/x2/x2-shared-02db1e.md), [projectile dispatcher](../native-code/x2/x2-pool-fa37-0b.md), [display packer](../native-code/x2/x2-service-00d25a.md) and [camera control](../native-code/x2/x2-shared-08df87.md).
