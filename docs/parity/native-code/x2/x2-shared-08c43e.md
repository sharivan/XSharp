# X2 — Strike Chain pressed-bit injection before command processing

Entry `$08:C43E` at file offset `$04443E` in the unheadered image. The player calls this short helper at $08:9470 after input merging and before the later action and weapon checks. D=$09D8, DBR=$06 and M8/X8. If selection +$33 equals $0C, the active count +$35 is nonzero and $1F35 is nonzero, TSB sets bit $40 in the pressed byte +$3B. It leaves the held byte +$37 untouched. No edge test, allocation or counter modification occurs here. X and Y are preserved. On injection A.low=$40 and Z reports whether that bit was clear before TSB. Callers must not use Z alone to infer an injection.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player at $09D8 | +$33 | 1 | Selected weapon byte. | `08:C43E`, `08:C440` |
| Player at $09D8 | +$35 | 1 | Active shot or action count, separate from physical slot occupancy. | `08:C444` |
| Player at $09D8 | +$3B | 1 | High pressed byte. Bit $40 receives the synthetic request. | `08:C44F` |
| Low WRAM | $1F35 | 1 | Nonzero override also sampled by the selection-$0C weapon constructor. | `08:C448` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:9471` | `3E C4` | `08` | `08:C43E` | `08:9470` | Test whether the player pressed byte needs the Strike Chain bit. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:9470

Input preparation.

```asm
; Source    M   X   Instruction       Interpretation
08:9470   8   8   JSR $C43E         ; Test whether the player pressed byte needs the Strike Chain bit.
```

### 08:C43E

Three byte gates and one idempotent write.

```asm
; Source    M   X   Instruction       Interpretation
08:C43E   8   8   LDA $33
08:C440   8   8   CMP #$0C          ; Require selection $0C.
08:C442   8   8   BNE $08:C451
08:C444   8   8   LDA $35           ; Require a nonzero active count.
08:C446   8   8   BEQ $08:C451
08:C448   8   8   LDA $1F35         ; Require any nonzero value at the override byte.
08:C44B   8   8   BEQ $08:C451
08:C44D   8   8   LDA #$40          ; Select the high input byte shot bit.
08:C44F   8   8   TSB $3B           ; Merge the bit and test its previous state.
08:C451   8   8   RTS               ; Return directly on any failed gate.
```

## Sources

- `docs/parity/native-code/x2/x2-player-states.md`
- `docs/parity/native-code/x2/x2-weapon-slots.md`
- `docs/parity/native-code/x2/x2-strike-chain.md`
- `XSharp/Engine/Entities/PlayerFiringPose.cs`
- `XSharp/Engine/Entities/Weapons/X2StrikeChainWeapon.cs`
- `XSharp/Engine/PlayerFiringPose.cs`
- `tools/parity/test_x2_bank08_player.py`

## Open questions

- Vary all three gates with pressed values zero, $95 and $40. A nonzero owner byte of $80 is sufficient. Check that the held byte remains $12 and that Z distinguishes a newly set bit from a preexisting one.
- PlayerFiringPose retains Shooting through HasPlayerFiringPoseSource. X2StrikeChainWeapon.HoldsFiringPose additionally gates on host player state and simultaneous-family configuration. The native helper instead writes the pressed byte read later by multiple services. Check the update when ownership disappears or the selected weapon changes. The injection alone cannot establish that a second projectile is created.
- The later Shoryuken check at $08:C5C1 requires +$33 zero. A retained selection $0C therefore cannot pass that gate even though its synthesized bit can satisfy the preceding button test.
