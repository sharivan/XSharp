# X1 — Stage 05 rotating background scroll and camera crossing

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Type 1 ID $2F has three parameter-zero placements in stage 05. Records $85:91FB, $85:9342 and $85:94BD match package indices 11, 54 and 103 at (576,1024), (3440,128) and (6800,128). One surviving controller updates 32 accumulated row offsets, alternates two indirect buffers, and selects signed rates using a 1280-update command cycle. Base scroll and the row output precede changes to the rates. Crossing from X <= 5712 to X > 5712 can change the camera bound and begin acceleration. The normal and restricted dispatchers share the same directory word. The entry at $83:FACF maps to file $01FACF. In test_x1_eagle_scroll the stage $05 READY path admits row 54 into $1948 at checkpoint 1 or row 103 into $1928 at checkpoint 2 on sweep four. The first effect visit is t11 from the bounded $80:9976 entry at t0. Both replace the initial Y of 128 with zero before producing the first scroll (1025,0). Row 11 instead keeps the high byte four from Y=1024. With camera (320,900) after a step from X=319 the first output is (2,-799) from a zero horizontal seed. X below 800 and Y at least 1183 disable the channel and rearm that placement. The duplicate at row 54 rearms only its own placement if an earlier controller survives. Both release exits from the bridge return M8/X16. A retained visit returns M8/X8. The $80:83D9 publisher installs channel 3, indirect mode $42 to $210F, list $00:0B02 in bank zero and data bank $7F. The seven 32-line records use the same buffer in each pass. The one-line tail references $D040 even in the $D042 pass. Canaries at $D040 and $D082 survive. The test module accepts --replay to compare all 32 signed increments, 24-bit accumulators, rotated sums, rates and selected lists through 1408 consecutive visits. Ordinary tests also check the command edges with shortened waits. $86:E263..E2C2 (file $036263..0362C2) is the union of measured reads. The low byte at $E2C2 resets the cursor and selects the first command again in the same call. A controlled crossing after checkpoint 1 leaves support 96 waiting on the call which writes two to $1F45. See x1-pool-f336-10 for the following effect on its delay. On checkpoint 2 entry, the seeded previous player X at $0BCA survives through t10. A previous X of zero or 5712, then 6800 at t11, lowers the left camera bound from 6656 to 5584 and selects mode two. With 5713 or 6800 as previous X the limit stays at 6656. $1F42 is sampled after the speed step. A nonzero value selects mode four for the next update, with no retroactive change to displacement.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| X1 type 1 record at D | +$00 | 1 | Occupancy byte. The alternate dispatch additionally requires the sign bit. | `80:D363`, `80:D388` |
| X1 type 1 record at D | +$0A | 1 | Local ID $2F indexes the small-object directory. IDs in other pools are independent. | `80:D36B`, `80:D392` |
| X1 type 1 record at D | +$01 | 1 | Zero requests initialization and same-ID exclusion. Nonzero runs the regular update. | `83:FACF`, `83:FADE` |
| X1 type 1 record at D | +$03 | 1 | Vertical mode offset 0, 2 or 4. A rightward crossing sets two and a later nonzero $1F42 assigns four. | `83:FCE9`, `83:FD01`, `83:FD5F` |
| X1 type 1 record at D | +$04 | 3 | Runtime long output pointer. Overlapping word stores assemble $7F:D000 or $7F:D042. The output loop writes 32 words through it. | `83:FB7D`, `83:FB89`, `83:FBD1` |
| X1 type 1 record at D | +$07 | 3 | Private vertical accumulator with the fractional byte first. The integer word +$08 is sampled before advancing the low word and adding carry to +$09. | `83:FB0B`, `83:FCB3`, `83:FCC0`, `83:FCC8` |
| X1 type 1 record at D | +$0B | 1 | Packed operation low nibble extracted from the rate command. | `83:FAE4`, `83:FC48`, `83:FC54` |
| X1 type 1 record at D | +$0E | 1 | Even command byte cursor from 0 through 24, reset on sentinel. The outer sweep clears bit 7 before dispatch. | `80:D369`, `80:D390`, `83:FAE2`, `83:FC35`, `83:FC39`, `83:FC42` |
| X1 type 1 record at D | +$0F | 1 | Bit 6 toggles after publication. Word BIT on +$0E tests this high byte through V. | `83:FAE0`, `83:FB82`, `83:FBF6`, `83:FB44` |
| X1 type 1 record at D | +$11 | 2 | Predecremented command countdown, initial 128 updates including entry. | `83:FAFF`, `83:FC2F`, `83:FC52` |
| X1 type 1 record at D | +$16 | 2 | Sequential output byte displacement, incremented twice per row. | `83:FBA1`, `83:FBCF`, `83:FBD3`, `83:FBD5` |
| X1 type 1 record at D | +$1A | 2 | Base horizontal increment, $0100 across all three operations. | `83:FB04`, `83:FC82`, `83:FC8B`, `83:FCD0` |
| X1 type 1 record at D | +$1C | 2 | Vertical increment, initially $0080. Updated after integration by the mode dispatch. | `83:FB09`, `83:FCBE`, `83:FD10`, `83:FD44`, `83:FD47`, `83:FD55` |
| ROM bank $86 | $E263 | 7 | Initialization block copied to $00:0ABD. The indirect table address is $00:0B02 and indirect source bank is $7F. | `83:FAE9`, `83:FAEC`, `83:FAF2` |
| ROM data bank $86 | $E26A | 64 | 32 source rate words at stride two. Copied as-is or negated into $7F:D0E7. | `83:FB5E`, `83:FC6F` |
| ROM data bank $86 | $E2AA | 25 | Twelve little-endian commands at stride two followed by the tested sentinel byte at $E2C2. Operations 0, 4, 2, 4, 2, 4, 2, 4, 0, 4, 0, 4 have durations 96, 128, 96, 128, 64, 144, 64, 144, 64, 160, 64, 128. | `83:FC3B`, `83:FC4C`, `83:FC52` |
| WRAM bank $7F | $D084 | 99 | 33 cleared triplets. The rotating loop uses only the first 32, in 1/256 units with sign-extended rate and carry. | `83:FB4D`, `83:FB51`, `83:FBB3`, `83:FBB6`, `83:FBC1`, `83:FBC7` |
| WRAM bank $7F | $D0E7 | 64 | 32 signed working rate words, indexed by the same logical row as the triplets. | `83:FB61`, `83:FB70`, `83:FBAA`, `83:FC76` |
| Low WRAM mirror | $0B52 | 26 | Seven indirect records at stride three, one final three-byte record and a zero word. The 80-byte copy moves this subrange into $0B02. | `83:FC09`, `83:FC13`, `83:FC1F`, `83:FC25`, `83:FC2B`, `80:841C` |
| Low WRAM mirror | $1E8C | 3 | Background horizontal accumulator with integer word at $1E8D. Camera difference is added after local drift. | `83:FC8D`, `83:FC97`, `83:FCA4`, `83:FCA7` |
| Low WRAM mirror | $1E90 | 2 | Background Y = floor(camera Y / 4) minus the old local integer Y modulo 65536. Low five bits rotate the output. | `83:FB8B`, `83:FCB5` |
| Low WRAM mirror | $1F45 | 1 | A nonzero byte suppresses the crossing request. On entry it receives two. | `83:FCE2`, `83:FCEB` |
| Low WRAM mirror | $1F42 | 1 | Late mode-four request. The stage $05 boss sets bit zero at $87:D9E5 in the separate victory test. This reader accepts any nonzero byte. | `83:FD58` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D299` | `80 D3` | `80` | `80:D380` | `80:D298` | Restricted loop. |
| `80:D29E` | `5B D3` | `80` | `80:D35B` | `80:D29D` | Normal loop. |
| `80:F42D` | `36 F5` | `80` | `80:F536` | `80:D36F` | ID $2F selects $F3CF plus twice its byte index. $80:D396 also reads this word. |
| `80:F537` | `CF FA 83` | encoded | `83:FACF` | `80:F536` | Long-call operand for type 1 ID $2F. |
| `83:FAD4` | `3A A2 84` | encoded | `84:A23A` | `83:FAD3` | Pool-specific duplicate collector. |
| `83:FADB` | `87 83 82` | encoded | `82:8387` | `83:FADA` | Cleanup for a duplicate. |
| `83:FAF7` | `47 FB` | `83` | `83:FB47` | `83:FAF6` | Initialize 24-bit row storage. |
| `83:FAFA` | `5B FB` | `83` | `83:FB5B` | `83:FAF9` | Initialize 32 rate words. |
| `83:FB23` | `87 83 82` | encoded | `82:8387` | `83:FB22` | Retirement after disabling the descriptor. |
| `83:FB27` | `87 FC` | `83` | `83:FC87` | `83:FB26` | Scroll calculation. |
| `83:FB2A` | `79 FB` | `83` | `83:FB79` | `83:FB29` | Row integration. |
| `83:FB2D` | `F3 FB` | `83` | `83:FBF3` | `83:FB2C` | Prepare the indirect list. |
| `83:FB30` | `2F FC` | `83` | `83:FC2F` | `83:FB2F` | Advance the command timer. |
| `83:FB33` | `D3 FC` | `83` | `83:FCD3` | `83:FB32` | Boundary event. |
| `83:FB36` | `01 FD` | `83` | `83:FD01` | `83:FB35` | Acceleration dispatch. |
| `83:FB39` | `62 FD` | `83` | `83:FD62` | `83:FB38` | Late state reads. |
| `83:FB3E` | `58 FD` | `83` | `83:FD58` | `83:FB3D` | Possible mode change. |
| `83:FC5D` | `63 FC` | `83` | `83:FC63` | `83:FC5A` | Reload the row rates, command offset 0. |
| `83:FC5F` | `69 FC` | `83` | `83:FC69` | `83:FC5A` | Negate the row rates, command offset 2. |
| `83:FC61` | `7F FC` | `83` | `83:FC7F` | `83:FC5A` | Zero the row rates, command offset 4. |
| `83:FC64` | `CD FC` | `83` | `83:FCCD` | `83:FC63` | Reset horizontal base increment. |
| `83:FC67` | `5B FB` | `83` | `83:FB5B` | `83:FC66` | Restore source rates. |
| `83:FC6A` | `CD FC` | `83` | `83:FCCD` | `83:FC69` | Identical base increment for negative rates. |
| `83:FC85` | `6A FB` | `83` | `83:FB6A` | `83:FC84` | Clear rate words. |
| `83:FCF1` | `11 A3 84` | encoded | `84:A311` | `83:FCF0` | The helper selects X three and Y one before the shared field writes. |
| `83:FD0A` | `46 FD` | `83` | `83:FD46` | `83:FD07` | Return on mode 0. |
| `83:FD0C` | `10 FD` | `83` | `83:FD10` | `83:FD07` | Increase on mode 2. |
| `83:FD0E` | `47 FD` | `83` | `83:FD47` | `83:FD07` | Decrease on mode 4. |
| `83:FD1C` | `86 90 84` | encoded | `84:9086` | `83:FD1B` | First capped draw. |
| `83:FD33` | `86 90 84` | encoded | `84:9086` | `83:FD32` | Conditional second draw. |
| `83:FD3E` | `1A A3 84` | encoded | `84:A31A` | `83:FD3D` | Parameterized shake entry. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:E263` | `036263` | `83:FAF2` | 7 | 1 | 1 | 7 | Indirect HDMA record copied to $0ABD before the live and initial-retirement paths. |
| `86:E26A` | `03626A` | `83:FB5E` | 32 | 2 | 2 | 64 | Descending X=$3E..0. Initialization plus four positive reloads through visit 1408. |
| `86:E26A` | `03626A` | `83:FC6F` | 32 | 2 | 2 | 64 | The same 64 bytes are read and negated on three negative reloads. Count the source range once. |
| `86:E2AA` | `0362AA` | `83:FC4C` | 12 | 2 | 2 | 24 | The twelve duration and mode words consumed before the next low-byte sentinel. |
| `86:E2C2` | `0362C2` | `83:FC3B` | 1 | 1 | 1 | 1 | Operand `86:E2AA`, first byte index 24. Only the low byte of the next position is inspected. No read of $86:E2C3 is implied. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D293

Select the small-object pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D293   8   8   LDX $1F17         ; Check the restricted-pass flag in byte X.
80:D296   8   8   BEQ $80:D29D      ; Zero selects the ordinary loop.
80:D298   8   8   JSR $D380         ; Otherwise step only records with the active sign bit set.
80:D29B   8   8   BRA $80:D2A0      ; Skip the ordinary loop after the alternate pass.
```

### 80:D29D

Normal small-object pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; Call the ordinary pool loop.
```

### 80:D35B

Dispatch from the 31-record small-object pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; The first record begins at $1928.
80:D360  16   8   TCD               ; Set the current record as direct page.
80:D361  16   8   SEP #$30          ; Force byte accumulator and index widths on each dispatch.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip zero activity.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear bit 7 of +$0E before calling the controller.
80:D36B   8   8   LDA $0A           ; Load the type-1 ID from this record.
80:D36D   8   8   ASL A
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; The doubled byte indexes little-endian words in program bank $80.
80:D372   8   8   REP #$21          ; Clear carry and widen A for the next address.
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Add a 32-byte stride.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360      ; Loop below $1D08. Last base $1CE8.
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:D380

The alternate pass shares the same directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928
80:D385  16   8   TCD               ; Use the same slot base as the ordinary loop.
80:D386  16   8   SEP #$30          ; Restore byte widths on each record.
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3      ; Zero skips the slot.
80:D38C   8   8   BPL $80:D39B      ; Nonzero values with bit 7 clear take the display-only path.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E           ; Clear the display flag before dispatch.
80:D392   8   8   LDA $0A
80:D394   8   8   ASL A
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Only a negative active byte reaches this indexed JSR.
80:D399   8   8   BRA $80:D3A3      ; Continue with the stride calculation.
```

### 80:D39B

Handle the display-only path and advance.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; Skip a positive slot whose display bit is clear.
80:D39F   8   8   JSL $8280B4       ; Request the common display update without calling the assigned handler.
80:D3A3   8   8   REP #$21          ; Normalize A and clear carry.
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020
80:D3A9  16   8   CMP #$1D08
80:D3AC  16   8   BCC $80:D385      ; Use the same $20 stride and $1D08 limit.
80:D3AE  16   8   SEP #$30
80:D3B0   8   8   RTS
```

### 80:F536

Bridge the bank $80 table to the controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F536   8   8   JSL $83FACF       ; Enter with byte A and indices and D pointing at the current small object.
80:F53A   8   8   RTS
```

### 83:FACF

Admit one controller of this type.

```asm
; Source    M   X   Instruction       Interpretation
83:FACF   8   8   LDX $01           ; Read the byte initialization latch.
83:FAD1   8   8   BNE $83:FB0D      ; Any nonzero value resumes at the player-position gate.
83:FAD3   8   8   JSL $84A23A       ; The same-ID collector inspects the 32-byte pool, excluding D from its final count. It restores byte indices and returns twice the match count in Y.
83:FAD7   8   8   TYA
83:FAD8   8   8   BEQ $83:FADE      ; Only a zero count permits initialization.
83:FADA   8   8   JML $828387       ; A second matching actor retires through linked cleanup.
```

### 83:FADE

Install the indirect background transfer and initialize scroll accumulators.

```asm
; Source    M   X   Instruction       Interpretation
83:FADE   8   8   INC $01           ; Advance the latch to one.
83:FAE0   8   8   STZ $0F           ; Start with buffer selector bit 6 clear.
83:FAE2   8   8   STZ $0E           ; Clear the two-byte command index low byte.
83:FAE4   8   8   STZ $0B           ; Reset the selected program operation.
83:FAE6   8   8   REP #$30          ; Use word A and indices for block transfer and setup.
83:FAE8  16  16   PHB               ; Save the incoming DBR.
83:FAE9  16  16   LDX #$E263        ; Source offset $E263 in bank $86.
83:FAEC  16  16   LDY #$0ABD        ; Destination $00:0ABD.
83:FAEF  16  16   LDA #$0006
83:FAF2  16  16   MVN $86,$00       ; MVN operand bytes $00,$86 select destination bank zero and source bank $86. A = 6 transfers seven bytes, including list pointer $00:0B02 and indirect bank $7F.
83:FAF5  16  16   PLB               ; Restore DBR, assumed $86 for the following absolute ROM reads.
83:FAF6  16  16   JSR $FB47         ; Zero the row accumulator storage.
83:FAF9  16  16   JSR $FB5B         ; Load the initial signed rate table.
83:FAFC  16  16   LDA #$0080
83:FAFF  16  16   STA $11           ; Seed a word countdown of 128, decremented on this same visit.
83:FB01  16  16   LDA #$0100
83:FB04  16  16   STA $1A           ; Set the horizontal increment to $0100.
83:FB06  16  16   LDA #$0080
83:FB09  16  16   STA $1C           ; Set the vertical increment to $0080.
83:FB0B  16  16   STZ $07           ; Clear +$07 and +$08 only. Row 11 retains +$09=$04, rows 54 and 103 retain zero.
```

### 83:FB0D

Test the lower-left retirement region on every visit.

```asm
; Source    M   X   Instruction       Interpretation
83:FB0D   8   8   REP #$30          ; Force word A and indices on both the initialization fallthrough and the byte-width resume branch.
83:FB0F  16  16   LDA $0BAD
83:FB12  16  16   CMP #$0320
83:FB15  16  16   BCS $83:FB26      ; Player X of 800 or more always continues.
83:FB17  16  16   LDA $0BB0
83:FB1A  16  16   CMP #$049F
83:FB1D  16  16   BCC $83:FB26      ; For X below 800, only player Y at least 1183 retires the record.
83:FB1F  16  16   STZ $0ABD         ; Clear the first two bytes of the channel descriptor at $0ABD before retiring.
83:FB22  16  16   JML $828387       ; Use linked cleanup.
```

### 83:FB26

Publish this tick before changing future rates.

```asm
; Source    M   X   Instruction       Interpretation
83:FB26  16  16   JSR $FC87         ; Compute base background scroll and advance the private vertical accumulator.
83:FB29  16  16   JSR $FB79         ; Produce 32 horizontal offsets for the selected bank $7F buffer.
83:FB2C  16  16   JSR $FBF3         ; Build the working transfer list for this buffer.
83:FB2F  16  16   JSR $FC2F         ; Only now step the rate countdown. New rates apply to future row integration.
83:FB32  16  16   JSR $FCD3         ; Test the rightward player crossing.
83:FB35  16  16   JSR $FD01         ; Run the current acceleration mode, including a newly selected crossing mode.
83:FB38  16  16   JSR $FD62         ; Read the optional late-stage flags.
83:FB3B  16  16   SEP #$30          ; Restore byte A and indices.
83:FB3D   8   8   JSR $FD58         ; A nonzero $1F42 installs the deceleration mode for a later visit.
83:FB40   8   8   LDA $0F
83:FB42   8   8   EOR #$40
83:FB44   8   8   STA $0F           ; Toggle bit 6 after all output has been generated.
83:FB46   8   8   RTL
```

### 83:FB47

Clear a 99-byte area with overlapping word stores.

```asm
; Source    M   X   Instruction       Interpretation
83:FB47  16  16   LDX #$0060        ; The initial index is 96, not 93.
83:FB4A  16  16   LDA #$0000
83:FB4D  16  16   STA $7FD085,X     ; Clear the upper two bytes of one triplet.
83:FB51  16  16   STA $7FD084,X     ; Clear the low two bytes of that same triplet.
83:FB55  16  16   DEX
83:FB56  16  16   DEX
83:FB57  16  16   DEX
83:FB58  16  16   BPL $83:FB4D      ; Step down by three through zero, covering $7F:D084..D0E6. Only 32 of these 33 triplets enter the ring.
83:FB5A  16  16   RTS
```

### 83:FB5B

Load 32 signed rate words in descending address order.

```asm
; Source    M   X   Instruction       Interpretation
83:FB5B  16  16   LDX #$003E
83:FB5E  16  16   LDA $E26A,X       ; Use the assumed data bank $86 and even offsets 62 through zero.
83:FB61  16  16   STA $7FD0E7,X     ; Store each word in the active rate array.
83:FB65  16  16   DEX
83:FB66  16  16   DEX
83:FB67  16  16   BPL $83:FB5E      ; Loop after subtracting two while X is nonnegative.
83:FB69  16  16   RTS
```

### 83:FB6A

Clear all row rates while preserving accumulated offsets.

```asm
; Source    M   X   Instruction       Interpretation
83:FB6A  16  16   LDX #$003E
83:FB6D  16  16   LDA #$0000
83:FB70  16  16   STA $7FD0E7,X     ; Write zero to the selected word in the active rate array.
83:FB74  16  16   DEX
83:FB75  16  16   DEX
83:FB76  16  16   BPL $83:FB70      ; Stop after processing offset zero.
83:FB78  16  16   RTS
```

### 83:FB79

Select the alternating output buffer and accumulate one row.

```asm
; Source    M   X   Instruction       Interpretation
83:FB79  16  16   LDA #$007F
83:FB7C  16  16   XBA
83:FB7D  16  16   STA $05           ; Store $7F00 at +$05 so +$06 forms bank $7F. The next store replaces +$05.
83:FB7F  16  16   LDA #$D000
83:FB82  16  16   BIT $0E           ; Word BIT reads V from bit 6 of +$0F, independently of the cursor at +$0E.
83:FB84  16  16   BVC $83:FB89      ; Clear selects $D000, set selects $D042.
83:FB86  16  16   LDA #$D042
83:FB89  16  16   STA $04           ; The mixed stores form the little-endian long pointer +$04..+$06.
83:FB8B  16  16   LDA $1E90
83:FB8E  16  16   AND #$001F
83:FB91  16  16   STA $0000         ; Let n be the low five bits of the new background Y.
83:FB94  16  16   ASL A
83:FB95  16  16   TAY               ; Y = 2*n indexes rate words.
83:FB96  16  16   CLC
83:FB97  16  16   ADC $0000
83:FB9A  16  16   TAX               ; X = 3*n indexes 24-bit accumulators.
83:FB9B  16  16   LDA #$0020
83:FB9E  16  16   STA $0000         ; Set the remaining count to 32.
83:FBA1  16  16   STZ $16           ; Clear the output byte cursor.
83:FBA3  16  16   PEA $867F         ; Push literal $867F. The first PLB selects $7F and the later PLB selects $86.
83:FBA6  16  16   PLB
83:FBA7  16  16   STZ $D129         ; Clear the sign extension scratch at bank $7F.
83:FBAA  16  16   LDA $D0E7,Y
83:FBAD  16  16   BPL $83:FBB2      ; Nonnegative rate keeps a zero extension.
83:FBAF  16  16   DEC $D129         ; Negative rate needs $FF in the extension byte.
83:FBB2  16  16   CLC
83:FBB3  16  16   ADC $D084,X
83:FBB6  16  16   STA $D084,X       ; Add the signed rate to the low 16 bits, retaining carry.
```

### 83:FBB9

Complete the 24-bit addition and rotate both array cursors.

```asm
; Source    M   X   Instruction       Interpretation
83:FBB9  16  16   SEP #$20          ; Narrow A without altering carry from the low-word addition.
83:FBBB   8  16   LDA $D086,X
83:FBBE   8  16   ADC $D129         ; Add sign extension and carry to the high byte.
83:FBC1   8  16   STA $D086,X       ; Commit high byte modulo 256.
83:FBC4   8  16   REP #$21          ; Widen A and clear carry for the output calculation.
83:FBC6  16  16   PLB               ; Select data bank $86 from the other byte pushed above.
83:FBC7  16  16   LDA $7FD085,X     ; Read the high 16 bits of the updated accumulator, discarding the fractional byte for display.
83:FBCB  16  16   ADC $1E8D         ; Add base background X.
83:FBCE  16  16   PHY
83:FBCF  16  16   LDY $16
83:FBD1  16  16   STA [$04],Y       ; Store one word through the assembled long pointer at even output offset Y.
83:FBD3  16  16   INC $16
83:FBD5  16  16   INC $16           ; Advance the output cursor by two.
83:FBD7  16  16   PLY
83:FBD8  16  16   TXA
83:FBD9  16  16   INC A
83:FBDA  16  16   INC A
83:FBDB  16  16   INC A
83:FBDC  16  16   CMP #$0060
83:FBDF  16  16   BCC $83:FBE5      ; Keep triplet index below 96.
83:FBE1  16  16   SEC
83:FBE2  16  16   SBC #$0060        ; Wrap by subtracting 96.
83:FBE5  16  16   TAX
83:FBE6  16  16   TYA
83:FBE7  16  16   INC A
83:FBE8  16  16   INC A
83:FBE9  16  16   AND #$003E        ; Advance the rate word offset modulo 64.
83:FBEC  16  16   TAY
83:FBED  16  16   DEC $0000
83:FBF0  16  16   BNE $83:FBA3      ; Exactly 32 iterations visit every row once. The start follows background Y.
83:FBF2  16  16   RTS
```

### 83:FBF3

Build the indirect channel list in the working page.

```asm
; Source    M   X   Instruction       Interpretation
83:FBF3  16  16   LDA #$0000
83:FBF6  16  16   BIT $0E
83:FBF8  16  16   BVC $83:FBFD      ; The same bit 6 selects offset zero or $42.
83:FBFA  16  16   LDA #$0042
83:FBFD  16  16   STA $0000         ; Save the selected displacement.
83:FC00  16  16   LDX #$0030        ; Begin at $0B22 + $30 = $0B52.
83:FC03  16  16   LDY #$0007        ; Repeat seven times.
83:FC06  16  16   LDA #$00A0
83:FC09  16  16   STA $0B22,X       ; Write a word with low byte $A0. The pointer write replaces its high byte.
83:FC0C  16  16   LDA #$D000
83:FC0F  16  16   CLC
83:FC10  16  16   ADC $0000
83:FC13  16  16   STA $0B23,X       ; Every three-byte record references $D000 or $D042 in the configured indirect bank $7F.
83:FC16  16  16   INX
83:FC17  16  16   INX
83:FC18  16  16   INX
83:FC19  16  16   DEY
83:FC1A  16  16   BNE $83:FC06      ; Seven records each describe 32 lines, with the same source address repeated.
83:FC1C  16  16   LDA #$0001
83:FC1F  16  16   STA $0B22,X       ; Append a one-line record.
83:FC22  16  16   LDA #$D040
83:FC25  16  16   STA $0B23,X       ; This final pointer is always $D040, even when the other records use $D042.
83:FC28  16  16   INX
83:FC29  16  16   INX
83:FC2A  16  16   INX
83:FC2B  16  16   STZ $0B22,X       ; Write a zero word at $0B6A to terminate the working list.
83:FC2E  16  16   RTS
```

### 83:FC2F

Handle a cyclic command cursor and low-byte sentinel.

```asm
; Source    M   X   Instruction       Interpretation
83:FC2F  16  16   DEC $11           ; Predecrement the word timer.
83:FC31  16  16   BNE $83:FC2E      ; Nonzero returns via the preceding RTS at $FC2E.
83:FC33  16  16   SEP #$30          ; Use byte indices and byte A for the first command read.
83:FC35   8   8   LDX $0E           ; Read a byte offset from +$0E.
83:FC37   8   8   INC $0E
83:FC39   8   8   INC $0E           ; Advance it by two before testing the current word.
83:FC3B   8   8   LDA $E2AA,X       ; Inspect only the low byte at $86:E2AA + X.
83:FC3E   8   8   CMP #$FF
83:FC40   8   8   BNE $83:FC46      ; A value other than $FF selects a command.
83:FC42   8   8   STZ $0E           ; The first sentinel is at $86:E2C2, after twelve words.
83:FC44   8   8   BRA $83:FC35      ; Restart immediately on the same update.
```

### 83:FC46

Decode packed command timing and mode.

```asm
; Source    M   X   Instruction       Interpretation
83:FC46   8   8   AND #$0F
83:FC48   8   8   STA $0B           ; Store the low nibble as an even byte offset, not a word ordinal.
83:FC4A   8   8   REP #$30          ; Widen A and indices to reload the full word from the same position.
83:FC4C  16  16   LDA $E2AA,X
83:FC4F  16  16   AND #$FFF0
83:FC52  16  16   STA $11           ; Timer is command AND $FFF0, in controller updates. The twelve durations total 1280.
83:FC54  16  16   LDA $0B
83:FC56  16  16   AND #$00FF        ; Discard the unrelated high byte from the local selector read.
83:FC59  16  16   TAX
83:FC5A  16  16   JMP ($FC5D,X)     ; Bank $83 three-word dispatch. Verified low nibbles are 0, 2 and 4.
```

### 83:FC63

Apply the original positive rates.

```asm
; Source    M   X   Instruction       Interpretation
83:FC63  16  16   JSR $FCCD         ; Reset the horizontal base increment.
83:FC66  16  16   JMP $FB5B         ; Tail jump into the initialization copy loop.
```

### 83:FC69

Apply the opposite rates.

```asm
; Source    M   X   Instruction       Interpretation
83:FC69  16  16   JSR $FCCD         ; Use the same base increment.
83:FC6C  16  16   LDX #$003E
83:FC6F  16  16   LDA $E26A,X       ; Read each original rate, independent of the current working rates.
83:FC72  16  16   EOR #$FFFF
83:FC75  16  16   INC A             ; Complement and increment to negate the word.
83:FC76  16  16   STA $7FD0E7,X     ; Store the negated rate.
83:FC7A  16  16   DEX
83:FC7B  16  16   DEX
83:FC7C  16  16   BPL $83:FC6F      ; Process all 32 words.
83:FC7E  16  16   RTS
```

### 83:FC7F

Freeze row drift only.

```asm
; Source    M   X   Instruction       Interpretation
83:FC7F  16  16   LDA #$0100
83:FC82  16  16   STA $1A           ; Maintain the $0100 base increment.
83:FC84  16  16   JMP $FB6A         ; Tail jump to the rate-clearing loop.
```

### 83:FC87

Compute the shared scroll and update a separate vertical accumulator.

```asm
; Source    M   X   Instruction       Interpretation
83:FC87  16  16   LDA $1E8C
83:FC8A  16  16   CLC
83:FC8B  16  16   ADC $1A
83:FC8D  16  16   STA $1E8C         ; Add +$1A to the fraction and low integer byte of background X.
83:FC90  16  16   SEP #$20
83:FC92   8  16   LDA $1E8E
83:FC95   8  16   ADC #$00
83:FC97   8  16   STA $1E8E         ; Propagate only carry to the high byte.
83:FC9A   8  16   REP #$20
83:FC9C  16  16   LDA $1E4D
83:FC9F  16  16   SEC
83:FCA0  16  16   SBC $1E6A         ; Subtract $1E6A from current camera X.
83:FCA3  16  16   CLC
83:FCA4  16  16   ADC $1E8D
83:FCA7  16  16   STA $1E8D         ; Add that difference to the updated background integer X.
83:FCAA  16  16   STA $00B8         ; Mirror the integer X at $00B8.
83:FCAD  16  16   LDA $1E50
83:FCB0  16  16   LSR A
83:FCB1  16  16   LSR A             ; Take unsigned camera Y divided by four.
83:FCB2  16  16   SEC
83:FCB3  16  16   SBC $08           ; Subtract the pre-update integer Y word at D+$08.
83:FCB5  16  16   STA $1E90         ; This result seeds the row rotation.
83:FCB8  16  16   STA $00BA         ; Mirror the word at $00BA.
83:FCBB  16  16   LDA $07
83:FCBD  16  16   CLC
83:FCBE  16  16   ADC $1C
83:FCC0  16  16   STA $07           ; Advance the overlapping +$07 word by the raw +$1C increment.
83:FCC2  16  16   SEP #$20
83:FCC4   8  16   LDA $09
83:FCC6   8  16   ADC #$00          ; Only carry is added to +$09. The code does not sign-extend $F000 into this high byte.
83:FCC8   8  16   STA $09           ; Store the new high byte for a future update.
83:FCCA   8  16   REP #$20
83:FCCC  16  16   RTS
```

### 83:FCCD

Reset horizontal drift.

```asm
; Source    M   X   Instruction       Interpretation
83:FCCD  16  16   LDA #$0100
83:FCD0  16  16   STA $1A           ; Set +$1A to $0100, one integer unit per update.
83:FCD2  16  16   RTS
```

### 83:FCD3

Trigger the first rightward crossing of X 5712.

```asm
; Source    M   X   Instruction       Interpretation
83:FCD3  16  16   LDA #$1650
83:FCD6  16  16   CMP $0BAD
83:FCD9  16  16   BCS $83:FD00      ; A = 5712. Current player X must be strictly greater.
83:FCDB  16  16   CMP $0BCA
83:FCDE  16  16   BCC $83:FD00      ; Skip when previous player X was already above 5712.
83:FCE0  16  16   SEP #$20
83:FCE2   8  16   LDA $1F45
83:FCE5   8  16   BNE $83:FCFE      ; Do nothing if the global latch is nonzero.
83:FCE7   8  16   LDA #$02
83:FCE9   8  16   STA $03           ; Install mode two before the current mode dispatch.
83:FCEB   8  16   STA $1F45         ; Write two after the ordinary support pass. Its first unlatched $10 consumer arms on the next pass.
83:FCEE   8  16   LDA #$FF
83:FCF0   8  16   JSL $84A311       ; Call the shared shake parameter helper with duration byte $FF.
83:FCF4   8  16   LDA #$D0
83:FCF6   8  16   STA $1E5E         ; Write low camera limit byte $D0.
83:FCF9   8  16   LDA #$15
83:FCFB   8  16   STA $1E5F         ; High byte $15 makes the requested left bound 5584.
83:FCFE   8  16   REP #$20
83:FD00  16  16   RTS
```

### 83:FD01

Dispatch the current vertical rate mode.

```asm
; Source    M   X   Instruction       Interpretation
83:FD01  16  16   LDA $03
83:FD03  16  16   AND #$00FF        ; Use the low byte of the local word only.
83:FD06  16  16   TAX
83:FD07  16  16   JMP ($FD0A,X)     ; Offsets 0, 2 and 4 address the no-op, increasing and decreasing handlers in bank $83.
```

### 83:FD10

Increase the vertical increment and gate random shake requests.

```asm
; Source    M   X   Instruction       Interpretation
83:FD10  16  16   LDA $1C
83:FD12  16  16   CLC
83:FD13  16  16   ADC #$0004        ; Add four before the cap comparison.
83:FD16  16  16   CMP #$0800
83:FD19  16  16   BCC $83:FD44      ; An unsigned result below $0800 goes straight to the store, with no draw.
83:FD1B  16  16   JSL $849086       ; At or above the cap consume a draw with word A.
83:FD1F  16  16   AND #$007F
83:FD22  16  16   BNE $83:FD41      ; A nonzero low seven-bit result skips the second draw.
83:FD24  16  16   LDA $1E58
83:FD27  16  16   CMP $1E60
83:FD2A  16  16   BNE $83:FD41      ; Require equality of $1E58 and $1E60 as well.
83:FD2C  16  16   LDX #$0001
83:FD2F  16  16   LDY #$0002
83:FD32  16  16   JSL $849086       ; Take a second sample only after both tests pass.
83:FD36  16  16   AND #$007F
83:FD39  16  16   CLC
83:FD3A  16  16   ADC #$001E        ; Form an argument in 30..157.
83:FD3D  16  16   JSL $84A31A       ; Call the parameterized shake helper with X one and Y two.
83:FD41  16  16   LDA #$0800        ; Every capped path stores $0800.
83:FD44  16  16   STA $1C           ; Commit the increment for the next scroll update.
```

### 83:FD46

Return without a rate change or after mode two.

```asm
; Source    M   X   Instruction       Interpretation
83:FD46  16  16   RTS               ; This RTS is also the table entry for zero.
```

### 83:FD47

Decrease using the sign of a word comparison.

```asm
; Source    M   X   Instruction       Interpretation
83:FD47  16  16   LDA $1C
83:FD49  16  16   SEC
83:FD4A  16  16   SBC #$0008        ; Subtract eight modulo 65536.
83:FD4D  16  16   CMP #$F000
83:FD50  16  16   BPL $83:FD55      ; BPL tests the sign of result minus $F000, not an unsigned greater-than comparison.
83:FD52  16  16   LDA #$F000        ; In the normal rate range clamp at signed -4096.
83:FD55  16  16   STA $1C           ; Write the resulting bit pattern to the same increment word.
83:FD57  16  16   RTS
```

### 83:FD58

Apply the next mode after the current one has run.

```asm
; Source    M   X   Instruction       Interpretation
83:FD58   8   8   LDA $1F42
83:FD5B   8   8   BEQ $83:FD61      ; Zero leaves the mode unchanged.
83:FD5D   8   8   LDA #$04
83:FD5F   8   8   STA $03           ; Nonzero sets mode four. It first executes on a later visit.
83:FD61   8   8   RTS
```

### 83:FD62

Late checks read state without writing a command.

```asm
; Source    M   X   Instruction       Interpretation
83:FD62  16  16   LDA $0BAD
83:FD65  16  16   CMP #$1650
83:FD68  16  16   BCC $83:FD7A      ; Skip reads below X 5712.
83:FD6A  16  16   SEP #$20
83:FD6C   8  16   LDA $1E78
83:FD6F   8  16   BEQ $83:FD78      ; A zero shake state omits the counter read.
83:FD71   8  16   LDA $0B9C
83:FD74   8  16   AND #$1F
83:FD76   8  16   BNE $83:FD78      ; This branch has displacement zero. Both outcomes reach the same REP.
83:FD78   8  16   REP #$20          ; Restore word A. This helper performs no persistent store.
83:FD7A  16  16   RTS
```

### 80:840C

Connect the working list to the pointer installed on admission.

```asm
; Source    M   X   Instruction       Interpretation
80:840C   8   8   STA $420C         ; Write the channel mask to $420C.
80:840F   8   8   BEQ $80:8421      ; A zero mask skips the copy.
80:8411   8   8   REP #$30
80:8413  16  16   LDX #$0B22        ; Source $00:0B22.
80:8416  16  16   LDY #$0AD2        ; Destination $00:0AD2.
80:8419  16  16   LDA #$004F
80:841C  16  16   MVN $00,$00       ; MVN copies 80 bytes. The list at source offset $30 reaches $00:0B02, matching the descriptor.
80:841F  16  16   SEP #$30          ; Restore byte widths.
```

## Sources

- `XSharp.LevelSandbox/Assets/Levels/X1/05.xlevel`
- `XSharp/Engine/Entities/Logical/BackgroundFollow.cs`
- `XSharp.Bosses.X1/EagleRoom.cs`
- `docs/parity/native-code/x1/x1-checkpoint-loader.md`
- `docs/parity/native-code/x1/x1-actor-hotarion.md`
- `tools/parity/test_x1_eagle_scroll.py`
- `tools/parity/test_x1_eagle_windows.py`
- `tools/parity/test_x1_stage_admission.py`
- `tools/parity/native_hdma_tables.py`
- `tools/parity/test_x1_boss_victory.py`

## Open questions

- The package declares env_background_follow with HalfX,Hold. BackgroundFollow.Advance handles a single vector. The reviewed method does not implement the rotating 32-row routine. A separate host path was not ruled out. The type 2 EagleRoom is independent of this type 1 entry.
- The native checkpoint cases omit rendering, player terrain during the crossing, asynchronous jobs and device effects. They do not establish which previous X survives an actual death or restart. The uninterrupted crossing control supplies the player and camera positions, including the one-pixel step past 5712. The source of $1F42 was checked in test_x1_boss_victory, while this regression injects the flag to isolate the consumer. The complete life of $1F45 remains open.
- The row buffer and HDMA descriptor checks end at CPU writes. Verify the displayed lines, the trailing $D040 read, other channel users and any visible effect of adding a negative speed without sign extension on hardware or a full core.
