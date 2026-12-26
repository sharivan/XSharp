# X2 — Moving-water gravity selector and equality retention

Entry `$08:C00B` at file offset `$04400B` in the unheadered image. The JSR at $08:9445 precedes the other water services. D=$09D8, DBR=$06 and M8/X8. The shared $08:C01D helper compares the unsigned waterline word with player integer Y and returns byte A without changing comparison flags. A zero line or exact equality leaves +$1E untouched. When Y is smaller than the active line, store $40. When Y exceeds it, store $20. Return with byte widths, Y preserved and X=$40 unless the underwater store selected $20. X=$40 alone does not prove a write. No fractional position or motion direction is sampled.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player at $09D8 | +$08 | 2 | Integer player Y, positive down. | `08:C024` |
| Player at $09D8 | +$1E | 1 | Gravity magnitude updated only on strict inequality with nonzero surface. | `08:C018` |
| Low WRAM | $1F40 | 2 | Current waterline word. Zero disables the selector. | `08:C01F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:9446` | `0B C0` | `08` | `08:C00B` | `08:9445` | Refresh the movement acceleration byte from the current line. |
| `08:C010` | `1D C0` | `08` | `08:C01D` | `08:C00F` | Return M8 with flags from the waterline load or compare. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:9445

Player update before $08:C051 and $08:C0DF.

```asm
; Source    M   X   Instruction       Interpretation
08:9445   8   8   JSR $C00B         ; Refresh the movement acceleration byte from the current line.
```

### 08:C00B

Word comparison.

```asm
; Source    M   X   Instruction       Interpretation
08:C00B   8   8   REP #$20          ; Widen only A. X must still be eight bits.
08:C00D  16   8   LDX #$40          ; Default magnitude 64 subpixels per update squared.
08:C00F  16   8   JSR $C01D         ; Return M8 with flags from the waterline load or compare.
```

### 08:C012

Byte selection.

```asm
; Source    M   X   Instruction       Interpretation
08:C012   8   8   BEQ $08:C01A      ; Zero or equality skips the write.
08:C014   8   8   BCS $08:C018      ; Carry set now means the line exceeds player Y.
08:C016   8   8   LDX #$20          ; Use half magnitude beneath the surface.
08:C018   8   8   STX $1E           ; STX width is one byte here.
08:C01A   8   8   SEP #$20          ; Ensure M8 before return.
08:C01C   8   8   RTS
```

### 08:C01D

Shared compare from the water effect reviews, entered wide here.

```asm
; Source    M   X   Instruction       Interpretation
08:C01D  16   8   REP #$20
08:C01F  16   8   LDA $1F40         ; Read the active surface word.
08:C022  16   8   BEQ $08:C026      ; Zero preserves incoming carry and sets Z.
08:C024  16   8   CMP $08           ; CMP surface against integer player Y.
08:C026  16   8   SEP #$20          ; Narrow A without changing comparison flags.
08:C028   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-pool-f653-0c.md`
- `docs/parity/native-code/x2/x2-pool-f653-31.md`
- `docs/parity/native-code/x2/x2-air-dash.md`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp/Engine/Entities/PlayerWaterEffects.cs`
- `tools/parity/test_x2_bank08_player.py`

## Open questions

- At surface $0180, positions $017F, $0180 and $0181 distinguish the two stores and the skipped equality write. Initialize equality cases once with each previous gravity. A disabled zero line also retains an arbitrary sentinel. The high-byte neighbor at +$1F remains intact.
- Player.GetGravity chooses WaterGravity when Underwater and otherwise field or normal gravity, subject to action overrides. PlayerWaterEffects tests a strict greater-than crossing against the current dynamic line for both positions. Neither observation alone demonstrates that the gravity byte retains history on exact equality. Compare both directions when the camera or a boss moves the line.
