# X2 — B61. Morgun firing path, two near releases and the third slot

Entry $02:BB7D at file $013B7D. M8/X8 and DBR=$06, D at the selected actor. With random word one, marker 76 takes the firing path. The first horizontal position difference against the non-firing run occurs before either actor stops to shoot. The firing script then requests three allocations. The third reaches the first two bytes of the aim table as a Y word. It consumes a slot but is outside the camera before its first movement.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Morgun | +$36 | 1 | Firing branch chosen before motion begins. | `02:B9FE`, `02:BA27` |
| Morgun | +$37 | 1 | Preparation or recovery visits left. | `02:BA4A`, `02:BB1D`, `02:BBE9`, `02:BBF0` |
| Morgun | +$38 | 1 | Locked remapped direction. | `02:BB5B`, `02:BBA8` |
| Morgun | +$39 | 2 | Byte offset read as a word at release. | `02:BB5D`, `02:BB5F`, `02:BBB8`, `02:BBD4` |
| Projectile indexed by X | +$0B | 1 | Direction after signed adjustment. | `02:BBAA` |
| Projectile indexed by X | +$05 | 2 | Integer X. The prior fraction remains. | `02:BBC6` |
| Projectile indexed by X | +$08 | 2 | Integer Y. The prior fraction remains. | `02:BBCF` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `02:BB15` | `1D BB` | `02` | `02:BB1D` | `02:BB12` | Prepare. |
| `02:BB17` | `6A BB` | `02` | `02:BB6A` | `02:BB12` | Release. |
| `02:BB19` | `D9 BB` | `02` | `02:BBD9` | `02:BB12` | Recovery animation. |
| `02:BB1B` | `F0 BB` | `02` | `02:BBF0` | `02:BB12` | Final timer. |
| `02:BB2C` | `6A DD 08` | encoded | `08:DD6A` | `02:BB2B` | Left-facing aim. |
| `02:BB3B` | `6A DD 08` | encoded | `08:DD6A` | `02:BB3A` | Right-facing aim. |
| `02:BB6B` | `73 C6 08` | encoded | `08:C673` | `02:BB6A` | Advance the marker. |
| `02:BB88` | `1C DB 00` | encoded | `00:DB1C` | `02:BB87` | Try to reserve a slot. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:C80E` | `03480E` | `08:CE89` | 1 | 1 | 1 | 1 | Operand `06:0009`, first byte index 51205. Vertical inset read on the upper edge probe at visit 20. |
| `06:C822` | `034822` | `08:CE89` | 1 | 1 | 1 | 1 | Operand `06:0009`, first byte index 51225. Vertical inset read on the upper edge probe at visit 20. |
| `06:C891` | `034891` | `02:BBBA` | 3 | 2 | 2 | 6 | Three X words. The last also serves as the first Y word. |
| `06:C895` | `034895` | `02:BBC9` | 3 | 2 | 2 | 6 | Three Y words. The last also contains the first two aim codes. |
| `06:C899` | `034899` | `02:BB58` | 32 | 1 | 1 | 32 | Remapped directions. All 32 byte indexes occur in the two-facing sector controls. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 02:B9FC

Select the program that determines the next terrain descriptor.

```asm
; Source    M   X   Instruction       Interpretation
02:B9FC   8   8   LDA #$09
02:B9FE   8   8   LDX $36
02:BA00   8   8   BEQ $02:BA04      ; With seed $0D37 use nine at marker 76.
02:BA02   8   8   LDA #$0A          ; With seed one use ten, starting on the same visit two.
02:BA04   8   8   JSL $08C690
02:BA08   8   8   LDA #$02
02:BA0A   8   8   STA $03           ; Both now test terrain every walk update.
02:BA0C   8   8   RTS
```

### 02:BA0D

The two visits first separate inside this sweep.

```asm
; Source    M   X   Instruction       Interpretation
02:BA0D   8   8   JSR $BC28
02:BA10   8   8   JSL $08CD5E       ; Before correction on 21 both positions, both fractions and both speeds are equal.
02:BA14   8   8   LDA $2B           ; Only the wider left sample has bit two after the sweep.
02:BA16   8   8   BIT #$04
02:BA18   8   8   BEQ $02:BA21
02:BA1A   8   8   LDA #$04
02:BA1C   8   8   STA $02
02:BA1E   8   8   STZ $03
02:BA20   8   8   RTS
```

### 08:CE59

Choose the leading edge from the signed horizontal step.

```asm
; Source    M   X   Instruction       Interpretation
08:CE59   8  16   LDY $20,X         ; Descriptor $C805 or $C819. X holds the actor and D is zero.
08:CE5B   8  16   LDA $0005,Y       ; The terrain record begins at offset five.
08:CE5E   8  16   BIT $11,X
08:CE60   8  16   BVC $08:CE65
08:CE62   8  16   EOR #$FF
08:CE64   8  16   INC A
08:CE65   8  16   BIT $00
08:CE67   8  16   BPL $08:CE6F
08:CE69   8  16   SEC
08:CE6A   8  16   SBC $0007,Y       ; After subtracting the radius the left offset is -9 or -8.
08:CE6D   8  16   BRA $08:CE73
```

### 08:CE73

Try center, upper and lower edge in order.

```asm
; Source    M   X   Instruction       Interpretation
08:CE73   8  16   STA $29,X
08:CE75   8  16   LDA $0006,Y       ; Center Y zero at $C805 and -1 at $C819.
08:CE78   8  16   STA $2A,X
08:CE7A   8  16   JSR $CEB5         ; At (2639,297) material $3B stops the search.
08:CE7D   8  16   BNE $08:CEA5
08:CE7F   8  16   LDY $20,X
08:CE81   8  16   LDA $0006,Y
08:CE84   8  16   SEC
08:CE85   8  16   SBC $0008,Y
08:CE88   8  16   CLC
08:CE89   8  16   ADC $0009,Y       ; The vertical inset is a separate byte at offset nine.
08:CE8C   8  16   STA $2A,X
08:CE8E   8  16   JSR $CEB5         ; The second test for $C819 is (2640,286) on visit 21.
08:CE91   8  16   BNE $08:CEA5
08:CE93   8  16   LDY $20,X
08:CE95   8  16   LDA $0006,Y
08:CE98   8  16   CLC
08:CE99   8  16   ADC $0008,Y
08:CE9C   8  16   SEC
08:CE9D   8  16   SBC $0009,Y
08:CEA0   8  16   STA $2A,X
08:CEA2   8  16   JSR $CEB5         ; The last test is (2640,306). All three return zero.
08:CEA5   8  16   REP #$30
08:CEA7  16  16   RTS
```

### 08:CEB5

Read the material under the leading point.

```asm
; Source    M   X   Instruction       Interpretation
08:CEB5   8  16   JSR $CB6F
08:CEB8   8  16   LDY $05,X         ; The control captures A here before the service overwrites the scratch coordinates.
08:CEBA   8  16   STY $10
08:CEBC   8  16   LDY $08,X
08:CEBE   8  16   STY $12
08:CEC0   8  16   STA $2D,X
08:CEC2   8  16   STX $2C
08:CEC4   8  16   AND #$3F          ; Six-bit material selector.
08:CEC6   8  16   ASL A
```

### 02:BA25

Set up the wall response.

```asm
; Source    M   X   Instruction       Interpretation
02:BA25   8   8   LDA #$00
02:BA27   8   8   LDX $36
02:BA29   8   8   BEQ $02:BA2D
02:BA2B   8   8   LDA #$01          ; Select one for the firing branch.
02:BA2D   8   8   JSL $08C690
02:BA31   8   8   LDA #$04
02:BA33   8   8   STA $03           ; At marker 76 the wall wait begins on 22.
02:BA35   8   8   RTS
```

### 02:BA42

Enter fire mode with a full preparation timer.

```asm
; Source    M   X   Instruction       Interpretation
02:BA42   8   8   LDA #$02
02:BA44   8   8   JSL $08C690       ; Program two starts on 64.
02:BA48   8   8   LDA #$1E
02:BA4A   8   8   STA $37           ; Thirty remaining. The first decrement is on 65.
02:BA4C   8   8   LDA #$06
02:BA4E   8   8   STA $02           ; Fire mode.
02:BA50   8   8   STZ $03
02:BA52   8   8   RTS
```

### 02:BB10

Choose the fire step.

```asm
; Source    M   X   Instruction       Interpretation
02:BB10   8   8   LDX $03
02:BB12   8   8   JMP ($BB15,X)     ; Byte offsets select four bank-two words.
```

### 02:BB1D

Finish preparation and choose the left-facing fold.

```asm
; Source    M   X   Instruction       Interpretation
02:BB1D   8   8   DEC $37
02:BB1F   8   8   BNE $02:BB65      ; On non-expiry still advance the script.
02:BB21   8   8   LDA #$03
02:BB23   8   8   JSL $08C690       ; Set program three before computing aim.
02:BB27   8   8   BIT $11
02:BB29   8   8   BVS $02:BB3A
02:BB2B   8   8   JSL $08DD6A       ; At marker 76 on 94 the held player gives sector five.
02:BB2F   8   8   BIT #$10
02:BB31   8   8   BEQ $02:BB57      ; Direct sectors zero through fifteen.
02:BB33   8   8   AND #$0F
02:BB35   8   8   EOR #$0F
02:BB37   8   8   INC A             ; Sectors 16 through 31 use 32 minus sector.
02:BB38   8   8   BRA $02:BB57
```

### 08:DD6A

Snapshot integer coordinates.

```asm
; Source    M   X   Instruction       Interpretation
08:DD6A   8   8   PHP
08:DD6B   8   8   REP #$20
08:DD6D  16   8   LDA $05           ; At the two vents X 2648 and Y 298.
08:DD6F  16   8   STA $0000
08:DD72  16   8   LDA $08
08:DD74  16   8   STA $0002
08:DD77  16   8   LDA $09DD         ; Held player X 2752.
08:DD7A  16   8   STA $0004
08:DD7D  16   8   LDA $09E0         ; Held player Y 214.
08:DD80  16   8   STA $0006
08:DD83  16   8   BRA $08:DD88
```

### 02:BB3A

Right-facing vertical exception above.

```asm
; Source    M   X   Instruction       Interpretation
02:BB3A   8   8   JSL $08DD6A
02:BB3E   8   8   CMP #$00
02:BB40   8   8   BNE $02:BB46
02:BB42   8   8   LDA #$1E          ; Sector zero selects code 30 without a lookup.
02:BB44   8   8   BRA $02:BB5B
```

### 02:BB46

Right-facing vertical exception below.

```asm
; Source    M   X   Instruction       Interpretation
02:BB46   8   8   CMP #$10
02:BB48   8   8   BNE $02:BB4E
02:BB4A   8   8   LDA #$16          ; Sector sixteen selects code 22 without a lookup.
02:BB4C   8   8   BRA $02:BB5B
```

### 02:BB4E

Fold the remaining right-facing sectors and finish both paths.

```asm
; Source    M   X   Instruction       Interpretation
02:BB4E   8   8   BIT #$10
02:BB50   8   8   BNE $02:BB57      ; Sectors 17 through 31 index the table directly.
02:BB52   8   8   EOR #$0F
02:BB54   8   8   INC A
02:BB55   8   8   ORA #$10          ; Sectors one through fifteen use 32 minus sector.
02:BB57   8   8   TAX
02:BB58   8   8   LDA $C899,X       ; Across both facings all 32 indexed bytes are exercised.
02:BB5B   8   8   STA $38           ; Lock until the next attack.
02:BB5D   8   8   STZ $39
02:BB5F   8   8   STZ $3A           ; Both bytes of the muzzle offset now read zero.
02:BB61   8   8   LDA #$02
02:BB63   8   8   STA $03
02:BB65   8   8   JSL $08C673       ; Advance the just-started program on the lock visit.
02:BB69   8   8   RTS
```

### 02:BB6A

Test the high bit before the request bit.

```asm
; Source    M   X   Instruction       Interpretation
02:BB6A   8   8   JSL $08C673
02:BB6E   8   8   LDA $0F
02:BB70   8   8   BPL $02:BB7D      ; Nonnegative markers take the release check.
02:BB72   8   8   LDA #$04
02:BB74   8   8   JSL $08C690       ; The terminal marker starts program four on 121.
02:BB78   8   8   LDA #$04
02:BB7A   8   8   STA $03
02:BB7C   8   8   RTS
```

### 08:C673

An unexpired frame keeps its marker.

```asm
; Source    M   X   Instruction       Interpretation
08:C673   8   8   PHP
08:C674   8   8   PHB
08:C675   8   8   SEP #$30
08:C677   8   8   DEC $13           ; On 99 frame ten has two remaining before DEC.
08:C679   8   8   BNE $08:C6D8      ; One remains. Marker five is still set.
```

### 02:BB7D

Request once per eligible visit, including the second visit of frame ten.

```asm
; Source    M   X   Instruction       Interpretation
02:BB7D   8   8   BIT #$01          ; Bit zero on 95, 98 and 99.
02:BB7F   8   8   BEQ $02:BBD8
02:BB81   8   8   LDA #$39
02:BB83   8   8   JSL $00851E       ; Command request precedes every reservation, even on exhaustion.
02:BB87   8   8   JSL $00DB1C       ; The returned X is wide on both paths.
```

### 00:DB1C

Search eight projectile slots.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8   8   REP #$30
00:DB1E  16  16   LDX #$1318
00:DB21  16  16   LDA $0000,X       ; Read a word. An inactive byte with phase one is still occupied.
00:DB24  16  16   BEQ $00:DAFF      ; A zero word returns via $DAFF.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518
00:DB2F  16  16   BCC $00:DB21      ; Advancing to a subsequent candidate leaves carry clear.
00:DB31  16  16   SEP #$20          ; X is $1518 and Z clears after loading one.
00:DB33   8  16   LDA #$01
00:DB35   8  16   RTL
```

### 00:DAFF

Signal an available slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Narrow A, leave X wide, set Z and preserve carry.
00:DB01   8  16   RTL
```

### 02:BB8B

Write the angle and the two integer coordinates.

```asm
; Source    M   X   Instruction       Interpretation
02:BB8B   8  16   BNE $02:BBD2      ; On failure skip all child writes.
02:BB8D   8  16   INC $0000,X
02:BB90   8  16   LDA #$0E
02:BB92   8  16   STA $000A,X       ; Projectile ID $0E.
02:BB95   8  16   LDA $18
02:BB97   8  16   STA $0018,X
02:BB9A   8  16   LDA $16
02:BB9C   8  16   STA $0016,X
02:BB9F   8  16   LDA $39
02:BBA1   8  16   BIT $11
02:BBA3   8  16   BVC $02:BBA8      ; A left-facing actor adds the index. Right-facing negates it.
02:BBA5   8  16   EOR #$FF
02:BBA7   8  16   INC A
02:BBA8   8  16   ADC $38           ; Incoming carry is zero at all eight successful slot positions.
02:BBAA   8  16   STA $000B,X
02:BBAD   8  16   LDA $11
02:BBAF   8  16   EOR #$40          ; Invert the facing bit before signing the muzzle X word.
02:BBB1   8  16   STA $0011,X
02:BBB4   8  16   ASL A
02:BBB5   8  16   ASL A
02:BBB6   8  16   REP #$20
02:BBB8  16  16   LDY $39           ; Y takes byte offsets zero, two and four as a word.
02:BBBA  16  16   LDA $C891,Y       ; Offset four reads the first vertical displacement as horizontal -25.
02:BBBD  16  16   BCS $02:BBC3
02:BBBF  16  16   EOR #$FFFF
02:BBC2  16  16   INC A
02:BBC3  16  16   CLC
02:BBC4  16  16   ADC $05
02:BBC6  16  16   STA $0005,X       ; Do not replace fraction +$04.
02:BBC9  16  16   LDA $C895,Y       ; Offset four reads $C899 as a word, giving +771.
02:BBCC  16  16   CLC
02:BBCD  16  16   ADC $08
02:BBCF  16  16   STA $0008,X       ; Do not replace fraction +$07.
```

### 02:BBD2

Advance the muzzle offset even on failure.

```asm
; Source    M   X   Instruction       Interpretation
02:BBD2  16  16   SEP #$30          ; A16/X16 on the success path shown. Failure enters the same SEP with A8/X16.
02:BBD4   8   8   INC $39           ; Two increments. A blocked first try still leaves two for the next visit.
02:BBD6   8   8   INC $39
02:BBD8   8   8   RTS
```

### 02:BBD9

Wait for the recovery marker.

```asm
; Source    M   X   Instruction       Interpretation
02:BBD9   8   8   JSL $08C673
02:BBDD   8   8   LDA $0F
02:BBDF   8   8   BPL $02:BBEF
02:BBE1   8   8   LDA #$02
02:BBE3   8   8   JSL $08C690
02:BBE7   8   8   LDA #$0F
02:BBE9   8   8   STA $37           ; At marker 76 on 133 start a 15-visit wait.
02:BBEB   8   8   LDA #$06
02:BBED   8   8   STA $03
02:BBEF   8   8   RTS
```

### 02:BBF0

Resume the walk.

```asm
; Source    M   X   Instruction       Interpretation
02:BBF0   8   8   DEC $37
02:BBF2   8   8   BNE $02:BC00
02:BBF4   8   8   JSR $BC44         ; On 148 use the old direction to set retreat speeds.
02:BBF7   8   8   LDA $11
02:BBF9   8   8   EOR #$40
02:BBFB   8   8   STA $11           ; Turn before drawing the next action.
02:BBFD   8   8   JMP $BC0D
```

### 02:BC00

Nonterminal recovery updates.

```asm
; Source    M   X   Instruction       Interpretation
02:BC00   8   8   JSL $08C673       ; Advance while time remains.
02:BC04   8   8   RTS
```

## Sources

- `tools/parity/native_notes/x2-shared-02b982.json`
- `tools/parity/native_notes/x2-shared-02cb81.json`
- `docs/parity/native-morgun/README.md`
- `docs/parity/native-morgun/vents.md`
- `docs/parity/native-code/x2/x2-actor-morgun.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/enemies/native/review/X2-Morgun.md`
- `XSharp.Enemies.X2/Enemies/Functional/Morgun.cs`
- `XSharp.Enemies.Common/ContentEnemy.cs`
- `XSharpShared/Engine/Enemies/Native/NativeSpriteAnimation.cs`
- `XSharp.Tests/X2MorgunReviewTests.cs`
- `tools/parity/test_x2_morgun_fire.py`

## Open questions

- At marker 76 on visit 21 both actor paths reach (2648,297) with fractions (224,112) and speeds (-448,-352). Incoming marker ten selects $C805 and a center probe at (2639,297) hits material $3B. The actor stops at X 2649. Marker eleven selects $C819 and all three probes at X 2640 miss. That actor stops at (2648,298) on 22. Flipping only bit zero of the incoming marker swaps the corrections for both seeds and on both approaches. XSharp 999a448e switches the script in Morgun.cs:108 but returns the same collision box in ContentEnemy.cs:97-100. This control isolates the effect of the terrain descriptor before weapon release.
- The firing actor waits through visit 64 before decrementing a 30-visit timer. Visit 94 locks sector five to code three with the player at (2752,214). The upper pipe ignites on 96. The lower pipe has no ignition through the turn on 148. All 32 sectors have independent tests on both actor facings. The right-facing vertical exceptions use codes 30 and 22. Moving the player after selection leaves the aim unchanged.
- Visits 95, 98 and 99 request the command and try the eight-slot pool. The third attempt still sees the same bit on frame ten. Offset four reads horizontal -25 and vertical +771. On 100 the third slot initializes. On 101 the range check releases it before movement. In the paired right-facing run, marker 70 occupies $1398 for its third shot on 132. This forces marker 71 to use $13D8 that same visit. On 135 it can reuse $1398.
- XSharp 999a448e Morgun.FireControl tests the retained marker and can also reach the third attempt. The existing managed test stops after the second. FireOne uses the global entity count as its capacity gate and adds offsets to the actor origin. The CPU uses a dedicated eight-record pool, writes only the integer words, and preserves any prior fractional bytes in the chosen slot. Both success and failure controls advance the index. The observations cover command and slot writes only. They do not imply a third visible flame.
