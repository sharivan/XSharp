# X2 — Alternating weather rows, attenuation, weapon input and HDMA publication

Family one $19 in X2 stage $02 calls $07:FE93 (headerless file $03FE93) at $07:F930 for selector $02, the path that clears $1F53. D addresses a $20-byte record from $1818, DBR=$06, M16/X16 and binary arithmetic are required. The writer uses both horizontal camera words, a shared 32-position phase and an attenuation count. It fills 33 word positions per stream and clears the next word first. The 33rd position repeats the first sample. The paired descriptors at $08DF and $08E6 assign channel five to BG1HOFS ($210D) and channel four to BG2HOFS ($210F). Selector $0A uses the already reviewed $07:FE46 instead and installs a single descriptor for BG3HOFS ($2111) at $08DF. The two callers share $07:FDDC for row headers. The write addresses differ from the published table addresses by exactly $50. The isolated checks execute both the copied descriptor programmer and the later publication path, up to the hardware boundary.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weather slot at D | +$02..03 | 2 | Even action selector and nested step. The head change resets the step. | `07:F802`, `07:F804`, `07:F806` |
| Weather slot at D | +$04..06 | 3 | The position word begins at +$04. The unaligned $FE46 read begins at +$05. Its high byte is discarded by the final mask. | `07:F92C`, `07:FCC8`, `07:FE71`, `07:FE73` |
| Weather slot at D | +$0C | 2 | Word phase. Only its low five bits seed the per-row index. Increment happens after both streams are complete. | `07:F8B5`, `07:FEB4`, `07:FF00`, `07:FC5A` |
| Weather slot at D | +$0F..10 | 2 | Page toggle and region. The code reads and writes both bytes but changes only the first bit. | `07:FE96`, `07:F93B`, `07:FCD7` |
| Weather slot at D | +$14 | 2 | Admitted updates until phase advance. Independent of the four-update transition cadence. | `07:F8BA`, `07:FEF7`, `07:FEFE`, `07:FC5F` |
| Weather slot at D | +$1A | 2 | Position increment, $0020 for selector ten. | `07:F929`, `07:FC58` |
| Weather slot at D | +$1E..1F | 2 | Transition count and hold. The first low nibble controls attenuation. The hold is not an additional shift count. | `07:FECF`, `07:FED1` |
| Low WRAM | $0000..0005 | 6 | Word budget, shift count, original BG2 horizontal sample. Both counters end at $FFFF. $FDDC then reuses $0000 for the page offset. | `07:FEAF`, `07:FECC`, `07:FED4`, `07:FEDA`, `07:FEF2` |
| Low WRAM | $1E5D | 2 | BG1 X. Selector ten halves it for BG3. Selector two uses the full word. | `07:FEBF`, `07:FE68` |
| Low WRAM | $1E9D | 2 | BG2 X for selector two. The second stream writes BG2HOFS at $210F. | `07:FEE3` |
| WRAM bank $7F | $D044..D0CB | 136 | BG1 or BG3 horizontal pages zero and one, each with 33 words and a zero word. | `07:FEC2`, `07:FEA1` |
| WRAM bank $7F | $D0CC..D153 | 136 | BG2 horizontal pages with the same shape. Selector ten leaves all 33 data words unchanged. | `07:FEE6`, `07:FEA8`, `07:FCCC` |
| Low WRAM | $08DF..08EC | 14 | Seven-byte channel-five and channel-four descriptors. The two initial headers are active for selector two. Selector ten writes only the first. | `07:F8C6`, `07:F8D2`, `07:FC6B` |
| Low WRAM | $0952..09A1 | 80 | Staged table data. $FDDC inserts seven $A0 rows and a two-byte terminator at each of offsets $14 and $34. | `07:F933`, `07:FCCF`, `08:831D` |
| Low WRAM | $0902..0951 | 80 | Published block. Weather table pointers now resolve to $0916 and $0936. | `08:8320`, `08:8326` |
| Low WRAM | $00C4 | 1 | Active channel mask. The isolated zeroed setup gives $30 or $20 depending on the selector. | `08:8314`, `08:8316` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:9936` | `CB C8` | `06` | `06:C8CB` | `04:9935` | Hit response selector with DBR $06. |
| `04:993E` | `27 FD 07` | encoded | `07:FD27` | `04:993D` | Queue admission. |
| `07:F812` | `6F F8` | `07` | `07:F86F` | `07:F80D` | Selector two nested dispatch. |
| `07:F81A` | `0D FC` | `07` | `07:FC0D` | `07:F80D` | Selector ten nested dispatch. |
| `07:F8BE` | `5B E9` | `06` | `06:E95B` | `07:F8BD` | Source bank from MVN. |
| `07:F8CA` | `62 E9` | `06` | `06:E962` | `07:F8C9` | Second MVN template. |
| `07:FC63` | `54 E9` | `06` | `06:E954` | `07:FC62` | One MVN template in selector ten. |
| `07:F931` | `93 FE` | `07` | `07:FE93` | `07:F930` | Two-stream builder. |
| `07:F934` | `DC FD` | `07` | `07:FDDC` | `07:F933` | Header publication in selector two. |
| `07:FCCD` | `46 FE` | `07` | `07:FE46` | `07:FCCC` | Single-stream builder. |
| `07:FCD0` | `DC FD` | `07` | `07:FDDC` | `07:FCCF` | Same header builder in selector ten. |
| `07:FE6E` | `69 E9` | `06` | `06:E969` | `07:FE6D` | Overlapping word with final byte mask. |
| `07:FEB9` | `A9 E9` | `06` | `06:E9A9` | `07:FEB8` | BG1 horizontal variation. |
| `07:FEC7` | `89 E9` | `06` | `06:E989` | `07:FEC6` | BG2 horizontal variation. |
| `07:FEC3` | `44 D0 7F` | encoded | `7F:D044` | `07:FEC2` | First output base. |
| `07:FEE7` | `CC D0 7F` | encoded | `7F:D0CC` | `07:FEE6` | Second output base. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:C8CB` | `0348CB` | `04:9935` | 35 | 1 | 1 | 35 | Legal indices below $23. Negative codes decline the request. |
| `06:E954` | `036954` | `07:FC6B` | 7 | 1 | 1 | 7 | Channel five. Indirect mode $42, BG3HOFS at $2111, table $00:0916 and indirect bank $7F. |
| `06:E95B` | `03695B` | `07:F8C6` | 7 | 1 | 1 | 7 | Channel five. Mode $42, BG1HOFS at $210D, table $00:0916, indirect bank $7F. |
| `06:E962` | `036962` | `07:F8D2` | 7 | 1 | 1 | 7 | Channel four. Mode $42, BG2HOFS at $210F, table $00:0936, indirect bank $7F. |
| `06:E969` | `036969` | `07:FE6D` | 32 | 1 | 2 | 33 | Low byte ranges from zero to twenty. The final high byte is the first BG2 horizontal variation. |
| `06:E989` | `036989` | `07:FEC6` | 32 | 1 | 2 | 33 | Low nibble ranges from zero to two. The final high byte is the first BG1 horizontal variation. |
| `06:E9A9` | `0369A9` | `07:FEB8` | 32 | 1 | 2 | 33 | Low nibble alternates in pairs of ones and zeros. The final high byte at $06:E9C9 is discarded. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:992C

Enemy $20 after the weapon response. The caller has already obtained Z from $08:D79A.

```asm
; Source    M   X   Instruction       Interpretation
04:992C   8   8   BEQ $04:995F      ; Z set bypasses the request.
04:992E   8   8   LDX $1F2F
04:9931   8   8   CPX #$23          ; CPX then BPL tests N. Limit the interpretation to the normal indices 0..34.
04:9933   8   8   BPL $04:9948
04:9935   8   8   LDA $C8CB,X       ; The 35-byte table maps 7 and 16 to $0A, 8 and 17 to $08, 12 and 21 to zero, 14 and 23 to $02.
04:9938   8   8   BMI $04:9948      ; Negative rows skip admission.
04:993A   8   8   STA $0000
04:993D   8   8   JSL $07FD27       ; The queue helper at $07:FD27 can reject or insert an intermediate code. It always reloads the 600-update budget.
```

### 07:F7F9

Dispatch a newly admitted head through the same slot used by normal weather selection.

```asm
; Source    M   X   Instruction       Interpretation
07:F7F9   8   8   LDA $7FCDA0       ; Head must already be a four-bit index.
07:F7FD   8   8   TAX
07:F7FE   8   8   LDA $7FCD90,X
07:F802   8   8   STA $02           ; Install the action.
07:F804   8   8   STZ $03           ; Reset nested step to zero.
07:F806   8   8   LDA $02
07:F808   8   8   STA $7FCDA3       ; Publish the raw selector before the handler can change it.
07:F80C   8   8   TAX
07:F80D   8   8   JMP ($F810,X)     ; Use the even offset, not the applied mode number.
```

### 07:F8B3

Selector two. Part of the previously reviewed setup at $07:F87E. Channel templates are seven bytes each.

```asm
; Source    M   X   Instruction       Interpretation
07:F8B3   8   8   REP #$30
07:F8B5  16  16   STZ $0C           ; Reset the word phase.
07:F8B7  16  16   LDA #$0003
07:F8BA  16  16   STA $14           ; The first period is three, shorter than the subsequent five.
07:F8BC  16  16   PHB               ; Preserve caller DBR across both moves.
07:F8BD  16  16   LDX #$E95B
07:F8C0  16  16   LDY #$08DF
07:F8C3  16  16   LDA #$0006
07:F8C6  16  16   MVN $06,$00       ; Count minus one is six. The first source supplies channel five at $08DF.
07:F8C9  16  16   LDX #$E962
07:F8CC  16  16   LDY #$08E6
07:F8CF  16  16   LDA #$0006
07:F8D2  16  16   MVN $06,$00       ; The second source supplies channel four at $08E6. Both use indirect bank $7F.
07:F8D5  16  16   PLB               ; Restore the table bank before the next JSR.
07:F8D6  16  16   SEP #$30
```

### 07:F927

Common selector-two tail, also reached directly for the temporary player override.

```asm
; Source    M   X   Instruction       Interpretation
07:F927   8   8   REP #$30          ; Both index registers and A must be words for the next two helpers.
07:F929  16  16   LDA $1A
07:F92B  16  16   CLC
07:F92C  16  16   ADC $04           ; Advance the slot accumulator even when the transition code was skipped. $FE93 does not use this accumulator.
07:F92E  16  16   STA $04
07:F930  16  16   JSR $FE93         ; Build both word arrays using the current phase.
07:F933  16  16   JSR $FDDC         ; Reuse the same page for the seven headers in each list.
07:F936  16  16   LDA $0F
07:F938  16  16   EOR #$0001
07:F93B  16  16   STA $0F           ; Only bit zero changes. The high neighbor +$10 retains its region value.
07:F93D  16  16   SEP #$30          ; Narrow back to the caller widths. A retains the full toggled word in B:A.
07:F93F   8   8   RTS
```

### 07:FE93

Select the page, then emit BG1 horizontal scroll and attenuate the BG2 horizontal variation.

```asm
; Source    M   X   Instruction       Interpretation
07:FE93  16  16   LDX #$0000
07:FE96  16  16   LDA $0F           ; A word load also fetches the region. Only bit zero of the first byte reaches carry.
07:FE98  16  16   LSR A
07:FE99  16  16   BCC $07:FE9E      ; Clear selects displacements zero in both arrays.
07:FE9B  16  16   LDX #$0044        ; The alternate page starts 34 words later.
07:FE9E  16  16   LDA #$0000
07:FEA1  16  16   STA $7FD086,X     ; Clear the first sentinel before emitting any samples.
07:FEA5  16  16   LDA #$0000
07:FEA8  16  16   STA $7FD10E,X     ; Clear the matching sentinel in the second stream.
07:FEAC  16  16   LDA #$0020
07:FEAF  16  16   STA $0000         ; Initialize the signed loop budget to 32. Decrement and BPL include zero.
07:FEB2  16  16   LDA $0C
07:FEB4  16  16   AND #$001F        ; Y is a byte offset, not a doubled word index.
07:FEB7  16  16   TAY
07:FEB8  16  16   LDA $E9A9,Y       ; Read a word, including one neighboring byte.
07:FEBB  16  16   AND #$000F        ; Only the low nibble contributes. The selected values are zero or one.
07:FEBE  16  16   CLC
07:FEBF  16  16   ADC $1E5D         ; Unsigned modulo-65536 addition to BG1 X.
07:FEC2  16  16   STA $7FD044,X     ; Write a full 16-bit sum. There is no final byte mask.
07:FEC6  16  16   LDA $E989,Y       ; The second table supplies values zero through two.
07:FEC9  16  16   AND #$000F
07:FECC  16  16   STA $0004         ; Keep the unshifted sample for this row.
07:FECF  16  16   LDA $1E
07:FED1  16  16   AND #$000F        ; Ignore the high nibble and the adjacent +$1F hold.
07:FED4  16  16   STA $0002
07:FED7  16  16   LDA $0004
07:FEDA  16  16   DEC $0002         ; Pre-decrement makes zero skip shifting entirely.
07:FEDD  16  16   BMI $07:FEE2      ; An underflow to $FFFF exits the shift loop.
07:FEDF  16  16   LSR A             ; Execute exactly (+$1E AND 15) shifts, even when the sample has reached zero.
07:FEE0  16  16   BRA $07:FEDA      ; The next decrement tests the residual count.
```

### 07:FEE2

Second word and the two independent clocks.

```asm
; Source    M   X   Instruction       Interpretation
07:FEE2  16  16   CLC               ; Discard shift carry before adding BG2 X.
07:FEE3  16  16   ADC $1E9D         ; The final iteration sets the returned C and V.
07:FEE6  16  16   STA $7FD0CC,X     ; Store the full BG2 horizontal sum, $88 bytes after the BG1 sample.
07:FEEA  16  16   TYA
07:FEEB  16  16   INC A
07:FEEC  16  16   AND #$001F        ; Modulo 32 after every emitted pair. After 33 pairs A and Y contain initial phase plus one, masked.
07:FEEF  16  16   TAY
07:FEF0  16  16   INX               ; X advances by two. At exit X is $0042 or $0086.
07:FEF1  16  16   INX
07:FEF2  16  16   DEC $0000
07:FEF5  16  16   BPL $07:FEB8      ; A negative count ends the 33rd pair.
07:FEF7  16  16   DEC $14           ; Word decrement of a different timer. Initial zero becomes $FFFF and does not expire.
07:FEF9  16  16   BNE $07:FF02      ; Nonzero returns A equal to Y, N/Z from the decrement.
07:FEFB  16  16   LDA #$0005
07:FEFE  16  16   STA $14           ; Reload five. A now holds five.
07:FF00  16  16   INC $0C           ; Advance the entire word phase. N/Z reflect the increment, including wrap to zero.
07:FF02  16  16   RTS               ; RTS with M16/X16. D and DBR survive.
```

### 07:FC50

Selector ten. Setup after the common clear of the component bytes.

```asm
; Source    M   X   Instruction       Interpretation
07:FC50   8   8   REP #$30
07:FC52  16  16   STZ $00BF
07:FC55  16  16   LDA #$0020
07:FC58  16  16   STA $1A           ; Advance the position by $0020 per admitted visit.
07:FC5A  16  16   STZ $0C           ; Reset the 32-position phase source.
07:FC5C  16  16   LDA #$0003
07:FC5F  16  16   STA $14           ; Initial period three. The helper reloads three as well.
07:FC61  16  16   PHB
07:FC62  16  16   LDX #$E954
07:FC65  16  16   LDY #$08DF
07:FC68  16  16   LDA #$0006
07:FC6B  16  16   MVN $06,$00       ; Only one seven-byte descriptor is moved. This setup does not clear $08E6.
07:FC6E  16  16   PLB               ; DBR returns to six.
07:FC6F  16  16   SEP #$30
```

### 07:FCC3

Selector ten counterpart. See x2-shared-07fda2 for the complete $FE46 and $FDDC listings.

```asm
; Source    M   X   Instruction       Interpretation
07:FCC3   8   8   REP #$30
07:FCC5  16  16   LDA $1A
07:FCC7  16  16   CLC
07:FCC8  16  16   ADC $04           ; Advance the word first. +$05 is its high byte.
07:FCCA  16  16   STA $04
07:FCCC  16  16   JSR $FE46         ; Build only the first stream and clear both sentinel words.
07:FCCF  16  16   JSR $FDDC         ; Header generation still writes both lists.
07:FCD2  16  16   LDA $0F
07:FCD4  16  16   EOR #$0001
07:FCD7  16  16   STA $0F           ; Change the page only after both helpers return.
07:FCD9  16  16   SEP #$30
07:FCDB   8   8   RTS
```

### 07:FE68

Indexed read inside selector ten. The actual word overlaps the next entry.

```asm
; Source    M   X   Instruction       Interpretation
07:FE68  16  16   LDA $1E5D         ; Read BG1 X for the fog layer.
07:FE6B  16  16   LSR A             ; Unsigned half.
07:FE6C  16  16   CLC
07:FE6D  16  16   ADC $E969,Y       ; The high byte of this table word cannot affect the eventual low byte.
07:FE70  16  16   CLC
07:FE71  16  16   ADC $05           ; The low operand byte is the high byte of the updated phase position.
07:FE73  16  16   AND #$00FF        ; Keep eight bits before the word store, unlike $FE93.
```

### 08:8314

Interrupt publication after the separate channel setup at $7E:2156. D zero. DBR in an I/O mirror.

Executed from `7E:2314` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8314  7E:2314   8   8   LDA $C4
08:8316  7E:2316   8   8   STA $420C         ; Publish $C4 to HDMAEN before the block move.
08:8319  7E:2319   8   8   BEQ $08:832B      ; If no channel is active, skip the 80-byte move.
08:831B  7E:231B   8   8   REP #$30
08:831D  7E:231D  16  16   LDX #$0952        ; The shadow base is $0952. The weather lists begin at displacements $14 and $34.
08:8320  7E:2320  16  16   LDY #$0902        ; The live base is $0902. The same displacements give $0916 and $0936.
08:8323  7E:2323  16  16   LDA #$004F
08:8326  7E:2326  16  16   MVN $00,$00       ; Move $50 bytes. DBR becomes zero.
08:8329  7E:2329  16  16   SEP #$30          ; Restore byte widths.
```

## Sources

- `docs/parity/native-code/x2/x2-pool-f653-19.md`
- `docs/parity/native-code/x2/x2-shared-07fda2.md`
- `docs/parity/native-code/x2/x2-shared-0087fc.md`
- `docs/parity/native-code/x2/x2-shared-00c96c.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `XSharp.Gameplay.X2/WeatherSelectionController.cs`
- `XSharp.Gameplay.X2/X2WeatherSelection.cs`
- `docs/parity/cloud-reviews/b207-sponge-sun-fog.md`
- `tools/parity/native_x2_sponge_sun_fog.py`
- `tools/parity/test_x2_sponge_sun_fog.py`
- `tools/parity/test_x2_weather_rows.py`
- `tools/parity/test_native_rechecks.py`

## Open questions

- For consecutive visits starting at $09CC modulo four equal to zero, setup counts as visit one. The transition count reaches zero on visit 45 and the lock clears on 46. The phase advances on visit three and every five thereafter. The override at $07:F927 can keep the phase running without advancing the transition.
- Weapon codes 7 and 16 supply $0A even though the normal candidate range lacks it. The test starts with a successful weapon response and an empty successor list, checks insertion of $04 and $0A, then tests admission of the latter separately. It does not assume an immediate switch or establish a particular input frame.
- B207 checks the two sun streams, BG3 fog and the publication boundary in b207-sponge-sun-fog.md. On ce0f310a6 the managed transition matches action, phase, hold, applied weather and refresh for 881 controlled visits, but reloads five for fog at visit 228 where $07:FE8B loads three. The private recording confirms the sun headers only. A matching fog capture and a full display comparison remain open.
- The channel slot order is specific to this X2 setup. Do not apply these stage or camera offsets to X1 or X3 without independent call and table evidence.
