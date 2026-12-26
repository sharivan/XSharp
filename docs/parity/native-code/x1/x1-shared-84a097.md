# X1 — Thirty-two directions from explicit points or the player position

X1 USA 1.0. $84:A097 reads two integer points from low WRAM. The nearby $84:A07C first supplies actor and player coordinates. Both return a direction in the low accumulator byte, clockwise from up (0), through right (8), down (16) and left (24). They restore the direct page, carry, condition flags and caller widths, while replacing X, Y and the high accumulator byte. The four assigned calls and four additional calls use the explicit-point entry for corner tests, approach checks, steering, movement or projectile selection. A 16-bit caller masks A before indexing a vector table.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0000 | 2 | Source integer X. The convenience entry writes this word. The explicit entry consumes it unchanged. | `84:A081`, `84:A0A6`, `82:B52B`, `88:E688` |
| Low WRAM | $0002 | 2 | Source integer Y, independent of fractional position. | `84:A086`, `84:A0B8`, `82:B534`, `88:E68D` |
| Low WRAM | $0004 | 2 | Target integer X. Inputs survive the direction routine and may be reused by the caller. | `84:A08C`, `84:A0A3`, `82:B53E`, `82:B55F`, `88:E85F` |
| Low WRAM | $0006 | 2 | Target integer Y. Subtracted from source Y in screen coordinates. | `84:A092`, `84:A0BB`, `82:B548`, `82:B569`, `88:E87A` |
| Low WRAM | $0008 | 2 | Scratch. Initially signed dx, then its magnitude, finally eight times the shorter leg modulo 65536. | `84:A0A8`, `84:A0B0`, `84:A0D9`, `84:A0E6`, `84:A0F1` |
| Low WRAM | $000A | 2 | Scratch. Initially dy. After sorting it holds the major leg, then the final odd multiple modulo 65536. | `84:A0BD`, `84:A0C5`, `84:A0D6`, `84:A0EF`, `84:A0FA` |
| Low WRAM | $000C | 2 | Scratch increment equal to double the major leg modulo 65536. | `84:A0EB`, `84:A0F8` |
| ROM bank $86 | $BB5A | 64 | Eight groups of eight bytes. Base = (dx negative ? 32 : 0) + (dy negative ? 16 : 0) + (swapped ? 8 : 0). Only offsets 0 through 4 in each group are used. A zero displacement maps to 0. | `84:A103` |
| Type 3 $21 | +$0F | 2 | Unaligned screen-space bottom boundary in the scan action. Equality rejects the player. | `82:B246`, `82:B57F` |
| Type 3 $21 | +$1A | 2 | First slope during the scan. The displacement action reuses it for the signed X adjustment. | `82:B58D`, `82:B117`, `82:B120` |
| Type 3 $21 | +$1C | 2 | Second slope during the scan. | `82:B5B8` |
| Type 3 $21 | +$38 | 1 | Inclusive maximum code for the first corner. | `82:B5B3`, `82:B551` |
| Type 3 $21 | +$39 | 1 | Inclusive minimum code for the second corner. | `82:B5DE`, `82:B572` |
| Type 3 $21 | +$3A | 1 | Detection count. A nonzero count can end a sweep segment. | `82:B24F`, `82:B287`, `82:B28C`, `82:B2CF`, `82:B315`, `82:B33D` |
| WRAM mirror | $0C32 | 1 | Nonzero suppresses both the corner detector and directional displacement. | `82:B51C`, `82:B5E3` |
| WRAM mirror | $1F0C | 1 | Additional nonzero veto on displacement. | `82:B5E8` |
| Player $0BA8 | +$04 | 3 | Fractional X plus integer X. Actor $21 can modify all three bytes after a successful approach test. | `82:B11D`, `82:B122`, `82:B131`, `82:B137` |
| Type 3 $6B | +$02 | 1 | Commanded action byte. Even offsets 0,2,4,6,8,$0A,$0C. | `88:E5F8`, `88:E622`, `88:E66D`, `88:E67C`, `88:E6CF` |
| Type 3 $6B | +$1A | 2 | Signed horizontal velocity in 1/256 pixel units. Doubled outward, base speed returning. | `88:E631`, `88:E69E`, `82:820F` |
| Type 3 $6B | +$1C | 2 | Signed upward velocity. Positive values reduce Y. | `88:E637`, `88:E6A3`, `82:8225` |
| Type 3 $6B | +$35 | 2 | Integer X center for the orbit target. | `88:E569`, `88:E85D` |
| Type 3 $6B | +$37 | 1 | Five-bit orbit phase, advanced on even global counter visits in the idle branch. | `88:E574`, `88:E5A3`, `88:E5A7`, `88:E5AB`, `88:E841` |
| Type 3 $6B | +$38 | 1 | Travel count, then hold count. | `88:E65E`, `88:E667`, `88:E671`, `88:E676` |
| Type 3 $6B | +$39 | 4 | Departure target integer X and Y. The return target is rebuilt independently. | `88:E63C`, `88:E644` |
| ROM bank $86 | $EE37 | 128 | 32 signed velocity pairs of four bytes each. Heading 0 yields (0,512), 8 yields (512,0), 16 yields (0,-512) and 24 yields (-512,0). | `88:E62D`, `88:E633`, `88:E69B`, `88:E6A0` |
| ROM bank $86 | $EEB7 | 128 | 32 signed pairs indexed by orbit phase. They supply position offsets independently of the heading lookup. | `88:E848`, `88:E862` |
| Linked record $83:90AF | +$37 | 1 | Current heading. Adjust at most one step per accepted target visit, with wrapping at 32. | `83:90E5`, `83:90EF`, `83:90F3`, `83:90F9` |
| Linked record $83:90AF | +$3B | 1 | Requested heading before steering. | `83:90E2` |
| Normal cutter | +$38 | 1 | Current heading. Zero angular error still chooses the increment path. | `82:8486`, `82:848E`, `82:8492`, `82:8498` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `82:B54E` | `97 A0 84` | encoded | `84:A097` | `82:B54D` | First corner. |
| `82:B56F` | `97 A0 84` | encoded | `84:A097` | `82:B56E` | Second corner with preserved origin. |
| `82:B618` | `97 A0 84` | encoded | `84:A097` | `82:B617` | Displacement direction. |
| `82:B24B` | `1C B5` | `82` | `82:B51C` | `82:B24A` | Test both corners and the vertical bound. |
| `82:B283` | `1C B5` | `82` | `82:B51C` | `82:B282` | Test both corners and the vertical bound. |
| `82:B2CB` | `1C B5` | `82` | `82:B51C` | `82:B2CA` | Test both corners and the vertical bound. |
| `82:B311` | `1C B5` | `82` | `82:B51C` | `82:B310` | Test both corners and the vertical bound. |
| `82:B339` | `1C B5` | `82` | `82:B51C` | `82:B338` | Test both corners and the vertical bound. |
| `82:B524` | `8B B5` | `82` | `82:B58B` | `82:B523` | Prepare first bound. |
| `82:B527` | `B6 B5` | `82` | `82:B5B6` | `82:B526` | Prepare second bound. |
| `82:B0E4` | `E1 B5` | `82` | `82:B5E1` | `82:B0E3` | Compute the three-way result. |
| `80:F935` | `6C FA` | `80` | `80:FA6C` | `80:D55A` | Actor $21. |
| `80:F9C9` | `DE FB` | `80` | `80:FBDE` | `80:D55A` | Actor $6B. |
| `80:FA6D` | `11 AE 82` | encoded | `82:AE11` | `80:FA6C` | Anglerge controller. |
| `80:FBDF` | `3F E5 88` | encoded | `88:E53F` | `80:FBDE` | Platform controller. |
| `88:E544` | `50 E5` | `88` | `88:E550` | `88:E541` | Set up the platform. |
| `88:E546` | `98 E5` | `88` | `88:E598` | `88:E541` | Idle orbit. |
| `88:E54A` | `F8 E5` | `88` | `88:E5F8` | `88:E541` | Commanded action. |
| `88:E5AE` | `41 E8` | `88` | `88:E841` | `88:E5AD` | Idle point. |
| `88:E625` | `7C A0 84` | encoded | `84:A07C` | `88:E624` | Player target convenience entry. |
| `88:E654` | `B0 CE 80` | encoded | `80:CEB0` | `88:E653` | Distance helper. |
| `88:E664` | `0A 82 82` | encoded | `82:820A` | `88:E663` | Outward movement. |
| `88:E682` | `41 E8` | `88` | `88:E841` | `88:E681` | Return target. |
| `88:E693` | `97 A0 84` | encoded | `84:A097` | `88:E692` | Explicit-point heading. |
| `88:E6A6` | `0A 82 82` | encoded | `82:820A` | `88:E6A5` | Return movement. |
| `88:E6D8` | `07 E8` | `88` | `88:E807` | `88:E6D7` | Common tail after success or Y rejection. |
| `88:E714` | `07 E8` | `88` | `88:E807` | `88:E713` | Common tail after X rejection. |
| `88:E5FD` | `0B E6` | `88` | `88:E60B` | `88:E5FA` | Prepare. |
| `88:E5FF` | `18 E6` | `88` | `88:E618` | `88:E5FA` | Aim at the player. |
| `88:E601` | `63 E6` | `88` | `88:E663` | `88:E5FA` | Travel. |
| `88:E603` | `76 E6` | `88` | `88:E676` | `88:E5FA` | Hold. |
| `88:E605` | `81 E6` | `88` | `88:E681` | `88:E5FA` | Return to the orbit. |
| `88:E607` | `DA E6` | `88` | `88:E6DA` | `88:E5FA` | Wait for the next sequence end. |
| `88:E609` | `F2 E6` | `88` | `88:E6F2` | `88:E5FA` | Acknowledge completion. |
| `88:89B7` | `97 A0 84` | encoded | `84:A097` | `88:89B6` | Word-mode heading. |
| `83:90DF` | `97 A0 84` | encoded | `84:A097` | `83:90DE` | Linked actor heading. |
| `83:AB73` | `79 AB` | `83` | `83:AB79` | `83:AB70` | Initial aim. |
| `83:AB77` | `DD AB` | `83` | `83:ABDD` | `83:AB70` | Return aim. |
| `83:AB7C` | `7C A0 84` | encoded | `84:A07C` | `83:AB7B` | Initial player target. |
| `83:ABFE` | `97 A0 84` | encoded | `84:A097` | `83:ABFD` | Adjusted linked target. |
| `88:8ED8` | `97 A0 84` | encoded | `84:A097` | `88:8ED7` | Projectile subtype direction. |
| `88:8EF3` | `58 83 82` | encoded | `82:8358` | `88:8EF2` | Secondary allocation. |
| `82:8482` | `7C A0 84` | encoded | `84:A07C` | `82:8481` | Return toward the player. |
| `82:849B` | `F2 84 82` | encoded | `82:84F2` | `82:849A` | Same-bank long call to scale the direction. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:801B

Establish the normal data bank.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86
80:801D   8   8   PHA
80:801E   8   8   PLB               ; The ordinary data bank is $86. The absolute indexed lookup at $84:A103 uses this bank. The two direction services leave DBR unchanged.
```

### 84:A07C

Convenience entry for aiming from the current object at the player.

```asm
; Source    M   X   Instruction       Interpretation
84:A07C   8   8   PHP               ; Save P and switch A to words while D still identifies the actor.
84:A07D   8   8   REP #$20
84:A07F  16   8   LDA $05
84:A081  16   8   STA $0000         ; Copy integer X from actor +$05.
84:A084  16   8   LDA $08
84:A086  16   8   STA $0002         ; Copy integer Y from actor +$08.
84:A089  16   8   LDA $0BAD
84:A08C  16   8   STA $0004         ; Target X comes from player $0BAD.
84:A08F  16   8   LDA $0BB0
84:A092  16   8   STA $0006         ; Target Y comes from player $0BB0.
84:A095  16   8   BRA $84:A09A      ; Skip the explicit entry PHP and REP. Both paths reach $84:A09A with exactly one saved P and M16.
```

### 84:A097

Quantize a pair of points already in $0000..$0007.

```asm
; Source    M   X   Instruction       Interpretation
84:A097   8   8   PHP               ; PHP saves the input flags before any calculation. M8 and X8 at $82:B54D. The $88:89B6 caller enters M16 and X8.
84:A098   8   8   REP #$20          ; Normalize A to 16 bits. Arithmetic below assumes ordinary binary mode.
84:A09A  16   8   SEP #$10          ; Force short indices. Any former high halves of X and Y are lost.
84:A09C  16   8   PHD
84:A09D  16   8   LDA #$0000
84:A0A0  16   8   TCD               ; D now equals zero. The actor direct page is on the stack.
84:A0A1  16   8   LDX #$00
84:A0A3  16   8   LDA $04
84:A0A5  16   8   SEC
84:A0A6  16   8   SBC $00           ; dx = target X minus source X with 16-bit subtraction.
84:A0A8  16   8   STA $08
84:A0AA  16   8   BPL $84:A0B8      ; If bit 15 is set, take the two's complement and add $20 to X. The sign test uses N directly.
84:A0AC  16   8   EOR #$FFFF
84:A0AF  16   8   INC A
84:A0B0  16   8   STA $08
84:A0B2  16   8   TXA
84:A0B3  16   8   CLC
84:A0B4  16   8   ADC #$0020
84:A0B7  16   8   TAX
84:A0B8  16   8   LDA $02
84:A0BA  16   8   SEC
84:A0BB  16   8   SBC $06           ; dy = source Y minus target Y. Up is positive.
84:A0BD  16   8   STA $0A
84:A0BF  16   8   BPL $84:A0CD      ; Negative dy adds $10 to X after taking its magnitude.
84:A0C1  16   8   EOR #$FFFF
84:A0C4  16   8   INC A
84:A0C5  16   8   STA $0A
84:A0C7  16   8   TXA
84:A0C8  16   8   CLC
84:A0C9  16   8   ADC #$0010
84:A0CC  16   8   TAX
84:A0CD  16   8   LDA $0A
84:A0CF  16   8   CMP $08
84:A0D1  16   8   BCS $84:A0E1      ; Unsigned |dy| >= |dx| keeps the order. Equality avoids the swap.
84:A0D3  16   8   PHA
84:A0D4  16   8   LDA $08
84:A0D6  16   8   STA $0A
84:A0D8  16   8   PLA
84:A0D9  16   8   STA $08
84:A0DB  16   8   TXA
84:A0DC  16   8   CLC
84:A0DD  16   8   ADC #$0008        ; Otherwise swap the magnitudes and add 8 to X. Now $08 is minor and $0A major.
84:A0E0  16   8   TAX
84:A0E1  16   8   LDA $08
84:A0E3  16   8   ASL A
84:A0E4  16   8   ASL A
84:A0E5  16   8   ASL A
84:A0E6  16   8   STA $08           ; Store 8*minor modulo 65536.
84:A0E8  16   8   LDA $0A
84:A0EA  16   8   ASL A
84:A0EB  16   8   STA $0C           ; Store 2*major modulo 65536 for repeated addition.
84:A0ED  16   8   LDY #$04          ; Allow at most four increments of X.
84:A0EF  16   8   LDA $0A
84:A0F1  16   8   CMP $08
84:A0F3  16   8   BCS $84:A100      ; Stop on unsigned trial >= 8*minor. Equality takes the smaller step count.
84:A0F5  16   8   LDA $0A
84:A0F7  16   8   CLC
84:A0F8  16   8   ADC $0C
84:A0FA  16   8   STA $0A           ; Add twice the major leg after each failed comparison. The tested multiples are 1,3,5,7. If all four fail, scratch ends at 9*major without testing that value.
84:A0FC  16   8   INX               ; Advance one table entry.
84:A0FD  16   8   DEY
84:A0FE  16   8   BNE $84:A0EF      ; Repeat while Y remains positive.
84:A100  16   8   PLD               ; Restore caller D before the absolute table read.
84:A101  16   8   SEP #$20
84:A103   8   8   LDA $BB5A,X       ; A low = byte[$86:BB5A + X]. X is the sign and swap base plus step count. Y is 4 minus step count. A high is still the high byte of the final trial.
84:A106   8   8   PLP               ; Restore P, including the original carry, zero, negative and width bits. The caller must set flags from A explicitly.
```

### 84:A107

Return to the long caller.

```asm
; Source    M   X   Instruction       Interpretation
84:A107   8   8   RTL               ; RTL is width independent. Shown for the usual M8 caller. $88:89BA resumes M16.
```

### 82:B51C

Anglerge tests two opposite corners and a vertical limit.

```asm
; Source    M   X   Instruction       Interpretation
82:B51C   8   8   LDA $0C32
82:B51F   8   8   BNE $82:B588      ; Any nonzero $0C32 skips the test.
82:B521   8   8   REP #$20
82:B523  16   8   JSR $B58B         ; Prepare the maximum allowed first direction in +$38 with M16 and X8.
82:B526  16   8   JSR $B5B6         ; Prepare the minimum second direction in +$39.
82:B529  16   8   LDA $05
82:B52B  16   8   STA $0000
82:B52E  16   8   LDA $08
82:B530  16   8   CLC
82:B531  16   8   ADC #$FFE0
82:B534  16   8   STA $0002         ; The origin is (actor X, actor Y minus 32).
82:B537  16   8   LDA $0BAD
82:B53A  16   8   CLC
82:B53B  16   8   ADC #$0008
82:B53E  16   8   STA $0004
82:B541  16   8   LDA $0BB0
82:B544  16   8   CLC
82:B545  16   8   ADC #$0010
82:B548  16   8   STA $0006         ; First target is (player X plus 8, player Y plus 16).
82:B54B  16   8   SEP #$20
82:B54D   8   8   JSL $84A097       ; Caller sets M8. All three operand bytes resolve to the explicit-point service.
82:B551   8   8   CMP $38
82:B553   8   8   BEQ $82:B557      ; Equality passes, as does a lower direction.
82:B555   8   8   BCS $82:B588      ; Strictly greater rejects the first corner.
82:B557   8   8   REP #$21
82:B559  16   8   LDA $0BAD
82:B55C  16   8   ADC #$FFF8
82:B55F  16   8   STA $0004
82:B562  16   8   LDA $0BB0
82:B565  16   8   CLC
82:B566  16   8   ADC #$FFF0
82:B569  16   8   STA $0006         ; Replace only the target with (player X minus 8, player Y minus 16). The first call preserved the origin.
82:B56C  16   8   SEP #$20
82:B56E   8   8   JSL $84A097       ; Second explicit-point call.
82:B572   8   8   CMP $39
82:B574   8   8   BCC $82:B588      ; Reject directions below +$39. Equality is accepted on this side too.
82:B576   8   8   REP #$20
82:B578  16   8   LDA $0BB0
82:B57B  16   8   SEC
82:B57C  16   8   SBC $1E50
82:B57F  16   8   CMP $0F
82:B581  16   8   SEP #$20
82:B583   8   8   BCS $82:B588      ; Require unsigned player Y minus camera Y strictly less than the scan bottom word. Values above the camera can wrap and fail.
82:B585   8   8   LDA #$01          ; Return A=1, Z clear.
82:B587   8   8   RTS
```

### 82:B588

Reject a corner, vertical bound or status check.

```asm
; Source    M   X   Instruction       Interpretation
82:B588   8   8   LDA #$00          ; Return A=0, Z set. The callers consume Z from this load.
82:B58A   8   8   RTS
```

### 82:B58B

Map the first slope to the upper direction code.

```asm
; Source    M   X   Instruction       Interpretation
82:B58B  16   8   LDY #$0F          ; Y8 starts at 15. Test -32,-96,-160,-224,-352,-399 in that order.
82:B58D  16   8   LDA $1A
82:B58F  16   8   CMP #$FFE0
82:B592  16   8   BPL $82:B595      ; BPL skips each increment when the 16-bit subtraction sign is clear. Equality does not increment. These are N tests without overflow correction.
82:B594  16   8   INY
82:B595  16   8   CMP #$FFA0
82:B598  16   8   BPL $82:B59B
82:B59A  16   8   INY
82:B59B  16   8   CMP #$FF60
82:B59E  16   8   BPL $82:B5A1
82:B5A0  16   8   INY
82:B5A1  16   8   CMP #$FF20
82:B5A4  16   8   BPL $82:B5A7
82:B5A6  16   8   INY
82:B5A7  16   8   CMP #$FEA0
82:B5AA  16   8   BPL $82:B5AD
82:B5AC  16   8   INY
82:B5AD  16   8   CMP #$FE71
82:B5B0  16   8   BPL $82:B5B3
82:B5B2  16   8   INY
82:B5B3  16   8   STY $38           ; Store the resulting byte, range 15..21.
82:B5B5  16   8   RTS
```

### 82:B5B6

Map the second slope to the lower direction code.

```asm
; Source    M   X   Instruction       Interpretation
82:B5B6  16   8   LDY #$17          ; Y8 starts at 23. Use the same thresholds in reverse order.
82:B5B8  16   8   LDA $1C
82:B5BA  16   8   CMP #$FE71
82:B5BD  16   8   BMI $82:B5C0      ; BMI skips each decrement on a negative subtraction result. Equality decrements.
82:B5BF  16   8   DEY
82:B5C0  16   8   CMP #$FEA0
82:B5C3  16   8   BMI $82:B5C6
82:B5C5  16   8   DEY
82:B5C6  16   8   CMP #$FF20
82:B5C9  16   8   BMI $82:B5CC
82:B5CB  16   8   DEY
82:B5CC  16   8   CMP #$FF60
82:B5CF  16   8   BMI $82:B5D2
82:B5D1  16   8   DEY
82:B5D2  16   8   CMP #$FFA0
82:B5D5  16   8   BMI $82:B5D8
82:B5D7  16   8   DEY
82:B5D8  16   8   CMP #$FFE0
82:B5DB  16   8   BMI $82:B5DE
82:B5DD  16   8   DEY
82:B5DE  16   8   STY $39           ; Store the resulting byte, range 17..23.
82:B5E0  16   8   RTS
```

### 82:B239

Count an accepted corner test during extension.

```asm
; Source    M   X   Instruction       Interpretation
82:B239  16   8   LDA $08
82:B23B  16   8   SEC
82:B23C  16   8   SBC #$0020
82:B23F  16   8   SEC
82:B240  16   8   SBC $1E50
82:B243  16   8   CLC
82:B244  16   8   ADC $12
82:B246  16   8   STA $0F           ; Save actor Y minus 32 minus camera Y plus the current extent.
82:B248  16   8   SEP #$20
82:B24A   8   8   JSR $B51C
82:B24D   8   8   BEQ $82:B251      ; Skip increment if the test returned zero.
82:B24F   8   8   INC $3A           ; Increment the detection byte before jumping to the scan update.
82:B251   8   8   JMP $B419
```

### 82:B28C

Use accumulated detections to finish a sweep.

```asm
; Source    M   X   Instruction       Interpretation
82:B28C   8   8   LDA $3A
82:B28E   8   8   BNE $82:B29F      ; An existing count bypasses another segment and enters the hold.
82:B290   8   8   DEC $1F
82:B292   8   8   BNE $82:B2B0      ; A continuing duration goes to movement.
82:B294   8   8   LDX $1E
82:B296   8   8   INC $1E
82:B298   8   8   INC $1E
82:B29A   8   8   LDA $CBC2,X
82:B29D   8   8   BPL $82:B2A9      ; Nonnegative segment codes start another segment. The negative terminator takes the hold.
82:B29F   8   8   LDA #$0A
82:B2A1   8   8   STA $03
82:B2A3   8   8   LDA #$10
82:B2A5   8   8   STA $16           ; The hold counter is 16.
82:B2A7   8   8   BRA $82:B2C8
```

### 82:B282

Repeat the corner test while widening.

```asm
; Source    M   X   Instruction       Interpretation
82:B282   8   8   JSR $B51C
82:B285   8   8   BEQ $82:B289      ; Skip the increment on zero.
82:B287   8   8   INC $3A           ; Accumulate another detection.
82:B289   8   8   JMP $B419
```

### 82:B2CA

Repeat the corner test while sweeping.

```asm
; Source    M   X   Instruction       Interpretation
82:B2CA   8   8   JSR $B51C
82:B2CD   8   8   BEQ $82:B2D1      ; Skip the increment on zero.
82:B2CF   8   8   INC $3A           ; Accumulate another detection.
82:B2D1   8   8   JMP $B419
```

### 82:B310

Repeat the corner test while holding.

```asm
; Source    M   X   Instruction       Interpretation
82:B310   8   8   JSR $B51C
82:B313   8   8   BEQ $82:B317      ; Skip the increment on zero.
82:B315   8   8   INC $3A           ; Accumulate another detection.
82:B317   8   8   JMP $B419
```

### 82:B338

Repeat the corner test while closing.

```asm
; Source    M   X   Instruction       Interpretation
82:B338   8   8   JSR $B51C
82:B33B   8   8   BEQ $82:B33F      ; Skip the increment on zero.
82:B33D   8   8   INC $3A           ; Accumulate another detection.
82:B33F   8   8   JMP $B419
```

### 82:B5E1

A separate origin and angular range govern player displacement.

```asm
; Source    M   X   Instruction       Interpretation
82:B5E1   8   8   REP #$21          ; Clear C before the horizontal bound addition and select M16. X stays short for both byte checks.
82:B5E3  16   8   LDX $0C32
82:B5E6  16   8   BNE $82:B626      ; A nonzero $0C32 returns zero.
82:B5E8  16   8   LDX $1F0C
82:B5EB  16   8   BNE $82:B626      ; A nonzero $1F0C also returns zero.
82:B5ED  16   8   LDA $05
82:B5EF  16   8   ADC #$FF60
82:B5F2  16   8   CMP $0BAD
82:B5F5  16   8   BCS $82:B62B      ; Unsigned (actor X minus 160) >= player X returns $FF before quantization.
82:B5F7  16   8   LDA $05
82:B5F9  16   8   CLC
82:B5FA  16   8   ADC #$0010
82:B5FD  16   8   STA $0000
82:B600  16   8   LDA $08
82:B602  16   8   CLC
82:B603  16   8   ADC #$0009
82:B606  16   8   STA $0002         ; Origin is now (actor X plus 16, actor Y plus 9).
82:B609  16   8   LDA $0BAD
82:B60C  16   8   STA $0004
82:B60F  16   8   LDA $0BB0
82:B612  16   8   STA $0006         ; The target is the unadjusted player position.
82:B615  16   8   SEP #$20
82:B617   8   8   JSL $84A097       ; The third assigned long call returns an unsigned direction code.
82:B61B   8   8   CMP #$1C
82:B61D   8   8   BCS $82:B626      ; Reject codes at or above $1C.
82:B61F   8   8   CMP #$15
82:B621   8   8   BCC $82:B626      ; Reject codes below $15.
82:B623   8   8   LDA #$01          ; Codes $15..$1B inclusive return 1.
82:B625   8   8   RTS
```

### 82:B626

No displacement this visit.

```asm
; Source    M   X   Instruction       Interpretation
82:B626  16   8   SEP #$20          ; Early status checks arrive with M16, failed direction checks with M8. SEP normalizes both.
82:B628   8   8   LDA #$00          ; Return zero.
82:B62A   8   8   RTS
```

### 82:B62B

Cancel on excessive horizontal separation.

```asm
; Source    M   X   Instruction       Interpretation
82:B62B  16   8   SEP #$20
82:B62D   8   8   LDA #$FF          ; Return $FF with N set.
82:B62F   8   8   RTS
```

### 82:B0E3

Consume all three displacement results.

```asm
; Source    M   X   Instruction       Interpretation
82:B0E3   8   8   JSR $B5E1
82:B0E6   8   8   BEQ $82:B0E2      ; Zero goes to the preceding RTS without moving.
82:B0E8   8   8   BMI $82:B0D3      ; Negative cancels the current action.
82:B0EA   8   8   REP #$10
82:B0EC   8  16   LDA $02
82:B0EE   8  16   CMP #$06
82:B0F0   8  16   BEQ $82:B101      ; Positive selects the displacement path. Action 6 reads a separate table.
82:B0F2   8  16   LDY #$0200
82:B0F5   8  16   LDA $0BD3
82:B0F8   8  16   BIT #$04
82:B0FA   8  16   BEQ $82:B117      ; Otherwise choose +$0200, or +$01C0 if player bit 2 is set.
82:B0FC   8  16   LDY #$01C0
82:B0FF   8  16   BRA $82:B117
```

### 82:B0D3

Cancel the current attack and signal its linked record.

```asm
; Source    M   X   Instruction       Interpretation
82:B0D3   8   8   REP #$10
82:B0D5   8  16   LDX $36
82:B0D7   8  16   BEQ $82:B0DC      ; Skip the indexed signal if the slot pointer is zero.
82:B0D9   8  16   INC $000B,X       ; Increment linked +$0B.
82:B0DC   8  16   SEP #$10
82:B0DE   8   8   STZ $02           ; Reset action and phase before returning.
82:B0E0   8   8   STZ $03
82:B0E2   8   8   RTS
```

### 82:B101

Apply the displacement to player X in subpixels.

```asm
; Source    M   X   Instruction       Interpretation
82:B101   8  16   LDX #$0000
82:B104   8  16   LDA $0BD3
82:B107   8  16   BIT #$04
82:B109   8  16   BEQ $82:B10E      ; Bit 2 selects the second pair of table words.
82:B10B   8  16   LDX #$0004
82:B10E   8  16   LDA $1F
82:B110   8  16   BEQ $82:B114      ; A nonzero +$1F selects the odd word of that pair.
82:B112   8  16   INX
82:B113   8  16   INX
82:B114   8  16   LDY $CBAE,X       ; Read signed words at $86:CBAE with offsets 0,2,4,6. The four displacements are -1024,-512,-768,-320.
82:B117   8  16   STY $1A           ; Both branches store the chosen displacement as a word.
82:B119   8  16   SEP #$10
82:B11B   8   8   REP #$21
82:B11D  16   8   LDA $0BAC
82:B120  16   8   ADC $1A           ; Add it to the player X fraction and low integer byte.
82:B122  16   8   STA $0BAC
82:B125  16   8   SEP #$20
82:B127   8   8   STZ $0000
82:B12A   8   8   LDA $1B
82:B12C   8   8   BPL $82:B131
82:B12E   8   8   DEC $0000
82:B131   8   8   LDA $0BAE
82:B134   8   8   ADC $0000         ; Propagate carry with sign extension to high X.
82:B137   8   8   STA $0BAE
82:B13A   8   8   RTS
```

### 80:D550

Identify the two assigned actor selectors.

```asm
; Source    M   X   Instruction       Interpretation
80:D550   8   8   SEP #$20          ; Restricted dispatch can arrive with M8. Ordinary dispatch has M16 after snapshotting position. SEP selects M8 for either path.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E
80:D556   8   8   LDA $0A           ; Read +$0A and double the selector.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; The actor directory at $80:F8F3 uses little-endian bridge words in program bank $80.
```

### 80:FA6C

Bridge for type 3 $21.

```asm
; Source    M   X   Instruction       Interpretation
80:FA6C   8   8   JSL $82AE11       ; The actor directory leads to the bank $82 controller whose scan and displacement branches appear here.
80:FA70   8   8   RTS
```

### 80:FBDE

Bridge for type 3 $6B.

```asm
; Source    M   X   Instruction       Interpretation
80:FBDE   8   8   JSL $88E53F       ; Call the bank $88 platform controller.
80:FBE2   8   8   RTS
```

### 88:E53F

Separate platform lifecycle from heading and phase.

```asm
; Source    M   X   Instruction       Interpretation
88:E53F   8   8   LDX $01
88:E541   8   8   JMP ($E544,X)     ; Index the program-bank lifecycle words directly by +$01.
```

### 88:E556

Set the platform orbit center.

```asm
; Source    M   X   Instruction       Interpretation
88:E556   8   8   REP #$20
88:E558  16   8   LDA $0A
88:E55A  16   8   ASL A             ; With M16 the high bit of +$0B goes to carry.
88:E55B  16   8   LDA #$002A
88:E55E  16   8   LDX #$0C
88:E560  16   8   BCS $88:E567      ; Carry set keeps X center 42, clear changes it to 214.
88:E562  16   8   LDA #$00D6
88:E565  16   8   LDX #$00
88:E567  16   8   STA $05
88:E569  16   8   STA $35           ; Retain this center for the return target.
88:E56B  16   8   STX $33
88:E56D  16   8   LDA #$0070
88:E570  16   8   STA $08
88:E572  16   8   SEP #$20
88:E574   8   8   STZ $37           ; Initial orbit phase is zero.
```

### 88:E598

Only the idle path advances the orbit phase here.

```asm
; Source    M   X   Instruction       Interpretation
88:E598   8   8   LDA $0B9C
88:E59B   8   8   AND #$01
88:E59D   8   8   BNE $88:E5A9      ; Odd global counter values leave the phase unchanged.
88:E59F   8   8   LDA $0B
88:E5A1   8   8   BPL $88:E5A7      ; Nonnegative subtype increments. Negative decrements.
88:E5A3   8   8   DEC $37
88:E5A5   8   8   BRA $88:E5A9
```

### 88:E5A7

Commit an orbit coordinate and test the command.

```asm
; Source    M   X   Instruction       Interpretation
88:E5A7   8   8   INC $37
88:E5A9   8   8   LDA #$E0
88:E5AB   8   8   TRB $37           ; Mask to the low five bits.
88:E5AD   8   8   JSR $E841         ; Use the same orbit target helper as the later return.
88:E5B0   8   8   REP #$20
88:E5B2  16   8   LDA $0004
88:E5B5  16   8   STA $05
88:E5B7  16   8   LDA $0006
88:E5BA  16   8   STA $08
88:E5BC  16   8   SEP #$20
88:E5BE   8   8   LDA $0B
88:E5C0   8   8   BPL $88:E5D0      ; Nonnegative subtype checks the other command.
88:E5C2   8   8   LDA $1F41
88:E5C5   8   8   BEQ $88:E5DE      ; For a negative subtype, nonzero $1F41 selects lifecycle 6 and clears the action.
88:E5C7   8   8   LDA #$06
88:E5C9   8   8   STA $01
88:E5CB   8   8   STZ $02
88:E5CD   8   8   JMP $E807
```

### 88:E5D0

Command the other side.

```asm
; Source    M   X   Instruction       Interpretation
88:E5D0   8   8   LDA $1F40
88:E5D3   8   8   BEQ $88:E5DE      ; Nonzero $1F40 selects the same lifecycle and clears the action.
88:E5D5   8   8   LDA #$06
88:E5D7   8   8   STA $01
88:E5D9   8   8   STZ $02
88:E5DB   8   8   JMP $E807
```

### 88:E5F8

Dispatch the commanded action.

```asm
; Source    M   X   Instruction       Interpretation
88:E5F8   8   8   LDX $02
88:E5FA   8   8   JMP ($E5FD,X)     ; Seven action words in program bank $88. Two different direction entry points appear in this one controller.
```

### 88:E60B

Prepare the outward action.

```asm
; Source    M   X   Instruction       Interpretation
88:E60B   8   8   LDA #$02
88:E60D   8   8   STA $02           ; Select phase 2 and request sequence 4.
88:E60F   8   8   LDA #$04
88:E611   8   8   JSL $848F07
88:E615   8   8   JMP $E807
```

### 88:E618

Take one player heading for the outward leg.

```asm
; Source    M   X   Instruction       Interpretation
88:E618   8   8   JSL $848EEA
88:E61C   8   8   LDA $0F
88:E61E   8   8   BPL $88:E660      ; Wait for bit 7 before choosing velocity.
88:E620   8   8   LDA #$04
88:E622   8   8   STA $02
88:E624   8   8   JSL $84A07C       ; Convenience entry reads the current actor and player positions itself.
88:E628   8   8   ASL A
88:E629   8   8   ASL A
88:E62A   8   8   TAX               ; Index a signed word pair with 4*heading.
88:E62B   8   8   REP #$20
88:E62D  16   8   LDA $EE37,X       ; X and upward Y components at $86:EE37 and $86:EE39 are both doubled.
88:E630  16   8   ASL A
88:E631  16   8   STA $1A
88:E633  16   8   LDA $EE39,X
88:E636  16   8   ASL A
88:E637  16   8   STA $1C
88:E639  16   8   LDA $0BAD
88:E63C  16   8   STA $39           ; Retain the departure target as two integer words.
88:E63E  16   8   STA $0004
88:E641  16   8   LDA $0BB0
88:E644  16   8   STA $3B
88:E646  16   8   STA $0006
88:E649  16   8   LDA $05
88:E64B  16   8   STA $0000
88:E64E  16   8   LDA $08
88:E650  16   8   STA $0002
88:E653  16   8   JSL $80CEB0       ; Call the separate distance helper with the four coordinate words.
88:E657  16   8   LDA $0000
88:E65A  16   8   LSR A
88:E65B  16   8   LSR A
88:E65C  16   8   SEP #$20
88:E65E   8   8   STA $38           ; Store the low byte of its result shifted right twice. No minimum is imposed.
88:E660   8   8   JMP $E807
```

### 88:E663

Advance the outward leg using the stored velocity.

```asm
; Source    M   X   Instruction       Interpretation
88:E663   8   8   JSL $82820A
88:E667   8   8   DEC $38           ; Move before decrement. An initial zero wraps and takes 256 movement visits.
88:E669   8   8   BNE $88:E673
88:E66B   8   8   LDA #$06
88:E66D   8   8   STA $02           ; Select phase 6 on expiry.
88:E66F   8   8   LDA #$3C
88:E671   8   8   STA $38           ; Set the hold to 60.
88:E673   8   8   JMP $E807
```

### 88:E676

Wait before returning.

```asm
; Source    M   X   Instruction       Interpretation
88:E676   8   8   DEC $38
88:E678   8   8   BNE $88:E67E      ; Only the final decrement selects phase 8. The return movement begins on a later dispatch.
88:E67A   8   8   LDA #$08
88:E67C   8   8   STA $02
88:E67E   8   8   JMP $E807
```

### 88:E681

Recompute the heading toward the orbit point on each return visit.

```asm
; Source    M   X   Instruction       Interpretation
88:E681   8   8   JSR $E841         ; Build target words at $0004 and $0006 using orbit phase, not the saved player position.
88:E684   8   8   REP #$20
88:E686  16   8   LDA $05
88:E688  16   8   STA $0000
88:E68B  16   8   LDA $08
88:E68D  16   8   STA $0002         ; Put current integer X and Y in $0000 and $0002.
88:E690  16   8   SEP #$20
88:E692   8   8   JSL $84A097       ; The four target and origin words are caller-supplied. Use M8 and X8.
88:E696   8   8   ASL A
88:E697   8   8   ASL A
88:E698   8   8   TAX               ; Two shifts give a four-byte stride.
88:E699   8   8   REP #$20
88:E69B  16   8   LDA $EE37,X       ; Use the base component pair this time, without doubling.
88:E69E  16   8   STA $1A
88:E6A0  16   8   LDA $EE39,X
88:E6A3  16   8   STA $1C
88:E6A5  16   8   JSL $82820A       ; Step with M16. The integrator leaves the two target words intact.
88:E6A9  16   8   LDA $08
88:E6AB  16   8   SEC
88:E6AC  16   8   SBC $0006
88:E6AF  16   8   BCS $88:E6B5      ; Form absolute integer Y distance using the subtraction carry.
88:E6B1  16   8   EOR #$FFFF
88:E6B4  16   8   INC A
88:E6B5  16   8   CMP #$0002
88:E6B8  16   8   BCS $88:E6D7      ; Distance >=2 bypasses phase advancement. This branch reaches $88:E6D7 with M16.
88:E6BA  16   8   LDA $05
88:E6BC  16   8   SEC
88:E6BD  16   8   SBC $0004
88:E6C0  16   8   BCS $88:E6C6
88:E6C2  16   8   EOR #$FFFF
88:E6C5  16   8   INC A
88:E6C6  16   8   CMP #$0002
88:E6C9  16   8   SEP #$20
88:E6CB   8   8   BCS $88:E713      ; Require absolute X distance below 2 as well. The failed X path uses $88:E713.
88:E6CD   8   8   LDA #$0A
88:E6CF   8   8   STA $02           ; Both differences are at most one pixel. Select phase $0A and request sequence 5.
88:E6D1   8   8   LDA #$05
88:E6D3   8   8   JSL $848F07
88:E6D7   8   8   JMP $E807         ; The common tail starts with REP #$20 and accepts both M8 and M16.
```

### 88:E713

Exit a failed X tolerance check.

```asm
; Source    M   X   Instruction       Interpretation
88:E713   8   8   JMP $E807         ; Rejoin the common platform tail.
```

### 88:E807

Normalize the platform tail width.

```asm
; Source    M   X   Instruction       Interpretation
88:E807   8   8   REP #$20          ; This normalizes the Y-failure M16 and the other M8 paths.
88:E809  16   8   LDA #$D859
88:E80C  16   8   STA $20           ; Install the first interaction offset.
```

### 88:E841

Generate the orbit target from the current phase.

```asm
; Source    M   X   Instruction       Interpretation
88:E841   8   8   LDA $37
88:E843   8   8   ASL A
88:E844   8   8   ASL A
88:E845   8   8   TAX               ; Multiply the five-bit phase by four.
88:E846   8   8   REP #$20
88:E848  16   8   LDA $EEB7,X       ; Read a different vector table at $86:EEB7. Three shifts and XBA expose the high byte of the scaled word.
88:E84B  16   8   ASL A
88:E84C  16   8   ASL A
88:E84D  16   8   ASL A
88:E84E  16   8   XBA
88:E84F  16   8   BIT #$0080
88:E852  16   8   BEQ $88:E859      ; Bit 7 distinguishes zero from sign extension. Values correspond to the signed table component shifted right by five.
88:E854  16   8   ORA #$FF00
88:E857  16   8   BRA $88:E85C
```

### 88:E859

Commit orbit X and scale orbit Y.

```asm
; Source    M   X   Instruction       Interpretation
88:E859  16   8   AND #$00FF
88:E85C  16   8   CLC
88:E85D  16   8   ADC $35           ; Add the signed component to the stored X center.
88:E85F  16   8   STA $0004         ; Target X survives the direction call.
88:E862  16   8   LDA $EEB9,X       ; Read the corresponding vertical component at $86:EEB9 + 4*phase.
88:E865  16   8   ASL A
88:E866  16   8   ASL A
88:E867  16   8   ASL A
88:E868  16   8   XBA
88:E869  16   8   BIT #$0080
88:E86C  16   8   BEQ $88:E873      ; Use the same signed high-byte extraction.
88:E86E  16   8   ORA #$FF00
88:E871  16   8   BRA $88:E876
```

### 88:E873

Commit orbit Y and restore the accumulator width.

```asm
; Source    M   X   Instruction       Interpretation
88:E873  16   8   AND #$00FF
88:E876  16   8   CLC
88:E877  16   8   ADC #$0070        ; Add the signed offset to 112.
88:E87A  16   8   STA $0006         ; Target Y is the second scratch word of the destination pair.
88:E87D  16   8   SEP #$20
88:E87F   8   8   RTS
```

### 82:820A

Integrate the chosen velocity and preserve the destination words.

```asm
; Source    M   X   Instruction       Interpretation
82:820A  16   8   PHP               ; Save entry widths. The return leg calls with M16, the outbound leg with M8.
82:820B  16   8   REP #$21
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A           ; Add horizontal velocity to the fraction and low integer byte of X.
82:8211  16   8   STA $04
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C
82:821B   8   8   DEC A
82:821C   8   8   ADC $06
82:821E   8   8   STA $06
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract upward velocity from Y.
82:8227  16   8   STA $07
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000         ; Sign extension temporarily uses $0000. It may destroy the old origin low byte but does not touch target words $0004 and $0006.
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000
82:823A   8   8   STA $09
82:823C   8   8   PLP               ; Restore status including the caller widths.
```

### 82:823D

Return after the movement update.

```asm
; Source    M   X   Instruction       Interpretation
82:823D  16   8   RTL               ; The return leg resumes with M16 for the distance checks.
```

### 88:8972

A word-mode caller explicitly discards the residual high byte.

```asm
; Source    M   X   Instruction       Interpretation
88:8972   8   8   STZ $38
88:8974   8   8   LDA #$03
88:8976   8   8   JSL $848F07
88:897A   8   8   JSL $849086
88:897E   8   8   AND #$0F
88:8980   8   8   CMP #$06
88:8982   8   8   BCS $88:89E1      ; Only random low nibbles 0..5 take this branch.
88:8984   8   8   LDA #$02
88:8986   8   8   STA $03
88:8988   8   8   REP #$20          ; REP sets M16 before target preparation.
88:898A  16   8   LDA $1E4D
88:898D  16   8   CLC
88:898E  16   8   ADC #$0080
88:8991  16   8   CMP $05
88:8993  16   8   LDA #$0030
88:8996  16   8   BCC $88:899B      ; If camera X plus 128 is below actor X use offset 48, otherwise 208. LDA preserves the carry used by BCC.
88:8998  16   8   LDA #$00D0
88:899B  16   8   CLC
88:899C  16   8   ADC $1E4D
88:899F  16   8   STA $0004
88:89A2  16   8   LDA $1E50
88:89A5  16   8   CLC
88:89A6  16   8   ADC #$0030
88:89A9  16   8   STA $0006         ; Target Y is camera Y plus 48.
88:89AC  16   8   LDA $05
88:89AE  16   8   STA $0000
88:89B1  16   8   LDA $08
88:89B3  16   8   STA $0002
88:89B6  16   8   JSL $84A097       ; Call the explicit entry with M16.
88:89BA  16   8   AND #$00FF        ; AND #$00FF is a three-byte instruction here. It keeps only the returned direction.
88:89BD  16   8   ASL A
88:89BE  16   8   ASL A
88:89BF  16   8   TAX
88:89C0  16   8   LDA $EE37,X       ; Index $86:EE37 with four times the code.
88:89C3  16   8   STA $1A
88:89C5  16   8   LDA $EE39,X
88:89C8  16   8   STA $1C
88:89CA  16   8   JSL $80CEB0       ; The distance helper reuses the preserved input points.
88:89CE  16   8   SEP #$20
88:89D0   8   8   LDA $0000
88:89D3   8   8   INC A
88:89D4   8   8   STA $34           ; Store its low byte incremented by one.
88:89D6   8   8   LDA #$40
88:89D8   8   8   TRB $11
88:89DA   8   8   LDX $1B
88:89DC   8   8   BMI $88:89E0
88:89DE   8   8   TSB $11
88:89E0   8   8   RTS
```

### 83:90AF

Steer toward a linked target by one heading step.

```asm
; Source    M   X   Instruction       Interpretation
83:90AF   8   8   REP #$10
83:90B1   8  16   LDX $0C           ; Load the actor address with X16. Reject inactive records, zero low health or nonzero +$30.
83:90B3   8  16   LDA $0000,X
83:90B6   8  16   BEQ $83:910E
83:90B8   8  16   LDA $0027,X
83:90BB   8  16   AND #$7F
83:90BD   8  16   BEQ $83:910E
83:90BF   8  16   LDA $0030,X
83:90C2   8  16   BNE $83:910E
83:90C4   8  16   REP #$20          ; Read the actor and target coordinates as words.
83:90C6  16  16   LDA $05
83:90C8  16  16   STA $0000
83:90CB  16  16   LDA $08
83:90CD  16  16   STA $0002
83:90D0  16  16   LDA $0005,X
83:90D3  16  16   STA $0004
83:90D6  16  16   LDA $0008,X
83:90D9  16  16   STA $0006
83:90DC  16  16   SEP #$30          ; Select M8 and X8 for the call.
83:90DE   8   8   JSL $84A097       ; Quantize toward the linked integer point.
83:90E2   8   8   STA $3B
83:90E4   8   8   SEC
83:90E5   8   8   SBC $37
83:90E7   8   8   BEQ $83:910D      ; No turn on an exact match.
83:90E9   8   8   AND #$1F
83:90EB   8   8   CMP #$10
83:90ED   8   8   BCC $83:90F3      ; Wrapped differences 1..15 increment the current code. For 16..31 decrement twice before the common increment.
83:90EF   8   8   DEC $37
83:90F1   8   8   DEC $37
83:90F3   8   8   INC $37
83:90F5   8   8   LDA $37
83:90F7   8   8   AND #$1F
83:90F9   8   8   STA $37           ; Mask the result back to 0..31.
83:90FB   8   8   TAX
83:90FC   8   8   LDA $BEB0,X
83:90FF   8   8   CMP $3D
83:9101   8   8   BEQ $83:910D      ; If the mapped selection already matches, skip the update.
83:9103   8   8   STA $3D
83:9105   8   8   JSL $848F07
83:9109   8   8   JSL $848FCA
83:910D   8   8   RTS
```

### 83:910E

Reject an invalid link.

```asm
; Source    M   X   Instruction       Interpretation
83:910E   8  16   SEP #$30          ; Restore short indices.
83:9110   8   8   STZ $0D           ; Clear the high byte of the actor link.
83:9112   8   8   RTS
```

### 83:AB6E

A second linked record switches between the two direction services.

```asm
; Source    M   X   Instruction       Interpretation
83:AB6E   8   8   LDX $01
83:AB70   8   8   JMP ($AB73,X)     ; Select by lifecycle offsets 0,2,4 in bank $83.
```

### 83:AB79

Initially aim at the player.

```asm
; Source    M   X   Instruction       Interpretation
83:AB79   8   8   STZ $28
83:AB7B   8   8   JSL $84A07C       ; Use the convenience entry with the record as direct page.
83:AB7F   8   8   STA $37           ; Save the direction, then double each selected velocity component.
83:AB81   8   8   ASL A
83:AB82   8   8   ASL A
83:AB83   8   8   TAX
83:AB84   8   8   REP #$20
83:AB86  16   8   LDA $EE37,X
83:AB89  16   8   ASL A
83:AB8A  16   8   STA $1A
83:AB8C  16   8   LDA $EE39,X
83:AB8F  16   8   ASL A
83:AB90  16   8   STA $1C
```

### 83:ABDD

The return branch changes the destination.

```asm
; Source    M   X   Instruction       Interpretation
83:ABDD   8   8   REP #$30
83:ABDF  16  16   LDX $0C           ; Use the full linked slot address.
83:ABE1  16  16   LDA $0005,X
83:ABE4  16  16   STA $0004
83:ABE7  16  16   LDA $0008,X
83:ABEA  16  16   SEC
83:ABEB  16  16   SBC #$0010        ; Aim 16 pixels above the linked origin.
83:ABEE  16  16   STA $0006
83:ABF1  16  16   LDA $05
83:ABF3  16  16   STA $0000
83:ABF6  16  16   LDA $08
83:ABF8  16  16   STA $0002
83:ABFB  16  16   SEP #$30          ; Restore short registers before the long call.
83:ABFD   8   8   JSL $84A097       ; Use explicit points for the new target.
83:AC01   8   8   SEC
83:AC02   8   8   SBC $37
83:AC04   8   8   BEQ $83:AC10      ; A zero difference goes straight to masking.
83:AC06   8   8   AND #$10
83:AC08   8   8   BEQ $83:AC0E      ; Difference bit 4 selects decrement when set and increment when clear.
83:AC0A   8   8   DEC $37
83:AC0C   8   8   BRA $83:AC10
```

### 83:AC0E

Apply the adjusted heading.

```asm
; Source    M   X   Instruction       Interpretation
83:AC0E   8   8   INC $37
83:AC10   8   8   LDA $37
83:AC12   8   8   AND #$1F          ; Wrap to 32 directions even when the current direction just crossed zero.
83:AC14   8   8   STA $37
83:AC16   8   8   ASL A
83:AC17   8   8   ASL A
83:AC18   8   8   TAX
83:AC19   8   8   REP #$30
83:AC1B  16  16   LDA $EE37,X       ; Read and double both components.
83:AC1E  16  16   ASL A
83:AC1F  16  16   STA $1A
83:AC21  16  16   LDA $EE39,X
83:AC24  16  16   ASL A
83:AC25  16  16   STA $1C
83:AC27  16  16   JSL $82820A       ; Advance the position with both registers wide.
```

### 88:8EB9

Convert a heading to a bounded projectile subtype.

```asm
; Source    M   X   Instruction       Interpretation
88:8EB9   8   8   REP #$20
88:8EBB  16   8   LDA $05
88:8EBD  16   8   STA $0000
88:8EC0  16   8   LDA $08
88:8EC2  16   8   CLC
88:8EC3  16   8   ADC #$0030
88:8EC6  16   8   STA $0002         ; Use the current object displaced down by 48 pixels.
88:8EC9  16   8   LDA $0BAD
88:8ECC  16   8   STA $0004
88:8ECF  16   8   LDA $0BB0
88:8ED2  16   8   STA $0006
88:8ED5  16   8   SEP #$20
88:8ED7   8   8   JSL $84A097       ; Aim at the unadjusted player point.
88:8EDB   8   8   LSR A             ; Form floor(code / 2) minus 4.
88:8EDC   8   8   SEC
88:8EDD   8   8   SBC #$04
88:8EDF   8   8   BEQ $88:8EEB      ; Zero and negative results use 1.
88:8EE1   8   8   BMI $88:8EEB
88:8EE3   8   8   CMP #$08
88:8EE5   8   8   BCC $88:8EED      ; Positive values below 8 survive. Larger values become 7.
88:8EE7   8   8   LDA #$07
88:8EE9   8   8   BRA $88:8EED
```

### 88:8EEB

Prepare three allocation attempts.

```asm
; Source    M   X   Instruction       Interpretation
88:8EEB   8   8   LDA #$01
88:8EED   8   8   STA $0000         ; Save the clamped base from 1 through 7.
88:8EF0   8   8   LDY #$02
88:8EF2   8   8   JSL $828358       ; Search the $40-byte pool at $1428. The allocator returns X16.
```

### 88:8EF6

Use the direction in three descending subtypes.

```asm
; Source    M   X   Instruction       Interpretation
88:8EF6   8  16   BNE $88:8F21      ; Failure skips all remaining records.
88:8EF8   8  16   INC $0000,X
88:8EFB   8  16   LDA #$11
88:8EFD   8  16   STA $000A,X       ; Claim selector $11.
88:8F00   8  16   TYA
88:8F01   8  16   CLC
88:8F02   8  16   ADC $0000
88:8F05   8  16   STA $000B,X       ; Store base + Y for Y=2,1,0.
88:8F08   8  16   REP #$20
88:8F0A  16  16   LDA $05
88:8F0C  16  16   STA $0005,X
88:8F0F  16  16   LDA $08
88:8F11  16  16   CLC
88:8F12  16  16   ADC #$0030
88:8F15  16  16   STA $0008,X
88:8F18  16  16   TDC
88:8F19  16  16   STA $000C,X       ; Link the new record to the creator.
88:8F1C  16  16   SEP #$20
88:8F1E   8  16   DEY
88:8F1F   8  16   BPL $88:8EF2      ; Continue until Y underflows.
88:8F21   8  16   SEP #$30
88:8F23   8   8   LDA #$79
88:8F25   8   8   JSL $8088A2
88:8F29   8   8   RTS
```

### 82:8479

Compare ordinary Boomerang Cutter steering with the explicit callers.

```asm
; Source    M   X   Instruction       Interpretation
82:8479   8   8   DEC $37
82:847B   8   8   BNE $82:84AC      ; A nonzero delay skips the turn.
82:847D   8   8   LDA #$02
82:847F   8   8   STA $37           ; Reload two ticks.
82:8481   8   8   JSL $84A07C       ; Compute a player heading from this projectile.
82:8485   8   8   SEC
82:8486   8   8   SBC $38
82:8488   8   8   AND #$1F
82:848A   8   8   CMP #$10
82:848C   8   8   BCC $82:8492      ; With difference masked to 31, values 0..15 increment, including exact alignment. Values 16..31 decrement.
82:848E   8   8   DEC $38
82:8490   8   8   BRA $82:8494
```

### 82:8492

Commit the updated heading and components.

```asm
; Source    M   X   Instruction       Interpretation
82:8492   8   8   INC $38
82:8494   8   8   LDA $38
82:8496   8   8   AND #$1F
82:8498   8   8   STA $38           ; Wrap the adjusted heading.
82:849A   8   8   JSL $8284F2       ; Same-bank JSL still carries all three address bytes.
82:849E   8   8   REP #$20
82:84A0  16   8   LDA $0000
82:84A3  16   8   STA $1A           ; Write both scaled velocity words before movement.
82:84A5  16   8   LDA $0002
82:84A8  16   8   STA $1C
82:84AA  16   8   SEP #$20
82:84AC   8   8   JSL $82820A
```

### 82:84F2

Scale each normal cutter component using signed shifts.

```asm
; Source    M   X   Instruction       Interpretation
82:84F2   8   8   ASL A
82:84F3   8   8   ASL A
82:84F4   8   8   TAX
82:84F5   8   8   PHD
82:84F6   8   8   PEA $0000
82:84F9   8   8   PLD               ; Use scratch page zero after multiplying heading by four.
82:84FA   8   8   REP #$20
82:84FC  16   8   LDA $EE37,X
82:84FF  16   8   AND #$8000
82:8502  16   8   STA $00           ; Save the X sign bit. Repeat for Y.
82:8504  16   8   LDA $EE39,X
82:8507  16   8   AND #$8000
82:850A  16   8   STA $02
82:850C  16   8   LDA $EE37,X
82:850F  16   8   ASL A
82:8510  16   8   STA $04
82:8512  16   8   LDA $EE37,X
82:8515  16   8   LSR A
82:8516  16   8   ORA $00
82:8518  16   8   LSR A
82:8519  16   8   ORA $00           ; Restore the sign bit after each of two logical right shifts.
82:851B  16   8   CLC
82:851C  16   8   ADC $04
82:851E  16   8   STA $00           ; Store 2*v + arithmetic_shift_right(v,2) for X.
82:8520  16   8   LDA $EE39,X
82:8523  16   8   ASL A
82:8524  16   8   STA $06
82:8526  16   8   LDA $EE39,X
82:8529  16   8   LSR A
82:852A  16   8   ORA $02
82:852C  16   8   LSR A
82:852D  16   8   ORA $02
82:852F  16   8   CLC
82:8530  16   8   ADC $06
82:8532  16   8   STA $02           ; Store the same form for Y.
82:8534  16   8   PLD               ; Restore the projectile page and return with M8.
82:8535  16   8   SEP #$20
82:8537   8   8   RTL
```

## Sources

- `EnemyExtractor/PlayerWeaponExtractor.BoomerangCutter.cs`
- `XSharp/Engine/Players/X1BoomerangCutterControl.cs`
- `XSharp/Engine/Players/X1BoomerangCutterData.g.cs`
- `EnemyExtractor/Data/catalog.json`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/WolfSigma.cs`
- `docs/parity/x1-boomerang-cutter/README.md`

## Open questions

- The source spans for AimPlayer and Aim in HunterBaseStudio mmx1-boomer-kuwanger.json match the local 27-byte and 113-byte ranges. The explicit-point direction service is shared across unrelated callers. The WolfSigma class in the checked XSharp source has no matching implementation of the platform return logic.
- XSharp X1BoomerangCutterControl.DirectionTo subtracts floored coordinates and compares wider integer products. Its table, ordinary thresholds and tie policy match the reviewed path. The ROM wraps at 16 bits. For a synthetic dx=dy=8192, 8*minor wraps to zero and the ROM maps to 0 while the wider formula maps to 4. No stage reachability is implied.
- Static analysis verifies control paths and tables. The additional caller search covered direct long operands in program banks $80 through $88. Mirrored calls, computed calls, live scheduling and exact scene behavior were not exhaustively tested.
