# X3 — On-foot ground dash eligibility, wall buffer and competing inputs

$04:A93F (headerless file offset $02293F). Actions $00, $02, $04 and $0A all consult the same leading-side gate with the original attribute. Admitted horizontal commands update direction, clear button origin and tail-call $04:A79A (file $02279A). The button path sets that bit. The player runs the command first, so simultaneous accepted inputs leave command origin on foot. Ride Armor drill action $1A step two has different priority. D=$09D8, DBR=$06, M8/X8.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player $09D8 | +$02 | 2 | Candidate action and substate, replaced by $14 and zero on success. | `04:A93F`, `04:B900`, `04:B902` |
| Player $09D8 | +$3A | 2 | New button and direction bits. | `04:A8EF`, `04:A999` |
| Player $09D8 | +$53 | 1 | Armed command mask. | `04:A8ED`, `04:A910` |
| Player $09D8 | +$56 | 1 | Wall buffer loaded to ten without bypassing the ground test. | `04:A909`, `04:A9BD` |
| Player $09D8 | +$7E | 1 | Bit six distinguishes button from command origin. | `04:A91B`, `04:A9C6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:820B` | `C8 A8` | `04` | `04:A8C8` | `04:820A` | Direction command. |
| `04:820E` | `94 A9` | `04` | `04:A994` | `04:820D` | Button. |
| `04:8211` | `04 B1` | `04` | `04:B104` | `04:8210` | Tired check. |
| `04:A902` | `52 CA 04` | encoded | `04:CA52` | `04:A901` | Command wall test. |
| `04:A90C` | `3F A9` | `04` | `04:A93F` | `04:A90B` | Command ground gate. |
| `04:A917` | `2A A6` | `04` | `04:A62A` | `04:A916` | Direction update. |
| `04:A91E` | `9A A7` | `04` | `04:A79A` | `04:A91D` | Ground request. |
| `04:A9B6` | `52 CA 04` | encoded | `04:CA52` | `04:A9B5` | Button wall test. |
| `04:A9C0` | `3F A9` | `04` | `04:A93F` | `04:A9BF` | Button ground gate. |
| `04:A9C9` | `9A A7` | `04` | `04:A79A` | `04:A9C8` | Ground request. |
| `04:A953` | `E3 C9 04` | encoded | `04:C9E3` | `04:A952` | Leading-side probe. |
| `04:A79F` | `00 B9` | `04` | `04:B900` | `04:A79E` | Commit action. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:820A

Call sequence.

```asm
; Source    M   X   Instruction       Interpretation
04:820A   8   8   JSR $A8C8
04:820D   8   8   JSR $A994         ; The button handler sees the action already changed by a successful command.
04:8210   8   8   JSR $B104
```

### 04:A8ED

An armed command reaches the shared gate.

```asm
; Source    M   X   Instruction       Interpretation
04:A8ED   8   8   LDA $53
04:A8EF   8   8   BIT $3B           ; Require a matching edge within the current command interval.
04:A8F1   8   8   BEQ $04:A938
04:A8F3   8   8   LDA $02
04:A8F5   8   8   CMP #$02
04:A8F7   8   8   BEQ $04:A8FD
04:A8F9   8   8   CMP #$08
04:A8FB   8   8   BNE $04:A90B
04:A8FD   8   8   LDA $2C           ; Only actions two and eight take the wall test from this path.
04:A8FF   8   8   BMI $04:A907
04:A901   8   8   JSL $04CA52
04:A905   8   8   BCC $04:A90B
04:A907   8   8   LDA #$0A
04:A909   8   8   STA $56           ; A ten-visit wall buffer can coexist with the ground request.
04:A90B   8   8   JSR $A93F
04:A90E   8   8   BNE $04:A920      ; Nonzero selects the separate air check.
04:A910   8   8   LDA $53
04:A912   8   8   AND #$03
04:A914   8   8   BEQ $04:A938      ; A pure upward command does not start a ground dash.
04:A916   8   8   JSR $A62A         ; Use held horizontal bits for the resulting direction after the probe.
04:A919   8   8   LDA #$40
04:A91B   8   8   TRB $7E           ; Clear only bit six of +$7E.
04:A91D   8   8   JMP $A79A         ; Reuse the existing near return.
```

### 04:A994

Independent button path.

```asm
; Source    M   X   Instruction       Interpretation
04:A994   8   8   LDA $1F36
04:A997   8   8   BNE $04:A993
04:A999   8   8   LDA $3A
04:A99B   8   8   BIT #$80          ; New button edge in bit seven.
04:A99D   8   8   BEQ $04:A993
04:A99F   8   8   LDA $02
04:A9A1   8   8   CMP #$02
04:A9A3   8   8   BEQ $04:A9B1
04:A9A5   8   8   CMP #$08
04:A9A7   8   8   BEQ $04:A9B1
04:A9A9   8   8   CMP #$10
04:A9AB   8   8   BEQ $04:A9B1
04:A9AD   8   8   CMP #$12          ; The button path includes actions $10 and $12 in its wall check.
04:A9AF   8   8   BNE $04:A9BF
04:A9B1   8   8   LDA $2C
04:A9B3   8   8   BMI $04:A9BB
04:A9B5   8   8   JSL $04CA52
04:A9B9   8   8   BCC $04:A9BF
04:A9BB   8   8   LDA #$0A
04:A9BD   8   8   STA $56
04:A9BF   8   8   JSR $A93F         ; The new action $14 from a simultaneous admitted command now fails this test.
04:A9C2   8   8   BNE $04:A9CB
04:A9C4   8   8   LDA #$40
04:A9C6   8   8   TSB $7E           ; Button admission tags the request without calling the direction updater.
04:A9C8   8   8   JMP $A79A
```

### 04:A93F

Ground candidates.

```asm
; Source    M   X   Instruction       Interpretation
04:A93F   8   8   LDA $02
04:A941   8   8   BEQ $04:A952      ; Zero qualifies directly.
04:A943   8   8   CMP #$02
04:A945   8   8   BEQ $04:A952
04:A947   8   8   CMP #$04
04:A949   8   8   BEQ $04:A952
04:A94B   8   8   CMP #$0A          ; Last accepted action is $0A.
04:A94D   8   8   BEQ $04:A952
04:A94F   8   8   LDA #$01          ; Low A=1, Z clear and N clear. Carry depends on the rejection reason.
04:A951   8   8   RTS
```

### 04:A952

Existing terrain gate.

```asm
; Source    M   X   Instruction       Interpretation
04:A952   8   8   JSL $04C9E3       ; At descriptor $06:B404 the lower and upper offsets are +8 and minus 10, with horizontal displacement seven toward the old facing.
04:A956   8   8   BCS $04:A94F      ; A first masked $3F gives carry clear immediately. First $33..$3E or second $33..$3F reject.
04:A958   8   8   LDA #$00
04:A95A   8   8   RTS               ; On admission A low zero, Z set, C clear. Terrain reads use scratch registers.
```

### 04:A79A

Ground action request.

```asm
; Source    M   X   Instruction       Interpretation
04:A79A   8   8   SEP #$30          ; Force byte widths.
04:A79C   8   8   LDA #$14
04:A79E   8   8   JMP $B900         ; Tail jump to the two-byte action setter.
```

### 04:B900

Shared action setter.

```asm
; Source    M   X   Instruction       Interpretation
04:B900   8   8   STA $02
04:B902   8   8   STZ $03           ; Reset substate to zero. RTS leaves A low $14, N/Z clear and incoming C/V unchanged from the request entry.
04:B904   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-vertical-dash.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-01.md`
- `docs/parity/native-code/x3/x3-player-states.md`
- `docs/parity/native-code/x3/x3-service-04ca52.md`
- `docs/parity/native-code/x3/x3-shared-03a3b2.md`
- `XSharp/Engine/Entities/PlayerCommandDash.cs`

## Open questions

- Regression. Run all four candidates and rejected neighbors through a synthetic two-height map. Cover $32, $33, $3E, masked $3F and high bits, both facings. Observe a walking command and simultaneous button edge with the existing wall latch negative. Verify one action write, two eligibility checks and wall buffer ten.
- Player.TryStartCommandDash chooses the blocking side before changing the facing. Its Walking or Falling plus CanWallJump branch returns after setting the wall buffer. Native action two continues into the ground check and can do both. Confirm the host wall predicate and live contact state before assuming the synthetic case is reachable.
- The existing Ride Armor review shows a button superseding a tap in a particular vehicle substep. Here the button handler tests the already committed action. Keep the two paths distinct.
