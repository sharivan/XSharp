# X3 — Options navigation, held-repeat timing, mode selection and six binding labels

$00:EA2F (headerless file offset $006A2F). Bank-zero $00:9031 enters $00:E9AA with DBR=$06. The options task saves P and D, sets D zero and runs a byte-width loop with eight rows. Fresh vertical input has priority over editing. Held movement uses two samples and a separate 40 then 4 countdown. Rows zero through five share the previously reviewed assignment code. Row six changes a device command setting, row seven exits. The display worker $00:EBE0 (file $006BE0) redraws all six bindings even when none changed.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| WRAM bank $7E | $FF80 | 2 | Selected row and previous snapshot. | `00:E9D0`, `00:EA2F`, `00:EA33`, `00:EA4D`, `00:EA5C`, `00:EA81`, `00:ECF1` |
| WRAM bank $7E | $FF84 | 1 | Repeat state, a byte offset zero or two. | `00:E9C4`, `00:ECAA`, `00:ECBE`, `00:ECD3` |
| WRAM bank $7E | $FF85 | 1 | Repeat timer initialized to 40 and reloaded with four. | `00:E9C8`, `00:ECC4`, `00:ECD8`, `00:ECDC`, `00:ECF7` |
| WRAM bank $7E | $FF86 | 1 | Independent non-wrapping countdown. No consumer identified in this loop. | `00:E9CC`, `00:EA37`, `00:EA3E` |
| WRAM bank $7E | $FFC0 | 6 | Ordered binding masks. Read separately for all six rows on each redraw. | `00:EB5F`, `00:EB6A`, `00:EBE9`, `00:EBF9`, `00:EC09`, `00:EC19`, `00:EC29`, `00:EC39` |
| WRAM bank $7E | $FFCA | 1 | Mode setting, $F7 or $F8 after a toggle. | `00:EA1B`, `00:EA96`, `00:EAB4`, `00:EB83`, `00:EB98`, `00:EBB2` |
| Direct page zero | +$A9 | 1 | Current held high byte. Compared against the previous sample at +$AB. | `00:ECB6`, `00:ECC9`, `00:ECCB`, `00:ECDF` |
| Direct page zero | +$AC | 2 | Raw rising edges bypass mapped gameplay controls. | `00:EA42`, `00:EA44`, `00:EA53`, `00:EB77`, `00:EBBF`, `00:EBC5` |
| Direct page zero | +$10 | 2 | Tilemap word destination. Consecutive rows differ by 32. | `00:EBE5`, `00:EBF5`, `00:EC05`, `00:EC15`, `00:EC25`, `00:EC35`, `00:EC5B`, `00:EC60` |
| Direct page zero | +$A5 | 1 | Wrapping queue byte cursor. | `00:EC54`, `00:ECA2`, `00:ECA7` |
| Queue $0600 + X | +$00 | 4 | Marker $90, destination word and byte length $0C. | `00:EC58`, `00:EC5D`, `00:EC62`, `00:EC67` |
| Queue $0600 + X | +$04 | 12 | Six low bytes with fixed attribute $34. | `00:EC6D`, `00:EC73`, `00:EC79`, `00:EC7F`, `00:EC85`, `00:EC8B`, `00:EC90`, `00:EC9F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:EAD4` | `E4 EA` | `00` | `00:EAE4` | `00:EAD1` | Shot. |
| `00:EAD6` | `E4 EA` | `00` | `00:EAE4` | `00:EAD1` | Jump. |
| `00:EAD8` | `E4 EA` | `00` | `00:EAE4` | `00:EAD1` | Dash. |
| `00:EADA` | `E4 EA` | `00` | `00:EAE4` | `00:EAD1` | Previous weapon. |
| `00:EADC` | `E4 EA` | `00` | `00:EAE4` | `00:EAD1` | Next weapon. |
| `00:EADE` | `E4 EA` | `00` | `00:EAE4` | `00:EAD1` | Start. |
| `00:EAE0` | `77 EB` | `00` | `00:EB77` | `00:EAD1` | Mode. |
| `00:EAE2` | `BF EB` | `00` | `00:EBBF` | `00:EAD1` | Exit. |
| `00:ECB2` | `B6 EC` | `00` | `00:ECB6` | `00:ECAF` | Arm. |
| `00:ECB4` | `C9 EC` | `00` | `00:ECC9` | `00:ECAF` | Repeat. |
| `00:9032` | `AA E9` | `00` | `00:E9AA` | `00:9031` | Options. |
| `00:E9DE` | `91 86` | `00` | `00:8691` | `00:E9DD` | Base labels. |
| `00:E9ED` | `E0 EB` | `00` | `00:EBE0` | `00:E9EC` | Bind display. |
| `00:E9F3` | `FC EC` | `00` | `00:ECFC` | `00:E9F2` | Extra groups. |
| `00:EA2D` | `1F 86` | `00` | `00:861F` | `00:EA2C` | Fade in. |
| `00:EA63` | `AA EC` | `00` | `00:ECAA` | `00:EA62` | Held input. |
| `00:EA88` | `FC EC` | `00` | `00:ECFC` | `00:EA87` | Movement groups. |
| `00:EAA5` | `91 86` | `00` | `00:8691` | `00:EAA4` | Old label. |
| `00:EAC3` | `91 86` | `00` | `00:8691` | `00:EAC2` | New label. |
| `00:EB6F` | `E0 EB` | `00` | `00:EBE0` | `00:EB6E` | Refresh. |
| `00:EB75` | `2F EA` | `00` | `00:EA2F` | `00:EB74` | Poll. |
| `00:EB8E` | `91 86` | `00` | `00:8691` | `00:EB8D` | Mode A label. |
| `00:EB91` | `67 85` | `00` | `00:8567` | `00:EB90` | Leading command. |
| `00:EB9D` | `79 85` | `00` | `00:8579` | `00:EB9C` | New command. |
| `00:EBA8` | `91 86` | `00` | `00:8691` | `00:EBA7` | Mode B label. |
| `00:EBAB` | `67 85` | `00` | `00:8567` | `00:EBAA` | Leading command. |
| `00:EBB7` | `79 85` | `00` | `00:8579` | `00:EBB6` | New command. |
| `00:EBCE` | `61 85` | `00` | `00:8561` | `00:EBCD` | Exit parameter. |
| `00:EBD3` | `79 85` | `00` | `00:8579` | `00:EBD2` | Exit command. |
| `00:EBD8` | `41 86` | `00` | `00:8641` | `00:EBD7` | Fade. |
| `00:ED36` | `91 86` | `00` | `00:8691` | `00:ED35` | Group member. |
| `00:ED39` | `62 81` | `00` | `00:8162` | `00:ED38` | Wait. |
| `00:EBEE` | `41 EC` | `00` | `00:EC41` | `00:EBED` | One sixteen-byte packet. |
| `00:EBFE` | `41 EC` | `00` | `00:EC41` | `00:EBFD` | One sixteen-byte packet. |
| `00:EC0E` | `41 EC` | `00` | `00:EC41` | `00:EC0D` | One sixteen-byte packet. |
| `00:EC1E` | `41 EC` | `00` | `00:EC41` | `00:EC1D` | One sixteen-byte packet. |
| `00:EC2E` | `41 EC` | `00` | `00:EC41` | `00:EC2D` | One sixteen-byte packet. |
| `00:EC3E` | `41 EC` | `00` | `00:EC41` | `00:EC3D` | One sixteen-byte packet. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:B662` | `033662` | `00:E9DA` | 8 | 1 | 1 | 8 | Eight initial row label requests. |
| `06:B66A` | `03366A` | `00:EC6A`, `00:EC70`, `00:EC76`, `00:EC7C`, `00:EC82`, `00:EC88` | 9 | 6 | 1 + 1 + 1 + 1 + 1 + 1 | 54 | Eight highest-bit alternatives and the empty-mask record. No payload reproduced. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:9031

Existing caller.

```asm
; Source    M   X   Instruction       Interpretation
00:9031   8   8   JSR $E9AA         ; The menu state bytes are cleared only after returning through the fade and scheduler.
00:9034   8   8   STZ $38
00:9036   8   8   STZ $39
00:9038   8   8   STZ $3A
00:903A   8   8   STZ $3B
00:903C   8   8   STZ $3C
```

### 00:E9AA

Establish the options task.

```asm
; Source    M   X   Instruction       Interpretation
00:E9AA   8   8   PHP
00:E9AB   8   8   REP #$20          ; Save caller P and D, then select D zero and M8/X8.
00:E9AD  16   8   PHD
00:E9AE  16   8   LDA #$0000
00:E9B1  16   8   TCD
00:E9B2  16   8   SEP #$30
00:E9B4   8   8   JSR $86F5         ; Existing object clear and scheduler transfer.
00:E9B7   8   8   JSR $8824         ; Retire old HDMA descriptors.
00:E9BA   8   8   LDA #$00
00:E9BC   8   8   STA $7EFFC8
00:E9C0   8   8   STA $7EFFC9
00:E9C4   8   8   STA $7EFF84       ; Clear repeat state and two counters, then select row zero.
00:E9C8   8   8   STA $7EFF85
00:E9CC   8   8   STA $7EFF86
00:E9D0   8   8   STA $7EFF80
00:E9D4   8   8   JSR $8590         ; Reset scroll and layer settings.
00:E9D7   8   8   LDX #$07
00:E9D9   8   8   PHX
00:E9DA   8   8   LDA $B662,X       ; Read eight base label requests in descending order. PHX/PLX preserves X around the queue call.
00:E9DD   8   8   JSR $8691
00:E9E0   8   8   PLX
00:E9E1   8   8   DEX
00:E9E2   8   8   BPL $00:E9D9
00:E9E4   8   8   LDA #$07
00:E9E6   8   8   TSB $00A3
00:E9E9   8   8   JSR $8162         ; Yield before writing bindings.
00:E9EC   8   8   JSR $EBE0         ; Six fixed-size records.
00:E9EF   8   8   JSR $8162
00:E9F2   8   8   JSR $ECFC         ; Row zero requires two three-request groups.
00:E9F5   8   8   LDA #$24
00:E9F7   8   8   JSR $8691         ; Request the active version of row zero.
00:E9FA   8   8   JSR $8162
00:E9FD   8   8   LDY #$4E
00:E9FF   8   8   JSR $B47A         ; Two resource groups, with an explicit wait after each.
00:EA02   8   8   JSR $8162
00:EA05   8   8   LDY #$3E
00:EA07   8   8   JSR $B47A
00:EA0A   8   8   JSR $8162
00:EA0D   8   8   REP #$10
00:EA0F   8  16   LDY #$0172
00:EA12   8  16   JSL $01805B       ; Palette request with Y=$0172.
00:EA16   8  16   SEP #$10
00:EA18   8   8   JSR $8162
00:EA1B   8   8   LDA $7EFFCA
00:EA1F   8   8   CMP #$F7          ; Only $F7 selects the first variant. Every other value takes the second.
00:EA21   8   8   BEQ $00:EA27
00:EA23   8   8   LDA #$33
00:EA25   8   8   BRA $00:EA29
```

### 00:EA27

Initial mode and fade.

```asm
; Source    M   X   Instruction       Interpretation
00:EA27   8   8   LDA #$31
00:EA29   8   8   JSR $8691         ; Queue resource $31 or $33.
00:EA2C   8   8   JSR $861F         ; Fade in before reading the first edge.
```

### 00:EA2F

Start one poll. Fresh Down first.

```asm
; Source    M   X   Instruction       Interpretation
00:EA2F   8   8   LDA $7EFF80
00:EA33   8   8   STA $7EFF81       ; Snapshot the row before any movement.
00:EA37   8   8   LDA $7EFF86
00:EA3B   8   8   BEQ $00:EA42      ; Only a nonzero $FF86 counts down. It never prevents movement here.
00:EA3D   8   8   DEC A
00:EA3E   8   8   STA $7EFF86
00:EA42   8   8   LDA $AD           ; Raw high edge byte.
00:EA44   8   8   BIT #$04
00:EA46   8   8   BEQ $00:EA53      ; Down wins a simultaneous Up and Down edge.
00:EA48   8   8   LDA $7EFF80
00:EA4C   8   8   INC A
00:EA4D   8   8   STA $7EFF80       ; Increment the selection without touching repeat state on this route.
00:EA51   8   8   BRA $00:EA65
```

### 00:EA53

Fresh Up.

```asm
; Source    M   X   Instruction       Interpretation
00:EA53   8   8   BIT #$08
00:EA55   8   8   BEQ $00:EA62
00:EA57   8   8   LDA $7EFF80
00:EA5B   8   8   DEC A
00:EA5C   8   8   STA $7EFF80       ; Decrement and allow wrap to $FF.
00:EA60   8   8   BRA $00:EA65
```

### 00:EA62

No vertical edge, then normalize.

```asm
; Source    M   X   Instruction       Interpretation
00:EA62   8   8   JSR $ECAA         ; Only this path calls the repeat state machine.
00:EA65   8   8   LDA $7EFF80
00:EA69   8   8   BPL $00:EA73      ; A negative byte becomes row seven.
00:EA6B   8   8   LDA #$07
00:EA6D   8   8   STA $7EFF80
00:EA71   8   8   BRA $00:EA7D
```

### 00:EA73

Positive wrap and movement handling.

```asm
; Source    M   X   Instruction       Interpretation
00:EA73   8   8   CMP #$08
00:EA75   8   8   BCC $00:EA7D      ; Positive values eight or higher become zero.
00:EA77   8   8   LDA #$00
00:EA79   8   8   STA $7EFF80
00:EA7D   8   8   LDA $7EFF81
00:EA81   8   8   CMP $7EFF80
00:EA85   8   8   BEQ $00:EACB      ; No movement permits editing or exit.
00:EA87   8   8   JSR $ECFC         ; A changed row queues extra groups for certain destinations before replacing the two row labels.
00:EA8A   8   8   LDA $7EFF81
00:EA8E   8   8   TAX
00:EA8F   8   8   LDA $B662,X       ; Old unhighlighted label resource.
00:EA92   8   8   CPX #$06
00:EA94   8   8   BNE $00:EAA4      ; The mode row overrides the ordinary resource lookup.
00:EA96   8   8   LDA $7EFFCA
00:EA9A   8   8   CMP #$F7
00:EA9C   8   8   BEQ $00:EAA2
00:EA9E   8   8   LDA #$33
00:EAA0   8   8   BRA $00:EAA4
```

### 00:EAA2

Remove old emphasis and choose the new resource.

```asm
; Source    M   X   Instruction       Interpretation
00:EAA2   8   8   LDA #$31
00:EAA4   8   8   JSR $8691         ; Queue old request.
00:EAA7   8   8   LDA $7EFF80
00:EAAB   8   8   TAX
00:EAAC   8   8   LDA $B662,X
00:EAAF   8   8   INC A             ; Normally use base plus one for the selected row.
00:EAB0   8   8   CPX #$06
00:EAB2   8   8   BNE $00:EAC2      ; Row six instead selects by $7E:FFCA.
00:EAB4   8   8   LDA $7EFFCA
00:EAB8   8   8   CMP #$F7
00:EABA   8   8   BEQ $00:EAC0
00:EABC   8   8   LDA #$34
00:EABE   8   8   BRA $00:EAC2
```

### 00:EAC0

Finish movement.

```asm
; Source    M   X   Instruction       Interpretation
00:EAC0   8   8   LDA #$32
00:EAC2   8   8   JSR $8691         ; Submit the selected resource.
00:EAC5   8   8   JSR $8162         ; One last yield. No binding change, mode toggle or exit on this poll.
00:EAC8   8   8   JMP $EA2F
```

### 00:EACB

Stable row dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:EACB   8   8   LDA $7EFF80
00:EACF   8   8   ASL A
00:EAD0   8   8   TAX
00:EAD1   8   8   JMP ($EAD4,X)     ; Double a normalized row 0..7. The first six words are identical.
```

### 00:EB54

Existing binding conflict and the two previously open targets.

```asm
; Source    M   X   Instruction       Interpretation
00:EB54   8   8   PHX
00:EB55   8   8   LDA $7EFF80
00:EB59   8   8   TAX
00:EB5A   8   8   LDA $7EFFC0,X
00:EB5E   8   8   PLX
00:EB5F   8   8   STA $7EFFC0,X     ; The old selected mask moves to the highest-index matching row.
00:EB63   8   8   LDA $7EFF80
00:EB67   8   8   TAX
00:EB68   8   8   LDA $01
00:EB6A   8   8   STA $7EFFC0,X     ; Write the newly normalized one-bit candidate.
00:EB6E   8   8   JSR $EBE0         ; Also reached directly from $EB04 when there is nothing to change.
00:EB71   8   8   JSR $8162         ; One wait after every refresh.
00:EB74   8   8   JMP $EA2F
```

### 00:EB77

Row six, no horizontal edge.

```asm
; Source    M   X   Instruction       Interpretation
00:EB77   8   8   LDA $AD
00:EB79   8   8   AND #$03
00:EB7B   8   8   BNE $00:EB83      ; Any horizontal edge, including both together, selects a toggle. No action button is needed.
00:EB7D   8   8   JSR $8162
00:EB80   8   8   JMP $EA2F
```

### 00:EB83

Set first mode.

```asm
; Source    M   X   Instruction       Interpretation
00:EB83   8   8   LDA $7EFFCA
00:EB87   8   8   CMP #$F7
00:EB89   8   8   BEQ $00:EBA5      ; Only exactly $F7 takes the other branch.
00:EB8B   8   8   LDA #$32
00:EB8D   8   8   JSR $8691         ; Refresh the highlighted mode label with resource $32.
00:EB90   8   8   JSR $8567         ; Queue $F0 with the Y left by the label routine.
00:EB93   8   8   JSR $8162         ; First wait still sees the old setting.
00:EB96   8   8   LDA #$F7
00:EB98   8   8   STA $7EFFCA       ; Set $F7 before submitting it with Y zero.
00:EB9C   8   8   JSR $8579
00:EB9F   8   8   JSR $8162         ; Second wait precedes the next poll.
00:EBA2   8   8   JMP $EA2F
```

### 00:EBA5

Set second mode.

```asm
; Source    M   X   Instruction       Interpretation
00:EBA5   8   8   LDA #$34
00:EBA7   8   8   JSR $8691         ; Resource $34.
00:EBAA   8   8   JSR $8567         ; Same leading command.
00:EBAD   8   8   JSR $8162
00:EBB0   8   8   LDA #$F8
00:EBB2   8   8   STA $7EFFCA       ; Switch to $F8 only after the first wait.
00:EBB6   8   8   JSR $8579         ; Submit $F8 with Y zero.
00:EBB9   8   8   JSR $8162
00:EBBC   8   8   JMP $EA2F
```

### 00:EBBF

Row seven exit predicate and cleanup.

```asm
; Source    M   X   Instruction       Interpretation
00:EBBF   8   8   LDA $AD
00:EBC1   8   8   AND #$50          ; Raw Start or Y edge.
00:EBC3   8   8   BNE $00:EBCB
00:EBC5   8   8   LDA $AC
00:EBC7   8   8   AND #$80          ; Alternatively raw A.
00:EBC9   8   8   BEQ $00:EBDA
00:EBCB   8   8   LDY #$04
00:EBCD   8   8   JSR $8561         ; Queue $F6 with parameter four.
00:EBD0   8   8   LDA #$F1
00:EBD2   8   8   JSR $8579         ; Then $F1 with parameter zero.
00:EBD5   8   8   PLD               ; Restore the saved D.
00:EBD6   8   8   PLP               ; Restore the caller’s P before the tail jump. No independent entry here without those stack values.
```

### 00:EBD7

Exit to the existing fade.

```asm
; Source    M   X   Instruction       Interpretation
00:EBD7   8   8   JMP $8641         ; Widths shown for the normal byte caller. Fade uses the restored D.
```

### 00:EBDA

Stay on row seven.

```asm
; Source    M   X   Instruction       Interpretation
00:EBDA   8   8   JSR $8162         ; A single cooperative wait.
00:EBDD   8   8   JMP $EA2F
```

### 00:EBE0

Unrolled binding list.

```asm
; Source    M   X   Instruction       Interpretation
00:EBE0   8   8   REP #$20
00:EBE2  16   8   LDA #$0933        ; Start at tilemap word $0933.
00:EBE5  16   8   STA $10
00:EBE7  16   8   SEP #$20
00:EBE9   8   8   LDA $7EFFC0
00:EBED   8   8   JSR $EC41         ; Row zero, Shot.
00:EBF0   8   8   REP #$20
00:EBF2  16   8   LDA #$0953
00:EBF5  16   8   STA $10
00:EBF7  16   8   SEP #$20
00:EBF9   8   8   LDA $7EFFC1
00:EBFD   8   8   JSR $EC41         ; Row one, Jump.
00:EC00   8   8   REP #$20
00:EC02  16   8   LDA #$0973
00:EC05  16   8   STA $10
00:EC07  16   8   SEP #$20
00:EC09   8   8   LDA $7EFFC2
00:EC0D   8   8   JSR $EC41         ; Row two, Dash.
00:EC10   8   8   REP #$20
00:EC12  16   8   LDA #$0993
00:EC15  16   8   STA $10
00:EC17  16   8   SEP #$20
00:EC19   8   8   LDA $7EFFC3
00:EC1D   8   8   JSR $EC41         ; Row three, previous weapon.
00:EC20   8   8   REP #$20
00:EC22  16   8   LDA #$09B3
00:EC25  16   8   STA $10
00:EC27  16   8   SEP #$20
00:EC29   8   8   LDA $7EFFC4
00:EC2D   8   8   JSR $EC41         ; Row four, next weapon.
00:EC30   8   8   REP #$20
00:EC32  16   8   LDA #$09D3
00:EC35  16   8   STA $10
00:EC37  16   8   SEP #$20
00:EC39   8   8   LDA $7EFFC5
00:EC3D   8   8   JSR $EC41         ; Row five, Start at word $09D3.
00:EC40   8   8   RTS               ; M8/X8. For an initially empty queue B:A=$0960, X=$50, Y=6 times the last label index and N/Z/C/V clear. D and DBR unchanged.
```

### 00:EC41

Convert a mask to a six-word label packet.

```asm
; Source    M   X   Instruction       Interpretation
00:EC41   8   8   LDY #$00
00:EC43   8   8   ASL A             ; Test from the most significant bit by shifting it into carry.
00:EC44   8   8   BCS $00:EC4B
00:EC46   8   8   INY
00:EC47   8   8   CPY #$08
00:EC49   8   8   BCC $00:EC43      ; Eight misses use index eight. Composite masks display only the highest bit.
00:EC4B   8   8   TYA
00:EC4C   8   8   STA $00           ; Scratch receives the index 0..8.
00:EC4E   8   8   ASL A
00:EC4F   8   8   CLC
00:EC50   8   8   ADC $00
00:EC52   8   8   ASL A
00:EC53   8   8   TAY               ; Y=6 times the index.
00:EC54   8   8   LDX $A5           ; Use the byte transfer cursor.
00:EC56   8   8   LDA #$90
00:EC58   8   8   STA $0600,X       ; Queue marker $90.
00:EC5B   8   8   LDA $10
00:EC5D   8   8   STA $0601,X       ; Low and high destination address from $10.
00:EC60   8   8   LDA $11
00:EC62   8   8   STA $0602,X
00:EC65   8   8   LDA #$0C
00:EC67   8   8   STA $0603,X       ; Twelve bytes of data.
00:EC6A   8   8   LDA $B66A,Y       ; Six consecutive bytes from the reviewed bank-six record, each written at a two-byte stride.
00:EC6D   8   8   STA $0604,X
00:EC70   8   8   LDA $B66B,Y
00:EC73   8   8   STA $0606,X
00:EC76   8   8   LDA $B66C,Y
00:EC79   8   8   STA $0608,X
00:EC7C   8   8   LDA $B66D,Y
00:EC7F   8   8   STA $060A,X
00:EC82   8   8   LDA $B66E,Y
00:EC85   8   8   STA $060C,X
00:EC88   8   8   LDA $B66F,Y
00:EC8B   8   8   STA $060E,X
00:EC8E   8   8   LDA #$34
00:EC90   8   8   STA $0605,X       ; Attribute $34 in all six high bytes.
00:EC93   8   8   STA $0607,X
00:EC96   8   8   STA $0609,X
00:EC99   8   8   STA $060B,X
00:EC9C   8   8   STA $060D,X
00:EC9F   8   8   STA $060F,X
00:ECA2   8   8   LDA $A5
00:ECA4   8   8   CLC
00:ECA5   8   8   ADC #$10          ; The final ADC controls N/Z/C/V. No capacity check precedes wrap.
00:ECA7   8   8   STA $A5           ; Commit exactly sixteen bytes. X still points at this packet.
00:ECA9   8   8   RTS
```

### 00:ECAA

Held repeat directory.

```asm
; Source    M   X   Instruction       Interpretation
00:ECAA   8   8   LDA $7EFF84
00:ECAE   8   8   TAX
00:ECAF   8   8   JMP ($ECB2,X)     ; Index is already a byte offset. Ordinary writers use only zero or two.
```

### 00:ECB6

Repeat state zero.

```asm
; Source    M   X   Instruction       Interpretation
00:ECB6   8   8   LDA $A9
00:ECB8   8   8   AND #$0C
00:ECBA   8   8   BEQ $00:ECC8      ; Ignore a sample with no vertical direction.
00:ECBC   8   8   LDA #$02
00:ECBE   8   8   STA $7EFF84       ; Arm state two. No movement yet.
00:ECC2   8   8   LDA #$28
00:ECC4   8   8   STA $7EFF85       ; Forty further matching polls to the first repeat.
00:ECC8   8   8   RTS
```

### 00:ECC9

Repeat state two, release or change.

```asm
; Source    M   X   Instruction       Interpretation
00:ECC9   8   8   LDA $A9
00:ECCB   8   8   AND $AB           ; A matching vertical bit is required in both current and previous held samples.
00:ECCD   8   8   AND #$0C
00:ECCF   8   8   BNE $00:ECD8
00:ECD1   8   8   LDA #$00
00:ECD3   8   8   STA $7EFF84       ; On mismatch disarm while leaving the stale timer alone.
00:ECD7   8   8   RTS
```

### 00:ECD8

Matching held input.

```asm
; Source    M   X   Instruction       Interpretation
00:ECD8   8   8   LDA $7EFF85
00:ECDC   8   8   DEC A             ; Decrement before testing for zero.
00:ECDD   8   8   BNE $00:ECF7
00:ECDF   8   8   LDA $A9
00:ECE1   8   8   AND #$08
00:ECE3   8   8   BEQ $00:ECEC      ; At expiration Up wins when both directions are held. The fresh-edge path gives Down priority.
00:ECE5   8   8   LDA $7EFF80
00:ECE9   8   8   DEC A             ; Move toward the preceding row.
00:ECEA   8   8   BRA $00:ECF1
```

### 00:ECEC

Matching held Down and shared return.

```asm
; Source    M   X   Instruction       Interpretation
00:ECEC   8   8   LDA $7EFF80
00:ECF0   8   8   INC A
00:ECF1   8   8   STA $7EFF80       ; The caller normalizes after this store.
00:ECF5   8   8   LDA #$04          ; Reload four on movement.
00:ECF7   8   8   STA $7EFF85       ; Otherwise commit the decremented timer.
00:ECFB   8   8   RTS
```

### 00:ECFC

Additional label groups by destination.

```asm
; Source    M   X   Instruction       Interpretation
00:ECFC   8   8   LDA $7EFF80
00:ED00   8   8   CMP #$00
00:ED02   8   8   BEQ $00:ED11      ; Rows zero and five use the same two groups.
00:ED04   8   8   CMP #$05
00:ED06   8   8   BEQ $00:ED11
00:ED08   8   8   CMP #$06
00:ED0A   8   8   BEQ $00:ED1B
00:ED0C   8   8   CMP #$07
00:ED0E   8   8   BEQ $00:ED25
00:ED10   8   8   RTS               ; Rows one through four need no additional work.
```

### 00:ED11

Rows zero and five.

```asm
; Source    M   X   Instruction       Interpretation
00:ED11   8   8   LDA #$1A
00:ED13   8   8   JSR $ED2F         ; Groups $1A..1C and $1D..1F.
00:ED16   8   8   LDA #$1D
00:ED18   8   8   JMP $ED2F
```

### 00:ED1B

Row six.

```asm
; Source    M   X   Instruction       Interpretation
00:ED1B   8   8   LDA #$17
00:ED1D   8   8   JSR $ED2F         ; Groups $17..19 and $20..22.
00:ED20   8   8   LDA #$20
00:ED22   8   8   JMP $ED2F
```

### 00:ED25

Row seven.

```asm
; Source    M   X   Instruction       Interpretation
00:ED25   8   8   LDA #$17
00:ED27   8   8   JSR $ED2F         ; Groups $17..19 and $1D..1F.
00:ED2A   8   8   LDA #$1D
00:ED2C   8   8   JMP $ED2F
```

### 00:ED2F

Three requests in ascending order.

```asm
; Source    M   X   Instruction       Interpretation
00:ED2F   8   8   SEP #$30
00:ED31   8   8   LDX #$02
00:ED33   8   8   PHA               ; Keep both the ID and the counter on the stack.
00:ED34   8   8   PHX
00:ED35   8   8   JSR $8691
00:ED38   8   8   JSR $8162         ; One yield for each of the three IDs.
00:ED3B   8   8   PLX
00:ED3C   8   8   PLA
00:ED3D   8   8   INC A
00:ED3E   8   8   DEX
00:ED3F   8   8   BPL $00:ED33      ; Continue through counter zero.
00:ED41   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-shared-00e49e.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `tools/parity/test_x1_control_transfers.py`
- `docs/parity/native-code/x3/x3-shared-008b7c.md`
- `docs/parity/native-code/x3/x3-shared-0086f5.md`
- `docs/parity/native-code/x3/x3-shared-008824.md`
- `docs/parity/native-code/x3/x3-shared-008555.md`
- `docs/parity/native-code/x3/x3-shared-008641.md`
- `XSharp/Engine/GamepadSettings.cs`
- `XSharp/Engine/PauseSettings.cs`
- `XSharp/Engine/Input/GamepadLayout.cs`

## Open questions

- Regression. Check all 256 input masks against packet destinations, record selection and queue wrap. Traverse all eight destination rows with both mode values, both vertical priority cases, 40 and 4 repeats, a binding swap followed by the real gameplay mapper and the mode-command ring across two waits. Enter through the real prologue for the stack-dependent exit.
- GamepadSettings.GamepadActions has the same six actions in the same order. BindGamepadAction clears the selected action and overwrites a physical key in the console registry. The native editor moves the displaced mask into the conflicting row. PauseSettings.TryCaptureSettingsGamepadButton uses the managed binding call. Verify whether an original-options mode should swap or retain the existing settings UI semantics.
- The cross-title packet test verifies the same six addresses, lengths, held repeat seed and first reload at X2 $00:EC69/$ED33 and X3 $00:EBE0/$ECAA. Their label tables start at different offsets.
- The mode observation covers CPU queue ordering and values only. Hardware acknowledgments, exact visual timing, simultaneous controller sampling during the three-request groups and any external writer of $7E:FF86 are unverified.
