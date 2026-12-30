# X2 — B75. Crystal Snail trail origin and the three shell rotation requests

At $07:B9D0, file $03B9D0, M8/X8, DBR $06 and D=$0D18, moving dives requeue all six source ranges even if only one of the three rotation requests has changed. $07:C038 reserves the trail before the terrain sweep. The small slot uses the integer position at that instant and both preexisting fractions. A later pass in the same visit initializes it without submission.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Body | +$05 | 2 | Uncorrected integer X. | `07:B955`, `07:C053` |
| Body | +$08 | 2 | Uncorrected integer Y. | `07:B95A`, `07:C058` |
| Body | +$11 | 1 | Current display facing. | `07:C048`, `07:B6A0` |
| Body | +$17 | 1 | Selector and direct request bit. | `07:B875`, `08:C9BB`, `08:CACD` |
| Body | +$2B | 1 | Last terrain result. | `07:B990`, `07:BA0E` |
| Body | +$31 | 2 | Selector table in bank $05. | `07:BE74`, `07:BE7E`, `08:C9DF`, `08:CAEB` |
| Body | +$39 | 1 | Current direction used for the speed lookup. | `07:C06B`, `07:B69E` |
| Body | +$3B | 2 | Next request angle. | `07:B8B6`, `07:BDCA`, `07:BE5D`, `07:C05D` |
| Body | +$3D | 1 | Next part, zero through two. | `07:BE25`, `07:BE40`, `07:BE48` |
| Body | +$3E | 2 | Rate. Only the low nine bits affect trail speed. | `07:B832`, `07:B86B`, `07:B9A9`, `07:C060` |
| Command | $7F80 | 24 | Eight three-byte parameters. | `07:BDCC`, `07:BDD9`, `07:BDE4`, `07:BDEF`, `07:BDFA` |
| Queue | $0500 | 48 | Six direct or staged ranges. | `08:CA16`, `08:CA20`, `08:CA38`, `08:E357`, `08:E37B` |
| Queue | $00A4 | 1 | Cursor. | `08:CA56`, `08:E397` |
| Trail | +$00 | 4 | Status, mode and action. | `07:C038`, `07:C045`, `03:EAC7`, `00:DB5E`, `00:DB60` |
| Trail | +$04 | 3 | X, with retained fractional byte. | `07:C055`, `00:D9B2`, `00:D9B6` |
| Trail | +$07 | 3 | Y, with retained fractional byte. | `07:C05A`, `00:D9C8`, `00:D9CC` |
| Trail | +$0A | 2 | ID and initial preset. | `07:C03D`, `07:C040`, `03:EAC9`, `03:EACB` |
| Trail | +$0F | 1 | Previous terminal control. | `03:EBC3`, `00:DB62` |
| Trail | +$11 | 1 | Facing copied before body correction. | `07:C04E`, `03:EAE0` |
| Trail | +$12 | 1 | Display selector. | `03:EAF5` |
| Trail | +$1A | 4 | Signed velocity pair. | `07:C084`, `07:C08A`, `00:D9B4`, `00:D9CA` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:EB18` | `C3 EB` | `03` | `03:EBC3` | `03:EB05` | Action $10. |
| `07:B842` | `B8 C9 08` | encoded | `08:C9B8` | `07:B841` | First direct request. |
| `07:B878` | `B8 C9 08` | encoded | `08:C9B8` | `07:B877` | Each moving rise. |
| `07:B87C` | `21 C0` | `07` | `07:C021` | `07:B87B` | Ascent trail. |
| `07:B8AA` | `6F BE` | `07` | `07:BE6F` | `07:B8A9` | Direct record table. |
| `07:B8C0` | `79 BE` | `07` | `07:BE79` | `07:B8BF` | Staging table. |
| `07:B98E` | `C6 BD` | `07` | `07:BDC6` | `07:B98D` | Submit the current part. |
| `07:B9CB` | `AF D9 00` | encoded | `00:D9AF` | `07:B9CA` | Dive motion. |
| `07:B9D1` | `03 E3 08` | encoded | `08:E303` | `07:B9D0` | Queue without a new command. |
| `07:BE4D` | `03 E3 08` | encoded | `08:E303` | `07:BE4C` | Queue all three parts. |
| `07:B9D5` | `21 C0` | `07` | `07:C021` | `07:B9D4` | Dive trail. |
| `07:BA1C` | `C6 BD` | `07` | `07:BDC6` | `07:BA1B` | Resume rotation. |
| `07:C033` | `97 DA 00` | encoded | `00:DA97` | `07:C032` | Search forty headers. |
| `07:B697` | `5E CD 08` | encoded | `08:CD5E` | `07:B696` | Correct the body only. |
| `03:EBC8` | `5C DB 00` | encoded | `00:DB5C` | `03:EBC7` | Retire a small object. |
| `03:EBD0` | `AF D9 00` | encoded | `00:D9AF` | `03:EBCF` | Child motion. |
| `03:EBD4` | `59 D8 00` | encoded | `00:D859` | `03:EBD3` | Submit the moving record. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `05:A453` | `02A453` | `08:C9F9`, `08:CA19`, `08:CA04`, `08:CA2F` | 6 | 6 | 1 + 2 + 1 + 2 | 36 | Operand `05:0000`, first byte index 42067. Direct transfer headers. Size, source, bank and destination. |
| `05:A4A4` | `02A4A4` | `08:CAF9`, `08:CB09` | 1 | 3 | 1 + 2 | 3 | Operand `05:0000`, first byte index 42148. Selector 2. Staging length and source offset. |
| `05:A4A8` | `02A4A8` | `08:CB13` | 1 | 2 | 2 | 2 | Operand `05:0004`, first byte index 42148. Selector 2. Terminal bit and destination. |
| `05:A4AA` | `02A4AA` | `08:CAF9`, `08:CB09` | 1 | 3 | 1 + 2 | 3 | Operand `05:0000`, first byte index 42154. Selector 3. Staging length and source offset. |
| `05:A4AE` | `02A4AE` | `08:CB13` | 1 | 2 | 2 | 2 | Operand `05:0004`, first byte index 42154. Selector 3. Terminal bit and destination. |
| `06:E82F` | `03682F` | `03:EAD0`, `03:EAF7`, `03:EAFC`, `03:EAF2` | 1 | 4 | 1 + 1 + 1 + 1 | 4 | Operand `06:E7EF`, first byte index 64. Preset $10. Resource key, group, script and queue selector. |
| `06:B158` | `033158` | `08:E31C`, `08:E322`, `08:E328`, `08:E32E`, `08:E334`, `08:E33A`, `08:E303`, `08:E309` | 1 | 8 | 1 + 1 + 1 + 1 + 1 + 1 + 1 + 1 | 8 | Operand `06:B150`, first byte index 8. Transfer selector eight. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:B81D

Select the rising frame and move on subsequent visits.

```asm
; Source    M   X   Instruction       Interpretation
07:B81D   8   8   LDA $0F
07:B81F   8   8   BPL $07:B846      ; Stay here until the negative script control.
07:B821   8   8   LDA #$06
07:B823   8   8   STA $03
07:B825   8   8   JSL $08CB42
07:B829   8   8   AND #$1F
07:B82B   8   8   CLC
07:B82C   8   8   ADC #$10
07:B82E   8   8   STA $33           ; The controlled seed gives 47.
07:B830   8   8   REP #$20
07:B832  16   8   STZ $3E           ; Clear both rotation-rate bytes.
07:B834  16   8   LDA #$0400
07:B837  16   8   STA $1C           ; Four pixels upward per turn.
07:B839  16   8   SEP #$20
07:B83B   8   8   LDA #$01
07:B83D   8   8   JSL $08C690
07:B841   8   8   JSL $08C9B8       ; Direct selector-two transfer on 31.
07:B845   8   8   RTS
```

### 07:B84B

Countdown and normal-health exit.

```asm
; Source    M   X   Instruction       Interpretation
07:B84B   8   8   DEC $33
07:B84D   8   8   BNE $07:B86F      ; The movement tail also runs on the transition visit.
07:B84F   8   8   LDA $3A
07:B851   8   8   LSR A
07:B852   8   8   BCS $07:B860
07:B854   8   8   LDX #$08          ; Select the diving action.
07:B856   8   8   LDA $0C
07:B858   8   8   BNE $07:B862
07:B85A   8   8   LDA $27
07:B85C   8   8   CMP #$0A
07:B85E   8   8   BCS $07:B862
```

### 07:B862

Advance before placing the child.

```asm
; Source    M   X   Instruction       Interpretation
07:B862   8   8   STX $02
07:B864   8   8   STZ $03
07:B866   8   8   REP #$20
07:B868  16   8   LDA #$0001
07:B86B  16   8   STA $3E           ; Change the rate to one on 78.
07:B86D  16   8   SEP #$20
07:B86F   8   8   JSL $00DA02       ; Only integer Y will be copied to a new slot.
07:B873   8   8   LDA #$80
07:B875   8   8   TSB $17           ; Request a fresh direct queue.
07:B877   8   8   JSL $08C9B8
07:B87B   8   8   JMP $C021         ; The caller still has to sweep the body.
```

### 07:B899

Switch from direct queue to rotation on 79.

```asm
; Source    M   X   Instruction       Interpretation
07:B899   8   8   LDA #$0A
07:B89B   8   8   STA $03
07:B89D   8   8   LDA #$2F
07:B89F   8   8   STA $16           ; Group $2F.
07:B8A1   8   8   LDA #$01
07:B8A3   8   8   JSL $08C690
07:B8A7   8   8   STZ $18
07:B8A9   8   8   JSR $BE6F         ; Select $A44B.
07:B8AC   8   8   JSL $08C9B8       ; One last direct frame.
07:B8B0   8   8   STZ $0B
07:B8B2   8   8   STZ $3F
07:B8B4   8   8   REP #$20
07:B8B6  16   8   STZ $3B           ; Angle zero.
07:B8B8  16   8   LDA #$0001
07:B8BB  16   8   STA $3E
07:B8BD  16   8   SEP #$20
07:B8BF   8   8   JMP $BE79         ; The staged table is $A49C.
```

### 07:B8C2

The animation can advance between requests.

```asm
; Source    M   X   Instruction       Interpretation
07:B8C2   8   8   LDA $0F
07:B8C4   8   8   BPL $07:B8CA
07:B8C6   8   8   LDA #$02
07:B8C8   8   8   STA $03
07:B8CA   8   8   JSL $08C673       ; Frames two, three and three during the first batch.
07:B8CE   8   8   JMP $BDC6         ; Submit the current part only.
```

### 07:BE6F

Direct record table.

```asm
; Source    M   X   Instruction       Interpretation
07:BE6F   8   8   REP #$20
07:BE71  16   8   LDA #$A44B
07:BE74  16   8   STA $31           ; Set the low word for DBR $05.
07:BE76  16   8   SEP #$20
07:BE78   8   8   RTS
```

### 07:BE79

Staged record table.

```asm
; Source    M   X   Instruction       Interpretation
07:BE79   8   8   REP #$20
07:BE7B  16   8   LDA #$A49C
07:BE7E  16   8   STA $31           ; The same field now addresses a different table.
07:BE80  16   8   SEP #$20
07:BE82   8   8   RTS
```

### 08:C9B8

Build direct queue records from the active selector.

```asm
; Source    M   X   Instruction       Interpretation
08:C9B8   8   8   PHP
08:C9B9   8   8   SEP #$30
08:C9BB   8   8   LDA $17
08:C9BD   8   8   BPL $08:C9B6
08:C9BF   8   8   AND #$7F
08:C9C1   8   8   STA $17
08:C9C3   8   8   PEA $0605
08:C9C6   8   8   PLB               ; DBR $05.
08:C9C7   8   8   REP #$30
08:C9C9  16  16   LDA $10
08:C9CB  16  16   AND #$00FF
08:C9CE  16  16   ASL A
08:C9CF  16  16   TAX
08:C9D0  16  16   LDA $7F8000,X
08:C9D4  16  16   STA $0000
08:C9D7  16  16   LDA $17
08:C9D9  16  16   AND #$00FF
08:C9DC  16  16   ASL A
08:C9DD  16  16   TAY
08:C9DE  16  16   CLC
08:C9DF  16  16   LDA ($31),Y       ; Table $A44B with byte index four.
08:C9E1  16  16   ADC $31
08:C9E3  16  16   TAX
08:C9E4  16  16   LDA $00A4
08:C9E7  16  16   AND #$00FF
08:C9EA  16  16   TAY
08:C9EB  16  16   SEP #$20
08:C9ED   8  16   LDA $0000,X
08:C9F0   8  16   BEQ $08:CA59
08:C9F2   8  16   SEP #$20
08:C9F4   8  16   LDA #$80
08:C9F6   8  16   STA $0500,Y
08:C9F9   8  16   LDA $0000,X       ; First record at $A453. Size contributes to the queue budget.
08:C9FC   8  16   LSR A
08:C9FD   8  16   CLC
08:C9FE   8  16   ADC $1F38
08:CA01   8  16   STA $1F38
08:CA04   8  16   LDA $0003,X       ; Direct records include a bank byte.
08:CA07   8  16   STA $0507,Y
08:CA0A   8  16   LDA $0000,X
08:CA0D   8  16   REP #$21
08:CA0F  16  16   AND #$00FF
08:CA12  16  16   ASL A
08:CA13  16  16   ASL A
08:CA14  16  16   ASL A
08:CA15  16  16   ASL A
08:CA16  16  16   STA $0503,Y       ; Each queue entry describes 192 bytes.
08:CA19  16  16   LDA $0001,X       ; The rise increments by 192 between records.
08:CA1C  16  16   CLC
08:CA1D  16  16   ADC $0000
08:CA20  16  16   STA $0505,Y
08:CA23  16  16   LDA $17
08:CA25  16  16   AND #$FF00
08:CA28  16  16   LSR A
08:CA29  16  16   LSR A
08:CA2A  16  16   LSR A
08:CA2B  16  16   LSR A
08:CA2C  16  16   STA $0002
08:CA2F  16  16   LDA $0004,X       ; Destination with bit fifteen set on the sixth.
08:CA32  16  16   BMI $08:CA47
08:CA34  16  16   CLC
08:CA35  16  16   ADC $0002
08:CA38  16  16   STA $0501,Y
08:CA3B  16  16   TYA
08:CA3C  16  16   ADC #$0008
08:CA3F  16  16   TAY
08:CA40  16  16   TXA
08:CA41  16  16   ADC #$0006        ; Advance six bytes.
08:CA44  16  16   TAX
08:CA45  16  16   BRA $08:C9F2
```

### 08:CA47

Write the last direct request.

```asm
; Source    M   X   Instruction       Interpretation
08:CA47  16  16   AND #$7FFF
08:CA4A  16  16   CLC
08:CA4B  16  16   ADC $0002
08:CA4E  16  16   STA $0501,Y
08:CA51  16  16   SEP #$20
08:CA53   8  16   TYA
08:CA54   8  16   ADC #$08
08:CA56   8  16   STA $00A4         ; Publish a 48-byte queue.
08:CA59   8  16   PLB
08:CA5A   8  16   PLP
```

### 08:CAC6

Select the staged record on a rotating visit.

```asm
; Source    M   X   Instruction       Interpretation
08:CAC6   8   8   PHP
08:CAC7   8   8   SEP #$30
08:CAC9   8   8   LDA $17
08:CACB   8   8   AND #$7F
08:CACD   8   8   STA $17
08:CACF   8   8   PEA $0605
08:CAD2   8   8   PLB               ; DBR $05.
08:CAD3   8   8   REP #$30
08:CAD5  16  16   LDA $10
08:CAD7  16  16   AND #$00FF
08:CADA  16  16   ASL A
08:CADB  16  16   TAX
08:CADC  16  16   LDA $7F8000,X
08:CAE0  16  16   STA $0000
08:CAE3  16  16   LDA $17
08:CAE5  16  16   AND #$00FF
08:CAE8  16  16   ASL A
08:CAE9  16  16   TAY
08:CAEA  16  16   CLC
08:CAEB  16  16   LDA ($31),Y       ; Index four or six relative to $A49C.
08:CAED  16  16   ADC $31
08:CAEF  16  16   TAX
08:CAF0  16  16   SEP #$20
08:CAF2   8  16   LDA $0000,X
08:CAF5   8  16   BEQ $08:CB3F
08:CAF7   8  16   SEP #$20
08:CAF9   8  16   LDA $0000,X       ; X points to $A4A4 or $A4AA.
08:CAFC   8  16   REP #$21
08:CAFE  16  16   AND #$00FF
08:CB01  16  16   ASL A
08:CB02  16  16   ASL A
08:CB03  16  16   ASL A
08:CB04  16  16   ASL A
08:CB05  16  16   DEC A
08:CB06  16  16   STA $0002
08:CB09  16  16   LDA $0001,X       ; Offsets $0900 and $0D80.
08:CB0C  16  16   CLC
08:CB0D  16  16   ADC $0000
08:CB10  16  16   STA $0004
08:CB13  16  16   LDA $0004,X       ; Destination carries the terminal bit.
08:CB16  16  16   BMI $08:CB2E
```

### 08:CB2E

Staging address and length.

```asm
; Source    M   X   Instruction       Interpretation
08:CB2E  16  16   AND #$7FFF
08:CB31  16  16   TAY               ; Destination $6600.
08:CB32  16  16   PHB
08:CB33  16  16   PHX
08:CB34  16  16   LDX $0004
08:CB37  16  16   LDA $0002         ; Last index 1151.
08:CB3A  16  16   MVN $7F,$00       ; Both records use the same destination and count.
08:CB3D  16  16   PLX
08:CB3E  16  16   PLB
08:CB3F  16  16   PLB
08:CB40  16  16   PLP
```

### 07:B948

Select the velocity on 176, then request part zero.

```asm
; Source    M   X   Instruction       Interpretation
07:B948   8   8   LDA $0000
07:B94B   8   8   CMP $34
07:B94D   8   8   BNE $07:B98D      ; Only a matching heading selects dive motion.
07:B94F   8   8   LDA #$08
07:B951   8   8   STA $03           ; Action eight, substep eight.
07:B953   8   8   REP #$20
07:B955  16   8   LDA $05
07:B957  16   8   STA $0000
07:B95A  16   8   LDA $08
07:B95C  16   8   STA $0002
07:B95F  16   8   LDA $09DD
07:B962  16   8   STA $0004
07:B965  16   8   LDA $09E0
07:B968  16   8   STA $0006
07:B96B  16   8   JSL $00CC51
07:B96F  16   8   LDA $0000
07:B972  16   8   LSR A
07:B973  16   8   LSR A
07:B974  16   8   TAX
07:B975  16   8   STX $33           ; Time to target.
07:B977  16   8   LDA $34
07:B979  16   8   AND #$00FF
07:B97C  16   8   ASL A
07:B97D  16   8   ASL A
07:B97E  16   8   TAX
07:B97F  16   8   LDA $F324,X
07:B982  16   8   ASL A
07:B983  16   8   STA $1A           ; Horizontal speed plus or minus 850.
07:B985  16   8   LDA $F326,X
07:B988  16   8   ASL A
07:B989  16   8   STA $1C           ; Upward speed minus 568.
07:B98B  16   8   SEP #$20
07:B98D   8   8   JMP $BDC6         ; Angle 164, no complete queue yet.
```

### 07:BDC6

Submit current parameters and queue after part two.

```asm
; Source    M   X   Instruction       Interpretation
07:BDC6   8   8   JSL $08CAC6       ; Stage the current selector.
07:BDCA   8   8   LDA $3B
07:BDCC   8   8   STA $7F80         ; Angle low byte.
07:BDCF   8   8   LDA $3C
07:BDD1   8   8   STA $7F81
07:BDD4   8   8   STZ $7F82
07:BDD7   8   8   LDA #$18
07:BDD9   8   8   STA $7F83         ; Pivot X 24.
07:BDDC   8   8   STZ $7F84
07:BDDF   8   8   STZ $7F85
07:BDE2   8   8   LDA #$18
07:BDE4   8   8   STA $7F86         ; Pivot Y 24.
07:BDE7   8   8   STZ $7F87
07:BDEA   8   8   STZ $7F88
07:BDED   8   8   LDA #$30
07:BDEF   8   8   STA $7F89         ; Width 48.
07:BDF2   8   8   STZ $7F8A
07:BDF5   8   8   STZ $7F8B
07:BDF8   8   8   LDA #$30
07:BDFA   8   8   STA $7F8C         ; Height 48.
07:BDFD   8   8   STZ $7F8D
07:BE00   8   8   STZ $7F8E
07:BE03   8   8   LDA #$00
07:BE05   8   8   STA $7F8F
07:BE08   8   8   LDA #$10
07:BE0A   8   8   STA $7F90
07:BE0D   8   8   STZ $7F91
07:BE10   8   8   LDA #$00
07:BE12   8   8   STA $7F92
07:BE15   8   8   LDA #$10
07:BE17   8   8   STA $7F93
07:BE1A   8   8   STZ $7F94
07:BE1D   8   8   LDA #$10
07:BE1F   8   8   STA $7F96
07:BE22   8   8   STZ $7F97
07:BE25   8   8   LDX $3D
07:BE27   8   8   LDA $C62C,X       ; Part selects one of three offsets.
07:BE2A   8   8   STA $7F95
07:BE2D   8   8   LDA #$07
07:BE2F   8   8   LDX #$01
07:BE31   8   8   LDY #$00
07:BE33   8   8   JSL $7E2680       ; Observe the eight parameter writes before handoff.
07:BE37   8   8   LDA $3D
07:BE39   8   8   CLC
07:BE3A   8   8   ADC #$03
07:BE3C   8   8   JSL $08E39B       ; Result copy intercepted. The CPU call selects 3, 4 or 5.
07:BE40   8   8   INC $3D
07:BE42   8   8   LDA $3D
07:BE44   8   8   CMP #$03
07:BE46   8   8   BNE $07:BE6E      ; Part zero on 176 and part one on 232 stop here.
07:BE48   8   8   STZ $3D
07:BE4A   8   8   LDX #$08
07:BE4C   8   8   JSL $08E303       ; Part two reaches this on 175 and 233.
07:BE50   8   8   REP #$20
07:BE52  16   8   LDA $3B
07:BE54  16   8   STA $0000
07:BE57  16   8   SEC
07:BE58  16   8   SBC $3E
07:BE5A  16   8   AND #$01FF
07:BE5D  16   8   STA $3B           ; Store the next angle only after publishing the queue.
07:BE5F  16   8   SEP #$20
07:BE61   8   8   LDA $3C
07:BE63   8   8   CMP $0001
07:BE66   8   8   BEQ $07:BE6E
```

### 07:B990

Apply the last movement and queue before leaving the dive.

```asm
; Source    M   X   Instruction       Interpretation
07:B990   8   8   LDA $2B
07:B992   8   8   BNE $07:B998      ; Last wall result is read on 230.
07:B994   8   8   DEC $33
07:B996   8   8   BNE $07:B9CA
07:B998   8   8   INC $0B
07:B99A   8   8   LDA $0B
07:B99C   8   8   CMP #$02
07:B99E   8   8   BCS $07:B9C4
07:B9A0   8   8   LDA #$02
07:B9A2   8   8   STA $03
07:B9A4   8   8   REP #$20
07:B9A6  16   8   LDA #$0018
07:B9A9  16   8   STA $3E           ; High rate byte clears, low rate remains 24.
07:B9AB  16   8   SEP #$20
07:B9AD   8   8   LDA $27
07:B9AF   8   8   AND #$3F
07:B9B1   8   8   LSR A
07:B9B2   8   8   LSR A
07:B9B3   8   8   LSR A
07:B9B4   8   8   TAX
07:B9B5   8   8   LDA $C62F,X
07:B9B8   8   8   STA $0000
07:B9BB   8   8   JSL $08CB42
07:B9BF   8   8   AND $0000
07:B9C2   8   8   BNE $07:B9CA
07:B9C4   8   8   LDA #$0A
07:B9C6   8   8   STA $02           ; The next dispatch opens the shell.
07:B9C8   8   8   STZ $03
07:B9CA   8   8   JSL $00D9AF       ; Still move on this visit.
07:B9CE   8   8   LDX #$08
07:B9D0   8   8   JSL $08E303       ; From 177 through 230 submit every source pair without new rotation requests.
07:B9D4   8   8   JMP $C021         ; Reserve another child even on the final movement visit.
```

### 08:E303

The moving and complete-part paths share the six transfers.

```asm
; Source    M   X   Instruction       Interpretation
08:E303   8   8   LDA $B156,X       ; Both callers supply X=8.
08:E306   8   8   STA $0006
08:E309   8   8   LDA $B157,X
08:E30C   8   8   STA $0007
08:E30F   8   8   LDY $00A4
08:E312   8   8   LDA #$00
08:E314   8   8   STA $0000
08:E317   8   8   LDA #$70
08:E319   8   8   STA $0001
08:E31C   8   8   LDA $B150,X       ; Six records.
08:E31F   8   8   STA $0002
08:E322   8   8   LDA $B151,X
08:E325   8   8   STA $0010
08:E328   8   8   LDA $B152,X
08:E32B   8   8   STA $0011
08:E32E   8   8   LDA $B153,X
08:E331   8   8   STA $0012
08:E334   8   8   LDA $B154,X
08:E337   8   8   STA $0004
08:E33A   8   8   LDA $B155,X
08:E33D   8   8   STA $0005
08:E340   8   8   REP #$20
08:E342  16   8   LDA $0004
08:E345  16   8   LSR A
08:E346  16   8   LSR A
08:E347  16   8   LSR A
08:E348  16   8   LSR A
08:E349  16   8   LSR A
08:E34A  16   8   STA $0008
08:E34D  16   8   SEP #$20
08:E34F   8   8   LDA #$80
08:E351   8   8   STA $0500,Y
08:E354   8   8   LDA $0010
08:E357   8   8   STA $0505,Y       ; First source is $7F:C040.
08:E35A   8   8   LDA $0011
08:E35D   8   8   STA $0506,Y
08:E360   8   8   LDA $0012
08:E363   8   8   STA $0507,Y
08:E366   8   8   LDA $1F38
08:E369   8   8   CLC
08:E36A   8   8   ADC $0008
08:E36D   8   8   STA $1F38         ; Six times six units.
08:E370   8   8   REP #$20
08:E372  16   8   LDA $0000
08:E375  16   8   STA $0501,Y
08:E378  16   8   LDA $0004
08:E37B  16   8   STA $0503,Y       ; Each record describes 192 bytes.
08:E37E  16   8   CLC
08:E37F  16   8   LDA $0010
08:E382  16   8   ADC $0006
08:E385  16   8   STA $0010         ; Next source is 256 bytes higher.
08:E388  16   8   SEP #$20
08:E38A   8   8   INC $0001
08:E38D   8   8   TYA
08:E38E   8   8   CLC
08:E38F   8   8   ADC #$08
08:E391   8   8   TAY
08:E392   8   8   DEC $0002
08:E395   8   8   BNE $08:E34F
08:E397   8   8   STY $00A4         ; Publish 48 bytes of queue metadata.
08:E39A   8   8   RTL
```

### 07:B9E2

Open after the final moving visit.

```asm
; Source    M   X   Instruction       Interpretation
07:B9E2   8   8   LDA #$02
07:B9E4   8   8   STA $03
07:B9E6   8   8   REP #$20
07:B9E8  16   8   LDA #$0020
07:B9EB  16   8   STA $3E           ; Rate 32 on 231.
07:B9ED  16   8   STZ $1C           ; No vertical motion.
07:B9EF  16   8   SEP #$20
07:B9F1   8   8   RTS
```

### 07:B9F2

Threshold after the next advance.

```asm
; Source    M   X   Instruction       Interpretation
07:B9F2   8   8   REP #$21
07:B9F4  16   8   LDA $3B
07:B9F6  16   8   ADC #$0020
07:B9F9  16   8   AND #$01FF
07:B9FC  16   8   CMP #$0040        ; A stored angle of four is accepted on 246.
07:B9FF  16   8   SEP #$20
07:BA01   8   8   BCS $07:BA1B
07:BA03   8   8   LDA #$04
07:BA05   8   8   STA $03
07:BA07   8   8   LDA #$40
07:BA09   8   8   TRB $3A
07:BA0B   8   8   JSR $BE83         ; Restore the exposed group.
07:BA0E   8   8   LDA $2B
07:BA10   8   8   BIT #$04
07:BA12   8   8   BNE $07:BA1A
07:BA14   8   8   LDA #$09
07:BA16   8   8   JSL $08C690       ; Start frame 21 before dropping to the floor.
07:BA1A   8   8   RTS
```

### 07:BA1B

Continue the partial rotation.

```asm
; Source    M   X   Instruction       Interpretation
07:BA1B   8   8   JMP $BDC6         ; Part one, angle 164, on visit 232.
```

### 07:C021

Two motion tails use the same small-slot search.

```asm
; Source    M   X   Instruction       Interpretation
07:C021   8   8   LDA $09CC
07:C024   8   8   BIT #$01
07:C026   8   8   BNE $07:C08F      ; Skip every odd visit.
07:C028   8   8   BIT #$1E
07:C02A   8   8   BNE $07:C032
07:C02C   8   8   LDA #$0B
07:C02E   8   8   JSL $00851E
07:C032   8   8   JSL $00DA97       ; Search before the regular small pass.
```

### 00:DA97

Search forty small headers.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8   8   REP #$30
00:DA99  16  16   LDX #$1818
00:DA9C  16  16   LDA $0000,X       ; Read a two-byte header.
00:DA9F  16  16   BEQ $00:DAFF
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18        ; Last slot is $1CF8.
00:DAAA  16  16   BCC $00:DA9C
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; A slot retiring later in this visit cannot help.
00:DAB0   8  16   RTL
```

### 07:C036

Write the trail while the body still has its uncorrected coordinates.

```asm
; Source    M   X   Instruction       Interpretation
07:C036   8  16   BNE $07:C08D      ; A failed request is lost.
07:C038   8  16   INC $0000,X       ; Slot status one.
07:C03B   8  16   LDA #$10
07:C03D   8  16   STA $000A,X
07:C040   8  16   STA $000B,X       ; Preset $10.
07:C043   8  16   LDA #$10
07:C045   8  16   STA $0002,X       ; Action $10 is independent of the preset.
07:C048   8  16   LDA $11           ; The current display facing is copied from +$11.
07:C04A   8  16   AND #$F9
07:C04C   8  16   ORA #$02
07:C04E   8  16   STA $0011,X
07:C051   8  16   REP #$20
07:C053  16  16   LDA $05
07:C055  16  16   STA $0005,X       ; Store the two integer X bytes only.
07:C058  16  16   LDA $08
07:C05A  16  16   STA $0008,X       ; Store integer Y, retaining the earlier fraction.
07:C05D  16  16   LDA $3B
07:C05F  16  16   CLC
07:C060  16  16   ADC $3E           ; Use the low nine bits of angle plus rate.
07:C062  16  16   AND #$01FF
07:C065  16  16   LSR A
07:C066  16  16   LSR A
07:C067  16  16   LSR A
07:C068  16  16   LSR A
07:C069  16  16   SEP #$20
07:C06B   8  16   BIT $39           ; Horizontal velocity uses +$39 independently of +$11.
07:C06D   8  16   BVS $07:C075
07:C06F   8  16   EOR #$FF
07:C071   8  16   INC A
07:C072   8  16   CLC
07:C073   8  16   ADC #$20
07:C075   8  16   REP #$20
07:C077  16  16   CLC
07:C078  16  16   ADC #$0010        ; Opposite sector.
07:C07B  16  16   AND #$001F
07:C07E  16  16   ASL A
07:C07F  16  16   ASL A
07:C080  16  16   TAY
07:C081  16  16   LDA $F324,Y
07:C084  16  16   STA $001A,X       ; Signed horizontal velocity.
07:C087  16  16   LDA $F326,Y
07:C08A  16  16   STA $001C,X       ; Signed upward velocity.
07:C08D  16  16   SEP #$30
07:C08F   8   8   RTS
```

### 07:B696

Body correction and submission follow the action.

```asm
; Source    M   X   Instruction       Interpretation
07:B696   8   8   JSL $08CD5E       ; Y 549 becomes 550 on 64. X 5406 becomes 5410 in the left dive on 230.
07:B69A   8   8   LDA $11
07:B69C   8   8   AND #$3F
07:B69E   8   8   ORA $39
07:B6A0   8   8   STA $11           ; Only now refresh the display facing.
07:B6A2   8   8   JML $00D859       ; Queue the corrected position.
```

### 00:D008

The later small-object pass.

```asm
; Source    M   X   Instruction       Interpretation
00:D008   8   8   REP #$20
00:D00A  16   8   LDA #$1818        ; Start at $1818.
00:D00D  16   8   TCD
00:D00E  16   8   SEP #$30
00:D010   8   8   LDA $00
00:D012   8   8   BEQ $00:D01F
00:D014   8   8   LDA #$80
00:D016   8   8   TRB $0E
00:D018   8   8   LDA $0A
00:D01A   8   8   ASL A
00:D01B   8   8   TAX
00:D01C   8   8   JSR ($F653,X)     ; ID $10.
00:D01F   8   8   REP #$21
00:D021  16   8   TDC
00:D022  16   8   ADC #$0020
00:D025  16   8   CMP #$1D18
00:D028  16   8   BCC $00:D00D      ; Forty possible visits.
00:D02A  16   8   SEP #$30
00:D02C   8   8   RTS
```

### 03:EAC3

The new trail initializes without display.

```asm
; Source    M   X   Instruction       Interpretation
03:EAC3   8   8   LDA $01
03:EAC5   8   8   BNE $03:EB03      ; Initialized slots dispatch by action.
03:EAC7   8   8   INC $01
03:EAC9   8   8   LDA $0B
03:EACB   8   8   STZ $0B           ; Clear the preset.
03:EACD   8   8   ASL A
03:EACE   8   8   ASL A
03:EACF   8   8   TAY
03:EAD0   8   8   LDA $E7EF,Y       ; Y is 64.
03:EAD3   8   8   TAX
03:EAD4   8   8   LDA #$02
03:EAD6   8   8   STA $7F82FE
03:EADA   8   8   LDA $7F8200,X
03:EADE   8   8   STA $18
03:EAE0   8   8   LDA $11
03:EAE2   8   8   BIT #$0E
03:EAE4   8   8   BNE $03:EAF2      ; The published attribute already contains bit one.
```

### 03:EAF2

Set the submission queue and initial frame.

```asm
; Source    M   X   Instruction       Interpretation
03:EAF2   8   8   LDA $E7F2,Y
03:EAF5   8   8   STA $12           ; Display selector six.
03:EAF7   8   8   LDA $E7F0,Y
03:EAFA   8   8   STA $16           ; Group $2E.
03:EAFC   8   8   LDA $E7F1,Y
03:EAFF   8   8   JML $08C690       ; Stop after starting the script.
```

### 03:EB03

Action dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:EB03   8   8   LDX $02
03:EB05   8   8   JMP ($EB08,X)     ; Offset 16.
```

### 03:EBC3

Previous terminal bit, advance, move and submit.

```asm
; Source    M   X   Instruction       Interpretation
03:EBC3   8   8   LDA $0F
03:EBC5   8   8   BPL $03:EBCB      ; The terminal bit set on movement eight is consumed one visit later.
03:EBC7   8   8   JML $00DB5C       ; Retire before submitting.
```

### 03:EBCB

Advance before submission.

```asm
; Source    M   X   Instruction       Interpretation
03:EBCB   8   8   JSL $08C673
03:EBCF   8   8   JSL $00D9AF       ; Advance the position even on the first submission.
03:EBD3   8   8   JML $00D859       ; The packer receives eight moving positions.
```

### 00:D9AF

Add horizontal and subtract upward speed.

```asm
; Source    M   X   Instruction       Interpretation
00:D9AF   8   8   PHP
00:D9B0   8   8   REP #$21
00:D9B2  16   8   LDA $04           ; The old X fraction can cross an integer boundary.
00:D9B4  16   8   ADC $1A
00:D9B6  16   8   STA $04
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06
00:D9C3   8   8   STA $06
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07           ; The old Y fraction is independent.
00:D9CA  16   8   SBC $1C
00:D9CC  16   8   STA $07           ; The first reused slot reaches Y 639 rather than the cleared control at 638.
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

### 00:DB5C

Clear the header and display flag words only.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20
00:DB5E  16   8   STZ $00
00:DB60  16   8   STZ $02           ; Neither coordinate is touched.
00:DB62  16   8   STZ $0E           ; The next trail initializes with no active submission.
00:DB64  16   8   SEP #$20
00:DB66   8   8   RTL
```

## Sources

- `docs/parity/native-snail-shell/trail.md`
- `docs/parity/native-snail-shell/README.md`
- `docs/parity/native-code/x2/x2-shared-07c021.md`
- `docs/parity/native-code/x2/x2-service-07bdc6.md`
- `docs/parity/native-code/x2/x2-shared-07b990.md`
- `docs/parity/native-code/x2/x2-shared-07b89d.md`
- `docs/parity/native-code/x2/x2-service-00d25a.md`
- `XSharp.Bosses.X2/Controllers/CrystalSnailControl.cs`
- `XSharp.Bosses.X2/CrystalSnail.cs`
- `XSharp.Bosses.X2/CrystalSnailShot.cs`
- `XSharp.Bosses.X2/CrystalSnailAtlas.cs`
- `tools/parity/test_x2_snail_trail.py`

## Open questions

- Both directions use stage six, controlled actor positions and a fixed rush input for visits zero and one. The tests run the weapon, body, foreground and small-slot passes through idle. The multiplier returns the unsigned product of the two port writes. Display processing stops at the CPU requests.
- During the rise, selector two passes through the direct queue at $08:C9B8. During rotation, selectors two and three select distinct staging offsets using $08:CAC6. The program supplies the same center and size. Source selection, queue ranges and CPU commands say nothing about the contents of a device result.
- On visits 177 through 230 the three most recent request angles are 164, 188 and 188. An angle of 164 for all three requires two more calls. Neither the visit-176 partial update nor the one on 232 uses the complete-transfer path.
- Every other visit during motion requests a child. First compare the visit-32 initialization and 33 pack, then change either stored fraction at 42. Compare uncorrected versus corrected Y at 64 and X at 230. The final submission at 238 precedes both the body group change at 246 and landing at 278.
