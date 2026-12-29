# B51 · X2 Strike Chain against the wall laser

**At the candidate wall, an ordinary hit defeats the four-HP
laser. A charged hook needs four successive contacts.** XSharp
`999a448e` leaves two HP on the ordinary path and defeats the
target on the first charged hit. Replacing damage alone still
starts the hits late on every route.

## Which laser

The [placement search](../native-code/x2/x2-shared-07df4f.md)
examined 32 direct markers in 13 stage streams. Stage 09 event 75
is the only right-facing candidate with two higher mount requests
to its right in the tested window. Event 75 is type 3, ID $2D,
parameter $41 at (1832, 1312). Events 74 and 84 are supporting
evidence. The player report does not uniquely establish a stage.
This test isolates the direct laser and keeps the packaged terrain.

## Separate attachment, facing and damage

1. **Wall.** The USA CPU runs $07:DF20 (file $03DF20) and
   $07:DF24 with D=$0D18, DB=$06, M8/X8. The first movement
   reaches 1831. On visit two, +$2B bit 1 is set and X stays
   1831. The compiled body goes 1831, 1830, 1830, 1830 as
   `BlockedLeft` goes false, true, true, true. Inspect the last
   pixel of the terrain correction before changing the marker.
2. **Facing.** The [laser shape](../native-code/x2/x2-actor-barite-laser.md)
   at $06:CD8A (file $034D8A) has offset −3 and half-width 8.
   Facing right puts the center at 1834 and the inclusive edges at
   1826 and 1842. `BariteLaser.Shape` already flips the offset.
   `Entity.Hitbox` mirrors the result again because `DefaultDirection`
   is left. At the managed anchor the interval is 1819–1835.
   Both width and facing matter. Check other callers of the shared
   shape before choosing where to apply the one mirror.
3. **Damage.** At $08:DAD4 (file $045AD4), D=$0D18,
   X=$10D8, DB=$06, M8/X16, row 3 reads $06:F4D4 for
   weapon $0C and $06:F4DD for $15. The values are 5 and 1.
   The compiled base damages are 2 and 4. The compiled row
   `X2CommonDamage.ClassThree` already contains 5 and 1 at those
   indexes. Check the receiver path for this laser before changing
   a global weapon constant. See [survival and reflection](../native-code/x2/x2-shared-08db02.md)
   for other receivers. Bosses and invulnerability need their own rules.

**Edge test.** The ordinary shape $06:B790 has radius 5 and the
charged shape $06:BA17 has radius 8. Fork the incoming hook at
age 7 on the near ordinary path and age 20 on the far charged
path. Center 1847 or 1850 respectively gives contact. Offsets
−2, −1 and zero hit. Offsets +1 and +2 miss. This distinguishes
an inclusive edge from strict overlap.

## Four paths through release

Age zero is the first weapon pass after a falling request.
X faces left at Y=1318. The attack checks the incoming tip before
the late hook step. HP is listed after each contact. Debit excludes
the initial $80 launch cost. Drops count the charged request
at $01:A866 separately from enemy loot. End X includes the pull.

| Start X | Form | Source | Hit ages | HP | Debit | Drop age | End X | Visits |
|---:|---|---|---|---|---:|---|---:|---:|
| 1888 | ordinary | CPU | 7 | 0 | 128 | – | 1852 | 25 |
| 1888 | ordinary | XSharp | 9 | 2 | 128 | – | 1888 | 11 |
| 1888 | charged | CPU | 15, 16, 17, 18 | 3, 2, 1, 0 | 64 | 18 | 1858 | 25 |
| 1888 | charged | XSharp | 16 | 0 | 16 | 16 | 1858 | 25 |
| 1923 | ordinary | CPU | 16 | 0 | 128 | – | 1923 | 37 |
| 1923 | ordinary | XSharp | 18 | 2 | 128 | – | 1923 | 20 |
| 1923 | charged | CPU | 20, 21, 22, 23 | 3, 2, 1, 0 | 64 | 23 | 1857 | 37 |
| 1923 | charged | XSharp | 22 | 0 | 16 | 22 | 1857 | 37 |

A surviving hit goes to routine 8. A lethal hit goes to 6.
Ordinary routine 8 requests cleanup instead of continuing to the
wall. Charged contact returns to the saved phase, so a live
receiver can take damage again on the next visit. The near fourth
hit occurs in phase 6 while X begins moving. The far ordinary
hook reverses and returns. See also [B65](b65-strike-commands.md).

## Eight independent settings

Each cell counts **different shared visits / missing visits /
extra visits**. Compare the hit flag, both HP readings, active
state, X of the player, contact debit and charged drop request.
While live, also compare routine, phase, tip X and Y, timer,
contact and material. Storage after release has no managed peer.
The initial allocator and the control constructor are outside
this comparison. Mask 0 uses the existing damage and collision
logic. The three switches operate solely in the test fixture.

| Mask | Row 3 | Single mirror | +1 anchor | 1888 ordinary | 1888 charged | 1923 ordinary | 1923 charged |
|---:|---|---|---|---|---|---|---|
| 0 | – | – | – | 4/14/0 | 4/0/0 | 4/17/0 | 4/0/0 |
| 1 | yes | – | – | 3/0/0 | 5/0/0 | 3/0/0 | 6/0/0 |
| 2 | – | yes | – | 3/15/0 | 4/0/0 | 2/19/0 | 4/0/0 |
| 3 | yes | yes | – | 2/0/0 | 0/0/0 | 0/0/0 | 5/0/0 |
| 4 | – | – | yes | 4/14/0 | 4/0/0 | 4/17/0 | 4/0/0 |
| 5 | yes | – | yes | 3/0/0 | 5/0/0 | 3/0/0 | 5/0/0 |
| 6 | – | yes | yes | 2/16/0 | 4/0/0 | 2/19/0 | 4/0/0 |
| 7 | yes | yes | yes | 0/0/0 | 0/0/0 | 0/0/0 | 0/0/0 |

Only mask 7 matches all 124 reference visits. A single mirror
without the extra pixel suffices on two of the four paths when
combined with row 3. The other two exercise the exact boundary.
The +1 control isolates a correction at this wall. It does not
establish a general coordinate offset.

## Reproduce

The [comparison](../../../tools/parity/native_x2_strike_laser.py)
checks the stage digest, 20 source documents and compiled symbols
at `999a448e642383ac27becbd99b747a622864db12`. It uses the real laser, collision,
`Weapon.Hit`, hook state machine and terrain probe for 861
managed visits. The fixture calls the steps explicitly, uses a
fixed gun offset (−25, −8), applies the pull, counts item requests
and omits loose pickups, other actors, full player motion and
rendering. The power assignment follows the damage branch of
`Sync`. The diagnostic switches leave the assemblies unchanged.
The independent CPU series uses the approved X2 USA image. These
tests do not certify the full stage or the screenshot.

Run `python tools/parity/native_x2_strike_laser.py` for the public
[receipt](b51-strike-laser.json). For both live paths, set
`XSHARP_TEST_ROM_X2` and `XSHARP_TEST_CLOCK_BUILD` to the private
image and the .NET 9 XSharp.Tests output directory with portable
symbols and the X2 enemy assembly. Add `--compare` to verify both
inputs or `--compare --write` to regenerate the report and receipt.
