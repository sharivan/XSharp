# X2 — Options binding labels select the highest set bit or a ninth fallback

Entry `$00:EC69` at file offset `$006C69` in the unheadered image. The two calls at $00:EA78 and $EBF7 append six rows with D=0, DBR=$06, M8/X8 and binary arithmetic. Each row reads one mask byte at $7E:FFC0 plus its ordinal. The shared entry at $00:ECCA (file $006CCA) shifts from bit seven until carry or eight attempts. The index is the number of leading zero bits from zero through eight. Six times this index selects a six-byte entry in bank $06. One short descriptor contains the six selected low bytes alternating with constant high byte $34. The display writer only identifies the first set bit, whereas the separate gameplay mapper tests the whole requested mask.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Bank $7E | $FFC0 | 6 | One mask per assignment. | `00:EC72`, `00:EC82`, `00:EC92`, `00:ECA2`, `00:ECB2`, `00:ECC2` |
| D | $10 | 2 | Destination starts at $0933, increasing by 32 per row. | `00:EC6E`, `00:EC7E`, `00:EC8E`, `00:EC9E`, `00:ECAE`, `00:ECBE`, `00:ECE4`, `00:ECE9` |
| D | $00 | 1 | Leading-zero count used in the stride computation. | `00:ECD5`, `00:ECD9` |
| D | $A5 | 1 | Queue end read twice and published after the final write. | `00:ECDD`, `00:ED2B`, `00:ED30` |
| Short queue | $0600+X | 4 | Increment mode, destination word and byte count. | `00:ECE1`, `00:ECE6`, `00:ECEB`, `00:ECF0` |
| Short queue | $0604+X | 12 | Six low bytes alternating with $34. | `00:ECF6`, `00:ECFC`, `00:ED02`, `00:ED08`, `00:ED0E`, `00:ED14`, `00:ED19`, `00:ED28` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:EC77` | `CA EC` | `00` | `00:ECCA` | `00:EC76` | Append one short row. |
| `00:EC87` | `CA EC` | `00` | `00:ECCA` | `00:EC86` | Append one short row. |
| `00:EC97` | `CA EC` | `00` | `00:ECCA` | `00:EC96` | Append one short row. |
| `00:ECA7` | `CA EC` | `00` | `00:ECCA` | `00:ECA6` | Append one short row. |
| `00:ECB7` | `CA EC` | `00` | `00:ECCA` | `00:ECB6` | Append one short row. |
| `00:ECC7` | `CA EC` | `00` | `00:ECCA` | `00:ECC6` | Append one short row. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:B43E` | `03343E` | `00:ECF3`, `00:ECF9`, `00:ECFF`, `00:ED05`, `00:ED0B`, `00:ED11` | 9 | 6 | 1 + 1 + 1 + 1 + 1 + 1 | 54 | One six-byte option label per leading-zero count including the empty-mask index eight. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:EC69

Binding row 0.

```asm
; Source    M   X   Instruction       Interpretation
00:EC69   8   8   REP #$20          ; Use M16 for the destination word.
00:EC6B  16   8   LDA #$0933
00:EC6E  16   8   STA $10           ; Stage VRAM word $0933.
00:EC70  16   8   SEP #$20
00:EC72   8   8   LDA $7EFFC0       ; Read the mask in M8.
00:EC76   8   8   JSR $ECCA         ; Append one short row.
```

### 00:EC79

Binding row 1.

```asm
; Source    M   X   Instruction       Interpretation
00:EC79   8   8   REP #$20          ; Use M16 for the destination word.
00:EC7B  16   8   LDA #$0953
00:EC7E  16   8   STA $10           ; Stage VRAM word $0953.
00:EC80  16   8   SEP #$20
00:EC82   8   8   LDA $7EFFC1       ; Read the mask in M8.
00:EC86   8   8   JSR $ECCA         ; Append one short row.
```

### 00:EC89

Binding row 2.

```asm
; Source    M   X   Instruction       Interpretation
00:EC89   8   8   REP #$20          ; Use M16 for the destination word.
00:EC8B  16   8   LDA #$0973
00:EC8E  16   8   STA $10           ; Stage VRAM word $0973.
00:EC90  16   8   SEP #$20
00:EC92   8   8   LDA $7EFFC2       ; Read the mask in M8.
00:EC96   8   8   JSR $ECCA         ; Append one short row.
```

### 00:EC99

Binding row 3.

```asm
; Source    M   X   Instruction       Interpretation
00:EC99   8   8   REP #$20          ; Use M16 for the destination word.
00:EC9B  16   8   LDA #$0993
00:EC9E  16   8   STA $10           ; Stage VRAM word $0993.
00:ECA0  16   8   SEP #$20
00:ECA2   8   8   LDA $7EFFC3       ; Read the mask in M8.
00:ECA6   8   8   JSR $ECCA         ; Append one short row.
```

### 00:ECA9

Binding row 4.

```asm
; Source    M   X   Instruction       Interpretation
00:ECA9   8   8   REP #$20          ; Use M16 for the destination word.
00:ECAB  16   8   LDA #$09B3
00:ECAE  16   8   STA $10           ; Stage VRAM word $09B3.
00:ECB0  16   8   SEP #$20
00:ECB2   8   8   LDA $7EFFC4       ; Read the mask in M8.
00:ECB6   8   8   JSR $ECCA         ; Append one short row.
```

### 00:ECB9

Binding row 5.

```asm
; Source    M   X   Instruction       Interpretation
00:ECB9   8   8   REP #$20          ; Use M16 for the destination word.
00:ECBB  16   8   LDA #$09D3
00:ECBE  16   8   STA $10           ; Stage VRAM word $09D3.
00:ECC0  16   8   SEP #$20
00:ECC2   8   8   LDA $7EFFC5       ; Read the mask in M8.
00:ECC6   8   8   JSR $ECCA         ; Append one short row.
00:ECC9   8   8   RTS
```

### 00:ECCA

Select the first high bit, expand six entries and advance the byte cursor.

```asm
; Source    M   X   Instruction       Interpretation
00:ECCA   8   8   LDY #$00          ; Y counts failed tests.
00:ECCC   8   8   ASL A             ; Move the next high bit into carry.
00:ECCD   8   8   BCS $00:ECD4      ; The first set bit wins.
00:ECCF   8   8   INY
00:ECD0   8   8   CPY #$08          ; Zero reaches Y=8 after the eighth miss.
00:ECD2   8   8   BCC $00:ECCC
00:ECD4   8   8   TYA
00:ECD5   8   8   STA $00           ; Save the ordinal for multiplication by three.
00:ECD7   8   8   ASL A
00:ECD8   8   8   CLC
00:ECD9   8   8   ADC $00           ; 2i+i.
00:ECDB   8   8   ASL A             ; Multiply by two for a six-byte stride.
00:ECDC   8   8   TAY
00:ECDD   8   8   LDX $A5           ; Use the old byte end throughout the append.
00:ECDF   8   8   LDA #$90
00:ECE1   8   8   STA $0600,X       ; Increment mode $90.
00:ECE4   8   8   LDA $10
00:ECE6   8   8   STA $0601,X       ; Low byte of destination.
00:ECE9   8   8   LDA $11
00:ECEB   8   8   STA $0602,X       ; High byte of destination.
00:ECEE   8   8   LDA #$0C
00:ECF0   8   8   STA $0603,X       ; Twelve bytes follow.
00:ECF3   8   8   LDA $B43E,Y       ; Six separate reads use the same index.
00:ECF6   8   8   STA $0604,X
00:ECF9   8   8   LDA $B43F,Y
00:ECFC   8   8   STA $0606,X
00:ECFF   8   8   LDA $B440,Y
00:ED02   8   8   STA $0608,X
00:ED05   8   8   LDA $B441,Y
00:ED08   8   8   STA $060A,X
00:ED0B   8   8   LDA $B442,Y
00:ED0E   8   8   STA $060C,X
00:ED11   8   8   LDA $B443,Y       ; Last selected low byte.
00:ED14   8   8   STA $060E,X
00:ED17   8   8   LDA #$34          ; Constant high byte for all six words.
00:ED19   8   8   STA $0605,X
00:ED1C   8   8   STA $0607,X
00:ED1F   8   8   STA $0609,X
00:ED22   8   8   STA $060B,X
00:ED25   8   8   STA $060D,X
00:ED28   8   8   STA $060F,X       ; Last indexed write precedes publication.
00:ED2B   8   8   LDA $A5
00:ED2D   8   8   CLC
00:ED2E   8   8   ADC #$10          ; Add sixteen to the old end with C cleared.
00:ED30   8   8   STA $A5           ; Store the wrapped byte. N/Z describe it and C reports carry out.
00:ED32   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-shared-00e56b.md`
- `docs/parity/native-code/x2/x2-shared-0084f5.md`
- `docs/parity/native-code/x2/x2-shared-008619.md`
- `docs/parity/native-code/x2/x2-shared-0085f7.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `tools/parity/test_x2_bank00_high.py`
- `tools/parity/test_x2_scene_services.py`
- `XSharp/Engine/GamepadSettings.cs`
- `XSharp/Engine/PauseSettings.cs`
- `XSharp/Engine/PauseEquipmentMenu.cs`
- `XSharp/Engine/Input/JoystickInputMapper.cs`
- `XSharp.Tests/GamepadSettingsTests.cs`
- `docs/parity/native-code/x2/x2-service-7e219d.md`
- `docs/parity/native-code/x2/x2-service-018011.md`
- `XSharp.Gameplay.X2/X2NormalNmiWorkPlanner.cs`
- `tools/parity/test_x2_bank00_options.py`

## Open questions

- Regression checks all 256 inputs, including multibit masks and zero. With an empty queue the six records occupy 96 bytes. The relocated short reader receives six lengths of twelve, at source offsets 4,20,36,52,68,84 from $0600. The CPU test checks the byte layout against the local image without recording the graphics payload.
- Forcing the byte cursor to $F8 places the last eight bytes at $0700..0707 even though the published cursor becomes eight. Each absolute indexed store has a distinct base and only the final cursor update wraps. The observed normal redraw starts at zero. Live overlap with other queue producers is unconfirmed.
- GamepadSettings accepts device buttons through 127 and renders a device-specific label through SettingsRows. The native screen has exactly eight nonempty display choices plus a fallback. A display label does not prove whether the gameplay mapper recognizes a multibit chord or how a host controller was bound.
