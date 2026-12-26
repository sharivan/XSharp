# X3 — Upper and lower nonblocking materials write the player’s next fall parameters

$04:C469 (headerless file offset $024469). Both vertical probes set motion parameters before returning zero to the contact dispatcher. A nonzero $1F2E enables the player writes. D is zero in the material handlers, X and Y are words, A is a byte and DBR is $06. The separate fall-controller sample uses D=$09D8, M16 X8 with binary arithmetic. It clamps the old velocity, then applies gravity and integrates on the same visit.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F2E | 1 | Temporary player context. Positive and negative bytes both enable writes here. | `00:D9F9`, `00:DA05`, `04:C469`, `04:C496`, `04:C5D3`, `04:C8BA` |
| Player | +$70 | 1 | Wet flag in bit zero at $0A48. | `04:C470`, `04:C49D`, `04:C5DA`, `04:C8C1` |
| Player | +$1E | 1 | Gravity at $09F6, unsigned subpixels per update squared. | `04:C475`, `04:C4A2`, `04:C5DF`, `04:C8C6`, `02:D6FC` |
| Player | +$5F | 2 | Pre-gravity limit at $0A37. Negative is downward. | `04:C47B`, `04:C4A8`, `04:C5E5`, `04:C8CC`, `04:8591` |
| Player | +$61 | 2 | Wall-slide velocity at $0A39, updated only by wet entries among these cases. | `04:C4AE`, `04:C8D2`, `04:8A11`, `04:8A15` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:C3E9` | `69 C4` | `04` | `04:C469` | `04:C3D0` | Material $00 after masking. |
| `04:C403` | `96 C4` | `04` | `04:C496` | `04:C3D0` | Material $0D after masking. |
| `04:C405` | `96 C4` | `04` | `04:C496` | `04:C3D0` | Material $0E after masking. |
| `04:C407` | `69 C4` | `04` | `04:C469` | `04:C3D0` | Material $0F after masking. |
| `04:C409` | `69 C4` | `04` | `04:C469` | `04:C3D0` | Material $10 after masking. |
| `04:C553` | `D3 C5` | `04` | `04:C5D3` | `04:C537` | Material $00 after masking. |
| `04:C56D` | `BA C8` | `04` | `04:C8BA` | `04:C537` | Material $0D after masking. |
| `04:C56F` | `BA C8` | `04` | `04:C8BA` | `04:C537` | Material $0E after masking. |
| `04:C571` | `D3 C5` | `04` | `04:C5D3` | `04:C537` | Material $0F after masking. |
| `04:C573` | `D3 C5` | `04` | `04:C5D3` | `04:C537` | Material $10 after masking. |
| `00:DA02` | `8A B5 04` | encoded | `04:B58A` | `00:DA01` | Player terrain pass. |
| `04:859A` | `6C B8` | `04` | `04:B86C` | `04:8599` | Vertical integration. |
| `04:B86D` | `F8 D6 02` | encoded | `02:D6F8` | `04:B86C` | Apply gravity and integrate. |
| `04:8A24` | `71 B8` | `04` | `04:B871` | `04:8A23` | Slide integration. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D9F7

Frame-service bracket.

```asm
; Source    M   X   Instruction       Interpretation
00:D9F7   8   8   LDA #$80
00:D9F9   8   8   STA $1F2E         ; Enable player-specific contact effects for the late terrain pass.
00:D9FC   8   8   LDX $1F2B
00:D9FF   8   8   BNE $00:DA05
00:DA01   8   8   JSL $04B58A       ; The helper selects D=$09D8 before the ordinary terrain entry.
00:DA05   8   8   STZ $1F2E         ; Disable the temporary player context even when the call was bypassed.
```

### 04:C3C4

Upper material dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:C3C4   8  16   STA $2E,X
04:C3C6   8  16   STX $2C
04:C3C8   8  16   AND #$3F          ; Strip material attributes, double the index and zero-extend through XBA.
04:C3CA   8  16   ASL A
04:C3CB   8  16   XBA
04:C3CC   8  16   LDA #$00
04:C3CE   8  16   XBA
04:C3CF   8  16   TAX
04:C3D0   8  16   JSR ($C3E9,X)     ; Program-bank table. The affected nonblocking entries return Z set.
04:C3D3   8  16   BEQ $04:C3E3
```

### 04:C535

Lower material dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:C535   8  16   LDX $28           ; X already holds twice the masked material after the load. Z set selects the no-support branch.
04:C537   8  16   JSR ($C553,X)
04:C53A   8  16   BEQ $04:C54D
```

### 04:C469

Upper dry samples.

```asm
; Source    M   X   Instruction       Interpretation
04:C469   8  16   LDA $1F2E         ; Any nonzero player context enables the side effects.
04:C46C   8  16   BEQ $04:C47E
04:C46E   8  16   LDA #$01
04:C470   8  16   TRB $0A48         ; Clear wet bit zero only.
04:C473   8  16   LDA #$40
04:C475   8  16   STA $09F6         ; Write gravity 64 without changing the adjacent byte.
04:C478   8  16   LDY #$FA80
04:C47B   8  16   STY $0A37         ; Store signed velocity bound minus 1408. The slide word at $0A39 is left alone.
04:C47E   8  16   LDA #$00          ; A low zero, N clear and Z set. Carry and overflow survive.
04:C480   8  16   RTS
```

### 04:C5D3

Lower dry samples.

```asm
; Source    M   X   Instruction       Interpretation
04:C5D3   8  16   LDA $1F2E         ; Any nonzero player context enables the side effects.
04:C5D6   8  16   BEQ $04:C5E8
04:C5D8   8  16   LDA #$01
04:C5DA   8  16   TRB $0A48         ; Clear wet bit zero only.
04:C5DD   8  16   LDA #$40
04:C5DF   8  16   STA $09F6         ; Write gravity 64 without changing the adjacent byte.
04:C5E2   8  16   LDY #$FA80
04:C5E5   8  16   STY $0A37         ; Store signed velocity bound minus 1408. The slide word at $0A39 is left alone.
04:C5E8   8  16   LDA #$00          ; A low zero, N clear and Z set. Carry and overflow survive.
04:C5EA   8  16   RTS
```

### 04:C496

Upper water and water surface.

```asm
; Source    M   X   Instruction       Interpretation
04:C496   8  16   LDA $1F2E         ; The ordinary nonplayer path only returns zero.
04:C499   8  16   BEQ $04:C4B1
04:C49B   8  16   LDA #$01
04:C49D   8  16   TSB $0A48         ; Set wet bit zero.
04:C4A0   8  16   LDA #$21
04:C4A2   8  16   STA $09F6         ; Select 33 subpixels of gravity.
04:C4A5   8  16   LDY #$FD40
04:C4A8   8  16   STY $0A37         ; Store minus 704 before gravity.
04:C4AB   8  16   LDY #$FF00
04:C4AE   8  16   STY $0A39         ; Store minus 256 for the separate slide controller.
04:C4B1   8  16   LDA #$00          ; No blocking contact. The sampler may try another horizontal position.
04:C4B3   8  16   RTS
```

### 04:C8BA

Lower water and water surface.

```asm
; Source    M   X   Instruction       Interpretation
04:C8BA   8  16   LDA $1F2E         ; The ordinary nonplayer path only returns zero.
04:C8BD   8  16   BEQ $04:C8D5
04:C8BF   8  16   LDA #$01
04:C8C1   8  16   TSB $0A48         ; Set wet bit zero.
04:C8C4   8  16   LDA #$21
04:C8C6   8  16   STA $09F6         ; Select 33 subpixels of gravity.
04:C8C9   8  16   LDY #$FD40
04:C8CC   8  16   STY $0A37         ; Store minus 704 before gravity.
04:C8CF   8  16   LDY #$FF00
04:C8D2   8  16   STY $0A39         ; Store minus 256 for the separate slide controller.
04:C8D5   8  16   LDA #$00          ; No blocking contact. The sampler may try another horizontal position.
04:C8D7   8  16   RTS
```

### 04:8591

Fall controller using the stored bound.

```asm
; Source    M   X   Instruction       Interpretation
04:8591  16   8   LDA $5F
04:8593  16   8   CMP $1C           ; Compare signed upward speeds within their normal range.
04:8595  16   8   BMI $04:8599
04:8597  16   8   STA $1C           ; If the descending speed is at least the limit, replace it before integration.
04:8599  16   8   JSR $B86C         ; The player wrapper calls $02:D6F8 in word mode.
04:859C  16   8   JSR $B540         ; The controlled velocity probe stops before this additional horizontal adjustment.
```

### 04:B86C

Fall wrapper.

```asm
; Source    M   X   Instruction       Interpretation
04:B86C  16   8   JSL $02D6F8       ; The integration service preserves caller widths.
04:B870  16   8   RTS
```

### 02:D6F8

Vertical arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
02:D6F8  16   8   PHP
02:D6F9  16   8   REP #$20
02:D6FB  16   8   SEC               ; Compute the negative of gravity minus upward speed.
02:D6FC  16   8   LDA $1E
02:D6FE  16   8   AND #$00FF        ; Mask the gravity byte independently of +$1F.
02:D701  16   8   SBC $1C
02:D703  16   8   EOR #$FFFF
02:D706  16   8   INC A
02:D707  16   8   STA $1C           ; Store before changing position. Terminal displacement includes the final gravity increment.
```

### 04:8A11

Separate wall-slide branch.

```asm
; Source    M   X   Instruction       Interpretation
04:8A11   8   8   LDA $61           ; Copy +$61 and +$62 to the upward speed.
04:8A13   8   8   STA $1C
04:8A15   8   8   LDA $62
04:8A17   8   8   STA $1D
04:8A19   8   8   LDA $77
04:8A1B   8   8   BEQ $04:8A23
04:8A1D   8   8   DEC $77           ; A pending delay suppresses the copied velocity for this visit.
04:8A1F   8   8   STZ $1C
04:8A21   8   8   STZ $1D
04:8A23   8   8   JSR $B871         ; Use the position-only wrapper.
```

## Sources

- `docs/parity/native-code/x3/x3-service-04c0f7.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-air-dash.md`
- `docs/parity/native-code/x3/x3-wall-contact.md`
- `docs/parity/native-code/x3/x3-checkpoint-loader.md`
- `docs/parity/native-code/x3/x3-actor-39.md`
- `docs/parity/native-code/x3/x3-terrain-motion.md`
- `XSharpShared/Engine/Consts.cs`
- `XSharpShared/Engine/PlayerPhysicsProfile.cs`
- `XSharpShared/Engine/MegaManX3PhysicsProfile.cs`
- `XSharp/Engine/Entities/Player.cs`

## Open questions

- Regression. test_x3_collision_dynamic.py runs the regular terrain call on homogeneous synthetic material planes, both with and without the player context. All five material values are tested above and below. Each nonblocking route visits three probes, leaving the integer position and support mask unchanged. The gravity high neighbor is a sentinel and the dry case retains the supplied slide word.
- Testing the bound minus one, exactly at the bound, one above and 1800 subpixels downward yields maximum displacements of 1472 dry and 737 wet in the fall controller. These match XSharp’s PlayerPhysicsProfile defaults inherited by MegaManX3PhysicsProfile. This does not establish that Underwater changes on the same visit at a mixed-material boundary, or when a wet slide word is reset on exit.
