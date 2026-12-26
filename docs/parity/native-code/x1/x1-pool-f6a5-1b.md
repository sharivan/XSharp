# X1 — Mine cart attack, owner tracking and full weapon pool behavior

X1 USA 449A00631208FBCC8D58209E66D0D488674B7FB1. Pool $F6A5 has no direct placement family. The three type 3 cart $2B parents in stage 03 match the ROM, placement tuples and 03.xlevel. Their decimal index, parameter, X and Y are 1/0/282/366 at $85:8A14, 24/0/1774/2394 at $85:8AC7 and 125/0/5847/1104 at $85:8DCC. Boarding creates a separate weapon after the normal weapon pass. It follows even an empty or crashing cart while ID and activity match. A surviving direct hit can suppress later scans even though state eight keeps copying. Rows one, two and three supply 127 for column $1B. MineCart.Strike uses the cart touch callbacks in nonzero modes and Common[0x1B]. It does not reserve a separate slot or model its suppression. On exhaustion the byte subtraction and word TAX at $88:9BCB imply writes to $14E8 in the adjacent pool. Its ordinary $1B dispatch goes to $83:AB58.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon at $1228 + $40*n, n=0..7 | +$00 | 1 | Byte activity incremented on reservation. Allocation checks the word including primary. | `88:9BD0`, `82:8343`, `80:D3FB`, `82:83A5` |
| Weapon at $1228 + $40*n, n=0..7 | +$01 | 1 | Even primary. Offsets 2,4,6,8 all mirror the owner. | `81:A751`, `81:A762`, `84:9E7F`, `84:9E9D` |
| Weapon at $1228 + $40*n, n=0..7 | +$05 | 2 | Integer X. No fractional byte copied. | `81:A775`, `84:9C21` |
| Weapon at $1228 + $40*n, n=0..7 | +$08 | 2 | Integer Y. | `81:A77A`, `84:9C27` |
| Weapon at $1228 + $40*n, n=0..7 | +$0A | 1 | Player weapon selector and damage column $1B. | `88:9BD5`, `80:D449`, `84:9E15` |
| Weapon at $1228 + $40*n, n=0..7 | +$0C | 2 | Absolute low WRAM owner base saved from D. No generation check. | `88:9BDB`, `81:A770` |
| Weapon at $1228 + $40*n, n=0..7 | +$0E | 1 | Queue flag high bit cleared by dispatch. Not required by the weapon side of the scan. | `80:D447`, `80:D423` |
| Weapon at $1228 + $40*n, n=0..7 | +$11 | 1 | Copies parent flags including horizontal mirror bit six. | `81:A786`, `84:9C39` |
| Weapon at $1228 + $40*n, n=0..7 | +$1A | 2 | Signed X velocity in 1/256 pixel units, used for hit direction. | `81:A77F`, `84:9EA9` |
| Weapon at $1228 + $40*n, n=0..7 | +$20 | 2 | Little-endian $C036 under DBR $86, built from separate immediate byte stores. | `81:A768`, `81:A76C`, `84:9C16`, `84:9C44` |
| Weapon at $1228 + $40*n, n=0..7 | +$22 | 4 | Previous X and Y integer words on full updates. | `80:D43D`, `80:D441` |
| Weapon at $1228 + $40*n, n=0..7 | +$30 | 1 | Suppression byte cleared on setup and incremented by a surviving direct hit. | `81:A764`, `84:9B5F`, `84:9E8F` |
| Weapon at $1228 + $40*n, n=0..7 | +$33 | 4 | Two words saved after the receiver response helper. | `84:9ED3`, `84:9ED9` |
| Mine cart at $0E68 + $40*n, n=0..14 | +$00 | 1 | Any nonzero activity keeps the attack alive if ID still matches. | `81:A78F`, `82:839A` |
| Mine cart at $0E68 + $40*n, n=0..14 | +$01 | 1 | Normal two, crash four. Neither value is checked by the linked attack. | `88:97BA`, `82:827F`, `88:9A7F` |
| Mine cart at $0E68 + $40*n, n=0..14 | +$02 | 1 | Boarding at zero enters two. Reused for crash progression. | `88:9818`, `88:989C`, `88:9A81`, `88:9A13` |
| Mine cart at $0E68 + $40*n, n=0..14 | +$0A | 1 | Owner selector $2B is checked only after copying. | `80:D556`, `81:A788` |
| Mine cart at $0E68 + $40*n, n=0..14 | +$1A | 2 | Horizontal speed initially plus or minus $0100, capped at magnitude $0500 on the rail. | `88:98AA`, `88:996B`, `81:A77C` |
| Mine cart at $0E68 + $40*n, n=0..14 | +$20 | 2 | Deck $CE43 and temporary contact pointers. | `88:97EC`, `88:9869`, `88:9875`, `88:9881` |
| Mine cart at $0E68 + $40*n, n=0..14 | +$27 | 1 | Initial $40 also passes the alternate controller low-seven-bit gate. | `88:97D1`, `83:AB5A` |
| Mine cart at $0E68 + $40*n, n=0..14 | +$2C | 1 | Bit zero signals a rider after player contact. | `88:9807`, `82:D82E`, `88:9895` |
| Mine cart at $0E68 + $40*n, n=0..14 | +$33 | 1 | Direction bit six is tested through a word at +$32. | `88:97CF`, `88:98A3`, `88:99A5` |
| Mine cart at $0E68 + $40*n, n=0..14 | +$37 | 1 | Normally even circular Y history offset. Other-pool arrival increments by one. | `88:9A97`, `88:9AAA`, `88:98E7`, `83:AC55` |
| Receiver direct page | +$27 | 1 | Low seven health bits and high response marker. | `84:9B49`, `84:9E75`, `84:9EA2` |
| Receiver direct page | +$28 | 1 | Doubled index into the relative word array at $86:EF37. | `84:9E1E`, `84:9E25` |
| Receiver direct page | +$30 | 1 | Receiver suppression checked separately from weapon +$30. | `84:9B4D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F6DB` | `68 F7` | `80` | `80:F768` | `80:D44D` | Selector $1B uses the word at $F6A5 + 2 * $1B in the program bank. |
| `80:F769` | `51 A7 81` | encoded | `81:A751` | `80:F768` | Long operand at the selected same-bank bridge. |
| `81:A756` | `60 A7` | `81` | `81:A760` | `81:A753` | Offset 00 selects initialization. |
| `81:A758` | `6E A7` | `81` | `81:A76E` | `81:A753` | Offset 02 selects the same live owner copy. |
| `81:A75A` | `6E A7` | `81` | `81:A76E` | `81:A753` | Offset 04 selects the same live owner copy. |
| `81:A75C` | `6E A7` | `81` | `81:A76E` | `81:A753` | Offset 06 selects the same live owner copy. |
| `81:A75E` | `6E A7` | `81` | `81:A76E` | `81:A753` | Offset 08 selects the same live owner copy. |
| `81:A795` | `A3 83 82` | encoded | `82:83A3` | `81:A794` | Invalid links release the player weapon record. |
| `80:D239` | `10 D4` | `80` | `80:D410` | `80:D238` | Pool selection in scheduler order. |
| `80:D23E` | `F3 D3` | `80` | `80:D3F3` | `80:D23D` | Pool selection in scheduler order. |
| `80:D253` | `C0 D4` | `80` | `80:D4C0` | `80:D252` | Pool selection in scheduler order. |
| `80:D258` | `A3 D4` | `80` | `80:D4A3` | `80:D257` | Pool selection in scheduler order. |
| `80:D26D` | `1D D5` | `80` | `80:D51D` | `80:D26C` | Pool selection in scheduler order. |
| `80:D272` | `00 D5` | `80` | `80:D500` | `80:D271` | Pool selection in scheduler order. |
| `80:F949` | `9E FA` | `80` | `80:FA9E` | `80:D55A` | Family three selector $2B belongs to the cart. |
| `80:FA9F` | `BA 97 88` | encoded | `88:97BA` | `80:FA9E` | Long cart controller operand. |
| `88:97BF` | `C5 97` | `88` | `88:97C5` | `88:97BC` | Offset 00 selects cart setup. |
| `88:97C1` | `F7 97` | `88` | `88:97F7` | `88:97BC` | Offset 02 selects normal cart operation. |
| `88:97C3` | `09 9A` | `88` | `88:9A09` | `88:97BC` | Offset 04 selects crash. |
| `88:988B` | `95 98` | `88` | `88:9895` | `88:981A` | Offset 00 selects boarding. |
| `88:988D` | `B6 98` | `88` | `88:98B6` | `88:981A` | Offset 02 selects rail motion. |
| `88:988F` | `A8 99` | `88` | `88:99A8` | `88:981A` | Offset 04 selects ascent. |
| `88:9891` | `BC 99` | `88` | `88:99BC` | `88:981A` | Offset 06 selects descent. |
| `88:9893` | `08 9A` | `88` | `88:9A08` | `88:981A` | Offset 08 selects immediate return. |
| `88:97C6` | `7D 82 82` | encoded | `82:827D` | `88:97C5` | Cart activation and allocation link. |
| `88:9815` | `D0 D7 82` | encoded | `82:D7D0` | `88:9814` | Cart activation and allocation link. |
| `88:98B3` | `C5 9B` | `88` | `88:9BC5` | `88:98B2` | Cart activation and allocation link. |
| `88:9BC6` | `3E 83 82` | encoded | `82:833E` | `88:9BC5` | Cart activation and allocation link. |
| `80:F7C9` | `7B F8` | `80` | `80:F87B` | `80:D4FD` | Selector $1B in the $F793 table. |
| `80:F87C` | `58 AB 83` | encoded | `83:AB58` | `80:F87B` | Other-pool $1B entry. |
| `83:AB73` | `79 AB` | `83` | `83:AB79` | `83:AB70` | Offset 00 selects other-pool setup. |
| `83:AB75` | `C5 AB` | `83` | `83:ABC5` | `83:AB70` | Offset 02 selects countdown. |
| `83:AB77` | `DD AB` | `83` | `83:ABDD` | `83:AB70` | Offset 04 selects owner-relative targeting. |
| `88:9A23` | `29 9A` | `88` | `88:9A29` | `88:9A15` | Offset 00 selects wreck setup. |
| `88:9A25` | `52 9A` | `88` | `88:9A52` | `88:9A15` | Offset 02 selects end marker. |
| `88:9A27` | `62 9A` | `88` | `88:9A62` | `88:9A15` | Offset 04 selects wreck motion. |
| `88:97F8` | `6E 80 82` | encoded | `82:806E` | `88:97F7` | Cart bounds and release path. |
| `88:97FE` | `87 83 82` | encoded | `82:8387` | `88:97FD` | Cart bounds and release path. |
| `88:9A0A` | `6E 80 82` | encoded | `82:806E` | `88:9A09` | Cart bounds and release path. |
| `88:9A10` | `87 83 82` | encoded | `82:8387` | `88:9A0F` | Cart bounds and release path. |
| `82:D7E0` | `0E 9C 84` | encoded | `84:9C0E` | `82:D7DF` | Shared rectangle or response path. |
| `84:9B65` | `0E 9C 84` | encoded | `84:9C0E` | `84:9B64` | Shared rectangle or response path. |
| `84:9B6B` | `10 9E` | `84` | `84:9E10` | `84:9B6A` | Shared rectangle or response path. |
| `88:998A` | `92 99` | `88` | `88:9992` | `88:994F` | Offset 00 selects first helper. |
| `88:998C` | `99 99` | `88` | `88:9999` | `88:994F` | Offset 02 selects second helper. |
| `88:998E` | `99 99` | `88` | `88:9999` | `88:994F` | Offset 04 selects second helper. |
| `88:9990` | `92 99` | `88` | `88:9992` | `88:994F` | Offset 06 selects first helper. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:801B

Startup table bank.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86          ; Load $86.
80:801D   8   8   PHA
80:801E   8   8   PLB               ; Install the data bank assumed for the local rectangle and damage loads.
```

### 80:D233

Choose the first shot sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:D233   8   8   LDX $1F13
80:D236   8   8   BEQ $80:D23D      ; Zero requests the full sweep.
80:D238   8   8   JSR $D410         ; Use the filtered $1228 sweep when $1F13 is nonzero.
80:D23B   8   8   BRA $80:D240
```

### 80:D23D

Ordinary shot dispatch precedes the cart.

```asm
; Source    M   X   Instruction       Interpretation
80:D23D   8   8   JSR $D3F3         ; Visit eight player weapon records.
80:D240   8   8   LDX $1F13
80:D243   8   8   BEQ $80:D24A      ; Select a separate intervening sweep.
80:D245   8   8   JSR $D46D
80:D248   8   8   BRA $80:D24D
```

### 80:D24A

Choose the next projectile sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:D24A   8   8   JSR $D450
80:D24D   8   8   LDX $1F14
80:D250   8   8   BEQ $80:D257      ; Zero selects the ordinary $1428 range.
80:D252   8   8   JSR $D4C0         ; Otherwise the $F793 scanner starts at $1228 and spans both sets.
80:D255   8   8   BRA $80:D25A
```

### 80:D257

Second ordinary projectile pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D257   8   8   JSR $D4A3         ; The full-pool cart fallback address lies in this range.
80:D25A   8   8   LDX $1F16
80:D25D   8   8   BEQ $80:D264      ; Choose a separate sweep before the parent pass.
80:D25F   8   8   JSR $D316
80:D262   8   8   BRA $80:D267
```

### 80:D264

Choose the parent sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:D264   8   8   JSR $D2F4
80:D267   8   8   LDX $1F15
80:D26A   8   8   BEQ $80:D271      ; Zero selects ordinary family three processing.
80:D26C   8   8   JSR $D51D         ; A nonzero gate selects filtered processing.
80:D26F   8   8   BRA $80:D274
```

### 80:D271

Ordinary parent sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; A shot created on boarding misses this scheduler iteration of $D3F3.
```

### 80:D3F3

Eight player weapon slots.

```asm
; Source    M   X   Instruction       Interpretation
80:D3F3   8   8   REP #$20
80:D3F5  16   8   LDA #$1228
80:D3F8  16   8   TCD               ; Set D to the slot base.
80:D3F9  16   8   SEP #$30          ; Enter each slot in byte widths regardless of how the last handler returned.
80:D3FB   8   8   LDA $00
80:D3FD   8   8   BEQ $80:D402      ; A zero activity byte skips dispatch.
80:D3FF   8   8   JSR $D439         ; Save previous integer coordinates and dispatch.
80:D402   8   8   REP #$21          ; REP widens A and clears carry even when the controller returns with X wide.
80:D404  16   8   TDC
80:D405  16   8   ADC #$0040
80:D408  16   8   CMP #$1428
80:D40B  16   8   BCC $80:D3F8      ; Repeat in $40-byte strides to below $1428.
80:D40D  16   8   SEP #$30
80:D40F   8   8   RTS
```

### 80:D410

Filtered player weapon slots.

```asm
; Source    M   X   Instruction       Interpretation
80:D410   8   8   REP #$20
80:D412  16   8   LDA #$1228
80:D415  16   8   TCD
80:D416  16   8   SEP #$30
80:D418   8   8   LDA $00
80:D41A   8   8   BEQ $80:D42B
80:D41C   8   8   BPL $80:D423      ; Positive activity bytes bypass the update.
80:D41E   8   8   JSR $D443         ; A negative slot reaches dispatch without the coordinate snapshot.
80:D421   8   8   BRA $80:D42B
```

### 80:D423

Filtered weapon continuation.

```asm
; Source    M   X   Instruction       Interpretation
80:D423   8   8   LDA $0E
80:D425   8   8   BPL $80:D42B      ; Only a negative +$0E takes the queue helper.
80:D427   8   8   JSL $8280B4
80:D42B   8   8   REP #$21
80:D42D  16   8   TDC
80:D42E  16   8   ADC #$0040
80:D431  16   8   CMP #$1428
80:D434  16   8   BCC $80:D415      ; The same eight base addresses are used.
80:D436  16   8   SEP #$30
80:D438   8   8   RTS
```

### 80:D439

Player weapon selector.

```asm
; Source    M   X   Instruction       Interpretation
80:D439   8   8   REP #$20
80:D43B  16   8   LDA $05
80:D43D  16   8   STA $22           ; Snapshot X into +$22.
80:D43F  16   8   LDA $08
80:D441  16   8   STA $24           ; Snapshot Y into +$24.
80:D443  16   8   SEP #$20
80:D445   8   8   LDA #$80
80:D447   8   8   TRB $0E           ; Clear bit seven of +$0E.
80:D449   8   8   LDA $0A           ; Read selector byte $1B and double it to $36.
80:D44B   8   8   ASL A
80:D44C   8   8   TAX
80:D44D   8   8   JMP ($F6A5,X)     ; Jump using the word in program bank $80 at $F6DB.
```

### 80:F768

Program-bank bridge for selector $1B.

```asm
; Source    M   X   Instruction       Interpretation
80:F768   8   8   JSL $81A751       ; Enter the selected controller with D addressing this pool record.
80:F76C   8   8   RTS               ; Resume the pool scan via the local return.
```

### 81:A751

Mine cart weapon primary state.

```asm
; Source    M   X   Instruction       Interpretation
81:A751   8   8   LDX $01           ; Load +$01 into the eight-bit index as a byte offset.
81:A753   8   8   JMP ($A756,X)     ; The next five words route offset zero to setup and 2, 4, 6, 8 to the same mirror.
```

### 81:A760

One-time attack setup.

```asm
; Source    M   X   Instruction       Interpretation
81:A760   8   8   LDA #$02
81:A762   8   8   STA $01           ; Set primary offset two.
81:A764   8   8   STZ $30           ; Clear weapon suppression only here.
81:A766   8   8   LDA #$36
81:A768   8   8   STA $20           ; Store low byte $36.
81:A76A   8   8   LDA #$C0
81:A76C   8   8   STA $21           ; Store high byte $C0 and fall through. The centered box at $86:C036 has half extents 24 and 11.
```

### 81:A76E

Copy from the cart before validating the link.

```asm
; Source    M   X   Instruction       Interpretation
81:A76E   8   8   REP #$30
81:A770  16  16   LDX $0C           ; Load the 16-bit owner address at +$0C without a null or bounds guard.
81:A772  16  16   LDA $0005,X
81:A775  16  16   STA $05           ; Copy integer X only.
81:A777  16  16   LDA $0008,X
81:A77A  16  16   STA $08           ; Copy integer Y only.
81:A77C  16  16   LDA $001A,X
81:A77F  16  16   STA $1A           ; Copy the signed horizontal velocity word. No Y velocity is copied.
81:A781  16  16   SEP #$20          ; Narrow A while X retains the full parent address.
81:A783   8  16   LDA $0011,X
81:A786   8  16   STA $11           ; Refresh the whole +$11 flag byte.
81:A788   8  16   LDA $000A,X
81:A78B   8  16   CMP #$2B
81:A78D   8  16   BNE $81:A794      ; Reject any current owner ID other than $2B.
81:A78F   8  16   LDA $0000,X
81:A792   8  16   BNE $81:A798      ; Accept any nonzero activity. Neither rider presence nor cart primary state is tested.
81:A794   8  16   JML $8283A3       ; Tail call release on either failed check.
```

### 81:A798

Live link return.

```asm
; Source    M   X   Instruction       Interpretation
81:A798   8  16   RTL               ; RTL with A byte and X wide. No local animation, overlap, or lifetime countdown.
```

### 82:83A3

Weapon release.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8  16   REP #$20
82:83A5  16  16   STZ $00           ; Clear activity and primary as one word.
82:83A7  16  16   STZ $02           ; Reset secondary bytes.
82:83A9  16  16   STZ $0E           ; Clear view and marker bytes.
82:83AB  16  16   STZ $2C           ; Clear the contact word. The parent address, rectangle, suppression and last copied coordinates survive.
82:83AD  16  16   SEP #$20          ; Restore byte A. Index width is unchanged.
82:83AF   8  16   RTL
```

### 80:D500

Parent pool normal scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68
80:D505  16   8   TCD               ; Set D from $0E68 upward.
80:D506  16   8   SEP #$30
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F
80:D50C   8   8   JSR $D546         ; Visit each occupied cart or other family three actor.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Fifteen slots at stride $40, excluding $1228.
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D51D

Parent pool filtered scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D51D   8   8   REP #$20
80:D51F  16   8   LDA #$0E68
80:D522  16   8   TCD
80:D523  16   8   SEP #$30
80:D525   8   8   LDA $00
80:D527   8   8   BEQ $80:D538
80:D529   8   8   BPL $80:D530      ; Only negative activity dispatches.
80:D52B   8   8   JSR $D550         ; Skip position snapshot in this mode.
80:D52E   8   8   BRA $80:D538
```

### 80:D530

Filtered parent continuation.

```asm
; Source    M   X   Instruction       Interpretation
80:D530   8   8   LDA $0E
80:D532   8   8   BPL $80:D538      ; Only negative +$0E reaches the view helper.
80:D534   8   8   JSL $82808F
80:D538   8   8   REP #$21
80:D53A  16   8   TDC
80:D53B  16   8   ADC #$0040
80:D53E  16   8   CMP #$1228
80:D541  16   8   BCC $80:D522      ; Use the same end bound.
80:D543  16   8   SEP #$30
80:D545   8   8   RTS
```

### 80:D546

Parent dispatch by type three ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save previous X.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Save previous Y.
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E
80:D556   8   8   LDA $0A           ; Double the cart selector $2B to $56.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Resolve the word at $80:F949.
```

### 80:FA9E

Cart bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FA9E   8   8   JSL $8897BA       ; Call the stage actor, which later creates the weapon.
80:FAA2   8   8   RTS               ; Return to the parent sweep.
```

### 88:97BA

Cart primary dispatch.

```asm
; Source    M   X   Instruction       Interpretation
88:97BA   8   8   LDX $01
88:97BC   8   8   JMP ($97BF,X)     ; Choose setup, normal operation or crash by even offset.
```

### 82:827D

Shared parent initializer.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01           ; Set primary two before returning.
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28           ; Default receiver index three.
82:8285   8   8   LDA $0A
82:8287   8   8   DEC A
82:8288   8   8   ASL A
82:8289   8   8   TAX
82:828A   8   8   LDA $A5E4,X       ; Read metadata at twice selector minus two.
82:828D   8   8   STA $16
82:828F   8   8   LDA $A5E5,X
82:8292   8   8   TAX
82:8293   8   8   LDA $7F8200,X
82:8297   8   8   STA $18
82:8299   8   8   LDA $7F8300,X
82:829D   8   8   STA $11           ; Seed +$11 from the mapped metadata.
82:829F   8   8   STZ $30           ; Clear parent suppression.
82:82A1   8   8   REP #$20
82:82A3  16   8   STZ $1A           ; Clear velocity and acceleration words.
82:82A5  16   8   STZ $1C
82:82A7  16   8   STZ $1E
82:82A9  16   8   SEP #$20
82:82AB   8   8   RTL
```

### 88:97C5

Cart setup.

```asm
; Source    M   X   Instruction       Interpretation
88:97C5   8   8   JSL $82827D       ; Initialize the common actor fields.
88:97C9   8   8   LDA #$04
88:97CB   8   8   STA $12
88:97CD   8   8   LDA #$40
88:97CF   8   8   STA $33           ; Direction mask $40.
88:97D1   8   8   STA $27           ; Set +$27 to $40, also read on the other-pool fallback path.
88:97D3   8   8   STA $30           ; Suppress scanning the cart itself as a receiver.
88:97D5   8   8   STZ $34
88:97D7   8   8   STZ $35
88:97D9   8   8   STZ $36
88:97DB   8   8   STZ $37
88:97DD   8   8   STZ $04           ; Clear X and Y fractions.
88:97DF   8   8   STZ $07
88:97E1   8   8   STZ $2F
88:97E3   8   8   LDA #$02
88:97E5   8   8   STA $26
88:97E7   8   8   REP #$20
88:97E9  16   8   LDA #$CE43
88:97EC  16   8   STA $20           ; Store deck address $CE43. The first four bytes match $C036.
88:97EE  16   8   SEP #$20
88:97F0   8   8   LDA #$00
88:97F2   8   8   JSL $848F07       ; Select sequence zero.
88:97F6   8   8   RTL
```

### 88:97F7

Normal cart bounds check.

```asm
; Source    M   X   Instruction       Interpretation
88:97F7   8   8   JSL $82806E
88:97FB   8   8   BCC $88:9801      ; Continue in range.
88:97FD   8   8   JML $828387       ; Retire the parent out of range. This does not immediately free the separate shot.
```

### 88:9801

Parent contact reconstruction, movement dispatch and rider transfer.

```asm
; Source    M   X   Instruction       Interpretation
88:9801   8   8   LDA $2C
88:9803   8   8   STA $38           ; Save the previous contact byte.
88:9805   8   8   LDA #$80
88:9807   8   8   STA $2C           ; Seed +$2C with $80 so the next test can add rider bit zero.
88:9809   8   8   LDA $11
88:980B   8   8   AND #$3F
88:980D   8   8   ORA $33
88:980F   8   8   STA $11           ; Combine lower flags with direction.
88:9811   8   8   JSR $9A97         ; Record position history.
88:9814   8   8   JSL $82D7D0       ; Run player contact before the cart action.
88:9818   8   8   LDX $02
88:981A   8   8   JSR ($988B,X)     ; Call the action selected by +$02.
88:981D   8   8   JSL $8491BE       ; Refresh terrain probes.
88:9821   8   8   LDA #$20
88:9823   8   8   TRB $0C26
88:9826   8   8   LDA $2C
88:9828   8   8   BIT #$01
88:982A   8   8   BEQ $88:9867      ; No rider bypasses player transfer.
88:982C   8   8   CMP $38
88:982E   8   8   REP #$20
88:9830  16   8   BNE $88:9843      ; A changed contact byte skips X transfer but still applies Y.
88:9832  16   8   LDA $1A
88:9834  16   8   STA $0C21         ; Copy cart speed to the player.
88:9837  16   8   LDA $05
88:9839  16   8   SEC
88:983A  16   8   SBC $22
88:983C  16   8   CLC
88:983D  16   8   ADC $0BAD
88:9840  16   8   STA $0BAD         ; Add horizontal displacement for unchanged contact.
88:9843  16   8   LDA $08
88:9845  16   8   SEC
88:9846  16   8   SBC $24
88:9848  16   8   CLC
88:9849  16   8   ADC $0BB0
88:984C  16   8   STA $0BB0         ; Add vertical displacement.
88:984F  16   8   SEP #$20
88:9851   8   8   LDA $1F9D
88:9854   8   8   BPL $88:985B
88:9856   8   8   LDA #$0C
88:9858   8   8   TSB $0BD4
88:985B   8   8   LDA #$20
88:985D   8   8   TSB $0C26         ; Mark the player ride state.
88:9860   8   8   LDA $0F
88:9862   8   8   AND #$01
88:9864   8   8   STA $0BC1
88:9867   8   8   LDA #$4D
88:9869   8   8   STA $20
88:986B   8   8   LDA #$CE
88:986D   8   8   STA $21
88:986F   8   8   JSL $849B03       ; Temporarily use $CE4D.
88:9873   8   8   LDA #$51
88:9875   8   8   STA $20
88:9877   8   8   LDA #$CE
88:9879   8   8   STA $21
88:987B   8   8   JSL $849B03       ; Repeat for $CE51.
88:987F   8   8   LDA #$43
88:9881   8   8   STA $20
88:9883   8   8   LDA #$CE
88:9885   8   8   STA $21           ; Restore the deck pointer before queueing.
88:9887   8   8   JML $8280B4
```

### 88:9895

Single boarding edge.

```asm
; Source    M   X   Instruction       Interpretation
88:9895   8   8   LDA $2C
88:9897   8   8   LSR A
88:9898   8   8   BCC $88:98B5      ; LSR moves rider bit zero into carry. Without it the parked cart returns.
88:989A   8   8   LDA #$02
88:989C   8   8   STA $02           ; Leave the parked action before any allocation attempt.
88:989E   8   8   REP #$20
88:98A0  16   8   LDA #$0100
88:98A3  16   8   BIT $32
88:98A5  16   8   BVS $88:98AA      ; Test bit 14 of the word at +$32, namely direction bit six of +$33.
88:98A7  16   8   LDA #$FF00
88:98AA  16   8   STA $1A           ; Write $0100 if set, otherwise $FF00.
88:98AC  16   8   STZ $1C           ; Clear vertical speed and acceleration words.
88:98AE  16   8   STZ $1E
88:98B0  16   8   SEP #$20
88:98B2   8   8   JSR $9BC5         ; Create the attack once. Later movement states do not repeat this call.
88:98B5   8   8   RTS
```

### 88:9A08

Parked alternate return.

```asm
; Source    M   X   Instruction       Interpretation
88:9A08   8   8   RTS               ; Return without another attack reservation.
```

### 88:9BC5

Cart weapon reservation.

```asm
; Source    M   X   Instruction       Interpretation
88:9BC5   8   8   JSL $82833E       ; Request a player weapon slot. The helper returns byte A and wide X.
```

### 88:9BC9

Handle a free slot or the mixed-width fallback.

```asm
; Source    M   X   Instruction       Interpretation
88:9BC9   8  16   BEQ $88:9BD0      ; Z set uses the free slot directly. On failure X=$1428 and hidden B=$14.
88:9BCB   8  16   TXA               ; TXA in M8 copies the low $28 while B remains $14.
88:9BCC   8  16   SEC
88:9BCD   8  16   SBC #$40          ; Byte subtraction $28 minus $40 wraps to $E8. Borrow does not alter B.
88:9BCF   8  16   TAX               ; TAX with a 16-bit destination takes the full accumulator $14E8, in the adjacent pool.
88:9BD0   8  16   INC $0000,X       ; Increment activity as a byte even on failure. There is no clear of the existing primary state.
88:9BD3   8  16   LDA #$1B
88:9BD5   8  16   STA $000A,X       ; Write selector $1B.
88:9BD8   8  16   REP #$20
88:9BDA  16  16   TDC
88:9BDB  16  16   STA $000C,X       ; Store D at +$0C, a pointer back to this cart.
88:9BDE  16  16   SEP #$30          ; Restore both byte widths.
88:9BE0   8   8   RTS
```

### 82:833B

Allocation success.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set Z and narrow A while keeping the empty slot in 16-bit X.
82:833D   8  16   RTL
```

### 82:833E

Player weapon allocation.

```asm
; Source    M   X   Instruction       Interpretation
82:833E   8   8   REP #$30
82:8340  16  16   LDX #$1228        ; Start at $1228.
82:8343  16  16   LDA $0000,X       ; Read the complete activity and primary word.
82:8346  16  16   BEQ $82:833B      ; Only a zero word is free.
82:8348  16  16   TXA
82:8349  16  16   CLC
82:834A  16  16   ADC #$0040        ; Advance by $40 in 16-bit A.
82:834D  16  16   TAX
82:834E  16  16   CPX #$1428        ; The final occupied slot $13E8 advances to $1428 in both X and A.
82:8351  16  16   BCC $82:8343
82:8353  16  16   SEP #$20          ; Set M only, retaining wide X and the high accumulator byte.
82:8355   8  16   LDA #$01          ; Load one into the low byte. Z is clear and the full accumulator is $1401.
82:8357   8  16   RTL
```

### 82:D7D0

Player contact gate.

```asm
; Source    M   X   Instruction       Interpretation
82:D7D0   8   8   PHP
82:D7D1   8   8   SEP #$20
82:D7D3   8   8   REP #$10
82:D7D5   8  16   LDA $0BCF
82:D7D8   8  16   AND #$7F
82:D7DA   8  16   BEQ $82:D7E5      ; A zero masked player byte skips contact.
82:D7DC   8  16   LDX #$0BA8
82:D7DF   8  16   JSL $849C0E       ; Test the player at $0BA8 against the deck.
82:D7E3   8  16   BCS $82:D7E7      ; Carry set selects resolution.
82:D7E5   8  16   PLP
```

### 82:D7E6

No player contact.

```asm
; Source    M   X   Instruction       Interpretation
82:D7E6   8   8   RTL               ; Return with the saved widths.
```

### 82:D7E7

Resolve lateral contact.

```asm
; Source    M   X   Instruction       Interpretation
82:D7E7   8  16   REP #$20
82:D7E9  16  16   LDA $0BAD
82:D7EC  16  16   SEC
82:D7ED  16  16   SBC $0BCA
82:D7F0  16  16   STA $0008
82:D7F3  16  16   LDA $0006
82:D7F6  16  16   CMP #$0008
82:D7F9  16  16   BCC $82:D823      ; Vertical depth plus one below eight selects the vertical path.
82:D7FB  16  16   LDX #$0002
82:D7FE  16  16   LDA $0004
82:D801  16  16   CMP #$0008
82:D804  16  16   BCC $82:D809      ; Cap lateral magnitude before subtracting one.
82:D806  16  16   LDA #$0007
82:D809  16  16   DEC A
82:D80A  16  16   LDY $0000
82:D80D  16  16   BPL $82:D816
82:D80F  16  16   LDX #$0001
82:D812  16  16   EOR #$FFFF
82:D815  16  16   INC A
82:D816  16  16   CLC
82:D817  16  16   ADC $0BAD
82:D81A  16  16   STA $0BAD         ; Correct player X.
82:D81D  16  16   TXA
82:D81E  16  16   TSB $0BD4
82:D821  16  16   BRA $82:D873      ; Skip the rider-bit write.
```

### 82:D823

Top contact marks a rider.

```asm
; Source    M   X   Instruction       Interpretation
82:D823  16  16   LDX #$0008
82:D826  16  16   LDY $0002
82:D829  16  16   BPL $82:D845      ; Only a negative signed vertical result enters the rider path.
82:D82B  16  16   LDA #$0001
82:D82E  16  16   TSB $2C           ; Set bit zero in the parent contact word read by $88:9895.
82:D830  16  16   LDX #$0004
82:D833  16  16   LDA $0006
82:D836  16  16   CMP #$0004
82:D839  16  16   BCC $82:D83E
82:D83B  16  16   LDA #$0003
82:D83E  16  16   DEC A
82:D83F  16  16   EOR #$FFFF
82:D842  16  16   INC A
82:D843  16  16   BRA $82:D868      ; Join the vertical correction.
```

### 82:D845

Other vertical contact and shared exit.

```asm
; Source    M   X   Instruction       Interpretation
82:D845  16  16   SEP #$20
82:D847   8  16   LDA $2C
82:D849   8  16   BMI $82:D85B      ; Cart contact seed $80 skips the secondary response.
82:D84B   8  16   LDA $0BD3
82:D84E   8  16   BIT #$04
82:D850   8  16   BEQ $82:D85B
82:D852   8  16   LDA #$7F
82:D854   8  16   STA $0BCE
82:D857   8  16   JSL $849F2A
82:D85B   8  16   REP #$20
82:D85D  16  16   LDA $0006
82:D860  16  16   CMP #$0004
82:D863  16  16   BCC $82:D868
82:D865  16  16   LDA #$0003
82:D868  16  16   CLC
82:D869  16  16   ADC $0BB0
82:D86C  16  16   STA $0BB0         ; Apply Y correction.
82:D86F  16  16   TXA
82:D870  16  16   TSB $0BD4         ; Set the player contact direction bits.
82:D873  16  16   PLP               ; Restore the saved processor status.
```

### 82:D874

Resolved contact return.

```asm
; Source    M   X   Instruction       Interpretation
82:D874   8   8   RTL               ; Return to the cart before its action dispatch.
```

### 80:D4A3

Adjacent projectile range on a normal update.

```asm
; Source    M   X   Instruction       Interpretation
80:D4A3   8   8   REP #$20
80:D4A5  16   8   LDA #$1428        ; The fourth base is $1428 + 3 * $40 = $14E8.
80:D4A8  16   8   TCD
80:D4A9  16   8   SEP #$30
80:D4AB   8   8   LDA $00
80:D4AD   8   8   BEQ $80:D4B2      ; Activity zero bypasses the handler.
80:D4AF   8   8   JSR $D4E9         ; Occupied slots use $F793.
80:D4B2   8   8   REP #$21
80:D4B4  16   8   TDC
80:D4B5  16   8   ADC #$0040
80:D4B8  16   8   CMP #$1628
80:D4BB  16   8   BCC $80:D4A8      ; Stop before $1628.
80:D4BD  16   8   SEP #$30
80:D4BF   8   8   RTS
```

### 80:D4C0

Alternate combined projectile sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:D4C0   8   8   REP #$20
80:D4C2  16   8   LDA #$1228        ; This path includes both ranges from $1228.
80:D4C5  16   8   TCD
80:D4C6  16   8   SEP #$30
80:D4C8   8   8   LDA $00
80:D4CA   8   8   BEQ $80:D4DB
80:D4CC   8   8   BPL $80:D4D3      ; Positive activity bypasses dispatch.
80:D4CE   8   8   JSR $D4F3         ; Negative records use the other table.
80:D4D1   8   8   BRA $80:D4DB
```

### 80:D4D3

Combined sweep continuation.

```asm
; Source    M   X   Instruction       Interpretation
80:D4D3   8   8   LDA $0E
80:D4D5   8   8   BPL $80:D4DB      ; Queue only flagged records.
80:D4D7   8   8   JSL $8280B4
80:D4DB   8   8   REP #$21
80:D4DD  16   8   TDC
80:D4DE  16   8   ADC #$0040
80:D4E1  16   8   CMP #$1628
80:D4E4  16   8   BCC $80:D4C5      ; The combined range ends before $1628.
80:D4E6  16   8   SEP #$30
80:D4E8   8   8   RTS
```

### 80:D4E9

Distinct same-ID dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D4E9   8   8   REP #$20
80:D4EB  16   8   LDA $05
80:D4ED  16   8   STA $22           ; Snapshot X on normal updates.
80:D4EF  16   8   LDA $08
80:D4F1  16   8   STA $24           ; Snapshot Y.
80:D4F3  16   8   SEP #$20
80:D4F5   8   8   LDA #$80
80:D4F7   8   8   TRB $0E
80:D4F9   8   8   LDA $0A           ; The same selector $1B now addresses $F7C9.
80:D4FB   8   8   ASL A
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; Choose a distinct controller in this pool.
```

### 80:F87B

Other-pool $1B bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F87B   8   8   JSL $83AB58       ; A live fallback record in this sweep enters $83:AB58.
80:F87F   8   8   RTS
```

### 83:AB58

Other-pool owner gate.

```asm
; Source    M   X   Instruction       Interpretation
83:AB58   8   8   LDY #$27
83:AB5A   8   8   LDA ($0C),Y       ; Read parent +$27 via the stored pointer.
83:AB5C   8   8   AND #$7F
83:AB5E   8   8   BNE $83:AB64      ; A nonzero low seven bits pass, including cart initial $40.
83:AB60   8   8   JML $8283A3       ; Otherwise release immediately.
```

### 83:AB64

Other-pool state dispatch.

```asm
; Source    M   X   Instruction       Interpretation
83:AB64   8   8   LDA $0F
83:AB66   8   8   BPL $83:AB6E      ; Skip the command unless the marker is negative.
83:AB68   8   8   LDA #$51
83:AB6A   8   8   JSL $8088A2
83:AB6E   8   8   LDX $01
83:AB70   8   8   JMP ($AB73,X)     ; State is taken from the destination record. The cart producer does not set it.
```

### 83:AB79

Other-pool setup if the fallback destination was empty.

```asm
; Source    M   X   Instruction       Interpretation
83:AB79   8   8   STZ $28
83:AB7B   8   8   JSL $84A07C
83:AB7F   8   8   STA $37           ; Store a helper result for subsequent targeting.
83:AB81   8   8   ASL A
83:AB82   8   8   ASL A
83:AB83   8   8   TAX
83:AB84   8   8   REP #$20
83:AB86  16   8   LDA $EE37,X
83:AB89  16   8   ASL A
83:AB8A  16   8   STA $1A           ; Derive X velocity from a doubled table word.
83:AB8C  16   8   LDA $EE39,X
83:AB8F  16   8   ASL A
83:AB90  16   8   STA $1C           ; Set Y velocity similarly.
83:AB92  16   8   LDA #$C319
83:AB95  16   8   STA $20           ; This rectangle is $C319, different from the cart weapon box.
83:AB97  16   8   SEP #$20
83:AB99   8   8   LDA #$28
83:AB9B   8   8   STA $38           ; Start a 40-update counter.
83:AB9D   8   8   LDA $7F8269
83:ABA1   8   8   STA $18
83:ABA3   8   8   LDA $7F8369
83:ABA7   8   8   STA $11
83:ABA9   8   8   LDA #$75
83:ABAB   8   8   STA $16
83:ABAD   8   8   LDA #$16
83:ABAF   8   8   JSL $848F07
83:ABB3   8   8   LDA #$02
83:ABB5   8   8   STA $01           ; Select state two.
83:ABB7   8   8   LDA #$02
83:ABB9   8   8   STA $26
83:ABBB   8   8   STA $27
83:ABBD   8   8   JSL $849B03       ; Invoke the contact helper.
83:ABC1   8   8   JML $8280B4       ; Queue through the shared view routine.
```

### 83:ABC5

Other-pool timed state.

```asm
; Source    M   X   Instruction       Interpretation
83:ABC5   8   8   JSL $82820A
83:ABC9   8   8   DEC $38
83:ABCB   8   8   BNE $83:ABD1      ; Continue until the predecrement is zero.
83:ABCD   8   8   LDA #$04
83:ABCF   8   8   STA $01           ; Select offset four but still finish this visit.
83:ABD1   8   8   JSL $848EEA
83:ABD5   8   8   JSL $849B03
83:ABD9   8   8   JML $8280B4       ; Queue after the contact call.
```

### 82:806E

View check for normal and wrecked carts.

```asm
; Source    M   X   Instruction       Interpretation
82:806E   8   8   REP #$20
82:8070  16   8   SEC
82:8071  16   8   LDA $05
82:8073  16   8   SBC $1E4D
82:8076  16   8   CLC
82:8077  16   8   ADC #$0040
82:807A  16   8   CMP #$0180
82:807D  16   8   BCS $82:808C      ; Reject unsigned X minus view X plus 64 at 384 or above.
82:807F  16   8   SEC
82:8080  16   8   LDA $08
82:8082  16   8   SBC $1E50
82:8085  16   8   CLC
82:8086  16   8   ADC #$0040
82:8089  16   8   CMP #$0160        ; Y uses threshold 352 and the same bias.
82:808C  16   8   SEP #$20          ; Preserve the comparison carry.
82:808E   8   8   RTL
```

### 82:8387

Parent release.

```asm
; Source    M   X   Instruction       Interpretation
82:8387   8   8   SEP #$20
82:8389   8   8   REP #$10
82:838B   8  16   LDX $0C
82:838D   8  16   BEQ $82:8398      ; Skip the external clear if the cart has no event link.
82:838F   8  16   PHB
82:8390   8  16   LDA #$7E
82:8392   8  16   PHA
82:8393   8  16   PLB
82:8394   8  16   STZ $0000,X       ; Clear the event byte in bank $7E.
82:8397   8  16   PLB
82:8398   8  16   REP #$20
82:839A  16  16   STZ $00           ; Clear parent activity and primary. The weapon checks this on its own turn.
82:839C  16  16   STZ $02
82:839E  16  16   STZ $0E
82:83A0  16  16   SEP #$20
82:83A2   8  16   RTL
```

### 88:9A09

Wrecked cart still has an active record.

```asm
; Source    M   X   Instruction       Interpretation
88:9A09   8   8   JSL $82806E
88:9A0D   8   8   BCC $88:9A13      ; In range proceeds to crash states.
88:9A0F   8   8   JML $828387       ; An out-of-range wreck follows the same release path.
```

### 88:9A13

Crash controller.

```asm
; Source    M   X   Instruction       Interpretation
88:9A13   8   8   LDX $02
88:9A15   8   8   JSR ($9A23,X)     ; Use crash substate instead of normal motion.
88:9A18   8   8   LDA $0B9C
88:9A1B   8   8   LSR A
88:9A1C   8   8   BCC $88:9A22      ; Submit the wreck only on odd ticks. The weapon mirror has no equivalent parity check.
88:9A1E   8   8   JSL $8280B4
88:9A22   8   8   RTL
```

### 88:9A29

Wreck setup.

```asm
; Source    M   X   Instruction       Interpretation
88:9A29   8   8   LDA #$02
88:9A2B   8   8   STA $02           ; Advance to offset two.
88:9A2D   8   8   JSL $84A4AB
88:9A31   8   8   REP #$20
88:9A33  16   8   LDA #$0100
88:9A36  16   8   BIT $1A
88:9A38  16   8   BPL $88:9A3D
88:9A3A  16   8   LDA #$FF00
88:9A3D  16   8   STA $1A           ; Keep the sign of X velocity with magnitude $0100.
88:9A3F  16   8   LDA #$0400
88:9A42  16   8   STA $1C           ; Start upward at $0400.
88:9A44  16   8   LDA #$0040
88:9A47  16   8   STA $1E           ; Set acceleration $0040.
88:9A49  16   8   SEP #$20
88:9A4B   8   8   LDA #$03
88:9A4D   8   8   JSL $848F07
88:9A51   8   8   RTS
```

### 88:9A52

Wreck marker.

```asm
; Source    M   X   Instruction       Interpretation
88:9A52   8   8   LDA $0F
88:9A54   8   8   BPL $88:9A5D      ; Skip fragment production while the marker is nonnegative.
88:9A56   8   8   JSR $9B12
88:9A59   8   8   LDA #$04
88:9A5B   8   8   STA $02           ; Advance to motion.
88:9A5D   8   8   JSL $848EEA
88:9A61   8   8   RTS
```

### 88:9A62

Wreck motion.

```asm
; Source    M   X   Instruction       Interpretation
88:9A62   8   8   JSL $828174       ; Move the still-active parent.
88:9A66   8   8   RTS
```

### 88:9A67

Leading contact.

```asm
; Source    M   X   Instruction       Interpretation
88:9A67   8   8   LDA $2B
88:9A69   8   8   BIT #$03
88:9A6B   8   8   BEQ $88:9A96      ; No lateral flags returns immediately.
88:9A6D   8   8   LDA $2D
88:9A6F   8   8   CMP #$3C
88:9A71   8   8   BNE $88:9A76
88:9A73   8   8   JMP $9AAD         ; Type $3C delegates to a separate handler.
```

### 88:9A76

Crash transition.

```asm
; Source    M   X   Instruction       Interpretation
88:9A76   8   8   CMP #$34
88:9A78   8   8   BNE $88:9A84      ; Ordinary contacts reverse the cart.
88:9A7A   8   8   JSR $9B70
88:9A7D   8   8   LDA #$04
88:9A7F   8   8   STA $01           ; Type $34 sets parent primary four without retiring the cart.
88:9A81   8   8   STZ $02           ; Begin crash substate zero.
88:9A83   8   8   RTS
```

### 88:9A84

Rebound.

```asm
; Source    M   X   Instruction       Interpretation
88:9A84   8   8   LDA $33
88:9A86   8   8   EOR #$40
88:9A88   8   8   STA $33           ; Toggle direction bit six.
88:9A8A   8   8   REP #$20
88:9A8C  16   8   LDA $1A
88:9A8E  16   8   EOR #$FFFF
88:9A91  16   8   INC A
88:9A92  16   8   STA $1A           ; Negate horizontal velocity. The weapon picks up the new velocity on its next mirror.
88:9A94  16   8   SEP #$20
88:9A96   8   8   RTS
```

### 84:9B43

Receiver-side scan of weapon records.

```asm
; Source    M   X   Instruction       Interpretation
84:9B43   8   8   REP #$10
84:9B45   8  16   LDA $27
84:9B47   8  16   AND #$7F
84:9B49   8  16   STA $27           ; Clear receiver bit seven and reject zero health.
84:9B4B   8  16   BEQ $84:9B79
84:9B4D   8  16   LDA $30
84:9B4F   8  16   BNE $84:9B79      ; Receiver suppression blocks the scan.
84:9B51   8  16   LDA $0E
84:9B53   8  16   BEQ $84:9B79      ; The receiver needs its view flag.
84:9B55   8  16   LDX #$1228        ; Start with player weapon zero. No adjacent-pool entries are scanned.
84:9B58   8  16   SEP #$20
84:9B5A   8  16   LDA $0000,X
84:9B5D   8  16   BEQ $84:9B6D      ; Skip inactive shots.
84:9B5F   8  16   LDA $0030,X
84:9B62   8  16   BNE $84:9B6D      ; Skip suppressed shots. This does not test weapon +$0E, +$01 or the owner link.
84:9B64   8  16   JSL $849C0E
84:9B68   8  16   BCC $84:9B6D      ; No overlap advances X.
84:9B6A   8  16   JMP $9E10         ; Process the first matching pair.
```

### 84:9B6D

Weapon scan continuation.

```asm
; Source    M   X   Instruction       Interpretation
84:9B6D   8  16   REP #$21
84:9B6F  16  16   TXA
84:9B70  16  16   ADC #$0040        ; Advance one record.
84:9B73  16  16   TAX
84:9B74  16  16   CMP #$1428
84:9B77  16  16   BCC $84:9B58      ; Use the same $1428 exclusive bound.
84:9B79  16  16   SEP #$30
84:9B7B   8   8   LDA #$00          ; Return zero if none qualifies.
84:9B7D   8   8   RTL
```

### 84:9C0E

Rectangle test entry.

```asm
; Source    M   X   Instruction       Interpretation
84:9C0E   8  16   PHY
84:9C0F   8  16   LDY $20
84:9C11   8  16   BNE $84:9C16      ; Missing receiver rectangle returns carry clear.
84:9C13   8  16   PLY
84:9C14   8  16   CLC
84:9C15   8  16   RTL
```

### 84:9C16

Candidate rectangle guard.

```asm
; Source    M   X   Instruction       Interpretation
84:9C16   8  16   LDY $0020,X
84:9C19   8  16   BNE $84:9C1E      ; Missing weapon rectangle returns carry clear.
84:9C1B   8  16   PLY
84:9C1C   8  16   CLC
84:9C1D   8  16   RTL
```

### 84:9C1E

Box geometry for the deck and its attack.

```asm
; Source    M   X   Instruction       Interpretation
84:9C1E   8  16   REP #$20
84:9C20  16  16   PHX
84:9C21  16  16   LDA $0005,X
84:9C24  16  16   STA $0004         ; Stage candidate integer X and Y in low memory.
84:9C27  16  16   LDA $0008,X
84:9C2A  16  16   STA $0006
84:9C2D  16  16   LDA $05
84:9C2F  16  16   STA $000C
84:9C32  16  16   LDA $08
84:9C34  16  16   STA $000E
84:9C37  16  16   SEP #$20
84:9C39   8  16   LDA $0011,X
84:9C3C   8  16   STA $0008         ; Copy flags used to mirror X offsets.
84:9C3F   8  16   LDA $11
84:9C41   8  16   STA $0009
84:9C44   8  16   LDY $0020,X       ; Load the candidate box word, $C036 for the initialized attack.
84:9C47   8  16   LDX $20           ; Load the direct-page receiver box.
84:9C49   8  16   PHD
84:9C4A   8  16   PEA $0000
84:9C4D   8  16   PLD               ; Use zero direct page for scratch.
84:9C4E   8  16   LDA $0002,X
84:9C51   8  16   CLC
84:9C52   8  16   ADC $0002,Y       ; Sum both half widths in byte A.
84:9C55   8  16   STA $00
84:9C57   8  16   STZ $01
84:9C59   8  16   LDA $0003,X
84:9C5C   8  16   CLC
84:9C5D   8  16   ADC $0003,Y       ; Sum both half heights.
84:9C60   8  16   STA $02
84:9C62   8  16   STZ $03
84:9C64   8  16   REP #$21
84:9C66  16  16   LDA $0000,Y
84:9C69  16  16   AND #$00FF
84:9C6C  16  16   BIT #$0080
84:9C6F  16  16   BEQ $84:9C74      ; Sign-extend the horizontal candidate offset.
84:9C71  16  16   ORA #$FF00
84:9C74  16  16   BIT $07
84:9C76  16  16   BVC $84:9C7C      ; Negate the offset if candidate bit six is set. Zero stays zero.
84:9C78  16  16   EOR #$FFFF
84:9C7B  16  16   INC A
84:9C7C  16  16   STA $0A
84:9C7E  16  16   STZ $10
84:9C80  16  16   LDA $0000,X
84:9C83  16  16   AND #$00FF
84:9C86  16  16   BIT #$0080
84:9C89  16  16   BEQ $84:9C8E
84:9C8B  16  16   ORA #$FF00
84:9C8E  16  16   BIT $08
84:9C90  16  16   BVC $84:9C96
84:9C92  16  16   EOR #$FFFF
84:9C95  16  16   INC A
84:9C96  16  16   ADC $0C
84:9C98  16  16   SEC
84:9C99  16  16   SBC $04
84:9C9B  16  16   SEC
84:9C9C  16  16   SBC $0A
84:9C9E  16  16   BPL $84:9CA6      ; Take the magnitude of the center difference and retain the sign in scratch.
84:9CA0  16  16   DEC $10
84:9CA2  16  16   EOR #$FFFF
84:9CA5  16  16   INC A
84:9CA6  16  16   STA $04
84:9CA8  16  16   LDA $00
84:9CAA  16  16   SEC
84:9CAB  16  16   SBC $04           ; Subtract absolute X separation from the combined half widths.
84:9CAD  16  16   INC A             ; Store overlap plus one without changing carry.
84:9CAE  16  16   STA $04
84:9CB0  16  16   BIT $0F
84:9CB2  16  16   BMI $84:9CB8
84:9CB4  16  16   EOR #$FFFF
84:9CB7  16  16   INC A
84:9CB8  16  16   STA $00
84:9CBA  16  16   BCC $84:9D01      ; Reject only a separation greater than the sum. Equality passes.
84:9CBC  16  16   LDA $0001,Y
84:9CBF  16  16   AND #$00FF
84:9CC2  16  16   BIT #$0080
84:9CC5  16  16   BEQ $84:9CCA      ; Sign-extend the vertical candidate offset.
84:9CC7  16  16   ORA #$FF00
84:9CCA  16  16   STA $0A
84:9CCC  16  16   STZ $10
84:9CCE  16  16   LDA $0001,X
84:9CD1  16  16   AND #$00FF
84:9CD4  16  16   BIT #$0080
84:9CD7  16  16   BEQ $84:9CDC
84:9CD9  16  16   ORA #$FF00
84:9CDC  16  16   CLC
84:9CDD  16  16   ADC $0E
84:9CDF  16  16   SEC
84:9CE0  16  16   SBC $06
84:9CE2  16  16   SEC
84:9CE3  16  16   SBC $0A
84:9CE5  16  16   BPL $84:9CED
84:9CE7  16  16   DEC $10
84:9CE9  16  16   EOR #$FFFF
84:9CEC  16  16   INC A
84:9CED  16  16   STA $06
84:9CEF  16  16   LDA $02
84:9CF1  16  16   SEC
84:9CF2  16  16   SBC $06           ; The vertical subtraction likewise leaves carry set for equality.
84:9CF4  16  16   INC A
84:9CF5  16  16   STA $06
84:9CF7  16  16   BIT $0F
84:9CF9  16  16   BMI $84:9CFF
84:9CFB  16  16   EOR #$FFFF
84:9CFE  16  16   INC A
84:9CFF  16  16   STA $02           ; Write signed Y depth.
84:9D01  16  16   SEP #$20
84:9D03   8  16   PLD               ; Restore D and both indexes, preserving carry.
84:9D04   8  16   PLX
84:9D05   8  16   PLY
84:9D06   8  16   RTL
```

### 84:9E10

Receiver row and weapon column.

```asm
; Source    M   X   Instruction       Interpretation
84:9E10   8  16   REP #$20
84:9E12  16  16   STX $1F1E         ; Save the weapon slot address.
84:9E15  16  16   LDA $000A,X
84:9E18  16  16   AND #$00FF        ; Use the low selector byte only, here $1B.
84:9E1B  16  16   STA $0000
84:9E1E  16  16   LDA $28
84:9E20  16  16   AND #$00FF
84:9E23  16  16   ASL A             ; Double the receiver index to find a word offset.
84:9E24  16  16   TAY
84:9E25  16  16   LDA $EF37,Y       ; Load a relative displacement from $86:EF37. Rows one and two share $0046 and row three uses $00A0.
84:9E28  16  16   CLC
84:9E29  16  16   ADC $0000         ; Add the weapon column to that displacement.
84:9E2C  16  16   TAY
84:9E2D  16  16   SEP #$20
84:9E2F   8  16   STZ $0005
84:9E32   8  16   LDA $0000
84:9E35   8  16   STA $1F1D         ; Save the attack ID.
84:9E38   8  16   LDA #$01
84:9E3A   8  16   STA $0004
84:9E3D   8  16   LDA #$00
84:9E3F   8  16   XBA
84:9E40   8  16   LDA $EF37,Y       ; Read one byte at $86:EF37 plus row displacement plus column.
84:9E43   8  16   BPL $84:9E53      ; Values below $80 use the direct path.
84:9E45   8  16   STX $0000
84:9E48   8  16   AND #$7F
84:9E4A   8  16   TAX
84:9E4B   8  16   JSR ($9EE5,X)     ; High-bit entries use the masked offset in a response vector.
84:9E4E   8  16   LDX $0000
84:9E51   8  16   BRA $84:9EA4
```

### 84:9E53

Direct receiver response.

```asm
; Source    M   X   Instruction       Interpretation
84:9E53   8  16   BNE $84:9E58
84:9E55   8  16   STZ $0004         ; A zero damage entry clears the result flag.
84:9E58   8  16   LDA $1F1D
84:9E5B   8  16   CMP #$19
84:9E5D   8  16   BEQ $84:9E63
84:9E5F   8  16   CMP #$1A
84:9E61   8  16   BNE $84:9E69      ; ID $1B skips the special command for $19 and $1A.
84:9E63   8  16   LDA #$3C
84:9E65   8  16   JSL $8088A2
84:9E69   8  16   LDA $27
84:9E6B   8  16   AND #$7F
84:9E6D   8  16   SEC
84:9E6E   8  16   SBC $EF37,Y       ; Subtract the selected byte from seven-bit receiver health.
84:9E71   8  16   BMI $84:9E94      ; Negative or zero goes to the terminal case.
84:9E73   8  16   BEQ $84:9E94
84:9E75   8  16   STA $27           ; Store positive remaining health.
84:9E77   8  16   LDA #$11
84:9E79   8  16   JSL $8088A2
84:9E7D   8  16   LDA #$08
84:9E7F   8  16   STA $0001,X       ; Set the weapon primary to offset eight, another mirror alias.
84:9E82   8  16   STZ $0002,X       ; Clear the weapon secondary bytes.
84:9E85   8  16   STZ $0003,X
84:9E88   8  16   LDA $000A,X
84:9E8B   8  16   CMP #$1D
84:9E8D   8  16   BEQ $84:9EA0      ; Only $1D bypasses suppression here.
84:9E8F   8  16   INC $0030,X       ; Increment weapon +$30. The cart mirror itself never clears this after setup.
84:9E92   8  16   BRA $84:9EA0
```

### 84:9E94

Terminal hit and direction.

```asm
; Source    M   X   Instruction       Interpretation
84:9E94   8  16   STZ $27           ; Clear receiver health and set result $FF.
84:9E96   8  16   LDA #$FF
84:9E98   8  16   STA $0004
84:9E9B   8  16   LDA #$06
84:9E9D   8  16   STA $0001,X       ; Set weapon primary six, also a mirror alias.
84:9EA0   8  16   LDA #$80
84:9EA2   8  16   TSB $27           ; Mark receiver bit seven in both direct paths.
84:9EA4   8  16   LDA #$00
84:9EA6   8  16   STA $1F1B
84:9EA9   8  16   LDY $001A,X       ; Inspect the signed X speed copied from the cart.
84:9EAC   8  16   BEQ $84:9EB7      ; If stationary, use X order instead.
84:9EAE   8  16   BPL $84:9EC0
84:9EB0   8  16   LDA #$40
84:9EB2   8  16   STA $1F1B         ; Negative speed sets the direction mask $40.
84:9EB5   8  16   BRA $84:9EC0
```

### 84:9EB7

Stationary direction.

```asm
; Source    M   X   Instruction       Interpretation
84:9EB7   8  16   LDY $0005,X
84:9EBA   8  16   CPY $05
84:9EBC   8  16   BCC $84:9EC0      ; Below the receiver X leave direction clear, otherwise set $40.
84:9EBE   8  16   BRA $84:9EB0
```

### 84:9EC0

Preserve the response around the shared helper.

```asm
; Source    M   X   Instruction       Interpretation
84:9EC0   8  16   LDA $0004
84:9EC3   8  16   PHA
84:9EC4   8  16   LDA $0005
84:9EC7   8  16   PHA
84:9EC8   8  16   PHX
84:9EC9   8  16   JSL $84A544       ; Call with the weapon index saved.
84:9ECD   8  16   PLX
84:9ECE   8  16   REP #$20
84:9ED0  16  16   LDA $0000
84:9ED3  16  16   STA $0033,X       ; Write two scratch words to weapon +$33 and +$35.
84:9ED6  16  16   LDA $0002
84:9ED9  16  16   STA $0035,X
84:9EDC  16  16   SEP #$30
84:9EDE   8   8   PLA
84:9EDF   8   8   BEQ $84:9EE3      ; The secondary result controls whether V is explicitly set.
84:9EE1   8   8   SEP #$40
84:9EE3   8   8   PLA               ; Restore the primary result to A.
84:9EE4   8   8   RTL
```

### 83:ABDD

Other-pool return toward the owner.

```asm
; Source    M   X   Instruction       Interpretation
83:ABDD   8   8   REP #$30
83:ABDF  16  16   LDX $0C
83:ABE1  16  16   LDA $0005,X
83:ABE4  16  16   STA $0004         ; Stage target X.
83:ABE7  16  16   LDA $0008,X
83:ABEA  16  16   SEC
83:ABEB  16  16   SBC #$0010
83:ABEE  16  16   STA $0006         ; Target owner Y minus sixteen.
83:ABF1  16  16   LDA $05
83:ABF3  16  16   STA $0000
83:ABF6  16  16   LDA $08
83:ABF8  16  16   STA $0002
83:ABFB  16  16   SEP #$30
83:ABFD   8   8   JSL $84A097       ; Get the target heading.
83:AC01   8   8   SEC
83:AC02   8   8   SBC $37
83:AC04   8   8   BEQ $83:AC10      ; An exact match holds heading.
83:AC06   8   8   AND #$10
83:AC08   8   8   BEQ $83:AC0E
83:AC0A   8   8   DEC $37           ; Adjust one step by the wrapped difference.
83:AC0C   8   8   BRA $83:AC10
```

### 83:AC0E

Other-pool arrival callback.

```asm
; Source    M   X   Instruction       Interpretation
83:AC0E   8   8   INC $37
83:AC10   8   8   LDA $37
83:AC12   8   8   AND #$1F
83:AC14   8   8   STA $37           ; Wrap the heading modulo 32.
83:AC16   8   8   ASL A
83:AC17   8   8   ASL A
83:AC18   8   8   TAX
83:AC19   8   8   REP #$30
83:AC1B  16  16   LDA $EE37,X
83:AC1E  16  16   ASL A
83:AC1F  16  16   STA $1A           ; Update velocity components from four-byte rows.
83:AC21  16  16   LDA $EE39,X
83:AC24  16  16   ASL A
83:AC25  16  16   STA $1C
83:AC27  16  16   JSL $82820A       ; Move before testing distance.
83:AC2B  16  16   LDX $0C
83:AC2D  16  16   LDA $05
83:AC2F  16  16   SEC
83:AC30  16  16   SBC $0005,X
83:AC33  16  16   BCS $83:AC39
83:AC35  16  16   EOR #$FFFF
83:AC38  16  16   INC A
83:AC39  16  16   CMP #$0006
83:AC3C  16  16   BCS $83:AC5C      ; Require X distance below six.
83:AC3E  16  16   LDA $08
83:AC40  16  16   CLC
83:AC41  16  16   ADC #$0010
83:AC44  16  16   SEC
83:AC45  16  16   SBC $0008,X
83:AC48  16  16   BCS $83:AC4E
83:AC4A  16  16   EOR #$FFFF
83:AC4D  16  16   INC A
83:AC4E  16  16   CMP #$0006
83:AC51  16  16   BCS $83:AC5C      ; Require the adjusted Y distance below six as well.
83:AC53  16  16   SEP #$20
83:AC55   8  16   INC $0037,X       ; Increment owner +$37. For a cart this is normally an even history cursor.
83:AC58   8  16   JML $8283A3       ; Free the returning projectile.
```

### 83:AC5C

Still approaching.

```asm
; Source    M   X   Instruction       Interpretation
83:AC5C  16  16   SEP #$30
83:AC5E   8   8   JSL $848EEA
83:AC62   8   8   JSL $849B03       ; Continue contact checks before queueing.
83:AC66   8   8   JML $8280B4
```

### 88:9A97

Why the alternate callback matters to a cart.

```asm
; Source    M   X   Instruction       Interpretation
88:9A97   8   8   LDX $37           ; Read +$37 as a byte offset.
88:9A99   8   8   LDA $08
88:9A9B   8   8   STA $7FD000,X     ; Store a Y word at $7F:D000 plus the cursor.
88:9A9F   8   8   LDA $09
88:9AA1   8   8   STA $7FD001,X
88:9AA5   8   8   TXA
88:9AA6   8   8   INC A
88:9AA7   8   8   INC A
88:9AA8   8   8   AND #$0F          ; Adding two and masking to four bits preserves parity. An increment by one elsewhere changes that parity.
88:9AAA   8   8   STA $37
88:9AAC   8   8   RTS
```

### 88:98B6

Rail action entry.

```asm
; Source    M   X   Instruction       Interpretation
88:98B6   8   8   LDX $03
88:98B8   8   8   BNE $88:98C7      ; Continue on initialized rail updates.
88:98BA   8   8   INC $03           ; Mark first update complete without reserving another shot.
88:98BC   8   8   STZ $1E
88:98BE   8   8   STZ $34
88:98C0   8   8   LDA #$00
88:98C2   8   8   JSL $848F07
88:98C6   8   8   RTS
```

### 88:98C7

Normal rail and history-derived launch.

```asm
; Source    M   X   Instruction       Interpretation
88:98C7   8   8   LDA $35
88:98C9   8   8   STA $36
88:98CB   8   8   JSR $9A67         ; Handle lateral contact.
88:98CE   8   8   LDA $0B9C
88:98D1   8   8   AND #$03
88:98D3   8   8   BNE $88:98DB      ; Skip the command on three out of four ticks.
88:98D5   8   8   LDA #$37
88:98D7   8   8   JSL $8088A2
88:98DB   8   8   LDA $34
88:98DD   8   8   BEQ $88:9917      ; No slope flag goes to the terrain check.
88:98DF   8   8   JSL $849AAB
88:98E3   8   8   CMP #$04
88:98E5   8   8   BNE $88:9917      ; Only result four takes the launch path.
88:98E7   8   8   LDA $37
88:98E9   8   8   INC A
88:98EA   8   8   INC A
88:98EB   8   8   AND #$0F          ; Read the next word after the advanced cursor modulo sixteen.
88:98ED   8   8   TAX
88:98EE   8   8   REP #$20
88:98F0  16   8   LDA $7FD000,X
88:98F4  16   8   SEC
88:98F5  16   8   SBC $08
88:98F7  16   8   BPL $88:98FC      ; Clamp the signed difference to a minimum of zero.
88:98F9  16   8   LDA #$0000
88:98FC  16   8   XBA
88:98FD  16   8   LSR A
88:98FE  16   8   LSR A
88:98FF  16   8   LSR A
88:9900  16   8   STA $1C           ; Store the byte-swapped difference shifted right three as vertical speed.
88:9902  16   8   SEP #$20
88:9904   8   8   STZ $1F
88:9906   8   8   LDA #$0D
88:9908   8   8   STA $1E
88:990A   8   8   LDA #$04
88:990C   8   8   STA $02           ; Enter ascent.
88:990E   8   8   STZ $03
88:9910   8   8   LDA #$FF
88:9912   8   8   STA $35
88:9914   8   8   STA $2F
88:9916   8   8   RTS
```

### 88:9917

Loss of rail.

```asm
; Source    M   X   Instruction       Interpretation
88:9917   8   8   LDA $2B
88:9919   8   8   BIT #$04
88:991B   8   8   BNE $88:9930      ; Ground bit two continues on the rail.
88:991D   8   8   LDA #$06
88:991F   8   8   STA $02           ; Otherwise select descent.
88:9921   8   8   STZ $03
88:9923   8   8   LDA #$FF
88:9925   8   8   STA $35
88:9927   8   8   STZ $1F
88:9929   8   8   LDA #$0D
88:992B   8   8   STA $1E           ; Apply gravity 13.
88:992D   8   8   STA $2F
88:992F   8   8   RTS
```

### 88:9930

Rail speed coupled to the attack.

```asm
; Source    M   X   Instruction       Interpretation
88:9930   8   8   JSL $849ACD
88:9934   8   8   STA $35
88:9936   8   8   CMP $36
88:9938   8   8   BEQ $88:9946      ; Reuse the acceleration fields when category is unchanged.
88:993A   8   8   ASL A
88:993B   8   8   TAX
88:993C   8   8   LDA $CE55,X       ; Read the two-byte category row.
88:993F   8   8   STA $1F
88:9941   8   8   LDA $CE56,X
88:9944   8   8   STA $34
88:9946   8   8   LDA $33
88:9948   8   8   ORA $34
88:994A   8   8   LSR A
88:994B   8   8   LSR A
88:994C   8   8   LSR A
88:994D   8   8   LSR A
88:994E   8   8   TAX
88:994F   8   8   JSR ($998A,X)     ; Combine direction and slope flags to choose the acceleration helper.
88:9952   8   8   REP #$20
88:9954  16   8   LDA $1A
88:9956  16   8   BPL $88:995C
88:9958  16   8   EOR #$FFFF
88:995B  16   8   INC A
88:995C  16   8   CMP #$0500
88:995F  16   8   BCC $88:996D      ; Cap absolute speed at five pixels per update.
88:9961  16   8   LDA #$0500
88:9964  16   8   BIT $1A
88:9966  16   8   BPL $88:996B
88:9968  16   8   LDA #$FB00
88:996B  16   8   STA $1A           ; Restore the original sign.
88:996D  16   8   SEP #$20
88:996F   8   8   JSL $848EEA
88:9973   8   8   LDA $2C
88:9975   8   8   LSR A
88:9976   8   8   BCC $88:9989      ; Loss of the rider skips the periodic effect. There is no weapon clear here.
88:9978   8   8   LDA $0B9C
88:997B   8   8   AND #$0F
88:997D   8   8   BNE $88:9989
88:997F   8   8   LDX #$02
88:9981   8   8   LDY #$02
88:9983   8   8   LDA #$0F
88:9985   8   8   JSL $84A33C
88:9989   8   8   RTS
```

### 88:9992

First rail integration path.

```asm
; Source    M   X   Instruction       Interpretation
88:9992   8   8   JSL $828174       ; Subtract unsigned +$1F from X velocity and integrate position.
88:9996   8   8   JMP $999D
```

### 88:9999

Second rail integration path.

```asm
; Source    M   X   Instruction       Interpretation
88:9999   8   8   JSL $828195       ; Add unsigned +$1F to X velocity and integrate position.
88:999D   8   8   LDX #$40          ; Direction mask starts at $40.
88:999F   8   8   BIT $1B
88:99A1   8   8   BPL $88:99A5
88:99A3   8   8   LDX #$00
88:99A5   8   8   STX $33           ; Store zero for negative X speed.
88:99A7   8   8   RTS
```

### 88:99A8

Ascent.

```asm
; Source    M   X   Instruction       Interpretation
88:99A8   8   8   JSR $9A67         ; Check walls before moving.
88:99AB   8   8   JSL $848EEA
88:99AF   8   8   JSL $828174
88:99B3   8   8   LDA $1D
88:99B5   8   8   BPL $88:99BB      ; A negative high velocity byte switches to descent.
88:99B7   8   8   LDA #$06
88:99B9   8   8   STA $02
88:99BB   8   8   RTS
```

### 88:99BC

Descent and small landing.

```asm
; Source    M   X   Instruction       Interpretation
88:99BC   8   8   JSR $9A67
88:99BF   8   8   JSL $848EEA
88:99C3   8   8   LDA $2B
88:99C5   8   8   BIT #$04
88:99C7   8   8   BEQ $88:99F6      ; Without ground contact continue moving.
88:99C9   8   8   JSR $9AE7
88:99CC   8   8   LDA #$08
88:99CE   8   8   JSL $84A333
88:99D2   8   8   REP #$20
88:99D4  16   8   LDA $1C
88:99D6  16   8   EOR #$FFFF
88:99D9  16   8   INC A
88:99DA  16   8   LSR A
88:99DB  16   8   LSR A
88:99DC  16   8   CMP #$00C0        ; Compare a quarter of the negated velocity against $00C0.
88:99DF  16   8   SEP #$20
88:99E1   8   8   BCS $88:99EC      ; Carry survives SEP. At or above the threshold rebound.
88:99E3   8   8   LDA #$02
88:99E5   8   8   STA $02           ; Otherwise resume the rail.
88:99E7   8   8   STZ $03
88:99E9   8   8   STZ $2F
88:99EB   8   8   RTS
```

### 88:99EC

Larger landing.

```asm
; Source    M   X   Instruction       Interpretation
88:99EC   8   8   STA $1C
88:99EE   8   8   XBA               ; Store the high byte of the rebound through XBA.
88:99EF   8   8   STA $1D
88:99F1   8   8   LDA #$04
88:99F3   8   8   STA $02           ; Select ascent.
88:99F5   8   8   RTS
```

### 88:99F6

Continue descent.

```asm
; Source    M   X   Instruction       Interpretation
88:99F6   8   8   JSL $828174
88:99FA   8   8   REP #$20
88:99FC  16   8   LDA #$FD00
88:99FF  16   8   CMP $1C
88:9A01  16   8   BMI $88:9A05      ; Only clamp when the signed comparison allows it.
88:9A03  16   8   STA $1C           ; Store minus three pixels per update.
88:9A05  16   8   SEP #$20
88:9A07   8   8   RTS
```

## Sources

- `docs/objects/README.md`
- `docs/parity/native-dispatch/x1.md`
- `tools/parity/native_placements.py`
- `docs/parity/native-code/x1/x1-service-80d2c1.md`
- `docs/parity/native-code/x1/x1-sting-chameleon.md`
- `docs/parity/native-code/x1/x1-terrain-motion.md`
- `XSharp.Objects.X1/MineCart.cs`
- `XSharpShared/Engine/Players/X1/X1EnemyDamageData.g.cs`
- `XSharp.Tests/MineCartCombatTests.cs`

## Open questions

- Static only. Confirm full occupancy by tracing $88:9BC9 through $9BDB with M8, X16, binary arithmetic and B=$14. Prior contents at $14E8 decide activity and primary. Arrival at $83:AC55 is conditional, not an observed history change.
- The scanner may see stale box data before first initialization. Reuse of a parent slot by another active $2B passes the link check. Live overlap order, other suppression writers and high-bit receiver special cases were not established.
