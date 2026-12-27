# X1 — Spark Mandrill running punch, stationary fallback and impact gates

X1 USA v1.0, $88:A068 at headerless file offset $042068. Type 3 actor $31 enters combat action offset $04 through $88:9D78 and the $88:9E30 table word. The shared $88:A059 dispatch reaches the four substates here. The fifth, recovery at $88:A15E, and the outer post-action damage interrupts remain in x1-spark-mandrill. Execute in byte A and byte indices with D at the boss record ($0E68 in the tests), DBR=$86. The paired stage 06 probes use the real event 94 entrance and map, a fixed camera and player invulnerability. They follow the actor through the first choice request, independently of defeat. The temporary pointer and the actual geometry start five bytes apart. Direct observation of the side and floor operands corrects the earlier interpretation of the literal at $88:A0DD. See native_mandrill_dash for the measured wall timing in both directions.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Spark Mandrill direct page | +$03 | 1 | Even action substate. Values 0, 2, 4, 6 and 8 select the five table words. | `88:A0C0`, `88:A0C5`, `88:A0F5`, `88:A117`, `88:A139` |
| Spark Mandrill direct page | +$0F | 1 | Post-advance marker. Running checks sign. Stationary checks nonzero. | `88:A0D2`, `88:A111` |
| Spark Mandrill direct page | +$11 | 1 | Facing bit 6. Equality with the player selects positive X. | `88:A06E`, `88:A0AC` |
| Spark Mandrill direct page | +$1A | 2 | Horizontal velocity in signed subpixels, loaded only for the moving choice. | `88:A0BA`, `88:A0D6` |
| Spark Mandrill direct page | +$20 | 2 | Descriptor offset, overwritten by the outer body action before the weapon check. | `88:A0DF`, `88:A104`, `88:A127` |
| Spark Mandrill direct page | +$29 | 2 | Signed probe offsets X and Y. Y is zero in all three admission probes. | `88:A06C`, `88:A078`, `88:A08A`, `88:A09C` |
| Spark Mandrill direct page | +$2B | 1 | Bits 0 and 1 identify side contact after the terrain sweep. | `88:A0E7` |
| Spark Mandrill direct page | +$34 | 1 | Impact countdown 30 followed by 32 recovery visits. | `88:A0F9`, `88:A11B`, `88:A133`, `88:A143` |
| Low WRAM | $0C32 | 1 | Player delay gate. A nonzero value prevents the state request. | `88:A146` |
| Low WRAM | $0C06 | 1 | Player contact byte. At least one of the two low bits must be set. | `88:A14B` |
| Low WRAM | $0C2F | 1 | Player status. Only the sign bit is tested here. | `88:A152` |
| Low WRAM | $0C2D | 1 | Duration 32 sent through the state request, independently of the remaining impact countdown. | `88:A159` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `88:A05E` | `68 A0` | `88` | `88:A068` | `88:A05B` | Resolve facing and test the three forward samples. |
| `88:A060` | `CE A0` | `88` | `88:A0CE` | `88:A05B` | Moving punch windup and subsequent strides. |
| `88:A062` | `0D A1` | `88` | `88:A10D` | `88:A05B` | Stationary punch. |
| `88:A064` | `22 A1` | `88` | `88:A122` | `88:A05B` | Impact and possible player stagger. |
| `88:A069` | `9B AC 84` | encoded | `84:AC9B` | `88:A068` | Resolve facing from the player integer X. Equality faces right. |
| `88:A07B` | `A0 90 84` | encoded | `84:90A0` | `88:A07A` | Map sample through the ordinary actor adapter. |
| `88:A08D` | `A0 90 84` | encoded | `84:90A0` | `88:A08C` | Read the next map cell, possibly the same as the final sample. |
| `88:A09F` | `A0 90 84` | encoded | `84:90A0` | `88:A09E` | Read the third material. |
| `88:A0A9` | `07 8F 84` | encoded | `84:8F07` | `88:A0A8` | Start sequence $0A. |
| `88:A0CA` | `07 8F 84` | encoded | `84:8F07` | `88:A0C9` | Initialize sequence $10. |
| `88:A0CF` | `EA 8E 84` | encoded | `84:8EEA` | `88:A0CE` | Advance even on stationary windup visits. |
| `88:A0D7` | `3E 82 82` | encoded | `82:823E` | `88:A0D6` | Add the velocity to the 24-bit horizontal coordinate. |
| `88:A0E4` | `BE 91 84` | encoded | `84:91BE` | `88:A0E3` | Resolve terrain including side correction. |
| `88:A0F0` | `07 8F 84` | encoded | `84:8F07` | `88:A0EF` | Select impact sequence $0B. |
| `88:A0FC` | `11 A3 84` | encoded | `84:A311` | `88:A0FB` | A still contains 30. Request horizontal shake and continue into the fist test. |
| `88:A109` | `03 9B 84` | encoded | `84:9B03` | `88:A108` | Submit the fist. The outer action caller will restore a pose-specific body descriptor. |
| `88:A10E` | `EA 8E 84` | encoded | `84:8EEA` | `88:A10D` | Advance the stationary animation. |
| `88:A11E` | `11 A3 84` | encoded | `84:A311` | `88:A11D` | Request horizontal shake and return. |
| `88:A12C` | `03 9B 84` | encoded | `84:9B03` | `88:A12B` | The last impact visit still tests contact. |
| `88:A130` | `EA 8E 84` | encoded | `84:8EEA` | `88:A12F` | Advance the current animation. |
| `88:A13E` | `07 8F 84` | encoded | `84:8F07` | `88:A13D` | Start sequence zero. |
| `88:A15A` | `08 A0 84` | encoded | `84:A008` | `88:A159` | Write $20 to $0C2D and select player state $36, substate zero. |
| `88:A0DD` | `D1 CF` | `86` | `86:CFD1` | `88:A0DC` | The absolute Y operands read +5..9 at $86:CFD6..CFDA, file $034FD6..034FDA. Center (−24,−4), half-extents (24,7), corner inset 3. The three possible wall Y offsets are −4, −8 and 0. Bit 6 of +$11 mirrors the horizontal center. |
| `88:A102` | `D6 CF` | `86` | `86:CFD6` | `88:A101` | Fist center left offset -24, vertical offset -4. Half extents 24 and 7. A right-facing test mirrors the center. |
| `88:A125` | `D6 CF` | `86` | `86:CFD6` | `88:A124` | Fist center left offset -24, vertical offset -4. Half extents 24 and 7. A right-facing test mirrors the center. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 88:A05B

Shared jump instruction after loading +$03. Only the first four entries are additional here.

```asm
; Source    M   X   Instruction       Interpretation
88:A05B   8   8   JMP ($A05E,X)     ; Indexed indirect JMP in PBR $88. Each handler returns through the existing action JSR.
```

### 88:A068

Substate 0. Stop on the first raw material at least $34. The offsets are signed bytes.

```asm
; Source    M   X   Instruction       Interpretation
88:A068   8   8   JSL $84AC9B       ; Resolve facing from the player integer X. Equality faces right.
88:A06C   8   8   STZ $2A           ; Probe at the actor Y by clearing the vertical offset.
88:A06E   8   8   LDA $11
88:A070   8   8   ASL A
88:A071   8   8   ASL A             ; Shift the facing bit into carry.
88:A072   8   8   LDA #$22          ; LDA keeps C. Start with +34.
88:A074   8   8   BCS $88:A078      ; Carry set uses the positive sign.
88:A076   8   8   LDA #$DE          ; Otherwise use -34.
88:A078   8   8   STA $29           ; Write the first signed X offset.
88:A07A   8   8   JSL $8490A0       ; Map sample through the ordinary actor adapter.
88:A07E   8   8   CMP #$34          ; Unsigned full-byte comparison. Bit 7 alone also blocks.
88:A080   8   8   BCS $88:A0C3      ; When blocked, jump directly to animation 16.
88:A082   8   8   LDA #$32          ; Prepare +50.
88:A084   8   8   LDX $29           ; Recover the prior sign from +$29.
88:A086   8   8   BPL $88:A08A
88:A088   8   8   LDA #$CE          ; Use -50 on the left.
88:A08A   8   8   STA $29           ; Publish the second offset.
88:A08C   8   8   JSL $8490A0       ; Read the next map cell, possibly the same as the final sample.
88:A090   8   8   CMP #$34
88:A092   8   8   BCS $88:A0C3      ; Skip the last sample on carry set.
88:A094   8   8   LDA #$38          ; Prepare +56.
88:A096   8   8   LDX $29           ; Reuse the second offset sign.
88:A098   8   8   BPL $88:A09C
88:A09A   8   8   LDA #$C8          ; Use -56 on the left.
88:A09C   8   8   STA $29           ; Keep the last tested signed offset.
88:A09E   8   8   JSL $8490A0       ; Read the third material.
88:A0A2   8   8   CMP #$34
88:A0A4   8   8   BCS $88:A0C3      ; A carry-clear result permits the moving route.
```

### 88:A0A6

Commit to a moving punch without translating on this visit.

```asm
; Source    M   X   Instruction       Interpretation
88:A0A6   8   8   LDA #$0A
88:A0A8   8   8   JSL $848F07       ; Start sequence $0A.
88:A0AC   8   8   LDA $11
88:A0AE   8   8   ASL A
88:A0AF   8   8   ASL A             ; Extract the facing bit again.
88:A0B0   8   8   REP #$20          ; Widen A only. Carry still selects the sign.
88:A0B2  16   8   LDA #$0400        ; Positive four pixels per movement step.
88:A0B5  16   8   BCS $88:A0BA
88:A0B7  16   8   LDA #$FC00        ; Negative four pixels.
88:A0BA  16   8   STA $1A           ; Store both signed velocity bytes.
88:A0BC  16   8   SEP #$20          ; Restore byte A before the substate store.
88:A0BE   8   8   LDA #$02
88:A0C0   8   8   STA $03           ; Substate 2 starts on the next action visit.
88:A0C2   8   8   RTS
```

### 88:A0C3

Blocked route. The previous velocity word is retained but unused.

```asm
; Source    M   X   Instruction       Interpretation
88:A0C3   8   8   LDA #$04
88:A0C5   8   8   STA $03           ; Select stationary substate 4.
88:A0C7   8   8   LDA #$10
88:A0C9   8   8   JSL $848F07       ; Initialize sequence $10.
88:A0CD   8   8   RTS
```

### 88:A0CE

Substate 2. Advance first. A negative marker permits a four-pixel stride.

```asm
; Source    M   X   Instruction       Interpretation
88:A0CE   8   8   JSL $848EEA       ; Advance even on stationary windup visits.
88:A0D2   8   8   LDA $0F           ; Test the resulting marker.
88:A0D4   8   8   BPL $88:A0FF      ; Without the sign bit still run the fist test below.
88:A0D6   8   8   JSL $82823E       ; Add the velocity to the 24-bit horizontal coordinate.
88:A0DA   8   8   REP #$20          ; Use a word for the temporary terrain descriptor.
88:A0DC  16   8   LDA #$CFD1
88:A0DF  16   8   STA $20           ; M16. Install $CFD1 at +$20. It is a base pointer. The terrain fields begin at +5 within this record.
88:A0E1  16   8   SEP #$20
88:A0E3   8   8   JSL $8491BE       ; $84:91BE selects D=0 and X=the caller slot. With DBR $86, M8/X16 and Y=$CFD1, $84:92BB reads $86:CFD6. The mirrored horizontal center and width give side offset −48 or +48. The primary Y offset is −4.
88:A0E7   8   8   LDA $2B
88:A0E9   8   8   AND #$03          ; Only low contact bits 0 and 1 indicate a wall. The real leftward dash sets bit 1 on visit 470. X changes from 7488 to 7484 and back before this mask.
88:A0EB   8   8   BEQ $88:A0FF      ; No wall skips the impact setup.
88:A0ED   8   8   LDA #$0B
88:A0EF   8   8   JSL $848F07       ; Select impact sequence $0B.
88:A0F3   8   8   LDA #$06
88:A0F5   8   8   STA $03           ; Enter impact substate 6.
88:A0F7   8   8   LDA #$1E
88:A0F9   8   8   STA $34           ; Load 30 visits.
88:A0FB   8   8   JSL $84A311       ; A still contains 30. Request horizontal shake and continue into the fist test.
```

### 88:A0FF

Moving punch contact, before the outer body test.

```asm
; Source    M   X   Instruction       Interpretation
88:A0FF   8   8   REP #$20
88:A101  16   8   LDA #$CFD6
88:A104  16   8   STA $20           ; Replace the descriptor base with $86:CFD6. The first four bytes shared with the terrain shape are now the fist rectangle. Its fifth byte matters only in the preceding terrain pass here.
88:A106  16   8   SEP #$20
88:A108   8   8   JSL $849B03       ; Submit the fist. The outer action caller will restore a pose-specific body descriptor.
88:A10C   8   8   RTS
```

### 88:A10D

Substate 4. Stationary punch uses any nonzero marker and omits the extra fist test.

```asm
; Source    M   X   Instruction       Interpretation
88:A10D   8   8   JSL $848EEA       ; Advance the stationary animation.
88:A111   8   8   LDA $0F
88:A113   8   8   BEQ $88:A121      ; A zero marker keeps waiting.
88:A115   8   8   LDA #$06
88:A117   8   8   STA $03           ; A positive one is sufficient to enter impact.
88:A119   8   8   LDA #$1E
88:A11B   8   8   STA $34           ; Start the same 30-visit timer.
88:A11D   8   8   JSL $84A311       ; Request horizontal shake and return.
88:A121   8   8   RTS
```

### 88:A122

Substate 6. Check the fist and advance before consuming one impact visit.

```asm
; Source    M   X   Instruction       Interpretation
88:A122   8   8   REP #$20
88:A124  16   8   LDA #$CFD6        ; Use the temporary fist pointer again.
88:A127  16   8   STA $20
88:A129  16   8   SEP #$20
88:A12B   8   8   JSL $849B03       ; The last impact visit still tests contact.
88:A12F   8   8   JSL $848EEA       ; Advance the current animation.
88:A133   8   8   DEC $34           ; Decrement the impact countdown.
88:A135   8   8   BNE $88:A146      ; Only remaining visits may request stagger.
88:A137   8   8   LDA #$08
88:A139   8   8   STA $03           ; Select the already-reviewed recovery substate 8.
88:A13B   8   8   LDA #$00
88:A13D   8   8   JSL $848F07       ; Start sequence zero.
88:A141   8   8   LDA #$20
88:A143   8   8   STA $34           ; Recover for 32 visits before the next choice.
88:A145   8   8   RTS
```

### 88:A146

Only non-final impact visits can request a 32-visit player state.

```asm
; Source    M   X   Instruction       Interpretation
88:A146   8   8   LDA $0C32
88:A149   8   8   BNE $88:A15D      ; Reject a nonzero $0C32.
88:A14B   8   8   LDA $0C06
88:A14E   8   8   AND #$03          ; Extract player side-contact bits.
88:A150   8   8   BEQ $88:A15D      ; A vertical contact alone is insufficient.
88:A152   8   8   LDA $0C2F
88:A155   8   8   BMI $88:A15D      ; Reject $0C2F with its sign bit set.
88:A157   8   8   LDA #$20
88:A159   8   8   JSL $84A008       ; Write $20 to $0C2D and select player state $36, substate zero.
88:A15D   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-spark-mandrill.md`
- `docs/parity/native-code/x1/x1-shared-88a334.md`
- `docs/parity/native-code/x1/x1-service-8490a0.md`
- `docs/parity/native-code/x1/x1-service-84a333.md`
- `docs/parity/native-code/x1/x1-actor-62.md`
- `docs/parity/native-code/x1/x1-pool-f793-00.md`
- `tools/parity/test_x1_boss_victory.py`
- `XSharp.Bosses.X1/Mandrill.cs`
- `XSharp.Bosses.X1/Controllers/SparkMandrillControl.cs`
- `XSharp.Bosses.X1/Controllers/MandrillContact.cs`
- `XSharp.Tests/X1SparkMandrillControlTests.cs`
- `XSharpShared/Engine/Players/X2/X2BusterControl.cs`
- `tools/parity/test_x1_mandrill_rush.py`
- `tools/parity/test_x1_mandrill_shape.py`
- `tools/parity/native_mandrill_dash.py`
- `XSharp.Tests/X1MandrillAtlasTests.cs`
- `XSharpShared/Engine/Enemies/X1/X1EnemyTerrain.cs`

## Open questions

- Regression case. Visit 430 at (7632,930) with player X=7576 accepts all three samples. The first movement is visit 434. Visit 469 ends at X=7488, then visit 470 attempts one more stride and resolves the side hit at the same X. Shake starts at 470, recovery at 500, and the next choice at 532. A tie at X=7632 faces the other way and fails the first probe. This version stays in place with impact at 460, recovery at 490 and choice at 522.
- The isolated fist test with player descriptor $A552 and boss (128,128) accepts player X within 30 pixels of 104 or 152 depending on facing and Y within 21 of 125, both inclusive. Tests stop at the hit branch before damage. They do not establish every potential victim or the result of simultaneous body and weapon contacts.
- SparkMandrillControl tests the same raw thresholds and distinguishes marker sign from nonzero. MandrillContact provides the same mirrored rectangles and the managed Intersects predicate includes both edges. The engine samples all three materials up front and additionally requires CanBeCapturedBy and TryCapture for stagger. No independent runtime result for occupied capture ownership or repeated player requests is inferred.
- The previous annotation read the five bytes at the literal base, as does X1MandrillAtlasTests.ContactAndWeaponRowsMatchTheSource. MandrillContact.Collider(DashRun) returns (−29,−28,12,15,0). The original Y-indexed loads select (−24,−4,24,7,3) instead. The two first side samples on visit 434 are (7580,926) in the native path and (7587,902) in the .NET path.
- The original entrance with fixed target X 7576 hits the left wall at visit 470, X 7488. The .NET controller and production terrain methods reach X 7481 on visit 471. A relocated rightward control from X 7504 toward 7560 hits at 461 and X 7615, against 463 and X 7622 in .NET. The stationary tie remains at X 7632 and starts the shake on 460 in both cases.
- Substituting only the five observed fields in the isolated Resolve call aligns all 147 recorded controller visits across these three cases. Both sides retain the original action and animation logic. The .NET fixture supplies the first dash state, target X and the 85 checked map cells. Neither setup tests the full room scheduler, damage or final camera display.
