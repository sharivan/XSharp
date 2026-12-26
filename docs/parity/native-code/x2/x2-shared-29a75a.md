# X2 — Violen, sixty-visit freeze and roaming Hunter retirement

Entry `$29:A75A` at file offset `$14A75A` in the unheadered image. D points to body $5A, DBR=$06 and registers are byte sized. A lethal receiver result leaves outer action four with +$02=0. The word directory at $29:A74E selects $A75A, $A77F, $A7E7, $A7F9, $A801 or $A81F for even offsets zero to ten. Count the lethal actor pass as zero. Visit one sets the three gates and queues player freeze. Visits 2 through 61 decrement +$33. At zero the gates clear before the stage test. Stage 09 switches to outer $0A, while a roaming Hunter records the stage with $C0 set and resolves contact and recall before leaving.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$00 | 1 | Slot flags with the protected high bit. | `29:A76A` |
| Actor at D | +$01 | 1 | Outer action ten for the fortress conversation. | `29:A79D` |
| Actor at D | +$02 | 1 | Byte offset into the six-word defeat directory. | `29:A75C`, `29:A79F`, `29:A808`, `29:AE0C` |
| Actor at D | +$11 | 1 | Restored attribute. | `29:A762` |
| Actor at D | +$1A | 2 | Horizontal speed. | `29:A811` |
| Actor at D | +$1C | 2 | Vertical speed. | `29:A813` |
| Actor at D | +$1E | 2 | Vertical and horizontal acceleration bytes in low and high positions. | `29:A818` |
| Actor at D | +$2B | 1 | Bit two is grounded. | `29:A7B5`, `29:A7EF` |
| Actor at D | +$33 | 1 | Countdown during the freeze and reload on the roaming path. | `29:A766`, `29:A77F`, `29:A7AC` |
| Actor at D | +$38 | 1 | Sign selects recall and bit six reports its completion. | `29:A7BB`, `29:A7C1`, `29:A7F9` |
| High WRAM | $7F:834E | 1 | Saved attribute copied into the defeated body. | `29:A75E` |
| Low WRAM | $0A08 | 1 | Player hold byte. | `29:A777` |
| Low WRAM | $1F25 | 1 | First shared gate. | `29:A771`, `29:A786` |
| Low WRAM | $1F26 | 1 | Second shared gate. | `29:A774`, `29:A789` |
| Low WRAM | $1F27 | 1 | Third shared gate. | `29:A76E`, `29:A783` |
| Low WRAM | $1F3F | 1 | Conversation pending sign. | `29:A801` |
| Low WRAM | $1FAD | 1 | Stage index. | `29:A794`, `29:A7A2` |
| Low WRAM | $1FD8 | 1 | Roaming Hunter outcome with both high bits set. | `29:A7A7` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `29:A77B` | `64 DC 08` | encoded | `08:DC64` | `29:A77A` | Request the saved-action freeze. |
| `29:A78D` | `9C DC 08` | encoded | `08:DC9C` | `29:A78C` | Process release before the next player request. |
| `29:A791` | `DD DC 08` | encoded | `08:DCDD` | `29:A790` | Call the follow-up player helper. |
| `29:A7B1` | `40 AC` | `29` | `29:AC40` | `29:A7B0` | Reset attachment state and apply the pose. |
| `29:A7C8` | `2C AC` | `29` | `29:AC2C` | `29:A7C7` | Pass pose and substep to the linked slot. |
| `29:A7CF` | `BA BC 04` | encoded | `04:BCBA` | `29:A7CE` | Update facing from player X before selecting the new pose. |
| `29:A7D5` | `40 AC` | `29` | `29:AC40` | `29:A7D4` | Reset attachment state and fall through to the existing message request. |
| `29:A7E8` | `19 D9 00` | encoded | `00:D919` | `29:A7E7` | Advance the falling body. |
| `29:A7EC` | `5E CD 08` | encoded | `08:CD5E` | `29:A7EB` | Refresh the terrain flags. |
| `29:A7F6` | `0A AE` | `29` | `29:AE0A` | `29:A7F5` | Join delayed conversation setup. |
| `29:A7FE` | `0A AE` | `29` | `29:AE0A` | `29:A7FD` | V set joins delayed conversation setup. |
| `29:A80D` | `40 AC` | `29` | `29:AC40` | `29:A80C` | Reset the linked attachment. |
| `29:A81D` | `54 AC` | `29` | `29:AC54` | `29:A81C` | Advance animation via the shared local helper. |
| `29:AE11` | `40 AC` | `29` | `29:AC40` | `29:AE10` | Update the linked pose. |
| `29:AE14` | `BA BC 04` | encoded | `04:BCBA` | `29:AE13` | Update facing from player X before the existing $1D request. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 29:A75A

Protect the defeated body and queue the first player command

```asm
; Source    M   X   Instruction       Interpretation
29:A75A   8   8   LDA #$02          ; Set up the countdown step.
29:A75C   8   8   STA $02           ; The first decrement is on the next visit.
29:A75E   8   8   LDA $7F834E       ; Fetch the saved attribute from long WRAM.
29:A762   8   8   STA $11           ; Replace the body attribute after the hit.
29:A764   8   8   LDA #$3C          ; Sixty visits.
29:A766   8   8   STA $33           ; Start the countdown.
29:A768   8   8   LDA #$80          ; Select the high flag.
29:A76A   8   8   TSB $00           ; Keep the slot active through restricted scans.
29:A76C   8   8   LDA #$01          ; Raise each gate to one.
29:A76E   8   8   STA $1F27         ; Set the third gate first.
29:A771   8   8   STA $1F25         ; Set the first gate.
29:A774   8   8   STA $1F26         ; Set the second gate.
29:A777   8   8   STA $0A08         ; Publish the player hold before invoking the command helper.
29:A77A   8   8   JSL $08DC64       ; Request the saved-action freeze.
29:A77E   8   8   RTS               ; End this substep.
```

### 29:A77F

Release the freeze and split on exact fortress stage

```asm
; Source    M   X   Instruction       Interpretation
29:A77F   8   8   DEC $33           ; Decrement the byte in place.
29:A781   8   8   BNE $29:A7E6      ; Nonzero returns through the existing RTS.
29:A783   8   8   STZ $1F27         ; Clear the third gate.
29:A786   8   8   STZ $1F25         ; Clear the first gate.
29:A789   8   8   STZ $1F26         ; Clear the second gate.
29:A78C   8   8   JSL $08DC9C       ; Process release before the next player request.
29:A790   8   8   JSL $08DCDD       ; Call the follow-up player helper.
29:A794   8   8   LDA $1FAD         ; Fetch the current stage.
29:A797   8   8   CMP #$09          ; Test exactly nine.
29:A799   8   8   BNE $29:A7A2      ; All other values use the roaming path.
29:A79B   8   8   LDA #$0A          ; Select the fortress conversation action.
29:A79D   8   8   STA $01           ; Install outer action ten.
29:A79F   8   8   STZ $02           ; Reset the substep for the attachment handoff.
29:A7A1   8   8   RTS               ; Yield to the next pass.
```

### 29:A7A2

Tag roaming outcome and select fall, weapon recall or conversation

```asm
; Source    M   X   Instruction       Interpretation
29:A7A2   8   8   LDA $1FAD         ; Reload the unmodified stage byte.
29:A7A5   8   8   ORA #$C0          ; Set the two upper bits.
29:A7A7   8   8   STA $1FD8         ; Publish the roaming outcome.
29:A7AA   8   8   LDA #$3C          ; Reload sixty.
29:A7AC   8   8   STA $33           ; Reset the local counter.
29:A7AE   8   8   LDA #$03          ; Select pose three.
29:A7B0   8   8   JSR $AC40         ; Reset attachment state and apply the pose.
29:A7B3   8   8   LDX #$04          ; Default to the fall substep.
29:A7B5   8   8   LDA $2B           ; Read body contact flags.
29:A7B7   8   8   BIT #$04          ; Test floor contact.
29:A7B9   8   8   BEQ $29:A7E4      ; No floor writes step four via the existing common store.
29:A7BB   8   8   LDA $38           ; Check the weapon flags.
29:A7BD   8   8   BPL $29:A7CE      ; Sign clear allows an immediate conversation.
29:A7BF   8   8   LDA #$40          ; Select the completion bit.
29:A7C1   8   8   TRB $38           ; Withdraw previous acknowledgement.
29:A7C3   8   8   LDA #$08          ; Pose eight.
29:A7C5   8   8   LDY #$06          ; Request weapon recall step six.
29:A7C7   8   8   JSR $AC2C         ; Pass pose and substep to the linked slot.
29:A7CA   8   8   LDX #$06          ; Body now waits in step six.
29:A7CC   8   8   BRA $29:A7E4      ; Use the common substep store.
```

### 29:A7CE

Request immediate conversation at ground contact

```asm
; Source    M   X   Instruction       Interpretation
29:A7CE   8   8   JSL $04BCBA       ; Update facing from player X before selecting the new pose.
29:A7D2   8   8   LDA #$0B          ; Select pose eleven.
29:A7D4   8   8   JSR $AC40         ; Reset attachment state and fall through to the existing message request.
```

### 29:A7E7

Resolve airborne landing or wait for the completion bit

```asm
; Source    M   X   Instruction       Interpretation
29:A7E7   8   8   JSL $00D919       ; Advance the falling body.
29:A7EB   8   8   JSL $08CD5E       ; Refresh the terrain flags.
29:A7EF   8   8   LDA $2B           ; Reload the contact byte.
29:A7F1   8   8   BIT #$04          ; Test the floor.
29:A7F3   8   8   BEQ $29:A7F8      ; Stay in step four while airborne.
29:A7F5   8   8   JMP $AE0A         ; Join delayed conversation setup.
```

### 29:A7F8

Airborne wait

```asm
; Source    M   X   Instruction       Interpretation
29:A7F8   8   8   RTS               ; Return without a message.
```

### 29:A7F9

Wait for recall

```asm
; Source    M   X   Instruction       Interpretation
29:A7F9   8   8   BIT $38           ; BIT copies bit six to V.
29:A7FB   8   8   BVC $29:A800      ; V clear waits in step six.
29:A7FD   8   8   JMP $AE0A         ; V set joins delayed conversation setup.
```

### 29:A800

Wait for weapon acknowledgement

```asm
; Source    M   X   Instruction       Interpretation
29:A800   8   8   RTS               ; Return without a message.
```

### 29:A801

Start the upward exit only once the pending sign clears

```asm
; Source    M   X   Instruction       Interpretation
29:A801   8   8   LDA $1F3F         ; Read the conversation flag.
29:A804   8   8   BMI $29:A81C      ; Negative waits and still advances animation.
29:A806   8   8   LDA #$0A          ; Select the movement substep.
29:A808   8   8   STA $02           ; The next pass tests the previous camera result.
29:A80A   8   8   LDA #$03          ; Select pose three.
29:A80C   8   8   JSR $AC40         ; Reset the linked attachment.
29:A80F   8   8   REP #$20          ; Use word accumulator and memory operations for movement.
29:A811  16   8   STZ $1A           ; Clear horizontal speed.
29:A813  16   8   STZ $1C           ; Clear vertical speed.
29:A815  16   8   LDA #$0040        ; Upward acceleration $40 and zero horizontal deceleration.
29:A818  16   8   STA $1E           ; Initialize the two adjacent bytes together.
29:A81A  16   8   SEP #$20          ; Restore byte memory operations.
29:A81C   8   8   JMP $AC54         ; Advance animation via the shared local helper.
```

### 29:AE0A

Join the two delayed approaches to message $1D

```asm
; Source    M   X   Instruction       Interpretation
29:AE0A   8   8   LDA #$08          ; Select the conversation substep.
29:AE0C   8   8   STA $02           ; Store eight before calling the pose helper.
29:AE0E   8   8   LDA #$0B          ; Select pose eleven.
29:AE10   8   8   JSR $AC40         ; Update the linked pose.
29:AE13   8   8   JSL $04BCBA       ; Update facing from player X before the existing $1D request.
```

## Sources

- `docs/parity/native-code/x2/x2-fortress-boss.md`
- `docs/parity/native-code/x2/x2-pool-f653-34.md`
- `docs/parity/native-code/x2/x2-pool-fa37-28.md`
- `docs/parity/native-code/x2/x2-shared-29ae6d.md`
- `docs/parity/native-code/x2/x2-shared-02e7b4.md`
- `docs/parity/native-code/x2/x2-shared-04bcd1.md`
- `XSharp.Bosses.X2/Module.cs`
- `tools/parity/native_placements.py`
- `tools/parity/test_x2_bank01_pickups.py`
- `docs/parity/native-code/x2/x2-boss-victory.md`
- `tools/parity/test_x2_boss_victory.py`
- `tools/parity/test_x2_bank29_violen.py`

## Open questions

- The regression starts stage 01 event 116 with the seen marker $21 and supplies a final buster at visit 123 after initialization. At relative 61 the pending byte is $81, $1FD8 is $C1 and +$02=8. A simulated acknowledgement at 65 starts the exit. At 104 the previous camera result permits +$01=6 and removal of the attachment on the same pass. The body retires at 105. ID $36 runs before it, so the selector first returns to state four, substep ten on 106. Neither $1F36 nor $1FAE changes.
- From Y=640 with contact byte zero the fall reaches the original floor at 677 before requesting message $1D. The grounded control with +$38=$C0 clears bit six, sends attachment step six and waits with +$38=$80. Restoring bit six allows the message. Those gates converge at $29:AE0A. The already grounded direct route calls $04:BCBA before changing the pose. Both routes set +$34 bit six when the unsigned player X is greater than or equal to the body X, clearing it otherwise.
- The trials control the player, weapon placement, loader completion and conversation acknowledgement. They do not time a real dialogue. X2BossesModule lacks a Violen registration. Keep the roaming selector alive after the body disappears, and do not route this outcome to the common fortress victory.
