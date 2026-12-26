# X1 — Options binding masks, six inline rows and two hexadecimal counters

X1 USA v1.0, $80:ECFB at headerless file offset $006CFB. Options initialization and the six binding editors call this same sequence. It appends six separate 16-byte packets. Each mask selects one of nine six-byte records by counting leading zeros, with record eight for an unbound action. The two following writers use the same cursor to display the hexadecimal digits of independent counters. Their callers expose the counter ranges, command order and cooldown.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0010 | 2 | Destination word from $0953 to $09F3 in steps of 32. | `80:ED00`, `80:ED50`, `80:ED76`, `80:ED7B` |
| Low WRAM | $0000 | 1 | Count of leading zero bits. | `80:ED67`, `80:ED6B` |
| WRAM $7E | $FFC0 | 6 | Six binding bytes. Gameplay requires every bit in a nonzero mask, whereas this display identifies only the highest one. | `80:EBE2`, `80:ED04`, `80:ED14`, `80:ED24`, `80:ED34`, `80:ED44`, `80:ED54` |
| WRAM $7E | $FFC8 | 2 | Two selectors mapped through the hexadecimal digit table. | `80:EA2F`, `80:EA33`, `80:EC57`, `80:EC9D`, `80:EDDB`, `80:EE1D` |
| WRAM $7E | $FF86 | 1 | Second-selector command cooldown. Decremented in the navigation loop before action dispatch. | `80:EA3F`, `80:ECA1`, `80:ECCD` |
| DBR $86 | $BCE5 | 54 | Nine records of six low bytes. Six separate byte loads use the same Y, each at stride six across records. | `80:ED85`, `80:ED8B`, `80:ED91`, `80:ED97`, `80:ED9D`, `80:EDA3` |
| Low WRAM | $00A4 | 1 | Inline cursor, 16 bytes per binding and eight per counter. | `80:ED6F`, `80:EDC2`, `80:EDC5`, `80:EE04`, `80:EE07`, `80:EE46` |
| Low WRAM | $0600 | 16 | At X, mode, destination, byte count and six words. The counter writers use only two words. | `80:ED73`, `80:ED78`, `80:ED82`, `80:ED88`, `80:EDBA`, `80:EDC9`, `80:EE0B` |
| Low WRAM | $00AB | 2 | Raw press edges. Left or right select direction. Either action mask $4000 or $0080 requests submission. | `80:EC37`, `80:EC5B`, `80:EC61`, `80:EC7B`, `80:ECA7`, `80:ECAD` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:9350` | `1D EA` | `80` | `80:EA1D` | `80:934F` | Options. |
| `80:EA49` | `E1 89` | `80` | `80:89E1` | `80:EA48` | Inline stream. |
| `80:EA61` | `FB EC` | `80` | `80:ECFB` | `80:EA60` | Initial binding rows. |
| `80:EBE7` | `FB EC` | `80` | `80:ECFB` | `80:EBE6` | Editor refresh. |
| `80:EA6B` | `01 B3` | `80` | `80:B301` | `80:EA6A` | First staged list. |
| `80:EA73` | `01 B3` | `80` | `80:B301` | `80:EA72` | Second staged list. |
| `80:EA7E` | `11 80 82` | encoded | `82:8011` | `80:EA7D` | Palette. |
| `80:EA84` | `C5 ED` | `80` | `80:EDC5` | `80:EA83` | First counter. |
| `80:EA87` | `07 EE` | `80` | `80:EE07` | `80:EA86` | Second counter. |
| `80:EC6F` | `A2 87 80` | encoded | `80:87A2` | `80:EC6E` | First submission boundary. |
| `80:EC73` | `C5 ED` | `80` | `80:EDC5` | `80:EC72` | First refresh. |
| `80:ECB6` | `8B 88` | `80` | `80:888B` | `80:ECB5` | CPU queue producer. |
| `80:ECC8` | `CD 88 80` | encoded | `80:88CD` | `80:ECC7` | CPU queue producer with zero auxiliary. |
| `80:ECD2` | `07 EE` | `80` | `80:EE07` | `80:ECD1` | Second refresh. |
| `80:ED09` | `5C ED` | `80` | `80:ED5C` | `80:ED08` | Binding row 0. |
| `80:ED86` | `E5 BC` | `86` | `86:BCE5` | `80:ED85` | Column 0 of a six-byte record. |
| `80:ED19` | `5C ED` | `80` | `80:ED5C` | `80:ED18` | Binding row 1. |
| `80:ED8C` | `E6 BC` | `86` | `86:BCE6` | `80:ED8B` | Column 1 of a six-byte record. |
| `80:ED29` | `5C ED` | `80` | `80:ED5C` | `80:ED28` | Binding row 2. |
| `80:ED92` | `E7 BC` | `86` | `86:BCE7` | `80:ED91` | Column 2 of a six-byte record. |
| `80:ED39` | `5C ED` | `80` | `80:ED5C` | `80:ED38` | Binding row 3. |
| `80:ED98` | `E8 BC` | `86` | `86:BCE8` | `80:ED97` | Column 3 of a six-byte record. |
| `80:ED49` | `5C ED` | `80` | `80:ED5C` | `80:ED48` | Binding row 4. |
| `80:ED9E` | `E9 BC` | `86` | `86:BCE9` | `80:ED9D` | Column 4 of a six-byte record. |
| `80:ED59` | `5C ED` | `80` | `80:ED5C` | `80:ED58` | Binding row 5. |
| `80:EDA4` | `EA BC` | `86` | `86:BCEA` | `80:EDA3` | Column 5 of a six-byte record. |
| `80:EB56` | `37 EC` | `80` | `80:EC37` | `80:EB45` | Slot seven. |
| `80:EB58` | `7B EC` | `80` | `80:EC7B` | `80:EB45` | Slot eight. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:BCE5` | `033CE5` | `80:ED85`, `80:ED8B`, `80:ED91`, `80:ED97`, `80:ED9D`, `80:EDA3` | 9 | 6 | 1 + 1 + 1 + 1 + 1 + 1 | 54 | Each binding draws six adjacent low bytes at Y = 6 times the leading-zero count. The ninth record is used for mask zero. |
| `86:BCDB` | `033CDB` | `80:EA4E` | 10 | 1 | 1 | 10 | Normal label selectors used for all ten rows. |
| `86:EE10` | `036E10` | `80:EDE4` | 16 | 1 | 1 | 16 | One byte per hexadecimal digit, also read at $80:EDF1, $80:EE26 and $80:EE33. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:934F

Bank $80 caller, M8/X8, DBR $86 and binary arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
80:934F   8   8   JSR $EA1D         ; Enter options with a short return frame.
80:9352   8   8   STZ $38           ; Clear five caller-local bytes on return.
80:9354   8   8   STZ $39
80:9356   8   8   STZ $3A
80:9358   8   8   STZ $3B
80:935A   8   8   STZ $3C
80:935C   8   8   RTS
```

### 80:EA1D

Initialization. The first two helpers and their order are reviewed in x1-shared-808bcb.

```asm
; Source    M   X   Instruction       Interpretation
80:EA1D   8   8   PHP
80:EA1E   8   8   REP #$20
80:EA20  16   8   PHD               ; Save the caller's direct page after saving P.
80:EA21  16   8   LDA #$0000
80:EA24  16   8   TCD               ; Use D zero through the options loop.
80:EA25  16   8   SEP #$30
80:EA27   8   8   JSR $8A45
80:EA2A   8   8   JSR $8BCB
80:EA2D   8   8   LDA #$00
80:EA2F   8   8   STA $7EFFC8       ; Zero both counter values.
80:EA33   8   8   STA $7EFFC9
80:EA37   8   8   STA $7EFF84       ; Clear the repeat phase, timer and cooldown.
80:EA3B   8   8   STA $7EFF85
80:EA3F   8   8   STA $7EFF86
80:EA43   8   8   JSR $88EC         ; Reset display state.
80:EA46   8   8   LDA #$1C
80:EA48   8   8   JSR $89E1         ; Append initial stream $1C.
80:EA4B   8   8   LDX #$09
80:EA4D   8   8   PHX
80:EA4E   8   8   LDA $BCDB,X       ; Request one normal label per row, from nine down through zero.
80:EA51   8   8   JSR $89E1
80:EA54   8   8   PLX               ; Restore loop index after the stream writer.
80:EA55   8   8   DEX
80:EA56   8   8   BPL $80:EA4D
80:EA58   8   8   LDA #$07
80:EA5A   8   8   TSB $00A2         ; Set request bits zero through two before yielding.
80:EA5D   8   8   JSR $8100
80:EA60   8   8   JSR $ECFB         ; All six binding values are drawn together.
80:EA63   8   8   LDA #$20
80:EA65   8   8   JSR $89E1         ; Append stream $20.
80:EA68   8   8   LDY #$4E
80:EA6A   8   8   JSR $B301         ; Submit staged list $4E, then yield.
80:EA6D   8   8   JSR $8100
80:EA70   8   8   LDY #$50
80:EA72   8   8   JSR $B301         ; Submit staged list $50, then yield.
80:EA75   8   8   JSR $8100
80:EA78   8   8   REP #$10
80:EA7A   8  16   LDY #$0132
80:EA7D   8  16   JSL $828011       ; Palette selector $0132 requires Y16.
80:EA81   8  16   SEP #$10
80:EA83   8   8   JSR $EDC5         ; Draw the first counter.
80:EA86   8   8   JSR $EE07         ; Draw the second counter.
80:EA89   8   8   JSR $8100
80:EA8C   8   8   LDA $7EFFCA
80:EA90   8   8   CMP #$F7          ; Use stream $40 for state $F7. All other states select $42.
80:EA92   8   8   BEQ $80:EA98
80:EA94   8   8   LDA #$42
80:EA96   8   8   BRA $80:EA9A
```

### 80:EA98

Initialize the row-six label and transition.

```asm
; Source    M   X   Instruction       Interpretation
80:EA98   8   8   LDA #$40
80:EA9A   8   8   JSR $89E1         ; Publish the normal label.
80:EA9D   8   8   JSR $8973         ; Run the presentation transition before initializing the cursor.
```

### 80:EBE0

Other caller. Binding editor tail in x1-service-80e596.

```asm
; Source    M   X   Instruction       Interpretation
80:EBE0   8   8   LDA $01
80:EBE2   8   8   STA $7EFFC0,X     ; Commit the chosen mask on the editing path.
80:EBE6   8   8   JSR $ECFB         ; The no-change path joins here and also writes all six rows.
80:EBE9   8   8   JSR $8100         ; Yield after the final cursor publication.
80:EBEC   8   8   JMP $EAA6
```

### 80:ECFB

Six unrolled rows. Enter and return M8/X8, D zero and DBR $86. No register argument.

```asm
; Source    M   X   Instruction       Interpretation
80:ECFB   8   8   REP #$20
80:ECFD  16   8   LDA #$0953        ; First destination word $0953.
80:ED00  16   8   STA $10           ; Use the same scratch word for every call.
80:ED02  16   8   SEP #$20
80:ED04   8   8   LDA $7EFFC0       ; Shot.
80:ED08   8   8   JSR $ED5C
80:ED0B   8   8   REP #$20
80:ED0D  16   8   LDA #$0973
80:ED10  16   8   STA $10
80:ED12  16   8   SEP #$20
80:ED14   8   8   LDA $7EFFC1       ; Jump.
80:ED18   8   8   JSR $ED5C
80:ED1B   8   8   REP #$20
80:ED1D  16   8   LDA #$0993
80:ED20  16   8   STA $10
80:ED22  16   8   SEP #$20
80:ED24   8   8   LDA $7EFFC2       ; Dash.
80:ED28   8   8   JSR $ED5C
80:ED2B   8   8   REP #$20
80:ED2D  16   8   LDA #$09B3
80:ED30  16   8   STA $10
80:ED32  16   8   SEP #$20
80:ED34   8   8   LDA $7EFFC3       ; Previous weapon.
80:ED38   8   8   JSR $ED5C
80:ED3B   8   8   REP #$20
80:ED3D  16   8   LDA #$09D3
80:ED40  16   8   STA $10
80:ED42  16   8   SEP #$20
80:ED44   8   8   LDA $7EFFC4       ; Next weapon.
80:ED48   8   8   JSR $ED5C
80:ED4B   8   8   REP #$20
80:ED4D  16   8   LDA #$09F3
80:ED50  16   8   STA $10
80:ED52  16   8   SEP #$20
80:ED54   8   8   LDA $7EFFC5       ; Menu action.
80:ED58   8   8   JSR $ED5C
80:ED5B   8   8   RTS               ; On return B = $09, A is the final cursor, X the last packet start and Y the final record offset.
```

### 80:ED5C

One binding packet. A is the mask and $10 is a word destination.

```asm
; Source    M   X   Instruction       Interpretation
80:ED5C   8   8   LDY #$00
80:ED5E   8   8   ASL A             ; ASL exposes the next bit through carry.
80:ED5F   8   8   BCS $80:ED66      ; First one wins even for a multi-bit mask.
80:ED61   8   8   INY
80:ED62   8   8   CPY #$08          ; Eight misses select the extra record.
80:ED64   8   8   BCC $80:ED5E
80:ED66   8   8   TYA
80:ED67   8   8   STA $00           ; Save leading zero count k.
80:ED69   8   8   ASL A
80:ED6A   8   8   CLC
80:ED6B   8   8   ADC $00           ; A = 3k.
80:ED6D   8   8   ASL A
80:ED6E   8   8   TAY               ; Y = 6k, from zero through 48.
80:ED6F   8   8   LDX $A4
80:ED71   8   8   LDA #$80
80:ED73   8   8   STA $0600,X       ; Mode $80.
80:ED76   8   8   LDA $10
80:ED78   8   8   STA $0601,X       ; Destination, low byte first.
80:ED7B   8   8   LDA $11
80:ED7D   8   8   STA $0602,X
80:ED80   8   8   LDA #$0C
80:ED82   8   8   STA $0603,X       ; Twelve bytes follow.
80:ED85   8   8   LDA $BCE5,Y       ; First of six adjacent source bytes selected by the same Y.
80:ED88   8   8   STA $0604,X
80:ED8B   8   8   LDA $BCE6,Y
80:ED8E   8   8   STA $0606,X
80:ED91   8   8   LDA $BCE7,Y
80:ED94   8   8   STA $0608,X
80:ED97   8   8   LDA $BCE8,Y
80:ED9A   8   8   STA $060A,X
80:ED9D   8   8   LDA $BCE9,Y
80:EDA0   8   8   STA $060C,X
80:EDA3   8   8   LDA $BCEA,Y       ; Last source byte at $86:BD1A for k = 8.
80:EDA6   8   8   STA $060E,X
80:EDA9   8   8   LDA #$20
80:EDAB   8   8   STA $0605,X       ; Set the high byte of each output word to $20.
80:EDAE   8   8   STA $0607,X
80:EDB1   8   8   STA $0609,X
80:EDB4   8   8   STA $060B,X
80:EDB7   8   8   STA $060D,X
80:EDBA   8   8   STA $060F,X
80:EDBD   8   8   LDA $A4           ; Read the cursor again.
80:EDBF   8   8   CLC
80:EDC0   8   8   ADC #$10          ; A and N/Z/C/V follow byte addition of 16. No check for wrap.
80:EDC2   8   8   STA $A4           ; Publish each row separately. The six-row caller advances by 96 modulo 256.
80:EDC4   8   8   RTS
```

### 80:EDC5

First counter packet.

```asm
; Source    M   X   Instruction       Interpretation
80:EDC5   8   8   LDX $A4           ; X = previous inline cursor.
80:EDC7   8   8   LDA #$80
80:EDC9   8   8   STA $0600,X       ; Mode $80.
80:EDCC   8   8   LDA #$04
80:EDCE   8   8   STA $0603,X       ; Four payload bytes.
80:EDD1   8   8   REP #$20
80:EDD3  16   8   LDA #$0AD3        ; Destination word $0AD3.
80:EDD6  16   8   STA $0601,X
80:EDD9  16   8   SEP #$20
80:EDDB   8   8   LDA $7EFFC8
80:EDDF   8   8   LSR A
80:EDE0   8   8   LSR A
80:EDE1   8   8   LSR A
80:EDE2   8   8   LSR A
80:EDE3   8   8   TAY
80:EDE4   8   8   LDA $EE10,Y       ; High nibble selects one of 16 entries in DBR $86.
80:EDE7   8   8   STA $0604,X
80:EDEA   8   8   LDA $7EFFC8
80:EDEE   8   8   AND #$0F
80:EDF0   8   8   TAY
80:EDF1   8   8   LDA $EE10,Y       ; Low nibble selects the next displayed value. $80:EE10 itself is code.
80:EDF4   8   8   STA $0606,X
80:EDF7   8   8   LDA #$20
80:EDF9   8   8   STA $0605,X
80:EDFC   8   8   STA $0607,X
80:EDFF   8   8   LDA $A4
80:EE01   8   8   CLC
80:EE02   8   8   ADC #$08
80:EE04   8   8   STA $A4           ; Publish eight bytes. A and N/Z/C/V reflect byte addition of eight. Y is the low nibble.
80:EE06   8   8   RTS
```

### 80:EE07

Second counter packet.

```asm
; Source    M   X   Instruction       Interpretation
80:EE07   8   8   LDX $A4           ; X = previous inline cursor.
80:EE09   8   8   LDA #$80
80:EE0B   8   8   STA $0600,X       ; Mode $80.
80:EE0E   8   8   LDA #$04
80:EE10   8   8   STA $0603,X       ; Four payload bytes.
80:EE13   8   8   REP #$20
80:EE15  16   8   LDA #$0AF3        ; Destination word $0AF3.
80:EE18  16   8   STA $0601,X
80:EE1B  16   8   SEP #$20
80:EE1D   8   8   LDA $7EFFC9
80:EE21   8   8   LSR A
80:EE22   8   8   LSR A
80:EE23   8   8   LSR A
80:EE24   8   8   LSR A
80:EE25   8   8   TAY
80:EE26   8   8   LDA $EE10,Y       ; High nibble selects one of 16 entries in DBR $86.
80:EE29   8   8   STA $0604,X
80:EE2C   8   8   LDA $7EFFC9
80:EE30   8   8   AND #$0F
80:EE32   8   8   TAY
80:EE33   8   8   LDA $EE10,Y       ; Low nibble selects the next displayed value. $80:EE10 itself is code.
80:EE36   8   8   STA $0606,X
80:EE39   8   8   LDA #$20
80:EE3B   8   8   STA $0605,X
80:EE3E   8   8   STA $0607,X
80:EE41   8   8   LDA $A4
80:EE43   8   8   CLC
80:EE44   8   8   ADC #$08
80:EE46   8   8   STA $A4           ; Publish eight bytes. A and N/Z/C/V reflect byte addition of eight. Y is the low nibble.
80:EE48   8   8   RTS
```

### 80:EB3F

Dispatch from an unchanged cursor. Slots zero through five are in x1-service-80e596.

```asm
; Source    M   X   Instruction       Interpretation
80:EB3F   8   8   LDA $7EFF80
80:EB43   8   8   ASL A             ; Double the normalized cursor.
80:EB44   8   8   TAX
80:EB45   8   8   JMP ($EB48,X)     ; Index ten program-bank words.
```

### 80:EC37

Slot seven, range $00..20. Horizontal presses adjust the selector before the command test.

```asm
; Source    M   X   Instruction       Interpretation
80:EC37   8   8   LDA $AC
80:EC39   8   8   BIT #$03
80:EC3B   8   8   BEQ $80:EC5B      ; No horizontal press preserves the value.
80:EC3D   8   8   BIT #$02
80:EC3F   8   8   BEQ $80:EC4C      ; Left wins if both are set.
80:EC41   8   8   LDA $7EFFC8
80:EC45   8   8   DEC A
80:EC46   8   8   BPL $80:EC57      ; Wrap a negative result to $20.
80:EC48   8   8   LDA #$20
80:EC4A   8   8   BRA $80:EC57
```

### 80:EC4C

Right increment and first counter commit.

```asm
; Source    M   X   Instruction       Interpretation
80:EC4C   8   8   LDA $7EFFC8
80:EC50   8   8   INC A
80:EC51   8   8   CMP #$21
80:EC53   8   8   BCC $80:EC57      ; Reset to zero at $21.
80:EC55   8   8   LDA #$00
80:EC57   8   8   STA $7EFFC8
80:EC5B   8   8   LDA $AC
80:EC5D   8   8   AND #$40          ; Raw $4000 or $0080 press requests submission.
80:EC5F   8   8   BNE $80:EC67
80:EC61   8   8   LDA $AB
80:EC63   8   8   AND #$80
80:EC65   8   8   BEQ $80:EC72
80:EC67   8   8   LDA $7EFFC8
80:EC6B   8   8   CLC
80:EC6C   8   8   ADC #$10          ; Pass the selector plus $10.
80:EC6E   8   8   JSL $8087A2       ; Command service boundary. No content is analyzed.
80:EC72   8   8   JSR $EDC5         ; Always refresh this counter before yielding.
80:EC75   8   8   JSR $8100
80:EC78   8   8   JMP $EAA6
```

### 80:EC7B

Slot eight, range $00..A2. Left still wins.

```asm
; Source    M   X   Instruction       Interpretation
80:EC7B   8   8   LDA $AC
80:EC7D   8   8   BIT #$03
80:EC7F   8   8   BEQ $80:ECA1
80:EC81   8   8   BIT #$02
80:EC83   8   8   BEQ $80:EC92
80:EC85   8   8   LDA $7EFFC9
80:EC89   8   8   DEC A
80:EC8A   8   8   CMP #$FF          ; Test equality to $FF after decrement. Values $80..A2 are valid.
80:EC8C   8   8   BNE $80:EC9D
80:EC8E   8   8   LDA #$A2
80:EC90   8   8   BRA $80:EC9D
```

### 80:EC92

Second counter commit and command gate.

```asm
; Source    M   X   Instruction       Interpretation
80:EC92   8   8   LDA $7EFFC9
80:EC96   8   8   INC A
80:EC97   8   8   CMP #$A3
80:EC99   8   8   BCC $80:EC9D      ; Increment wraps at $A3.
80:EC9B   8   8   LDA #$00
80:EC9D   8   8   STA $7EFFC9
80:ECA1   8   8   LDA $7EFF86
80:ECA5   8   8   BNE $80:ECD1      ; Cooldown blocks submission but permits edits and display.
80:ECA7   8   8   LDA $AC
80:ECA9   8   8   AND #$40
80:ECAB   8   8   BNE $80:ECB3      ; Either of the same two raw action edges qualifies.
80:ECAD   8   8   LDA $AB
80:ECAF   8   8   AND #$80
80:ECB1   8   8   BEQ $80:ECD1
80:ECB3   8   8   LDA #$F1
80:ECB5   8   8   JSR $888B         ; Submit the leading command before yielding.
80:ECB8   8   8   JSR $8100
80:ECBB   8   8   LDA $7EFFC9       ; Re-read the selector after resumption.
80:ECBF   8   8   BEQ $80:ECC5
80:ECC1   8   8   CMP #$17
80:ECC3   8   8   BNE $80:ECC7
80:ECC5   8   8   LDA #$01          ; Selectors zero and $17 map to one only for submission.
80:ECC7   8   8   JSL $8088CD       ; Enqueue the command with a zero second byte.
80:ECCB   8   8   LDA #$3C
80:ECCD   8   8   STA $7EFF86       ; Reload the separate cooldown with 60.
80:ECD1   8   8   JSR $EE07         ; Display the actual selector, including zero and $17.
80:ECD4   8   8   JSR $8100
80:ECD7   8   8   JMP $EAA6
```

## Sources

- `docs/parity/native-code/x1/x1-service-80e596.md`
- `docs/parity/native-code/x1/x1-shared-808bcb.md`
- `docs/parity/native-code/x1/x1-shared-8089e1.md`
- `docs/parity/native-code/x1/x1-shared-80b301.md`
- `docs/parity/native-code/x1/x1-service-828011.md`
- `docs/parity/native-code/x1/x1-service-8088cd.md`
- `docs/parity/native-code/x1/x1-shared-8088a2.md`
- `XSharp/Engine/GamepadSettings.cs`
- `XSharp/Engine/PauseSettings.cs`
- `XSharp/Engine/NativeSettingsPresentation.cs`
- `tools/parity/test_x1_control_transfers.py`

## Open questions

- Regression case. Compare all 256 masks with the leading-zero count, then a mixed six-row update from cursor $10. Check each publication, both digit orders and the second counter's zero and $17 submission aliases. An intentionally full cursor demonstrates wrap without claiming the normal callers supply one.
- GamepadSettings.GamepadButton queries host bindings and PauseSettings builds controller labels through CurrentGamepadLayout.ButtonLabel. NativeSettingsPresentation.DrawNativeSettingsText uses text and a selected glyph set. These host settings do not expose the six packet commits or the rule for malformed multi-bit masks. Validate any title-options implementation separately from pause settings.
- At X2 $00:EC69 and X3 $00:EBE0, the same six inputs use first destination $0933, cursor $A5, header $90 and high byte $34. The probes use DBR $06 and distinct low-byte tables. The X1 packet assumptions cannot be carried across unchanged.
- Pending measurements include queue occupancy between cooperative waits and actual display timing. The tests intercept the first external command service, exercise the second CPU queue and make no claim about downstream playback.
