# X3 — Eight quarter slopes and live transfer of downhill drift onto level ice

$04:C719 (headerless file offset $024719). Set k=floor(u/4) for one-based u in 1..16. Shapes $05..08 use 16, 12, 8 or 4 minus k. Shapes $09..0C use 12, 8, 4 or 0 plus k. A center hit requires v > H. In ordinary coordinates the integer snap is tile top plus H minus one minus the foot offset. The optional belt shift is one pixel in either direction. In stage 2 the separate slope drift reaches ±1024, decays to ±1016 in the following player pass and transfers to the flat drift word at the seam. Enter through $04:C537 in binary M8 X16 with DBR=$06, D=0, the actor index saved in $2C and the doubled low six material bits in X. The player late terrain pass sets $1F2E to $80. The handler returns byte A with Z set for a miss or clear for support. The caller publishes bit two after the return. The tests use the X3 USA image and separate forced material inputs from ordinary foregrounds.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Scratch | $08 | 1 | High bit set only on the first probe. The low seven bits preserve extra probe depth. | `04:C72B` |
| Scratch | $0C | 1 | One-based local horizontal sample u=(worldX & 15)+1. | `04:C72F` |
| Scratch | $0E | 1 | One-based local vertical sample v=(worldY & 15)+1 or $80 after center redispatch from a base. | `04:C73A` |
| Scratch | $18 | 1 | Raw material. BIT $17 in M16 copies bit seven of this byte to N and bit six to V. | `04:C771` |
| Actor | +$08 | 2 | Integer Y. Keep the fraction at +$07 unchanged. | `04:C74B` |
| Actor | +$04 | 3 | Subpixel X. The high byte receives the sign extension plus carry from the low word. | `04:C77B` |
| Actor | +$A7 | 2 | Signed slope drift in units of 1/256 pixel. Updated only with a nonzero player context. | `04:C767` |
| Actor | +$B4 | 2 | Separate flat drift cleared on an accepted slope in player context. | `04:C769` |
| Scratch | $06 | 2 | Zero-extended per-shape intercept reused only until the side check. | `04:C727`, `04:C729`, `04:C79B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:C55D` | `19 C7` | `04` | `04:C719` | `04:C537` | Height 16−k. |
| `04:C55F` | `1D C7` | `04` | `04:C71D` | `04:C537` | Height 12−k. |
| `04:C561` | `21 C7` | `04` | `04:C721` | `04:C537` | Height 8−k. |
| `04:C563` | `25 C7` | `04` | `04:C725` | `04:C537` | Height 4−k. |
| `04:C565` | `8D C7` | `04` | `04:C78D` | `04:C537` | Height 12+k. |
| `04:C567` | `91 C7` | `04` | `04:C791` | `04:C537` | Height 8+k. |
| `04:C569` | `95 C7` | `04` | `04:C795` | `04:C537` | Height 4+k. |
| `04:C56B` | `99 C7` | `04` | `04:C799` | `04:C537` | Height k. |
| `04:C786` | `E5 C1` | `04` | `04:C1E5` | `04:C785` | Repeat the side probe after horizontal displacement. |
| `04:C7F5` | `E5 C1` | `04` | `04:C1E5` | `04:C7F4` | Repeat the side probe after horizontal displacement. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:C535

Resolve the original floor call.

```asm
; Source    M   X   Instruction       Interpretation
04:C535   8  16   LDX $28           ; Load a word index, even and at most $007E.
04:C537   8  16   JSR ($C553,X)     ; Program-bank table. High material bits survive at $18.
04:C53A   8  16   BEQ $04:C54D      ; Zero skips the support write.
```

### 04:C719

Negative-X quarter slope.

```asm
; Source    M   X   Instruction       Interpretation
04:C719   8  16   LDA #$10          ; Select 16 before subtracting k.
04:C71B   8  16   BRA $04:C727
```

### 04:C71D

Negative-X quarter slope.

```asm
; Source    M   X   Instruction       Interpretation
04:C71D   8  16   LDA #$0C          ; Select 12 before subtracting k.
04:C71F   8  16   BRA $04:C727
```

### 04:C721

Negative-X quarter slope.

```asm
; Source    M   X   Instruction       Interpretation
04:C721   8  16   LDA #$08          ; Select 8 before subtracting k.
04:C723   8  16   BRA $04:C727
```

### 04:C725

Shape eight joins shapes five through seven.

```asm
; Source    M   X   Instruction       Interpretation
04:C725   8  16   LDA #$04          ; Smallest negative-X intercept.
04:C727   8  16   STA $06           ; Save a zero-extended intercept at $06.
04:C729   8  16   STZ $07
04:C72B   8  16   LDA $08
04:C72D   8  16   BPL $04:C716      ; Reject unmarked probes.
04:C72F   8  16   LDA $0C
04:C731   8  16   LSR A
04:C732   8  16   LSR A
04:C733   8  16   STA $00           ; k=floor(u/4), reaching four at the rightmost column.
04:C735   8  16   LDA $06
04:C737   8  16   SEC
04:C738   8  16   SBC $00           ; Calculate H for the unsigned comparison.
04:C73A   8  16   CMP $0E
04:C73C   8  16   BCS $04:C716      ; Return zero unless v > H.
04:C73E   8  16   REP #$21          ; Enter M16 with C clear.
04:C740  16  16   LDX $2C
04:C742  16  16   LDA $0A
04:C744  16  16   ADC $06           ; Add the intercept to the aligned sample Y.
04:C746  16  16   SBC $00           ; Carry from ADC directly feeds this subtraction. An ordinary clear carry contributes the minus one.
04:C748  16  16   SEC
04:C749  16  16   SBC $02           ; Subtract only the nominal offset, with no additional borrow.
04:C74B  16  16   STA $08,X
04:C74D  16  16   LDA $1F2E
04:C750  16  16   AND #$00FF
04:C753  16  16   BEQ $04:C771
04:C755  16  16   BIT $17           ; Word BIT uses the high byte at $18 as the flag source.
04:C757  16  16   BPL $04:C76D
04:C759  16  16   LDA $A7,X
04:C75B  16  16   CLC
04:C75C  16  16   ADC #$FC00        ; Add minus 1024 before applying the lower bound in the normal range.
04:C75F  16  16   CMP #$FC00
04:C762  16  16   BPL $04:C767      ; Keep results with N clear after comparison.
04:C764  16  16   LDA #$FC00
04:C767  16  16   STA $A7,X
04:C769  16  16   STZ $B4,X         ; A player slope contact erases the independent flat term.
04:C76B  16  16   BRA $04:C771
```

### 04:C76D

Leftward quarter belt.

```asm
; Source    M   X   Instruction       Interpretation
04:C76D  16  16   STZ $A7,X         ; Clear both terms when the player contacts plain terrain.
04:C76F  16  16   STZ $B4,X
04:C771  16  16   BIT $17           ; V selects a belt independently of the ice and player tests.
04:C773  16  16   BVC $04:C788
04:C775  16  16   LDA $04,X
04:C777  16  16   CLC
04:C778  16  16   ADC #$FF00        ; Subtract one pixel from X, leaving its fraction unchanged.
04:C77B  16  16   STA $04,X
04:C77D  16  16   SEP #$20
04:C77F   8  16   LDA $06,X
04:C781   8  16   ADC #$FF          ; Add high sign extension and carry.
04:C783   8  16   STA $06,X
04:C785   8  16   JSR $C1E5         ; Repeat the side probe with word indexes.
04:C788   8  16   SEP #$20
04:C78A   8  16   LDA #$01          ; Return one with N and Z clear.
04:C78C   8  16   RTS
```

### 04:C78D

Positive-X quarter slope.

```asm
; Source    M   X   Instruction       Interpretation
04:C78D   8  16   LDA #$0C          ; Select 12 before adding k.
04:C78F   8  16   BRA $04:C79B
```

### 04:C791

Positive-X quarter slope.

```asm
; Source    M   X   Instruction       Interpretation
04:C791   8  16   LDA #$08          ; Select 8 before adding k.
04:C793   8  16   BRA $04:C79B
```

### 04:C795

Positive-X quarter slope.

```asm
; Source    M   X   Instruction       Interpretation
04:C795   8  16   LDA #$04          ; Select 4 before adding k.
04:C797   8  16   BRA $04:C79B
```

### 04:C799

Shape twelve joins shapes nine through eleven.

```asm
; Source    M   X   Instruction       Interpretation
04:C799   8  16   LDA #$00          ; Zero intercept.
04:C79B   8  16   STA $06
04:C79D   8  16   STZ $07           ; Extend the intercept.
04:C79F   8  16   LDA $08
04:C7A1   8  16   BPL $04:C7FC      ; This group uses its own zero return.
04:C7A3   8  16   LDA $0C
04:C7A5   8  16   LSR A
04:C7A6   8  16   LSR A
04:C7A7   8  16   CLC
04:C7A8   8  16   ADC $06           ; H=intercept+k.
04:C7AA   8  16   STA $00
04:C7AC   8  16   CMP $0E
04:C7AE   8  16   BCS $04:C7FC      ; Require strictly deeper contact.
04:C7B0   8  16   REP #$21
04:C7B2  16  16   LDX $2C
04:C7B4  16  16   LDA $0A
04:C7B6  16  16   ADC $00           ; Addition of the entire height normally clears carry.
04:C7B8  16  16   SBC $02           ; The implicit borrow contributes minus one in normal coordinates.
04:C7BA  16  16   STA $08,X
04:C7BC  16  16   LDA $1F2E
04:C7BF  16  16   AND #$00FF
04:C7C2  16  16   BEQ $04:C7E0
04:C7C4  16  16   BIT $17           ; N tests the raw ice attribute.
04:C7C6  16  16   BPL $04:C7DC
04:C7C8  16  16   LDA $A7,X
04:C7CA  16  16   CLC
04:C7CB  16  16   ADC #$0400        ; Add 1024, bounded above at that value in the ordinary range.
04:C7CE  16  16   CMP #$0400
04:C7D1  16  16   BMI $04:C7D6
04:C7D3  16  16   LDA #$0400
04:C7D6  16  16   STA $A7,X
04:C7D8  16  16   STZ $B4,X         ; Clear flat drift.
04:C7DA  16  16   BRA $04:C7E0
```

### 04:C7DC

Rightward quarter belt.

```asm
; Source    M   X   Instruction       Interpretation
04:C7DC  16  16   STZ $A7,X         ; Plain contact clears both terms.
04:C7DE  16  16   STZ $B4,X
04:C7E0  16  16   BIT $17           ; Re-read raw bit six into V.
04:C7E2  16  16   BVC $04:C7F7
04:C7E4  16  16   LDA $04,X
04:C7E6  16  16   CLC
04:C7E7  16  16   ADC #$0100        ; Add $0100 subpixels.
04:C7EA  16  16   STA $04,X
04:C7EC  16  16   SEP #$20
04:C7EE   8  16   LDA $06,X
04:C7F0   8  16   ADC #$00          ; Propagate low-word carry.
04:C7F2   8  16   STA $06,X
04:C7F4   8  16   JSR $C1E5         ; Check the new side position before returning one.
04:C7F7   8  16   SEP #$20
04:C7F9   8  16   LDA #$01
04:C7FB   8  16   RTS
```

### 04:C7FC

Local miss.

```asm
; Source    M   X   Instruction       Interpretation
04:C7FC   8  16   LDA #$00          ; A zero, Z set. No snap or drift write.
04:C7FE   8  16   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-terrain-motion.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-service-04c0f7.md`
- `docs/parity/native-code/x3/x3-shared-04c469.md`
- `docs/parity/native-code/x3/x3-shared-3cb069.md`
- `docs/parity/native-materials/x3.md`
- `docs/parity/native-code/x1/x1-terrain-slopes.md`
- `docs/parity/native-code/x2/x2-terrain-slopes.md`
- `XSharpShared/Engine/Collision/SnesSlopeSurface.cs`
- `XSharpShared/Engine/Collision/CollisionData.cs`
- `XSharp/Engine/Entities/PlayerTerrainMotion.cs`
- `XSharp/Engine/Entities/PlayerSlopeContact.cs`
- `XSharp.Tests/PlayerTerrainMotionTests.cs`

## Open questions

- Regression. test_x3_slope_motion.py checks all twelve slopes, including artificial flag combinations and boundaries. At an injected top of $FFF0 shape five consumes carry from the sum with 16 even when k is nonzero. The ordinary height identity should be applied only where this addition does not wrap.
- ice_slope_runs expands the real X3 stage 2 foreground and runs $00:D957 with no input and a supplied standing player. Two independent starts have floor bit four, zero velocities, X fraction 64 and Y fraction 128. The integer positions are (872,665) on $8A for positive motion and (3288,1513) on $86 for negative motion. Descriptor $06:B404 supplies a last included foot offset of 16. For comparison with an exclusive collision bottom use Y+17.
- With zero initial drift the first visit has no displacement. The late $00:D9F7 terrain service writes ±1024. A separate setup first executes that service once. In this second case the first six visits move by (±1016,+256) subpixels. Each visit runs $04:B876, $B892, $B8AC and $B8DE before the next collision. Player action remains zero, velocity unchanged. The first case produces the same positions a visit later.
- With initial sampling the rightward run reaches material $BB at visit six with flat term 1016. Visit seven moves 1001, then the flat term loses 15 per visit. The leftward run needs one extra horizontal step of −1016 on visit seven before $BB takes over. Visit eight moves −999 and the magnitude loses 17 per visit. Both keep floor support. This confirms the unequal flat decay from the earlier static review after actual slope transfers.
- XSharp. Compare PlayerTerrainMotion.IceDisplacement and SurfaceIceKeepsMomentumAfterReleasingTheDirection against the 17-unit negative decay. Its positive 15-unit case agrees with the sampled native transfer. Distinguish the presence of a prior terrain pass before interpreting the first motion update. Starting with only a supplied floor flag and starting with the drift already armed differ by one visit. The probes do not model full stage entry or verify display frames.
