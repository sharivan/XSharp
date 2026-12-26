# X2 — Magna Centipede four cumulative drain levels

Entry `$04:B6A2` at file offset `$0236A2` in the unheadered image. With D on the $34 body, DBR=$06, byte A and indexes and binary arithmetic, $04:AD56 calls the drain before reapplying orientation and checking draw suppression. Body +$39 equal to zero returns through $04:B6A1 with Z set and no palette request. Nonzero calls $01:8011 with Y=6 and reloads the level. Twice this byte selects a local word. Levels four to one fall through into every lower restriction. The helper has no range check. It leaves D on the body and A and indexes narrow. No caller result flag is required.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Body at D | +$39 | 1 | Cumulative drain level from zero to four. | `04:B6A2`, `04:B6AC` |
| Low WRAM | $09F4 | 2 | Native vertical speed clamped by level four. | `04:B6BF`, `04:B6CC` |
| Low WRAM | $09F2 | 2 | Signed horizontal speed tested by level three. | `04:B6D3` |
| Low WRAM | $0A04 | 2 | Contact word overwritten outside the safe interval. | `04:B6E1` |
| Low WRAM | $0A3F | 1 | Outstanding shot limit. | `04:B6E8` |
| Low WRAM | $0A32 | 2 | Two byte writes setting one each. | `04:B6ED`, `04:B6F0` |
| Low WRAM | $0A5A | 1 | Level-one state byte set before the command. | `04:B6F5` |
| Low WRAM | $0A2F | 2 | Two adjacent reset bytes, higher address first. | `04:B6FE`, `04:B701` |
| Low WRAM | $0A66 | 2 | Two adjacent reset bytes, lower address first. | `04:B704`, `04:B707` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:B6B3` | `0A B7` | `04` | `04:B70A` | `04:B6B0` | Unused direct return. |
| `04:B6B5` | `EB B6` | `04` | `04:B6EB` | `04:B6B0` | Charge reset. |
| `04:B6B7` | `E6 B6` | `04` | `04:B6E6` | `04:B6B0` | Shot limit and charge reset. |
| `04:B6B9` | `D1 B6` | `04` | `04:B6D1` | `04:B6B0` | Horizontal contacts then the lower levels. |
| `04:B6BB` | `BD B6` | `04` | `04:B6BD` | `04:B6B0` | Vertical clamp then the lower levels. |
| `04:AD57` | `A2 B6` | `04` | `04:B6A2` | `04:AD56` | Apply cumulative restrictions before the orientation merge. |
| `04:AD65` | `59 D8 00` | encoded | `00:D859` | `04:AD64` | Otherwise tail-call the camera and queue service. |
| `04:B6A9` | `11 80 01` | encoded | `01:8011` | `04:B6A8` | Run the palette service with byte offset six. |
| `04:B6FB` | `49 85 00` | encoded | `00:8549` | `04:B6FA` | Submit CPU request three. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:AD56

Existing body caller.

```asm
; Source    M   X   Instruction       Interpretation
04:AD56   8   8   JSR $B6A2         ; Apply cumulative restrictions before the orientation merge.
```

### 04:AD5E

Existing post-merge gate.

```asm
; Source    M   X   Instruction       Interpretation
04:AD5E   8   8   LDA $36
04:AD60   8   8   BIT #$02          ; Body bit one suppresses admission.
04:AD62   8   8   BNE $04:AD68
04:AD64   8   8   JML $00D859       ; Otherwise tail-call the camera and queue service.
```

### 04:AD68

Suppressed draw exit.

```asm
; Source    M   X   Instruction       Interpretation
04:AD68   8   8   RTL               ; Return without camera admission.
```

### 04:B6A1

Zero-level exit.

```asm
; Source    M   X   Instruction       Interpretation
04:B6A1   8   8   RTS               ; Use the preceding RTS with Z still set.
```

### 04:B6A2

Palette and local drain dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:B6A2   8   8   LDA $39
04:B6A4   8   8   BEQ $04:B6A1      ; Skip every request for level zero.
04:B6A6   8   8   LDY #$06
04:B6A8   8   8   JSL $018011       ; Run the palette service with byte offset six.
04:B6AC   8   8   LDA $39           ; Read the current level again after its return.
04:B6AE   8   8   ASL A             ; Use a byte offset of twice the level.
04:B6AF   8   8   TAX
04:B6B0   8   8   JMP ($B6B3,X)     ; Select a word in the program bank. There is no local clamp.
```

### 04:B6BD

Level four upward clamp.

```asm
; Source    M   X   Instruction       Interpretation
04:B6BD   8   8   REP #$20
04:B6BF  16   8   LDA $09F4         ; Load native signed vertical speed, positive up.
04:B6C2  16   8   BMI $04:B6CF      ; Do not modify downward motion.
04:B6C4  16   8   CMP #$0500
04:B6C7  16   8   BCC $04:B6CF      ; Keep upward speed strictly below 1280.
04:B6C9  16   8   LDA #$0380
04:B6CC  16   8   STA $09F4         ; Otherwise replace it with 896 subpixels.
04:B6CF  16   8   SEP #$20
```

### 04:B6D1

Level three horizontal contact injection.

```asm
; Source    M   X   Instruction       Interpretation
04:B6D1   8   8   REP #$21          ; Widen A and clear carry together.
04:B6D3  16   8   LDA $09F2
04:B6D6  16   8   ADC #$0300        ; Bias the word by 768 with wrap.
04:B6D9  16   8   CMP #$0600
04:B6DC  16   8   BCC $04:B6E4      ; Leave contacts alone in the interval [-768,768).
04:B6DE  16   8   LDA #$0003
04:B6E1  16   8   STA $0A04         ; Write $0003 as a word, including a zero high byte.
04:B6E4  16   8   SEP #$20
```

### 04:B6E6

Level two shot limit.

```asm
; Source    M   X   Instruction       Interpretation
04:B6E6   8   8   LDA #$01
04:B6E8   8   8   STA $0A3F         ; Write a byte limit of one.
```

### 04:B6EB

Level one charge reset and shared return.

```asm
; Source    M   X   Instruction       Interpretation
04:B6EB   8   8   LDA #$01
04:B6ED   8   8   STA $0A33         ; Write one to both adjacent state bytes.
04:B6F0   8   8   STA $0A32
04:B6F3   8   8   LDA #$02
04:B6F5   8   8   STA $0A5A         ; Write two before the command.
04:B6F8   8   8   LDA #$03
04:B6FA   8   8   JSL $008549       ; Submit CPU request three.
04:B6FE   8   8   STZ $0A30         ; Clear the first pair after the request returns.
04:B701   8   8   STZ $0A2F
04:B704   8   8   STZ $0A66         ; Clear the second pair.
04:B707   8   8   STZ $0A67
04:B70A   8   8   RTS               ; Return to the body caller.
```

## Sources

- `docs/parity/native-code/x2/x2-magna-centipede.md`
- `XSharp.Bosses.X2/MagnaCentipede.cs`
- `XSharp.Bosses.X2/Controllers/MagnaCentipedeControl.cs`
- `docs/bosses/review/magna-centipede/Capture.md`
- `docs/parity/native-code/x2/x2-service-018011.md`
- `docs/parity/native-code/x2/x2-service-008549.md`
- `XSharp/Engine/Entities/PlayerMagnaCapture.cs`
- `tools/parity/test_x2_banks04_07.py`

## Open questions

- MagnaCentipedeControl caps the drain at four. ApplyMagneticContacts reproduces the signed lower-inclusive and upper-exclusive safe interval. ApplyMagneticJumpLimit uses the host downward Y convention and a NoClip exemption. Native $0A04 is a full word replacement, whereas the host ORs contacts with existing sides. Preserve a nonzero high byte and compare the next contact consumer before treating the two operations as interchangeable.
- Probe every level through the caller and confirm that the palette post happens once for each nonzero level. Check the level-one command argument and that the four state clears happen after it. Test signed word extrema, the two sides of both horizontal boundaries and the upward threshold. The command sink is intercepted. No sound data or playback enters the test.
- Exact player update order and special-weapon accounting need a live encounter trace. Table entry zero decodes to RTS but the valid zero level returns before indexing the table.
