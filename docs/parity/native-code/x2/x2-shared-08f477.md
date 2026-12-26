# X2 — Overdrive Ostrich palette save, combat prepass and recoil exception

Entry `$08:F477` at file offset `$047477` in the unheadered image. X2 USA. D selects type 3 ID $35 and DBR=$06. Decimal clear. M8 X8 on each entry. The introduction masks +$11 to save +$33. Every combat visit restores that selector before the action dispatch. After the weapon receiver the active timer uses global clock bit one except during recoil, which still consumes visits. Both actions restore the saved palette when the decrement reaches zero. Defeat clears +$33 for a different lifetime.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $35 at D | +$01 | 1 | Top-level mode after the initial wait. | `08:E7A1` |
| Type 3 ID $35 at D | +$02 | 1 | Introduction offset six or combat action two during recoil. | `08:E7A5`, `08:F47B` |
| Type 3 ID $35 at D | +$03 | 1 | Nested byte offset. | `08:E7A7` |
| Type 3 ID $35 at D | +$05 | 2 | Integer body X relative to the active camera. | `08:E7D4` |
| Type 3 ID $35 at D | +$08 | 2 | Integer body Y relative to the active camera. | `08:E7DD` |
| Type 3 ID $35 at D | +$11 | 1 | Object attributes. Bit six selects facing. Bits one through three are the palette. | `08:E7A9`, `08:E7E6`, `08:E981`, `08:E987`, `08:F481`, `08:F487`, `08:F492`, `08:F498`, `08:F49E` |
| Type 3 ID $35 at D | +$12 | 1 | Presentation class four. | `08:E7C1` |
| Type 3 ID $35 at D | +$1A | 4 | Horizontal and upward 8.8 velocities. | `08:E7DF`, `08:E7E1` |
| Type 3 ID $35 at D | +$20 | 2 | Standing descriptor pointer. | `08:E7EB` |
| Type 3 ID $35 at D | +$26 | 1 | Contact damage. | `08:E7B1` |
| Type 3 ID $35 at D | +$27 | 1 | Boss HP before challenge and fill. | `08:E7B3` |
| Type 3 ID $35 at D | +$30 | 1 | Receiver inhibit, cleared for the introduction. | `08:E7C3` |
| Type 3 ID $35 at D | +$33 | 1 | Saved palette bits until the lethal tail at $08:EA37 repurposes this byte. | `08:E7AD`, `08:E985`, `08:F485`, `08:F49C` |
| Type 3 ID $35 at D | +$34 | 1 | Introduction countdown. | `08:E7FC` |
| Type 3 ID $35 at D | +$35 | 1 | Surviving-hit countdown. | `08:E7B5`, `08:F477`, `08:F494` |
| Type 3 ID $35 at D | +$38 | 1 | Pending carry visits. | `08:E7C5` |
| Type 3 ID $35 at D | +$3B | 1 | Damage-row mask. | `08:E7C9` |
| Type 3 ID $35 at D | +$3C | 3 | Three adjacent initial bytes, zero, zero and $FF. | `08:E7B7`, `08:E7B9`, `08:E7BD` |
| Low WRAM | $00CF | 1 | Shared introduction byte set to two. | `08:E7F1` |
| Low WRAM | $09CC | 1 | Clock for the two-on, two-off flash. | `08:F489` |
| Low WRAM | $1E5D | 2 | Camera X, integer pixels. | `08:E7CD` |
| Low WRAM | $1E60 | 2 | Camera Y, integer pixels. | `08:E7D6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:E7E9` | `06 CF` | `06` | `06:CF06` | `08:E7E8` | Standing descriptor in DBR $06. |
| `08:E79E` | `22 DA 00` | encoded | `00:DA22` | `08:E79D` | Resolve the type-three group and attributes from ID $35. |
| `08:E7F7` | `90 C6 08` | encoded | `08:C690` | `08:E7F6` | Select animation $0C for the new group. |
| `08:E97E` | `E5 E2 08` | encoded | `08:E2E5` | `08:E97D` | Inhibit the receiver if the player already has zero low-seven HP. |
| `08:EA1C` | `77 F4` | `08` | `08:F477` | `08:EA1B` | Apply timer and palette effects before $08:EA1E submits the body. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:E79D

Initialize the introduction after resource admission.

```asm
; Source    M   X   Instruction       Interpretation
08:E79D   8   8   JSL $00DA22       ; Resolve the type-three group and attributes from ID $35.
08:E7A1   8   8   STZ $01           ; Return to the active top-level entry.
08:E7A3   8   8   LDA #$06
08:E7A5   8   8   STA $02           ; Start action six with nested offset zero.
08:E7A7   8   8   STZ $03
08:E7A9   8   8   LDA $11
08:E7AB   8   8   AND #$0E          ; Keep only OBJ palette bits one through three.
08:E7AD   8   8   STA $33           ; Save them across animation and damage callbacks.
08:E7AF   8   8   LDA #$04
08:E7B1   8   8   STA $26           ; Contact damage four.
08:E7B3   8   8   STZ $27           ; Clear the health byte before the fill sequence.
08:E7B5   8   8   STZ $35           ; Clear the byte countdown. This leaves its upper neighbor intact.
08:E7B7   8   8   STZ $3C           ; Reset two local control bytes.
08:E7B9   8   8   STZ $3D
08:E7BB   8   8   LDA #$FF
08:E7BD   8   8   STA $3E           ; Initialize +$3E to the all-ones sentinel.
08:E7BF   8   8   LDA #$04
08:E7C1   8   8   STA $12           ; Use presentation class four.
08:E7C3   8   8   STZ $30           ; Clear the receiver inhibit.
08:E7C5   8   8   STZ $38           ; No pending player carry.
08:E7C7   8   8   LDA #$FF
08:E7C9   8   8   STA $3B           ; Start with every damage-row bit enabled.
08:E7CB   8   8   REP #$20          ; Widen A while retaining byte indices.
08:E7CD  16   8   LDA $1E5D
08:E7D0  16   8   SEC
08:E7D1  16   8   SBC #$0080        ; Subtract 128 from camera X with carry set.
08:E7D4  16   8   STA $05           ; Replace integer X without changing +$04.
08:E7D6  16   8   LDA $1E60
08:E7D9  16   8   CLC
08:E7DA  16   8   ADC #$0080        ; Add 128 to camera Y with carry clear.
08:E7DD  16   8   STA $08           ; Replace integer Y without changing +$07.
08:E7DF  16   8   STZ $1A           ; Clear both velocity words.
08:E7E1  16   8   STZ $1C
08:E7E3  16   8   LDA #$0040
08:E7E6  16   8   TRB $11           ; Clear facing bit six without changing the adjacent presentation class.
08:E7E8  16   8   LDA #$CF06
08:E7EB  16   8   STA $20           ; Install the standing contact descriptor.
08:E7ED  16   8   SEP #$30          ; Restore byte widths.
08:E7EF   8   8   LDA #$02
08:E7F1   8   8   STA $00CF         ; Store two to absolute $00CF, independent of D.
08:E7F4   8   8   LDA #$0C
08:E7F6   8   8   JSL $08C690       ; Select animation $0C for the new group.
08:E7FA   8   8   LDA #$14
08:E7FC   8   8   STA $34           ; Store 20 before the introduction dispatch at $E7FE.
```

### 08:E97D

Combat entry before the indexed action call.

```asm
; Source    M   X   Instruction       Interpretation
08:E97D   8   8   JSL $08E2E5       ; Inhibit the receiver if the player already has zero low-seven HP.
08:E981   8   8   LDA $11
08:E983   8   8   AND #$F1          ; Drop the old palette only.
08:E985   8   8   ORA $33           ; Merge the saved selector.
08:E987   8   8   STA $11           ; Publish before $08:E989 reads the action.
```

### 08:EA1B

Incoming call from the surviving receiver tail.

```asm
; Source    M   X   Instruction       Interpretation
08:EA1B   8   8   JSR $F477         ; Apply timer and palette effects before $08:EA1E submits the body.
```

### 08:F477

Consume the hit countdown, respecting the recoil palette.

```asm
; Source    M   X   Instruction       Interpretation
08:F477   8   8   LDA $35           ; Load the timer after the weapon check.
08:F479   8   8   BEQ $08:F4A0      ; A zero count preserves the current selector.
08:F47B   8   8   LDA $02
08:F47D   8   8   CMP #$02          ; Compare the action byte with recoil.
08:F47F   8   8   BEQ $08:F494      ; Recoil skips the clock and first restore.
08:F481   8   8   LDA $11
08:F483   8   8   AND #$F1          ; Retain bits zero and four through seven.
08:F485   8   8   ORA $33           ; Restore the saved mask.
08:F487   8   8   STA $11
08:F489   8   8   LDA $09CC         ; Read the global clock.
08:F48C   8   8   LSR A
08:F48D   8   8   LSR A             ; Carry now holds original bit one.
08:F48E   8   8   BCC $08:F494      ; Clear carry leaves the selector visible.
08:F490   8   8   LDA #$0E
08:F492   8   8   TRB $11           ; Clear bits $0E when carry is set.
08:F494   8   8   DEC $35           ; Decrement on all active paths.
08:F496   8   8   BNE $08:F4A0      ; Nonzero keeps the current phase until the next body visit.
08:F498   8   8   LDA $11
08:F49A   8   8   AND #$F1
08:F49C   8   8   ORA $33           ; Reapply the saved selector at expiry, even for recoil.
08:F49E   8   8   STA $11
08:F4A0   8   8   RTS               ; Return to the surviving tail with byte widths.
```

## Sources

- `docs/parity/native-code/x2/x2-boss-damage.md`
- `XSharp/Engine/Entities/Enemies/Bosses/Boss.cs`
- `XSharp/Engine/Entities/Sprite.cs`
- `tools/parity/test_x2_boss_victory.py`
- `docs/parity/native-code/x2/x2-overdrive-ostrich.md`
- `docs/parity/native-code/x2/x2-shared-08e9e9.md`
- `docs/parity/native-code/x2/x2-actor-tiranos.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-07.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/bosses/review/X2-OverdriveOstrich.md`
- `XSharp.Bosses.X2/OverdriveOstrich.cs`
- `XSharp.Bosses.X2/Controllers/OverdriveOstrichControl.cs`
- `XSharp.Tests/X2OverdriveOstrichControlTests.cs`
- `tools/parity/test_x2_bank07_08_crab_ostrich.py`

## Open questions

- Set $7F:834D=$E7 for the type-three resource key in $06:A3B5 and camera (6056,812). From $08:E79D to $08:E7FE the group is $49, attribute $A7, saved mask six, origin (5928,940), shape $CF06, initial duration 20 and +$17=$80 after animation $0C is selected. The hit and carry timers are cleared. A sentinel $B3 in +$36 survives these instructions. Bulk resets and later action writes have separate lifetimes.
- Regression palette_samples uses event 99 at (6184,908), 24 HP, facing left with attribute $A7 and saved mask six. The aligned uncharged buster leaves $97, action four and timer 59. Clocks 0..3 yield $A7,$A7,$A1,$A1. Column seven instead leaves $95, recoil two and 59 with $A7 on all four clocks. Subsequent recoil code at $08:F01F and $08:F051 can itself install bits $0C. A single remaining visit restores $06 even then.
- OverdriveOstrich calls MakeBlinking(60) for a surviving hit outside recoil. Boss.OnBlink toggles a palette on even blink ages. Check shifted global clocks and Crystal Hunter interruption independently. An equal cooldown in OverdriveOstrichControl.Advance alone cannot establish the phase or the rendered colors. Bubble Crab at $07:CA70 tests the same frame bit without a recoil gate.
