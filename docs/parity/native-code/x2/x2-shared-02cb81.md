# X2 — B61. Two gas pipes, the published tail and the first overlapping actor

Entry $02:CB81 at file $014B81. M8/X8, DBR=$06, D at the emitting pipe. The marker 76 cluster admits Morgun first, then two pipes. On visit 37 the upper pipe selects its new $C85A tail. On 43 the lower pipe sees vertical equality and also queues ignition. Contact damage two begins on the following visit for each pipe. At another marker the jump publishes $C891 as a zero-height tail, overlapping the first two muzzle words in bank six.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Morgun | +$3B | 1 | Tail available after surviving the weapon scan. | `02:BC87`, `02:CB94` |
| Gas pipe | +$33 | 1 | Outer gas or fire offset. | `02:CB4E`, `02:CB57`, `02:CBA3`, `02:CC10` |
| Gas pipe | +$34 | 1 | Remaining delay, gas or fire visits. | `02:CB4C`, `02:CB74`, `02:CB81`, `02:CBCE`, `02:CBEC`, `02:CC14` |
| Gas pipe | +$20 | 2 | Current gas or fire descriptor offset in bank six. | `02:CB46`, `02:CBDB`, `02:CC0C` |
| Actor indexed by X | +$30 | 1 | Nonzero skips geometry before any type test. | `08:D7FC` |
| Absolute low WRAM | $0000 | 2 | Selected actor after the first overlap. | `08:D80A`, `02:CB91` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `02:CB34` | `3A CB` | `02` | `02:CB3A` | `02:CB31` | Setup. |
| `02:CB36` | `51 CB` | `02` | `02:CB51` | `02:CB31` | Active pipe. |
| `02:CB38` | `19 CC` | `02` | `02:CC19` | `02:CB31` | Release. |
| `02:CB61` | `65 CB` | `02` | `02:CB65` | `02:CB59` | Gas. |
| `02:CB63` | `BD CB` | `02` | `02:CBBD` | `02:CB59` | Fire. |
| `02:CB6A` | `6E CB` | `02` | `02:CB6E` | `02:CB67` | Wait. |
| `02:CB6C` | `81 CB` | `02` | `02:CB81` | `02:CB67` | Emit. |
| `02:CBC6` | `CC CB` | `02` | `02:CBCC` | `02:CBBF` | First fire contact. |
| `02:CBC8` | `E5 CB` | `02` | `02:CBE5` | `02:CBBF` | Burn. |
| `02:CBCA` | `FF CB` | `02` | `02:CBFF` | `02:CBBF` | Closing. |
| `02:CB86` | `D5 D7 08` | encoded | `08:D7D5` | `02:CB85` | Find the geometric winner. |
| `02:CBEA` | `75 CC` | `02` | `02:CC75` | `02:CBE9` | Consume burn marker. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:C850` | `034850` | `08:D8BD`, `08:D8A9`, `08:D8B4` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `06:0000`, first byte index 51280. Marker 0 tail displacement pair and radii. |
| `06:C855` | `034855` | `08:D8BD`, `08:D8A9`, `08:D8B4` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `06:0000`, first byte index 51285. Marker 1 tail displacement pair and radii. |
| `06:C85A` | `03485A` | `08:D8BD`, `08:D8A9`, `08:D8B4` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `06:0000`, first byte index 51290. Marker 2 tail displacement pair and radii. |
| `06:C85F` | `03485F` | `08:D8BD`, `08:D8A9`, `08:D8B4` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `06:0000`, first byte index 51295. Marker 3 tail displacement pair and radii. |
| `06:C864` | `034864` | `08:D8BD`, `08:D8A9`, `08:D8B4` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `06:0000`, first byte index 51300. Marker 4 tail displacement pair and radii. |
| `06:C869` | `034869` | `08:D8BD`, `08:D8A9`, `08:D8B4` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `06:0000`, first byte index 51305. Marker 5 tail displacement pair and radii. |
| `06:C86E` | `03486E` | `08:D8BD`, `08:D8A9`, `08:D8B4` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `06:0000`, first byte index 51310. Marker 6 tail displacement pair and radii. |
| `06:C873` | `034873` | `08:D8BD`, `08:D8A9`, `08:D8B4` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `06:0000`, first byte index 51315. Marker 7 tail displacement pair and radii. |
| `06:C878` | `034878` | `08:D8BD`, `08:D8A9`, `08:D8B4` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `06:0000`, first byte index 51320. Marker 8 tail displacement pair and radii. |
| `06:C87D` | `03487D` | `08:D8BD`, `08:D8A9`, `08:D8B4` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `06:0000`, first byte index 51325. Marker 9 tail displacement pair and radii. |
| `06:C882` | `034882` | `08:D8BD`, `08:D8A9`, `08:D8B4` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `06:0000`, first byte index 51330. Marker 10 tail displacement pair and radii. |
| `06:C887` | `034887` | `08:D8BD`, `08:D8A9`, `08:D8B4` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `06:0000`, first byte index 51335. Marker 11 tail displacement pair and radii. |
| `06:C88C` | `03488C` | `08:D8BD`, `08:D8A9`, `08:D8B4` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `06:0000`, first byte index 51340. Marker 12 tail displacement pair and radii. |
| `06:C891` | `034891` | `08:D8BD`, `08:D8A9`, `08:D8B4` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `06:0000`, first byte index 51345. Marker 13 tail displacement pair and radii. Radius Y zero here. |
| `06:CDD8` | `034DD8` | `08:D8D7`, `08:D8A5`, `08:D8B0` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `06:0000`, first byte index 52696. Emitting gas. Pipe displacement and radii. |
| `06:CDDD` | `034DDD` | `08:D8D7`, `08:D8A5`, `08:D8B0` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `06:0000`, first byte index 52701. Burning and closing. Pipe displacement and radii. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 02:BC85

Publish a tail before dispatching the two later actors.

```asm
; Source    M   X   Instruction       Interpretation
02:BC85   8   8   LDA #$01
02:BC87   8   8   STA $3B           ; The gas scanner tests this byte after it obtains the winning slot.
02:BC89   8   8   LDA $0F
02:BC8B   8   8   AND #$0F
02:BC8D   8   8   TAX
02:BC8E   8   8   LDA $C7F7,X       ; Packed marker two selects high value three. Marker thirteen selects fourteen.
02:BC91   8   8   AND #$F0
02:BC93   8   8   LSR A
02:BC94   8   8   LSR A
02:BC95   8   8   LSR A
02:BC96   8   8   LSR A
02:BC97   8   8   STA $0000
02:BC9A   8   8   ASL A
02:BC9B   8   8   ASL A
02:BC9C   8   8   CLC
02:BC9D   8   8   ADC $0000         ; Five times that high value.
02:BCA0   8   8   REP #$21
02:BCA2  16   8   AND #$00FF
02:BCA5  16   8   ADC #$C84B        ; Offsets $C85A and $C891 in those controls.
02:BCA8  16   8   STA $20           ; The later pipe sees this pointer, while the player and buster used the earlier body.
02:BCAA  16   8   SEP #$20
02:BCAC   8   8   RTS
```

### 02:CB2F

Select pipe lifetime.

```asm
; Source    M   X   Instruction       Interpretation
02:CB2F   8   8   LDX $01
02:CB31   8   8   JMP ($CB34,X)     ; Type 3 ID $30. The two neighbors use D=$0D58 and $0D98.
```

### 02:CB3A

Set up gas.

```asm
; Source    M   X   Instruction       Interpretation
02:CB3A   8   8   JSR $CC58
02:CB3D   8   8   LDA #$02
02:CB3F   8   8   STA $26           ; Strength two. Damage is not requested during emission.
02:CB41   8   8   REP #$20
02:CB43  16   8   LDA #$CDD8
02:CB46  16   8   STA $20           ; Gas uses signed X magnitude four and radii 19 and 12.
02:CB48  16   8   SEP #$20
02:CB4A   8   8   LDA #$1E
02:CB4C   8   8   STA $34           ; Thirty updates after setup.
02:CB4E   8   8   STZ $33
02:CB50   8   8   RTL
```

### 02:CB51

Test range before decrementing any timer.

```asm
; Source    M   X   Instruction       Interpretation
02:CB51   8   8   JSL $00D813
02:CB55   8   8   BCS $02:CB5C      ; The distant pipe retains a supplied timer of one.
02:CB57   8   8   LDX $33
02:CB59   8   8   JMP ($CB61,X)     ; Outer branch zero for gas and two for fire.
```

### 02:CB5C

Request retirement.

```asm
; Source    M   X   Instruction       Interpretation
02:CB5C   8   8   LDA #$04
02:CB5E   8   8   STA $01           ; The next pass enters $CC19.
02:CB60   8   8   RTL
```

### 02:CB65

Dispatch the gas branch.

```asm
; Source    M   X   Instruction       Interpretation
02:CB65   8   8   LDX $02
02:CB67   8   8   JMP ($CB6A,X)     ; Wait or emit.
```

### 02:CB6E

Arm emission after the initial wait.

```asm
; Source    M   X   Instruction       Interpretation
02:CB6E   8   8   DEC $34
02:CB70   8   8   BNE $02:CB80      ; Wait through 29.
02:CB72   8   8   LDA #$F0
02:CB74   8   8   STA $34           ; Load 240 on 30.
02:CB76   8   8   LDA #$00
02:CB78   8   8   JSL $08C690
02:CB7C   8   8   LDA #$02
02:CB7E   8   8   STA $02           ; First decrement on 31, first submission on 32.
02:CB80   8   8   RTL
```

### 02:CB81

Stop after the first geometric winner.

```asm
; Source    M   X   Instruction       Interpretation
02:CB81   8   8   DEC $34
02:CB83   8   8   BEQ $02:CBB6      ; An incoming one reaches expiry before any scan.
02:CB85   8   8   JSL $08D7D5       ; The scan can run on non-presentation phases.
02:CB89   8   8   BEQ $02:CBA7      ; A miss or winning ID zero skips the class test.
02:CB8B   8   8   CMP #$1F
02:CB8D   8   8   BNE $02:CBA7      ; A different class does not resume scanning.
02:CB8F   8   8   REP #$10
02:CB91   8  16   LDX $0000         ; The actor address is a 16-bit word in scratch.
02:CB94   8  16   LDA $003B,X       ; A same-visit fatal shot leaves this zero, even if the body geometry still overlaps.
02:CB97   8  16   SEP #$10
02:CB99   8   8   BEQ $02:CBA7
02:CB9B   8   8   LDA #$5F
02:CB9D   8   8   JSL $00851E       ; Visits 37 and 43 in the two-vent run.
02:CBA1   8   8   LDA #$02
02:CBA3   8   8   STA $33           ; Queue fire without replacing the descriptor yet.
02:CBA5   8   8   STZ $02
02:CBA7   8   8   LDA $09CC
02:CBAA   8   8   AND #$03          ; Gas advances only at phases zero modulo four.
02:CBAC   8   8   BNE $02:CBBC
02:CBAE   8   8   JSL $08C673
02:CBB2   8   8   JML $00D859       ; This publishes eligibility for the next scan.
```

### 02:CBB6

Rearm or return without presentation.

```asm
; Source    M   X   Instruction       Interpretation
02:CBB6   8   8   LDA #$78
02:CBB8   8   8   STA $34           ; An ordinary expiry loads 120.
02:CBBA   8   8   STZ $02
02:CBBC   8   8   RTL               ; The two natural ignitions also return here on nonzero phases.
```

### 02:CBBD

Fire dispatch returns through submission.

```asm
; Source    M   X   Instruction       Interpretation
02:CBBD   8   8   LDX $02
02:CBBF   8   8   JSR ($CBC6,X)
02:CBC2   8   8   JML $00D859       ; Includes the terminal closing visit on 143.
```

### 02:CBCC

Burn setup on the next pipe visit.

```asm
; Source    M   X   Instruction       Interpretation
02:CBCC   8   8   LDA #$5A
02:CBCE   8   8   STA $34           ; Ninety visits remaining, before the first burn decrement.
02:CBD0   8   8   LDA #$01
02:CBD2   8   8   JSL $08C690
02:CBD6   8   8   REP #$20
02:CBD8  16   8   LDA #$CDDD
02:CBDB  16   8   STA $20           ; Fire radii 20 and eight.
02:CBDD  16   8   SEP #$20
02:CBDF   8   8   LDA #$02
02:CBE1   8   8   STA $02
02:CBE3   8   8   BRA $02:CBFA      ; Immediate player check on 38 for the upper pipe and 44 for the lower.
```

### 02:CBE5

Advance and select closing on zero.

```asm
; Source    M   X   Instruction       Interpretation
02:CBE5   8   8   JSL $08C673
02:CBE9   8   8   JSR $CC75         ; The first upper-pipe pulse is on 44.
02:CBEC   8   8   DEC $34           ; The 90 decrements span 39 through 128.
02:CBEE   8   8   BNE $02:CBFA
02:CBF0   8   8   LDA #$02
02:CBF2   8   8   JSL $08C690
02:CBF6   8   8   LDA #$04
02:CBF8   8   8   STA $02           ; Begin closing. The pointer remains $CDDD.
02:CBFA   8   8   JSL $08D752       ; An ordinary player centered at X -27 through 25 and Y -21 through 23 can take two.
02:CBFE   8   8   RTS
```

### 02:CBFF

End the closing animation.

```asm
; Source    M   X   Instruction       Interpretation
02:CBFF   8   8   JSL $08C673
02:CC03   8   8   LDA $0F
02:CC05   8   8   BPL $02:CBFA      ; On 129 through 142 the upper pipe continues to test the player.
02:CC07   8   8   REP #$20
02:CC09  16   8   LDA #$CDD8
02:CC0C  16   8   STA $20           ; On 143 restore the gas shape, bypass player contact and return to submission.
02:CC0E  16   8   SEP #$20
02:CC10   8   8   STZ $33
02:CC12   8   8   LDA #$78
02:CC14   8   8   STA $34           ; Set 120 before any further wait.
02:CC16   8   8   STZ $02
02:CC18   8   8   RTS
```

### 02:CC19

Release a pipe after a camera rejection.

```asm
; Source    M   X   Instruction       Interpretation
02:CC19   8   8   JML $00DB4B       ; The active byte clears.
```

### 02:CC75

Consume the burn marker.

```asm
; Source    M   X   Instruction       Interpretation
02:CC75   8   8   LDA $0F
02:CC77   8   8   AND #$7F
02:CC79   8   8   BEQ $02:CC83      ; Zero and an isolated high bit both skip the request.
02:CC7B   8   8   LDA #$38
02:CC7D   8   8   JSL $00851E       ; Six visits in the upper-pipe burn, at 16-visit intervals.
02:CC81   8   8   STZ $0F           ; Clear the marker immediately.
02:CC83   8   8   RTS
```

### 08:D7D5

Scan the fifteen actor slots in increasing address order.

```asm
; Source    M   X   Instruction       Interpretation
08:D7D5   8   8   REP #$10
08:D7D7   8  16   LDA $27
08:D7D9   8  16   AND #$7F
08:D7DB   8  16   STA $27
08:D7DD   8  16   BEQ $08:D81C
08:D7DF   8  16   LDA $30
08:D7E1   8  16   BNE $08:D81C
08:D7E3   8  16   LDA $0E           ; The pipe must have a prior presentation. Both pipes first reach the loop on 33.
08:D7E5   8  16   BEQ $08:D81C
08:D7E7   8  16   LDX #$0D18        ; Start at $0D18, including actors before the current pipe.
08:D7EA   8  16   REP #$20
08:D7EC  16  16   TDC
08:D7ED  16  16   STA $0000
08:D7F0  16  16   SEP #$20
08:D7F2   8  16   CPX $0000
08:D7F5   8  16   BEQ $08:D810      ; Skip the pipe itself.
08:D7F7   8  16   LDA $0000,X
08:D7FA   8  16   BEQ $08:D810
08:D7FC   8  16   LDA $0030,X       ; The other actor must have a clear reaction gate.
08:D7FF   8  16   BNE $08:D810
08:D801   8  16   JSL $08D865       ; Use whichever shape the candidate has already published.
08:D805   8  16   BCC $08:D810
08:D807   8  16   LDA $000A,X       ; Only the first overlap supplies its class.
08:D80A   8  16   STX $0000         ; Save the winner even when its class is zero.
08:D80D   8  16   SEP #$10
08:D80F   8   8   RTL
```

### 08:D810

Resume only on rejection or geometric miss.

```asm
; Source    M   X   Instruction       Interpretation
08:D810   8  16   REP #$21
08:D812  16  16   TXA
08:D813  16  16   ADC #$0040
08:D816  16  16   TAX
08:D817  16  16   CMP #$10D8        ; The exclusive end is the start of the player weapon pool.
08:D81A  16  16   BCC $08:D7EA
```

### 08:D8A5

Combine the pipe and tail offsets and extents.

```asm
; Source    M   X   Instruction       Interpretation
08:D8A5   8  16   LDA $0002,X       ; X holds the pipe descriptor.
08:D8A8   8  16   CLC
08:D8A9   8  16   ADC $0002,Y       ; Y holds the published tail in the ignition controls.
08:D8AC   8  16   STA $00
08:D8AE   8  16   STZ $01
08:D8B0   8  16   LDA $0003,X
08:D8B3   8  16   CLC
08:D8B4   8  16   ADC $0003,Y       ; A zero-height candidate at $C891 leaves the pipe vertical radius intact.
08:D8B7   8  16   STA $02
08:D8B9   8  16   STZ $03
08:D8BB   8  16   REP #$21
08:D8BD  16  16   LDA $0000,Y       ; Horizontal candidate displacement, followed by the signed vertical byte.
08:D8C0  16  16   AND #$00FF
08:D8C3  16  16   BIT #$0080
08:D8C6  16  16   BEQ $08:D8CB
08:D8C8  16  16   ORA #$FF00
08:D8CB  16  16   BIT $07
08:D8CD  16  16   BVC $08:D8D3      ; The right-facing jump negates +11 to -11.
08:D8CF  16  16   EOR #$FFFF
08:D8D2  16  16   INC A
08:D8D3  16  16   STA $0A
08:D8D5  16  16   STZ $10
```

### 08:D8D7

Calculate horizontal overlap.

```asm
; Source    M   X   Instruction       Interpretation
08:D8D7  16  16   LDA $0000,X       ; The upper pipe mirrors +4 to -4 during gas emission.
08:D8DA  16  16   AND #$00FF
08:D8DD  16  16   BIT #$0080
08:D8E0  16  16   BEQ $08:D8E5
08:D8E2  16  16   ORA #$FF00
08:D8E5  16  16   BIT $08
08:D8E7  16  16   BVC $08:D8ED
08:D8E9  16  16   EOR #$FFFF
08:D8EC  16  16   INC A
08:D8ED  16  16   ADC $0C
08:D8EF  16  16   SEC
08:D8F0  16  16   SBC $04
08:D8F2  16  16   SEC
08:D8F3  16  16   SBC $0A           ; Subtract the candidate displacement after the pipe and candidate origins.
08:D8F5  16  16   BPL $08:D8FD
08:D8F7  16  16   DEC $10
08:D8F9  16  16   EOR #$FFFF
08:D8FC  16  16   INC A
08:D8FD  16  16   STA $04
08:D8FF  16  16   LDA $00
08:D901  16  16   SEC
08:D902  16  16   SBC $04           ; On visit 43 the lower pipe tests 24 minus 21.
08:D904  16  16   INC A
08:D905  16  16   STA $04
08:D907  16  16   BIT $0F
08:D909  16  16   BMI $08:D90F
08:D90B  16  16   EOR #$FFFF
08:D90E  16  16   INC A
08:D90F  16  16   STA $00
08:D911  16  16   BCC $08:D958      ; Equality proceeds to the vertical calculation.
```

### 08:D913

Sign-extend the other vertical displacement.

```asm
; Source    M   X   Instruction       Interpretation
08:D913  16  16   LDA $0001,Y       ; At $C85A the displacement is +14.
08:D916  16  16   AND #$00FF
08:D919  16  16   BIT #$0080
08:D91C  16  16   BEQ $08:D921
08:D91E  16  16   ORA #$FF00
08:D921  16  16   STA $0A
08:D923  16  16   STZ $10
```

### 08:D946

Preserve the vertical comparison carry for the caller.

```asm
; Source    M   X   Instruction       Interpretation
08:D946  16  16   LDA $02
08:D948  16  16   SEC
08:D949  16  16   SBC $06           ; On visit 43, 21 minus 21 still sets carry. Moving the tail up one pixel clears it.
08:D94B  16  16   INC A
08:D94C  16  16   STA $06
08:D94E  16  16   BIT $0F
08:D950  16  16   BMI $08:D956
08:D952  16  16   EOR #$FFFF
08:D955  16  16   INC A
08:D956  16  16   STA $02
08:D958  16  16   SEP #$20          ; Return with carry intact.
08:D95A   8  16   PLD
08:D95B   8  16   PLX
08:D95C   8  16   PLY
08:D95D   8  16   RTL
```

## Sources

- `tools/parity/native_notes/x2-shared-02b982.json`
- `tools/parity/native_notes/x2-shared-02b98e.json`
- `docs/parity/native-morgun/README.md`
- `docs/parity/native-morgun/contacts.md`
- `docs/parity/native-code/x2/x2-actor-morgun.md`
- `docs/parity/native-code/x2/x2-actor-gas-pipe.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `XSharp.Enemies.X2/Enemies/Functional/Morgun.cs`
- `XSharp.Enemies.X2/Enemies/Functional/GasPipe.cs`
- `XSharpShared/Math/Fixed/Geometry/Box.cs`
- `XSharpShared/Math/Fixed/Interval.cs`
- `tools/parity/test_x2_morgun_vents.py`

## Open questions

- Both pipes arm on 30. Their first gas presentation is 32 and the first candidate scan is 33. At 37 the new tail center (2644,311) lies within the upper pipe centered at (2658,295). A fatal buster earlier in that same visit leaves the body pointer $C805 instead. It still wins the geometry test, but +$3B is zero and no ignition follows. Normal burning starts on 38. Contact continues through closing on 142. Visit 143 restores gas, resets the wait to 120 and reaches submission without player contact.
- At 43 the published tail center (2649,322) and lower vent center (2670,343) differ by (21,21). Summed radii are (24,21). Y 308 at fractions zero, 200 and 255 all ignite. Y 307 at those fractions always misses. In XSharp 999a448e Morgun.HasFlameContact uses Box.IsOverlaping with open maximum edges. In a matched zero-fraction control the lower edge of the tail and upper edge of the vent at 331 only touch. In the ordinary run the tail has fraction 200, which may still give managed overlap. Check the live positions and ordering before attributing a missed ignition to this equality.
- Marker 71 on visit 126 reaches frame 40 with low marker thirteen. Its $C891 tail has vertical radius zero and horizontal radius fifteen. Pipe 72 remains outside reach. Keeping the jump unchanged and positioning the emitting vent at X 2741 gives ignition at vertical separations -12, zero and +12, misses at -13 and +13. The explicit zero-size guard at Morgun.cs:309 returns false for all five. This is a controlled discrepancy, separate from the marker 76 cluster.
- In a slot-pressure control a wrong ID or an unpublished $1F blocks a later eligible actor. The managed GasPipe.cs:131 searches Morgun instances and can skip a wrong ID. A first actor with +$30 set instead allows the later actor to win on the CPU. The probes control occupancy, the random seed, candidate positions and selected tail rows. Requests count CPU branches only.
