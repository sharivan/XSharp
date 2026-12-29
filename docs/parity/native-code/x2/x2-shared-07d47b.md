# X2 — B57. Beetron charge, upper and lower wall changes and slot pressure

Entry $07:D47B at file $03D47B. Stage 04, DBR=$06, M8/X8, D=$0D18 in these runs. Two type 3 camera events reach three breakable columns. The impact visit posts request $22 and releases both links. Provided the spawn-distance gate still passes, the next actor visit consumes seven burst attempts, writes six maps from the top down, consumes sixteen column attempts and posts request $23 before the final explosion search. All 24 attempts occur even with no vacancies. A fresh player terrain sweep sees the new material immediately.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $22 | +$03 | 1 | Windup two before charge four. Cleared by the special impact. | `07:D341`, `07:D372`, `07:D423` |
| Type 3 ID $22 | +$36 | 4 | Drill then jet slot pointers. Their header words clear before the next enemy visit. | `07:D32F`, `07:D336`, `07:D415`, `07:D417` |
| Shared WRAM | $1F5E | 4 | Saved spawn X and Y used for action six. | `07:D672`, `07:D683` |
| WRAM | $7E:2800 | 2 | Word selected by X16. The two event 45 strips have a discontinuity after the first store. | `2A:A8C4` |
| Scratch | $0000 | 4 | Column X/Y after the map call. Replaced with body coordinates before the final effect search. | `07:D4BC`, `07:D4C2`, `07:D506`, `08:E0FB`, `08:E100` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:D117` | `97 DA 00` | encoded | `00:DA97` | `07:D116` | Admission search. |
| `07:D383` | `74 D9 00` | encoded | `00:D974` | `07:D382` | Accelerate and integrate. |
| `07:D38B` | `5E CD 08` | encoded | `08:CD5E` | `07:D38A` | Terrain response. |
| `07:D3AB` | `87 DF 08` | encoded | `08:DF87` | `07:D3AA` | Impact feedback. |
| `07:D48A` | `17 D7` | `07` | `07:D717` | `07:D489` | Burst loop. |
| `07:D4AC` | `00 A8 2A` | encoded | `2A:A800` | `07:D4AB` | Change maps. |
| `2A:A8C9` | `EF A8` | `2A` | `2A:A8EF` | `2A:A8C8` | Collect the visible part. |
| `2A:A8E6` | `5A A9` | `2A` | `2A:A95A` | `2A:A8E5` | Select the display segments. |
| `07:D4E8` | `42 CB 08` | encoded | `08:CB42` | `07:D4E7` | Column jitter. |
| `07:D51B` | `F0 E0 08` | encoded | `08:E0F0` | `07:D51A` | Last effect. |
| `08:E0C4` | `97 DA 00` | encoded | `00:DA97` | `08:E0C3` | Search after request $23. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:E833` | `036833` | `03:EAD0`, `03:EAF7`, `03:EAFC`, `03:EAF2` | 2 | 4 | 1 + 1 + 1 + 1 | 8 | Operand `06:E7EF`, first byte index 68. ID $10 parameters $11 and $12 at $06:E833 and $06:E837. |
| `06:C95A` | `03495A` | `07:D738`, `07:D743`, `07:D74C` | 7 | 5 | 1 + 2 + 2 | 35 | Seven ID $2B parameters with signed X and Y displacement words. |
| `06:C97D` | `03497D` | `07:D4B9`, `07:D4BF` | 3 | 4 | 2 + 2 | 12 | Column origin pairs for the three strips. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:D112

Search once each visit while waiting for either link.

```asm
; Source    M   X   Instruction       Interpretation
07:D112   8   8   SEP #$20
07:D114   8   8   REP #$10
07:D116   8  16   JSL $00DA97       ; A failure on the second request leaves the first link reserved.
07:D11A   8  16   BEQ $07:D11F      ; Only Z set enters the setup that advances +$34.
07:D11C   8  16   SEP #$10
07:D11E   8   8   RTL
```

### 03:EAC3

Resolve the two ID $10 parameters during the small-slot scan.

```asm
; Source    M   X   Instruction       Interpretation
03:EAC3   8   8   LDA $01
03:EAC5   8   8   BNE $03:EB03
03:EAC7   8   8   INC $01
03:EAC9   8   8   LDA $0B
03:EACB   8   8   STZ $0B           ; Save no pending selector. The initial byte has already reached A.
03:EACD   8   8   ASL A
03:EACE   8   8   ASL A
03:EACF   8   8   TAY               ; $11 and $12 become byte displacements $44 and $48 in Y8.
03:EAD0   8   8   LDA $E7EF,Y       ; Bank $06, first fields at $E833 and $E837.
03:EAD3   8   8   TAX
03:EAD4   8   8   LDA #$02
03:EAD6   8   8   STA $7F82FE
03:EADA   8   8   LDA $7F8200,X
03:EADE   8   8   STA $18
03:EAE0   8   8   LDA $11
03:EAE2   8   8   BIT #$0E
03:EAE4   8   8   BNE $03:EAF2
03:EAE6   8   8   AND #$70
03:EAE8   8   8   STA $11
03:EAEA   8   8   LDA $7F8300,X
03:EAEE   8   8   AND #$0F
03:EAF0   8   8   TSB $11
03:EAF2   8   8   LDA $E7F2,Y       ; Byte three supplies the queue class.
03:EAF5   8   8   STA $12
03:EAF7   8   8   LDA $E7F0,Y       ; Byte one supplies the group.
03:EAFA   8   8   STA $16
03:EAFC   8   8   LDA $E7F1,Y       ; Byte two supplies the initial program.
03:EAFF   8   8   JML $08C690
```

### 07:D170

Use the resolved player terrain result.

```asm
; Source    M   X   Instruction       Interpretation
07:D170   8   8   LDA $0A03
07:D173   8   8   BIT #$03
07:D175   8   8   BEQ $07:D17E      ; No horizontal contact one pixel short.
07:D177   8   8   LDA $0A05
07:D17A   8   8   CMP #$33
07:D17C   8   8   BEQ $07:D17F      ; The middle cells pass. Solid caps stop the player but fail this comparison.
07:D17E   8   8   RTL
```

### 07:D321

On 99 post three requests and wait.

```asm
; Source    M   X   Instruction       Interpretation
07:D321   8   8   SEP #$20
07:D323   8   8   REP #$10
07:D325   8  16   LDA #$03
07:D327   8  16   JSL $08C690       ; Selector three starts the body program.
07:D32B   8  16   LDA #$02
07:D32D   8  16   TSB $3E           ; Enable the extra interaction descriptor.
07:D32F   8  16   LDX $36
07:D331   8  16   LDA #$09
07:D333   8  16   STA $000B,X       ; Drill request $09 is consumed later on this visit.
07:D336   8  16   LDX $38
07:D338   8  16   LDA #$0F
07:D33A   8  16   STA $000B,X       ; Jet request $0F starts independently.
07:D33D   8  16   SEP #$10
07:D33F   8   8   LDA #$02
07:D341   8   8   STA $03
07:D343   8   8   RTS
```

### 07:D344

Sample the animation result from the preceding visit.

```asm
; Source    M   X   Instruction       Interpretation
07:D344   8   8   LDA $0F
07:D346   8   8   BMI $07:D349      ; Not taken 100 through 120. Taken on 121.
07:D348   8   8   RTS
```

### 07:D349

Charge setup has no displacement.

```asm
; Source    M   X   Instruction       Interpretation
07:D349   8   8   LDA #$01
07:D34B   8   8   TSB $3E
07:D34D   8   8   LDA #$05
07:D34F   8   8   JSL $08C690       ; Select body program five.
07:D353   8   8   REP #$10
07:D355   8  16   LDX $38
07:D357   8  16   LDA #$0E
07:D359   8  16   STA $000B,X       ; Jet switches to $0E.
07:D35C   8  16   REP #$20
07:D35E  16  16   SEP #$10
07:D360  16   8   STZ $1A           ; Zero both speed words. X8 restored, A still wide.
07:D362  16   8   STZ $1C
07:D364  16   8   SEP #$20
07:D366   8   8   LDA #$78
07:D368   8   8   STA $33           ; Store 120 before the first decrement.
07:D36A   8   8   STZ $1E
07:D36C   8   8   LDA #$18
07:D36E   8   8   STA $1F           ; Acceleration in 1/256 pixels. Movement starts on 122.
07:D370   8   8   LDA #$04
07:D372   8   8   STA $03
07:D374   8   8   RTS
```

### 07:D375

Decrement before motion.

```asm
; Source    M   X   Instruction       Interpretation
07:D375   8   8   DEC $33           ; The final swept timers are 92 for event 45 and 87 for event 2.
07:D377   8   8   BNE $07:D382
07:D379   8   8   LDA #$04
07:D37B   8   8   STA $01
07:D37D   8   8   STZ $02
07:D37F   8   8   STZ $03
07:D381   8   8   RTS
```

### 07:D382

Advance, sweep, then cap only the clear path.

```asm
; Source    M   X   Instruction       Interpretation
07:D382   8   8   JSL $00D974       ; At moving visit n, unobstructed displacement is 12 n (n+1) subpixels until saturation.
07:D386   8   8   LDA #$01
07:D388   8   8   STA $2F
07:D38A   8   8   JSL $08CD5E       ; Use the current body shape and actual foreground.
07:D38E   8   8   LDA $2B
07:D390   8   8   BIT #$01
07:D392   8   8   BNE $07:D3A2      ; The two controlled contact speeds are 672 and 792 subpixels.
07:D394   8   8   REP #$20
07:D396  16   8   LDA #$0400
07:D399  16   8   CMP $1A
07:D39B  16   8   BCS $07:D39F
07:D39D  16   8   STA $1A
07:D39F  16   8   SEP #$20
07:D3A1   8   8   RTS
```

### 07:D3A2

Impact arrives before the foreground edit.

```asm
; Source    M   X   Instruction       Interpretation
07:D3A2   8   8   LDA #$22
07:D3A4   8   8   JSL $00851E       ; Post $22 on either wall type.
07:D3A8   8   8   LDA #$3C
07:D3AA   8   8   JSL $08DF87       ; Submit the $3C impact argument.
07:D3AE   8   8   LDA #$06
07:D3B0   8   8   JSL $08C690       ; Body selector six precedes the decision.
07:D3B4   8   8   LDA $2D
07:D3B6   8   8   CMP #$33
07:D3B8   8   8   BEQ $07:D403      ; Only a resolved $33 enters $D403.
```

### 07:D403

Release both links and defer the strip.

```asm
; Source    M   X   Instruction       Interpretation
07:D403   8   8   REP #$30
07:D405  16  16   LDX $36
07:D407  16  16   STZ $0000,X       ; Clear four header bytes per record.
07:D40A  16  16   STZ $0002,X
07:D40D  16  16   LDX $38
07:D40F  16  16   STZ $0000,X
07:D412  16  16   STZ $0002,X
07:D415  16  16   STZ $36           ; Clear the pointer pair. The next small-slot scan finds both free.
07:D417  16  16   STZ $38
07:D419  16  16   SEP #$30
07:D41B   8   8   LDA #$0E
07:D41D   8   8   TRB $11
07:D41F   8   8   LDA #$06
07:D421   8   8   STA $02           ; Store action six. The current call still returns through the active tail.
07:D423   8   8   STZ $03
07:D425   8   8   RTS
```

### 07:D670

Guard the next visit using both shared spawn words.

```asm
; Source    M   X   Instruction       Interpretation
07:D670   8   8   REP #$20
07:D672  16   8   LDA $1F5E
07:D675  16   8   SEC
07:D676  16   8   SBC $05
07:D678  16   8   BPL $07:D67E      ; Both signs tested at 767 and 768 pixels.
07:D67A  16   8   EOR #$FFFF
07:D67D  16   8   INC A
07:D67E  16   8   CMP #$0300
07:D681  16   8   BCS $07:D692      ; X rejection skips all burst and edit work.
07:D683  16   8   LDA $1F60
07:D686  16   8   SEC
07:D687  16   8   SBC $08
07:D689  16   8   BPL $07:D68F
07:D68B  16   8   EOR #$FFFF
07:D68E  16   8   INC A
07:D68F  16   8   CMP #$0300        ; Y equality at 768 rejects with carry set.
07:D692  16   8   SEP #$20
07:D694   8   8   RTS
```

### 07:D47B

On 150 or 155 begin the burst and distinguish the upper band.

```asm
; Source    M   X   Instruction       Interpretation
07:D47B   8   8   LDA #$07
07:D47D   8   8   JSL $08C690       ; Body selector seven.
07:D481   8   8   LDA #$04
07:D483   8   8   TSB $3E           ; Enable the changed body descriptor.
07:D485   8   8   LDA #$02
07:D487   8   8   TRB $3E           ; Disable the separate charge probe.
07:D489   8   8   JSR $D717         ; Exactly seven searches before the map call.
07:D48C   8   8   REP #$20
07:D48E  16   8   LDA $08
07:D490  16   8   CMP #$0580
07:D493  16   8   BCS $07:D49A      ; Y below 1408 selects the upper strip at (1776,1264).
07:D495  16   8   LDA #$0000
07:D498  16   8   BRA $07:D4A7
```

### 07:D49A

Distinguish the two lower strips.

```asm
; Source    M   X   Instruction       Interpretation
07:D49A  16   8   CMP #$0680
07:D49D  16   8   BCS $07:D4A4      ; Y 1408 through 1663 selects (1776,1520). Higher values select (384,2704).
07:D49F  16   8   LDA #$0001
07:D4A2  16   8   BRA $07:D4A7
```

### 07:D4A4

Use one selector for the strip and a second position table.

```asm
; Source    M   X   Instruction       Interpretation
07:D4A4  16   8   LDA #$0002
07:D4A7  16   8   SEP #$20
07:D4A9   8   8   STA $3A           ; Save 0, 1 or 2.
07:D4AB   8   8   JSL $2AA800       ; $2A:A800 clears both displacements. No struck cell coordinates are supplied.
07:D4AF   8   8   REP #$30
07:D4B1  16  16   LDA $3A
07:D4B3  16  16   ASL A
07:D4B4  16  16   ASL A
07:D4B5  16  16   AND #$007F        ; Discard the adjacent byte after scaling by four.
07:D4B8  16  16   TAX
07:D4B9  16  16   LDA $C97D,X       ; DBR restored to $06. First column X is eight pixels inside the selected wall.
07:D4BC  16  16   STA $0000
07:D4BF  16  16   LDA $C97F,X       ; First column Y starts 24 pixels below the top.
07:D4C2  16  16   STA $0002
07:D4C5  16  16   SEP #$20
07:D4C7   8  16   LDA #$10
07:D4C9   8  16   STA $34           ; Sixteen further attempts.
```

### 07:D717

Consume the first available slots in packed row order.

```asm
; Source    M   X   Instruction       Interpretation
07:D717   8   8   PHP
07:D718   8   8   SEP #$20
07:D71A   8   8   REP #$10
07:D71C   8  16   LDA #$06
07:D71E   8  16   STA $34           ; Start at six. BPL below includes the zero iteration.
07:D720   8  16   LDY #$0000
07:D723   8  16   JSL $00DA97       ; First search can reuse the former drill record.
07:D727   8  16   BNE $07:D755      ; A failure skips the writes but advances Y.
07:D729   8  16   INC $0000,X
07:D72C   8  16   LDA #$2B
07:D72E   8  16   STA $000A,X
07:D731   8  16   LDA $11
07:D733   8  16   AND #$F1
07:D735   8  16   STA $0011,X
07:D738   8  16   LDA $C95A,Y       ; $C4, $C5, $C6, $C7, $C8, $CB, $CA in order.
07:D73B   8  16   STA $000B,X
07:D73E   8  16   REP #$20
07:D740  16  16   LDA $05
07:D742  16  16   CLC
07:D743  16  16   ADC $C95B,Y       ; Add signed X offset to the integer body position.
07:D746  16  16   STA $0005,X
07:D749  16  16   LDA $08
07:D74B  16  16   CLC
07:D74C  16  16   ADC $C95D,Y       ; Add signed Y offset.
07:D74F  16  16   STA $0008,X
07:D752  16  16   STZ $000C,X
```

### 07:D755

Join A16 success or A8 failure with word Y.

```asm
; Source    M   X   Instruction       Interpretation
07:D755   8  16   SEP #$20          ; Return to M8.
07:D757   8  16   INY
07:D758   8  16   INY
07:D759   8  16   INY
07:D75A   8  16   INY
07:D75B   8  16   INY               ; Fifth increment completes one record.
07:D75C   8  16   DEC $34
07:D75E   8  16   BPL $07:D723      ; Enter the next attempt even after failure.
07:D760   8  16   PLP
```

### 2A:A8C2

Commit the vertical strip in WRAM before queuing it.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8C2  16  16   LDA ($24)         ; DBR=$04 and D=0. Read one source map.
2A:A8C4  16  16   STA $7E2800,X     ; Before store i, exactly the first i destinations already hold their final words.
2A:A8C8  16  16   JSR $A8EF         ; Check visibility for each cell after its write.
2A:A8CB  16  16   INC $24
2A:A8CD  16  16   INC $24
2A:A8CF  16  16   PHX
2A:A8D0  16  16   LDX $1FE6
2A:A8D3  16  16   LDA $00,X
2A:A8D5  16  16   CLC
2A:A8D6  16  16   ADC #$0010
2A:A8D9  16  16   STA $00,X         ; Advance the Y coordinate by one map.
2A:A8DB  16  16   PLX
2A:A8DC  16  16   DEC $0A
2A:A8DE  16  16   BNE $2A:A8AE      ; Six stores even outside the update window.
2A:A8E0  16  16   LDA $1FE0
2A:A8E3  16  16   BEQ $2A:A8E8
2A:A8E5  16  16   JSR $A95A         ; Only a nonempty accepted range needs a submission.
2A:A8E8  16  16   JMP $A867
```

### 2A:A95A

Split a vertical submission across the row boundary.

```asm
; Source    M   X   Instruction       Interpretation
2A:A95A  16  16   PHY
2A:A95B  16  16   LDA $08
2A:A95D  16  16   LSR A
2A:A95E  16  16   BCS $2A:A967      ; All three cases have vertical step.
2A:A960  16  16   JSR $A984         ; Two strips start at low Y $F0. One starts at $90.
2A:A963  16  16   BCS $2A:A97F
2A:A965  16  16   BRA $2A:A96C
```

### 07:D4CB

Column successes advance the placement cursor.

```asm
; Source    M   X   Instruction       Interpretation
07:D4CB   8  16   JSL $00DA97
07:D4CF   8  16   BNE $07:D514      ; A failed search skips the random and position writes.
07:D4D1   8  16   INC $0000,X
07:D4D4   8  16   LDA #$2B
07:D4D6   8  16   STA $000A,X
07:D4D9   8  16   LDA $11
07:D4DB   8  16   AND #$F1
07:D4DD   8  16   STA $0011,X
07:D4E0   8  16   LDA #$CC
07:D4E2   8  16   STA $000B,X       ; All sixteen successful parameters are $CC.
07:D4E5   8  16   REP #$20
07:D4E7  16  16   JSL $08CB42       ; One random advance per success, even if later steps exhaust the pool.
07:D4EB  16  16   LDA $09D6
07:D4EE  16  16   AND #$000F
07:D4F1  16  16   SEC
07:D4F2  16  16   SBC #$0008
07:D4F5  16  16   CLC
07:D4F6  16  16   ADC $0000
07:D4F9  16  16   STA $0005,X       ; Low nibble minus eight keeps X in the selected map.
07:D4FC  16  16   LDA $0002
07:D4FF  16  16   STA $0008,X
07:D502  16  16   CLC
07:D503  16  16   ADC #$0004
07:D506  16  16   STA $0002         ; Advance Y four pixels.
07:D509  16  16   STZ $000C,X
07:D50C  16  16   STZ $0002,X
07:D50F  16  16   SEP #$20
07:D511   8  16   STZ $0001,X
```

### 07:D514

Finish without retrying lost effects.

```asm
; Source    M   X   Instruction       Interpretation
07:D514   8  16   DEC $34
07:D516   8  16   BNE $07:D4CB      ; Consume all attempts.
07:D518   8  16   SEP #$10
07:D51A   8   8   JSL $08E0F0       ; Request $23 even with zero vacancies.
07:D51E   8   8   LDA #$04
07:D520   8   8   STA $01           ; Enter the primary retirement state.
07:D522   8   8   STA $02           ; Direct retirement on the next visit in these runs.
07:D524   8   8   STZ $03
07:D526   8   8   RTS
```

### 08:E0F0

Replace the final column cursor with the actor position.

```asm
; Source    M   X   Instruction       Interpretation
08:E0F0   8   8   PHP
08:E0F1   8   8   LDA #$23
08:E0F3   8   8   JSL $00851E       ; Request $23, before testing for a 24th slot.
08:E0F7   8   8   REP #$20
08:E0F9  16   8   LDA $05
08:E0FB  16   8   STA $0000         ; Restore parent X.
08:E0FE  16   8   LDA $08
08:E100  16   8   STA $0002         ; Restore parent Y.
08:E103  16   8   LDA #$0508
08:E106  16   8   STA $0004         ; Parameter five and selector eight.
08:E109  16   8   BRA $08:E0BF
```

### 08:E0BF

The 24th search is independent of the preceding attempts.

```asm
; Source    M   X   Instruction       Interpretation
08:E0BF  16   8   REP #$10
08:E0C1  16  16   SEP #$20
08:E0C3   8  16   JSL $00DA97       ; Call the same small-slot search again.
08:E0C7   8  16   BNE $08:E0EE      ; At 23 vacancies the explosion is lost.
08:E0C9   8  16   INC $0000,X
08:E0CC   8  16   LDA #$02
08:E0CE   8  16   STA $000A,X       ; With a free slot, write ID two.
08:E0D1   8  16   LDA $0004
08:E0D4   8  16   STA $0016,X
08:E0D7   8  16   LDA $0005
08:E0DA   8  16   STA $000B,X       ; The high byte of the packed pair supplies parameter five.
08:E0DD   8  16   STZ $0018,X
08:E0E0   8  16   REP #$20
08:E0E2  16  16   LDA $0000
08:E0E5  16  16   STA $0005,X
08:E0E8  16  16   LDA $0002
08:E0EB  16  16   STA $0008,X
08:E0EE  16  16   PLP
```

## Sources

- `docs/parity/native-code/x2/x2-actor-beetron.md`
- `docs/parity/native-code/x2/x2-shared-03cd05.md`
- `docs/parity/native-code/x2/x2-actor-sea-canthller.md`
- `docs/parity/native-placements/x2.md`
- `docs/enemies/native/review/X2-Beetron.md`
- `XSharp.Enemies.X2/Enemies/Functional/Beetron.cs`
- `XSharp.Tests/X2BeetronReviewTests.cs`
- `tools/parity/test_x2_beetron_walls.py`

## Open questions

- Stage 04 event 45 has two controls, with camera origins (1584,1200) and (1584,1456). Event 2 uses (192,2640). After entry at visit zero and the two links, $00:CF10 resolves one rightward player step on visit 3. It reports $33 and leaves X seven pixels short of the wall. The same step against a solid cap returns $3B and the body waits. The probe holds camera and player after that sample, isolates the enemy and small-slot passes, and supplies empty presentation queues. These controls establish actor timing without measuring continuous user input or rendering.
- The integer alignment gate opens on 98. The three selectors on 99 go to the body, drill and jet. The first 21 $D344 calls still see bit seven clear. The 22nd sees it set on 121. X motion begins on 122. With the same initial alignment at 98, the twelve-update counter in XSharp 999a448e Beetron.cs would already request horizontal thrust at 110 and move on 111.
- B59 control. In the upper and middle approaches X takes damage on 143, before collision at 149. The entrance pair is 150 and 154. In each case $09FF receives 12 then $8C from an initial 16. At impact $07:D403 clears both links. After the bounds check the next pass changes maps and submits an update, even with no free effect slots. The following visit clears the body. The ordinary rebound and a weapon defeat follow separate paths.
- B60 control. $07:D717 emits at most seven records, then $2A:A800 replaces the maps. Each later successful $CC placement consumes one random word and adds four to scratch Y. Request $23 still occurs at zero capacity. Only the 24th vacant slot can become the explosion here. XSharp 999a448e Beetron.Wall.cs uses the actual struck cell and a topology check. In the supplied geometry the same source IDs apply. Its OpenWall path requests one explosion with no two fragment loops. An isolated wrong-band test uses a controlled Y after $D403 and demonstrates the native fixed-coordinate rule. It does not establish a misplaced collision in normal play.
