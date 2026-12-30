# X2 — B107. Stage-zero arrival, retry and the partner crossing

Entry $08:954C at file $04154C. M8/X8, DBR=$06 and D=$09D8 in player setup. The stage and checkpoint together select action $5A. The earlier Ready camera test instead combines the stage with a resource selector. Stage zero at point zero moves the camera before either bike record exists. The same ride repeats on a retry at zero. Both exported later points take the ordinary $22 player route. On visit two of the ride, player setup allocates the bike and the partner before the small-object pass. The partner remains outside the submission rectangle until visit 155.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| WRAM | $1FB4 | 1 | Checkpoint retained by the stage-zero retry. | `00:976C`, `00:99C6`, `08:954F` |
| WRAM | $1F18 | 1 | Resource selector for the independent Ready gate. | `00:9873` |
| Camera D=$1E58 | +$0E | 2 | Effective left limit used before convergence. | `00:E0B3`, `00:E0C2` |
| Player D=$09D8 | +$02 | 1 | Ride action or special arrival action. | `08:9556`, `08:9571` |
| Player D=$09D8 | +$05 | 2 | Integer X before camera correction. | `08:AA95`, `00:E0CC` |
| Small D | +$0B | 1 | ID $14 parameter. | `08:AA74`, `08:AA88`, `2A:F5E6` |
| Partner D | +$0C | 2 | Other slot address replaced by counters after the crossing. | `2A:F784`, `2A:F794`, `2A:F7A9`, `2A:F7AB` |
| Partner D | +$1A | 2 | Horizontal speed in 1/256 pixels. | `2A:F754`, `2A:F7B6` |
| Small D | +$12 | 1 | Queue offset for the two arrivals and passing variants. | `2A:F5EB`, `2A:F9C8` |
| WRAM | $1F53 | 1 | Release flag initially cleared by both allocations. | `2A:F5E3` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `2A:F728` | `32 F7` | `2A` | `2A:F732` | `2A:F71D` | Follow camera. |
| `2A:F72A` | `59 F7` | `2A` | `2A:F759` | `2A:F71D` | Pass and link. |
| `2A:F72C` | `92 F7` | `2A` | `2A:F792` | `2A:F71D` | Read linked X. |
| `2A:F72E` | `BF F7` | `2A` | `2A:F7BF` | `2A:F71D` | Test leading limit. |
| `2A:F730` | `3A F8` | `2A` | `2A:F83A` | `2A:F71D` | Final countdown. |
| `00:99D7` | `55 DA` | `00` | `00:DA55` | `00:99D6` | Bulk clear. |
| `00:987B` | `DC DD` | `00` | `00:DDDC` | `00:987A` | Initialize camera. |
| `08:A8CA` | `63 AA` | `08` | `08:AA63` | `08:A8C9` | Create the pair. |
| `08:AA64` | `97 DA 00` | encoded | `00:DA97` | `08:AA63` | First search. |
| `08:AA78` | `97 DA 00` | encoded | `00:DA97` | `08:AA77` | Second search. |
| `2A:F610` | `90 C6 08` | encoded | `08:C690` | `2A:F60F` | Initial program. |
| `2A:F721` | `73 C6 08` | encoded | `08:C673` | `2A:F720` | Tick the partner. |
| `2A:F725` | `59 D8 00` | encoded | `00:D859` | `2A:F724` | Check submission. |
| `2A:F76C` | `97 DA 00` | encoded | `00:DA97` | `2A:F76B` | Search for the reverse link. |
| `2A:F7A4` | `F0 E0 08` | encoded | `08:E0F0` | `2A:F7A3` | Crossing response. |
| `2A:F856` | `97 DA 00` | encoded | `00:DA97` | `2A:F855` | Terminal search. |
| `2A:F87A` | `12 FA` | `2A` | `2A:FA12` | `2A:F879` | Copy burst position. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:E7EF` | `0367EF` | `03:EAD0`, `03:EAF7`, `03:EAFC`, `03:EAF2` | 1 | 4 | 1 + 1 + 1 + 1 | 4 | ID $10 parameter zero from the moving partner. |
| `06:E8EA` | `0368EA` | `2A:F9C5` | 4 | 1 | 1 | 4 | Queue indexes for the four passing variants. |
| `06:E8EE` | `0368EE` | `2A:F9E8` | 4 | 2 | 2 | 8 | Signed horizontal speed indexed by twice the variant. |
| `06:E8F6` | `0368F6` | `2A:F5E8` | 2 | 1 | 1 | 2 | Arrival parameters zero and one. Queue offsets. |
| `06:E8FC` | `0368FC` | `2A:F5ED` | 2 | 1 | 1 | 2 | Arrival parameters zero and one. Program groups. |
| `06:E902` | `036902` | `2A:F5FA` | 2 | 1 | 1 | 2 | Arrival parameters zero and one. WRAM indexes. |
| `06:E8FA` | `0368FA` | `2A:F5E8` | 2 | 1 | 1 | 2 | Operand `06:E8F6`, first byte index 4. Separate parameters four and five. Queue offsets. |
| `06:E900` | `036900` | `2A:F5ED` | 2 | 1 | 1 | 2 | Operand `06:E8FC`, first byte index 4. Separate parameters four and five. Program groups. |
| `06:E906` | `036906` | `2A:F5FA` | 2 | 1 | 1 | 2 | Operand `06:E902`, first byte index 4. Separate parameters four and five. WRAM indexes. |
| `06:E908` | `036908` | `2A:F86E` | 8 | 1 | 1 | 8 | Eight possible burst parameters. The probe exercises each first index with four available slots. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:976C

Reset the checkpoint on new-stage entry.

```asm
; Source    M   X   Instruction       Interpretation
00:976C   8   8   STZ $1FB4         ; A value supplied before $972A is lost here.
00:976F   8   8   LDA $1FB2
00:9772   8   8   BEQ $00:9779      ; Zero keeps point zero. The independent override chooses point three.
00:9774   8   8   LDA #$03
00:9776   8   8   STA $1FB4
```

### 00:99AA

Restart with lives remaining.

```asm
; Source    M   X   Instruction       Interpretation
00:99AA   8   8   LDA $1FB3
00:99AD   8   8   BEQ $00:99DF      ; No spare life takes a separate exit.
00:99AF   8   8   DEC $1FB3         ; The stored life count falls by one.
00:99B2   8   8   LDA #$04
00:99B4   8   8   STA $D1
00:99B6   8   8   STZ $D2           ; Start the loader with submode and step zero.
00:99B8   8   8   STZ $D3
00:99BA   8   8   JSR $8619
00:99BD   8   8   LDA $1FAD
00:99C0   8   8   CMP #$0C
00:99C2   8   8   BNE $00:99C9      ; Stage zero skips the checkpoint-one override used by stage $0C.
00:99C4   8   8   LDA #$01
00:99C6   8   8   STA $1FB4
```

### 00:99D3

Clear actors and presentation before retry.

```asm
; Source    M   X   Instruction       Interpretation
00:99D3   8   8   JSR $859D
00:99D6   8   8   JSR $DA55         ; The range includes $1F53 and excludes $1FB4 and $1FB5. Stop at the presentation boundary after this setup.
00:99D9   8   8   JSR $87FC
00:99DC   8   8   JMP $86CD
```

### 00:9870

Distinguish the opening camera from ordinary checkpoint preloads.

```asm
; Source    M   X   Instruction       Interpretation
00:9870   8   8   LDA $1FAD
00:9873   8   8   ORA $1F18         ; Resource zero at point zero. Points one and two both have one here.
00:9876   8   8   BNE $00:9890      ; A nonzero stage or resource bypasses the moving bound.
00:9878   8   8   PHP
00:9879   8   8   PHD
00:987A   8   8   JSR $DDDC         ; Initialize camera D=$1E58.
00:987D   8   8   PLD
00:987E   8   8   PLP
```

### 00:987F

Set the bound and both speeds after restoring P.

```asm
; Source    M   X   Instruction       Interpretation
00:987F   8   8   LDA #$05
00:9881   8   8   STA $1E6F         ; The requested left bound becomes $0500.
00:9884   8   8   LDA #$04
00:9886   8   8   STA $1E64         ; Maximum step four.
00:9889   8   8   LDA #$04
00:988B   8   8   STA $1E62         ; Converge by four per repeated visit.
00:988E   8   8   BRA $00:9898
```

### 00:9890

Check the separate override at later points.

```asm
; Source    M   X   Instruction       Interpretation
00:9890   8   8   LDA $1FB2
00:9893   8   8   BEQ $00:9898      ; The normal later-point controls leave Ready active.
00:9895   8   8   STZ $1CF8
```

### 00:E0B3

Limit the camera before copying the new bound.

```asm
; Source    M   X   Instruction       Interpretation
00:E0B3  16   8   LDA $0E           ; D=$1E58, so +$0E is the current left limit.
00:E0B5  16   8   CMP $05
00:E0B7  16   8   BMI $00:E0CF
00:E0B9  16   8   STA $05           ; Write the camera position from this limit.
00:E0BB  16   8   LDA $09DD
00:E0BE  16   8   SEC
00:E0BF  16   8   SBC #$0008
00:E0C2  16   8   CMP $0E
00:E0C4  16   8   BPL $00:E0CF      ; Equality with player X minus eight does not move the player.
00:E0C6  16   8   LDA $0E
00:E0C8  16   8   CLC
00:E0C9  16   8   ADC #$0008
00:E0CC  16   8   STA $09DD         ; During Ready this first changes X on the 32nd pass.
```

### 08:954C

Select the opening through the player gate.

```asm
; Source    M   X   Instruction       Interpretation
08:954C   8   8   LDA $1FAD
08:954F   8   8   ORA $1FB4         ; Combine checkpoint with stage rather than the earlier resource byte.
08:9552   8   8   BNE $08:955B      ; Only zero selects the ride.
08:9554   8   8   LDA #$5A
08:9556   8   8   STA $02           ; Store action $5A. Its initializer runs one player visit later.
08:9558   8   8   STA $1F4F         ; Preserve the action in the shared byte.
08:955B   8   8   LDA $1FAD
08:955E   8   8   BNE $08:9573
08:9560   8   8   LDA $1FB4
08:9563   8   8   CMP #$04
08:9565   8   8   BEQ $08:953B      ; Four and five use a separate exit at $953B.
08:9567   8   8   CMP #$05
08:9569   8   8   BEQ $08:953B
08:956B   8   8   CMP #$03
08:956D   8   8   BNE $08:9573      ; One and two retain $22 in the retry controls.
08:956F   8   8   LDA #$62
08:9571   8   8   STA $02           ; Three selects $62.
```

### 08:A8B3

Assign parameters before the new coordinates.

```asm
; Source    M   X   Instruction       Interpretation
08:A8B3   8   8   LDA #$02
08:A8B5   8   8   STA $03           ; Enter phase two.
08:A8B7   8   8   STA $30
08:A8B9   8   8   STA $64
08:A8BB   8   8   STA $7D
08:A8BD   8   8   LDA #$01
08:A8BF   8   8   STA $4E
08:A8C1   8   8   STZ $0000         ; The first record gets zero.
08:A8C4   8   8   LDA #$01
08:A8C6   8   8   STA $0001         ; The second gets one.
08:A8C9   8   8   JSR $AA63         ; The pair is dynamic. There is no ID $14 placement at either checkpoint.
```

### 08:AA63

Search the small pool.

```asm
; Source    M   X   Instruction       Interpretation
08:AA63   8   8   JSL $00DA97       ; The allocator returns Z set for success, M8/X16.
```

### 08:AA67

Allocate up to two slots independently.

```asm
; Source    M   X   Instruction       Interpretation
08:AA67   8  16   BNE $08:AA8B      ; An exhausted pool still reaches the player placement.
08:AA69   8  16   INC $0000,X
08:AA6C   8  16   LDA #$14
08:AA6E   8  16   STA $000A,X
08:AA71   8  16   LDA $0000
08:AA74   8  16   STA $000B,X       ; Parameter zero.
08:AA77   8  16   JSL $00DA97
08:AA7B   8  16   BNE $08:AA8B      ; A failed second search leaves the first allocation intact.
08:AA7D   8  16   INC $0000,X
08:AA80   8  16   LDA #$14
08:AA82   8  16   STA $000A,X
08:AA85   8  16   LDA $0001
08:AA88   8  16   STA $000B,X       ; Parameter one. Neither allocation directly writes a coordinate.
08:AA8B   8  16   SEP #$10
```

### 08:AA8D

Position the player before the camera correction.

```asm
; Source    M   X   Instruction       Interpretation
08:AA8D   8   8   REP #$21
08:AA8F  16   8   LDA $1E5D
08:AA92  16   8   ADC #$FFE0
08:AA95  16   8   STA $05           ; Integer X equals the previous camera minus 32, initially 624.
08:AA97  16   8   LDA $1E60
08:AA9A  16   8   CLC
08:AA9B  16   8   ADC #$0093
08:AA9E  16   8   STA $08           ; Integer Y is camera plus 147, initially 659.
08:AAA0  16   8   LDA #$0100
08:AAA3  16   8   STA $1C           ; Vertical speed magnitude one.
08:AAA5  16   8   LDA #$0040
08:AAA8  16   8   STA $1E
08:AAAA  16   8   SEP #$20
08:AAAC   8   8   LDA #$02
08:AAAE   8   8   STA $8B           ; Two visits between direction changes.
08:AAB0   8   8   RTS
```

### 2A:F5DF

Use the common lookup for parameters zero, one, four and five.

```asm
; Source    M   X   Instruction       Interpretation
2A:F5DF   8   8   LDA #$02
2A:F5E1   8   8   STA $01
2A:F5E3   8   8   STZ $1F53         ; Both initial arrivals clear the flag.
2A:F5E6   8   8   LDX $0B
2A:F5E8   8   8   LDA $E8F6,X       ; The normal bike uses queue offset four. Its partner uses eight.
2A:F5EB   8   8   STA $12
2A:F5ED   8   8   LDA $E8FC,X       ; The two selectors belong to distinct groups.
2A:F5F0   8   8   STA $16
2A:F5F2   8   8   LDA $09E9
2A:F5F5   8   8   AND #$40
2A:F5F7   8   8   STA $0000
2A:F5FA   8   8   LDA $E902,X       ; Select the index into the two installed WRAM arrays.
2A:F5FD   8   8   TAX
2A:F5FE   8   8   LDA $7F8300,X
2A:F602   8   8   ORA $0000
2A:F605   8   8   STA $11
2A:F607   8   8   LDA $7F8200,X
2A:F60B   8   8   STA $18
2A:F60D   8   8   LDA #$00
2A:F60F   8   8   JSL $08C690       ; The active substate runs immediately.
```

### 2A:F71B

Run the partner before its clock and submission.

```asm
; Source    M   X   Instruction       Interpretation
2A:F71B   8   8   LDX $02
2A:F71D   8   8   JSR ($F728,X)     ; Offsets zero through eight.
2A:F720   8   8   JSL $08C673
2A:F724   8   8   JML $00D859       ; Even the retirement request is followed by a submission attempt.
```

### 2A:F732

Follow off camera until the player reaches 1536.

```asm
; Source    M   X   Instruction       Interpretation
2A:F732   8   8   REP #$21
2A:F734  16   8   LDA $1E5D
2A:F737  16   8   ADC #$FFD0
2A:F73A  16   8   STA $05           ; Camera X minus 48.
2A:F73C  16   8   LDA $09E0
2A:F73F  16   8   CLC
2A:F740  16   8   ADC #$FFF6
2A:F743  16   8   STA $08           ; Player Y minus ten.
2A:F745  16   8   LDA $09DD
2A:F748  16   8   CMP #$0600
2A:F74B  16   8   BCC $2A:F756      ; Switch on the first qualifying X. Motion starts next visit.
2A:F74D  16   8   LDX #$02
2A:F74F  16   8   STX $02
2A:F751  16   8   LDA #$0800
2A:F754  16   8   STA $1A           ; Eight pixels per visit.
2A:F756  16   8   SEP #$20
2A:F758   8   8   RTS
```

### 2A:F759

After passing the player by more than 32, attempt one reverse link.

```asm
; Source    M   X   Instruction       Interpretation
2A:F759   8   8   REP #$21
2A:F75B  16   8   LDA $09DD
2A:F75E  16   8   ADC #$0020
2A:F761  16   8   CMP $05
2A:F763  16   8   SEP #$20
2A:F765   8   8   BCS $2A:F78D      ; Equality still moves eight and stays in action two.
2A:F767   8   8   LDA #$04
2A:F769   8   8   STA $02           ; Switch to four before checking capacity.
2A:F76B   8   8   JSL $00DA97
2A:F76F   8   8   BNE $2A:F78B      ; On exhaustion the previous pointer survives.
2A:F771   8   8   INC $0000,X
2A:F774   8   8   LDA #$14
2A:F776   8   8   STA $000A,X
2A:F779   8   8   LDA #$02
2A:F77B   8   8   STA $000B,X
2A:F77E   8   8   REP #$20
2A:F780  16   8   TDC
2A:F781  16   8   STA $000C,X       ; The later slot points back to this actor.
2A:F784  16   8   STX $0C           ; This actor points to the later slot.
2A:F786  16   8   LDA $08
2A:F788  16   8   STA $0008,X
2A:F78B  16   8   SEP #$30
2A:F78D   8   8   JSL $00D9E3       ; Apply the eight-pixel step on either result.
2A:F791   8   8   RTS
```

### 2A:F792

Read the other integer X without validating its header.

```asm
; Source    M   X   Instruction       Interpretation
2A:F792   8   8   REP #$30
2A:F794  16  16   LDX $0C
2A:F796  16  16   LDA $0005,X       ; A stale pointer can also reach this comparison.
2A:F799  16  16   CMP $05
2A:F79B  16  16   SEP #$30
2A:F79D   8   8   BCS $2A:F7BA      ; The other actor must be strictly to the left to change action.
2A:F79F   8   8   LDA #$06
2A:F7A1   8   8   STA $02
2A:F7A3   8   8   JSL $08E0F0       ; Control transfer reaches the impact request on visit 268.
2A:F7A7   8   8   LDA #$0C
2A:F7A9   8   8   STA $0C           ; Replace the former link with two twelve-visit counters.
2A:F7AB   8   8   STA $0D
2A:F7AD   8   8   LDA $11
2A:F7AF   8   8   STA $10
2A:F7B1   8   8   REP #$20
2A:F7B3  16   8   LDA #$0500
2A:F7B6  16   8   STA $1A           ; Reduce horizontal speed from eight to five before moving.
2A:F7B8  16   8   SEP #$20
2A:F7BA   8   8   JSL $00D9E3
2A:F7BE   8   8   RTS
```

### 2A:F7BF

Check the camera threshold before moving.

```asm
; Source    M   X   Instruction       Interpretation
2A:F7BF   8   8   REP #$21
2A:F7C1  16   8   LDA $1E5D
2A:F7C4  16   8   ADC #$0060
2A:F7C7  16   8   CMP $05
2A:F7C9  16   8   SEP #$20
2A:F7CB   8   8   BCC $2A:F7DA      ; A strict shortfall still moves and can request a small effect.
2A:F7CD   8   8   LDA #$08
2A:F7CF   8   8   STA $02
2A:F7D1   8   8   LDA $10
2A:F7D3   8   8   STA $11
2A:F7D5   8   8   LDA #$1E
2A:F7D7   8   8   STA $0C           ; At equality the 30-visit countdown is loaded without a step.
2A:F7D9   8   8   RTS
```

### 2A:F83A

Count visits and choose terminal fragments.

```asm
; Source    M   X   Instruction       Interpretation
2A:F83A   8   8   LDA $10
2A:F83C   8   8   STA $11
2A:F83E   8   8   LDA $09CC
2A:F841   8   8   LSR A
2A:F842   8   8   BCC $2A:F848      ; Odd ticks mask three bits.
2A:F844   8   8   LDA #$0E
2A:F846   8   8   TRB $11
2A:F848   8   8   DEC $0C
2A:F84A   8   8   BNE $2A:F882      ; The first 29 visits run the helper. Zero on the thirtieth marks retirement.
2A:F84C   8   8   LDA #$04
2A:F84E   8   8   STA $01
2A:F850   8   8   REP #$10
2A:F852   8  16   LDY #$000F
2A:F855   8  16   JSL $00DA97
2A:F859   8  16   BNE $2A:F87F      ; A failed reservation ends the burst.
2A:F85B   8  16   INC $0000,X
2A:F85E   8  16   LDA #$2B
2A:F860   8  16   STA $000A,X
2A:F863   8  16   JSL $08CB42
2A:F867   8  16   XBA
2A:F868   8  16   LDA #$00
2A:F86A   8  16   XBA
2A:F86B   8  16   AND #$07
2A:F86D   8  16   TAY               ; TAY replaces the original loop index.
2A:F86E   8  16   LDA $E908,Y       ; Choose one of eight parameter entries.
2A:F871   8  16   STA $000B,X
2A:F874   8  16   LDA #$20
2A:F876   8  16   STA $0011,X
2A:F879   8  16   JSR $FA12
2A:F87C   8  16   DEY
2A:F87D   8  16   BPL $2A:F855      ; A zero index before DEY ends the burst after a successful reservation.
2A:F87F   8  16   SEP #$10
2A:F881   8   8   RTS
```

### 2A:F9C3

Select the speed and dispatch offset of a passing record.

```asm
; Source    M   X   Instruction       Interpretation
2A:F9C3   8   8   LDX $10
2A:F9C5   8   8   LDA $E8EA,X       ; The two low bits of the preceding draw select a queue.
2A:F9C8   8   8   STA $12
2A:F9CA   8   8   REP #$21
2A:F9CC  16   8   LDA $1E5D
2A:F9CF  16   8   ADC #$0130
2A:F9D2  16   8   STA $05           ; Start at camera X plus 304.
2A:F9D4  16   8   JSL $08CB42
2A:F9D8  16   8   AND #$003F
2A:F9DB  16   8   CLC
2A:F9DC  16   8   ADC #$0250
2A:F9DF  16   8   STA $08
2A:F9E1  16   8   LDA $10
2A:F9E3  16   8   AND #$00FF
2A:F9E6  16   8   ASL A
2A:F9E7  16   8   TAX
2A:F9E8  16   8   LDA $E8EE,X       ; Four signed speeds, from four through sixteen pixels to the left.
2A:F9EB  16   8   STA $1A
2A:F9ED  16   8   SEP #$20
2A:F9EF   8   8   LDA $10
2A:F9F1   8   8   CMP #$03
2A:F9F3   8   8   BNE $2A:F9FB      ; Only index three reaches this request site.
2A:F9F5   8   8   LDA #$2F
2A:F9F7   8   8   JSL $00851E
```

### 03:EAC9

Resolve a periodic ID $10 parameter.

```asm
; Source    M   X   Instruction       Interpretation
03:EAC9   8   8   LDA $0B
03:EACB   8   8   STZ $0B           ; The zero parameter emitted by $2A:F80B uses the first row.
03:EACD   8   8   ASL A
03:EACE   8   8   ASL A
03:EACF   8   8   TAY
03:EAD0   8   8   LDA $E7EF,Y       ; Read the first resource index.
```

### 03:EAF2

Resolve routing and start the program.

```asm
; Source    M   X   Instruction       Interpretation
03:EAF2   8   8   LDA $E7F2,Y       ; Fourth byte of the row.
03:EAF5   8   8   STA $12
03:EAF7   8   8   LDA $E7F0,Y       ; Second byte of the row.
03:EAFA   8   8   STA $16
03:EAFC   8   8   LDA $E7F1,Y       ; Third byte of the row.
03:EAFF   8   8   JML $08C690
```

## Sources

- `docs/parity/native-checkpoints/README.md`
- `docs/parity/native-code/x2/x2-event-0b.md`
- `docs/parity/native-code/x2/x2-shared-0098b7.md`
- `docs/parity/native-code/x2/x2-camera-scroll.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-00.md`
- `docs/parity/native-code/x2/x2-pool-f653-0a.md`
- `docs/parity/native-code/x2/x2-pool-f653-14.md`
- `docs/parity/native-code/x2/x2-shared-03eb84.md`
- `XSharp.LevelSandbox/Assets/Levels/X2/00.xlevel`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp/Engine/Entities/HUD/ReadyHUD.cs`
- `XSharp.Enemies.X2/Roster.cs`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`
- `XSharp.Enemies.X2/X2IntroBikeSignal.cs`
- `tools/parity/test_x2_intro_arrival.py`
- `tools/parity/test_x2_intro_effects.py`

## Open questions

- Stage entry $00:972A clears a supplied checkpoint two at $976C. A retry uses $99AA instead. Type 2 marker six at $29:D422 selects one only above X 4192. Marker 63 at $29:D5D5 selects two only above X 7232. In a retry with a spare life the original clear loop erases 2767 words from $09D8, including both records and the shared release flag. The checkpoint, retained directory flag and frame counter survive. The probe supplies the marker approach, health zero and one remaining wait. Campaign and scripted endings are separate.
- At point zero, the package and the $00:E65B player copy agree at (128,384) with camera (0,512). The first repeated Ready visit changes the effective left bound to four. The second moves camera X to four. The 32nd clamps player X to 132. On release at visit 164 the pair is 660 and 652. In the XSharp 999a448e source, ReadyHUD.OnAnimationEnd calls SpawnPlayer, which takes the checkpoint pair 128 and zero and invokes Player.OnSpawn with the usual downward spawn. The same package lookup agrees with the native release positions at points one and two. These are source comparisons. No live XSharp frame or renderer was measured.
- Count gameplay visits again from one. Visit two creates $14/00 and $14/01. Parameter zero is queued that visit. Parameter one starts 48 pixels left of the camera and ten above the player. At player X 1538 on visit 147 it arms eight pixels per visit. Its slot appears in the $0840 queue on visits 155 through 388. It creates parameter two on 256. The new slot moves left four immediately and reaches the $07C0 queue on 258 through 289. On 268 the partner replaces its link word with two counters, changes speed to five and reaches request site $08:E0F3. The linked record holds X for one visit on 269. It clears on 292.
- On 358 the camera plus 96 reaches partner X 2772. The partner remains still on this transition and counts down for 30 visits. It moves on the first 29. The expiry at X 2917 on 388 submits a final time then retires on 389. One $2B record is created in this run. Controls exercise all eight variant indexes and exhaustion. The initial Y of fifteen is overwritten by a three-bit draw inside the loop. It cannot be used as a fixed child count. Appearance here measures CPU queue addresses, without asserting pixel visibility, sound output or presentation timing.
