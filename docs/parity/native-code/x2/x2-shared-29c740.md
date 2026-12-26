# X2 — Zero scene post-action trail and its 24 upward steps

Entry `$29:C740` at file offset `$14C740` in the unheadered image. The mode-eight handler at $29:C3E7 re-reads action +$02 after its indirect call. BMI tests the N result of CMP #$12. For the reviewed even actions this admits $12 and above. A transition from $10 to $12 can therefore request an effect on the transition visit. D addresses actor $68, DBR=$06 and registers are byte-wide. The helper saves P and attempts a small record only when $09CC is divisible by eight. On success bit three chooses subtype $38 at (-6,0) or $39 at (+3,+8). Integer sums wrap and retain both fraction bytes. All paths restore P including widths and return short. X can change even on allocation failure. The caller then submits the source separately.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Source D | +$02 | 1 | Action re-read after dispatch. | `29:C3F1`, `29:C3F3` |
| Source D | +$05 | 2 | Integer X before the offset. | `29:C783`, `29:C797` |
| Source D | +$08 | 2 | Integer Y before the offset. | `29:C78C`, `29:C7A0` |
| Low WRAM | $09CC | 1 | Low three bits gate allocation. Bit three chooses the subtype and offsets independently of prior success. | `29:C741`, `29:C756`, `29:C77B` |
| Small slot X | +$00 | 2 | Allocation requires a zero word. Only the status byte is incremented. | `29:C748`, `29:C74E` |
| Small slot X | +$02 | 1 | Secondary action byte $10. | `29:C76A` |
| Small slot X | +$05 | 2 | Integer X. Fraction at +$04 survives. | `29:C789`, `29:C79D` |
| Small slot X | +$08 | 2 | Integer Y. Fraction at +$07 survives. | `29:C792`, `29:C7A2` |
| Small slot X | +$0A | 2 | Type $10 and argument $38 or $39. | `29:C753`, `29:C760` |
| Small slot X | +$0F | 1 | Marker cleared before the first animation selection. | `29:C76D` |
| Small slot X | +$11 | 1 | Attributes initialized to $30. | `29:C765` |
| Small slot X | +$1A | 4 | Horizontal and upward speed words zero and 192. | `29:C772`, `29:C778` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `29:C3F8` | `40 C7` | `29` | `29:C740` | `29:C3F7` | Request the effect before the normal source submission. |
| `29:C749` | `97 DA 00` | encoded | `00:DA97` | `29:C748` | Return A8, X16, Z set on success. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 29:C3F1

Mode-eight post-action fragment.

```asm
; Source    M   X   Instruction       Interpretation
29:C3F1   8   8   LDA $02           ; Read the updated action.
29:C3F3   8   8   CMP #$12          ; Subtract $12 for flags.
29:C3F5   8   8   BMI $29:C3FA      ; Test N, so synthetic out-of-range actions need separate treatment.
29:C3F7   8   8   JSR $C740         ; Request the effect before the normal source submission.
```

### 29:C740

Preserve P across both gates.

```asm
; Source    M   X   Instruction       Interpretation
29:C740   8   8   PHP               ; Save the caller flags and widths.
29:C741   8   8   LDA $09CC
29:C744   8   8   AND #$07          ; Low three bits gate the attempt.
29:C746   8   8   BNE $29:C7A5      ; Skip on the seven intervening ticks.
29:C748   8   8   JSL $00DA97       ; Return A8, X16, Z set on success.
```

### 29:C74C

Claim, classify and place the bit-three-set variant.

```asm
; Source    M   X   Instruction       Interpretation
29:C74C   8  16   BNE $29:C7A5      ; No record available. Proceed to PLP.
29:C74E   8  16   INC $0000,X       ; Set the status byte to one.
29:C751   8  16   LDA #$10
29:C753   8  16   STA $000A,X       ; Type $10 in the $1818 pool.
29:C756   8  16   LDA $09CC
29:C759   8  16   AND #$08          ; Only bit three survives.
29:C75B   8  16   LSR A
29:C75C   8  16   LSR A
29:C75D   8  16   LSR A             ; The third shift leaves carry clear.
29:C75E   8  16   ADC #$38          ; Add $38 to zero or one.
29:C760   8  16   STA $000B,X
29:C763   8  16   LDA #$30
29:C765   8  16   STA $0011,X       ; Initial attributes $30.
29:C768   8  16   LDA #$10
29:C76A   8  16   STA $0002,X       ; Action $10 selects the moving handler on later visits.
29:C76D   8  16   STZ $000F,X       ; Clear the marker byte.
29:C770   8  16   REP #$20
29:C772  16  16   STZ $001A,X       ; Zero horizontal velocity.
29:C775  16  16   LDA #$00C0
29:C778  16  16   STA $001C,X       ; Upward magnitude $00C0.
29:C77B  16  16   LDA $09CC
29:C77E  16  16   AND #$0008        ; Word read ignores all but bit three.
29:C781  16  16   BEQ $29:C797      ; Clear selects the other origin.
29:C783  16  16   LDA $05
29:C785  16  16   CLC
29:C786  16  16   ADC #$0003        ; Add three to X.
29:C789  16  16   STA $0005,X
29:C78C  16  16   LDA $08
29:C78E  16  16   CLC
29:C78F  16  16   ADC #$0008        ; Add eight to Y with fresh carry.
29:C792  16  16   STA $0008,X
29:C795  16  16   BRA $29:C7A5      ; Join the common return.
```

### 29:C797

Bit-three-clear origin.

```asm
; Source    M   X   Instruction       Interpretation
29:C797  16  16   LDA $05
29:C799  16  16   CLC
29:C79A  16  16   ADC #$FFFA        ; Subtract six modulo 65536.
29:C79D  16  16   STA $0005,X
29:C7A0  16  16   LDA $08
29:C7A2  16  16   STA $0008,X       ; Copy source Y directly.
```

### 29:C7A5

Common exit. Success arrives M16/X16, failure M8/X16 and an off tick M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
29:C7A5  16  16   PLP               ; Restore P, truncating the wide indexes when appropriate.
```

### 29:C7A6

Return to the normal source submission.

```asm
; Source    M   X   Instruction       Interpretation
29:C7A6   8   8   RTS               ; The saved caller widths were eight bits.
```

## Sources

- `docs/parity/native-code/x2/x2-shared-29c7a7.md`
- `docs/parity/native-code/x2/x2-shared-2ac082.md`
- `docs/parity/native-code/x2/x2-shared-02e7b4.md`
- `docs/parity/native-code/x2/x2-pool-f653-3f.md`
- `docs/parity/native-code/x2/x2-shared-03909e.md`
- `docs/parity/native-code/x2/x2-actor-crash-roader.md`
- `docs/bosses/X2.md`
- `XSharp.Enemies.X2/Enemies/Functional/CannonDriverAmbientMotion.cs`
- `tools/parity/test_x2_banks15_29.py`

## Open questions

- Regression starts at $29:C3E7 with action $10, counter one and tick zero. The transition requests dialogue $34, its $3F/0A companion and then the effect. With an empty pool the first three ID/argument words are $002A, $0A3F and $3810. Check ordering before assuming a slot for the trail. With all slots occupied $29:C740 restores the original flags and leaves all records intact.
- The first ordinary dispatch through $03:EAC3 consumes the argument. The four-byte rows at $06:E8CF and $06:E8D3 select group $17, selector zero with priority offsets six and zero. Both load +$14=$C69B and duration six. With the fixture in view, visits 2..25 reach $03:EBC3, advance the animation, move via $00:D9AF and submit. Visit 26 clears the slot without another movement. A restricted pass immediately after creation skips the positive, unsubmitted record.
- CannonDriverAmbientMotion implements the same marker-before-advance order for subtype $14 with upward speed 384 subpixels. These two subtypes use 192. Their 24 steps therefore travel 18 pixels, half of the 36-pixel path for subtype $14. The X2 boss inventory tracks the Zero encounter as missing. Compare real scene admission, the two priorities and saturation by simultaneous message actors before claiming rendered parity.
