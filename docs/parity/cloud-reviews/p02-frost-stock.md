# P02 · Frost Shield to Tornado Fang and back to Buster

**Selecting Fang on 996 succeeds with zero whole units.** The
charge handler then rejects the drill. On 997 the second shoulder
joins the first and returns X directly to the Buster. Holding both
on 998 does nothing. The compiled charge transfer agrees on both
recorded changes. Two altered controls distinguish the policies.

These four player calls extend the [earlier switch measurements](p02-frost-shoulders.md).
Use intrinsic master clocks from `04:804B` up to, but excluding,
`04:8054`. Each cost includes its own JSR and RTS. The selected slot,
shoulder bytes and next palette selector are hexadecimal.

| Display | Held/edge | +33 | +82 | Select | Cursor | Fang | Total |
| ---: | --- | --- | --- | ---: | ---: | ---: | ---: |
| 995 | 00/00 | 0E → 0E | 0C → 0C | 748 | 220 | 218 | 1,186 |
| 996 | 10/10 | 0E → 10 | 0E → 0C | 19,104 | 220 | 628 | 19,952 |
| 997 | 30/20 | 10 → 00 | 0C → 04 | 12,546 | 220 | 218 | 12,984 |
| 998 | 30/00 | 00 → 00 | 06 → 06 | 748 | 220 | 218 | 1,186 |

## One selection, two uses of $1FCA

X3 USA enters all four calls with D=$09D8, DBR=$06, S=$0130,
A=$0000, X=$40, Y=0 and P=$36. M and X are set and decimal mode
is clear. The low byte at +$36 holds the shoulders. A fresh edge
at +$3A is necessary even on the two-button route. The first and
second stock bytes at +$8E and +$8F are both 2, counter +$57 is
$C9, phase +$58 is $0A, and +$5B is 1. Check +$82 before the next
blink. The visit after 997 already has $06 instead of $04.

```asm
; Bus       File    M/X   Operation            Role
04:AFF1   022FF1   8/8   BIT #$30           ; Test the fresh edge
04:AFFB   022FFB   8/8   BEQ $B021          ; Both held on 997
04:B021   023021   8/8   JSR $B0A5          ; Reconcile the outgoing weapon
04:B024   023024   8/8   STZ $33            ; Buster, skip the extra list
04:B031   023031   8/8   JSR $B0A5          ; Forward scan on 996
04:B040   023040   8/8   BIT $1FBA,X        ; X=$10, $40 sets V at $1FCA
04:B043   023043   8/8   BVC $B034          ; V=1 accepts this entry
04:B04B   02304B   8/8   BNE $B058          ; +$8E=2 bypasses cancellation
04:B061   023061   8/8   JSL $00872F        ; Y=$4E for Fang
04:B06E   02306E   8/8   JSR $B0C5          ; Common palette and stock check
04:B088   023088  16/16  JSR $B6D6          ; Returns with short widths
04:B7F6   0237F6   8/8   LDA $1FCA          ; Reached after +$35 and +$C4 pass
04:B7F9   0237F9   8/8   AND #$3F           ; Whole units only
04:B7FB   0237FB   8/8   BEQ $B828          ; Zero, before allocation
```

On 996 the [selector](../native-code/x3/x3-shared-04afbf.md) accepts
the ownership bit. The [Fang check](../native-code/x3/x3-shared-04b7c5.md)
sees +$37=$42, $1F71=0 and no active drill. It returns with
A=$0C00, P=$77. In isolated copies of that call, high bytes
$00, $40, $80 and $C0 each take 628 clocks to return. With $01,
$41, $81, $C1 or $FF the probe stops after 680 clocks at `04:B80A`,
before the slot search. No successful spawn is assumed.

## Count the nested calls once

| Included in selection | 996 | 997 |
| --- | ---: | ---: |
| Outgoing cleanup, $B031 or $B021 | 156 | 156 |
| Transfer list at $B061 | 6,256 | 0 |
| Stock and next selector at $B06E | 264 | 428 |
| Palette request at $B082 | 5,102 | 5,102 |
| Palette update at $B088 | 5,622 | 5,676 |
| Other work | 1,704 | 1,184 |

On 996 the list advances $1F38 from 0 to $20. The next visit
enters with zero again. On 997 $1F23 becomes 4. The
[common helper](../native-code/x3/x3-service-04b6d6.md) uses
$1FB2=$00 and $1FD1=$DA. It sets +$82 to $04 at `04:B0ED`.
The two calls preserve both stock bytes. The earlier switches on
90 and 112 instead pay for the [cancellation](../native-code/x3/x3-service-04ad76.md).

## Two variants of 996

The [compiled helper](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/XSharp/Engine/Players/SnesBusterChargeControl.cs#L60-L99)
takes the same eight input bytes through the
[held-charge path](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/XSharp/Engine/Entities/PlayerWeaponChargeSwitch.cs#L99-L108).
It receives a previous special, arms enabled and saber disabled.
The ROM and host agree on the unmodified switches. The following
private copies alter only the listed bytes before `04:804B`.

* Set both +$36 and +$3A to $30 on 996. The Buster path now
  receives the earlier +$82=$0E. X3 overwrites it with $04.
  The helper retains bit 1 and yields $06. Check the selector
  before any blink tick or comparison with visible colors.
* Clear only +$8E. The path through `04:B04D` raises selection
  from 19,104 to 25,520 clocks. The ROM keeps counter $C9 and
  phase $0A but clears +$5B, +$5A and +$8F. The helper retains
  1, 2 and 2. Fang now returns in 372 clocks. This constructed
  state has a lone second marker. Natural reachability is open.

Both comparisons stop at the helper. They do not establish a
rendered difference, player input timing in the complete engine,
or an equivalent policy in X1 or X2.

## Reproduction

[Measurements](p02-frost-stock.json) include the caller A and P at
all four boundaries. `dpChanges` lists differences in the sampled
fields only. Global entries are $1F23, $1F38, $1F71, $1FCA and
$09CC. Charge arrays are +$57, +$58, +$5B, +$5A, +$82, +$8E,
+$8F and +$B7. Managed rows are 996, 997, both and first-clear.

Run `python -B tools/parity/native_x3_frost_stock.py` to check the
saved report. To regenerate, set `XSHARP_TEST_ROM_X3`,
`XSHARP_TEST_X3_CAPTURES` and `XSHARP_TEST_X3_STOCK_BUILD` and add
`--replay --write`. The private test directory needs the Release
assemblies and portable PDBs for `ce0f310a6cdcdf87e155493f6df2f85840e8997f`. Five sources
are also checked against `654638a98a8a6a4031a8850a92b484a1a6c2c5a3`.

The replay advances 1,000 displays from the private initial state,
checking all 8,192 low bytes at each display. It independently
repeats the four selected intervals and compares each instruction,
timestamp, registers and the four low-memory snapshots. Variants
never feed back into forward execution.
