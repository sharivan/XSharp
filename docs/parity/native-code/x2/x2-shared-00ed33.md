# X2 — Options repeat requires shared direction bits and reverses tie priority

Entry `$00:ED33` at file offset `$006D33` in the unheadered image. The $00:EAEB call occurs only when the sampled high-byte edge has neither vertical bit. D=0, DBR=$06, M8/X8. The phase at $7E:FF84 selects one of two word pointers. Phase zero arms a forty-count timer on a vertical held bit. Phase two intersects current and previous held bytes before decrementing. Any vertical overlap sustains the timer. On zero the program chooses Up when bit three of current input is set, otherwise Down. It then stores four for subsequent repeats. The caller normalizes the resulting byte to one of eight rows.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D | $A9 | 1 | High byte of current raw controller state. | `00:ED3F`, `00:ED52`, `00:ED68` |
| D | $AB | 1 | High byte of the preceding raw state. | `00:ED54` |
| Bank $7E | $FF80 | 1 | Row byte incremented or decremented upon expiry. | `00:ED6E`, `00:ED75`, `00:ED7A` |
| Bank $7E | $FF84 | 1 | Even byte offset selecting the next handler. | `00:ED33`, `00:ED47`, `00:ED5C` |
| Bank $7E | $FF85 | 1 | First delay forty, subsequent delay four. | `00:ED4D`, `00:ED61`, `00:ED80` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:ED3B` | `3F ED` | `00` | `00:ED3F` | `00:ED38` | Phase zero arms repeat. |
| `00:ED3D` | `52 ED` | `00` | `00:ED52` | `00:ED38` | Phase two tracks sustained motion. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:ED33

Dispatch by phase.

```asm
; Source    M   X   Instruction       Interpretation
00:ED33   8   8   LDA $7EFF84       ; Byte displacement zero or two.
00:ED37   8   8   TAX
00:ED38   8   8   JMP ($ED3B,X)     ; Two short handler addresses in program bank zero.
```

### 00:ED3F

Wait for a held vertical bit.

```asm
; Source    M   X   Instruction       Interpretation
00:ED3F   8   8   LDA $A9           ; Current high input byte.
00:ED41   8   8   AND #$0C
00:ED43   8   8   BEQ $00:ED51      ; No vertical bit leaves the timer untouched.
00:ED45   8   8   LDA #$02
00:ED47   8   8   STA $7EFF84       ; Arm the repeated path.
00:ED4B   8   8   LDA #$28
00:ED4D   8   8   STA $7EFF85       ; Store forty. No decrement on this call.
00:ED51   8   8   RTS
```

### 00:ED52

Require one direction common to the two samples.

```asm
; Source    M   X   Instruction       Interpretation
00:ED52   8   8   LDA $A9
00:ED54   8   8   AND $AB           ; Intersect with the previous sample before masking.
00:ED56   8   8   AND #$0C
00:ED58   8   8   BNE $00:ED61      ; Any overlap suffices.
00:ED5A   8   8   LDA #$00
00:ED5C   8   8   STA $7EFF84       ; Reset only phase. The old timer is retained until the next arm.
00:ED60   8   8   RTS
```

### 00:ED61

Expiry prefers Up.

```asm
; Source    M   X   Instruction       Interpretation
00:ED61   8   8   LDA $7EFF85
00:ED65   8   8   DEC A             ; Eight-bit predecrement with wrap.
00:ED66   8   8   BNE $00:ED80      ; Nonzero saves the decremented count.
00:ED68   8   8   LDA $A9
00:ED6A   8   8   AND #$08          ; Test current Up independently of which bit was shared.
00:ED6C   8   8   BEQ $00:ED75
00:ED6E   8   8   LDA $7EFF80
00:ED72   8   8   DEC A             ; Move up even when Down is also set.
00:ED73   8   8   BRA $00:ED7A
```

### 00:ED75

Down, reload or remaining count.

```asm
; Source    M   X   Instruction       Interpretation
00:ED75   8   8   LDA $7EFF80
00:ED79   8   8   INC A             ; Increment for Down.
00:ED7A   8   8   STA $7EFF80       ; Store the raw resulting row without normalizing it.
00:ED7E   8   8   LDA #$04          ; Four between repeats.
00:ED80   8   8   STA $7EFF85       ; The nonzero-count path also stores here.
00:ED84   8   8   RTS               ; N and Z reflect the new count from DEC or LDA.
```

## Sources

- `docs/parity/native-code/x2/x2-shared-00e56b.md`
- `docs/parity/native-code/x2/x2-shared-0084f5.md`
- `docs/parity/native-code/x2/x2-shared-008619.md`
- `docs/parity/native-code/x2/x2-shared-0085f7.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `tools/parity/test_x2_bank00_high.py`
- `tools/parity/test_x2_scene_services.py`
- `XSharp/Engine/GamepadSettings.cs`
- `XSharp/Engine/PauseSettings.cs`
- `XSharp/Engine/PauseEquipmentMenu.cs`
- `XSharp/Engine/Input/JoystickInputMapper.cs`
- `XSharp.Tests/GamepadSettingsTests.cs`
- `tools/parity/test_x2_bank00_options.py`

## Open questions

- With both directions continuously sampled through the relocated controller reader, the first loop visit moves from row one to two. The second arms forty. The first repeated step moves back to row one on visit 42 and the next to zero on visit 46. The row-zero visit has seven waits. Visits count options-loop entries, independently of scheduler and raw-sampling frequency.
- A new opposite edge enters the direct motion path and leaves the armed phase and count intact. With no shared direction the next hold visit clears the phase only. An armed zero count decrements to 255. A forced overlap in only the Down bit still chooses Up on expiry when the current byte contains both directions. X3 $00:ECB6..ECFB matches the full seventy bytes of both handlers. The comparison verifies the two preceding X3 directory words separately.
- JoystickInputMapper.Read combines physical directions into a flags word. PauseSettings.UpdatePauseSettings accepts a pressed mask. To model the title menu retain current and previous samples and track both the hold phase and timer. The observations do not prescribe the behavior of host settings pages.
