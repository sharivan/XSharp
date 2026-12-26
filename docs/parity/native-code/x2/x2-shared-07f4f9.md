# X2 — Opening group four horizontal thresholds and the fall decision

Entry `$07:F4F9` at file offset `$03F4F9` in the unheadered image. The moving type-zero $09 member calls the helper at $07:F47F or $07:F498. D is the current member, DBR=$06 supplies the threshold table and binary arithmetic is assumed. The helper forces byte indexes, compares the integer X word to the word at $E651 plus byte offset +$27 and narrows A. Carry clear leaves the cursor unchanged. Carry set advances it by two and still returns set. Only one threshold can be consumed per visit. The four reviewed offsets are zero, two, four and six. The subsequent decision at $07:F423 handles offset eight separately.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Member at D | +$27 | 1 | Horizontal threshold offset, normally zero through eight in steps of two. | `07:F42B`, `07:F4FD`, `07:F50A` |
| Member at D | +$05 | 2 | Unsigned integer X. | `07:F4FF` |
| Member at D | +$26 | 1 | Member delay or its complement to twelve. | `07:F457`, `07:F470`, `07:F477`, `07:F47C`, `07:F4AD` |
| Member at D | +$2D | 1 | Individual delay, six for member two. | `07:F455`, `07:F46E`, `07:F4AB` |
| Member at D | +$02 | 1 | Local phase, including six for acceleration, eight for constant speed and ten for the fall. | `07:F45B`, `07:F474`, `07:F495`, `07:F4B1` |
| Member at D | +$1A | 2 | Horizontal velocity tested after acceleration. | `07:F460`, `07:F48A` |
| Member at D | +$1E | 2 | Separate vertical then horizontal rate bytes. | `07:F427`, `07:F429`, `07:F468`, `07:F46A`, `07:F4A4`, `07:F4A6` |
| Long WRAM | $7F:CD70 + X | 1 | Group signal byte selected by member +$2C. | `07:F437`, `07:F43D`, `07:F443` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:F480` | `F9 F4` | `07` | `07:F4F9` | `07:F47F` | Compare and possibly consume one threshold. |
| `07:F485` | `3A D9 00` | encoded | `00:D93A` | `07:F484` | Integrate after adding horizontal acceleration. |
| `07:F499` | `F9 F4` | `07` | `07:F4F9` | `07:F498` | Call the same comparison without changing speed. |
| `07:F49E` | `AF D9 00` | encoded | `00:D9AF` | `07:F49D` | Integrate without acceleration. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:E651` | `036651` | `07:F501` | 4 | 2 | 2 | 8 | Unsigned word gates $16BC, $17CE, $1824 and $1884. The next region at $E659 belongs to a different cursor. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:F423

Pre-movement decision after common hold handling.

```asm
; Source    M   X   Instruction       Interpretation
07:F423   8   8   SEP #$30          ; Normalize both register widths.
07:F425   8   8   LDA #$28
07:F427   8   8   STA $1F           ; Horizontal acceleration is 40.
07:F429   8   8   STZ $1E
07:F42B   8   8   LDA $27
07:F42D   8   8   CMP #$08
07:F42F   8   8   BEQ $07:F45E      ; The four thresholds have all been consumed at offset eight.
07:F431   8   8   LDX $2C
07:F433   8   8   CMP #$06
07:F435   8   8   BEQ $07:F443      ; The fourth threshold has a separate group check.
07:F437   8   8   LDA $7FCD70,X
07:F43B   8   8   AND #$FB          ; Earlier offsets clear group bit two.
07:F43D   8   8   STA $7FCD70,X
07:F441   8   8   BRA $07:F453      ; Use the ordinary launch delay.
```

### 07:F443

Group controls on the last approach and ordinary launch.

```asm
; Source    M   X   Instruction       Interpretation
07:F443   8   8   LDA $7FCD70,X
07:F447   8   8   BIT #$08
07:F449   8   8   BNE $07:F45E      ; Group bit three selects the fall immediately.
07:F44B   8   8   BIT #$02
07:F44D   8   8   BEQ $07:F453      ; Bit one clear allows movement.
07:F44F   8   8   BIT #$04
07:F451   8   8   BEQ $07:F45E      ; Bit one set with bit two clear selects the fall.
07:F453   8   8   STZ $2A
07:F455   8   8   LDA $2D
07:F457   8   8   STA $26           ; Load the member-specific delay.
07:F459   8   8   LDA #$06
07:F45B   8   8   STA $02           ; Select accelerating phase six.
07:F45D   8   8   RTS
```

### 07:F45E

Fall path.

```asm
; Source    M   X   Instruction       Interpretation
07:F45E   8   8   REP #$20
07:F460  16   8   STZ $1A           ; Clear both velocity words.
07:F462  16   8   STZ $1C
07:F464  16   8   SEP #$20
07:F466   8   8   LDA #$40
07:F468   8   8   STA $1E           ; Vertical acceleration 64, horizontal acceleration zero.
07:F46A   8   8   STZ $1F
07:F46C   8   8   STA $2A           ; Retain $40 as the local mode.
07:F46E   8   8   LDA $2D
07:F470   8   8   STA $26           ; Start the member delay before falling.
07:F472   8   8   LDA #$0A
07:F474   8   8   STA $02           ; Select phase ten.
07:F476   8   8   RTS
```

### 07:F477

Phase six delay.

```asm
; Source    M   X   Instruction       Interpretation
07:F477   8   8   LDA $26
07:F479   8   8   BEQ $07:F47F      ; Only a zero on entry tests the threshold.
07:F47B   8   8   DEC A
07:F47C   8   8   STA $26           ; Consume one waiting update.
07:F47E   8   8   RTS
```

### 07:F47F

Phase six accelerates only below its current threshold.

```asm
; Source    M   X   Instruction       Interpretation
07:F47F   8   8   JSR $F4F9         ; Compare and possibly consume one threshold.
07:F482   8   8   BCS $07:F4A2      ; Reached skips movement and prepares phase two.
07:F484   8   8   JSL $00D93A       ; Integrate after adding horizontal acceleration.
07:F488   8   8   REP #$20
07:F48A  16   8   LDA $1A
07:F48C  16   8   CMP #$0400        ; Test the resulting speed against 1024.
07:F48F  16   8   SEP #$20
07:F491   8   8   BCC $07:F497
07:F493   8   8   LDA #$08
07:F495   8   8   STA $02           ; At or above that threshold switch to phase eight.
07:F497   8   8   RTS
```

### 07:F498

Phase eight continues at the current speed.

```asm
; Source    M   X   Instruction       Interpretation
07:F498   8   8   JSR $F4F9         ; Call the same comparison without changing speed.
07:F49B   8   8   BCS $07:F4A2      ; Carry set rejoins the phase-six reset.
07:F49D   8   8   JSL $00D9AF       ; Integrate without acceleration.
07:F4A1   8   8   RTS
```

### 07:F4A2

Either threshold hit returns to phase two.

```asm
; Source    M   X   Instruction       Interpretation
07:F4A2   8   8   LDA #$28
07:F4A4   8   8   STA $1F           ; Restore the 40-unit horizontal rate.
07:F4A6   8   8   STZ $1E
07:F4A8   8   8   LDA #$0C
07:F4AA   8   8   SEC
07:F4AB   8   8   SBC $2D           ; Subtract the member delay from twelve.
07:F4AD   8   8   STA $26
07:F4AF   8   8   LDA #$02
07:F4B1   8   8   STA $02           ; Select phase two.
07:F4B3   8   8   RTS
```

### 07:F4F9

One unsigned X comparison and at most one advance.

```asm
; Source    M   X   Instruction       Interpretation
07:F4F9   8   8   SEP #$10          ; Force byte X and Y.
07:F4FB   8   8   REP #$20
07:F4FD  16   8   LDX $27           ; Use the existing byte offset directly.
07:F4FF  16   8   LDA $05
07:F501  16   8   CMP $E651,X       ; Compare integer X with a word in bank $06.
07:F504  16   8   SEP #$20
07:F506   8   8   BCC $07:F50E      ; Carry clear returns with both cursor and X unchanged.
07:F508   8   8   INX
07:F509   8   8   INX
07:F50A   8   8   STX $27           ; Store the next even offset.
07:F50C   8   8   SEP #$01          ; Set carry explicitly on the reached path.
07:F50E   8   8   RTS               ; N and Z can reflect the increment. Only C reports the decision.
```

## Sources

- `docs/parity/native-code/x2/x2-pool-f653-15.md`
- `docs/parity/native-code/x2/x2-event-06.md`
- `docs/parity/native-code/x2/x2-event-07.md`
- `docs/levels/x2-event-review.md`
- `XSharp.RomCompatibility/MMXCoreLoader.cs`
- `XSharp.Enemies.X2/X2EventScanner.cs`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `tools/parity/test_x2_banks04_07.py`

## Open questions

- MMXCoreLoader does not assign type-zero ID $09 a member controller in its item switch. X2EventScanner handles camera bands. Reproducing this dynamic group also requires the separate acceleration and launch delays of each member. The horizontal cursor is independent of the vertical velocity selector at +$28 reviewed in x2-pool-f653-15.
- Cross all four thresholds one pixel below, at equality, one above and at $FFFF in both movement states. Test velocity $03D7 and $03D8 before adding 40 and compare the resulting phase. For cursor six, test each group-bit condition and verify that the eighth byte offset takes the fall unconditionally.
- The helper does not validate its own table index. The reviewed outer branch selects falling before another normal movement test at offset eight. These probes isolate the decision from earlier object allocation and later landing. Their timing relative to the complete five-member group still needs a scene trace.
