# X3 — Four half slopes, strict depth and separate horizontal effects

$04:C627 (headerless file offset $024627). The first four slopes require the center probe and v greater than H. For u in 1..16 set k=floor(u/2). In material order the heights are 16−k, 8−k, 8+k and k. An accepted ordinary contact writes tile top plus H minus one minus the nominal foot offset, retaining the fraction. Bit seven of the material controls slope drift. Bit six independently shifts X by 288 subpixels and rechecks the side. Enter through $04:C537 in binary M8 X16 with DBR=$06, D=0, the actor index saved in $2C and the doubled low six material bits in X. The player late terrain pass sets $1F2E to $80. The handler returns byte A with Z set for a miss or clear for support. The caller publishes bit two after the return. The tests use the X3 USA image and separate forced material inputs from ordinary foregrounds.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Scratch | $08 | 1 | High bit set only on the first probe. The low seven bits preserve extra probe depth. | `04:C627` |
| Scratch | $0C | 1 | One-based local horizontal sample u=(worldX & 15)+1. | `04:C62E` |
| Scratch | $0E | 1 | One-based local vertical sample v=(worldY & 15)+1 or $80 after center redispatch from a base. | `04:C638` |
| Scratch | $18 | 1 | Raw material. BIT $17 in M16 copies bit seven of this byte to N and bit six to V. | `04:C68F` |
| Actor | +$08 | 2 | Integer Y. Keep the fraction at +$07 unchanged. | `04:C669` |
| Actor | +$04 | 3 | Subpixel X. The high byte receives the sign extension plus carry from the low word. | `04:C699` |
| Actor | +$A7 | 2 | Signed slope drift in units of 1/256 pixel. Updated only with a nonzero player context. | `04:C685` |
| Actor | +$B4 | 2 | Separate flat drift cleared on an accepted slope in player context. | `04:C687` |
| Scratch | $02 | 2 | Saved nominal foot offset. The X3 dispatcher sign extends a negative byte. | `04:C667`, `04:C6D2` |
| Scratch | $0A | 2 | Sample Y aligned down to a 16-pixel boundary. | `04:C65E`, `04:C6CE` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:C555` | `27 C6` | `04` | `04:C627` | `04:C537` | $01. Height 16−k. |
| `04:C557` | `3F C6` | `04` | `04:C63F` | `04:C537` | $02. Height 8−k. |
| `04:C559` | `AB C6` | `04` | `04:C6AB` | `04:C537` | $03. Height 8+k. |
| `04:C55B` | `BD C6` | `04` | `04:C6BD` | `04:C537` | $04. Height k. |
| `04:C62C` | `16 C7` | `04` | `04:C716` | `04:C62B` | Return zero. |
| `04:C63D` | `16 C7` | `04` | `04:C716` | `04:C63C` | Return zero. |
| `04:C644` | `16 C7` | `04` | `04:C716` | `04:C643` | Return zero. |
| `04:C658` | `16 C7` | `04` | `04:C716` | `04:C657` | Return zero. |
| `04:C6A4` | `E5 C1` | `04` | `04:C1E5` | `04:C6A3` | Repeat the side probe after horizontal displacement. |
| `04:C70F` | `E5 C1` | `04` | `04:C1E5` | `04:C70E` | Repeat the side probe after horizontal displacement. |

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

### 04:C627

Upper descending-height pair, shape one.

```asm
; Source    M   X   Instruction       Interpretation
04:C627   8  16   LDA $08           ; Only bit seven permits this shape. Edge probes are rejected before drift or position writes.
04:C629   8  16   BMI $04:C62E
04:C62B   8  16   JMP $C716
```

### 04:C62E

Compute and compare the first height.

```asm
; Source    M   X   Instruction       Interpretation
04:C62E   8  16   LDA $0C           ; Use u in 1..16.
04:C630   8  16   LSR A
04:C631   8  16   STA $00           ; Store k, with $01 cleared by the caller.
04:C633   8  16   LDA #$10
04:C635   8  16   SEC
04:C636   8  16   SBC $00           ; H=16−k.
04:C638   8  16   CMP $0E
04:C63A   8  16   BCC $04:C65A      ; Carry clear means H < v. Equality rejects.
04:C63C   8  16   JMP $C716
```

### 04:C63F

Shape two center gate.

```asm
; Source    M   X   Instruction       Interpretation
04:C63F   8  16   LDA $08
04:C641   8  16   BMI $04:C646      ; Same center condition.
04:C643   8  16   JMP $C716
```

### 04:C646

Second height.

```asm
; Source    M   X   Instruction       Interpretation
04:C646   8  16   LDA $0C
04:C648   8  16   LSR A
04:C649   8  16   CLC
04:C64A   8  16   ADC #$08          ; Store k+8 rather than k.
04:C64C   8  16   STA $00
04:C64E   8  16   LDA #$10
04:C650   8  16   SEC
04:C651   8  16   SBC $00           ; H=8−k after the subtraction.
04:C653   8  16   CMP $0E
04:C655   8  16   BCC $04:C65A      ; Share the negative-X contact path.
04:C657   8  16   JMP $C716
```

### 04:C65A

Shapes one and two snap, then apply the ice test.

```asm
; Source    M   X   Instruction       Interpretation
04:C65A   8  16   REP #$21          ; Word A and C clear. X remains a word.
04:C65C  16  16   LDX $2C           ; Recover the actor from page zero.
04:C65E  16  16   LDA $0A
04:C660  16  16   ADC #$000F        ; Add 15 rather than 16 and then set carry explicitly before both subtractions.
04:C663  16  16   SEC
04:C664  16  16   SBC $00
04:C666  16  16   SEC
04:C667  16  16   SBC $02           ; Subtract the sign-extended ordinary foot offset. The probe extension is absent here.
04:C669  16  16   STA $08,X         ; Set only integer Y.
04:C66B  16  16   LDA $1F2E
04:C66E  16  16   AND #$00FF        ; The high byte read beside $1F2E has no effect.
04:C671  16  16   BEQ $04:C68F
04:C673  16  16   BIT $17           ; If the raw material lacks bit seven, clear both drift words in player context.
04:C675  16  16   BPL $04:C68B
04:C677  16  16   LDA $A7,X
04:C679  16  16   CLC
04:C67A  16  16   ADC #$FC00        ; Add minus 1024. The ordinary operating range is minus 1024 through 1024.
04:C67D  16  16   CMP #$FC00
04:C680  16  16   BPL $04:C685      ; Branch on N after the comparison. This is a one-sided limit at minus 1024 in that range.
04:C682  16  16   LDA #$FC00
04:C685  16  16   STA $A7,X
04:C687  16  16   STZ $B4,X         ; Always clear flat drift after a player ice update.
04:C689  16  16   BRA $04:C68F
```

### 04:C68B

Negative half-slope belt and return.

```asm
; Source    M   X   Instruction       Interpretation
04:C68B  16  16   STZ $A7,X         ; Plain material with active player effects.
04:C68D  16  16   STZ $B4,X
04:C68F  16  16   BIT $17           ; A word BIT tests bit six of $18 even if $1F2E is zero.
04:C691  16  16   BVC $04:C6A6
04:C693  16  16   LDA $04,X
04:C695  16  16   CLC
04:C696  16  16   ADC #$FEE0        ; Minus $0120 in the low X word.
04:C699  16  16   STA $04,X
04:C69B  16  16   SEP #$20
04:C69D   8  16   LDA $06,X
04:C69F   8  16   ADC #$FF          ; Sign extension plus carry into high X.
04:C6A1   8  16   STA $06,X
04:C6A3   8  16   JSR $C1E5         ; Check the new side position before reporting support. This call returns to word A.
04:C6A6   8  16   SEP #$20
04:C6A8   8  16   LDA #$01          ; Low A one clears N and Z. Carry and overflow depend on the path.
04:C6AA   8  16   RTS
```

### 04:C6AB

Shape three adds eight.

```asm
; Source    M   X   Instruction       Interpretation
04:C6AB   8  16   LDA $08
04:C6AD   8  16   BPL $04:C716      ; A clear center bit branches to the shared zero return.
04:C6AF   8  16   LDA $0C
04:C6B1   8  16   LSR A
04:C6B2   8  16   CLC
04:C6B3   8  16   ADC #$08          ; H=8+k.
04:C6B5   8  16   STA $00
04:C6B7   8  16   CMP $0E
04:C6B9   8  16   BCS $04:C716      ; Reject equality and shallower samples.
04:C6BB   8  16   BRA $04:C6CA
```

### 04:C6BD

Shape four and the common positive half-slope contact.

```asm
; Source    M   X   Instruction       Interpretation
04:C6BD   8  16   LDA $08
04:C6BF   8  16   BPL $04:C716
04:C6C1   8  16   LDA $0C
04:C6C3   8  16   LSR A
04:C6C4   8  16   STA $00           ; H=k.
04:C6C6   8  16   CMP $0E
04:C6C8   8  16   BCS $04:C716
04:C6CA   8  16   REP #$21          ; Clear carry once before adding the height.
04:C6CC  16  16   LDX $2C
04:C6CE  16  16   LDA $0A
04:C6D0  16  16   ADC $00           ; The carry into the following SBC is normally clear and accounts for the minus one.
04:C6D2  16  16   SBC $02           ; Do not insert SEC here. If tile top plus H wraps at 16 bits the extra minus one disappears.
04:C6D4  16  16   STA $08,X
04:C6D6  16  16   LDA $1F2E
04:C6D9  16  16   AND #$00FF
04:C6DC  16  16   BEQ $04:C6FA
04:C6DE  16  16   BIT $17           ; Use material bit seven only in the player context.
04:C6E0  16  16   BPL $04:C6F6
04:C6E2  16  16   LDA $A7,X
04:C6E4  16  16   CLC
04:C6E5  16  16   ADC #$0400        ; Add $0400 to signed slope drift.
04:C6E8  16  16   CMP #$0400
04:C6EB  16  16   BMI $04:C6F0      ; Keep a result below $0400 in the ordinary range.
04:C6ED  16  16   LDA #$0400
04:C6F0  16  16   STA $A7,X
04:C6F2  16  16   STZ $B4,X         ; Clear the independent flat term.
04:C6F4  16  16   BRA $04:C6FA
```

### 04:C6F6

Positive half-slope belt and return.

```asm
; Source    M   X   Instruction       Interpretation
04:C6F6  16  16   STZ $A7,X         ; Plain contact clears both terms.
04:C6F8  16  16   STZ $B4,X
04:C6FA  16  16   BIT $17           ; V comes from the material flag.
04:C6FC  16  16   BVC $04:C711
04:C6FE  16  16   LDA $04,X
04:C700  16  16   CLC
04:C701  16  16   ADC #$0120        ; Add 288 subpixels.
04:C704  16  16   STA $04,X
04:C706  16  16   SEP #$20
04:C708   8  16   LDA $06,X
04:C70A   8  16   ADC #$00          ; Propagate carry.
04:C70C   8  16   STA $06,X
04:C70E   8  16   JSR $C1E5         ; Repeat the side check before the caller sets floor contact.
04:C711   8  16   SEP #$20
04:C713   8  16   LDA #$01          ; A one, Z clear.
04:C715   8  16   RTS
```

### 04:C716

Shared miss.

```asm
; Source    M   X   Instruction       Interpretation
04:C716   8  16   LDA #$00          ; A low zero and Z set. The outer handler can try another probe.
04:C718   8  16   RTS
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

- Regression. test_x3_slope_motion.py checks equality, one deeper and corner rejection at all sixteen columns, including forced v=0 or 17 at the boundary of the ordinary domain. On shapes one through four the sign of the ice and belt changes between two and three. Tests combine both flags, vary the drift sign and disable player effects independently of the belt.
- Cross-title execution. The shared controlled actor record sees matching heights and belt steps in X1, X2 and X3. With a bit-seven material, X1 leaves the observed +$A7 and +$B4 words alone, X2 changes +$A7 only, X3 also clears +$B4. For a supplied nominal offset $FB, shape one at u=9, v=13 and tile top 512, X1 $84:95F4 clears the high byte and returns Y=272. X2 and X3 sign extend and return 528. No ordinary negative foot descriptor is assumed.
- XSharp. SnesSlopeSurface.TryGetHeight agrees at all ordinary columns. The extra correction range check in PlayerSlopeContact.TrySampleSlope is separate from native v > H. PlayerTerrainMotion.ConveyorDisplacement includes the quarter belts only among the slopes. The flag-six half slopes and artificial top $FFF0 cases are instruction tests. The surveyed X3 foreground rows have no flagged half belts, so these do not demonstrate a retail-stage motion difference.
