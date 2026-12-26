# X2 — Playback READY slot, suppression and phase release on visit 164

Entry `$00:8EF9` at file offset `$000EF9` in the unheadered image. Displacement two at $00:8E59 enters with D=0, DBR=$06, M8/X8 and binary arithmetic. The first visit marks the substate and performs a display pass before activating $1CF8 directly. This is slot 39 of 40 at $1818 + 39×32. The code increments its active byte and writes class $0A without allocation or ownership checks. Parameter +$0B is left intact. With the preceding $DA55 clear and no intervening owner, this supplies the zero parameter considered open in the class review. A branch may cancel the activation. Every later visit dispatches effects and both cameras, restores system D and P and runs the display pass before reading the active byte. Zero advances the phase to four, clears the substate and increments $1F39 modulo 256.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D | $3B | 2 | Phase and setup latch. Setup runs once, then each admitted visit checks for release. | `00:8E57`, `00:8EF9`, `00:8EFD`, `00:8F6D`, `00:8F6F` |
| Low WRAM | $1F23 | 1 | Display control assigned before slot activation. | `00:8F01`, `00:8F04` |
| Low WRAM | $1CF8 | 1 | Active byte of the final effect record. No free-slot search here. | `00:8F07`, `00:8F34`, `00:8F66` |
| Low WRAM | $1D02 | 2 | Effect class $0A and inherited parameter. Only the first byte is written. | `00:8F0C`, `00:8F58` |
| Low WRAM | $1FAD | 1 | Stage byte, combined with the first resource selector. | `00:8F0F` |
| Low WRAM | $1F18 | 1 | First resource selector. Both zero selects the special camera path. | `00:8F12`, `00:8F15` |
| Low WRAM | $1FB2 | 1 | Nonzero suppresses the newly activated effect on the ordinary branch. | `00:8F2F`, `00:8F32`, `00:8F34` |
| Low WRAM | $1E62 | 1 | One of three byte overrides when both selectors were zero. | `00:8F2A` |
| Low WRAM | $1E64 | 1 | Second camera override, also four. | `00:8F25` |
| Low WRAM | $1E6F | 1 | First override written, five. | `00:8F20` |
| Low WRAM | $1E80 | 8 | Four 16-bit setup values. | `00:8F3C`, `00:8F42`, `00:8F48`, `00:8F4E` |
| Low WRAM | $1F39 | 1 | Incremented after the final display pass, on release only. | `00:8F71` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:8E5E` | `F9 8E` | `00` | `00:8EF9` | `00:8E59` | Displacement two selects the READY setup and release gate. |
| `00:8F05` | `5A D2` | `00` | `00:D25A` | `00:8F04` | Display pass happens before activating the slot. |
| `00:8F1A` | `DC DD` | `00` | `00:DDDC` | `00:8F19` | When both are zero, call the first camera routine with P and D saved. |
| `00:8F54` | `41 86` | `00` | `00:8641` | `00:8F53` | Schedule the rising ramp in task slot $40. There is no synchronous READY update on this visit. |
| `00:8F59` | `08 D0` | `00` | `00:D008` | `00:8F58` | Traverse the 40-slot pool. D is reused during the effect pass. |
| `00:8F5C` | `DC DD` | `00` | `00:DDDC` | `00:8F5B` | First camera controller. |
| `00:8F5F` | `DC DE` | `00` | `00:DEDC` | `00:8F5E` | Second camera controller. |
| `00:8F64` | `5A D2` | `00` | `00:D25A` | `00:8F63` | Run display preparation before the release test. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8E57

Existing indexed dispatch, included to verify the phase-two pointer.

```asm
; Source    M   X   Instruction       Interpretation
00:8E57   8   8   LDX $3B           ; Byte displacement from system D.
00:8E59   8   8   JMP ($8E5C,X)     ; Table words live in program bank zero.
```

### 00:8EF9

First visit. Prepare and optionally customize the camera.

```asm
; Source    M   X   Instruction       Interpretation
00:8EF9   8   8   LDX $3C
00:8EFB   8   8   BNE $00:8F56      ; Any nonzero substate chooses the effect-update pass.
00:8EFD   8   8   INC $3C           ; Increment from zero before presentation work.
00:8EFF   8   8   LDA #$04
00:8F01   8   8   STA $1F23         ; Set display control byte four.
00:8F04   8   8   JSR $D25A         ; Display pass happens before activating the slot.
00:8F07   8   8   INC $1CF8         ; Direct increment. A stale $FF would wrap to zero.
00:8F0A   8   8   LDA #$0A
00:8F0C   8   8   STA $1D02         ; Write only class $0A. The next byte is inherited.
00:8F0F   8   8   LDA $1FAD
00:8F12   8   8   ORA $1F18
00:8F15   8   8   BNE $00:8F2F      ; Any nonzero stage or first resource selects the suppression check.
00:8F17   8   8   PHP
00:8F18   8   8   PHD
00:8F19   8   8   JSR $DDDC         ; When both are zero, call the first camera routine with P and D saved.
00:8F1C   8   8   PLD
00:8F1D   8   8   PLP
```

### 00:8F1E

Resume in original M8 and X8.

```asm
; Source    M   X   Instruction       Interpretation
00:8F1E   8   8   LDA #$05
00:8F20   8   8   STA $1E6F         ; Special camera parameters 5, 4, 4.
00:8F23   8   8   LDA #$04
00:8F25   8   8   STA $1E64
00:8F28   8   8   LDA #$04
00:8F2A   8   8   STA $1E62
00:8F2D   8   8   BRA $00:8F37      ; Skip the suppression check on this path.
```

### 00:8F2F

Suppression and common startup.

```asm
; Source    M   X   Instruction       Interpretation
00:8F2F   8   8   LDA $1FB2
00:8F32   8   8   BEQ $00:8F37      ; Zero keeps the activation.
00:8F34   8   8   STZ $1CF8         ; Nonzero clears just the active byte, leaving class and parameter unchanged.
00:8F37   8   8   REP #$20          ; A16, X8.
00:8F39  16   8   LDA #$0060
00:8F3C  16   8   STA $1E80         ; Seed four consecutive words with 96, 128, 128, 128.
00:8F3F  16   8   LDA #$0080
00:8F42  16   8   STA $1E82
00:8F45  16   8   LDA #$0080
00:8F48  16   8   STA $1E84
00:8F4B  16   8   LDA #$0080
00:8F4E  16   8   STA $1E86
00:8F51  16   8   SEP #$20          ; Restore A8.
00:8F53   8   8   JMP $8641         ; Schedule the rising ramp in task slot $40. There is no synchronous READY update on this visit.
```

### 00:8F56

Repeated phase-two visits.

```asm
; Source    M   X   Instruction       Interpretation
00:8F56   8   8   PHP
00:8F57   8   8   PHD
00:8F58   8   8   JSR $D008         ; Traverse the 40-slot pool. D is reused during the effect pass.
00:8F5B   8   8   JSR $DDDC         ; First camera controller.
00:8F5E   8   8   JSR $DEDC         ; Second camera controller.
00:8F61   8   8   PLD               ; Restore system D and P.
00:8F62   8   8   PLP
```

### 00:8F63

Inspect the effect after display preparation.

```asm
; Source    M   X   Instruction       Interpretation
00:8F63   8   8   JSR $D25A         ; Run display preparation before the release test.
00:8F66   8   8   LDA $1CF8
00:8F69   8   8   BNE $00:8F74      ; Return while the active byte is nonzero. A and N/Z reflect that byte.
00:8F6B   8   8   LDA #$04
00:8F6D   8   8   STA $3B           ; Continue to normal playback at displacement four.
00:8F6F   8   8   STZ $3C           ; Clear the local substate.
00:8F71   8   8   INC $1F39         ; Increment the byte on release. Its result determines N and Z.
00:8F74   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-shared-008fdb.md`
- `docs/parity/native-code/x2/x2-shared-0087fc.md`
- `docs/parity/native-code/x2/x2-proximity.md`
- `docs/parity/native-code/x2/x2-checkpoint-loader.md`
- `docs/parity/native-code/x2/x2-service-7e2686.md`
- `docs/parity/native-code/x2/x2-pool-f653-0a.md`
- `docs/parity/native-code/x2/x2-shared-008641.md`
- `docs/parity/native-code/x2/x2-service-00d25a.md`
- `XSharp/Engine/Demos/StageReadySequence.cs`
- `XSharp/Engine/Demos/X2StageOpening.cs`
- `XSharp.Tests/X2StageOpeningTests.cs`
- `tools/parity/test_x2_bank00_playback.py`

## Open questions

- Regression starts with a stale parameter $CC and runs the actual low-RAM clear. It isolates level loading, the scheduler and eight scanner tails to leave the pool empty. The first phase-two call posts $864D in slot $40. Then 164 uninterrupted calls run the native effect, both cameras and display preparation with a ready Cx4 and empty submission counter. Visit one selects group $19, resource offset zero. Visits 2..33 consume the delay. Visits 34..163 reach $D859. Visit 163 loads negative control $80 at $2F:C81C with eight ticks. Visit 164 clears the record and advances immediately, leaving the duration eight.
- A separate probe injects parameter 1 or $FF after setup and obtains resource offset $60. Direct activation therefore does not guarantee the zero branch in an occupied pool. Check actual stage loads, first-free allocations and input interruptions before treating this empty-scene trace as the only route.
- StageReadySequence.Allocated is 164 and its final record holds eight ticks. This matches the measured visit count and terminal state. X2StageOpening.ReadRemaining requires the ordinary stage phase bytes at $D0..D3. Playback advances $3B and $3C instead. The shared duration does not by itself establish playback import or presentation parity.
