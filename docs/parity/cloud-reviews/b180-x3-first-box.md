# R32 / B180 · X3 weapon slot history at the first scan

A matching X3 buster can hit **one visit early** when the first slot
has never carried a box. A reused slot can produce the opposite result.
Both runs retain the same word at weapon +$20. They differ in which
box they use to test overlap. Every accepted hit in this comparison
costs one HP. The [two-point mixed-profile result](b180-buster-managed.md)
is a separate contact.

## Reproduction

Use the [opt-in checks](../../../tools/parity/test_x3_buster_first_box.py)
with XSHARP_TEST_ROM_X3 and, for the second command, the matching .NET 9
test output in XSHARP_TEST_CLOCK_BUILD.

```sh
python tools/parity/test_x3_buster_first_box.py --replay
python tools/parity/test_x3_buster_first_box.py --managed
```

Start from a zeroed weapon record. In three controls, launch a prior
shot through $04:A407 and run $00:DB9F until it retires. Leave the
body out of these passes. Then offer request $02. The same record
at $10D8 now runs ID $01. Neither the CPU nor the compiled observer
supplies a prior +$20 value. Both obtain it from the preceding shot.

Set player screen coordinates to (150,100). The muzzle is (164,96)
facing right or (136,96) facing left. Use Neon Tiger's stage 08
post-action state with descriptor $06:ECA1, half extents 20 and 24,
24 HP and row $19. Keep both origins at Y 96 and measure body X relative
to muzzle X, positive in the firing direction. Start each scan from an
independent copy or fixture. A visit-one sample holds the receiver until
that visit. No earlier hit, guard action or new player input intervenes.

## First box and retirement ages

The first weapon dispatch is age 0. Both implementations retire
each predecessor on the same dispatch and retain the same box.

| Previous ID | Retirement right / left | ID $01 age-zero +$20 | CPU accepted X offsets | Compiled accepted X offsets |
|---|---|---|---|---|
| Empty | — | $0000 | None | −24 through 24 |
| $00 | 22 / 29 | $B7FB | −24 through 24 | −24 through 24 |
| $01 | 31 / 39 | $B80F | −21 through 51 | −24 through 24 |
| $03 | 21 / 27 | $B867 | −45 through 35 | −24 through 24 |

$01:89AC clears +$30. The prior charged shots leave it at 4 on
retirement. Age zero preserves +$20. $04:CC64 tests that word and
$04:CC69 exits without a hit on zero. With a previous $01 the scanner
uses a center 15 pixels forward and half-width 16. With a previous
$03 it uses a center five pixels back and half-width 20. Add the
body half-width and include both endpoints. Age one executes $01:8A49,
writes $B7FF and accepts offsets −29 through 29 in both runs.

The [compiled control](../../../tools/parity/managed_x3_buster_first_box.py)
uses b278f85d130287be3f85d863e2b8356148211937 and the same test
projection as the [profile checks](b180-buster-managed.md). The slot
pool retains the expected address. X3BusterControl.Initialize puts
$B7FB in the local state. NativeX3Buster.Sync leaves the pool untouched
at birth, while NativeX3Buster.CanHit reads the local box. The test
calls Enemy.CheckFirstX3Weapon inside NeonTigerControl.Advance's
weapon callback. Actor HP and controller HP agree.

At zero offset with no predecessor the CPU leaves 24 HP and recovery
zero. The compiled pass leaves 23 HP and recovery 60. At offset 35
after a full shot the CPU reads $06:E856 = 1 and leaves 23 HP with
recovery 60. The compiled pass leaves 24 HP and recovery zero there.
The two facings give the same results in local coordinates.

Of 160 observations, all 30 differences occur at age zero. There are
10 after an empty record, 12 after $01, eight after $03 and none after
$00. Every age-one sample agrees. These are boundary samples in the
actor scan, excluding guard selection, an arena approach and a whole
game tick.
