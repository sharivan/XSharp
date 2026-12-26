# X2 — Sigma Virus color shadows, HDMA preparation and alternate windows

Entry `$2A:DA86` at file offset `$155A86` in the unheadered image. The two short helpers called in sequence by $2A:D197 and $D19A stage the color controls, a channel-four $2131 table at $00:0972 and two interchangeable channel-three $2126/$2127 tables at $00:097A and $00:098A. D is the actor, though these helpers use absolute operands throughout. DBR=$06, A8, X8. $DA86 returns A=$30 and $DA9D returns A=1 with N/Z clear. No status save, channel enable or hardware write occurs here. Direct records transfer once at the start of each 120-, 72- and one-line run. A zero count then terminates each program. The middle record changes math to $33 and contains the window pair later modified by the sweep.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $00C8 | 1 | WOBJSEL shadow. | `2A:DA8D` |
| Low WRAM | $00C9 | 1 | CGWSEL shadow. | `2A:DA88` |
| Low WRAM | $00CA | 1 | Base CGADSUB shadow. | `2A:DA99` |
| Low WRAM | $00CB | 3 | Individual fixed-color components, with channel tags added by NMI. | `2A:DA90`, `2A:DA93`, `2A:DA96` |
| Low WRAM | $08E7 | 5 | Channel four mode, B-bus register and long table address. | `2A:DA9D`, `2A:DAA2`, `2A:DAA7`, `2A:DAAC`, `2A:DAB1` |
| Low WRAM | $08EE | 5 | Equivalent fields for channel three. | `2A:DAB6`, `2A:DABB`, `2A:DAC0`, `2A:DAC5`, `2A:DACA` |
| Low WRAM | $0972 | 7 | Three count/data pairs plus terminator. | `2A:DACF`, `2A:DAD2`, `2A:DAD7`, `2A:DADC`, `2A:DAE1`, `2A:DAE4`, `2A:DAE7` |
| Low WRAM | $097A | 10 | Window records with the first writable pair at $097E. | `2A:DAEC`, `2A:DAFA`, `2A:DAFD`, `2A:DB0B` |
| Low WRAM | $098A | 10 | Alternate records with the second pair at $098E. | `2A:DB10`, `2A:DB1E`, `2A:DB21`, `2A:DB2F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `2A:DAA8` | `E9 08` | `06` | `06:08E9` | `2A:DAA7` | Channel four table pointer low byte. |
| `2A:DAC1` | `F0 08` | `06` | `06:08F0` | `2A:DAC0` | Channel three table pointer low byte. |
| `2A:DAD0` | `72 09` | `06` | `06:0972` | `2A:DACF` | Direct color program. |
| `2A:DAED` | `7A 09` | `06` | `06:097A` | `2A:DAEC` | First window program. |
| `2A:DB11` | `8A 09` | `06` | `06:098A` | `2A:DB10` | Alternate window program. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 2A:DA86

Set shadow values for the NMI register pass

```asm
; Source    M   X   Instruction       Interpretation
2A:DA86   8   8   LDA #$20          ; Select $20 for CGWSEL.
2A:DA88   8   8   STA $00C9         ; Store the $2130 shadow.
2A:DA8B   8   8   LDA #$30          ; Select $30 for the window configuration.
2A:DA8D   8   8   STA $00C8         ; Store the $2125 shadow.
2A:DA90   8   8   STZ $00CB         ; Clear the red fixed-color field.
2A:DA93   8   8   STZ $00CC         ; Clear green.
2A:DA96   8   8   STZ $00CD         ; Clear blue.
2A:DA99   8   8   STZ $00CA         ; Clear the base $2131 shadow.
2A:DA9C   8   8   RTS               ; Return A=$30 with N/Z clear.
```

### 2A:DA9D

Build two direct-mode channel descriptions

```asm
; Source    M   X   Instruction       Interpretation
2A:DA9D   8   8   STZ $08E7         ; Channel four mode zero, one byte to one register.
2A:DAA0   8   8   LDA #$31          ; Select the math port.
2A:DAA2   8   8   STA $08E8         ; Target $2131.
2A:DAA5   8   8   LDA #$72          ; Select the low byte of $0972.
2A:DAA7   8   8   STA $08E9         ; Install that offset.
2A:DAAA   8   8   LDA #$09          ; Select the table page.
2A:DAAC   8   8   STA $08EA         ; Install high byte nine.
2A:DAAF   8   8   LDA #$00          ; Select bank zero.
2A:DAB1   8   8   STA $08EB         ; Store it, leaving enable and indirect bank untouched.
2A:DAB4   8   8   LDA #$01          ; Channel three mode one, a pair of adjacent registers.
2A:DAB6   8   8   STA $08EE         ; Store the mode.
2A:DAB9   8   8   LDA #$26          ; Choose the first window limit port.
2A:DABB   8   8   STA $08EF         ; Target $2126 then $2127.
2A:DABE   8   8   LDA #$7A          ; Start with the first limit table.
2A:DAC0   8   8   STA $08F0         ; Set low pointer byte $7A.
2A:DAC3   8   8   LDA #$09          ; Prepare high pointer byte nine.
2A:DAC5   8   8   STA $08F1         ; Point to page $09.
2A:DAC8   8   8   LDA #$00          ; Use the low WRAM mirror.
2A:DACA   8   8   STA $08F2         ; Set bank zero.
```

### 2A:DACD

Color-math HDMA direct table

```asm
; Source    M   X   Instruction       Interpretation
2A:DACD   8   8   LDA #$78          ; First run is 120 lines.
2A:DACF   8   8   STA $0972         ; Set count without repeat bit.
2A:DAD2   8   8   STZ $0973         ; Send zero on the first transfer.
2A:DAD5   8   8   LDA #$48          ; Second run is 72 lines.
2A:DAD7   8   8   STA $0974         ; Install the second count.
2A:DADA   8   8   LDA #$33          ; Select math mask $33.
2A:DADC   8   8   STA $0975         ; Store the second data byte.
2A:DADF   8   8   LDA #$01          ; Prepare one final line.
2A:DAE1   8   8   STA $0976         ; Install the third count.
2A:DAE4   8   8   STZ $0977         ; Send zero again.
2A:DAE7   8   8   STZ $0978         ; End the stream before $0979.
```

### 2A:DAEA

First direct window table

```asm
; Source    M   X   Instruction       Interpretation
2A:DAEA   8   8   LDA #$78          ; Start with 120 lines.
2A:DAEC   8   8   STA $097A         ; Store the first count.
2A:DAEF   8   8   STZ $097B         ; Clear the first left limit.
2A:DAF2   8   8   STZ $097C         ; Clear the first right limit.
2A:DAF5   8   8   LDA #$48          ; Select a 72-line middle run.
2A:DAF7   8   8   STA $097D         ; Store the middle count.
2A:DAFA   8   8   STZ $097E         ; Clear the left byte of the first writable pair.
2A:DAFD   8   8   STZ $097F         ; Clear the matching right byte.
2A:DB00   8   8   LDA #$01          ; Select a final one-line run.
2A:DB02   8   8   STA $0980         ; Store that count.
2A:DB05   8   8   STZ $0981         ; Reset the left limit.
2A:DB08   8   8   STZ $0982         ; Reset the right limit.
2A:DB0B   8   8   STZ $0983         ; Terminate the first stream.
```

### 2A:DB0E

Second direct window table

```asm
; Source    M   X   Instruction       Interpretation
2A:DB0E   8   8   LDA #$78          ; Duplicate the 120-line first run.
2A:DB10   8   8   STA $098A         ; Store it at the alternate base.
2A:DB13   8   8   STZ $098B         ; Clear initial left limit.
2A:DB16   8   8   STZ $098C         ; Clear initial right limit.
2A:DB19   8   8   LDA #$48          ; Prepare the 72-line band.
2A:DB1B   8   8   STA $098D         ; Install its count.
2A:DB1E   8   8   STZ $098E         ; Clear the left byte of the alternate writable pair.
2A:DB21   8   8   STZ $098F         ; Clear the matching right byte.
2A:DB24   8   8   LDA #$01          ; Prepare the final run.
2A:DB26   8   8   STA $0990         ; Store a count of one.
2A:DB29   8   8   STZ $0991         ; Reset left.
2A:DB2C   8   8   STZ $0992         ; Reset right.
2A:DB2F   8   8   STZ $0993         ; Terminate the alternate table.
2A:DB32   8   8   RTS               ; Return A=1 with N/Z clear.
```

## Sources

- `docs/bosses/X2.md`
- `XSharp.Bosses.X2/Module.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/SigmaVirus.cs`
- `tools/parity/test_x2_room_effects.py`
- `docs/parity/native-code/x2/x2-shared-2ad674.md`
- `docs/parity/native-code/x2/x2-pool-fa37-2d.md`
- `docs/parity/native-code/x2/x2-service-7e2043.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `tools/parity/test_x2_bank00_services.py`
- `tools/parity/test_x2_bank2a_sigma.py`

## Open questions

- Start the probe with $00:801A copying the original interrupt code. The $7E:20FF register path emits $2130=$20, $2131=0, $2125=$30 and three single-component zero requests to $2132. $7E:2156 sees both enables clear. $7E:2314 still issues $420C=0 in this otherwise idle fixture. The bytes at $0979 and $0984..$0989 retain sentinels. Check all three initial tables separately before any runtime updates.
- For the firing path use $2A:D469 with actor action $0C, substep $0C, X=3712, Y=3456, $0898=0, direction byte zero, clock zero and +$39=3. The ninth $D56F visit creates type $2D at $1318 and (3712,3520) if free. This sets $08E6, $08ED and $C4 to one. The copied interrupt then builds mask $18, writes channel four before three and transfers $18 to $420C. $D589 next advances X by 448/256 pixels each visit. At integer 3713, 3715 and 3717 the packed low-byte limits become $8979 at $097E, $8B7B at $098E and $8D7D back at $097E. The corresponding table low bytes are $7A, $8A, $7A.
- At timer zero the third update immediately calls $DCE0, so the third pair is in RAM but the subsequent interrupt already sees both enable bytes clear. The intermediate AND #$ED at $DCF9 leaves $C4=8 from $18. The rebuild at $7E:2156 yields zero before $420C. Filling all eight slots still advances the substep and toggles $08A6 while leaving both limit words and both enables zero. The test restores D and DBR after interrupt slices and does not assert real interrupt alignment. Verify scanline placement, overlap and color output on hardware or a full PPU model. The engine's empty SigmaVirus class supplies no matching lifecycle.
