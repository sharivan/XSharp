# X2 — Wall slide admission, kick priority and jump release

X2 USA SHA-1 637079014421563283cded6aeaa0604597b2e33c. State $08 can request $12 and still perform falling movement on the same update. On its first dispatch $12 enters $02 and runs the slide handler immediately. Fresh Jump requests $10 before floor, matching direction, material and eight-update vertical hold tests. Its side probe does not veto that request. In $10 preparation falls through to the first countdown tick. The active kick has an early ceiling exit and a separate fresh Jump re-kick test. Only the zero tick of the active countdown checks held Jump to select $06/$02 or $08/$00. Ordinary $06 release can dispatch $08 immediately. Preserve these distinct orders in XSharp. Retained Stag traces have D=$09D8 and P=$34 at $08:9BA6 and $08:9BD9, indicating 8-bit A and indices. REP/SEP instructions mark width changes below. All timings here count handler visits, assuming no external state changes.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page (D = $09D8 in the Stag captures) | +$02 | 1 | Even state dispatch offset. The reviewed states are $06 jump, $08 fall, $10 wall kick and $12 slide. | `08:962F`, `08:9B7C`, `08:C664` |
| Player direct page (D = $09D8 in the Stag captures) | +$03 | 1 | Substate byte. Slide uses $00/$02 and wall kick has entries $00/$02/$04/$06. A request via $C664 always clears it. | `08:9A8C`, `08:9AE6`, `08:9BA6`, `08:9BB1`, `08:C666` |
| Player direct page (D = $09D8 in the Stag captures) | +$1A | 2 | Signed horizontal speed in 1/256 pixel units per movement update, added to X. | `08:9B10`, `08:BE8C`, `00:D9B4` |
| Player direct page (D = $09D8 in the Stag captures) | +$1C | 2 | Signed vertical speed in 1/256 pixel units per movement update, subtracted from Y. A grounded slide exit leaves the loaded speed untouched. | `08:BE91`, `08:9BC9`, `08:9C5A`, `08:9C5E`, `08:9C66`, `08:9C68`, `00:D9CA` |
| Player direct page (D = $09D8 in the Stag captures) | +$20 | 2 | Address loaded into the 16-bit index for the collision descriptor. Probe offsets use bytes five through nine via absolute indexed reads. | `08:D689`, `08:D696`, `08:D6C4` |
| Player direct page (D = $09D8 in the Stag captures) | +$2C | 1 | Additional contact bits folded into +$5E. Bits 7 and 6 can provide the fast re-kick path and its side. A low side bit forces +$81 to one on slide Jump. | `08:9438`, `08:9B35`, `08:9C11` |
| Player direct page (D = $09D8 in the Stag captures) | +$2D | 1 | Contact classification. Value $36 excludes normal slide admission and continuation. | `08:9940`, `08:9C34` |
| Player direct page (D = $09D8 in the Stag captures) | +$37 | 1 | High byte of held input. Low two bits select horizontal directions and bit $80 represents Jump. | `08:9872`, `08:9938`, `08:9B74`, `08:9C2C` |
| Player direct page (D = $09D8 in the Stag captures) | +$3B | 1 | High byte of new presses. $80 requests a kick and $40 participates in pose changes. | `08:9AD4`, `08:9B2F`, `08:9BDD`, `08:9C03` |
| Player direct page (D = $09D8 in the Stag captures) | +$4E | 1 | Overlaid byte. Saved direction for state $12, then countdown for $10. Preparation tests decrement for negative and active kick tests decrement for zero. | `08:9BC2`, `08:9C1B`, `08:9A9F`, `08:9ACC`, `08:9AEA`, `08:9B70` |
| Player direct page (D = $09D8 in the Stag captures) | +$4F | 1 | Kick direction. The slide path copies the retained value before probing and reconstructs it again through Y XOR $40. | `08:9C0B`, `08:BA50`, `08:9AA7` |
| Player direct page (D = $09D8 in the Stag captures) | +$5C | 2 | Unsigned horizontal movement magnitude. The slide reset stores $0178. Kick launch selects $0178 or $0375 before choosing the sign. | `08:C66E`, `08:9B06` |
| Player direct page (D = $09D8 in the Stag captures) | +$5E | 1 | OR of the two contact bytes. Low bits $01/$02 denote the sides, $04 floor and $08 ceiling. | `08:943A`, `08:993C`, `08:9B26`, `08:9C23`, `08:9C30` |
| Player direct page (D = $09D8 in the Stag captures) | +$61 | 2 | Snapshot of the slide vertical speed. Restored before the countdown decides whether to zero both live bytes. | `08:9BCB`, `08:9C58`, `08:9C5C` |
| Player direct page (D = $09D8 in the Stag captures) | +$69 | 1 | Direction bit $40. A 16-bit BIT at +$68 exposes this bit in V for the velocity sign. | `08:9BC0`, `08:9BF9`, `08:9BA3`, `08:9B08` |
| Player direct page (D = $09D8 in the Stag captures) | +$77 | 1 | Vertical movement hold initialized to eight. The post-decrement value participates in dust gating on the same update. | `08:9BBE`, `08:9C60`, `08:9C64`, `08:C177` |
| Player direct page (D = $09D8 in the Stag captures) | +$81 | 1 | Counts skipped sample heights on the last attempted side. Direct contact routes can force one after the probe or bypass it. | `08:D6A6`, `08:D6C2`, `08:D6D4`, `08:9C19`, `08:9B3E` |
| Player direct page (D = $09D8 in the Stag captures) | +$8A | 1 | OR of $1F1D, +$30 and +$88. Nonzero bypasses the special $3E and $3F exits in these handlers. | `08:9443`, `08:9C3D`, `08:9B5C`, `08:9B69` |
| Velocity preset table at DB:$AE5D | +$00 | 6 | Stride between even state codes. A record starts at three times the state byte. Offsets 0 and 2 are little-endian speed words, offset 4 is the vertical decrement byte and offset 5 is unread here. With DB=$06 the kick record at $06:AE8D contains $0178, $0553, $40 and the slide record at $06:AE93 contains $0100, $FE00, $00. | `08:BE7E`, `08:BE81`, `08:BE8E`, `08:BE95` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:963A` | `27 98` | `08` | `08:9827` | `08:9631` | State $06 jump. Two-byte entry selected by the corresponding even offset from $08:9634. |
| `08:963C` | `A2 98` | `08` | `08:98A2` | `08:9631` | State $08 fall. Two-byte entry selected by the corresponding even offset from $08:9634. |
| `08:9644` | `8C 9A` | `08` | `08:9A8C` | `08:9631` | State $10 wall kick. Two-byte entry selected by the corresponding even offset from $08:9634. |
| `08:9646` | `A6 9B` | `08` | `08:9BA6` | `08:9631` | State $12 wall slide. Two-byte entry selected by the corresponding even offset from $08:9634. |
| `08:982E` | `47 98` | `08` | `08:9847` | `08:9829` | Substate $02 of jump, a word at $982C + 2. |
| `08:98A7` | `AB 98` | `08` | `08:98AB` | `08:98A4` | Initialization word at $98A7 + 0. |
| `08:98A9` | `CD 98` | `08` | `08:98CD` | `08:98A4` | Active fall word at $98A7 + 2. |
| `08:9947` | `57 BA` | `08` | `08:BA57` | `08:9946` | Fall requests slide through a local subroutine, preserving the remaining movement code. |
| `08:9BAB` | `AF 9B` | `08` | `08:9BAF` | `08:9BA8` | Substate $00 enters initialization. |
| `08:9BAD` | `D9 9B` | `08` | `08:9BD9` | `08:9BA8` | Substate $02 resumes the same body reached by initialization. |
| `08:9BBA` | `74 BE` | `08` | `08:BE74` | `08:9BB9` | Shared state velocity loader. |
| `08:9BC5` | `69 C6` | `08` | `08:C669` | `08:9BC4` | Write $0178 to the movement magnitude word. |
| `08:9C0E` | `73 D6 08` | encoded | `08:D673` | `08:9C0D` | Long call to the side probe used in both slide and active kick. |
| `08:9C21` | `47 BA` | `08` | `08:BA47` | `08:9C20` | Tail call to request a kick from a slide. |
| `08:9C6B` | `1F C6` | `08` | `08:C61F` | `08:9C6A` | Integrate velocity after applying the vertical hold. |
| `08:9C6E` | `71 C1` | `08` | `08:C171` | `08:9C6D` | Continue to the wall dust gates after position integration. |
| `08:9A91` | `99 9A` | `08` | `08:9A99` | `08:9A8E` | Wall kick $00 initialization. Two-byte entry in bank $08. |
| `08:9A93` | `CC 9A` | `08` | `08:9ACC` | `08:9A8E` | Wall kick $02 preparation. Two-byte entry in bank $08. |
| `08:9A95` | `17 9B` | `08` | `08:9B17` | `08:9A8E` | Wall kick $04 moving kick. Two-byte entry in bank $08. |
| `08:9A97` | `96 9B` | `08` | `08:9B96` | `08:9A8E` | Wall kick $06 delay. Two-byte entry in bank $08. |
| `08:9B44` | `B5 D5 08` | encoded | `08:D5B5` | `08:9B43` | Headroom probe whose carry can reject a fresh re-kick. |
| `08:9B4A` | `73 D6 08` | encoded | `08:D673` | `08:9B49` | Shared side probe, with its carry and Y consumed here. |
| `08:C620` | `AF D9 00` | encoded | `00:D9AF` | `08:C61F` | Velocity-only movement used by the slide. |
| `08:BA55` | `64 C6` | `08` | `08:C664` | `08:BA54` | Shared state setter for a wall kick. |
| `08:BA62` | `64 C6` | `08` | `08:C664` | `08:BA61` | Shared state setter for a slide. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:9436

Build the contact mask and the byte that overrides special tile handling.

```asm
; Source    M   X   Instruction       Interpretation
08:9436   8   8   LDA $2B
08:9438   8   8   ORA $2C
08:943A   8   8   STA $5E           ; Combine +$2B and +$2C before state control.
08:943C   8   8   LDA $1F1D
08:943F   8   8   ORA $30
08:9441   8   8   ORA $88
08:9443   8   8   STA $8A           ; Save the OR of $1F1D, +$30 and +$88 for the later tile checks.
```

### 08:962F

Dispatch by an even state byte in bank $08.

```asm
; Source    M   X   Instruction       Interpretation
08:962F   8   8   LDX $02           ; The state is already a byte offset.
08:9631   8   8   JMP ($9634,X)     ; Fetch a 16-bit handler address from the program bank at $9634 + X.
```

### 08:9827

Jump substate selection.

```asm
; Source    M   X   Instruction       Interpretation
08:9827   8   8   LDX $03
08:9829   8   8   JMP ($982C,X)     ; Substate $02 selects the active jump path at $9847.
```

### 08:9856

Check ceiling before vertical speed and held Jump.

```asm
; Source    M   X   Instruction       Interpretation
08:9856   8   8   LDA $5E
08:9858   8   8   BIT #$08
08:985A   8   8   BEQ $08:985F      ; Without ceiling contact, continue at $985F.
08:985C   8   8   JMP $BA25         ; Set fall and return to the caller without directly dispatching it.
```

### 08:985F

End ascent if the signed speed is negative.

```asm
; Source    M   X   Instruction       Interpretation
08:985F   8   8   STZ $1A           ; Clear both horizontal velocity bytes before handling direction.
08:9861   8   8   STZ $1B
08:9863   8   8   STZ $1F           ; Clear the horizontal decrement.
08:9865   8   8   JSR $BEB3         ; Recompute signed horizontal velocity from held direction.
08:9868   8   8   LDA $1D
08:986A   8   8   BPL $08:9872      ; Zero and positive vertical speeds proceed to held Jump.
08:986C   8   8   JSR $BA25         ; Negative speed selects fall.
08:986F   8   8   JMP $98A2         ; Execute the newly selected fall handler immediately.
```

### 08:9872

Cancel an ordinary jump on release.

```asm
; Source    M   X   Instruction       Interpretation
08:9872   8   8   LDA $37
08:9874   8   8   BIT #$80
08:9876   8   8   BNE $08:987E      ; Holding Jump bypasses cancellation and reaches the Up input check.
08:9878   8   8   JSR $BA25         ; Release selects $08/$00.
08:987B   8   8   JMP $98A2         ; Dispatch fall in the same update, unlike the direct ceiling exit.
```

### 08:98A2

Fall dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:98A2   8   8   LDX $03
08:98A4   8   8   JMP ($98A7,X)     ; Substate $00 initializes fall. Substate $02 resumes its active handler.
```

### 08:98AB

Fall entry under the ordinary motion preset.

```asm
; Source    M   X   Instruction       Interpretation
08:98AB   8   8   LDA #$02
08:98AD   8   8   STA $03           ; Set the active substate.
08:98AF   8   8   LDA #$04
08:98B1   8   8   BIT $87
08:98B3   8   8   BNE $08:98BA      ; The +$87 bit $04 alternative skips the usual velocity loader.
08:98B5   8   8   JSR $BE74         ; Load movement values for state $08.
08:98B8   8   8   BRA $08:98C5      ; Join the animation selection path.
```

### 08:9938

Falling slide request followed by the existing movement path.

```asm
; Source    M   X   Instruction       Interpretation
08:9938   8   8   LDA $37
08:993A   8   8   AND #$03
08:993C   8   8   BIT $5E
08:993E   8   8   BEQ $08:9949      ; Skip the request if neither held side bit overlaps contact.
08:9940   8   8   LDA $2D
08:9942   8   8   CMP #$36
08:9944   8   8   BEQ $08:9949      ; A +$2D value of $36 also blocks admission.
08:9946   8   8   JSR $BA57         ; JSR sets $12/$00 and returns here. It does not invoke the slide body.
08:9949   8   8   STZ $1F           ; Both branches clear the horizontal decrement.
08:994B   8   8   REP #$20
08:994D  16   8   STZ $1A           ; Clear the horizontal velocity word.
08:994F  16   8   JSR $BEB3         ; Reapply held horizontal movement. Stag 2984 already has state $12 at this call.
08:9952  16   8   LDA $5F
08:9954  16   8   CMP $1C
08:9956  16   8   BMI $08:995A      ; Skip the store when the sign bit of the 16-bit subtraction limit minus velocity is set.
08:9958  16   8   STA $1C           ; Otherwise copy the +$5F limit into vertical speed.
08:995A  16   8   JSR $C61A         ; Apply the velocity decrements and integrate position. In Stag 2984 vertical speed changes from -256 to -320 here.
08:995D  16   8   JSR $C2D3         ; Apply the signed +$79 displacement to horizontal position.
08:9960  16   8   SEP #$20          ; The following input checks use byte A.
```

### 08:9BA6

Wall slide substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:9BA6   8   8   LDX $03           ; $12 enters with +$03 zero and saves $02 for subsequent visits.
08:9BA8   8   8   JMP ($9BAB,X)     ; Select an unscaled word offset relative to $9BAB in bank $08.
```

### 08:9BAF

Initialize the slide and continue directly into its active handler.

```asm
; Source    M   X   Instruction       Interpretation
08:9BAF   8   8   LDA #$02
08:9BB1   8   8   STA $03           ; Commit substate $02.
08:9BB3   8   8   LDA #$12
08:9BB5   8   8   JSL $008549       ; Submit cue $12 to the common routine.
08:9BB9   8   8   JSR $BE74         ; Load the state preset before any cancellation. The retained traces show +$0100 horizontal and -$0200 vertical on right contact.
08:9BBC   8   8   LDA #$08
08:9BBE   8   8   STA $77           ; Initialize the slide hold to eight.
08:9BC0   8   8   LDA $69
08:9BC2   8   8   STA $4E           ; Copy direction into the state-local +$4E byte.
08:9BC4   8   8   JSR $C669         ; Reset horizontal speed magnitude to $0178.
08:9BC7   8   8   REP #$20
08:9BC9  16   8   LDA $1C
08:9BCB  16   8   STA $61           ; Save both bytes of the original slide vertical velocity.
08:9BCD  16   8   STZ $79           ; Clear both bytes of the additional horizontal displacement.
08:9BCF  16   8   SEP #$20
08:9BD1   8   8   LDA #$18
08:9BD3   8   8   CLC
08:9BD4   8   8   ADC $6F
08:9BD6   8   8   JSR $C65A         ; Select animation $18 plus +$6F. Execution falls through to $9BD9.
```

### 08:9BD9

Update the slide pose and test fresh Jump before floor or direction.

```asm
; Source    M   X   Instruction       Interpretation
08:9BD9   8   8   LDA $59
08:9BDB   8   8   BNE $08:9BE3      ; A nonzero +$59 takes the pose helper even without the Shot edge.
08:9BDD   8   8   LDA $3B
08:9BDF   8   8   BIT #$40
08:9BE1   8   8   BEQ $08:9BE8      ; No fresh Shot and zero +$59 skip that helper.
08:9BE3   8   8   LDA #$18
08:9BE5   8   8   JSR $B6E7         ; Pass pose $18.
08:9BE8   8   8   LDA #$61
08:9BEA   8   8   JSR $B930         ; Advance the animation path with selector $61.
08:9BED   8   8   LDA $0F
08:9BEF   8   8   AND #$40
08:9BF1   8   8   STA $0000         ; Save only bit $40 from +$0F.
08:9BF4   8   8   LDA $4E
08:9BF6   8   8   EOR $0000
08:9BF9   8   8   STA $69           ; XOR the saved wall direction with that bit for this pose.
08:9BFB   8   8   LDA $11
08:9BFD   8   8   AND #$3F
08:9BFF   8   8   ORA $69
08:9C01   8   8   STA $11           ; Replace the upper two bits of +$11 with the new direction.
08:9C03   8   8   LDA $3B
08:9C05   8   8   BIT #$80
08:9C07   8   8   BEQ $08:9C23      ; Only a missing Jump edge permits the floor check at $9C23.
08:9C09   8   8   LDA $4E
08:9C0B   8   8   STA $4F           ; Copy saved direction into +$4F before the side probe.
08:9C0D   8   8   JSL $08D673       ; Invoke the side probe. Neither the returned carry nor its Y controls slide-to-kick admission.
08:9C11   8   8   LDA $2C
08:9C13   8   8   BIT #$03
08:9C15   8   8   BEQ $08:9C1B      ; If +$2C has no side bit, preserve the probe value of +$81.
08:9C17   8   8   LDA #$01
08:9C19   8   8   STA $81           ; Otherwise force +$81 to one.
08:9C1B   8   8   LDA $4E
08:9C1D   8   8   EOR #$40
08:9C1F   8   8   TAY               ; Reload Y from saved direction XOR $40, replacing the probe direction.
08:9C20   8   8   JMP $BA47         ; The helper toggles bit $40 again. It selects $10 with the original saved direction, even without a matching held side.
```

### 08:9C23

Ground takes priority over the slide continuation tests.

```asm
; Source    M   X   Instruction       Interpretation
08:9C23   8   8   LDA $5E
08:9C25   8   8   BIT #$04
08:9C27   8   8   BEQ $08:9C2C      ; No floor permits the direction check.
08:9C29   8   8   JMP $B9B4         ; On floor select state zero. Stag 1178 reaches this jump with contacts $05 and velocity -512.
```

### 08:9C2C

Reject lost contact, released direction or excluded material.

```asm
; Source    M   X   Instruction       Interpretation
08:9C2C   8   8   LDA $37
08:9C2E   8   8   AND #$03
08:9C30   8   8   BIT $5E
08:9C32   8   8   BEQ $08:9C3A      ; No overlap between held direction and contact selects fall.
08:9C34   8   8   LDA $2D
08:9C36   8   8   CMP #$36
08:9C38   8   8   BNE $08:9C3D      ; An overlapping direction continues only when +$2D differs from $36.
08:9C3A   8   8   JMP $BA25         ; Set fall and return before restoring speed or decrementing the hold.
```

### 08:9C3D

Optional classification at the wall.

```asm
; Source    M   X   Instruction       Interpretation
08:9C3D   8   8   LDA $8A
08:9C3F   8   8   BNE $08:9C58      ; Nonzero override skips both special outcomes.
08:9C41   8   8   JSR $C2A6         ; Probe a point using the player collision descriptor.
08:9C44   8   8   CMP #$3E
08:9C46   8   8   BNE $08:9C51      ; Only result $3E takes this first return.
08:9C48   8   8   LDA #$02
08:9C4A   8   8   STA $26           ; Write $02 into +$26.
08:9C4C   8   8   JSL $08DBE4       ; Call the common $3E handler and return without slide movement.
08:9C50   8   8   RTS
```

### 08:9C51

Second special outcome.

```asm
; Source    M   X   Instruction       Interpretation
08:9C51   8   8   CMP #$3F
08:9C53   8   8   BNE $08:9C58      ; All remaining results except $3F permit movement.
08:9C55   8   8   JMP $BA8E         ; The $3F route selects state $0C.
```

### 08:9C58

Restore velocity, consume the vertical hold and then move.

```asm
; Source    M   X   Instruction       Interpretation
08:9C58   8   8   LDA $61
08:9C5A   8   8   STA $1C           ; Restore the low speed byte from the slide snapshot.
08:9C5C   8   8   LDA $62
08:9C5E   8   8   STA $1D           ; Restore the high byte before testing the hold.
08:9C60   8   8   LDA $77
08:9C62   8   8   BEQ $08:9C6A      ; A zero counter on entry keeps the restored speed.
08:9C64   8   8   DEC $77           ; A nonzero counter costs one visit, including $01 to $00.
08:9C66   8   8   STZ $1C           ; Clear the low speed byte for this movement.
08:9C68   8   8   STZ $1D           ; Clear the high byte too. Eight uninterrupted visits thus have zero vertical speed. The ninth keeps the snapshot.
08:9C6A   8   8   JSR $C61F         ; Apply the current velocity without the gravity step of $C61A.
08:9C6D   8   8   JMP $C171         ; Tail call into the dust gate, which sees the already decremented counter.
```

### 08:9A8C

Kick substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:9A8C   8   8   LDX $03
08:9A8E   8   8   JMP ($9A91,X)     ; Read a bank-local word at $9A91 plus the even substate byte.
```

### 08:9A99

Kick initialization shares the first preparation tick.

```asm
; Source    M   X   Instruction       Interpretation
08:9A99   8   8   LDA #$02
08:9A9B   8   8   STA $03           ; Select preparation.
08:9A9D   8   8   LDA #$04
08:9A9F   8   8   STA $4E           ; Reuse the former slide direction byte as counter $04.
08:9AA1   8   8   LDA #$08
08:9AA3   8   8   JSL $008549       ; Submit cue $08.
08:9AA7   8   8   LDA $4F
08:9AA9   8   8   STA $69           ; Restore the kick request direction.
08:9AAB   8   8   LDA $36
08:9AAD   8   8   BIT #$80
08:9AAF   8   8   BEQ $08:9AB5      ; If +$36 bit 7 is clear, leave +$56 as found.
08:9AB1   8   8   LDA #$10
08:9AB3   8   8   STA $56           ; Set +$56 to $10 when bit 7 is set.
08:9AB5   8   8   STZ $79           ; Clear both bytes of extra horizontal movement.
08:9AB7   8   8   STZ $7A
08:9AB9   8   8   LDA $11
08:9ABB   8   8   AND #$3F
08:9ABD   8   8   ORA $69
08:9ABF   8   8   STA $11           ; Update the pose direction.
08:9AC1   8   8   JSR $C375         ; Call the kick entry effect helper.
08:9AC4   8   8   LDA #$1B
08:9AC6   8   8   CLC
08:9AC7   8   8   ADC $6F
08:9AC9   8   8   JSR $C65A         ; Select animation $1B plus +$6F. No return precedes the countdown at $9ACC.
```

### 08:9ACC

Preparation ignores fresh Jump and decrements through zero.

```asm
; Source    M   X   Instruction       Interpretation
08:9ACC   8   8   DEC $4E           ; On entry $04 becomes $03. Counts $03, $02, $01 and $00 take the preparation tail.
08:9ACE   8   8   BMI $08:9AE4      ; The next decrement to $FF switches to impulse setup.
08:9AD0   8   8   LDA $59
08:9AD2   8   8   BNE $08:9ADA      ; A nonzero +$59 also selects the pose helper.
08:9AD4   8   8   LDA $3B
08:9AD6   8   8   BIT #$40
08:9AD8   8   8   BEQ $08:9ADF      ; The only new button tested here is Shot bit $40.
08:9ADA   8   8   LDA #$1B
08:9ADC   8   8   JSR $B79A         ; Update the pose while preparing.
08:9ADF   8   8   LDA #$64
08:9AE1   8   8   JMP $B957         ; Exit through the animation path without a movement call.
```

### 08:9AE4

Initialize the impulse without applying it to position.

```asm
; Source    M   X   Instruction       Interpretation
08:9AE4   8   8   LDA #$04
08:9AE6   8   8   STA $03           ; Select moving kick substate $04.
08:9AE8   8   8   LDA #$08
08:9AEA   8   8   STA $4E           ; The active countdown begins at eight.
08:9AEC   8   8   JSR $9B9F         ; Temporarily invert direction bit $40.
08:9AEF   8   8   JSR $BE74         ; Load the kick preset. Stag 2990 shows vertical speed $0553.
08:9AF2   8   8   REP #$20
08:9AF4  16   8   LDA #$0178
08:9AF7  16   8   LDX $56
08:9AF9  16   8   BEQ $08:9B06      ; Zero +$56 keeps $0178. Index registers are still eight bits under REP #$20.
08:9AFB  16   8   LDX $6C
08:9AFD  16   8   BNE $08:9B06      ; Nonzero +$6C also keeps $0178.
08:9AFF  16   8   LDX #$10
08:9B01  16   8   STX $55           ; Otherwise set +$55 to $10 and choose $0375.
08:9B03  16   8   LDA #$0375
08:9B06  16   8   STA $5C           ; Store the unsigned magnitude.
08:9B08  16   8   BIT $68
08:9B0A  16   8   BVS $08:9B10      ; Word BIT reads bit 6 of +$69 as V. Set keeps the magnitude positive.
08:9B0C  16   8   EOR #$FFFF
08:9B0F  16   8   INC A
08:9B10  16   8   STA $1A           ; Save signed horizontal speed.
08:9B12  16   8   SEP #$20
08:9B14   8   8   JMP $9B9F         ; Toggle direction back and return. Position waits for an active visit.
```

### 08:9B17

Moving kick ceiling cancellation.

```asm
; Source    M   X   Instruction       Interpretation
08:9B17   8   8   LDA $59
08:9B19   8   8   BNE $08:9B21      ; A nonzero pose gate takes the helper.
08:9B1B   8   8   LDA $3B
08:9B1D   8   8   BIT #$40
08:9B1F   8   8   BEQ $08:9B26      ; Otherwise the helper needs a Shot edge.
08:9B21   8   8   LDA #$1B
08:9B23   8   8   JSR $B6E7         ; Update the pose.
08:9B26   8   8   LDA $5E
08:9B28   8   8   BIT #$08
08:9B2A   8   8   BEQ $08:9B2F      ; Only absence of ceiling bit $08 reaches fresh Jump.
08:9B2C   8   8   JMP $BA25         ; Ceiling exits to fall before inspecting the kick timer or any new Jump.
```

### 08:9B2F

Fresh Jump with the direct +$2C route.

```asm
; Source    M   X   Instruction       Interpretation
08:9B2F   8   8   LDA $3B
08:9B31   8   8   BIT #$80
08:9B33   8   8   BEQ $08:9B70      ; No new press advances the existing countdown.
08:9B35   8   8   LDA $2C
08:9B37   8   8   BPL $08:9B43      ; Bit 7 clear requires the head and side probes.
08:9B39   8   8   AND #$40
08:9B3B   8   8   TAY               ; Use +$2C bit $40 as Y for the request.
08:9B3C   8   8   STZ $81
08:9B3E   8   8   INC $81           ; Force +$81 to one.
08:9B40   8   8   JMP $BA47         ; Request a new kick without decrementing the active countdown.
```

### 08:9B43

A re-kick through the probe route has stricter gates than a jump from slide.

```asm
; Source    M   X   Instruction       Interpretation
08:9B43   8   8   JSL $08D5B5       ; Test clearance above the player.
08:9B47   8   8   BCS $08:9B70      ; Carry set suppresses the request and continues the old countdown.
08:9B49   8   8   JSL $08D673       ; Obtain side probe result, carry and direction Y.
08:9B4D   8   8   BCC $08:9B70      ; Unlike the slide handler, a carry-clear result here rejects the request.
08:9B4F   8   8   CMP #$3E
08:9B51   8   8   BEQ $08:9B5C      ; Check the special $3E route before accepting.
08:9B53   8   8   CMP #$3F
08:9B55   8   8   BEQ $08:9B69      ; Check $3F separately.
08:9B57   8   8   BVC $08:9B59      ; The target equals the next instruction, so either V value reaches $9B59.
08:9B59   8   8   JMP $BA47         ; Accept the request using the side supplied in Y.
```

### 08:9B5C

Re-kick probe returned $3E.

```asm
; Source    M   X   Instruction       Interpretation
08:9B5C   8   8   LDA $8A
08:9B5E   8   8   BNE $08:9B59      ; A nonzero override restores normal kick admission.
08:9B60   8   8   LDA #$02
08:9B62   8   8   STA $26           ; Otherwise store $02 into +$26.
08:9B64   8   8   JSL $08DBE4       ; Handle the special outcome and return.
08:9B68   8   8   RTS
```

### 08:9B69

Re-kick probe returned $3F.

```asm
; Source    M   X   Instruction       Interpretation
08:9B69   8   8   LDA $8A
08:9B6B   8   8   BNE $08:9B59      ; A nonzero override restores normal kick admission.
08:9B6D   8   8   JMP $BA8E         ; Otherwise enter the state $0C route.
```

### 08:9B70

Held Jump matters on the transition from one to zero.

```asm
; Source    M   X   Instruction       Interpretation
08:9B70   8   8   DEC $4E           ; Advance the existing kick only if no earlier exit was taken.
08:9B72   8   8   BNE $08:9B8E      ; Results seven through one all bypass held Jump and reach $9B8E.
08:9B74   8   8   LDA $37
08:9B76   8   8   BIT #$80
08:9B78   8   8   BEQ $08:9B8B      ; At zero, a released Jump chooses fall without the ordinary kick movement call.
08:9B7A   8   8   LDA #$06
08:9B7C   8   8   STA $02           ; A held Jump instead selects the ordinary jump state.
08:9B7E   8   8   LDA #$02
08:9B80   8   8   STA $03           ; Resume its active substate, skipping the initial jump impulse.
08:9B82   8   8   LDA #$03
08:9B84   8   8   CLC
08:9B85   8   8   ADC $6F
08:9B87   8   8   JSR $C65A         ; Set animation $03 plus +$6F and return.
08:9B8A   8   8   RTS
```

### 08:9B8B

Released at expiry.

```asm
; Source    M   X   Instruction       Interpretation
08:9B8B   8   8   JMP $BA25         ; Return through the fall setter. No immediate jump to the fall dispatcher occurs here.
```

### 08:9B8E

Nonzero active counter.

```asm
; Source    M   X   Instruction       Interpretation
08:9B8E   8   8   JSR $C61A         ; Integrate with acceleration. Stag 2991 first moves with vertical velocity $0513 after subtracting $40.
08:9B91   8   8   LDA #$64
08:9B93   8   8   JMP $B930         ; Exit through the animation updater.
```

### 08:9B96

Additional delayed resume route.

```asm
; Source    M   X   Instruction       Interpretation
08:9B96   8   8   DEC $84           ; Substate $06 consumes the independent +$84 timer.
08:9B98   8   8   BNE $08:9B9E      ; Wait until the result is zero.
08:9B9A   8   8   LDA #$04
08:9B9C   8   8   STA $03           ; Restore substate $04 without moving here.
08:9B9E   8   8   RTS
```

### 08:9B9F

Direction toggle.

```asm
; Source    M   X   Instruction       Interpretation
08:9B9F   8   8   LDA $69
08:9BA1   8   8   EOR #$40
08:9BA3   8   8   STA $69           ; Change only +$69 bit $40. The two calls bracket impulse construction.
08:9BA5   8   8   RTS
```

### 08:B9B4

Land from slide.

```asm
; Source    M   X   Instruction       Interpretation
08:B9B4   8   8   SEP #$30
08:B9B6   8   8   STZ $55           ; Clear +$55.
08:B9B8   8   8   STZ $2F           ; Clear +$2F.
08:B9BA   8   8   STZ $02           ; Select state zero.
08:B9BC   8   8   STZ $03           ; Reset substate without overwriting either speed word.
08:B9BE   8   8   RTS
```

### 08:BA25

Shared fall setter.

```asm
; Source    M   X   Instruction       Interpretation
08:BA25   8   8   SEP #$30          ; Normalize A and index widths to bytes.
08:BA27   8   8   LDA #$08
08:BA29   8   8   JSR $C664         ; Select $08/$00.
08:BA2C   8   8   LDA #$08
08:BA2E   8   8   STA $2F           ; Set +$2F to eight. The caller determines whether to dispatch fall immediately.
08:BA30   8   8   RTS
```

### 08:BA47

Request wall kick.

```asm
; Source    M   X   Instruction       Interpretation
08:BA47   8   8   SEP #$30
08:BA49   8   8   STZ $55           ; Clear +$55.
08:BA4B   8   8   STZ $6C           ; Clear +$6C.
08:BA4D   8   8   TYA
08:BA4E   8   8   EOR #$40
08:BA50   8   8   STA $4F           ; Save Y XOR $40. The slide path prepared Y with the inverse of the retained direction.
08:BA52   8   8   LDA #$10
08:BA54   8   8   JMP $C664         ; Store $10 and clear the substate.
```

### 08:BA57

Request wall slide.

```asm
; Source    M   X   Instruction       Interpretation
08:BA57   8   8   SEP #$30
08:BA59   8   8   STZ $55           ; Clear +$55.
08:BA5B   8   8   STZ $2F           ; Clear +$2F.
08:BA5D   8   8   STZ $6C           ; Clear +$6C.
08:BA5F   8   8   LDA #$12
08:BA61   8   8   JMP $C664         ; Store $12 and clear the substate. No velocity write here.
```

### 08:BA8E

Common $3F handler.

```asm
; Source    M   X   Instruction       Interpretation
08:BA8E   8   8   SEP #$30
08:BA90   8   8   LDA #$80
08:BA92   8   8   STA $27           ; Set +$27 to $80.
08:BA94   8   8   STA $30           ; Set +$30 to $80.
08:BA96   8   8   STZ $6C           ; Clear +$6C.
08:BA98   8   8   LDA #$0C
08:BA9A   8   8   JMP $C664         ; Select $0C with a cleared substate.
```

### 08:BE74

State-based velocity loader.

```asm
; Source    M   X   Instruction       Interpretation
08:BE74   8   8   LDA $02
08:BE76   8   8   STA $0000         ; Save the raw even state byte.
08:BE79   8   8   ASL A
08:BE7A   8   8   CLC
08:BE7B   8   8   ADC $0000
08:BE7E   8   8   TAX               ; X = 3 times that byte, giving a six-byte stride across successive even states.
08:BE7F   8   8   REP #$20
08:BE81  16   8   LDA $AE5D,X       ; Read the horizontal word at DB:$AE5D+X. The $06 data bank matches both captured records.
08:BE84  16   8   BIT $68
08:BE86  16   8   BVS $08:BE8C      ; Keep the positive word when +$69 bit 6 is set, otherwise negate it.
08:BE88  16   8   EOR #$FFFF
08:BE8B  16   8   INC A
08:BE8C  16   8   STA $1A           ; Write signed VX.
08:BE8E  16   8   LDA $AE5F,X       ; Load VY from record offset two. Captured X is $30 for kick and $36 for slide.
08:BE91  16   8   STA $1C           ; Store the signed vertical word.
08:BE93  16   8   SEP #$20
08:BE95   8   8   LDA $AE61,X
08:BE98   8   8   STA $1E           ; Store only the byte at record offset four to +$1E. This routine does not copy offset five.
08:BE9A   8   8   RTS
```

### 08:C171

First dust gates after slide movement.

```asm
; Source    M   X   Instruction       Interpretation
08:C171   8   8   LDA $70
08:C173   8   8   BIT #$01
08:C175   8   8   BNE $08:C1CD      ; The low bit of +$70 can block this effect.
08:C177   8   8   LDA $77
08:C179   8   8   BNE $08:C1CD      ; A remaining hold blocks it. The final zero-speed tick already passes this particular test.
08:C17B   8   8   LDA $09CC
08:C17E   8   8   BIT #$03
08:C180   8   8   BNE $08:C1CD      ; Require both low bits of $09CC clear before additional checks at $C182.
```

### 08:C61F

Slide movement wrapper.

```asm
; Source    M   X   Instruction       Interpretation
08:C61F   8   8   JSL $00D9AF       ; Direct integration via $00:D9AF.
08:C623   8   8   RTS
```

### 08:C664

Set a state with a clean substate.

```asm
; Source    M   X   Instruction       Interpretation
08:C664   8   8   STA $02           ; Write the state byte provided in A.
08:C666   8   8   STZ $03           ; Clear the substate, leaving movement and timer fields alone.
08:C668   8   8   RTS
```

### 08:C669

Reset movement magnitude.

```asm
; Source    M   X   Instruction       Interpretation
08:C669   8   8   REP #$20
08:C66B  16   8   LDA #$0178
08:C66E  16   8   STA $5C           ; Write $0178 using A16. Indices remain eight bits.
08:C670  16   8   SEP #$20
08:C672   8   8   RTS
```

### 08:D673

Try the positive horizontal probe first, then the negative probe only on a miss.

```asm
; Source    M   X   Instruction       Interpretation
08:D673   8   8   JSL $08D685       ; The first probe uses the positive side offset.
08:D677   8   8   BCS $08:D682      ; On success jump to Y = $00, preserving carry.
08:D679   8   8   JSL $08D692       ; Try the negative offset if the first probe failed.
08:D67D   8   8   BCC $08:D684      ; On a second failure return with carry clear and no assigned side.
08:D67F   8   8   LDY #$40          ; A hit on the second side returns Y = $40 and carry set.
08:D681   8   8   RTL
```

### 08:D682

Successful first probe or failed second probe.

```asm
; Source    M   X   Instruction       Interpretation
08:D682   8   8   LDY #$00          ; First-side success assigns Y = $00. A double miss branches directly to RTL.
08:D684   8   8   RTL
```

### 08:D685

Positive side offset.

```asm
; Source    M   X   Instruction       Interpretation
08:D685   8   8   SEP #$20
08:D687   8   8   REP #$11          ; Widen the index and clear carry.
08:D689   8  16   LDX $20           ; Read the collision descriptor address from +$20.
08:D68B   8  16   LDA $0007,X
08:D68E   8  16   ADC #$08          ; Add eight to the extent at descriptor offset seven.
08:D690   8  16   BRA $08:D6A0      ; Join the common sample setup.
```

### 08:D692

Negative side offset and common sample setup.

```asm
; Source    M   X   Instruction       Interpretation
08:D692   8   8   SEP #$21          ; Set carry for subtraction and retain byte A.
08:D694   8   8   REP #$10
08:D696   8  16   LDX $20
08:D698   8  16   LDA $0007,X
08:D69B   8  16   EOR #$FF
08:D69D   8  16   INC A
08:D69E   8  16   SBC #$08          ; Use the negative extent minus eight.
08:D6A0   8  16   CLC
08:D6A1   8  16   ADC $0005,X
08:D6A4   8  16   STA $29           ; Store the horizontal offset after adding the descriptor origin.
08:D6A6   8  16   STZ $81           ; Each probe clears +$81 before classifying its samples.
08:D6A8   8  16   LDA $0006,X
08:D6AB   8  16   CLC
08:D6AC   8  16   ADC $0008,X
08:D6AF   8  16   SEC
08:D6B0   8  16   SBC $0009,X
08:D6B3   8  16   STA $2A           ; Store descriptor byte +6 plus +8 minus +9 for the first vertical offset.
```

### 08:D6B5

Check three heights for this side.

```asm
; Source    M   X   Instruction       Interpretation
08:D6B5   8  16   JSR $CB60         ; Sample the first point and isolate the low six bits.
08:D6B8   8  16   AND #$3F
08:D6BA   8  16   CMP #$3C
08:D6BC   8  16   BEQ $08:D6F7      ; A first sample of $3C returns through a distinct V-set exit.
08:D6BE   8  16   CMP #$33
08:D6C0   8  16   BCS $08:D6EA      ; Values at or above $33 proceed to the $36 exclusion.
08:D6C2   8  16   INC $81           ; Increment +$81 on the way to the second sample.
08:D6C4   8  16   LDX $20
08:D6C6   8  16   LDA $0006,X
08:D6C9   8  16   STA $2A           ; Use descriptor offset six as the second height.
08:D6CB   8  16   JSR $CB60
08:D6CE   8  16   AND #$3F
08:D6D0   8  16   CMP #$33
08:D6D2   8  16   BCS $08:D6EA      ; A qualifying second sample also reaches the exclusion.
08:D6D4   8  16   INC $81           ; Count a second failed height.
08:D6D6   8  16   LDX $20
08:D6D8   8  16   LDA $0006,X
08:D6DB   8  16   SEC
08:D6DC   8  16   SBC $0008,X
08:D6DF   8  16   STA $2A           ; Set the final height to descriptor byte six minus byte eight.
08:D6E1   8  16   JSR $CB60
08:D6E4   8  16   AND #$3F
08:D6E6   8  16   CMP #$33
08:D6E8   8  16   BCC $08:D6F3      ; All three below $33 return carry clear.
08:D6EA   8  16   CMP #$36
08:D6EC   8  16   BEQ $08:D6F3      ; Reject $36 even though it passes the threshold.
08:D6EE   8  16   SEP #$11          ; Set carry and restore eight-bit indices.
08:D6F0   8   8   REP #$40          ; Clear V for this success exit.
08:D6F2   8   8   RTL
```

### 08:D6F3

Rejected side probe.

```asm
; Source    M   X   Instruction       Interpretation
08:D6F3   8  16   SEP #$10
08:D6F5   8   8   CLC               ; Clear carry, preserving the sample byte.
08:D6F6   8   8   RTL
```

### 08:D6F7

Distinct first-height $3C return.

```asm
; Source    M   X   Instruction       Interpretation
08:D6F7   8  16   SEP #$50          ; Restore eight-bit indices and set V. Carry remains set by the equal compare.
08:D6F9   8   8   RTL
```

### 00:D9AF

Velocity-only position update.

```asm
; Source    M   X   Instruction       Interpretation
00:D9AF   8   8   PHP
00:D9B0   8   8   REP #$21          ; Enter 16-bit addition with carry clear.
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A
00:D9B6  16   8   STA $04           ; Write the low 16 bits of X plus VX.
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1      ; A negative horizontal speed needs high extension $FF.
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06
00:D9C3   8   8   STA $06           ; Write high X including the carry.
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C
00:D9CC  16   8   STA $07           ; Store low Y minus VY. Positive velocity is upward.
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA      ; Extend negative VY with $FF for the high byte.
00:D9D7   8   8   DEC $0000
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000
00:D9DF   8   8   STA $09           ; Store high Y including borrow. No acceleration term was applied.
00:D9E1   8   8   PLP               ; Restore caller status before returning.
```

### 00:D9E2

Return to the slide wrapper after restoring its status.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; The $C61F caller entered with A8 and X8.
```

## Sources

- `docs/parity/x2-wall-kick-input-source.json`
- `docs/parity/stag-wall-kick-entry-source.json`
- `docs/parity/stag-wall-kick-entry-instructions.csv`
- `docs/parity/stag-wall-floor-source.json`
- `docs/parity/stag-wall-floor-instructions.csv`
- `docs/parity/x2-wall-slide-dust-source.json`

## Open questions

- This is local static decoding with cross-checks against existing instruction CSVs, without a new emulator run or whole-scene parity claim. Stag 2984 to 2991 covers slide admission, immediate kick, preparation and the first motion. Stag 1178 covers floor contact without a Jump edge. Neither establishes simultaneous Jump and floor, eight uninterrupted slide visits or the held/released decision at kick expiry.
- The captured status and index values support the motion loads. The $06 data bank is inferred from matching ROM records and trace values. DB was not logged in those CSVs.
- The higher-level meaning of $3E/$3F and the source of the delayed $06 kick substate are outside this review. Subsequent world collision and other dispatcher work can change position or state after these routines.
