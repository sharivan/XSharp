# X1 — Armored Armadillo, wait decisions, forced alternation and guard expiry

X1 USA v1.0, $83:B628 at headerless file offset $01B628. Waiting gives the threat scan first refusal. On failure, zero delay or a decrement to zero chooses the next action. A second consecutive selection forces the opposite next time, without a draw. Three 16-byte rows otherwise select a movement or a volley. The pending guard exit at $83:B69C belongs to this same wait state.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D = regular actor, $0E68 in the probe | +$02 | 1 | Combat action. | `83:B2E8`, `83:B640`, `83:B676`, `83:B67D` |
| D = regular actor, $0E68 in the probe | +$03 | 1 | Wait substate. | `83:B5F5`, `83:B630`, `83:B691` |
| D = regular actor, $0E68 in the probe | +$05 | 2 | Integer X. | `83:B64C` |
| D = regular actor, $0E68 in the probe | +$31 | 1 | Previous decision, initially zero for the first roll. | `83:B63A`, `83:B63E`, `83:B670`, `83:B674` |
| D = regular actor, $0E68 in the probe | +$32 | 1 | Run length, initially one. | `83:B632`, `83:B638`, `83:B67A`, `83:B67F` |
| D = regular actor, $0E68 in the probe | +$34 | 1 | Waiting delay. | `83:B628`, `83:B62C`, `83:B685`, `83:B689` |
| D = regular actor, $0E68 in the probe | +$37 | 1 | Protection flags. | `83:B695` |
| D = regular actor, $0E68 in the probe | +$3B | 1 | Guard duration. | `83:B68B` |
| Low WRAM | $0BAD | 2 | Player integer X. | `83:B64F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:B3DE` | `F5 B5` | `83` | `83:B5F5` | `83:B2EA` | Combat action 4. |
| `83:B60F` | `9B AC 84` | encoded | `84:AC9B` | `83:B60E` | Face the player. |
| `83:B613` | `20 BA` | `83` | `83:BA20` | `83:B612` | Claim the first eligible slot before evaluating the guard roll. |
| `83:B644` | `86 90 84` | encoded | `84:9086` | `83:B643` | Draw once. |
| `83:B683` | `AA BA` | `83` | `83:BAAA` | `83:B682` | Consume a pending push. |
| `83:B69A` | `C8 B9` | `83` | `83:B9C8` | `83:B699` | Tail-call the idle request. |
| `83:B5FA` | `00 B6` | `83` | `83:B600` | `83:B5F7` | Offset $00. Initialize. |
| `83:B5FC` | `0E B6` | `83` | `83:B60E` | `83:B5F7` | Offset $02. Wait. |
| `83:B5FE` | `82 B6` | `83` | `83:B682` | `83:B5F7` | Offset $04. Guard. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:C980` | `034980` | `83:B663` | 16 | 1 | 1 | 16 | Distance below 80. Each byte is zero or two. |
| `86:C990` | `034990` | `83:B668` | 16 | 1 | 1 | 16 | Distance 80 through 127. Each byte is zero or two. |
| `86:C9A0` | `0349A0` | `83:B66D` | 16 | 1 | 1 | 16 | Distance at least 128. Each byte is zero or two. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:B2E8

Enemy $14 active dispatch in x1-armored-armadillo. D at the boss, DBR $86, binary mode and M8/X8. The selected action returns to the weapon response pass.

```asm
; Source    M   X   Instruction       Interpretation
83:B2E8   8   8   LDX $02           ; Even byte offset.
83:B2EA   8   8   JSR ($B3DA,X)     ; Action 4.
```

### 83:B5F5

Wait dispatcher. The initial handler loads 30 and requests idle.

```asm
; Source    M   X   Instruction       Interpretation
83:B5F5   8   8   LDX $03           ; Read wait substate.
83:B5F7   8   8   JMP ($B5FA,X)     ; Wait offsets 0, 2 or 4.
```

### 83:B60E

Threat path from x1-armored-armadillo.

```asm
; Source    M   X   Instruction       Interpretation
83:B60E   8   8   JSL $84AC9B       ; Face the player.
83:B612   8   8   JSR $BA20         ; Claim the first eligible slot before evaluating the guard roll.
83:B615   8   8   BEQ $83:B628      ; A zero result enters the ordinary wait path.
```

### 83:B628

Delay and forced alternation.

```asm
; Source    M   X   Instruction       Interpretation
83:B628   8   8   LDA $34
83:B62A   8   8   BEQ $83:B630      ; An exhausted timer goes directly to choice.
83:B62C   8   8   DEC $34           ; Spend one ordinary waiting tick.
83:B62E   8   8   BNE $83:B681      ; Delay remains.
83:B630   8   8   STZ $03           ; Next action starts at substate zero.
83:B632   8   8   LDA $32
83:B634   8   8   CMP #$02          ; Compare the current run length with two.
83:B636   8   8   BCC $83:B643      ; Below two draws a random byte.
83:B638   8   8   DEC $32           ; Two becomes one.
83:B63A   8   8   LDA $31
83:B63C   8   8   EOR #$02          ; Toggle movement zero and volley two.
83:B63E   8   8   STA $31           ; Save the forced selection.
83:B640   8   8   STA $02           ; Publish it.
83:B642   8   8   RTS
```

### 83:B643

One draw indexes all three distance bands. Compute the full word magnitude before comparing with 128.

```asm
; Source    M   X   Instruction       Interpretation
83:B643   8   8   JSL $849086       ; Draw once.
83:B647   8   8   AND #$0F          ; Keep the low nibble.
83:B649   8   8   TAX
83:B64A   8   8   REP #$20
83:B64C  16   8   LDA $05           ; Integer boss X.
83:B64E  16   8   SEC
83:B64F  16   8   SBC $0BAD         ; Subtract player X.
83:B652  16   8   BCS $83:B658      ; Carry set already gives the unsigned distance.
83:B654  16   8   EOR #$FFFF
83:B657  16   8   INC A             ; Complete the two's complement.
83:B658  16   8   CMP #$0080        ; Compare before narrowing A.
83:B65B  16   8   SEP #$20          ; SEP preserves the carry result.
83:B65D   8   8   BCS $83:B66D      ; Distances at least 128 use the far table.
83:B65F   8   8   CMP #$50
83:B661   8   8   BCS $83:B668      ; 80 through 127 use the middle table.
83:B663   8   8   LDA $C980,X       ; Near table. Roll five alone selects movement.
83:B666   8   8   BRA $83:B670      ; Commit.
```

### 83:B668

Middle distance.

```asm
; Source    M   X   Instruction       Interpretation
83:B668   8   8   LDA $C990,X       ; Movement on 1, 4, 11 or 14.
83:B66B   8   8   BRA $83:B670      ; Commit.
```

### 83:B66D

Far row and common commit.

```asm
; Source    M   X   Instruction       Interpretation
83:B66D   8   8   LDA $C9A0,X       ; Movement on 1, 2, 6, 8, 11 or 12.
83:B670   8   8   CMP $31
83:B672   8   8   BEQ $83:B67D      ; Repeat the previous choice.
83:B674   8   8   STA $31           ; Update the prior choice.
83:B676   8   8   STA $02           ; Publish the new action.
83:B678   8   8   LDA #$01
83:B67A   8   8   STA $32           ; New run length one.
83:B67C   8   8   RTS
```

### 83:B67D

Repeated choice.

```asm
; Source    M   X   Instruction       Interpretation
83:B67D   8   8   STA $02           ; Repeat path publishes the same action.
83:B67F   8   8   INC $32           ; Reach the forced-alternation threshold.
83:B681   8   8   RTS
```

### 83:B682

Guarded wait in x1-armored-armadillo, including the consumer of the pending return.

```asm
; Source    M   X   Instruction       Interpretation
83:B682   8   8   JSR $BAAA         ; Consume a pending push.
83:B685   8   8   LDA $34
83:B687   8   8   BEQ $83:B68B      ; A zero wait delay stays zero.
83:B689   8   8   DEC $34           ; Spend one delay tick in parallel with guard.
83:B68B   8   8   DEC $3B           ; Spend one guard tick.
83:B68D   8   8   BNE $83:B69C      ; Nonzero returns immediately.
83:B68F   8   8   LDA #$02
83:B691   8   8   STA $03           ; Expiration restores ordinary waiting.
83:B693   8   8   LDA #$01
83:B695   8   8   TRB $37           ; Clear only the guard bit.
83:B697   8   8   LDA #$00
83:B699   8   8   JMP $B9C8         ; Tail-call the idle request.
```

### 83:B69C

Pending guard return.

```asm
; Source    M   X   Instruction       Interpretation
83:B69C   8   8   RTS               ; RTS to the active response pass, still guarded.
```

## Sources

- `docs/parity/native-code/x1/x1-armored-armadillo.md`
- `docs/parity/native-code/x1/x1-service-83b9c8.md`
- `docs/parity/native-code/x1/x1-shared-83b3c7.md`
- `XSharp.Bosses.X1/Controllers/ArmoredArmadilloControl.cs`
- `XSharp.Bosses.X1/Armadillo.cs`
- `XSharp.Bosses.X1/ArmadilloShot.cs`
- `XSharp.Tests/X1ArmoredArmadilloControlTests.cs`
- `tools/parity/test_x1_armadillo.py`

## Open questions

- Regression case. All 16 draws in both directions at distances 79, 80, 127, 128 and 256 reproduce the three rows. A repeated movement makes the next choice a volley without a draw. A guard with one delay tick left enters at 30, reaches delay zero on its first guarded update and returns to ordinary wait after 30 guards. Choice occurs one update later.
- An explicit two-weapon case closes the earlier x1-armored-armadillo question. Slot $1228 at horizontal distance 75 receives +$2C = 1 and slot $1268 at distance zero supplies the actual Buster contact recorded in $1F1E. Draw three leaves HP $9F and schedules hurt. Draw four preserves HP 32, loads two push ticks and schedules counter. Setup replaces protection bit zero with bit seven on the next update.
- ArmoredArmadilloControl.Decide has the same band sets and repeat cap. Armadillo.Threat enumerates managed entities and checks its claimed references. Equal selection order with fixed SNES slots needs a host trace, especially when allocation order differs. The isolated delay and guard cases exclude concurrent projectile movement and player contact.
