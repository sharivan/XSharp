# X2 — Pararoid exit flight, two range checks and retry timing

Entry `$01:C55B` at file offset `$00C55B` in the unheadered image. X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Type 3 ID $12, D=$0D58 in the second-room replay, DBR=$06, M8/X8, decimal clear. Action six reaches step four after the rise. +$39 selects initialization, an 80-visit wait with a ten-visit retry, or constant flight. The helper at $01:C944 uses a signed horizontal projection and checks both axes against the unsigned half-open 256 by 224 camera rectangle. The same helper serves the 64-pixel projection during the rise.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| ID $12 direct page | +$05 | 2 | Integer X, before projection. | `01:C94E` |
| ID $12 direct page | +$08 | 2 | Integer Y, tested against both room height and exit threshold. | `01:C5E8`, `01:C953` |
| ID $12 direct page | +$11 | 1 | Bit six chooses the signed projection and flight direction. | `01:C58D`, `01:C5A1`, `01:C944` |
| ID $12 direct page | +$1A | 2 | Signed horizontal speed, temporarily the choice index. | `01:C597`, `01:C59C`, `01:C5AE`, `01:C5B7` |
| ID $12 direct page | +$1C | 2 | Signed upward speed. | `01:C5BC` |
| ID $12 direct page | +$20 | 2 | Hover descriptor pointer under DBR $06. | `01:C579` |
| ID $12 direct page | +$36 | 1 | Initial 80 or retry 10 visits. | `01:C572`, `01:C57D`, `01:C5D8` |
| ID $12 direct page | +$39 | 1 | Flight substate. | `01:C55B`, `01:C56C`, `01:C5D1` |
| Low WRAM | $1E5D | 2 | Integer camera left. | `01:C95E` |
| Low WRAM | $1E60 | 2 | Integer camera top. | `01:C5E1`, `01:C968` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:C560` | `66 C5` | `01` | `01:C566` | `01:C55D` | Byte offset $00. Initialize and count immediately. |
| `01:C562` | `7D C5` | `01` | `01:C57D` | `01:C55D` | Byte offset $02. Wait or select flight. |
| `01:C564` | `DB C5` | `01` | `01:C5DB` | `01:C55D` | Byte offset $04. Move toward the exit. |
| `01:C577` | `34 C3` | `06` | `06:C334` | `01:C576` | Hover descriptor in the ordinary data bank. |
| `01:C569` | `90 C6 08` | encoded | `08:C690` | `01:C568` | Select animation $0A. |
| `01:C587` | `44 C9` | `01` | `01:C944` | `01:C586` | Project 96 pixels forward. |
| `01:C592` | `42 CB 08` | encoded | `08:CB42` | `01:C591` | Request a fresh random result after the initial projection. |
| `01:C5C7` | `44 C9` | `01` | `01:C944` | `01:C5C6` | Probe the candidate without moving the actor. |
| `01:C5CE` | `90 C6 08` | encoded | `08:C690` | `01:C5CD` | Select animation $0B after a successful projection. |
| `01:C5DC` | `AF D9 00` | encoded | `00:D9AF` | `01:C5DB` | Integrate the signed words while retaining both fractions. |
| `01:C5EF` | `6F C9` | `01` | `01:C96F` | `01:C5EE` | Select the following script action and reset the dispatch indices. |
| `01:C957` | `5C C9` | `01` | `01:C95C` | `01:C956` | Call the unsigned two-axis predicate. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:C356` | `034356` | `01:C5A7`, `01:C5B9`, `01:C5BE` | 1 | 6 | 2 + 2 + 2 | 6 | Left projection, row 0. Three consecutive word reads span five used bytes and one discarded byte. The next row begins five bytes later. |
| `06:C356` | `034356` | `01:C5B4` | 1 | 1 | 2 | 2 | Alternate right-facing read of row 0's horizontal word. |
| `06:C35B` | `03435B` | `01:C5A7`, `01:C5B9`, `01:C5BE` | 1 | 6 | 2 + 2 + 2 | 6 | Operand `06:C356`, first byte index 5. Left projection, row 1. Three consecutive word reads span five used bytes and one discarded byte. The next row begins five bytes later. |
| `06:C35B` | `03435B` | `01:C5B4` | 1 | 1 | 2 | 2 | Operand `06:C356`, first byte index 5. Alternate right-facing read of row 1's horizontal word. |
| `06:C360` | `034360` | `01:C5A7`, `01:C5B9`, `01:C5BE` | 1 | 6 | 2 + 2 + 2 | 6 | Operand `06:C356`, first byte index 10. Left projection, row 2. Three consecutive word reads span five used bytes and one discarded byte. The next row begins five bytes later. |
| `06:C360` | `034360` | `01:C5B4` | 1 | 1 | 2 | 2 | Operand `06:C356`, first byte index 10. Alternate right-facing read of row 2's horizontal word. |
| `06:C365` | `034365` | `01:C5A7`, `01:C5B9`, `01:C5BE` | 1 | 6 | 2 + 2 + 2 | 6 | Operand `06:C356`, first byte index 15. Left projection, final row. The discarded byte at $06:C36A aliases the first script-selection entry. |
| `06:C365` | `034365` | `01:C5B4` | 1 | 1 | 2 | 2 | Operand `06:C356`, first byte index 15. Alternate right-facing read of row 3's horizontal word. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:C55B

Dispatch exit phase by the inner gate.

```asm
; Source    M   X   Instruction       Interpretation
01:C55B   8   8   LDX $39           ; Load +$39.
01:C55D   8   8   JMP ($C560,X)     ; Use even offsets zero, two and four.
```

### 01:C566

Select the hovering animation and initialize the delay.

```asm
; Source    M   X   Instruction       Interpretation
01:C566   8   8   LDA #$0A
01:C568   8   8   JSL $08C690       ; Select animation $0A.
01:C56C   8   8   INC $39
01:C56E   8   8   INC $39           ; Complete the gate increment to two.
01:C570   8   8   LDA #$50
01:C572   8   8   STA $36           ; Set an 80-visit timer.
01:C574   8   8   REP #$20
01:C576  16   8   LDA #$C334
01:C579  16   8   STA $20           ; Install descriptor $06:C334.
01:C57B  16   8   SEP #$20          ; Narrow M before falling into the first decrement.
```

### 01:C57D

Test 96 pixels ahead before drawing and selecting a five-byte row.

```asm
; Source    M   X   Instruction       Interpretation
01:C57D   8   8   DEC $36           ; The first call leaves 79. The retry also decrements on its next call.
01:C57F   8   8   BNE $01:C5D5      ; Return while nonzero.
01:C581   8   8   LDA #$00
01:C583   8   8   XBA               ; Force the high byte of the projection distance to zero.
01:C584   8   8   LDA #$60
01:C586   8   8   JSR $C944         ; Project 96 pixels forward.
01:C589   8   8   BCC $01:C591      ; Leave orientation unchanged if both axes are inside.
01:C58B   8   8   LDA #$40
01:C58D   8   8   EOR $11           ; Reverse bit six otherwise.
01:C58F   8   8   STA $11
01:C591   8   8   JSL $08CB42       ; Request a fresh random result after the initial projection.
01:C595   8   8   AND #$03          ; Select one of four rows by the low two bits.
01:C597   8   8   STA $1A           ; Temporarily store the row number in the low speed byte.
01:C599   8   8   ASL A
01:C59A   8   8   ASL A
01:C59B   8   8   CLC
01:C59C   8   8   ADC $1A           ; Form five times the row number, maximum 15, so carry clears.
01:C59E   8   8   TAX
01:C59F   8   8   LDA #$40
01:C5A1   8   8   BIT $11
01:C5A3   8   8   BNE $01:C5B2      ; Facing right uses the positive table word.
01:C5A5   8   8   REP #$20
01:C5A7  16   8   LDA $C356,X       ; Load horizontal magnitude for the left-facing case.
01:C5AA  16   8   EOR #$FFFF
01:C5AD  16   8   INC A             ; Finish two's complement negation in word mode.
01:C5AE  16   8   STA $1A           ; Write negative horizontal speed.
01:C5B0  16   8   BRA $01:C5B9      ; Join the shared upward speed and second projection, still in M16.
```

### 01:C5B2

Write a positive horizontal speed for the right-facing case.

```asm
; Source    M   X   Instruction       Interpretation
01:C5B2   8   8   REP #$20          ; Widen M only.
01:C5B4  16   8   LDA $C356,X       ; Load +224, +304, +480 or +480.
01:C5B7  16   8   STA $1A           ; Store the signed word.
```

### 01:C5B9

Check the candidate distance and arm the flight on success.

```asm
; Source    M   X   Instruction       Interpretation
01:C5B9  16   8   LDA $C358,X       ; All four rows yield $FE00, two pixels downward.
01:C5BC  16   8   STA $1C           ; Store the signed upward speed.
01:C5BE  16   8   LDA $C35A,X       ; The last word load spans the row boundary. Its high byte is discarded.
01:C5C1  16   8   AND #$00FF        ; Keep the low projection byte only, one of 48, 64, 96 or 96.
01:C5C4  16   8   SEP #$20
01:C5C6   8   8   JSR $C944         ; Probe the candidate without moving the actor.
01:C5C9   8   8   BCS $01:C5D6      ; Carry set selects a delayed redraw.
01:C5CB   8   8   LDA #$0B
01:C5CD   8   8   JSL $08C690       ; Select animation $0B after a successful projection.
01:C5D1   8   8   INC $39
01:C5D3   8   8   INC $39           ; Complete the gate increment to four.
01:C5D5   8   8   RTS               ; Return. The outer animation step still runs.
```

### 01:C5D6

Retry without advancing the gate.

```asm
; Source    M   X   Instruction       Interpretation
01:C5D6   8   8   LDA #$0A
01:C5D8   8   8   STA $36           ; Keep gate two and reload ten. The next decision can reverse direction again.
01:C5DA   8   8   RTS
```

### 01:C5DB

Move without gravity until strictly below camera Y plus 192.

```asm
; Source    M   X   Instruction       Interpretation
01:C5DB   8   8   JSL $00D9AF       ; Integrate the signed words while retaining both fractions.
01:C5DF   8   8   REP #$21          ; Widen A and clear carry.
01:C5E1  16   8   LDA $1E60
01:C5E4  16   8   ADC #$00C0        ; Compute the threshold in integer pixels.
01:C5E7  16   8   SEC
01:C5E8  16   8   SBC $08           ; Test threshold minus integer body Y.
01:C5EA  16   8   SEP #$20
01:C5EC   8   8   BCS $01:C5F1      ; Equality stays in flight.
01:C5EE   8   8   JSR $C96F         ; Select the following script action and reset the dispatch indices.
01:C5F1   8   8   RTS
```

### 01:C944

Form a signed projection using A low, B and incoming carry.

```asm
; Source    M   X   Instruction       Interpretation
01:C944   8   8   BIT $11           ; BIT copies facing bit six to V in byte mode and leaves carry intact.
01:C946   8   8   REP #$20          ; Expand B:A to a word. B must already be zero for these positive distances.
01:C948  16   8   BVS $01:C94E      ; A set V keeps the positive magnitude.
01:C94A  16   8   EOR #$FFFF
01:C94D  16   8   INC A             ; Finish negating for a left projection, without altering carry.
01:C94E  16   8   ADC $05           ; Add integer X and incoming carry. There is no CLC here.
01:C950  16   8   REP #$10          ; Widen indexes only after obtaining the projected X.
01:C952  16  16   TAX               ; Pass X as a word.
01:C953  16  16   LDA $08
01:C955  16  16   TAY               ; Pass the current integer Y unchanged.
01:C956  16  16   JSR $C95C         ; Call the unsigned two-axis predicate.
01:C959  16  16   SEP #$30          ; Narrow both registers. X and Y lose their high bytes, carry survives.
01:C95B   8   8   RTS
```

### 01:C95C

Return carry set outside the camera rectangle.

```asm
; Source    M   X   Instruction       Interpretation
01:C95C  16  16   SEC               ; Entry M16/X16. Start an unbiased subtraction.
01:C95D  16  16   TXA
01:C95E  16  16   SBC $1E5D         ; Subtract camera left, wrapping negative coordinates high.
01:C961  16  16   CMP #$0100        ; Width is 256.
01:C964  16  16   BCS $01:C96E      ; An invalid X returns before checking Y.
01:C966  16  16   SEC
01:C967  16  16   TYA
01:C968  16  16   SBC $1E60         ; Subtract camera top.
01:C96B  16  16   CMP #$00E0        ; Height is 224. Carry set includes the bottom boundary.
01:C96E  16  16   RTS               ; Return still wide to $C959.
```

## Sources

- `docs/parity/native-code/x2/x2-actor-pararoid-s38.md`
- `docs/parity/native-code/x2/x2-shared-01c918.md`
- `docs/parity/native-code/x2/x2-pool-f653-16.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-shared-01c9d9.md`
- `docs/enemies/native/pararoid-s38-source.json`
- `tools/bizhawk/MMX2_PararoidS38_Capture.lua`
- `docs/enemies/native/captures/pararoid-s38-free-body.csv`
- `docs/enemies/native/captures/pararoid-s38-free-body-rng.csv`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Free.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38FreeMotion.cs`
- `XSharp.Tests/PararoidS38FreeMotionTests.cs`
- `tools/parity/native_pararoid_choice.py`
- `tools/parity/test_x2_pararoid_free.py`

## Open questions

- The archived second-room route enters the wait on 19380 and draws $E56C on 19459. The low two bits select row zero. Facing turns right, horizontal speed becomes +224 and upward speed becomes -512. Flight starts on the following visit. Passing camera Y plus 192 selects action eight on 19495. The three debris attempts and descent then follow x2-shared-01c9d9.
- test_x2_pararoid_free.py checks all four velocity rows and the failed second projection. To isolate the timer restart it supplies a Y coordinate exactly 224 below camera top. This prepared state falls outside the normal tested route. Separate controls test D=$0D58 with a real foreground and the inclusive top and left, exclusive bottom and right, and the strict flight threshold. Probe movement is fixed-point and the comparison uses integer Y.
- PararoidS38FreeMotion.Exit and Outside use the same nominal velocities, probe distances and 10-visit retry. $01:C94E performs ADC without clearing carry. A direct call with carry set can differ by a pixel. The ordinary type 3 entry shifts ID $12 at $00:D223, and the second probe uses the bounded five-times index whose final addition cannot carry. No discrepancy is inferred for those callers. Arbitrary caller state and transitions near world coordinate wrap remain unmeasured.
