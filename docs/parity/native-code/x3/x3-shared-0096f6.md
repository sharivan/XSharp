# X3 — The posted defeat palette task advances $0058 before both three-flash groups

$00:96F6 (headerless file offset $0016F6). The shared defeat worker at $3F:E214 constructs $96F6 in B:A and posts it at task offset $20. With D=0, DBR=$06 and M8/X8, the scheduler enters this routine on its own stack. In the isolated normal path the task writes $0058 values 0, 1, 2, 3, 4, 5, $FF on scheduler admissions 1, 63, 155, 247, 369, 489 and 521. This identifies the external status producer and locates the transitions inside the known 488 waits. Each admission is one pass through the scheduler gate. These counts do not specify video frames.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Task offset $20 | $0050 | 8 | State, wait, bank-zero entry, saved stack and initial stack. | `00:81A6`, `00:81AB`, `00:8140`, `00:8142`, `00:8145`, `00:8148` |
| Task offset $20 | $0058 | 1 | Published progression byte. 5 hides the actor. $FF releases the final actor hold. | `00:96F6`, `00:9747`, `00:976F`, `00:97AB`, `00:97DA`, `00:97EA`, `00:9829` |
| Task offset $20 | $0059 | 1 | Reused for 31 ramp steps and three flash repeats. | `00:9719`, `00:9742`, `00:994A`, `00:9979` |
| Task offset $20 | $005A | 2 | Final adjustment from $7FFF through zero with step -$0421. | `00:97F2`, `00:97FF`, `00:981D`, `00:9820` |
| Low WRAM | $1F72 | 1 | Independent decisions affecting both ramps and early task retirement. | `00:9732`, `00:9790`, `00:97AE`, `00:97DD` |
| Low WRAM | $0000 | 10 | Adjustment, old color, masked intermediate, channel mask and exclusive end. | `00:9893`, `00:98A0`, `00:98C8`, `00:98D1`, `00:98D4` |
| Low WRAM | $00A1 | 1 | Pending palette update. | `00:988B`, `00:98C4`, `00:9922` |
| Bank $7F | $A400 | 384 | Original snapshots of 128 and 64 words. | `00:9705`, `00:9711`, `00:9877`, `00:9883` |
| Bank $7F | $A600 | 384 | Intermediate snapshots used by the flash groups. | `00:983B`, `00:9847`, `00:985A`, `00:9866` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:81B5` | `A3 81` | `00` | `00:81A3` | `00:81B4` | Install 16-bit entry and initial status. |
| `00:971F` | `6E 81` | `00` | `00:816E` | `00:971E` | Wait A-low admissions. |
| `00:9730` | `93 98` | `00` | `00:9893` | `00:972F` | Add to a range. |
| `00:973E` | `93 98` | `00` | `00:9893` | `00:973D` | Add to a range. |
| `00:974B` | `48 99` | `00` | `00:9948` | `00:974A` | Flash three times. |
| `00:9755` | `6E 81` | `00` | `00:816E` | `00:9754` | Wait A-low admissions. |
| `00:9766` | `93 98` | `00` | `00:9893` | `00:9765` | Add to a range. |
| `00:9773` | `48 99` | `00` | `00:9948` | `00:9772` | Flash three times. |
| `00:977D` | `6E 81` | `00` | `00:816E` | `00:977C` | Wait A-low admissions. |
| `00:978E` | `93 98` | `00` | `00:9893` | `00:978D` | Add to a range. |
| `00:97A2` | `F1 98` | `00` | `00:98F1` | `00:97A1` | Subtract from a range. |
| `00:97B6` | `6E 81` | `00` | `00:816E` | `00:97B5` | Wait A-low admissions. |
| `00:97C0` | `6E 81` | `00` | `00:816E` | `00:97BF` | Wait A-low admissions. |
| `00:97D1` | `93 98` | `00` | `00:9893` | `00:97D0` | Add to a range. |
| `00:97E3` | `5A 81` | `00` | `00:815A` | `00:97E2` | Retire the task. |
| `00:97E8` | `6E 81` | `00` | `00:816E` | `00:97E7` | Wait A-low admissions. |
| `00:97F8` | `62 81` | `00` | `00:8162` | `00:97F7` | Wait one admission. |
| `00:97FB` | `6B 98` | `00` | `00:986B` | `00:97FA` | Restore initial colors. |
| `00:980C` | `93 98` | `00` | `00:9893` | `00:980B` | Add to a range. |
| `00:9815` | `93 98` | `00` | `00:9893` | `00:9814` | Add to a range. |
| `00:982D` | `5A 81` | `00` | `00:815A` | `00:982C` | Retire the task. |
| `00:98AA` | `C8 98` | `00` | `00:98C8` | `00:98A9` | Clamp addition. |
| `00:98B0` | `C8 98` | `00` | `00:98C8` | `00:98AF` | Clamp addition. |
| `00:98B6` | `C8 98` | `00` | `00:98C8` | `00:98B5` | Clamp addition. |
| `00:9908` | `26 99` | `00` | `00:9926` | `00:9907` | Clamp subtraction. |
| `00:990E` | `26 99` | `00` | `00:9926` | `00:990D` | Clamp subtraction. |
| `00:9914` | `26 99` | `00` | `00:9926` | `00:9913` | Clamp subtraction. |
| `00:994E` | `2F 98` | `00` | `00:982F` | `00:994D` | Save partial colors. |
| `00:9953` | `6E 81` | `00` | `00:816E` | `00:9952` | Wait A-low admissions. |
| `00:9964` | `93 98` | `00` | `00:9893` | `00:9963` | Add to a range. |
| `00:996D` | `93 98` | `00` | `00:9893` | `00:996C` | Add to a range. |
| `00:9974` | `6E 81` | `00` | `00:816E` | `00:9973` | Wait A-low admissions. |
| `00:9977` | `4E 98` | `00` | `00:984E` | `00:9976` | Restore partial colors. |
| `3F:E21C` | `AF 81 00` | encoded | `00:81AF` | `3F:E21B` | Post the task preserving D. |
| `3F:E228` | `93 E3` | `3F` | `3F:E393` | `3F:E227` | Common actor submission. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 3F:E214

Post a task from the current actor record.

```asm
; Source    M   X   Instruction       Interpretation
3F:E214   8   8   LDA #$96
3F:E216   8   8   XBA               ; XBA makes $96 the accumulator high byte. LDA in byte mode then produces B:A=$96F6.
3F:E217   8   8   LDA #$F6
3F:E219   8   8   LDX #$20          ; Task offset $20 means the slot beginning at $0050.
3F:E21B   8   8   JSL $0081AF       ; Select zero D while installing the 16-bit entry address.
3F:E21F   8   8   LDA #$02
3F:E221   8   8   STA $03           ; Wait for the status in subphase 2.
3F:E223   8   8   LDA #$01
3F:E225   8   8   STA $36           ; The very next eligible actor countdown can issue a periodic request.
3F:E227   8   8   JMP $E393
```

### 00:81AF

Scheduler installation wrapper.

```asm
; Source    M   X   Instruction       Interpretation
00:81AF   8   8   PHD
00:81B0   8   8   PEA $0000
00:81B3   8   8   PLD               ; Switch D from the actor to zero.
00:81B4   8   8   JSR $81A3
00:81B7   8   8   PLD               ; Restore the caller D after writing the task pointer and state.
00:81B8   8   8   RTL
```

### 00:81A3

Descriptor writes.

```asm
; Source    M   X   Instruction       Interpretation
00:81A3   8   8   PHP
00:81A4   8   8   REP #$20
00:81A6  16   8   STA $32,X         ; Store $96F6 in $0052..53 with X=$20.
00:81A8  16   8   LDA #$0101
00:81AB  16   8   STA $30,X         ; Initialize status and count to 1. PLP restores the caller widths.
00:81AD  16   8   PLP
```

### 00:813C

Dispatch when slot status equals one.

```asm
; Source    M   X   Instruction       Interpretation
00:813C   8   8   STX $A0
00:813E   8   8   LDA #$03
00:8140   8   8   STA $30,X         ; Mark running and install the initial stack pointer from $0056..57. The boot template supplies $01BF.
00:8142   8   8   LDA $37,X
00:8144   8   8   XBA
00:8145   8   8   LDA $36,X
00:8147   8   8   TCS
00:8148   8   8   JMP ($0032,X)     ; Read the bank-zero pointer at $0032+X. Here its value comes from code, not a fixed ROM pointer table.
```

### 00:96F6

Admission one and the original snapshots.

```asm
; Source    M   X   Instruction       Interpretation
00:96F6   8   8   STZ $0058         ; Set phase zero before the first snapshot.
00:96F9   8   8   REP #$30
00:96FB  16  16   PHB
00:96FC  16  16   LDX #$0300
00:96FF  16  16   LDY #$A400
00:9702  16  16   LDA #$00FF
00:9705  16  16   MVN $00,$7F       ; Save 256 bytes from $0300..03FF to $7F:A400.
00:9708  16  16   LDX #$0480
00:970B  16  16   LDY #$A500
00:970E  16  16   LDA #$007F
00:9711  16  16   MVN $00,$7F       ; Save another 128 from $0480..04FF to $7F:A500. The 128-byte middle span is excluded.
00:9714  16  16   PLB
00:9715  16  16   SEP #$30
00:9717   8   8   LDA #$1F
00:9719   8   8   STA $0059         ; Each ramp has 31 iterations.
00:971C   8   8   LDA #$02
00:971E   8   8   JSR $816E         ; Wait two admissions before each update, including the first.
```

### 00:9721

First ramp and status 1.

```asm
; Source    M   X   Instruction       Interpretation
00:9721   8   8   REP #$10
00:9723   8  16   LDX #$0400
00:9726   8  16   STX $0000         ; Add one to bits 10..14 of each word. Saturate each component separately.
00:9729   8  16   LDX #$0000
00:972C   8  16   LDY #$0100
00:972F   8  16   JSR $9893
00:9732   8  16   LDA $1F72
00:9735   8  16   BNE $00:9740      ; An alternate $1F72 skips the upper range here.
00:9737   8  16   LDX #$0180
00:973A   8  16   LDY #$0200
00:973D   8  16   JSR $9893
00:9740   8  16   SEP #$10
00:9742   8   8   DEC $0059
00:9745   8   8   BNE $00:971C
00:9747   8   8   INC $0058         ; At admission 63 increment before the first 30-admission flash group.
00:974A   8   8   JSR $9948         ; The helper uses $0059 independently. It restores both bands after each flash.
```

### 00:974D

Second ramp and status 2.

```asm
; Source    M   X   Instruction       Interpretation
00:974D   8   8   LDA #$1F
00:974F   8   8   STA $0059
00:9752   8   8   LDA #$02
00:9754   8   8   JSR $816E
00:9757   8   8   REP #$10
00:9759   8  16   LDX #$0020
00:975C   8  16   STX $0000         ; Only the first range changes. Increment bits 5..9 with saturation.
00:975F   8  16   LDX #$0000
00:9762   8  16   LDY #$0100
00:9765   8  16   JSR $9893
00:9768   8  16   SEP #$10
00:976A   8   8   DEC $0059
00:976D   8   8   BNE $00:9752
00:976F   8   8   INC $0058         ; At admission 155 increment before the second group of three flashes.
00:9772   8   8   JSR $9948
```

### 00:9775

Third ramp and status 3.

```asm
; Source    M   X   Instruction       Interpretation
00:9775   8   8   LDA #$1F
00:9777   8   8   STA $0059
00:977A   8   8   LDA #$02
00:977C   8   8   JSR $816E
00:977F   8   8   REP #$10
00:9781   8  16   LDX #$0001
00:9784   8  16   STX $0000         ; Increment bits 0..4 in $0300..03FF.
00:9787   8  16   LDX #$0000
00:978A   8  16   LDY #$0100
00:978D   8  16   JSR $9893
00:9790   8  16   LDA $1F72
00:9793   8  16   BNE $00:97A4
00:9795   8  16   LDX #$0421        ; If $1F72 is zero, subtract one from every component in $0480..04FF.
00:9798   8  16   STX $0000
00:979B   8  16   LDX #$0180
00:979E   8  16   LDY #$0200
00:97A1   8  16   JSR $98F1
00:97A4   8  16   SEP #$10
00:97A6   8   8   DEC $0059
00:97A9   8   8   BNE $00:977A
00:97AB   8   8   INC $0058         ; Admission 247. The first range is white. The upper range reaches zero on the ordinary path.
```

### 00:97AE

Fourth ramp and status 4.

```asm
; Source    M   X   Instruction       Interpretation
00:97AE   8   8   LDA $1F72
00:97B1   8   8   BNE $00:97DA      ; A nonzero gate immediately skips to the second increment, giving both 3 and 4 during admission 247.
00:97B3   8   8   LDA #$3C
00:97B5   8   8   JSR $816E         ; Ordinary path waits 60 more admissions.
00:97B8   8   8   LDA #$1F
00:97BA   8   8   STA $0059
00:97BD   8   8   LDA #$02
00:97BF   8   8   JSR $816E
00:97C2   8   8   REP #$10
00:97C4   8  16   LDX #$0421
00:97C7   8  16   STX $0000         ; Add one to all three components of the second range every two admissions.
00:97CA   8  16   LDX #$0180
00:97CD   8  16   LDY #$0200
00:97D0   8  16   JSR $9893
00:97D3   8  16   SEP #$10
00:97D5   8   8   DEC $0059
00:97D8   8   8   BNE $00:97BD
00:97DA   8   8   INC $0058         ; Admission 369 normally. The earlier nonzero gate can rejoin here.
00:97DD   8   8   LDA $1F72
00:97E0   8   8   BEQ $00:97E5
00:97E2   8   8   JMP $815A         ; If $1F72 is still nonzero, retire without producing 5 or $FF.
```

### 00:97E5

Ordinary status 5 followed by the restoration loop.

```asm
; Source    M   X   Instruction       Interpretation
00:97E5   8   8   LDA #$78
00:97E7   8   8   JSR $816E         ; Hold another 120 admissions.
00:97EA   8   8   INC $0058         ; Publish 5 at admission 489. The actor observes the hide stage after this write.
00:97ED   8   8   REP #$20
00:97EF  16   8   LDA #$7FFF
00:97F2  16   8   STA $005A         ; Initial adjustment $7FFF, or +31 per component.
00:97F5  16   8   SEP #$20
00:97F7   8   8   JSR $8162         ; A one-admission yield precedes each of the 32 restoration steps.
00:97FA   8   8   JSR $986B         ; Reload both original ranges each time. Adjustments do not accumulate across visits.
00:97FD   8   8   REP #$10
00:97FF   8  16   LDX $005A
00:9802   8  16   STX $0000
00:9805   8  16   LDX #$0000
00:9808   8  16   LDY #$0100
00:980B   8  16   JSR $9893
00:980E   8  16   LDX #$0180
00:9811   8  16   LDY #$0200
00:9814   8  16   JSR $9893
00:9817   8  16   REP #$20
00:9819  16  16   LDA $005A
00:981C  16  16   SEC
00:981D  16  16   SBC #$0421        ; Subtract $0421 from the adjustment. The last applied value is zero.
00:9820  16  16   STA $005A
00:9823  16  16   SEP #$30
00:9825   8   8   BPL $00:97F7      ; SEP preserves the negative result. The 32nd subtraction leaves $FBDF.
00:9827   8   8   LDA #$FF
00:9829   8   8   STA $0058         ; Publish $FF at admission 521. M8/X8, D=0, restored DBR, A low=$FF and N set.
00:982C   8   8   JMP $815A         ; Clear the slot status through $815A. This task never returns to the actor by RTS.
```

### 00:9948

Flash group.

```asm
; Source    M   X   Instruction       Interpretation
00:9948   8   8   LDA #$03
00:994A   8   8   STA $0059         ; Three repetitions per group.
00:994D   8   8   JSR $982F         ; Save the current partially adjusted words, separately from the original snapshot.
00:9950   8   8   LDA #$08
00:9952   8   8   JSR $816E         ; Wait eight before forcing white.
00:9955   8   8   REP #$10
00:9957   8  16   LDX #$7FFF
00:995A   8  16   STX $0000
00:995D   8  16   LDX #$0000
00:9960   8  16   LDY #$0100
00:9963   8  16   JSR $9893         ; Add 31 to each channel in the first range and then the second.
00:9966   8  16   LDX #$0180
00:9969   8  16   LDY #$0200
00:996C   8  16   JSR $9893
00:996F   8  16   SEP #$10
00:9971   8   8   LDA #$02
00:9973   8   8   JSR $816E         ; Wait two before restoring the saved colors.
00:9976   8   8   JSR $984E
00:9979   8   8   DEC $0059
00:997C   8   8   BNE $00:9950      ; No status increment here. The new phase was already visible throughout all 30 waits.
00:997E   8   8   RTS
```

### 00:982F

Save both partial ranges.

```asm
; Source    M   X   Instruction       Interpretation
00:982F   8   8   REP #$30
00:9831  16  16   PHB
00:9832  16  16   LDX #$0300
00:9835  16  16   LDY #$A600
00:9838  16  16   LDA #$00FF
00:983B  16  16   MVN $00,$7F       ; Save 256 bytes at $7F:A600.
00:983E  16  16   LDX #$0480
00:9841  16  16   LDY #$A700
00:9844  16  16   LDA #$007F
00:9847  16  16   MVN $00,$7F       ; Save 128 bytes at $7F:A700.
00:984A  16  16   PLB
00:984B  16  16   SEP #$30
00:984D   8   8   RTS
```

### 00:984E

Restore the partial ranges.

```asm
; Source    M   X   Instruction       Interpretation
00:984E   8   8   REP #$30
00:9850  16  16   PHB
00:9851  16  16   LDX #$A600
00:9854  16  16   LDY #$0300
00:9857  16  16   LDA #$00FF
00:985A  16  16   MVN $7F,$00       ; Restore the first band.
00:985D  16  16   LDX #$A700
00:9860  16  16   LDY #$0480
00:9863  16  16   LDA #$007F
00:9866  16  16   MVN $7F,$00       ; Restore the second band before joining the status publication.
00:9869  16  16   BRA $00:9886
```

### 00:986B

Restore the originals.

```asm
; Source    M   X   Instruction       Interpretation
00:986B   8   8   REP #$30
00:986D  16  16   PHB
00:986E  16  16   LDX #$A400
00:9871  16  16   LDY #$0300
00:9874  16  16   LDA #$00FF
00:9877  16  16   MVN $7F,$00       ; Read from the initial snapshot, separated from the flash copy.
00:987A  16  16   LDX #$A500
00:987D  16  16   LDY #$0480
00:9880  16  16   LDA #$007F
00:9883  16  16   MVN $7F,$00       ; The second restore ends at $04FF.
00:9886  16  16   PLB
00:9887  16  16   SEP #$30
00:9889   8   8   LDA #$01
00:988B   8   8   STA $00A1         ; Set the palette update request.
00:988E   8   8   RTS
```

### 00:9893

Component addition over a nonempty half-open interval.

```asm
; Source    M   X   Instruction       Interpretation
00:9893   8  16   STY $0008         ; M8/X16. X and Y are byte offsets from $0300. The end is exclusive.
00:9896   8  16   PHD
00:9897   8  16   REP #$20
00:9899  16  16   LDA #$0000
00:989C  16  16   TCD
00:989D  16  16   LDA $0300,X       ; Read one little-endian word and rebuild it without bit 15.
00:98A0  16  16   STA $0002
00:98A3  16  16   STZ $0300,X
00:98A6  16  16   LDA #$001F
00:98A9  16  16   JSR $98C8         ; Low field, then middle and high fields.
00:98AC  16  16   LDA #$03E0
00:98AF  16  16   JSR $98C8
00:98B2  16  16   LDA #$7C00
00:98B5  16  16   JSR $98C8
00:98B8  16  16   INX
00:98B9  16  16   INX
00:98BA  16  16   CPX $0008         ; Advance by two bytes. A mismatched parity could miss the endpoint.
00:98BD  16  16   BNE $00:989D
00:98BF  16  16   SEP #$20
00:98C1   8  16   PLD
00:98C2   8  16   LDA #$01
00:98C4   8  16   STA $00A1         ; Restore the input D and request publication. A low=1 and X=Y.
00:98C7   8  16   RTS
```

### 00:98C8

Saturating addition of one positioned field.

```asm
; Source    M   X   Instruction       Interpretation
00:98C8  16  16   STA $0006
00:98CB  16  16   LDA $0002
00:98CE  16  16   AND $0006         ; Restrict the saved input to the current channel.
00:98D1  16  16   STA $0004
00:98D4  16  16   LDA $0000
00:98D7  16  16   AND $0006         ; Apply the same mask to the adjustment.
00:98DA  16  16   CLC
00:98DB  16  16   ADC $0004
00:98DE  16  16   CMP $0006         ; Use unsigned comparison with the field maximum. This also handles results with bit 15 set.
00:98E1  16  16   BCC $00:98E6
00:98E3  16  16   LDA $0006
00:98E6  16  16   ORA $0300,X       ; Merge the clamped result.
00:98E9  16  16   STA $0300,X
00:98EC  16  16   RTS
```

### 00:98F1

Component subtraction.

```asm
; Source    M   X   Instruction       Interpretation
00:98F1   8  16   STY $0008
00:98F4   8  16   PHD
00:98F5   8  16   REP #$20
00:98F7  16  16   LDA #$0000
00:98FA  16  16   TCD
00:98FB  16  16   LDA $0300,X       ; Use the same byte ranges and channel masks.
00:98FE  16  16   STA $0002
00:9901  16  16   STZ $0300,X
00:9904  16  16   LDA #$001F
00:9907  16  16   JSR $9926
00:990A  16  16   LDA #$03E0
00:990D  16  16   JSR $9926
00:9910  16  16   LDA #$7C00
00:9913  16  16   JSR $9926
00:9916  16  16   INX               ; Two-byte stride.
00:9917  16  16   INX
00:9918  16  16   CPX $0008
00:991B  16  16   BNE $00:98FB
00:991D  16  16   SEP #$20
00:991F   8  16   PLD
00:9920   8  16   LDA #$01
00:9922   8  16   STA $00A1         ; Always request publication.
00:9925   8  16   RTS
```

### 00:9926

Clamp a channel subtraction at zero.

```asm
; Source    M   X   Instruction       Interpretation
00:9926  16  16   STA $0006
00:9929  16  16   LDA $0000
00:992C  16  16   AND $0006
00:992F  16  16   STA $0004
00:9932  16  16   LDA $0002
00:9935  16  16   AND $0006
00:9938  16  16   SEC
00:9939  16  16   SBC $0004         ; Subtract the masked adjustment in position.
00:993C  16  16   BPL $00:9941      ; A negative result is below the allowed minimum.
00:993E  16  16   LDA #$0000
00:9941  16  16   ORA $0300,X       ; Merge into the reconstructed word.
00:9944  16  16   STA $0300,X
00:9947  16  16   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-boss-victory.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/enemies/native/review/X3-Hotareeca.md`
- `XSharp.Enemies.X3/Enemies/Functional/X3RoomDefeat.cs`
- `XSharp.Enemies.X3/Enemies/Functional/HellCrusher.cs`
- `XSharp.Enemies.X3/Enemies/Functional/Hotareeca.cs`

## Open questions

- Regression. test_x3_banks3c_3f.py executes the posting wrapper, scheduler, stack round trips and palette kernels on synthetic words. The only repeated stimulus is an available gate on the $00:8103 read. Other task slots remain inactive. Both $1F72 choices run to task retirement. A steady nonzero $1F72 path publishes no completion here. Check which code owns this flag in the actual encounter and whether another task replaces the result.
- XSharp. X3RoomDefeat.Advance uses the correct 488 total waits, but assigns each flash to the earlier burst phase. Here status 1 begins after 62 waits and status 2 after 154. The managed thresholds are 92 and 184. The resulting periodic request difference is isolated in the $3F:E34A review. No color data is written to the repository and no rendered comparison is claimed.
