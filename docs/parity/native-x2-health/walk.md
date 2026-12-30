# B99 • The saved X2 walk step decides whether to restart

**A shared walk reset would introduce an X2 error.** When X is already
walking, the first free X2 player visit consumes the next tick of the
same row. [X3 starts a new row](../native-x3-catfish-walk/README.md).
The same walk durations in the two games do not imply the same
recovery rule.

## One bit separates the two outcomes

The [X2 CPU controls](../../../tools/parity/test_x2_health_walk.py)
match the X3 setup with DBR=$06, M=8, X=8, position (512,192), 14/22 HP,
held left and a supplied floor. They run the player action at $08:9611
and enter the item action at $01:D58D just after the chosen moving
visit. This assumes successful contact. The [floor and item
test](README.md) covers the collision query independently. The firing
control sets a long positive timer at +$50 to sample the entire row.

The ordinary [pickup sequence](../native-code/x2/x2-intro-door.md)
saves action $04 and step $02. Each of the 9 or 33 held visits keeps
position, velocity, script, image, ticks and shot timer. At release
$08:DCA9 sets bit 7 of $0A7D. Accepting the pending $84 on the next
player visit restores the saved step via $08:962B. Dispatch now goes
directly to [$08:97CC](../native-code/x2/x2-player-states.md), past
the script installation at $08:97C9.

Clear just that bit **after** release and the restored step is lost.
The new action starts at $04/00, which takes $08:97BA and installs
the first cell. The trial compares every phase with both an ordinary
movement and this isolated change. Values below are image/ticks.

| Contact row | Phases × sizes | Ordinary next movement matched | Forced restart | Same result despite restart |
|---|---:|---:|---|---|
| Neutral | 26 × 2 | 52/52 | 3/1 at $2F:A4F7 | Only phase 26 |
| Firing | 28 × 2 | 56/56 | 13/2 at $2F:A57D | Only phase 28 |

All 108 first free visits move −376/256 pixel. Only four of them
would hide a reset by wrapping naturally.

## The boundary cases

* On moving visit 19 the neutral row holds 10/1 and firing holds 19/1.
  Reversing moves +376/256 pixel and yields 11/3 and 20/3 respectively.
  Release, a matching wall and loss of floor keep the held cell. They
  select idle with +$4F=10, idle with +$4F=0 and fall respectively.
* A firing timer of zero survives the hold. On the first moving visit
  [$08:B93B](../native-code/x2/x2-service-08b957.md) switches back to
  neutral. Contact at 19/2 yields 9/1. Contact at 19/1 yields 10/3.
  Both agree with continuous movement.
* The fifth pre-walk visit takes $08:97A6 and installs $04/00 without
  moving. A pickup at that instant saves zero. A separate control
  supplies an already pending $84 during sustained walking and
  $08:DC73 also saves zero. Both restore that step with the release
  bit set. Both correctly produce 3/1 on the first free movement.

## Compiled counter controls

The [managed test](../../../tools/parity/test_x2_health_walk_managed.py)
reuses the local `999a448e` X2 floor fixture with held left, 14/22 HP
and the neutral row. For each size and moving visit it varies two
private fields in the fixture just before the first free tick. Each
of the 208 runs checks HP, position, the freeze and player gates,
the image and the remaining ticks. The table counts differences from
the native first free cell.

| Counter cleared | Phase 19 | Different among 52 |
|---|---|---:|
| Neither | 11/3 | 0 |
| `x1WalkGunFrame` | 4/2 | 48 |
| `x1WalkGunRemaining` | 10/2 | 32 |
| Both | 3/1 | 50 |

These are comparisons by **moving visit**. X2 at `999a448e` moves on
visits 10 and 40 after contact. The CPU moves on visits 10 and 34.
The [award cadence](README.md) therefore still differs independently
of the pose. The managed controls do not exercise firing or compare
rendered pixels.
