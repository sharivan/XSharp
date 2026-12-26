# X3 — Capsule reward overlay and four-part Hyper Chip sequence

X3 USA type three has no static $4E event among the 1,637 placement tuples. The nine $4D capsule body placements in stages one through eight and ten can lead to a dynamic $4E allocation. Incoming calls one through five request and wait, six samples player X and Y minus 64, and seven starts the animation. Outgoing starts on call two. Hyper Chip advances through four parts using selector two after the first and never requests the outgoing child here. Ownership is merged at every eligible bit-six marker. The three fixed base-part records also receive repeated status increments. Program bank $80 mirrors $00, while ordinary table loads use data bank $06.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Overlay direct page | +$01 | 1 | Main mode at even offsets. Zero loads, two presents, four removes. The parent also polls this byte. | `05:C6C7`, `05:C6FA`, `05:C792`, `13:C365` |
| Overlay direct page | +$02 | 1 | Even loading offset repurposed as a one-shot startup latch after initialization. | `05:C6D2`, `05:C6E5`, `05:C6F3`, `05:C6FC`, `05:C74F`, `05:C753` |
| Overlay direct page | +$03 | 1 | Direction zero for incoming and one for outgoing. Also the initial animation selector. | `13:C507`, `05:C6DD`, `05:C755`, `05:C75F` |
| Overlay direct page | +$0A | 1 | Type-three object identifier $4E, allocated by the capsule controller. | `13:C501`, `80:DD20` |
| Overlay direct page | +$0B | 1 | Full ID zero through eight for ownership. Its low two bits choose the first part. | `13:C513`, `05:C708`, `05:C76E`, `05:C7C0`, `05:C81B`, `05:C82E` |
| Overlay direct page | +$0F | 1 | Post-advance flags. Bit seven ends a part. Bit six requests the reward, except during the switch to another Hyper Chip part. | `05:C76A`, `05:C794` |
| Overlay direct page | +$16 | 1 | Part directory chosen by the initial index and later Hyper Chip transitions. | `05:C711`, `05:C782` |
| Overlay direct page | +$34 | 1 | Four-update countdown used only on incoming. | `05:C6E3`, `05:C6EF` |
| Overlay direct page | +$35 | 1 | Saved attributes restored to +$11 on every active call. | `05:C72A`, `05:C744`, `05:C746` |
| Overlay direct page | +$36 | 1 | Completed Hyper Chip parts. Values one through three start the next part. Four ends the sequence. | `05:C732`, `05:C774`, `05:C776` |
| WRAM $7F | $CFFC | 2 | Slot address polled during recession. Written only on successful allocation. | `13:C519`, `13:C359` |
| ROM data bank $06 | $CCFA | 15 | Stage-indexed reward IDs. Stages one through eight map to 4, 3, 5, 7, 2, 6, 0 and 1. Stage ten maps to 8. | `13:C3B1`, `13:C510` |
| ROM data bank $06 | $CDDB | 8 | Four pairs of directory and lookup index. Only the first byte is reread between Hyper Chip parts. | `05:C70E`, `05:C717`, `05:C77F` |
| ROM data bank $06 | $BBFD | 9 | Masks for reward IDs zero through seven are successive powers of two. ID eight uses $F0. | `05:C81D`, `05:C830` |
| Low WRAM | $1FD1 | 1 | Low nibble owns the four ordinary parts. | `05:C820` |
| Low WRAM | $1FD7 | 1 | High nibble owns the four enhancement chips. | `05:C833` |
| Low WRAM | $0AE8 | 96 | Three fixed 32-byte records for arms, body and legs. Each handler increments status, clears offsets one and ten, sets eleven to 0, 1 or 2 and writes $5D at offset sixteen. | `05:C7E0`, `05:C7E3`, `05:C7E6`, `05:C7E9`, `05:C7EE`, `05:C7F3`, `05:C808` |
| Low WRAM | $1FCC | 1 | Resource high byte set to $FF on arm-chip or Hyper Chip requests. | `05:C826` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FACB` | `8D FC` | `80` | `80:FC8D` | `80:DD24` | Actor $4E selects the reward overlay bridge. |
| `80:FC8E` | `C7 C6 05` | encoded | `05:C6C7` | `80:FC8D` | Reward overlay entry. |
| `05:C6CC` | `D2 C6` | `05` | `05:C6D2` | `05:C6C9` | Prepare the overlay. |
| `05:C6CE` | `44 C7` | `05` | `05:C744` | `05:C6C9` | Advance or start the overlay. |
| `05:C6D0` | `A2 C7` | `05` | `05:C7A2` | `05:C6C9` | Retire the overlay. |
| `05:C6D7` | `DD C6` | `05` | `05:C6DD` | `05:C6D4` | Choose whether to request a load. |
| `05:C6D9` | `EF C6` | `05` | `05:C6EF` | `05:C6D4` | Count four update calls. |
| `05:C6DB` | `F8 C6` | `05` | `05:C6F8` | `05:C6D4` | Initialize placement and flags. |
| `05:C7C7` | `D9 C7` | `05` | `05:C7D9` | `05:C7C4` | Helmet. |
| `05:C7C9` | `E0 C7` | `05` | `05:C7E0` | `05:C7C4` | Arms. |
| `05:C7CB` | `F3 C7` | `05` | `05:C7F3` | `05:C7C4` | Body. |
| `05:C7CD` | `08 C8` | `05` | `05:C808` | `05:C7C4` | Legs. |
| `05:C7CF` | `2E C8` | `05` | `05:C82E` | `05:C7C4` | Helmet chip. |
| `05:C7D1` | `24 C8` | `05` | `05:C824` | `05:C7C4` | Arm chip plus resource update. |
| `05:C7D3` | `2E C8` | `05` | `05:C82E` | `05:C7C4` | Body chip. |
| `05:C7D5` | `2E C8` | `05` | `05:C82E` | `05:C7C4` | Leg chip. |
| `05:C7D7` | `24 C8` | `05` | `05:C824` | `05:C7C4` | Hyper Chip plus resource update. |
| `05:C6EC` | `AC C7` | `05` | `05:C7AC` | `05:C6EB` | Request the first part. |
| `05:C749` | `4F C7` | `05` | `05:C74F` | `05:C748` | Run the active handler. |
| `05:C786` | `AC C7` | `05` | `05:C7AC` | `05:C785` | Request the next Hyper Chip part. |
| `05:C79F` | `C0 C7` | `05` | `05:C7C0` | `05:C79E` | Apply the marked reward. |
| `05:C72F` | `5B 80 01` | encoded | `01:805B` | `05:C72E` | Issue the initialization request. |
| `05:C762` | `67 B9 04` | encoded | `04:B967` | `05:C761` | Start the initial animation. |
| `05:C767` | `4A B9 04` | encoded | `04:B94A` | `05:C766` | Advance before reading marker bits. |
| `05:C78B` | `67 B9 04` | encoded | `04:B967` | `05:C78A` | Restart with selector two. |
| `05:C7A9` | `28 D9 02` | encoded | `02:D928` | `05:C7A8` | Clear the overlay slot. |
| `05:C7BB` | `FF B4 00` | encoded | `00:B4FF` | `05:C7BA` | Consume the request with direct page zero. |
| `13:C26A` | `30 C3` | `13` | `13:C330` | `13:C263` | Charge, with one incoming request. |
| `13:C26C` | `52 C3` | `13` | `13:C352` | `13:C263` | Recede while the referenced slot is in mode two. |
| `13:C26E` | `A2 C3` | `13` | `13:C3A2` | `13:C263` | Wait, then request outgoing except for Hyper Chip. |
| `13:C34B` | `F3 C4` | `13` | `13:C4F3` | `13:C34A` | Create incoming overlay. |
| `13:C3BB` | `F3 C4` | `13` | `13:C4F3` | `13:C3BA` | Create outbound overlay. |
| `13:C4F7` | `A7 D8 02` | encoded | `02:D8A7` | `13:C4F6` | Claim a free header word in the actor pool. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DD20

Dispatch an active type-three slot.

```asm
; Source    M   X   Instruction       Interpretation
80:DD20   8   8   LDA $0A           ; The loop supplies byte indexes. SEP #$20 at $80:DD1A restores byte A before reading the type.
80:DD22   8   8   ASL A             ; Double $4E to $9C.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Select the little-endian word at $FA2F + $9C in bank $80.
```

### 80:FC8D

Run the overlay controller and return to the type-three loop.

```asm
; Source    M   X   Instruction       Interpretation
80:FC8D   8   8   JSL $05C6C7       ; Call bank $05 with the overlay slot as direct page.
80:FC91   8   8   RTS               ; The word-sized return address belongs to the outer dispatch.
```

### 05:C6C7

Dispatch the three main modes.

```asm
; Source    M   X   Instruction       Interpretation
05:C6C7   8   8   LDX $01
05:C6C9   8   8   JMP ($C6CC,X)     ; The byte at +$01 is an even offset into three program-bank words.
```

### 05:C6D2

Select a loading step.

```asm
; Source    M   X   Instruction       Interpretation
05:C6D2   8   8   LDX $02
05:C6D4   8   8   JMP ($C6D7,X)     ; The even offsets zero, two and four are byte distances into the table.
```

### 05:C6DD

Choose the initial request from the direction byte.

```asm
; Source    M   X   Instruction       Interpretation
05:C6DD   8   8   LDA $03
05:C6DF   8   8   BNE $05:C6F8      ; Any nonzero direction bypasses the initial request and wait. The parent writes one for outgoing.
05:C6E1   8   8   LDA #$04
05:C6E3   8   8   STA $34           ; Load four for incoming.
05:C6E5   8   8   INC $02
05:C6E7   8   8   INC $02           ; Advance the loading offset to two.
05:C6E9   8   8   LDA $0B
05:C6EB   8   8   JSR $C7AC         ; Pass the reward ID to the request builder.
05:C6EE   8   8   RTL
```

### 05:C6EF

Count four accepted loading updates.

```asm
; Source    M   X   Instruction       Interpretation
05:C6EF   8   8   DEC $34
05:C6F1   8   8   BNE $05:C6F7      ; A nonzero result ends this update.
05:C6F3   8   8   INC $02
05:C6F5   8   8   INC $02           ; Zero selects offset four. Initialization still waits for another call.
05:C6F7   8   8   RTL
```

### 05:C6F8

Initialize the presentation from the low two reward bits and sample the player once.

```asm
; Source    M   X   Instruction       Interpretation
05:C6F8   8   8   LDA #$02
05:C6FA   8   8   STA $01           ; Enter active mode two before returning.
05:C6FC   8   8   STZ $02           ; Reuse the loading offset as a zero startup latch.
05:C6FE   8   8   LDA #$00
05:C700   8   8   STA $18
05:C702   8   8   LDA #$02
05:C704   8   8   STA $12
05:C706   8   8   STZ $26           ; Clear contact damage.
05:C708   8   8   LDA $0B
05:C70A   8   8   AND #$03          ; Normal and enhanced IDs select the same four pairs in data bank $06. ID eight starts at pair zero.
05:C70C   8   8   ASL A
05:C70D   8   8   TAX
05:C70E   8   8   LDA $CDDB,X       ; The first byte of each pair selects the part directory for +$16.
05:C711   8   8   STA $16
05:C713   8   8   LDA #$98
05:C715   8   8   STA $10           ; Store a separate constant in +$10.
05:C717   8   8   LDA $CDDC,X       ; The second byte indexes $7F8300.
05:C71A   8   8   TAX
05:C71B   8   8   LDA $09E9
05:C71E   8   8   AND #$70
05:C720   8   8   ORA $7F8300,X
05:C724   8   8   ORA #$30
05:C726   8   8   AND #$F1
05:C728   8   8   STA $11           ; Combine player bits $70, the lookup byte and $30, then clear bits one through three.
05:C72A   8   8   STA $35           ; Save a copy for active calls.
05:C72C   8   8   LDY #$E4
05:C72E   8   8   JSL $01805B       ; Request resource $E4.
05:C732   8   8   STZ $36           ; Start the Hyper Chip cycle at zero.
05:C734   8   8   REP #$21          ; REP #$21 sets 16-bit A and clears carry.
05:C736  16   8   LDA $09E0
05:C739  16   8   ADC #$FFC0
05:C73C  16   8   STA $08           ; Write integer Y as player Y minus 64.
05:C73E  16   8   LDA $09DD
05:C741  16   8   STA $05           ; Copy integer X with no offset.
05:C743  16   8   RTL               ; This path returns with 16-bit A. It performs no animation advance.
```

### 05:C744

Restore the baseline flags on each active call.

```asm
; Source    M   X   Instruction       Interpretation
05:C744   8   8   LDA $35
05:C746   8   8   STA $11           ; Restore the value computed once at initialization.
05:C748   8   8   JSR $C74F         ; Run the startup or advance step.
05:C74B   8   8   JML $02D636       ; Submit even after the local handler has just selected removal mode.
```

### 05:C74F

Start the selected script once.

```asm
; Source    M   X   Instruction       Interpretation
05:C74F   8   8   LDX $02
05:C751   8   8   BNE $05:C766      ; A nonzero latch takes the advance path.
05:C753   8   8   INC $02           ; Increment once, giving one rather than the loading offset two.
05:C755   8   8   LDA $03
05:C757   8   8   BNE $05:C75F      ; Outgoing skips the command.
05:C759   8   8   LDA #$2B
05:C75B   8   8   JSL $018000       ; Queue command $2B on incoming startup.
05:C75F   8   8   LDA $03           ; Use direction zero or one as the initial selector.
05:C761   8   8   JSL $04B967       ; Set the script without testing its markers on the same call.
05:C765   8   8   RTS
```

### 05:C766

Advance, then check for an intermediate Hyper Chip transition.

```asm
; Source    M   X   Instruction       Interpretation
05:C766   8   8   JSL $04B94A       ; Advance before reading the current flags.
05:C76A   8   8   LDA $0F
05:C76C   8   8   BPL $05:C794      ; A nonterminal entry jumps directly to the bit-six check.
05:C76E   8   8   LDA $0B
05:C770   8   8   CMP #$08
05:C772   8   8   BNE $05:C790      ; All rewards except eight end on their first terminal marker.
05:C774   8   8   INC $36           ; Count completed parts on the Hyper Chip route.
05:C776   8   8   LDA $36
05:C778   8   8   CMP #$04
05:C77A   8   8   BPL $05:C790      ; Valid counts one to three select another part. Four selects removal.
05:C77C   8   8   TAY
05:C77D   8   8   ASL A
05:C77E   8   8   TAX
05:C77F   8   8   LDA $CDDB,X       ; Update the directory from the next pair, leaving the original attributes and coordinates alone.
05:C782   8   8   STA $16
05:C784   8   8   TYA
05:C785   8   8   JSR $C7AC         ; Request the new part without a second four-call wait.
05:C788   8   8   LDA #$02
05:C78A   8   8   JSL $04B967       ; Select script two immediately. The direction field and full reward ID are unchanged.
05:C78E   8   8   BRA $05:C7A1      ; Skip the marker test on this call.
```

### 05:C790

Schedule removal.

```asm
; Source    M   X   Instruction       Interpretation
05:C790   8   8   LDA #$04
05:C792   8   8   STA $01           ; Store main mode four. Fall through to the bit-six test even on this terminal update.
```

### 05:C794

Check bit six after ordinary advancement or the final terminal marker.

```asm
; Source    M   X   Instruction       Interpretation
05:C794   8   8   BIT $0F           ; BIT reads bits seven and six into N and V. No per-marker latch is checked.
05:C796   8   8   BVC $05:C7A1      ; With V clear, skip the reward.
05:C798   8   8   LDY #$A0
05:C79A   8   8   JSL $01805B       ; Request resource $A0 before changing ownership.
05:C79E   8   8   JMP $C7C0         ; Tail-jump into the reward handler. Its RTS returns to $05:C74B.
```

### 05:C7A1

Return from the active step.

```asm
; Source    M   X   Instruction       Interpretation
05:C7A1   8   8   RTS               ; The common submit path still runs.
```

### 05:C7A2

Release the overlay on the next main-mode call.

```asm
; Source    M   X   Instruction       Interpretation
05:C7A2   8   8   LDY #$A0
05:C7A4   8   8   JSL $01805B       ; Request resource $A0 again.
05:C7A8   8   8   JML $02D928       ; The common slot-clear service clears the header and adjacent control bytes.
```

### 05:C7AC

Build a request byte and call the service with direct page zero.

```asm
; Source    M   X   Instruction       Interpretation
05:C7AC   8   8   AND #$03          ; Only the low two bits select a part.
05:C7AE   8   8   CLC
05:C7AF   8   8   ADC #$60
05:C7B1   8   8   ASL A
05:C7B2   8   8   STA $00F2         ; Write twice the sum of $60 and the part index, producing $C0, $C2, $C4 or $C6.
05:C7B5   8   8   PHD               ; Preserve the current overlay direct page.
05:C7B6   8   8   PEA $0000
05:C7B9   8   8   PLD               ; Use the pushed zero as direct page for the service.
05:C7BA   8   8   JSL $00B4FF
05:C7BE   8   8   PLD               ; Restore the overlay direct page.
05:C7BF   8   8   RTS
```

### 05:C7C0

Dispatch the full reward ID.

```asm
; Source    M   X   Instruction       Interpretation
05:C7C0   8   8   LDA $0B
05:C7C2   8   8   ASL A             ; Double the complete ID with no mask or local bounds check.
05:C7C3   8   8   TAX
05:C7C4   8   8   JMP ($C7C7,X)     ; Nine program-bank words have six distinct targets.
```

### 05:C7D9

Apply the helmet-specific write.

```asm
; Source    M   X   Instruction       Interpretation
05:C7D9   8   8   LDA #$18
05:C7DB   8   8   STA $09EE         ; Set $09EE to $18.
05:C7DE   8   8   BRA $05:C81B      ; Continue to the common base-part mask.
```

### 05:C7E0

Initialize the arms record at $0AE8.

```asm
; Source    M   X   Instruction       Interpretation
05:C7E0   8   8   INC $0AE8         ; Increment the status byte on every marked update.
05:C7E3   8   8   STZ $0AF2
05:C7E6   8   8   STZ $0AF3         ; Parameter zero identifies arms.
05:C7E9   8   8   STZ $0AE9
05:C7EC   8   8   LDA #$5D
05:C7EE   8   8   STA $0AF8         ; Store $5D at offset $10 of this fixed record.
05:C7F1   8   8   BRA $05:C81B      ; Join the base-part mask path.
```

### 05:C7F3

Initialize the body record at $0B08.

```asm
; Source    M   X   Instruction       Interpretation
05:C7F3   8   8   INC $0B08         ; Increment status again if bit six is held.
05:C7F6   8   8   STZ $0B12
05:C7F9   8   8   LDA #$01
05:C7FB   8   8   STA $0B13         ; Parameter one identifies the body.
05:C7FE   8   8   STZ $0B09
05:C801   8   8   LDA #$5D
05:C803   8   8   STA $0B18         ; Store $5D at offset $10.
05:C806   8   8   BRA $05:C81B      ; Join the base-part mask path.
```

### 05:C808

Initialize the legs record at $0B28.

```asm
; Source    M   X   Instruction       Interpretation
05:C808   8   8   INC $0B28         ; This is the third fixed record in a stride-$20 sequence.
05:C80B   8   8   STZ $0B32
05:C80E   8   8   LDA #$02
05:C810   8   8   STA $0B33         ; Parameter two identifies legs.
05:C813   8   8   STZ $0B29
05:C816   8   8   LDA #$5D
05:C818   8   8   STA $0B38         ; Store $5D at offset $10, then fall through to the base ownership mask.
```

### 05:C81B

Merge the base-part mask.

```asm
; Source    M   X   Instruction       Interpretation
05:C81B   8   8   LDX $0B
05:C81D   8   8   LDA $BBFD,X       ; Read the byte mask from data bank $06 by full reward ID.
05:C820   8   8   TSB $1FD1         ; OR into the base ownership byte and preserve the remaining bits.
05:C823   8   8   RTS
```

### 05:C824

Apply the shared arm-chip and Hyper Chip side effects.

```asm
; Source    M   X   Instruction       Interpretation
05:C824   8   8   LDA #$FF
05:C826   8   8   TSB $1FCC         ; Set all bits of the high resource byte without changing the low byte.
05:C829   8   8   LDA #$02
05:C82B   8   8   TSB $0A84         ; Set player bit one and fall through to the chip ownership mask.
```

### 05:C82E

Merge the enhancement mask.

```asm
; Source    M   X   Instruction       Interpretation
05:C82E   8   8   LDX $0B
05:C830   8   8   LDA $BBFD,X       ; Use the same table with full ID four through eight.
05:C833   8   8   TSB $1FD7         ; Set one upper bit for ordinary chips, or all four for Hyper Chip. Preserve the ride bits.
05:C836   8   8   RTS
```

### 13:C261

Select a capsule acquisition subphase in the parent.

```asm
; Source    M   X   Instruction       Interpretation
13:C261   8   8   LDX $03
13:C263   8   8   JMP ($C266,X)     ; The three relevant even offsets are four, six and eight in the parent table.
```

### 13:C330

Advance the parent emitter before decrementing the charge.

```asm
; Source    M   X   Instruction       Interpretation
13:C330   8   8   LDA #$00
13:C332   8   8   JSR $C46F
13:C335   8   8   DEC $34
13:C337   8   8   BNE $13:C342      ; A still-running charge tests for the one incoming boundary.
13:C339   8   8   LDA #$06
13:C33B   8   8   STA $03           ; At zero enter recession.
13:C33D   8   8   LDA #$80
13:C33F   8   8   STA $34           ; Store $80. The slot polling code does not decrement this value.
13:C341   8   8   RTS
```

### 13:C342

Attempt incoming allocation on the update that reaches 20.

```asm
; Source    M   X   Instruction       Interpretation
13:C342   8   8   LDA $34
13:C344   8   8   CMP #$14          ; Compare the post-decrement value.
13:C346   8   8   BNE $13:C34D      ; Both larger and smaller counts skip allocation.
13:C348   8   8   LDA #$00
13:C34A   8   8   JSR $C4F3         ; Request direction zero. A failed attempt has no retry.
13:C34D   8   8   LDX #$00
13:C34F   8   8   JMP $C520         ; Continue the parent service independent of success.
```

### 13:C352

Poll a low-RAM slot address after updating recession.

```asm
; Source    M   X   Instruction       Interpretation
13:C352   8   8   LDA #$01
13:C354   8   8   JSR $C46F
13:C357   8   8   REP #$30
13:C359  16  16   LDA $7FCFFC       ; Read the saved 16-bit address from bank $7F.
13:C35D  16  16   TAX
13:C35E  16  16   SEP #$20          ; Use byte reads with 16-bit X.
13:C360   8  16   LDA $0000,X
13:C363   8  16   BEQ $13:C36C      ; An empty status ends the wait.
13:C365   8  16   LDA $0001,X
13:C368   8  16   CMP #$02
13:C36A   8  16   BEQ $13:C39B      ; Only nonzero status and primary mode two continue the wait. Neither type nor a generation counter is tested.
```

### 13:C36C

Stop waiting and start the outgoing delay.

```asm
; Source    M   X   Instruction       Interpretation
13:C36C   8  16   LDA #$08
13:C36E   8  16   STA $03           ; Select phase eight.
13:C370   8  16   LDA #$1E
13:C372   8  16   STA $34           ; Wait 30 parent calls before the outbound decision. The following code handles a separate resource request.
```

### 13:C39B

Continue waiting for mode two to finish.

```asm
; Source    M   X   Instruction       Interpretation
13:C39B   8  16   SEP #$30          ; Restore byte widths before resuming the parent service.
13:C39D   8   8   LDX #$01
13:C39F   8   8   JMP $C520
```

### 13:C3A2

Advance the parent independently of outgoing allocation.

```asm
; Source    M   X   Instruction       Interpretation
13:C3A2   8   8   DEC $34
13:C3A4   8   8   BNE $13:C3BD      ; Decrement to zero before proceeding.
13:C3A6   8   8   LDA #$0A
13:C3A8   8   8   STA $03           ; Set phase ten before checking the reward ID.
13:C3AA   8   8   LDA #$1E
13:C3AC   8   8   STA $34           ; Start a second 30-update interval.
13:C3AE   8   8   LDX $1FAE
13:C3B1   8   8   LDA $CCFA,X
13:C3B4   8   8   CMP #$08
13:C3B6   8   8   BEQ $13:C3BD      ; Hyper Chip ID eight skips the outgoing overlay entirely.
13:C3B8   8   8   LDA #$01
13:C3BA   8   8   JSR $C4F3         ; Request direction one for all other rewards.
13:C3BD   8   8   RTS
```

### 13:C4F3

Preserve direction and request a free type-three slot.

```asm
; Source    M   X   Instruction       Interpretation
13:C4F3   8   8   STA $0000         ; Store zero or one in scratch.
13:C4F6   8   8   JSL $02D8A7       ; The allocator scans 15 header words from $0D18 in $40-byte steps. It returns byte A and 16-bit indexes.
```

### 13:C4FA

Construct the overlay only on a successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
13:C4FA   8  16   BNE $13:C51D      ; Z clear skips activation and the saved pointer write. Any previous pointer remains unchanged here.
13:C4FC   8  16   INC $0000,X       ; Increment the free status byte.
13:C4FF   8  16   LDA #$4E
13:C501   8  16   STA $000A,X       ; Install type $4E.
13:C504   8  16   LDA $0000
13:C507   8  16   STA $0003,X       ; Copy direction into +$03.
13:C50A   8  16   LDA $1FAE
13:C50D   8  16   AND #$FF
13:C50F   8  16   TAY
13:C510   8  16   LDA $CCFA,Y       ; Read the stage reward from data bank $06. The stage is a byte.
13:C513   8  16   STA $000B,X       ; Copy the full reward index to the child.
13:C516   8  16   REP #$20
13:C518  16  16   TXA
13:C519  16  16   STA $7FCFFC       ; Record the child slot address as a little-endian word.
```

### 13:C51D

Restore byte widths and return to the parent.

```asm
; Source    M   X   Instruction       Interpretation
13:C51D  16  16   SEP #$30          ; Success arrives with 16-bit A and failure with 8-bit A. This fixed-size instruction normalizes both paths.
13:C51F   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-capsule.md`
- `docs/parity/armor-capsules.md`
- `tools/parity/extract_x3_capsule_overlay.py`
- `XSharp/Engine/Players/X3ArmorCapsuleOverlayControl.cs`
- `XSharp/Engine/Players/X3ArmorCapsuleAcquisitionControl.cs`
- `XSharp.Tests/X3ArmorCapsuleOverlayTests.cs`

## Open questions

- A failed allocation does not itself clear $7F:CFFC. XSharp treats a missing child as inactive. The native parent checks the saved slot without an ID check. No initial value, reuse incident or resulting stall was established. The first controller call can also depend on slot order.
- XSharp tests expect incoming reward requests on calls 70 and 71 and a single admitted grant. The mask writes are idempotent. The INC operations on the fixed records are separate observable writes, whose downstream consumers and intervening updates were not traced.
- This is static controller analysis. No live admission, presentation, parent-child schedule or world integration was tested. The parent-side allocation and polling paths are excerpted from the larger capsule sequence.
