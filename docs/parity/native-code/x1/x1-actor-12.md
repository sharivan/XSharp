# X1 — Road Attacker shell, reciprocal slot links, suspension and rider contact

X1 USA revision byte 00. The type 3 selector $12 has zero stage tuples. RoadAttacker.Import.cs checks a live $11/$12 pair with reciprocal +$33 words and the stopped shell descriptor $C933. In this image $81:D69C creates that exact $12 in the $0E68 actor pool. Stage $00 has type 3 parent $11 with parameter zero at index 81 (5880,388), 82 (6000,388) and 84 (6536,436), all decimal. A separate $1A path builds $11 with parameter $80. The parent can move into an earlier free slot and retry to keep its body later in the ascending scan. The shell samples current coordinates, runs the previous mirrored phase, updates suspension and height, then copies the parent header for the contact gate. Contact can move the player directly and queue compression for a subsequent visit. Maintaining that order and the two slot identities matters for replay and imports.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| $12 shell direct page in the $0E68 pool | +$00 | 1 | Active byte set by parent then refreshed from parent even on deactivation. | `81:D697`, `81:DCF0`, `81:DCF3` |
| $12 shell direct page in the $0E68 pool | +$01 | 1 | Previous mirrored phase selects a body handler. Newly copied phase controls contact. | `81:DCD7`, `81:DCD9`, `81:DCF3`, `81:DCFC`, `81:DD00`, `81:DD04` |
| $12 shell direct page in the $0E68 pool | +$02 | 1 | Even secondary offset for phase two. Zero selects setup paths in phases four through eight. | `81:DCF8`, `81:DD3B`, `81:DD90`, `81:DDA8`, `81:DDC0` |
| $12 shell direct page in the $0E68 pool | +$03 | 1 | Tertiary byte controls initial sequence selection in the moving subphases. | `81:DCF8`, `81:DD48`, `81:DD57`, `81:DD72`, `81:DD81` |
| $12 shell direct page in the $0E68 pool | +$05 | 2 | Integer X copied from parent before carry. | `81:DCC4`, `81:DCC7`, `81:DE1B` |
| $12 shell direct page in the $0E68 pool | +$08 | 2 | Integer Y copied from parent then offset by low byte of compression plus old rider. | `81:DCC9`, `81:DCCC`, `81:DCEA`, `81:DCEC`, `81:DE27` |
| $12 shell direct page in the $0E68 pool | +$0A | 1 | Type 3 selector $12 dispatched by doubling the byte. | `81:D69C`, `80:D556`, `80:D558` |
| $12 shell direct page in the $0E68 pool | +$11 | 1 | Parent flags, including facing bit $40 on the shot path. | `81:DCD0`, `81:DCD3`, `81:DC88` |
| $12 shell direct page in the $0E68 pool | +$12 | 1 | Priority derived from the chassis value minus two, yielding four or zero. | `81:D69F`, `81:D6A3` |
| $12 shell direct page in the $0E68 pool | +$20 | 2 | Short data-bank pointer to the current four-byte contact descriptor. | `81:DD36`, `81:DD9F`, `81:DDB7` |
| $12 shell direct page in the $0E68 pool | +$22 | 2 | Pre-dispatch integer X used for rider translation. | `80:D54A`, `81:DE1E` |
| $12 shell direct page in the $0E68 pool | +$24 | 2 | Pre-dispatch integer Y used for rider translation. | `80:D54E`, `81:DE2A` |
| $12 shell direct page in the $0E68 pool | +$2C | 1 | Rider latch also contributes one pixel to height and refreshes chassis timeout. | `81:D824`, `81:D99B`, `81:DCE4`, `81:DD2F`, `81:DE0C`, `81:DE35`, `81:DE7B` |
| $12 shell direct page in the $0E68 pool | +$33 | 2 | Absolute WRAM address of the chassis. | `81:D689`, `81:DCC2`, `81:DCEE` |
| $12 shell direct page in the $0E68 pool | +$35 | 1 | Current compression in pixels. Increase or decrease by one at clock expiry. | `81:DCE1`, `81:DD2B`, `81:DDD6`, `81:DDF1`, `81:DDF5`, `81:DDFF` |
| $12 shell direct page in the $0E68 pool | +$36 | 1 | Target compression. Zero denotes rebound or idle. | `81:DD29`, `81:DDD4`, `81:DDDB`, `81:DDEB`, `81:DE05` |
| $12 shell direct page in the $0E68 pool | +$37 | 1 | New impulse, written as four by chassis or two on rider entry. A new write replaces the pending value. | `81:D72F`, `81:D96C`, `81:DD2D`, `81:DDD0`, `81:DDDD`, `81:DE77` |
| $12 shell direct page in the $0E68 pool | +$39 | 1 | Countdown to the next spring step. One while driven and three on return. | `81:DDE1`, `81:DDE3`, `81:DDE9`, `81:DDFD`, `81:DE09` |
| $12 shell direct page in the $0E68 pool | +$3A | 1 | Previous rider flag saved during contact. | `81:DE0E`, `81:DE71` |
| $12 shell direct page in the $0E68 pool | +$3B | 1 | Shot signal incremented on successful projectile allocation and coalesced during moving subphase two. | `81:DCB8`, `81:DD21`, `81:DD61`, `81:DD65` |
| $11 chassis direct page | +$0B | 1 | Bit seven selects carrier delivery and changes release behavior. | `88:9534`, `81:D5D3`, `81:D627`, `81:D657`, `81:D6A6` |
| $11 chassis direct page | +$0C | 2 | Delivered records hold the carrier address copied to $1B. | `88:953A`, `81:D6D9`, `81:D6DB` |
| $11 chassis direct page | +$33 | 2 | Address of the shell. Index registers are widened before using it. | `81:D68C`, `81:D6B0`, `81:D72B`, `81:D822`, `81:D968`, `81:D999`, `81:DCB6` |
| $11 chassis direct page | +$35 | 1 | Vacancy timeout refreshed to $FF while the shell reports a rider. | `81:D82D`, `81:D831`, `81:D9A4`, `81:D9A8` |
| $11 chassis direct page | +$36 | 1 | Fire clock starts at 100. A successful shot reloads a table byte plus one. A failed allocation retries at one. | `81:D63D`, `81:DC6E`, `81:DCB4`, `81:DCBD` |
| Collision scratch | $0000 | 4 | Signed word corrections X then Y. Original sign bytes determine player contact masks. | `81:DE3C`, `81:DE4E`, `81:DE5E`, `81:DE84`, `81:DE96` |
| Collision scratch | $0004 | 4 | Horizontal then vertical word penetration compared unsigned with horizontal winning ties. | `81:DE44`, `81:DE47`, `81:DE4A`, `81:DE4C` |
| Player $0BA8 | +$05 | 2 | Integer player X changed by carry and lateral correction. | `81:DE24`, `81:DE91` |
| Player $0BA8 | +$08 | 2 | Integer player Y changed by carry and top correction. | `81:DE30`, `81:DE59` |
| Player $0BA8 | +$2B | 1 | Secondary support check contributes bit $04 when suppressing underside contact. | `81:DE63`, `81:DE69` |
| Player $0BA8 | +$2C | 1 | Contact mask. Bits 0 and 1 are lateral, bit 2 is support and bit 3 is underside. | `81:DE12`, `81:DE66`, `81:DE7F`, `81:DEA1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F915` | `1C FA` | `80` | `80:FA1C` | `80:D55A` | Pool $F8F3 plus twice $11. Chassis bridge. |
| `80:F917` | `21 FA` | `80` | `80:FA21` | `80:D55A` | Pool $F8F3 plus twice $12. Shell bridge. |
| `80:FA1D` | `41 D5 81` | encoded | `81:D541` | `80:FA1C` | Bank-crossing call to the parent. |
| `80:FA22` | `C0 DC 81` | encoded | `81:DCC0` | `80:FA21` | Long operand of the assigned shell bridge. |
| `81:D5C1` | `D1 D5` | `81` | `81:D5D1` | `81:D547` | Create linked actors. Offset $00 in a program-bank word table. |
| `81:D5C3` | `E1 D6` | `81` | `81:D6E1` | `81:D547` | Moving chassis. Offset $02 in a program-bank word table. |
| `81:D5C5` | `05 D8` | `81` | `81:D805` | `81:D547` | Parent phase four. Offset $04 in a program-bank word table. |
| `81:D5C7` | `92 D9` | `81` | `81:D992` | `81:D547` | Parent phase six. Offset $06 in a program-bank word table. |
| `81:D5C9` | `17 DA` | `81` | `81:DA17` | `81:D547` | Parent phase eight. Offset $08 in a program-bank word table. |
| `81:D5CB` | `4B DC` | `81` | `81:DC4B` | `81:D547` | Temporary phase with return via +$3C. Offset $0A in a program-bank word table. |
| `81:D5CD` | `86 DA` | `81` | `81:DA86` | `81:D547` | Delivered start. Offset $0C in a program-bank word table. |
| `81:D5CF` | `B8 DA` | `81` | `81:DAB8` | `81:D547` | Parent phase fourteen. Offset $0E in a program-bank word table. |
| `81:DD0D` | `1D DD` | `81` | `81:DD1D` | `81:DCD9` | Initialize shell. Offset $00 in a program-bank word table. |
| `81:DD0F` | `3B DD` | `81` | `81:DD3B` | `81:DCD9` | Select moving subphase. Offset $02 in a program-bank word table. |
| `81:DD11` | `90 DD` | `81` | `81:DD90` | `81:DCD9` | Pose one and descriptor $C92F. Offset $04 in a program-bank word table. |
| `81:DD13` | `A8 DD` | `81` | `81:DDA8` | `81:DCD9` | Pose two and descriptor $C933. Offset $06 in a program-bank word table. |
| `81:DD15` | `C0 DD` | `81` | `81:DDC0` | `81:DCD9` | Pose $11 on entry. Offset $08 in a program-bank word table. |
| `81:DD17` | `3A DD` | `81` | `81:DD3A` | `81:DCD9` | Return without advancing. Offset $0A in a program-bank word table. |
| `81:DD19` | `CF DD` | `81` | `81:DDCF` | `81:DCD9` | Return without advancing. Offset $0C in a program-bank word table. |
| `81:DD1B` | `CB DD` | `81` | `81:DDCB` | `81:DCD9` | Advance without setup. Offset $0E in a program-bank word table. |
| `81:DD40` | `48 DD` | `81` | `81:DD48` | `81:DD3D` | Sequence three. Offset $00 in a program-bank word table. |
| `81:DD42` | `57 DD` | `81` | `81:DD57` | `81:DD3D` | Sequence three with shot override. Offset $02 in a program-bank word table. |
| `81:DD44` | `72 DD` | `81` | `81:DD72` | `81:DD3D` | Sequence four. Offset $04 in a program-bank word table. |
| `81:DD46` | `81 DD` | `81` | `81:DD81` | `81:DD3D` | Sequence $10. Offset $06 in a program-bank word table. |
| `81:DD34` | `2B C9` | `86` | `86:C92B` | `81:DD33` | Immediate descriptor word with DB=$86. Four bytes give center displacement (0,0) and half-extents (29,9). |
| `81:DD9D` | `2F C9` | `86` | `86:C92F` | `81:DD9C` | Immediate descriptor word with DB=$86. Four bytes give center displacement (0,2) and half-extents (28,8). |
| `81:DDB5` | `33 C9` | `86` | `86:C933` | `81:DDB4` | Immediate descriptor word with DB=$86. Four bytes give center displacement (0,3) and half-extents (28,7). |
| `81:D652` | `21 83 82` | encoded | `82:8321` | `81:D651` | Shell allocation. |
| `81:D6AB` | `21 83 82` | encoded | `82:8321` | `81:D6AA` | Additional delivery allocation. |
| `88:9525` | `21 83 82` | encoded | `82:8321` | `88:9524` | Chassis allocation. |
| `81:DC73` | `58 83 82` | encoded | `82:8358` | `81:DC72` | Distinct projectile pool. |
| `81:DCDD` | `D0 DD` | `81` | `81:DDD0` | `81:DCDC` | Spring before contact. |
| `81:DD07` | `0C DE` | `81` | `81:DE0C` | `81:DD06` | Contact after copying the new phase. |
| `81:DD0A` | `B4 80 82` | encoded | `82:80B4` | `81:DD09` | Long finalization tail. |
| `81:DE3D` | `0E 9C 84` | encoded | `84:9C0E` | `81:DE3C` | Compare shell with X=$0BA8 and return carry plus correction scratch. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:801B

Default data bank

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86
80:801D   8   8   PHA
80:801E   8   8   PLB               ; Install $86 for absolute data reads, distinct from dispatch banks.
```

### 80:D500

Ascending actor scan

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68
80:D505  16   8   TCD               ; Move the record address to D.
80:D506  16   8   SEP #$30
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip inactive records.
80:D50C   8   8   JSR $D546         ; Call the indexed dispatcher.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Step $40 through fifteen records, last $11E8.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Continue below $1228.
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Snapshot before type 3 dispatch

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save old integer X.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Save old integer Y.
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit 7 in +$0E.
80:D556   8   8   LDA $0A           ; Read actor selector.
80:D558   8   8   ASL A             ; Double in A8.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Jump through a bank $80 word and retain the scanner return.
```

### 80:FA1C

Chassis bridge

```asm
; Source    M   X   Instruction       Interpretation
80:FA1C   8   8   JSL $81D541       ; Call the producer of $12.
80:FA20   8   8   RTS               ; Return to the scanner.
```

### 80:FA21

Shell bridge

```asm
; Source    M   X   Instruction       Interpretation
80:FA21   8   8   JSL $81DCC0       ; Call the paired body.
80:FA25   8   8   RTS               ; RTS consumes the scan return after RTL.
```

### 81:D541

Chassis phase call

```asm
; Source    M   X   Instruction       Interpretation
81:D541   8   8   LDA $3D           ; Reapply saved flags.
81:D543   8   8   TSB $11
81:D545   8   8   LDX $01
81:D547   8   8   JSR ($D5C1,X)     ; Dispatch by chassis +$01, a byte offset.
81:D54A   8   8   LDA $00
81:D54C   8   8   BNE $81:D54F
81:D54E   8   8   RTL               ; Stop immediately if this visit released the record.
```

### 81:D5D1

Placement eligibility and priority

```asm
; Source    M   X   Instruction       Interpretation
81:D5D1   8   8   STZ $3B
81:D5D3   8   8   LDA $0B
81:D5D5   8   8   BMI $81:D5F1      ; Negative subtype skips position and probe tests.
81:D5D7   8   8   REP #$20
81:D5D9  16   8   LDA $05
81:D5DB  16   8   SEC
81:D5DC  16   8   SBC $0BAD
81:D5DF  16   8   SEP #$20
81:D5E1   8   8   BCC $81:D613      ; Reject a placed chassis with unsigned X below player X.
81:D5E3   8   8   LDA #$10
81:D5E5   8   8   STA $2A
81:D5E7   8   8   STZ $29
81:D5E9   8   8   JSL $8490A0       ; Probe at offset (0,16).
81:D5ED   8   8   CMP #$34
81:D5EF   8   8   BCC $81:D613      ; Reject result below $34.
81:D5F1   8   8   JSL $84A1D0       ; Collect other matching records.
81:D5F5   8   8   CPY #$00
81:D5F7   8   8   BEQ $81:D60F
81:D5F9   8   8   CPY #$04
81:D5FB   8   8   BCS $81:D613      ; Reject Y >= 4, corresponding to at least two other records.
81:D5FD   8   8   REP #$10
81:D5FF   8  16   LDX $0000
81:D602   8  16   LDA $0012,X       ; Read the first peer priority.
81:D605   8  16   CMP #$06
81:D607   8  16   SEP #$10
81:D609   8   8   BNE $81:D60F
81:D60B   8   8   LDA #$02
81:D60D   8   8   BRA $81:D621      ; Use two if that peer holds six.
```

### 81:D60F

Default priority

```asm
; Source    M   X   Instruction       Interpretation
81:D60F   8   8   LDA #$06          ; Choose six without a competing six.
81:D611   8   8   BRA $81:D621
```

### 81:D613

Rejected placement

```asm
; Source    M   X   Instruction       Interpretation
81:D613   8   8   LDA $0B
81:D615   8   8   BMI $81:D61C
81:D617   8   8   JSL $828387       ; Release the placed record and reservation.
81:D61B   8   8   RTS
```

### 81:D61C

Rejected delivered chassis

```asm
; Source    M   X   Instruction       Interpretation
81:D61C   8   8   JSL $828398       ; Release the record without treating the carrier link as a stage reservation.
81:D620   8   8   RTS
```

### 81:D621

Prepare chassis and seek body

```asm
; Source    M   X   Instruction       Interpretation
81:D621   8   8   STA $12           ; Store priority.
81:D623   8   8   JSL $82827D       ; Initialize the common actor header.
81:D627   8   8   LDA $0B
81:D629   8   8   BPL $81:D631
81:D62B   8   8   LDA #$0C
81:D62D   8   8   STA $01           ; Delivered records start at $0C.
81:D62F   8   8   STZ $35
81:D631   8   8   LDA $11
81:D633   8   8   AND #$0E
81:D635   8   8   STA $3D
81:D637   8   8   LDA #$FF
81:D639   8   8   STA $2F
81:D63B   8   8   LDA #$64
81:D63D   8   8   STA $36           ; Set initial shot countdown to 100.
81:D63F   8   8   LDA #$06
81:D641   8   8   JSL $848F07
81:D645   8   8   STZ $37
81:D647   8   8   LDA #$05
81:D649   8   8   STA $27           ; Start with five health.
81:D64B   8   8   LDA #$02
81:D64D   8   8   STA $26
81:D64F   8   8   STZ $3A
81:D651   8   8   JSL $828321       ; Request a free actor, returning X16.
```

### 82:8321

Pool search

```asm
; Source    M   X   Instruction       Interpretation
82:8321   8   8   REP #$30
82:8323  16  16   LDX #$0E68
82:8326  16  16   LDA $0000,X       ; Test both header bytes together for zero.
82:8329  16  16   BEQ $82:833B
82:832B  16  16   TXA
82:832C  16  16   CLC
82:832D  16  16   ADC #$0040        ; Skip $40 bytes.
82:8330  16  16   TAX
82:8331  16  16   CPX #$1228        ; Stop before $1228.
82:8334  16  16   BCC $82:8326
82:8336  16  16   SEP #$20
82:8338   8  16   LDA #$01          ; Failure returns A8 equal to one with Z clear and X16.
82:833A   8  16   RTL
```

### 82:833B

Free record

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set Z and restore A8 while retaining X16.
82:833D   8  16   RTL
```

### 81:D655

No room for shell

```asm
; Source    M   X   Instruction       Interpretation
81:D655   8  16   BEQ $81:D665      ; Z set means success.
81:D657   8  16   LDA $0B
81:D659   8  16   BMI $81:D660
81:D65B   8  16   JSL $828387       ; On ordinary failure release the reservation too.
81:D65F   8  16   RTS
```

### 81:D660

No room on delivery

```asm
; Source    M   X   Instruction       Interpretation
81:D660   8  16   JSL $828398       ; Drop the carrier-supplied chassis.
81:D664   8  16   RTS
```

### 81:D665

Reorder when the search returned a lower address

```asm
; Source    M   X   Instruction       Interpretation
81:D665   8  16   REP #$20
81:D667  16  16   TDC
81:D668  16  16   STA $0000         ; Save current D as a word.
81:D66B  16  16   CPX $0000
81:D66E  16  16   BCS $81:D688      ; Take the pairing path if X is at least D.
81:D670  16  16   TXY
81:D671  16  16   PHX
81:D672  16  16   LDX $0000
81:D675  16  16   LDA #$001F
81:D678  16  16   PHB
81:D679  16  16   MVN $00,$00       ; Copy $20 bytes of chassis via the bank-zero WRAM mirror, with A starting at $001F.
81:D67C  16  16   PLB
81:D67D  16  16   PLX
81:D67E  16  16   STZ $0001,X       ; Reset phase and subphase in the earlier record.
81:D681  16  16   JSL $828398       ; Release the old slot. The earlier record has missed this scan.
```

### 81:D685

Relocation exit

```asm
; Source    M   X   Instruction       Interpretation
81:D685   8  16   SEP #$30          ; Restore byte widths before returning.
81:D687   8   8   RTS
```

### 81:D688

Pair chassis and shell

```asm
; Source    M   X   Instruction       Interpretation
81:D688  16  16   TDC
81:D689  16  16   STA $0033,X       ; Write parent address into the child.
81:D68C  16  16   STX $33           ; Write child address into the parent.
81:D68E  16  16   LDA #$C8DF
81:D691  16  16   STA $20           ; Set chassis descriptor.
81:D693  16  16   STA $38
81:D695  16  16   SEP #$20
81:D697   8  16   INC $0000,X       ; Mark shell active.
81:D69A   8  16   LDA #$12
81:D69C   8  16   STA $000A,X       ; Set shell selector $12.
81:D69F   8  16   LDA $12
81:D6A1   8  16   DEC A
81:D6A2   8  16   DEC A
81:D6A3   8  16   STA $0012,X       ; Priority is parent minus two.
81:D6A6   8  16   LDA $0B
81:D6A8   8  16   BPL $81:D6DE      ; Nonnegative subtype needs no third record.
81:D6AA   8  16   JSL $828321       ; Seek an additional record for delivery.
```

### 81:D6AE

Third allocation failed

```asm
; Source    M   X   Instruction       Interpretation
81:D6AE   8  16   BEQ $81:D6C1
81:D6B0   8  16   LDX $33           ; Recover shell address.
81:D6B2   8  16   REP #$20
81:D6B4  16  16   STZ $0000,X       ; Clear shell header words through +$03.
81:D6B7  16  16   STZ $0002,X
81:D6BA  16  16   JSL $828398       ; Release the parent as well.
```

### 81:D6BE

Delivery failure exit

```asm
; Source    M   X   Instruction       Interpretation
81:D6BE   8  16   SEP #$30          ; Normalize both widths.
81:D6C0   8   8   RTS
```

### 81:D6C1

Additional delivery record

```asm
; Source    M   X   Instruction       Interpretation
81:D6C1   8  16   INC $0000,X
81:D6C4   8  16   LDA #$1B
81:D6C6   8  16   STA $000A,X       ; Type 3 selector $1B.
81:D6C9   8  16   REP #$20
81:D6CB  16  16   LDA $05
81:D6CD  16  16   STA $0005,X
81:D6D0  16  16   LDA $08
81:D6D2  16  16   STA $0008,X
81:D6D5  16  16   TDC
81:D6D6  16  16   STA $0020,X       ; Link to the chassis at +$20.
81:D6D9  16  16   LDA $0C
81:D6DB  16  16   STA $000C,X       ; Copy the carrier address to +$0C.
```

### 81:D6DE

Pairing complete

```asm
; Source    M   X   Instruction       Interpretation
81:D6DE  16  16   SEP #$30          ; Both successful paths converge here and normalize M and X.
81:D6E0   8   8   RTS
```

### 88:9511

Carrier checks other chassis

```asm
; Source    M   X   Instruction       Interpretation
88:9511   8   8   LDA #$11
88:9513   8   8   STA $0A           ; Temporarily use ID $11 for the matching scan.
88:9515   8   8   JSL $84A1D0
88:9519   8   8   LDA #$1A
88:951B   8   8   STA $0A           ; Restore ID $1A.
88:951D   8   8   CPY #$04
88:951F   8   8   BNE $88:9524
88:9521   8   8   JMP $954D         ; Skip creation when the count in Y equals four.
```

### 88:9524

Request chassis slot

```asm
; Source    M   X   Instruction       Interpretation
88:9524   8   8   JSL $828321       ; Call the same actor allocator.
```

### 88:9528

Prepare a delivered $11

```asm
; Source    M   X   Instruction       Interpretation
88:9528   8  16   BNE $88:954D      ; Allocation failure still advances the carrier.
88:952A   8  16   INC $0000,X
88:952D   8  16   LDA #$11
88:952F   8  16   STA $000A,X       ; Set chassis selector.
88:9532   8  16   LDA #$80
88:9534   8  16   STA $000B,X       ; Set high subtype bit.
88:9537   8  16   REP #$20
88:9539  16  16   TDC
88:953A  16  16   STA $000C,X       ; Save carrier D.
88:953D  16  16   LDA $05
88:953F  16  16   STA $0005,X
88:9542  16  16   LDA $08
88:9544  16  16   SEC
88:9545  16  16   SBC #$0030
88:9548  16  16   STA $0008,X       ; Place it 48 pixels above carrier Y.
88:954B  16  16   SEP #$20
```

### 88:954D

Carrier continuation

```asm
; Source    M   X   Instruction       Interpretation
88:954D   8  16   SEP #$10          ; Normalize the index width on all exits.
88:954F   8   8   LDA #$F0
88:9551   8   8   STA $35           ; Reload $F0 whether a chassis was created or skipped.
88:9553   8   8   LDA #$06
88:9555   8   8   STA $02
88:9557   8   8   RTS
```

### 81:D729

Parent compression request

```asm
; Source    M   X   Instruction       Interpretation
81:D729   8   8   REP #$10
81:D72B   8  16   LDX $33
81:D72D   8  16   LDA #$04
81:D72F   8  16   STA $0037,X       ; Write four through parent +$33 to the shell mailbox.
81:D732   8  16   SEP #$10
```

### 81:D966

Parent compression request

```asm
; Source    M   X   Instruction       Interpretation
81:D966   8   8   REP #$10
81:D968   8  16   LDX $33
81:D96A   8  16   LDA #$04
81:D96C   8  16   STA $0037,X       ; Write four through parent +$33 to the shell mailbox.
81:D96F   8  16   SEP #$10
```

### 81:D820

Passenger check by chassis

```asm
; Source    M   X   Instruction       Interpretation
81:D820   8   8   REP #$10
81:D822   8  16   LDX $33
81:D824   8  16   LDA $002C,X       ; Read prior shell rider flag. A rider refreshes the chassis timeout to $FF.
81:D827   8  16   SEP #$10
81:D829   8   8   BEQ $81:D831
81:D82B   8   8   LDA #$FF
81:D82D   8   8   STA $35
81:D82F   8   8   BRA $81:D837
```

### 81:D831

Empty vehicle timeout

```asm
; Source    M   X   Instruction       Interpretation
81:D831   8   8   DEC $35           ; Count down only without a rider.
81:D833   8   8   BNE $81:D837
81:D835   8   8   STZ $27           ; Zero expires chassis health.
81:D837   8   8   JMP $DB3A         ; Continue common chassis logic.
```

### 81:D997

Passenger check by chassis

```asm
; Source    M   X   Instruction       Interpretation
81:D997   8   8   REP #$10
81:D999   8  16   LDX $33
81:D99B   8  16   LDA $002C,X       ; Read prior shell rider flag. A rider refreshes the chassis timeout to $FF.
81:D99E   8  16   SEP #$10
81:D9A0   8   8   BEQ $81:D9A8
81:D9A2   8   8   LDA #$FF
81:D9A4   8   8   STA $35
81:D9A6   8   8   BRA $81:D9AE
```

### 81:D9A8

Empty vehicle timeout

```asm
; Source    M   X   Instruction       Interpretation
81:D9A8   8   8   DEC $35           ; Count down only without a rider.
81:D9AA   8   8   BNE $81:D9AE
81:D9AC   8   8   STZ $27           ; Zero expires chassis health.
81:D9AE   8   8   JMP $DB3A         ; Continue common chassis logic.
```

### 81:D78C

Chassis fire tail

```asm
; Source    M   X   Instruction       Interpretation
81:D78C   8   8   JMP $DC6E         ; Jump into the countdown.
```

### 81:DC6E

Chassis fire countdown

```asm
; Source    M   X   Instruction       Interpretation
81:DC6E   8   8   DEC $36           ; Decrement first.
81:DC70   8   8   BNE $81:DCBF
81:DC72   8   8   JSL $828358       ; Only on zero request a projectile record.
```

### 81:DC76

Projectile allocation

```asm
; Source    M   X   Instruction       Interpretation
81:DC76   8  16   BNE $81:DCBB      ; Failure skips the signal and reaches the unconditional increment at $DCBD.
81:DC78   8  16   INC $0000,X
81:DC7B   8  16   LDA #$0A
81:DC7D   8  16   STA $000A,X       ; Set projectile-pool ID $0A.
81:DC80   8  16   STZ $000B,X
81:DC83   8  16   LDA $11
81:DC85   8  16   STA $0011,X
81:DC88   8  16   AND #$40
81:DC8A   8  16   REP #$21          ; Preserve the facing test and clear carry before selecting signed X displacement.
81:DC8C  16  16   BEQ $81:DC93
81:DC8E  16  16   LDA #$0018
81:DC91  16  16   BRA $81:DC96
```

### 81:DC93

Notify shell only on successful shot

```asm
; Source    M   X   Instruction       Interpretation
81:DC93  16  16   LDA #$FFE8
81:DC96  16  16   ADC $05           ; Add either +24 or -24 to chassis X.
81:DC98  16  16   STA $0005,X
81:DC9B  16  16   LDA $08
81:DC9D  16  16   CLC
81:DC9E  16  16   ADC #$FFF4
81:DCA1  16  16   STA $0008,X       ; Shot Y is chassis Y minus twelve.
81:DCA4  16  16   SEP #$20
81:DCA6   8  16   JSL $849086
81:DCAA   8  16   AND #$0F          ; Mask random result to 0..15.
81:DCAC   8  16   XBA
81:DCAD   8  16   LDA #$00
81:DCAF   8  16   XBA
81:DCB0   8  16   TAX
81:DCB1   8  16   LDA $C91B,X       ; Read one of 16 reload bytes at $86:C91B, values 70, 90 or 100.
81:DCB4   8  16   STA $36
81:DCB6   8  16   LDX $33
81:DCB8   8  16   INC $003B,X       ; Increment shell +$3B through the reciprocal link.
81:DCBB   8  16   SEP #$10
81:DCBD   8   8   INC $36           ; Increment reload also on failure, so zero becomes one for immediate retry.
81:DCBF   8   8   RTS
```

### 81:DCC0

Shell update and order of observations

```asm
; Source    M   X   Instruction       Interpretation
81:DCC0   8   8   REP #$30
81:DCC2  16  16   LDX $33           ; Read parent address without an activity check.
81:DCC4  16  16   LDA $0005,X
81:DCC7  16  16   STA $05           ; Copy integer X.
81:DCC9  16  16   LDA $0008,X
81:DCCC  16  16   STA $08           ; Copy integer Y.
81:DCCE  16  16   SEP #$20
81:DCD0   8  16   LDA $0011,X
81:DCD3   8  16   STA $11           ; Copy facing and flags as one byte.
81:DCD5   8  16   SEP #$10
81:DCD7   8   8   LDX $01
81:DCD9   8   8   JSR ($DD0D,X)     ; Dispatch using shell phase from before this visit.
81:DCDC   8   8   JSR $DDD0         ; Process any pending spring request.
81:DCDF   8   8   REP #$30
81:DCE1  16  16   LDA $35
81:DCE3  16  16   CLC
81:DCE4  16  16   ADC $2C           ; Add prior rider to compression as words.
81:DCE6  16  16   AND #$00FF        ; Keep only the low byte, removing both neighboring fields.
81:DCE9  16  16   CLC
81:DCEA  16  16   ADC $08
81:DCEC  16  16   STA $08           ; Apply that unsigned displacement to Y.
81:DCEE  16  16   LDX $33
81:DCF0  16  16   LDA $0000,X
81:DCF3  16  16   STA $00           ; Mirror active and phase after running the shell logic.
81:DCF5  16  16   LDA $0002,X
81:DCF8  16  16   STA $02           ; Mirror secondary and tertiary phase.
81:DCFA  16  16   SEP #$30
81:DCFC   8   8   LDA $01
81:DCFE   8   8   CMP #$04
81:DD00   8   8   BCC $81:DD09      ; Skip contact below phase four.
81:DD02   8   8   CMP #$0A
81:DD04   8   8   BEQ $81:DD09      ; Also skip phase $0A, retaining the rider latch.
81:DD06   8   8   JSR $DE0C         ; Resolve contact with the player.
81:DD09   8   8   JML $8280B4       ; Tail into the common finalizer.
```

### 81:DD1D

Initialize shell

```asm
; Source    M   X   Instruction       Interpretation
81:DD1D   8   8   JSL $82827D       ; Initialize common slot state.
81:DD21   8   8   STZ $3B           ; Clear the shot signal.
81:DD23   8   8   LDA #$03
81:DD25   8   8   JSL $848F07       ; Select sequence three.
81:DD29   8   8   STZ $36           ; Clear target, displacement, impulse and rider.
81:DD2B   8   8   STZ $35
81:DD2D   8   8   STZ $37
81:DD2F   8   8   STZ $2C
81:DD31   8   8   REP #$20
81:DD33  16   8   LDA #$C92B
81:DD36  16   8   STA $20           ; Set initial contact descriptor.
81:DD38  16   8   SEP #$20
81:DD3A   8   8   RTS               ; Also the phase $0A return.
```

### 81:DD3B

Moving subphase dispatch

```asm
; Source    M   X   Instruction       Interpretation
81:DD3B   8   8   LDX $02           ; Use mirrored +$02 unchanged as byte offset.
81:DD3D   8   8   JMP ($DD40,X)     ; Tail jump retains the main phase return.
```

### 81:DD48

Moving subphase zero

```asm
; Source    M   X   Instruction       Interpretation
81:DD48   8   8   LDA $03
81:DD4A   8   8   BNE $81:DD52      ; Skip reselecting sequence three when +$03 is nonzero.
81:DD4C   8   8   LDA #$03
81:DD4E   8   8   JSL $848F07
81:DD52   8   8   JSL $848EEA       ; Advance either way.
81:DD56   8   8   RTS
```

### 81:DD57

Moving subphase two

```asm
; Source    M   X   Instruction       Interpretation
81:DD57   8   8   LDA $03
81:DD59   8   8   BNE $81:DD61
81:DD5B   8   8   LDA #$03
81:DD5D   8   8   JSL $848F07       ; Start with sequence three on a zero tertiary phase.
81:DD61   8   8   LDA $3B
81:DD63   8   8   BEQ $81:DD6D      ; No shot signal leaves sequence unchanged.
81:DD65   8   8   STZ $3B           ; Consume all pending signals at once.
81:DD67   8   8   LDA #$05
81:DD69   8   8   JSL $848F07       ; Override with sequence five.
81:DD6D   8   8   JSL $848EEA       ; Advance.
81:DD71   8   8   RTS
```

### 81:DD72

Moving subphase four

```asm
; Source    M   X   Instruction       Interpretation
81:DD72   8   8   LDA $03
81:DD74   8   8   BNE $81:DD7C
81:DD76   8   8   LDA #$04
81:DD78   8   8   JSL $848F07       ; Select sequence four only when +$03 is zero.
81:DD7C   8   8   JSL $848EEA       ; Advance.
81:DD80   8   8   RTS
```

### 81:DD81

Moving subphase six

```asm
; Source    M   X   Instruction       Interpretation
81:DD81   8   8   LDA $03
81:DD83   8   8   BNE $81:DD8B
81:DD85   8   8   LDA #$10
81:DD87   8   8   JSL $848F07       ; Select sequence $10 only when +$03 is zero.
81:DD8B   8   8   JSL $848EEA       ; Advance.
81:DD8F   8   8   RTS
```

### 81:DD90

Phase four body

```asm
; Source    M   X   Instruction       Interpretation
81:DD90   8   8   LDX $02
81:DD92   8   8   BNE $81:DDA3      ; Nonzero secondary phase skips setup.
81:DD94   8   8   LDA #$01
81:DD96   8   8   JSL $848F07       ; Select sequence one.
81:DD9A   8   8   REP #$20
81:DD9C  16   8   LDA #$C92F
81:DD9F  16   8   STA $20           ; Use the second collision descriptor.
81:DDA1  16   8   SEP #$20
81:DDA3   8   8   JSL $848EEA       ; Advance.
81:DDA7   8   8   RTS
```

### 81:DDA8

Phase six body

```asm
; Source    M   X   Instruction       Interpretation
81:DDA8   8   8   LDA $02
81:DDAA   8   8   BNE $81:DDBB      ; Nonzero secondary phase skips setup.
81:DDAC   8   8   LDA #$02
81:DDAE   8   8   JSL $848F07       ; Select sequence two.
81:DDB2   8   8   REP #$20
81:DDB4  16   8   LDA #$C933
81:DDB7  16   8   STA $20           ; Use the third descriptor.
81:DDB9  16   8   SEP #$20
81:DDBB   8   8   JSL $848EEA       ; Advance.
81:DDBF   8   8   RTS
```

### 81:DDC0

Phase eight

```asm
; Source    M   X   Instruction       Interpretation
81:DDC0   8   8   LDA $02
81:DDC2   8   8   BNE $81:DDCA      ; Nonzero subphase returns directly.
81:DDC4   8   8   LDA #$11
81:DDC6   8   8   JSL $848F07       ; Select $11 without a following advance.
81:DDCA   8   8   RTS
```

### 81:DDCB

Phase $0E or $0C

```asm
; Source    M   X   Instruction       Interpretation
81:DDCB   8   8   JSL $848EEA       ; Advance only for $0E.
81:DDCF   8   8   RTS               ; Phase $0C enters at this return.
```

### 81:DDD0

Spring idle check

```asm
; Source    M   X   Instruction       Interpretation
81:DDD0   8   8   LDA $37
81:DDD2   8   8   BNE $81:DDDB      ; A new request bypasses the comparison even if equal to current compression.
81:DDD4   8   8   LDA $36
81:DDD6   8   8   CMP $35
81:DDD8   8   8   BNE $81:DDE3      ; With no request, only unequal states consume the clock.
81:DDDA   8   8   RTS
```

### 81:DDDB

Accept a request and run the timer

```asm
; Source    M   X   Instruction       Interpretation
81:DDDB   8   8   STA $36           ; Replace the target.
81:DDDD   8   8   STZ $37           ; Clear the request.
81:DDDF   8   8   LDA #$01
81:DDE1   8   8   STA $39           ; Arm for this visit.
81:DDE3   8   8   DEC $39           ; Predecrement, stepping only on zero.
81:DDE5   8   8   BNE $81:DE0B
81:DDE7   8   8   LDA #$01
81:DDE9   8   8   STA $39           ; Default to one tick between steps.
81:DDEB   8   8   LDA $36
81:DDED   8   8   CMP $35
81:DDEF   8   8   BCC $81:DDF5      ; Unsigned target below compression takes the decrement.
81:DDF1   8   8   INC $35           ; Equality on a fresh request also reaches this increment.
81:DDF3   8   8   BRA $81:DDF7
```

### 81:DDF5

Rebound and completion

```asm
; Source    M   X   Instruction       Interpretation
81:DDF5   8   8   DEC $35           ; Reduce compression by one pixel.
81:DDF7   8   8   LDA $36
81:DDF9   8   8   BNE $81:DDFF
81:DDFB   8   8   LDA #$03
81:DDFD   8   8   STA $39           ; Rebound toward zero takes three ticks per pixel.
81:DDFF   8   8   LDA $35
81:DE01   8   8   CMP $36
81:DE03   8   8   BNE $81:DE0B      ; Retain target while still traveling.
81:DE05   8   8   STZ $36           ; At target reset it to zero.
81:DE07   8   8   LDA #$03
81:DE09   8   8   STA $39           ; Delay three ticks before the next step.
81:DE0B   8   8   RTS
```

### 81:DE0C

Player carry and collision axis

```asm
; Source    M   X   Instruction       Interpretation
81:DE0C   8   8   LDA $2C
81:DE0E   8   8   STA $3A           ; Save rider status for edge detection.
81:DE10   8   8   BEQ $81:DE35
81:DE12   8   8   LDA $0BD4
81:DE15   8   8   AND #$04
81:DE17   8   8   BNE $81:DE35      ; Already supported this tick skips carry.
81:DE19   8   8   REP #$20
81:DE1B  16   8   LDA $05
81:DE1D  16   8   SEC
81:DE1E  16   8   SBC $22           ; Compute signed X movement since the scanner snapshot.
81:DE20  16   8   CLC
81:DE21  16   8   ADC $0BAD
81:DE24  16   8   STA $0BAD         ; Translate player integer X.
81:DE27  16   8   LDA $08
81:DE29  16   8   SEC
81:DE2A  16   8   SBC $24           ; Include suspension change in Y movement.
81:DE2C  16   8   CLC
81:DE2D  16   8   ADC $0BB0
81:DE30  16   8   STA $0BB0         ; Translate player integer Y.
81:DE33  16   8   SEP #$20
81:DE35   8   8   STZ $2C           ; Clear rider before retesting.
81:DE37   8   8   REP #$10
81:DE39   8  16   LDX #$0BA8
81:DE3C   8  16   JSL $849C0E       ; Compare the shell with the player record at $0BA8.
81:DE40   8  16   BCC $81:DEA4      ; Carry clear exits without overlap.
81:DE42   8  16   REP #$20
81:DE44  16  16   LDA $0004
81:DE47  16  16   CMP $0006
81:DE4A  16  16   BEQ $81:DE84      ; Equal penetrations resolve horizontally.
81:DE4C  16  16   BCC $81:DE84      ; Smaller horizontal penetration does too.
81:DE4E  16  16   LDA $0002
81:DE51  16  16   BPL $81:DE5C      ; Nonnegative vertical correction skips repositioning.
81:DE53  16  16   INC A
81:DE54  16  16   INC A
81:DE55  16  16   CLC
81:DE56  16  16   ADC $0BB0
81:DE59  16  16   STA $0BB0         ; Negative correction adds two pixels before applying to player Y.
81:DE5C  16  16   SEP #$20
81:DE5E   8  16   LDA $0003
81:DE61   8  16   BMI $81:DE71      ; Negative original high byte means support.
81:DE63   8  16   LDA $0BD3
81:DE66   8  16   ORA $0BD4
81:DE69   8  16   AND #$04
81:DE6B   8  16   BNE $81:DEA4      ; Suppress underside bit if either flag byte already has $04.
81:DE6D   8  16   LDA #$08
81:DE6F   8  16   BRA $81:DE7F      ; Otherwise set underside bit $08.
```

### 81:DE71

Top contact

```asm
; Source    M   X   Instruction       Interpretation
81:DE71   8  16   LDA $3A
81:DE73   8  16   BNE $81:DE79      ; Previous rider skips the new impulse.
81:DE75   8  16   LDA #$02
81:DE77   8  16   STA $37           ; Queue a two-pixel request after this visit already ran the spring.
81:DE79   8  16   LDA #$01
81:DE7B   8  16   STA $2C           ; Record a rider.
81:DE7D   8  16   LDA #$04
81:DE7F   8  16   TSB $0BD4         ; Merge the selected vertical bit into the player flags.
81:DE82   8  16   BRA $81:DEA4
```

### 81:DE84

Horizontal correction

```asm
; Source    M   X   Instruction       Interpretation
81:DE84  16  16   LDA $0000
81:DE87  16  16   BMI $81:DE8C      ; Test signed lateral offset.
81:DE89  16  16   DEC A             ; Nonnegative corrections lose one pixel.
81:DE8A  16  16   BRA $81:DE8D
```

### 81:DE8C

Apply lateral correction

```asm
; Source    M   X   Instruction       Interpretation
81:DE8C  16  16   INC A             ; Add one to a negative correction.
81:DE8D  16  16   CLC
81:DE8E  16  16   ADC $0BAD
81:DE91  16  16   STA $0BAD         ; Store integer player X.
81:DE94  16  16   SEP #$20
81:DE96   8  16   LDA $0001
81:DE99   8  16   BMI $81:DE9F      ; Select by original high-byte sign.
81:DE9B   8  16   LDA #$02          ; Use mask $02 for nonnegative.
81:DE9D   8  16   BRA $81:DEA1
```

### 81:DE9F

Lateral flags and common exit

```asm
; Source    M   X   Instruction       Interpretation
81:DE9F   8  16   LDA #$01          ; Negative correction uses mask $01.
81:DEA1   8  16   TSB $0BD4         ; Merge lateral bit.
81:DEA4   8  16   SEP #$30          ; Restore byte widths even on misses.
81:DEA6   8   8   RTS
```

## Sources

- `XSharp.Enemies.X1/Enemies/Functional/RoadAttacker.cs`
- `XSharp.Enemies.X1/Enemies/Functional/RoadAttacker.Import.cs`
- `XSharp.Enemies.X1/Enemies/Functional/RoadAttackerMotion.cs`
- `docs/parity/x1-intro/README.md`
- `XSharp.Tests/RoadAttackerSpawnTests.cs`
- `docs/parity/native-code/x1/x1-ride-armor.md`
- `EnemyExtractor/RomImage.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`

## Open questions

- Byte search for LDA #$12 then STA $000A,X found $81:B5D5, $81:D69A, $82:8AB9, $82:B869 and $82:C365. Only the second is tied here to allocator $82:8321. Other allocators and indirect writes require separate pool tracing. The carrier path is a code reference, without demonstrated stage reachability.
- The tables assume initialized even phase bytes. No guard checks the reciprocal address or validates a freed parent. Parent movement, damage and out-of-bounds cleanup beyond the indicated interactions remain outside this shell review.
- Test an incoming +$37 of two when +$35 is already two. The ROM increments to three then can return to two on the next update. RoadAttackerMotion.StepSuspension checks target inequality even on a fresh request. Also compare the first rider tick since the managed passenger update precedes its spring calculation. Both are static ordering differences. No gameplay discrepancy or input sequence was measured.
- Bank $86 for short data pointers follows the startup data-bank setup. The listed word dispatches use their program banks. No runtime traces or HunterBaseStudio counterpart established.
