# X2 — B92. Sole Solar landing, carriage, side slide and underside guard

Entry $07:B3AE at file $03B3AE, DBR $06, M8/X8 and D at Sole Solar. The body writes $80 and probes the player before movement. An upper overlap adds bit zero there and bit two to player +$2C. The post-movement routine then adds the body delta. The next player pass consumes the combined floor bit before that transient field is cleared.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player | +$20 | 2 | Collision descriptor in bank six. | `08:D86D`, `08:D89B` |
| Player | +$2B | 2 | Terrain mask, then transient actor mask. | `08:9436`, `08:9438`, `08:9493`, `08:CCD7`, `08:CD29` |
| Player | +$5E | 1 | Combined mask consumed by movement. | `08:943A`, `08:98DC`, `08:993C` |
| Player | +$9C | 4 | Two controlled input words. | `08:9463`, `08:9467` |
| Body | +$20 | 2 | Bank-six solid receiver. | `07:AE59`, `08:D866`, `08:D89E` |
| Body | +$22 | 4 | Previous whole X and Y. | `08:CD34`, `08:CD40` |
| Body | +$2C | 1 | Crush guard and rider flag. | `07:B3B0`, `07:B3B7`, `07:B2EE`, `08:CCE7`, `08:CD00` |
| Low WRAM | $09E0 | 2 | Player integer Y. | `00:CE84`, `08:CD25`, `08:CD46` |
| Scratch | $0006 | 2 | Inclusive vertical overlap depth. | `08:D94C`, `08:CCAC`, `08:CCEC`, `08:CD16` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:CEA5` | `28 94 08` | encoded | `08:9428` | `00:CEA4` | Player update. |
| `00:CEEF` | `C1 D1` | `00` | `00:D1C1` | `00:CEEE` | Regular actors. |
| `00:CF1B` | `14 C3 08` | encoded | `08:C314` | `00:CF1A` | Foreground. |
| `00:CF3A` | `08 D0` | `00` | `00:D008` | `00:CF39` | Small effects. |
| `08:98E3` | `31 BA` | `08` | `08:BA31` | `08:98E2` | Landing. |
| `08:9947` | `57 BA` | `08` | `08:BA57` | `08:9946` | Slide. |
| `08:9C21` | `47 BA` | `08` | `08:BA47` | `08:9C20` | Kick. |
| `07:AF45` | `AE B3` | `07` | `07:B3AE` | `07:AF44` | Rising test. |
| `07:AF65` | `AE B3` | `07` | `07:B3AE` | `07:AF64` | Open test. |
| `07:B3B3` | `7F CC 08` | encoded | `08:CC7F` | `07:B3B2` | Solid overlap. |
| `07:B3BE` | `2E CD 08` | encoded | `08:CD2E` | `07:B3BD` | Post-movement carry. |
| `08:CC99` | `65 D8 08` | encoded | `08:D865` | `08:CC98` | Two boxes. |
| `08:963C` | `A2 98` | `08` | `08:98A2` | `08:9631` | Player falling. |
| `08:963E` | `79 99` | `08` | `08:9979` | `08:9631` | Player landing. |
| `08:9646` | `A6 9B` | `08` | `08:9BA6` | `08:9631` | Player wall slide. |
| `07:AEFB` | `01 AF` | `07` | `07:AF01` | `07:AEF8` | Nested offset 0. |
| `07:AEFD` | `2D AF` | `07` | `07:AF2D` | `07:AEF8` | Nested offset 2. |
| `07:AEFF` | `44 AF` | `07` | `07:AF44` | `07:AEF8` | Nested offset 4. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:C525` | `034525` | `08:D8D7`, `08:D8A5`, `08:D8B0` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `06:0000`, first byte index 50469. Sole Solar body offsets and radii. |
| `06:A153` | `032153` | `08:D8BD`, `08:D8A9`, `08:D8B4` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `06:0000`, first byte index 41299. Standing player offsets and radii. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:CE73

Save both integer positions before the player moves.

```asm
; Source    M   X   Instruction       Interpretation
00:CE73   8   8   PHP
00:CE74   8   8   PHD
00:CE75   8   8   REP #$20
00:CE77  16   8   SEP #$10
00:CE79  16   8   LDX $1F2B
00:CE7C  16   8   BNE $00:CE8A
00:CE7E  16   8   LDA $09DD
00:CE81  16   8   STA $09FA         ; Player previous X.
00:CE84  16   8   LDA $09E0
00:CE87  16   8   STA $09FC         ; Player previous Y. On visit 18 from Y 835 this is 873.
00:CE8A  16   8   SEP #$20
00:CE8C   8   8   INC $09CC         ; Increment the update clock.
00:CE8F   8   8   STZ $1F1E
00:CE92   8   8   LDX $1F27
```

### 00:CE9C

Consume prior contact before starting a new scan.

```asm
; Source    M   X   Instruction       Interpretation
00:CE9C   8   8   JSR $CF4F
00:CE9F   8   8   LDX $1F24
00:CEA2   8   8   BNE $00:CEA8
00:CEA4   8   8   JSL $089428       ; Player runs before ordinary actors.
00:CEA8   8   8   STZ $0A04         ; Explicit transient reset. The player also clears its own +$2C.
```

### 00:CEEE

Run regular actors.

```asm
; Source    M   X   Instruction       Interpretation
00:CEEE   8   8   JSR $D1C1         ; Sole Solar corrects the current player position here.
00:CEF1   8   8   LDA $1F35
00:CEF4   8   8   BEQ $00:CF10
```

### 00:CF10

Use the corrected position for foreground and camera processing.

```asm
; Source    M   X   Instruction       Interpretation
00:CF10   8   8   LDA #$80
00:CF12   8   8   STA $1F2E
00:CF15   8   8   LDX $1F2B
00:CF18   8   8   BNE $00:CF1E
00:CF1A   8   8   JSL $08C314       ; The terrain bit at $0A03 is independent of the new actor bit at $0A04.
00:CF1E   8   8   STZ $1F2E
00:CF21   8   8   LDX $1F2B
00:CF24   8   8   BNE $00:CF2F
00:CF26   8   8   JSR $DDDC         ; The camera bounds hold the same view in each control.
00:CF29   8   8   JSR $D228
00:CF2C   8   8   JSR $DEDC
00:CF2F   8   8   LDX $1F29
```

### 00:CF39

Small objects run after terrain.

```asm
; Source    M   X   Instruction       Interpretation
00:CF39   8   8   JSR $D008         ; The displayed stem makes no second body probe.
```

### 08:9428

Combine the two preceding contact masks.

```asm
; Source    M   X   Instruction       Interpretation
08:9428   8   8   PHP
08:9429   8   8   PHD
08:942A   8   8   SEP #$30
08:942C   8   8   PEA $09D8
08:942F   8   8   PLD
08:9430   8   8   JSL $08D71C
08:9434   8   8   STA $65
08:9436   8   8   LDA $2B           ; Read the terrain mask.
08:9438   8   8   ORA $2C           ; Merge last visit’s actor contact.
08:943A   8   8   STA $5E           ; The airborne branch reads this combined byte.
```

### 08:9463

Merge controlled button words before the player action.

```asm
; Source    M   X   Instruction       Interpretation
08:9463  16   8   LDA $9C
08:9465  16   8   TSB $36           ; Held directions.
08:9467  16   8   LDA $9E
08:9469  16   8   TSB $3A           ; Jump edge on 104 in either wall approach.
08:946B  16   8   SEP #$20
```

### 08:9479

Dispatch player mode two.

```asm
; Source    M   X   Instruction       Interpretation
08:9479   8   8   LDX $01
08:947B   8   8   JSR ($94C6,X)     ; Active movement.
08:947E   8   8   JSR $C029
```

### 08:948B

Clear transient inputs after the player action.

```asm
; Source    M   X   Instruction       Interpretation
08:948B   8   8   REP #$20
08:948D  16   8   STZ $9C
08:948F  16   8   STZ $9E
08:9491  16   8   SEP #$20
08:9493   8   8   STZ $2C           ; Current actor contact is still to come.
```

### 08:962F

Use the even player action offset.

```asm
; Source    M   X   Instruction       Interpretation
08:962F   8   8   LDX $02
08:9631   8   8   JMP ($9634,X)     ; Offsets eight and $12 select falling and sliding.
```

### 08:98A2

Select the airborne step.

```asm
; Source    M   X   Instruction       Interpretation
08:98A2   8   8   LDX $03
08:98A4   8   8   JMP ($98A7,X)     ; Offset two reaches the floor test via $98CD.
```

### 08:98DC

Change action on a prior floor hit.

```asm
; Source    M   X   Instruction       Interpretation
08:98DC   8   8   LDA $5E
08:98DE   8   8   BIT #$04          ; Accept either floor source.
08:98E0   8   8   BEQ $08:98E8
08:98E2   8   8   JSR $BA31         ; Visit 19 from (1035,835), or 99 after falling onto the open body.
08:98E5   8   8   JMP $9979         ; Enter the landing dispatcher on this same visit.
```

### 08:9938

Test a held direction against the prior side contact.

```asm
; Source    M   X   Instruction       Interpretation
08:9938   8   8   LDA $37
08:993A   8   8   AND #$03
08:993C   8   8   BIT $5E           ; Pressing inward preserves the side bit.
08:993E   8   8   BEQ $08:9949
08:9940   8   8   LDA $2D
08:9942   8   8   CMP #$36
08:9944   8   8   BEQ $08:9949
08:9946   8   8   JSR $BA57         ; Visit 101 after entering on 100.
```

### 08:9979

Landing step dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:9979   8   8   LDX $03
08:997B   8   8   JMP ($997E,X)     ; Use the step selected by the transition.
```

### 08:9BA6

Slide dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
08:9BA6   8   8   LDX $03
08:9BA8   8   8   JMP ($9BAB,X)     ; Step zero on 102, then two.
```

### 08:9BAF

Start the wall hold.

```asm
; Source    M   X   Instruction       Interpretation
08:9BAF   8   8   LDA #$02
08:9BB1   8   8   STA $03
08:9BB3   8   8   LDA #$12
08:9BB5   8   8   JSL $008549
08:9BB9   8   8   JSR $BE74
08:9BBC   8   8   LDA #$08
08:9BBE   8   8   STA $77           ; Eight before ordinary downward sliding.
```

### 08:9C03

Convert a fresh jump on the actor side to the kick path.

```asm
; Source    M   X   Instruction       Interpretation
08:9C03   8   8   LDA $3B
08:9C05   8   8   BIT #$80          ; Edge $80 on visit 104.
08:9C07   8   8   BEQ $08:9C23
08:9C09   8   8   LDA $4E
08:9C0B   8   8   STA $4F
08:9C0D   8   8   JSL $08D673       ; Check nearby terrain first.
08:9C11   8   8   LDA $2C           ; The previous actor bit remains available inside player processing.
08:9C13   8   8   BIT #$03
08:9C15   8   8   BEQ $08:9C1B
08:9C17   8   8   LDA #$01
08:9C19   8   8   STA $81           ; Assert wall availability from either side.
08:9C1B   8   8   LDA $4E
08:9C1D   8   8   EOR #$40
08:9C1F   8   8   TAY
08:9C20   8   8   JMP $BA47         ; Select action $10.
```

### 08:BA31

Landing request.

```asm
; Source    M   X   Instruction       Interpretation
08:BA31   8   8   SEP #$30
08:BA33   8   8   STZ $55
08:BA35   8   8   STZ $6C
08:BA37   8   8   STZ $2F
08:BA39   8   8   LDA #$0A          ; Action $0A.
08:BA3B   8   8   JMP $C664
```

### 08:BA47

Wall kick request.

```asm
; Source    M   X   Instruction       Interpretation
08:BA47   8   8   SEP #$30
08:BA49   8   8   STZ $55
08:BA4B   8   8   STZ $6C
08:BA4D   8   8   TYA
08:BA4E   8   8   EOR #$40
08:BA50   8   8   STA $4F
08:BA52   8   8   LDA #$10          ; Action $10.
08:BA54   8   8   JMP $C664
```

### 08:BA57

Wall slide request.

```asm
; Source    M   X   Instruction       Interpretation
08:BA57   8   8   SEP #$30
08:BA59   8   8   STZ $55
08:BA5B   8   8   STZ $2F
08:BA5D   8   8   STZ $6C
08:BA5F   8   8   LDA #$12          ; Action $12.
08:BA61   8   8   JMP $C664
```

### 07:AE3C

Body contact configuration.

```asm
; Source    M   X   Instruction       Interpretation
07:AE3C   8   8   LDA #$08
07:AE3E   8   8   STA $27
07:AE40   8   8   LDA #$FF
07:AE42   8   8   STA $26           ; The value $FF is never applied as touch damage by this solid path.
07:AE44   8   8   LDA #$00
07:AE46   8   8   JSL $08C690
07:AE4A   8   8   STZ $3E
07:AE4C   8   8   STZ $3C
07:AE4E   8   8   STZ $1A
07:AE50   8   8   LDA #$AE
07:AE52   8   8   STA $1E
07:AE54   8   8   REP #$20
07:AE56  16   8   LDA #$C525
07:AE59  16   8   STA $20           ; Standing receiver $06:C525.
```

### 07:AEF6

Before rise only the nested wake dispatcher runs.

```asm
; Source    M   X   Instruction       Interpretation
07:AEF6   8   8   LDX $03
07:AEF8   8   8   JMP ($AEFB,X)     ; No player solid response in this wrapper.
```

### 07:AF01

Remain dormant under light two for this beam marker.

```asm
; Source    M   X   Instruction       Interpretation
07:AF01   8   8   JSR $B3C2
07:AF04   8   8   BCC $07:AF07      ; Bright passes the light gate.
07:AF06   8   8   RTS
```

### 07:AF2D

Wait for the wake script.

```asm
; Source    M   X   Instruction       Interpretation
07:AF2D   8   8   LDA $0F
07:AF2F   8   8   BMI $07:AF32      ; Visit 17 enters the rise setup.
07:AF31   8   8   RTS
```

### 07:AF32

Set velocity and counter without a solid test yet.

```asm
; Source    M   X   Instruction       Interpretation
07:AF32   8   8   REP #$20
07:AF34  16   8   LDA #$0100
07:AF37  16   8   STA $1C
07:AF39  16   8   SEP #$20
07:AF3B   8   8   LDA #$40
07:AF3D   8   8   STA $3B
07:AF3F   8   8   LDA #$04
07:AF41   8   8   STA $03           ; First test on visit 18.
07:AF43   8   8   RTS
```

### 07:AF44

Order of operations on upward travel.

```asm
; Source    M   X   Instruction       Interpretation
07:AF44   8   8   JSR $B3AE         ; Correct the player against the old body position.
07:AF47   8   8   JSL $00DA02       ; Advance the actor.
07:AF4B   8   8   JSR $B357         ; Propagate the new height to the stem.
07:AF4E   8   8   DEC $3B
07:AF50   8   8   BEQ $07:AF55
07:AF52   8   8   JMP $B3B7         ; Carry after movement.
```

### 07:AF64

Continue probing during opening and charging.

```asm
; Source    M   X   Instruction       Interpretation
07:AF64   8   8   JSR $B3AE         ; Keep side and top responses active.
07:AF67   8   8   LDX $03
07:AF69   8   8   JSR ($AF6F,X)
07:AF6C   8   8   JMP $B3B7         ; Apply the body delta once.
```

### 07:B2EE

Choose the rider path during tracking.

```asm
; Source    M   X   Instruction       Interpretation
07:B2EE   8  16   LDA $2C
07:B2F0   8  16   AND #$7F
07:B2F2   8  16   BNE $07:B311      ; A rider bypasses the ordinary player-height comparison.
```

### 07:B311

The initial rider direction is downward.

```asm
; Source    M   X   Instruction       Interpretation
07:B311   8  16   SEP #$20
07:B313   8  16   LDA $1A           ; The first rider direction byte is zero.
07:B315   8  16   AND #$FF
07:B317   8  16   REP #$20
07:B319  16  16   BNE $07:B334
07:B31B  16  16   LDA $37
07:B31D  16  16   CMP $08
07:B31F  16  16   BCC $07:B32C      ; The earlier branch remains untaken through 184.
07:B321  16  16   LDA $0000
07:B324  16  16   EOR #$FFFF
07:B327  16  16   INC A
07:B328  16  16   STA $1C           ; Under light zero this is $FF00, subtracted by the vertical integrator.
07:B32A  16  16   BRA $07:B34B
```

### 07:B34B

Apply tracking and synchronize the two links.

```asm
; Source    M   X   Instruction       Interpretation
07:B34B  16  16   JSR $B379
07:B34E  16  16   JSL $00DA02       ; Carry will see the change in integer position.
07:B352  16  16   JSR $B357
07:B355  16  16   PLP
```

### 07:B3AE

Set the crush guard and replace any earlier rider indication.

```asm
; Source    M   X   Instruction       Interpretation
07:B3AE   8   8   LDA #$80
07:B3B0   8   8   STA $2C           ; Bit seven remains set in all normal body probes.
07:B3B2   8   8   JSL $08CC7F       ; Actor direct page, DBR $06.
07:B3B6   8   8   RTS
```

### 07:B3B7

Only top contact grants carriage.

```asm
; Source    M   X   Instruction       Interpretation
07:B3B7   8   8   LDA $2C
07:B3B9   8   8   AND #$7F          ; Exclude the guard.
07:B3BB   8   8   BEQ $07:B3C1
07:B3BD   8   8   JSL $08CD2E       ; This call occurs for a stationary open body as well.
07:B3C1   8   8   RTS
```

### 08:CC7F

Require active player context and a successful two-descriptor overlap.

```asm
; Source    M   X   Instruction       Interpretation
08:CC7F   8   8   PHP
08:CC80   8   8   SEP #$20
08:CC82   8   8   REP #$10
08:CC84   8  16   BIT $0CD8
08:CC87   8  16   BVS $08:CC9E
08:CC89   8  16   LDA $0A3C
08:CC8C   8  16   BNE $08:CC9E
08:CC8E   8  16   LDA $09FF
08:CC91   8  16   AND #$7F          ; Mask the HP marker.
08:CC93   8  16   BEQ $08:CC9E
08:CC95   8  16   LDX #$09D8
08:CC98   8  16   JSL $08D865       ; X points to the player, D still points to the body.
08:CC9C   8  16   BCS $08:CCA0      ; Carry clear on a geometry miss or null descriptor.
08:CC9E   8  16   PLP
```

### 08:CCA0

A vertical depth of at least eight resolves horizontally.

```asm
; Source    M   X   Instruction       Interpretation
08:CCA0   8  16   REP #$20
08:CCA2  16  16   LDA $09DD
08:CCA5  16  16   SEC
08:CCA6  16  16   SBC $09FA
08:CCA9  16  16   STA $0008         ; Save the horizontal change. This comparison still uses the current depth.
08:CCAC  16  16   LDA $0006
08:CCAF  16  16   CMP #$0008
08:CCB2  16  16   BCC $08:CCDC      ; Depth through seven selects vertical resolution.
08:CCB4  16  16   LDX #$0002
08:CCB7  16  16   LDA $0004
08:CCBA  16  16   CMP #$0008
08:CCBD  16  16   BCC $08:CCC2
08:CCBF  16  16   LDA #$0007        ; Clamp before subtracting one.
08:CCC2  16  16   DEC A             ; An exact edge may retain a side bit without correction.
08:CCC3  16  16   LDY $0000
08:CCC6  16  16   BPL $08:CCCF
08:CCC8  16  16   LDX #$0001
08:CCCB  16  16   EOR #$FFFF
08:CCCE  16  16   INC A
08:CCCF  16  16   CLC
08:CCD0  16  16   ADC $09DD
08:CCD3  16  16   STA $09DD         ; Whole-pixel side correction only.
08:CCD6  16  16   TXA
08:CCD7  16  16   TSB $0A04         ; Merge one on the left or two on the right.
08:CCDA  16  16   BRA $08:CD2C
```

### 08:CCDC

Above the body, flag a rider and correct upward by at most two.

```asm
; Source    M   X   Instruction       Interpretation
08:CCDC  16  16   LDX #$0008
08:CCDF  16  16   LDY $0002
08:CCE2  16  16   BPL $08:CCFE
08:CCE4  16  16   LDA #$0001
08:CCE7  16  16   TSB $2C           ; Set bit zero in the body contact mask.
08:CCE9  16  16   LDX #$0004        ; Select player floor bit four.
08:CCEC  16  16   LDA $0006
08:CCEF  16  16   CMP #$0004
08:CCF2  16  16   BCC $08:CCF7
08:CCF4  16  16   LDA #$0003
08:CCF7  16  16   DEC A             ; One less than the capped depth.
08:CCF8  16  16   EOR #$FFFF
08:CCFB  16  16   INC A
08:CCFC  16  16   BRA $08:CD21
```

### 08:CCFE

Below the body, guard the general crush path.

```asm
; Source    M   X   Instruction       Interpretation
08:CCFE  16  16   SEP #$20
08:CD00   8  16   LDA $2C
08:CD02   8  16   BMI $08:CD14      ; Always taken with the caller’s $80.
08:CD04   8  16   LDA $0A03
08:CD07   8  16   BIT #$04
08:CD09   8  16   BEQ $08:CD14      ; Clearing that bit alone is still insufficient.
08:CD0B   8  16   LDA #$7F
08:CD0D   8  16   STA $09FE
08:CD10   8  16   JSL $08DBE4       ; Direct control only, also forcing terrain floor bit four.
```

### 08:CD14

Write vertical correction and the player mask.

```asm
; Source    M   X   Instruction       Interpretation
08:CD14   8  16   REP #$20
08:CD16  16  16   LDA $0006
08:CD19  16  16   CMP #$0004
08:CD1C  16  16   BCC $08:CD21
08:CD1E  16  16   LDA #$0003        ; At most three downward.
08:CD21  16  16   CLC
08:CD22  16  16   ADC $09E0
08:CD25  16  16   STA $09E0         ; On 18 from (1035,835), change Y 877 to 875.
08:CD28  16  16   TXA
08:CD29  16  16   TSB $0A04         ; Four above, eight below.
08:CD2C  16  16   PLP
```

### 08:CD2E

Transport the player by the signed integer delta.

```asm
; Source    M   X   Instruction       Interpretation
08:CD2E   8   8   PHP
08:CD2F   8   8   REP #$20
08:CD31  16   8   LDA $05
08:CD33  16   8   SEC
08:CD34  16   8   SBC $22           ; The turret stays at the same X.
08:CD36  16   8   CLC
08:CD37  16   8   ADC $09DD
08:CD3A  16   8   STA $09DD
08:CD3D  16   8   LDA $08
08:CD3F  16   8   SEC
08:CD40  16   8   SBC $24           ; Subtract the actor position saved by the wrapper.
08:CD42  16   8   CLC
08:CD43  16   8   ADC $09E0
08:CD46  16   8   STA $09E0         ; On 18 this writes Y 874. Fraction 192 remains intact.
08:CD49  16   8   SEP #$20
08:CD4B   8   8   PLP
```

### 08:D865

Null body descriptor control.

```asm
; Source    M   X   Instruction       Interpretation
08:D865   8  16   PHY
08:D866   8  16   LDY $20
08:D868   8  16   BNE $08:D86D
08:D86A   8  16   PLY
08:D86B   8  16   CLC               ; A live stem does not supply a replacement descriptor.
08:D86C   8  16   RTL
```

### 08:D86D

Require the player descriptor too.

```asm
; Source    M   X   Instruction       Interpretation
08:D86D   8  16   LDY $0020,X       ; Player +$20 is $A153.
08:D870   8  16   BNE $08:D875
```

### 08:D875

Use integer coordinates and add the radii.

```asm
; Source    M   X   Instruction       Interpretation
08:D875   8  16   REP #$20
08:D877  16  16   PHX
08:D878  16  16   LDA $0005,X
08:D87B  16  16   STA $0004
08:D87E  16  16   LDA $0008,X
08:D881  16  16   STA $0006
08:D884  16  16   LDA $05
08:D886  16  16   STA $000C
08:D889  16  16   LDA $08
08:D88B  16  16   STA $000E
08:D88E  16  16   SEP #$20
08:D890   8  16   LDA $0011,X
08:D893   8  16   STA $0008
08:D896   8  16   LDA $11
08:D898   8  16   STA $0009
08:D89B   8  16   LDY $0020,X       ; Candidate descriptor in Y.
08:D89E   8  16   LDX $20           ; Body descriptor in X.
08:D8A0   8  16   PHD
08:D8A1   8  16   PEA $0000
08:D8A4   8  16   PLD
08:D8A5   8  16   LDA $0002,X       ; Horizontal radius 11.
08:D8A8   8  16   CLC
08:D8A9   8  16   ADC $0002,Y       ; Add six for the player.
08:D8AC   8  16   STA $00
08:D8AE   8  16   STZ $01
08:D8B0   8  16   LDA $0003,X       ; Vertical radius 13.
08:D8B3   8  16   CLC
08:D8B4   8  16   ADC $0003,Y       ; Add 14.
08:D8B7   8  16   STA $02
08:D8B9   8  16   STZ $03
08:D8BB   8  16   REP #$21
08:D8BD  16  16   LDA $0000,Y       ; Player horizontal offset zero.
08:D8C0  16  16   AND #$00FF
08:D8C3  16  16   BIT #$0080
08:D8C6  16  16   BEQ $08:D8CB
```

### 08:D8CB

Separate horizontal offsets.

```asm
; Source    M   X   Instruction       Interpretation
08:D8CB  16  16   BIT $07
08:D8CD  16  16   BVC $08:D8D3
08:D8CF  16  16   EOR #$FFFF
08:D8D2  16  16   INC A
08:D8D3  16  16   STA $0A
08:D8D5  16  16   STZ $10
08:D8D7  16  16   LDA $0000,X       ; Body offset one before mirroring.
08:D8DA  16  16   AND #$00FF
08:D8DD  16  16   BIT #$0080
08:D8E0  16  16   BEQ $08:D8E5
```

### 08:D8E5

Mirror the receiver offset and compute inclusive depths.

```asm
; Source    M   X   Instruction       Interpretation
08:D8E5  16  16   BIT $08
08:D8E7  16  16   BVC $08:D8ED      ; Right-facing receiver at X 1032 uses center 1031.
08:D8E9  16  16   EOR #$FFFF
08:D8EC  16  16   INC A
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
08:D902  16  16   SBC $04
08:D904  16  16   INC A             ; One at the exact horizontal limit.
08:D905  16  16   STA $04
08:D907  16  16   BIT $0F
08:D909  16  16   BMI $08:D90F
08:D90B  16  16   EOR #$FFFF
08:D90E  16  16   INC A
08:D90F  16  16   STA $00
08:D911  16  16   BCC $08:D958      ; Outside 1014 through 1048 there is no vertical test for this orientation.
08:D913  16  16   LDA $0001,Y       ; Player center offset −1.
08:D916  16  16   AND #$00FF
08:D919  16  16   BIT #$0080
08:D91C  16  16   BEQ $08:D921
08:D91E  16  16   ORA #$FF00
08:D921  16  16   STA $0A
08:D923  16  16   STZ $10
08:D925  16  16   LDA $0001,X       ; Body center offset −3.
08:D928  16  16   AND #$00FF
08:D92B  16  16   BIT #$0080
08:D92E  16  16   BEQ $08:D933
08:D930  16  16   ORA #$FF00
08:D933  16  16   CLC
08:D934  16  16   ADC $0E
08:D936  16  16   SEC
08:D937  16  16   SBC $06
08:D939  16  16   SEC
08:D93A  16  16   SBC $0A
08:D93C  16  16   BPL $08:D944
08:D93E  16  16   DEC $10
08:D940  16  16   EOR #$FFFF
08:D943  16  16   INC A
08:D944  16  16   STA $06
08:D946  16  16   LDA $02
08:D948  16  16   SEC
08:D949  16  16   SBC $06
08:D94B  16  16   INC A             ; Vertical depth also counts the edge.
08:D94C  16  16   STA $06
08:D94E  16  16   BIT $0F
08:D950  16  16   BMI $08:D956
08:D952  16  16   EOR #$FFFF
08:D955  16  16   INC A
08:D956  16  16   STA $02
08:D958  16  16   SEP #$20          ; Carry reflects the last axis tested.
08:D95A   8  16   PLD
08:D95B   8  16   PLX
08:D95C   8  16   PLY
08:D95D   8  16   RTL
```

## Sources

- `docs/parity/native-sole-solar/support.md`
- `docs/parity/native-code/x2/x2-actor-sole-solar.md`
- `docs/parity/native-code/x2/x2-wall-contact.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `XSharp.Enemies.Common/EnemyDefinition.cs`
- `XSharp.Enemies.Common/ContentEnemy.cs`
- `XSharp.Enemies.X2/Enemies/Functional/SoleSolar.cs`
- `XSharp/Engine/Entities/Enemies/Enemy.cs`
- `tools/parity/test_x2_solar_support.py`
- `tools/parity/test_x2_solar_rider.py`

## Open questions

- Stage 02 event 11 is admitted through the real column scan. The measured updates run $00:CE73 through the outer return with the real foreground. The camera is bounded to a single view. Controlled input enters through player +$9C and +$9E. No video timing or route into that view is assumed.
- With X at (1035,835) before visit zero, the first test on 18 sees Y 877 and fraction 192. Correction writes 875, then carry writes 874. On 19 the player reads bit 4 and takes the landing path. Starting instead at Y 870 gets terrain support on 9, then the rising body takes over on 18. Light two leaves this same body dormant and no solid call occurs through 20.
- For later approaches the body and effect passes alone prepare the raised position through 81. Full updates resume on 82. The open body accepts X 1048 at visit 98 and misses at 1049. At 1035 the rider reverses the normal tracking direction when charging on 143. The body steps down to Y 882 by 184. HP stays 16 through the first beam reservation.
- Left input from the right on 100 enters the side path. Bit 2 leads to a slide on 101 and jump on 104 leads to a wall kick. Both approach directions clear the side by 110. Waiting until 107 instead produces bottom bit 8. Waiting until 109 misses the body and crosses stem Y with no contact. A null body descriptor control also passes within three pixels of the still submitted stem center.
- With the normal $80 mask, even a forced prior terrain floor flag cannot issue the shared crush request on a lower overlap. A diagnostic direct call removes the guard and sets the floor flag to reach it. That request is outside the observed body path. These results concern the platform, independently of later projectile contact.
