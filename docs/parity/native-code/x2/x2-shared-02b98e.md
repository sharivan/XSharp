# X2 — B61. Morgun body and weapon edges before tail publication

Entry $02:B98E at file $01398E, M8/X8 and DBR=$06. After the action changes position and possibly changes the animation, both player and weapon still see the shape selected from the incoming marker. The tail uses the new marker only after those tests. At stage 04 marker 76 the first eligible body is $C837. On the next visit the same left-facing actor presents $C805 for both collisions. These tests repeat the camera admission from both horizontal edges.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Morgun | +$0E | 1 | Prior contact eligibility after the pass clears bit seven. | `08:D758`, `08:D7A8` |
| Morgun | +$0F | 1 | Incoming marker for body and outgoing marker for tail. | `02:BC64`, `02:BC89` |
| Morgun | +$20 | 2 | Body or tail descriptor in bank six. | `02:BC80`, `02:BCA8` |
| Morgun | +$3B | 1 | Publication bit for the gas scanner. | `02:BC62`, `02:BC87` |
| Morgun | +$27 | 1 | HP with feedback in bit seven. | `08:D7A0`, `08:DB09`, `08:DB28`, `08:DB36` |
| Weapon indexed by X | +$30 | 1 | Reaction gate. | `08:D7B6`, `08:DB23` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `02:B987` | `62 BC` | `02` | `02:BC62` | `02:B986` | Select incoming body. |
| `02:B98F` | `52 D7 08` | encoded | `08:D752` | `02:B98E` | Player before weapon. |
| `02:B993` | `9A D7 08` | encoded | `08:D79A` | `02:B992` | Scan weapon pool. |
| `02:B99F` | `85 BC` | `02` | `02:BC85` | `02:B99E` | Publish only the surviving tail. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:C805` | `034805` | `08:D8D7`, `08:D8A5`, `08:D8B0` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `06:0000`, first byte index 51205. Body 0. Signed horizontal and vertical offsets and two radii. |
| `06:C80F` | `03480F` | `08:D8D7`, `08:D8A5`, `08:D8B0` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `06:0000`, first byte index 51215. Body 1. Signed horizontal and vertical offsets and two radii. |
| `06:C819` | `034819` | `08:D8D7`, `08:D8A5`, `08:D8B0` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `06:0000`, first byte index 51225. Body 2. Signed horizontal and vertical offsets and two radii. |
| `06:C823` | `034823` | `08:D8D7`, `08:D8A5`, `08:D8B0` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `06:0000`, first byte index 51235. Body 3. Signed horizontal and vertical offsets and two radii. |
| `06:C82D` | `03482D` | `08:D8D7`, `08:D8A5`, `08:D8B0` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `06:0000`, first byte index 51245. Body 4. Signed horizontal and vertical offsets and two radii. |
| `06:C837` | `034837` | `08:D8D7`, `08:D8A5`, `08:D8B0` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `06:0000`, first byte index 51255. Body 5. Signed horizontal and vertical offsets and two radii. |
| `06:C841` | `034841` | `08:D8D7`, `08:D8A5`, `08:D8B0` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `06:0000`, first byte index 51265. Body 6. Signed horizontal and vertical offsets and two radii. |
| `06:A153` | `032153` | `08:D8BD`, `08:D8A9`, `08:D8B4` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `06:0000`, first byte index 41299. Ordinary player center offsets and radii. |
| `06:B045` | `033045` | `08:D8BD`, `08:D8A9`, `08:D8B4` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `06:0000`, first byte index 45125. Dash control center offsets and radii. |
| `06:B5DA` | `0335DA` | `08:D8BD`, `08:D8A9`, `08:D8B4` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `06:0000`, first byte index 46554. Normal buster center offsets and radii. |
| `06:B5DE` | `0335DE` | `08:D8BD`, `08:D8A9`, `08:D8B4` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `06:0000`, first byte index 46558. Intermediate buster center offsets and radii. |
| `06:B68C` | `03368C` | `08:D8BD`, `08:D8A9`, `08:D8B4` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `06:0000`, first byte index 46732. Full buster center offsets and radii. |
| `06:F3AA` | `0373AA` | `08:DAB9` | 1 | 2 | 2 | 2 | Operand `06:F3A4`, first byte index 6. Row-three displacement. |
| `06:F4C8` | `0374C8` | `08:DAD4` | 2 | 1 | 1 | 2 | Operand `06:F3A4`, first byte index 292. Normal and intermediate responses. |
| `06:F4CB` | `0374CB` | `08:DAD4` | 1 | 1 | 1 | 1 | Operand `06:F3A4`, first byte index 295. Full-charge response. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 02:B982

Select before moving.

```asm
; Source    M   X   Instruction       Interpretation
02:B982   8   8   LDA $33
02:B984   8   8   TSB $11           ; The direction controls use actual stage 04 parameters.
02:B986   8   8   JSR $BC62         ; Marker nine on visit two selects $C837.
02:B989   8   8   LDX $02
02:B98B   8   8   JSR ($B9BC,X)     ; At the two vents, the action changes the marker to ten and moves by (-144,+504).
```

### 02:B98E

Resolve player and weapon, then publish the surviving tail.

```asm
; Source    M   X   Instruction       Interpretation
02:B98E   8   8   JSL $08D752       ; Still $C837 on visit two. The ordinary player at (+16,0) takes one.
02:B992   8   8   JSL $08D79A       ; Use the same pointer against the shot. At (+12,0) a normal buster reaches the body on two but misses on three.
02:B996   8   8   BEQ $02:B99E      ; No weapon response proceeds to the tail.
02:B998   8   8   BMI $02:B9AD      ; A fatal response suppresses publication.
02:B99A   8   8   LDA #$0E          ; The controlled survivor clears working bits one through three.
02:B99C   8   8   TRB $11
02:B99E   8   8   JSR $BC85         ; Use marker ten for the $C882 tail on visit two.
02:B9A1   8   8   JML $00D859       ; This submission provides the retained contact gate for the next visit.
```

### 02:B9AD

Weapon defeat route.

```asm
; Source    M   X   Instruction       Interpretation
02:B9AD   8   8   JSL $08E0F0       ; The negative branch keeps +$3B zero.
02:B9B1   8   8   LDA #$03
02:B9B3   8   8   JSL $08DFF5       ; A separate drop service follows the first request.
02:B9B7   8   8   LDA #$04
02:B9B9   8   8   STA $01           ; Phase four. The slot is still occupied this visit.
02:B9BB   8   8   RTL
```

### 02:BC05

Phase four dispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:BC05   8   8   JML $00DB5C       ; Free after weapon defeat.
```

### 02:BC62

Select a ten-byte body record.

```asm
; Source    M   X   Instruction       Interpretation
02:BC62   8   8   STZ $3B           ; Withdraw tail publication before selecting the body.
02:BC64   8   8   LDA $0F
02:BC66   8   8   AND #$0F
02:BC68   8   8   TAX
02:BC69   8   8   LDA $C7F7,X       ; The low marker nibble chooses a packed byte in bank six.
02:BC6C   8   8   AND #$0F          ; Seven distinct low values for controlled marker indexes zero through thirteen.
02:BC6E   8   8   STA $0000
02:BC71   8   8   ASL A
02:BC72   8   8   ASL A
02:BC73   8   8   CLC
02:BC74   8   8   ADC $0000
02:BC77   8   8   ASL A             ; Multiply the low value by ten.
02:BC78   8   8   REP #$21
02:BC7A  16   8   AND #$00FF
02:BC7D  16   8   ADC #$C805
02:BC80  16   8   STA $20           ; The contact calculation reads the first four bytes. Terrain uses an independent second part.
02:BC82  16   8   SEP #$20
02:BC84   8   8   RTS
```

### 02:BC85

Publish for the gas scan.

```asm
; Source    M   X   Instruction       Interpretation
02:BC85   8   8   LDA #$01
02:BC87   8   8   STA $3B           ; The scanner also tests this marker after winning ID $1F.
02:BC89   8   8   LDA $0F
02:BC8B   8   8   AND #$0F
02:BC8D   8   8   TAX
02:BC8E   8   8   LDA $C7F7,X       ; On 37 the new marker is two, so the high nibble is three.
02:BC91   8   8   AND #$F0
02:BC93   8   8   LSR A
02:BC94   8   8   LSR A
02:BC95   8   8   LSR A
02:BC96   8   8   LSR A
02:BC97   8   8   STA $0000
02:BC9A   8   8   ASL A
02:BC9B   8   8   ASL A
02:BC9C   8   8   CLC
02:BC9D   8   8   ADC $0000         ; Five times the high value.
02:BCA0   8   8   REP #$21
02:BCA2  16   8   AND #$00FF
02:BCA5  16   8   ADC #$C84B        ; Select $C85A on 37 and 38, even though the player sees different body shapes.
02:BCA8  16   8   STA $20
02:BCAA  16   8   SEP #$20
02:BCAC   8   8   RTS
```

### 08:D752

Admit the player before the shot.

```asm
; Source    M   X   Instruction       Interpretation
08:D752   8   8   REP #$10
08:D754   8  16   LDA $27
08:D756   8  16   BEQ $08:D7D0
08:D758   8  16   LDA $0E
08:D75A   8  16   BEQ $08:D795      ; Setup on zero and the first active visit on one cannot yet pass the gate.
08:D75C   8  16   LDA $1F1D
08:D75F   8  16   BNE $08:D795
08:D761   8  16   LDA $0A62
08:D764   8  16   BNE $08:D777
08:D766   8  16   LDA $0A60
08:D769   8  16   BNE $08:D777
08:D76B   8  16   LDX #$09D8
08:D76E   8  16   JSL $08D865       ; Compare integer origins and mirrored offsets.
08:D772   8  16   BCC $08:D795
08:D774   8  16   JMP $D963         ; The player response precedes the weapon scan even in a lethal case.
```

### 08:D963

Ordinary unarmored player.

```asm
; Source    M   X   Instruction       Interpretation
08:D963   8  16   LDA $26           ; Actor damage one.
08:D965   8  16   BEQ $08:D95E
08:D967   8  16   BMI $08:D95E
08:D969   8  16   INC $0A08
08:D96C   8  16   INC $0A62         ; Prevent another immediate hurt request.
08:D96F   8  16   LDA #$8E
08:D971   8  16   STA $0A7B         ; Set request $8E.
08:D974   8  16   LDA #$80
08:D976   8  16   TRB $0A7D
08:D979   8  16   LDA $26
08:D97B   8  16   STA $0000
08:D97E   8  16   STZ $0001
08:D981   8  16   LDA $1FD0
08:D984   8  16   BIT #$04
08:D986   8  16   BEQ $08:D9CF      ; Armor absent in these controls.
08:D988   8  16   REP #$20
08:D98A  16  16   TDC
08:D98B  16  16   CMP #$1318
08:D98E  16  16   BCC $08:D9CA
```

### 08:D79A

Find the first enabled overlapping weapon.

```asm
; Source    M   X   Instruction       Interpretation
08:D79A   8   8   REP #$50
08:D79C   8  16   LDA $27
08:D79E   8  16   AND #$7F
08:D7A0   8  16   STA $27           ; Remove the prior feedback flag before the health test.
08:D7A2   8  16   BEQ $08:D7D0
08:D7A4   8  16   LDA $30
08:D7A6   8  16   BNE $08:D7D0      ; The +$30 control suppresses the scan.
08:D7A8   8  16   LDA $0E
08:D7AA   8  16   BEQ $08:D7D0      ; Prior submission is required for both contacts.
08:D7AC   8  16   LDX #$10D8        ; The first ordinary shot is at $10D8.
08:D7AF   8  16   SEP #$20
08:D7B1   8  16   LDA $0000,X
08:D7B4   8  16   BEQ $08:D7C4
08:D7B6   8  16   LDA $0030,X
08:D7B9   8  16   BNE $08:D7C4      ; An inhibited first slot allows the ninth to win.
08:D7BB   8  16   JSL $08D865
08:D7BF   8  16   BCC $08:D7C4
08:D7C1   8  16   JMP $DA9B         ; Transfer with X still at the selected weapon.
```

### 08:D7C4

Continue at the next 64-byte record.

```asm
; Source    M   X   Instruction       Interpretation
08:D7C4   8  16   REP #$21
08:D7C6  16  16   TXA
08:D7C7  16  16   ADC #$0040
08:D7CA  16  16   TAX
08:D7CB  16  16   CMP #$1318        ; $12D8 is the last candidate before the projectile pool.
08:D7CE  16  16   BCC $08:D7AF
```

### 08:D7D0

No weapon response.

```asm
; Source    M   X   Instruction       Interpretation
08:D7D0  16  16   SEP #$30
08:D7D2   8   8   LDA #$00          ; Result zero permits publication.
08:D7D4   8   8   RTL
```

### 08:D8A5

Sum both radii with X and Y holding bank-six offsets.

```asm
; Source    M   X   Instruction       Interpretation
08:D8A5   8  16   LDA $0002,X       ; Seven distinct body records, selected from fourteen packed rows.
08:D8A8   8  16   CLC
08:D8A9   8  16   ADC $0002,Y       ; Player radius six or an independently published shot.
08:D8AC   8  16   STA $00
08:D8AE   8  16   STZ $01
08:D8B0   8  16   LDA $0003,X       ; The $C805 body contributes eleven vertically.
08:D8B3   8  16   CLC
08:D8B4   8  16   ADC $0003,Y       ; The player contributes fourteen normally and eight in the dash control.
08:D8B7   8  16   STA $02
08:D8B9   8  16   STZ $03
```

### 08:D8BB

Apply horizontal orientation to the other record.

```asm
; Source    M   X   Instruction       Interpretation
08:D8BB   8  16   REP #$21
08:D8BD  16  16   LDA $0000,Y       ; The full-charge test uses horizontal magnitude nine.
08:D8C0  16  16   AND #$00FF
08:D8C3  16  16   BIT #$0080
08:D8C6  16  16   BEQ $08:D8CB
08:D8C8  16  16   ORA #$FF00
08:D8CB  16  16   BIT $07
08:D8CD  16  16   BVC $08:D8D3      ; A right-moving full shot uses -9 and a left-moving one uses +9.
08:D8CF  16  16   EOR #$FFFF
08:D8D2  16  16   INC A
08:D8D3  16  16   STA $0A
08:D8D5  16  16   STZ $10
```

### 08:D8D7

Sign-extend the horizontal body displacement.

```asm
; Source    M   X   Instruction       Interpretation
08:D8D7  16  16   LDA $0000,X       ; The signed X and Y pair starts at the body offset.
08:D8DA  16  16   AND #$00FF
08:D8DD  16  16   BIT #$0080
08:D8E0  16  16   BEQ $08:D8E5
08:D8E2  16  16   ORA #$FF00
08:D8E5  16  16   BIT $08
08:D8E7  16  16   BVC $08:D8ED      ; At $C805 the first displacement is -6 facing left and +6 facing right.
08:D8E9  16  16   EOR #$FFFF
08:D8EC  16  16   INC A
```

### 08:D925

Read vertical displacement after horizontal success.

```asm
; Source    M   X   Instruction       Interpretation
08:D925  16  16   LDA $0001,X       ; The $C805 center is two down, $C80F is two up.
08:D928  16  16   AND #$00FF
08:D92B  16  16   BIT #$0080
08:D92E  16  16   BEQ $08:D933
08:D930  16  16   ORA #$FF00
08:D933  16  16   CLC
```

### 08:DAB2

Use the receiver row and the unscaled weapon column.

```asm
; Source    M   X   Instruction       Interpretation
08:DAB2  16  16   LDA $28           ; Row three on Morgun.
08:DAB4  16  16   AND #$00FF
08:DAB7  16  16   ASL A
08:DAB8  16  16   TAY
08:DAB9  16  16   LDA $F3A4,Y       ; Index six selects displacement $0124.
08:DABC  16  16   CLC
08:DABD  16  16   ADC $0000         ; Add columns zero, one or three.
08:DAC0  16  16   TAY
08:DAC1  16  16   SEP #$20
08:DAC3   8  16   STZ $0005
08:DAC6   8  16   LDA $0000
08:DAC9   8  16   STA $1F2F
08:DACC   8  16   LDA #$01
08:DACE   8  16   STA $0004
08:DAD1   8  16   LDA #$00
08:DAD3   8  16   XBA
08:DAD4   8  16   LDA $F3A4,Y       ; Byte results three, five and eight.
08:DAD7   8  16   BPL $08:DAE7
```

### 08:DAFD

Subtract and handle a survivor.

```asm
; Source    M   X   Instruction       Interpretation
08:DAFD   8  16   LDA $27
08:DAFF   8  16   AND #$7F
08:DB01   8  16   SEC
08:DB02   8  16   SBC $F3A4,Y       ; Normal buster uses the same $0124 cell.
08:DB05   8  16   BMI $08:DB28      ; One minus three takes the negative branch.
08:DB07   8  16   BEQ $08:DB28      ; Controlled three minus three takes the equality branch.
08:DB09   8  16   STA $27           ; Controlled four minus three leaves one.
08:DB0B   8  16   LDA #$20
08:DB0D   8  16   JSL $00851E
08:DB11   8  16   LDA #$08
08:DB13   8  16   STA $0001,X       ; The surviving path writes phase eight to the shot.
08:DB16   8  16   STZ $0002,X
08:DB19   8  16   STZ $0003,X
08:DB1C   8  16   LDA $000A,X
08:DB1F   8  16   CMP #$0F
08:DB21   8  16   BEQ $08:DB34
08:DB23   8  16   INC $0030,X
08:DB26   8  16   BRA $08:DB34
```

### 08:DB28

Clamp a lethal result and set numeric feedback.

```asm
; Source    M   X   Instruction       Interpretation
08:DB28   8  16   STZ $27
08:DB2A   8  16   LDA #$FF
08:DB2C   8  16   STA $0004         ; Primary result $FF.
08:DB2F   8  16   LDA #$06
08:DB31   8  16   STA $0001,X       ; Shot phase six.
08:DB34   8  16   LDA #$80
08:DB36   8  16   TSB $27           ; Raw HP $80 on defeat and $81 in the survivor control.
```

## Sources

- `tools/parity/native_notes/x2-shared-02b982.json`
- `docs/parity/native-morgun/README.md`
- `docs/parity/native-code/x2/x2-actor-morgun.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `docs/parity/native-code/x2/x2-boss-damage.md`
- `XSharp.Enemies.X2/Enemies/Functional/Morgun.cs`
- `XSharp.Enemies.Common/ContentEnemy.cs`
- `XSharp/Engine/Entities/Entity.cs`
- `tools/parity/test_x2_morgun_path.py`
- `tools/parity/test_x2_morgun_contacts.py`
- `tools/parity/test_x2_beetron_contacts.py`

## Open questions

- The normal player at (+16,0) relative to the post-move origin loses one HP on visit two, stays safe on three and 37, then loses one on 38. A normal buster at (+12,0) independently gives the same hit, miss, miss, hit sequence. The two candidates use separate repetitions of each contact. In XSharp 999a448e ContentEnemy.cs:92-100 both ordinary boxes come from Definition.Hitbox. Morgun.cs:301-315 selects a changing tail for gas. A fixed box at one facing cannot match both body edges. Check active-frame and player gates separately in the engine.
- On 37, the incoming $41 selects $C805 for collision, even as the action sets frame 21 and marker two. The ordinary player interval is X -22 through 10 and Y -22 through 28. The dash descriptor shortens Y to -22 through 16. At the previous tail center (-32,+13), neither the player nor a normal buster hits the body. A surviving actor publishes $C85A for the later pipe scan.
- A simultaneous normal buster and player contact on visit two reduces player HP 16 to 15 before the weapon result kills the one-HP actor. The negative result leaves +$3B zero, retains the body descriptor and selects phase four. The next actor dispatch releases the slot. At controlled HP four the same bullet leaves one, sets the feedback bit and permits tail publication. The normal, intermediate and full weapon responses are three, five and eight.
- All fourteen selector inputs and all seven body shapes have controlled edge probes on a left- and a right-facing placement. The wall case uses the ordinary marker sequence. Shot positions are controlled after the original weapon setup. These controls measure CPU contacts, without claiming the selected shot timing, charge or player position occurs in a continuous input trace.
