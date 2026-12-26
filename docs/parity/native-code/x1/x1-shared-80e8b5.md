# X1 — Dialogue scrolling, row clear requests and three scene-specific rates

X1 USA v1.0, $80:E8B5 at headerless file offset $0068B5. Command $86 moves the scroll word by the byte at $1F34. A nonzero $1F37 gates movement to every eighth clock. Each change of aligned row appends one inline clear request for 32 words and yields before consuming a count. The default step is two. Scene selectors $60, $E2 and $DF overwrite it with one. Adjacent command slots four and five are tested on synthetic input only.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0000 | 2 | Temporary aligned target. The paired writer separately uses the low byte. | `80:E85D`, `80:E8DA`, `80:E8E2` |
| Low WRAM | $0004 | 2 | Zero-fill word counter. | `80:E916`, `80:E920` |
| Low WRAM | $006A | 2 | Base word for paired requests. | `80:E871` |
| Low WRAM | $006C | 2 | Column incremented once for a pair. | `80:E873`, `80:E88B` |
| Low WRAM | $006E | 1 | Attribute byte. | `80:E89C`, `80:E8A7` |
| Low WRAM | $00A4 | 1 | Inline cursor in bytes. | `80:E865`, `80:E8B0`, `80:E8F0`, `80:E92A` |
| Low WRAM | $00BE | 2 | BG3 vertical scroll. | `80:E8D3`, `80:E8D5`, `80:E8EB` |
| Low WRAM | $0600 | 68 | Row request relative to the byte cursor. Four header bytes then 64 zeros when no index wrap occurs. | `80:E901`, `80:E908`, `80:E90D`, `80:E91B` |
| Low WRAM | $0B9C | 1 | Clock modulo eight. | `80:E8C5`, `80:E8C8` |
| Low WRAM | $1F34 | 1 | Unsigned increment, normally two at $80:EA04. | `80:E8CD`, `80:E8D0` |
| Low WRAM | $1F37 | 1 | Enable the clock test when nonzero. | `80:E8C0` |
| Low WRAM | $1F38 | 2 | Last scroll value published upon a row change. | `80:E8DC`, `80:E8ED` |
| Low WRAM | $1F3A | 1 | Remaining crossings. | `80:E8BB`, `80:E92F` |
| Low WRAM | $1F3D | 1 | Speaker pause byte. | `80:E8B5`, `80:E934` |
| Low WRAM | $1F7F | 1 | Nonzero suppresses the last wait. | `80:E937` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:E7D6` | `5B E8` | `80` | `80:E85B` | `80:E7CB` | First paired writer. |
| `80:E7D8` | `61 E8` | `80` | `80:E861` | `80:E7CB` | Second paired writer. |
| `80:E7DA` | `B5 E8` | `80` | `80:E8B5` | `80:E7CB` | Variable row count. |
| `80:E8A2` | `94 E9` | `80` | `80:E994` | `80:E8A1` | Paired operand. |
| `80:E8B3` | `FF E6` | `80` | `80:E6FF` | `80:E8B2` | Resume without waiting. |
| `80:E8B9` | `94 E9` | `80` | `80:E994` | `80:E8B8` | Row count. |
| `80:E8E7` | `00 81` | `80` | `80:8100` | `80:E8E6` | Suspension without clear. |
| `80:E92D` | `00 81` | `80` | `80:8100` | `80:E92C` | Suspension after clear. |
| `80:E93D` | `00 81` | `80` | `80:8100` | `80:E93C` | Optional tail. |
| `80:E940` | `FF E6` | `80` | `80:E6FF` | `80:E93F` | Next opcode. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:E7C3

Worker $80:E6C7 with D zero, DBR $86, M8/X8 and binary arithmetic. Only the dispatcher shared with x1-shared-80e709 is repeated to identify three consecutive words.

```asm
; Source    M   X   Instruction       Interpretation
80:E7C3   8   8   BIT #$40          ; Bit seven was set. Bit six selects the attribute path.
80:E7C5   8   8   BNE $80:E7E4
80:E7C7   8   8   AND #$0F          ; Only the low nibble identifies a command.
80:E7C9   8   8   ASL A
80:E7CA   8   8   TAX
80:E7CB   8   8   JMP ($E7CE,X)     ; Program-bank table. Slots four, five and six select the following writers.
```

### 80:E85B

Slot four. No instance among the 35 parsed X1 programs.

```asm
; Source    M   X   Instruction       Interpretation
80:E85B   8   8   LDA #$49          ; Set the first low byte to $49.
80:E85D   8   8   STA $00
80:E85F   8   8   BRA $80:E865      ; Share slot five after its constant selection.
```

### 80:E861

Slot five also lacks an observed program. The two six-byte requests share the attribute byte.

```asm
; Source    M   X   Instruction       Interpretation
80:E861   8   8   LDA #$47          ; Use $47 instead.
80:E863   8   8   STA $00
80:E865   8   8   LDX $A4           ; X is the current inline byte cursor.
80:E867   8   8   LDA #$81
80:E869   8   8   STA $0600,X
80:E86C   8   8   STA $0606,X       ; Write $81 at offsets zero and six.
80:E86F   8   8   REP #$21          ; Clear M and carry for word addition.
80:E871  16   8   LDA $6A
80:E873  16   8   ADC $6C
80:E875  16   8   AND #$07FF
80:E878  16   8   ORA #$0800
80:E87B  16   8   STA $0601,X       ; First word address is the low eleven bits of base plus column with bit eleven set.
80:E87E  16   8   CLC
80:E87F  16   8   ADC #$0020
80:E882  16   8   AND #$07FF        ; Add one 32-word row and wrap within the same map.
80:E885  16   8   ORA #$0800
80:E888  16   8   STA $0607,X
80:E88B  16   8   INC $6C           ; Consume one column.
80:E88D  16   8   SEP #$20
80:E88F   8   8   LDA #$02
80:E891   8   8   STA $0603,X
80:E894   8   8   STA $0609,X       ; Each transfer is two bytes.
80:E897   8   8   LDA $00
80:E899   8   8   STA $0604,X
80:E89C   8   8   LDA $6E           ; Reuse the attribute selected by the worker.
80:E89E   8   8   STA $0605,X
80:E8A1   8   8   JSR $E994         ; Fetch the second low byte as an operand even when its high bit is set.
80:E8A4   8   8   STA $060A,X
80:E8A7   8   8   LDA $6E
80:E8A9   8   8   STA $060B,X
80:E8AC   8   8   TXA
80:E8AD   8   8   CLC
80:E8AE   8   8   ADC #$0C          ; Advance the byte cursor by twelve.
80:E8B0   8   8   STA $A4
80:E8B2   8   8   JMP $E6FF         ; Resume command decoding without a scheduler wait.
```

### 80:E8B5

Slot six. Hold the speaker sequence for the duration of the command.

```asm
; Source    M   X   Instruction       Interpretation
80:E8B5   8   8   INC $1F3D         ; Increment modulo 256. An initial $FF wraps to zero.
80:E8B8   8   8   JSR $E994         ; Read one byte through ($68),Y under temporary DBR $84. Return DBR $86 and Y incremented.
80:E8BB   8   8   STA $1F3A         ; An initial zero represents 256 crossings because the test follows a decrement.
```

### 80:E8BE

Loop head. First entry has M8. The no-crossing loop returns with M16, the row loop with M8. REP normalizes both and clears carry every iteration.

```asm
; Source    M   X   Instruction       Interpretation
80:E8BE   8   8   REP #$21
80:E8C0  16   8   LDX $1F37         ; Byte X reads the throttle. Zero bypasses the clock check.
80:E8C3  16   8   BEQ $80:E8CD
80:E8C5  16   8   LDA $0B9C
80:E8C8  16   8   AND #$0007        ; Accept only clocks with all three low bits clear.
80:E8CB  16   8   BNE $80:E8E6      ; A skipped visit also skips the comparison with the previous row.
80:E8CD  16   8   LDA $1F34
80:E8D0  16   8   AND #$00FF        ; Discard the unrelated $1F35 byte.
80:E8D3  16   8   ADC $BE           ; Add the unsigned step to $BE modulo 65536. C was cleared at the loop head.
80:E8D5  16   8   STA $BE
80:E8D7  16   8   AND #$FFF8
80:E8DA  16   8   STA $00           ; Store the aligned result in scratch.
80:E8DC  16   8   LDA $1F38
80:E8DF  16   8   AND #$FFF8        ; Compare only the row bits of the last emitted scroll value.
80:E8E2  16   8   CMP $00
80:E8E4  16   8   BNE $80:E8EB      ; Any change emits exactly one row, regardless of skipped boundaries.
80:E8E6  16   8   JSR $8100         ; Yield even without movement. M16 on this call.
80:E8E9  16   8   BRA $80:E8BE      ; Counter is unchanged.
```

### 80:E8EB

Emit a clear request. X remains byte-wide for the header, loop and cursor update.

```asm
; Source    M   X   Instruction       Interpretation
80:E8EB  16   8   LDA $BE
80:E8ED  16   8   STA $1F38         ; Remember the entire scroll word, including its low three bits.
80:E8F0  16   8   LDX $A4           ; Load the existing request cursor.
80:E8F2  16   8   CLC
80:E8F3  16   8   ADC #$00E0        ; Look 224 pixels below the new origin.
80:E8F6  16   8   AND #$FFF8
80:E8F9  16   8   ASL A
80:E8FA  16   8   ASL A
80:E8FB  16   8   AND #$07FF        ; After alignment and multiplication by four the word offset wraps modulo $800.
80:E8FE  16   8   ORA #$0800
80:E901  16   8   STA $0601,X       ; Store the VRAM word address in $0800..0FE0, aligned to 32 words.
80:E904  16   8   SEP #$20
80:E906   8   8   LDA #$80
80:E908   8   8   STA $0600,X       ; Inline header type $80.
80:E90B   8   8   LDA #$40
80:E90D   8   8   STA $0603,X       ; Payload length $40 bytes.
80:E910   8   8   PHX               ; Save a single byte of X for the cursor calculation.
80:E911   8   8   REP #$20
80:E913  16   8   LDA #$0020
80:E916  16   8   STA $04           ; Use word scratch $04 for a 32-iteration countdown.
80:E918  16   8   LDA #$0000
80:E91B  16   8   STA $0604,X       ; Store zero at the current absolute address. Only the subsequent INX operations wrap X.
80:E91E  16   8   INX
80:E91F  16   8   INX
80:E920  16   8   DEC $04
80:E922  16   8   BNE $80:E918      ; Z comes from the word decrement.
80:E924  16   8   SEP #$20
80:E926   8   8   PLA               ; Pull the saved cursor into byte A. X remains at the end of the loop.
80:E927   8   8   CLC
80:E928   8   8   ADC #$44
80:E92A   8   8   STA $A4           ; Publish old cursor plus 68 modulo 256. There is no capacity check here.
80:E92C   8   8   JSR $8100         ; Yield with M8 and with the pre-decrement count still visible.
80:E92F   8   8   DEC $1F3A         ; Consume a row after resumption.
80:E932   8   8   BNE $80:E8BE
80:E934   8   8   STZ $1F3D         ; Clear the speaker pause before any tail wait.
80:E937   8   8   LDA $1F7F
80:E93A   8   8   BNE $80:E93F      ; Any nonzero $1F7F skips the extra yield.
80:E93C   8   8   JSR $8100         ; Otherwise suspend once more.
```

### 80:E93F

Continue the current program.

```asm
; Source    M   X   Instruction       Interpretation
80:E93F   8   8   JMP $E6FF         ; Jump to the next fetch in M8/X8.
```

## Sources

- `docs/parity/native-code/x1/x1-shared-80e709.md`
- `docs/parity/native-code/x1/x1-shared-80e9d8.md`
- `docs/parity/native-code/x1/x1-shared-80a1ca.md`
- `docs/parity/native-code/x1/x1-shared-80a520.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-44.md`
- `docs/parity/native-code/x1/x1-capsule.md`
- `tools/parity/test_x1_scene_services.py`
- `tools/parity/native_dialogue_programs.py`
- `docs/parity/native-dialogue-programs/x1.md`
- `XSharp/Engine/Players/X1CapsuleDialogueTextControl.cs`
- `tools/parity/test_x1_intro_successors.py`

## Open questions

- test_scene_callers_override_the_default_step_and_tail starts each real task with clock zero, idle buttons, one clock increment per suspension unit and a drained inline queue. At $80:A1AC and $80:A1AF the post-Sigma $60 request sets step and throttle to one. With $1F7F=0 the test counts 98 rows, 32 extra waits and 6274 units. Rows occur at offsets 64, 128 through 6272. $80:A5C0 after $E2 and $81:908F after $DF set only the step. With $1F7F=$80 and $01 respectively they yield 5507 units over 313 rows and 6731 over 344. These are task suspension counts, excluding other scene work and display stalls.
- X1CapsuleDialogueTextControl.Advance has the same eighth-clock test, row address and count-zero convention but adds two for every accepted clock. The controller targets the capsule subset. The ordinary two-pixel profile in native_dialogue_programs remains the baseline for comparing shared task behavior. The long $DF and $E2 programs also exceed its length limit. No claim that the current engine routes those scenes to that class.
- test_eighth_clock_skips_even_a_stale_row_and_zero_step_can_stall covers all eight residues. With no throttle, equal aligned offsets and step zero, the loop will not make progress without external writes. The overfull cursor, unsupported paired commands and multirow step are synthetic. The recognized X1, X2 and X3 command directories share $86. This experiment measures X1 only and does not assign the scene-specific overrides to the other games.
