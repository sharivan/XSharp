# X2 — One scheduler suspension inside the optional intermediate sequence

Entry `$00:ABCC` at file offset `$002BCC` in the unheadered image. The helper saves the caller direct page, installs zero, calls $00:815F, restores D after resumption and returns locally. The observed $00:A7E9 caller already supplies D=0, DBR=$06 and M8/X8 after display packing. It only waits when +$33 in the $0D18 record is zero. The scheduler saves the original X, Y and P. On an ordinary task resumption the last PLD leaves N and Z from the restored 16-bit D. C and V survive, and B:A holds the saved stack pointer. The normal path assumes native mode, decimal clear and a valid ordinary slot.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Direct page $0D18 | +$33 | 1 | Nonzero completion skips the scheduler wrapper. | `00:A7CF` |
| Low WRAM | $1F1E | 1 | Cleared after the scans and before packing. | `00:A7DF` |
| Direct page zero | $A0 | 1 | Active task displacement, normally a multiple of $10. | `00:8175`, `00:8148` |
| Task at $30 + X | +$00 | 2 | Suspended status and delay. Running status overwrites just the low byte. | `00:8177`, `00:814C` |
| Task at $30 + X | +$04 | 2 | Stack pointer saved after the status push. | `00:817A`, `00:8150` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:A7D4` | `A0 D0` | `00` | `00:D0A0` | `00:A7D3` | Run the first slot pass. |
| `00:A7D7` | `08 D0` | `00` | `00:D008` | `00:A7D6` | Run the small-slot scan. |
| `00:A7DA` | `80 CF` | `00` | `00:CF80` | `00:A7D9` | Run the next slot family. |
| `00:A7DD` | `07 D1` | `00` | `00:D107` | `00:A7DC` | Complete the slot group. |
| `00:A7E7` | `5A D2` | `00` | `00:D25A` | `00:A7E6` | Pack the display queues and submit the C4 request. |
| `00:A7EA` | `CC AB` | `00` | `00:ABCC` | `00:A7E9` | Suspend before restarting the optional sequence. |
| `00:ABD2` | `5F 81` | `00` | `00:815F` | `00:ABD1` | Suspend through the one-pass entry and return only after the saved stack is active again. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:A7CF

The optional sequence has just run its record handler and admission check.

```asm
; Source    M   X   Instruction       Interpretation
00:A7CF   8   8   LDA $33           ; D is $0D18. Read the completion byte after the admission call.
00:A7D1   8   8   BNE $00:A7EE      ; Any nonzero value bypasses the remaining scans and the suspension.
00:A7D3   8   8   JSR $D0A0         ; Run the first slot pass.
00:A7D6   8   8   JSR $D008         ; Run the small-slot scan.
00:A7D9   8   8   JSR $CF80         ; Run the next slot family.
00:A7DC   8   8   JSR $D107         ; Complete the slot group.
00:A7DF   8   8   STZ $1F1E         ; Clear the shared marker.
00:A7E2   8   8   PEA $0000
00:A7E5   8   8   PLD               ; Switch back to the system page before display work.
00:A7E6   8   8   JSR $D25A         ; Pack the display queues and submit the C4 request.
00:A7E9   8   8   JSR $ABCC         ; Suspend before restarting the optional sequence.
00:A7EC   8   8   BRA $00:A7AC      ; Continue at the clock increment after resumption.
```

### 00:A7EE

Nonzero completion.

```asm
; Source    M   X   Instruction       Interpretation
00:A7EE   8   8   PEA $0000
00:A7F1   8   8   PLD               ; Restore D=0 without display work.
00:A7F2   8   8   RTS               ; Consume the caller return address.
```

### 00:ABCC

The wrapper brackets a real scheduling boundary.

```asm
; Source    M   X   Instruction       Interpretation
00:ABCC   8   8   PHD               ; Push the entire 16-bit direct page independent of register widths.
00:ABCD   8   8   PEA $0000         ; Push a literal zero word.
00:ABD0   8   8   PLD               ; Select the system page, even when entered from a private page.
00:ABD1   8   8   JSR $815F         ; Suspend through the one-pass entry and return only after the saved stack is active again.
00:ABD4   8   8   PLD               ; Restore the entry direct page. This sets N and Z, retaining C and V from PLP.
00:ABD5   8   8   RTS               ; Return with X and Y restored, B:A equal to the saved S.
```

### 00:815F

Shared suspension prefix in x2-boot-scheduler, shown for the stack count.

```asm
; Source    M   X   Instruction       Interpretation
00:815F   8   8   PHX               ; Push X then Y at the incoming index width.
00:8160   8   8   PHY
00:8161   8   8   PHP               ; Save P only after the indexes.
00:8162   8   8   REP #$20
00:8164  16   8   SEP #$10          ; Use word A and byte X for the task record.
00:8166  16   8   LDA #$0102        ; Store status two with an ordinary delay of one.
00:8169  16   8   BRA $00:8175      ; Bypass the variable-delay entry.
```

### 00:8175

Save the ordinary task.

```asm
; Source    M   X   Instruction       Interpretation
00:8175  16   8   LDX $A0           ; X receives the current byte displacement from D+$A0.
00:8177  16   8   STA $30,X         ; Write status and delay in one word store.
00:8179  16   8   TSC               ; Read S after D, the inner JSR address, X, Y and P were saved.
00:817A  16   8   STA $34,X         ; Record this stack before switching away.
00:817C  16   8   SEP #$30
00:817E   8   8   BRA $00:8118      ; Resume the scheduler scan at the next task.
```

### 00:8148

Restore the selected task after its delay reaches zero.

```asm
; Source    M   X   Instruction       Interpretation
00:8148   8   8   STX $A0           ; Select the record again.
00:814A   8   8   LDA #$03
00:814C   8   8   STA $30,X         ; Set running status three.
00:814E   8   8   REP #$30
00:8150  16  16   LDA $34,X         ; Fetch the saved S into B:A.
00:8152  16  16   TCS               ; Install that stack before pulling P.
00:8153  16  16   PLP               ; Restore the incoming widths before pulling either index.
```

### 00:8154

Byte-index return in the reviewed loop.

```asm
; Source    M   X   Instruction       Interpretation
00:8154   8   8   PLY               ; Restore Y and then X. Both are words when the saved X flag is clear.
00:8155   8   8   PLX
00:8156   8   8   RTS               ; Return to the wrapper at $ABD4.
```

## Sources

- `docs/parity/native-code/x2/x2-boss-victory.md`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-shared-0081bd.md`
- `docs/parity/native-code/x2/x2-service-00d25a.md`
- `docs/parity/native-code/x2/x2-service-00d834.md`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Demos/X2StageOpening.cs`
- `tools/parity/test_x2_bank00_services.py`

## Open questions

- BaseEngine.BeginBossVictory can start the X1 victory flow or schedule departure after 390 updates. Neither branch demonstrates the optional X2 post-stage loop at $9A61 or a one-pass suspension per active visit. X2StageOpening concerns the separate first task at boot.
- With S=$013F at wrapper entry and the first task active, verify the saved S is $0138 for byte indexes and $0136 for word indexes. Repeating from the actual JSR at $A7E9 gives $0136 for byte indexes because it also pushes a local return address. The regression checks the saved header and register restoration with a synthetic post at the $8100 poll.
- The integrated visit uses the reset C4 loader and holds $7F5E and $6620 at zero. It executes the ordinary $0C handler, admission and slot scans. Setting +$33 to one skips both display packing and the wait. The isolated scheduler has no competing active tasks. A single scan need not correspond to one video frame. Slot six has a separate policy in x2-boot-scheduler.
