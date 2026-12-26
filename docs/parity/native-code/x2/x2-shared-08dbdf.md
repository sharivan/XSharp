# X2 — Camera lower-bound damage and the shared hurt entry

Entry `$08:DBDF` at file offset `$045BDF` in the unheadered image. The foreground camera uses D=$1E58, DBR=$06, M16 and X8. When a candidate Y exceeds its effective maximum the caller clamps it, then compares player Y minus 32 with maximum plus 224 using the sign of the wrapped word difference. A nonnegative result and any low seven health bits trigger damage $7F. The long call at $08:DBDF saves P and forces byte registers, then branches past the second prologue at $08:DBE4 into the existing common hurt body. That body first queues $8E and then replaces it by $8C on lethal damage. The final health byte has bit seven set. PLP restores the camera widths and status before the upper-bound check. There is no direct action dispatch or immediate stage reset here.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Camera at $1E58 | +$08 | 2 | Current candidate Y, clamped before the hit test. | `00:E0D1`, `00:E0D5` |
| Camera at $1E58 | +$14 | 2 | Effective top-left Y maximum. | `00:E0CF` |
| Low WRAM | $0000 | 2 | Temporary lower screen edge, later reused as damage scratch. | `00:E0DB`, `00:E0E5` |
| Low WRAM | $09E0 | 2 | Player integer Y. | `00:E0DE` |
| Low WRAM | $09FE | 1 | Pending damage $7F. | `00:E0F4` |
| Low WRAM | $09FF | 1 | Health byte masked to seven bits by the word load and AND. | `00:E0EA`, `00:E0ED` |
| Low WRAM | $0A07 | 2 | Adjacent byte written to eight and hold byte incremented. | `08:DBE7`, `08:DBEC` |
| Low WRAM | $0A7B | 1 | Initial hurt request, replaced by death on a lethal result. | `08:DBF1` |
| Low WRAM | $0A7D | 1 | Saved-phase flag in bit seven. | `08:DBF6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:E0F8` | `DF DB 08` | encoded | `08:DBDF` | `00:E0F7` | Call with word A and byte indexes. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:E0CF

Existing foreground camera clamp and long call.

```asm
; Source    M   X   Instruction       Interpretation
00:E0CF  16   8   LDA $14
00:E0D1  16   8   CMP $08           ; Compare the active maximum against the candidate.
00:E0D3  16   8   BPL $00:E0FB      ; No clamping means no damage check here.
00:E0D5  16   8   STA $08           ; Replace the candidate with the maximum.
00:E0D7  16   8   CLC
00:E0D8  16   8   ADC #$00E0        ; Add the 224-pixel screen height.
00:E0DB  16   8   STA $0000
00:E0DE  16   8   LDA $09E0
00:E0E1  16   8   CLC
00:E0E2  16   8   ADC #$FFE0        ; Subtract 32 from player integer Y.
00:E0E5  16   8   CMP $0000
00:E0E8  16   8   BMI $00:E103      ; A negative difference returns before the upper-bound check.
00:E0EA  16   8   LDA $09FF
00:E0ED  16   8   AND #$007F        ; Require at least one low health bit.
00:E0F0  16   8   BEQ $00:E103
00:E0F2  16   8   LDX #$7F
00:E0F4  16   8   STX $09FE         ; Set the damage byte to $7F.
00:E0F7  16   8   JSL $08DBDF       ; Call with word A and byte indexes.
```

### 08:DBDF

Camera-specific entry.

```asm
; Source    M   X   Instruction       Interpretation
08:DBDF  16   8   PHP               ; Save the comparison status.
08:DBE0  16   8   SEP #$30          ; Force byte registers.
08:DBE2   8   8   BRA $08:DBE7      ; Skip the second PHP and SEP. The common epilogue consumes this one saved P.
```

### 08:DBE7

Shared request prefix from the existing damage review.

```asm
; Source    M   X   Instruction       Interpretation
08:DBE7   8   8   INC $0A08         ; Increment the player hold byte independently of D.
08:DBEA   8   8   LDA #$08
08:DBEC   8   8   STA $0A07         ; Set the adjacent byte to eight.
08:DBEF   8   8   LDA #$8E
08:DBF1   8   8   STA $0A7B         ; Queue the hurt action before testing lethal damage.
08:DBF4   8   8   LDA #$80
08:DBF6   8   8   TRB $0A7D         ; Clear the saved-phase bit and proceed to the existing damage body.
```

## Sources

- `docs/parity/native-code/x2/x2-camera-scroll.md`
- `docs/parity/native-code/x2/x2-service-08dc3c.md`
- `docs/parity/native-code/x2/x2-player-states.md`
- `XSharp.Gameplay.X2/X2CameraBoundsControl.cs`
- `XSharp/Engine/Entities/NativeCameraBoundsControl.cs`
- `XSharp/Engine/Entities/NativeCameraBoundsController.cs`
- `tools/parity/test_x2_bank08_objects.py`

## Open questions

- For maximum $0300 compare player offsets 255 and 256, candidate at the maximum versus one past, and health $80 versus $20. The trigger is inclusive at offset 256 only after the clamp. At normal HP it is lethal with and without armor. The test observes the intermediate $8E request, final $8C and cleared phase-restore bit.
- The shared armor branch reduces $7F to $7D. Synthetic HP 125 dies while 126 and 127 retain one and two respectively, requesting event $0D through a hook. These are arithmetic boundaries outside ordinary player capacity. The probe verifies status restoration and the initial writes without running the eventual player action.
- X2CameraBoundsControl inherits NativeCameraBoundsControl.Clamp, which returns bounded coordinates. It has no HP input or hurt-request output. Verify the separate host out-of-world handler against the native precondition that actual camera clamping occurred, especially for a player beyond the edge while the candidate already equals the maximum.
