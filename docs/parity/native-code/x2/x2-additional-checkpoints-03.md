# X2 — Stage 03 scene loads for checkpoint records 4 and 5

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Stage 03 has six physical records. The default package contains 0 through 3 and no separate variant checkpoint list. Its four type 2 event $0B parameters are 1, 2, 2 and 3. The scene controller directly writes the other two indices. Record 4 has three routes through the stage-clear and Hunter flags, including a continuation from 05/5. It stages the camera above its target before a player copy. Record 5 comes from the variant-5 sequence after 05/7, uses a different loader tail and requests actor $6B/04. M and X enter the scene dispatch at 8 bits as shown by immediate loads. The loader widens its indexes, and the allocation return keeps X wide until SEP. Record reads use DBR $06 and offsets relative to $06:A4C5.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Scene direct page | +$D1 | 1 | Even outer selector. Value 4 drives normal progression and 6 the later sequence. | `00:96AE`, `00:9B22` |
| Scene direct page | +$D2 | 1 | Even phase. $0A in outer state 4 selects the scene tree. Offset 2 in outer state 6 selects the part using 03/5. | `00:9785`, `00:9A08`, `00:A250`, `00:A34F` |
| Scene direct page | +$D3 | 1 | Nested byte offset. Values $12, $18 and $1E begin the camera approach for 03/4. Value 0 enters 03/5 under outer state 6, phase 2. | `00:9A0D`, `00:9AFD`, `00:9B1D`, `00:9BEB`, `00:A351`, `00:A356` |
| Scene direct page | +$D4 | 1 | Substep. Zero admits the 03/5 load and the increment sends subsequent handling to the actor spawn path. | `00:A353`, `00:A361`, `00:A39C` |
| Scene direct page | +$D6 | 2 | Reused as a 16-bit timer, a low-byte countdown, then the target camera Y in pixels for the 03/4 approach. | `00:9941`, `00:9945`, `00:99EA`, `00:9A44`, `00:A206`, `00:9B61` |
| Scene direct page | +$00 | 2 | Eight-bit stage-clear mask followed by its population count. The first caller tests whether the mask is zero, the second whether it equals $FF. | `00:A110`, `00:A112`, `00:A11F`, `00:A121`, `00:9A74`, `00:9A7C`, `00:9A90` |
| Low WRAM mirror | $1FAD | 1 | Stage index. Three explicit stores select stage 03 before the common lookup. | `00:9BF4`, `00:A21B`, `00:A36A`, `00:E69C` |
| Low WRAM mirror | $1FB4 | 1 | Physical record index. The 03/4 stores use 4 and the 03/5 store uses 5. | `00:9BF9`, `00:A220`, `00:A36F`, `00:E692` |
| Low WRAM mirror | $1FAE | 1 | Variant. Value 5 switches the whole scene sequence. Cleared after the 03/5 stage load. | `00:9A67`, `00:9A92`, `00:A385` |
| Low WRAM mirror | $1FAF | 1 | Scene flags. Bit 7 gates the all-clear branch, bit 6 participates in the zero-mask test, bit 5 affects actor $41. | `00:9A77`, `00:9A97`, `00:9AF8`, `00:9B18`, `2A:F215`, `2A:F21E` |
| Low WRAM mirror | $1FBB | 16 | Eight stage entries at two-byte intervals. The scanner tests bit 6 of each first byte, highest address first. | `00:A118` |
| Low WRAM mirror | $1FD6 | 3 | Bytes for Agile, Serges and Violen. Tests distinguish three zero bytes, every bit 7 set and at least one bit 6 set. | `00:9A82`, `00:9A85`, `00:9A88`, `00:9A9C`, `00:9A9F`, `00:9AA2`, `00:9AB0`, `2A:F4EF` |
| Low WRAM mirror | $1F36 | 1 | Positive completion enters the wait. Bit 7 later releases the nested phase-$10 continuation. | `00:9929`, `00:99F6`, `00:9BC8` |
| Low WRAM mirror | $1F54 | 1 | The second sequence clears this at load. A sign-bit set selects retirement for $6B/04. | `00:A388`, `00:A54A`, `2F:FA2F` |
| Low WRAM mirror | $1E60 | 2 | Current camera Y in pixels. The 03/4 approach starts at 32 after the preload and clamps to 288. | `00:A203`, `00:A20C`, `00:9B5E`, `00:9B6E` |
| Low WRAM mirror | $1E7C | 2 | Paired camera Y. The preload sets it to 0 for 03/4, then the clamp restores 288. | `00:A213`, `00:9B71` |
| Checkpoint directory in bank $06 | $A4CB | 2 | Stage 03 list offset $003C relative to $A4C5. The six two-byte entries run from $A501 through $A50C. | `00:E6A4` |
| Checkpoint directory in bank $06 | $A509 | 4 | Relative words $02C6 and $02E5, in index order. Absolute addresses are $06:A78B and $06:A7AA. | `00:E6AC` |
| Checkpoint directory in bank $06 | $A78B | 31 | 03/4. Player (1344,288), fixed camera (1280,288), background (640,144), both parameters zero. Scroll list 0, guard 8, player +$69=$40. | `00:9D7B`, `00:9E82`, `00:9B7B`, `00:E6AC` |
| Checkpoint directory in bank $06 | $A7AA | 31 | 03/5. Stored player (1952,0), camera (1792,232), X fixed and Y 232..744. Background (1024,32), signed parameters (128,-84), scroll list 0, guard 8, player +$69=0. | `00:9D7B`, `00:9E82`, `00:E6AC` |
| Type 1 actor $41 | +$02 | 1 | Even action index in the placed actor's local dispatch. Wait for player action zero, then enter phase 2. | `2A:F1E7`, `2A:F208` |
| Actor $6B/04 | +$0B | 1 | Subtype $04 written with a 16-bit slot index. It selects word 2 in the bank $2F dispatch. | `00:A6DA`, `2F:F887` |
| Actor $6B/04 | +$01 | 1 | Even lifetime state. The actor switches to 2 on setup and 4 when the scene exit byte is negative. | `2F:F9FD`, `2F:FA2C`, `2F:FA36` |
| Actor $6B/04 | +$05 | 2 | Integer world X. First seeded from the camera, then overwritten with $07B0. | `00:A6E1`, `2F:FA1B` |
| Actor $6B/04 | +$08 | 2 | Integer world Y. First seeded from the camera, then overwritten with $0369. | `00:A6E7`, `2F:FA20` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:9645` | `AE 96` | `00` | `00:96AE` | `00:963B` | Main mode 2. |
| `00:96B7` | `85 97` | `00` | `00:9785` | `00:96B0` | Outer mode 4. |
| `00:96B9` | `16 9D` | `00` | `00:9D16` | `00:96B0` | Outer mode 6. |
| `00:9792` | `E8 99` | `00` | `00:99E8` | `00:9787` | Phase 8 completion wait. |
| `00:9794` | `0D 9A` | `00` | `00:9A0D` | `00:9787` | Phase $0A progression. |
| `00:9A12` | `36 9A` | `00` | `00:9A36` | `00:9A0F` | Scene entry. |
| `00:9A14` | `47 9A` | `00` | `00:9A47` | `00:9A0F` | Delayed selection. |
| `00:9A1E` | `56 9B` | `00` | `00:9B56` | `00:9A0F` | Offset $0C begins the prelude approach. |
| `00:9A20` | `9A 9B` | `00` | `00:9B9A` | `00:9A0F` | Offset $0E awaits the low nibble. |
| `00:9A22` | `B4 9B` | `00` | `00:9BB4` | `00:9A0F` | Offset $10 can continue to 03/4. |
| `00:9A24` | `56 9B` | `00` | `00:9B56` | `00:9A0F` | Offset $12 after the prelude. |
| `00:9A2A` | `56 9B` | `00` | `00:9B56` | `00:9A0F` | Offset $18 after all clears. |
| `00:9A30` | `56 9B` | `00` | `00:9B56` | `00:9A0F` | Offset $1E after the Hunter test. |
| `00:A255` | `5B A2` | `00` | `00:A25B` | `00:A252` | First sequence part. |
| `00:A257` | `56 A3` | `00` | `00:A356` | `00:A252` | Second part using 03/5. |
| `00:A262` | `A7 A2` | `00` | `00:A2A7` | `00:A25D` | Nested dispatch before 03/5. |
| `00:A264` | `4D A3` | `00` | `00:A34D` | `00:A25D` | Advance to the second part. |
| `00:A2BC` | `2E A3` | `00` | `00:A32E` | `00:A2A9` | Last countdown substep. |
| `00:A35B` | `61 A3` | `00` | `00:A361` | `00:A358` | Initialize 03/5. |
| `00:A35F` | `48 A5` | `00` | `00:A548` | `00:A358` | Signal completion. |
| `00:F6D5` | `1C F8` | `00` | `00:F81C` | `00:D01C` | Type 1 ID $41 in the $F653 table. |
| `00:FC64` | `68 FE` | `00` | `00:FE68` | `00:D225` | Large actor ID $6B in the $FB8E table. |
| `2A:F1CB` | `E7 F1` | `2A` | `2A:F1E7` | `2A:F1C6` | Active $41 handler. |
| `2A:F1F9` | `01 F2` | `2A` | `2A:F201` | `2A:F1E9` | Placed actor action zero. |
| `2F:F890` | `FD F9` | `2F` | `2F:F9FD` | `2F:F889` | Subtype 4 of actor $6B. |
| `2F:FA02` | `08 FA` | `2F` | `2F:FA08` | `2F:F9FF` | Initialize. |
| `2F:FA04` | `2F FA` | `2F` | `2F:FA2F` | `2F:F9FF` | Wait for exit. |
| `2F:FA06` | `8D F9` | `2F` | `2F:F98D` | `2F:F9FF` | Retire. |
| `00:9A6F` | `20 9B` | `00` | `00:9B20` | `00:9A6E` | Variant 5 branch. |
| `00:9A72` | `10 A1` | `00` | `00:A110` | `00:9A71` | Read clear mask and count. |
| `00:9A8E` | `10 A1` | `00` | `00:A110` | `00:9A8D` | Compare with all eight clears. |
| `00:9AE7` | `BC 9A` | `00` | `00:9ABC` | `00:9AE6` | Start 05/5 prelude. |
| `00:9AF4` | `19 A2` | `00` | `00:A219` | `00:9AF3` | Load 03/4 after the Hunter test. |
| `00:9B14` | `19 A2` | `00` | `00:A219` | `00:9B13` | Load 03/4 after all clears. |
| `00:9B7C` | `5B E6 00` | encoded | `00:E65B` | `00:9B7B` | Read the selected player record. |
| `00:9C08` | `F0 A1` | `00` | `00:A1F0` | `00:9C07` | Preload with camera offset. |
| `00:9D17` | `50 A2` | `00` | `00:A250` | `00:9D16` | Next sequence dispatcher. |
| `00:9D79` | `90 E6` | `00` | `00:E690` | `00:9D78` | Resolve the physical record. |
| `00:9E83` | `E2 E5` | `00` | `00:E5E2` | `00:9E82` | Load camera and limits. |
| `00:A1F4` | `67 9D` | `00` | `00:9D67` | `00:A1F3` | Load the camera-offset scene. |
| `00:A22F` | `F0 A1` | `00` | `00:A1F0` | `00:A22E` | Preload with camera offset. |
| `00:A383` | `B5 A6` | `00` | `00:A6B5` | `00:A382` | Load 03/5. |
| `00:A3B0` | `C6 A6` | `00` | `00:A6C6` | `00:A3AF` | Request actor subtype 4. |
| `00:A6B9` | `67 9D` | `00` | `00:9D67` | `00:A6B8` | Standard loader. |
| `00:A6CA` | `E5 DA 00` | encoded | `00:DAE5` | `00:A6C9` | Find a free large slot. |
| `00:F81D` | `C4 F1 2A` | encoded | `2A:F1C4` | `00:F81C` | Type 1 event $41. |
| `00:FE69` | `87 F8 2F` | encoded | `2F:F887` | `00:FE68` | Large actor $6B. |
| `2A:F20F` | `E9 F4` | `2A` | `2A:F4E9` | `2A:F20E` | Read the three Hunter flags. |
| `2A:F224` | `06 A1 00` | encoded | `00:A106` | `2A:F223` | Scan the clear flags with D zero. |
| `2F:F98E` | `5C DB 00` | encoded | `00:DB5C` | `2F:F98D` | Retire through the common slot service. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:9639

Dispatch the main mode by byte offset.

```asm
; Source    M   X   Instruction       Interpretation
00:9639   8   8   LDX $D0
00:963B   8   8   JSR ($9643,X)     ; Offset 2 enters the mode tree at $96AE.
00:963E   8   8   JSR $815F
00:9641   8   8   BRA $00:9639      ; Repeat after the shared wait.
```

### 00:96AE

Distinguish normal progression from the later sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:96AE   8   8   LDX $D1
00:96B0   8   8   JMP ($96B3,X)     ; Offset 4 reaches $9785. Offset 6 reaches the bridge at $9D16.
```

### 00:9785

Dispatch the progression phase.

```asm
; Source    M   X   Instruction       Interpretation
00:9785   8   8   LDX $D2
00:9787   8   8   JMP ($978A,X)     ; Offsets $08 and $0A run the completion wait and scene selector respectively.
```

### 00:9929

Classify the completion byte.

```asm
; Source    M   X   Instruction       Interpretation
00:9929   8   8   LDA $1F36
00:992C   8   8   BEQ $00:9947      ; Zero leaves this route inactive.
00:992E   8   8   BPL $00:9938      ; A positive byte enters the completion delay. A negative byte selects another phase.
00:9930   8   8   LDA #$0E
00:9932   8   8   STA $D2           ; Store phase $0E on the negative branch.
00:9934   8   8   STZ $1F24
00:9937   8   8   RTS
```

### 00:9938

Initialize the delay for positive completion.

```asm
; Source    M   X   Instruction       Interpretation
00:9938   8   8   LDA #$08
00:993A   8   8   STA $D2           ; Select phase 8.
00:993C   8   8   STZ $1F24
00:993F   8   8   LDA #$E0
00:9941   8   8   STA $D6           ; Set low byte $E0.
00:9943   8   8   LDA #$01
00:9945   8   8   STA $D7           ; Set high byte 1, for 480 updates.
00:9947   8   8   RTS
```

### 00:99E8

Wait for the timer or an early signal.

```asm
; Source    M   X   Instruction       Interpretation
00:99E8   8   8   REP #$20
00:99EA  16   8   DEC $D6           ; Decrement the 16-bit countdown.
00:99EC  16   8   SEP #$20
00:99EE   8   8   BEQ $00:99FB      ; Expiry takes the hardware status gate directly.
00:99F0   8   8   JSR $CE73
00:99F3   8   8   JSR $D25A
00:99F6   8   8   LDA $1F36
00:99F9   8   8   BPL $00:9A0C      ; Before expiry wait while completion bit 7 is clear.
00:99FB   8   8   LDA $213F
00:99FE   8   8   BIT #$10
00:9A00   8   8   BEQ $00:9A06      ; A clear bit 4 at $213F selects the progression path.
00:9A02   8   8   JML $008036       ; Otherwise transfer to the separate entry.
```

### 00:9A06

Begin progression.

```asm
; Source    M   X   Instruction       Interpretation
00:9A06   8   8   LDA #$0A
00:9A08   8   8   STA $D2           ; Store phase $0A.
00:9A0A   8   8   STZ $D3           ; Reset the nested scene selector.
00:9A0C   8   8   RTS
```

### 00:9A0D

Select scene logic by an even offset.

```asm
; Source    M   X   Instruction       Interpretation
00:9A0D   8   8   LDX $D3
00:9A0F   8   8   JMP ($9A12,X)     ; The 18 words include repeated groups for camera movement, a low-nibble wait and scene completion.
```

### 00:9A36

Start the scene delay.

```asm
; Source    M   X   Instruction       Interpretation
00:9A36   8   8   STZ $1FB5
00:9A39   8   8   LDA #$02
00:9A3B   8   8   STA $D3           ; Next dispatch uses offset 2.
00:9A3D   8   8   LDY #$02
00:9A3F   8   8   JSR $84EF
00:9A42   8   8   LDA #$3C
00:9A44   8   8   STA $D6           ; The low byte of $D6 starts at 60.
00:9A46   8   8   RTS
```

### 00:9A47

Prioritize the variant-5 route.

```asm
; Source    M   X   Instruction       Interpretation
00:9A47   8   8   DEC $D6
00:9A49   8   8   BNE $00:9A46      ; Wait until the byte countdown expires.
00:9A4B   8   8   LDA #$04
00:9A4D   8   8   STA $D3           ; Set the default nested phase to 4.
00:9A4F   8   8   LDA #$3C
00:9A51   8   8   STA $D6
00:9A53   8   8   JSR $8619
00:9A56   8   8   STZ $09D1
00:9A59   8   8   JSR $A1CC
00:9A5C   8   8   LDA $1FD4
00:9A5F   8   8   BNE $00:9A64      ; A nonzero flag skips a preliminary call.
00:9A61   8   8   JSR $A7AC
00:9A64   8   8   JSR $A1CC
00:9A67   8   8   LDA $1FAE
00:9A6A   8   8   CMP #$05
00:9A6C   8   8   BNE $00:9A71      ; Variants other than 5 enter the progress checks.
00:9A6E   8   8   JMP $9B20         ; Variant 5 bypasses all clear-mask tests and changes the outer mode.
```

### 00:9A71

Select between the two direct 03/4 calls and the preceding 05/5 scene.

```asm
; Source    M   X   Instruction       Interpretation
00:9A71   8   8   JSR $A110         ; Build the clear mask in A and count at direct page +1.
00:9A74   8   8   TAY               ; TAY sets Z from the mask itself, replacing the helper's comparison flags.
00:9A75   8   8   BNE $00:9A7C
00:9A77   8   8   BIT $1FAF
00:9A7A   8   8   BVC $00:9ABC      ; With no clear bits, a clear $1FAF bit 6 branches to 05/5.
00:9A7C   8   8   LDA $01
00:9A7E   8   8   CMP #$02
00:9A80   8   8   BNE $00:9A8D      ; Only exactly two clears reach this first three-byte test.
00:9A82   8   8   LDA $1FD6
00:9A85   8   8   ORA $1FD7
00:9A88   8   8   ORA $1FD8
00:9A8B   8   8   BEQ $00:9AE1      ; Three zero Hunter bytes select the 05/5 prelude at $9AE1.
00:9A8D   8   8   JSR $A110         ; Compute the mask again. This time BNE uses the comparison with $FF.
00:9A90   8   8   BNE $00:9A9C      ; An incomplete mask goes directly to the Hunter test.
00:9A92   8   8   LDA $1FAE
00:9A95   8   8   BNE $00:9A9C      ; A nonzero variant also falls back to the Hunter test.
00:9A97   8   8   LDA $1FAF
00:9A9A   8   8   BPL $00:9B00      ; All eight clears, variant 0 and bit 7 of $1FAF clear take the route through $9B13.
00:9A9C   8   8   LDA $1FD6
00:9A9F   8   8   AND $1FD7
00:9AA2   8   8   AND $1FD8
00:9AA5   8   8   BPL $00:9AB4      ; The alternate direct path requires bit 7 in all three Hunter bytes.
00:9AA7   8   8   LDA $1FD6
00:9AAA   8   8   ORA $1FD7
00:9AAD   8   8   ORA $1FD8
00:9AB0   8   8   BIT #$40
00:9AB2   8   8   BNE $00:9AEE      ; At least one bit 6 then selects the call at $9AF3.
00:9AB4   8   8   JSR $EF41
00:9AB7   8   8   STZ $D1           ; If no route qualifies, reset the outer state and phase.
00:9AB9   8   8   STZ $D2
00:9ABB   8   8   RTS
```

### 00:9AE6

Queue the two-clear prelude.

```asm
; Source    M   X   Instruction       Interpretation
00:9AE6   8   8   JSR $9ABC         ; The $9AE1 branch reaches this call to the 05/5 initializer.
00:9AE9   8   8   LDA #$0C
00:9AEB   8   8   STA $D3           ; Offset $0C starts the shared camera sequence that can lead to $10.
00:9AED   8   8   RTS
```

### 00:9AF3

Select 03/4 after the Hunter test.

```asm
; Source    M   X   Instruction       Interpretation
00:9AF3   8   8   JSR $A219         ; Call the common 03/4 setup from $9AEE.
00:9AF6   8   8   LDA #$40
00:9AF8   8   8   TSB $1FAF         ; Set bit 6 without clearing other flags.
00:9AFB   8   8   LDA #$1E
00:9AFD   8   8   STA $D3           ; Start the camera sequence at $1E.
00:9AFF   8   8   RTS
```

### 00:9B13

Select 03/4 after all eight clears.

```asm
; Source    M   X   Instruction       Interpretation
00:9B13   8   8   JSR $A219         ; The route through $9B00 also calls the common setup.
00:9B16   8   8   LDA #$E0
00:9B18   8   8   TSB $1FAF         ; Set bits 5 through 7.
00:9B1B   8   8   LDA #$18
00:9B1D   8   8   STA $D3           ; Start the camera sequence at $18.
00:9B1F   8   8   RTS
```

### 00:9B20

Start the sequence that includes 03/5.

```asm
; Source    M   X   Instruction       Interpretation
00:9B20   8   8   LDA #$06
00:9B22   8   8   STA $D1           ; Switch the outer state to 6.
00:9B24   8   8   STZ $D2           ; Clear the phase and the next three substate bytes.
00:9B26   8   8   STZ $D3
00:9B28   8   8   STZ $D4
00:9B2A   8   8   STZ $D5
00:9B2C   8   8   LDA #$01
00:9B2E   8   8   STA $1FB2         ; Set the sequence flag to 1.
00:9B31   8   8   RTS
```

### 00:9B56

Move down toward the saved camera target.

```asm
; Source    M   X   Instruction       Interpretation
00:9B56   8   8   REP #$21          ; Clear carry and widen A.
00:9B58  16   8   LDA $1E60
00:9B5B  16   8   ADC #$0020        ; Add 32 pixels to camera Y.
00:9B5E  16   8   STA $1E60
00:9B61  16   8   CMP $D6
00:9B63  16   8   BEQ $00:9B67      ; Equality still follows the camera update path.
00:9B65  16   8   BPL $00:9B6C      ; A strictly positive difference in the observed range enters the clamp. From 32 to target 288, equality occurs on step eight and clamping on step nine.
00:9B67  16   8   SEP #$20
00:9B69   8   8   JMP $DC50         ; Return through camera processing while waiting.
```

### 00:9B6C

Restore the target and load the selected player record.

```asm
; Source    M   X   Instruction       Interpretation
00:9B6C  16   8   LDA $D6
00:9B6E  16   8   STA $1E60         ; Restore camera Y from the saved word.
00:9B71  16   8   STA $1E7C         ; Restore the paired Y word as well.
00:9B74  16   8   SEP #$20
00:9B76   8   8   PHD
00:9B77   8   8   PEA $09D8
00:9B7A   8   8   PLD               ; Set D to the player base $09D8.
00:9B7B   8   8   JSL $00E65B       ; Copy the current point into player fields. For 03/4 these include (1344,288), guard 8 and +$69 equal to $40.
00:9B7F   8   8   PLD               ; Restore the scene direct page.
00:9B80   8   8   REP #$20
00:9B82  16   8   STZ $1E80
00:9B85  16   8   LDA #$00E0
00:9B88  16   8   STA $1E82
00:9B8B  16   8   STZ $1E84
00:9B8E  16   8   STA $1E86
00:9B91  16   8   SEP #$20
00:9B93   8   8   INC $D3           ; Advance the byte offset by two across both increments.
00:9B95   8   8   INC $D3
00:9B97   8   8   JMP $8641
```

### 00:9B9A

Advance to the completion phase.

```asm
; Source    M   X   Instruction       Interpretation
00:9B9A   8   8   LDA $B4
00:9B9C   8   8   AND #$0F
00:9B9E   8   8   CMP #$0F
00:9BA0   8   8   BNE $00:9BA6      ; Wait for the low nibble of $B4 to reach $F.
00:9BA2   8   8   INC $D3           ; Advance by two. The 05/5 prelude reaches $10 from $0E.
00:9BA4   8   8   INC $D3
00:9BA6   8   8   LDA #$01
00:9BA8   8   8   STA $1F45
00:9BAB   8   8   STA $1F4F
00:9BAE   8   8   JSR $CE73         ; Run the shared update even on the transition.
00:9BB1   8   8   JMP $D25A
```

### 00:9BB4

Chain the prelude to the third 03/4 route.

```asm
; Source    M   X   Instruction       Interpretation
00:9BB4   8   8   INC $09CC
00:9BB7   8   8   JSR $E52E
00:9BBA   8   8   LDA #$01
00:9BBC   8   8   STA $1F45
00:9BBF   8   8   STA $1F4F
00:9BC2   8   8   JSR $CE73         ; Run the actor update before checking the completion byte.
00:9BC5   8   8   JSR $D25A
00:9BC8   8   8   LDA $1F36
00:9BCB   8   8   BPL $00:9C0A      ; A clear sign bit returns at $9C0A.
00:9BCD   8   8   LDY #$02
00:9BCF   8   8   JSR $84EF
00:9BD2   8   8   JSR $8619
00:9BD5   8   8   STZ $09D1
00:9BD8   8   8   LDA $D3
00:9BDA   8   8   CMP #$10
00:9BDC   8   8   BEQ $00:9BE9      ; Only nested phase $10 chains to the inline 03/4 initializer.
00:9BDE   8   8   JSR $A1CC
00:9BE1   8   8   JSR $EF41
00:9BE4   8   8   STZ $D1           ; Other completed phases reset the outer state.
00:9BE6   8   8   STZ $D2
00:9BE8   8   8   RTS
```

### 00:9BE9

Advance from the prelude.

```asm
; Source    M   X   Instruction       Interpretation
00:9BE9   8   8   LDA #$12
00:9BEB   8   8   STA $D3           ; Set $12 before the intervening request and the stage selection at $9BF2.
```

### 00:9BF2

Write 03/4 inline.

```asm
; Source    M   X   Instruction       Interpretation
00:9BF2   8   8   LDA #$03
00:9BF4   8   8   STA $1FAD         ; Set stage 3.
00:9BF7   8   8   LDA #$04
00:9BF9   8   8   STA $1FB4         ; Write index 4 directly after the phase-$10 completion.
00:9BFC   8   8   JSR $A1CC         ; Run shared setup after storing the pair.
00:9BFF   8   8   LDY #$0A
00:9C01   8   8   JSR $AFB6         ; Pass Y=$0A to the list service.
00:9C04   8   8   JSR $815F
00:9C07   8   8   JMP $A1F0         ; Use the camera-offset loader.
```

### 00:9C0A

Return while completion is pending.

```asm
; Source    M   X   Instruction       Interpretation
00:9C0A   8   8   RTS               ; The scene remains selected.
```

### 00:9D16

Bridge outer state 6 to the second sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:9D16   8   8   JMP $A250         ; Dispatch on the next phase at $A250.
```

### 00:9D78

Copy four resource selectors after the relative lookup.

```asm
; Source    M   X   Instruction       Interpretation
00:9D78   8  16   JSR $E690         ; The entry at $9D67 has widened indexes.
00:9D7B   8  16   LDA $A4C5,X       ; Read from $06:A78B or $06:A7AA. The four bytes are 0C 00 06 00 or 0D 00 00 00.
00:9D7E   8  16   STA $1F18         ; Write the first selector to $1F18.
00:9D81   8  16   LDA $A4C6,X
00:9D84   8  16   STA $1F19
00:9D87   8  16   LDA $A4C7,X
00:9D8A   8  16   STA $1F1A         ; The palette selector differs between these records.
00:9D8D   8  16   LDA $A4C8,X
00:9D90   8  16   STA $1F1B
00:9D93   8  16   SEP #$10          ; Restore byte indexes.
```

### 00:9DCC

Recognize stage 3 during loading.

```asm
; Source    M   X   Instruction       Interpretation
00:9DCC   8   8   LDA $1FAD
00:9DCF   8   8   CMP #$03
00:9DD1   8   8   BEQ $00:9DE2      ; Both records take the same branch to $9DE2.
```

### 00:9DE2

Run stage-specific lists.

```asm
; Source    M   X   Instruction       Interpretation
00:9DE2   8   8   LDA #$13
00:9DE4   8   8   STA $C1           ; Write $13 to $C1.
00:9DE6   8   8   LDY #$6A
00:9DE8   8   8   JSR $AFB6         ; Process selector $6A.
00:9DEB   8   8   JSR $815F
00:9DEE   8   8   LDY #$22
00:9DF0   8   8   JSR $AFB6         ; Then process selector $22.
00:9DF3   8   8   JSR $815F
```

### 00:9E66

Reach the shared camera loader.

```asm
; Source    M   X   Instruction       Interpretation
00:9E66   8   8   LDA $1FAD
00:9E69   8   8   ASL A
00:9E6A   8   8   CLC
00:9E6B   8   8   ADC #$60          ; Stage 3 supplies selector $66 after doubling and adding $60.
00:9E6D   8   8   TAY
00:9E6E   8   8   JSL $018011
00:9E72   8   8   LDA $1FB5
00:9E75   8   8   BEQ $00:9E77
00:9E77   8   8   JSR $B83A
00:9E7A   8   8   LDX #$00
00:9E7C   8   8   JSR $87AF
00:9E7F   8   8   JSR $815F
00:9E82   8   8   JSR $E5E2         ; Install the record camera before the caller-specific offset or return.
```

### 00:A106

Read the clear mask from an actor context.

```asm
; Source    M   X   Instruction       Interpretation
00:A106   8   8   PHD
00:A107   8   8   PEA $0000
00:A10A   8   8   PLD               ; Temporarily set D to zero.
00:A10B   8   8   JSR $A110         ; Run the same eight-clear scan as the scene selector.
00:A10E   8   8   PLD               ; Restore the actor direct page.
00:A10F   8   8   RTL
```

### 00:A110

Count eight clears and build a bit mask.

```asm
; Source    M   X   Instruction       Interpretation
00:A110   8   8   STZ $00           ; Reset the mask and adjacent count.
00:A112   8   8   STZ $01
00:A114   8   8   LDX #$0E          ; Start at offset 14 for the last two-byte entry.
00:A116   8   8   ASL $00
00:A118   8   8   BIT $1FBB,X       ; Test bit 6 at $1FC9 down to $1FBB in steps of two.
00:A11B   8   8   BVC $00:A123      ; Skip the newly shifted low bit and count increment when clear.
00:A11D   8   8   LDA #$01
00:A11F   8   8   TSB $00           ; Set the new low bit.
00:A121   8   8   INC $01           ; Count a set flag.
00:A123   8   8   DEX
00:A124   8   8   DEX
00:A125   8   8   BPL $00:A116      ; Repeat down to offset zero inclusive.
00:A127   8   8   LDA $00
00:A129   8   8   CMP #$FF          ; Return A as the mask and Z set if all eight bits are present.
00:A12B   8   8   RTS
```

### 00:A1F0

Offset the camera for the record 4 approach.

```asm
; Source    M   X   Instruction       Interpretation
00:A1F0   8   8   JSR $DB74
00:A1F3   8   8   JSR $9D67         ; Run the standard loader using the pair already written.
00:A1F6   8   8   LDA #$04
00:A1F8   8   8   STA $1F23
00:A1FB   8   8   STA $1F22         ; Both control bytes receive 4.
00:A1FE   8   8   JSR $815F
00:A201   8   8   REP #$20
00:A203  16   8   LDA $1E60
00:A206  16   8   STA $D6           ; Save record 4 camera Y of 288 in the former timer word.
00:A208  16   8   SEC
00:A209  16   8   SBC #$0100
00:A20C  16   8   STA $1E60         ; Subtract 256 to start at 32.
00:A20F  16   8   SEC
00:A210  16   8   SBC #$0020
00:A213  16   8   STA $1E7C         ; Subtract 32 again to set the paired Y word to zero.
00:A216  16   8   SEP #$20
00:A218   8   8   RTS
```

### 00:A219

Shared direct initializer for 03/4.

```asm
; Source    M   X   Instruction       Interpretation
00:A219   8   8   LDA #$03
00:A21B   8   8   STA $1FAD         ; Write stage 3 independently of the preceding stage.
00:A21E   8   8   LDA #$04
00:A220   8   8   STA $1FB4         ; Store checkpoint 4.
00:A223   8   8   JSR $A1CC         ; Call setup with both selectors committed.
00:A226   8   8   LDY #$0A
00:A228   8   8   JSR $AFB6         ; Process list offset $0A.
00:A22B   8   8   JSR $815F
00:A22E   8   8   JMP $A1F0         ; Use the same camera-offset loader as the inline continuation.
```

### 00:A250

Dispatch the later three-part sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:A250   8   8   LDX $D2
00:A252   8   8   JMP ($A255,X)     ; Offset zero begins the first part. Offset two selects the part containing 03/5.
```

### 00:A25B

Dispatch the first part.

```asm
; Source    M   X   Instruction       Interpretation
00:A25B   8   8   LDX $D3
00:A25D   8   8   JMP ($A260,X)     ; The final word hands off to phase two through $A34D.
```

### 00:A2A7

Dispatch the preceding scene substeps.

```asm
; Source    M   X   Instruction       Interpretation
00:A2A7   8   8   LDX $D4
00:A2A9   8   8   JSR ($A2B2,X)     ; Offset $0A selects the final countdown before handoff.
00:A2AC   8   8   JSR $CE73
00:A2AF   8   8   JMP $D25A
```

### 00:A32E

Finish the preceding countdown.

```asm
; Source    M   X   Instruction       Interpretation
00:A32E   8   8   LDA $E0
00:A330   8   8   JSR $A702
00:A333   8   8   LDA $E0
00:A335   8   8   SEC
00:A336   8   8   SBC #$04          ; Subtract four each call.
00:A338   8   8   STA $E0
00:A33A   8   8   CMP #$02
00:A33C   8   8   BNE $00:A34C      ; Wait for exactly 2.
00:A33E   8   8   STZ $00B4
00:A341   8   8   LDA #$FF
00:A343   8   8   STA $1F54         ; Set the common exit flag to $FF.
00:A346   8   8   LDA #$04
00:A348   8   8   STA $D3           ; Choose offset 4, the first part's exit.
00:A34A   8   8   STZ $D4           ; Clear the substep.
00:A34C   8   8   RTS
```

### 00:A34D

Advance to the second part.

```asm
; Source    M   X   Instruction       Interpretation
00:A34D   8   8   LDA #$02
00:A34F   8   8   STA $D2           ; Select phase 2.
00:A351   8   8   STZ $D3           ; Clear $D3 and $D4 so the next turn selects the 03/5 initializer.
00:A353   8   8   STZ $D4
00:A355   8   8   RTS
```

### 00:A356

Dispatch the second part.

```asm
; Source    M   X   Instruction       Interpretation
00:A356   8   8   LDX $D3
00:A358   8   8   JMP ($A35B,X)     ; Offset zero tests whether the stage pair still needs loading.
```

### 00:A361

Load 03/5 once.

```asm
; Source    M   X   Instruction       Interpretation
00:A361   8   8   LDA $D4
00:A363   8   8   BNE $00:A3A1      ; A nonzero $D4 skips loading and enters the actor request route.
00:A365   8   8   JSR $A1CC         ; Run shared setup before changing the stage pair.
00:A368   8   8   LDA #$03
00:A36A   8   8   STA $1FAD         ; Select stage 3.
00:A36D   8   8   LDA #$05
00:A36F   8   8   STA $1FB4         ; Select checkpoint 5.
00:A372   8   8   LDY #$0A
00:A374   8   8   JSR $AFB6         ; Process list offset $0A.
00:A377   8   8   JSR $815F
00:A37A   8   8   LDY #$5C
00:A37C   8   8   JSR $AFB6         ; Process the additional offset $5C.
00:A37F   8   8   JSR $815F
00:A382   8   8   JSR $A6B5         ; Run the standard loader without the camera subtraction used for 03/4.
00:A385   8   8   STZ $1FAE         ; Clear the variant only after loading.
00:A388   8   8   STZ $1F54         ; Clear the exit flag.
00:A38B   8   8   LDY #$0E
00:A38D   8   8   JSL $018011       ; Request selector $0E.
00:A391   8   8   LDY #$AC
00:A393   8   8   JSL $018011       ; Request selector $AC.
00:A397   8   8   LDA #$04
00:A399   8   8   TSB $00A3         ; Set bit 2.
00:A39C   8   8   INC $D4           ; Increment the substep to prevent a second load.
00:A39E   8   8   JMP $815F
```

### 00:A3A1

Request actor $6B/04 on the subsequent visit.

```asm
; Source    M   X   Instruction       Interpretation
00:A3A1   8   8   JSL $15F95A
00:A3A5   8   8   JSL $15F9C7
00:A3A9   8   8   JSL $15F9A0
00:A3AD   8   8   LDA #$04          ; Pass subtype offset 4 to the local allocator.
00:A3AF   8   8   JSR $A6C6         ; Attempt the spawn. No success check follows at this call site.
00:A3B2   8   8   LDA #$02
00:A3B4   8   8   STA $D3           ; Advance to the next scene phase even if allocation failed.
00:A3B6   8   8   STZ $D4           ; Clear both nested substeps.
00:A3B8   8   8   STZ $D5
00:A3BA   8   8   JMP $85F7
```

### 00:A548

Signal the end of the 03/5 phase.

```asm
; Source    M   X   Instruction       Interpretation
00:A548   8   8   LDA #$FF
00:A54A   8   8   STA $1F54         ; Set the exit byte to $FF, observed by the spawned actor.
00:A54D   8   8   LDA #$04
00:A54F   8   8   STA $D2           ; Select the third part of the sequence.
00:A551   8   8   STZ $D3
00:A553   8   8   STZ $D4
00:A555   8   8   RTS
```

### 00:A6B5

Load 03/5 without the 03/4 camera approach.

```asm
; Source    M   X   Instruction       Interpretation
00:A6B5   8   8   JSR $DB74
00:A6B8   8   8   JSR $9D67         ; Use the same stage loader.
00:A6BB   8   8   LDA #$04
00:A6BD   8   8   STA $1F23
00:A6C0   8   8   STA $1F22
00:A6C3   8   8   JMP $815F         ; Return via the common wait, leaving out the subtraction at $A209.
```

### 00:A6C6

Request a large actor slot.

```asm
; Source    M   X   Instruction       Interpretation
00:A6C6   8   8   STA $0000         ; Save the subtype in absolute scratch.
00:A6C9   8   8   JSL $00DAE5       ; The allocator scans $0D18 to below $10D8 with stride $40 and returns with X wide.
```

### 00:A6CD

Initialize the actor only if a slot was returned.

```asm
; Source    M   X   Instruction       Interpretation
00:A6CD   8  16   BNE $00:A6EA      ; Nonzero skips every slot write.
00:A6CF   8  16   INC $0000,X       ; Activate the selected slot.
00:A6D2   8  16   LDA #$6B
00:A6D4   8  16   STA $000A,X       ; Write ID $6B.
00:A6D7   8  16   LDA $0000
00:A6DA   8  16   STA $0B,X         ; Write subtype 4 using direct page zero and 16-bit X.
00:A6DC   8  16   REP #$20
00:A6DE  16  16   LDA $1E5D
00:A6E1  16  16   STA $0005,X       ; Seed X from the current camera.
00:A6E4  16  16   LDA $1E60
00:A6E7  16  16   STA $0008,X       ; Seed Y before the actor applies its own origin.
00:A6EA  16  16   SEP #$30          ; Restore byte widths on both outcomes.
00:A6EC   8   8   RTS
```

### 00:D008

Locate the stage 03 type 1 placement in the ordinary small-slot pass.

```asm
; Source    M   X   Instruction       Interpretation
00:D008   8   8   REP #$20
00:D00A  16   8   LDA #$1818
00:D00D  16   8   TCD               ; Select a slot as the direct page, starting at $1818.
00:D00E  16   8   SEP #$30
00:D010   8   8   LDA $00
00:D012   8   8   BEQ $00:D01F      ; Skip empty slots.
00:D014   8   8   LDA #$80
00:D016   8   8   TRB $0E
00:D018   8   8   LDA $0A
00:D01A   8   8   ASL A
00:D01B   8   8   TAX
00:D01C   8   8   JSR ($F653,X)     ; Double the byte ID for a program-bank word. ID $41 uses $F6D5.
00:D01F   8   8   REP #$21
00:D021  16   8   TDC
00:D022  16   8   ADC #$0020        ; Advance by 32 bytes.
00:D025  16   8   CMP #$1D18
00:D028  16   8   BCC $00:D00D      ; Stop before $1D18.
00:D02A  16   8   SEP #$30
00:D02C   8   8   RTS
```

### 00:D211

Dispatch the allocated actor.

```asm
; Source    M   X   Instruction       Interpretation
00:D211   8   8   REP #$20
00:D213  16   8   LDA $05
00:D215  16   8   STA $22           ; Remember the previous integer origin.
00:D217  16   8   LDA $08
00:D219  16   8   STA $24
00:D21B  16   8   SEP #$20          ; Narrow A for the type byte.
00:D21D   8   8   LDA #$80
00:D21F   8   8   TRB $0E
00:D221   8   8   LDA $0A
00:D223   8   8   ASL A
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; ID $6B uses byte offset $D6 into the bank-zero word list.
```

### 00:E690

Resolve the two additional physical entries.

```asm
; Source    M   X   Instruction       Interpretation
00:E690   8  16   REP #$20
00:E692  16  16   LDA $1FB4         ; Read only the low checkpoint byte after masking.
00:E695  16  16   AND #$00FF
00:E698  16  16   ASL A
00:E699  16  16   STA $0000         ; Store 8 or 10 as the doubled displacement.
00:E69C  16  16   LDA $1FAD
00:E69F  16  16   AND #$00FF
00:E6A2  16  16   ASL A
00:E6A3  16  16   TAX
00:E6A4  16  16   LDA $A4C5,X       ; Stage 3 reads $003C at $06:A4CB, placing the row at $06:A501.
00:E6A7  16  16   CLC
00:E6A8  16  16   ADC $0000         ; The two indices give byte offsets $44 and $46.
00:E6AB  16  16   TAX
00:E6AC  16  16   LDA $A4C5,X       ; Read $02C6 at $06:A509 or $02E5 at $06:A50B. Both are relative to $06:A4C5.
00:E6AF  16  16   TAX               ; Return the relative record offset in X, preserving the 16-bit index.
00:E6B0  16  16   SEP #$20
00:E6B2   8  16   RTS
```

### 00:F81C

Enter the placed $41 actor.

```asm
; Source    M   X   Instruction       Interpretation
00:F81C   8   8   JSL $2AF1C4       ; Type 1 ID $41 jumps through this veneer to the long handler.
00:F820   8   8   RTS
```

### 00:FE68

Enter the $6B actor.

```asm
; Source    M   X   Instruction       Interpretation
00:FE68   8   8   JSL $2FF887       ; The large actor dispatcher calls this long handler.
00:FE6C   8   8   RTS
```

### 2A:F1C4

Route the placed actor's lifetime.

```asm
; Source    M   X   Instruction       Interpretation
2A:F1C4   8   8   LDX $01
2A:F1C6   8   8   JMP ($F1C9,X)     ; Phase 2 uses its own action table.
```

### 2A:F1E7

Run the placed actor's action.

```asm
; Source    M   X   Instruction       Interpretation
2A:F1E7   8   8   LDX $02
2A:F1E9   8   8   JSR ($F1F9,X)     ; Offset zero waits for the player state.
2A:F1EC   8   8   LDA $1F51
2A:F1EF   8   8   BNE $2A:F1F5      ; A nonzero byte suppresses the animation tick.
2A:F1F1   8   8   JSL $08C673
2A:F1F5   8   8   JML $00D859
```

### 2A:F201

Test the player and the same Hunter flags near 03/4.

```asm
; Source    M   X   Instruction       Interpretation
2A:F201   8   8   LDA $09DA
2A:F204   8   8   BNE $2A:F240      ; Wait while player +$02 is nonzero.
2A:F206   8   8   LDA #$02
2A:F208   8   8   STA $02           ; Move to action 2 before the request.
2A:F20A   8   8   JSL $08DCDD
2A:F20E   8   8   JSR $F4E9         ; Read the bitwise intersection of the three Hunter bytes.
2A:F211   8   8   BPL $2A:F223      ; If any bit 7 is absent, take the clear-mask route.
2A:F213   8   8   LDX #$18
2A:F215   8   8   LDA $1FAF
2A:F218   8   8   BIT #$20
2A:F21A   8   8   BNE $2A:F223      ; An already-set bit 5 also chooses the clear-mask route.
2A:F21C   8   8   LDA #$20
2A:F21E   8   8   STA $1FAF         ; Otherwise replace the flag byte with $20, then use selector $18.
2A:F221   8   8   BRA $2A:F23B
```

### 2A:F223

Select the alternative request.

```asm
; Source    M   X   Instruction       Interpretation
2A:F223   8   8   JSL $00A106       ; Recompute the eight-stage mask with D temporarily zero.
2A:F227   8   8   LDA $0000
2A:F22A   8   8   CMP #$FF
2A:F22C   8   8   BNE $2A:F239      ; An incomplete mask branches to selector $13.
2A:F22E   8   8   LDX #$17
2A:F230   8   8   JSR $F4E9
2A:F233   8   8   BPL $2A:F23B      ; With all clears, choose $17 if a Hunter high bit is absent.
2A:F235   8   8   LDX #$37
2A:F237   8   8   BRA $2A:F23B      ; Otherwise keep $37.
```

### 2A:F239

Submit the selected request.

```asm
; Source    M   X   Instruction       Interpretation
2A:F239   8   8   LDX #$13          ; Fallback selector for an incomplete clear mask.
2A:F23B   8   8   TXA
2A:F23C   8   8   JSL $2AF4CE       ; Send the selector. This operation does not select the checkpoint.
2A:F240   8   8   RTS
```

### 2A:F4E9

Intersect the Hunter bytes.

```asm
; Source    M   X   Instruction       Interpretation
2A:F4E9   8   8   LDA $1FD6
2A:F4EC   8   8   AND $1FD7
2A:F4EF   8   8   AND $1FD8         ; N is set exactly when all three bytes have bit 7 set.
2A:F4F2   8   8   RTS
```

### 2F:F887

Dispatch actor $6B by subtype.

```asm
; Source    M   X   Instruction       Interpretation
2F:F887   8   8   LDX $0B
2F:F889   8   8   JMP ($F88C,X)     ; Subtype 4 is already a byte offset into a seven-word table.
```

### 2F:F9FD

Route subtype 4 by lifetime.

```asm
; Source    M   X   Instruction       Interpretation
2F:F9FD   8   8   LDX $01
2F:F9FF   8   8   JMP ($FA02,X)     ; Offsets 0, 2 and 4 select initialization, waiting and retirement.
```

### 2F:FA08

Override the tentative camera origin.

```asm
; Source    M   X   Instruction       Interpretation
2F:FA08   8   8   JSL $00DA22       ; Initialize the actor defaults.
2F:FA0C   8   8   LDA #$01
2F:FA0E   8   8   STA $27
2F:FA10   8   8   STA $26
2F:FA12   8   8   LDA #$04
2F:FA14   8   8   STA $12
2F:FA16   8   8   REP #$20
2F:FA18  16   8   LDA #$07B0
2F:FA1B  16   8   STA $05           ; Write integer X=1968.
2F:FA1D  16   8   LDA #$0369
2F:FA20  16   8   STA $08           ; Write integer Y=873.
2F:FA22  16   8   SEP #$20
2F:FA24   8   8   LDA #$00
2F:FA26   8   8   JSL $08C690       ; Start selector zero.
2F:FA2A   8   8   LDA #$02
2F:FA2C   8   8   STA $01           ; Set phase 2.
2F:FA2E   8   8   RTL
```

### 2F:FA2F

Watch the scene exit byte.

```asm
; Source    M   X   Instruction       Interpretation
2F:FA2F   8   8   LDA $1F54
2F:FA32   8   8   BPL $2F:FA38      ; Keep waiting while bit 7 is clear.
2F:FA34   8   8   LDA #$04
2F:FA36   8   8   STA $01           ; Select retirement for the following turn.
2F:FA38   8   8   JSL $08C673       ; The transition turn still advances and presents.
2F:FA3C   8   8   JML $00D859
```

### 2F:F98D

Retire the scene actor.

```asm
; Source    M   X   Instruction       Interpretation
2F:F98D   8   8   JML $00DB5C       ; Tail-call the common slot release routine.
```

## Sources

- `docs/parity/native-code/x2/x2-checkpoint-loader.md`
- `docs/parity/native-checkpoints/README.md`
- `docs/parity/native-code/x2/x2-fortress-boss.md`
- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `XSharp.LevelSandbox/Assets/Levels/X2/03.xlevel`
- `tools/parity/native_checkpoints.py`

## Open questions

- These are conditional scene loads. No ordinary stage 03 checkpoint marker selects either index. No live completion sequence, runtime XSharp scene parity or alternate campaign state was tested.
- The package places type 1 event $41/00 at (1472,413), inside the 03/4 target viewport, matching the seven bytes at $29:E01D. Its handler uses the same progression bits. Activation on a specific pass and the source of the $1F36 completion signal remain unverified. The record selector itself is in bank $00.
- The 03/5 actor request can fail if the slot pool is full. Its initial world origin differs from the checkpoint player fields. No player teleport for 03/5 is inferred solely from those fields. The substeps before and after the second scene and the meaning of individual presentation commands are outside this trace.
