# B167 · Storm Tornado and Mole Borer in X1

The ordinary tornado contacts the same body on **73 visits**. Only
**13** of those contacts reduce HP. During recovery the CPU still
processes the weapon response, then restores the receiver's HP. A
second body cannot take that same nonlethal hit. The distinction
becomes visible in a compiled XSharp comparison at b278f85d. The
second body takes damage at age 17 where the CPU waits until 21.

## Starting conditions

The [CPU observer](../../../tools/parity/native_x1_storm_contacts.py)
uses X1 USA v1.0, stage 03, the foreground and marker 5 from the
[Mole Borer fixture](../../../tools/parity/test_x1_mole_borer.py).
The actor starts at (416,2476) with the ordinary $2C initialization.
Set the camera to (288,2460) and supply a fixed player at the offset
below, facing the actor. The movement, terrain and drilling code run
on each actor visit.

Set selection 10, its dependent player byte, charge request zero or
four and resource word $1F8F = $DC00. Run $81:93A8. The ordinary
release leaves $DB00 and the charged release leaves $DA00. Both
initially reserve just $1228 and increment the shot count once. Age
zero is the first $80:D3F3 weapon sweep. The charged version adds
$1268 in this sweep. Both use ID $14, with subtypes zero and $14.
Each sweep precedes $80:D546 for each chosen receiver. The test clears
transient queues and tracks dispatches without executing the playback,
effects or full stage scheduler.

| Shot | Player offset | Body lookups | Ages reducing HP | Final HP |
| --- | --- | --- | --- | ---: |
| Ordinary, from behind | −88,+32 | 16–20 and 24–91 | 16 then 24 through 90 by six | 47 |
| Ordinary, from the front | +98,+32 | 24–73 | 24 through 72 by six | 51 |
| Charged upper half | −30,+80 | 2–32 | 2 through 32 by six | 48 |
| Charged through the drill | +42,+80 | 2–46 | 2 through 44 by six | 44 |
| Charged lower half | −30,−80 | 4–34 | 4 through 34 by six | 48 |
| Both charged regions | −50,+15 | 1–14 | 1, 7, 13 | 54 |

The [ordinary shot](../native-code/x1/x1-pool-f6a5-0b.md)
in the first row stays at X 344 through age 65. At age 20 its
descriptor is $BF1C and the body reaches X 421. On ages 21–23 the
moving body clears its edge. At age 24 the tornado widens to $BF20
and reaches the body again at X 426. From age 66 it travels eight
pixels per update. The last accepted debit is at 90.

The frontal shot reflects from the drill on ages 1–23 before reaching
the body. The charged frontal shot reflects on 1 and 47–49. In the
last row, all three HP losses occur on odd visits without an $82:808F
drawing call. At age 13 the upper slot wins. Repeating the receiver
with only that slot's +$30 set gives $1268 the same two-point hit.
The [charged halves](../native-code/x1/x1-pool-f6a5-14.md) can
therefore overlap the body together and share one shot count.

## Which state survives the scanner?

[The actor](../native-code/x1/x1-actor-mole-borer.md) saves HP at
+$0B. At $83:BF5B it calls $84:9B43 with row 9 and descriptor
$86:CE79. At $83:BFA0 it calls again with row 0 and the drill
descriptor at $86:CE83 plus four times the pose. The scanner strips
the HP marker and uses the first eligible overlapping weapon. At
$84:9E40, M is 8, indices are 16 bits, DB is $86 and X identifies the
weapon. Add the row word at $86:EF37 + 2 × row and the weapon ID
directly to $86:EF37.

| Part | Ordinary ID $0B | Charged ID $14 | Nonlethal response |
| --- | --- | --- | --- |
| Body | $86:F078 = 1 | $86:F081 = 2 | Weapon routine 8, +$30 = 1 |
| Drill | $86:EFC4 = $80 | $86:EFCD = $80 | Weapon routine 4, +$30 = 1 |

At age 16 from behind, the body has 60 HP. At $84:9EA4 the byte
is $BB, indicating 59 with the high bit set. $83:BF6F seeds recovery
to six, $83:BF81 spends its first tick and the drill scan removes the
HP marker. At 17, $84:9EA4 has already produced $BA. Recovery is
still nonzero, so $83:BF6B restores **59**, leaving the weapon inhibit
intact for that pass. At the next weapon dispatch $83:95B2 restores
the saved action. The charged equivalent is $83:A00F.

These isolated controls fork at the first body scan at age 16. The
last two columns show the low accumulator and P masked by $C2 on
return. The table uses hexadecimal for byte values.

| Single change | HP byte | W +1 / +$30 | A | NVZ |
| --- | ---: | --- | ---: | ---: |
| None, or weapon +$0E cleared | BB | 08 / 01 | 01 | 00 |
| Receiver +$0E cleared or +$30 set | 3C | 02 / 00 | 00 | 02 |
| Weapon +$30 set | 3C | 02 / 01 | 00 | 02 |
| Weapon ID $11, zero response | BC | 08 / 01 | 00 | 02 |
| Row 0, reflect | 3C | 04 / 01 | 00 | 42 |
| HP 1 | 80 | 06 / 00 | FF | 80 |

The last row permits another lookup in the same pass. In contrast,
a surviving hit sets the weapon's inhibit before the recovery test.

## Two targets and the compiled control

The second Mole Borer is a **synthetic ordering control**. The other
real marker is too far away. Use two ordinary bodies at X 416 and 420,
Y 2476. Offer $0E68 then $0EA8 after one shared sweep. Exchange the
origins for the reverse case. The CPU accepts hits on the first slot
at 16 and 24 in either order. The second slot waits until the first
loses overlap, at 21 in the original order and 18 in reverse. In
the one-HP fork at 16, the first dies and the second takes one point
from the same weapon. With two HP the first survives and suppresses
the second hit.

The [compiled observer](../../../tools/parity/managed_x1_storm_contacts.py)
uses `b278f85d130287be3f85d863e2b8356148211937`.
It spawns the enemy with the existing integration fixture, applies
the fixture's flat floor and offsets all positions by (−288,−2304).
The XSharp controller uses its own clocks and local weapon program.
The fixture passes controller state to the weapon and invokes
`Enemy.ResolveOriginalWeapons` once per actor. It supplies slot order,
the frame clock and a fixed player. It disables terrain editing.
It does not feed recorded weapon or actor trajectories to XSharp.
Across the six single-target histories all 418 actor positions and
draw counts agree, as do all active leading weapon origins and shapes.

Three discrepancies affect damage.

1. With 416 first, age 17 overlaps both bodies. In
   `MoleBorer.OnTakeDamage`, nonzero recovery prevents the ordinary
   weapon notification. Damage stays active. The second target loses
   one HP at 17, then another at 25. In reverse order the first
   already fails the ordinary intersection at 17. The second again
   takes damage at 17 and 25. Both managed second bodies start moving
   on 18, earlier than the CPU.
2. At ages 32 and 34 of the respective upper and lower cases, the
   center separation in integer X is exactly 67, equal to 40 + 27.
   `IntersectsInclusiveHitboxes` accepts. `CanHit` rejects. Directly
   calling `Hit` still leaves 50 HP because the receiver also checks
   ordinary intersection. Moving only the projectile one pixel toward
   the actor yields 48 HP, matching the native endpoint. The separate
   edge controls leave the main histories unchanged.
3. In the one-HP fork, XSharp enters 180 ticks of breakup but the
   weapon has already cleared its damage. The second target stays at
   60. The CPU leaves its second target at 59.

The managed recovery field is six immediately after a successful hit.
It decrements before the next scan. Native recovery ends the hit visit
at five and decrements after each scan. Both allow a subsequent hit
six visits later under continuous overlap.

## Comparing X1 and X2

| X2 reference | Shared decision | Difference from this X1 case |
| --- | --- | --- |
| [Speed Burner](b167-speed-burner.md) | The same slot can reach the next receiver on a lethal hit. | An ordinary main shot stops on a surviving Sole Solar. Its next damage can come from a ground child, while the X1 horizontal tornado itself resumes. |
| [Spin Wheel](b167-spin-wheel.md) | A surviving first hit inhibits that weapon for the rest of the scan. | On Tiranos the next ordinary debit is at 12 after a hit on 1. Here the receiver can undo an HP change after the scanner already processed the weapon. |
| [Charged Strike Chain](b167-chain-assembly.md) | The first eligible part can prevent a later part from taking damage. | A hook can debit the armor on consecutive visits, including a return. The X1 body enforces a six-visit recovery across sustained contact. |

The tick counts above apply to each fixture's dispatch clock. They do
not establish a game-wide pause or a common cooldown.

## Reproduction

Run the [opt-in suite](../../../tools/parity/test_x1_storm_contacts.py)
from the repository root with the approved `XSHARP_TEST_ROM_X1`.

```sh
python tools/parity/test_x1_storm_contacts.py --replay
python tools/parity/test_x1_storm_contacts.py --managed
```

The second command includes the CPU checks. It adds .NET 9, the pinned
Git object, `XSHARP_TEST_CLOCK_BUILD` pointing at a matching local test
build with portable symbols and dependencies, and
`XSHARP_TEST_STORM_BANK` pointing at its local `StormTornado.bin`.
The tested build omitted the unrelated `X3GravityWellLightTests.cs`.
Source documents, enemy metadata and the weapon program hash are checked.

The bank was generated locally via `ReadSpecialWeaponPrograms` from
`build/NativeSpecialWeaponResources.targets`, identical between
ca446c28 and b278f85d. To reproduce with authorized local inputs,
save the following as a private project outside the checkout, set
`XSHARP_SOURCE` to the matching source root and invoke
`dotnet msbuild fieldbanks.proj`. Keep its output local.

```xml
<Project DefaultTargets="PrivateBanks">
  <Import Project="$(XSHARP_SOURCE)/build/NativeSpecialWeaponResources.targets" />
  <Target Name="PrivateBanks">
    <ReadSpecialWeaponPrograms Game="X1" Source="$(XSHARP_TEST_ROM_X1)"
      Destination="$(MSBuildThisFileDirectory)private" />
  </Target>
</Project>
```
