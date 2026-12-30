# X3 — Mac attack choices and the last shot that extends his defeat

$08:BC25 (headerless file offset $043C25). The linked $62 at D=$0D18 takes eleven damaging hits from Zero in the controlled approach. The final hit at t1060 sets mode four. The next 180 visits include the setup and the last decrement. Only t1241 clears the slot. On another input route the last hit coincides with the attack decision. The decision advances the newly cleared step to two and skips the 180 seed. Zero wraps to 255 on the next decrement, producing 256 visits before cleanup. This difference extends the interval in which lethal damage restores the linked hanger.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Enemy D=$0D18 | +$01 | 1 | Outer offset. Four is the pending defeat mode for subtype one. | `08:B7B1` |
| Enemy D=$0D18 | +$02 | 1 | Inner action. Reused by the defeat table. A lethal decision can advance zero to two in the same call. | `08:B9CF`, `08:B9D1`, `08:BC25`, `08:BC36`, `08:BC61` |
| Enemy D=$0D18 | +$03 | 1 | Ordinary attack offset. The death countdown tolerates a stale nonzero value. | `08:B9CD`, `08:B9E4` |
| Enemy D=$0D18 | +$05 | 2 | Integer actor X used for the distance bands. | `08:BAEF` |
| Enemy D=$0D18 | +$11 | 1 | Facing bit 6 read by word BIT one byte earlier. | `08:BB0F` |
| Enemy D=$0D18 | +$1A | 2 | Signed horizontal component, positive right. | `08:BB17` |
| Enemy D=$0D18 | +$1C | 2 | Signed vertical component, positive up. | `08:BB1D` |
| Enemy D=$0D18 | +$34 | 1 | Countdown shared by decisions and defeat. The next decrement after zero wraps. | `08:B9BE`, `08:BC32`, `08:BC5B` |
| WRAM | $09DD | 2 | Player integer X at the attack visit. | `08:BAEB` |
| WRAM | $0000 | 10 | Five scratch words. X and Y biases, X and Y masks and the phase mask consumed by $04:D6FB. | `08:BC40`, `08:BC43`, `08:BC49`, `08:BC4C`, `08:BC52` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:B7B6` | `C2 B7` | `08` | `08:B7C2` | `08:B7B3` | Initialize $62. |
| `08:B7B8` | `FF B7` | `08` | `08:B7FF` | `08:B7B3` | Ordinary subtype dispatch. |
| `08:B7BA` | `25 BC` | `08` | `08:BC25` | `08:B7B3` | Select defeat by +$02. |
| `08:B7BC` | `FF B7` | `08` | `08:B7FF` | `08:B7B3` | Alias at six. |
| `08:B7BE` | `FF B7` | `08` | `08:B7FF` | `08:B7B3` | Alias at eight. |
| `08:B7C0` | `FF B7` | `08` | `08:B7FF` | `08:B7B3` | Alias at ten. |
| `08:B9E9` | `11 BA` | `08` | `08:BA11` | `08:B9E6` | Initial offset $00 from the decision table. |
| `08:B9F1` | `86 BA` | `08` | `08:BA86` | `08:B9E6` | Initial offset $08 from the decision table. |
| `08:B9F7` | `D3 BA` | `08` | `08:BAD3` | `08:B9E6` | Initial offset $0E from the decision table. |
| `08:B9FB` | `E9 BA` | `08` | `08:BAE9` | `08:B9E6` | Initial offset $12 from the decision table. |
| `08:BC2A` | `30 BC` | `08` | `08:BC30` | `08:BC27` | Seed 180 and count once. |
| `08:BC2C` | `3E BC` | `08` | `08:BC3E` | `08:BC27` | Count without reseeding. |
| `08:BC2E` | `67 BC` | `08` | `08:BC67` | `08:BC27` | Free the enemy slot. |
| `08:B9B8` | `68 BB` | `08` | `08:BB68` | `08:B9B7` | Check the receiver before decrementing. |
| `08:B9BB` | `3F E1 02` | encoded | `02:E13F` | `08:B9BA` | Face the player. |
| `08:B9C3` | `35 BE 04` | encoded | `04:BE35` | `08:B9C2` | Draw the attack index. |
| `08:B9D4` | `36 D6 02` | encoded | `02:D636` | `08:B9D3` | Submit after the decision. |
| `08:B9D8` | `68 BB` | `08` | `08:BB68` | `08:B9D7` | Check the same receiver during an attack. |
| `08:B9DD` | `36 D6 02` | encoded | `02:D636` | `08:B9DC` | Submit the interrupted attack. |
| `08:B9E1` | `3F E1 02` | encoded | `02:E13F` | `08:B9E0` | Refresh facing for motion. |
| `08:BB20` | `F8 D6 02` | encoded | `02:D6F8` | `08:BB1F` | Velocity and position update. |
| `08:BB24` | `F7 C0 04` | encoded | `04:C0F7` | `08:BB23` | Terrain. |
| `08:BB28` | `99 BB` | `08` | `08:BB99` | `08:BB27` | Limit downward speed. |
| `08:BB33` | `67 B9 04` | encoded | `04:B967` | `08:BB32` | Set the jump pose. |
| `08:BB37` | `36 D6 02` | encoded | `02:D636` | `08:BB36` | Submit the jump. |
| `08:BC3B` | `67 B9 04` | encoded | `04:B967` | `08:BC3A` | Set the defeat pose. |
| `08:BC56` | `FB D6 04` | encoded | `04:D6FB` | `08:BC55` | Shared effect clock. |
| `08:BC64` | `36 D6 02` | encoded | `02:D636` | `08:BC63` | Submit the dying actor. |
| `08:BC68` | `28 D9 02` | encoded | `02:D928` | `08:BC67` | Plain slot cleanup. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `08:BA01` | `043A01` | `08:B9C9` | 16 | 1 | 1 | 16 | Sixteen attack offsets read by a masked draw. The controlled seeds 0 through 15 exercise every index. |
| `08:BB3A` | `043B3A` | `08:BB0B`, `08:BB19` | 3 | 4 | 2 + 2 | 12 | Three signed horizontal and upward speed pairs, in units of 1/256 pixel. Far (-1280,1792), middle (-768,1536), near (-256,1024). |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:B7B1

Resolve the six words immediately before setup.

```asm
; Source    M   X   Instruction       Interpretation
08:B7B1   8   8   LDX $01           ; M8/X8, binary arithmetic, DBR=$06 and D on the current enemy. X receives an even byte offset, not an ordinal.
08:B7B3   8   8   JMP ($B7B6,X)     ; The combat fixture enters offsets zero, two and four. Injecting six, eight and ten reaches the ordinary handler at $B7FF as well.
```

### 08:B9B7

Action four. A lethal result still permits a decision.

```asm
; Source    M   X   Instruction       Interpretation
08:B9B7   8   8   JSR $BB68         ; The negative response at $BB8E sets mode four, clears both step bytes and returns C=1.
08:B9BA   8   8   JSL $02E13F       ; No BCS here. Refresh horizontal facing, even on the last hit.
08:B9BE   8   8   DEC $34           ; Always decrement the same byte later used in mode four. Value one on entry permits a draw.
08:B9C0   8   8   BNE $08:B9D3      ; If the countdown remains nonzero, a lethal hit leaves +$02=0 for the next visit.
08:B9C2   8   8   JSL $04BE35       ; The ordinary decision consumes one draw. The low result byte is the updated $09D6.
08:B9C6   8   8   AND #$0F
08:B9C8   8   8   TAX
08:B9C9   8   8   LDA $08BA01,X     ; Index the explicit long operand by the low nibble. Values $00, $08, $0E and $12 appear four times each.
08:B9CD   8   8   STA $03           ; These are offsets for the attack dispatcher. The defeat dispatcher ignores +$03.
08:B9CF   8   8   INC $02
08:B9D1   8   8   INC $02           ; The two increments give six in combat, but two if $BB8E just cleared the byte.
08:B9D3   8   8   JML $02D636       ; Submit in both cases. The next mode dispatch handles the result.
```

### 08:B9D7

Action six tests the carry before it can make another attack.

```asm
; Source    M   X   Instruction       Interpretation
08:B9D7   8   8   JSR $BB68         ; Same response call, different consumer.
08:B9DA   8   8   BCC $08:B9E0      ; Only C=0 enters $B9E0. At t1111 in the late control the hit returns C=1.
08:B9DC   8   8   JML $02D636       ; Mode four with +$02 zero will seed the full 180 on the next dispatch.
```

### 08:B9E0

Select the attack entry from the stored byte.

```asm
; Source    M   X   Instruction       Interpretation
08:B9E0   8   8   JSL $02E13F       ; Set +$11 bit 6 when player X minus actor X is nonnegative in this room, including equality.
08:B9E4   8   8   LDX $03
08:B9E6   8   8   JMP ($B9E9,X)     ; The four initial offsets are a subset of twelve words. The other steps are detailed in x3-pool-f8d8-1c.
```

### 08:BAE9

Offset $12. Classify the horizontal separation.

```asm
; Source    M   X   Instruction       Interpretation
08:BAE9   8   8   REP #$20          ; Widen A for the signed position difference. X stays byte sized.
08:BAEB  16   8   LDA $09DD
08:BAEE  16   8   SEC
08:BAEF  16   8   SBC $05
08:BAF1  16   8   BPL $08:BAF7      ; BPL tests bit 15. Negative differences take the two’s complement path.
08:BAF3  16   8   EOR #$FFFF
08:BAF6  16   8   INC A
08:BAF7  16   8   CMP #$0080
08:BAFA  16   8   BMI $08:BB00      ; Use BMI after CMP. In the tested coordinate range this branches below 128 pixels.
08:BAFC  16   8   LDX #$00          ; The far pair starts at byte zero.
08:BAFE  16   8   BRA $08:BB0B
```

### 08:BB00

Resolve the second threshold.

```asm
; Source    M   X   Instruction       Interpretation
08:BB00  16   8   CMP #$0040
08:BB03  16   8   BMI $08:BB09      ; The 63/64 boundary selects the near or middle pair on both sides of the actor.
08:BB05  16   8   LDX #$04          ; The second record starts four bytes into the table.
08:BB07  16   8   BRA $08:BB0B
```

### 08:BB09

Load signed speed words and run the first movement immediately.

```asm
; Source    M   X   Instruction       Interpretation
08:BB09  16   8   LDX #$08          ; Index eight is the nearest pair.
08:BB0B  16   8   LDA $08BB3A,X     ; The raw horizontal words are negative. A is still 16 bits.
08:BB0F  16   8   BIT $10           ; A word BIT at +$10 copies +$11 bit 6 into V.
08:BB11  16   8   BVC $08:BB17      ; With V clear retain leftward speed. Otherwise negate it.
08:BB13  16   8   EOR #$FFFF
08:BB16  16   8   INC A
08:BB17  16   8   STA $1A
08:BB19  16   8   LDA $08BB3C,X     ; Load the corresponding upward velocity before applying acceleration.
08:BB1D  16   8   STA $1C
08:BB1F  16   8   JSL $02D6F8       ; With +$1E=$40 and +$1F=0 subtract 64 from the vertical velocity and apply both components.
08:BB23  16   8   JSL $04C0F7       ; Resolve terrain before the local speed limit.
08:BB27  16   8   JSR $BB99         ; The downward limit applies to the stored speed after motion.
08:BB2A  16   8   SEP #$20
08:BB2C   8   8   INC $03
08:BB2E   8   8   INC $03           ; Next offset $14 continues the jump.
08:BB30   8   8   LDA #$03
08:BB32   8   8   JSL $04B967       ; Select pose three, then submit.
08:BB36   8   8   JML $02D636
```

### 08:BC25

Mode four has a distinct three-word dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
08:BC25   8   8   LDX $02           ; Use just the low step. In the expiry control the adjacent high byte is $0E.
08:BC27   8   8   JMP ($BC2A,X)     ; Offsets zero, two and four select initialization, countdown or removal.
```

### 08:BC30

Initialize the normal case and fall directly into the countdown.

```asm
; Source    M   X   Instruction       Interpretation
08:BC30   8   8   LDA #$B4          ; $B4 is 180 decimal.
08:BC32   8   8   STA $34
08:BC34   8   8   INC $02
08:BC36   8   8   INC $02           ; Advance the low step to two before the first decrement.
08:BC38   8   8   LDA #$0D
08:BC3A   8   8   JSL $04B967       ; Pose $0D is skipped on entry directly at $BC3E.
```

### 08:BC3E

Prepare the effect bounds, then consume one visit.

```asm
; Source    M   X   Instruction       Interpretation
08:BC3E   8   8   REP #$20          ; M16/X8. The absolute operands access low WRAM through DBR=$06, outside the actor.
08:BC40  16   8   STZ $0000
08:BC43  16   8   STZ $0002         ; Clear both origin biases.
08:BC46  16   8   LDA #$001F
08:BC49  16   8   STA $0004
08:BC4C  16   8   STA $0006         ; Horizontal and vertical masks are both 31.
08:BC4F  16   8   LDA #$0007
08:BC52  16   8   STA $0008         ; Require ($09CC & 7) == 0 for a small-effect allocation attempt.
08:BC55  16   8   JSL $04D6FB       ; The helper preserves the caller widths. In the main route the first attempt is at t1063, the last at t1239. All 23 reach $04:D6B9.
08:BC59  16   8   SEP #$20
08:BC5B   8   8   DEC $34           ; DEC wraps from 0 to 255 when the lethal hit also expired the attack timer.
08:BC5D   8   8   BNE $08:BC63      ; Stay on offset two until the result is zero.
08:BC5F   8   8   INC $02
08:BC61   8   8   INC $02           ; Increment the low step to four. Activity is still one.
08:BC63   8   8   JML $02D636       ; Submit even on the last decrement.
```

### 08:BC67

Retire on the following enemy visit.

```asm
; Source    M   X   Instruction       Interpretation
08:BC67   8   8   JML $02D928       ; $02:D928 clears words +$00, +$02 and +$0E. ID, position and the hit byte survive. The later hanger reads the cleared activity byte in this same pass.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-hangerter.md`
- `docs/parity/native-code/x3/x3-pool-f8d8-1c.md`
- `tools/parity/test_x3_intro_return.py`
- `tools/parity/test_x3_intro_rescue.py`
- `docs/enemies/native/review/X3-Hangerter.md`
- `XSharp.Enemies.X3/Enemies/Functional/Hangerter.cs`
- `XSharp.Tests/X3HangerterReviewTests.cs`
- `docs/parity/native-code/x3/x3-actor-14.md`
- `docs/parity/native-code/x3/x3-blast-hornet.md`
- `docs/parity/native-code/x3/x3-service-04c0f7.md`
- `docs/parity/native-dispatch/x3.md`

## Open questions

- The stage 00 route in test_x3_intro_rescue starts from test_x3_intro_return. The given camera, fixed type, character, terrain, counter samples and scheduler grants define t=0. These are CPU visits measured from a supplied state. No continuous stage recording was used.
- From the same pre-t1040 history, shooting only at t1089, t1090 or t1091 produces lethal contact at t1109, t1110 or t1111. Only the middle case skips $BC30. There the 256 decrements span t1111 through t1366 and t1367 clears the slot. Confirm how often the boundary occurs with other seeds and actual grants.
- Moving the wall sequence from t1170 to t1171 shifts the second hanger hit from t1240 to t1241. Full HP returns on the earlier hit. The later hit schedules defeat after Mac retires. Hangerter.OnTakeDamagePost checks Alive and MarkedToRemove. Compare those fields during this entire delay when integrating the scene owner. No managed encounter equivalence or divergence was measured.
- The outer aliases six through ten were injected at the dispatcher. An ordinary producer of these offsets for Mac remains unconfirmed. The distance controls use ordinary stage coordinates and do not establish behavior for arbitrary overflow values.
