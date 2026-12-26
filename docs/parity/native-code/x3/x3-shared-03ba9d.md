# X3 — Alternate saber owner palette pair before refresh key reset

$03:BA9D (headerless file offset $01BA9D). At player action $66, substep eight, the fixed owner first selects assembly $4A and then replaces two 16-word ranges at $04E0 and $04C0 in that order. Both passes mark $A1 before any key reset. This fills the prefix of the setup ending at $03:BAD0 in the existing $03:BB11 review. D=$0CC8, DBR=$06, M8/X8 and binary arithmetic.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Owner $0CC8 | +$02 | 1 | Action advanced by two. | `03:BAC4`, `03:BAC6` |
| Owner $0CC8 | +$11 | 1 | Attribute changed again in the caller. | `03:BACE`, `03:B3AB` |
| Owner $0CC8 | +$18 | 1 | Set to $30. | `03:BACA` |
| Owner $0CC8 | +$20 | 2 | Contact data word set to $B40E. | `03:BABA` |
| Owner $0CC8 | +$44 | 2 | Cached pointer low byte and masked image. | `03:BAC0`, `03:BAC2` |
| WRAM | $04C0 | 64 | Two contiguous rows. The higher row changes first. | `03:BAA5`, `03:BAB1`, `01:80A4` |
| Page zero | $A1 | 1 | Upload request set separately after each row. | `01:80B3` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:B39E` | `37 BB` | `03` | `03:BB37` | `03:B39D` | Assembly family setup. |
| `03:B3A1` | `9D BA` | `03` | `03:BA9D` | `03:B3A0` | Paired load. |
| `03:BAA6` | `4A 80 01` | encoded | `01:804A` | `03:BAA5` | Upper row. |
| `03:BAB2` | `4A 80 01` | encoded | `01:804A` | `03:BAB1` | Lower row. |
| `06:8250` | `51 85` | `06` | `06:8551` | `01:806B` | Descriptor list with one nonempty record. |
| `06:8552` | `80 B5` | `0C` | `0C:B580` | `01:8088` | Source in the explicit bank $0C. |
| `06:8252` | `56 85` | `06` | `06:8556` | `01:806B` | Descriptor list with one nonempty record. |
| `06:8557` | `A0 B5` | `0C` | `0C:B5A0` | `01:8088` | Source in the explicit bank $0C. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:B38E

Gate at the reviewed action.

```asm
; Source    M   X   Instruction       Interpretation
03:B38E   8   8   LDA $09DA         ; Require player action $66 and substep eight before touching either row.
03:B391   8   8   CMP #$66
03:B393   8   8   BNE $03:B39C
03:B395   8   8   LDA $09DB
03:B398   8   8   CMP #$08
03:B39A   8   8   BEQ $03:B39D
03:B39C   8   8   RTL               ; A failed test returns immediately.
```

### 03:B39D

Choose a family, load the rows and publish the active state.

```asm
; Source    M   X   Instruction       Interpretation
03:B39D   8   8   JSR $BB37         ; Select $4A and cache $A8 from $D6A8.
03:B3A0   8   8   JSR $BA9D         ; Replaces both keys, even the low byte just stored.
03:B3A3   8   8   INC $1F45
03:B3A6   8   8   INC $1F4F
03:B3A9   8   8   LDA #$40
03:B3AB   8   8   TSB $11           ; After return, the set bit changes +$11 from $2C to $6C.
```

### 03:BA9D

Two list reads followed by the known state initializer.

```asm
; Source    M   X   Instruction       Interpretation
03:BA9D   8   8   REP #$10
03:BA9F   8  16   LDX #$0070
03:BAA2   8  16   LDY #$00D2        ; Use Y as a byte offset at $06:8180. $D2 yields $8556.
03:BAA5   8  16   JSL $01804A       ; Add X*2 to the doubled destination index $80. The writer stores sixteen words at $0300 + $0100 + $E0.
03:BAA9   8  16   REP #$10          ; The service restored caller P, so the indexes are already wide.
03:BAAB   8  16   LDX #$0050
03:BAAE   8  16   LDY #$00D0
03:BAB1   8  16   JSL $01804A       ; For Y=$D0, destination index $90, write sixteen words to $0300 + $0120 + $A0.
03:BAB5   8  16   REP #$20
03:BAB7  16  16   LDA #$B40E
03:BABA  16  16   STA $20           ; Write +$20 after both calls. Earlier family setup also sets this word.
03:BABC  16  16   SEP #$30
03:BABE   8   8   LDA #$FF
03:BAC0   8   8   STA $45           ; The first masked image will differ from $FF.
03:BAC2   8   8   STZ $44
03:BAC4   8   8   INC $02
03:BAC6   8   8   INC $02           ; Advance the action by two modulo 256.
03:BAC8   8   8   LDA #$30
03:BACA   8   8   STA $18
03:BACC   8   8   LDA #$2C
03:BACE   8   8   STA $11
03:BAD0   8   8   RTS               ; RTS with B:A=$B42C, X=$E0, Y=0, M8/X8, D and DBR unchanged. N/Z clear, C/V preserved.
```

### 01:806B

Directory lookup in the shared writer after D=0 and bias setup.

```asm
; Source    M   X   Instruction       Interpretation
01:806B   8  16   LDA $8180,Y       ; Separate byte loads form one short pointer in bank $06.
01:806E   8  16   STA $10
01:8070   8  16   LDA $8181,Y
01:8073   8  16   STA $11
01:8075   8  16   LDA #$0C
01:8077   8  16   STA $16           ; Each source word in the selected list uses bank $0C.
01:8079   8  16   STZ $01
01:807B   8  16   SEP #$30
01:807D   8   8   LDY #$00
01:807F   8   8   LDA ($10),Y
01:8081   8   8   BEQ $01:80B1      ; Count zero after one descriptor on both routes.
```

### 01:8083

One descriptor and its color loop.

```asm
; Source    M   X   Instruction       Interpretation
01:8083   8   8   STA $00
01:8085   8   8   INY
01:8086   8   8   REP #$31
01:8088  16  16   LDA ($10),Y
01:808A  16  16   STA $14           ; Store the list source low word.
01:808C  16  16   INY
01:808D  16  16   INY
01:808E  16  16   LDA ($10),Y
01:8090  16  16   AND #$00FF        ; Mask away the next descriptor byte.
01:8093  16  16   ASL A
01:8094  16  16   CLC
01:8095  16  16   ADC $02           ; Add the byte bias to the doubled index.
01:8097  16  16   TAX
01:8098  16  16   LDA $10
01:809A  16  16   ADC #$0004
01:809D  16  16   STA $10
01:809F  16  16   LDY #$0000
01:80A2  16  16   LDA [$14],Y
01:80A4  16  16   STA $0300,X       ; Write the destination word. Y and X advance by two per word.
01:80A7  16  16   INY
01:80A8  16  16   INY
01:80A9  16  16   INX
01:80AA  16  16   INX
01:80AB  16  16   DEC $00
01:80AD  16  16   BNE $01:80A2
01:80AF  16  16   BRA $01:807B
```

### 01:80B1

Complete a list.

```asm
; Source    M   X   Instruction       Interpretation
01:80B1   8   8   LDA #$01
01:80B3   8   8   STA $A1           ; Set the shared palette upload flag once per list.
01:80B5   8   8   PLD
01:80B6   8   8   PLP               ; Restore entry widths and arithmetic flags.
```

### 01:80B7

Return to the fixed owner.

```asm
; Source    M   X   Instruction       Interpretation
01:80B7   8  16   RTL               ; M8/X16 on this caller.
```

## Sources

- `docs/parity/native-code/x3/x3-shared-03bb11.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-13e3bf.md`
- `XSharp/Engine/Players/X3SaberMeleeControl.cs`

## Open questions

- Regression. Reject either failed player condition. On a match check the two destination ranges, the two writes to $A1, the first low-key assignment followed by zero, and +$11 before and after $03:B3AB.
- X3SaberMeleeControl.Initialize starts an attack at the player using selector zero or seven. That player attack cannot establish the palette timing or refresh state of this fixed owner. Measure upload consumption relative to the first submitted image.
