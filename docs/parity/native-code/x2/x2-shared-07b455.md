# X2 — Crystal Snail from ordinary and pad seven admission through five rebounds and HP release

Entry `$07:B455` at file offset `$03B455` in the unheadered image. X2 USA. D selects type 3 ID $1D and DBR=$06. The actor wrapper at $00:D211 copies integer X and Y to +$22 and +$24 and clears the display sign before each byte-width dispatch. At $07:B455 A is 16 bits, X is 8 bits and the angle word has just been cleared in x2-service-07bdc6. The admission gate hands the display code a boss pointer, an entry descriptor and a temporary source table before selecting the shell. The ten-entry subphase table separates the 30-movement sweep delay from the later 30-visit pause. The first approach to zero upward speed selects the braking handoff before the last motion update. Subsequent rate changes use the global tick residue.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $1D at D | +$01 | 1 | Lifecycle, zero through release and two thereafter. | `07:B42D`, `07:B532` |
| Type 3 ID $1D at D | +$02 | 1 | Even pre-combat action, cleared to idle on release. | `07:B3DE`, `07:B402`, `07:B425`, `07:B534` |
| Type 3 ID $1D at D | +$03 | 1 | Even presentation phase offset. | `07:B464`, `07:B48B`, `07:B4DB`, `07:B4EC`, `07:B509`, `07:B553`, `07:B56E`, `07:B58A`, `07:B5A3`, `07:B5C0` |
| Type 3 ID $1D at D | +$05 | 2 | World X on the masked page. Subpixels are separate. | `07:B4AE` |
| Type 3 ID $1D at D | +$08 | 2 | World Y at the masked camera top. | `07:B4B6` |
| Type 3 ID $1D at D | +$0C | 2 | Slow timer starts at zero after presentation. | `07:B538`, `07:B53A` |
| Type 3 ID $1D at D | +$0F | 1 | Animation marker. Sign ends the program and bit six triggers the roar cue. | `07:B4E6`, `07:B4F9`, `07:B503` |
| Type 3 ID $1D at D | +$16 | 1 | Shell animation group $2F. | `07:B493` |
| Type 3 ID $1D at D | +$18 | 1 | Body resource selector, cleared for the shell. | `07:B42F`, `07:B49B` |
| Type 3 ID $1D at D | +$1C | 2 | Signed upward velocity in 8.8 units. The high byte alone is clamped during descent. | `07:B4BB`, `07:B4D5`, `07:B594`, `07:B5C7`, `07:B5D0`, `07:BD90`, `07:BD94` |
| Type 3 ID $1D at D | +$1E | 2 | Vertical and horizontal acceleration bytes in that order. Set to 22 and zero, then low becomes 64. | `07:B4C0`, `07:B5AB` |
| Type 3 ID $1D at D | +$20 | 2 | Descriptor pointer for the entry shell. | `07:B458` |
| Type 3 ID $1D at D | +$27 | 1 | HP count with bit seven flagging an update. | `07:B51C`, `07:B527` |
| Type 3 ID $1D at D | +$2B | 1 | Prior terrain flags, bit two indicates a floor. | `07:B49D`, `07:B5AE` |
| Type 3 ID $1D at D | +$2F | 1 | Flight mode cleared by the fifth contact. | `07:B5C2` |
| Type 3 ID $1D at D | +$31 | 2 | Early resource table base, switched by shell preparation. | `07:BE74`, `07:B4C9` |
| Type 3 ID $1D at D | +$33 | 1 | Retained pause timer, later the two-turn fill delay. | `07:B5A7`, `07:B54D`, `07:B50D`, `07:B514`, `07:B51A` |
| Type 3 ID $1D at D | +$34 | 1 | Remaining contacts. | `07:B58E`, `07:B5BA` |
| Type 3 ID $1D at D | +$35 | 1 | No-sweep countdown checked after the phase. | `07:B469`, `07:B48F`, `07:B4CF`, `07:B4D3`, `07:B4DD` |
| Type 3 ID $1D at D | +$36 | 2 | Cached selector and attributes used for later restoration. | `07:B431`, `07:B435` |
| Type 3 ID $1D at D | +$3B | 2 | Nine-bit rotation angle in a word. | `07:B57C`, `07:B592` |
| Type 3 ID $1D at D | +$3E | 2 | Angular speed word. | `07:B4C5`, `07:B562`, `07:B573` |
| Low WRAM | $0040 | 1 | Room task status in the low WRAM mirror. | `07:B41E`, `07:B421` |
| Low WRAM | $09CC | 1 | Global frame low byte. Rate changes on multiples of eight. | `07:B559`, `07:B55C` |
| Low WRAM | $1F18 | 1 | Regular fight selects eight. The rematch preserves the checkpoint selector. | `07:B3FD`, `07:B41A` |
| Low WRAM | $1F1F | 2 | Boss HUD slot pointer. | `07:B45B` |
| Low WRAM | $1F36 | 1 | Room completion signal for a previously cleared ordinary stage. | `07:B3F4` |
| Low WRAM | $1F39 | 1 | Optional command enable at admission and release. | `07:B40E`, `07:B540` |
| Low WRAM | $1FBB | 1 | Bit six suppresses only the ordinary introduction. | `07:B3EF` |
| Low WRAM | $1E5D | 2 | Camera left before masking. | `07:B4A5` |
| Low WRAM | $1E60 | 2 | Camera top before masking. | `07:B4B0` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:B3D8` | `DE B3` | `07` | `07:B3DE` | `07:B3D5` | Enter pre-combat at main offset $00. |
| `07:B3E3` | `E9 B3` | `07` | `07:B3E9` | `07:B3E0` | Admission, resource wait, presentation by action offset $00. |
| `07:B3E5` | `1E B4` | `07` | `07:B41E` | `07:B3E0` | Admission, resource wait, presentation by action offset $02. |
| `07:B3E7` | `64 B4` | `07` | `07:B464` | `07:B3E0` | Admission, resource wait, presentation by action offset $04. |
| `07:B475` | `89 B4` | `07` | `07:B489` | `07:B466` | Intro phase offset $00. |
| `07:B477` | `CC B4` | `07` | `07:B4CC` | `07:B466` | Intro phase offset $02. |
| `07:B479` | `E6 B4` | `07` | `07:B4E6` | `07:B466` | Intro phase offset $04. |
| `07:B47B` | `F9 B4` | `07` | `07:B4F9` | `07:B466` | Intro phase offset $06. |
| `07:B47D` | `14 B5` | `07` | `07:B514` | `07:B466` | Intro phase offset $08. |
| `07:B47F` | `4D B5` | `07` | `07:B54D` | `07:B466` | Intro phase offset $0A. |
| `07:B481` | `59 B5` | `07` | `07:B559` | `07:B466` | Intro phase offset $0C. |
| `07:B483` | `7A B5` | `07` | `07:B57A` | `07:B466` | Intro phase offset $0E. |
| `07:B485` | `A1 B5` | `07` | `07:B5A1` | `07:B466` | Intro phase offset $10. |
| `07:B487` | `AE B5` | `07` | `07:B5AE` | `07:B466` | Intro phase offset $12. |
| `07:B456` | `0A C6` | `06` | `06:C60A` | `07:B455` | Entry shell and terrain descriptor in DBR. |
| `07:BE72` | `4B A4` | `05` | `05:A44B` | `07:BE71` | Early relative-list base in the reader’s temporary bank. |
| `07:B3EA` | `DF E2 08` | encoded | `08:E2DF` | `07:B3E9` | Compare $1FAD with $0C in byte mode. |
| `07:B3F8` | `5C DB 00` | encoded | `00:DB5C` | `07:B3F7` | Retire this actor without activating the encounter. |
| `07:B405` | `DD DC 08` | encoded | `08:DCDD` | `07:B404` | Request player lock through the common transition helper. |
| `07:B40B` | `9D 84 00` | encoded | `00:849D` | `07:B40A` | Submit command $5F before testing the optional channel. |
| `07:B417` | `57 84 00` | encoded | `00:8457` | `07:B416` | Submit command $27. |
| `07:B41B` | `18 AD 00` | encoded | `00:AD18` | `07:B41A` | Start the room resource task at $00:AD38 and return to the actor pass. |
| `07:B42A` | `22 DA 00` | encoded | `00:DA22` | `07:B429` | Read the common actor header and initialize its resources. |
| `07:B461` | `6F BE` | `07` | `07:BE6F` | `07:B460` | Install the initial relative-list base at +$31 before returning. |
| `07:B46E` | `5E CD 08` | encoded | `08:CD5E` | `07:B46D` | Resolve terrain with the current descriptor and the saved previous coordinates. |
| `07:B472` | `59 D8 00` | encoded | `00:D859` | `07:B471` | Return through the shared display bounds and queue selector. |
| `07:B498` | `90 C6 08` | encoded | `08:C690` | `07:B497` | Select pose two. |
| `07:B4A0` | `B8 C9 08` | encoded | `08:C9B8` | `07:B49F` | Initialize the pose transfer state. |
| `07:B4CA` | `79 BE` | `07` | `07:BE79` | `07:B4C9` | Install the shell source at $05:A49C, then return to $07:B469. |
| `07:B4CD` | `C6 BD` | `07` | `07:BDC6` | `07:B4CC` | Issue one rotation part. Every third part advances the angle. |
| `07:B4E0` | `57 D9 00` | encoded | `00:D957` | `07:B4DF` | Add upward acceleration and integrate the updated velocity. |
| `07:B4E4` | `8E BD` | `07` | `07:BD8E` | `07:B4E3` | Clamp the descending high byte only after integration. |
| `07:B4F1` | `90 C6 08` | encoded | `08:C690` | `07:B4F0` | Install body animation two. |
| `07:B4F5` | `73 C6 08` | encoded | `08:C673` | `07:B4F4` | Advance the selected program even on the transition. |
| `07:B500` | `1E 85 00` | encoded | `00:851E` | `07:B4FF` | Queue panned command $70. |
| `07:B510` | `73 C6 08` | encoded | `08:C673` | `07:B50F` | Advance even on the last roar visit. |
| `07:B52C` | `1E 85 00` | encoded | `00:851E` | `07:B52B` | Queue command $15 on every increment. |
| `07:B53D` | `02 DD 08` | encoded | `08:DD02` | `07:B53C` | Send player command $80. |
| `07:B549` | `57 84 00` | encoded | `00:8457` | `07:B548` | Submit $1A. |
| `07:B578` | `C6 BD` | `07` | `07:BDC6` | `07:B577` | Rotate one part on every visit, including the transition. |
| `07:B599` | `C6 BD` | `07` | `07:BDC6` | `07:B598` | First of three consecutive passes. |
| `07:B59C` | `C6 BD` | `07` | `07:BDC6` | `07:B59B` | Second pass. The initial cursor is preserved across the batch. |
| `07:B59F` | `C6 BD` | `07` | `07:BDC6` | `07:B59E` | Last pass or the only pass. The batch decrements the angle once, yielding 504. |
| `07:B5B7` | `1E 85 00` | encoded | `00:851E` | `07:B5B6` | Queue impact command $73 before counting it. |
| `07:B5D5` | `19 D9 00` | encoded | `00:D919` | `07:B5D4` | Subtract the actor acceleration bytes and integrate both axes. |
| `07:B5DB` | `03 E3 08` | encoded | `08:E303` | `07:B5DA` | Append the associated transfer after motion. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:B3D5

Link the missing lifecycle word to the existing dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:B3D5   8   8   JMP ($B3D8,X)     ; Byte X comes from main state +$01. Only the offset-zero word is added to the dispatch receipts here.
```

### 07:B3DE

Dispatch pre-combat action by even byte offset.

```asm
; Source    M   X   Instruction       Interpretation
07:B3DE   8   8   LDX $02           ; Fetch +$02. The three choices are admission, resource wait and the intro handler.
07:B3E0   8   8   JMP ($B3E3,X)     ; Jump within the current program bank.
```

### 07:B3E9

Check the rematch before consulting the completion byte.

```asm
; Source    M   X   Instruction       Interpretation
07:B3E9   8   8   JSL $08E2DF       ; Compare $1FAD with $0C in byte mode.
07:B3ED   8   8   BEQ $07:B400      ; Z set skips both the ordinary win test and the ordinary selector override.
07:B3EF   8   8   BIT $1FBB         ; BIT copies bit six of the Crystal Hunter high byte to V.
07:B3F2   8   8   BVC $07:B3FB      ; V clear admits the regular encounter.
07:B3F4   8   8   INC $1F36         ; Signal room completion by incrementing the byte.
07:B3F7   8   8   JML $00DB5C       ; Retire this actor without activating the encounter.
```

### 07:B3FB

Start the room and request the asynchronous loader.

```asm
; Source    M   X   Instruction       Interpretation
07:B3FB   8   8   LDA #$08          ; Ordinary selector eight.
07:B3FD   8   8   STA $1F18         ; Only the ordinary route reaches this write. The rematch keeps its inherited selector.
07:B400   8   8   LDA #$02          ; Both paths select the wait action.
07:B402   8   8   STA $02
07:B404   8   8   JSL $08DCDD       ; Request player lock through the common transition helper.
07:B408   8   8   LDA #$5F
07:B40A   8   8   JSL $00849D       ; Submit command $5F before testing the optional channel.
07:B40E   8   8   LDA $001F39       ; Read the flag from bank zero explicitly.
07:B412   8   8   BEQ $07:B41A      ; Skip only the optional request.
07:B414   8   8   LDA #$27
07:B416   8   8   JSL $008457       ; Submit command $27.
07:B41A   8   8   JML $00AD18       ; Start the room resource task at $00:AD38 and return to the actor pass.
```

### 07:B41E

Do not initialize the body until the loader releases its slot.

```asm
; Source    M   X   Instruction       Interpretation
07:B41E   8   8   LDA $0040         ; Read the low status byte at $0040 in the mirror.
07:B421   8   8   BNE $07:B463      ; Any nonzero value returns immediately.
07:B423   8   8   LDA #$04          ; Select the introduction and clear its subphase.
07:B425   8   8   STA $02
07:B427   8   8   STZ $03
07:B429   8   8   JSL $00DA22       ; Read the common actor header and initialize its resources.
07:B42D   8   8   STZ $01           ; Keep the actor in pre-combat state zero.
07:B42F   8   8   LDA $18
07:B431   8   8   STA $36           ; Save the resource selector for emergence.
07:B433   8   8   LDA $11
07:B435   8   8   STA $37           ; Save attributes used to restore the presentation.
07:B437   8   8   LDA #$02
07:B439   8   8   STA $12           ; Queue offset two. Continue into the header and angle setup at $07:B43B.
```

### 07:B455

Publish the entry shell descriptor and active boss pointer.

```asm
; Source    M   X   Instruction       Interpretation
07:B455  16   8   LDA #$C60A        ; Load the offset of the short shell descriptor.
07:B458  16   8   STA $20           ; Store both bytes with word A.
07:B45A  16   8   TDC               ; TDC returns the body record address.
07:B45B  16   8   STA $1F1F         ; Expose the boss slot to the HUD.
07:B45E  16   8   SEP #$20          ; Restore byte A.
07:B460   8   8   JSR $BE6F         ; Install the initial relative-list base at +$31 before returning.
```

### 07:B463

Return to the caller on a busy or newly initialized slot.

```asm
; Source    M   X   Instruction       Interpretation
07:B463   8   8   RTL               ; The next scan retries or dispatches intro subphase zero.
```

### 07:B464

Call one of ten phases, read the updated delay and submit.

```asm
; Source    M   X   Instruction       Interpretation
07:B464   8   8   LDX $03           ; Load +$03 directly as a byte offset.
07:B466   8   8   JSR ($B475,X)     ; Call the phase before the sweep.
07:B469   8   8   LDA $35           ; Test the current delay after the phase can decrement it.
07:B46B   8   8   BNE $07:B471      ; Skip all terrain checks for a nonzero result.
07:B46D   8   8   JSL $08CD5E       ; Resolve terrain with the current descriptor and the saved previous coordinates.
07:B471   8   8   JML $00D859       ; Return through the shared display bounds and queue selector.
```

### 07:B489

Prepare the rotating shell above the arena.

```asm
; Source    M   X   Instruction       Interpretation
07:B489   8   8   LDA #$02          ; Enter the drop phase.
07:B48B   8   8   STA $03
07:B48D   8   8   LDA #$1E
07:B48F   8   8   STA $35           ; Load 30 into the terrain gate.
07:B491   8   8   LDA #$2F
07:B493   8   8   STA $16           ; Select shell group $2F.
07:B495   8   8   LDA #$02
07:B497   8   8   JSL $08C690       ; Select pose two.
07:B49B   8   8   STZ $18           ; Clear the resource byte after saving it on the preceding turn.
07:B49D   8   8   STZ $2B           ; Clear terrain flags.
07:B49F   8   8   JSL $08C9B8       ; Initialize the pose transfer state.
07:B4A3   8   8   REP #$21          ; Widen A and clear carry.
07:B4A5  16   8   LDA $1E5D
07:B4A8  16   8   AND #$1F00        ; Keep only horizontal page bits 8 through 12.
07:B4AB  16   8   ADC #$00D0        ; Place the shell 208 pixels from the page boundary.
07:B4AE  16   8   STA $05
07:B4B0  16   8   LDA $1E60
07:B4B3  16   8   AND #$1F00        ; Use the masked camera top instead of the event Y.
07:B4B6  16   8   STA $08
07:B4B8  16   8   LDA #$F800        ; Initial upward speed −2048 in 8.8 units.
07:B4BB  16   8   STA $1C
07:B4BD  16   8   LDA #$0016        ; Braking acceleration 22.
07:B4C0  16   8   STA $1E
07:B4C2  16   8   LDA #$002A        ; Angular step 42.
07:B4C5  16   8   STA $3E
07:B4C7  16   8   SEP #$20
07:B4C9   8   8   JMP $BE79         ; Install the shell source at $05:A49C, then return to $07:B469.
```

### 07:B4CC

Advance one rotation part and detect braking before integrating.

```asm
; Source    M   X   Instruction       Interpretation
07:B4CC   8   8   JSR $BDC6         ; Issue one rotation part. Every third part advances the angle.
07:B4CF   8   8   LDA $35           ; Read the remaining delay.
07:B4D1   8   8   BEQ $07:B4D5      ; A zero count stays zero.
07:B4D3   8   8   DEC $35           ; Decrement before the sweep decision.
07:B4D5   8   8   LDA $1D           ; Test only the signed speed high byte for zero.
07:B4D7   8   8   BNE $07:B4DF      ; Either nonzero sign keeps the current phase.
07:B4D9   8   8   LDA #$10
07:B4DB   8   8   STA $03           ; Arm the one-turn braking handoff.
07:B4DD   8   8   STZ $35           ; Permit this terrain pass even on an early stop.
07:B4DF   8   8   JSL $00D957       ; Add upward acceleration and integrate the updated velocity.
07:B4E3   8   8   JMP $BD8E         ; Clamp the descending high byte only after integration.
```

### 07:B4E6

Consume the emergence terminal marker before advancing.

```asm
; Source    M   X   Instruction       Interpretation
07:B4E6   8   8   LDA $0F           ; Read the current animation flags.
07:B4E8   8   8   BPL $07:B4F4      ; N clear continues the same program.
07:B4EA   8   8   LDA #$06
07:B4EC   8   8   STA $03           ; Select roar.
07:B4EE   8   8   LDA #$02
07:B4F0   8   8   JSL $08C690       ; Install body animation two.
07:B4F4   8   8   JSL $08C673       ; Advance the selected program even on the transition.
07:B4F8   8   8   RTS
```

### 07:B4F9

Test the roar cue separately from its terminal bit.

```asm
; Source    M   X   Instruction       Interpretation
07:B4F9   8   8   BIT $0F           ; BIT copies marker bit six to V.
07:B4FB   8   8   BVC $07:B503      ; V clear suppresses the cue.
07:B4FD   8   8   LDA #$70
07:B4FF   8   8   JSL $00851E       ; Queue panned command $70.
07:B503   8   8   LDA $0F           ; Reload the marker after the call.
07:B505   8   8   BPL $07:B50F      ; N clear retains roar.
07:B507   8   8   LDA #$08
07:B509   8   8   STA $03           ; Select health fill.
07:B50B   8   8   LDA #$02
07:B50D   8   8   STA $33           ; Seed the first two-visit delay.
07:B50F   8   8   JSL $08C673       ; Advance even on the last roar visit.
07:B513   8   8   RTS
```

### 07:B514

Fill every two visits and test the already-full case first.

```asm
; Source    M   X   Instruction       Interpretation
07:B514   8   8   DEC $33           ; Decrement the byte at +$33.
07:B516   8   8   BNE $07:B54C      ; Return on the intervening visit.
07:B518   8   8   LDA #$02
07:B51A   8   8   STA $33           ; Reload two before either outcome.
07:B51C   8   8   LDA $27
07:B51E   8   8   AND #$7F          ; Ignore the pending-display bit.
07:B520   8   8   CMP #$20
07:B522   8   8   BEQ $07:B530      ; Equality at 32 releases. There is no unsigned greater-than test here.
07:B524   8   8   INC A             ; Increase the masked count by one.
07:B525   8   8   ORA #$80
07:B527   8   8   STA $27           ; Publish HP with bit seven set for the HUD.
07:B529   8   8   LDA #$15
07:B52B   8   8   JSL $00851E       ; Queue command $15 on every increment.
07:B52F   8   8   RTS
```

### 07:B530

Enter combat and release the player before the final queue pass.

```asm
; Source    M   X   Instruction       Interpretation
07:B530   8   8   LDA #$02
07:B532   8   8   STA $01           ; Main offset two selects combat on the following visit.
07:B534   8   8   STZ $02           ; Select idle.
07:B536   8   8   STZ $03           ; Clear the action phase.
07:B538   8   8   STZ $0C           ; Clear both bytes of the slow timer.
07:B53A   8   8   STZ $0D
07:B53C   8   8   JSL $08DD02       ; Send player command $80.
07:B540   8   8   LDA $001F39
07:B544   8   8   BEQ $07:B54C      ; Omit the optional command when disabled.
07:B546   8   8   LDA #$1A
07:B548   8   8   JSL $008457       ; Submit $1A.
07:B54C   8   8   RTS               ; Shared return to the intro terrain gate.
```

### 07:B54D

Spend the retained 30 ticks after the last impact.

```asm
; Source    M   X   Instruction       Interpretation
07:B54D   8   8   DEC $33           ; The count was seeded at $07:B5A7.
07:B54F   8   8   BNE $07:B558      ; Return with no change before expiry.
07:B551   8   8   LDA #$04
07:B553   8   8   STA $03           ; Phase four. Continue with the previously reviewed tail at $07:B555 which installs body animation eight.
```

### 07:B558

Pause return.

```asm
; Source    M   X   Instruction       Interpretation
07:B558   8   8   RTS               ; The caller still runs the terrain and display passes.
```

### 07:B559

Slow the shell on the global eight-tick boundary.

```asm
; Source    M   X   Instruction       Interpretation
07:B559   8   8   LDA $09CC         ; Read logic tick low.
07:B55C   8   8   AND #$07
07:B55E   8   8   BNE $07:B577      ; A nonzero low-three-bit residue skips the rate adjustment only.
07:B560   8   8   REP #$21          ; Word A, clear carry for rate minus one.
07:B562  16   8   LDA $3E
07:B564  16   8   ADC #$FFFF        ; Add −1.
07:B567  16   8   CMP #$0010
07:B56A  16   8   BPL $07:B573      ; For this countdown retain rates down to 16. BPL tests subtraction sign.
07:B56C  16   8   LDX #$0E
07:B56E  16   8   STX $03           ; The next attempted value of 15 selects alignment.
07:B570  16   8   LDA #$0008        ; Jump directly to angular rate eight.
07:B573  16   8   STA $3E           ; Save both bytes of the new rate.
07:B575  16   8   SEP #$20
07:B577   8   8   JMP $BDC6         ; Rotate one part on every visit, including the transition.
```

### 07:B57A

Wait for the angle window and publish a full batch.

```asm
; Source    M   X   Instruction       Interpretation
07:B57A   8   8   REP #$21          ; Select word A and clear carry.
07:B57C  16   8   LDA $3B
07:B57E  16   8   ADC #$0004        ; Bias the current nine-bit angle by four.
07:B581  16   8   CMP #$0010
07:B584  16   8   SEP #$20
07:B586   8   8   BCS $07:B59E      ; Carry set for angles 12 and up. Process a single part and retry next time.
07:B588   8   8   LDA #$12
07:B58A   8   8   STA $03           ; Enter the bouncing phase.
07:B58C   8   8   LDA #$05
07:B58E   8   8   STA $34           ; Budget five contacts.
07:B590   8   8   REP #$20
07:B592  16   8   STZ $3B           ; Reset both angle bytes.
07:B594  16   8   STZ $1C           ; Zero the upward velocity.
07:B596  16   8   SEP #$20
07:B598   8   8   JSR $BDC6         ; First of three consecutive passes.
07:B59B   8   8   JSR $BDC6         ; Second pass. The initial cursor is preserved across the batch.
07:B59E   8   8   JMP $BDC6         ; Last pass or the only pass. The batch decrements the angle once, yielding 504.
```

### 07:B5A1

Prepare the slowdown without moving on this visit.

```asm
; Source    M   X   Instruction       Interpretation
07:B5A1   8   8   LDA #$0C
07:B5A3   8   8   STA $03           ; Select subphase $0C.
07:B5A5   8   8   LDA #$1E
07:B5A7   8   8   STA $33           ; Set the later pause counter to 30.
07:B5A9   8   8   LDA #$40
07:B5AB   8   8   STA $1E           ; Change the vertical acceleration low byte to 64.
07:B5AD   8   8   RTS
```

### 07:B5AE

Consume the preceding sweep and distinguish the last impact.

```asm
; Source    M   X   Instruction       Interpretation
07:B5AE   8   8   LDA $2B           ; Read last turn’s terrain flags.
07:B5B0   8   8   BIT #$04
07:B5B2   8   8   BEQ $07:B5D4      ; No floor bit means gravity only.
07:B5B4   8   8   LDA #$73
07:B5B6   8   8   JSL $00851E       ; Queue impact command $73 before counting it.
07:B5BA   8   8   DEC $34           ; Consume one of five contacts.
07:B5BC   8   8   BNE $07:B5C5      ; The first four invert the incoming vertical speed.
07:B5BE   8   8   LDA #$0A
07:B5C0   8   8   STA $03           ; The fifth starts the pause, skipping both motion calls.
07:B5C2   8   8   STZ $2F           ; Clear the flight flag. The common sweep still runs.
07:B5C4   8   8   RTS
```

### 07:B5C5

Invert and damp on rebound, then apply acceleration and integrate.

```asm
; Source    M   X   Instruction       Interpretation
07:B5C5   8   8   REP #$21          ; Clear carry and select word A.
07:B5C7  16   8   LDA $1C
07:B5C9  16   8   EOR #$FFFF        ; Start two’s complement.
07:B5CC  16   8   INC A             ; INC finishes the negation without setting carry.
07:B5CD  16   8   ADC #$FFFD        ; Subtract three in 8.8 units.
07:B5D0  16   8   STA $1C           ; Install the pre-gravity upward speed.
07:B5D2  16   8   SEP #$20
07:B5D4   8   8   JSL $00D919       ; Subtract the actor acceleration bytes and integrate both axes.
07:B5D8   8   8   LDX #$08          ; Select offset eight in the transfer table.
07:B5DA   8   8   JSL $08E303       ; Append the associated transfer after motion.
07:B5DE   8   8   RTS
```

### 07:BD8E

Limit entry speed by its high byte after integration.

```asm
; Source    M   X   Instruction       Interpretation
07:BD8E   8   8   LDA #$FB          ; High byte $FB corresponds to −5 with the original fractional bits.
07:BD90   8   8   CMP $1D           ; Compare $FB with the stored high byte.
07:BD92   8   8   BMI $07:BD96      ; Skip on negative subtraction for the slower speeds in the measured range.
07:BD94   8   8   STA $1D           ; Replace only the high byte. The comparison has no signed overflow correction.
07:BD96   8   8   RTS
```

### 07:BE6F

Seed the early source base before the switch to shell rotation.

```asm
; Source    M   X   Instruction       Interpretation
07:BE6F   8   8   REP #$20          ; The caller at $07:B460 restores byte A first.
07:BE71  16   8   LDA #$A44B        ; Select the initial bank-$05 base used by the relative-list reader.
07:BE74  16   8   STA $31           ; Write the word. At $07:B4C9 the shell path replaces it.
07:BE76  16   8   SEP #$20          ; Restore byte A.
07:BE78   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-shared-00d7e6.md`
- `docs/parity/native-code/x2/x2-crystal-snail.md`
- `docs/parity/native-code/x2/x2-service-07bdc6.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/parity/native-code/x2/x2-shared-07be83.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-12.md`
- `docs/parity/native-code/x2/x2-terrain-slopes.md`
- `MegaEDXCore/Research/mmx2-crystal-snail.json`
- `docs/bosses/encounters/X2-CrystalSnail.md`
- `docs/bosses/review/X2-CrystalSnail.md`
- `docs/bosses/review/crystal-snail/README.md`
- `docs/bosses/review/crystal-snail/Contact.md`
- `docs/bosses/review/crystal-snail/Timing.md`
- `XSharp.Bosses.X2/Controllers/CrystalSnailControl.cs`
- `XSharp.Bosses.X2/Controllers/CrystalSnailTerrain.cs`
- `XSharp.Bosses.X2/CrystalSnail.cs`
- `XSharp.Tests/X2CrystalSnailTerrainTests.cs`
- `XSharp.Tests/X2CrystalSnailControlTests.cs`
- `tools/parity/test_x2_bank07_snail_entry.py`

## Open questions

- Use pad_seven in test_x2_bank07_snail_entry.py to start at the hub checkpoint one after the common selector setup, with HP 16. Number the first $D2=4 gameplay call zero. Wait through t39, hold Right on t40..240 and add B on 40..69, 72..98 and 165..172. The actual pad at (680,890) captures at 183 and transfers at 240. Checkpoint seven carries the actor with the camera moving into the target area. The player arrives at (48,1056), camera (0,1024). The stage twelve rematch skips the bit-six test despite $1FBB=$DC. It also keeps the inherited resource selector seven and enters the same $00:AD18 task as ordinary stage six selector eight.
- The task probe shares WRAM between two separately traced stacks initialized from $06:8067. It admits the gameplay callback before the loader on each poll. With immediate decode, explicit queue drains and no additional actor tasks, selector eight uses 15 polls. The hub path with player and HUD activity takes 16, including a request with queue lengths 32 and 72. Both select keys $2E, $87, $30 with attributes $29, $28, $2A. These waits describe CPU grants, independent of physical NMI and DMA duration.
- Restart t0 at the first gameplay call in checkpoint seven. The low clock is 242. The task status is two at the boss check on t1..15. $07:B455 executes at t16, then t17 uses masked camera top 1024 to place the actor at (208,1024), 32 pixels above its placed Y. First movement t18, sweep t47, brake t77, alignment t294, full batch t355, impact commands on t371,399,423,443,459. Emergence starts at 489, roar 517, command $70 at 575, fill at 610. From t612..674 on even t, HP n is written as 128+n at $07:B527, repeated at $00:D745 and acknowledged as n at $00:D79B. Player request $80 follows at 676, with $09CC=150. On t677 the player request and mode have both cleared and the body enters combat at $07:B5DF. The CPU traverses the relocated wrapper, with a completed Cx4 status and the copy of returned device memory at $08:E39B omitted. Actual rotation pixels, resource completion latency and wall-clock synchronization remain open.
- For the isolated entrance_samples control, make the room ready at t1. At initial clock zero in stage six, the five contacts are t386,414,438,458,474 as in BothRoomsKeepTheFiveReboundSpeedsAndChangeHeightOnEmergence. The incident speeds are −960, −835, −704, −579 and −448. The observed fractions are 188,144,144,76,76. The terrain helper keeps those fractions on the floor and the descriptor change moves integer Y from page offset 174 to 169. The request at 691 follows 32 HP increments and another two visits. At initial clock one on the isolated rematch, contacts and release are 30 visits earlier. The first rate adjustment occurs later but alignment is reached sooner. The isolated path omits the HUD and retains the HP sign bit.
- A directed first-contact comparison gives corrected Y 683 plus 63/256 after the first rebound in stage six. Bypassing $00:D211 and supplying stale previous Y zero incorrectly repeats the floor correction at 686 plus 63/256. CrystalSnailTerrain.Resolve receives previous position explicitly. CrystalSnailControl handles Rematch and RoomBusy as independent inputs. CrystalSnail.OnThink supplies campaign completion and camera but leaves both inputs at default. A stage-twelve caller should reproduce the selector-seven bypass, the wait interval and the phase of $09CC before using a fixed intro duration.
