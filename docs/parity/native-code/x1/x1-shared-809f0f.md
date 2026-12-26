# X1 — Stage entry refills owned words, including the ninth record

X1 USA v1.0, $80:9F0F at headerless file offset $001F0F. After choosing the initial checkpoint, test bit 14 in each of nine little-endian words at $1F87. Every set bit causes a full replacement with $DC00. The low fourteen bits then hold $1C00, or 28 in 8.8 units. Both flags are set and any old fraction is discarded. An unowned word survives byte for byte even if bit 15 is set. The reviewed death retry selects the subsequent preload phase directly, bypassing this entry.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F7F | 1 | Stage-entry route flag controlling checkpoint three. | `80:9960`, `80:9963` |
| Low WRAM | $1F80 | 1 | Spare lives decremented on the separate retry path. | `80:9B54`, `80:9B59` |
| Low WRAM | $1F81 | 1 | Initial checkpoint zero or three. Both choices share the refill call. | `80:995D`, `80:9967` |
| Low WRAM | $1F87 | 16 | Eight ordinary weapon records. Each flag test is word-sized. Energy is stored with eight fractional bits. | `80:9F13`, `80:9F1B`, `80:C703` |
| Low WRAM | $1F97 | 2 | Ninth record. Initial value $4000 becomes $DC00, so the cursor admission bit survives. | `80:9F11`, `80:9F13`, `80:9F1B`, `80:C703` |
| Low WRAM | $00D2 | 3 | Major phase four, phase zero, nested substep zero. Both routes converge here. | `80:996F`, `80:9971`, `80:9973`, `80:9B5E`, `80:9B60`, `80:9B62` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:995B` | `01 B3` | `80` | `80:B301` | `80:995A` | Preceding stage resource service. |
| `80:996B` | `0F 9F` | `80` | `80:9F0F` | `80:996A` | Nine-word refill. |
| `80:9548` | `76 99` | `80` | `80:9976` | `80:9541` | Major phase four. |
| `80:997B` | `89 99` | `80` | `80:9989` | `80:9978` | Preload phase zero. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:9952

Stage entry after resource setup. D zero and M8/X8 with DBR $86.

```asm
; Source    M   X   Instruction       Interpretation
80:9952   8   8   LDA $1F7A
80:9955   8   8   ASL A
80:9956   8   8   CLC
80:9957   8   8   ADC #$04          ; The previous resource request uses twice stage plus four.
80:9959   8   8   TAY
80:995A   8   8   JSR $B301
80:995D   8   8   STZ $1F81         ; Default to checkpoint zero after the request.
80:9960   8   8   LDA $1F7F
80:9963   8   8   BEQ $80:996A      ; Both outcomes reach the refill.
80:9965   8   8   LDA #$03
80:9967   8   8   STA $1F81         ; Select checkpoint three when $1F7F is nonzero.
80:996A   8   8   JSR $9F0F         ; Refill before entering the common preload phase.
80:996D   8   8   LDA #$04
80:996F   8   8   STA $D2           ; Select major phase four.
80:9971   8   8   STZ $D3
80:9973   8   8   STZ $D4           ; Nested state zero, with $D3 also zero.
80:9975   8   8   RTS
```

### 80:9F0F

Nine-word refill. X8 is required by the immediate LDX. The absolute loop does not need D zero itself.

```asm
; Source    M   X   Instruction       Interpretation
80:9F0F   8   8   REP #$20          ; Widen A alone.
80:9F11  16   8   LDX #$10          ; Include displacement $10, which is the ninth word at $1F97.
80:9F13  16   8   BIT $1F87,X       ; Memory BIT takes V directly from bit 14 of the word. Its Z result involving A is unused.
80:9F16  16   8   BVC $80:9F1E      ; Bit 15 is insufficient. Without bit 14 preserve both bytes.
80:9F18  16   8   LDA #$DC00        ; Combine flags $C000 and fixed-point amount $1C00.
80:9F1B  16   8   STA $1F87,X       ; Replace the entire word even when the amount already equals 28.
80:9F1E  16   8   DEX
80:9F1F  16   8   DEX
80:9F20  16   8   BPL $80:9F13      ; After testing index zero the second DEX leaves X = $FE, N set and Z clear.
80:9F22  16   8   SEP #$20          ; Return M8/X8. B:A = $DC00 if any word qualified, otherwise unchanged.
80:9F24   8   8   RTS               ; Carry survives, V is original word zero bit 14. Y, D and DBR unchanged.
```

### 80:9B54

After death completion, the existing retry path selects a different start.

```asm
; Source    M   X   Instruction       Interpretation
80:9B54   8   8   LDA $1F80
80:9B57   8   8   BEQ $80:9B7D      ; Exhaustion skips this restart.
80:9B59   8   8   DEC $1F80         ; Spend one spare life. Preserve the checkpoint byte.
80:9B5C   8   8   LDA #$04
80:9B5E   8   8   STA $D2           ; Go straight to major phase four.
80:9B60   8   8   STZ $D3
80:9B62   8   8   STZ $D4           ; Select phase and substep zero. The reset calls that follow are listed in x1-life-cycle.
```

### 80:953F

Common major dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:953F   8   8   LDX $D2
80:9541   8   8   JMP ($9544,X)     ; Word at $80:9548 selects the preload dispatcher.
```

### 80:9976

Gameplay-phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:9976   8   8   LDX $D3
80:9978   8   8   JMP ($997B,X)     ; Phase zero enters $9989 without the earlier checkpoint selection or refill.
```

### 80:9989

First preload visit.

```asm
; Source    M   X   Instruction       Interpretation
80:9989   8   8   LDX $D4
80:998B   8   8   BNE $80:99D7      ; Subsequent visits use the existing preload continuation.
80:998D   8   8   INC $D4           ; Enter the resource sequence once.
```

### 80:C703

A later pause dependency. As established in x1-pause-open, X is the masked HP minus ten.

```asm
; Source    M   X   Instruction       Interpretation
80:C703   8   8   LDA $1F83,X       ; At 31 HP use displacement 21, reading $1F98. At HP 14, 16, ... 30 use low bytes beginning at $1F87.
80:C706   8   8   AND #$0F          ; Use only the low nibble. The refilled ninth high byte $DC produces 12.
80:C708   8   8   CMP #$0E
80:C70A   8   8   BCC $80:C70E      ; That value gives one HP. A low byte with nibble $0E or $0F can yield two.
80:C70C   8   8   INC $11           ; Increase the gain per transfer step.
```

## Sources

- `docs/parity/native-code/x1/x1-checkpoint-loader.md`
- `docs/parity/native-code/x1/x1-life-cycle.md`
- `docs/parity/native-code/x1/x1-pause-open.md`
- `docs/parity/native-code/x1/x1-pool-f336-01.md`
- `docs/parity/native-code/x1/x1-pool-f6a5-07.md`
- `docs/parity/native-code/x1/x1-stage-variant.md`
- `docs/parity/native-code/x1/x1-boss-victory.md`
- `docs/parity/native-code/x2/x2-stage-route.md`
- `docs/parity/native-code/x3/x3-stage-route.md`
- `XSharp/Engine/PlayerWeapons.cs`
- `XSharp/Engine/PlayerWeaponOptions.cs`
- `XSharp/Engine/NativePauseMenu.cs`
- `XSharpShared/Engine/Menus/X1PauseMenuController.cs`
- `XSharp.Tests/NativeWeaponEnergyTests.cs`
- `tools/parity/test_x1_shared_services.py`

## Open questions

- Regression case. Start with $8001, $4001 and $C000 in three records plus the ninth word $4000. Expect $8001 unchanged and the other three equal to $DC00. Exercise all 512 ownership masks and both initial checkpoint choices, then compare a retry with one life remaining.
- PlayerWeapons tracks energy separately from inventory membership. GetNativePauseView scales it to 28 units. PlayerWeaponOptions.ApplyInitialWeaponOptions runs once. Verify the specific stage-entry refill independently of grants or retries. X1PauseMenuController.ReserveHealthPerStep supplies 28 at HP 31 and zero for the low-byte cases. A retained fraction with low nibble 14 or 15 would expose a difference. Measure reachability before applying that edge case.
- In the configured X2 image $00:9FE9 scans eleven words and skips offset $10. X3 $00:A3BC handles that offset separately. For an owned word with ($1FCB & $1F00) >= $1C00 it ORs two into $0A84 and writes $DC00, otherwise leaves that word alone. These extra branches do not apply to X1.
