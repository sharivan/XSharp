# X2 — Overdrive Ostrich opening request and body readback

Entry `$08:E78B` at file offset `$04678B` in the unheadered image. X2 USA. D selects type 3 ID $35 and DBR=$06. Decimal clear. On stage 7 the readiness checks at $08:E74E lead to this command pair, then the existing $08:E79D setup falls into $08:E7FE. Take t0 as the first ready visit to event 99, actor at $0D18 and camera (6048,792). The boss moves from (6184,908) to (5920,920), requests role 4 at $0D58 and polls immediately. The ascending $00:CEE4 scan runs that new role on t0 and its role 2 child at $0D98 on t89. The jump command follows on t111, coordinates are saved on t142 and the signal is set on t172 after the body turn. The body reads it on t173 and enters step 4 at (6226,775) with X rate zero and signed upward rate −768. Motion starts on the next turn.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $35 at D | +$03 | 1 | Step displacement 0 → 2 → 4. | `08:E7FE`, `08:E849`, `08:E853` |
| Type 3 ID $35 at D | +$05 | 2 | Body integer X. | `08:E82B`, `08:E861` |
| Type 3 ID $35 at D | +$08 | 2 | Body integer Y. | `08:E830`, `08:E867` |
| Type 3 ID $35 at D | +$11 | 1 | Body flags. Bit 6 is the horizontal direction. | `08:E837`, `08:E878`, `08:E880` |
| Type 3 ID $35 at D | +$1A | 2 | Horizontal 8.8 rate. | `08:E86E` |
| Type 3 ID $35 at D | +$1C | 2 | Signed upward 8.8 rate. | `08:E86C` |
| Type 3 ID $35 at D | +$1E | 1 | Gravity in 1/256 pixel units. | `08:E884` |
| New slot at X | +$00 | 1 | Activation byte. | `08:E81C` |
| New slot at X | +$0A | 2 | ID $35, role 4. | `08:E821`, `08:E826` |
| New slot at X | +$33 | 1 | Nonzero for the opening. | `08:E83E` |
| Low WRAM | $1F39 | 1 | Gate for the second command. | `08:E791` |
| Low WRAM | $1F1F | 2 | Current body direct page. | `08:E871` |
| Long WRAM | $7F:CD90 | 1 | Zero while waiting. Any nonzero value is accepted. | `08:E843`, `08:E84B` |
| Long WRAM | $7F:CD91 | 2 | Projected integer X. | `08:E85D` |
| Long WRAM | $7F:CD93 | 2 | Last integer Y. | `08:E863` |
| Long WRAM | $7F:CD95 | 1 | Saved direction flags. | `08:E87A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:E808` | `18 E8` | `08` | `08:E818` | `08:E800` | Action 6 step 0 requests the runner. |
| `08:E80A` | `4B E8` | `08` | `08:E84B` | `08:E800` | Action 6 step 2 polls the signal. |
| `08:E78E` | `9D 84 00` | encoded | `00:849D` | `08:E78D` | Submit command $5E. Probe logs the argument only. |
| `08:E79A` | `57 84 00` | encoded | `00:8457` | `08:E799` | Submit command $27 and fall into $08:E79D. |
| `08:E804` | `59 D8 00` | encoded | `00:D859` | `08:E803` | Screen-window test and submission for the primary. At camera X−128 it clears +$0E. |
| `08:E819` | `E5 DA 00` | encoded | `00:DAE5` | `08:E818` | Find a type-three slot. Return with M8 X16. No Z guard precedes INC. |
| `08:E858` | `90 C6 08` | encoded | `08:C690` | `08:E857` | Select pose $11 before replacing the coordinates. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:E78B

Ready body, M8 X8

```asm
; Source    M   X   Instruction       Interpretation
08:E78B   8   8   LDA #$5E          ; Stage-specific setup above has already committed action 4 and $00A3=4.
08:E78D   8   8   JSL $00849D       ; Submit command $5E. Probe logs the argument only.
08:E791   8   8   LDA $001F39       ; Read the long bank-zero enable byte.
08:E795   8   8   BEQ $08:E79D      ; Z skips the second request and joins the existing body setup.
08:E797   8   8   LDA #$27
08:E799   8   8   JSL $008457       ; Submit command $27 and fall into $08:E79D.
```

### 08:E7FE

Body action 6 dispatch and shared display return

```asm
; Source    M   X   Instruction       Interpretation
08:E7FE   8   8   LDX $03           ; The setup has selected pose $0C and reset the step.
08:E800   8   8   JSR ($E808,X)     ; Step is already a byte displacement. New requests return with X16, later polls with X8.
08:E803   8   8   JSL $00D859       ; Screen-window test and submission for the primary. At camera X−128 it clears +$0E.
08:E807   8   8   RTS               ; Return through the action caller.
```

### 08:E818

First poll allocates the runner

```asm
; Source    M   X   Instruction       Interpretation
08:E818   8   8   JSL $00DAE5       ; Find a type-three slot. Return with M8 X16. No Z guard precedes INC.
```

### 08:E81C

Activate a second instance of ID $35

```asm
; Source    M   X   Instruction       Interpretation
08:E81C   8  16   INC $0000,X       ; Activate the selected record unconditionally.
08:E81F   8  16   LDA #$35
08:E821   8  16   STA $000A,X       ; Copy the actor ID, with a separate role at the next byte.
08:E824   8  16   LDA #$04
08:E826   8  16   STA $000B,X       ; Role 4 dispatches to $08:F152.
08:E829   8  16   REP #$20
08:E82B  16  16   LDA $05
08:E82D  16  16   STA $0005,X       ; Copy only integer positions using the wide index.
08:E830  16  16   LDA $08
08:E832  16  16   STA $0008,X
08:E835  16  16   SEP #$20
08:E837   8  16   LDA $11
08:E839   8  16   STA $0011,X       ; Copy the body flags including direction.
08:E83C   8  16   LDA #$01
08:E83E   8  16   STA $0033,X       ; Opening variant requests the one-visit delay.
08:E841   8  16   LDA #$00
08:E843   8  16   STA $7FCD90       ; Invalidate the previous handoff before polling.
08:E847   8  16   LDA #$02
08:E849   8  16   STA $03           ; Subsequent visits enter directly at $08:E84B.
```

### 08:E84B

Wait for role 2 to signal

```asm
; Source    M   X   Instruction       Interpretation
08:E84B   8   8   LDA $7FCD90       ; The initial fallthrough has X16. Repeated calls have X8. Both instructions are index independent.
08:E84F   8   8   BEQ $08:E886      ; Z returns immediately. The new request cleared this byte, so only a later poll can advance.
```

### 08:E851

Copy the completed jump into the body

```asm
; Source    M   X   Instruction       Interpretation
08:E851   8   8   LDA #$04
08:E853   8   8   STA $03           ; Step 4 will resolve the fall on its next dispatch.
08:E855   8   8   LDA #$11
08:E857   8   8   JSL $08C690       ; Select pose $11 before replacing the coordinates.
08:E85B   8   8   REP #$20
08:E85D  16   8   LDA $7FCD91       ; Import the saved projected X.
08:E861  16   8   STA $05
08:E863  16   8   LDA $7FCD93       ; Import the integer Y that first failed the display test.
08:E867  16   8   STA $08
08:E869  16   8   LDA #$FD00
08:E86C  16   8   STA $1C           ; Upward velocity −3 pixels per update.
08:E86E  16   8   STZ $1A           ; Clear horizontal rate.
08:E870  16   8   TDC
08:E871  16   8   STA $1F1F         ; Publish D as the current boss slot.
08:E874  16   8   SEP #$20
08:E876   8   8   LDA #$40
08:E878   8   8   TRB $11           ; Clear facing bit 6 without changing the remaining flags.
08:E87A   8   8   LDA $7FCD95
08:E87E   8   8   AND #$40
08:E880   8   8   TSB $11           ; Merge bit 6 alone from the child’s flags.
08:E882   8   8   LDA #$40
08:E884   8   8   STA $1E           ; Gravity byte $40. This branch ends with M8 X8.
08:E886   8   8   RTS               ; Both waits and successful readback return to $08:E803.
```

## Sources

- `docs/parity/native-code/x2/x2-overdrive-ostrich.md`
- `docs/parity/native-code/x2/x2-shared-08e9e9.md`
- `docs/parity/native-code/x2/x2-actor-tiranos.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-07.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/bosses/review/X2-OverdriveOstrich.md`
- `XSharp.Bosses.X2/OverdriveOstrich.cs`
- `XSharp.Bosses.X2/Controllers/OverdriveOstrichControl.cs`
- `XSharp.Tests/X2OverdriveOstrichControlTests.cs`
- `docs/parity/native-code/x2/x2-shared-08ca5c.md`
- `docs/parity/native-code/x2/x2-pool-f653-24.md`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `XSharp.Bosses.X2/Controllers/OverdriveRunnerControl.cs`
- `XSharp.Tests/X2OverdriveRunnerControlTests.cs`
- `XSharp.Bosses.X2/OverdriveAtlas.cs`
- `tools/parity/test_x2_boss_victory.py`
- `tools/parity/test_x2_bank08_ostrich_runner.py`

## Open questions

- The same scan with body at $0D58 or $0D98 first visits role 4 on t1 and role 2 on t90. The signal arrives on t173 and the body consumes it on t174 or t173 respectively. Temporarily occupying $0D58 on t0 alone with body at $0D18 also delays the read to t174. These are slot controls, with player and camera held fixed and both command calls observed only at their CPU boundary.
- OverdriveOstrich.OnThink advances an active runner before the body and initializes the runner after body output. The isolated .NET 9 controllers in that order reach run, anticipation, jump, wait, signal and fall on visits 1, 91, 113, 144, 174, 174. Matching the three ordinary slot visits instead gives 0, 89, 111, 142, 172, 173. The same exit coordinates conceal the timing difference. Verify the actual scene slot order, pauses and rendering separately.
- The allocator scans 15 words at $0040-byte intervals from $0D18. A directed capacity check reaches both edge slots and, with all 15 busy, X=$10D8 and Z clear. The caller still increments the next family’s first byte and copies the role there. Normal room occupancy at that boundary is unproven.
