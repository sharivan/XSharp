# X3 — Ride Armor dismount gate and same-visit Frog shot priority

$03:A25C (headerless file offset $01A25C). The bank-$03 JSR sees D=$0CC8 and byte registers. On return Z is clear exactly for held Up and a newly pressed Jump. When Up is absent A remains +$37, otherwise A is +$3B. Each immediate BIT sets only Z, so N is the sign of that last loaded byte. C, V, B, X, Y, D and DBR are unchanged. Twelve local JSR sequences test Z immediately. They queue action $16 with step zero on success and leave the release itself to the next action dispatch. In the swimming branch a fresh Shot can allocate projectiles before the chord is tested. XSharp currently checks the chord before firing there.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0A0E | 2 | Held controls in the player record, as mapped by $00:E49E. | `03:93EF` |
| Low WRAM | $0A12 | 2 | Rising edges in the same mapping. | `03:93F4` |
| Vehicle D=$0CC8 | +$36 | 2 | Held word. Bit $0800 is Up. | `03:93F2`, `03:A25C`, `03:A25E` |
| Vehicle D=$0CC8 | +$3A | 2 | Edge word. $4000 requests a shot and $8000 requests a jump. | `03:93F7`, `03:986D`, `03:986F`, `03:A262`, `03:A264` |
| Vehicle D=$0CC8 | +$02 | 2 | Action and step as distinct bytes. The predicate writes neither one by itself. | `03:94EA`, `03:A272`, `03:A274`, `03:9D03`, `03:9D07` |
| Vehicle D=$0CC8 | +$0B | 1 | Bit 6 indicates occupancy. Bit 1 affects motion and bit 0 can take an earlier release path. | `03:94C2`, `03:94C4`, `03:9D18`, `03:9D2E`, `03:A24E` |
| Vehicle D=$0CC8 | +$4C | 1 | Bit 6 of this separate field selects the swimming branch that skips the volley. | `03:9860` |
| Player D=$09D8 | +$1A | 4 | Horizontal and upward speed words set during release. | `03:A221`, `03:A227` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:96AE` | `5C A2` | `03` | `03:A25C` | `03:96AD` | Test Up and a Jump edge before the grounded test. |
| `03:96B5` | `72 A2` | `03` | `03:A272` | `03:96B4` | Set the new action and return through the caller’s existing stack frame. |
| `03:9712` | `5C A2` | `03` | `03:A25C` | `03:9711` | Test Up and a Jump edge before the grounded test. |
| `03:9719` | `72 A2` | `03` | `03:A272` | `03:9718` | Set the new action and return through the caller’s existing stack frame. |
| `03:9783` | `5C A2` | `03` | `03:A25C` | `03:9782` | Test Up and a Jump edge before the grounded test. |
| `03:978A` | `72 A2` | `03` | `03:A272` | `03:9789` | Set the new action and return through the caller’s existing stack frame. |
| `03:987C` | `5C A2` | `03` | `03:A25C` | `03:987B` | Test Up and a Jump edge before swimming motion after the volley check. |
| `03:9883` | `72 A2` | `03` | `03:A272` | `03:9882` | Set the new action and return through the caller’s existing stack frame. |
| `03:996D` | `5C A2` | `03` | `03:A25C` | `03:996C` | Test Up and a Jump edge before the +$0B bit 1 test. |
| `03:9974` | `72 A2` | `03` | `03:A272` | `03:9973` | Set the new action and return through the caller’s existing stack frame. |
| `03:9A1C` | `5C A2` | `03` | `03:A25C` | `03:9A1B` | Test Up and a Jump edge before the +$0B bit 1 test. |
| `03:9A23` | `72 A2` | `03` | `03:A272` | `03:9A22` | Set the new action and return through the caller’s existing stack frame. |
| `03:9A95` | `5C A2` | `03` | `03:A25C` | `03:9A94` | Test Up and a Jump edge before the animation marker. |
| `03:9A9C` | `72 A2` | `03` | `03:A272` | `03:9A9B` | Set the new action and return through the caller’s existing stack frame. |
| `03:9B77` | `5C A2` | `03` | `03:A25C` | `03:9B76` | Test Up and a Jump edge before the +$0B bit 1 test. |
| `03:9B7E` | `72 A2` | `03` | `03:A272` | `03:9B7D` | Set the new action and return through the caller’s existing stack frame. |
| `03:9BEC` | `5C A2` | `03` | `03:A25C` | `03:9BEB` | Test Up and a Jump edge before the +$0B bit 1 test. |
| `03:9BF3` | `72 A2` | `03` | `03:A272` | `03:9BF2` | Set the new action and return through the caller’s existing stack frame. |
| `03:9DBA` | `5C A2` | `03` | `03:A25C` | `03:9DB9` | Test Up and a Jump edge before the grounded test. |
| `03:9DC1` | `72 A2` | `03` | `03:A272` | `03:9DC0` | Set the new action and return through the caller’s existing stack frame. |
| `03:9E7D` | `5C A2` | `03` | `03:A25C` | `03:9E7C` | Test Up and a Jump edge before the +$0B bit 1 test after the optional command. |
| `03:9E84` | `72 A2` | `03` | `03:A272` | `03:9E83` | Set the new action and return through the caller’s existing stack frame. |
| `03:9F14` | `5C A2` | `03` | `03:A25C` | `03:9F13` | Test Up and a Jump edge before the +$0B bit 1 test. |
| `03:9F1B` | `72 A2` | `03` | `03:A272` | `03:9F1A` | Set the new action and return through the caller’s existing stack frame. |
| `00:DA71` | `75 DA` | `00` | `00:DA75` | `00:DA48` | Type zero uses the vehicle bridge. |
| `00:DA76` | `ED 93 03` | encoded | `03:93ED` | `00:DA75` | Vehicle body, including input copies. |
| `03:9417` | `6F 94` | `03` | `03:946F` | `03:9405` | Mode $02 reaches the active controller. |
| `03:952C` | `03 9D` | `03` | `03:9D03` | `03:94EA` | The dismount action. |
| `03:9530` | `48 9E` | `03` | `03:9E48` | `03:94EA` | Second assigned branch. |
| `03:953A` | `15 98` | `03` | `03:9815` | `03:94EA` | Swimming branch. |
| `03:981C` | `60 98` | `03` | `03:9860` | `03:9817` | Step two of swimming. |
| `03:9E4F` | `6F 9E` | `03` | `03:9E6F` | `03:9E4A` | Step two of action $1A. |
| `03:9874` | `F7 A2` | `03` | `03:A2F7` | `03:9873` | The single live-count check described in the Frog volley review. |
| `03:9879` | `01 A3` | `03` | `03:A301` | `03:9878` | Existing pair launcher. Each reservation can fail independently. |
| `03:9D41` | `E3 A1` | `03` | `03:A1E3` | `03:9D40` | Pilot release, deferred until action $16 runs. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:A25C

Read-only, short-circuit predicate. It never writes the vehicle or changes its input history.

```asm
; Source    M   X   Instruction       Interpretation
03:A25C   8   8   LDA $37           ; Read the mapped held high byte.
03:A25E   8   8   BIT #$08          ; Up is bit 3. Immediate BIT changes only Z.
03:A260   8   8   BEQ $03:A266      ; Skip the edge load when Up is clear. N can still be set.
03:A262   8   8   LDA $3B           ; Read the high byte of mapped rising edges.
03:A264   8   8   BIT #$80          ; Jump is bit 7. On this path N and Z are complements.
03:A266   8   8   RTS               ; Return in bank $03. Z=0 requests dismount.
```

### 00:DA3B

The scheduler installs the fixed record before dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:DA3B   8   8   LDA $0CC8
00:DA3E   8   8   BEQ $00:DA4D      ; Empty records bypass the vehicle dispatch.
00:DA40   8   8   PEA $0CC8
00:DA43   8   8   PLD               ; D=$0CC8 for the body. This is neither the pilot nor an attachment.
00:DA44   8   8   LDA $0A
00:DA46   8   8   ASL A
00:DA47   8   8   TAX
00:DA48   8   8   JSR ($DA71,X)     ; A type-zero vehicle selects the first bridge.
00:DA4B   8   8   SEP #$30
00:DA4D   8   8   RTS
```

### 00:DA75

Bridge into bank $03.

```asm
; Source    M   X   Instruction       Interpretation
00:DA75   8   8   JSL $0393ED       ; Keep D and change the program bank through JSL.
00:DA79   8   8   RTS
```

### 03:93ED

Copy the player control words through the ordinary DBR=$06 WRAM mirror before the outer dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:93ED   8   8   REP #$20
03:93EF  16   8   LDA $0A0E         ; Read the mapped held word from player $09D8+$36.
03:93F2  16   8   STA $36           ; Its high byte is now $0CFF.
03:93F4  16   8   LDA $0A12         ; Read mapped rising edges from player +$3A.
03:93F7  16   8   STA $3A           ; The high byte is now $0D03.
03:93F9  16   8   LDA $05
03:93FB  16   8   STA $22
03:93FD  16   8   LDA $08
03:93FF  16   8   STA $24
03:9401  16   8   SEP #$20          ; The action handlers operate on bytes again.
03:9403   8   8   LDX $01
03:9405   8   8   JSR ($9415,X)     ; Mode $02 selects the active controller.
```

### 03:94C2

The active controller has a second way to reach $16 before its action table.

```asm
; Source    M   X   Instruction       Interpretation
03:94C2   8   8   LDA $0B
03:94C4   8   8   AND #$41          ; Check bits 6 and 0 of +$0B.
03:94C6   8   8   CMP #$41
03:94C8   8   8   BNE $03:94D3      ; Only the simultaneous pair takes this earlier request.
03:94CA   8   8   LDA #$01
03:94CC   8   8   TRB $0B
03:94CE   8   8   LDA #$16
03:94D0   8   8   JSR $A272         ; This separate call can change action before the index load below.
03:94D3   8   8   JSR $A3B2
03:94D6   8   8   JSR $A419
03:94D9   8   8   JSR $A74D
03:94DC   8   8   LDA $3E
03:94DE   8   8   BNE $03:9510      ; A nonzero gate bypasses the action dispatch.
03:94E0   8   8   JSR $A7BF
03:94E3   8   8   BCC $03:94E8
03:94E5   8   8   JSR $A7D9
03:94E8   8   8   LDX $02
03:94EA   8   8   JSR ($9516,X)     ; Index the word table with the current action byte.
03:94ED   8   8   JSR $A554         ; Control returns here after the selected body, with no second table read here.
```

### 03:9815

Action $24 indexes the Frog swimming branch.

```asm
; Source    M   X   Instruction       Interpretation
03:9815   8   8   LDX $03           ; Byte offsets zero and two address the setup and recurring bodies.
03:9817   8   8   JMP ($981A,X)
```

### 03:9860

Swimming can bypass the shot check.

```asm
; Source    M   X   Instruction       Interpretation
03:9860   8   8   BIT $4C           ; Memory BIT reads bit 6 into V. This differs from the two immediate BITs at $A25C.
03:9862   8   8   BVC $03:986D      ; If clear, check Shot first.
03:9864   8   8   JSR $9B4B
03:9867   8   8   JSL $04B94A
03:986B   8   8   BRA $03:987B      ; A set flag rejoins at the dismount predicate.
```

### 03:986D

Shot handling precedes the dismount predicate.

```asm
; Source    M   X   Instruction       Interpretation
03:986D   8   8   LDA $3B           ; Read the same high edge byte later used for Jump.
03:986F   8   8   BIT #$40          ; Test the independent Shot bit.
03:9871   8   8   BEQ $03:987B      ; No edge skips allocation.
03:9873   8   8   JSR $A2F7         ; Test the live count once for the whole pair.
03:9876   8   8   BCS $03:987B      ; Carry set bypasses the launcher but still tests dismount.
03:9878   8   8   JSR $A301         ; On return from the launcher, fall through directly to $987B.
```

### 03:9E48

Action $1A has a different substep table.

```asm
; Source    M   X   Instruction       Interpretation
03:9E48   8   8   LDX $03           ; Use the same D, with +$03 as the selector.
03:9E4A   8   8   JMP ($9E4D,X)
```

### 03:9E6F

An optional command precedes the second assigned call.

```asm
; Source    M   X   Instruction       Interpretation
03:9E6F   8   8   LDA $09CC
03:9E72   8   8   AND #$0F          ; Use low four bits of $09CC.
03:9E74   8   8   BNE $03:9E7C      ; The nonzero path bypasses the command only.
03:9E76   8   8   LDA #$35
03:9E78   8   8   JSL $01802B       ; The zero path rejoins at $9E7C.
```

### 03:96AD

A missing chord continues with the grounded test.

```asm
; Source    M   X   Instruction       Interpretation
03:96AD   8   8   JSR $A25C
03:96B0   8   8   BEQ $03:96B7      ; Z set skips the action write and resumes at $03:96B7.
03:96B2   8   8   LDA #$16
03:96B4   8   8   JMP $A272         ; On Z clear, tail-call the common action setter with A=$16.
```

### 03:9711

A missing chord continues with the grounded test.

```asm
; Source    M   X   Instruction       Interpretation
03:9711   8   8   JSR $A25C
03:9714   8   8   BEQ $03:971B      ; Z set skips the action write and resumes at $03:971B.
03:9716   8   8   LDA #$16
03:9718   8   8   JMP $A272         ; On Z clear, tail-call the common action setter with A=$16.
```

### 03:9782

A missing chord continues with the grounded test.

```asm
; Source    M   X   Instruction       Interpretation
03:9782   8   8   JSR $A25C
03:9785   8   8   BEQ $03:978C      ; Z set skips the action write and resumes at $03:978C.
03:9787   8   8   LDA #$16
03:9789   8   8   JMP $A272         ; On Z clear, tail-call the common action setter with A=$16.
```

### 03:987B

A missing chord continues with swimming motion after the volley check.

```asm
; Source    M   X   Instruction       Interpretation
03:987B   8   8   JSR $A25C
03:987E   8   8   BEQ $03:9885      ; Z set skips the action write and resumes at $03:9885.
03:9880   8   8   LDA #$16
03:9882   8   8   JMP $A272         ; On Z clear, tail-call the common action setter with A=$16.
```

### 03:996C

A missing chord continues with the +$0B bit 1 test.

```asm
; Source    M   X   Instruction       Interpretation
03:996C   8   8   JSR $A25C
03:996F   8   8   BEQ $03:9976      ; Z set skips the action write and resumes at $03:9976.
03:9971   8   8   LDA #$16
03:9973   8   8   JMP $A272         ; On Z clear, tail-call the common action setter with A=$16.
```

### 03:9A1B

A missing chord continues with the +$0B bit 1 test.

```asm
; Source    M   X   Instruction       Interpretation
03:9A1B   8   8   JSR $A25C
03:9A1E   8   8   BEQ $03:9A25      ; Z set skips the action write and resumes at $03:9A25.
03:9A20   8   8   LDA #$16
03:9A22   8   8   JMP $A272         ; On Z clear, tail-call the common action setter with A=$16.
```

### 03:9A94

A missing chord continues with the animation marker.

```asm
; Source    M   X   Instruction       Interpretation
03:9A94   8   8   JSR $A25C
03:9A97   8   8   BEQ $03:9A9E      ; Z set skips the action write and resumes at $03:9A9E.
03:9A99   8   8   LDA #$16
03:9A9B   8   8   JMP $A272         ; On Z clear, tail-call the common action setter with A=$16.
```

### 03:9B76

A missing chord continues with the +$0B bit 1 test.

```asm
; Source    M   X   Instruction       Interpretation
03:9B76   8   8   JSR $A25C
03:9B79   8   8   BEQ $03:9B80      ; Z set skips the action write and resumes at $03:9B80.
03:9B7B   8   8   LDA #$16
03:9B7D   8   8   JMP $A272         ; On Z clear, tail-call the common action setter with A=$16.
```

### 03:9BEB

A missing chord continues with the +$0B bit 1 test.

```asm
; Source    M   X   Instruction       Interpretation
03:9BEB   8   8   JSR $A25C
03:9BEE   8   8   BEQ $03:9BF5      ; Z set skips the action write and resumes at $03:9BF5.
03:9BF0   8   8   LDA #$16
03:9BF2   8   8   JMP $A272         ; On Z clear, tail-call the common action setter with A=$16.
```

### 03:9DB9

A missing chord continues with the grounded test.

```asm
; Source    M   X   Instruction       Interpretation
03:9DB9   8   8   JSR $A25C
03:9DBC   8   8   BEQ $03:9DC3      ; Z set skips the action write and resumes at $03:9DC3.
03:9DBE   8   8   LDA #$16
03:9DC0   8   8   JMP $A272         ; On Z clear, tail-call the common action setter with A=$16.
```

### 03:9E7C

A missing chord continues with the +$0B bit 1 test after the optional command.

```asm
; Source    M   X   Instruction       Interpretation
03:9E7C   8   8   JSR $A25C
03:9E7F   8   8   BEQ $03:9E86      ; Z set skips the action write and resumes at $03:9E86.
03:9E81   8   8   LDA #$16
03:9E83   8   8   JMP $A272         ; On Z clear, tail-call the common action setter with A=$16.
```

### 03:9F13

A missing chord continues with the +$0B bit 1 test.

```asm
; Source    M   X   Instruction       Interpretation
03:9F13   8   8   JSR $A25C
03:9F16   8   8   BEQ $03:9F1D      ; Z set skips the action write and resumes at $03:9F1D.
03:9F18   8   8   LDA #$16
03:9F1A   8   8   JMP $A272         ; On Z clear, tail-call the common action setter with A=$16.
```

### 03:A272

No dispatch occurs in this setter.

```asm
; Source    M   X   Instruction       Interpretation
03:A272   8   8   STA $02           ; Write the new action at $0CCA.
03:A274   8   8   STZ $03           ; Clear the step at $0CCB.
03:A276   8   8   RTS               ; RTS with N and Z from the caller’s LDA #$16 on the chord path.
```

### 03:9D03

The first visit to action $16 checks the pilot before releasing it.

```asm
; Source    M   X   Instruction       Interpretation
03:9D03   8   8   LDX $03
03:9D05   8   8   BNE $03:9D56      ; A nonzero step skips one-time setup.
03:9D07   8   8   INC $03           ; Advance to step one.
03:9D09   8   8   INC $30
03:9D0B   8   8   REP #$20
03:9D0D  16   8   STZ $41
03:9D0F  16   8   STZ $43
03:9D11  16   8   LDA #$0040
03:9D14  16   8   STA $45
03:9D16  16   8   SEP #$20
03:9D18   8   8   LDA $0B
03:9D1A   8   8   BIT #$02
03:9D1C   8   8   BNE $03:9D2E      ; Bit 1 skips initial motion changes.
03:9D1E   8   8   REP #$20
03:9D20  16   8   STZ $1A
03:9D22  16   8   LDA #$01DC
03:9D25  16   8   STA $1C
03:9D27  16   8   SEP #$20
03:9D29   8   8   STZ $1F
03:9D2B   8   8   JSR $A7B2
03:9D2E   8   8   BIT $0B           ; Memory BIT exposes pilot bit 6 as V.
03:9D30   8   8   BVC $03:9D43      ; With no pilot, bypass the player writes.
03:9D32   8   8   LDA $0B
03:9D34   8   8   BIT #$02
03:9D36   8   8   BNE $03:9D40
03:9D38   8   8   REP #$20
03:9D3A  16   8   STZ $1C           ; The occupied ordinary path also stops the vehicle.
03:9D3C  16   8   STZ $1E
03:9D3E  16   8   SEP #$20
03:9D40   8   8   JSR $A1E3         ; Release the pilot with the existing record still active.
03:9D43   8   8   LDA $2B
03:9D45   8   8   ORA $2C
03:9D47   8   8   BIT #$04          ; Test ground after the release.
03:9D49   8   8   BNE $03:9D50
03:9D4B   8   8   LDA #$18
03:9D4D   8   8   JMP $A272         ; Airborne exit selects $18 via the same setter.
```

### 03:9D50

Grounded release and later visits.

```asm
; Source    M   X   Instruction       Interpretation
03:9D50   8   8   LDA #$0A
03:9D52   8   8   JSL $04B967       ; Start script $0A on the grounded entry.
03:9D56   8   8   LDA $2B
03:9D58   8   8   ORA $2C
03:9D5A   8   8   BIT #$04
03:9D5C   8   8   BEQ $03:9D62
03:9D5E   8   8   STZ $1C
03:9D60   8   8   STZ $1D
03:9D62   8   8   LDA $0F           ; The terminal animation bit clears action and step.
03:9D64   8   8   BPL $03:9D6A
03:9D66   8   8   STZ $02
03:9D68   8   8   STZ $03
03:9D6A   8   8   LDA $0B
03:9D6C   8   8   BIT #$02
03:9D6E   8   8   BNE $03:9D74      ; Bit 1 can skip movement.
03:9D70   8   8   JSL $02D6F8
03:9D74   8   8   JSL $04B94A       ; Advance the animation before returning.
03:9D78   8   8   RTS
```

### 03:A1E3

Release writes target the player record independently of the vehicle input copies.

```asm
; Source    M   X   Instruction       Interpretation
03:A1E3   8   8   LDA #$86
03:A1E5   8   8   STA $0A7B         ; Set a player-side byte at $0A7B.
03:A1E8   8   8   LDA #$80
03:A1EA   8   8   TRB $0A7D
03:A1ED   8   8   STZ $0A08
03:A1F0   8   8   STZ $0A3C
03:A1F3   8   8   STZ $0A54
03:A1F6   8   8   LDA #$01
03:A1F8   8   8   STA $09E6
03:A1FB   8   8   LDA #$5D
03:A1FD   8   8   STA $0AF8
03:A200   8   8   STA $0B18
03:A203   8   8   STA $0B38
03:A206   8   8   STZ $0AE9
03:A209   8   8   STZ $0B09
03:A20C   8   8   STZ $0B29
03:A20F   8   8   REP #$30
03:A211  16  16   LDA #$0178
03:A214  16  16   LDX $34
03:A216  16  16   CPX #$0130
03:A219  16  16   BEQ $03:A21E      ; Select the player value for the $0130 vehicle condition.
03:A21B  16  16   LDA #$0375
03:A21E  16  16   STA $0A34
03:A221  16  16   STZ $09F2         ; Clear player horizontal speed.
03:A224  16  16   LDA #$0553
03:A227  16  16   STA $09F4         ; Set player upward speed to $0553 in 8.8 units.
03:A22A  16  16   LDA #$B404
03:A22D  16  16   STA $09F8
03:A230  16  16   LDA #$CE45
03:A233  16  16   STA $0A09
03:A236  16  16   SEP #$30
03:A238   8   8   LDX #$00
03:A23A   8   8   LDA $1FD1
03:A23D   8   8   BIT #$01
03:A23F   8   8   BEQ $03:A243
03:A241   8   8   LDX #$18
03:A243   8   8   STX $09EE
03:A246   8   8   STZ $09F7
03:A249   8   8   LDA #$40
03:A24B   8   8   STA $09F6
03:A24E   8   8   TRB $0B           ; Clear the occupied bit on the vehicle.
03:A250   8   8   STZ $1F22
03:A253   8   8   LDY #$5A
03:A255   8   8   JSL $00872F       ; Request the transfer with Y=$5A.
03:A259   8   8   SEP #$30
03:A25B   8   8   RTS               ; Return to the action body.
```

## Sources

- `docs/parity/native-code/x3/x3-pool-f7a8-24.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-19.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-00e49e.md`
- `docs/parity/native-code/x3/x3-actor-hangerter.md`
- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.cs`
- `XSharp.Tests/X3RideArmorSlotTests.cs`

## Open questions

- Regression for X3. At $03:9860 use model three, +$4C=$01, held high byte $C8, edge high byte $C0, +$4D=5 and two free weapon records. The launcher emits two ID $24 shots, increments the count to seven, then the setter queues $16 and clears +$03. Starting at six blocks the shots while retaining the dismount. With no Jump edge the helper returns Z set even if Up remains held.
- ChimeraRideArmor.UpdateVehicle returns from its Up and Jump check before the swimming FirePair branch. Compare a piloted, unflooded Frog already swimming with no busy shot or recoil, and guard against a fresh dash. Preserve the order of weapon creation, the queued action and the subsequent pilot release. The twelve matching call sequences establish a shared byte contract. They do not show that every path accepts the same inputs during play. No timing or whole-scene parity is claimed.
