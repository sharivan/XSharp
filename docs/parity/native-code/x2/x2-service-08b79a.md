# X2 — Shot admission and fixed firing poses by player state

The X2 routine at $08:B79A admits a shot before requesting an animation. In player code D=$09D8, and $0000 is absolute scratch outside the player record. The helper saves the caller's byte there, checks the active limit, request flag and selection-specific locks, then searches for a slot. Returning with a live slot does not guarantee a new pose. The actor-plus-one lookup can suppress the pose after the count and header have already changed. An enabled pose writes twice the caller's unmodified byte to weapon +$3C and $1F44 before requesting the original byte from $08:C65A. The adjacent phase-dependent helper computes its selector twice, on opposite sides of the animation call. These routines run from ROM bank $08, outside the relocated interrupt code.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page $09D8 | +$02 | 1 | Even byte offset into the bank $08 player state table. Entries $2A and $40 supply two additional fixed selector callers. | `08:962F` |
| Player direct page $09D8 | +$03 | 1 | Per-state substate. State $40 uses pre-scaled byte offsets 0, 2 and 4 for its three entries. | `08:B3B6`, `08:B3C3`, `08:B41A` |
| Player direct page $09D8 | +$0F | 1 | Animation flags and phase. The adjacent phase-based path masks bits 0..3 independently before and after the animation request. | `08:B775`, `08:B781` |
| Player direct page $09D8 | +$13 | 1 | Animation countdown saved and restored only on the compared phase-based path. | `08:B76F`, `08:B793` |
| Player direct page $09D8 | +$33 | 1 | Even weapon selection from $00 to $14 on the documented paths. Selection zero uses provisional actor IDs directly. Nonzero selections divide by two for the two actor rows. | `08:B7A8`, `08:B7B2`, `08:B7FC`, `08:B881`, `08:B904` |
| Player direct page $09D8 | +$35 | 1 | Unsigned active count. The normal path increments it before reading the pose mask. Special action $20 increments it separately. | `08:B79D`, `08:B7E8`, `08:B91D` |
| Player direct page $09D8 | +$3B | 1 | New input bits. Bit 6 supplies a fresh Shot request when no queued code is present. | `08:96DE`, `08:976A`, `08:9AD4`, `08:B316` |
| Player direct page $09D8 | +$3D | 1 | Nonzero suppresses ordinary activation after actor publication. Its higher-level meaning is unresolved. | `08:B7E4` |
| Player direct page $09D8 | +$50 | 1 | Pose countdown initialized to sixteen when the actor permits a new pose. | `08:B81E` |
| Player direct page $09D8 | +$59 | 1 | Queued request code, consumed even on rejection. Code $04 selects the second actor row for nonzero weapon selections. | `08:96DA`, `08:B312`, `08:B7F0`, `08:B834`, `08:B797`, `08:B8CC` |
| Player direct page $09D8 | +$67 | 1 | Unsigned limit for the active count. Equality already blocks the shot. | `08:B79F` |
| Player direct page $09D8 | +$69 | 1 | Facing byte used by the $2A caller. Held bit 1 selects zero before bit 0 can select $40. | `08:B970`, `08:B979` |
| Player direct page $09D8 | +$6F | 1 | Offset added to ordinary animation initialization and cleared for an enabled new firing pose. | `08:B30D`, `08:B820` |
| Player direct page $09D8 | +$73 | 1 | Neutral firing selector added to zero. No subsequent phase displacement is added at $08:B79A. | `08:96E7` |
| Player direct page $09D8 | +$7D | 1 | Nonzero blocks the initial request except for selections $00, $02, $06 and $0C. A separate test exists at $08:B84F. | `08:B7C0` |
| Player direct page $09D8 | +$8B | 1 | State $40 countdown byte. The first timer is ten, the second is 200. Both handlers decrement before testing for zero. | `08:B404`, `08:B414`, `08:B41E`, `08:B421` |
| Player direct page $09D8 | +$A5 | 1 | Bit 2 blocks nonzero weapon selections at the first admission test. | `08:B7AC`, `08:B7AE` |
| Low WRAM $7E:0000 | $0000 | 1 | Absolute scratch containing the raw selector. This is separate from player direct page +$00. | `08:B79A`, `08:B822`, `08:B82C` |
| Low WRAM $7E:0000 | $1F1E | 1 | Actor plus one. A prior nonzero byte blocks admission. On the new path it is published before the +$3D test. | `08:B7A3`, `08:B7D0`, `08:B811` |
| Low WRAM $7E:0000 | $1F44 | 1 | Double the pose selector modulo 256, mirrored from the value stored at weapon +$3C. | `08:B829`, `08:B78D` |
| Weapon record at $10D8 + $40 times slot 0..8 | +$00 | 1 | Low byte of the two-byte header checked by the allocator. This increment follows the late +$3D test. | `08:B7EA` |
| Weapon record at $10D8 + $40 times slot 0..8 | +$0A | 1 | Actor byte written before header activation. Zero is permitted on the ordinary Buster path. | `08:B86A`, `08:B923`, `08:B929` |
| Weapon record at $10D8 + $40 times slot 0..8 | +$0B | 1 | Subtype zero by default, one for selection $0C with nonzero $1F35. | `08:B80E` |
| Weapon record at $10D8 + $40 times slot 0..8 | +$18 | 1 | Auxiliary parameter. Zero by default, copied from player +$A9 on nonzero requests. | `08:B7ED`, `08:B7F6` |
| Weapon record at $10D8 + $40 times slot 0..8 | +$30 | 1 | Receives the nonzero $1F35 value on the $0C subtype-one path. No clear is present here on other paths. | `08:B807` |
| Weapon record at $10D8 + $40 times slot 0..8 | +$3C | 1 | Byte offset obtained by doubling the selected firing pose. A zero pose-gate entry leaves this byte untouched by the helper. | `08:B826`, `08:B78A` |
| ROM data bank $06 | $AF61 | 22 | Two rows of eleven actor bytes, indexed by selection divided by two plus zero or eleven. Selection zero takes an earlier branch. | `08:B90C` |
| ROM data bank $06 | $AFDB | 25 | One byte per actor plus one, indexed with Y16. The inspected range through actor $17 covers the mapped special shots. No terminal bound is encoded here. | `08:B817` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:965E` | `F6 B2` | `08` | `08:B2F6` | `08:9631` | State $2A, indexed by a pre-scaled byte offset into the bank $08 state table. |
| `08:9674` | `B6 B3` | `08` | `08:B3B6` | `08:9631` | State $40 uses its own substate dispatcher. |
| `08:B3BD` | `14 B4` | `08` | `08:B414` | `08:B3B8` | Substate $02 of state $40 counts down before changing to $04. |
| `08:B3BF` | `21 B4` | `08` | `08:B421` | `08:B3B8` | Substate $04 of state $40 calls the fixed-selector helper on nonzero timer results. |
| `08:96EA` | `9A B7` | `08` | `08:B79A` | `08:96E9` | Neutral selector from +$73. |
| `08:9773` | `9A B7` | `08` | `08:B79A` | `08:9772` | Walk-start selector $1D. |
| `08:9ADD` | `9A B7` | `08` | `08:B79A` | `08:9ADC` | Wall kick preparation selector $1B. |
| `08:9DB0` | `9A B7` | `08` | `08:B79A` | `08:9DAF` | Ground recovery selector $17. |
| `08:9E04` | `9A B7` | `08` | `08:B79A` | `08:9E03` | Air recovery selector $17. |
| `08:B31D` | `6A B9` | `08` | `08:B96A` | `08:B31C` | Update facing before attempting state $2A fire. |
| `08:B322` | `9A B7` | `08` | `08:B79A` | `08:B321` | State $2A selector $22. |
| `08:B433` | `9A B7` | `08` | `08:B79A` | `08:B432` | State $40 substate $04 uses selector zero. |
| `08:B7C5` | `02 DB 00` | encoded | `00:DB02` | `08:B7C4` | Long call to the nine-record allocator. |
| `08:B7CB` | `37 B8` | `08` | `08:B837` | `08:B7CA` | Shared selection, energy and actor decision. |
| `08:B7D4` | `E9 C4` | `08` | `08:C4E9` | `08:B7D3` | Service preserving the 16-bit record index. |
| `08:B7E1` | `49 85 00` | encoded | `00:8549` | `08:B7E0` | Optional system call guarded by player flag $40. |
| `08:B830` | `5A C6` | `08` | `08:C65A` | `08:B82F` | Request the raw animation selector after storing the doubled weapon offset. |
| `08:B77E` | `5A C6` | `08` | `08:C65A` | `08:B77D` | The adjacent phase-dependent route calls this service before writing the weapon offset. |
| `08:B3BB` | `C1 B3` | `08` | `08:B3C1` | `08:B3B8` | State $40 substate zero initializes the two-timer sequence. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:96DA

Neutral state supplies the byte at player +$73.

```asm
; Source    M   X   Instruction       Interpretation
08:96DA   8   8   LDA $59
08:96DC   8   8   BNE $08:96E4      ; A queued action bypasses the need for a new Shot edge.
08:96DE   8   8   LDA $3B
08:96E0   8   8   BIT #$40          ; Test the fresh Shot bit in +$3B. The byte immediate and following branch establish M8.
08:96E2   8   8   BEQ $08:96EC      ; Skip the entire request when neither input is present.
08:96E4   8   8   LDA #$00
08:96E6   8   8   CLC
08:96E7   8   8   ADC $73           ; Add the byte to zero with carry clear.
08:96E9   8   8   JSR $B79A         ; Call with the resulting selector in A, before testing Jump.
```

### 08:9766

Walking startup uses a constant firing selector.

```asm
; Source    M   X   Instruction       Interpretation
08:9766   8   8   LDA $59
08:9768   8   8   BNE $08:9770      ; A queued action goes directly to the base load.
08:976A   8   8   LDA $3B
08:976C   8   8   BIT #$40
08:976E   8   8   BEQ $08:9775      ; Otherwise require the new Shot bit.
08:9770   8   8   LDA #$1D
08:9772   8   8   JSR $B79A         ; Base $1D produces gun offset $3A if the pose is enabled.
```

### 08:9AD0

Wall kick preparation separates firing from the continuation animation.

```asm
; Source    M   X   Instruction       Interpretation
08:9AD0   8   8   LDA $59
08:9AD2   8   8   BNE $08:9ADA      ; Queued actions also reach this shot path.
08:9AD4   8   8   LDA $3B
08:9AD6   8   8   BIT #$40
08:9AD8   8   8   BEQ $08:9ADF      ; Without a fresh or queued shot, go directly to the continuation.
08:9ADA   8   8   LDA #$1B
08:9ADC   8   8   JSR $B79A         ; The firing selector is $1B, corresponding to byte offset $36.
08:9ADF   8   8   LDA #$64
08:9AE1   8   8   JMP $B957         ; Tail call the timer service with $64. This value is separate from the shot selector.
```

### 08:9DAD

Ground recovery handles the shot before decrementing its timer.

```asm
; Source    M   X   Instruction       Interpretation
08:9DAD   8   8   LDA #$17
08:9DAF   8   8   JSR $B79A         ; Request selector $17, corresponding to byte offset $2E.
08:9DB2   8   8   DEC $4E           ; Decrement the recovery timer after the helper returns.
```

### 08:9E01

Air recovery uses the same shot selector.

```asm
; Source    M   X   Instruction       Interpretation
08:9E01   8   8   LDA #$17
08:9E03   8   8   JSR $B79A         ; Request $17 before the recovery countdown.
08:9E06   8   8   DEC $4E           ; Decrement +$4E independently of whether a pose was written.
```

### 08:962F

Locate additional call sites through the player state table.

```asm
; Source    M   X   Instruction       Interpretation
08:962F   8   8   LDX $02           ; The state is already an even byte offset. The dispatcher uses byte indexes in this active player path.
08:9631   8   8   JMP ($9634,X)     ; Read program-bank words at $08:9634 plus X. Offset $2A selects the $22 caller and $40 selects a timer-driven handler.
```

### 08:B2F6

State $2A uses $22 both as an animation base and as a fixed shot selector.

```asm
; Source    M   X   Instruction       Interpretation
08:B2F6   8   8   LDX $03
08:B2F8   8   8   BNE $08:B312      ; A nonzero substate skips initialization.
08:B2FA   8   8   INC $03           ; Advance the substate and increment +$64.
08:B2FC   8   8   INC $64
08:B2FE   8   8   STZ $5E           ; Clear the contact byte and both probe bytes at +$2B and +$2C.
08:B300   8   8   STZ $2B
08:B302   8   8   STZ $2C
08:B304   8   8   JSR $BE74         ; Initialize movement through the local service.
08:B307   8   8   JSR $C669         ; Call the shared player setup routine.
08:B30A   8   8   LDA #$22
08:B30C   8   8   CLC
08:B30D   8   8   ADC $6F           ; The initial animation request adds +$6F to base $22.
08:B30F   8   8   JSR $C65A         ; Request that animation before the shot test.
08:B312   8   8   LDA $59
08:B314   8   8   BNE $08:B31C      ; A queued request bypasses the fresh Shot test.
08:B316   8   8   LDA $3B
08:B318   8   8   BIT #$40
08:B31A   8   8   BEQ $08:B324      ; No request and no fresh edge skips the call.
08:B31C   8   8   JSR $B96A         ; Apply held left or right to +$69 first.
08:B31F   8   8   LDA #$22
08:B321   8   8   JSR $B79A         ; The firing selector is $22 without +$6F. Its doubled value is $44.
```

### 08:B96A

The left input takes priority before the $2A shot.

```asm
; Source    M   X   Instruction       Interpretation
08:B96A   8   8   LDA $37
08:B96C   8   8   BIT #$02          ; Check held bit $02 first.
08:B96E   8   8   BEQ $08:B973      ; Try the other direction when it is absent.
08:B970   8   8   STZ $69           ; Clear the facing byte and return without checking the other bit.
08:B972   8   8   RTS
```

### 08:B973

Check held right when held left is absent.

```asm
; Source    M   X   Instruction       Interpretation
08:B973   8   8   BIT #$01
08:B975   8   8   BEQ $08:B97B      ; Leave +$69 unchanged when neither bit is present.
08:B977   8   8   LDA #$40
08:B979   8   8   STA $69           ; Set +$69 to $40 for held bit $01.
08:B97B   8   8   RTS
```

### 08:B3B6

Dispatch the timer-driven caller through its substate table.

```asm
; Source    M   X   Instruction       Interpretation
08:B3B6   8   8   LDX $03           ; Read the current substate byte.
08:B3B8   8   8   JMP ($B3BB,X)     ; The third word at $08:B3BF supplies substate $04.
```

### 08:B3C1

State $40 clears the selection and existing charge before its timer sequence.

```asm
; Source    M   X   Instruction       Interpretation
08:B3C1   8   8   LDA #$02
08:B3C3   8   8   STA $03           ; Set substate $02 for the next dispatch.
08:B3C5   8   8   STZ $33           ; Select zero before any repeated requests.
08:B3C7   8   8   STZ $58           ; Clear the four bytes at +$58 through +$5B, including the previous queued code.
08:B3C9   8   8   STZ $59
08:B3CB   8   8   STZ $5A
08:B3CD   8   8   STZ $5B
08:B3CF   8   8   STZ $8E           ; Clear both stored charge bytes at +$8E and +$8F.
08:B3D1   8   8   STZ $8F
08:B3D3   8   8   LDA #$04
08:B3D5   8   8   STA $1F23         ; Set the low WRAM byte $1F23 to four.
```

### 08:B400

The end of the $40 initializer seeds a ten-visit timer.

```asm
; Source    M   X   Instruction       Interpretation
08:B400  16   8   SEP #$20          ; The preceding REP #$20 and word store to +$31 leave A16 here. SEP #$20 restores byte operations.
08:B402   8   8   LDA #$0A
08:B404   8   8   STA $8B           ; Set +$8B to ten before the first $02 substate visit.
08:B406   8   8   STA $1F45         ; Mirror the byte at $1F45 and $1F4F. Both addresses clear at the later expiry.
08:B409   8   8   STA $1F4F
08:B40C   8   8   JSR $B97C         ; Run the player image setup.
08:B40F   8   8   LDA #$49
08:B411   8   8   JMP $C65A         ; Tail call the animation wrapper with selector $49.
```

### 08:B414

State $40 substate $02 starts the repeated request timer on expiry.

```asm
; Source    M   X   Instruction       Interpretation
08:B414   8   8   DEC $8B           ; Predecrement the first timer.
08:B416   8   8   BNE $08:B420      ; If still nonzero, return without attempting a shot.
08:B418   8   8   LDA #$04
08:B41A   8   8   STA $03           ; Change the substate to $04 for its next dispatch.
08:B41C   8   8   LDA #$C8
08:B41E   8   8   STA $8B           ; Initialize the next timer to $C8, or 200 visits. With no outside changes the first 199 visits request a shot and visit 200 takes the zero exit.
08:B420   8   8   RTS
```

### 08:B421

On timer expiry the handler leaves before the shot call.

```asm
; Source    M   X   Instruction       Interpretation
08:B421   8   8   DEC $8B           ; Predecrement the byte at +$8B.
08:B423   8   8   BNE $08:B430      ; A nonzero result reaches the shot path directly.
08:B425   8   8   STZ $1F45         ; Clear both low-WRAM bytes on the zero tick.
08:B428   8   8   STZ $1F4F
08:B42B   8   8   LDA #$1E
08:B42D   8   8   JMP $C664         ; Exit through the state service with A=$1E.
```

### 08:B430

On a nonzero timer tick request selector zero without a local Shot edge test.

```asm
; Source    M   X   Instruction       Interpretation
08:B430   8   8   LDA #$00
08:B432   8   8   JSR $B79A         ; Use zero as the firing selector, subject to all the common admission gates.
08:B435   8   8   LDA #$49
08:B437   8   8   JMP $B957         ; Tail call the timer service with the separate selector $49.
```

### 08:B79A

Save the raw selector and evaluate count, publication and selection gates.

```asm
; Source    M   X   Instruction       Interpretation
08:B79A   8   8   STA $0000         ; Save one byte in absolute low WRAM. No addition of +$6F or +$0F occurs in this helper.
08:B79D   8   8   LDA $35
08:B79F   8   8   CMP $67           ; Compare the current count with the selected limit as unsigned bytes.
08:B7A1   8   8   BCS $08:B795      ; Count at or above the limit branches backward to the shared cleanup at $08:B795.
08:B7A3   8   8   LDA $1F1E
08:B7A6   8   8   BNE $08:B795      ; A nonzero previously published actor-plus-one value also blocks the request.
08:B7A8   8   8   LDA $33
08:B7AA   8   8   BEQ $08:B7C4      ; Selection zero goes directly to the allocator and bypasses both +$A5 and +$7D here.
08:B7AC   8   8   LDA $A5
08:B7AE   8   8   BIT #$04
08:B7B0   8   8   BNE $08:B795      ; For nonzero selections, reject when +$A5 bit 2 is set.
08:B7B2   8   8   LDA $33
08:B7B4   8   8   CMP #$02
08:B7B6   8   8   BEQ $08:B7C4      ; Selection $02 bypasses this +$7D check.
08:B7B8   8   8   CMP #$06
08:B7BA   8   8   BEQ $08:B7C4      ; Selection $06 also bypasses it.
08:B7BC   8   8   CMP #$0C
08:B7BE   8   8   BEQ $08:B7C4      ; Selection $0C is the third exemption.
08:B7C0   8   8   LDA $7D
08:B7C2   8   8   BNE $08:B832      ; Otherwise a nonzero +$7D uses the local cleanup. The later $B837 request-specific gate is separate.
08:B7C4   8   8   JSL $00DB02       ; $00:DB02 sets REP #$30 and scans nine $40-byte records from $10D8 through $12D8. Both exits restore A8 only. A free zero header leaves X16 at the record and Z set.
```

### 08:B7C8

Resolve a candidate and publish the result before the late veto.

```asm
; Source    M   X   Instruction       Interpretation
08:B7C8   8  16   BNE $08:B832      ; Z clear indicates a full pool. The request is consumed even if no candidate was found.
08:B7CA   8  16   JSR $B837         ; The shared descriptor routine can debit energy and initialize fields before returning. On normal success $08:B92C restores the candidate via TYX.
08:B7CD   8  16   BEQ $08:B832      ; Test the returned Z flag. TYX can clear Z for a nonzero address even when the actor byte in A is zero. The special $20 path instead sets Z and skips ordinary activation.
08:B7CF   8  16   INC A             ; Increment the actor byte modulo 256.
08:B7D0   8  16   STA $1F1E         ; Publish actor plus one before evaluating +$3D.
08:B7D3   8  16   JSR $C4E9         ; The service saves X with PHX, temporarily selects byte indexes and restores X16 with REP #$10 and PLX.
08:B7D6   8  16   BIT $87           ; BIT copies +$87 bit 6 into V.
08:B7D8   8  16   BVC $08:B7E4      ; Skip the additional service when that flag is clear.
08:B7DA   8  16   LDA #$40
08:B7DC   8  16   TRB $87           ; Clear the consumed flag before the call.
08:B7DE   8  16   LDA #$03
08:B7E0   8  16   JSL $008549       ; The shared system call saves both word indexes and status, then restores status before pulling Y and X.
```

### 08:B7E4

Activate the candidate only when the late control byte is clear.

```asm
; Source    M   X   Instruction       Interpretation
08:B7E4   8  16   LDA $3D
08:B7E6   8  16   BNE $08:B832      ; Nonzero +$3D reaches cleanup with the publication already made. This path does not undo a prior debit.
08:B7E8   8  16   INC $35           ; Increment the byte-sized active count.
08:B7EA   8  16   INC $0000,X       ; Set the low byte of the previously empty header to one by incrementing it.
08:B7ED   8  16   STZ $0018,X       ; Clear candidate parameter +$18.
08:B7F0   8  16   LDA $59
08:B7F2   8  16   BEQ $08:B7F9      ; A zero pending code keeps that default.
08:B7F4   8  16   LDA $A9
08:B7F6   8  16   STA $0018,X       ; For a nonzero code, copy player +$A9 to the candidate parameter.
```

### 08:B7F9

Select the subtype before testing the actor-specific firing pose.

```asm
; Source    M   X   Instruction       Interpretation
08:B7F9   8  16   LDY #$0000        ; Initialize the subtype to zero. LDY consumes two operand bytes because X and Y remain wide.
08:B7FC   8  16   LDA $33
08:B7FE   8  16   CMP #$0C
08:B800   8  16   BNE $08:B80D      ; Only selection $0C considers the $1F35 override.
08:B802   8  16   LDA $1F35
08:B805   8  16   BEQ $08:B80D      ; Zero leaves the subtype at zero.
08:B807   8  16   STA $0030,X       ; Pass through the nonzero byte to weapon +$30.
08:B80A   8  16   LDY #$0001        ; Use subtype one for this override.
08:B80D   8  16   TYA
08:B80E   8  16   STA $000B,X       ; Write the low byte of Y to weapon +$0B.
08:B811   8  16   LDA $1F1E         ; Reload the published actor plus one.
08:B814   8  16   AND #$FF          ; A8 AND #$FF does not itself zero the hidden B register. The normal success paths enter with B zero.
08:B816   8  16   TAY               ; TAY transfers the full accumulator to Y16. The zero high-byte invariant matters to the following absolute indexed read.
08:B817   8  16   LDA $AFDB,Y       ; With DB=$06, read one byte at $06:AFDB plus actor plus one. For example, actor $08 reads $01 at $06:AFE4 and actor $11 reads $00 at $06:AFED.
08:B81A   8  16   BEQ $08:B832      ; Zero skips the new timer, offset and animation request but leaves the record active. No existing pose fields are explicitly cleared on this exit.
```

### 08:B81C

Write the doubled gun offset before issuing the undoubled animation request.

```asm
; Source    M   X   Instruction       Interpretation
08:B81C   8  16   LDA #$10
08:B81E   8  16   STA $50           ; Set the pose countdown to $10. The surrounding player state can service it later in the same dispatch.
08:B820   8  16   STZ $6F           ; Clear the +$6F animation offset.
08:B822   8  16   LDA $0000         ; Read the byte saved on entry.
08:B825   8  16   ASL A             ; Double modulo 256 to obtain the byte offset.
08:B826   8  16   STA $003C,X       ; Store the offset in weapon +$3C while X still holds the record address.
08:B829   8  16   STA $1F44         ; Publish the same byte in low WRAM.
08:B82C   8  16   LDA $0000         ; Reload the original selector for the animation service.
08:B82F   8  16   JSR $C65A         ; The $C65A wrapper calls $08:C690. PHP and PLP there preserve widths, but X is no longer needed after this call.
```

### 08:B832

Consume the request and return with byte indexes.

```asm
; Source    M   X   Instruction       Interpretation
08:B832   8  16   SEP #$10          ; The +$7D rejection arrives with X8. Post-allocation paths arrive with X16. SEP #$10 handles either width.
08:B834   8   8   STZ $59           ; Clear +$59 on all routes through this exit.
08:B836   8   8   RTS
```

### 08:B795

Earlier gates reuse the preceding helper's cleanup.

```asm
; Source    M   X   Instruction       Interpretation
08:B795   8   8   SEP #$10          ; Normalize the index width for both early and shared callers.
08:B797   8   8   STZ $59           ; Discard the pending request, including on a full active count.
08:B799   8   8   RTS
```

### 08:B76F

Compare the phase-dependent selector used by the neighboring shot routine.

```asm
; Source    M   X   Instruction       Interpretation
08:B76F   8  16   LDA $13
08:B771   8  16   STA $0001         ; Save the current animation countdown at player +$13.
08:B774   8  16   PHX               ; Preserve the candidate X16 across the animation service.
08:B775   8  16   LDA $0F
08:B777   8  16   AND #$0F          ; Extract the old low nibble from player +$0F.
08:B779   8  16   CLC
08:B77A   8  16   ADC $0000         ; Add the caller base in $0000 to obtain the animation request.
08:B77D   8  16   JSR $C65A         ; Request this animation. $08:C6CB and $08:C6CD load and write the new +$0F before returning.
08:B780   8  16   PLX               ; Recover the weapon record index.
08:B781   8  16   LDA $0F           ; Read the phase byte again after the animation request.
08:B783   8  16   AND #$0F
08:B785   8  16   CLC
08:B786   8  16   ADC $0000         ; Use its current low nibble plus the caller base for the weapon offset.
08:B789   8  16   ASL A             ; Double the second calculation as a byte.
08:B78A   8  16   STA $003C,X       ; Write the weapon offset to the restored record.
08:B78D   8  16   STA $1F44         ; Mirror that offset at $1F44.
08:B790   8  16   LDA $0001
08:B793   8  16   STA $13           ; Restore the old countdown from $0001. The fixed selector path omits this save and restore.
```

### 08:B862

Trace the zero-selection path and its high accumulator byte.

```asm
; Source    M   X   Instruction       Interpretation
08:B862   8  16   TXY               ; Copy the nonzero candidate address from X to Y.
08:B863   8  16   LDA $59
08:B865   8  16   LSR A
08:B866   8  16   TAX               ; Use unsigned request divided by two. The free-record word read in $00:DB07 left hidden accumulator byte B zero.
08:B867   8  16   LDA $AF22,X       ; Read the provisional actor from the bank $06 request table.
08:B86A   8  16   STA $000A,Y       ; Store the provisional actor to weapon +$0A.
08:B86D   8  16   BNE $08:B87C      ; Only actor zero evaluates the +$55 and +$63 override.
08:B86F   8  16   LDA $55
08:B871   8  16   BEQ $08:B87C      ; Skip the override if +$55 is zero.
08:B873   8  16   LDA $63
08:B875   8  16   BNE $08:B87C      ; Also skip if +$63 is nonzero.
08:B877   8  16   LDA #$06
08:B879   8  16   STA $000A,Y       ; Use actor $06 on the override.
08:B87C   8  16   LDA #$00
08:B87E   8  16   STA $0012,Y       ; Write zero at candidate +$12 through the actual slot address in Y.
08:B881   8  16   LDA $33
08:B883   8  16   BNE $08:B888      ; Nonzero selections continue to the energy calculation.
08:B885   8  16   JMP $B926         ; Selection zero jumps to the common return sequence without altering B.
```

### 08:B8C9

Establish the ordinary row and charge predicate after the initial energy debit.

```asm
; Source    M   X   Instruction       Interpretation
08:B8C9  16  16   STZ $0004         ; Clear the word at $0004 for the ordinary actor row.
08:B8CC  16  16   LDA $59
08:B8CE  16  16   AND #$00FF        ; Mask the loaded request to its unsigned byte, leaving B zero.
08:B8D1  16  16   CMP #$0004
08:B8D4  16  16   BNE $08:B902      ; A request other than $04 reaches the ordinal calculation with the ordinary row and B zero.
```

### 08:B8FC

Select the alternate actor row following the charge debit.

```asm
; Source    M   X   Instruction       Interpretation
08:B8FC  16  16   LDA #$000B        ; The charged path loads eleven as a word, also leaving B zero.
08:B8FF  16  16   STA $0004         ; Set the second row displacement immediately before SEP #$20.
```

### 08:B902

Inspect the special-selection return contract used by the pose gate.

```asm
; Source    M   X   Instruction       Interpretation
08:B902  16  16   SEP #$20          ; Return to A8. The preceding masked request or word $000B has already cleared B. X and Y remain 16-bit.
08:B904   8  16   LDA $33
08:B906   8  16   LSR A             ; Divide the even selection by two.
08:B907   8  16   CLC
08:B908   8  16   ADC $0004         ; Add the row displacement, zero for the ordinary row or eleven for request $04.
08:B90B   8  16   TAX
08:B90C   8  16   LDA $AF61,X       ; Read an actor byte at $06:AF61 plus X. The two rows contain eleven byte entries each.
08:B90F   8  16   BMI $08:B92D      ; Negative entries bypass TYX. The $FF at charged ordinal zero is bypassed by the earlier selection-zero path for standard selections.
08:B911   8  16   CMP #$20
08:B913   8  16   BNE $08:B923      ; A result other than $20 proceeds to the candidate write.
08:B915   8  16   TSB $87           ; For result $20 set player flag $20 instead.
08:B917   8  16   INC $1F1D         ; Advance $1F1D twice.
08:B91A   8  16   INC $1F1D
08:B91D   8  16   INC $35           ; Count this special action here.
08:B91F   8  16   LDA #$00          ; Set Z so that $08:B7CD skips activation and the pose lookup.
08:B921   8  16   BRA $08:B92D      ; Return through SEP #$20 without restoring the record index.
```

### 08:B923

Normal descriptor success restores the record address and determines Z.

```asm
; Source    M   X   Instruction       Interpretation
08:B923   8  16   STA $000A,Y       ; Write the special actor byte to the record indexed by Y.
08:B926   8  16   STZ $0012,X       ; Selection zero also jumps here. This store still uses the lookup index in X, before the candidate pointer is restored.
08:B929   8  16   LDA $000A,Y       ; Load the selected actor byte, which can be zero for an ordinary Buster.
08:B92C   8  16   TYX               ; TYX sets Z from the 16-bit candidate address. A nonzero slot address permits actor zero to pass $08:B7CD.
08:B92D   8  16   SEP #$20          ; SEP #$20 preserves Z. Early energy exits may reach this fixed-size instruction in A16.
08:B92F   8  16   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-player-states.md`
- `docs/parity/native-code/x2/x2-weapon-slots.md`
- `docs/parity/native-code/x2/x2-air-dash.md`
- `docs/parity/native-code/x2/x2-wall-contact.md`
- `docs/parity/x2-bubble-splash/README.md`
- `docs/parity/player-armor-source.json`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp/Engine/Entities/PlayerSpecialWeaponCharge.cs`
- `docs/parity/stag-wall-kick-entry-instructions.csv`
- `XSharp/Engine/ProfileAssets.cs`
- `XSharp/Engine/NativeCrystalHunter.cs`
- `XSharp/Engine/NativeSpeedBurner.cs`
- `XSharp/Engine/PlayerWeapons.cs`
- `XSharp/Engine/Players/SnesBusterChargeControl.cs`
- `XSharp/Engine/Entities/PlayerFiringPose.cs`
- `XSharp.Assets.X2/Profiles/crystal-hunter.json`
- `XSharp.Assets.X2/Profiles/speed-burner.json`
- `XSharp.Assets.X2/Profiles/bubble-splash.json`
- `docs/parity/x2-crystal-hunter/README.md`
- `docs/parity/x2-speed-burner/README.md`

## Open questions

- Static pose discrepancy for charged Crystal Hunter and Speed Burner. With actor IDs $10 and $17 from $06:AF6D and $06:AF74, the bytes at $06:AFEC and $06:AFF3 are zero. Their ordinary actors $07 and $0E instead read one at $06:AFE3 and $06:AFEA. The charged path therefore skips the new pose at $08:B81A while retaining the activated record.
- In XSharp, the X2 crystal-hunter.json and speed-burner.json profiles select the charge clock and omit usesFiringPose. ProfileAssets.cs defaults that property to true. PlayerSpecialWeaponCharge.cs routes successful charged requests for these weapons through FireSpecialWithPose, which sets Shooting and resets shotFrameCounter. NativeCrystalHunter.cs and NativeSpeedBurner.cs both have charged success paths. Charged Bubble Splash explicitly bypasses FireSpecialWithPose and its actor $11 reads zero at $06:AFED. Compare the two other weapons before any later state change overrides the presentation. No visible duration or movie divergence was measured.
- Walk-start comparison. $08:9772 can request selector $1D and publish $3A on an enabled pose. Player.cs RefreshStandingShotAnimation returns early for PreWalking with UsesOriginalWalkClock, and GetAnimation excludes PreWalking from its shooting variant. This comparison covers those methods only. It does not determine the final presented image or gun attachment.
- Register interpretation assumes the documented player DB=$06 and valid offsets. The retained Stag trace records D=$09D8 and P=$34 in player code. This audit did not measure DB or follow every producer of +$33, +$59, +$73 or $1F1E. The actor mask reads have no local bounds test.
- The timer-driven request count assumes uninterrupted visits to state $40 with no other changes to +$8B. Admission failures, interruptions and later weapon processing can alter the actual number of shots. The service side effects beyond the observed CPU flags and register preservation were outside this review.
