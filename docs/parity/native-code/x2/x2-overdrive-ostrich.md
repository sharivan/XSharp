# X2 — Overdrive Ostrich blade release, aiming and slot allocation

Static decoding of X2 USA event $35 traces attack offsets $08 and $0A through the body and substate tables. The single shot moves before reading the release marker. The volley stops integrating during release and resets the hit timer when its post-motion upward speed first becomes negative. The volley aims with the full byte-swapped magnitude of a 16-bit integer X difference divided by 48. For magnitudes through 4097 the quotient agrees with the low-byte shortcut in OverdriveOstrichControl.Shoot. An exhaustive arithmetic comparison over magnitudes 0 through 32768 gives the first difference at 4098, where the native dividend is $0210 and the managed dividend is $0200, yielding 11 and 10 respectively. Reachability at that distance is unknown. Each volley attempt advances the subtype even on failure. The allocator tests a word at the head of each of eight slots and returns success in Z with a 16-bit X. Body dispatch uses byte indices and byte state fields, consistent with the even table offsets, adjacent fields, byte immediates and SEP restorations. REP and SEP bound the word operations. The allocator forces both widths to 16 bits on entry.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Body direct page | +$02 | 1 | Even action byte offset into $08:EA52. Single blade is $08 and the five-attempt volley is $0A. | `08:E989` |
| Body direct page | +$03 | 1 | Even phase byte offset $00 through $0C into one of two seven-word tables. Phase $06 integrates ascent, $08 releases and $0A approaches landing. | `08:EDCB`, `08:EE4A`, `08:EE6D`, `08:EEAA`, `08:EF0C`, `08:EF61`, `08:EF80` |
| Body direct page | +$05 | 2 | Integer X in pixels. The volley uses this word in the aim difference and both helpers add facing-dependent launch offsets. | `08:EF1C`, `08:F581`, `08:F5C3` |
| Body direct page | +$08 | 2 | Integer Y in pixels. The launch helpers subtract five or twelve from this word. | `08:F586`, `08:F5C8` |
| Body direct page | +$0F | 1 | Current script marker. Bit 6 gates a release attempt and bit 7 signals a phase transition. Both tests precede the script tick. | `08:EE5A`, `08:EE67`, `08:EF06`, `08:EF6D`, `08:EF7A` |
| Body direct page | +$11 | 1 | Body flags copied to the child. Bit 6 selects the positive launch offset when set. Word BIT at +$10 exposes that bit as V. | `08:F56E`, `08:F578`, `08:F5B0`, `08:F5BA` |
| Body direct page | +$1A | 2 | Signed 8.8 horizontal velocity in pixels per admitted movement update. Volley setup stores a signed divider quotient here. | `08:EF49` |
| Body direct page | +$1C | 2 | Signed 8.8 upward speed after gravity. The single tests against $0300 and the volley tests the sign directly. | `08:EE3F`, `08:EF57` |
| Body direct page | +$34 | 1 | Temporary sign for the volley X difference. Zero means nonnegative and $FF means negative. Read through bit 15 of the word at +$33. | `08:EF14`, `08:EF22`, `08:EF41` |
| Body direct page | +$35 | 1 | Hit timer cleared when the volley switches from flight to release. | `08:EF5D` |
| Absolute data bank | $09DD | 2 | Player integer X in pixels sampled at the terminal preparation marker. | `08:EF18` |
| Absolute data bank | $0000 | 1 | Shared scratch byte for the volley attempt counter. Values $00 through $40 advance by $10 and $50 terminates the loop. | `08:F594`, `08:F5A5`, `08:F5D3`, `08:F5D9` |
| Projectile slot at X | +$00 | 2 | The allocator searches for a zero word in $40-byte slots at $1318 through $14D8. A successful caller increments only its low byte, leaving the upper byte zero. | `00:DB21`, `08:F560`, `08:F59D` |
| Projectile slot at X | +$02 | 1 | Child state byte explicitly cleared by either successful emission path. | `08:F56B`, `08:F5AD` |
| Projectile slot at X | +$05 | 2 | Child integer X in pixels at emission, offset by signed 26 for the single or signed 3 for the volley. | `08:F583`, `08:F5C5` |
| Projectile slot at X | +$08 | 2 | Child integer Y in pixels at emission, five or twelve above the body respectively. | `08:F58C`, `08:F5CE` |
| Projectile slot at X | +$0A | 1 | Projectile ID $17 for both blade variants. | `08:F565`, `08:F5A2` |
| Projectile slot at X | +$0B | 1 | Single subtype zero or volley subtype with low nibble 2 and original zero-based attempt number in the upper nibble. | `08:F568`, `08:F5AA` |
| Projectile slot at X | +$11 | 1 | Initial child flags copied from the parent without a mask. | `08:F570`, `08:F5B2` |
| CPU I/O | $4204 | 2 | Unsigned dividend written as the full byte-swapped absolute X difference. | `08:EF2B` |
| CPU I/O | $4206 | 1 | Writing $30 triggers unsigned division by 48. | `08:EF32` |
| CPU I/O | $4214 | 2 | Quotient word read after the delay and before sign restoration. | `08:EF3E` |
| Projectile direct page | +$0A | 1 | The common dispatcher doubles this projectile ID before selecting a bank $00 word. | `00:D1BA`, `00:D1BC` |
| Projectile direct page | +$0B | 1 | The low nibble selects the flight routine. Volley children then gate the $08:C9B8 call on a zero high nibble. | `08:FB06`, `08:FB08`, `08:FC34`, `08:FC36` |
| Projectile direct page | +$01 | 1 | Even byte offset in the four-word volley phase table. The free-slot check ensures this byte was zero at allocation. | `08:FC2F`, `08:FC31` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:EA5A` | `CB ED` | `08` | `08:EDCB` | `08:E98B` | Action offset $08 in the eight-word bank $08 body table selects the single blade. |
| `08:EA5C` | `AA EE` | `08` | `08:EEAA` | `08:E98B` | Action offset $0A in the same table selects the volley. |
| `08:EDD6` | `39 EE` | `08` | `08:EE39` | `08:EDCD` | Single phase $06 selects ascent. |
| `08:EDD8` | `56 EE` | `08` | `08:EE56` | `08:EDCD` | Single phase $08 selects release. |
| `08:EEB3` | `06 EF` | `08` | `08:EF06` | `08:EEAC` | Volley phase $04 selects the preparation marker and aim calculation. |
| `08:EEB5` | `51 EF` | `08` | `08:EF51` | `08:EEAC` | Volley phase $06 selects the post-gravity sign test. |
| `08:EEB7` | `6D EF` | `08` | `08:EF6D` | `08:EEAC` | Volley phase $08 selects stationary release. |
| `08:EE3A` | `8D D9 00` | encoded | `00:D98D` | `08:EE39` | Long call to gravity and movement during single ascent. |
| `08:EE57` | `8D D9 00` | encoded | `00:D98D` | `08:EE56` | Long call to gravity and movement before testing the single release marker. |
| `08:EF52` | `8D D9 00` | encoded | `00:D98D` | `08:EF51` | Long call to gravity and movement before the volley apex test. |
| `08:EE5F` | `5A F5` | `08` | `08:F55A` | `08:EE5E` | Program-bank local call to allocate one blade. |
| `08:EF72` | `94 F5` | `08` | `08:F594` | `08:EF71` | Program-bank local call to start five blade attempts. |
| `08:EE76` | `C9 F6` | `08` | `08:F6C9` | `08:EE75` | Forward the single release animation tick. |
| `08:EF89` | `C9 F6` | `08` | `08:F6C9` | `08:EF88` | Forward the volley release animation tick. |
| `08:F6CA` | `73 C6 08` | encoded | `08:C673` | `08:F6C9` | Common long call to advance the active script. |
| `08:F55B` | `1C DB 00` | encoded | `00:DB1C` | `08:F55A` | Long call to scan the projectile pool for the single blade. |
| `08:F598` | `1C DB 00` | encoded | `00:DB1C` | `08:F597` | Long call to scan the same pool on each volley attempt. |
| `00:FA65` | `0B FB` | `00` | `00:FB0B` | `00:D1BE` | Bank $00 table at $FA37 plus twice projectile ID $17 selects the shared blade trampoline. |
| `00:FB0C` | `06 FB 08` | encoded | `08:FB06` | `00:FB0B` | Long call to the blade subtype dispatcher in bank $08. |
| `08:FB0E` | `12 FB` | `08` | `08:FB12` | `08:FB0B` | Low nibble zero selects the single blade in the two-word bank $08 table. |
| `08:FB10` | `2F FC` | `08` | `08:FC2F` | `08:FB0B` | Low nibble two selects the volley child regardless of its attempt nibble. |
| `08:FC43` | `4B FC` | `08` | `08:FC4B` | `08:FC31` | First word in the four-entry volley table for child phase zero. |
| `08:FC45` | `94 FC` | `08` | `08:FC94` | `08:FC31` | Second word in the volley table for child phase two. |
| `08:FC47` | `D5 FC` | `08` | `08:FCD5` | `08:FC31` | Third word in the volley table for child phase four. |
| `08:FC49` | `04 FD` | `08` | `08:FD04` | `08:FC31` | Fourth word in the volley table for child phase six. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:E989

Dispatch the current body action via the program bank.

```asm
; Source    M   X   Instruction       Interpretation
08:E989   8   8   LDX $02           ; Use the even action offset as a byte index. The two launch actions use $08 and $0A.
08:E98B   8   8   JSR ($EA52,X)     ; Call the selected bank $08 word target. Its substate JMP returns to the shared post-action path.
```

### 08:EDCB

Choose one of seven single-shot phases.

```asm
; Source    M   X   Instruction       Interpretation
08:EDCB   8   8   LDX $03           ; Read the even phase from the body direct page.
08:EDCD   8   8   JMP ($EDD0,X)     ; Jump through seven two-byte entries from $EDD0. Offsets $06 and $08 are the ascent and release.
```

### 08:EE39

Advance single-shot ascent and select the release animation.

```asm
; Source    M   X   Instruction       Interpretation
08:EE39   8   8   JSL $00D98D       ; Apply gravity and integrate before testing the current upward rate.
08:EE3D   8   8   REP #$20
08:EE3F  16   8   LDA $1C           ; Read the 16-bit upward rate. The comparison subtracts $0300, or three pixels per update.
08:EE41  16   8   CMP #$0300
08:EE44  16   8   SEP #$20
08:EE46   8   8   BPL $08:EE52      ; The N flag survives SEP. Stay in ascent while the subtraction result is nonnegative.
08:EE48   8   8   LDA #$08
08:EE4A   8   8   STA $03           ; Select release phase $08 for the next dispatch.
08:EE4C   8   8   LDA #$09
08:EE4E   8   8   JSL $08C690       ; Load script $09 before the common animation tick.
08:EE52   8   8   JSR $F6C9         ; Advance the current script once.
08:EE55   8   8   RTS
```

### 08:EE56

Move on single-shot release and test both marker bits before ticking.

```asm
; Source    M   X   Instruction       Interpretation
08:EE56   8   8   JSL $00D98D       ; Update the launch origin even during the release pose.
08:EE5A   8   8   BIT $0F           ; Byte BIT copies marker bit 6 to V.
08:EE5C   8   8   BVC $08:EE67      ; A clear bit skips allocation and its associated cue.
08:EE5E   8   8   JSR $F55A         ; Make one attempt to claim and initialize a blade.
08:EE61   8   8   LDA #$3B
08:EE63   8   8   JSL $00851E       ; Request cue $3B even when the pool was full.
08:EE67   8   8   BIT $0F           ; Read the marker again after the optional calls.
08:EE69   8   8   BPL $08:EE75      ; A clear bit 7 keeps the release phase active.
08:EE6B   8   8   LDA #$0A
08:EE6D   8   8   STA $03           ; Set phase $0A for the landing approach.
08:EE6F   8   8   LDA #$0A
08:EE71   8   8   JSL $08C690       ; Select script $0A.
08:EE75   8   8   JSR $F6C9         ; Tick the script after both tests.
08:EE78   8   8   RTS
```

### 08:EEAA

Choose one of seven volley phases.

```asm
; Source    M   X   Instruction       Interpretation
08:EEAA   8   8   LDX $03           ; Read the same even phase field under the volley action.
08:EEAC   8   8   JMP ($EEAF,X)     ; Index the bank $08 word table at $EEAF with the unscaled phase byte.
```

### 08:EF06

Compute volley travel speed at the end of the preparatory pose.

```asm
; Source    M   X   Instruction       Interpretation
08:EF06   8   8   BIT $0F           ; Test the current animation marker before advancing it.
08:EF08   8   8   BPL $08:EF4D      ; Skip speed calculation while marker bit 7 is clear.
08:EF0A   8   8   LDA #$06
08:EF0C   8   8   STA $03           ; Proceed to flight on the next dispatch.
08:EF0E   8   8   LDA #$0F
08:EF10   8   8   JSL $08C690       ; Install flight script $0F.
08:EF14   8   8   STZ $34           ; Start with a nonnegative sign byte.
08:EF16   8   8   REP #$20
08:EF18  16   8   LDA $09DD         ; Load the integer player X word.
08:EF1B  16   8   SEC
08:EF1C  16   8   SBC $05           ; Subtract the body X word with carry set. The difference wraps to 16 bits.
08:EF1E  16   8   BPL $08:EF2A      ; A nonnegative difference already has the required magnitude.
08:EF20  16   8   SEP #$20
08:EF22   8   8   DEC $34           ; Make the sign byte $FF while preserving the full difference in the accumulator.
08:EF24   8   8   REP #$20
08:EF26  16   8   EOR #$FFFF        ; Complement then increment the word to form the magnitude.
08:EF29  16   8   INC A
08:EF2A  16   8   XBA               ; Swap magnitude bytes. The original high byte contributes to the low byte of the dividend.
08:EF2B  16   8   STA $4204         ; Write both dividend bytes to the hardware divider.
08:EF2E  16   8   SEP #$20
08:EF30   8   8   LDA #$30
08:EF32   8   8   STA $4206         ; Start unsigned division with the byte divisor $30.
08:EF35   8   8   REP #$20
08:EF37  16   8   NOP               ; Seven NOPs follow REP before reading the quotient.
08:EF38  16   8   NOP
08:EF39  16   8   NOP
08:EF3A  16   8   NOP
08:EF3B  16   8   NOP
08:EF3C  16   8   NOP
08:EF3D  16   8   NOP
08:EF3E  16   8   LDA $4214         ; Read the full quotient word.
08:EF41  16   8   BIT $33           ; Word BIT at +$33 copies bit 7 of +$34 into N.
08:EF43  16   8   BPL $08:EF49      ; A clear sign byte keeps the positive quotient.
08:EF45  16   8   EOR #$FFFF        ; Negate the word for a negative X difference.
08:EF48  16   8   INC A
08:EF49  16   8   STA $1A           ; Store the signed horizontal rate in 8.8 units.
08:EF4B  16   8   SEP #$20
08:EF4D   8   8   JSR $F6C9         ; Tick the current animation on both paths.
08:EF50   8   8   RTS
```

### 08:EF51

Begin the stationary volley release only after upward speed becomes negative.

```asm
; Source    M   X   Instruction       Interpretation
08:EF51   8   8   JSL $00D98D       ; Integrate this update before testing the sign of the resulting rate.
08:EF55   8   8   REP #$20
08:EF57  16   8   LDA $1C           ; Read both bytes of the upward rate. SEP changes the width while preserving N.
08:EF59  16   8   SEP #$20
08:EF5B   8   8   BPL $08:EF69      ; Zero still takes the flight path.
08:EF5D   8   8   STZ $35           ; Clear the body hit timer on entry to release.
08:EF5F   8   8   LDA #$08
08:EF61   8   8   STA $03           ; Store phase $08.
08:EF63   8   8   LDA #$10
08:EF65   8   8   JSL $08C690       ; Select script $10.
08:EF69   8   8   JSR $F6C9         ; Advance the selected script.
08:EF6C   8   8   RTS
```

### 08:EF6D

Hold the body in place while releasing the volley.

```asm
; Source    M   X   Instruction       Interpretation
08:EF6D   8   8   BIT $0F           ; Read marker bit 6 without calling the movement helper.
08:EF6F   8   8   BVC $08:EF7A      ; Skip both the volley loop and cue if V is clear.
08:EF71   8   8   JSR $F594         ; Make five ordered allocation attempts at the current origin.
08:EF74   8   8   LDA #$3C
08:EF76   8   8   JSL $00851E       ; Request cue $3C once for the release regardless of allocation results.
08:EF7A   8   8   BIT $0F           ; Read marker bit 7 independently.
08:EF7C   8   8   BPL $08:EF88      ; Remain in the release phase while the terminal bit is clear.
08:EF7E   8   8   LDA #$0A
08:EF80   8   8   STA $03           ; Store landing approach phase $0A.
08:EF82   8   8   LDA #$11
08:EF84   8   8   JSL $08C690       ; Install script $11.
08:EF88   8   8   JSR $F6C9         ; Advance the current script after testing the marker.
08:EF8B   8   8   RTS
```

### 08:F6C9

Forward the common body animation tick.

```asm
; Source    M   X   Instruction       Interpretation
08:F6C9   8   8   JSL $08C673       ; The shared local wrapper calls the native script advance routine.
08:F6CD   8   8   RTS
```

### 08:F55A

Request a single projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
08:F55A   8   8   JSL $00DB1C       ; The allocator returns M=8, X=16. Z reports whether a free slot was found.
```

### 08:F55E

Initialize a single blade if a slot was found.

```asm
; Source    M   X   Instruction       Interpretation
08:F55E   8  16   BNE $08:F591      ; Failure skips every indexed write and still restores the caller index width.
08:F560   8  16   INC $0000,X       ; Increment the zero low byte to activate the slot at X.
08:F563   8  16   LDA #$17
08:F565   8  16   STA $000A,X       ; Set projectile ID $17.
08:F568   8  16   STZ $000B,X       ; Subtype zero selects the single blade.
08:F56B   8  16   STZ $0002,X       ; Clear the child byte at +$02.
08:F56E   8  16   LDA $11
08:F570   8  16   STA $0011,X       ; Copy the full body flag byte including the facing bit.
08:F573   8  16   REP #$20
08:F575  16  16   LDA #$FFE6        ; The default integer X offset is minus 26.
08:F578  16  16   BIT $10           ; Word BIT exposes bit 6 of the high byte at +$11 as V.
08:F57A  16  16   BVC $08:F580      ; Keep the negative offset when the body faces left.
08:F57C  16  16   EOR #$FFFF        ; Complement and increment to obtain plus 26.
08:F57F  16  16   INC A
08:F580  16  16   CLC
08:F581  16  16   ADC $05
08:F583  16  16   STA $0005,X       ; Write the integer child X word. No fraction is written here.
08:F586  16  16   LDA $08
08:F588  16  16   CLC
08:F589  16  16   ADC #$FFFB        ; Subtract five from the integer body Y.
08:F58C  16  16   STA $0008,X       ; Write the integer child Y word.
08:F58F  16  16   SEP #$20
08:F591   8  16   SEP #$10          ; Return both paths to byte index mode.
08:F593   8   8   RTS
```

### 08:F594

Reset the volley attempt index and enter the allocator.

```asm
; Source    M   X   Instruction       Interpretation
08:F594   8   8   STZ $0000         ; Clear absolute scratch $0000. This is distinct from the body direct page.
08:F597   8   8   JSL $00DB1C       ; The first call uses byte indices and loop reentries use word indices. The long call is width independent and the callee immediately forces word mode.
```

### 08:F59B

Attempt five blades in order and advance the attempt nibble on every visit.

```asm
; Source    M   X   Instruction       Interpretation
08:F59B   8  16   BNE $08:F5D3      ; A full pool bypasses all child writes but still advances the attempt counter.
08:F59D   8  16   INC $0000,X       ; Activate the selected free slot.
08:F5A0   8  16   LDA #$17
08:F5A2   8  16   STA $000A,X       ; Use the same projectile ID $17 as the single shot.
08:F5A5   8  16   LDA $0000         ; Read the current attempt in the upper nibble.
08:F5A8   8  16   ORA #$02
08:F5AA   8  16   STA $000B,X       ; Write subtype $02, $12, $22, $32 or $42 according to the original attempt.
08:F5AD   8  16   STZ $0002,X       ; Clear the child byte at +$02.
08:F5B0   8  16   LDA $11
08:F5B2   8  16   STA $0011,X       ; Copy the full body flag byte.
08:F5B5   8  16   REP #$20
08:F5B7  16  16   LDA #$FFFD        ; Start with minus three pixels for the X offset.
08:F5BA  16  16   BIT $10           ; Read the body facing bit as V using a word BIT.
08:F5BC  16  16   BVC $08:F5C2      ; Keep minus three for left facing.
08:F5BE  16  16   EOR #$FFFF        ; Complement and increment to obtain plus three.
08:F5C1  16  16   INC A
08:F5C2  16  16   CLC
08:F5C3  16  16   ADC $05
08:F5C5  16  16   STA $0005,X       ; Write the child integer X word.
08:F5C8  16  16   LDA $08
08:F5CA  16  16   CLC
08:F5CB  16  16   ADC #$FFF4        ; Apply the fixed Y offset of minus twelve.
08:F5CE  16  16   STA $0008,X       ; Write the child integer Y word.
08:F5D1  16  16   SEP #$20
08:F5D3   8  16   LDA $0000         ; Both allocation results reach this counter update.
08:F5D6   8  16   CLC
08:F5D7   8  16   ADC #$10
08:F5D9   8  16   STA $0000         ; Store the next attempt nibble in absolute scratch.
08:F5DC   8  16   CMP #$50
08:F5DE   8  16   BNE $08:F597      ; Loop until the counter reaches $50 after exactly five attempts.
08:F5E0   8  16   SEP #$10          ; Restore byte indices after the loop.
08:F5E2   8   8   RTS
```

### 00:DB1C

Find the first free slot in the eight-entry projectile pool.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8   8   REP #$30          ; Force word accumulator and indices regardless of the incoming X width.
00:DB1E  16  16   LDX #$1318        ; Start at the first slot, $1318.
00:DB21  16  16   LDA $0000,X       ; Test the full leading word of the candidate slot.
00:DB24  16  16   BEQ $00:DAFF      ; Zero branches to the shared success exit, preserving the slot address in X.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040        ; Advance by the $40-byte slot stride.
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518        ; The exclusive end is $1518.
00:DB2F  16  16   BCC $00:DB21      ; Continue only while the unsigned candidate address is below the limit.
00:DB31  16  16   SEP #$20          ; Leave X wide and restore byte accumulator mode.
00:DB33   8  16   LDA #$01          ; Failure returns A=1 and Z clear. The value in X is the end address.
00:DB35   8  16   RTL
```

### 00:DAFF

Signal allocation success and leave X at the selected slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; SEP sets both M and Z. The slot pointer in X stays 16 bits for the caller.
00:DB01   8  16   RTL
```

### 00:D1BA

Resolve projectile ID $17 in the common projectile dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
00:D1BA   8   8   LDA $0A           ; Read the projectile ID in byte mode following SEP #$20 at $00:D1B4.
00:D1BC   8   8   ASL A             ; Scale the byte ID by two. ID $17 gives the byte index $2E.
00:D1BD   8   8   TAX
00:D1BE   8   8   JMP ($FA37,X)     ; Use the bank $00 table at $FA37, selecting the blade trampoline at $FB0B.
```

### 00:FB0B

Forward the projectile dispatch into bank $08.

```asm
; Source    M   X   Instruction       Interpretation
00:FB0B   8   8   JSL $08FB06       ; Call the subtype dispatcher with the direct page now addressing a projectile.
00:FB0F   8   8   RTS
```

### 08:FB06

Distinguish the single blade and volley independent of the attempt number.

```asm
; Source    M   X   Instruction       Interpretation
08:FB06   8   8   LDA $0B           ; Read the subtype written by the launch helper.
08:FB08   8   8   AND #$0F          ; Retain the low nibble only, giving byte offset zero or two for these emissions.
08:FB0A   8   8   TAX
08:FB0B   8   8   JMP ($FB0E,X)     ; Jump via a two-word table in the blade code bank.
```

### 08:FC2F

Dispatch the volley child and test the original attempt number.

```asm
; Source    M   X   Instruction       Interpretation
08:FC2F   8   8   LDX $01           ; Use child phase byte +$01 as the raw offset into the four-word table.
08:FC31   8   8   JSR ($FC43,X)     ; Call the selected phase. A newly claimed slot starts with +$01 zero.
08:FC34   8   8   LDA $0B           ; Read the subtype again after the child phase.
08:FC36   8   8   AND #$F0
08:FC38   8   8   BNE $08:FC3E      ; Skip the following call if the high nibble is nonzero. The gate tests the attempt number.
08:FC3A   8   8   JSL $08C9B8       ; Only subtype $02 among the five emitted volley subtypes reaches this call.
08:FC3E   8   8   JSL $00D859       ; Refresh the projectile camera latch after the phase.
08:FC42   8   8   RTL
```

## Sources

- `docs/bosses/review/X2-OverdriveOstrich.md`
- `docs/bosses/review/X2-OverdriveBlade.md`
- `XSharp.Bosses.X2/Controllers/OverdriveOstrichControl.cs`
- `XSharp.Tests/X2OverdriveOstrichControlTests.cs`

## Open questions

- Static ROM and arithmetic review only. No capture here verifies the range of player and body separation, the number of admitted slot updates per frame or the actual free-slot mask during a fight.
- The allocator requires both leading slot bytes to be zero. The emission helpers leave position fractions and several other bytes untouched. Determining whether any of those bytes survive reuse requires the separate retirement and initialization paths.
- This slice ends at emission and animation dispatch. Terrain resolution, incoming hit arbitration, marker data, projectile steering and subsequent contact processing are outside it.
