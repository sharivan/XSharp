# X3 — Weapon transfer lists on menu return and the fortress pilot handoff

$04:DCC5 (headerless file offset $025CC5). The unchanged-weapon entry queues directory byte offset $7E + weapon. The changed route at $04:DCD4 (file $025CD4) uses $3E + weapon. Both skip a zero weapon and reach $04:DCE1 (file $025CE1), which also admits the base weapon directly. At the pilot handoff $03:BB84 (file $01BB84) uses the changed list in isolation. All four pass Y to the existing $00:872F producer. M8/X8, DBR=$06 and binary arithmetic. Menu D=$1ED8 or D=the current pilot record, preserved through page-zero queue work.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Menu $1ED8 | +$0A | 1 | Current cursor in even byte offsets. | `00:D641`, `00:D65B` |
| Low WRAM | $0A0B | 1 | Current weapon. The selector biases differ by $40. | `00:D65D`, `04:DCC5`, `04:DCD4`, `03:BB8A` |
| Low WRAM | $0A8E | 1 | Nonzero selects the $5C list. | `04:DCE1`, `04:DCE6` |
| Low WRAM | $09DA | 1 | Only action $2C on the zero-character path adds $5E. | `04:DCEE`, `04:DCF1`, `04:DCF5` |
| Low WRAM | $1F5D | 1 | Bit three appends $60 regardless of earlier lists. | `04:DCFB`, `04:DCFE`, `04:DD02` |
| Low WRAM | $0040 | 1 | Pilot admission waits for zero. | `05:A484`, `05:A487` |
| Page zero | $A4 | 1 | Producer cursor. A wrap truncates the current list. | `00:8744`, `00:8797`, `00:879B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:D64C` | `C5 DC 04` | encoded | `04:DCC5` | `00:D64B` | Unchanged. |
| `00:D658` | `97 B0 04` | encoded | `04:B097` | `00:D657` | Cleanup. |
| `00:D665` | `E1 DC 04` | encoded | `04:DCE1` | `00:D664` | Common entry. |
| `00:D66B` | `D4 DC 04` | encoded | `04:DCD4` | `00:D66A` | Changed. |
| `00:D678` | `4A 80 01` | encoded | `01:804A` | `00:D677` | Palette. |
| `05:A48B` | `84 BB 03` | encoded | `03:BB84` | `05:A48A` | Pilot route. |
| `03:BB85` | `88 BB` | `03` | `03:BB88` | `03:BB84` | Short form. |
| `04:DCCF` | `2F 87 00` | encoded | `00:872F` | `04:DCCE` | Queue the list addressed by Y. |
| `04:DCDE` | `2F 87 00` | encoded | `00:872F` | `04:DCDD` | Queue the list addressed by Y. |
| `04:DCE9` | `2F 87 00` | encoded | `00:872F` | `04:DCE8` | Queue the list addressed by Y. |
| `04:DCF8` | `2F 87 00` | encoded | `00:872F` | `04:DCF7` | Queue the list addressed by Y. |
| `04:DD05` | `2F 87 00` | encoded | `00:872F` | `04:DD04` | Queue the list addressed by Y. |
| `03:BB94` | `2F 87 00` | encoded | `00:872F` | `03:BB93` | Queue the list addressed by Y. |
| `06:97ED` | `8D 99` | `06` | `06:998D` | `00:873D` | Y=$40. 6 queue commands. |
| `06:97EF` | `B8 99` | `06` | `06:99B8` | `00:873D` | Y=$42. 2 queue commands. |
| `06:97F1` | `C7 99` | `06` | `06:99C7` | `00:873D` | Y=$44. 4 queue commands. |
| `06:97F3` | `E4 99` | `06` | `06:99E4` | `00:873D` | Y=$46. 2 queue commands. |
| `06:97F5` | `F3 99` | `06` | `06:99F3` | `00:873D` | Y=$48. 3 queue commands. |
| `06:97F7` | `09 9A` | `06` | `06:9A09` | `00:873D` | Y=$4A. 3 queue commands. |
| `06:97F9` | `1F 9A` | `06` | `06:9A1F` | `00:873D` | Y=$4C. 2 queue commands. |
| `06:97FB` | `2E 9A` | `06` | `06:9A2E` | `00:873D` | Y=$4E. 5 queue commands. |
| `06:97FD` | `52 9A` | `06` | `06:9A52` | `00:873D` | Y=$50. 2 queue commands. |
| `06:97FF` | `61 9A` | `06` | `06:9A61` | `00:873D` | Y=$52. 2 queue commands. |
| `06:982D` | `A9 99` | `06` | `06:99A9` | `00:873D` | Y=$80. 2 queue commands. |
| `06:982F` | `B8 99` | `06` | `06:99B8` | `00:873D` | Y=$82. 2 queue commands. |
| `06:9831` | `D5 99` | `06` | `06:99D5` | `00:873D` | Y=$84. 2 queue commands. |
| `06:9833` | `E4 99` | `06` | `06:99E4` | `00:873D` | Y=$86. 2 queue commands. |
| `06:9835` | `FA 99` | `06` | `06:99FA` | `00:873D` | Y=$88. 2 queue commands. |
| `06:9837` | `10 9A` | `06` | `06:9A10` | `00:873D` | Y=$8A. 2 queue commands. |
| `06:9839` | `1F 9A` | `06` | `06:9A1F` | `00:873D` | Y=$8C. 2 queue commands. |
| `06:983B` | `43 9A` | `06` | `06:9A43` | `00:873D` | Y=$8E. 2 queue commands. |
| `06:983D` | `52 9A` | `06` | `06:9A52` | `00:873D` | Y=$90. 2 queue commands. |
| `06:983F` | `AB 9A` | `06` | `06:9AAB` | `00:873D` | Y=$92. 1 queue command. |
| `06:9809` | `B3 9A` | `06` | `06:9AB3` | `00:873D` | Y=$5C. 3 queue commands. |
| `06:980B` | `C9 9A` | `06` | `06:9AC9` | `00:873D` | Y=$5E. 2 queue commands. |
| `06:980D` | `D8 9A` | `06` | `06:9AD8` | `00:873D` | Y=$60. 2 queue commands. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D63E

Menu close after earlier character and action checks.

```asm
; Source    M   X   Instruction       Interpretation
00:D63E   8   8   LDA $0A0B
00:D641   8   8   CMP $0A           ; Compare equipped offset and current cursor.
00:D643   8   8   BEQ $00:D64B
00:D645   8   8   LDA $0A
00:D647   8   8   CMP #$16
00:D649   8   8   BMI $00:D651      ; For valid even cursors, offsets $16 through $1E also retain the current weapon.
00:D64B   8   8   JSL $04DCC5       ; Request the unchanged list and common tail.
00:D64F   8   8   BRA $00:D6CC
```

### 00:D651

Commit the changed offset only after player cleanup.

```asm
; Source    M   X   Instruction       Interpretation
00:D651   8   8   LDA $0A
00:D653   8   8   CMP #$16
00:D655   8   8   BCS $00:D6CC
00:D657   8   8   JSL $04B097       ; The old weapon remains visible during cleanup.
00:D65B   8   8   LDA $0A
00:D65D   8   8   STA $0A0B         ; The next helper sees the new offset.
00:D660   8   8   CMP #$00
00:D662   8   8   BNE $00:D66A
00:D664   8   8   JSL $04DCE1       ; Zero bypasses both weapon list lookups.
00:D668   8   8   BRA $00:D66E
```

### 00:D66A

Nonzero changed offset and the ensuing shared palette step.

```asm
; Source    M   X   Instruction       Interpretation
00:D66A   8   8   JSL $04DCD4       ; Use the changed graphics list.
00:D66E   8   8   LDX #$30
00:D670   8   8   LDA $0A0B
00:D673   8   8   CLC
00:D674   8   8   ADC #$40          ; The palette uses its own $40 bias.
00:D676   8   8   TAY
00:D677   8   8   JSL $01804A       ; Palette work after the changed-weapon queue path.
```

### 04:DCC5

Unchanged selection.

```asm
; Source    M   X   Instruction       Interpretation
04:DCC5   8   8   LDA $0A0B
04:DCC8   8   8   BEQ $04:DCE1      ; Skip the first transfer when no special weapon is equipped.
04:DCCA   8   8   CLC
04:DCCB   8   8   ADC #$7E          ; Byte offsets $02..$14 in steps of two map to $80..$92.
04:DCCD   8   8   TAY
04:DCCE   8   8   JSL $00872F
04:DCD2   8   8   BRA $04:DCE1      ; Skip the alternative list.
```

### 04:DCD4

Changed selection and character priority.

```asm
; Source    M   X   Instruction       Interpretation
04:DCD4   8   8   LDA $0A0B
04:DCD7   8   8   BEQ $04:DCE1
04:DCD9   8   8   CLC
04:DCDA   8   8   ADC #$3E          ; The same offsets map to $40..$52 here.
04:DCDC   8   8   TAY
04:DCDD   8   8   JSL $00872F
04:DCE1   8   8   LDA $0A8E         ; Common entry also used directly after a change to zero.
04:DCE4   8   8   BEQ $04:DCEE
04:DCE6   8   8   LDY #$5C          ; The nonzero character selector has priority even in action $2C.
04:DCE8   8   8   JSL $00872F
04:DCEC   8   8   BRA $04:DCFB      ; Do not test the action after this request.
```

### 04:DCEE

Action fallback followed by an independent flag.

```asm
; Source    M   X   Instruction       Interpretation
04:DCEE   8   8   LDA $09DA
04:DCF1   8   8   CMP #$2C          ; X action $2C adds the $5E request.
04:DCF3   8   8   BNE $04:DCFB
04:DCF5   8   8   LDY #$5E
04:DCF7   8   8   JSL $00872F
04:DCFB   8   8   LDA $1F5D
04:DCFE   8   8   BIT #$08          ; Test bit three even if neither earlier request ran.
04:DD00   8   8   BEQ $04:DD08
04:DD02   8   8   LDY #$60
04:DD04   8   8   JSL $00872F       ; Append offset $60 when selected.
04:DD08   8   8   RTL               ; Without the last request, low A=$1F5D and Z is set by the immediate BIT. After a final request the producer determines status and registers. Widths and D survive either route.
```

### 05:A47D

Pilot stage and task controls.

```asm
; Source    M   X   Instruction       Interpretation
05:A47D   8   8   LDA $1FAE
05:A480   8   8   CMP #$09
05:A482   8   8   BNE $05:A494      ; Only stage nine reaches the local task test.
05:A484   8   8   LDA $0040
05:A487   8   8   BEQ $05:A48A      ; A busy task defers both the queue and the two counter resets.
05:A489   8   8   RTL
```

### 05:A48A

Ready fortress encounter.

```asm
; Source    M   X   Instruction       Interpretation
05:A48A   8   8   JSL $03BB84       ; Request the weapon list before pilot initialization.
05:A48E   8   8   STZ $1F45         ; Reset both counters even with no equipped weapon.
05:A491   8   8   STZ $1F4F
```

### 03:BB84

Far entry used from bank five.

```asm
; Source    M   X   Instruction       Interpretation
03:BB84   8   8   JSR $BB88         ; A near call into $BB88 requires the extra RTL at $BB87.
03:BB87   8   8   RTL
```

### 03:BB88

Shorter path with no common tail.

```asm
; Source    M   X   Instruction       Interpretation
03:BB88   8   8   SEP #$30          ; Force M8/X8.
03:BB8A   8   8   LDA $0A0B
03:BB8D   8   8   BEQ $03:BB97      ; For zero return low A=0 and Z set. Neither counter is touched by this callee.
03:BB8F   8   8   CLC
03:BB90   8   8   ADC #$3E          ; Same bias as $04:DCD4. There is no range check.
03:BB92   8   8   TAY
03:BB93   8   8   JSL $00872F
03:BB97   8   8   RTS               ; Return directly after the optional request. X holds the final cursor after a request. Y holds the terminator offset unless cursor carry cuts the list short.
```

### 00:873B

Reader inside the established page-zero producer.

```asm
; Source    M   X   Instruction       Interpretation
00:873B  16   8   REP #$20
00:873D  16   8   LDA $97AD,Y       ; One word at $06:97AD plus byte Y. A nonempty descriptor is seven bytes. The append cursor advances eight bytes per queued command.
00:8740  16   8   STA $10
00:8742  16   8   LDY #$00
00:8744  16   8   LDX $A4           ; Read the old byte cursor at $A4.
```

### 00:8793

Completion or cursor wrap on an unsplit command.

```asm
; Source    M   X   Instruction       Interpretation
00:8793   8   8   TXA
00:8794   8   8   ADC #$08          ; Carry is clear on this route. Increment the byte cursor by eight.
00:8796   8   8   TAX
00:8797   8   8   BCC $00:8746      ; Carry ends this request before reading the next descriptor. A later caller can immediately append from the wrapped cursor.
00:8799   8   8   SEP #$30
00:879B   8   8   STX $A4           ; Publish X even when zero.
00:879D   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-pause-open.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-61.md`
- `docs/parity/native-code/x3/x3-service-00872f.md`
- `docs/parity/native-code/x3/x3-shared-049c31.md`
- `XSharp.Bosses.X3/VileMkII.cs`
- `XSharp/Engine/NativePauseMenu.cs`

## Open questions

- Regression. Compare the full changed and unchanged directories for the ten nonzero even candidates, observing the actual descriptor pointer and queue delta. Check the final $5C versus $5E priority plus independent $60. Run the stage-nine wait, release and non-nine bypass. The pilot path appends no menu tail. Seed cursor $F8 with weapon $02. The first of six changed commands ends the list at zero. Character and flag requests may then overwrite earlier commands at the start of the queue.
- NativePauseMenu invokes TrySelectWeapon with a managed slot and can retain foreign weapons. VileMkII.Precache loads the rider and vehicle banks separately. These choices do not validate which player transfers are repeated on a stage-nine pilot handoff or whether a repeated weapon selection costs the same work.
- The $14 candidate has a directory entry even though the menu clears its usual availability flag during opening. No live reachability, transfer completion or in-game saturation frequency is inferred from these CPU tests.
