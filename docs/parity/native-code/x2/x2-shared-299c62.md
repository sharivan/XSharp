# X2 — Serges, entering combat and the mapped input wait

Entry `$29:9C62` at file offset `$149C62` in the unheadered image. After the roaming body fills its meter, $29:9BDC sets +$02=$0C and +$33=20. With D on actor $56, role zero, +$01=2, DBR=$06 and byte registers, $29:9BED dispatches through $29:9C54 plus this even offset. The word at $29:9C60 selects $29:9C62. The last decrement clears +$02 for selection on a later scan. In the same scan, with no hit, $29:9C32 admits the $4000 mapped rising edge when the new offset is below four. That replaces the choice with eight. $29:9C5C routes offset eight to $29:9D07. This is the other route around the normal chooser before the projectile action.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$02 | 1 | Even offset. Both completed waits request zero. The downstream input gate may still replace it with eight. | `29:9C66`, `29:9D1E` |
| Actor at D | +$03 | 1 | One-time setup flag for offset eight. Cleared together with the offset when the timer expires. | `29:9D07`, `29:9D0B`, `29:9D20` |
| Actor at D | +$33 | 1 | Introductory delay 20 or alternate wait 60. Both count to zero by predecrement. | `29:9C62`, `29:9D13`, `29:9D1A` |
| Actor at D | +$37 | 1 | Bit zero is asserted on entry to the alternate wait. Subsequent consumers decide its lifetime. | `29:9D0F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `29:9D18` | `86 A2` | `29` | `29:A286` | `29:9D17` | Tail into the control cursor initializer. Group $7C resolves to $2F:BF02 with duration 32. |
| `29:9D23` | `8B A2` | `29` | `29:A28B` | `29:9D22` | Tail into $08:C673 via the local wrapper. Its RTS returns to the body pass. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 29:9C62

Delay after the introductory health fill

```asm
; Source    M   X   Instruction       Interpretation
29:9C62   8   8   DEC $33           ; Byte predecrement. Zero on entry becomes $FF.
29:9C64   8   8   BNE $29:9C68      ; Nonzero result preserves offset $0C for another pass.
29:9C66   8   8   STZ $02           ; Expose action zero to later tests in the current body pass.
29:9C68   8   8   RTS               ; Return to $29:9BF0 without drawing RNG.
```

### 29:9D07

First visit of the alternate wait

```asm
; Source    M   X   Instruction       Interpretation
29:9D07   8   8   LDX $03           ; Test the action-local initialization byte through X.
29:9D09   8   8   BNE $29:9D1A      ; Nonzero selects the running delay.
29:9D0B   8   8   INC $03           ; Increment zero to one exactly once.
29:9D0D   8   8   LDA #$01          ; Select bit zero.
29:9D0F   8   8   TSB $37           ; Set this control bit without changing the other bits. TSB also sets Z from the old value.
29:9D11   8   8   LDA #$3C          ; Sixty subsequent visits.
29:9D13   8   8   STA $33           ; The entry visit has no decrement.
29:9D15   8   8   LDA #$02          ; Pick local sequence two in the current control group.
29:9D17   8   8   JMP $A286         ; Tail into the control cursor initializer. Group $7C resolves to $2F:BF02 with duration 32.
```

### 29:9D1A

Decrement then advance the control cursor even on expiry

```asm
; Source    M   X   Instruction       Interpretation
29:9D1A   8   8   DEC $33           ; Decrement the byte timer before advancing animation.
29:9D1C   8   8   BNE $29:9D22      ; Preserve the action and marker while nonzero.
29:9D1E   8   8   STZ $02           ; Return to the chooser offset.
29:9D20   8   8   STZ $03           ; Reset the marker for whichever action survives the input gate.
29:9D22   8   8   JMP $A28B         ; Tail into $08:C673 via the local wrapper. Its RTS returns to the body pass.
```

## Sources

- `docs/parity/native-code/x2/x2-fortress-boss.md`
- `docs/parity/native-code/x2/x2-pool-fa37-25.md`
- `docs/parity/native-code/x2/x2-pool-fa37-26.md`
- `docs/parity/native-code/x2/x2-pool-fa37-27.md`
- `docs/parity/native-code/x2/x2-pause-return.md`
- `XSharp.Bosses.X2/Module.cs`
- `tools/parity/native_placements.py`
- `tools/parity/test_x2_bank01_pickups.py`
- `tools/parity/test_x2_bank29_serges.py`

## Open questions

- Stage 01 event 116, previously seen Hunter flags ($00,$21,$00) and RNG $634B admit the body into $0D58. Count from its first descent visit. Meter completion sets delay 20 at visit 178. At 198 the action clears, then the draw at $29:9C6B on 199 leaves RNG $2974 and selects $0A. See $29:A0E3 for the resulting firing arc. Player movement, resource execution and the two sound services before descent lie outside the experiment.
- Controlled mapped words at $0A10/$0A0E run through $00:E55A. The rising $4000 edge on the last wait selects eight, a held bit or rising $8000 leaves zero. With +$33=2 the same edge arrives one scan early and has no effect. An injected zero timer wraps to 255. These controls establish the mapped bit. They assume no particular physical button configuration.
- Offset eight consumes a setup visit and 60 further scans. A fresh edge on expiry reselects it immediately. Without the fresh edge, +$02 and +$03 remain zero until a new decision. Both paths leave RNG unchanged during the wait. The reviewed X2BossesModule has no actor $56 registration. Preserve the order of resolution, input and selection when implementing this X2-specific encounter.
