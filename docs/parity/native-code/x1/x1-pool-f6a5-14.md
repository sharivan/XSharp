# X1 — Charged Storm Tornado, player weapon $14 and its independently scheduled companion

No stage family maps directly to this pool. The X1 menu and $1F8F inventory word identify Storm Tornado at selector $0A. With request four, the mapper calculates 5 + 6 + 9 = $14. The two $0100 debits saturate separately, so one whole point can pass. The primary positions itself 96 above the player, then tries once to create an unlinked $14 variant at 96 below the player. Each samples the player at its own setup and uses a separate countdown. The primary alone owns both player counts. A failed companion allocation leaves the primary running.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player D = $0BA8 | +$33 | 2 | Selector ten identifies Storm Tornado. The energy lookup also reads the high byte at +$34 and assumes zero here. | `81:93B6`, `81:94CE`, `81:94D4`, `81:951A` |
| Player D = $0BA8 | +$35 | 1 | Occupancy count at $0BDD. Incremented once on activation, decremented by the primary alone. | `81:93AB`, `81:93E6`, `81:9476`, `83:A0AA` |
| Player D = $0BA8 | +$59 | 1 | Pending firing request. Four selects the charged surcharge and ID supplement. | `81:94A5`, `81:94F3`, `81:9428`, `81:94A2` |
| Player D = $0BA8 | +$67 | 1 | Unsigned active-weapon quota applied before allocation. | `81:93AD`, `81:943F` |
| Player D = $0BA8 | +$7D | 1 | Charged ownership count at $0C25, acquired during primary setup before the secondary attempt. | `81:94AD`, `83:A008`, `83:A0AD` |
| WRAM | $1F0D | 1 | One-based marker $15 suppresses another admission in the same pass and indexes the pose gate. | `81:93B1`, `81:93CC`, `81:945E`, `81:9481` |
| WRAM | $1F8F | 2 | Packed energy selected at $1F85 plus $000A. Two separately saturated $0100 debits for a charged request. | `81:94D6`, `81:94ED`, `81:950F` |
| WRAM | $1F13 | 1 | Selects ordinary or restricted player weapon processing. | `80:D233` |
| WRAM | $0B9C | 1 | Bit zero controls the expanded visibility request only. | `83:A02E`, `83:A031`, `83:A032` |
| Weapon slot | +$00 | 1 | Occupancy byte. Allocation tests the word that also includes the phase. | `82:8343`, `81:93E8`, `83:A0BB`, `83:A022`, `82:83A5` |
| Weapon slot | +$01 | 1 | Phase offset 0, 2, 4, 6 or 8. The final three entries alias one restore routine. | `83:9FAA`, `83:9FC4`, `83:A011` |
| Weapon slot | +$02 | 1 | Action offset zero, two, four or six. Saved after every surviving update. | `83:A015`, `83:A01D`, `83:A026`, `83:A05D`, `83:A07C`, `83:A09D` |
| Weapon slot | +$03 | 1 | First-visit latch inside each action. Reset for the timed and closing actions. | `83:A019`, `83:A047`, `83:A05F`, `83:A06A`, `83:A07E`, `83:A089` |
| Weapon slot | +$05 | 2 | Integer X sampled from the player at each half setup. | `83:9FF0`, `83:9FF3`, `80:D43B`, `82:8092` |
| Weapon slot | +$08 | 2 | Integer Y sampled with an offset of minus or plus 96. | `83:9FEB`, `83:9FEE`, `80:D43F`, `82:80A3` |
| Weapon slot | +$0A | 1 | Selector $14 for both records, separate from the phase and action offsets. | `81:952C`, `83:A0C0`, `80:D449` |
| Weapon slot | +$0B | 1 | Zero for the primary and $14 on the secondary allocation. Any nonzero value takes the secondary branches. | `81:93EB`, `81:947B`, `83:A0C3`, `83:9FE4`, `83:9FAF`, `83:A0A4` |
| Weapon slot | +$0E | 1 | Visibility flag cleared on rejection. The update checks occupancy separately. | `80:D447`, `82:80B1`, `82:80DD` |
| Weapon slot | +$0F | 1 | Sequence marker. The sign controls transitions before ticking and the low nibble selects a descriptor after ticking. | `83:A057`, `83:A097`, `84:8F44`, `83:A0CB` |
| Weapon slot | +$10 | 1 | Request selector $FF used as a doubled word offset into the runtime table. | `83:9FC8`, `84:8FE8`, `84:8FED` |
| Weapon slot | +$12 | 1 | Queue offset zero for both halves. | `83:9FD0`, `82:80E1` |
| Weapon slot | +$13 | 1 | Sequence countdown loaded by selection and decremented on sequence ticks. | `84:8F3E`, `84:8EEE` |
| Weapon slot | +$14 | 2 | Sequence cursor, with relative adjustment when the marker is negative. | `84:8EF8`, `84:8F01`, `84:8F38` |
| Weapon slot | +$17 | 1 | Request selector with high pending bit set by the sequence reader. Only primary service consumes it here. | `83:A006`, `84:8F49`, `84:8F4D`, `84:8FDA`, `84:8FE0` |
| Weapon slot | +$20 | 2 | Short descriptor address at $BFD4 plus four times the marker low nibble. | `83:A0D2`, `83:A0D5` |
| Weapon slot | +$30 | 1 | Initialized to two, cleared on opening and restore, incremented on primary retirement. | `83:9FCE`, `83:A01B`, `83:A049`, `83:A0A8` |
| Weapon slot | +$31 | 2 | Short base $AECF for the primary service, read through its bank-$85 indirect access. | `83:9FF8`, `84:8FFE`, `84:9000` |
| Weapon slot | +$37 | 1 | Per-half count of 30 active middle calls, including the initialization call. | `83:A06E`, `83:A076` |
| Weapon slot | +$38 | 2 | Two saved bytes holding the action and its latch. The timer itself is not reloaded on phase restoration. | `83:9FD2`, `83:9FD4`, `83:A013`, `83:A017`, `83:A028`, `83:A02C` |
| Player D = $0BA8 | +$5B | 1 | Level one indexes request four on release. A nonzero charged owner can override this level. | `81:98CE`, `81:989B`, `81:989D` |
| Receiver scan, weapon X | +$30 | 1 | A nonzero value excludes that slot before the overlap call. | `84:9B5F`, `84:9B62` |
| Receiver scan, weapon X | +$20 | 2 | Short descriptor address, read through the normal data bank. | `84:9C16`, `84:9C44` |
| DB $86, first eleven collision records | $BFD4 | 44 | Four bytes each. All eleven have zero X offset and horizontal radius 40. Signed Y offsets are 0, 14, 27, 43, 59, -16, -32, -44, -60, -76, -91. Corresponding vertical radii are 83, 66, 54, 38, 22, 100, 83, 70, 53, 36, 21. These values do not establish which markers occur. | `83:A0D2`, `83:A0D5`, `84:9C52`, `84:9C5D`, `84:9C66`, `84:9CBC` |
| Receiver D | +$28 | 1 | Row selector in the hit response directory. | `84:9E1E`, `84:9E25` |
| Weapon X | +$01 | 1 | Response phase. All three paths restore action and latch at $83:A00F. | `84:9EEE`, `84:9E9D`, `84:9E7F`, `83:A011` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D22D` | `2E 81 81` | encoded | `81:812E` | `80:D22C` | Player update preceding the weapon pass. |
| `80:D239` | `10 D4` | `80` | `80:D410` | `80:D238` | Restricted sweep. |
| `80:D23E` | `F3 D3` | `80` | `80:D3F3` | `80:D23D` | Ordinary sweep. |
| `80:D400` | `39 D4` | `80` | `80:D439` | `80:D3FF` | Save integer coordinates before choosing the handler. |
| `80:D41F` | `43 D4` | `80` | `80:D443` | `80:D41E` | Dispatch in restricted mode. |
| `80:D428` | `B4 80 82` | encoded | `82:80B4` | `80:D427` | Restricted visibility service, distinct from the larger area used by this controller. |
| `80:F6CD` | `45 F7` | `80` | `80:F745` | `80:D44D` | Selector $14 indexes the bank-$80 table at $F6A5 + 2 * $14. |
| `80:F746` | `AA 9F 83` | encoded | `83:9FAA` | `80:F745` | Long call to the assigned controller. |
| `81:8432` | `A8 93` | `81` | `81:93A8` | `81:8431` | Variable pose admission. |
| `81:89CE` | `2B 94` | `81` | `81:942B` | `81:89CD` | Fixed pose admission. |
| `81:93C1` | `3E 83 82` | encoded | `82:833E` | `81:93C0` | Regular weapon request. |
| `81:93C7` | `A5 94` | `81` | `81:94A5` | `81:93C6` | Map selector and charge level to the weapon ID. |
| `81:93D0` | `FA 9F` | `81` | `81:9FFA` | `81:93CF` | Preserve X across post-mapping request handling. |
| `81:93EF` | `3D 9D` | `81` | `81:9D3D` | `81:93EE` | Optional buster supplement gate. |
| `81:9453` | `3E 83 82` | encoded | `82:833E` | `81:9452` | Fixed-pose weapon request. |
| `81:9459` | `A5 94` | `81` | `81:94A5` | `81:9458` | Use the same ID mapper. |
| `81:9462` | `FA 9F` | `81` | `81:9FFA` | `81:9461` | Same command gate on the fixed path. |
| `81:947F` | `3D 9D` | `81` | `81:9D3D` | `81:947E` | Buster-only supplement check. |
| `81:9891` | `D5 98` | `81` | `81:98D5` | `81:9890` | Release-state comparison. |
| `82:80EA` | `0B 81` | `82` | `82:810B` | `82:80E7` | Visibility queue offset $00 selects the word in bank $82. |
| `82:80EC` | `20 81` | `82` | `82:8120` | `82:80E7` | Visibility queue offset $02 selects the word in bank $82. |
| `82:80EE` | `35 81` | `82` | `82:8135` | `82:80E7` | Visibility queue offset $04 selects the word in bank $82. |
| `82:80F0` | `4A 81` | `82` | `82:814A` | `82:80E7` | Visibility queue offset $06 selects the word in bank $82. |
| `82:80F2` | `5F 81` | `82` | `82:815F` | `82:80E7` | Visibility queue offset $08 selects the word in bank $82. |
| `82:80F4` | `F6 80` | `82` | `82:80F6` | `82:80E7` | Visibility queue offset $0A selects the word in bank $82. |
| `83:9FB4` | `CA 8F 84` | encoded | `84:8FCA` | `83:9FB3` | Primary-only request service. |
| `83:9FB8` | `C2 9F` | `83` | `83:9FC2` | `83:9FAC` | Weapon phase offset $00 selects the word in bank $83. |
| `83:9FBA` | `1D A0` | `83` | `83:A01D` | `83:9FAC` | Weapon phase offset $02 selects the word in bank $83. |
| `83:9FBC` | `0F A0` | `83` | `83:A00F` | `83:9FAC` | Weapon phase offset $04 selects the word in bank $83. |
| `83:9FBE` | `0F A0` | `83` | `83:A00F` | `83:9FAC` | Weapon phase offset $06 selects the word in bank $83. |
| `83:9FC0` | `0F A0` | `83` | `83:A00F` | `83:9FAC` | Weapon phase offset $08 selects the word in bank $83. |
| `83:A00C` | `B5 A0` | `83` | `83:A0B5` | `83:A00B` | Call the companion creator by local tail transfer. |
| `83:A035` | `8F 80 82` | encoded | `82:808F` | `83:A034` | Expanded visibility test. |
| `83:A039` | `C9 A0` | `83` | `83:A0C9` | `83:A038` | Derive the descriptor after the action returns. |
| `83:A03B` | `43 A0` | `83` | `83:A043` | `83:A01F` | Weapon action offset $00 selects the word in bank $83. |
| `83:A03D` | `66 A0` | `83` | `83:A066` | `83:A01F` | Weapon action offset $02 selects the word in bank $83. |
| `83:A03F` | `85 A0` | `83` | `83:A085` | `83:A01F` | Weapon action offset $04 selects the word in bank $83. |
| `83:A041` | `A4 A0` | `83` | `83:A0A4` | `83:A01F` | Weapon action offset $06 selects the word in bank $83. |
| `83:A054` | `07 8F 84` | encoded | `84:8F07` | `83:A053` | Opening sequence selection. |
| `83:A062` | `EA 8E 84` | encoded | `84:8EEA` | `83:A061` | Opening sequence tick. |
| `83:A073` | `07 8F 84` | encoded | `84:8F07` | `83:A072` | Middle sequence selection. |
| `83:A081` | `EA 8E 84` | encoded | `84:8EEA` | `83:A080` | Middle sequence tick. |
| `83:A094` | `07 8F 84` | encoded | `84:8F07` | `83:A093` | Closing sequence selection. |
| `83:A0A0` | `EA 8E 84` | encoded | `84:8EEA` | `83:A09F` | Closing sequence tick. |
| `83:A0B1` | `A3 83 82` | encoded | `82:83A3` | `83:A0B0` | Shared projectile release. |
| `83:A0B6` | `3E 83 82` | encoded | `82:833E` | `83:A0B5` | Player weapon pool search. |
| `84:9B65` | `0E 9C 84` | encoded | `84:9C0E` | `84:9B64` | Use the descriptor installed after the tornado action. |
| `84:9B6B` | `10 9E` | `84` | `84:9E10` | `84:9B6A` | Resolve the receiver response. |
| `84:9EE5` | `E9 9E` | `84` | `84:9EE9` | `84:9E4B` | Special response offset $00 selects the word in bank $84. |
| `84:9EE7` | `0B 9F` | `84` | `84:9F0B` | `84:9E4B` | Special response offset $02 selects the word in bank $84. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D21C

Main pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D21C   8   8   STZ $1F0D         ; Clear the shared weapon marker before player processing.
80:D21F   8   8   LDX $1F15
80:D222   8   8   BEQ $80:D229      ; Select the preliminary service by $1F15.
80:D224   8   8   JSR $D2C1
80:D227   8   8   BRA $80:D22C      ; Rejoin before the player call.
```

### 80:D229

Player before weapon service.

```asm
; Source    M   X   Instruction       Interpretation
80:D229   8   8   JSR $D2B3
80:D22C   8   8   JSL $81812E       ; Process the player before choosing the weapon sweep.
80:D230   8   8   STZ $0BD4         ; Clear $0BD4 before the mode test.
```

### 80:D233

Weapon sweep selection.

```asm
; Source    M   X   Instruction       Interpretation
80:D233   8   8   LDX $1F13         ; A nonzero $1F13 selects restricted service.
80:D236   8   8   BEQ $80:D23D      ; Zero selects the ordinary scan.
80:D238   8   8   JSR $D410
80:D23B   8   8   BRA $80:D240      ; Both rejoin before the next pool.
```

### 80:D23D

Ordinary weapon sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:D23D   8   8   JSR $D3F3         ; Process all occupied weapons.
```

### 80:D3F3

Ordinary player weapon sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:D3F3   8   8   REP #$20
80:D3F5  16   8   LDA #$1228        ; Start at $1228.
80:D3F8  16   8   TCD               ; Set D to this record, then force byte registers.
80:D3F9  16   8   SEP #$30
80:D3FB   8   8   LDA $00
80:D3FD   8   8   BEQ $80:D402      ; Skip a zero status.
80:D3FF   8   8   JSR $D439         ; Snapshot before dispatch.
80:D402   8   8   REP #$21
80:D404  16   8   TDC
80:D405  16   8   ADC #$0040        ; Add $40 to the current direct page.
80:D408  16   8   CMP #$1428        ; Stop before $1428. New allocations at a higher address may be reached in this pass.
80:D40B  16   8   BCC $80:D3F8
80:D40D  16   8   SEP #$30
80:D40F   8   8   RTS
```

### 80:D410

Restricted weapon sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:D410   8   8   REP #$20
80:D412  16   8   LDA #$1228
80:D415  16   8   TCD               ; Select the same records.
80:D416  16   8   SEP #$30
80:D418   8   8   LDA $00
80:D41A   8   8   BEQ $80:D42B      ; Ignore zero status.
80:D41C   8   8   BPL $80:D423      ; Positive status bypasses controller logic.
80:D41E   8   8   JSR $D443         ; Negative status calls the dispatcher without the normal snapshots.
80:D421   8   8   BRA $80:D42B
```

### 80:D423

Restricted service and stride.

```asm
; Source    M   X   Instruction       Interpretation
80:D423   8   8   LDA $0E
80:D425   8   8   BPL $80:D42B      ; A positive record only reaches the visibility service when +$0E is negative.
80:D427   8   8   JSL $8280B4
80:D42B   8   8   REP #$21          ; Rejoin the stride calculation.
80:D42D  16   8   TDC
80:D42E  16   8   ADC #$0040
80:D431  16   8   CMP #$1428
80:D434  16   8   BCC $80:D415      ; Repeat below $1428.
80:D436  16   8   SEP #$30
80:D438   8   8   RTS
```

### 80:D439

Dispatcher prelude.

```asm
; Source    M   X   Instruction       Interpretation
80:D439   8   8   REP #$20
80:D43B  16   8   LDA $05
80:D43D  16   8   STA $22           ; Snapshot X.
80:D43F  16   8   LDA $08
80:D441  16   8   STA $24           ; Snapshot Y.
80:D443  16   8   SEP #$20          ; The restricted entry joins here.
80:D445   8   8   LDA #$80
80:D447   8   8   TRB $0E           ; Clear the high bit in +$0E.
```

### 80:D449

Byte-indexed dispatcher for this pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D449   8   8   LDA $0A           ; Read the slot-local selector.
80:D44B   8   8   ASL A             ; Double the byte ID for a two-byte program-bank table.
80:D44C   8   8   TAX
80:D44D   8   8   JMP ($F6A5,X)     ; Dispatch using a word in bank $80 at $F6A5 plus this displacement.
```

### 80:F745

Program-bank bridge for the assigned selector.

```asm
; Source    M   X   Instruction       Interpretation
80:F745   8   8   JSL $839FAA       ; Call the long handler with the corresponding slot selected by D.
80:F749   8   8   RTS               ; Return through the original short frame.
```

### 81:8425

Variable-pose firing site.

```asm
; Source    M   X   Instruction       Interpretation
81:8425   8   8   LDA $59
81:8427   8   8   BNE $81:842F      ; A pending request is enough to enter.
81:8429   8   8   LDA $3B
81:842B   8   8   BIT #$40
81:842D   8   8   BEQ $81:8434      ; Otherwise require input bit six.
81:842F   8   8   LDA #$09
81:8431   8   8   JSR $93A8         ; Call the variable-pose helper with nine.
```

### 81:89C1

Fixed-pose firing site.

```asm
; Source    M   X   Instruction       Interpretation
81:89C1   8   8   LDA $59
81:89C3   8   8   BNE $81:89CB      ; A pending request bypasses the input check.
81:89C5   8   8   LDA $3B
81:89C7   8   8   BIT #$40
81:89C9   8   8   BEQ $81:89D0      ; Without one, require bit six.
81:89CB   8   8   LDA #$16
81:89CD   8   8   JSR $942B         ; Call the fixed-pose helper with $16.
```

### 81:93A8

Variable-pose candidate admission.

```asm
; Source    M   X   Instruction       Interpretation
81:93A8   8   8   STA $0000
81:93AB   8   8   LDA $35           ; Compare active count with the quota.
81:93AD   8   8   CMP $67
81:93AF   8   8   BCS $81:9426      ; Equality already rejects.
81:93B1   8   8   LDA $1F0D
81:93B4   8   8   BNE $81:9426      ; Require zero one-pass marker.
81:93B6   8   8   LDA $33
81:93B8   8   8   CMP #$08
81:93BA   8   8   BNE $81:93C0      ; Only selector eight has the additional early ownership check. Selector ten reaches the search.
81:93BC   8   8   LDA $7D
81:93BE   8   8   BNE $81:9426
81:93C0   8   8   JSL $82833E       ; Search the eight weapon slots.
```

### 81:93C4

Variable-pose activation.

```asm
; Source    M   X   Instruction       Interpretation
81:93C4   8  16   BNE $81:9426      ; Exhaustion bypasses the mapper.
81:93C6   8  16   JSR $94A5
81:93C9   8  16   BEQ $81:9426      ; Test Z from the shared cost and mapping routine.
81:93CB   8  16   INC A
81:93CC   8  16   STA $1F0D         ; Publish ID plus one before the local activation gate.
81:93CF   8  16   JSR $9FFA
81:93D2   8  16   BIT $87
81:93D4   8  16   BVC $81:93E0
81:93D6   8  16   LDA #$40
81:93D8   8  16   TRB $87
81:93DA   8  16   LDA #$17
81:93DC   8  16   JSL $8088CD
81:93E0   8  16   STZ $59
81:93E2   8  16   LDA $3D
81:93E4   8  16   BNE $81:9426      ; A nonzero +$3D skips the activation after debit.
81:93E6   8  16   INC $35           ; Count one weapon.
81:93E8   8  16   INC $0000,X       ; Activate its record.
81:93EB   8  16   STZ $000B,X       ; Clear the primary variant.
81:93EE   8  16   JSR $9D3D         ; The extra buster check returns immediately for selector ten.
81:93F1   8  16   LDA $1F0D
81:93F4   8  16   AND #$FF
81:93F6   8  16   TAY
81:93F7   8  16   LDA $BB1F,Y
81:93FA   8  16   BEQ $81:9426      ; For ID $14 the marker is $15 and $86:BB34 is zero. Activation survives this branch without the pose writes.
81:93FC   8  16   LDA #$10
81:93FE   8  16   STA $50
81:9400   8  16   STZ $6F
81:9402   8  16   LDA $13
81:9404   8  16   STA $0001
81:9407   8  16   PHX
81:9408   8  16   LDA $0F
81:940A   8  16   AND #$0F
81:940C   8  16   CLC
81:940D   8  16   ADC $0000
81:9410   8  16   JSL $848F07
81:9414   8  16   PLX
81:9415   8  16   LDA $0F
81:9417   8  16   AND #$0F
81:9419   8  16   CLC
81:941A   8  16   ADC $0000
81:941D   8  16   ASL A
81:941E   8  16   STA $003C,X       ; Other weapon paths may supply an offset here.
81:9421   8  16   LDA $0001
81:9424   8  16   STA $13
```

### 81:9426

Variable-pose return.

```asm
; Source    M   X   Instruction       Interpretation
81:9426   8  16   SEP #$10          ; Set byte indices before consuming the pending request. Early rejection can already have byte indices.
81:9428   8   8   STZ $59           ; Clear the request on every return.
81:942A   8   8   RTS
```

### 81:942B

Fixed-pose candidate admission.

```asm
; Source    M   X   Instruction       Interpretation
81:942B   8   8   STA $0000         ; Save the requested pose.
81:942E   8   8   LDA $809E75
81:9432   8   8   CMP $81853A
81:9436   8   8   BEQ $81:943D
81:9438   8   8   LDA #$80
81:943A   8   8   TSB $1F9E
81:943D   8   8   LDA $35
81:943F   8   8   CMP $67
81:9441   8   8   BCS $81:94A0      ; Apply the same unsigned quota check.
81:9443   8   8   LDA $1F0D
81:9446   8   8   BNE $81:94A0      ; A nonzero shared marker suppresses a new request.
81:9448   8   8   LDA $33
81:944A   8   8   CMP #$08
81:944C   8   8   BNE $81:9452      ; Selector ten bypasses the selector-eight test.
81:944E   8   8   LDA $7D
81:9450   8   8   BNE $81:94A0
81:9452   8   8   JSL $82833E       ; Try the identical eight records.
```

### 81:9456

Fixed-pose activation.

```asm
; Source    M   X   Instruction       Interpretation
81:9456   8  16   BNE $81:94A0      ; No slot means no cost check.
81:9458   8  16   JSR $94A5
81:945B   8  16   BEQ $81:94A0      ; Z set skips activation.
81:945D   8  16   INC A
81:945E   8  16   STA $1F0D         ; Store marker $15 for the charged tornado.
81:9461   8  16   JSR $9FFA
81:9464   8  16   BIT $87
81:9466   8  16   BVC $81:9472
81:9468   8  16   LDA #$40
81:946A   8  16   TRB $87
81:946C   8  16   LDA #$17
81:946E   8  16   JSL $8088CD
81:9472   8  16   LDA $3D
81:9474   8  16   BNE $81:94A0      ; Check the last local gate.
81:9476   8  16   INC $35           ; Increment the count once.
81:9478   8  16   INC $0000,X
81:947B   8  16   STZ $000B,X       ; Clear the variant to select the primary half.
81:947E   8  16   JSR $9D3D
81:9481   8  16   LDA $1F0D
81:9484   8  16   AND #$FF
81:9486   8  16   TAY
81:9487   8  16   LDA $BB1F,Y
81:948A   8  16   BEQ $81:94A0      ; The zero at $86:BB34 also suppresses these fixed-pose writes.
81:948C   8  16   LDA #$10
81:948E   8  16   STA $50
81:9490   8  16   STZ $6F
81:9492   8  16   LDA $0000
81:9495   8  16   ASL A
81:9496   8  16   STA $003C,X
81:9499   8  16   LDA $0000
81:949C   8  16   JSL $848F07
```

### 81:94A0

Fixed-pose return.

```asm
; Source    M   X   Instruction       Interpretation
81:94A0   8  16   SEP #$10          ; Normalize indices, including early byte-index exits.
81:94A2   8   8   STZ $59           ; Consume the pending request.
81:94A4   8   8   RTS
```

### 81:94A5

Ownership test before spending.

```asm
; Source    M   X   Instruction       Interpretation
81:94A5   8  16   LDA $59
81:94A7   8  16   BEQ $81:94B4
81:94A9   8  16   CMP #$01
81:94AB   8  16   BEQ $81:94B4      ; Requests zero and one bypass the test.
81:94AD   8  16   LDA $7D           ; Request four requires a zero charged-owner count.
81:94AF   8  16   BEQ $81:94B4
81:94B1   8  16   LDA #$00          ; Return with Z set on rejection.
81:94B3   8  16   RTS
```

### 81:94B4

Candidate initialization and special weapon debit.

```asm
; Source    M   X   Instruction       Interpretation
81:94B4   8  16   TXY               ; Preserve the free index in Y.
81:94B5   8  16   LDA $59
81:94B7   8  16   LSR A
81:94B8   8  16   TAX
81:94B9   8  16   LDA $BA76,X
81:94BC   8  16   STA $000A,Y       ; Write the provisional ID, replaced for a special selector.
81:94BF   8  16   BNE $81:94CE
81:94C1   8  16   LDA $55
81:94C3   8  16   BEQ $81:94CE
81:94C5   8  16   LDA $63
81:94C7   8  16   BNE $81:94CE
81:94C9   8  16   LDA #$06
81:94CB   8  16   STA $000A,Y
81:94CE   8  16   LDA $33
81:94D0   8  16   BEQ $81:952F      ; Selector zero bypasses energy processing.
81:94D2   8  16   REP #$20
81:94D4  16  16   LDX $33           ; X reads the selector and the following high byte together.
81:94D6  16  16   LDA $1F85,X
81:94D9  16  16   BIT #$3F00        ; Test whole-point bits at $1F8F for selector $000A.
81:94DC  16  16   BEQ $81:9533      ; No whole point returns via SEP with Z set, even if the low byte contains a fraction.
81:94DE  16  16   AND #$3FFF
81:94E1  16  16   SEC
81:94E2  16  16   SBC $BA92,X       ; Subtract $0100 at $86:BA9C and clamp a negative result to zero.
81:94E5  16  16   BPL $81:94EA
81:94E7  16  16   LDA #$0000
81:94EA  16  16   ORA #$C000
81:94ED  16  16   STA $1F85,X       ; Store the result with bits 14 and 15 set.
81:94F0  16  16   STZ $0004         ; Start with zero supplement to the ID.
81:94F3  16  16   LDA $59
81:94F5  16  16   AND #$00FF
81:94F8  16  16   CMP #$0004
81:94FB  16  16   BNE $81:9518      ; Request four alone incurs the second debit.
81:94FD  16  16   LDA $1F85,X
81:9500  16  16   AND #$3FFF
81:9503  16  16   SEC
81:9504  16  16   SBC $BAA4,X       ; Subtract $0100 at $86:BAAE. A negative result clamps to zero without rejecting the shot.
81:9507  16  16   BPL $81:950C
81:9509  16  16   LDA #$0000
81:950C  16  16   ORA #$C000
81:950F  16  16   STA $1F85,X
81:9512  16  16   LDA #$0009
81:9515  16  16   STA $0004         ; Set the ID supplement to nine.
```

### 81:9518

Final weapon ID.

```asm
; Source    M   X   Instruction       Interpretation
81:9518  16  16   SEP #$20
81:951A   8  16   LDA $33
81:951C   8  16   CMP #$02
81:951E   8  16   BNE $81:9524      ; Selector ten skips the special selector-two variant clear.
81:9520   8  16   TYX
81:9521   8  16   STZ $000B,X
81:9524   8  16   LSR A             ; Halve ten to five.
81:9525   8  16   CLC
81:9526   8  16   ADC #$06          ; Add six to obtain $0B.
81:9528   8  16   CLC
81:9529   8  16   ADC $0004         ; Add nine on the charged request for ID $14.
81:952C   8  16   STA $000A,Y       ; Store to the candidate held in Y.
81:952F   8  16   LDA $000A,Y
81:9532   8  16   TYX               ; Restore the nonzero slot index in X. TYX makes Z clear on this success path.
```

### 81:9533

Return mapper flags.

```asm
; Source    M   X   Instruction       Interpretation
81:9533   8  16   SEP #$20          ; SEP affects the width and preserves Z. On energy rejection A had word width and X still held the selector.
81:9535   8  16   RTS
```

### 81:9880

Charge release and request mapping.

```asm
; Source    M   X   Instruction       Interpretation
81:9880   8   8   LDA $37
81:9882   8   8   BIT #$40
81:9884   8   8   BNE $81:98AE      ; Held bit six selects continued charging.
81:9886   8   8   LDA #$40
81:9888   8   8   TRB $87
81:988A   8   8   LDA #$17
81:988C   8   8   JSL $8088CD
81:9890   8   8   JSR $98D5         ; Check whether the player state permits release.
81:9893   8   8   BEQ $81:98A4      ; Skip publication on a match.
81:9895   8   8   LDA $7D
81:9897   8   8   BEQ $81:989D      ; With no charged owner, retain the current release level.
81:9899   8   8   LDA #$04
81:989B   8   8   STA $5B           ; Otherwise substitute level four.
81:989D   8   8   LDX $5B
81:989F   8   8   LDA $BA71,X       ; Level one maps to request four at $86:BA72. The five table bytes are 0, 4, 8, 2, 1.
81:98A2   8   8   STA $59           ; Publish the request.
81:98A4   8   8   STZ $58
81:98A6   8   8   JSR $9E85
81:98A9   8   8   STZ $5B           ; Clear the level after the common reset.
81:98AB   8   8   STZ $5A
81:98AD   8   8   RTS
```

### 81:98AE

Upgrade-sensitive charge threshold.

```asm
; Source    M   X   Instruction       Interpretation
81:98AE   8   8   LDA $57
81:98B0   8   8   BEQ $81:98D4      ; A zero countdown holds.
81:98B2   8   8   DEC $57
81:98B4   8   8   LDY #$00
81:98B6   8   8   LDX #$02
81:98B8   8   8   CMP #$50          ; The first comparison uses the value before decrement.
81:98BA   8   8   BEQ $81:98CE      ; An old count of 80 selects level two.
81:98BC   8   8   LDA $1F99
81:98BF   8   8   BIT #$02          ; Test the arm upgrade bit.
81:98C1   8   8   BEQ $81:98D4
81:98C3   8   8   LDY #$04
81:98C5   8   8   LDX #$01          ; Select level one with index X.
81:98C7   8   8   LDA $57
81:98C9   8   8   CMP #$01
81:98CB   8   8   BEQ $81:98CE      ; Install it when the post-decrement count is one.
81:98CD   8   8   RTS
```

### 81:98CE

Save charge level.

```asm
; Source    M   X   Instruction       Interpretation
81:98CE   8   8   STX $5B           ; Set +$5B for the later release lookup.
81:98D0   8   8   STX $5A
81:98D2   8   8   STY $82
81:98D4   8   8   RTS
```

### 81:98D5

Player-state release filter.

```asm
; Source    M   X   Instruction       Interpretation
81:98D5   8   8   LDA $02           ; Test +$02 against $0E, $16, $18, $22, $2E, $36 and $42.
81:98D7   8   8   CMP #$0E
81:98D9   8   8   BEQ $81:98F1
81:98DB   8   8   CMP #$16
81:98DD   8   8   BEQ $81:98F1
81:98DF   8   8   CMP #$18
81:98E1   8   8   BEQ $81:98F1
81:98E3   8   8   CMP #$22
81:98E5   8   8   BEQ $81:98F1
81:98E7   8   8   CMP #$2E
81:98E9   8   8   BEQ $81:98F1
81:98EB   8   8   CMP #$36
81:98ED   8   8   BEQ $81:98F1
81:98EF   8   8   CMP #$42
81:98F1   8   8   RTS               ; Preserve equality from the matching comparison or the final test.
```

### 81:9D3D

Exclude the buster supplement from this path.

```asm
; Source    M   X   Instruction       Interpretation
81:9D3D   8  16   LDA $33
81:9D3F   8  16   BNE $81:9D58      ; The nonzero special selector returns immediately.
81:9D41   8  16   LDA $000A,X
81:9D44   8  16   CMP #$02
81:9D46   8  16   BNE $81:9D58      ; Only selector zero and ID two can proceed.
81:9D48   8  16   PHX
81:9D49   8  16   JSL $82833E
81:9D4D   8  16   BNE $81:9D57
81:9D4F   8  16   INC $0000,X
81:9D52   8  16   LDA #$1D
81:9D54   8  16   STA $000A,X       ; The other path creates ID $1D, distinct from the $14 companion.
81:9D57   8  16   PLX
81:9D58   8  16   RTS
```

### 81:9FFA

Shared post-admission command gate.

```asm
; Source    M   X   Instruction       Interpretation
81:9FFA   8  16   PHX               ; Preserve the candidate slot address.
81:9FFB   8  16   SEP #$10
81:9FFD   8   8   LDA $33
81:9FFF   8   8   BNE $81:A013      ; A nonzero special selector uses $A013.
81:A001   8   8   LDA $59
81:A003   8   8   CMP #$02
81:A005   8   8   BEQ $81:A00F
81:A007   8   8   CMP #$08
81:A009   8   8   BNE $81:A013
81:A00B   8   8   LDA #$02
81:A00D   8   8   BRA $81:A025      ; The zero-selector branch joins the command request.
```

### 81:A00F

Alternate zero-selector path.

```asm
; Source    M   X   Instruction       Interpretation
81:A00F   8   8   LDA #$04
81:A011   8   8   BRA $81:A025      ; Jump directly to the request.
```

### 81:A013

Special selector path.

```asm
; Source    M   X   Instruction       Interpretation
81:A013   8   8   LDA #$00
81:A015   8   8   LDX $59
81:A017   8   8   CPX #$04
81:A019   8   8   BNE $81:A01C      ; Request four chooses the adjacent command control byte.
81:A01B   8   8   INC A
81:A01C   8   8   CLC
81:A01D   8   8   ADC $33
81:A01F   8   8   TAX
81:A020   8   8   LDA $BB0E,X
81:A023   8   8   BMI $81:A029      ; A negative value skips the call.
81:A025   8   8   JSL $8088CD
81:A029   8   8   REP #$10
81:A02B   8  16   PLX               ; Restore the candidate address using word width.
81:A02C   8  16   RTS
```

### 82:808F

Expanded visibility test.

```asm
; Source    M   X   Instruction       Interpretation
82:808F   8   8   REP #$20
82:8091  16   8   SEC
82:8092  16   8   LDA $05
82:8094  16   8   SBC $1E4D
82:8097  16   8   CLC
82:8098  16   8   ADC #$0060
82:809B  16   8   CMP #$01C0        ; Test unsigned X minus $1E4D plus 96 against 448.
82:809E  16   8   BCS $82:80AF      ; Reject equality and larger values.
82:80A0  16   8   SEC
82:80A1  16   8   LDA $08
82:80A3  16   8   SBC $1E50
82:80A6  16   8   CLC
82:80A7  16   8   ADC #$0050
82:80AA  16   8   CMP #$0180        ; Test unsigned Y minus $1E50 plus 80 against 384.
82:80AD  16   8   BCC $82:80D9      ; Accept strictly lower values.
82:80AF  16   8   SEP #$20
82:80B1   8   8   STZ $0E           ; Clear +$0E on rejection without releasing the record.
82:80B3   8   8   RTL
```

### 82:80B4

Restricted service uses a smaller window.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140        ; Require unsigned X minus $1E4D plus 32 below 320.
82:80C3  16   8   BCS $82:80D4
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100        ; Require unsigned Y minus $1E50 plus 16 below 256.
82:80D2  16   8   BCC $82:80D9
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Clear +$0E if either test fails.
82:80D8   8   8   RTL
```

### 82:80D9

Shared queue selection.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Mark accepted with $81.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12           ; Read queue selector. Both halves initialize this to zero.
82:80E3   8   8   BPL $82:80E7
82:80E5   8   8   LDX #$0A          ; A negative value substitutes offset ten.
82:80E7   8   8   JMP ($80EA,X)     ; Index by byte displacement.
```

### 82:810B

Queue zero append.

```asm
; Source    M   X   Instruction       Interpretation
82:810B   8   8   LDA $00E8
82:810E   8   8   CMP #$20
82:8110   8   8   BCS $82:811F      ; Reject count at least 32 after the visibility flag was set.
82:8112   8   8   ASL A
82:8113   8   8   TAX
82:8114   8   8   REP #$20
82:8116  16   8   TDC
82:8117  16   8   STA $0960,X       ; Store the current direct-page address at $0960 plus twice the count.
82:811A  16   8   SEP #$20
82:811C   8   8   INC $00E8         ; Advance the byte count.
82:811F   8   8   RTL
```

### 82:833B

Allocator success.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Explicitly set Z while switching to byte A. X remains a word.
82:833D   8  16   RTL
```

### 82:833E

Eight-slot search.

```asm
; Source    M   X   Instruction       Interpretation
82:833E   8   8   REP #$30
82:8340  16  16   LDX #$1228        ; Start at $1228.
82:8343  16  16   LDA $0000,X       ; Test the complete leading word including phase.
82:8346  16  16   BEQ $82:833B      ; A zero word returns success.
82:8348  16  16   TXA
82:8349  16  16   CLC
82:834A  16  16   ADC #$0040        ; Advance by $40.
82:834D  16  16   TAX
82:834E  16  16   CPX #$1428        ; Compare with the first excluded record $1428.
82:8351  16  16   BCC $82:8343
82:8353  16  16   SEP #$20
82:8355   8  16   LDA #$01          ; Return A = 1, Z clear, X = $1428 when exhausted.
82:8357   8  16   RTL
```

### 82:83A3

Partial record clear.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00           ; Clear activity and phase.
82:83A7  16   8   STZ $02           ; Clear action and latch.
82:83A9  16   8   STZ $0E           ; Clear visibility and sequence status.
82:83AB  16   8   STZ $2C           ; Clear the word at +$2C. Variant and +$17 survive for the outer return path.
82:83AD  16   8   SEP #$20
82:83AF   8   8   RTL
```

### 83:9FAA

Common entry for both halves.

```asm
; Source    M   X   Instruction       Interpretation
83:9FAA   8   8   LDX $01           ; Read the unscaled phase offset.
83:9FAC   8   8   JSR ($9FB8,X)     ; Call one of five table entries.
83:9FAF   8   8   LDA $0B           ; Test the variant even after the phase has returned through cleanup.
83:9FB1   8   8   BNE $83:9FB7      ; Any nonzero value bypasses the common request.
83:9FB3   8   8   JML $848FCA       ; Only the primary tail-calls the request service.
```

### 83:9FB7

Companion return.

```asm
; Source    M   X   Instruction       Interpretation
83:9FB7   8   8   RTL               ; Return directly to the wrapper.
```

### 83:9FC2

Both halves initialize independently.

```asm
; Source    M   X   Instruction       Interpretation
83:9FC2   8   8   LDA #$02
83:9FC4   8   8   STA $01           ; Enter phase two.
83:9FC6   8   8   LDA #$FF
83:9FC8   8   8   STA $10           ; Set the request selector to $FF.
83:9FCA   8   8   LDA #$02
83:9FCC   8   8   STA $18
83:9FCE   8   8   STA $30           ; Set +$18 and +$30 to two.
83:9FD0   8   8   STZ $12           ; Use queue zero.
83:9FD2   8   8   STZ $38           ; Clear saved action and latch.
83:9FD4   8   8   STZ $39
83:9FD6   8   8   LDA $0BB9
83:9FD9   8   8   AND #$70
83:9FDB   8   8   ORA #$06
83:9FDD   8   8   STA $11           ; Retain player attribute mask $70 and force bits one and two.
```

### 83:9FDF

Position each half relative to the player.

```asm
; Source    M   X   Instruction       Interpretation
83:9FDF   8   8   REP #$21          ; Widen A and clear carry.
83:9FE1  16   8   LDA #$FFA0
83:9FE4  16   8   LDX $0B           ; Byte X reads the variant without consuming the adjacent field.
83:9FE6  16   8   BEQ $83:9FEB      ; Keep -96 for zero, otherwise choose +96.
83:9FE8  16   8   LDA #$0060
83:9FEB  16   8   ADC $0BB0
83:9FEE  16   8   STA $08           ; Store the integer Y word with wrap.
83:9FF0  16   8   LDA $0BAD
83:9FF3  16   8   STA $05           ; Sample the player X word at this individual setup visit.
83:9FF5  16   8   LDA #$AECF
83:9FF8  16   8   STA $31           ; Install $AECF as the short base for later requests.
83:9FFA  16   8   SEP #$20
83:9FFC   8   8   LDA #$41
83:9FFE   8   8   STA $16           ; Choose group $41.
```

### 83:A000

Primary claims the ownership count and attempts a companion.

```asm
; Source    M   X   Instruction       Interpretation
83:A000   8   8   LDA $0B
83:A002   8   8   BNE $83:A00E      ; Nonzero returns immediately.
83:A004   8   8   LDA #$80
83:A006   8   8   STA $17           ; Arm the initial request.
83:A008   8   8   INC $0C25         ; Increment $0C25 before allocation.
83:A00B   8   8   JMP $A0B5         ; The creator returns through the phase call frame.
```

### 83:A00E

Local return.

```asm
; Source    M   X   Instruction       Interpretation
83:A00E   8   8   RTS               ; Used by secondary setup and by the inactive check after action service.
```

### 83:A00F

Three phase aliases resume the saved action.

```asm
; Source    M   X   Instruction       Interpretation
83:A00F   8   8   LDA #$02
83:A011   8   8   STA $01           ; Offsets four, six and eight all restore phase two.
83:A013   8   8   LDA $38
83:A015   8   8   STA $02           ; Copy the saved action from +$38.
83:A017   8   8   LDA $39
83:A019   8   8   STA $03           ; Copy the saved latch from +$39.
83:A01B   8   8   STZ $30           ; Clear +$30 and fall into active service without waiting another tick.
```

### 83:A01D

Active post-action ordering.

```asm
; Source    M   X   Instruction       Interpretation
83:A01D   8   8   LDX $02
83:A01F   8   8   JSR ($A03B,X)     ; Use +$02 directly as a byte displacement.
83:A022   8   8   LDA $00
83:A024   8   8   BEQ $83:A00E      ; A cleared record returns before copying state or recalculating its descriptor.
83:A026   8   8   LDA $02
83:A028   8   8   STA $38           ; Save the resulting action.
83:A02A   8   8   LDA $03
83:A02C   8   8   STA $39           ; Save the resulting latch.
83:A02E   8   8   LDA $0B9C
83:A031   8   8   LSR A
83:A032   8   8   BCS $83:A038      ; Odd counter values bypass visibility service only.
83:A034   8   8   JSL $82808F       ; Even values use the larger clipping window.
83:A038   8   8   JMP $A0C9         ; Recompute +$20 on either parity.
```

### 83:A043

Opening action.

```asm
; Source    M   X   Instruction       Interpretation
83:A043   8   8   LDX $03
83:A045   8   8   BNE $83:A057      ; Skip selection after the first visit.
83:A047   8   8   INC $03           ; Latch the step.
83:A049   8   8   STZ $30           ; Clear +$30.
83:A04B   8   8   LDA #$01
83:A04D   8   8   LDX $0B
83:A04F   8   8   BEQ $83:A053      ; Select one for the primary, four for the companion.
83:A051   8   8   LDA #$04
83:A053   8   8   JSL $848F07
83:A057   8   8   LDA $0F
83:A059   8   8   BPL $83:A061      ; If the current marker is nonnegative remain here.
83:A05B   8   8   LDA #$02
83:A05D   8   8   STA $02           ; A negative marker selects action two and clears the latch.
83:A05F   8   8   STZ $03
83:A061   8   8   JSL $848EEA       ; Advance the sequence even on the transition tick.
83:A065   8   8   RTS
```

### 83:A066

Timed middle action.

```asm
; Source    M   X   Instruction       Interpretation
83:A066   8   8   LDX $03
83:A068   8   8   BNE $83:A076      ; A latched entry skips only initialization.
83:A06A   8   8   INC $03
83:A06C   8   8   LDA #$1E
83:A06E   8   8   STA $37           ; Load 30.
83:A070   8   8   LDA #$02
83:A072   8   8   JSL $848F07       ; Select sequence two for both halves.
83:A076   8   8   DEC $37           ; Decrement immediately, so the first visit leaves 29.
83:A078   8   8   BNE $83:A080
83:A07A   8   8   LDA #$04
83:A07C   8   8   STA $02           ; The thirtieth eligible call selects action four.
83:A07E   8   8   STZ $03
83:A080   8   8   JSL $848EEA       ; Advance the sequence after the countdown test.
83:A084   8   8   RTS
```

### 83:A085

Closing action.

```asm
; Source    M   X   Instruction       Interpretation
83:A085   8   8   LDX $03
83:A087   8   8   BNE $83:A097      ; A nonzero latch skips selection.
83:A089   8   8   INC $03
83:A08B   8   8   LDA #$03
83:A08D   8   8   LDX $0B
83:A08F   8   8   BEQ $83:A093      ; The primary keeps three and the companion chooses zero.
83:A091   8   8   LDA #$00
83:A093   8   8   JSL $848F07
83:A097   8   8   LDA $0F
83:A099   8   8   BPL $83:A09F      ; A nonnegative marker holds the action.
83:A09B   8   8   LDA #$06
83:A09D   8   8   STA $02           ; Negative selects action six without clearing the latch.
83:A09F   8   8   JSL $848EEA       ; Advance once before returning. Cleanup runs on the next eligible action call.
83:A0A3   8   8   RTS
```

### 83:A0A4

Release independently, account once.

```asm
; Source    M   X   Instruction       Interpretation
83:A0A4   8   8   LDA $0B
83:A0A6   8   8   BNE $83:A0B0      ; A nonzero variant skips both player counters.
83:A0A8   8   8   INC $30           ; Increment +$30 before cleanup.
83:A0AA   8   8   DEC $0BDD         ; Decrement the active weapon count.
83:A0AD   8   8   DEC $0C25         ; Decrement the charged ownership count.
83:A0B0   8   8   JSL $8283A3       ; Both paths clear only the current record.
83:A0B4   8   8   RTS
```

### 83:A0B5

Secondary allocation.

```asm
; Source    M   X   Instruction       Interpretation
83:A0B5   8   8   JSL $82833E       ; Request a free player weapon record with the primary already active.
```

### 83:A0B9

Initialize a separate record with the same ID.

```asm
; Source    M   X   Instruction       Interpretation
83:A0B9   8  16   BNE $83:A0C6      ; Failure bypasses all writes. There is no retry here or counter rollback.
83:A0BB   8  16   INC $0000,X       ; Increment the free leading byte.
83:A0BE   8  16   LDA #$14
83:A0C0   8  16   STA $000A,X       ; Set weapon ID $14.
83:A0C3   8  16   STA $000B,X       ; Reuse the same accumulator value as the nonzero variant. No owner pointer or coordinates are copied.
83:A0C6   8  16   SEP #$10          ; Restore byte indices in either case.
83:A0C8   8   8   RTS
```

### 83:A0C9

Marker-derived descriptor.

```asm
; Source    M   X   Instruction       Interpretation
83:A0C9   8   8   REP #$21
83:A0CB  16   8   LDA $0F
83:A0CD  16   8   AND #$000F        ; Mask to the low four bits of +$0F, removing the neighbor read in word mode.
83:A0D0  16   8   ASL A
83:A0D1  16   8   ASL A             ; Scale by four.
83:A0D2  16   8   ADC #$BFD4        ; Add $BFD4 to produce a short address from $BFD4 through $C010.
83:A0D5  16   8   STA $20           ; Store the word for downstream use.
83:A0D7  16   8   SEP #$20
83:A0D9   8   8   RTS
```

### 84:8EEA

Sequence countdown after each active action.

```asm
; Source    M   X   Instruction       Interpretation
84:8EEA   8   8   PHP
84:8EEB   8   8   PHB
84:8EEC   8   8   SEP #$30
84:8EEE   8   8   DEC $13           ; Decrement the current delay.
84:8EF0   8   8   BNE $84:8F4F      ; Nonzero jumps to restoration.
84:8EF2   8   8   LDA #$AF
84:8EF4   8   8   PHA
84:8EF5   8   8   PLB
84:8EF6   8   8   REP #$21
84:8EF8  16   8   LDA $14
84:8EFA  16   8   ADC #$0003        ; Advance by three when the delay expires.
84:8EFD  16   8   LDY $0F
84:8EFF  16   8   BPL $84:8F38      ; A nonnegative old marker selects the next cursor directly with A16 and X8.
84:8F01  16   8   STA $14
84:8F03  16   8   ADC ($14)         ; Otherwise add the relative adjustment before joining at $8F38.
84:8F05  16   8   BRA $84:8F38
```

### 84:8F07

Select sequence by group and byte argument.

```asm
; Source    M   X   Instruction       Interpretation
84:8F07   8   8   PHP
84:8F08   8   8   PHB
84:8F09   8   8   REP #$30
84:8F0B  16  16   STA $000E         ; Save the argument, later masked to a byte.
84:8F0E  16  16   LDA $16
84:8F10  16  16   AND #$00FF
84:8F13  16  16   STA $000C
84:8F16  16  16   ASL A
84:8F17  16  16   CLC
84:8F18  16  16   ADC $000C         ; Group $41 indexes a three-byte directory.
84:8F1B  16  16   TAX
84:8F1C  16  16   LDA $AFA000,X
84:8F20  16  16   STA $14
84:8F22  16  16   SEP #$20
84:8F24   8  16   LDA $AFA002,X
84:8F28   8  16   PHA
84:8F29   8  16   PLB               ; Use the selected bank for relative offsets.
84:8F2A   8  16   REP #$20
84:8F2C  16  16   LDA $000E
84:8F2F  16  16   AND #$00FF
84:8F32  16  16   ASL A             ; Double the low input byte.
84:8F33  16  16   TAY
84:8F34  16  16   LDA ($14),Y
84:8F36  16  16   ADC $14           ; Add the indexed word to the base.
```

### 84:8F38

Shared marker fetch and restore.

```asm
; Source    M   X   Instruction       Interpretation
84:8F38  16  16   STA $14           ; Store the 16-bit cursor. Selection has word indices and ticking has byte indices. The store is independent of X width.
84:8F3A  16  16   SEP #$30          ; Force byte widths before reading the record.
84:8F3C   8   8   LDA ($14)
84:8F3E   8   8   STA $13           ; Set the delay byte.
84:8F40   8   8   LDY #$01
84:8F42   8   8   LDA ($14),Y
84:8F44   8   8   STA $0F           ; Save the marker used for action transitions and the low-nibble descriptor.
84:8F46   8   8   INY
84:8F47   8   8   LDA ($14),Y
84:8F49   8   8   STA $17           ; Write the request selector.
84:8F4B   8   8   LDA #$80
84:8F4D   8   8   TSB $17           ; Mark it pending.
84:8F4F   8   8   PLB               ; Restore DB, also reached directly on a nonexpired tick.
84:8F50   8   8   PLP
```

### 84:8F51

Sequence return.

```asm
; Source    M   X   Instruction       Interpretation
84:8F51   8   8   RTL               ; Resume with the caller status restored.
```

### 84:8FC8

No pending request.

```asm
; Source    M   X   Instruction       Interpretation
84:8FC8   8   8   PLP               ; Recover status from the original PHP.
```

### 84:8FC9

Service return.

```asm
; Source    M   X   Instruction       Interpretation
84:8FC9   8   8   RTL               ; Unwind the long frame.
```

### 84:8FCA

Primary request gate and lookup.

```asm
; Source    M   X   Instruction       Interpretation
84:8FCA   8   8   PHP
84:8FCB   8   8   SEP #$30
84:8FCD   8   8   LDA $84A481
84:8FD1   8   8   CMP $849D29
84:8FD5   8   8   BEQ $84:8FDA
84:8FD7   8   8   INC $1F9D
84:8FDA   8   8   LDA $17           ; Inspect the current +$17 byte.
84:8FDC   8   8   BPL $84:8FC8      ; A nonnegative selector exits immediately.
84:8FDE   8   8   AND #$7F
84:8FE0   8   8   STA $17           ; Clear the pending bit before any further lookup.
84:8FE2   8   8   PEA $8685
84:8FE5   8   8   PLB               ; Select data bank $85, leaving $86 for restoration.
84:8FE6   8   8   REP #$30
84:8FE8  16  16   LDA $10
84:8FEA  16  16   AND #$00FF
84:8FED  16  16   ASL A
84:8FEE  16  16   TAX
84:8FEF  16  16   LDA $7F8000,X     ; Index the runtime base table with twice +$10.
84:8FF3  16  16   STA $0000
84:8FF6  16  16   LDA $17
84:8FF8  16  16   AND #$00FF
84:8FFB  16  16   ASL A             ; Double the consumed selector.
84:8FFC  16  16   TAY
84:8FFD  16  16   CLC
84:8FFE  16  16   LDA ($31),Y       ; Use the short base at +$31 and a word offset.
84:9000  16  16   ADC $31           ; Add that relative entry to the base.
84:9002  16  16   TAX
```

### 84:9003

Request queue control.

```asm
; Source    M   X   Instruction       Interpretation
84:9003  16  16   LDA $00A3
84:9006  16  16   AND #$00FF
84:9009  16  16   TAY               ; Use the current byte tail as the destination offset.
84:900A  16  16   SEP #$20
84:900C   8  16   LDA $0000,X
84:900F   8  16   BEQ $84:9083      ; An empty first entry bypasses all writes.
84:9011   8  16   SEP #$20
84:9013   8  16   LDA #$80
84:9015   8  16   STA $0500,Y       ; Begin the packet with $80.
84:9018   8  16   LDA $0000,X
84:901B   8  16   LSR A
84:901C   8  16   CLC
84:901D   8  16   ADC $1F25
84:9020   8  16   STA $1F25         ; Update the running count by half the input length byte.
84:9023   8  16   LDA $0000,X
84:9026   8  16   REP #$21
84:9028  16  16   AND #$00FF
84:902B  16  16   ASL A
84:902C  16  16   ASL A
84:902D  16  16   ASL A
84:902E  16  16   ASL A
84:902F  16  16   STA $0503,Y       ; Write the length scaled by 16.
84:9032  16  16   LDA $0001,X
84:9035  16  16   CLC
84:9036  16  16   ADC $0000
84:9039  16  16   STA $0505,Y       ; Add the previously loaded runtime base.
84:903C  16  16   LDA $17
84:903E  16  16   AND #$FF00
84:9041  16  16   LSR A             ; Shift the high byte of the +$17 word for the destination offset.
84:9042  16  16   LSR A
84:9043  16  16   LSR A
84:9044  16  16   LSR A
84:9045  16  16   STA $0002
84:9048  16  16   SEP #$20
84:904A   8  16   LDA $0003,X
84:904D   8  16   STA $0507,Y
84:9050   8  16   LDA $0002
84:9053   8  16   STA $0501,Y
84:9056   8  16   LDA $0004,X
84:9059   8  16   BMI $84:9072      ; A negative fifth byte marks the last packet.
84:905B   8  16   AND #$7F
84:905D   8  16   CLC
84:905E   8  16   ADC $0003
84:9061   8  16   STA $0502,Y
84:9064   8  16   REP #$21
84:9066  16  16   TYA
84:9067  16  16   ADC #$0008        ; Advance the output by eight.
84:906A  16  16   TAY
84:906B  16  16   TXA
84:906C  16  16   ADC #$0005        ; Advance the input by five in the ordinary no-wrap case.
84:906F  16  16   TAX
84:9070  16  16   BRA $84:9011      ; Re-enter with word registers and explicitly narrow A.
```

### 84:9072

Commit the queue tail.

```asm
; Source    M   X   Instruction       Interpretation
84:9072   8  16   SEP #$30          ; Return to byte widths.
84:9074   8   8   AND #$7F
84:9076   8   8   CLC
84:9077   8   8   ADC $0003
84:907A   8   8   STA $0502,Y       ; Store the last destination byte.
84:907D   8   8   TYA
84:907E   8   8   ADC #$08          ; Add eight with carry inherited from the last destination calculation.
84:9080   8   8   STA $00A3         ; Publish the low byte of the resulting tail.
```

### 84:9083

Restore caller state.

```asm
; Source    M   X   Instruction       Interpretation
84:9083   8   8   PLB               ; Pop $86 into DB whether the first input was empty or the final packet was written.
84:9084   8   8   PLP               ; Restore status before returning.
```

### 84:9085

Primary service return.

```asm
; Source    M   X   Instruction       Interpretation
84:9085   8   8   RTL               ; Return to the short bridge through the original JSL frame.
```

### 84:9B43

Enemy-side weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
84:9B43   8   8   REP #$10
84:9B45   8  16   LDA $27
84:9B47   8  16   AND #$7F
84:9B49   8  16   STA $27
84:9B4B   8  16   BEQ $84:9B79      ; Skip if receiver health is zero after masking.
84:9B4D   8  16   LDA $30
84:9B4F   8  16   BNE $84:9B79      ; Require receiver +$30 zero.
84:9B51   8  16   LDA $0E
84:9B53   8  16   BEQ $84:9B79      ; Require a visible receiver.
84:9B55   8  16   LDX #$1228        ; Begin with the first player weapon.
84:9B58   8  16   SEP #$20
84:9B5A   8  16   LDA $0000,X
84:9B5D   8  16   BEQ $84:9B6D      ; Bypass a free record.
84:9B5F   8  16   LDA $0030,X
84:9B62   8  16   BNE $84:9B6D      ; Skip weapons with nonzero +$30, including the initial tornado setup state.
84:9B64   8  16   JSL $849C0E       ; Test overlap. No weapon +$0E visibility gate precedes this call.
84:9B68   8  16   BCC $84:9B6D      ; Carry clear advances to the next slot.
84:9B6A   8  16   JMP $9E10         ; First overlap enters the response handler.
```

### 84:9B6D

Scan continuation.

```asm
; Source    M   X   Instruction       Interpretation
84:9B6D   8  16   REP #$21
84:9B6F  16  16   TXA
84:9B70  16  16   ADC #$0040        ; Advance by $40.
84:9B73  16  16   TAX
84:9B74  16  16   CMP #$1428
84:9B77  16  16   BCC $84:9B58      ; Continue while below $1428.
84:9B79  16  16   SEP #$30          ; Reset widths regardless of whether A was wide or narrow at entry to this return.
84:9B7B   8   8   LDA #$00
84:9B7D   8   8   RTL
```

### 84:9C0E

Receiver descriptor gate.

```asm
; Source    M   X   Instruction       Interpretation
84:9C0E   8  16   PHY
84:9C0F   8  16   LDY $20
84:9C11   8  16   BNE $84:9C16      ; Nonzero receiver descriptor permits the second test.
84:9C13   8  16   PLY
84:9C14   8  16   CLC               ; Otherwise return carry clear.
84:9C15   8  16   RTL
```

### 84:9C16

Weapon descriptor gate.

```asm
; Source    M   X   Instruction       Interpretation
84:9C16   8  16   LDY $0020,X       ; Read the weapon +$20 word.
84:9C19   8  16   BNE $84:9C1E
84:9C1B   8  16   PLY
84:9C1C   8  16   CLC               ; Zero rejects overlap.
84:9C1D   8  16   RTL
```

### 84:9C1E

Assemble the overlap bounds.

```asm
; Source    M   X   Instruction       Interpretation
84:9C1E   8  16   REP #$20
84:9C20  16  16   PHX
84:9C21  16  16   LDA $0005,X       ; Copy the weapon integer coordinates.
84:9C24  16  16   STA $0004
84:9C27  16  16   LDA $0008,X
84:9C2A  16  16   STA $0006
84:9C2D  16  16   LDA $05           ; Copy receiver coordinates.
84:9C2F  16  16   STA $000C
84:9C32  16  16   LDA $08
84:9C34  16  16   STA $000E
84:9C37  16  16   SEP #$20
84:9C39   8  16   LDA $0011,X
84:9C3C   8  16   STA $0008
84:9C3F   8  16   LDA $11
84:9C41   8  16   STA $0009
84:9C44   8  16   LDY $0020,X       ; Load the weapon descriptor in Y.
84:9C47   8  16   LDX $20           ; Use X for the receiver descriptor.
84:9C49   8  16   PHD
84:9C4A   8  16   PEA $0000
84:9C4D   8  16   PLD               ; Set D to zero for scratch.
84:9C4E   8  16   LDA $0002,X
84:9C51   8  16   CLC
84:9C52   8  16   ADC $0002,Y       ; Add the two horizontal radii as bytes.
84:9C55   8  16   STA $00
84:9C57   8  16   STZ $01
84:9C59   8  16   LDA $0003,X
84:9C5C   8  16   CLC
84:9C5D   8  16   ADC $0003,Y       ; Repeat for vertical radii.
84:9C60   8  16   STA $02
84:9C62   8  16   STZ $03
84:9C64   8  16   REP #$21
84:9C66  16  16   LDA $0000,Y       ; Read the weapon X offset and sign-extend its low byte.
84:9C69  16  16   AND #$00FF
84:9C6C  16  16   BIT #$0080
84:9C6F  16  16   BEQ $84:9C74
84:9C71  16  16   ORA #$FF00
84:9C74  16  16   BIT $07
84:9C76  16  16   BVC $84:9C7C      ; Attribute bit six selects whether to negate the offset.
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
```

### 84:9C96

Carry-return overlap test.

```asm
; Source    M   X   Instruction       Interpretation
84:9C96  16  16   ADC $0C
84:9C98  16  16   SEC
84:9C99  16  16   SBC $04
84:9C9B  16  16   SEC
84:9C9C  16  16   SBC $0A           ; Finish the horizontal center difference.
84:9C9E  16  16   BPL $84:9CA6
84:9CA0  16  16   DEC $10
84:9CA2  16  16   EOR #$FFFF
84:9CA5  16  16   INC A
84:9CA6  16  16   STA $04           ; Store its magnitude.
84:9CA8  16  16   LDA $00
84:9CAA  16  16   SEC
84:9CAB  16  16   SBC $04           ; Subtract separation from summed horizontal radii.
84:9CAD  16  16   INC A
84:9CAE  16  16   STA $04
84:9CB0  16  16   BIT $0F
84:9CB2  16  16   BMI $84:9CB8
84:9CB4  16  16   EOR #$FFFF
84:9CB7  16  16   INC A
84:9CB8  16  16   STA $00
84:9CBA  16  16   BCC $84:9D01      ; Carry clear rejects, so equality survives.
84:9CBC  16  16   LDA $0001,Y       ; Fetch the second descriptor byte as signed vertical offset.
84:9CBF  16  16   AND #$00FF
84:9CC2  16  16   BIT #$0080
84:9CC5  16  16   BEQ $84:9CCA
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
84:9CE3  16  16   SBC $0A           ; Finish the vertical center difference.
84:9CE5  16  16   BPL $84:9CED
84:9CE7  16  16   DEC $10
84:9CE9  16  16   EOR #$FFFF
84:9CEC  16  16   INC A
84:9CED  16  16   STA $06
84:9CEF  16  16   LDA $02
84:9CF1  16  16   SEC
84:9CF2  16  16   SBC $06           ; Equality also passes this final subtraction.
84:9CF4  16  16   INC A
84:9CF5  16  16   STA $06
84:9CF7  16  16   BIT $0F
84:9CF9  16  16   BMI $84:9CFF
84:9CFB  16  16   EOR #$FFFF
84:9CFE  16  16   INC A
84:9CFF  16  16   STA $02
84:9D01  16  16   SEP #$20
84:9D03   8  16   PLD               ; Restore D and registers without changing carry.
84:9D04   8  16   PLX
84:9D05   8  16   PLY
84:9D06   8  16   RTL
```

### 84:9E10

Receiver lookup for the three recovery aliases.

```asm
; Source    M   X   Instruction       Interpretation
84:9E10   8  16   REP #$20
84:9E12  16  16   STX $1F1E         ; Publish the weapon slot.
84:9E15  16  16   LDA $000A,X
84:9E18  16  16   AND #$00FF
84:9E1B  16  16   STA $0000
84:9E1E  16  16   LDA $28
84:9E20  16  16   AND #$00FF
84:9E23  16  16   ASL A
84:9E24  16  16   TAY
84:9E25  16  16   LDA $EF37,Y       ; Read a relative row by twice receiver +$28.
84:9E28  16  16   CLC
84:9E29  16  16   ADC $0000         ; Index that row by the weapon ID.
84:9E2C  16  16   TAY
84:9E2D  16  16   SEP #$20
84:9E2F   8  16   STZ $0005
84:9E32   8  16   LDA $0000
84:9E35   8  16   STA $1F1D
84:9E38   8  16   LDA #$01
84:9E3A   8  16   STA $0004
84:9E3D   8  16   LDA #$00
84:9E3F   8  16   XBA
84:9E40   8  16   LDA $EF37,Y       ; For $14, receiver 0 reads $80 at $86:EFCD, 1 and 2 share $01 at $86:EF91, 3 has $04 at $86:EFEB and 5 has zero at $86:EFAF.
84:9E43   8  16   BPL $84:9E53      ; A clear high bit selects the ordinary damage branch.
84:9E45   8  16   STX $0000
84:9E48   8  16   AND #$7F
84:9E4A   8  16   TAX
84:9E4B   8  16   JSR ($9EE5,X)     ; Otherwise the low seven bits select a special handler.
84:9E4E   8  16   LDX $0000
84:9E51   8  16   BRA $84:9EA4
```

### 84:9E53

Ordinary response.

```asm
; Source    M   X   Instruction       Interpretation
84:9E53   8  16   BNE $84:9E58
84:9E55   8  16   STZ $0004         ; Zero marks a no-damage result but still enters subtraction.
84:9E58   8  16   LDA $1F1D
84:9E5B   8  16   CMP #$19
84:9E5D   8  16   BEQ $84:9E63
84:9E5F   8  16   CMP #$1A
84:9E61   8  16   BNE $84:9E69
84:9E63   8  16   LDA #$3C
84:9E65   8  16   JSL $8088A2
84:9E69   8  16   LDA $27
84:9E6B   8  16   AND #$7F
84:9E6D   8  16   SEC
84:9E6E   8  16   SBC $EF37,Y       ; Subtract the selected byte from masked health.
84:9E71   8  16   BMI $84:9E94      ; Negative or exactly zero chooses phase six.
84:9E73   8  16   BEQ $84:9E94
84:9E75   8  16   STA $27
84:9E77   8  16   LDA #$11
84:9E79   8  16   JSL $8088A2
84:9E7D   8  16   LDA #$08
84:9E7F   8  16   STA $0001,X       ; A surviving hit writes phase eight and clears the live action and latch.
84:9E82   8  16   STZ $0002,X
84:9E85   8  16   STZ $0003,X
84:9E88   8  16   LDA $000A,X
84:9E8B   8  16   CMP #$1D
84:9E8D   8  16   BEQ $84:9EA0
84:9E8F   8  16   INC $0030,X       ; For $14 increment the weapon lock until the restore handler clears it.
84:9E92   8  16   BRA $84:9EA0
```

### 84:9E94

Lethal or shared result.

```asm
; Source    M   X   Instruction       Interpretation
84:9E94   8  16   STZ $27
84:9E96   8  16   LDA #$FF
84:9E98   8  16   STA $0004
84:9E9B   8  16   LDA #$06
84:9E9D   8  16   STA $0001,X       ; Write phase six without clearing the live action.
84:9EA0   8  16   LDA #$80
84:9EA2   8  16   TSB $27           ; Mark receiver status on either ordinary result.
84:9EA4   8  16   LDA #$00
84:9EA6   8  16   STA $1F1B
84:9EA9   8  16   LDY $001A,X       ; Select the direction from velocity or relative position.
84:9EAC   8  16   BEQ $84:9EB7
84:9EAE   8  16   BPL $84:9EC0
84:9EB0   8  16   LDA #$40
84:9EB2   8  16   STA $1F1B
84:9EB5   8  16   BRA $84:9EC0
```

### 84:9EB7

Zero velocity.

```asm
; Source    M   X   Instruction       Interpretation
84:9EB7   8  16   LDY $0005,X
84:9EBA   8  16   CPY $05           ; Compare weapon and receiver X.
84:9EBC   8  16   BCC $84:9EC0
84:9EBE   8  16   BRA $84:9EB0
```

### 84:9EC0

Return to receiver.

```asm
; Source    M   X   Instruction       Interpretation
84:9EC0   8  16   LDA $0004
84:9EC3   8  16   PHA
84:9EC4   8  16   LDA $0005
84:9EC7   8  16   PHA
84:9EC8   8  16   PHX
84:9EC9   8  16   JSL $84A544
84:9ECD   8  16   PLX
84:9ECE   8  16   REP #$20
84:9ED0  16  16   LDA $0000
84:9ED3  16  16   STA $0033,X       ; Copy the result words into weapon scratch.
84:9ED6  16  16   LDA $0002
84:9ED9  16  16   STA $0035,X
84:9EDC  16  16   SEP #$30
84:9EDE   8   8   PLA
84:9EDF   8   8   BEQ $84:9EE3
84:9EE1   8   8   SEP #$40
84:9EE3   8   8   PLA               ; Return the saved result in A.
84:9EE4   8   8   RTL
```

### 84:9EE9

Special offset zero.

```asm
; Source    M   X   Instruction       Interpretation
84:9EE9   8  16   LDX $0000
84:9EEC   8  16   LDA #$04
84:9EEE   8  16   STA $0001,X       ; Select phase four and clear the current action.
84:9EF1   8  16   STZ $0002,X
84:9EF4   8  16   LDA $000A,X
84:9EF7   8  16   CMP #$1D
84:9EF9   8  16   BEQ $84:9EFE
84:9EFB   8  16   INC $0030,X       ; Increment the weapon lock for $14.
84:9EFE   8  16   STZ $0004
84:9F01   8  16   INC $0005
84:9F04   8  16   LDA #$10
84:9F06   8  16   JSL $8088A2
84:9F0A   8  16   RTS
```

### 84:9F0B

Special offset two.

```asm
; Source    M   X   Instruction       Interpretation
84:9F0B   8  16   LDX $0000
84:9F0E   8  16   LDA #$08
84:9F10   8  16   STA $0001,X       ; Write phase eight directly. This table entry alone does not establish its use for $14.
84:9F13   8  16   RTS
```

## Sources

- `docs/parity/native-dispatch/x1.md`
- `docs/parity/native-code/x1/x1-service-81942b.md`
- `docs/parity/native-code/x1/x1-buster-charge.md`
- `docs/parity/native-code/x1/x1-stage-variant.md`
- `XSharp/Engine/NativePauseMenu.cs`
- `docs/development/goal-status-2026-12-24.md`

## Open questions

- NativePauseMenu.cs includes the weapon. The goal-status report lists implementation as pending and no corresponding Storm Tornado controller was found in the X1 player or weapon classes. The signed offsets, same-sweep slot order, one-free-slot case and hit recovery are static comparison targets.
- The 30-word player weapon directory has a single bridge to this controller. $83:9D8E duplicates the companion creator bytes, but no direct caller was established there. Only $83:A0B5 is confirmed on this path. An unrelated stage ID $14 is not evidence for this weapon.
- The normal data bank is assumed to be $86. The script marker range, actual duration of marker-controlled actions, all receiver-specific responses and behavior under runtime interruptions have not been measured.
