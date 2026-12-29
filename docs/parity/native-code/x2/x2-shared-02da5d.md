# X2 — B76. Crystal Snail crossing shots, wall direction and independent retirement

Entry $02:DA5D at file $015A5D with DBR $06 and M8/X8. Each active $0B projectile consumes the previous terrain mask before deciding whether to move. With no floor or wall, motion and the timer precede player contact. The side correction follows contact. The original keeps the incoming facing and offsets the impact eight pixels toward the struck wall.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile | +$01 | 1 | Active two and deferred removal four. | `02:D9CA`, `02:DA88`, `02:DAA5`, `02:DACA`, `02:DAEF` |
| Projectile | +$02 | 2 | Flight, impact or capture and substep. | `02:DA26`, `02:DA36`, `02:DC1B`, `02:DC1D` |
| Projectile | +$04 | 3 | Q8 X, low integer byte alone for script offsets. | `00:D9B6`, `08:CF94`, `02:DABB`, `02:DAE0` |
| Projectile | +$07 | 3 | Q8 Y and floor offset. | `00:D9CC`, `02:DA96` |
| Projectile | +$11 | 1 | Facing bit six. | `07:BEE7`, `02:DAB4`, `02:DAD9` |
| Projectile | +$1A | 4 | Signed horizontal and upward speeds. | `02:D9F3`, `02:D9F8`, `00:D928`, `00:D936` |
| Projectile | +$20 | 2 | Flight descriptor. | `02:D9FD`, `08:D89E`, `08:CE59` |
| Projectile | +$22 | 4 | Previous integer coordinates. | `00:D1AE`, `00:D1B2`, `08:CE51` |
| Projectile | +$27 | 1 | Contact eligibility. | `02:D9CC`, `02:DC1F`, `08:D754` |
| Projectile | +$2B | 1 | Right, left, floor and ceiling bits. | `08:CEE1`, `02:DA5D` |
| Projectile | +$37 | 1 | Sweep suppression. | `02:DA0C`, `02:DC21`, `02:DA45` |
| Projectile | +$39 | 1 | Flight countdown. | `02:DA12`, `02:DA82` |
| Room | $1F55 | 1 | First successful capture suppresses later player checks. | `02:DA29`, `02:DA3A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `02:D9B2` | `B8 D9` | `02` | `02:D9B8` | `02:D9AF` | Slot mode 0. |
| `02:D9B4` | `24 DA` | `02` | `02:DA24` | `02:D9AF` | Slot mode 2. |
| `02:D9B6` | `17 DC` | `02` | `02:DC17` | `02:D9AF` | Slot mode 4. |
| `02:DA51` | `5D DA` | `02` | `02:DA5D` | `02:DA26` | Projectile action 0. |
| `02:DA53` | `8B DA` | `02` | `02:DA8B` | `02:DA26` | Projectile action 2. |
| `02:DA55` | `AC DA` | `02` | `02:DAAC` | `02:DA26` | Projectile action 4. |
| `02:DA57` | `D1 DA` | `02` | `02:DAD1` | `02:DA26` | Projectile action 6. |
| `00:FA4D` | `CF FA` | `00` | `00:FACF` | `00:D1BE` | Trap dispatcher. |
| `07:BED8` | `1C DB 00` | encoded | `00:DB1C` | `07:BED7` | Projectile reservation. |
| `00:FAD0` | `AD D9 02` | encoded | `02:D9AD` | `00:FACF` | Slot mode. |
| `02:D9BD` | `5C CB 08` | encoded | `08:CB5C` | `02:D9BC` | Center material. |
| `02:DA2F` | `52 D7 08` | encoded | `08:D752` | `02:DA2E` | Player contact. |
| `02:DA4A` | `5E CD 08` | encoded | `08:CD5E` | `02:DA49` | Terrain sweep. |
| `02:DA7B` | `19 D9 00` | encoded | `00:D919` | `02:DA7A` | Gravity and motion. |
| `08:CD76` | `4C CE` | `08` | `08:CE4C` | `08:CD75` | Side probes. |
| `08:CE7B` | `B5 CE` | `08` | `08:CEB5` | `08:CE7A` | Center material. |
| `08:CE8F` | `B5 CE` | `08` | `08:CEB5` | `08:CE8E` | Upper material. |
| `08:CEA3` | `B5 CE` | `08` | `08:CEB5` | `08:CEA2` | Lower material. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:C634` | `034634` | `07:BF0C` | 3 | 1 | 1 | 3 | Pattern 0 reads ordinals two, one, zero. |
| `06:C638` | `034638` | `07:BF0C` | 3 | 1 | 1 | 3 | Operand `06:C634`, first byte index 4. Pattern 1 reads ordinals two, one, zero. |
| `06:C63C` | `03463C` | `07:BF0C` | 3 | 1 | 1 | 3 | Operand `06:C634`, first byte index 8. Pattern 2 reads ordinals two, one, zero. |
| `06:C640` | `034640` | `07:BF0C` | 3 | 1 | 1 | 3 | Operand `06:C634`, first byte index 12. Pattern 3 reads ordinals two, one, zero. |
| `06:DEE8` | `035EE8` | `02:D9E8`, `02:D9F5` | 4 | 4 | 2 + 2 | 16 | Four pairs of velocity words. |
| `06:DEF8` | `035EF8` | `02:DA03` | 4 | 1 | 1 | 4 | Acceleration bytes for the four selectors. |
| `06:DEDE` | `035EDE` | `08:D8D7`, `08:D8A5`, `08:D8B0` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `06:0000`, first byte index 57054. Flight offsets and player contact radii. The byte at +4 is outside these reads. |
| `06:DEE3` | `035EE3` | `08:CE5B`, `08:CE75`, `08:CE6A`, `08:CE85`, `08:CE89` | 1 | 5 | 1 + 1 + 1 + 1 + 1 | 5 | Operand `06:0005`, first byte index 57054. Flight terrain offset, radii and inset. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:BEC7

A volley is three ordinary slot requests in order.

```asm
; Source    M   X   Instruction       Interpretation
07:BEC7   8   8   REP #$10
07:BEC9   8  16   JSL $08CB42
07:BECD   8  16   AND #$03          ; The four seed controls select four rows.
07:BECF   8  16   ASL A
07:BED0   8  16   ASL A
07:BED1   8  16   STA $0000
07:BED4   8  16   LDY #$0002        ; Read ordinal two first.
07:BED7   8  16   JSL $00DB1C       ; The two-volley experiment allocates six distinct slots.
07:BEDB   8  16   BNE $07:BF16
07:BEDD   8  16   INC $0000,X
07:BEE0   8  16   LDA #$0B
07:BEE2   8  16   STA $000A,X
07:BEE5   8  16   LDA $39
07:BEE7   8  16   STA $0011,X       ; Keep the body facing.
07:BEEA   8  16   REP #$21
07:BEEC  16  16   LDA #$FFDB
07:BEEF  16  16   BIT $38
07:BEF1  16  16   BVC $07:BEF6
07:BEF3  16  16   LDA #$0025
07:BEF6  16  16   ADC $05           ; Offset by 37 toward the launch side.
07:BEF8  16  16   STA $0005,X
07:BEFB  16  16   LDA $08
07:BEFD  16  16   STA $0008,X       ; All three inherit the same integer Y.
07:BF00  16  16   SEP #$20
07:BF02   8  16   PHY
07:BF03   8  16   LDA #$00
07:BF05   8  16   XBA
07:BF06   8  16   TYA
07:BF07   8  16   CLC
07:BF08   8  16   ADC $0000
07:BF0B   8  16   TAY
07:BF0C   8  16   LDA $C634,Y       ; The fourth byte of each row is never selected.
07:BF0F   8  16   STA $000B,X
07:BF12   8  16   PLY
07:BF13   8  16   DEY
07:BF14   8  16   BPL $07:BED7      ; Finish after ordinal zero.
07:BF16   8  16   SEP #$10
07:BF18   8   8   RTS
```

### 00:D15A

Scan the eight 64-byte slots.

```asm
; Source    M   X   Instruction       Interpretation
00:D15A   8   8   REP #$20
00:D15C  16   8   LDA #$1318
00:D15F  16   8   TCD
00:D160  16   8   SEP #$30
00:D162   8   8   LDA $00
00:D164   8   8   BEQ $00:D169
00:D166   8   8   JSR $D1AA         ; Only occupied slots dispatch.
00:D169   8   8   LDA $1F26
00:D16C   8   8   BNE $00:D197
00:D16E   8   8   REP #$21
00:D170  16   8   TDC
00:D171  16   8   ADC #$0040        ; Clearing lower slots changes the first eligible player contact.
00:D174  16   8   CMP #$1518        ; Stop before $1518.
00:D177  16   8   BCC $00:D15F
00:D179  16   8   SEP #$30
00:D17B   8   8   RTS
```

### 00:D1AA

Save integer position and read the bank-zero dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
00:D1AA   8   8   REP #$20
00:D1AC  16   8   LDA $05
00:D1AE  16   8   STA $22           ; Prior X for the side choice.
00:D1B0  16   8   LDA $08
00:D1B2  16   8   STA $24           ; Prior Y.
00:D1B4  16   8   SEP #$20
00:D1B6   8   8   LDA #$80
00:D1B8   8   8   TRB $0E           ; Retain the low display bit.
00:D1BA   8   8   LDA $0A
00:D1BC   8   8   ASL A
00:D1BD   8   8   TAX
00:D1BE   8   8   JMP ($FA37,X)     ; ID $0B selects $00:FACF.
```

### 00:FACF

Call the bank-two trap.

```asm
; Source    M   X   Instruction       Interpretation
00:FACF   8   8   JSL $02D9AD       ; The same handler serves all six slots.
00:FAD3   8   8   RTS
```

### 02:D9AD

Dispatch the slot mode.

```asm
; Source    M   X   Instruction       Interpretation
02:D9AD   8   8   LDX $01
02:D9AF   8   8   JMP ($D9B2,X)     ; New, active or removal.
```

### 02:D9B8

Reject solid centers before starting the counter.

```asm
; Source    M   X   Instruction       Interpretation
02:D9B8   8   8   STZ $29
02:D9BA   8   8   STZ $2A
02:D9BC   8   8   JSL $08CB5C       ; At Y 640, X 5391 and 5616 are blocked.
02:D9C0   8   8   CMP #$33
02:D9C2   8   8   BCC $02:D9C8      ; X 5392 and 5615 enter flight.
02:D9C4   8   8   JML $00DB67       ; Direct removal. No contact request.
```

### 02:D9C8

The first scan keeps all three initial positions.

```asm
; Source    M   X   Instruction       Interpretation
02:D9C8   8   8   LDA #$02
02:D9CA   8   8   STA $01
02:D9CC   8   8   STA $27           ; Enable player contact on later scans.
02:D9CE   8   8   LDA $7F8230
02:D9D2   8   8   STA $18
02:D9D4   8   8   LDA $7F8330
02:D9D8   8   8   ORA $11
02:D9DA   8   8   STA $11
02:D9DC   8   8   STZ $12
02:D9DE   8   8   REP #$20
02:D9E0  16   8   LDA $0B
02:D9E2  16   8   AND #$00FF
02:D9E5  16   8   ASL A
02:D9E6  16   8   ASL A
02:D9E7  16   8   TAX
02:D9E8  16   8   LDA $DEE8,X       ; Magnitude 256, 512, 768 or 1280.
02:D9EB  16   8   BIT $10
02:D9ED  16   8   BVS $02:D9F3      ; Preserve a positive velocity for a right launch.
02:D9EF  16   8   EOR #$FFFF
02:D9F2  16   8   INC A
02:D9F3  16   8   STA $1A
02:D9F5  16   8   LDA $DEEA,X       ; Initial upward 1024, 768, 512 or 256.
02:D9F8  16   8   STA $1C
02:D9FA  16   8   LDA #$DEDE
02:D9FD  16   8   STA $20           ; Descriptor $DEDE.
02:D9FF  16   8   SEP #$20
02:DA01   8   8   LDX $0B
02:DA03   8   8   LDA $DEF8,X       ; Acceleration 16 for every tested direction.
02:DA06   8   8   STA $1E
02:DA08   8   8   STZ $1F
02:DA0A   8   8   STZ $2B
02:DA0C   8   8   STZ $37
02:DA0E   8   8   STZ $26
02:DA10   8   8   LDA #$F0
02:DA12   8   8   STA $39           ; 240 moves if no earlier interruption.
02:DA14   8   8   LDA #$30
02:DA16   8   8   STA $16
02:DA18   8   8   STA $28
02:DA1A   8   8   LDA #$00
02:DA1C   8   8   JSL $08C690
02:DA20   8   8   JML $00D859       ; The initial scan does not move.
```

### 02:DA24

Handle contact before correcting X or Y against the foreground.

```asm
; Source    M   X   Instruction       Interpretation
02:DA24   8   8   LDX $02
02:DA26   8   8   JSR ($DA51,X)     ; The flight handler may change step or set retirement.
02:DA29   8   8   LDA $1F55
02:DA2C   8   8   BNE $02:DA45      ; The first accepted hit prevents all subsequent player checks.
02:DA2E   8   8   JSL $08D752       ; First slot X 5401 before the left-wall correction.
02:DA32   8   8   BEQ $02:DA45
02:DA34   8   8   LDA #$08
02:DA36   8   8   STA $02
02:DA38   8   8   STZ $03
02:DA3A   8   8   STA $1F55         ; Only this shared latch is needed to arbitrate the three simultaneous overlaps.
02:DA3D   8   8   STZ $28
02:DA3F   8   8   STZ $27
02:DA41   8   8   JSL $08DBC6
02:DA45   8   8   LDA $37
02:DA47   8   8   BNE $02:DA4D
02:DA49   8   8   JSL $08CD5E       ; On visit 32 the resulting X is 5402 on hit and miss alike.
02:DA4D   8   8   JML $00D859       ; Display never removes a slot solely for leaving view.
```

### 02:DA5D

A stored floor bit has priority.

```asm
; Source    M   X   Instruction       Interpretation
02:DA5D   8   8   LDA $2B
02:DA5F   8   8   BIT #$04          ; A ceiling alone does not set any of the three tested bits.
02:DA61   8   8   BEQ $02:DA68
02:DA63   8   8   LDA #$02
02:DA65   8   8   JMP $DC1B         ; Choose floor action two.
```

### 02:DA68

Next consume a right wall.

```asm
; Source    M   X   Instruction       Interpretation
02:DA68   8   8   BIT #$01
02:DA6A   8   8   BEQ $02:DA71
02:DA6C   8   8   LDA #$04
02:DA6E   8   8   JMP $DC1B         ; Action four for the positive probe side.
```

### 02:DA71

Then a left wall.

```asm
; Source    M   X   Instruction       Interpretation
02:DA71   8   8   BIT #$02
02:DA73   8   8   BEQ $02:DA7A
02:DA75   8   8   LDA #$06
02:DA77   8   8   JMP $DC1B         ; Action six for the negative probe side.
```

### 02:DA7A

Free flight decrements only after moving.

```asm
; Source    M   X   Instruction       Interpretation
02:DA7A   8   8   JSL $00D919       ; Subtract gravity before integration.
02:DA7E   8   8   JSL $08C673
02:DA82   8   8   DEC $39           ; One decrement per move.
02:DA84   8   8   BNE $02:DA8A
02:DA86   8   8   LDA #$04
02:DA88   8   8   STA $01           ; Mode four at zero. Contact is still possible before the next scan.
02:DA8A   8   8   RTS
```

### 02:DA8B

First floor-script visit.

```asm
; Source    M   X   Instruction       Interpretation
02:DA8B   8   8   LDX $03
02:DA8D   8   8   BNE $02:DA9F
02:DA8F   8   8   INC $03
02:DA91   8   8   LDA $08
02:DA93   8   8   CLC
02:DA94   8   8   ADC #$08
02:DA96   8   8   STA $08           ; Increase low Y by eight. The floor control moves 693 to 701.
02:DA98   8   8   LDA #$02
02:DA9A   8   8   JSL $08C690       ; Script two.
02:DA9E   8   8   RTS
```

### 02:DA9F

Floor end marker.

```asm
; Source    M   X   Instruction       Interpretation
02:DA9F   8   8   LDA $0F
02:DAA1   8   8   BPL $02:DAA7
02:DAA3   8   8   LDA #$04
02:DAA5   8   8   STA $01           ; Set retirement one visit after the marker.
02:DAA7   8   8   JSL $08C673
02:DAAB   8   8   RTS
```

### 02:DAAC

Right-wall script.

```asm
; Source    M   X   Instruction       Interpretation
02:DAAC   8   8   LDX $03
02:DAAE   8   8   BNE $02:DAC4
02:DAB0   8   8   INC $03
02:DAB2   8   8   LDA #$40
02:DAB4   8   8   TSB $11           ; Keep bit six set.
02:DAB6   8   8   LDA $05
02:DAB8   8   8   CLC
02:DAB9   8   8   ADC #$08
02:DABB   8   8   STA $05           ; Low X plus eight. Right-wall control 5605 to 5613.
02:DABD   8   8   LDA #$03
02:DABF   8   8   JSL $08C690       ; Script three.
02:DAC3   8   8   RTS
```

### 02:DAC4

Right-wall end marker.

```asm
; Source    M   X   Instruction       Interpretation
02:DAC4   8   8   LDA $0F
02:DAC6   8   8   BPL $02:DACC
02:DAC8   8   8   LDA #$04
02:DACA   8   8   STA $01           ; One more visit before cleanup.
02:DACC   8   8   JSL $08C673
02:DAD0   8   8   RTS
```

### 02:DAD1

Left-wall script.

```asm
; Source    M   X   Instruction       Interpretation
02:DAD1   8   8   LDX $03
02:DAD3   8   8   BNE $02:DAE9
02:DAD5   8   8   INC $03
02:DAD7   8   8   LDA #$40
02:DAD9   8   8   TRB $11           ; Keep bit six clear.
02:DADB   8   8   LDA $05
02:DADD   8   8   CLC
02:DADE   8   8   ADC #$F8
02:DAE0   8   8   STA $05           ; Low X minus eight. Left-wall control 5402 to 5394.
02:DAE2   8   8   LDA #$03
02:DAE4   8   8   JSL $08C690       ; Script three.
02:DAE8   8   8   RTS
```

### 02:DAE9

Left-wall end marker.

```asm
; Source    M   X   Instruction       Interpretation
02:DAE9   8   8   LDA $0F
02:DAEB   8   8   BPL $02:DAF1      ; First slot reads the marker on 59.
02:DAED   8   8   LDA #$04
02:DAEF   8   8   STA $01           ; The slot still exists until 60.
02:DAF1   8   8   JSL $08C673
02:DAF5   8   8   RTS
```

### 02:DC17

Removal.

```asm
; Source    M   X   Instruction       Interpretation
02:DC17   8   8   JML $00DB67       ; Clear this header only.
```

### 02:DC1B

Commit the stored impact before the contact gate.

```asm
; Source    M   X   Instruction       Interpretation
02:DC1B   8   8   STA $02
02:DC1D   8   8   STZ $03
02:DC1F   8   8   STZ $27           ; Zero eligibility blocks player contact even during overlap.
02:DC21   8   8   INC $37           ; The ordinary sweep is suppressed.
02:DC23   8   8   RTS
```

### 00:DB67

Shared retirement.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; The other projectile headers are untouched.
00:DB6B  16   8   STZ $02
00:DB6D  16   8   STZ $0E           ; Clear the display word, not the entire slot.
00:DB6F  16   8   STZ $2C
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL
```

### 00:D919

Subtract acceleration from both speeds.

```asm
; Source    M   X   Instruction       Interpretation
00:D919   8   8   PHP
00:D91A   8   8   REP #$20
00:D91C  16   8   SEC
00:D91D  16   8   LDA $1E
00:D91F  16   8   AND #$00FF
00:D922  16   8   SBC $1C
00:D924  16   8   EOR #$FFFF
00:D927  16   8   INC A
00:D928  16   8   STA $1C           ; Upward loses 16.
00:D92A  16   8   SEC
00:D92B  16   8   LDA $1F
00:D92D  16   8   AND #$00FF
00:D930  16   8   SBC $1A
00:D932  16   8   EOR #$FFFF
00:D935  16   8   INC A
00:D936  16   8   STA $1A           ; No horizontal acceleration.
00:D938  16   8   BRA $00:D9B0
```

### 00:D9B0

Integrate the fraction and integer with signed extension.

```asm
; Source    M   X   Instruction       Interpretation
00:D9B0  16   8   REP #$21
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A
00:D9B6  16   8   STA $04           ; The two volleys meet at X 5510 after six, ten or fifteen moves.
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06
00:D9C3   8   8   STA $06
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C
00:D9CC  16   8   STA $07           ; The three corresponding Y fractions are 80, 112 and 128.
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA
00:D9D7   8   8   DEC $0000
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000
00:D9DF   8   8   STA $09
00:D9E1   8   8   PLP
```

### 08:D752

Player test with two independent gates.

```asm
; Source    M   X   Instruction       Interpretation
08:D752   8   8   REP #$10
08:D754   8  16   LDA $27
08:D756   8  16   BEQ $08:D7D0      ; Impact already cleared +$27.
08:D758   8  16   LDA $0E
08:D75A   8  16   BEQ $08:D795
08:D75C   8  16   LDA $1F1D
08:D75F   8  16   BNE $08:D795      ; Use $1F1D to isolate projectile motion.
08:D761   8  16   LDA $0A62
08:D764   8  16   BNE $08:D777
08:D766   8  16   LDA $0A60
08:D769   8  16   BNE $08:D777
08:D76B   8  16   LDX #$09D8
08:D76E   8  16   JSL $08D865       ; On the flight boundary compare against the standing player.
08:D772   8  16   BCC $08:D795
08:D774   8  16   JMP $D963
```

### 08:D875

Add the radii at the two live descriptors.

```asm
; Source    M   X   Instruction       Interpretation
08:D875   8  16   REP #$20
08:D877  16  16   PHX
08:D878  16  16   LDA $0005,X
08:D87B  16  16   STA $0004
08:D87E  16  16   LDA $0008,X
08:D881  16  16   STA $0006
08:D884  16  16   LDA $05           ; Read the projectile integer center.
08:D886  16  16   STA $000C
08:D889  16  16   LDA $08
08:D88B  16  16   STA $000E
08:D88E  16  16   SEP #$20
08:D890   8  16   LDA $0011,X
08:D893   8  16   STA $0008
08:D896   8  16   LDA $11
08:D898   8  16   STA $0009
08:D89B   8  16   LDY $0020,X
08:D89E   8  16   LDX $20           ; X holds descriptor $DEDE.
08:D8A0   8  16   PHD
08:D8A1   8  16   PEA $0000
08:D8A4   8  16   PLD
08:D8A5   8  16   LDA $0002,X       ; Projectile radius eight.
08:D8A8   8  16   CLC
08:D8A9   8  16   ADC $0002,Y       ; The player contributes six.
08:D8AC   8  16   STA $00
08:D8AE   8  16   STZ $01
08:D8B0   8  16   LDA $0003,X       ; Vertical radius eight.
08:D8B3   8  16   CLC
08:D8B4   8  16   ADC $0003,Y
08:D8B7   8  16   STA $02
08:D8B9   8  16   STZ $03
```

### 08:D8D7

Resolve the projectile X offset.

```asm
; Source    M   X   Instruction       Interpretation
08:D8D7  16  16   LDA $0000,X       ; The word read also fetches Y. Only the low byte enters this sum.
08:D8DA  16  16   AND #$00FF
08:D8DD  16  16   BIT #$0080
08:D8E0  16  16   BEQ $08:D8E5
```

### 08:D8ED

Compare the signed displacement to the summed radii.

```asm
; Source    M   X   Instruction       Interpretation
08:D8ED  16  16   ADC $0C
08:D8EF  16  16   SEC
08:D8F0  16  16   SBC $04
08:D8F2  16  16   SEC
08:D8F3  16  16   SBC $0A
08:D8F5  16  16   BPL $08:D8FD
08:D8F7  16  16   DEC $10
08:D8F9  16  16   EOR #$FFFF
08:D8FC  16  16   INC A
08:D8FD  16  16   STA $04
08:D8FF  16  16   LDA $00
08:D901  16  16   SEC
08:D902  16  16   SBC $04           ; Fourteen produces carry. Fifteen clears it.
08:D904  16  16   INC A
08:D905  16  16   STA $04
08:D907  16  16   BIT $0F
08:D909  16  16   BMI $08:D90F
08:D90B  16  16   EOR #$FFFF
08:D90E  16  16   INC A
08:D90F  16  16   STA $00
08:D911  16  16   BCC $08:D958      ; Skip the Y test on a horizontal miss.
```

### 08:D925

Resolve Y when the X overlap was inclusive.

```asm
; Source    M   X   Instruction       Interpretation
08:D925  16  16   LDA $0001,X       ; The offset is zero in flight.
08:D928  16  16   AND #$00FF
08:D92B  16  16   BIT #$0080
08:D92E  16  16   BEQ $08:D933
```

### 08:CD5E

After the contact decision, clear and rebuild this slot’s terrain mask.

```asm
; Source    M   X   Instruction       Interpretation
08:CD5E   8   8   PHP
08:CD5F   8   8   PHD
08:CD60   8   8   REP #$30
08:CD62  16  16   LDA $20
08:CD64  16  16   BEQ $08:CD7B
08:CD66  16  16   TDC
08:CD67  16  16   TAX
08:CD68  16  16   LDA #$0000
08:CD6B  16  16   TCD
08:CD6C  16  16   STZ $14
08:CD6E  16  16   LDA $2B,X
08:CD70  16  16   AND #$FF00
08:CD73  16  16   STA $2B,X         ; Clear only the low byte.
08:CD75  16  16   JSR $CE4C         ; Run horizontal correction first.
08:CD78  16  16   JSR $CD8D         ; Then check floor or ceiling.
08:CD7B  16  16   PLD
08:CD7C  16  16   PLP
```

### 08:CE4C

Determine the side from integer displacement.

```asm
; Source    M   X   Instruction       Interpretation
08:CE4C  16  16   REP #$30
08:CE4E  16  16   LDA $05,X
08:CE50  16  16   SEC
08:CE51  16  16   SBC $22,X         ; Compare against the prior value saved by the projectile scan.
08:CE53  16  16   STA $00
08:CE55  16  16   SEP #$20
08:CE57   8  16   BEQ $08:CEA5
08:CE59   8  16   LDY $20,X
08:CE5B   8  16   LDA $0005,Y       ; Trap offset zero.
08:CE5E   8  16   BIT $11,X
08:CE60   8  16   BVC $08:CE65
08:CE62   8  16   EOR #$FF
08:CE64   8  16   INC A
08:CE65   8  16   BIT $00
08:CE67   8  16   BPL $08:CE6F
08:CE69   8  16   SEC
08:CE6A   8  16   SBC $0007,Y       ; Left radius ten.
08:CE6D   8  16   BRA $08:CE73
```

### 08:CE6F

Use the center, upper and lower sample points.

```asm
; Source    M   X   Instruction       Interpretation
08:CE6F   8  16   CLC
08:CE70   8  16   ADC $0007,Y       ; Right radius ten.
08:CE73   8  16   STA $29,X
08:CE75   8  16   LDA $0006,Y
08:CE78   8  16   STA $2A,X
08:CE7A   8  16   JSR $CEB5         ; The first blocking point ends the search.
08:CE7D   8  16   BNE $08:CEA5
08:CE7F   8  16   LDY $20,X
08:CE81   8  16   LDA $0006,Y
08:CE84   8  16   SEC
08:CE85   8  16   SBC $0008,Y
08:CE88   8  16   CLC
08:CE89   8  16   ADC $0009,Y       ; Inset four from radius ten.
08:CE8C   8  16   STA $2A,X
08:CE8E   8  16   JSR $CEB5
08:CE91   8  16   BNE $08:CEA5
08:CE93   8  16   LDY $20,X
08:CE95   8  16   LDA $0006,Y
08:CE98   8  16   CLC
08:CE99   8  16   ADC $0008,Y
08:CE9C   8  16   SEC
08:CE9D   8  16   SBC $0009,Y
08:CEA0   8  16   STA $2A,X
08:CEA2   8  16   JSR $CEB5
08:CEA5   8  16   REP #$30
08:CEA7  16  16   RTS
```

### 08:CEB5

Retain the material response flags while choosing the side bit.

```asm
; Source    M   X   Instruction       Interpretation
08:CEB5   8  16   JSR $CB6F
08:CEB8   8  16   LDY $05,X
08:CEBA   8  16   STY $10
08:CEBC   8  16   LDY $08,X
08:CEBE   8  16   STY $12
08:CEC0   8  16   STA $2D,X
08:CEC2   8  16   STX $2C
08:CEC4   8  16   AND #$3F
08:CEC6   8  16   ASL A
08:CEC7   8  16   XBA
08:CEC8   8  16   LDA #$00
08:CECA   8  16   XBA
08:CECB   8  16   TAX
08:CECC   8  16   JSR ($CEFD,X)     ; Use the low six bits of the material.
08:CECF   8  16   PHP
08:CED0   8  16   LDX $2C
08:CED2   8  16   LDA #$01          ; Nonnegative side is one.
08:CED4   8  16   BIT $29,X
08:CED6   8  16   BPL $08:CEDA
08:CED8   8  16   LDA #$02          ; Negative side is two.
08:CEDA   8  16   PLP
```

### 08:CEDB

Positive wall response.

```asm
; Source    M   X   Instruction       Interpretation
08:CEDB   8  16   BEQ $08:CEE9
08:CEDD   8  16   BMI $08:CEF5
08:CEDF   8  16   ORA $2B,X
08:CEE1   8  16   STA $2B,X         ; The following scan consumes the selected bit.
08:CEE3   8  16   JSR $CEA8
08:CEE6   8  16   LDA #$01
08:CEE8   8  16   RTS
```

### 08:CEE9

Nonblocking sample.

```asm
; Source    M   X   Instruction       Interpretation
08:CEE9   8  16   EOR #$FF
08:CEEB   8  16   AND $2B,X
08:CEED   8  16   STA $2B,X         ; Remove the selected bit.
08:CEEF   8  16   JSR $CEA8
08:CEF2   8  16   LDA #$00
08:CEF4   8  16   RTS
```

### 08:CF7D

Snap to the outside of the tile, preserving the X fraction.

```asm
; Source    M   X   Instruction       Interpretation
08:CF7D   8  16   LDX $2C
08:CF7F   8  16   STZ $01
08:CF81   8  16   LDA #$11
08:CF83   8  16   SEC
08:CF84   8  16   SBC $0C
08:CF86   8  16   BIT $29,X
08:CF88   8  16   BMI $08:CF91      ; The negative side uses 17 minus the one-based sample column.
08:CF8A   8  16   DEC $01
08:CF8C   8  16   LDA $0C
08:CF8E   8  16   EOR #$FF
08:CF90   8  16   INC A
08:CF91   8  16   CLC
08:CF92   8  16   ADC $05,X
08:CF94   8  16   STA $05,X         ; This is the first correction of 5401 to 5402.
08:CF96   8  16   LDA $06,X
08:CF98   8  16   ADC $01
08:CF9A   8  16   STA $06,X         ; Propagate to the high byte.
08:CF9C   8  16   LDA $1F2E
08:CF9F   8  16   BEQ $08:CFA7
```

### 08:CFA7

Positive return.

```asm
; Source    M   X   Instruction       Interpretation
08:CFA7   8  16   LDA #$01          ; The caller sets the wall bit.
08:CFA9   8  16   RTS
```

## Sources

- `docs/parity/native-snail-capture/crossings.md`
- `docs/parity/native-snail-capture/README.md`
- `docs/parity/native-code/x2/x2-pool-fa37-0b.md`
- `docs/parity/native-code/x2/x2-service-08ceb5.md`
- `docs/parity/native-code/x2/x2-shared-08cd4d.md`
- `XSharp.Bosses.X2/Controllers/CrystalSnailProjectile.cs`
- `XSharp.Bosses.X2/CrystalSnailShot.cs`
- `XSharp.Tests/X2CrystalSnailProjectileTests.cs`
- `tools/parity/test_x2_snail_crossing.py`

## Open questions

- Two controlled calls to the native allocator create opposing volleys. Six independent copies preserve the same six slot addresses one at a time. All 64 bytes match the corresponding solo slot from initialization through scan 98. Equal Q8 centers occur at 6, 10 and 15. This comparison is about projectile interaction, not the frequency of opposed volleys in the encounter.
- In the ordinary volley with player contact inhibited, wall masks arrive on 32, 48 and 68. Two visits later the wall script starts at X 5394, eight pixels left of the corrected X. Visits 60, 76 and 96 clear the headers. The opposite direction uses positive eight. Floor overrides either wall. Ceiling leaves the shot in flight.
- Enabling player contact on 32 brackets a one-pixel difference. At player X 5415 the incoming shot reaches the inclusive horizontal limit of 14. At 5416 it misses. Both paths then correct the shot to X 5402. On the miss, the following visit consumes the wall result before trying contact again.
- With normal player input and the original volley, capture on 30, escape on 91 and breakup on 92 leave the other wall and clearance dates unchanged. Disabling terrain or shortening a lifetime explicitly tests the counter branch. A last-move capture with a forced timer of one is not established as an ordinary room outcome.
