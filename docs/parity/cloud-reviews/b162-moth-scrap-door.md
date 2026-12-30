# B162 · First damage on the approach to the Morph Moth doors

Which actor owns a hit depends on the approach. A controlled fall off the
ledge at X=4704 encounters a Cannon Driver round at (4737,1936).
On the floor below, the same high round passes above X. A second round
12 pixels lower hits him. Neither result identifies the location in
the field report.

## Five independent controls

Use the [checkpoint 3 approach](b166-moth-corridor.md) and its active
camera limits. Refill one event window with the native placement scanner
after positioning the player. All five origins have material `$3B` 17
pixels below the player anchor. The initial camera Y is 1792. Visit 0 is
the first `$00:9785` dispatch after placement. From that point the only
input is the listed pad. The shared scheduler stands in for presentation
consumption and keeps player motion, terrain, damage and actor dispatch
in the CPU.

| X start | Camera X | Pad | First hit | X at hit | Source and position | HP |
|---|---:|---|---:|---|---|---|
| (4672,1855) | 4544 | Right | 53 | (4745,1924) | First heavy round (4737,1936) | 16 → 12 |
| (4740,1967) | 4608 | Neutral | 84 | (4740,1967) | Second heavy round (4750,1948) | 16 → 12 |
| (4800,1967) | 4608 | Neutral | 2 | (4800,1967) | Cannon Driver (4800,1957) | 16 → 14 |
| (4592,1855) | 4464 | Neutral | 4 | (4592,1855) | Pararoid V-1 (4579,1842) | 16 → 14 |
| (4544,1903) | 4416 | Neutral | 46 | (4544,1903) | Pararoid R-5 (4528,1914) | 16 → 14 |

The first three cases put the first door's X=4856 inside the camera
window at the hit. The other two are upstream comparisons.
[Placement indices 146–150](../native-placements/x2.md#stage-01)
are R-5, V-1, R-5, Cannon Driver and the door, in that order.

## Identifying the writer

The first low-seven-bit HP change in every case is `$08:D9E9`,
M8/X16. Each caller reaches `$08:D752`. The direct page at the debit,
pool, selector and reported group/pose separate the candidates.

| Contact caller | D | Pool and selector | Group / pose at end of visit | Descriptor |
|---|---|---|---|---|
| $02:D684 | $1318 | Projectile $01 | $0B / 17 | $DDEC |
| $03:8D6D | $0D58 | Enemy $0C subtype 1 | $0B / 0 | $C2A6 |
| $01:BBE9 | $0D18 | Enemy $10 | $0C / 42 | $C2CE |
| $01:B48B | $0E18 | Enemy $0B | $0C / 4 | $C199 |

* The [Cannon Driver](../native-code/x2/x2-actor-cannon-driver.md)
  is at `$0DD8` during the fall and `$0D58` on the lower floor.
  Both launches on 38 place projectile 1 at (4770,1936).
  On the floor the next allocation on 74 reuses `$1318`
  at (4770,1948). Both hits have strength 4 and the flight
  descriptor. The later impact descriptor `$DDF6` and strength
  2 describe another phase.
* The late trail uses selector `$0D` and group `$0B` in the small
  object pool. At the two hit boundaries it remains at the muzzle,
  in slot `$1818` pose 5 or `$1838` pose 4 respectively. The projectile
  and its trail have different direct pages and positions.
* In the upper comparison an [R-5](../native-code/x2/x2-actor-pararoid-r5.md)
  at `$0D58` is already attached, state 14. The
  [V-1](../native-code/x2/x2-actor-pararoid-v1.md) owns the HP write.
  At the earlier ground position the R-5 at `$0E18` starts its contact
  visit in state 8 and ends in 10. Both enemies can be genuine sources.

Fork just before the first debit and suppress only the candidate's
active byte for that visit. In all five forks the debit disappears,
the lower seven bits stay at 16 and the late trail list is unchanged.
This one-visit intervention tests ownership. It does not model despawning
or later reuse.

The high bit of `$09FF` alone can be misleading. For the four-point
hits, the successive stores are 12 at `$08:D9E9`, 140 at `$08:D9FF`,
140 again at `$00:D4C7` and 12 at `$00:D566`. In these controlled
starts even the no-hit forks write 144, 16, 16. The HUD marker is
independent of which enemy made contact.

## Repetition

Run `python tools/parity/test_x2_moth_scrap_door.py -v`
with `XSHARP_TEST_ROM_X2` set to the approved USA image.
The [five cases](../../../tools/parity/test_x2_moth_scrap_door.py)
check the first debit, a one-visit negative control and the native
hitbox pointer. The positions are controlled starts, separate from
a movie or screenshot. The [Garakuta effects and linked shots](b162-moth-scraps.md)
provide an additional candidate family earlier in the stage.
