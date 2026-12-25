# X2 — Magna Centipede facing, launch signs and tail animation requests

X2 USA event $34. The facing helper compares unsigned integer X positions, faces right even on equality and preserves inversion. It leaves the facing mask in X. The launch helpers read both orientation bits through a word starting at +$32. Jump and flip differ in speed, in which updates advance the body animation and in the condition for entering landing. The linked tail consumes a single pending selector or advances its own clock before visibility checks. The callers use byte M/X as shown by their immediate operands and the event dispatch. REP widens A only for the launch words and the coordinate comparison. The animation routines restore status at $08:C6D9 and the movement routes converge on the status restore at $00:D9E1. These are ROM-bank calls, with no work RAM relocation assumed.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Body direct page | +$03 | 1 | Phase offset in bytes for jump, flip and landing. The dispatch words use offsets 0, 2 and 4. | `04:AE18`, `04:AE5E`, `04:AE6D`, `04:AEA0` |
| Body direct page | +$05 | 2 | Unsigned integer horizontal pixel position. The fraction at +$04 does not participate in facing. | `04:B3A4` |
| Body direct page | +$0F | 1 | Current body script marker. Bit 7 signals the terminal step for the movement phases reviewed here. | `04:AE12`, `04:AE80`, `04:AE9A`, `04:AEC0` |
| Body direct page | +$1A | 2 | Signed 8.8 horizontal velocity in pixels per update. Zero is the ordinary jump exception at wait 20. | `04:AE1C`, `04:AE32`, `04:AEAE` |
| Body direct page | +$1C | 2 | Signed 8.8 vertical velocity. Positive values move upward. The post-move check uses the high byte at +$1D. | `04:AE47`, `04:B401` |
| Body direct page | +$2B | 1 | Terrain contact flags. Either floor bit $04 or ceiling bit $08 satisfies the landing test. | `04:AE65`, `04:AE67` |
| Body direct page | +$2C | 1 | Attack wait in updates. The jump reads a word and masks off the following byte. | `04:AE1E`, `04:AE20`, `04:AE23` |
| Body direct page | +$33 | 1 | Bit 6 indicates right facing and bit 7 indicates vertical inversion. Word BIT at +$32 exposes those bits as V and N. | `04:AE2B`, `04:AEA7`, `04:AEC4`, `04:AEC8`, `04:B39B`, `04:B3AD`, `04:B3EB`, `04:B3F9` |
| Low WRAM mirror | $09DD | 2 | Unsigned player integer X in pixels. Equal integer coordinates choose right. | `04:B3A1` |
| Tail direct page | +$01 | 1 | Linked slot phase, set to $02 on first entry and reused for subsequent updates. | `04:B207` |
| Tail direct page | +$10 | 1 | Single pending request. Bit 7 requests selection, low seven bits identify the body selector. The tail adds $1C only after clearing the pending bit in memory. | `04:B364`, `04:B368`, `04:B36A`, `04:B36D` |
| Tail direct page | +$16 | 1 | Animation assembly ID. The linked tail initializes it to $3F before processing a request. | `04:B20B` |
| Tail direct page | +$2C | 1 | Role-specific flags. Bit 6 suppresses presentation after the independent animation tick. | `04:B20D`, `04:B21B` |
| Low WRAM mirror | $1F55 | 1 | A nonzero byte bypasses the linked presentation call without bypassing the animation handler. | `04:B216`, `04:B219` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:AE38` | `F9 B3` | `04` | `04:B3F9` | `04:AE37` | Call the local inversion helper with a 16-bit launch speed. |
| `04:AEB4` | `F9 B3` | `04` | `04:B3F9` | `04:AEB3` | Call the local inversion helper with a 16-bit launch speed. |
| `04:AE3F` | `52 B3` | `04` | `04:B352` | `04:AE3E` | Tail-call the linked animation selection helper with byte A. |
| `04:AE63` | `52 B3` | `04` | `04:B352` | `04:AE62` | Tail-call the linked animation selection helper with byte A. |
| `04:AEBB` | `52 B3` | `04` | `04:B352` | `04:AEBA` | Tail-call the linked animation selection helper with byte A. |
| `04:AE42` | `94 B3` | `04` | `04:B394` | `04:AE41` | Tail-call the local body animation advance wrapper. |
| `04:AE7E` | `94 B3` | `04` | `04:B394` | `04:AE7D` | Tail-call the local body animation advance wrapper. |
| `04:AE8D` | `94 B3` | `04` | `04:B394` | `04:AE8C` | Tail-call the local body animation advance wrapper. |
| `04:AEBE` | `94 B3` | `04` | `04:B394` | `04:AEBD` | Tail-call the local body animation advance wrapper. |
| `04:AED3` | `94 B3` | `04` | `04:B394` | `04:AED2` | Tail-call the local body animation advance wrapper. |
| `04:AE45` | `EB B3` | `04` | `04:B3EB` | `04:AE44` | Call the orientation-dependent movement wrapper. |
| `04:AE7B` | `EB B3` | `04` | `04:B3EB` | `04:AE7A` | Call the orientation-dependent movement wrapper. |
| `04:AED0` | `EB B3` | `04` | `04:B3EB` | `04:AECF` | Call the orientation-dependent movement wrapper. |
| `04:AE4E` | `8F B3` | `04` | `04:B38F` | `04:AE4D` | Tail-call the action setter, which also clears phase. |
| `04:AE8A` | `8F B3` | `04` | `04:B38F` | `04:AE89` | Tail-call the action setter, which also clears phase. |
| `04:AECD` | `8F B3` | `04` | `04:B38F` | `04:AECC` | Tail-call the action setter, which also clears phase. |
| `04:AE85` | `99 B3` | `04` | `04:B399` | `04:AE84` | Call the unsigned facing comparison on landing completion. |
| `04:B214` | `64 B3` | `04` | `04:B364` | `04:B213` | Call the tail selector consumer before testing visibility. |
| `04:B220` | `59 D8 00` | encoded | `00:D859` | `04:B21F` | Long jump to common presentation after both visibility gates. |
| `04:B370` | `90 C6 08` | encoded | `08:C690` | `04:B36F` | Long call to start the requested tail animation. |
| `04:B375` | `73 C6 08` | encoded | `08:C673` | `04:B374` | Long call to advance the script on the current direct page. |
| `04:B395` | `73 C6 08` | encoded | `08:C673` | `04:B394` | Long call to advance the script on the current direct page. |
| `04:B3F0` | `19 D9 00` | encoded | `00:D919` | `04:B3EF` | Long call to the upright velocity and displacement service. |
| `04:B3F5` | `57 D9 00` | encoded | `00:D957` | `04:B3F4` | Long call to the inverted vertical acceleration variant. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:AE12

Launch a normal jump when the startup animation reaches its terminal marker.

```asm
; Source    M   X   Instruction       Interpretation
04:AE12   8   8   LDA $0F
04:AE14   8   8   BPL $04:AE41      ; Without bit 7, advance the current body animation through $04:B394 and return.
04:AE16   8   8   LDA #$04
04:AE18   8   8   STA $03           ; Enter flight phase $04 before writing the launch velocities.
04:AE1A   8   8   REP #$20          ; Keep X byte sized. Both velocity components use 16-bit A.
04:AE1C  16   8   STZ $1A           ; Clear horizontal speed before testing the attack wait.
04:AE1E  16   8   LDA $2C
04:AE20  16   8   AND #$00FF        ; Ignore the adjacent byte in this word load.
04:AE23  16   8   CMP #$0014
04:AE26  16   8   BEQ $04:AE34      ; Exactly 20 leaves horizontal speed at zero, even when facing right.
04:AE28  16   8   LDA #$0400
04:AE2B  16   8   BIT $32           ; Word BIT copies bit 6 of +$33 into V.
04:AE2D  16   8   BVS $04:AE32      ; Right retains +4.0 in signed 8.8 units. Left replaces it with -4.0.
04:AE2F  16   8   LDA #$FC00
04:AE32  16   8   STA $1A           ; Store the horizontal launch speed.
04:AE34  16   8   LDA #$0800
04:AE37  16   8   JSR $B3F9         ; Pass +8.0 in 16-bit A for inversion and vertical storage.
04:AE3A  16   8   SEP #$20          ; Restore byte A before selecting the next animation.
04:AE3C   8   8   LDA #$02
04:AE3E   8   8   JMP $B352         ; Tail-call the body selection helper with $02. It also posts a tail request.
```

### 04:AE41

Continue jump startup.

```asm
; Source    M   X   Instruction       Interpretation
04:AE41   8   8   JMP $B394         ; Use JMP so the wrapper RTS returns to the original action caller.
```

### 04:AE44

Test the signed vertical component after movement.

```asm
; Source    M   X   Instruction       Interpretation
04:AE44   8   8   JSR $B3EB         ; Apply the orientation-specific movement update.
04:AE47   8   8   LDA $1D
04:AE49   8   8   BPL $04:AE50      ; A nonnegative high byte returns immediately. No body animation advance is requested on this route.
04:AE4B   8   8   LDA #$04
04:AE4D   8   8   JMP $B38F         ; A negative velocity enters action $04 through the helper that resets the phase.
```

### 04:AE50

Stay in ordinary flight.

```asm
; Source    M   X   Instruction       Interpretation
04:AE50   8   8   RTS               ; Return without changing the animation or action.
```

### 04:AE5C

Enter landing independently of the launch type.

```asm
; Source    M   X   Instruction       Interpretation
04:AE5C   8   8   LDA #$02
04:AE5E   8   8   STA $03           ; Start the contact wait at phase $02.
04:AE60   8   8   LDA #$03
04:AE62   8   8   JMP $B352         ; Select animation $03 and post its linked request.
```

### 04:AE65

Test landing contacts before requesting further movement.

```asm
; Source    M   X   Instruction       Interpretation
04:AE65   8   8   LDA $2B
04:AE67   8   8   BIT #$0C          ; Mask floor and ceiling together.
04:AE69   8   8   BEQ $04:AE7A      ; Without either contact, move and advance. The contact path instead changes phase.
04:AE6B   8   8   LDA #$04
04:AE6D   8   8   STA $03           ; Set phase $04 for the landing terminal wait before the separate feedback and selector path.
```

### 04:AE7A

Continue the landing approach.

```asm
; Source    M   X   Instruction       Interpretation
04:AE7A   8   8   JSR $B3EB         ; Integrate using the current inversion.
04:AE7D   8   8   JMP $B394         ; Tail-call the advance wrapper only after movement.
```

### 04:AE80

Reevaluate facing at the end of landing.

```asm
; Source    M   X   Instruction       Interpretation
04:AE80   8   8   LDA $0F
04:AE82   8   8   BPL $04:AE8C      ; A nonterminal marker takes the advance-only path.
04:AE84   8   8   JSR $B399         ; Read the current player coordinate on the terminal turn.
04:AE87   8   8   LDA #$00
04:AE89   8   8   JMP $B38F         ; Enter action zero and reset its phase without another animation advance here.
```

### 04:AE8C

Wait for the landing marker.

```asm
; Source    M   X   Instruction       Interpretation
04:AE8C   8   8   JMP $B394         ; Delegate an ordinary animation tick to the shared local wrapper.
```

### 04:AE9A

Launch a flip with half the normal horizontal magnitude.

```asm
; Source    M   X   Instruction       Interpretation
04:AE9A   8   8   LDA $0F
04:AE9C   8   8   BPL $04:AEBD      ; Bit 7 clear waits in startup.
04:AE9E   8   8   LDA #$04
04:AEA0   8   8   STA $03           ; Move to phase $04.
04:AEA2   8   8   REP #$20          ; Widen only the accumulator for signed 8.8 speeds.
04:AEA4  16   8   LDA #$0200
04:AEA7  16   8   BIT $32           ; The sign choice uses V from bit 14 of the word at +$32.
04:AEA9  16   8   BVS $04:AEAE      ; Facing right keeps +2.0, otherwise use -2.0. There is no attack-wait exception.
04:AEAB  16   8   LDA #$FE00
04:AEAE  16   8   STA $1A           ; Write horizontal speed.
04:AEB0  16   8   LDA #$0800
04:AEB3  16   8   JSR $B3F9         ; The same vertical helper receives +8.0.
04:AEB6  16   8   SEP #$20          ; Restore byte mode before loading the selector.
04:AEB8   8   8   LDA #$05
04:AEBA   8   8   JMP $B352         ; Start body selector $05 with a corresponding tail request.
```

### 04:AEBD

Wait for flip startup.

```asm
; Source    M   X   Instruction       Interpretation
04:AEBD   8   8   JMP $B394         ; The same advance wrapper handles both startup waits.
```

### 04:AEC0

Change vertical orientation only on the terminal flip turn.

```asm
; Source    M   X   Instruction       Interpretation
04:AEC0   8   8   LDA $0F
04:AEC2   8   8   BPL $04:AECF      ; Without bit 7, move and advance normally.
04:AEC4   8   8   LDA $33
04:AEC6   8   8   EOR #$80          ; Toggle inversion while keeping facing and all lower bits.
04:AEC8   8   8   STA $33           ; Store the new orientation before entering landing.
04:AECA   8   8   LDA #$04
04:AECC   8   8   JMP $B38F         ; Enter action $04 without invoking the motion helper on this branch.
```

### 04:AECF

Continue a nonterminal flip.

```asm
; Source    M   X   Instruction       Interpretation
04:AECF   8   8   JSR $B3EB         ; Apply motion under the current orientation.
04:AED2   8   8   JMP $B394         ; Advance the animation after movement.
```

### 04:B205

Initialize the linked tail and fall through to its first update.

```asm
; Source    M   X   Instruction       Interpretation
04:B205   8   8   LDA #$02
04:B207   8   8   STA $01           ; Switch the tail lifetime to $02.
04:B209   8   8   LDA #$3F
04:B20B   8   8   STA $16           ; Use assembly $3F for the tail script.
04:B20D   8   8   STZ $2C           ; Reset the local flags before the first visibility test.
04:B20F   8   8   LDA #$02
04:B211   8   8   STA $12           ; Initialize the local byte at +$12 to 2. The pending byte at +$10 survives initialization.
```

### 04:B213

Process animation before either visibility gate.

```asm
; Source    M   X   Instruction       Interpretation
04:B213   8   8   JSR $B364         ; Run the tail consumer even on a turn that will skip presentation.
04:B216   8   8   LDA $1F55
04:B219   8   8   BNE $04:B223      ; A nonzero shared flag returns immediately after the animation update.
04:B21B   8   8   BIT $2C
04:B21D   8   8   BVS $04:B223      ; Tail flag bit 6 also skips presentation.
04:B21F   8   8   JML $00D859       ; Otherwise enter the shared presentation path by long jump.
```

### 04:B223

Return with presentation suppressed.

```asm
; Source    M   X   Instruction       Interpretation
04:B223   8   8   RTL               ; Both visibility gates return to the long caller.
```

### 04:B364

Consume a pending selector at the start of the linked slot turn.

```asm
; Source    M   X   Instruction       Interpretation
04:B364   8   8   LDA $10           ; Read the single byte written to this slot by the body at $04:B358.
04:B366   8   8   BPL $04:B374      ; With bit 7 clear, tick the existing tail animation instead.
04:B368   8   8   AND #$7F          ; Mask out the pending bit before computing the tail selector.
04:B36A   8   8   STA $10           ; Acknowledge in place and retain the raw body selector in the low seven bits.
04:B36C   8   8   CLC               ; Clear carry explicitly so the offset is independent of caller C.
04:B36D   8   8   ADC #$1C          ; Add 28 to obtain the tail selector. No bounds check occurs here.
04:B36F   8   8   JSL $08C690       ; Start this selector on the tail direct page. This path does not also tick it.
04:B373   8   8   RTS
```

### 04:B374

Advance the linked slot independently.

```asm
; Source    M   X   Instruction       Interpretation
04:B374   8   8   JSL $08C673       ; No selector is pending. Tick the tail script using the same service as the body.
04:B378   8   8   RTS
```

### 04:B394

Advance the current body animation.

```asm
; Source    M   X   Instruction       Interpretation
04:B394   8   8   JSL $08C673       ; Delegate directly to the current actor's animation service, without writing the linked selector.
04:B398   8   8   RTS               ; The long service has returned. Finish the bank-local call or tail jump with RTS.
```

### 04:B399

Face the player by unsigned integer X, preserving inversion.

```asm
; Source    M   X   Instruction       Interpretation
04:B399   8   8   LDA #$40
04:B39B   8   8   TRB $33           ; Clear only facing bit 6. The vertical orientation in bit 7 survives.
04:B39D   8   8   REP #$20          ; Widen A for the coordinate comparison while X stays 8-bit.
04:B39F  16   8   LDX #$00          ; Prepare a zero mask for the left case.
04:B3A1  16   8   LDA $09DD         ; Read player integer X, excluding the fraction.
04:B3A4  16   8   CMP $05           ; Use carry from the unsigned comparison against the actor's integer X.
04:B3A6  16   8   BCC $04:B3AA      ; A strictly smaller player X keeps X zero.
04:B3A8  16   8   LDX #$40          ; Greater or equal selects the right mask, including exact ties.
04:B3AA  16   8   SEP #$20          ; Restore byte A before updating the attribute.
04:B3AC   8   8   TXA
04:B3AD   8   8   TSB $33           ; Set the selected mask without overwriting the other bits. X remains 0 or $40.
04:B3AF   8   8   RTS
```

### 04:B3EB

Select movement under normal gravity.

```asm
; Source    M   X   Instruction       Interpretation
04:B3EB   8   8   LDA $33
04:B3ED   8   8   BMI $04:B3F4      ; Bit 7 selects the inverted path regardless of facing.
04:B3EF   8   8   JSL $00D919       ; Subtract +$1E from vertical velocity and +$1F from horizontal velocity before integration.
04:B3F3   8   8   RTS
```

### 04:B3F4

Select movement under inverted gravity.

```asm
; Source    M   X   Instruction       Interpretation
04:B3F4   8   8   JSL $00D957       ; Add +$1E to vertical velocity and subtract +$1F from horizontal velocity before the common integration.
04:B3F8   8   8   RTS
```

### 04:B3F9

Apply the orientation to a word-sized vertical launch speed.

```asm
; Source    M   X   Instruction       Interpretation
04:B3F9  16   8   BIT $32           ; The callers keep M at 16 bits. Word BIT copies bit 7 of +$33 into N.
04:B3FB  16   8   BPL $04:B401      ; When upright, store the supplied speed unchanged.
04:B3FD  16   8   EOR #$FFFF        ; Complement and increment to negate modulo 65536.
04:B400  16   8   INC A
04:B401  16   8   STA $1C           ; Write the signed 8.8 speed. Positive speed subtracts from world Y during integration.
04:B403  16   8   RTS               ; Return with A still 16 bits.
```

## Sources

- `docs/parity/native-code/x2/x2-magna-centipede.md`
- `docs/bosses/review/X2-MagnaCentipede.md`
- `docs/bosses/review/magna-centipede/Timing.md`
- `XSharp.Bosses.X2/Controllers/MagnaCentipedeControl.cs`
- `XSharp.Bosses.X2/MagnaCentipedeTail.cs`
- `XSharp.Tests/X2MagnaCentipedeControlTests.cs`

## Open questions

- The facing comparison agrees with MagnaCentipedeControl.Face for unsigned 16-bit coordinates. Test exact integer X ties with unequal fractional bytes and positions on opposite sides of $8000 to distinguish carry from a sign test.
- MagnaCentipedeTail.Handle consumes the body step directly. The original uses one pending byte in a separate slot. A second send before consumption can replace the first. A delayed or skipped tail turn and the ordering of a hidden tail update have not been measured.
- The prior event review covers the body selector writer, dispatch tables and action reset helper. This note follows their callers and the linked consumer. It does not determine the valid selector range from the mailbox alone, nor does it establish live animation timing, slot ordering or complete encounter parity.
