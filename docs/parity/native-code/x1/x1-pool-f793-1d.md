# X1 — Launch Octopus vortex, hostile selector $1D

X1 USA uses an eight-slot hostile pool for the Launch Octopus vortex. The boss prepares its attack before searching for a free projectile slot. A successful allocation copies integer X and a direct-page link. The child anchors Y to camera top + 80 once, waits for an opening marker, moves the player horizontally by 1.5 pixels per active update, then checks the owner. Losing the owner condition allows one final pull before the closing phase. The intact-arm decision rows each contain the whirlpool attack. The disarmed rows contain no such choice.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Hostile slot | +$00 | 1 | Allocated status one. The normal scan tests nonzero and the restricted scan requires bit 7 for an update. | `81:C723`, `80:D4AB`, `80:D4CC`, `82:83A5` |
| Hostile slot | +$01 | 1 | Even routine-table offset, normally 0, 2, 4 and 6 in order. | `87:83FF`, `87:840E`, `87:8449`, `87:84BC` |
| Hostile slot | +$05 | 2 | Integer vortex X inherited once from the boss. Used for comparison, not reloaded from the link. | `81:C736`, `87:8477`, `80:D4EB` |
| Hostile slot | +$08 | 2 | Integer vortex Y initialized once to camera top plus 80. | `87:8439`, `80:D4EF` |
| Hostile slot | +$0A | 1 | Selector $1D within the hostile table. | `81:C728`, `80:D4F9` |
| Hostile slot | +$0C | 2 | Owner direct-page pointer in low WRAM, stored on allocation and read as word-sized X. | `81:C739`, `81:C73A`, `87:84A4` |
| Hostile slot | +$0E | 1 | Bit 7 cleared before dispatch. The restricted pass checks it when skipping a positive-status record. | `80:D4F7`, `80:D4D3` |
| Hostile slot | +$0F | 1 | Sequence marker. Bit 7 triggers the opening transition or closing retirement. | `87:8443`, `87:8445`, `87:84CC`, `87:84CE` |
| Hostile slot | +$11 | 1 | Facing bit $40 inherited on allocation. Initialization ORs additional attribute bits. | `81:C72F`, `87:8422` |
| Hostile slot | +$12 | 1 | Zero priority offset passed to the camera service. | `87:8424` |
| Hostile slot | +$16 | 1 | Common setup selector $77 stored before the first setup call. | `87:8428` |
| Hostile slot | +$22 | 2 | Previous integer X from the full scan. | `80:D4ED` |
| Hostile slot | +$24 | 2 | Previous integer Y from the full scan. | `80:D4F1` |
| Hostile slot | +$28 | 1 | Cleared at setup. No later read in the private vortex path. | `87:8410` |
| Hostile slot | +$37 | 1 | Pulse interval shared between offsets two and four. First expiry after two decrements, then every 30. | `87:8414`, `87:8451`, `87:8457`, `87:8467`, `87:846D` |
| Launch Octopus owner | +$02 | 1 | Attack table offset. The whirlpool uses two. | `81:C534`, `81:CA30` |
| Launch Octopus owner | +$03 | 1 | Attack substate. Offset four has been assigned even if allocation fails. | `81:C6FB`, `81:C75D`, `81:C78F`, `81:C694`, `81:C6A7`, `81:C87F` |
| Launch Octopus owner | +$05 | 2 | Integer X copied into the new projectile. | `81:C734` |
| Launch Octopus owner | +$11 | 1 | Source of direction bit 6. | `81:C72B`, `81:C72D` |
| Launch Octopus owner | +$1A | 2 | Signed horizontal jump speed. Cleared before the allocation attempt. | `81:C6E4`, `81:C70E` |
| Launch Octopus owner | +$1C | 2 | Upward-positive velocity, tested by the sign byte before spawning. | `81:C6F5`, `81:C70C`, `81:C757` |
| Launch Octopus owner | +$1E | 1 | Vertical speed decrement 44 subpixels per update on the jump. | `81:C6D4`, `81:C890` |
| Launch Octopus owner | +$20 | 2 | Collider pointer in bank $86 replaced before the spawn attempt. | `81:C713`, `81:C897` |
| Launch Octopus owner | +$27 | 1 | Health with bit 7 excluded by the linked child. | `87:84A6`, `87:84A9` |
| Launch Octopus owner | +$28 | 1 | Owner weapon resistance row. The extended flag gives this row priority over recovery. | `81:C547`, `81:C549` |
| Launch Octopus owner | +$2B | 1 | Collision bits 2 and 3 select floor and upper contact paths respectively. | `81:C74C`, `81:C74E`, `81:C877`, `81:C879` |
| Launch Octopus owner | +$34 | 2 | Byte $48 written at the start of descent. A successful capture replaces both bytes with $01E1. | `81:C705`, `81:C7A0` |
| Launch Octopus owner | +$36 | 1 | Nonzero selects the three decision rows that contain no whirlpool choice. | `81:CA1A`, `81:CA1C` |
| Launch Octopus owner | +$37 | 1 | Decision row offset used only by the owner. The child counter at the same offset is independent. | `81:CA21`, `81:CA2A` |
| Launch Octopus owner | +$39 | 1 | Vortex sustain flag. Set before allocation, cleared on capture and checked by the child alongside HP. | `81:C719`, `81:C7A8`, `87:84AD`, `81:C881` |
| Launch Octopus owner | +$3A | 1 | Extended-mode flag controls the owner resistance override independently of the +$39 sustain flag. | `81:C71B`, `81:C541`, `81:C883` |
| Low WRAM | $0BAC | 3 | Player 16.8 X. Add or subtract $0180 in the low pair and propagate any carry or borrow at $0BAE. | `87:8480`, `87:8484`, `87:8487`, `87:848C`, `87:8491`, `87:8495`, `87:8498`, `87:849D` |
| Low WRAM | $0BAD | 2 | Player integer X. Exact equality skips the displacement. | `87:8479`, `87:847C` |
| Low WRAM | $1E50 | 2 | Camera top sampled on child initialization. | `87:8432` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D4B0` | `E9 D4` | `80` | `80:D4E9` | `80:D4AF` | Full scan local dispatch. |
| `80:D4CF` | `F3 D4` | `80` | `80:D4F3` | `80:D4CE` | Restricted entry below position snapshots. |
| `80:F7CD` | `85 F8` | `80` | `80:F885` | `80:D4FD` | Bank $80 word table at $F793 indexed by twice the hostile selector. |
| `80:F886` | `FF 83 87` | encoded | `87:83FF` | `80:F885` | Complete three-byte JSL operand for the vortex bridge. |
| `87:8404` | `0C 84` | `87` | `87:840C` | `87:8401` | Offset zero initializes the slot. |
| `87:8406` | `3F 84` | `87` | `87:843F` | `87:8401` | Offset two waits for the opening marker. |
| `87:8408` | `63 84` | `87` | `87:8463` | `87:8401` | Offset four pulls the player before checking the owner. |
| `87:840A` | `C8 84` | `87` | `87:84C8` | `87:8401` | Offset six waits for the closing marker and releases. |
| `87:842D` | `07 8F 84` | encoded | `84:8F07` | `87:842C` | Initialize selector zero. The helper restores caller status. |
| `87:8440` | `EA 8E 84` | encoded | `84:8EEA` | `87:843F` | Predecrement +$13 and update +$0F on a sequence advance. |
| `87:844E` | `07 8F 84` | encoded | `84:8F07` | `87:844D` | Start selector one on the opening marker. |
| `87:8464` | `EA 8E 84` | encoded | `84:8EEA` | `87:8463` | Advance the sequence during active pull. |
| `87:84C1` | `07 8F 84` | encoded | `84:8F07` | `87:84C0` | Start selector two when the owner no longer qualifies. |
| `87:84C9` | `EA 8E 84` | encoded | `84:8EEA` | `87:84C8` | Advance the closing sequence before testing the sign bit. |
| `87:84D1` | `A3 83 82` | encoded | `82:83A3` | `87:84D0` | Retire the direct-page record. |
| `87:843C` | `B4 80 82` | encoded | `82:80B4` | `87:843B` | Camera check uses X relative to $1E4D in [-32,287] and Y relative to $1E50 in [-16,239]. Outside clears +$0E and leaves the controller alive. |
| `81:C71E` | `58 83 82` | encoded | `82:8358` | `81:C71D` | Hostile allocation for the Launch Octopus attack. |
| `81:C711` | `11 C6` | `86` | `86:C611` | `81:C710` | Bank $86 body collider word installed before the allocation request. |
| `81:C699` | `A5 C6` | `81` | `81:C6A5` | `81:C696` | Offset zero sets up a targeted jump. |
| `81:C69B` | `E9 C6` | `81` | `81:C6E9` | `81:C696` | Offset two detects descent and attempts vortex allocation. |
| `81:C69D` | `40 C7` | `81` | `81:C740` | `81:C696` | Offset four checks the floor and capture conditions. |
| `81:C69F` | `AB C7` | `81` | `81:C7AB` | `81:C696` | Offset six keeps the captured player positioned under the boss. |
| `81:C6A1` | `6B C8` | `81` | `81:C86B` | `81:C696` | Offset eight clears sustain on upper contact. |
| `81:C6A3` | `9C C8` | `81` | `81:C89C` | `81:C696` | Offset ten returns to attack selection after landing. |
| `81:C895` | `07 C6` | `86` | `86:C607` | `81:C894` | Normal bank-$86 collider after the extended attack. |
| `81:C432` | `30 C5` | `81` | `81:C530` | `81:C42B` | Owner primary offset $04 in the body mode table. |
| `81:C5D9` | `94 C6` | `81` | `81:C694` | `81:C536` | Owner attack offset two dispatches the six-step whirlpool branch. |
| `81:C8B3` | `F7 C9` | `81` | `81:C9F7` | `81:C8B2` | Choose another attack after the landing condition. |
| `81:CA24` | `86 90 84` | encoded | `84:9086` | `81:CA23` | Return the random byte for the attack choice. |
| `80:F901` | `EA F9` | `80` | `80:F9EA` | `80:D55A` | The enemy directory at $F8F3 maps type 3 ID seven to the body bridge. |
| `80:F9EB` | `29 C4 81` | encoded | `81:C429` | `80:F9EA` | Body controller selected independently from the vortex. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D4A3

Visit eight hostile records with direct page set to each slot in turn.

```asm
; Source    M   X   Instruction       Interpretation
80:D4A3   8   8   REP #$20
80:D4A5  16   8   LDA #$1428        ; The normal scan starts at $1428.
80:D4A8  16   8   TCD
80:D4A9  16   8   SEP #$30
80:D4AB   8   8   LDA $00
80:D4AD   8   8   BEQ $80:D4B2      ; Skip a zero status.
80:D4AF   8   8   JSR $D4E9         ; Enter the full dispatch including integer coordinate snapshots.
80:D4B2   8   8   REP #$21
80:D4B4  16   8   TDC
80:D4B5  16   8   ADC #$0040        ; Advance by $40 bytes.
80:D4B8  16   8   CMP #$1628        ; Stop before $1628.
80:D4BB  16   8   BCC $80:D4A8
80:D4BD  16   8   SEP #$30
80:D4BF   8   8   RTS
```

### 80:D4C0

A restricted scan can enter the same dispatcher below the snapshot code.

```asm
; Source    M   X   Instruction       Interpretation
80:D4C0   8   8   REP #$20
80:D4C2  16   8   LDA #$1228        ; This pass starts earlier at $1228. It includes the eight hostile slots.
80:D4C5  16   8   TCD
80:D4C6  16   8   SEP #$30
80:D4C8   8   8   LDA $00
80:D4CA   8   8   BEQ $80:D4DB
80:D4CC   8   8   BPL $80:D4D3      ; Only negative status reaches $D4F3. A positive status takes a visibility-only path.
80:D4CE   8   8   JSR $D4F3         ; Skip the position copies and clear the eligibility bit before dispatch.
80:D4D1   8   8   BRA $80:D4DB
```

### 80:D4D3

Handle the restricted visibility branch and slot advance.

```asm
; Source    M   X   Instruction       Interpretation
80:D4D3   8   8   LDA $0E
80:D4D5   8   8   BPL $80:D4DB      ; Only bit 7 of +$0E selects this helper.
80:D4D7   8   8   JSL $8280B4
80:D4DB   8   8   REP #$21
80:D4DD  16   8   TDC
80:D4DE  16   8   ADC #$0040
80:D4E1  16   8   CMP #$1628        ; Both passes use the same exclusive upper bound.
80:D4E4  16   8   BCC $80:D4C5
80:D4E6  16   8   SEP #$30
80:D4E8   8   8   RTS
```

### 80:D4E9

Dispatch by doubled local selector using bank $80 words.

```asm
; Source    M   X   Instruction       Interpretation
80:D4E9   8   8   REP #$20
80:D4EB  16   8   LDA $05
80:D4ED  16   8   STA $22           ; Save integer X and Y at +$22 and +$24.
80:D4EF  16   8   LDA $08
80:D4F1  16   8   STA $24
80:D4F3  16   8   SEP #$20          ; Ensure byte A for the selector even when entering after word copies.
80:D4F5   8   8   LDA #$80
80:D4F7   8   8   TRB $0E           ; Clear only bit 7 of +$0E.
80:D4F9   8   8   LDA $0A
80:D4FB   8   8   ASL A
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; ID $1D doubles to $3A and selects $80:F7CD.
```

### 80:D546

Resolve the placed type 3 body separately from the hostile slot.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24
80:D550  16   8   SEP #$20          ; Return to byte A for both the full and restricted callers.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E
80:D556   8   8   LDA $0A           ; The body selector is $07.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Twice seven selects the word at $F901.
```

### 80:F885

Call the bank $87 controller and unwind the original local JSR.

```asm
; Source    M   X   Instruction       Interpretation
80:F885   8   8   JSL $8783FF       ; The JSL uses bank $87 explicitly and its RTL target is the following RTS.
80:F889   8   8   RTS
```

### 80:F9EA

Enter the owner controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F9EA   8   8   JSL $81C429       ; Launch Octopus uses a long entry in bank $81.
80:F9EE   8   8   RTS
```

### 81:C429

Select the owner mode before attack dispatch.

```asm
; Source    M   X   Instruction       Interpretation
81:C429   8   8   LDX $01
81:C42B   8   8   JMP ($C42E,X)     ; Primary offset four selects the combat branch.
```

### 81:C530

Launch Octopus dispatches the currently selected attack.

```asm
; Source    M   X   Instruction       Interpretation
81:C530   8   8   LDA $33
81:C532   8   8   TSB $11
81:C534   8   8   LDX $02           ; The chooser stores the already doubled offset in +$02.
81:C536   8   8   JSR ($C5D7,X)     ; Offset two selects the vortex attack. Its local RTS resumes at $C539.
```

### 81:C539

Resolve the owner resistance row after the attack returns.

```asm
; Source    M   X   Instruction       Interpretation
81:C539   8   8   LDA #$0C
81:C53B   8   8   LDX $3C           ; The default is row twelve, with row five on the +$3C path.
81:C53D   8   8   BEQ $81:C541
81:C53F   8   8   LDA #$05
81:C541   8   8   LDX $3A           ; The +$3A setting made before allocation overrides both when nonzero.
81:C543   8   8   BEQ $81:C547
81:C545   8   8   LDA #$00
81:C547   8   8   STA $28           ; Store row zero in the extended case, even if the projectile pool was full.
81:C549   8   8   JSL $849B43       ; Submit that row to the weapon check.
```

### 81:C694

Dispatch the Launch Octopus whirlpool attack steps.

```asm
; Source    M   X   Instruction       Interpretation
81:C694   8   8   LDX $03           ; Use +$03 directly as the byte offset.
81:C696   8   8   JMP ($C699,X)     ; The six local targets cover the jump, descent, capture, rise and return.
```

### 81:C6A5

Aim the jump toward the player before the descent trigger.

```asm
; Source    M   X   Instruction       Interpretation
81:C6A5   8   8   LDA #$02
81:C6A7   8   8   STA $03           ; Advance to step two.
81:C6A9   8   8   JSL $84AC9B       ; Face the player.
81:C6AD   8   8   LDA #$01
81:C6AF   8   8   JSR $CA35
81:C6B2   8   8   REP #$20
81:C6B4  16   8   LDA $0BAD
81:C6B7  16   8   SEC
81:C6B8  16   8   SBC $05           ; Compute the magnitude of player X minus boss X.
81:C6BA  16   8   BCS $81:C6C0
81:C6BC  16   8   EOR #$FFFF
81:C6BF  16   8   INC A
81:C6C0  16   8   XBA
81:C6C1  16   8   AND #$FF00        ; XBA and the mask retain the low distance byte in the high byte of the numerator.
81:C6C4  16   8   STA $4204         ; Load the SNES dividend register.
81:C6C7  16   8   LDA #$002A
81:C6CA  16   8   STA $4206         ; Divide by 42 to obtain horizontal speed in subpixels.
81:C6CD  16   8   LDA #$0720
81:C6D0  16   8   STA $1C           ; Start at 1824 subpixels upward.
81:C6D2  16   8   LDX #$2C
81:C6D4  16   8   STX $1E           ; Subtract 44 per movement update. Ignoring external corrections, speed is +20 after 41 and -24 after 42.
81:C6D6  16   8   NOP
81:C6D7  16   8   LDA $10
81:C6D9  16   8   ASL A
81:C6DA  16   8   ASL A
81:C6DB  16   8   LDA $4214         ; Read the quotient. The two shifts of +$10 left the direction in carry.
81:C6DE  16   8   BCS $81:C6E4
81:C6E0  16   8   EOR #$FFFF
81:C6E3  16   8   INC A
81:C6E4  16   8   STA $1A           ; Store the signed horizontal speed.
81:C6E6  16   8   SEP #$20
81:C6E8   8   8   RTS
```

### 81:C6E9

Arm the vortex attack only after the boss vertical speed becomes negative.

```asm
; Source    M   X   Instruction       Interpretation
81:C6E9   8   8   JSL $848EEA       ; Advance the owner before the movement and collision helpers.
81:C6ED   8   8   JSL $8281E8       ; Subtract the byte at +$1E from VY and move before checking the sign.
81:C6F1   8   8   JSL $8491BE
81:C6F5   8   8   LDA $1D
81:C6F7   8   8   BPL $81:C73F      ; While the sign byte of upward velocity is nonnegative, return without spawning.
81:C6F9   8   8   LDA #$04
81:C6FB   8   8   STA $03           ; Set owner substate four before trying to obtain a projectile slot.
81:C6FD   8   8   LDA #$07
81:C6FF   8   8   JSL $848F07
81:C703   8   8   LDA #$48
81:C705   8   8   STA $34           ; Write $48 at +$34. The descent branch does not test this byte as a vortex lifetime.
81:C707   8   8   REP #$20
81:C709  16   8   LDA #$FF00
81:C70C  16   8   STA $1C           ; Select vertical speed -256 and zero horizontal speed.
81:C70E  16   8   STZ $1A
81:C710  16   8   LDA #$C611
81:C713  16   8   STA $20           ; Replace the body collider pointer with $C611. A failed allocation leaves this change in place.
81:C715  16   8   SEP #$20
81:C717   8   8   LDA #$01
81:C719   8   8   STA $39           ; Set the child sustain byte +$39 and the neighboring +$3A to one.
81:C71B   8   8   STA $3A
81:C71D   8   8   JSL $828358       ; The allocator returns byte A and a word index, with Z indicating success.
```

### 81:C721

Initialize a single vortex if a hostile record is free.

```asm
; Source    M   X   Instruction       Interpretation
81:C721   8  16   BNE $81:C73D      ; On failure skip all child writes and normalize register widths. There is no retry here.
81:C723   8  16   INC $0000,X       ; Only increment the low status byte, leaving the primary state zero.
81:C726   8  16   LDA #$1D
81:C728   8  16   STA $000A,X       ; Set the hostile selector to $1D.
81:C72B   8  16   LDA $11
81:C72D   8  16   AND #$40
81:C72F   8  16   STA $0011,X       ; Copy only the facing bit from the boss.
81:C732   8  16   REP #$20
81:C734  16  16   LDA $05
81:C736  16  16   STA $0005,X       ; Copy the integer X word. The owner supplies neither a Y word nor fractional bytes.
81:C739  16  16   TDC               ; Read the current direct-page register in word A.
81:C73A  16  16   STA $000C,X       ; Store it as a two-byte owner address at child +$0C.
```

### 81:C73D

Return to the boss attack caller.

```asm
; Source    M   X   Instruction       Interpretation
81:C73D  16  16   SEP #$30          ; Both outcomes leave M and X at eight bits after this SEP. The failed search arrives with byte A.
81:C73F   8   8   RTS
```

### 81:C740

Sustained attack checks the owner collision result before attempting a capture.

```asm
; Source    M   X   Instruction       Interpretation
81:C740   8   8   JSL $848EEA
81:C744   8   8   JSL $82825D       ; Integrate boss movement with the separate shared helper.
81:C748   8   8   JSL $8491BE
81:C74C   8   8   LDA $2B
81:C74E   8   8   AND #$04
81:C750   8   8   BEQ $81:C766      ; If +$2B bit 2 is clear, test for player capture.
81:C752   8   8   REP #$20
81:C754  16   8   LDA #$0200
81:C757  16   8   STA $1C           ; The alternate path gives the boss upward velocity $0200.
81:C759  16   8   SEP #$20
81:C75B   8   8   LDA #$08
81:C75D   8   8   STA $03           ; Select offset eight. This branch does not itself clear +$39.
81:C75F   8   8   LDA #$08
81:C761   8   8   JSL $848F07
81:C765   8   8   RTS
```

### 81:C766

A successful player capture clears the owner sustain byte.

```asm
; Source    M   X   Instruction       Interpretation
81:C766   8   8   LDA $0BCF
81:C769   8   8   AND #$7F
81:C76B   8   8   BEQ $81:C7AA      ; Require positive HP after masking the high bit.
81:C76D   8   8   LDA $0C32
81:C770   8   8   ORA $1F0C
81:C773   8   8   BNE $81:C7AA      ; Either nonzero restriction byte prevents the capture.
81:C775   8   8   REP #$10
81:C777   8  16   LDX #$0BA8        ; Use a wide player address in X for the overlap call.
81:C77A   8  16   JSL $849C0E
81:C77E   8  16   SEP #$10
81:C780   8   8   BCC $81:C7AA      ; Carry clear leaves the attack unchanged.
81:C782   8   8   REP #$20
81:C784  16   8   LDA $0BB0
81:C787  16   8   CMP $08
81:C789  16   8   SEP #$20
81:C78B   8   8   BCC $81:C7AA      ; Require player integer Y at least owner Y.
81:C78D   8   8   LDA #$06
81:C78F   8   8   STA $03           ; Select offset six and call the capture helper.
81:C791   8   8   JSL $849F14
81:C795   8   8   LDA #$09
81:C797   8   8   JSL $848F07
81:C79B   8   8   REP #$20
81:C79D  16   8   LDA #$01E1
81:C7A0  16   8   STA $34           ; Set a word counter to $01E1.
81:C7A2  16   8   SEP #$20
81:C7A4   8   8   LDA #$20
81:C7A6   8   8   STA $3B
81:C7A8   8   8   STZ $39           ; Clear +$39. The child tests this byte only after applying horizontal pull.
81:C7AA   8   8   RTS
```

### 81:C7AB

Capture holds the player before checking escape inputs.

```asm
; Source    M   X   Instruction       Interpretation
81:C7AB   8   8   REP #$20
81:C7AD  16   8   LDA $05
81:C7AF  16   8   STA $0BAD         ; Overwrite integer player X with boss X. The vortex edits the low two bytes at $0BAC separately.
81:C7B2  16   8   LDA $08
81:C7B4  16   8   CLC
81:C7B5  16   8   ADC #$0020
81:C7B8  16   8   STA $0BB0         ; Place the player 32 pixels below the boss.
81:C7BB  16   8   SEP #$20
81:C7BD   8   8   JSL $848EEA
81:C7C1   8   8   LDA $0BE3
81:C7C4   8   8   AND #$EF          ; Exclude bit 4 before combining the two input bytes.
81:C7C6   8   8   ORA $0BE2
81:C7C9   8   8   REP #$20
81:C7CB  16   8   BEQ $81:C7DA      ; No input bypasses the extra timer subtraction.
```

### 81:C86B

Clear vortex sustain on the owner rise path.

```asm
; Source    M   X   Instruction       Interpretation
81:C86B   8   8   JSL $82825D
81:C86F   8   8   JSL $848EEA
81:C873   8   8   JSL $8491BE
81:C877   8   8   LDA $2B
81:C879   8   8   AND #$08
81:C87B   8   8   BEQ $81:C89B      ; Remain in this step until +$2B bit 3 is set.
81:C87D   8   8   LDA #$0A
81:C87F   8   8   STA $03           ; Advance to offset ten.
81:C881   8   8   STZ $39           ; Clear the owner flag checked by the child, even on the branch without capture.
81:C883   8   8   STZ $3A
81:C885   8   8   LDA #$01
81:C887   8   8   JSR $CA35
81:C88A   8   8   STZ $1C           ; Clear both velocity bytes before restoring acceleration.
81:C88C   8   8   STZ $1D
81:C88E   8   8   LDA #$2C
81:C890   8   8   STA $1E
81:C892   8   8   REP #$20
81:C894  16   8   LDA #$C607
81:C897  16   8   STA $20           ; Restore the collider pointer to $C607.
81:C899  16   8   SEP #$20
81:C89B   8   8   RTS
```

### 81:C89C

Fall back to the attack selection path.

```asm
; Source    M   X   Instruction       Interpretation
81:C89C   8   8   JSL $84AC9B
81:C8A0   8   8   JSL $848EEA
81:C8A4   8   8   JSL $8281E8
81:C8A8   8   8   JSL $8491BE
81:C8AC   8   8   LDA $2B
81:C8AE   8   8   AND #$04
81:C8B0   8   8   BEQ $81:C8B5      ; Without bit 2 of +$2B the owner simply returns.
81:C8B2   8   8   JMP $C9F7         ; Landing transfers to the chooser.
```

### 81:C8B5

Continue the return step until landing.

```asm
; Source    M   X   Instruction       Interpretation
81:C8B5   8   8   RTS               ; Return without selecting another attack.
```

### 81:C9F7

Select a physical row by horizontal range.

```asm
; Source    M   X   Instruction       Interpretation
81:C9F7   8   8   REP #$20
81:C9F9  16   8   LDA $05
81:C9FB  16   8   SEC
81:C9FC  16   8   SBC $0BAD         ; Use absolute integer distance between boss and player.
81:C9FF  16   8   BCS $81:CA05
81:CA01  16   8   EOR #$FFFF
81:CA04  16   8   INC A
81:CA05  16   8   CMP #$0080
81:CA08  16   8   SEP #$20
81:CA0A   8   8   BCS $81:CA14      ; Distances of at least 128 select row $20.
81:CA0C   8   8   CMP #$50
81:CA0E   8   8   BCS $81:CA18      ; Distances 80 through 127 select row $40.
81:CA10   8   8   LDA #$00          ; Distances below 80 use offset zero.
81:CA12   8   8   BRA $81:CA1A
```

### 81:CA14

Select the far-distance row.

```asm
; Source    M   X   Instruction       Interpretation
81:CA14   8   8   LDA #$20          ; Choose the second physical 32-byte row.
81:CA16   8   8   BRA $81:CA1A
```

### 81:CA18

Look up the attack offset using the low five random bits.

```asm
; Source    M   X   Instruction       Interpretation
81:CA18   8   8   LDA #$40          ; The third physical row covers the middle distance.
81:CA1A   8   8   LDX $36
81:CA1C   8   8   BEQ $81:CA21
81:CA1E   8   8   CLC
81:CA1F   8   8   ADC #$60          ; Nonzero +$36 selects the corresponding disarmed row by adding $60.
81:CA21   8   8   STA $37
81:CA23   8   8   JSL $849086
81:CA27   8   8   AND #$1F          ; Mask the random result to 0 through 31.
81:CA29   8   8   CLC
81:CA2A   8   8   ADC $37
81:CA2C   8   8   TAX
81:CA2D   8   8   LDA $C625,X       ; In $86:C625 the 32-entry near, far and middle rows contain 4, 14 and 6 choices of offset two respectively. All three disarmed rows contain none.
81:CA30   8   8   STA $02           ; Write the selected attack.
81:CA32   8   8   STZ $03           ; Reset the step byte before returning.
81:CA34   8   8   RTS
```

### 82:833B

Report a free slot in X.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; SEP #$22 sets Z and returns A to byte width without narrowing X.
82:833D   8  16   RTL
```

### 82:8358

Find the first free hostile slot.

```asm
; Source    M   X   Instruction       Interpretation
82:8358   8   8   REP #$30          ; Widen both registers to test the entire status word.
82:835A  16  16   LDX #$1428
82:835D  16  16   LDA $0000,X
82:8360  16  16   BEQ $82:833B      ; Jump to the shared success exit only for a zero word.
82:8362  16  16   TXA
82:8363  16  16   CLC
82:8364  16  16   ADC #$0040        ; Advance $40 bytes.
82:8367  16  16   TAX
82:8368  16  16   CPX #$1628        ; Stop before $1628.
82:836B  16  16   BCC $82:835D
82:836D  16  16   SEP #$20
82:836F   8  16   LDA #$01          ; Failure returns one with Z clear and X still wide.
82:8371   8  16   RTL
```

### 82:83A3

Clear the retired slot without freeing or rewriting the owner.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00           ; Zero words at +$00, +$02, +$0E and +$2C.
82:83A7  16   8   STZ $02
82:83A9  16   8   STZ $0E
82:83AB  16   8   STZ $2C
82:83AD  16   8   SEP #$20          ; Return with a byte accumulator. The link at +$0C is not zeroed by this service.
82:83AF   8   8   RTL
```

### 87:83FF

Select one of four controller states.

```asm
; Source    M   X   Instruction       Interpretation
87:83FF   8   8   LDX $01           ; Use the even primary state byte directly, without doubling.
87:8401   8   8   JMP ($8404,X)     ; Jump through four words in the program bank.
```

### 87:840C

Initialize the stationary vortex and its repeating counter.

```asm
; Source    M   X   Instruction       Interpretation
87:840C   8   8   LDA #$02
87:840E   8   8   STA $01           ; Advance +$01 to offset two.
87:8410   8   8   STZ $28           ; Clear +$28.
87:8412   8   8   LDA #$02
87:8414   8   8   STA $37           ; Set the first interval to two. This update does not decrement it.
87:8416   8   8   LDA $7F826B
87:841A   8   8   STA $18
87:841C   8   8   LDA $7F836B
87:8420   8   8   ORA #$20
87:8422   8   8   TSB $11           ; Merge the shared attribute byte and bit 5 with the inherited bits.
87:8424   8   8   STZ $12           ; Use priority offset zero.
87:8426   8   8   LDA #$77
87:8428   8   8   STA $16
87:842A   8   8   LDA #$00
87:842C   8   8   JSL $848F07       ; Pass selector zero to the common setup service.
87:8430   8   8   REP #$20
87:8432  16   8   LDA $1E50
87:8435  16   8   CLC
87:8436  16   8   ADC #$0050        ; Add 80 to the camera top in word A.
87:8439  16   8   STA $08           ; Set integer Y once. Updates do not recenter the slot when the camera moves.
87:843B  16   8   JML $8280B4       ; Tail-call the camera check, which normalizes A before returning.
```

### 87:843F

Advance the opening phase and decrement the shared counter.

```asm
; Source    M   X   Instruction       Interpretation
87:843F   8   8   JSL $848EEA       ; The marker tested next is the result of the current update.
87:8443   8   8   LDA $0F
87:8445   8   8   BPL $87:8451      ; If +$0F bit 7 is clear, stay in opening.
87:8447   8   8   LDA #$04
87:8449   8   8   STA $01           ; Select offset four for the next dispatch. This update still only handles the counter.
87:844B   8   8   LDA #$01
87:844D   8   8   JSL $848F07       ; Select sequence one.
87:8451   8   8   DEC $37           ; The same pulse count continues into the pull phase.
87:8453   8   8   BNE $87:845F
87:8455   8   8   LDA #$1E
87:8457   8   8   STA $37           ; At zero reload 30 and send control value $31.
87:8459   8   8   LDA #$31
87:845B   8   8   JSL $8088A2
87:845F   8   8   JML $8280B4       ; Both the zero and nonzero branches continue through camera eligibility.
```

### 87:8463

Pulse first, then test horizontal alignment and pull toward the left if needed.

```asm
; Source    M   X   Instruction       Interpretation
87:8463   8   8   JSL $848EEA
87:8467   8   8   DEC $37           ; Continue the same predecrement from opening.
87:8469   8   8   BNE $87:8475
87:846B   8   8   LDA #$1E
87:846D   8   8   STA $37           ; Reload 30 on expiry.
87:846F   8   8   LDA #$31
87:8471   8   8   JSL $8088A2       ; Request $31 before movement and owner tests.
87:8475   8   8   REP #$20
87:8477  16   8   LDA $05
87:8479  16   8   CMP $0BAD         ; Compare integer vortex X with player integer X. There is no Y or overlap check here.
87:847C  16   8   BEQ $87:84A0      ; Exact integer equality bypasses motion, even if fractional bytes differ.
87:847E  16   8   BPL $87:8491      ; BPL uses N from the word difference. At ordinary stage distances a positive result selects rightward motion.
87:8480  16   8   LDA $0BAC
87:8483  16   8   SEC
87:8484  16   8   SBC #$0180        ; Subtract $0180 from the low word beginning at the player X fraction.
87:8487  16   8   STA $0BAC         ; The low word contains the X fraction and low integer byte together. There is no saturation or distance clamp.
87:848A  16   8   BCS $87:84A0      ; No borrow skips the upper adjustment.
87:848C  16   8   DEC $0BAE         ; A borrow decrements the word beginning at the high X byte.
87:848F  16   8   BRA $87:84A0
```

### 87:8491

Pull the player right by 384 subpixels.

```asm
; Source    M   X   Instruction       Interpretation
87:8491  16   8   LDA $0BAC
87:8494  16   8   CLC
87:8495  16   8   ADC #$0180        ; Add $0180 to the fractional byte and low integer byte together.
87:8498  16   8   STA $0BAC
87:849B  16   8   BCC $87:84A0      ; Carry clear needs no upper adjustment.
87:849D  16   8   INC $0BAE         ; Propagate carry by incrementing the word beginning at $0BAE.
```

### 87:84A0

Test the linked owner after movement.

```asm
; Source    M   X   Instruction       Interpretation
87:84A0  16   8   SEP #$20
87:84A2   8   8   REP #$10          ; Use a word-sized index but a byte accumulator for the two tests.
87:84A4   8  16   LDX $0C           ; Load the saved direct-page address of the boss. There is no null, identity or status check here.
87:84A6   8  16   LDA $0027,X
87:84A9   8  16   AND #$7F          ; Ignore the high bit of owner HP. Zero low seven bits select closure.
87:84AB   8  16   BEQ $87:84B8
87:84AD   8  16   LDA $0039,X
87:84B0   8  16   BEQ $87:84B8      ; Also close when the owner +$39 byte is zero.
87:84B2   8  16   SEP #$10
87:84B4   8   8   JML $8280B4       ; Otherwise remain in the pulling phase.
```

### 87:84B8

Select the closing phase after either owner test fails.

```asm
; Source    M   X   Instruction       Interpretation
87:84B8   8  16   SEP #$10          ; Narrow indexes before calling the sequence helper.
87:84BA   8   8   LDA #$06
87:84BC   8   8   STA $01           ; Install offset six. The last pull has already been applied.
87:84BE   8   8   LDA #$02
87:84C0   8   8   JSL $848F07       ; Start sequence two. Subsequent closing updates do not decrement +$37.
87:84C4   8   8   JML $8280B4
```

### 87:84C8

Wait for bit 7 of the final marker.

```asm
; Source    M   X   Instruction       Interpretation
87:84C8   8   8   JSL $848EEA
87:84CC   8   8   LDA $0F
87:84CE   8   8   BPL $87:84D4      ; Keep the record eligible for the camera test while the marker is nonnegative.
87:84D0   8   8   JML $8283A3       ; A negative marker releases the record via the shared service.
```

### 87:84D4

Handle an incomplete closing sequence.

```asm
; Source    M   X   Instruction       Interpretation
87:84D4   8   8   JML $8280B4       ; Return through the same camera service as earlier states.
```

## Sources

- `MegaEDXCore/Research/mmx1-launch-octopus.json`
- `docs/bosses/encounters/X1-LaunchOctopus.md`
- `docs/parity/native-code/x1/x1-launch-octopus.md`
- `docs/bosses/review/X1-LaunchOctopus.md`
- `XSharp.Bosses.X1/Controllers/LaunchOctopusControl.cs`
- `XSharp.Bosses.X1/OctopusShot.cs`
- `XSharp.Tests/X1LaunchOctopusControlTests.cs`
- `EnemyExtractor/RomImage.cs`

## Open questions

- No direct stage stream belongs to $F793. The supplied X1 placement tuples identify type 3 body $07/$00 at stage $01 event 66 (7616,512) and stage $0B event 52 (2496,768). Attack selection, allocation success and timing in either room are unobserved.
- A different store of ID $1D at $81:9D54 follows $82:833E, which searches $1228 through $1427. It is outside the hostile allocator range and does not establish a second vortex spawn.
- The displacement is not clamped. With no other motion and vortex X 256, a player at 257.0 can alternate between 255.5 and 257.0, while 255.0 reaches 256.5 and stays. These are arithmetic examples. The upper propagation at $0BAE is a word operation, so an extreme coordinate wrap could affect the adjacent Y fraction. Room-scale movement does not establish that case.
- LaunchOctopusControl.Vortex.Advance and the corresponding controller test preserve the final pull on owner loss. OctopusShot.OnThink additionally suppresses the actual player write while captured, dying or in NoClip. The ROM child writes before the owner check and lacks these local guards. Verify update ordering on the capture tick and when the owner slot is reused.
- The host constructs its vortex Y at allocation. The ROM samples the camera top on the first child update, so a moving camera between those moments deserves a trace. No emulator, build or managed test was run.
