# X2 — Overdrive Ostrich damage, recoil and first defeat submission

Entry `$08:E9E9` at file offset `$0469E9` in the unheadered image. X2 USA. Type three ID $35, D at the body, DBR=$06, M8 X8, decimal clear. $08:E9DD latches a weapon inhibit on literal zero player HP, services pending player displacement, then calls the receiver at $08:E9E9. A successful hit sends command $21 before testing remaining HP. A lethal hit bypasses flash and recoil, applies the hit direction and submits pose $15 immediately. Both tails mirror +$0E into $7F:CD96. Mode four checks the completion sign before each subsequent animation and shared defeat visit.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D at body | +$01 | 1 | Body mode four selects defeat. | `08:E708`, `08:EA3B` |
| D at body | +$02 | 2 | Recoil action and nested phase, reset on defeat. | `08:E9FF`, `08:EA17`, `08:EA19`, `08:EA3D`, `08:EA3F` |
| D at body | +$0E | 1 | Presentation flag mirrored on both tails. | `08:EA22`, `08:EA4B` |
| D at body | +$11 | 1 | Body attribute bit six tracks accepted-hit facing. | `08:EA0E`, `08:EA13`, `08:EA2B`, `08:EA30` |
| D at body | +$27 | 1 | Remaining health in low seven bits. | `08:E9F5` |
| D at body | +$30 | 1 | Weapon inhibit on literal zero player HP. | `08:E9E4` |
| D at body | +$33 | 1 | Shared status and completion sign. | `08:EA37`, `08:F089` |
| D at body | +$35 | 1 | Surviving-hit flash timer. | `08:E9FD` |
| Low WRAM | $09FF | 1 | Raw player HP. | `08:E9DD` |
| Low WRAM | $1F1D | 1 | Player control lock. | `08:EA34` |
| Low WRAM | $1F2D | 1 | Accepted-hit facing bits. | `08:EA10`, `08:EA2D` |
| Low WRAM | $1F2F | 1 | Weapon damage column. | `08:EA05` |
| Long WRAM | $7F:CD96 | 1 | Mirror of the body presentation flag. | `08:EA24`, `08:EA4D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:E711` | `89 F0` | `08` | `08:F089` | `08:E70A` | Overdrive Ostrich defeat callback at offset four. |
| `08:E9E7` | `6D F6` | `08` | `08:F66D` | `08:E9E6` | Apply pending player displacement before testing weapons. |
| `08:E9EA` | `9A D7 08` | encoded | `08:D79A` | `08:E9E9` | Scan for an accepted hit. |
| `08:E9F2` | `1E 85 00` | encoded | `00:851E` | `08:E9F1` | Request command $21. |
| `08:EA1C` | `77 F4` | `08` | `08:F477` | `08:EA1B` | Refresh the flash. The common decrement still runs during recoil. |
| `08:EA1F` | `59 D8 00` | encoded | `00:D859` | `08:EA1E` | Submit the current body. |
| `08:EA44` | `90 C6 08` | encoded | `08:C690` | `08:EA43` | Select pose $15. |
| `08:EA48` | `59 D8 00` | encoded | `00:D859` | `08:EA47` | Submit the selected frame on this same visit. |
| `08:F08E` | `C9 F6` | `08` | `08:F6C9` | `08:F08D` | Tick the selected animation via $08:F6C9. |
| `08:F091` | `CB BF 2A` | encoded | `2A:BFCB` | `08:F090` | Run the common defeat machine. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:E708

Body callback dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:E708   8   8   LDX $01           ; Read the top-level byte offset.
08:E70A   8   8   JMP ($E70D,X)     ; Dispatch through the current program bank. The lethal receiver stores offset four.
```

### 08:E9DD

Pre-contact gate, successful damage and the surviving-hit tail.

```asm
; Source    M   X   Instruction       Interpretation
08:E9DD   8   8   LDA $09FF         ; Read raw player HP.
08:E9E0   8   8   BNE $08:E9E6
08:E9E2   8   8   LDA #$01
08:E9E4   8   8   STA $30           ; Set the receiver inhibit only on literal zero.
08:E9E6   8   8   JSR $F66D         ; Apply pending player displacement before testing weapons.
08:E9E9   8   8   JSL $08D79A       ; Scan for an accepted hit.
08:E9ED   8   8   BEQ $08:EA1B      ; Z skips the hit command and state changes.
08:E9EF   8   8   LDA #$21
08:E9F1   8   8   JSL $00851E       ; Request command $21.
08:E9F5   8   8   LDA $27
08:E9F7   8   8   AND #$7F          ; Ignore the pending-hit sign.
08:E9F9   8   8   BEQ $08:EA29      ; Zero health takes precedence over recoil.
08:E9FB   8   8   LDA #$3C
08:E9FD   8   8   STA $35           ; Load the 60-count hit timer.
08:E9FF   8   8   LDA $02
08:EA01   8   8   CMP #$02
08:EA03   8   8   BEQ $08:EA1B      ; Do not restart action two.
08:EA05   8   8   LDA $1F2F         ; Read the accepted weapon column.
08:EA08   8   8   CMP #$07
08:EA0A   8   8   BNE $08:EA1B      ; Only column seven selects recoil.
08:EA0C   8   8   LDA #$40
08:EA0E   8   8   TRB $11           ; Clear the old horizontal direction.
08:EA10   8   8   LDA $1F2D
08:EA13   8   8   TSB $11           ; Merge the hit-facing bits.
08:EA15   8   8   LDA #$02
08:EA17   8   8   STA $02           ; Enter action two.
08:EA19   8   8   STZ $03           ; Clear its nested offset.
08:EA1B   8   8   JSR $F477         ; Refresh the flash. The common decrement still runs during recoil.
08:EA1E   8   8   JSL $00D859       ; Submit the current body.
08:EA22   8   8   LDA $0E
08:EA24   8   8   STA $7FCD96       ; Publish its presentation flag to the shared long mirror.
08:EA28   8   8   RTS
```

### 08:EA29

Lethal receiver tail.

```asm
; Source    M   X   Instruction       Interpretation
08:EA29   8   8   LDA #$40
08:EA2B   8   8   TRB $11           ; Clear the old facing bit.
08:EA2D   8   8   LDA $1F2D
08:EA30   8   8   TSB $11           ; Apply the hit-facing bits.
08:EA32   8   8   LDA #$01
08:EA34   8   8   STA $1F1D         ; Lock player control.
08:EA37   8   8   STZ $33           ; Clear completion.
08:EA39   8   8   LDA #$04
08:EA3B   8   8   STA $01           ; Switch to mode four.
08:EA3D   8   8   STZ $02           ; Reset the common action and phase.
08:EA3F   8   8   STZ $03
08:EA41   8   8   LDA #$15
08:EA43   8   8   JSL $08C690       ; Select pose $15.
08:EA47   8   8   JSL $00D859       ; Submit the selected frame on this same visit.
08:EA4B   8   8   LDA $0E
08:EA4D   8   8   STA $7FCD96       ; Publish the same presentation flag as on the ordinary tail.
08:EA51   8   8   RTS
```

### 08:F089

Pretest completion before advancing mode four.

```asm
; Source    M   X   Instruction       Interpretation
08:F089   8   8   LDA $33           ; Read the shared completion byte.
08:F08B   8   8   BMI $08:F095      ; Negative takes the separately traced $08:F095 ordinary or rematch finish.
08:F08D   8   8   JSR $F6C9         ; Tick the selected animation via $08:F6C9.
08:F090   8   8   JSL $2ABFCB       ; Run the common defeat machine.
08:F094   8   8   RTS               ; A newly negative result is tested on the next visit.
```

## Sources

- `docs/parity/native-code/x2/x2-boss-damage.md`
- `docs/parity/native-code/x2/x2-shared-2ac082.md`
- `docs/parity/native-code/x2/x2-shared-0093a8.md`
- `docs/parity/native-code/x2/x2-boss-victory.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-12.md`
- `tools/parity/test_x2_bank00_defeat.py`
- `XSharp/Engine/Entities/Enemies/Bosses/Boss.cs`
- `docs/parity/native-code/x2/x2-overdrive-ostrich.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-07.md`
- `XSharp.Bosses.X2/Controllers/OverdriveOstrichControl.cs`
- `XSharp.Bosses.X2/OverdriveOstrich.cs`
- `tools/parity/test_x2_boss_victory.py`

## Open questions

- Use event 99 at (6184,908) and a centered post-launch buster against one HP. The lethal hit at t0 gives +$14=$CDD9, frame $31, Cx4 packet source $0F:F0FB. The first shared callback is t1. Under continuous admission registration is t62, the first $02/$05 request is t63 and the first $09/$80 opportunity is t64 when $09CC=t. The final palette step occurs at t582 and the stage signal at t644. The isolated rematch control sets bit six and selects reload.
- At raw $09FF=0 with no pending displacement, +$30 becomes one and the aligned shot is ignored. Weapon seven at 24 HP leaves $95, sets the hit timer to 60 and exits with 59. It enters action two only if not there already. At three HP the same weapon leaves $80 and enters mode four without the action-two store.
- OverdriveOstrichControl.AcceptHit selects pose 21 on zero health. Advance decrements HitTimer on surviving hits even in recoil. The host feeds DefeatComplete from its Exploding state. Check that completion separately against the ordinary positive signal, rematch reload and the subsequent player update. The controlled pose does not exercise every arena approach or moving-background phase.
