# X2 — B90. Weather commands, competing region changes and the linked movement pass

Entry $07:FD27 at file $03FD27, DBR $06 and byte registers. The orb or automatic selector supplies an even code in absolute scratch $0000. The writer compares the pending tail rather than the active action. Changing the queue, entering an action, publishing light at $1F53 and moving the player occur at different times. These CPU controls follow the first two pedestal columns and the linked owner at event 3.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Owner | +$02 | 2 | Action and phase consumed by the current dispatch. | `07:F7ED`, `07:F7F3`, `07:F802`, `07:F806` |
| Owner | +$0C | 2 | Raw child address after a successful mode-eight reservation. | `07:FAE5`, `07:FBCD` |
| Owner | +$10 | 1 | Previous automatic region, three times the selected row. | `07:F785`, `07:F789`, `07:F7A2` |
| Owner | +$1E | 1 | In mode eight, a successful reservation enables cleanup. | `07:FB05`, `07:FBC7` |
| Owner | +$1F | 1 | Hold gate checked before decrement. | `07:F7CD`, `07:FAE9`, `07:FB5F` |
| Projectile | +$37 | 2 | Link to the owner in the small pool. | `07:F756`, `08:FD50` |
| Low WRAM | $09DC | 3 | Player X with fraction in the first byte. | `08:FD8A`, `08:FD90`, `08:FD9A`, `07:FF17` |
| Low WRAM | $1F53 | 1 | Applied climate independently of the public action. | `07:F71E`, `07:F82D`, `07:FA83`, `07:FC1E` |
| Low WRAM | $1F55 | 1 | Targeted lightning gate. | `07:FB0B`, `07:FB52`, `07:FB8D`, `07:FBDA` |
| WRAM | $7FCD90 | 16 | Queue of even command codes. | `07:FD39`, `07:FD5E`, `07:FD79`, `07:FD8D`, `07:F7FE` |
| WRAM | $7FCDA0 | 4 | Head, tail, busy and public action. | `07:F7E9`, `07:FD92`, `07:F7CB`, `07:F808` |
| WRAM | $7FCDB0 | 2 | Refresh budget reloaded even on rejected requests. | `07:FD9B`, `07:F77C`, `07:F79A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:F6DE` | `E9 F6` | `07` | `07:F6E9` | `07:F6CB` | Owner initialization. |
| `07:F6E0` | `5D F7` | `07` | `07:F75D` | `07:F6CB` | Owner active phase. |
| `07:F810` | `1C F8` | `07` | `07:F81C` | `07:F80D` | Action 0. |
| `07:F812` | `6F F8` | `07` | `07:F86F` | `07:F80D` | Action 2. |
| `07:F814` | `80 F9` | `07` | `07:F980` | `07:F80D` | Action 4. |
| `07:F816` | `F8 F9` | `07` | `07:F9F8` | `07:F80D` | Action 6. |
| `07:F818` | `72 FA` | `07` | `07:FA72` | `07:F80D` | Action 8. |
| `07:F81A` | `0D FC` | `07` | `07:FC0D` | `07:F80D` | Action 10. |
| `07:F746` | `1C DB 00` | encoded | `00:DB1C` | `07:F745` | Projectile pool. |
| `07:F783` | `03 FF` | `07` | `07:FF03` | `07:F782` | Automatic selection. |
| `07:F7BE` | `27 FD 07` | encoded | `07:FD27` | `07:F7BD` | Queue edit. |
| `07:FF2A` | `42 CB 08` | encoded | `08:CB42` | `07:FF29` | One candidate draw. |
| `07:FAD3` | `E5 DA 00` | encoded | `00:DAE5` | `07:FAD2` | Actor pool. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:E91B` | `03691B` | `07:FF12`, `07:FF1C` | 9 | 3 | 2 + 1 | 27 | Nine upper limits and their outgoing byte weights. |
| `06:E936` | `036936` | `07:FF12` | 1 | 2 | 2 | 2 | Operand `06:E91B`, first byte index 27. Terminal word reached at X 8193. |
| `06:E938` | `036938` | `07:FF34` | 12 | 1 | 1 | 12 | All four outcomes for offsets 0, 4 and 8. |
| `06:E94C` | `03694C` | `07:FF34` | 8 | 1 | 1 | 8 | Operand `06:E938`, first byte index 20. All four outcomes for offsets 20 and 24. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:FD27

Reject full or duplicate requests before considering either transition direction.

```asm
; Source    M   X   Instruction       Interpretation
07:FD27   8   8   LDA $7FCDA1
07:FD2B   8   8   INC A
07:FD2C   8   8   AND #$0F
07:FD2E   8   8   CMP $7FCDA0
07:FD32   8   8   BEQ $07:FD96      ; One empty slot is needed before comparing the tail.
07:FD34   8   8   LDA $7FCDA1
07:FD38   8   8   TAX
07:FD39   8   8   LDA $7FCD90,X     ; Read the last queued command.
07:FD3D   8   8   INX
07:FD3E   8   8   CMP $0000
07:FD41   8   8   BEQ $07:FD96      ; At marker 8 Speed Burner repeats code two.
07:FD43   8   8   CMP #$04
07:FD45   8   8   BPL $07:FD65
07:FD47   8   8   LDA $0000
07:FD4A   8   8   CMP #$08
07:FD4C   8   8   BMI $07:FD86
07:FD4E   8   8   TXA
07:FD4F   8   8   INC A
07:FD50   8   8   AND #$0F
07:FD52   8   8   CMP $7FCDA0
07:FD56   8   8   BEQ $07:FD96      ; From 0 or 2 toward 8 or 10 require both new positions.
07:FD58   8   8   TXA
07:FD59   8   8   AND #$0F
07:FD5B   8   8   TAX
07:FD5C   8   8   LDA #$04
07:FD5E   8   8   STA $7FCD90,X     ; Insert four before the requested high code.
07:FD62   8   8   INX
07:FD63   8   8   BRA $07:FD86
```

### 07:FD65

Returning from a high code needs a second vacancy even if the final tail advances only once.

```asm
; Source    M   X   Instruction       Interpretation
07:FD65   8   8   CMP #$08
07:FD67   8   8   BMI $07:FD96      ; Refuse new work behind a tail of four or six.
07:FD69   8   8   TXA
07:FD6A   8   8   INC A
07:FD6B   8   8   AND #$0F
07:FD6D   8   8   CMP $7FCDA0
07:FD71   8   8   BEQ $07:FD96      ; Reject a high tail with only one vacancy.
07:FD73   8   8   TXA
07:FD74   8   8   AND #$0F
07:FD76   8   8   TAX
07:FD77   8   8   LDA #$06
07:FD79   8   8   STA $7FCD90,X     ; Speculatively store six.
07:FD7D   8   8   INX
07:FD7E   8   8   LDA $0000
07:FD81   8   8   CMP #$08
07:FD83   8   8   BMI $07:FD86
07:FD85   8   8   DEX               ; For code eight to ten, back up to overwrite the six.
```

### 07:FD86

Commit the new tail, then renew the clock on every exit.

```asm
; Source    M   X   Instruction       Interpretation
07:FD86   8   8   TXA
07:FD87   8   8   AND #$0F
07:FD89   8   8   TAX
07:FD8A   8   8   LDA $0000
07:FD8D   8   8   STA $7FCD90,X     ; Final command store.
07:FD91   8   8   TXA
07:FD92   8   8   STA $7FCDA1       ; This pointer changes only on success.
07:FD96   8   8   REP #$20
07:FD98  16   8   LDA #$0258
07:FD9B  16   8   STA $7FCDB0       ; Word 600, including rejections.
07:FD9F  16   8   SEP #$20
07:FDA1   8   8   RTL
```

### 07:F6C9

Check the retirement threshold after the owner visit.

```asm
; Source    M   X   Instruction       Interpretation
07:F6C9   8   8   LDX $01
07:F6CB   8   8   JSR ($F6DE,X)     ; The first visit initializes and continues into selection.
07:F6CE   8   8   REP #$20
07:F6D0  16   8   LDA $09DD
07:F6D3  16   8   CMP #$1780        ; X 6015 survives, X 6016 retires.
07:F6D6  16   8   SEP #$20
07:F6D8   8   8   BMI $07:F6DD
07:F6DA   8   8   JSR $F6E2         ; The projectile helper remains until its next visit.
07:F6DD   8   8   RTL
```

### 07:F6E2

Release the owner without rearming the marker.

```asm
; Source    M   X   Instruction       Interpretation
07:F6E2   8   8   SEP #$30
07:F6E4   8   8   JSL $00DB5C       ; The second crossing keeps its placement flag.
07:F6E8   8   8   RTS
```

### 07:F6E9

Keep only one weather owner.

```asm
; Source    M   X   Instruction       Interpretation
07:F6E9   8   8   REP #$30
07:F6EB  16  16   LDX #$1818
07:F6EE  16  16   LDA $0000,X       ; Scan the small pool in order.
07:F6F1  16  16   BEQ $07:F707
07:F6F3  16  16   TDC
07:F6F4  16  16   STA $0000
07:F6F7  16  16   CPX $0000
07:F6FA  16  16   BEQ $07:F707
07:F6FC  16  16   LDA $000A,X
07:F6FF  16  16   AND #$00FF
07:F702  16  16   CMP #$0019
07:F705  16  16   BEQ $07:F6E2      ; The event 61 duplicate retires while event 3 is active.
07:F707  16  16   TXA
07:F708  16  16   CLC
07:F709  16  16   ADC #$0020
07:F70C  16  16   TAX
07:F70D  16  16   CPX #$1D18
07:F710  16  16   BCC $07:F6EE
07:F712  16  16   SEP #$30
07:F714   8   8   LDA #$02
07:F716   8   8   STA $01
07:F718   8   8   STZ $02
```

### 07:F71A

Initialize a fresh queue and try a single projectile allocation.

```asm
; Source    M   X   Instruction       Interpretation
07:F71A   8   8   STZ $03
07:F71C   8   8   LDA #$01
07:F71E   8   8   STA $1F53         ; Initial light one.
07:F721   8   8   LDA #$00
07:F723   8   8   STA $7FCDA2
07:F727   8   8   STA $7FCDA0
07:F72B   8   8   STA $7FCDA1
07:F72F   8   8   STA $7FCDA3
07:F733   8   8   STA $7FCD90
07:F737   8   8   STZ $1F55
07:F73A   8   8   REP #$20
07:F73C  16   8   LDA #$0001
07:F73F  16   8   STA $7FCDB0       ; Timer one before the first decrement.
07:F743  16   8   SEP #$20
07:F745   8   8   JSL $00DB1C       ; A full projectile pool suppresses movement, without blocking light selection.
```

### 07:F749

Install the owner address in a different pool.

```asm
; Source    M   X   Instruction       Interpretation
07:F749   8  16   BNE $07:F75B      ; Skip the helper on exhaustion.
07:F74B   8  16   INC $0000,X
07:F74E   8  16   LDA #$19
07:F750   8  16   STA $000A,X
07:F753   8  16   REP #$20
07:F755  16  16   TDC
07:F756  16  16   STA $0037,X       ; The first projectile points to $1818.
07:F759  16  16   SEP #$20
07:F75B   8  16   SEP #$10
```

### 07:F75D

Player state $58 bypasses timing and selection.

```asm
; Source    M   X   Instruction       Interpretation
07:F75D   8   8   LDA $09DA
07:F760   8   8   CMP #$58
07:F762   8   8   BNE $07:F76B
07:F764   8   8   LDA #$08
07:F766   8   8   STA $03           ; Use step eight transiently.
07:F768   8   8   BRL $07:F806      ; No timer or RNG change on this branch in the base phase.
```

### 07:F76B

A stable region generates a fresh candidate even while the queue is busy.

```asm
; Source    M   X   Instruction       Interpretation
07:F76B   8   8   LDA $0B
07:F76D   8   8   STA $03
07:F76F   8   8   REP #$20
07:F771  16   8   LDA $7FCDB0
07:F775  16   8   BEQ $07:F780
07:F777  16   8   LDA $7FCDB0
07:F77B  16   8   DEC A
07:F77C  16   8   STA $7FCDB0       ; Visit 2 turns 600 into 599 after the shot.
07:F780  16   8   SEP #$20
07:F782   8   8   JSR $FF03         ; Outside, advance the random state once.
07:F785   8   8   CPX $10
07:F787   8   8   BNE $07:F7A2      ; Check the region index before expiration.
07:F789   8   8   STX $10
07:F78B   8   8   LDA $7FCDB0
07:F78F   8   8   ORA $7FCDB1
07:F793   8   8   BNE $07:F7C1
07:F795   8   8   REP #$20
07:F797  16   8   LDA #$0258
07:F79A  16   8   STA $7FCDB0       ; On 601 reload before the common writer.
07:F79E  16   8   SEP #$20
07:F7A0   8   8   BRA $07:F7BD
```

### 07:F7A2

Trim pending requests after a region change.

```asm
; Source    M   X   Instruction       Interpretation
07:F7A2   8   8   STX $10
07:F7A4   8   8   LDA $7FCDA0
07:F7A8   8   8   TAX
07:F7A9   8   8   LDA $7FCD90,X     ; Use the code at the current head.
07:F7AD   8   8   CMP #$04
07:F7AF   8   8   BEQ $07:F7B5
07:F7B1   8   8   CMP #$06
07:F7B3   8   8   BNE $07:F7B6
07:F7B5   8   8   INX               ; If it is four or six, retain the following command as well.
07:F7B6   8   8   TXA
07:F7B7   8   8   AND #$0F
07:F7B9   8   8   STA $7FCDA1       ; At marker 8 an early crossing to X 576 discards the queued two, four and eight.
07:F7BD   8   8   JSL $07FD27       ; Append the new candidate even when the earlier refresh was positive.
07:F7C1   8   8   SEP #$20
```

### 07:F7C3

Respect the busy and hold gates before taking a successor.

```asm
; Source    M   X   Instruction       Interpretation
07:F7C3   8   8   LDA $03
07:F7C5   8   8   BEQ $07:F7F9
07:F7C7   8   8   LDA $7FCDA2
07:F7CB   8   8   BNE $07:F806      ; A nonzero transition lock blocks the head.
07:F7CD   8   8   LDA $1F
07:F7CF   8   8   BNE $07:F806      ; Hold is checked before its decrement.
07:F7D1   8   8   LDA $7FCDA0
07:F7D5   8   8   CMP $7FCDA1
07:F7D9   8   8   BEQ $07:F806      ; No successor when head equals tail.
07:F7DB   8   8   LDA $7FCDA0
07:F7DF   8   8   TAX
07:F7E0   8   8   INX
07:F7E1   8   8   LDA $7FCD90,X     ; A head of 15 reaches the index byte at $7F:CDA0.
07:F7E5   8   8   TAY
07:F7E6   8   8   TXA
07:F7E7   8   8   AND #$0F
07:F7E9   8   8   STA $7FCDA0       ; Mask and store after the candidate read.
07:F7ED   8   8   CPY $02
07:F7EF   8   8   BEQ $07:F806      ; A repeated command skips the outgoing phase.
07:F7F1   8   8   LDA #$06
07:F7F3   8   8   STA $03
07:F7F5   8   8   STA $0B           ; Step six is also saved for the next visit.
07:F7F7   8   8   BRA $07:F806
```

### 07:F7F9

Load the wrapped head when no earlier phase is active.

```asm
; Source    M   X   Instruction       Interpretation
07:F7F9   8   8   LDA $7FCDA0
07:F7FD   8   8   TAX
07:F7FE   8   8   LDA $7FCD90,X
07:F802   8   8   STA $02           ; The new action is selected here.
07:F804   8   8   STZ $03
```

### 07:F806

Publish before executing the action.

```asm
; Source    M   X   Instruction       Interpretation
07:F806   8   8   LDA $02
07:F808   8   8   STA $7FCDA3       ; On 137 the public byte can still be two while the handler clears the working action.
07:F80C   8   8   TAX
07:F80D   8   8   JMP ($F810,X)     ; Dispatch even codes through ten.
```

### 07:FF03

Use the last crossed threshold to choose the weight.

```asm
; Source    M   X   Instruction       Interpretation
07:FF03   8   8   REP #$20
07:FF05  16   8   LDA $09E0
07:FF08  16   8   CMP #$0400
07:FF0B  16   8   BPL $07:FF3D      ; Y 1024 bypasses the scan.
07:FF0D  16   8   LDX #$00
07:FF0F  16   8   LDY $E91D,X
07:FF12  16   8   LDA $E91B,X       ; Three-byte record begins with an inclusive upper limit.
07:FF15  16   8   BMI $07:FF3A      ; X 8193 reaches a terminal word without writing the candidate.
07:FF17  16   8   CMP $09DD
07:FF1A  16   8   BPL $07:FF24      ; At equality the preceding weight remains in Y.
07:FF1C  16   8   LDY $E91D,X       ; Only a crossed row replaces it.
07:FF1F  16   8   INX
07:FF20  16   8   INX
07:FF21  16   8   INX
07:FF22  16   8   BRA $07:FF12
```

### 07:FF24

Limit the candidate draw to the selected four-entry group.

```asm
; Source    M   X   Instruction       Interpretation
07:FF24  16   8   SEP #$20
07:FF26   8   8   STY $0000
07:FF29   8   8   JSL $08CB42       ; Exactly one draw in an admitted outdoor lookup.
07:FF2D   8   8   AND #$03
07:FF2F   8   8   CLC
07:FF30   8   8   ADC $0000
07:FF33   8   8   TAY
07:FF34   8   8   LDA $E938,Y       ; Observed groups begin at offsets 0, 4, 8, 20 and 24.
07:FF37   8   8   STA $0000         ; Code zero is a valid request.
07:FF3A   8   8   SEP #$20
07:FF3C   8   8   RTS
```

### 07:FF3D

Indoor candidate.

```asm
; Source    M   X   Instruction       Interpretation
07:FF3D  16   8   SEP #$20
07:FF3F   8   8   LDA #$00
07:FF41   8   8   STA $0000         ; Store zero and leave the input X register unchanged.
07:FF44   8   8   RTS
```

### 07:F81C

Base action.

```asm
; Source    M   X   Instruction       Interpretation
07:F81C   8   8   LDX $03           ; Use the current phase as a byte offset.
07:F81E   8   8   JMP ($F821,X)
```

### 07:F86F

Light zero.

```asm
; Source    M   X   Instruction       Interpretation
07:F86F   8   8   LDX $03           ; Use the current phase as a byte offset.
07:F871   8   8   JMP ($F874,X)
```

### 07:F980

Intermediate four.

```asm
; Source    M   X   Instruction       Interpretation
07:F980   8   8   LDX $03           ; Use the current phase as a byte offset.
07:F982   8   8   JMP ($F985,X)
```

### 07:F9F8

Intermediate six.

```asm
; Source    M   X   Instruction       Interpretation
07:F9F8   8   8   LDX $03           ; Use the current phase as a byte offset.
07:F9FA   8   8   JMP ($F9FD,X)
```

### 07:FA72

Light three.

```asm
; Source    M   X   Instruction       Interpretation
07:FA72   8   8   LDX $03           ; Use the current phase as a byte offset.
07:FA74   8   8   JMP ($FA77,X)
```

### 07:FC0D

Light two.

```asm
; Source    M   X   Instruction       Interpretation
07:FC0D   8   8   LDX $03           ; Use the current phase as a byte offset.
07:FC0F   8   8   JMP ($FC12,X)
```

### 07:F82B

Base action publishes one and spends its first hold count immediately.

```asm
; Source    M   X   Instruction       Interpretation
07:F82B   8   8   LDA #$01
07:F82D   8   8   STA $1F53         ; At event 8 Strike Chain returns here on 138.
07:F830   8   8   LDA #$02
07:F832   8   8   STA $03
07:F834   8   8   STA $0B
07:F836   8   8   STZ $0F
07:F838   8   8   LDA #$01
07:F83A   8   8   STA $0E
07:F83C   8   8   LDA #$1D
07:F83E   8   8   TRB $00C1
07:F841   8   8   TRB $00C2
07:F844   8   8   LDA #$11
07:F846   8   8   TSB $00C1
07:F849   8   8   LDA #$00
07:F84B   8   8   TSB $00C2
07:F84E   8   8   LDA #$00
07:F850   8   8   STA $00C9
07:F853   8   8   LDA #$00
07:F855   8   8   STA $00CA
07:F858   8   8   LDA #$14
07:F85A   8   8   STA $1F           ; Hold 20.
07:F85C   8   8   LDA #$04
07:F85E   8   8   STA $03
07:F860   8   8   STA $0B
07:F862   8   8   LDA $1F
07:F864   8   8   BEQ $07:F868
07:F866   8   8   DEC $1F           ; Now 19.
07:F868   8   8   RTS
```

### 07:F869

Action zero exit.

```asm
; Source    M   X   Instruction       Interpretation
07:F869   8   8   STZ $03           ; A later owner visit loads the next code.
07:F86B   8   8   STZ $0B
07:F86D   8   8   RTS
```

### 07:F96D

Complete the action two exit.

```asm
; Source    M   X   Instruction       Interpretation
07:F96D   8   8   LDA #$00
07:F96F   8   8   STA $02           ; Marker 8 visit 137 clears the action.
07:F971   8   8   STZ $03
07:F973   8   8   STZ $0B
07:F975   8   8   STA $7FCDA2       ; Release busy.
07:F979   8   8   STZ $08DF
07:F97C   8   8   STZ $08E6
07:F97F   8   8   RTS
```

### 07:F9DF

Allow the intermediate hold to count down.

```asm
; Source    M   X   Instruction       Interpretation
07:F9DF   8   8   LDA #$04
07:F9E1   8   8   STA $03
07:F9E3   8   8   STA $0B
07:F9E5   8   8   LDA #$00
07:F9E7   8   8   STA $7FCDA2       ; Busy zero.
07:F9EB   8   8   LDA $1F
07:F9ED   8   8   BEQ $07:F9F1
07:F9EF   8   8   DEC $1F           ; At marker 8 the first hold decrement is on 161.
07:F9F1   8   8   RTS
```

### 07:F9F2

Leave intermediate four.

```asm
; Source    M   X   Instruction       Interpretation
07:F9F2   8   8   STZ $03
07:F9F4   8   8   STZ $0B           ; The new code starts on 222 at marker 8.
07:F9F6   8   8   RTS
```

### 07:FA54

Return through code six.

```asm
; Source    M   X   Instruction       Interpretation
07:FA54   8   8   LDA $1E
07:FA56   8   8   STA $7FCDA2       ; The remaining amount serves as the transition gate.
07:FA5A   8   8   BEQ $07:FA69
07:FA5C   8   8   LDA $09CC
07:FA5F   8   8   AND #$03
07:FA61   8   8   BNE $07:FA68
07:FA63   8   8   DEC $1E
07:FA65   8   8   INC $00B4
07:FA68   8   8   RTS
```

### 07:FA69

Clear the step before returning to a low code.

```asm
; Source    M   X   Instruction       Interpretation
07:FA69   8   8   LDA #$00
07:FA6B   8   8   STA $02           ; With Speed Burner at event 22 the next action begins on 270.
07:FA6D   8   8   STZ $03
07:FA6F   8   8   STZ $0B
07:FA71   8   8   RTS
```

### 07:FA81

Publish the high action before checking for an actor vacancy.

```asm
; Source    M   X   Instruction       Interpretation
07:FA81   8   8   LDA #$03
07:FA83   8   8   STA $1F53         ; Light three on 222 at event 8 or 106 at event 22.
07:FA86   8   8   LDA #$02
07:FA88   8   8   STA $03
07:FA8A   8   8   STA $0B
07:FA8C   8   8   STA $7FCDA2
07:FA90   8   8   STZ $0F
07:FA92   8   8   LDA #$1D
07:FA94   8   8   TRB $00C1
07:FA97   8   8   TRB $00C2
07:FA9A   8   8   LDA #$19
07:FA9C   8   8   TSB $00C1
07:FA9F   8   8   LDA #$04
07:FAA1   8   8   TSB $00C2
07:FAA4   8   8   LDA #$02
07:FAA6   8   8   STA $00C9
07:FAA9   8   8   LDA #$13
07:FAAB   8   8   STA $00CA
07:FAAE   8   8   LDA #$0C
07:FAB0   8   8   STA $00CE
07:FAB3   8   8   LDA #$01
07:FAB5   8   8   STA $0E
07:FAB7   8   8   JSR $FF45
07:FABA   8   8   REP #$30
07:FABC  16  16   LDA #$0100
07:FABF  16  16   STA $00BF
07:FAC2  16  16   LDA #$0100
07:FAC5  16  16   STA $1A
07:FAC7  16  16   LDA #$FF00
07:FACA  16  16   STA $1C
07:FACC  16  16   STZ $04
07:FACE  16  16   STZ $1E
07:FAD0  16  16   SEP #$20
07:FAD2   8  16   JSL $00DAE5       ; Separate from the helper projectile and the small owner.
```

### 07:FAD6

Only success installs the 20-count hold and child link.

```asm
; Source    M   X   Instruction       Interpretation
07:FAD6   8  16   BNE $07:FB07      ; Failure falls into the transition with no hold.
07:FAD8   8  16   INC $0000,X
07:FADB   8  16   LDA #$02
07:FADD   8  16   STA $000A,X       ; Reserve enemy ID two.
07:FAE0   8  16   LDA #$03
07:FAE2   8  16   STA $000B,X       ; Transient subtype three.
07:FAE5   8  16   STX $0C           ; Raw enemy address.
07:FAE7   8  16   LDA #$14
07:FAE9   8  16   STA $1F           ; Set hold 20.
07:FAEB   8  16   LDX $0C
07:FAED   8  16   LDA #$02
07:FAEF   8  16   STA $000B,X       ; Replace the subtype with two in the same pass.
07:FAF2   8  16   STZ $0001,X
07:FAF5   8  16   STZ $0002,X
07:FAF8   8  16   STZ $0003,X
07:FAFB   8  16   LDX #$0100
07:FAFE   8  16   STX $1A
07:FB00   8  16   LDX #$FF00
07:FB03   8  16   STX $1C
07:FB05   8  16   INC $1E           ; Mark ownership.
07:FB07   8  16   SEP #$10
07:FB09   8   8   LDA #$01
07:FB0B   8   8   STA $1F55         ; Suppress targeted lightning.
07:FB0E   8   8   DEC $0E
07:FB10   8   8   LDA $0E
07:FB12   8   8   BNE $07:FB61
07:FB14   8   8   LDA #$02
07:FB16   8   8   STA $0E
07:FB18   8   8   LDY #$1A
07:FB1A   8   8   JSR $FDA2
07:FB1D   8   8   LDX #$00
07:FB1F   8   8   STX $0000
07:FB22   8   8   LDA $7FCDA4,X
07:FB26   8   8   CMP $E9C9,X
07:FB29   8   8   BEQ $07:FB3D
07:FB2B   8   8   LDA #$01
07:FB2D   8   8   STA $7FCDA2
07:FB31   8   8   LDA $7FCDA4,X
07:FB35   8   8   INC A
07:FB36   8   8   STA $7FCDA4,X
07:FB3A   8   8   INC $0000
07:FB3D   8   8   INX
07:FB3E   8   8   CPX #$0C
07:FB40   8   8   BNE $07:FB22
```

### 07:FB42

Enter the steady phase after a scan with no changes.

```asm
; Source    M   X   Instruction       Interpretation
07:FB42   8   8   INC $00A1
07:FB45   8   8   LDA $0000
07:FB48   8   8   BNE $07:FB61
07:FB4A   8   8   REP #$10
07:FB4C   8  16   LDA #$04
07:FB4E   8  16   STA $03
07:FB50   8  16   STA $0B
07:FB52   8  16   STZ $1F55         ; Release the lightning gate on entry to steady state.
07:FB55   8  16   LDA #$00
07:FB57   8  16   STA $7FCDA2
07:FB5B   8  16   LDA $1F
07:FB5D   8  16   BEQ $07:FB61
07:FB5F   8  16   DEC $1F           ; On a successful reservation leave 19.
```

### 07:FB87

Exit toward another high or intermediate code.

```asm
; Source    M   X   Instruction       Interpretation
07:FB87   8   8   LDA #$01
07:FB89   8   8   STA $7FCDA2
07:FB8D   8   8   STA $1F55         ; Set the gate again.
07:FB90   8   8   DEC $0E
07:FB92   8   8   BNE $07:FB61
07:FB94   8   8   LDA #$02
07:FB96   8   8   STA $0E
07:FB98   8   8   LDY #$1A
07:FB9A   8   8   JSR $FDA2
07:FB9D   8   8   LDX #$00
07:FB9F   8   8   STZ $0000
07:FBA2   8   8   LDA $7FCDA4,X
07:FBA6   8   8   BEQ $07:FBB4
07:FBA8   8   8   LDA $7FCDA4,X
07:FBAC   8   8   DEC A
07:FBAD   8   8   STA $7FCDA4,X
07:FBB1   8   8   INC $0000
07:FBB4   8   8   INX
07:FBB5   8   8   CPX #$0C
07:FBB7   8   8   BNE $07:FBA2
```

### 07:FBB9

Clear the linked actor and lightning gate only if the ownership byte was set.

```asm
; Source    M   X   Instruction       Interpretation
07:FBB9   8   8   INC $00A1
07:FBBC   8   8   LDA $0000
07:FBBF   8   8   BNE $07:FB61
07:FBC1   8   8   LDA #$01
07:FBC3   8   8   STA $7FCDA2
07:FBC7   8   8   LDA $1E
07:FBC9   8   8   BEQ $07:FBDD      ; Empty pool path skips both clears.
07:FBCB   8   8   REP #$30
07:FBCD  16  16   LDX $0C
07:FBCF  16  16   STZ $0000,X       ; Clear the linked header at its saved address.
07:FBD2  16  16   STZ $0002,X
07:FBD5  16  16   STZ $0003,X
07:FBD8  16  16   SEP #$30
07:FBDA   8   8   STZ $1F55         ; Only the successful path clears this gate.
07:FBDD   8   8   LDA #$1D
07:FBDF   8   8   TRB $00C1
07:FBE2   8   8   TRB $00C2
07:FBE5   8   8   LDA #$11
07:FBE7   8   8   TSB $00C1
07:FBEA   8   8   LDA #$00
07:FBEC   8   8   TSB $00C2
07:FBEF   8   8   LDA #$00
07:FBF1   8   8   STA $00C9
07:FBF4   8   8   LDA #$00
07:FBF6   8   8   STA $00CA
07:FBF9   8   8   LDA #$0A
07:FBFB   8   8   STA $00CE
07:FBFE   8   8   LDA #$00
07:FC00   8   8   STA $02
07:FC02   8   8   STZ $03
07:FC04   8   8   STZ $0B
07:FC06   8   8   LDA #$00
07:FC08   8   8   STA $7FCDA2       ; Both paths clear the busy byte.
07:FC0C   8   8   RTS
```

### 07:FC1C

Action ten applies light two.

```asm
; Source    M   X   Instruction       Interpretation
07:FC1C   8   8   LDA #$02
07:FC1E   8   8   STA $1F53         ; With Crystal Hunter at event 22 the first new light-two visit is 188, or 169 after actor exhaustion.
07:FC21   8   8   LDA #$02
07:FC23   8   8   STA $03
07:FC25   8   8   STA $0B
07:FC27   8   8   STA $7FCDA2       ; Set a fresh lock.
```

### 08:FD4C

Check the link and movement gates before the owner visit.

```asm
; Source    M   X   Instruction       Interpretation
08:FD4C   8   8   STZ $28
08:FD4E   8   8   REP #$10
08:FD50   8  16   LDX $37
08:FD52   8  16   LDA $0000,X
08:FD55   8  16   BEQ $08:FDA0      ; No owner after the threshold cleanup.
08:FD57   8  16   LDA $000A,X
08:FD5A   8  16   CMP #$19
08:FD5C   8  16   BNE $08:FDA0
08:FD5E   8  16   LDA $0002,X
08:FD61   8  16   CMP #$08
08:FD63   8  16   BNE $08:FD9F      ; The early pass on 222 at event 8 still sees action four.
08:FD65   8  16   LDA $09FF
08:FD68   8  16   AND #$7F
08:FD6A   8  16   BEQ $08:FD9D
08:FD6C   8  16   LDA $09DA
08:FD6F   8  16   CMP #$10
08:FD71   8  16   BEQ $08:FD9D
08:FD73   8  16   CMP #$12
08:FD75   8  16   BEQ $08:FD9D
08:FD77   8  16   CMP #$4A
08:FD79   8  16   BEQ $08:FD9D
08:FD7B   8  16   CMP #$4C
08:FD7D   8  16   BEQ $08:FD9D
08:FD7F   8  16   REP #$20
08:FD81  16  16   LDA $09F2
08:FD84  16  16   ORA $09F4
08:FD87  16  16   BEQ $08:FD9D      ; Either speed word suffices.
08:FD89  16  16   SEC
08:FD8A  16  16   LDA $09DC
08:FD8D  16  16   SBC #$0080
08:FD90  16  16   STA $09DC         ; Subtract 128 in units of 1/256 pixel.
08:FD93  16  16   SEP #$20
08:FD95   8  16   LDA $09DE
08:FD98   8  16   SBC #$00
08:FD9A   8  16   STA $09DE         ; Propagate the borrow to the high byte.
```

### 08:FD9D

Restore byte widths after testing movement.

```asm
; Source    M   X   Instruction       Interpretation
08:FD9D   8  16   SEP #$30          ; Reset both flags.
```

### 08:FD9F

Return to the projectile walk.

```asm
; Source    M   X   Instruction       Interpretation
08:FD9F   8   8   RTL               ; The early non-eight return can retain a word index.
```

### 08:FDA0

Release the unlinked projectile.

```asm
; Source    M   X   Instruction       Interpretation
08:FDA0   8  16   SEP #$10          ; The next walk after owner exit.
08:FDA2   8   8   JML $00DB67
```

## Sources

- `docs/parity/native-weather/commands.md`
- `docs/parity/native-code/x2/x2-pool-f653-19.md`
- `docs/parity/native-code/x2/x2-pool-fa37-19.md`
- `docs/parity/native-code/x2/x2-actor-20.md`
- `tools/parity/test_x2_weather_commands.py`
- `XSharp.Gameplay.X2/WeatherSelectionController.cs`
- `XSharp.Gameplay.X2/X2WeatherSelection.cs`

## Open questions

- After marker admission, visit zero is the first weapon-to-actor pass and small-slot pass. Through the hit on 2, both scans are run. The transition controls then isolate the small-slot owner, adding a projectile pass before selected visits. These are local logic clocks. The fixtures supply positions, seed, firing requests and queue capacity for the pressure controls. They do not measure a complete traversal or a displayed frame.
- At event 8 Bubble Splash leaves the queue 0,2,4,8. Light changes from 1 to 0 on 21, back to 1 on 138 and to 3 on 222. The earlier projectile walk can first apply the mode-eight push on 223. With horizontal speed one, X=577+127/256 changes to 576+255/256. The owner then selects region 3 and appends 6,0. Starting one subpixel farther right stays in region 6 and leaves the tail unchanged.
- At the same marker, Strike Chain instead queues 0,2,0. On 138 the owner republishes light one. The timer reaches one on 600. The next visit consumes zero, requests automatic code two and clears the old phase. Only on 602 does light zero appear again.
- At event 22 Crystal Hunter follows pending code eight. The high-to-high write places six at the next ring slot and overwrites it with ten. With the first available actor slot, the owner reserves ID two, briefly writes subtype three and replaces it with two. The new action starts on 188. With no vacancy on 106 and one released on 107 it starts on 169 and $1F55 stays set through that handoff. The new actor itself is not stepped in this branch comparison.
- All 16 tail positions, six existing codes, four requested codes and capacities of zero, one and two are exercised. A direct head-15 control also observes the read of $7F:CDA0 before wrapping. Normal reachability of this head configuration is open. The selector controls use both sides of all nine thresholds, the first out-of-table X and the indoor Y path. Only candidate indices 0 through 11 and 20 through 27 were observed.
