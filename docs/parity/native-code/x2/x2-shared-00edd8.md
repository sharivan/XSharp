# X2 — Title grid dispatch separates active presentation from the last yield

Entry `$00:EDD8` at file offset `$006DD8` in the unheadered image. The local call at $00:922C enters $EDCB from title choice one. It saves status and D once, narrows both widths and repeatedly selects a handler through the six words at $00:EE07. The byte index is at D+$01 with D=$1E58 and DBR=$06. The return site $EDD8 calls a separate data service before the active-byte test at $EDDB. Active passes update the grid cursor, sixteen grid records, one feedback record and the fixed control pair before resetting D to zero. Inactive passes skip that group. Both paths run the display finalizer and yield with D=0. The inactive path then restores the original page and flags.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Scene D | +$00 | 2 | Active flag and byte displacement for the six handler words. | `00:EDD3`, `00:EDDB`, `00:EE16`, `00:EE1A` |
| Scene D | +$04 | 1 | Grid column. | `00:EE60` |
| Scene D | +$07 | 1 | Grid row. | `00:EE62` |
| Scene D | +$1C | 16 | Scene-local grid, initialized in descending order. | `00:EE6A`, `00:EE6D` |
| Scene D | +$40 | 2 | Feedback selector and count. | `00:EE24`, `00:EE26` |
| Low WRAM | $1F22 | 2 | Paired HUD controls, both set to displacement four. | `00:EE1E`, `00:EE21` |
| Bank $7E | $FFCB | 16 | Source for the initial grid copy. | `00:EE64`, `00:EE66` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:EE07` | `13 EE` | `00` | `00:EE13` | `00:EDD5` | Initialize the screen. |
| `00:EE09` | `73 EE` | `00` | `00:EE73` | `00:EDD5` | Enter the brightness ramp. |
| `00:EE0B` | `81 EE` | `00` | `00:EE81` | `00:EDD5` | Move the grid cursor. |
| `00:EE0D` | `13 EF` | `00` | `00:EF13` | `00:EDD5` | Count down to exit. |
| `00:EE0F` | `1E EF` | `00` | `00:EF1E` | `00:EDD5` | Fade and clear. |
| `00:EE11` | `38 EF` | `00` | `00:EF38` | `00:EDD5` | Count down to the cursor phase. |
| `00:EDD9` | `0B F3` | `00` | `00:F30B` | `00:EDD8` | External data dependency. The setup probe stops on entry to this service. |
| `00:EDE0` | `56 82 01` | encoded | `01:8256` | `00:EDDF` | Visit the cursor at $0D18 before the sixteen grid records. |
| `00:EDE4` | `18 F4 00` | encoded | `00:F418` | `00:EDE3` | Run sixteen record updates. |
| `00:EDE8` | `F5 F4 00` | encoded | `00:F4F5` | `00:EDE7` | Update the separate feedback record after all sixteen. |
| `00:EDEC` | `DA F4` | `00` | `00:F4DA` | `00:EDEB` | Run the two fixed control records. |
| `00:EDF3` | `5A D2` | `00` | `00:D25A` | `00:EDF2` | Call the display finalizer. |
| `00:EDF6` | `5F 81` | `00` | `00:815F` | `00:EDF5` | Suspend the active pass. |
| `00:EDFF` | `5A D2` | `00` | `00:D25A` | `00:EDFE` | The finalizer still runs once. |
| `00:EE02` | `5F 81` | `00` | `00:815F` | `00:EE01` | Yield before restoring context. |
| `00:EE14` | `55 DA` | `00` | `00:DA55` | `00:EE13` | Clear WRAM from $09D8 through $1F75, including scene state. |
| `00:EE2B` | `57 84 00` | encoded | `00:8457` | `00:EE2A` | Issue command $1E before changing D. |
| `00:EE36` | `B6 AF` | `00` | `00:AFB6` | `00:EE35` | Submit list $7C. |
| `00:EE39` | `5F 81` | `00` | `00:815F` | `00:EE38` | Wait after the first list. |
| `00:EE3E` | `B6 AF` | `00` | `00:AFB6` | `00:EE3D` | Submit list $4A. |
| `00:EE41` | `5F 81` | `00` | `00:815F` | `00:EE40` | Wait after the second list. |
| `00:EE46` | `B6 AF` | `00` | `00:AFB6` | `00:EE45` | Submit list $56. |
| `00:EE49` | `5F 81` | `00` | `00:815F` | `00:EE48` | Wait after the third list. |
| `00:EE4E` | `11 80 01` | encoded | `01:8011` | `00:EE4D` | Call the byte-index palette entry with Y=$CE. |
| `00:EE5A` | `00 80 01` | encoded | `01:8000` | `00:EE59` | Submit Y=$0142 with bias X=$0040. |
| `00:EE70` | `A4 F4` | `00` | `00:F4A4` | `00:EE6F` | Install the two fixed controls before returning to the common path. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:EDCB

Existing title entry, retained here for the complete six-word table.

```asm
; Source    M   X   Instruction       Interpretation
00:EDCB   8   8   PHP               ; Stack P before changing widths.
00:EDCC   8   8   PHD
00:EDCD   8   8   SEP #$30
00:EDCF   8   8   PEA $1E58         ; The back edge reinstalls D without saving the caller again.
00:EDD2   8   8   PLD
00:EDD3   8   8   LDX $01           ; Use a byte displacement, with no range guard in this prefix.
00:EDD5   8   8   JSR ($EE07,X)     ; Call the selected local routine.
```

### 00:EDD8

Common return and active continuation.

```asm
; Source    M   X   Instruction       Interpretation
00:EDD8   8   8   JSR $F30B         ; External data dependency. The setup probe stops on entry to this service.
00:EDDB   8   8   LDA $00           ; Separate continuation probe reads the active byte.
00:EDDD   8   8   BEQ $00:EDFA      ; Zero skips the entire presentation group.
00:EDDF   8   8   JSL $018256       ; Visit the cursor at $0D18 before the sixteen grid records.
00:EDE3   8   8   JSL $00F418       ; Run sixteen record updates.
00:EDE7   8   8   JSL $00F4F5       ; Update the separate feedback record after all sixteen.
00:EDEB   8   8   JSR $F4DA         ; Run the two fixed control records.
00:EDEE   8   8   PEA $0000
00:EDF1   8   8   PLD               ; Use D zero for finalization and scheduling.
00:EDF2   8   8   JSR $D25A         ; Call the display finalizer.
00:EDF5   8   8   JSR $815F         ; Suspend the active pass.
00:EDF8   8   8   BRA $00:EDCF      ; Reinstall the page and dispatch again.
```

### 00:EDFA

Inactive finalization.

```asm
; Source    M   X   Instruction       Interpretation
00:EDFA   8   8   PEA $0000
00:EDFD   8   8   PLD               ; Switch to D zero without a grid pass.
00:EDFE   8   8   JSR $D25A         ; The finalizer still runs once.
00:EE01   8   8   JSR $815F         ; Yield before restoring context.
00:EE04   8   8   PLD               ; Recover caller D.
00:EE05   8   8   PLP               ; Recover caller P including the register widths.
```

### 00:EE06

Return to the title continuation with byte widths in its ordinary caller.

```asm
; Source    M   X   Instruction       Interpretation
00:EE06   8   8   RTS               ; The instruction consumes no immediate operands.
```

### 00:EE13

Initialize the scene and issue one command.

```asm
; Source    M   X   Instruction       Interpretation
00:EE13   8   8   JSR $DA55         ; Clear WRAM from $09D8 through $1F75, including scene state.
00:EE16   8   8   INC $00           ; Enter active state one after the clear.
00:EE18   8   8   LDA #$02
00:EE1A   8   8   STA $01           ; Select the phase-two brightness handler.
00:EE1C   8   8   LDA #$04
00:EE1E   8   8   STA $1F23         ; Set the second HUD selector to its clearing state.
00:EE21   8   8   STA $1F22         ; Set the first HUD selector likewise.
00:EE24   8   8   STZ $40           ; Clear the feedback selector and countdown.
00:EE26   8   8   STZ $41
00:EE28   8   8   LDA #$1E
00:EE2A   8   8   JSL $008457       ; Issue command $1E before changing D.
00:EE2E   8   8   PHD
00:EE2F   8   8   PEA $0000
00:EE32   8   8   PLD               ; Load D zero for the display services.
```

### 00:EE33

Three request boundaries followed by palette submissions.

```asm
; Source    M   X   Instruction       Interpretation
00:EE33   8   8   LDY #$7C
00:EE35   8   8   JSR $AFB6         ; Submit list $7C.
00:EE38   8   8   JSR $815F         ; Wait after the first list.
00:EE3B   8   8   LDY #$4A
00:EE3D   8   8   JSR $AFB6         ; Submit list $4A.
00:EE40   8   8   JSR $815F         ; Wait after the second list.
00:EE43   8   8   LDY #$56
00:EE45   8   8   JSR $AFB6         ; Submit list $56.
00:EE48   8   8   JSR $815F         ; Wait after the third list.
00:EE4B   8   8   LDY #$CE
00:EE4D   8   8   JSL $018011       ; Call the byte-index palette entry with Y=$CE.
00:EE51   8   8   REP #$10          ; Widen indexes for the following call.
00:EE53   8  16   LDY #$0142
00:EE56   8  16   LDX #$0040
00:EE59   8  16   JSL $018000       ; Submit Y=$0142 with bias X=$0040.
00:EE5D   8  16   SEP #$10          ; Restore byte indexes.
00:EE5F   8   8   PLD               ; Restore the scene page.
```

### 00:EE60

Prepare the visible grid and fixed controls.

```asm
; Source    M   X   Instruction       Interpretation
00:EE60   8   8   STZ $04           ; Reset the column and row.
00:EE62   8   8   STZ $07
00:EE64   8   8   LDX #$0F          ; Start at grid slot fifteen.
00:EE66   8   8   LDA $7EFFCB,X     ; Read the separate long WRAM buffer.
00:EE6A   8   8   STA $1C,X         ; Write the corresponding local byte.
00:EE6C   8   8   DEX
00:EE6D   8   8   BPL $00:EE66      ; DEX supplies N. Stop after slot zero.
00:EE6F   8   8   JSR $F4A4         ; Install the two fixed controls before returning to the common path.
00:EE72   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-shared-0084ef.md`
- `docs/parity/native-code/x2/x2-shared-00859d.md`
- `docs/parity/native-code/x2/x2-shared-0085f7.md`
- `docs/parity/native-code/x2/x2-shared-008619.md`
- `docs/parity/native-code/x2/x2-shared-00f418.md`
- `docs/parity/native-code/x2/x2-shared-00f4a4.md`
- `XSharp/Engine/X1IntroPassword.cs`
- `XSharpShared/Engine/Menus/X1PasswordScreen.cs`
- `XSharp/Engine/Entities/HUD/X1PasswordHUD.cs`
- `docs/parity/native-code/x2/x2-service-018011.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/parity/native-code/x2/x2-service-00d25a.md`
- `docs/parity/native-code/x2/x2-service-008457.md`
- `tools/parity/test_x2_bank00_route.py`

## Open questions

- For phase zero the regression starts with word registers and nonzero D, sees both HUD selectors set to four, three waits after list requests $7C, $4A and $56, two palette requests and both fixed controls. The phase-zero test ends at the data-service entry. The independent active-pass test starts at the flag read, observes 18 priority requests including the cursor at $0D18 and reaches the back edge. The phase-eight test starts with a live page and sees $DA55 clear the active flag. The following inactive pass returns with matching D, P and stack depth.
- X1IntroPassword.CanShowIntroPassword restricts the existing host sequence to the first game and stage zero. X1PasswordScreen.Count is twelve. This title path has a different launch point, a grid of sixteen and a separate feedback record. Keep those commitments distinct when measuring scheduler or draw cost.
- The $F30B call is an explicit boundary. No result is synthesized and there is no continuous execution claim across it. The probe isolates command dispatch, list execution, palette requests, the scheduler and final display work. Palette effects, visible output and duration in video fields remain open.
