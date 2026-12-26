# X1 — Two requests for player action $3C and actor $67's grip offsets

X1 USA v1.0, $84:A026 at headerless file offset $022026. Actor $66 requests the alternate player pose when the primary floor bit arrives. Actor $67 reaches the same setter through a different route, on exactly marker $50 after ticking selector $18. Markers with bit six bind the player's integer coordinates to the actor. Their low nibble is a byte offset, not an ordinal. This connects the stage-nine partner states in x1-actor-64 and x1-actor-66 to the one-time player latch described by x1-service-819588.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$02 | 2 | Actor $67 action $16 and substate. | `83:E866`, `83:EC91`, `83:ECDC`, `83:ED0E`, `83:ED45`, `83:ED73`, `83:EDA6`, `83:EDD1`, `83:EE18`, `83:EE3D` |
| Actor direct page | +$0F | 1 | Actor $67 marker. Sign, bit six and exact value $50 have separate meanings. | `83:ED6D`, `83:EDCB`, `83:EDE8`, `83:EED0` |
| Actor direct page | +$1A | 2 | Horizontal velocity, signed 8.8. | `83:ECCD`, `83:ECF1`, `83:ED77`, `83:ED7B`, `83:EDD9` |
| Actor direct page | +$33 | 1 | Horizontal grip sign from bit six. | `83:ED20`, `83:ED41`, `83:EDA8`, `83:EEDC` |
| Actor direct page | +$34 | 1 | Approach delay 120 and partner countdown 60. | `83:ECFF`, `83:ED08`, `83:EE12`, `83:EE37` |
| Actor $66 direct page | +$03 | 1 | Actor $66 phase $0E substate. | `88:D672`, `88:D70A` |
| Low WRAM | $1F40 | 1 | Actor $67 publishes $10. | `83:EE3F` |
| Low WRAM | $1F42 | 1 | Reciprocal release. | `83:EE47` |
| Low WRAM | $1F49 | 1 | Cleared on actor $66 ground admission. | `88:D70C` |
| D = $0BA8 | +$02 | 2 | Action and one-time latch. | `84:A028`, `84:A02B`, `81:829C`, `81:8F29`, `81:8F2D` |
| D = $0BA8 | +$05 | 2 | Integer X. | `83:ECAA`, `83:ED2D`, `83:EEE6` |
| D = $0BA8 | +$08 | 2 | Integer Y. | `83:EEFA` |
| D = $0BA8 | +$2B | 1 | Primary contact bit two. | `88:D701` |
| D = $0BA8 | +$31 | 2 | Alternate-family word. | `81:8F34`, `81:8F38` |
| Group $66 at $AF:CF96 | +$0000 | 2 | Selector $00. Add the word to the group base for $AF:CFA0. Initial duration 8, marker $80 and image $00. | `81:8F3C` |
| Group $A4 at $AF:CF96 | +$0000 | 2 | Selector $00. Add the word to the group base for $AF:CFA0. Initial duration 8, marker $80 and image $00. | `81:8F3C` |
| Group $52 at $AF:C600 | +$0028 | 2 | Selector $14. Add the word to the group base for $AF:C768. Initial duration 8, marker $00 and image $00. | `83:ED4F`, `83:ED7F`, `83:EDAC` |
| Group $52 at $AF:C600 | +$002E | 2 | Selector $17. Add the word to the group base for $AF:C7B6. Initial duration 6, marker $44 and image $3A. | `83:ED4F`, `83:ED7F`, `83:EDAC` |
| Group $52 at $AF:C600 | +$0030 | 2 | Selector $18. Add the word to the group base for $AF:C7D6. Initial duration 6, marker $42 and image $20. | `83:ED4F`, `83:ED7F`, `83:EDAC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:82DD` | `29 8F` | `81` | `81:8F29` | `81:829E` | Player action $3C. |
| `88:D67B` | `01 D7` | `88` | `88:D701` | `88:D674` | Actor $66 substate four. |
| `83:E8DC` | `91 EC` | `83` | `83:EC91` | `83:E868` | Actor $67 action $16. |
| `83:EC96` | `A8 EC` | `83` | `83:ECA8` | `83:EC93` | Offset $00. Entry. |
| `83:EC98` | `08 ED` | `83` | `83:ED08` | `83:EC93` | Offset $02. Delay. |
| `83:EC9A` | `2B ED` | `83` | `83:ED2B` | `83:EC93` | Offset $04. Approach. |
| `83:EC9C` | `69 ED` | `83` | `83:ED69` | `83:EC93` | Offset $06. Grip. |
| `83:EC9E` | `95 ED` | `83` | `83:ED95` | `83:EC93` | Offset $08. Carry. |
| `83:ECA0` | `C7 ED` | `83` | `83:EDC7` | `83:EC93` | Offset $0A. Release pose. |
| `83:ECA2` | `F6 ED` | `83` | `83:EDF6` | `83:EC93` | Offset $0C. Return. |
| `83:ECA4` | `37 EE` | `83` | `83:EE37` | `83:EC93` | Offset $0E. Countdown. |
| `83:ECA6` | `47 EE` | `83` | `83:EE47` | `83:EC93` | Offset $10. Wait. |
| `88:D710` | `26 A0 84` | encoded | `84:A026` | `88:D70F` | Request $3C. |
| `83:E810` | `7D 82 82` | encoded | `82:827D` | `83:E80F` | Shared group and attributes. |
| `83:ECD6` | `07 8F 84` | encoded | `84:8F07` | `83:ECD5` | Pose selection. |
| `83:ECFA` | `7F 88 80` | encoded | `80:887F` | `83:ECF9` | Issue command $F6 with Y three. |
| `83:ED04` | `07 8F 84` | encoded | `84:8F07` | `83:ED03` | Pose selection. |
| `83:ED27` | `07 8F 84` | encoded | `84:8F07` | `83:ED26` | Pose selection. |
| `83:ED50` | `07 8F 84` | encoded | `84:8F07` | `83:ED4F` | Start selector $14. |
| `83:ED55` | `3E 82 82` | encoded | `82:823E` | `83:ED54` | Horizontal motion. |
| `83:ED59` | `EA 8E 84` | encoded | `84:8EEA` | `83:ED58` | Pose advance. |
| `83:ED65` | `A2 88 80` | encoded | `80:88A2` | `83:ED64` | Position-dependent request. |
| `83:ED6A` | `EA 8E 84` | encoded | `84:8EEA` | `83:ED69` | Pose advance. |
| `83:ED80` | `07 8F 84` | encoded | `84:8F07` | `83:ED7F` | Selector $17. |
| `83:ED84` | `CE EE` | `83` | `83:EECE` | `83:ED83` | Apply the new first marker's grip offset. |
| `83:ED89` | `61 A0 84` | encoded | `84:A061` | `83:ED88` | Reassert player action $30 on each admitted visit. |
| `83:ED92` | `CE EE` | `83` | `83:EECE` | `83:ED91` | Apply grip offset. |
| `83:ED96` | `EA 8E 84` | encoded | `84:8EEA` | `83:ED95` | Pose advance. |
| `83:EDAD` | `07 8F 84` | encoded | `84:8F07` | `83:EDAC` | Install selector $18. |
| `83:EDB1` | `3E 82 82` | encoded | `82:823E` | `83:EDB0` | Still move on the transition visit. |
| `83:EDC1` | `A2 88 80` | encoded | `80:88A2` | `83:EDC0` | CPU request. |
| `83:EDC5` | `CE EE` | `83` | `83:EECE` | `83:EDC4` | Follow after horizontal movement. |
| `83:EDC8` | `EA 8E 84` | encoded | `84:8EEA` | `83:EDC7` | Tick the newly chosen sequence on subsequent visits. |
| `83:EDE2` | `07 8F 84` | encoded | `84:8F07` | `83:EDE1` | Pose selection. |
| `83:EDEF` | `26 A0 84` | encoded | `84:A026` | `83:EDEE` | Request player $3C before updating coordinates. |
| `83:EDF3` | `CE EE` | `83` | `83:EECE` | `83:EDF2` | Marker $50 selects byte offset zero. |
| `83:EE1D` | `07 8F 84` | encoded | `84:8F07` | `83:EE1C` | Pose selection. |
| `83:EE23` | `3E 82 82` | encoded | `82:823E` | `83:EE22` | Still move horizontally on the snap visit. |
| `83:EE27` | `EA 8E 84` | encoded | `84:8EEA` | `83:EE26` | Pose advance. |
| `83:EE33` | `A2 88 80` | encoded | `80:88A2` | `83:EE32` | CPU request on either low bit. |
| `83:EE43` | `EA 8E 84` | encoded | `84:8EEA` | `83:EE42` | Pose advance. |
| `81:8F30` | `AA 95` | `81` | `81:95AA` | `81:8F2F` | Select $66 or $A4 from helmet bit zero and update three armor records. |
| `81:8F3D` | `07 8F 84` | encoded | `84:8F07` | `81:8F3C` | Start selector zero at $AF:CFA0. |
| `AF:A132` | `96 CF AF` | encoded | `AF:CF96` | `81:8F3C` | Group $66. Each selector addresses a relative word from this base. |
| `AF:A1EC` | `96 CF AF` | encoded | `AF:CF96` | `81:8F3C` | Group $A4. Each selector addresses a relative word from this base. |
| `AF:A0F6` | `00 C6 AF` | encoded | `AF:C600` | `83:ED4F` | Group $52. Each selector addresses a relative word from this base. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:A6B0` | `0326B0` | `82:828A`, `82:828F` | 1 | 2 | 1 + 1 | 2 | Operand `86:A5E4`, first byte index 204. Actor $67 initializer. Group $52 and attribute lookup index. |
| `86:D7F4` | `0357F4` | `83:EED6` | 6 | 2 | 2 | 12 | X magnitudes by even marker nibble 0 through 10. Values 45, 41, 22, 46, 22 and 22. |
| `86:D7F5` | `0357F5` | `83:EEE9` | 6 | 2 | 2 | 12 | Signed Y deltas 9, 3, -4, 21, -5 and -6. The final read reaches $D800 but ignores that high byte. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 88:D672

Actor $66 phase $0E.

```asm
; Source    M   X   Instruction       Interpretation
88:D672   8   8   LDX $03
88:D674   8   8   JMP ($D677,X)     ; Substate dispatcher.
```

### 88:D701

Offset four, after the approach and wait in x1-actor-66.

```asm
; Source    M   X   Instruction       Interpretation
88:D701   8   8   LDA $0BD3
88:D704   8   8   BIT #$04          ; Test bit two of player +$2B alone.
88:D706   8   8   BEQ $88:D713
88:D708   8   8   LDA #$06
88:D70A   8   8   STA $03           ; Advance to six only on support.
88:D70C   8   8   STZ $1F49         ; Release the encounter latch.
88:D70F   8   8   JSL $84A026       ; Request $3C.
88:D713   8   8   RTS
```

### 83:E80F

Actor $67 ordinary initialization.

```asm
; Source    M   X   Instruction       Interpretation
83:E80F   8   8   JSL $82827D       ; Shared group and attributes.
```

### 82:827D

Shared actor initializer. D is the actor, DBR $86, M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28
82:8285   8   8   LDA $0A           ; Actor ID $67 gives X=$CC.
82:8287   8   8   DEC A
82:8288   8   8   ASL A
82:8289   8   8   TAX
82:828A   8   8   LDA $A5E4,X
82:828D   8   8   STA $16           ; Group $52.
82:828F   8   8   LDA $A5E5,X
82:8292   8   8   TAX               ; Use the following byte for the attribute lookup.
82:8293   8   8   LDA $7F8200,X
82:8297   8   8   STA $18
82:8299   8   8   LDA $7F8300,X
82:829D   8   8   STA $11
82:829F   8   8   STZ $30
82:82A1   8   8   REP #$20
82:82A3  16   8   STZ $1A           ; Clear both velocity words and accelerations.
82:82A5  16   8   STZ $1C
82:82A7  16   8   STZ $1E
82:82A9  16   8   SEP #$20
82:82AB   8   8   RTL
```

### 83:E866

Actor $67 action dispatcher from x1-actor-64.

```asm
; Source    M   X   Instruction       Interpretation
83:E866   8   8   LDX $02
83:E868   8   8   JSR ($E8C6,X)     ; Action offset $16 reaches this sequence.
```

### 83:EC91

Action $16.

```asm
; Source    M   X   Instruction       Interpretation
83:EC91   8   8   LDX $03
83:EC93   8   8   JMP ($EC96,X)     ; Nine offsets indexed by +$03.
```

### 83:ECA8

Entry with player X below 2736.

```asm
; Source    M   X   Instruction       Interpretation
83:ECA8   8   8   REP #$20
83:ECAA  16   8   LDA $0BAD
83:ECAD  16   8   CMP #$0AB0
83:ECB0  16   8   SEP #$20
83:ECB2   8   8   BCS $83:ECDA      ; At or above 2736 take the delayed approach.
83:ECB4   8   8   LDA #$0C
83:ECB6   8   8   STA $03           ; Skip the entire grip and select offset twelve.
83:ECB8   8   8   REP #$30
83:ECBA  16  16   LDY #$0040
83:ECBD  16  16   LDX #$0178
83:ECC0  16  16   LDA $05
83:ECC2  16  16   CMP #$0B30        ; Move toward 2864.
83:ECC5  16  16   BCC $83:ECCD
83:ECC7  16  16   LDY #$0000
83:ECCA  16  16   LDX #$FE88
83:ECCD  16  16   STX $1A           ; Horizontal speed plus or minus $0178.
83:ECCF  16  16   SEP #$30
83:ECD1   8   8   STY $33           ; Store the associated facing mask.
83:ECD3   8   8   LDA #$00
83:ECD5   8   8   JSL $848F07
83:ECD9   8   8   RTS
```

### 83:ECDA

Delayed approach.

```asm
; Source    M   X   Instruction       Interpretation
83:ECDA   8   8   LDA #$02
83:ECDC   8   8   STA $03
83:ECDE   8   8   REP #$31
83:ECE0  16  16   LDX #$0178
83:ECE3  16  16   LDA $0BAD
83:ECE6  16  16   CLC
83:ECE7  16  16   ADC #$0020
83:ECEA  16  16   CMP $05           ; Choose movement toward player X plus 32.
83:ECEC  16  16   BCS $83:ECF1
83:ECEE  16  16   LDX #$FE88
83:ECF1  16  16   STX $1A
83:ECF3  16  16   SEP #$30
83:ECF5   8   8   LDY #$03
83:ECF7   8   8   LDA #$F6
83:ECF9   8   8   JSL $80887F       ; Issue command $F6 with Y three.
83:ECFD   8   8   LDA #$78
83:ECFF   8   8   STA $34           ; Delay 120 visits.
83:ED01   8   8   LDA #$02
83:ED03   8   8   JSL $848F07
83:ED07   8   8   RTS
```

### 83:ED08

Offset two.

```asm
; Source    M   X   Instruction       Interpretation
83:ED08   8   8   DEC $34           ; Predecrement.
83:ED0A   8   8   BNE $83:ED2A
83:ED0C   8   8   LDA #$04
83:ED0E   8   8   STA $03           ; Advance to four.
83:ED10   8   8   REP #$21
83:ED12  16   8   LDX #$40
83:ED14  16   8   LDA $0BAD
83:ED17  16   8   ADC #$0020
83:ED1A  16   8   CMP $05
83:ED1C  16   8   BCS $83:ED20
83:ED1E  16   8   LDX #$00
83:ED20  16   8   STX $33           ; Recompute facing from current coordinates without recomputing velocity.
83:ED22  16   8   SEP #$20
83:ED24   8   8   LDA #$00
83:ED26   8   8   JSL $848F07
83:ED2A   8   8   RTS
```

### 83:ED2B

Offset four.

```asm
; Source    M   X   Instruction       Interpretation
83:ED2B   8   8   REP #$21
83:ED2D  16   8   LDA $0BAD
83:ED30  16   8   ADC #$0020
83:ED33  16   8   SEC
83:ED34  16   8   SBC $05
83:ED36  16   8   CLC
83:ED37  16   8   ADC #$0008
83:ED3A  16   8   CMP #$0010        ; Accept player X plus 32 minus actor X from minus eight through plus seven.
83:ED3D  16   8   SEP #$20
83:ED3F   8   8   BCS $83:ED54
83:ED41   8   8   STZ $33           ; Clear facing.
83:ED43   8   8   LDA #$06
83:ED45   8   8   STA $03
83:ED47   8   8   STA $30           ; Set substate and contact gate to six.
83:ED49   8   8   LDA #$02
83:ED4B   8   8   STA $12
83:ED4D   8   8   LDA #$14
83:ED4F   8   8   JSL $848F07       ; Start selector $14.
83:ED53   8   8   RTS
```

### 83:ED54

Still outside.

```asm
; Source    M   X   Instruction       Interpretation
83:ED54   8   8   JSL $82823E       ; Horizontal motion.
83:ED58   8   8   JSL $848EEA
83:ED5C   8   8   LDA $0F
83:ED5E   8   8   AND #$03          ; Test low two bits after ticking.
83:ED60   8   8   BEQ $83:ED68
83:ED62   8   8   ORA #$38
83:ED64   8   8   JSL $8088A2       ; Position-dependent request.
83:ED68   8   8   RTS
```

### 83:ED69

Offset six.

```asm
; Source    M   X   Instruction       Interpretation
83:ED69   8   8   JSL $848EEA
83:ED6D   8   8   BIT $0F           ; Test N and V after ticking.
83:ED6F   8   8   BPL $83:ED86
83:ED71   8   8   LDA #$08
83:ED73   8   8   STA $03           ; Negative sets offset eight.
83:ED75   8   8   LDA #$88
83:ED77   8   8   STA $1A
83:ED79   8   8   LDA #$FE
83:ED7B   8   8   STA $1B           ; Set horizontal speed to -376 subpixels.
83:ED7D   8   8   LDA #$17
83:ED7F   8   8   JSL $848F07       ; Selector $17.
83:ED83   8   8   JMP $EECE         ; Apply the new first marker's grip offset.
```

### 83:ED86

Nonnegative.

```asm
; Source    M   X   Instruction       Interpretation
83:ED86   8   8   BVC $83:ED94      ; Skip if bit six clear.
83:ED88   8   8   JSL $84A061       ; Reassert player action $30 on each admitted visit.
83:ED8C   8   8   LDA #$40
83:ED8E   8   8   STA $0C11         ; Force player facing bit six.
83:ED91   8   8   JSR $EECE         ; Apply grip offset.
83:ED94   8   8   RTS
```

### 83:ED95

Offset eight.

```asm
; Source    M   X   Instruction       Interpretation
83:ED95   8   8   JSL $848EEA
83:ED99   8   8   REP #$20
83:ED9B  16   8   LDA $05
83:ED9D  16   8   CMP #$0AD0        ; Compare actor X with 2768 before movement.
83:EDA0  16   8   SEP #$20
83:EDA2   8   8   BCS $83:EDB0
83:EDA4   8   8   LDA #$0A
83:EDA6   8   8   STA $03           ; Below threshold enter offset ten.
83:EDA8   8   8   STZ $33
83:EDAA   8   8   LDA #$18
83:EDAC   8   8   JSL $848F07       ; Install selector $18.
83:EDB0   8   8   JSL $82823E       ; Still move on the transition visit.
83:EDB4   8   8   LDA $0F
83:EDB6   8   8   AND #$30          ; Make a position-dependent request from bits four and five.
83:EDB8   8   8   BEQ $83:EDC4
83:EDBA   8   8   LSR A
83:EDBB   8   8   LSR A
83:EDBC   8   8   LSR A
83:EDBD   8   8   LSR A
83:EDBE   8   8   ORA #$38
83:EDC0   8   8   JSL $8088A2       ; CPU request.
83:EDC4   8   8   JMP $EECE         ; Follow after horizontal movement.
```

### 83:EDC7

Offset ten. Offset eight installed selector $18 without ticking it.

```asm
; Source    M   X   Instruction       Interpretation
83:EDC7   8   8   JSL $848EEA       ; Tick the newly chosen sequence on subsequent visits.
83:EDCB   8   8   BIT $0F
83:EDCD   8   8   BPL $83:EDE6      ; Negative takes priority, even with V set.
83:EDCF   8   8   LDA #$0C
83:EDD1   8   8   STA $03           ; Enter offset twelve.
83:EDD3   8   8   LDA #$40
83:EDD5   8   8   STA $33
83:EDD7   8   8   LDA #$78
83:EDD9   8   8   STA $1A
83:EDDB   8   8   LDA #$01
83:EDDD   8   8   STA $1B           ; Move right at +376 on subsequent visits.
83:EDDF   8   8   LDA #$00
83:EDE1   8   8   JSL $848F07
83:EDE5   8   8   RTS
```

### 83:EDE6

Nonnegative.

```asm
; Source    M   X   Instruction       Interpretation
83:EDE6   8   8   BVC $83:EDF5      ; Bit six must be present.
83:EDE8   8   8   LDA $0F
83:EDEA   8   8   CMP #$50          ; Exact byte equality.
83:EDEC   8   8   BNE $83:EDF2
83:EDEE   8   8   JSL $84A026       ; Request player $3C before updating coordinates.
83:EDF2   8   8   JMP $EECE         ; Marker $50 selects byte offset zero.
```

### 83:EDF5

Unbound.

```asm
; Source    M   X   Instruction       Interpretation
83:EDF5   8   8   RTS               ; Leave player position unchanged.
```

### 83:EDF6

Offset twelve closes the gap to the countdown in x1-actor-64.

```asm
; Source    M   X   Instruction       Interpretation
83:EDF6   8   8   REP #$20
83:EDF8  16   8   LDA $05
83:EDFA  16   8   SEC
83:EDFB  16   8   SBC #$0B30
83:EDFE  16   8   BPL $83:EE04
83:EE00  16   8   EOR #$FFFF
83:EE03  16   8   INC A
83:EE04  16   8   CMP #$0002        ; Absolute difference from 2864 below two.
83:EE07  16   8   BCS $83:EE20
83:EE09  16   8   LDA #$0B30
83:EE0C  16   8   STA $05           ; Snap integer X, retaining the fraction.
83:EE0E  16   8   SEP #$20
83:EE10   8   8   LDA #$3C
83:EE12   8   8   STA $34           ; Arm 60.
83:EE14   8   8   STZ $33
83:EE16   8   8   LDA #$0E
83:EE18   8   8   STA $03           ; Offset fourteen.
83:EE1A   8   8   LDA #$16
83:EE1C   8   8   JSL $848F07
83:EE20   8   8   SEP #$20
83:EE22   8   8   JSL $82823E       ; Still move horizontally on the snap visit.
83:EE26   8   8   JSL $848EEA
83:EE2A   8   8   LDA $0F
83:EE2C   8   8   AND #$03
83:EE2E   8   8   BEQ $83:EE36
83:EE30   8   8   ORA #$38
83:EE32   8   8   JSL $8088A2       ; CPU request on either low bit.
83:EE36   8   8   RTS
```

### 83:EE37

Offset fourteen.

```asm
; Source    M   X   Instruction       Interpretation
83:EE37   8   8   DEC $34           ; Predecrement.
83:EE39   8   8   BNE $83:EE42
83:EE3B   8   8   LDA #$10
83:EE3D   8   8   STA $03
83:EE3F   8   8   STA $1F40         ; On expiry publish $10 to the partner.
83:EE42   8   8   JSL $848EEA
83:EE46   8   8   RTS
```

### 83:EE47

Offset sixteen.

```asm
; Source    M   X   Instruction       Interpretation
83:EE47   8   8   LDA $1F42
83:EE4A   8   8   BEQ $83:EE50
83:EE4C   8   8   LDA #$04          ; A nonzero reciprocal signal selects release.
83:EE4E   8   8   STA $01
83:EE50   8   8   RTS
```

### 83:EECE

Integer player grip position.

```asm
; Source    M   X   Instruction       Interpretation
83:EECE   8   8   REP #$21          ; Widen A and clear carry.
83:EED0  16   8   LDA $0F
83:EED2  16   8   AND #$000F        ; Low nibble is the byte offset.
83:EED5  16   8   TAX
83:EED6  16   8   LDA $D7F4,X       ; Read X magnitude as the low byte.
83:EED9  16   8   AND #$00FF
83:EEDC  16   8   BIT $32           ; Word BIT takes bit six of +$33 into V.
83:EEDE  16   8   BVS $83:EEE4
83:EEE0  16   8   EOR #$FFFF
83:EEE3  16   8   INC A
83:EEE4  16   8   ADC $05           ; Use positive X on V set, otherwise negative. The earlier C clear survives both routes.
83:EEE6  16   8   STA $0BAD
83:EEE9  16   8   LDA $D7F5,X       ; Read signed Y from the following byte. The second byte of the word is discarded.
83:EEEC  16   8   AND #$00FF
83:EEEF  16   8   BIT #$0080
83:EEF2  16   8   BEQ $83:EEF7
83:EEF4  16   8   ORA #$FF00        ; Sign extend.
83:EEF7  16   8   CLC
83:EEF8  16   8   ADC $08
83:EEFA  16   8   STA $0BB0         ; Write only the integer. Fractions and speeds remain untouched.
83:EEFD  16   8   SEP #$20
83:EEFF   8   8   RTS               ; RTS with byte widths, X equal to the byte offset, arithmetic flags from the Y addition.
```

### 84:A061

Earlier grip request in x1-actor-scrap-robo.

```asm
; Source    M   X   Instruction       Interpretation
84:A061   8   8   LDA #$30
84:A063   8   8   STA $0BAA         ; Action $30.
84:A066   8   8   STZ $0BAB
84:A069   8   8   STA $0BD8         ; Also write protection and +$6E. The later $3C request leaves both intact.
84:A06C   8   8   STA $0C16
84:A06F   8   8   RTL
```

### 84:A026

Request action $3C by long call. M8/X8 with actor D and DBR $86. PBR changes for this call, D and DBR do not.

```asm
; Source    M   X   Instruction       Interpretation
84:A026   8   8   LDA #$3C          ; A low = $3C. N and Z clear. C, V, hidden B and both indices are unchanged on RTL.
84:A028   8   8   STA $0BAA         ; Absolute player action.
84:A02B   8   8   STZ $0BAB         ; Clear substate. Leave player +$6E unchanged.
84:A02E   8   8   RTL
```

### 81:829C

Player D=$0BA8 after common preparation. M8/X8, DBR $86.

```asm
; Source    M   X   Instruction       Interpretation
81:829C   8   8   LDX $02
81:829E   8   8   JMP ($82A1,X)     ; Even byte offset in the player action table.
```

### 81:8F29

One-shot alternate group entry in x1-service-819588.

```asm
; Source    M   X   Instruction       Interpretation
81:8F29   8   8   LDX $03
81:8F2B   8   8   BNE $81:8F40      ; Nonzero latch returns without ticking.
81:8F2D   8   8   INC $03           ; Latch one.
81:8F2F   8   8   JSR $95AA         ; Select $66 or $A4 from helmet bit zero and update three armor records.
81:8F32   8   8   LDA #$86
81:8F34   8   8   STA $31
81:8F36   8   8   LDA #$A8
81:8F38   8   8   STA $32           ; Set player +$31 word $A886.
81:8F3A   8   8   LDA #$00
81:8F3C   8   8   JSL $848F07       ; Start selector zero at $AF:CFA0.
81:8F40   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-actor-64.md`
- `docs/parity/native-code/x1/x1-actor-66.md`
- `docs/parity/native-code/x1/x1-actor-scrap-robo.md`
- `docs/parity/native-code/x1/x1-service-819588.md`
- `docs/parity/native-code/x1/x1-player-states.md`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Vile/Vile.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Vile/RideArmorVile.cs`
- `tools/parity/test_x1_bank03.py`

## Open questions

- Regression case. Isolate actor $67 action $16 with X $0AF0, Y $0480 and player X $0AD0. The real $52 sequences request $30 on visits 136 through 147, then $3C once on visit 182. The new player position on that visit is (2721,1161). Offset fourteen begins on 262 with X 2865 after the same-visit movement. Visit 322 signals the partner. Separately, actor $66 must reject secondary-only floor contact.
- BaseEngine maps $66 and $67 to Vile and RideArmorVile. The corresponding subclasses do not implement this pair of grip and floor requests. Compare any external encounter owner against both producers. A matching static name does not establish an active handoff.
- The tests run the actor action dispatcher with synthetic initial coordinates, without the terrain and damage passes that normally surround it. Confirm action $16 admission, live attachment positions, frame ordering and the eventual replacement of $3C before assigning parity. X2 and X3 behavior is untested.
