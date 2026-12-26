# X2 — Violen, three round trips before calling the weapon back

Entry `$29:A587` at file offset `$14A587` in the unheadered image. D points to the $5A body during actions $0A and $0C, DBR=$06 and byte registers. Their four-word tables use +$03 as a byte offset. Both start with +$37=3, withdraw completion bit six at +$38 and set active bit seven. One outward and one reverse command form a pair. Only a completed reverse decrements the count. The third pair requests recall. When the next observed bit six completes recall, the body clears the action, phase and active bit but leaves completion set. Command and acknowledgement use opposite directions of the reciprocal +$0C link.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$02 | 1 | Body attack selection. | `29:A5EE`, `29:A662` |
| Actor at D | +$03 | 1 | Body phase offset in either four-word directory. | `29:A587`, `29:A596`, `29:A5B1`, `29:A5CB`, `29:A5DA`, `29:A5F0`, `29:A5F7`, `29:A606`, `29:A625`, `29:A63F`, `29:A64E`, `29:A664` |
| Actor at D | +$0C | 2 | Address of the other role, with $AC2C called by the body and $ACF4 by the weapon. | `29:AC2E`, `29:ACF6` |
| Actor at D | +$37 | 1 | Number of pairs left, consumed on a completed reverse leg. | `29:A59A`, `29:A5C5`, `29:A60A`, `29:A639` |
| Actor at D | +$38 | 1 | Body flags. Bit seven denotes an active throw and bit six completion. | `29:A59E`, `29:A5A2`, `29:A5AB`, `29:A5B5`, `29:A5C1`, `29:A5CF`, `29:A5DE`, `29:A5EA`, `29:A5F4`, `29:A60E`, `29:A612`, `29:A61F`, `29:A629`, `29:A635`, `29:A643`, `29:A652`, `29:A65E`, `29:A668` |
| Linked attachment | +$34 | 1 | Command pose. | `29:AC30` |
| Linked attachment | +$02 | 1 | Weapon action. | `29:AC35` |
| Linked attachment | +$03 | 1 | Start phase of the selected action. | `29:AC38` |
| Linked body | +$38 | 1 | Completion bit set by the weapon. | `29:ACF8`, `29:ACFD` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `29:A58C` | `94 A5` | `29` | `29:A594` | `29:A589` | Offset $00. Set up the first linear throw. |
| `29:A58E` | `AB A5` | `29` | `29:A5AB` | `29:A589` | Offset $02. Wait for its first impact. |
| `29:A590` | `C1 A5` | `29` | `29:A5C1` | `29:A589` | Offset $04. Wait for the reverse leg. |
| `29:A592` | `EA A5` | `29` | `29:A5EA` | `29:A589` | Offset $06. Wait for recall. |
| `29:A5FC` | `04 A6` | `29` | `29:A604` | `29:A5F9` | Offset $00. Set up the first arc throw. |
| `29:A5FE` | `1F A6` | `29` | `29:A61F` | `29:A5F9` | Offset $02. Wait for its first impact. |
| `29:A600` | `35 A6` | `29` | `29:A635` | `29:A5F9` | Offset $04. Wait for the reverse leg. |
| `29:A602` | `5E A6` | `29` | `29:A65E` | `29:A5F9` | Offset $06. Wait for recall. |
| `29:A5A9` | `2C AC` | `29` | `29:AC2C` | `29:A5A8` | Send pose and attachment step through the shared link. |
| `29:A5BC` | `2C AC` | `29` | `29:AC2C` | `29:A5BB` | Apply the linked command. |
| `29:A5BF` | `54 AC` | `29` | `29:AC54` | `29:A5BE` | Advance the body pose. |
| `29:A5D6` | `2C AC` | `29` | `29:AC2C` | `29:A5D5` | Apply the linked command. |
| `29:A5E5` | `2C AC` | `29` | `29:AC2C` | `29:A5E4` | Apply the linked command. |
| `29:A5E8` | `54 AC` | `29` | `29:AC54` | `29:A5E7` | Advance the body pose. |
| `29:A615` | `BA BC 04` | encoded | `04:BCBA` | `29:A614` | Refresh facing through the existing body helper. |
| `29:A61D` | `2C AC` | `29` | `29:AC2C` | `29:A61C` | Send pose and attachment step through the shared link. |
| `29:A630` | `2C AC` | `29` | `29:AC2C` | `29:A62F` | Apply the linked command. |
| `29:A633` | `54 AC` | `29` | `29:AC54` | `29:A632` | Advance the body pose. |
| `29:A64A` | `2C AC` | `29` | `29:AC2C` | `29:A649` | Apply the linked command. |
| `29:A659` | `2C AC` | `29` | `29:AC2C` | `29:A658` | Apply the linked command. |
| `29:A65C` | `54 AC` | `29` | `29:AC54` | `29:A65B` | Advance the body pose. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 29:A587

Linear body phase directory

```asm
; Source    M   X   Instruction       Interpretation
29:A587   8   8   LDX $03           ; Read the byte index in the body.
29:A589   8   8   JMP ($A58C,X)     ; Dispatch to the current near word.
```

### 29:A594

Linear opening command

```asm
; Source    M   X   Instruction       Interpretation
29:A594   8   8   LDA #$02          ; Select the first wait.
29:A596   8   8   STA $03           ; Publish substep two.
29:A598   8   8   LDA #$03          ; Three pairs of throws.
29:A59A   8   8   STA $37           ; Reload the pair count.
29:A59C   8   8   LDA #$40          ; Select the previous completion bit.
29:A59E   8   8   TRB $38           ; Clear the old acknowledgement.
29:A5A0   8   8   LDA #$80          ; Select the active bit.
29:A5A2   8   8   TSB $38           ; Mark the weapon away.
29:A5A4   8   8   LDA #$07          ; Load pose seven.
29:A5A6   8   8   LDY #$02          ; Use the full-delay outward step two.
29:A5A8   8   8   JMP $AC2C         ; Send pose and attachment step through the shared link.
```

### 29:A5AB

Linear first impact

```asm
; Source    M   X   Instruction       Interpretation
29:A5AB   8   8   BIT $38           ; BIT copies the completion bit to V.
29:A5AD   8   8   BVC $29:A5BE      ; V clear waits without resending the command.
29:A5AF   8   8   LDA #$04          ; Advance to the reverse wait.
29:A5B1   8   8   STA $03           ; Store body step four.
29:A5B3   8   8   LDA #$40          ; Select bit six.
29:A5B5   8   8   TRB $38           ; Consume acknowledgement.
29:A5B7   8   8   LDA #$08          ; Load pose eight.
29:A5B9   8   8   LDY #$04          ; Send reverse step four.
29:A5BB   8   8   JMP $AC2C         ; Apply the linked command.
```

### 29:A5BE

Linear wait for the outward leg

```asm
; Source    M   X   Instruction       Interpretation
29:A5BE   8   8   JMP $AC54         ; Advance the body pose.
```

### 29:A5C1

Linear reverse impact and final recall

```asm
; Source    M   X   Instruction       Interpretation
29:A5C1   8   8   BIT $38           ; Read the completion bit into V.
29:A5C3   8   8   BVC $29:A5E7      ; Wait on V clear.
29:A5C5   8   8   DEC $37           ; Consume one completed pair.
29:A5C7   8   8   BNE $29:A5D8      ; A nonzero count selects the abbreviated outward leg.
29:A5C9   8   8   LDA #$06          ; Advance to the recall wait.
29:A5CB   8   8   STA $03           ; Store body step six.
29:A5CD   8   8   LDA #$40          ; Select bit six.
29:A5CF   8   8   TRB $38           ; Consume the reverse acknowledgement.
29:A5D1   8   8   LDA #$08          ; Select pose eight.
29:A5D3   8   8   LDY #$06          ; Send recall step six.
29:A5D5   8   8   JMP $AC2C         ; Apply the linked command.
```

### 29:A5D8

Linear repeat without the initial delay

```asm
; Source    M   X   Instruction       Interpretation
29:A5D8   8   8   LDA #$02          ; Return to the first wait.
29:A5DA   8   8   STA $03           ; Store body step two.
29:A5DC   8   8   LDA #$40          ; Select bit six.
29:A5DE   8   8   TRB $38           ; Consume the reverse acknowledgement.
29:A5E0   8   8   LDA #$07          ; Load pose seven.
29:A5E2   8   8   LDY #$08          ; Use repeat step eight.
29:A5E4   8   8   JMP $AC2C         ; Apply the linked command.
```

### 29:A5E7

Linear wait for the reverse leg

```asm
; Source    M   X   Instruction       Interpretation
29:A5E7   8   8   JMP $AC54         ; Advance the body pose.
```

### 29:A5EA

Linear release after recall

```asm
; Source    M   X   Instruction       Interpretation
29:A5EA   8   8   BIT $38           ; Observe the completion bit in V.
29:A5EC   8   8   BVC $29:A5F6      ; Without acknowledgement keep waiting.
29:A5EE   8   8   STZ $02           ; Restore action selection.
29:A5F0   8   8   STZ $03           ; Reset the phase.
29:A5F2   8   8   LDA #$80          ; Select only the active bit.
29:A5F4   8   8   TRB $38           ; Clear active and leave completion set.
29:A5F6   8   8   RTS               ; Return to the normal terrain pass.
```

### 29:A5F7

Arc body phase directory

```asm
; Source    M   X   Instruction       Interpretation
29:A5F7   8   8   LDX $03           ; Read the byte index in the body.
29:A5F9   8   8   JMP ($A5FC,X)     ; Dispatch to the current near word.
```

### 29:A604

Arc opening command

```asm
; Source    M   X   Instruction       Interpretation
29:A604   8   8   LDA #$02          ; Select the first wait.
29:A606   8   8   STA $03           ; Publish substep two.
29:A608   8   8   LDA #$03          ; Three pairs of throws.
29:A60A   8   8   STA $37           ; Reload the pair count.
29:A60C   8   8   LDA #$40          ; Select the previous completion bit.
29:A60E   8   8   TRB $38           ; Clear the old acknowledgement.
29:A610   8   8   LDA #$80          ; Select the active bit.
29:A612   8   8   TSB $38           ; Mark the weapon away.
29:A614   8   8   JSL $04BCBA       ; Refresh facing through the existing body helper.
29:A618   8   8   LDA #$09          ; Load pose nine.
29:A61A   8   8   LDY #$0A          ; Use the full-delay outward step $0A.
29:A61C   8   8   JMP $AC2C         ; Send pose and attachment step through the shared link.
```

### 29:A61F

Arc first impact

```asm
; Source    M   X   Instruction       Interpretation
29:A61F   8   8   BIT $38           ; BIT copies the completion bit to V.
29:A621   8   8   BVC $29:A632      ; V clear waits without resending the command.
29:A623   8   8   LDA #$04          ; Advance to the reverse wait.
29:A625   8   8   STA $03           ; Store body step four.
29:A627   8   8   LDA #$40          ; Select bit six.
29:A629   8   8   TRB $38           ; Consume acknowledgement.
29:A62B   8   8   LDA #$0A          ; Load pose ten.
29:A62D   8   8   LDY #$0C          ; Send reverse step $0C.
29:A62F   8   8   JMP $AC2C         ; Apply the linked command.
```

### 29:A632

Arc wait for the outward leg

```asm
; Source    M   X   Instruction       Interpretation
29:A632   8   8   JMP $AC54         ; Advance the body pose.
```

### 29:A635

Arc reverse impact and final recall

```asm
; Source    M   X   Instruction       Interpretation
29:A635   8   8   BIT $38           ; Read the completion bit into V.
29:A637   8   8   BVC $29:A65B      ; Wait on V clear.
29:A639   8   8   DEC $37           ; Consume one completed pair.
29:A63B   8   8   BNE $29:A64C      ; A nonzero count selects the abbreviated outward leg.
29:A63D   8   8   LDA #$06          ; Advance to the recall wait.
29:A63F   8   8   STA $03           ; Store body step six.
29:A641   8   8   LDA #$40          ; Select bit six.
29:A643   8   8   TRB $38           ; Consume the reverse acknowledgement.
29:A645   8   8   LDA #$08          ; Select pose eight.
29:A647   8   8   LDY #$0E          ; Send recall step $0E.
29:A649   8   8   JMP $AC2C         ; Apply the linked command.
```

### 29:A64C

Arc repeat without the initial delay

```asm
; Source    M   X   Instruction       Interpretation
29:A64C   8   8   LDA #$02          ; Return to the first wait.
29:A64E   8   8   STA $03           ; Store body step two.
29:A650   8   8   LDA #$40          ; Select bit six.
29:A652   8   8   TRB $38           ; Consume the reverse acknowledgement.
29:A654   8   8   LDA #$09          ; Load pose nine.
29:A656   8   8   LDY #$10          ; Use repeat step $10.
29:A658   8   8   JMP $AC2C         ; Apply the linked command.
```

### 29:A65B

Arc wait for the reverse leg

```asm
; Source    M   X   Instruction       Interpretation
29:A65B   8   8   JMP $AC54         ; Advance the body pose.
```

### 29:A65E

Arc release after recall

```asm
; Source    M   X   Instruction       Interpretation
29:A65E   8   8   BIT $38           ; Observe the completion bit in V.
29:A660   8   8   BVC $29:A66A      ; Without acknowledgement keep waiting.
29:A662   8   8   STZ $02           ; Restore action selection.
29:A664   8   8   STZ $03           ; Reset the phase.
29:A666   8   8   LDA #$80          ; Select only the active bit.
29:A668   8   8   TRB $38           ; Clear active and leave completion set.
29:A66A   8   8   RTS               ; Return to the normal terrain pass.
```

### 29:AC2C

Body writes an attachment command, then selects its own pose

```asm
; Source    M   X   Instruction       Interpretation
29:AC2C   8   8   REP #$10          ; Widen indexes while keeping the command byte sized.
29:AC2E   8  16   LDX $0C           ; Fetch the linked weapon address.
29:AC30   8  16   STA $0034,X       ; Store the requested pose on the weapon.
29:AC33   8  16   PHA               ; Save the pose.
29:AC34   8  16   TYA               ; Copy the low byte of the requested weapon step.
29:AC35   8  16   STA $0002,X       ; Set the attachment action.
29:AC38   8  16   STZ $0003,X       ; Restart its phase.
29:AC3B   8  16   PLA               ; Restore the pose.
29:AC3C   8  16   SEP #$10          ; Narrow indexes.
29:AC3E   8   8   BRA $29:AC4F      ; Branch to the shared body pose selector.
```

### 29:ACF4

Weapon acknowledges the body

```asm
; Source    M   X   Instruction       Interpretation
29:ACF4   8   8   REP #$10          ; Widen indexes for the reciprocal link.
29:ACF6   8  16   LDX $0C           ; Read the body address.
29:ACF8   8  16   LDA $0038,X       ; Preserve the current parent flags.
29:ACFB   8  16   ORA #$40          ; Set completion without clearing the active bit.
29:ACFD   8  16   STA $0038,X       ; Store the result on the body.
29:AD00   8  16   SEP #$10          ; Restore byte indexes.
29:AD02   8   8   RTS               ; Return to the attachment dispatcher.
```

## Sources

- `docs/parity/native-code/x2/x2-pool-f653-34.md`
- `docs/parity/native-code/x2/x2-pool-fa37-28.md`
- `docs/parity/native-code/x2/x2-shared-29ae4b.md`
- `docs/parity/native-code/x2/x2-shared-08df87.md`
- `docs/bosses/X2.md`
- `XSharp.Bosses.X2/Module.cs`
- `tools/parity/test_x2_bank29_weapon.py`

## Open questions

- With stage 09 event 103, a stationary player at (2624,164), seed $634B and visits counted from one after initialization, the actor scan picks action $0A on 256. The body sends attachment steps 2, 4, 8, 4, 8, 4 and 6 on visits 257, 317, 351, 402, 452, 503 and 553. The first wall acknowledgement is at 316. ID $5A body $0D18 runs ahead of attachment $0D58, so each completed segment is consumed on the following visit.
- The two linear attacks begin on 257 and 586, receive recall acknowledgements on 583 and 853 and release on 584 and 854. The arc begins on 856 and uses steps $0A, $0C, $10, $0C, $10, $0C and $0E. Its release is on 1000. The test runs the forty-slot pass after the actors to preserve impact RNG consumption. $09CB is the low byte of the visit. Player motion and resource service are isolated and no real-time cadence is implied.
- X2BossesModule does not register the body. Preserve the asymmetry of the command sequence. Only the first outward command refreshes the linked attributes and waits 30 visits. The reverse and two repeat commands do not each restart that wait.
