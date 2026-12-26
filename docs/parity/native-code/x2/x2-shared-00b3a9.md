# X2 — Eight-pixel refresh gates and wrapped strip selection for both layers

Entry `$00:B3A9` at file offset `$0033A9` in the unheadered image. The foreground and background entries at $00:B3A9 and $00:B3B7 (file $0033B7) share the same axis comparison and strip selection. Their callers have D=$1E58 and D=$1E98 respectively, DBR=$06, M16/X8 and binary arithmetic. An enabled call switches to D=0 and M16/X16, snapshots both positions and processes horizontal motion first. Each axis compares previous and current after masking with $FFF8. Equality skips that strip. N from the 16-bit previous-minus-current comparison selects the advancing side, even across wrap. Horizontal advance adds 256 to current X. Vertical advance adds 232 to current Y. The opposite side uses the current origin unchanged. Both scroll words are published even when the enable byte is zero.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1FDE | 2 | Layer VRAM word base $5000 or $5800. | `00:B3B2`, `00:B806` |
| Low WRAM | $1FE0 | 2 | Current X retained across both axes. | `00:B80C`, `00:B3D7`, `00:B3FB`, `00:B408`, `00:B420`, `00:B431` |
| Low WRAM | $1FE2 | 2 | Current Y retained across both axes. | `00:B812`, `00:B3E8`, `00:B400`, `00:B411`, `00:B41B`, `00:B428` |
| Low WRAM | $1FE4 | 2 | Previous X. | `00:B818`, `00:B3DF` |
| Low WRAM | $1FE6 | 2 | Previous Y. | `00:B81E`, `00:B3F0` |
| Low WRAM | $1FE8 | 2 | Cell table base in bank $7E, foreground $2800 or background $A600. | `00:B3B2`, `00:B82A` |
| Low WRAM | $1FEA | 3 | Long definition pointer from $09C5 or $09C8. | `00:B3B2`, `00:B82D`, `00:B830`, `00:B833`, `00:B836` |
| Low WRAM | $1FED | 2 | 32 by 32 layout in bank $7E, foreground $E800 or background $EC00. | `00:B3B2`, `00:B824` |
| Direct page zero | $00 | 2 | Aligned comparison operand, then selected X. | `00:B3DD`, `00:B3E5`, `00:B3EE`, `00:B3F6`, `00:B3FE`, `00:B40F`, `00:B423`, `00:B434` |
| Direct page zero | $02 | 2 | Selected Y. | `00:B403`, `00:B414`, `00:B41E`, `00:B42F` |
| Layer direct page | +$00 | 1 | Enable byte, separate from the adjacent mode byte. | `00:DE00`, `00:DEF5` |
| Layer direct page | +$05 | 2 | Published current X. | `00:DE07`, `00:DEFC` |
| Layer direct page | +$08 | 2 | Published current Y. | `00:DE0C`, `00:DF01` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:DE05` | `A9 B3` | `00` | `00:B3A9` | `00:DE04` | Refresh foreground strips before publishing the new scroll. |
| `00:DEFA` | `B7 B3` | `00` | `00:B3B7` | `00:DEF9` | Refresh background strips. |
| `00:B3B3` | `CC B7` | `00` | `00:B7CC` | `00:B3B2` | Stage foreground coordinates and bases via the existing $B7CC helper. |
| `00:B3C1` | `03 B8` | `00` | `00:B803` | `00:B3C0` | Stage background coordinates and bases. |
| `00:B3C4` | `D7 B3` | `00` | `00:B3D7` | `00:B3C3` | Compare aligned horizontal positions. |
| `00:B3C9` | `F9 B3` | `00` | `00:B3F9` | `00:B3C8` | Read N directly from the comparison. |
| `00:B3CC` | `E8 B3` | `00` | `00:B3E8` | `00:B3CB` | Compare aligned vertical positions after any column work. |
| `00:B3D1` | `19 B4` | `00` | `00:B419` | `00:B3D0` | Select the appropriate row using N. |
| `00:B406` | `39 B4` | `00` | `00:B439` | `00:B405` | Tail-call the column writer. |
| `00:B417` | `39 B4` | `00` | `00:B439` | `00:B416` | Tail-call the column writer. |
| `00:B426` | `41 B4` | `00` | `00:B441` | `00:B425` | Tail-call the row writer. |
| `00:B437` | `41 B4` | `00` | `00:B441` | `00:B436` | Tail-call the row writer. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DE00

Foreground caller after the camera limits update.

```asm
; Source    M   X   Instruction       Interpretation
00:DE00  16   8   LDX $00           ; Read the enable byte at $1E58 using X8.
00:DE02  16   8   BEQ $00:DE07      ; Zero bypasses the strip test only.
00:DE04  16   8   JSR $B3A9         ; Refresh foreground strips before publishing the new scroll.
00:DE07  16   8   LDA $05
00:DE09  16   8   STA $00B5         ; Write the current integer X even when disabled.
00:DE0C  16   8   LDA $08
00:DE0E  16   8   STA $00B7         ; Write the current integer Y.
```

### 00:DEF5

Background caller after the mode routine.

```asm
; Source    M   X   Instruction       Interpretation
00:DEF5  16   8   LDX $00           ; Read the enable byte at $1E98.
00:DEF7  16   8   BEQ $00:DEFC      ; Zero bypasses only queue generation.
00:DEF9  16   8   JSR $B3B7         ; Refresh background strips.
00:DEFC  16   8   LDA $05
00:DEFE  16   8   STA $00B9         ; Publish background X.
00:DF01  16   8   LDA $08
00:DF03  16   8   STA $00BB         ; Publish background Y.
```

### 00:B3A9

Foreground selection.

```asm
; Source    M   X   Instruction       Interpretation
00:B3A9  16   8   PHP               ; Save P before D and DBR so PLP is last.
00:B3AA  16   8   PHD
00:B3AB  16   8   PHB
00:B3AC  16   8   REP #$30
00:B3AE  16  16   LDA #$0000
00:B3B1  16  16   TCD               ; Install D=0.
00:B3B2  16  16   JSR $B7CC         ; Stage foreground coordinates and bases via the existing $B7CC helper.
00:B3B5  16  16   BRA $00:B3C3      ; Join the common body.
```

### 00:B3B7

Background selection.

```asm
; Source    M   X   Instruction       Interpretation
00:B3B7  16   8   PHP               ; Save P, D and DBR before switching widths.
00:B3B8  16   8   PHD
00:B3B9  16   8   PHB
00:B3BA  16   8   REP #$30
00:B3BC  16  16   LDA #$0000
00:B3BF  16  16   TCD               ; Use system scratch.
00:B3C0  16  16   JSR $B803         ; Stage background coordinates and bases.
```

### 00:B3C3

Compare and enqueue X before Y.

```asm
; Source    M   X   Instruction       Interpretation
00:B3C3  16  16   JSR $B3D7         ; Compare aligned horizontal positions.
00:B3C6  16  16   BEQ $00:B3CB      ; Equality skips only the column.
00:B3C8  16  16   JSR $B3F9         ; Read N directly from the comparison.
00:B3CB  16  16   JSR $B3E8         ; Compare aligned vertical positions after any column work.
00:B3CE  16  16   BEQ $00:B3D3      ; Equality skips the row.
00:B3D0  16  16   JSR $B419         ; Select the appropriate row using N.
00:B3D3  16  16   PLB               ; Restore the original DBR and D before PLP.
00:B3D4  16  16   PLD
00:B3D5  16  16   PLP               ; Restore the caller flags and widths, including N and Z.
```

### 00:B3D6

Return in the normal caller widths.

```asm
; Source    M   X   Instruction       Interpretation
00:B3D6  16   8   RTS               ; The caller reloads its own current integer scroll words.
```

### 00:B3D7

Compare horizontal positions.

```asm
; Source    M   X   Instruction       Interpretation
00:B3D7  16  16   LDA $1FE0         ; Load the current word.
00:B3DA  16  16   AND #$FFF8        ; Drop the low three bits before comparing.
00:B3DD  16  16   STA $00           ; Save the aligned current position.
00:B3DF  16  16   LDA $1FE4         ; Load the previous word.
00:B3E2  16  16   AND #$FFF8
00:B3E5  16  16   CMP $00           ; Set Z and N from aligned previous minus aligned current. No overflow correction.
00:B3E7  16  16   RTS
```

### 00:B3E8

Compare vertical positions.

```asm
; Source    M   X   Instruction       Interpretation
00:B3E8  16  16   LDA $1FE2         ; Load the current word.
00:B3EB  16  16   AND #$FFF8        ; Drop the low three bits before comparing.
00:B3EE  16  16   STA $00           ; Save the aligned current position.
00:B3F0  16  16   LDA $1FE6         ; Load the previous word.
00:B3F3  16  16   AND #$FFF8
00:B3F6  16  16   CMP $00           ; Set Z and N from aligned previous minus aligned current. No overflow correction.
00:B3F8  16  16   RTS
```

### 00:B3F9

Column on the current side.

```asm
; Source    M   X   Instruction       Interpretation
00:B3F9  16  16   BMI $00:B408      ; A negative difference selects the opposite edge.
00:B3FB  16  16   LDA $1FE0
00:B3FE  16  16   STA $00           ; Use raw current X, including its three low bits.
00:B400  16  16   LDA $1FE2
00:B403  16  16   STA $02           ; Use current Y.
00:B405  16  16   JMP $B439         ; Tail-call the column writer.
```

### 00:B408

Column on the advancing side.

```asm
; Source    M   X   Instruction       Interpretation
00:B408  16  16   LDA $1FE0
00:B40B  16  16   CLC
00:B40C  16  16   ADC #$0100        ; Use current X plus 256 modulo 65536.
00:B40F  16  16   STA $00
00:B411  16  16   LDA $1FE2
00:B414  16  16   STA $02           ; Pass current Y unchanged.
00:B416  16  16   JMP $B439         ; Tail-call the column writer.
```

### 00:B419

Row on the current side.

```asm
; Source    M   X   Instruction       Interpretation
00:B419  16  16   BMI $00:B428      ; Branch on the vertical comparison sign.
00:B41B  16  16   LDA $1FE2
00:B41E  16  16   STA $02           ; Use current Y unchanged.
00:B420  16  16   LDA $1FE0
00:B423  16  16   STA $00           ; Reload current X from the snapshot.
00:B425  16  16   JMP $B441         ; Tail-call the row writer.
```

### 00:B428

Row on the advancing side.

```asm
; Source    M   X   Instruction       Interpretation
00:B428  16  16   LDA $1FE2
00:B42B  16  16   CLC
00:B42C  16  16   ADC #$00E8        ; Add 232 to current Y modulo 65536.
00:B42F  16  16   STA $02
00:B431  16  16   LDA $1FE0
00:B434  16  16   STA $00           ; Pass raw current X.
00:B436  16  16   JMP $B441         ; Tail-call the row writer.
```

### 00:B803

Background snapshot. The existing checkpoint review covers the first coordinates. The remaining words identify the source layers.

```asm
; Source    M   X   Instruction       Interpretation
00:B803  16  16   LDA #$5800
00:B806  16  16   STA $1FDE         ; Select VRAM word $5800 for the background.
00:B809  16  16   LDA $1E9D
00:B80C  16  16   STA $1FE0         ; Current background X from $1E9D.
00:B80F  16  16   LDA $1EA0
00:B812  16  16   STA $1FE2         ; Current background Y from $1EA0.
00:B815  16  16   LDA $1EBA
00:B818  16  16   STA $1FE4         ; Previous background X from $1EBA.
00:B81B  16  16   LDA $1EBC
00:B81E  16  16   STA $1FE6         ; Previous background Y from $1EBC.
00:B821  16  16   LDA #$EC00
00:B824  16  16   STA $1FED         ; Use layout $7E:EC00.
00:B827  16  16   LDA #$A600
00:B82A  16  16   STA $1FE8         ; Use the cell table beginning at $7E:A600.
00:B82D  16  16   LDA $09C8
00:B830  16  16   STA $1FEA         ; Install the low word of the definition base.
00:B833  16  16   LDA $09C9
00:B836  16  16   STA $1FEB         ; Overlapping word store copies the middle and bank bytes from $09C9 and $09CA.
00:B839  16  16   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-camera-scroll.md`
- `docs/parity/native-code/x2/x2-event-0c.md`
- `docs/parity/native-code/x2/x2-event-0f.md`
- `docs/parity/native-code/x2/x2-service-01de92.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-07.md`
- `docs/parity/native-code/x2/x2-service-7e219d.md`
- `XSharp/Engine/Levels/CameraEventScanner.cs`
- `XSharp/Engine/Entities/Logical/BackgroundFollow.cs`
- `tools/parity/test_x2_bank00_services.py`

## Open questions

- CameraEventScanner.Step groups event columns by 32 pixels and checks a different vertical range with an entering lower band at Y+240. This display queue instead tests eight-pixel boundaries on both axes and selects Y+232. Reusing the event scanner as the refresh predicate would omit visits. BackgroundFollow.Advance computes camera position without producing these queue records.
- The ROM tests compare both layer gates, diagonal movement, sub-eight-pixel differences, $FFFF wrap and differences of exactly $8000. A half-range difference sets N in either subtraction order. The code selects at most one strip per axis even for an artificial large jump. Each active call restores D, DBR and P but need not retain A, X or Y.
- The synthetic layout uses separate page selectors for the two layers and mirrored definition data. Check the resulting row and column order and byte counts against x2-shared-00b441. Real camera maxima, missed visits and intervening uploads require separate evidence. The apparent JSR at $00:ECAA is the immediate byte of REP at $ECA9 followed by LDA, so it supplies no independent caller.
