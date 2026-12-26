# X3 — Bit and Byte from weapon overlap through dialogue, destruction or retreat

$05:A9CB (headerless file offset $02A9CB). The global clock controls the retreat and reuses the step byte as a final countdown. test_x3_officer_defeat continues the actor reviews with execution on stage one, including two real floor contacts and an airborne Bit case. Both officers test weapons before player contact. The attack, image and defeat order differ. Both outcome paths release the room without incrementing $1F36. t=0 means the lethal weapon overlap. Entry uses the primary body D=$0D18, DBR=$06 and M8/X8 in binary mode. Timer units below are admitted CPU visits. The fixture controls the clock phase, window and task admissions, pending player requests, weapon box and HP.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Officer D | +$08 | 2 | Integer Y. Upper and lower positions alternate from the saved word. | `05:A9B9`, `05:A9E6`, `05:A9EF` |
| Officer D | +$11 | 1 | Orientation bit six. Equal integer X sets the bit. | `02:E14E`, `02:E154`, `07:9349`, `3C:C8AB` |
| Officer D | +$1C | 2 | Vertical velocity cleared by the lethal Bit hit. A retreat replaces this with the position anchor. | `07:9160`, `07:9162`, `05:A9BB`, `05:A9E4`, `05:A9EA` |
| Officer D | +$2F | 1 | Airborne latch in Bit. Excludes weapon column $12 and delays the grounded timer until the visit after floor contact. | `04:CB9C`, `07:9325`, `07:92E2` |
| Byte body D | +$36 | 1 | Contact latch. Its previous value survives the nonzero weapon return. | `3C:C64F`, `3C:C657`, `3C:C649` |
| Officer D | +$39 | 1 | Wait, then retreat step or destruction delay. Selector ten decrements this same byte on both paths. | `07:9357`, `3C:C896`, `05:A9C1`, `05:A9D2`, `07:93BF`, `3C:C941`, `07:93C2`, `3C:C944` |
| Officer D | +$3A | 1 | Byte displacement into the appropriate six-word table. | `07:9303`, `07:9308`, `3C:C872`, `3C:C877`, `05:A9C5`, `05:A9FE` |
| Officer D | +$3B | 2 | Retreat amplitude. Incremented only with the odd global clock. | `05:A9B7`, `05:A9DF`, `05:A9E1`, `05:A9ED` |
| Officer D | +$3D | 1 | Column classifier result. Zero selects destruction and one selects retreat. | `07:914D`, `3C:C66F`, `07:92FF`, `3C:C86E` |
| Low WRAM | $09CC | 1 | Global gameplay clock. The fixture uses $09CC=t from the hit, then explores all eight phases at the retreat entry. | `05:A9CB`, `05:A9CE`, `05:A9D4` |
| Low WRAM | $1F1F | 2 | HUD owner. At the airborne landing it is still $0D18. | `07:933A`, `07:933D`, `3C:C89C`, `3C:C89F` |
| Low WRAM | $1F2F | 1 | Column published after an eligible shot overlaps. Classifiers are also tested independently for every byte. | `04:CF03`, `07:914D`, `3C:C66F` |
| Low WRAM | $1F3F | 1 | Dialogue busy sign. It can remain set even with no available effect slot. | `07:9385`, `3C:C8EB` |
| Low WRAM | $1FD8 | 1 | Bit ORs $03 or $01. Byte ORs $0C or $04. The tested values begin at zero. | `07:939B`, `07:93F2`, `3C:C91E`, `3C:C974` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:930D` | `25 93` | `07` | `07:9325` | `07:930A` | Initialize. |
| `07:930F` | `5F 93` | `07` | `07:935F` | `07:930A` | Request message. |
| `07:9311` | `85 93` | `07` | `07:9385` | `07:930A` | Observe close. |
| `07:9313` | `90 93` | `07` | `07:9390` | `07:930A` | Commit outcome. |
| `07:9315` | `A8 93` | `07` | `07:93A8` | `07:930A` | Execute outcome. |
| `07:9317` | `C2 93` | `07` | `07:93C2` | `07:930A` | Delay and release. |
| `07:9319` | `25 93` | `07` | `07:9325` | `07:9305` | Initialize. |
| `07:931B` | `72 93` | `07` | `07:9372` | `07:9305` | Request message. |
| `07:931D` | `85 93` | `07` | `07:9385` | `07:9305` | Observe close. |
| `07:931F` | `F0 93` | `07` | `07:93F0` | `07:9305` | Commit outcome. |
| `07:9321` | `F9 93` | `07` | `07:93F9` | `07:9305` | Execute outcome. |
| `07:9323` | `C2 93` | `07` | `07:93C2` | `07:9305` | Delay and release. |
| `3C:C87C` | `94 C8` | `3C` | `3C:C894` | `3C:C879` | Initialize. |
| `3C:C87E` | `BD C8` | `3C` | `3C:C8BD` | `3C:C879` | Request message. |
| `3C:C880` | `EB C8` | `3C` | `3C:C8EB` | `3C:C879` | Observe close. |
| `3C:C882` | `13 C9` | `3C` | `3C:C913` | `3C:C879` | Commit outcome. |
| `3C:C884` | `2B C9` | `3C` | `3C:C92B` | `3C:C879` | Execute outcome. |
| `3C:C886` | `44 C9` | `3C` | `3C:C944` | `3C:C879` | Delay and release. |
| `3C:C888` | `94 C8` | `3C` | `3C:C894` | `3C:C874` | Initialize. |
| `3C:C88A` | `D3 C8` | `3C` | `3C:C8D3` | `3C:C874` | Request message. |
| `3C:C88C` | `EB C8` | `3C` | `3C:C8EB` | `3C:C874` | Observe close. |
| `3C:C88E` | `72 C9` | `3C` | `3C:C972` | `3C:C874` | Commit outcome. |
| `3C:C890` | `7B C9` | `3C` | `3C:C97B` | `3C:C874` | Execute outcome. |
| `3C:C892` | `44 C9` | `3C` | `3C:C944` | `3C:C874` | Delay and release. |
| `07:908A` | `F7 C0 04` | encoded | `04:C0F7` | `07:9089` | Admission floor check. |
| `07:909A` | `4A B9 04` | encoded | `04:B94A` | `07:9099` | Extra script tick. |
| `3C:C595` | `F7 C0 04` | encoded | `04:C0F7` | `3C:C594` | Admission floor check. |
| `3C:C5A5` | `67 B9 04` | encoded | `04:B967` | `3C:C5A4` | Initialize the neutral script. |
| `07:91CF` | `67 B9 04` | encoded | `04:B967` | `07:91CE` | Initial Bit throw. |
| `3C:C6F6` | `67 B9 04` | encoded | `04:B967` | `3C:C6F5` | Initial Byte throw. |
| `07:9124` | `36 D6 02` | encoded | `02:D636` | `07:9123` | Submit Bit before the weapon. |
| `07:9128` | `74 CB 04` | encoded | `04:CB74` | `07:9127` | Scan weapons. |
| `07:9134` | `31 CB 04` | encoded | `04:CB31` | `07:9133` | Player contact only after a miss. |
| `07:914E` | `87 91` | `07` | `07:9187` | `07:914D` | Classify the column. |
| `07:9169` | `CA D1 04` | encoded | `04:D1CA` | `07:9168` | Hold player control. |
| `07:9184` | `4A B9 04` | encoded | `04:B94A` | `07:9183` | Tick on lethal and ordinary returns. |
| `3C:C644` | `74 CB 04` | encoded | `04:CB74` | `3C:C643` | Scan weapons. |
| `3C:C652` | `31 CB 04` | encoded | `04:CB31` | `3C:C651` | Test player contact. |
| `3C:C670` | `AB C6` | `3C` | `3C:C6AB` | `3C:C66F` | Classify the column. |
| `3C:C689` | `67 B9 04` | encoded | `04:B967` | `3C:C688` | Select zero. |
| `3C:C6A0` | `36 D6 02` | encoded | `02:D636` | `3C:C69F` | Post the Byte pointer. |
| `07:92D1` | `F8 D6 02` | encoded | `02:D6F8` | `07:92D0` | Falling acceleration. |
| `07:92D5` | `F7 C0 04` | encoded | `04:C0F7` | `07:92D4` | Combat floor check. |
| `07:92E7` | `67 B9 04` | encoded | `04:B967` | `07:92E6` | Initialize six. |
| `07:932A` | `D0 92` | `07` | `07:92D0` | `07:9329` | Use the combat fall. |
| `07:9337` | `67 B9 04` | encoded | `04:B967` | `07:9336` | Grounded neutral script. |
| `07:9346` | `3F E1 02` | encoded | `02:E13F` | `07:9345` | Set orientation. |
| `07:936D` | `B1 FC 02` | encoded | `02:FCB1` | `07:936C` | Destruction message. |
| `07:9380` | `B1 FC 02` | encoded | `02:FCB1` | `07:937F` | Retreat message. |
| `07:93B1` | `C9 E1 3F` | encoded | `3F:E1C9` | `07:93B0` | Destruction service. |
| `07:93CF` | `4A 80 01` | encoded | `01:804A` | `07:93CE` | Room palette request. |
| `07:93E7` | `EF D1 04` | encoded | `04:D1EF` | `07:93E6` | Return player control. |
| `07:93ED` | `28 D9 02` | encoded | `02:D928` | `07:93EC` | Release the record. |
| `07:93F6` | `B2 A9 05` | encoded | `05:A9B2` | `07:93F5` | Initialize retreat. |
| `07:93FA` | `CB A9 05` | encoded | `05:A9CB` | `07:93F9` | Advance retreat. |
| `3C:C8A8` | `3F E1 02` | encoded | `02:E13F` | `3C:C8A7` | Set orientation. |
| `3C:C8CE` | `B1 FC 02` | encoded | `02:FCB1` | `3C:C8CD` | Destruction message. |
| `3C:C8E6` | `B1 FC 02` | encoded | `02:FCB1` | `3C:C8E5` | Retreat message. |
| `3C:C904` | `4B E2 02` | encoded | `02:E24B` | `3C:C903` | Observe text status. |
| `3C:C934` | `C9 E1 3F` | encoded | `3F:E1C9` | `3C:C933` | Destruction service. |
| `3C:C951` | `4A 80 01` | encoded | `01:804A` | `3C:C950` | Room palette request. |
| `3C:C961` | `EF D1 04` | encoded | `04:D1EF` | `3C:C960` | Return player control. |
| `3C:C96F` | `28 D9 02` | encoded | `02:D928` | `3C:C96E` | Release the record. |
| `3C:C978` | `B2 A9 05` | encoded | `05:A9B2` | `3C:C977` | Initialize retreat. |
| `3C:C97C` | `CB A9 05` | encoded | `05:A9CB` | `3C:C97B` | Advance retreat. |
| `05:A9C8` | `36 D6 02` | encoded | `02:D636` | `05:A9C7` | Submit the anchor position. |
| `05:AA03` | `36 D6 02` | encoded | `02:D636` | `05:AA02` | Submit after the movement. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:9089

Bit initial floor contact.

```asm
; Source    M   X   Instruction       Interpretation
07:9089   8   8   JSL $04C0F7
07:908D   8   8   LDA $2B
07:908F   8   8   BIT #$04
07:9091   8   8   BEQ $07:909D
07:9093   8   8   LDA #$04          ; Landing visit 64 from the supplied resource release.
07:9095   8   8   STA $03
07:9097   8   8   LDA #$06
07:9099   8   8   JSL $04B94A       ; A=6 here ticks the current script at $04:B94A. The outer return ticks it again.
07:909D   8   8   RTS
```

### 07:90AD

Bit after the landing marker.

```asm
; Source    M   X   Instruction       Interpretation
07:90AD   8   8   LDA $39
07:90AF   8   8   BEQ $07:90B4      ; Zero is checked before decrementing. At visit 95 the timer reaches zero.
07:90B1   8   8   DEC $39
07:90B3   8   8   RTS
```

### 07:90B4

Bit repeat route.

```asm
; Source    M   X   Instruction       Interpretation
07:90B4   8   8   LDA $1FB2
07:90B7   8   8   BIT #$04          ; The fixture sets repeat bit two. The 120 countdown starts on visit 96.
07:90B9   8   8   BEQ $07:90C4
07:90BB   8   8   LDA #$0A
07:90BD   8   8   STA $03
07:90BF   8   8   LDA #$78
07:90C1   8   8   STA $39
07:90C3   8   8   RTS
```

### 3C:C594

Byte initial floor contact.

```asm
; Source    M   X   Instruction       Interpretation
3C:C594   8   8   JSL $04C0F7       ; Visit 57 selects script zero. The outer return ticks it once.
3C:C598   8   8   LDA $2B
3C:C59A   8   8   BIT #$04
3C:C59C   8   8   BEQ $3C:C5A8
3C:C59E   8   8   LDA #$04
3C:C5A0   8   8   STA $03
3C:C5A2   8   8   LDA #$00
3C:C5A4   8   8   JSL $04B967
3C:C5A8   8   8   RTS
```

### 3C:C5B8

Byte landing delay.

```asm
; Source    M   X   Instruction       Interpretation
3C:C5B8   8   8   LDA $39           ; Test before decrement.
3C:C5BA   8   8   BEQ $3C:C5BF
3C:C5BC   8   8   DEC $39
3C:C5BE   8   8   RTS
```

### 3C:C5BF

Byte after the landing marker.

```asm
; Source    M   X   Instruction       Interpretation
3C:C5BF   8   8   LDA $1FB2         ; Repeat bit three selects the long wait on visit 89, again one visit after the decrement to zero.
3C:C5C2   8   8   BIT #$08
3C:C5C4   8   8   BEQ $3C:C5CF
3C:C5C6   8   8   LDA #$78
3C:C5C8   8   8   STA $39
3C:C5CA   8   8   LDA #$0A
3C:C5CC   8   8   STA $03
3C:C5CE   8   8   RTS
```

### 07:91C0

Bit first throw entry.

```asm
; Source    M   X   Instruction       Interpretation
07:91C0   8   8   JSL $02E13F       ; Install script two before submitting the pointer on the first combat visit.
07:91C4   8   8   LDA #$02
07:91C6   8   8   STA $03
07:91C8   8   8   STZ $3D
07:91CA   8   8   STZ $3A
07:91CC   8   8   LDA #$02
07:91CE   8   8   JSL $04B967
```

### 3C:C6ED

Byte first throw entry.

```asm
; Source    M   X   Instruction       Interpretation
3C:C6ED   8   8   LDA #$02          ; Install $0E. Lethal damage can overwrite the image later in this same visit.
3C:C6EF   8   8   STA $03
3C:C6F1   8   8   STZ $3D
3C:C6F3   8   8   LDA #$0E
3C:C6F5   8   8   JSL $04B967
3C:C6F9   8   8   RTS
```

### 07:9123

Bit submission then contact tests.

```asm
; Source    M   X   Instruction       Interpretation
07:9123   8   8   JSL $02D636       ; Append the body to $0800. The later queue reader follows this same pointer.
07:9127   8   8   JSL $04CB74
07:912B   8   8   BMI $07:914D      ; N=1 on destruction or retreat. A positive hit skips player contact too.
07:912D   8   8   BNE $07:9139
07:912F   8   8   LDA $27
07:9131   8   8   BEQ $07:914D
07:9133   8   8   JSL $04CB31       ; Without a shot the supplied overlap costs one player HP.
07:9137   8   8   BRA $07:9174
```

### 07:914D

Bit after the lethal scan.

```asm
; Source    M   X   Instruction       Interpretation
07:914D   8   8   JSR $9187         ; The selected damage column was published by $04:CF03.
07:9150   8   8   LDA #$04
07:9152   8   8   STA $01
07:9154   8   8   STZ $02
07:9156   8   8   STZ $03
07:9158   8   8   STZ $3A
07:915A   8   8   STZ $34
07:915C   8   8   STZ $1A           ; Zero both velocities. Airborne latch and acceleration remain intact.
07:915E   8   8   STZ $1B
07:9160   8   8   STZ $1C
07:9162   8   8   STZ $1D
07:9164   8   8   LDA $38
07:9166   8   8   TSB $11
07:9168   8   8   JSL $04D1CA       ; Issue the player hold.
07:916C   8   8   LDY #$01
07:916E   8   8   LDA #$F6
07:9170   8   8   JSL $00856D
07:9174   8   8   LDA $01
07:9176   8   8   STA $1F54
07:9179   8   8   LDA $02
07:917B   8   8   STA $1F55
07:917E   8   8   LDA $03
07:9180   8   8   STA $1F56
07:9183   8   8   JML $04B94A       ; Only tick here. The supplied grounded hit ends with timer seven and marker zero.
```

### 3C:C643

Byte contact checks before submission.

```asm
; Source    M   X   Instruction       Interpretation
3C:C643   8   8   JSL $04CB74
3C:C647   8   8   BMI $3C:C66F      ; Any nonzero result bypasses the contact-latch refresh below.
3C:C649   8   8   BNE $3C:C65B
3C:C64B   8   8   LDA $27
3C:C64D   8   8   BEQ $3C:C66F
3C:C64F   8   8   STZ $36           ; In the no-shot control this ultimately replaces the supplied $7A with one.
3C:C651   8   8   JSL $04CB31
3C:C655   8   8   BEQ $3C:C690
3C:C657   8   8   INC $36
3C:C659   8   8   BRA $3C:C690
```

### 3C:C66F

Byte after lethal damage.

```asm
; Source    M   X   Instruction       Interpretation
3C:C66F   8   8   JSR $C6AB         ; Classify the column and clear both progress bytes.
3C:C672   8   8   LDA #$04
3C:C674   8   8   STA $01
3C:C676   8   8   STZ $02
3C:C678   8   8   STZ $03
3C:C67A   8   8   STZ $3A
3C:C67C   8   8   STZ $34
3C:C67E   8   8   LDY #$01
3C:C680   8   8   LDA #$F6
3C:C682   8   8   JSL $00856D
3C:C686   8   8   LDA #$00
3C:C688   8   8   JSL $04B967       ; Install script zero after the hit.
3C:C68C   8   8   JSL $04D1CA
3C:C690   8   8   LDA $01
3C:C692   8   8   STA $1F54
3C:C695   8   8   LDA $02
3C:C697   8   8   STA $1F55
3C:C69A   8   8   LDA $03
3C:C69C   8   8   STA $1F56
3C:C69F   8   8   JSL $02D636       ; Only now enqueue. After the tick and transfer request the first image still has index zero.
3C:C6A3   8   8   JSL $04B94A
3C:C6A7   8   8   JML $04BCA2
```

### 04:CB95

Weapon ID $12 exception, X=$10D8.

```asm
; Source    M   X   Instruction       Interpretation
04:CB95   8  16   LDA $000A,X       ; When +$2F is nonzero this shot is skipped before overlap. The same supplied box can destroy a grounded Bit.
04:CB98   8  16   CMP #$12
04:CB9A   8  16   BNE $04:CBA2
04:CB9C   8  16   LDA $2F
04:CB9E   8  16   BNE $04:CBB3
04:CBA0   8  16   BRA $04:CBAA
```

### 04:CF00

Ordinary damage lookup.

```asm
; Source    M   X   Instruction       Interpretation
04:CF00   8  16   LDA $0000
04:CF03   8  16   STA $1F2F         ; Publish the low byte of the chosen weapon column.
04:CF06   8  16   LDA #$01
04:CF08   8  16   STA $0004
04:CF0B   8  16   LDA #$00
04:CF0D   8  16   XBA
04:CF0E   8  16   LDA $E4A5,Y       ; Y already incorporates the receiver displacement. The tests supply rows $1A and $1B from the actual officer setup.
04:CF11   8  16   BPL $04:CF22
```

### 02:E13F

Facing test on integer X.

```asm
; Source    M   X   Instruction       Interpretation
02:E13F   8   8   PHP               ; BPL applies to the word subtraction. Equal X takes the set-bit side.
02:E140   8   8   REP #$20
02:E142  16   8   LDA $09DD
02:E145  16   8   SEC
02:E146  16   8   SBC $05
02:E148  16   8   SEP #$20
02:E14A   8   8   BPL $02:E152
02:E14C   8   8   LDA #$40
02:E14E   8   8   TRB $11
02:E150   8   8   BRA $02:E156
```

### 02:E152

Facing right.

```asm
; Source    M   X   Instruction       Interpretation
02:E152   8   8   LDA #$40          ; Set bit six then restore the caller flags.
02:E154   8   8   TSB $11
02:E156   8   8   PLP
```

### 07:92D0

Bit airborne landing.

```asm
; Source    M   X   Instruction       Interpretation
07:92D0   8   8   JSL $02D6F8       ; Integrate the retained acceleration before the floor test.
07:92D4   8   8   JSL $04C0F7
07:92D8   8   8   LDA $2B
07:92DA   8   8   BIT #$04
07:92DC   8   8   BEQ $07:92EA
07:92DE   8   8   LDA #$08
07:92E0   8   8   STA $03
07:92E2   8   8   STZ $2F           ; On the supplied jump this clears the latch on t=21.
07:92E4   8   8   LDA #$06
07:92E6   8   8   JSL $04B967       ; Unlike initial landing this really installs selector six.
07:92EA   8   8   RTS
```

### 07:92FF

Bit retreat selection.

```asm
; Source    M   X   Instruction       Interpretation
07:92FF   8   8   LDA $3D           ; Nonzero +$3D selects the second table.
07:9301   8   8   BEQ $07:9308
07:9303   8   8   LDX $3A
07:9305   8   8   JMP ($9319,X)
```

### 07:9308

Bit destruction selection.

```asm
; Source    M   X   Instruction       Interpretation
07:9308   8   8   LDX $3A           ; Use the first six words.
07:930A   8   8   JMP ($930D,X)
```

### 07:9325

Airborne defeat.

```asm
; Source    M   X   Instruction       Interpretation
07:9325   8   8   LDA $2F           ; Even on the landing visit this tail submits and ticks. The grounded entry waits one more visit.
07:9327   8   8   BEQ $07:9334
07:9329   8   8   JSR $92D0
07:932C   8   8   JSL $02D636
07:9330   8   8   JML $04B94A
```

### 07:9334

Bit grounded setup and first decrement.

```asm
; Source    M   X   Instruction       Interpretation
07:9334   8   8   LDA #$00
07:9336   8   8   JSL $04B967       ; Select neutral script zero.
07:933A   8   8   STZ $1F1F         ; Drop the HUD address. In the airborne control this is t=22.
07:933D   8   8   STZ $1F20
07:9340   8   8   LDA #$40
07:9342   8   8   TRB $0A41
07:9345   8   8   JSL $02E13F
07:9349   8   8   LDA $11
07:934B   8   8   AND #$40
07:934D   8   8   EOR #$40
07:934F   8   8   ORA $0A41
07:9352   8   8   STA $0A41
07:9355   8   8   LDA #$1E
07:9357   8   8   STA $39
07:9359   8   8   LDA #$02
07:935B   8   8   STA $3A
07:935D   8   8   STZ $03
07:935F   8   8   DEC $39           ; The first decrement is shared by both outcomes. The grounded control ends t=1 with 29.
07:9361   8   8   BNE $07:93A4
07:9363   8   8   LDA #$04
07:9365   8   8   STA $3A
07:9367   8   8   LDA #$3A
07:9369   8   8   STA $0008
07:936C   8   8   JSL $02FCB1       ; On destruction request message $3A, on t=30 or t=51 in the tested jump.
07:9370   8   8   BRA $07:93A4
```

### 07:9372

Bit retreat delay.

```asm
; Source    M   X   Instruction       Interpretation
07:9372   8   8   DEC $39           ; On subsequent retreat visits finish the countdown here and request $39 at zero.
07:9374   8   8   BNE $07:93A4
07:9376   8   8   LDA #$04
07:9378   8   8   STA $3A
07:937A   8   8   LDA #$39
07:937C   8   8   STA $0008
07:937F   8   8   JSL $02FCB1
07:9383   8   8   BRA $07:93A4
```

### 07:9385

Bit on window close.

```asm
; Source    M   X   Instruction       Interpretation
07:9385   8   8   LDA $1F3F         ; Clear sign permits selector six without committing the result on this visit.
07:9388   8   8   BMI $07:93A4
07:938A   8   8   LDA #$06
07:938C   8   8   STA $3A
07:938E   8   8   BRA $07:93A4
```

### 07:9390

Bit destruction commit.

```asm
; Source    M   X   Instruction       Interpretation
07:9390   8   8   STZ $00CB         ; Set both low bits. With the supplied held input this occurs on t=317 from ground.
07:9393   8   8   STZ $00CC
07:9396   8   8   STZ $00CD
07:9399   8   8   LDA #$03
07:939B   8   8   TSB $1FD8
07:939E   8   8   LDA #$08
07:93A0   8   8   STA $3A
07:93A2   8   8   STA $0B
07:93A4   8   8   JML $02D636
```

### 07:93A8

Bit initial worker gate.

```asm
; Source    M   X   Instruction       Interpretation
07:93A8   8   8   LDA $39           ; The message countdown is already zero.
07:93AA   8   8   BEQ $07:93B0
07:93AC   8   8   DEC $39
07:93AE   8   8   BRA $07:93A4
```

### 07:93B0

Bit service.

```asm
; Source    M   X   Instruction       Interpretation
07:93B0   8   8   JSL $3FE1C9       ; Marker one only hides the submitted body. Wait for a negative marker.
07:93B4   8   8   LDA $34
07:93B6   8   8   BMI $07:93B9
07:93B8   8   8   RTL
```

### 07:93B9

Bit terminal worker result.

```asm
; Source    M   X   Instruction       Interpretation
07:93B9   8   8   LDA #$0A          ; Set 30 for the destruction path.
07:93BB   8   8   STA $3A
07:93BD   8   8   LDA #$1E
07:93BF   8   8   STA $39
07:93C1   8   8   RTL
```

### 07:93C2

Bit release for both paths.

```asm
; Source    M   X   Instruction       Interpretation
07:93C2   8   8   DEC $39           ; Decrement before testing. On retreat this starts at the last step value.
07:93C4   8   8   BNE $07:93C1
07:93C6   8   8   REP #$10
07:93C8   8  16   LDX #$00A0
07:93CB   8  16   LDY #$001C
07:93CE   8  16   JSL $01804A       ; Restore the room palette request with wide X,Y.
07:93D2   8  16   SEP #$10
07:93D4   8   8   LDA #$81
07:93D6   8   8   TRB $1F5F
07:93D9   8   8   STZ $1F2C
07:93DC   8   8   LDX $1FAE
07:93DF   8   8   LDA $890B,X
07:93E2   8   8   JSL $0084BC
07:93E6   8   8   JSL $04D1EF       ; Release player control after restoring the room flags.
07:93EA   8   8   SEP #$10
07:93EC   8   8   JML $02D928
```

### 07:93F0

Bit retreat commit.

```asm
; Source    M   X   Instruction       Interpretation
07:93F0   8   8   LDA #$01          ; Set the resolved bit only. The common setup starts immediately.
07:93F2   8   8   TSB $1FD8
07:93F5   8   8   JML $05A9B2
```

### 07:93F9

Bit retreat update.

```asm
; Source    M   X   Instruction       Interpretation
07:93F9   8   8   JML $05A9CB       ; Tail-call the shared movement service.
```

### 3C:C86E

Byte retreat selection.

```asm
; Source    M   X   Instruction       Interpretation
3C:C86E   8   8   LDA $3D           ; Use the second table when +$3D is nonzero.
3C:C870   8   8   BEQ $3C:C877
3C:C872   8   8   LDX $3A
3C:C874   8   8   JMP ($C888,X)
```

### 3C:C877

Byte destruction selection.

```asm
; Source    M   X   Instruction       Interpretation
3C:C877   8   8   LDX $3A           ; Use the first table.
3C:C879   8   8   JMP ($C87C,X)
```

### 3C:C894

Byte grounded setup.

```asm
; Source    M   X   Instruction       Interpretation
3C:C894   8   8   LDA #$1E
3C:C896   8   8   STA $39
3C:C898   8   8   LDA $38
3C:C89A   8   8   TSB $11
3C:C89C   8   8   STZ $1F1F         ; Release the HUD address on t=1.
3C:C89F   8   8   STZ $1F20
3C:C8A2   8   8   LDA #$40
3C:C8A4   8   8   TRB $0A41
3C:C8A7   8   8   JSL $02E13F       ; Equal integer X selects right before mirroring the complement to the player.
3C:C8AB   8   8   LDA $11
3C:C8AD   8   8   AND #$40
3C:C8AF   8   8   EOR #$40
3C:C8B1   8   8   ORA $0A41
3C:C8B4   8   8   STA $0A41
3C:C8B7   8   8   LDA #$02
3C:C8B9   8   8   STA $3A
3C:C8BB   8   8   BRA $3C:C927      ; Branch out before the first decrement. The timer remains 30.
```

### 3C:C8BD

Byte destruction message.

```asm
; Source    M   X   Instruction       Interpretation
3C:C8BD   8   8   DEC $39           ; Request $37 at t=31.
3C:C8BF   8   8   BNE $3C:C927
3C:C8C1   8   8   LDA #$04
3C:C8C3   8   8   STA $3A
3C:C8C5   8   8   LDA #$37
3C:C8C7   8   8   STA $1F56
3C:C8CA   8   8   STA $0008
3C:C8CD   8   8   JSL $02FCB1
3C:C8D1   8   8   BRA $3C:C927
```

### 3C:C8D3

Byte retreat message.

```asm
; Source    M   X   Instruction       Interpretation
3C:C8D3   8   8   DEC $39           ; Request $36 at t=31.
3C:C8D5   8   8   BNE $3C:C927
3C:C8D7   8   8   LDA #$04
3C:C8D9   8   8   STA $3A
3C:C8DB   8   8   STA $3B
3C:C8DD   8   8   LDA #$36
3C:C8DF   8   8   STA $0008
3C:C8E2   8   8   STA $1F56
3C:C8E5   8   8   JSL $02FCB1
3C:C8E9   8   8   BRA $3C:C927
```

### 3C:C8EB

Byte on close.

```asm
; Source    M   X   Instruction       Interpretation
3C:C8EB   8   8   LDA $1F3F         ; Require a clear sign then defer the commit to the next visit.
3C:C8EE   8   8   BMI $3C:C8F6
3C:C8F0   8   8   LDA #$06
3C:C8F2   8   8   STA $3A
3C:C8F4   8   8   BRA $3C:C927
```

### 3C:C8F6

Byte while waiting.

```asm
; Source    M   X   Instruction       Interpretation
3C:C8F6   8   8   LDA #$00          ; Poll the text task, resubmit, tick and request any new transfer.
3C:C8F8   8   8   STA $0000
3C:C8FB   8   8   LDA #$0A
3C:C8FD   8   8   STA $0001
3C:C900   8   8   STZ $0002
3C:C903   8   8   JSL $02E24B
3C:C907   8   8   JSL $02D636
3C:C90B   8   8   JSL $04B94A
3C:C90F   8   8   JML $04BCA2
```

### 3C:C913

Byte destruction commit.

```asm
; Source    M   X   Instruction       Interpretation
3C:C913   8   8   STZ $00CB         ; Set bits two and three, select eight and copy it into +$0B.
3C:C916   8   8   STZ $00CC
3C:C919   8   8   STZ $00CD
3C:C91C   8   8   LDA #$0C
3C:C91E   8   8   TSB $1FD8
3C:C921   8   8   LDA #$08
3C:C923   8   8   STA $3A
3C:C925   8   8   STA $0B
3C:C927   8   8   JML $02D636
```

### 3C:C92B

Byte initial worker gate.

```asm
; Source    M   X   Instruction       Interpretation
3C:C92B   8   8   LDA $39           ; An already-zero delay dispatches the shared worker.
3C:C92D   8   8   BEQ $3C:C933
3C:C92F   8   8   DEC $39
3C:C931   8   8   BRA $3C:C927
```

### 3C:C933

Byte service.

```asm
; Source    M   X   Instruction       Interpretation
3C:C933   8   8   JSL $3FE1C9       ; Like Bit, require a negative result and then select ten with a 30-count delay.
3C:C937   8   8   LDA $34
3C:C939   8   8   BPL $3C:C943
3C:C93B   8   8   LDA #$0A
3C:C93D   8   8   STA $3A
3C:C93F   8   8   LDA #$1E
3C:C941   8   8   STA $39
3C:C943   8   8   RTL
```

### 3C:C944

Byte release for both paths.

```asm
; Source    M   X   Instruction       Interpretation
3C:C944   8   8   DEC $39           ; Again reuse the retreat step byte when the worker was bypassed.
3C:C946   8   8   BNE $3C:C943
3C:C948   8   8   REP #$10
3C:C94A   8  16   LDX #$00A0
3C:C94D   8  16   LDY #$001C
3C:C950   8  16   JSL $01804A       ; A separate palette request occurs on release, after the shared palette task on destruction.
3C:C954   8  16   SEP #$10
3C:C956   8   8   LDX $1FAE
3C:C959   8   8   LDA $890B,X
3C:C95C   8   8   JSL $0084BC
3C:C960   8   8   JSL $04D1EF       ; Release player control before restoring both room flags.
3C:C964   8   8   LDA #$81
3C:C966   8   8   TRB $1F5F
3C:C969   8   8   STZ $1F2C
3C:C96C   8   8   SEP #$10
3C:C96E   8   8   JML $02D928
```

### 3C:C972

Byte retreat commit.

```asm
; Source    M   X   Instruction       Interpretation
3C:C972   8   8   LDA #$04          ; Set bit two only and enter common setup.
3C:C974   8   8   TSB $1FD8
3C:C977   8   8   JML $05A9B2
```

### 3C:C97B

Byte retreat update.

```asm
; Source    M   X   Instruction       Interpretation
3C:C97B   8   8   JML $05A9CB       ; Use the same clock and bound as Bit.
```

### 05:A9B2

Retreat index zero.

```asm
; Source    M   X   Instruction       Interpretation
05:A9B2   8   8   REP #$20
05:A9B4  16   8   LDA #$0001
05:A9B7  16   8   STA $3B           ; Store amplitude one as a word.
05:A9B9  16   8   LDA $08
05:A9BB  16   8   STA $1C           ; Remember current integer Y. This need not be a predefined floor.
05:A9BD  16   8   SEP #$20
05:A9BF   8   8   LDA #$01
05:A9C1   8   8   STA $39           ; Step one as a byte. This visit does not move.
05:A9C3   8   8   LDA #$08
05:A9C5   8   8   STA $3A
05:A9C7   8   8   JML $02D636
```

### 05:A9CB

Update from index one, odd clock.

```asm
; Source    M   X   Instruction       Interpretation
05:A9CB   8   8   LDA $09CC
05:A9CE   8   8   BIT #$07
05:A9D0   8   8   BNE $05:A9D4
05:A9D2   8   8   ASL $39           ; Double the step when $09CC mod 8 is zero. The shift wraps as a byte.
05:A9D4   8   8   LSR A             ; C receives the original bit zero. REP changes M only.
05:A9D5   8   8   REP #$20
05:A9D7  16   8   BCC $05:A9EA
05:A9D9  16   8   LDA $39
05:A9DB  16   8   AND #$00FF
05:A9DE  16   8   CLC
05:A9DF  16   8   ADC $3B           ; On odd visits grow the amplitude and move below the reference. There is no exit test here.
05:A9E1  16   8   STA $3B
05:A9E3  16   8   CLC
05:A9E4  16   8   ADC $1C
05:A9E6  16   8   STA $08
05:A9E8  16   8   BRA $05:AA00
```

### 05:A9EA

Even clock, upper position and shared submission.

```asm
; Source    M   X   Instruction       Interpretation
05:A9EA  16   8   LDA $1C
05:A9EC  16   8   SEC
05:A9ED  16   8   SBC $3B           ; Subtract the existing amplitude without growing it.
05:A9EF  16   8   STA $08
05:A9F1  16   8   CLC
05:A9F2  16   8   ADC #$0030
05:A9F5  16   8   CMP $1E60         ; Compare (Y+48) mod 65536 against camera top, unsigned.
05:A9F8  16   8   BCS $05:AA00      ; Equality stays. The supplied stage-one positions first cross with step 32.
05:A9FA  16   8   SEP #$20
05:A9FC   8   8   LDA #$0A
05:A9FE   8   8   STA $3A           ; Select ten. The next visit decrements the unchanged step as the exit delay.
05:AA00   8   8   SEP #$20
05:AA02   8   8   JML $02D636
```

## Sources

- `docs/parity/native-code/x3/x3-actor-46.md`
- `docs/parity/native-code/x3/x3-actor-47.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-buster-hit.md`
- `docs/parity/native-code/x3/x3-pool-f527-2a.md`
- `docs/parity/native-code/x3/x3-shared-00e66f.md`
- `docs/parity/native-code/x3/x3-shared-0096f6.md`
- `docs/parity/native-code/x3/x3-shared-3fe2fc.md`
- `docs/parity/native-code/x3/x3-shared-3fe34a.md`
- `docs/parity/native-code/x3/x3-shared-3fe2d3.md`
- `docs/parity/native-code/x3/x3-shared-00dd55.md`
- `docs/parity/native-code/x3/x3-service-04c0f7.md`
- `docs/parity/native-code/x3/x3-service-7e219d.md`
- `XSharp.Bosses.X3/Controllers/BitControl.cs`
- `XSharp.Bosses.X3/Controllers/ByteControl.cs`
- `XSharp.Bosses.X3/BitOfficer.cs`
- `XSharp.Bosses.X3/ByteOfficer.cs`
- `XSharp.Bosses.X3/PoliceOfficer.cs`
- `XSharp/Engine/Games/X3PoliceEncounter.cs`
- `tools/parity/test_x3_banks3c_3f.py`

## Open questions

- Regression. Stage 01 records 90 and 89 at (6048,1440) supply Bit and Byte. Use camera (5888,1280), player (64,159) relative, four or seven populated inventory words excluding the current stage and $1FB2=$05 or $09 for repeat presentation and command suppression. After the real admission check the probe supplies resource phase four with its job finished. The original terrain puts Bit at (208,151) on visit 64 and Byte at (192,135) on 57. Bit decrements the original script twice on landing. The first visits to combat follow updates 280 and 273 respectively. Supply one HP, a slot-$10D8 weapon column with a common pellet rectangle and no pending player action. t=0 is the resulting overlap. This does not trace each weapon in flight.
- Contact. Bit queues group $8A before the hit. On the supplied first throw the final image index is zero, marker zero and timer seven, packed pointer $11:B6E8. Byte selects zero after the hit, then queues group $AD with index zero, marker $80, timer $FE and packed pointer $12:9EA7. Both officers at equal coordinates with the player take the right orientation bit at the defeat turn. In the simultaneous overlap control, lethal and surviving pellet hits leave player HP 16 untouched. The no-shot control produces $8F and request $8E. Byte preserves a seeded contact latch on both weapon hits.
- Destruction. All 256 classifier inputs were run. Bit takes columns $09,$0D,$0F,$12,$16,$1B,$21 and Byte takes $0B,$0E,$14,$17,$1C. Every listed column also passes the grounded one-HP overlap. The full timelines use $0D and $0B. Bit requests $3A at 30. The text task runs 145 grants from 121 through 265 and the window sign clears on 315. Commit at 317, palette post P=379, first moving request 380, last 624. Byte requests $37 at 31, task 192 grants at 122..313, sign clear 363, commit 365, P=427, moving 428..672. Each has 43 periodic requests from P+1 through P+487.
- Airborne Bit. Advance 56 ordinary combat visits through the first throw and jump without stepping the projectile pool. The supplied column $12 is now ignored, preserving both one HP and a seeded $1F2F. At the identical origin $0D hits. Bit ends t=0 with image one, marker zero and timer six, packed pointer $11:B715. Floor contact t=21, grounded setup t=22, request t=51, task 142..286, P=400. Moving requests start at 404 because the clock is reset to zero at contact.
- End of destruction. Last body submission P+488. Hide P+489. Task restoration follows the actor on P+520, observed P+521. Marker $FF at P+581 starts a separate delay of 30. At P+611 the room issues the separate X=$00A0, Y=$001C palette request and releases. This is 990 for grounded Bit, 1038 for Byte and 1011 for airborne Bit. All three leave $1F36=0 and request $80 for the held player. These visits concern actor requests and WRAM. A subsequent display refresh can occur later.
- Retreat. Column zero skips the shared palette, moving and periodic workers. Bit requests $39, text runs 180 grants through 300, the sign clears 350, and result one starts the retreat at 352. The upper test selects ten at 398 and release occurs at 430. Byte requests $36, text runs 158 grants through 279, sign clears 329, result four at 331, upper transition 372, release 404. Both request $80. A full effect pool still consumes the attempt. A preexisting negative window sign keeps selector four until it clears. The following visit commits regardless of whether a slot was freed.
- Clock controls. In officer_retreats let phase be the low three bits of $09CC at $05:A9B2. From index zero there, selector ten starts at 46 minus phase for Bit and 44 minus phase for Byte. The step is 32 in every case. Release follows exactly 32 visits later. Final relative Y is -70,-69,-69,-68,-68,-67,-67,-66 for Bit and -54,-53,-53,-52,-52,-51,-51,-50 for Byte. Separate tests include Y+48 equality, unsigned wrap and step $80 doubling to zero.
- Limits. One grant per text admission using the real scheduler with held mapped $80. Ordinary player dispatch on pending requests only. The small-slot sweep runs the window. Subsequent effect attempts need not find vacancies. Palette timing replays the complete task status series measured by test_x3_banks3c_3f.py. Room admission, queue capacity and controller input histories in ordinary play remain unverified.
- XSharp. X3PoliceEncounter.ResultFor lists the same destructive columns. BitOfficer and ByteOfficer call Hurt before CheckFirstX3Weapon. Compare simultaneous overlap and tie facing against the controls above. BitControl and ByteControl use a local retreat timer and exit immediately at their respective thresholds of -48 and -64. The CPU uses the global counter, the same unsigned comparison for both bodies and a further countdown. Match the origin first. PoliceOfficer.Enter scans from 176, while the native owner positions here correspond to controller floor argument 175. RecordResult and generic boss explosion timing also require comparison independently from the dialogue.
