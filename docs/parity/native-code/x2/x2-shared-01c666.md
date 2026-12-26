# X2 — Pararoid S-38 chassis attachment and delayed pose selection

Entry `$01:C666` at file offset `$00C666` in the unheadered image. The last $01:C828 directory word enters here at substep ten. The same target also appears at $01:C5FD in the other body route. A8/X8 and DBR=$06 on entry and return. D is the body and +$3C a word pointing at the chassis. The outer indirect JSR selects an attachment phase by +$39. After every return the body copies only the two integer coordinates. A second dispatcher in the active phase delays the chassis pose request until the next parent visit.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Body D | +$04 | 6 | X fraction and integer word followed by Y fraction and integer word. Only the integer words follow the chassis. | `01:C672`, `01:C677` |
| Body D | +$11 | 1 | Bit six mirrors the active chassis. Other bits survive the merge. | `01:C6C7`, `01:C6D0` |
| Body D | +$20 | 2 | Collision descriptor switched from $06:C320 to $06:C33E. | `01:C6A3`, `01:C6A6` |
| Body D | +$26 | 3 | Contact damage, HP and following byte. Save HP, set damage to four and clear the third byte. | `01:C6AA`, `01:C6B0`, `01:C6B4` |
| Body D | +$33 | 1 | Damage gate incremented at attachment, cleared on the end marker and conditionally incremented in the active phase. | `01:C68F`, `01:C69F`, `01:C6D9` |
| Body D | +$39 | 1 | Even attachment phase 0, 2 or 4. | `01:C666`, `01:C684`, `01:C6B8` |
| Body D | +$3C | 2 | Low WRAM chassis pointer. The first free slot in the fixture is $0D58. | `01:C66D`, `01:C688`, `01:C6C9`, `01:C6F0` |
| Body D | +$3E | 1 | One pending pose change. Sampling and consumption occur on different visits. | `01:C6BA`, `01:C6DD`, `01:C6FC`, `01:C705`, `01:C70E`, `01:C717`, `01:C71A`, `01:C723` |
| Chassis linked by +$3C | +$37 | 3 | Pose, comparison byte, and status whose bit zero gates the parent increment. | `01:C6D2`, `01:C6F2`, `01:C6F5` |
| WRAM bank $7F | $CDB7 | 1 | Saved HP on attachment completion. | `01:C6AC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:C67C` | `82 C6` | `01` | `01:C682` | `01:C668` | Wake and attach. |
| `01:C67E` | `9B C6` | `01` | `01:C69B` | `01:C668` | Wait for the end marker. |
| `01:C680` | `C3 C6` | `01` | `01:C6C3` | `01:C668` | Mirror the active chassis and dispatch the saved pose. |
| `01:C6A4` | `3E C3` | `06` | `06:C33E` | `01:C6A3` | Active descriptor in DBR $06. |
| `01:C6E2` | `EE C6` | `01` | `01:C6EE` | `01:C6DF` | Sample chassis pose. |
| `01:C6E4` | `FF C6` | `01` | `01:C6FF` | `01:C6DF` | Consume pending byte 2. |
| `01:C6E6` | `08 C7` | `01` | `01:C708` | `01:C6DF` | Consume pending byte 4. |
| `01:C6E8` | `11 C7` | `01` | `01:C711` | `01:C6DF` | Consume pending byte 6. |
| `01:C6EA` | `1A C7` | `01` | `01:C71A` | `01:C6DF` | Consume pending byte 8. |
| `01:C6EC` | `1D C7` | `01` | `01:C71D` | `01:C6DF` | Consume pending byte 10. |
| `01:C698` | `90 C6 08` | encoded | `08:C690` | `01:C697` | Select script $1A, preserving the wide index registers. |
| `01:C6BF` | `90 C6 08` | encoded | `08:C690` | `01:C6BE` | Select script $1B before returning to the integer coordinate copy. |
| `01:C702` | `90 C6 08` | encoded | `08:C690` | `01:C701` | Set the parent animation before the outer advance. |
| `01:C70B` | `90 C6 08` | encoded | `08:C690` | `01:C70A` | Set the parent animation before the outer advance. |
| `01:C714` | `90 C6 08` | encoded | `08:C690` | `01:C713` | Set the parent animation before the outer advance. |
| `01:C720` | `90 C6 08` | encoded | `08:C690` | `01:C71F` | Set the parent animation before the outer advance. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:C666

Call the indexed attachment phase then copy the chassis integer coordinates.

```asm
; Source    M   X   Instruction       Interpretation
01:C666   8   8   LDX $39
01:C668   8   8   JSR ($C67C,X)     ; Three program-bank words, indexed by even byte offset.
01:C66B   8   8   REP #$30          ; Both widths become 16 before loading the link and integer fields.
01:C66D  16  16   LDX $3C
01:C66F  16  16   LDA $0005,X
01:C672  16  16   STA $05           ; Replace only X integer, keeping the body fraction at +$04.
01:C674  16  16   LDA $0008,X
01:C677  16  16   STA $08           ; Replace only Y integer, keeping +$07.
01:C679  16  16   SEP #$30          ; Return in A8/X8 independent of the selected path.
01:C67B   8   8   RTS
```

### 01:C682

Phase zero wakes the linked actor and enters the marker test.

```asm
; Source    M   X   Instruction       Interpretation
01:C682   8   8   LDA #$02
01:C684   8   8   STA $39           ; Publish phase two before signaling the chassis.
01:C686   8   8   REP #$10
01:C688   8  16   LDX $3C
01:C68A   8  16   INC $000E,X       ; Increment the linked +$0E byte. In the first room its low bit becomes one.
01:C68D   8  16   SEP #$20
01:C68F   8  16   INC $33           ; Increment the body gate from one to two.
01:C691   8  16   LDA #$06
01:C693   8  16   STA $12           ; Set +$12 to six.
01:C695   8  16   LDA #$1A
01:C697   8  16   JSL $08C690       ; Select script $1A, preserving the wide index registers.
```

### 01:C69B

Phase two tests the existing marker. The first fallthrough from $C697 has X16. Later direct entries have X8 as listed. No operand depends on X width in this span.

```asm
; Source    M   X   Instruction       Interpretation
01:C69B   8   8   LDA $0F
01:C69D   8   8   BPL $01:C6C2      ; Continue waiting while the sign bit is clear.
01:C69F   8   8   STZ $33           ; Clear the gate before replacing the collision descriptor.
01:C6A1   8   8   REP #$20
01:C6A3  16   8   LDA #$C33E        ; DBR $06 supplies the new descriptor bank.
01:C6A6  16   8   STA $20
01:C6A8  16   8   SEP #$20
01:C6AA   8   8   LDA $27
01:C6AC   8   8   STA $7FCDB7       ; Save the current HP byte before setting contact damage to four.
01:C6B0   8   8   LDA #$04
01:C6B2   8   8   STA $26
01:C6B4   8   8   STZ $28
01:C6B6   8   8   LDA #$04          ; Enter active phase four with a clear pending request.
01:C6B8   8   8   STA $39
01:C6BA   8   8   STZ $3E
01:C6BC   8   8   LDA #$1B
01:C6BE   8   8   JSL $08C690       ; Select script $1B before returning to the integer coordinate copy.
01:C6C2   8   8   RTS
```

### 01:C6C3

Phase four mirrors direction and consumes the prior pending request.

```asm
; Source    M   X   Instruction       Interpretation
01:C6C3   8   8   REP #$10
01:C6C5   8  16   LDA #$40
01:C6C7   8  16   TRB $11           ; Clear only bit six in the parent.
01:C6C9   8  16   LDX $3C
01:C6CB   8  16   LDA $0011,X
01:C6CE   8  16   AND #$40
01:C6D0   8  16   TSB $11           ; Merge the corresponding bit from the chassis.
01:C6D2   8  16   LDA $0039,X
01:C6D5   8  16   AND #$01
01:C6D7   8  16   BEQ $01:C6DB      ; A clear chassis low bit skips the gate increment.
01:C6D9   8  16   INC $33
01:C6DB   8  16   SEP #$10          ; Narrow both index registers before loading a byte offset.
01:C6DD   8   8   LDX $3E
01:C6DF   8   8   JMP ($C6E2,X)     ; Tail dispatch, so each RTS returns to $C66B.
```

### 01:C6EE

No pending request. Sample the two linked pose bytes.

```asm
; Source    M   X   Instruction       Interpretation
01:C6EE   8   8   REP #$10
01:C6F0   8  16   LDX $3C
01:C6F2   8  16   LDA $0037,X       ; Read +$37 from the chassis.
01:C6F5   8  16   CMP $0038,X       ; Compare with +$38 in the same slot.
01:C6F8   8  16   SEP #$10
01:C6FA   8   8   BEQ $01:C6FE      ; SEP preserves Z. Equal bytes end the call without a new request.
01:C6FC   8   8   STA $3E           ; Save the current even byte for the next dispatch.
01:C6FE   8   8   RTS
```

### 01:C6FF

Apply script $1B.

```asm
; Source    M   X   Instruction       Interpretation
01:C6FF   8   8   LDA #$1B
01:C701   8   8   JSL $08C690       ; Set the parent animation before the outer advance.
01:C705   8   8   STZ $3E           ; Return to sampling on the following visit.
01:C707   8   8   RTS
```

### 01:C708

Apply script $1D.

```asm
; Source    M   X   Instruction       Interpretation
01:C708   8   8   LDA #$1D
01:C70A   8   8   JSL $08C690       ; Set the parent animation before the outer advance.
01:C70E   8   8   STZ $3E           ; Return to sampling on the following visit.
01:C710   8   8   RTS
```

### 01:C711

Apply script $1E.

```asm
; Source    M   X   Instruction       Interpretation
01:C711   8   8   LDA #$1E
01:C713   8   8   JSL $08C690       ; Set the parent animation before the outer advance.
01:C717   8   8   STZ $3E           ; Return to sampling on the following visit.
01:C719   8   8   RTS
```

### 01:C71D

Apply script $1F.

```asm
; Source    M   X   Instruction       Interpretation
01:C71D   8   8   LDA #$1F
01:C71F   8   8   JSL $08C690       ; Set the parent animation before the outer advance.
01:C723   8   8   STZ $3E           ; Return to sampling on the following visit.
01:C725   8   8   RTS
```

### 01:C71A

Byte offset eight consumes the request alone.

```asm
; Source    M   X   Instruction       Interpretation
01:C71A   8   8   STZ $3E           ; Clear +$3E and return with the current script unchanged.
01:C71C   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-actor-pararoid-s38.md`
- `docs/parity/native-code/x2/x2-actor-15.md`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Arena.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Junk.cs`
- `XSharp.Tests/PararoidS38OpeningTests.cs`
- `tools/parity/test_x2_bank01_handoffs.py`

## Open questions

- The first-room regression runs the complete ordinary enemy pass, including the newly allocated chassis after the body. On fixture frame 2535 the body is still at (3017.75,443.25). Frame 2536 copies integer (3022,444), preserving fractions (192,64)/256. Frame 2547 ends with a negative marker. Frame 2548 opens the damage gate, saves 36 to $7F:CDB7, and selects the next script. These frame numbers extend the opening fixture with controlled CPU visits.
- Force each even chassis pose from two through ten. Equal current and comparison bytes leave the request clear. A change writes +$3E on one parent visit. Even if the chassis changes back, the next visit consumes that saved request. Pose eight clears the request without selecting a script. Low bit one at chassis +$39 increments the parent gate, including a byte wrap from 255 to zero.
- PararoidS38Arena.AdvanceAttachment retains parent fractions and checks the marker before advancing. PararoidS38Junk.UpdateBodyPose maps the same four selectors but compares previousPose against Motion.Pose after Motion.Advance. Check this ordering against the per-visit delay when the active combat path changes poses. This local probe does not establish a visible timing difference, linked-slot loss behavior or an X1/X3 equivalent.
