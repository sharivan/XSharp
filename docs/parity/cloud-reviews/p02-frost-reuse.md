# P02 / P04 · X3 USA · first different Frost Shield fraction

For ENG-20261231-01. At observation **3166**, compare slot **$1978**
in the [compiled recovery control](p02-frost-piece-host.md). Its Y
fraction is $20 on SNES and $A0 in that control. The first two
records agree. The fourth, $1998, also differs ($B0 versus $70).
These are two different histories of the effect pool.

At 2985 the shell piece with ID $2B, D=$1978, DBR=$06, M16/X8,
writes $1C00 → $2520 to $197F at 02:D7AB. This is the last writer
of that fraction before Frost. At 2986 the leading word becomes
zero. A player spark reuses it at **3034**. At 01:F5D9 and 01:F5DE
the spark replaces the integer coordinates $083C,$0525 with
$0838,$048F and keeps $60,$20. Its $0181 header clears in 3041.
The slot stays free through 3165. At **3166** the third child
of D=$10D8 changes the integers to $078C,$0490. It retains both
fractions. The parent's own $18,$A0 fractions cannot explain
the four different pairs. Motion starts one visit later.

## Which entries were available

* At 2838, after four $2B records at $18F8 through $1958,
  D=$0D58 reserves $1978 for $02/$05. X,Y fractions stay $60,$70.
  Dust takes $1998 in 2841 with $00,$E0, writing $8DA0 → $8C20
  to $199F on 2865. The explosion releases on 2860, dust on 2866.
  At 2904 shell pieces use $1878, $1958, $1978 and $1998, followed
  by an explosion at $19B8. The last two pieces start with
  $60,$70 and $00,$20 respectively. Check these before 3019.
* At 3019, four ID $2B writes use $1858, $1878, $1898 and $1938.
  D=$0D98 reserves $1958 for $02/$05 until 3041. The spark
  ($0B/$01) takes $1978 on 3034. Dust ($31) takes $1998 on
  3036 and $19B8 on 3040. The $1998 dust writes $8D30 → $8BB0
  on 3060. Its release is one visit later.
* At 3140 the four pieces use $1858 through $18B8. The same
  explosion producer occupies $18D8 through the start of 3162.
  Dust has already taken $18F8 on 3160. The spark at 3162
  claims $1918 **before** $18D8 is released. Dust then takes
  $18D8 on 3164 and $19B8 on 3168.
* The first dust releases $18F8 in 3185. The player claims it
  for $0B/$00 in 3187, with subtype zero at 04:B4B6. It stays
  occupied until 3204. $19B8 remains dust until 3193. These two
  occupied words explain the skips on 3191. $18D8 became free
  on 3189. The second parent, D=$1118, supplies $0770,$046D.

## Last writes before the two bursts

Here `integer.fraction` denotes two hexadecimal fields. The Y
store column covers +$07 and +$08. A later owner may change
the integer without touching the fractional byte. Release names
the observation in which the leading word clears. The final
column stops at the last observation of this check.

| Spawn | Slot | Motion / ID | Y store | Last release / ID | Free X,Y | Frost release |
|---:|---:|---:|---|---|---|---:|
| 3166 | 1938 | 3073 / 2B | 1880 → 2020 | 3074 / 2B | 086B.00, 0520.20 | 3229 |
| 3166 | 1958 | 2981 / 2B | 1DD0 → 26B0 | 3041 / 02 | 0850.90, 0490.B0 | 3229 |
| 3166 | 1978 | 2985 / 2B | 1C00 → 2520 | 3041 / 0B | 0838.60, 048F.20 | 3241 |
| 3166 | 1998 | 3060 / 31 | 8D30 → 8BB0 | 3061 / 31 | 083B.00, 048B.B0 | 3232 |
| 3191 | 18D8 | 3188 / 31 | 8D00 → 8B80 | 3189 / 31 | 07B4.40, 048B.80 | >3258 |
| 3191 | 1918 | 3045 / 2B | DB50 → E320 | 3170 / 0B | 07B7.00, 048F.20 | 3258 |
| 3191 | 19D8 | 2932 / 31 | 8D50 → 8BD0 | 2933 / 31 | 07DE.80, 048B.D0 | 3246 |
| 3191 | 19F8 | 2133 / 37 | 1910 → 21F0 | 2134 / 37 | 0747.00, 0521.F0 | 3252 |

Both bursts use the first four free words of $1818..$1CF8.
$0A82 advances 0 → 4 and 4 → 8. At 3251 $19F8 still moves,
writing $B050 → $B710 at $19FF. Only at 3252 does 02:FDD2
decrement 3 → 2 before 02:D92A clears $0188. Visibility,
the count and the first different coordinate need separate tests.
The [shared handler](../native-code/x3/x3-pool-f527-36.md)
details the branches, including the parity-dependent display gate.

## Nearby controls

At the 3165 scheduler wait, change only $197F to $A0 in a private
memory copy. Across all 8,192 low WRAM bytes, only $197F differs on
3166 and 3167. On 3168 Y changes from $0486.B0 to $0487.30,
also changing $1980. Only $197F differs again on 3169 and 3170.
Separately replacing $199F by $70 changes only that byte over
the same five observations. These tests reproduce the first
integer carry. They do not identify every earlier host allocation
or prove agreement on the rest of the recording.

## Selected instructions

```text
Bus      File    M  X   Instruction
02:D795  015795  16  8  STA $04        ; X fraction and low integer byte
02:D7AB  0157AB  16  8  STA $07        ; Y fraction and low integer byte
02:D92A  01592A  16  8  STZ $00        ; release the leading word only at this store
04:D6B9  0256B9   8 16  INC $0000,X    ; claim after four shell pieces
04:D6BE  0256BE   8 16  STA $000A,X    ; ID 02, selector 05 follows
04:B4A9  0234A9   8 16  STA $000A,X    ; player spark 0B
04:B461  023461   8 16  STA $000A,X    ; player dust 31
01:BC17  00BC17   8  8  STA $01        ; first parent changes from 06 to 0A
01:BDB8  00BDB8   8  8  JSL $02D9A8    ; third spawn after BDB0 and BDB4, before BDBC
02:D9B5  0159B5   8 16  JSL $02D859    ; first zero word in the stride-32 pool
02:D9BB  0159BB   8 16  INC $0A82      ; count a successful claim
02:D9D5  0159D5   8 16  STA $0000,X    ; occupy with 01
02:D9EB  0159EB   8 16  STA $000A,X    ; ID 37
02:D9F1  0159F1   8 16  STA $000B,X    ; selector 0E
02:DA05  015A05  16 16  STA $0005,X    ; parent integer X
02:DA0A  015A0A  16 16  STA $0008,X    ; parent integer Y
02:FD3C  017D3C   8  8  STA $00        ; initialize with 88
02:FD92  017D92   8 16  STA $0B        ; slot parity mask 00 or 20
02:FDC6  017DC6   8  8  JSL $02D58A    ; test position before motion, C clear continues
02:FDD2  017DD2   8  8  DEC $0A82      ; ordinary out-of-range ID 37
```

## Verification

From `tools/parity`, use `python -B native_x3_frost_reuse.py`
to check this page and `--write` to regenerate it. Set
`XSHARP_TEST_ROM_X3` for `--rom`. For `--windows` set
`XSHARP_TEST_X3_CAPTURES` to the private scene root as well.
This starts at two earlier waits, checks the recorded low WRAM,
and runs both one-byte controls. Use `--replay` to add an
uninterrupted run from pause through 3258 with all intervening
observations compared, including the long free interval for $19F8.
Run `python -B -m unittest test_x3_frost_reuse` for the regression
checks. No recording, register dump or state is part of this page.
