# X2 — Stage Select return, confirmation and replay routing

Static X2 USA review, SHA-1 637079014421563283CDED6AEAA0604597B2E33C. The stage-end branch at $00:9AB4 waits for input in an intermediate controller, then resets $D1 and $D2. A zero $1FD2 on first entry bypasses Stage Select for stage zero. After a valid selection the exit alternates two states eight times, then starts the two-tick countdown at 14. The next mode uses the selected stage ID and eight weapon acquisition bits to decide whether to enter a separate presentation sequence. Stages 1 through 8 use masks $04,$20,$02,$80,$40,$01,$10,$08 in stage order. The direct path sets $1FD4 to one. The presentation path temporarily replaces the stage with $0D, then restores the saved ID. Both paths join at $00:972A. Main dispatch uses DP zero and byte A and indexes. Explicit REP/SEP pairs mark word operations. Absolute data tables assume the $06 data bank convention established at $00:803B, while indexed control transfers read words in the program bank.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Bank $07 actor direct page | +$02 | 1 | Even state offset. The late path advances $0A to $0C to $0E. | `07:989D`, `07:9A44`, `07:9A54` |
| Bank $07 actor direct page | +$33 | 1 | Byte timer rearmed at $FF for the last delay. | `07:9A3A`, `07:9A40`, `07:9A58`, `07:9A5B` |
| Low WRAM mirror | $1F36 | 1 | The late bank $07 state publishes 1 here on the same update as the gate write. | `07:9A61` |
| Low WRAM mirror | $1FD2 | 1 | First-pass selector gate. Fresh initialization clears it. A nonzero value admits the selector, including the 1 written by the late actor. | `00:9675`, `07:9A64`, `00:96D1`, `00:96D4` |
| Low WRAM mirror | $00A8 | 2 | Two input bytes in the stage-end wait. The test accepts high byte mask $D0 or low byte mask $C0. | `00:EFE1`, `00:EFE4`, `00:EFE8`, `00:EFEB` |
| Low WRAM mirror | $00D0 | 1 | Outer state table byte offset. Zero initializes progression and two runs the game mode dispatcher. | `00:9631`, `00:9639`, `00:9692` |
| Low WRAM mirror | $00D1 | 1 | Even mode offset. Zero reaches the selector gate, two classifies the stage and four begins stage mode. | `00:9AB7`, `00:96AE`, `00:96DE`, `00:C08C`, `00:C08F`, `00:977E` |
| Low WRAM mirror | $00D2 | 1 | First-pass marker in mode zero. In mode two it selects classification, presentation or setup via offsets 0, 2 or 4. | `00:9AB9`, `00:96BF`, `00:96C3`, `00:96F5`, `00:970F`, `00:9724`, `00:BC58`, `00:9780` |
| Low WRAM mirror | $00D3 | 1 | Presentation phase through the nine $00:B9EF words. The last handler clears it before entering common setup. | `00:C095`, `00:B9DB`, `00:BC34`, `00:BC5B` |
| Low WRAM mirror | $1FAD | 1 | Selected stage ID. Presentation temporarily uses $0D. The restored ID supplies the later request offset. | `00:96D6`, `00:9703`, `00:BA4E`, `00:BA5A`, `00:BC53`, `00:9761` |
| Low WRAM mirror | $1FD5 | 1 | Saved grid byte offset from the current nine-byte cursor record. Distinct from the selected stage. | `00:9659`, `00:BFD3` |
| Low WRAM mirror | $1FD4 | 1 | Bypass indicator. Initialized to zero and set to one on the direct stage path. A later nonzero test skips $00:A7AC. Other paths can also write this byte. | `00:9700`, `00:970A`, `00:9A5C`, `00:9A5F` |
| Low WRAM mirror | $1FB2 | 1 | A nonzero byte selects the checkpoint override during common stage setup. | `00:9656`, `00:976F`, `00:9772` |
| Low WRAM mirror | $1FB4 | 1 | Checkpoint index assigned zero or three at the stage handoff. | `00:976C`, `00:9776` |
| Low WRAM mirror | $1FBA + 2*i | 2 | Eleven little-endian records at indexes 0 through 10. Ownership is high-byte bit 6. Restore writes $DC00 to owned words except index 8. Only indexes 0 through 7 participate in the selection mask. | `00:9FDF`, `00:9FED`, `00:9FF4`, `00:9FF9`, `00:A118` |
| Low WRAM mirror | $0000 | 1 | Packed ownership mask, bit i from bit 6 at $1FBB + 2*i for i from zero through seven. | `00:A110`, `00:A116`, `00:A11F`, `00:A127` |
| Low WRAM mirror | $0001 | 1 | Count of acquired slots in the same eight-record scan, range zero through eight. | `00:A112`, `00:A121` |
| ROM bank $06 | $884A + stage | 1 | Thirteen gate bytes at indexes 0 through 12. Zero and 9 through 12 are zero, 1 through 8 are one. The caller separately bypasses stage zero. | `00:9703`, `00:9712`, `00:9715` |
| ROM bank $06 | $8857 + stage | 1 | Nine bytes including unused index zero. Stage IDs 1 through 8 map to one-based weapon slots 3, 6, 2, 8, 7, 1, 5 and 4. This path has no separate variant comparison or explicit bounds check. | `00:971A`, `00:971D`, `00:9720` |
| Selector DP $1E58 | +$00 | 1 | Active marker of the intermediate controller. Teardown clears it before returning to the outer mode. | `00:EF7D`, `00:EF4E`, `00:F00A` |
| Selector DP $1E58 | +$01 | 1 | Intermediate phase offsets 0, 2, 4 and 6. Cleared before reuse by Stage Select, which enters $0C after accepting a choice. | `00:EF49`, `00:EF87`, `00:EFDE`, `00:EFF1`, `00:F00C`, `00:BFCB` |
| Selector DP $1E58 | +$02 | 1 | Exit substate as a byte offset through the four words at $00:BFFD. | `00:BFCD`, `00:BFF8`, `00:C028`, `00:C03A`, `00:C04C`, `00:C05C` |
| Selector DP $1E58 | +$26 | 1 | Delay in countdown dispatches, initialized to two before the alternating states and rearmed at two. | `00:C009`, `00:C05F`, `00:C066` |
| Selector DP $1E58 | +$27 | 1 | Eight pairs of writes. Only the clearing half decrements this byte. | `00:C017`, `00:C046` |
| Selector DP $1E58 | +$28 | 1 | Brightness countdown seeded at 14. The current value is written to $00B4 before decrement. | `00:C00D`, `00:C068`, `00:C06A`, `00:C06E` |
| Low WRAM mirror | $00CB | 3 | Three consecutive bytes set together to $1F then zero on the selector exit. The bank $07 actor also decrements the three bytes in a different context. | `00:C02F`, `00:C032`, `00:C035`, `00:C03D`, `00:C040`, `00:C043`, `07:9A4D` |
| WRAM bank $7F | $CD70 + 2*i | 2 | Eight dynamic address words with i descending from 7 through 0. Each selects two consecutive data-bank words to clear. | `00:C078`, `00:C07C`, `00:C080`, `00:C083` |
| Presentation DP $0D18 | +$33 | 1 | Selected stage backup at absolute address $0D4B. The original ID survives the temporary $0D assignment. | `00:BA51`, `00:BC50`, `00:BC53` |
| Presentation DP $0D18 | +$34 | 1 | Local presentation timer. The final phase starts with 90 and waits for the decrement to zero. | `00:BC22`, `00:BC2A`, `00:BC30`, `00:BC3C` |
| Low WRAM mirror | $1F18 | 1 | Zero-based stage index saved before presentation replaces the active stage. | `00:BA54`, `00:BA55` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:98B0` | `3A 9A` | `07` | `07:9A3A` | `07:989F` | Step $0A waits on the actor timer. |
| `07:98B2` | `47 9A` | `07` | `07:9A47` | `07:989F` | Step $0C counts down three shared bytes. |
| `07:98B4` | `5B 9A` | `07` | `07:9A5B` | `07:989F` | Step $0E publishes the stage-end and selector gates. |
| `00:9AB5` | `41 EF` | `00` | `00:EF41` | `00:9AB4` | Blocking controller on this return path. |
| `00:EF72` | `7A EF` | `00` | `00:EF7A` | `00:EF4B` | Phase zero starts the controller. |
| `00:EF74` | `D0 EF` | `00` | `00:EFD0` | `00:EF4B` | Phase two prepares the input wait. |
| `00:EF76` | `E1 EF` | `00` | `00:EFE1` | `00:EF4B` | Phase four tests the input masks. |
| `00:EF78` | `F4 EF` | `00` | `00:EFF4` | `00:EF4B` | Phase six clears the shared local state. |
| `00:9643` | `47 96` | `00` | `00:9647` | `00:963B` | Outer offset zero initializes progression fields. |
| `00:9645` | `AE 96` | `00` | `00:96AE` | `00:963B` | Outer offset two runs the inner mode table. |
| `00:9689` | `DB 9F` | `00` | `00:9FDB` | `00:9688` | Initialize the contiguous weapon word array. |
| `00:96B3` | `BF 96` | `00` | `00:96BF` | `00:96B0` | Mode zero checks the Stage Select gate. |
| `00:96B5` | `F5 96` | `00` | `00:96F5` | `00:96B0` | Mode two chooses the direct or presentation route. |
| `00:96B7` | `85 97` | `00` | `00:9785` | `00:96B0` | Mode four consumes the prepared stage. |
| `00:96F3` | `69 BC` | `00` | `00:BC69` | `00:96F2` | Use the earlier grid, movement and confirmation controller. |
| `00:BFFD` | `05 C0` | `00` | `00:C005` | `00:BFFA` | Exit initialization. |
| `00:BFFF` | `2D C0` | `00` | `00:C02D` | `00:BFFA` | Write the high setting to the three bytes. |
| `00:C001` | `3D C0` | `00` | `00:C03D` | `00:BFFA` | Clear all three bytes and count completed pairs. |
| `00:C003` | `5F C0` | `00` | `00:C05F` | `00:BFFA` | Final timed countdown and mode handoff. |
| `00:C012` | `07 EA 00` | encoded | `00:EA07` | `00:C011` | Long service call during exit initialization. |
| `00:96FA` | `00 97` | `00` | `00:9700` | `00:96F7` | Classify the current stage and the corresponding acquisition bit. |
| `00:96FC` | `27 97` | `00` | `00:9727` | `00:96F7` | Presentation route for a missing stage weapon. |
| `00:96FE` | `2A 97` | `00` | `00:972A` | `00:96F7` | Common stage preparation. |
| `00:9718` | `10 A1` | `00` | `00:A110` | `00:9717` | Return slot ownership in A and a separate count at DP +$01. |
| `00:9728` | `D6 B9` | `00` | `00:B9D6` | `00:9727` | Bank $00 presentation wrapper. |
| `00:B9EF` | `01 BA` | `00` | `00:BA01` | `00:B9DE` | Presentation entry, including the stage backup. |
| `00:B9FD` | `22 BC` | `00` | `00:BC22` | `00:B9DE` | Penultimate phase prepares the final wait. |
| `00:B9FF` | `3C BC` | `00` | `00:BC3C` | `00:B9DE` | Last phase restores the selected stage and resets nested states. |
| `00:977A` | `E9 9F` | `00` | `00:9FE9` | `00:9779` | Restore acquired records, excluding byte offset $10. |
| `00:978A` | `9A 97` | `00` | `00:979A` | `00:9787` | First stage-mode handler after selection and load setup. |
| `00:9A62` | `AC A7` | `00` | `00:A7AC` | `00:9A61` | Conditional stage-end service. Its internal work is outside this trace. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:989D

Locate three late states that publish a positive stage-end signal.

```asm
; Source    M   X   Instruction       Interpretation
07:989D   8   8   LDX $02           ; Read the actor step as an even byte offset.
07:989F   8   8   JSR ($98A6,X)     ; Index the bank $07 table at $98A6.
07:98A2   8   8   JML $00E26D       ; Continue through the shared tail after the selected step.
```

### 07:9A3A

Wait for the actor countdown to expire.

```asm
; Source    M   X   Instruction       Interpretation
07:9A3A   8   8   DEC $33           ; Decrement local +$33.
07:9A3C   8   8   BNE $07:9A46      ; Stay while nonzero.
07:9A3E   8   8   LDA #$01
07:9A40   8   8   STA $33           ; Reload with one.
07:9A42   8   8   LDA #$0C
07:9A44   8   8   STA $02           ; Enter step $0C.
07:9A46   8   8   RTS
```

### 07:9A47

Use the last shared decrement as the transition condition.

```asm
; Source    M   X   Instruction       Interpretation
07:9A47   8   8   DEC $00CB         ; Decrement $00CB.
07:9A4A   8   8   DEC $00CC         ; Decrement $00CC.
07:9A4D   8   8   DEC $00CD         ; The decrement of $00CD supplies Z.
07:9A50   8   8   BNE $07:9A5A      ; Wait for that last byte alone to reach zero.
07:9A52   8   8   LDA #$0E
07:9A54   8   8   STA $02           ; Enter step $0E.
07:9A56   8   8   LDA #$FF
07:9A58   8   8   STA $33           ; Seed +$33 with $FF, giving 255 decrements before zero if uninterrupted.
07:9A5A   8   8   RTS
```

### 07:9A5B

Publish completion and enable the next selector entry.

```asm
; Source    M   X   Instruction       Interpretation
07:9A5B   8   8   DEC $33           ; Decrement the byte armed at step $0C.
07:9A5D   8   8   BNE $07:9A67      ; Return without either write while nonzero.
07:9A5F   8   8   LDA #$01
07:9A61   8   8   STA $1F36         ; Publish positive stage-end signal 1.
07:9A64   8   8   STA $1FD2         ; Set the separate first-pass gate to 1 in the same call.
07:9A67   8   8   RTS
```

### 00:9AB4

Connect an ordinary end-of-stage branch to mode zero.

```asm
; Source    M   X   Instruction       Interpretation
00:9AB4   8   8   JSR $EF41         ; Call the intermediate controller before changing the outer mode.
00:9AB7   8   8   STZ $D1           ; On return select mode zero.
00:9AB9   8   8   STZ $D2           ; Reset the first-pass byte so the next dispatch checks $1FD2.
00:9ABB   8   8   RTS
```

### 00:EF41

Preserve caller flags and direct page once.

```asm
; Source    M   X   Instruction       Interpretation
00:EF41   8   8   PHP               ; Save status before forcing local widths.
00:EF42   8   8   PHD               ; Preserve the original direct page until the final return.
```

### 00:EF43

Run the intermediate controller until its active byte clears.

```asm
; Source    M   X   Instruction       Interpretation
00:EF43   8   8   SEP #$30          ; Force byte A and indexes on every iteration.
00:EF45   8   8   PEA $1E58
00:EF48   8   8   PLD               ; Use DP $1E58, later reused by Stage Select.
00:EF49   8   8   LDX $01           ; Read the phase at $1E59.
00:EF4B   8   8   JSR ($EF72,X)     ; Dispatch offsets 0, 2, 4 and 6 through bank $00 words.
00:EF4E   8   8   LDA $00           ; Test the active byte at $1E58 after the handler returns.
00:EF50   8   8   BEQ $00:EF65      ; A zero result exits the loop.
00:EF52   8   8   PEA $0000
00:EF55   8   8   PLD               ; Select DP zero for the service calls.
00:EF56   8   8   JSL $00F418       ; Run the active-loop long service.
00:EF5A   8   8   JSR $F4DA         ; Continue the active-loop work.
00:EF5D   8   8   JSR $D25A         ; Run the shared update.
00:EF60   8   8   JSR $815F         ; Call the synchronization routine.
00:EF63   8   8   BRA $00:EF43      ; Reinstall the local DP on the next iteration.
```

### 00:EF65

Complete the exit with the direct page restored.

```asm
; Source    M   X   Instruction       Interpretation
00:EF65   8   8   PEA $0000
00:EF68   8   8   PLD               ; Select DP zero for a final pair of shared calls.
00:EF69   8   8   JSR $D25A         ; Run the shared update.
00:EF6C   8   8   JSR $815F         ; Synchronize once.
00:EF6F   8   8   PLD               ; Restore the saved direct page.
00:EF70   8   8   PLP               ; Restore status from entry, M8/X8 on the reviewed branch.
```

### 00:EF71

Return to the outer stage-end handler.

```asm
; Source    M   X   Instruction       Interpretation
00:EF71   8   8   RTS               ; The caller can now reset the dispatch bytes.
```

### 00:EF7A

Initialize local state and schedule the second phase.

```asm
; Source    M   X   Instruction       Interpretation
00:EF7A   8   8   JSR $DA55         ; Run common initialization.
00:EF7D   8   8   INC $00           ; Increment the local active marker.
00:EF7F   8   8   LDA #$04
00:EF81   8   8   STA $07           ; Seed +$07 with four.
00:EF83   8   8   STA $04           ; Seed +$04 with four.
00:EF85   8   8   LDA #$02
00:EF87   8   8   STA $01           ; Select phase 2.
00:EF89   8   8   LDA #$04
00:EF8B   8   8   STA $1F23         ; Write four to $1F23.
00:EF8E   8   8   STA $1F22         ; Set $1F22 to the same value.
00:EF91   8   8   JSR $F013         ; Prepare stage-end data.
00:EF94   8   8   LDA #$1E
00:EF96   8   8   JSL $008457       ; Call the shared request routine.
00:EF9A   8   8   PHD
00:EF9B   8   8   PEA $0000
00:EF9E   8   8   PLD               ; Temporarily use DP zero.
00:EF9F   8   8   LDY #$7C
00:EFA1   8   8   JSR $AFB6         ; Process the first setup request.
00:EFA4   8   8   JSR $815F         ; Synchronize.
00:EFA7   8   8   LDY #$4A
00:EFA9   8   8   JSR $AFB6         ; Process the second setup request.
00:EFAC   8   8   JSR $815F         ; Synchronize.
00:EFAF   8   8   LDY #$56
00:EFB1   8   8   JSR $AFB6         ; Process the third setup request.
00:EFB4   8   8   JSR $815F         ; Synchronize.
00:EFB7   8   8   LDY #$CE
00:EFB9   8   8   JSL $018011       ; Run the long helper with a byte index.
00:EFBD   8   8   REP #$10          ; Widen indexes only.
00:EFBF   8  16   LDY #$0142
00:EFC2   8  16   LDX #$0040
00:EFC5   8  16   JSL $018000       ; Run the next helper with word indexes.
00:EFC9   8  16   SEP #$10          ; Restore byte indexes.
00:EFCB   8   8   PLD               ; Restore DP $1E58.
00:EFCC   8   8   JSR $F4A4         ; Finish setup.
00:EFCF   8   8   RTS
```

### 00:EFD0

Prepare the input wait.

```asm
; Source    M   X   Instruction       Interpretation
00:EFD0   8   8   PHD
00:EFD1   8   8   PEA $0000
00:EFD4   8   8   PLD               ; Switch temporarily to DP zero.
00:EFD5   8   8   STZ $00B4         ; Clear the brightness shadow.
00:EFD8   8   8   JSR $85F7         ; Run the transition helper.
00:EFDB   8   8   PLD               ; Restore local DP.
00:EFDC   8   8   LDA #$04
00:EFDE   8   8   STA $01           ; Enter phase 4.
00:EFE0   8   8   RTS
```

### 00:EFE1

Test two absolute input bytes before releasing the wait.

```asm
; Source    M   X   Instruction       Interpretation
00:EFE1   8   8   LDA $00A9
00:EFE4   8   8   AND #$D0          ; Accept mask $D0 in $00A9.
00:EFE6   8   8   BNE $00:EFEF      ; A nonzero result skips the second test.
00:EFE8   8   8   LDA $00A8
00:EFEB   8   8   AND #$C0          ; Otherwise accept mask $C0 in $00A8.
00:EFED   8   8   BEQ $00:EFF3      ; If both tests fail, leave the phase unchanged.
00:EFEF   8   8   LDA #$06
00:EFF1   8   8   STA $01           ; Set phase 6. Teardown runs on the next dispatch.
00:EFF3   8   8   RTS
```

### 00:EFF4

Clear the local bytes before returning to the selector gate.

```asm
; Source    M   X   Instruction       Interpretation
00:EFF4   8   8   LDY #$04
00:EFF6   8   8   JSR $84EF         ; Request the transition with Y equal to four.
00:EFF9   8   8   PHD
00:EFFA   8   8   PEA $0000
00:EFFD   8   8   PLD               ; Use DP zero for cleanup.
00:EFFE   8   8   JSR $8619         ; Perform shared cleanup.
00:F001   8   8   LDA #$07
00:F003   8   8   TSB $00A3         ; Set bits zero through two of $00A3.
00:F006   8   8   JSR $815F         ; Synchronize before clearing local state.
00:F009   8   8   PLD               ; Restore DP $1E58.
00:F00A   8   8   STZ $00           ; Zero the active byte tested at $00:EF4E.
00:F00C   8   8   STZ $01           ; Clear $1E59, also used by Stage Select.
00:F00E   8   8   STZ $02           ; Clear $1E5A.
00:F010   8   8   STZ $03           ; Clear $1E5B.
00:F012   8   8   RTS
```

### 00:9631

Distinguish a fresh outer initialization from mode-zero reentry.

```asm
; Source    M   X   Instruction       Interpretation
00:9631   8   8   STZ $D0           ; Reset outer state $D0.
00:9633   8   8   STZ $D1           ; Reset the mode.
00:9635   8   8   STZ $D2           ; Reset mode substate.
00:9637   8   8   STZ $D3           ; Reset the nested state.
00:9639   8   8   LDX $D0           ; Only this load and the following calls repeat.
00:963B   8   8   JSR ($9643,X)     ; Select initialization or the mode dispatcher from two bank $00 words.
00:963E   8   8   JSR $815F         ; Synchronize after the handler.
00:9641   8   8   BRA $00:9639      ; Loop without repeating initial clears.
```

### 00:9647

Start with stage zero and the selector gate closed.

```asm
; Source    M   X   Instruction       Interpretation
00:9647   8   8   STZ $1FAD         ; Clear selected stage.
00:964A   8   8   STZ $1FAE         ; Clear variant.
00:964D   8   8   STZ $1FAF         ; Clear the next progression byte.
00:9650   8   8   STZ $1FB0
00:9653   8   8   STZ $1FB1
00:9656   8   8   STZ $1FB2         ; Clear the alternate checkpoint input.
00:9659   8   8   STZ $1FD5         ; Initialize the saved cursor record offset.
00:965C   8   8   STZ $1FD6         ; Begin clearing three adjacent progression bytes.
00:965F   8   8   STZ $1FD7
00:9662   8   8   STZ $1FD8
00:9665   8   8   STZ $1FD9         ; Clear $1FD9.
00:9668   8   8   LDA #$02
00:966A   8   8   STA $1FB3         ; Initialize the lives byte to two.
00:966D   8   8   LDA #$10
00:966F   8   8   STA $1FD1         ; Initialize $1FD1 to sixteen.
00:9672   8   8   STZ $1FD0         ; Clear equipped parts.
00:9675   8   8   STZ $1FD2         ; Close the first-pass gate.
00:9678   8   8   STZ $1FB5         ; Clear $1FB5.
00:967B   8   8   STZ $1FD3         ; Clear $1FD3.
00:967E   8   8   REP #$20
00:9680  16   8   STZ $1FB6         ; Clear the first pair of bytes at $1FB6.
00:9683  16   8   STZ $1FB8         ; Clear the next pair at $1FB8.
00:9686  16   8   SEP #$20
00:9688   8   8   JSR $9FDB         ; Clear eleven consecutive weapon words.
00:968B   8   8   LDA #$40
00:968D   8   8   STA $1FCF         ; Set bit 6 of the final high byte after that clear.
00:9690   8   8   LDA #$02
00:9692   8   8   STA $D0           ; Set the outer offset to 2.
00:9694   8   8   STZ $D1           ; Start inner mode zero.
00:9696   8   8   STZ $D2           ; Force first-pass setup.
00:9698   8   8   LDX #$00
00:969A   8   8   JSR $87AF         ; Run setup for index zero.
00:969D   8   8   LDX #$01
00:969F   8   8   JSR $87AF         ; Repeat with index one.
00:96A2   8   8   JSR $859D         ; Start shared setup.
00:96A5   8   8   JSR $DA55         ; Continue shared setup.
00:96A8   8   8   JSR $87FC         ; Continue before the final tail transfer.
00:96AB   8   8   JMP $86CD         ; Tail-call the last setup routine.
```

### 00:9FDB

Clear word offsets $14 down through zero.

```asm
; Source    M   X   Instruction       Interpretation
00:9FDB   8   8   REP #$20          ; Use 16-bit A with byte indexes.
00:9FDD  16   8   LDX #$14
00:9FDF  16   8   STZ $1FBA,X       ; Zero one two-byte record.
00:9FE2  16   8   DEX
00:9FE3  16   8   DEX
00:9FE4  16   8   BPL $00:9FDF      ; Repeat until X underflows to $FE.
00:9FE6  16   8   SEP #$20          ; Restore byte A.
00:9FE8   8   8   RTS
```

### 00:96AE

Dispatch the main mode by even byte offset.

```asm
; Source    M   X   Instruction       Interpretation
00:96AE   8   8   LDX $D1           ; Read the mode from DP zero.
00:96B0   8   8   JMP ($96B3,X)     ; Use the six bank $00 words at $96B3. Offsets 0, 2 and 4 are relevant here.
```

### 00:96BF

Check the gate only on the first pass through mode zero.

```asm
; Source    M   X   Instruction       Interpretation
00:96BF   8   8   LDX $D2
00:96C1   8   8   BNE $00:96F2      ; A nonzero substate jumps to the selector without retrying the gate.
00:96C3   8   8   INC $D2           ; Mark the first pass before setup.
00:96C5   8   8   JSR $859D         ; Start the setup sequence.
00:96C8   8   8   JSR $DA55         ; Run the same helper used at the intermediate entry.
00:96CB   8   8   JSR $87FC         ; Continue setup.
00:96CE   8   8   JSR $86CD         ; Finish the sequence before reading the gate.
00:96D1   8   8   LDA $1FD2         ; Read the whole byte set by the delayed bank $07 writer.
00:96D4   8   8   BNE $00:96F2      ; Any nonzero value admits Stage Select.
```

### 00:96D6

Bypass the selector when the gate is closed.

```asm
; Source    M   X   Instruction       Interpretation
00:96D6   8   8   STZ $1FAD         ; Force stage zero.
00:96D9   8   8   STZ $1FD0         ; Clear parts ownership.
00:96DC   8   8   LDA #$02
00:96DE   8   8   STA $D1           ; Go directly to mode 2.
00:96E0   8   8   STZ $D2           ; Start mode 2 at substate zero.
00:96E2   8   8   STZ $D3           ; Clear the presentation phase.
00:96E4   8   8   STZ $D4           ; Clear nested presentation state.
00:96E6   8   8   STZ $D5           ; Clear the following state byte.
00:96E8   8   8   STZ $1E59         ; Reset the selector phase.
00:96EB   8   8   STZ $1E5A         ; Reset the selector substate.
00:96EE   8   8   STZ $1E5B         ; Reset the nested selector state.
00:96F1   8   8   RTS
```

### 00:96F2

Enter Stage Select.

```asm
; Source    M   X   Instruction       Interpretation
00:96F2   8   8   JMP $BC69         ; Transfer to the selector wrapper which installs DP $1E58.
```

### 00:BFC9

Anchor the exit after a valid stage selection.

```asm
; Source    M   X   Instruction       Interpretation
00:BFC9   8   8   LDA #$0C
00:BFCB   8   8   STA $01           ; Enter phase $0C with DP $1E58.
00:BFCD   8   8   STZ $02           ; Begin at exit substate zero.
00:BFCF   8   8   STZ $03           ; Clear the nested state.
00:BFD1   8   8   LDA $29
00:BFD3   8   8   STA $1FD5         ; Preserve the cursor record offset separately from the stage ID.
00:BFD6   8   8   LDA #$1D
00:BFD8   8   8   JSL $008549       ; Issue the request before returning to the selector wrapper.
00:BFDC   8   8   RTS
```

### 00:BFF8

Dispatch the exit after the common map services.

```asm
; Source    M   X   Instruction       Interpretation
00:BFF8   8   8   LDX $02           ; Read the local substate.
00:BFFA   8   8   JMP ($BFFD,X)     ; Use offsets zero, two, four and six in the four bank $00 words.
```

### 00:C005

Initialize the alternating exit states and later countdown.

```asm
; Source    M   X   Instruction       Interpretation
00:C005   8   8   SEP #$30          ; Force M8/X8.
00:C007   8   8   LDA #$02
00:C009   8   8   STA $26           ; Hold the final countdown timer at two.
00:C00B   8   8   LDA #$0E
00:C00D   8   8   STA $28           ; Set the first countdown value to fourteen.
00:C00F   8   8   LDA #$A3
00:C011   8   8   JSL $00EA07       ; Issue a single request before arming the cycle count.
00:C015   8   8   LDA #$08
00:C017   8   8   STA $27           ; Set eight alternating pairs.
00:C019   8   8   LDA #$17
00:C01B   8   8   STA $00C1         ; Set $00C1 to $17.
00:C01E   8   8   STZ $00C9         ; Zero $00C9.
00:C021   8   8   LDA #$3F
00:C023   8   8   STA $00CA         ; Write $3F to $00CA.
00:C026   8   8   LDA #$02
00:C028   8   8   STA $02           ; Choose substate two.
00:C02A   8   8   STZ $03           ; Clear the nested state.
00:C02C   8   8   RTS
```

### 00:C02D

Set three shared bytes to their five-bit maximum.

```asm
; Source    M   X   Instruction       Interpretation
00:C02D   8   8   LDA #$1F
00:C02F   8   8   STA $00CB         ; Write $1F to $00CB.
00:C032   8   8   STA $00CC         ; Repeat for $00CC.
00:C035   8   8   STA $00CD         ; Repeat for $00CD.
00:C038   8   8   LDA #$04
00:C03A   8   8   STA $02           ; Enter the clear half of the cycle.
00:C03C   8   8   RTS
```

### 00:C03D

Clear the three bytes and count one pair.

```asm
; Source    M   X   Instruction       Interpretation
00:C03D   8   8   STZ $00CB         ; Clear $00CB.
00:C040   8   8   STZ $00CC         ; Clear $00CC.
00:C043   8   8   STZ $00CD         ; Clear $00CD.
00:C046   8   8   DEC $27           ; Decrement the pair count only here.
00:C048   8   8   BEQ $00:C04F      ; After the eighth pair enter the final transition.
00:C04A   8   8   LDA #$02
00:C04C   8   8   STA $02           ; Otherwise return to substate two.
00:C04E   8   8   RTS
```

### 00:C04F

Select the two-update countdown after the last pair.

```asm
; Source    M   X   Instruction       Interpretation
00:C04F   8   8   STZ $00C9         ; Clear $00C9.
00:C052   8   8   STZ $00CA         ; Clear $00CA.
00:C055   8   8   LDY #$04
00:C057   8   8   JSR $84EF         ; Call the transition helper with Y equal to four.
00:C05A   8   8   LDA #$06
00:C05C   8   8   STA $02           ; Use the previously seeded timer in substate six.
00:C05E   8   8   RTS
```

### 00:C05F

Throttle the final brightness countdown.

```asm
; Source    M   X   Instruction       Interpretation
00:C05F   8   8   DEC $26           ; Decrement the local delay.
00:C061   8   8   BEQ $00:C064      ; Only zero advances the countdown.
00:C063   8   8   RTS               ; Return on the first tick of each delay.
```

### 00:C064

Publish fourteen through zero with a two-call interval.

```asm
; Source    M   X   Instruction       Interpretation
00:C064   8   8   LDA #$02
00:C066   8   8   STA $26           ; Rearm the delay at two.
00:C068   8   8   LDA $28
00:C06A   8   8   STA $00B4         ; Publish the current value before decrement.
00:C06D   8   8   DEC A
00:C06E   8   8   STA $28           ; Save the decremented value.
00:C070   8   8   BMI $00:C073      ; After publishing zero the decrement produces $FF and starts cleanup. This is the thirtieth substate-six call if uninterrupted.
00:C072   8   8   RTS
```

### 00:C073

Clear pointed records and enter the stage gate.

```asm
; Source    M   X   Instruction       Interpretation
00:C073   8   8   REP #$30          ; Widen both A and indexes.
00:C075  16  16   LDX #$000E
00:C078  16  16   LDA $7FCD70,X     ; Read eight dynamic WRAM address words in descending order.
00:C07C  16  16   TAY
00:C07D  16  16   LDA #$0000
00:C080  16  16   STA $0000,Y       ; Clear the first word through the data bank.
00:C083  16  16   STA $0002,Y       ; Clear the second word of the same record.
00:C086  16  16   DEX
00:C087  16  16   DEX
00:C088  16  16   BPL $00:C078      ; Repeat to byte offset zero.
00:C08A  16  16   SEP #$30          ; Restore byte widths.
00:C08C   8   8   INC $00D1         ; Increment the outer mode byte once.
00:C08F   8   8   INC $00D1         ; The second increment changes mode zero to two.
00:C092   8   8   STZ $00D2         ; Start the mode gate at offset zero.
00:C095   8   8   STZ $00D3         ; Clear the presentation phase.
00:C098   8   8   STZ $00D4         ; Clear nested state.
00:C09B   8   8   STZ $00D5         ; Clear the next state byte.
00:C09E   8   8   LDA #$51
00:C0A0   8   8   STA $2107         ; Restore the BG1 screen configuration byte.
00:C0A3   8   8   RTS
```

### 00:96F5

Choose the replay gate, presentation or stage setup.

```asm
; Source    M   X   Instruction       Interpretation
00:96F5   8   8   LDX $D2           ; Read the mode-two substate through DP zero.
00:96F7   8   8   JMP ($96FA,X)     ; Dispatch offsets 0, 2 and 4 in bank $00.
```

### 00:9700

Handle the intro and the common bypass result.

```asm
; Source    M   X   Instruction       Interpretation
00:9700   8   8   STZ $1FD4         ; Default the bypass flag to zero.
00:9703   8   8   LDX $1FAD         ; Load the selected stage as a byte index.
00:9706   8   8   BNE $00:9712      ; Only a nonzero stage consults the eligibility table.
00:9708   8   8   LDA #$01
00:970A   8   8   STA $1FD4         ; Store one for stage zero, an ineligible table entry or an acquired weapon.
00:970D   8   8   LDA #$04
00:970F   8   8   STA $D2           ; Substate four skips the presentation sequence.
00:9711   8   8   RTS
```

### 00:9712

Compare the selected stage mask to acquired weapon slots.

```asm
; Source    M   X   Instruction       Interpretation
00:9712   8   8   LDA $884A,X       ; With DBR $06, the gate is one at stages 1 through 8 and zero at 9 through 12.
00:9715   8   8   BEQ $00:9708      ; A zero entry bypasses the mask table entirely.
00:9717   8   8   JSR $A110         ; Build the eight-bit acquisition mask and count.
00:971A   8   8   LDX $1FAD         ; Reload the stage because the mask routine consumes X.
00:971D   8   8   AND $8857,X       ; AND the acquisition byte with the stage-specific mask at $06:8857 + X.
00:9720   8   8   BNE $00:9708      ; An owned slot selects the bypass, irrespective of remaining energy.
00:9722   8   8   LDA #$02
00:9724   8   8   STA $D2           ; A missing slot selects substate two and leaves $1FD4 zero.
00:9726   8   8   RTS
```

### 00:A110

Pack eight high-byte acquisition flags into a bit mask.

```asm
; Source    M   X   Instruction       Interpretation
00:A110   8   8   STZ $00           ; Clear the packed mask.
00:A112   8   8   STZ $01           ; Clear its population count.
00:A114   8   8   LDX #$0E          ; Start at the last of eight records, with a two-byte stride.
00:A116   8   8   ASL $00           ; Shift earlier results left before adding the next low bit.
00:A118   8   8   BIT $1FBB,X       ; BIT reads bit 6 into V from $1FC9, $1FC7, down to $1FBB.
00:A11B   8   8   BVC $00:A123      ; Skip the low bit and count when this slot is unowned.
00:A11D   8   8   LDA #$01
00:A11F   8   8   TSB $00           ; Set bit zero of the growing mask.
00:A121   8   8   INC $01           ; Count an acquired slot.
00:A123   8   8   DEX
00:A124   8   8   DEX
00:A125   8   8   BPL $00:A116      ; Repeat through offset zero. The first slot ends in bit zero.
00:A127   8   8   LDA $00           ; Return the complete mask in A.
00:A129   8   8   CMP #$FF          ; Set Z for all eight. The stage gate uses the mask itself.
00:A12B   8   8   RTS
```

### 00:9727

Transfer to the presentation controller.

```asm
; Source    M   X   Instruction       Interpretation
00:9727   8   8   JMP $B9D6         ; The presentation wrapper returns through the outer dispatch.
```

### 00:B9D6

Dispatch a temporary controller using DP $0D18.

```asm
; Source    M   X   Instruction       Interpretation
00:B9D6   8   8   PHD
00:B9D7   8   8   PEA $0D18
00:B9DA   8   8   PLD               ; Install the temporary direct page.
00:B9DB   8   8   LDX $00D3         ; Index the phase from the absolute outer state $00D3.
00:B9DE   8   8   JSR ($B9EF,X)     ; Nine program-bank words cover even offsets zero through $10.
00:B9E1   8   8   PLD               ; Restore the direct page before common services.
00:B9E2   8   8   JSR $D1C1         ; Run the first shared service.
00:B9E5   8   8   JSR $D008         ; Run the next shared service.
00:B9E8   8   8   PEA $0000
00:B9EB   8   8   PLD               ; Leave DP zero.
00:B9EC   8   8   JMP $D25A         ; Tail-transfer after each phase.
```

### 00:BA01

Prepare the temporary controller before replacing the stage ID.

```asm
; Source    M   X   Instruction       Interpretation
00:BA01   8   8   JSR $DA55         ; Run setup before changing the local status.
00:BA04   8   8   INC $00           ; Increment local +$00 at $0D18.
00:BA06   8   8   INC $0D58         ; Increment the adjacent absolute record at $0D58.
00:BA09   8   8   PHD
00:BA0A   8   8   PEA $0000
00:BA0D   8   8   PLD               ; Switch temporarily to DP zero.
00:BA0E   8   8   LDA #$04
00:BA10   8   8   STA $1F22         ; Write four to $1F22.
00:BA13   8   8   STA $1F23         ; Write four to $1F23.
00:BA16   8   8   STA $1F21         ; Write four to $1F21.
00:BA19   8   8   STA $09FF         ; Write four to $09FF.
00:BA1C   8   8   LDX #$02
00:BA1E   8   8   LDA $00CB,X
00:BA21   8   8   STA $7FCD90,X     ; Save three shared bytes in $7F:CD90 through $7F:CD92.
00:BA25   8   8   DEX
00:BA26   8   8   BPL $00:BA1E      ; Process indexes two through zero.
00:BA28   8   8   JSR $86CD         ; Call common setup.
00:BA2B   8   8   JSR $87FC         ; Continue common setup.
00:BA2E   8   8   LDY #$34
00:BA30   8   8   JSR $AFB6         ; Submit setup request one.
00:BA33   8   8   JSR $815F         ; Synchronize.
00:BA36   8   8   LDY #$36
00:BA38   8   8   JSR $AFB6         ; Submit setup request two.
00:BA3B   8   8   JSR $815F         ; Synchronize.
00:BA3E   8   8   LDY #$38
00:BA40   8   8   JSR $AFB6         ; Submit setup request three.
00:BA43   8   8   JSR $815F         ; Synchronize.
00:BA46   8   8   LDY #$20
00:BA48   8   8   JSR $AFB6         ; Submit setup request four.
00:BA4B   8   8   JSR $815F         ; Synchronize before sampling the original stage.
```

### 00:BA4E

Preserve the selected stage before loading the temporary one.

```asm
; Source    M   X   Instruction       Interpretation
00:BA4E   8   8   LDA $1FAD         ; Read the original stage ID, here in the range 1 through 8.
00:BA51   8   8   STA $0D4B         ; Save the ID at $0D4B, also +$33 under DP $0D18.
00:BA54   8   8   DEC A
00:BA55   8   8   STA $1F18         ; Save stage minus one in $1F18.
00:BA58   8   8   LDA #$0D
00:BA5A   8   8   STA $1FAD         ; Replace the active stage ID with $0D during this sequence.
00:BA5D   8   8   JSR $AD1C         ; Call the setup routine with the temporary ID in place.
```

### 00:BC22

Wait for the penultimate counter to become negative.

```asm
; Source    M   X   Instruction       Interpretation
00:BC22   8   8   LDA $34
00:BC24   8   8   BMI $00:BC2E      ; A set sign bit enters the final delay setup.
00:BC26   8   8   JSL $018139       ; Call the step helper while the sign bit remains clear.
00:BC2A   8   8   DEC $34           ; Decrement the local counter.
00:BC2C   8   8   BRA $00:BC37      ; Join the common per-step tail.
```

### 00:BC2E

Arm the last presentation wait.

```asm
; Source    M   X   Instruction       Interpretation
00:BC2E   8   8   LDA #$5A
00:BC30   8   8   STA $34           ; Set the countdown to 90.
00:BC32   8   8   LDA #$10
00:BC34   8   8   STA $00D3         ; Select the last phase, offset $10.
00:BC37   8   8   JSL $00D859       ; Run the common step tail.
00:BC3B   8   8   RTS
```

### 00:BC3C

Restore the selected stage on expiration.

```asm
; Source    M   X   Instruction       Interpretation
00:BC3C   8   8   DEC $34           ; Decrement the local 90-step countdown.
00:BC3E   8   8   BNE $00:BC64      ; Until zero run just the common tail.
00:BC40   8   8   LDY #$04
00:BC42   8   8   JSR $84EF         ; Request the transition at Y equal to four.
00:BC45   8   8   PEA $0000
00:BC48   8   8   PLD               ; Use DP zero for cleanup.
00:BC49   8   8   JSR $8619         ; Call cleanup.
00:BC4C   8   8   PEA $0D18
00:BC4F   8   8   PLD               ; Restore DP $0D18.
00:BC50   8   8   LDA $0D4B         ; Recover the original stage from $0D4B.
00:BC53   8   8   STA $1FAD         ; Replace the temporary $0D before stage setup.
00:BC56   8   8   LDA #$04
00:BC58   8   8   STA $00D2         ; Select substate four, the same destination as the bypass.
00:BC5B   8   8   STZ $00D3         ; Clear the presentation phase.
00:BC5E   8   8   STZ $00D4         ; Clear nested state.
00:BC61   8   8   STZ $00D5         ; Clear the following state byte.
00:BC64   8   8   JSL $00D859       ; Call the common tail even on the final update.
00:BC68   8   8   RTS
```

### 00:972A

Prepare the selected stage, checkpoint and owned weapon records.

```asm
; Source    M   X   Instruction       Interpretation
00:972A   8   8   LDA #$09
00:972C   8   8   STA $00CF         ; Set $00CF to nine.
00:972F   8   8   LDA #$01
00:9731   8   8   STA $7EFFC6       ; Set the long-addressed flag $7E:FFC6.
00:9735   8   8   LDX #$00
00:9737   8   8   JSR $87AF         ; Run setup for index zero.
00:973A   8   8   LDX #$01
00:973C   8   8   JSR $87AF         ; Repeat for index one.
00:973F   8   8   JSR $859D         ; Begin shared setup.
00:9742   8   8   JSR $DA55         ; Continue shared setup.
00:9745   8   8   JSR $87FC         ; Continue the sequence.
00:9748   8   8   JSR $86CD         ; Finish common initialization.
00:974B   8   8   LDY #$12
00:974D   8   8   JSL $018011       ; Run the long setup helper.
00:9751   8   8   JSR $815F         ; Synchronize.
00:9754   8   8   LDX #$01
00:9756   8   8   JSR $87AF         ; Repeat setup for index one.
00:9759   8   8   LDY #$20
00:975B   8   8   JSR $AFB6         ; Submit the common request.
00:975E   8   8   JSR $815F         ; Synchronize before the stage request.
00:9761   8   8   LDA $1FAD         ; Read the actual selected stage after either path.
00:9764   8   8   ASL A
00:9765   8   8   CLC
00:9766   8   8   ADC #$04          ; Compute the even request offset 2 * stage + 4.
00:9768   8   8   TAY
00:9769   8   8   JSR $AFB6         ; Submit that request through Y.
00:976C   8   8   STZ $1FB4         ; Set checkpoint zero by default.
00:976F   8   8   LDA $1FB2
00:9772   8   8   BEQ $00:9779      ; A zero $1FB2 keeps the default.
00:9774   8   8   LDA #$03
00:9776   8   8   STA $1FB4         ; A nonzero $1FB2 selects checkpoint three.
00:9779   8   8   JSR $9FE9         ; Reset eligible acquired weapon records.
00:977C   8   8   LDA #$04
00:977E   8   8   STA $D1           ; Publish mode four.
00:9780   8   8   STZ $D2           ; Start its first substate.
00:9782   8   8   STZ $D3           ; Clear the nested phase.
00:9784   8   8   RTS
```

### 00:9FE9

Restore selected weapon words without changing unowned entries.

```asm
; Source    M   X   Instruction       Interpretation
00:9FE9   8   8   REP #$20          ; Use 16-bit A with byte indexes.
00:9FEB  16   8   LDX #$14          ; Start at offset $14 as in the fresh initialization loop.
00:9FED  16   8   BIT $1FBA,X       ; With M16, BIT places bit 14 of the word into V. This is bit 6 of the high byte.
00:9FF0  16   8   BVC $00:9FFC      ; Leave an unowned word untouched.
00:9FF2  16   8   CPX #$10
00:9FF4  16   8   BEQ $00:9FFC      ; Skip offset $10 even when bit 14 is set.
00:9FF6  16   8   LDA #$DC00
00:9FF9  16   8   STA $1FBA,X       ; Replace eligible words with the complete constant $DC00.
00:9FFC  16   8   DEX
00:9FFD  16   8   DEX
00:9FFE  16   8   BPL $00:9FED      ; Repeat by two bytes down to zero.
00:A000  16   8   SEP #$20          ; Return to M8.
00:A002   8   8   RTS
```

### 00:9785

Enter the stage mode table.

```asm
; Source    M   X   Instruction       Interpretation
00:9785   8   8   LDX $D2           ; The preceding handoff leaves $D2 zero.
00:9787   8   8   JMP ($978A,X)     ; Read the first of eight bank $00 handler words.
```

### 00:9A5C

Observe an additional consumer of the bypass flag.

```asm
; Source    M   X   Instruction       Interpretation
00:9A5C   8   8   LDA $1FD4         ; Read $1FD4 during stage-end processing.
00:9A5F   8   8   BNE $00:9A64      ; A nonzero value skips only the first call shown.
00:9A61   8   8   JSR $A7AC         ; Invoke $A7AC when the flag is still zero.
00:9A64   8   8   JSR $A1CC         ; Both paths reach the shared $A1CC call.
```

## Sources

- `docs/parity/native-code/x2/x2-stage-select.md`
- `docs/parity/native-code/x2/x2-weapon-slots.md`
- `docs/native-pause-menus.md`
- `docs/x2-runtime-research.md`
- `MegaEDXCore/Research/mmx2-usa-runtime.json`

## Open questions

- The ordinary $00:9AB4 return branch is one path among several. The bank $07 countdown proves a producer for the selection gate. Its actor identity, room trigger and timing remain unverified.
- The earlier cursor review covers marker motion and input priority. Here the choice path begins after a valid stage ID was committed. The stage-end loop reads $00A8/$00A9, while the map confirmation path reads $00AD. Physical button mapping, edge behavior, visible flash timing and lengths in rendered frames require captures.
- Presentation setup and final restoration are traced at state boundaries. Intermediate presentation handlers, transfers and the content of the resources are outside this review. No visible scene or duration is inferred from the temporary stage ID.
- The campaign exit callback described in docs/native-pause-menus.md is a host routing hook. No dynamic comparison with XSharp or proof of a complete native campaign flow was performed.
