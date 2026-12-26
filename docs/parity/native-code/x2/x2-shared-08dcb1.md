# X2 — Door action override, save slot and competing release requests

Entry `$08:DCB1` at file offset `$045CB1` in the unheadered image. The vertical door starts with $08:DC9C then calls $08:DCB1. The first helper queues the previous hold action from $0A42 and sets the phase-restore flag. The second reads the live action at $09DA. When already $1C, it leaves the predecessor request untouched. Otherwise it saves the live action at $0A45 and $0A46, clears $0A60, queues $9C and clears the phase-restore flag. At handoff $08:DCCC, file $045CCC, reissues $0A45 with its high bit set. The very next call to $08:DCDD can replace that value again. These helpers use byte A with DBR=$06 and do not require D to address the player. The later player dispatch uses D=$09D8 to consume a pending request.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $09DA | 1 | Live action. | `08:DCB1` |
| Low WRAM | $0A45 | 1 | Second saved action, distinct from $0A42. | `08:DCB8`, `08:DCCC` |
| Low WRAM | $0A46 | 1 | Hold byte receives the action value then zero. | `08:DCBB`, `08:DCD9` |
| Low WRAM | $0A60 | 1 | Player +$88 involved in the combined control gate. | `08:DCBE` |
| Low WRAM | $0A7B | 1 | Pending action request. | `08:DCC3`, `08:DCD1` |
| Low WRAM | $0A7D | 1 | Saved-phase flag in bit seven. | `08:DCC8`, `08:DCD6` |
| Player at $09D8 | +$2F | 1 | Nonzero holds the current sequence in action $1C. | `08:A735` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:9650` | `35 A7` | `08` | `08:A735` | `08:9631` | Action $1C selected through the existing player table. |
| `01:E0A7` | `9C DC 08` | encoded | `08:DC9C` | `01:E0A6` | Restore the earlier held action and request its saved phase. |
| `01:E0AB` | `B1 DC 08` | encoded | `08:DCB1` | `01:E0AA` | Then conditionally override from the live action. |
| `01:E10D` | `CC DC 08` | encoded | `08:DCCC` | `01:E10C` | Reissue the second saved action. |
| `01:E111` | `DD DC 08` | encoded | `08:DCDD` | `01:E110` | Allow the common player gate to replace that request. |
| `08:A73A` | `73 C6 08` | encoded | `08:C673` | `08:A739` | Advance the current sequence without selecting a new one. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:E0A6

Vertical door opening caller.

```asm
; Source    M   X   Instruction       Interpretation
01:E0A6   8   8   JSL $08DC9C       ; Restore the earlier held action and request its saved phase.
01:E0AA   8   8   JSL $08DCB1       ; Then conditionally override from the live action.
```

### 01:E10C

Later door handoff.

```asm
; Source    M   X   Instruction       Interpretation
01:E10C   8   8   JSL $08DCCC       ; Reissue the second saved action.
01:E110   8   8   JSL $08DCDD       ; Allow the common player gate to replace that request.
```

### 08:DCB1

Conditional transfer request.

```asm
; Source    M   X   Instruction       Interpretation
08:DCB1   8   8   LDA $09DA         ; Read current live action instead of any pending request.
08:DCB4   8   8   CMP #$1C
08:DCB6   8   8   BEQ $08:DCCB      ; When already in action $1C leave all state untouched and return Z=1.
08:DCB8   8   8   STA $0A45         ; Save the live action in the second save byte.
08:DCBB   8   8   STA $0A46         ; Duplicate it at the hold byte, including action zero.
08:DCBE   8   8   STZ $0A60         ; Clear player +$88.
08:DCC1   8   8   LDA #$9C
08:DCC3   8   8   STA $0A7B         ; Request action $1C.
08:DCC6   8   8   LDA #$80
08:DCC8   8   8   TRB $0A7D         ; Clear bit seven. Z reflects the prior bit state.
08:DCCB   8   8   RTL               ; Long return without changing X, Y or D.
```

### 08:DCCC

Reissue without phase restore.

```asm
; Source    M   X   Instruction       Interpretation
08:DCCC   8   8   LDA $0A45         ; Use the second save slot even when the earlier override was skipped.
08:DCCF   8   8   ORA #$80          ; Set request bit seven.
08:DCD1   8   8   STA $0A7B         ; Publish the pending action.
08:DCD4   8   8   LDA #$80
08:DCD6   8   8   TRB $0A7D         ; Clear the saved-phase bit.
08:DCD9   8   8   STZ $0A46         ; Clear the hold byte. The following call may set it again.
08:DCDC   8   8   RTL
```

### 08:962F

Existing player switch after the pending-action gate.

```asm
; Source    M   X   Instruction       Interpretation
08:962F   8   8   LDX $02           ; Use the live action once the request has been processed.
08:9631   8   8   JMP ($9634,X)     ; Resolve the short action pointer in program bank $08.
```

### 08:A734

Shared return preceding the action.

```asm
; Source    M   X   Instruction       Interpretation
08:A734   8   8   RTS               ; A nonzero +$2F reaches this RTS.
```

### 08:A735

Action $1C after acceptance.

```asm
; Source    M   X   Instruction       Interpretation
08:A735   8   8   LDA $2F           ; This time D is the player.
08:A737   8   8   BNE $08:A734      ; A nonzero byte suppresses even the animation tick.
08:A739   8   8   JSL $08C673       ; Advance the current sequence without selecting a new one.
08:A73D   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-pool-f59a-07.md`
- `docs/parity/native-code/x2/x2-intro-door.md`
- `docs/parity/native-code/x2/x2-player-states.md`
- `docs/parity/native-code/x2/x2-service-08dc3c.md`
- `XSharp/Engine/Entities/Objects/BossDoor.cs`
- `XSharp/Engine/Entities/Player.cs`
- `tools/parity/test_x2_bank08_objects.py`

## Open questions

- Drive the actual callers with current actions zero, $1C and $2A. With $1C, $0A42=4 and a preexisting $0A45=$1A, the first pair leaves request $84 with the phase bit set. The later reissue produces $9A and clears the phase bit. The two save locations are not interchangeable.
- With positive HP and player +$A5 bit four clear, the follow-up $08:DCDD overwrites the reissued action by $9E and changes +$6E to $80. If bit four is set the saved request remains and bit five is set. Zero low HP skips the follow-up. A separate dispatch probe executes the real $1C pointer and substitutes only the sequence update at $08:C673.
- BossDoor manages host crossing, input lock and animation through player methods. Track the live action, the two saved values and the order of writes on a second transfer before comparing at a gameplay boundary. No animation change is implied merely by a pending request write.
