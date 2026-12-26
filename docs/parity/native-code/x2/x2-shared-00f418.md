# X2 — Sixteen stage-end display slots and the shared selector override

Entry `$00:F418` at file offset `$007418` in the unheadered image. The active branch at $00:EF56 calls this long service with D=0, byte A and indexes, DBR=$06 and binary arithmetic. It saves P and D and walks $1818 through $19F8 in steps of 32, even if every +$00 byte is zero. The local call reloads an animation and tests camera admission for each slot. A zero +$01 enables first-use initialization. A nonzero $1E99 selects a common override. Normal cells reuse the local choices produced by $00:F013. The outer return restores D and status, leaves full B:A=$1A18 and does not save X or Y. Narrowing indexes can discard their high bytes.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Slot at D | +$01 | 1 | Zero requests initialization. A normal visit leaves one. | `00:F434`, `00:F438` |
| Slot at D | +$05 | 2 | Word X increases from 56 by 48 per column. | `00:F462`, `00:F464` |
| Slot at D | +$07 | 1 | Integer row retained beside the Y coordinate. | `00:F450`, `00:F454`, `00:F466` |
| Slot at D | +$08 | 2 | Word Y increases from 35 by 40 per row. | `00:F46B`, `00:F46D` |
| Slot at D | +$0B | 1 | Cell index zero through fifteen. | `00:F44E`, `00:F47D`, `00:F485` |
| Slot at D | +$11 | 1 | Attribute byte from the normal lookup or fixed $38. | `00:F476`, `00:F498` |
| Slot at D | +$16 | 1 | Animation sheet identifier. | `00:F43E`, `00:F49B` |
| Slot at D | +$18 | 1 | Cleared only on the first visit here. | `00:F43A` |
| Low WRAM | $0000 | 1 | Current choice, at an absolute address independent of D. | `00:F482`, `00:F48B` |
| Low WRAM | $1E64 | 16 | Scene offset $0C through $1B. One choice per cell. | `00:F47F` |
| Low WRAM | $1E98 | 2 | Override selector followed by enable byte. | `00:F478`, `00:F46F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:F423` | `34 F4` | `00` | `00:F434` | `00:F422` | Initialize when needed, select the figure and attempt a queue post. |
| `00:F49C` | `90 C6 08` | encoded | `08:C690` | `00:F49B` | Assign the animation immediately, including the initial timer. |
| `00:F4A0` | `59 D8 00` | encoded | `00:D859` | `00:F49F` | Test the narrow camera gate and append a pointer if space remains. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:B4DD` | `0334DD` | `00:F45F` | 4 | 1 | 1 | 4 | Four unsigned X positions, addressed by the final remainder. |
| `06:B4E1` | `0334E1` | `00:F468` | 4 | 1 | 1 | 4 | Four unsigned Y positions, addressed by the row count. |
| `06:B4E5` | `0334E5` | `00:F493` | 8 | 1 | 1 | 8 | Attributes indexed by the resolved selector. |
| `06:B4ED` | `0334ED` | `00:F48F` | 128 | 1 | 1 | 128 | Same sixteen rows as the earlier presentation writer. All 128 indexed reads are exercised using synthetic cell choices. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:F418

Full slot scan with a temporary direct page.

```asm
; Source    M   X   Instruction       Interpretation
00:F418   8   8   PHP               ; Save original status, including operand widths.
00:F419   8   8   PHD               ; Save caller D once for the whole scan.
00:F41A   8   8   REP #$20
00:F41C  16   8   LDA #$1818        ; Select the first 32-byte record.
00:F41F  16   8   TCD
00:F420  16   8   SEP #$30          ; Each local visit begins with byte A, X and Y.
00:F422   8   8   JSR $F434         ; Initialize when needed, select the figure and attempt a queue post.
00:F425   8   8   REP #$20
00:F427  16   8   TDC               ; The callee leaves D on the current record.
00:F428  16   8   CLC               ; Ignore carry from the admission path.
00:F429  16   8   ADC #$0020
00:F42C  16   8   CMP #$1A18        ; Compare the next address against the exclusive end.
00:F42F  16   8   BCC $00:F41F      ; The unsigned branch runs exactly sixteen times through $F422.
00:F431  16   8   PLD
00:F432  16   8   PLP               ; Restore status after PLD so the address comparison and restored D do not determine final flags.
```

### 00:F433

Return to the active controller.

```asm
; Source    M   X   Instruction       Interpretation
00:F433   8   8   RTL               ; RTL next reaches the caller of the two fixed controls at $00:EF5A.
```

### 00:F434

First-use cell setup.

```asm
; Source    M   X   Instruction       Interpretation
00:F434   8   8   LDA $01           ; Only +$01 gates initialization. +$00 is not tested.
00:F436   8   8   BNE $00:F46F
00:F438   8   8   INC $01           ; Change zero to one.
00:F43A   8   8   STZ $18           ; Clear +$18.
00:F43C   8   8   LDA #$55
00:F43E   8   8   STA $16           ; Assign sheet $55 before requesting the animation.
00:F440   8   8   REP #$20
00:F442  16   8   TDC
00:F443  16   8   SEC
00:F444  16   8   SBC #$1818        ; Find the byte offset within the first sixteen slots.
00:F447  16   8   LSR A
00:F448  16   8   LSR A
00:F449  16   8   LSR A
00:F44A  16   8   LSR A
00:F44B  16   8   LSR A             ; Five right shifts divide the word by 32.
00:F44C  16   8   SEP #$20
00:F44E   8   8   STA $0B           ; Store the logical index as a byte.
00:F450   8   8   STZ $07
00:F452   8   8   BRA $00:F456      ; Begin with zero complete groups of four.
```

### 00:F454

Row and column arithmetic, then the override path.

```asm
; Source    M   X   Instruction       Interpretation
00:F454   8   8   INC $07           ; Accumulate one row after each successful subtraction.
00:F456   8   8   SEC
00:F457   8   8   SBC #$04
00:F459   8   8   BCS $00:F454      ; C set means four more cells fit.
00:F45B   8   8   CLC
00:F45C   8   8   ADC #$04          ; Undo the final underflow. X gets the column from zero through three.
00:F45E   8   8   TAX
00:F45F   8   8   LDA $B4DD,X       ; Select the X coordinate in bank six.
00:F462   8   8   STA $05
00:F464   8   8   STZ $06           ; Zero-extend to a word.
00:F466   8   8   LDX $07
00:F468   8   8   LDA $B4E1,X       ; Select the Y coordinate using the row.
00:F46B   8   8   STA $08
00:F46D   8   8   STZ $09           ; The high coordinate byte is cleared. +$07 still holds the row.
00:F46F   8   8   LDA $1E99         ; Every visit tests the global override byte.
00:F472   8   8   BEQ $00:F47D
00:F474   8   8   LDA #$38
00:F476   8   8   STA $11           ; Any nonzero override forces attribute $38.
00:F478   8   8   LDA $1E98         ; Take the selector directly from $1E98.
00:F47B   8   8   BRA $00:F49B      ; Skip both normal lookups.
```

### 00:F47D

Resolve the local choice and issue both services in order.

```asm
; Source    M   X   Instruction       Interpretation
00:F47D   8   8   LDX $0B           ; Reuse +$0B on later visits.
00:F47F   8   8   LDA $1E64,X       ; Read scene offset $0C plus the logical cell.
00:F482   8   8   STA $0000         ; Use absolute scratch at zero despite the slot D.
00:F485   8   8   LDA $0B
00:F487   8   8   ASL A
00:F488   8   8   ASL A
00:F489   8   8   ASL A
00:F48A   8   8   CLC
00:F48B   8   8   ADC $0000         ; Add eight times the logical index to the choice in byte arithmetic.
00:F48E   8   8   TAX
00:F48F   8   8   LDA $B4ED,X       ; Resolve the per-position selector.
00:F492   8   8   TAX
00:F493   8   8   LDA $B4E5,X       ; The selector also indexes an attribute table.
00:F496   8   8   ORA #$30
00:F498   8   8   STA $11           ; Post the merged attribute to the current record.
00:F49A   8   8   TXA               ; Pass the selector in low A.
00:F49B   8   8   JSL $08C690       ; Assign the animation immediately, including the initial timer.
00:F49F   8   8   JSL $00D859       ; Test the narrow camera gate and append a pointer if space remains.
00:F4A3   8   8   RTS               ; Return locally even when the queue rejected the post.
```

## Sources

- `docs/parity/native-code/x2/x2-stage-route.md`
- `docs/parity/native-code/x2/x2-shared-0085f7.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-service-00d834.md`
- `XSharp/Engine/X1IntroPassword.cs`
- `XSharp/Engine/Entities/HUD/X1PasswordHUD.cs`
- `XSharpShared/Engine/Menus/X1PasswordScreen.cs`
- `tools/parity/test_x2_bank00_high.py`

## Open questions

- X1IntroPassword creates twelve X1PasswordSlotHUD entities for the first title. The X2 call visits sixteen fixed cells in ascending order, reassigns the animation each pass and shares the ordinary object queues. A cached X1 figure with a running per-slot clock would miss this reassignment.
- With cleared priority bytes and origin zero the probe observes sixteen pointers in ascending order through $0740. Seed the count at 31 to verify that only the first post fits while all sixteen selectors are still reloaded. Test all eight local choices at all positions, then use a hooked override to check call arguments without dereferencing an artificial selector.
- The grid coordinates and posts were checked before hardware rendering. The writer of $1E99 and its valid override range need further traces. No local bounds check protects stale indices in a slot with +$01 already set.
