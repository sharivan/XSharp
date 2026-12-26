# X3 — Drill Waying ceiling contact, fixed pose and the base release signal

$08:C69C (headerless file offset $04469C). Projectile $14 attempts one small effect after first nonzero ceiling contact. The map sample ignores only bit seven. Failure to reserve a slot still changes the movement step and suppresses another attempt. The admitted $16 child copies the base pointer, not the hub address, and tests the raw signal only after submitting its fixed pose. D is the bit at $1318+$40*n, DBR=$06, native M8/X8, binary arithmetic.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Bit D | +$35 | 2 | Countdown and first-contact latch. | `08:C4BA`, `08:C4BE`, `08:C4C2`, `08:C4D5`, `08:C4E7` |
| Bit D | +$37 | 2 | Step four, then two, finally pre-alignment integer Y. | `08:C4B1`, `08:C4CF`, `08:C4D3`, `08:C4DC` |
| Bit D | +$3C | 2 | Permanent base link used instead of the +$3E hub link. | `08:C6D0`, `08:C6D2` |
| New effect X | +$0A | 2 | Actor $16 with selector eight. | `08:C6A9`, `08:C6BD` |
| New effect X | +$11 | 1 | From bit +$10 and later masked with $CF. | `08:C6B6`, `08:C6B8`, `02:F70A`, `02:F70C`, `02:F70E` |
| New effect X | +$1E | 2 | Retained pointer read by the hold routine after dispatch changes D. | `08:C6D2`, `02:F71F` |
| Base | +$3B | 1 | Exact release value two survives base deallocation. | `07:F0EC`, `07:F0EE`, `02:F721`, `02:F726` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `02:F6FC` | `02 F7` | `02` | `02:F702` | `02:F6F8` | Initial pose. |
| `02:F6FE` | `17 F7` | `02` | `02:F717` | `02:F6F8` | Retained display. |
| `08:C4A8` | `2E C7` | `08` | `08:C72E` | `08:C4A7` | Hub gate. |
| `08:C4B8` | `1E C7` | `08` | `08:C71E` | `08:C4B7` | Move hub. |
| `08:C4C5` | `4F BE 04` | encoded | `04:BE4F` | `08:C4C4` | Sample map. |
| `08:C4CD` | `9C C6` | `08` | `08:C69C` | `08:C4CC` | Try ceiling pose. |
| `08:C69F` | `59 D8 02` | encoded | `02:D859` | `08:C69E` | Small effect scan. |
| `02:F713` | `67 B9 04` | encoded | `04:B967` | `02:F712` | Initialize sequence. |
| `02:F71A` | `36 D6 02` | encoded | `02:D636` | `02:F719` | Submit pose. |
| `02:F72C` | `28 D9 02` | encoded | `02:D928` | `02:F72B` | Release effect. |
| `07:F0E4` | `59 F1` | `07` | `07:F159` | `07:F0E3` | Blink and count down. |
| `07:F0EF` | `17 D9 02` | encoded | `02:D917` | `07:F0EE` | Release base. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:C4A7

Bore step before the first contact.

```asm
; Source    M   X   Instruction       Interpretation
08:C4A7   8   8   JSR $C72E
08:C4AA   8   8   BNE $08:C4D7      ; A hub already in mode four bypasses motion, map sampling and emission.
08:C4AC   8   8   REP #$20
08:C4AE  16   8   LDA $08
08:C4B0  16   8   SEC
08:C4B1  16   8   SBC $37           ; Subtract the step as a word. It starts at four.
08:C4B3  16   8   STA $08
08:C4B5  16   8   SEP #$20
08:C4B7   8   8   JSR $C71E         ; Move the hub to the current tip Y plus sixteen before any final alignment.
08:C4BA   8   8   DEC $35
08:C4BC   8   8   BEQ $08:C4D8      ; Countdown reaching zero skips the remaining checks.
08:C4BE   8   8   LDA $36
08:C4C0   8   8   BNE $08:C4D7
08:C4C2   8   8   INC $35           ; No initial contact yet, so undo the decrement and test Y minus seven.
08:C4C4   8   8   JSL $04BE4F
08:C4C8   8   8   AND #$7F          ; A raw value $80 is clear, $04 is a hit.
08:C4CA   8   8   BEQ $08:C4D7
08:C4CC   8   8   JSR $C69C         ; Return status is ignored. There is no release-effect command at this site.
08:C4CF   8   8   STZ $37
08:C4D1   8   8   LDA #$02
08:C4D3   8   8   STA $37           ; The step low byte becomes two even if the pool was full.
08:C4D5   8   8   INC $36           ; The new nonzero contact flag suppresses future probes.
08:C4D7   8   8   RTS
```

### 08:C4D8

Seventh two-pixel step.

```asm
; Source    M   X   Instruction       Interpretation
08:C4D8   8   8   REP #$20
08:C4DA  16   8   LDA $08
08:C4DC  16   8   STA $37           ; Replace the step word with the unaligned Y.
08:C4DE  16   8   AND #$FFFD        ; Clear bit one. The hub is still at the pre-alignment Y plus sixteen.
08:C4E1  16   8   STA $08
08:C4E3  16   8   SEP #$20
08:C4E5   8   8   LDA #$30
08:C4E7   8   8   STA $35           ; Set 48 for the next phase.
08:C4E9   8   8   LDA #$08
08:C4EB   8   8   STA $03
08:C4ED   8   8   RTS
```

### 08:C69C

Ceiling request.

```asm
; Source    M   X   Instruction       Interpretation
08:C69C   8   8   REP #$10
08:C69E   8  16   JSL $02D859       ; Search forty leading words beginning at $1818.
08:C6A2   8  16   BNE $08:C6D9      ; A failed search skips writes and returns low A=1, C set and Z clear.
08:C6A4   8  16   INC $0000,X
08:C6A7   8  16   LDA #$16
08:C6A9   8  16   STA $000A,X       ; Actor $16, separate from the earlier release plume $21.
08:C6AC   8  16   LDA $18
08:C6AE   8  16   STA $0018,X
08:C6B1   8  16   LDA $16
08:C6B3   8  16   STA $0016,X
08:C6B6   8  16   LDA $10           ; Use the saved +$10 flags, even if the live +$11 differs.
08:C6B8   8  16   STA $0011,X
08:C6BB   8  16   LDA #$08
08:C6BD   8  16   STA $000B,X       ; Selector eight.
08:C6C0   8  16   REP #$20
08:C6C2  16  16   LDA $05
08:C6C4  16  16   STA $0005,X       ; Copy integer X without replacing the existing slot fraction.
08:C6C7  16  16   LDA $08
08:C6C9  16  16   SEC
08:C6CA  16  16   SBC #$000C        ; Subtract twelve from the post-move Y modulo 65536. C/V on success reflect this subtraction.
08:C6CD  16  16   STA $0008,X
08:C6D0  16  16   LDA $3C
08:C6D2  16  16   STA $001E,X       ; The effect stores the permanent base pointer, independent of the bit and hub.
08:C6D5  16  16   SEP #$30
08:C6D7   8   8   LDA #$00          ; Return low A zero and Z set on success.
08:C6D9   8   8   SEP #$10
08:C6DB   8   8   RTS               ; D and DBR preserved, M8/X8, Y preserved, X truncated to the lookup result low byte.
```

### 02:F6F6

Active small-pool worker.

```asm
; Source    M   X   Instruction       Interpretation
02:F6F6   8   8   LDX $01
02:F6F8   8   8   JSR ($F6FC,X)     ; Primary phase zero installs the pose, two submits it. Reuse the $16 review for the other producers.
02:F6FB   8   8   RTL
```

### 02:F702

First dispatch after allocation.

```asm
; Source    M   X   Instruction       Interpretation
02:F702   8   8   SEP #$30
02:F704   8   8   STZ $12           ; Reset priority and set phase two.
02:F706   8   8   LDA #$02
02:F708   8   8   STA $01
02:F70A   8   8   LDA $11
02:F70C   8   8   AND #$CF          ; Clear bits four and five of the copied flags.
02:F70E   8   8   STA $11
02:F710   8   8   LDA $0B
02:F712   8   8   JSL $04B967       ; For assembly $58 and selector eight the sequence starts at $3F:9D59. It supplies duration sixteen, marker $80 and image 28.
02:F716   8   8   RTS
```

### 02:F717

Hold without animation advance.

```asm
; Source    M   X   Instruction       Interpretation
02:F717   8   8   SEP #$20
02:F719   8   8   JSL $02D636       ; Submit before testing the owner. No step of $04:B94A occurs here.
02:F71D   8   8   REP #$10
02:F71F   8  16   LDX $1E
02:F721   8  16   LDA $003B,X       ; Read the raw byte at base +$3B. Neither the base occupancy nor its selector is checked.
02:F724   8  16   SEP #$10
02:F726   8   8   CMP #$02
02:F728   8   8   BEQ $02:F72B      ; Blink values zero and one both retain the effect.
02:F72A   8   8   RTS
```

### 02:F72B

Effect release.

```asm
; Source    M   X   Instruction       Interpretation
02:F72B   8   8   JSL $02D928       ; Exact value two releases the record after that visit’s submission.
02:F72F   8   8   RTS
```

### 07:F0E3

Base collapse.

```asm
; Source    M   X   Instruction       Interpretation
07:F0E3   8   8   JSR $F159         ; The existing review covers the 96-count blink pattern.
07:F0E6   8   8   LDA $36
07:F0E8   8   8   BNE $07:F0F2
07:F0EA   8   8   LDA #$02
07:F0EC   8   8   STA $3B           ; Publish two once the counter reaches zero.
07:F0EE   8   8   JSL $02D917       ; Clear the base header without clearing the signal or invalidating the child pointer.
07:F0F2   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-actor-drill-waying.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-service-04be4f.md`
- `docs/parity/native-code/x3/x3-actor-drimole-w.md`
- `docs/parity/native-code/x3/x3-pool-f527-21.md`
- `XSharp.Enemies.X3/Enemies/Functional/DrillWaying.cs`
- `XSharp.Enemies.X3/Enemies/Functional/DrillWayingEffect.cs`
- `XSharp.Tests/X3DrillWayingReviewTests.cs`

## Open questions

- Regression. Vary the material mask, pre-alignment parity and slot capacity. Initial Y 146 and 148 both finish at 128 with different hub coordinates. Run 96 base collapse calls with an ordinary effect pass after each. The pose stays at $3F:9D59 and the final pass submits before clearing.
- DrillWaying.Bore uses the same saved countdown, step change and final alignment. DrillWayingEffect.Emit preserves a base entity reference. Its OnThink checks object lifetime. Native code follows an unchecked address and tests the exact byte two, including after a cleared header.
- The fixture fixes update order and a synthetic material table. Compare slot reuse between base release and the next effect scan, especially if other actors can occupy the address before that scan. Actual rendering and whole-room timing remain open.
