# X2 — Sigma Virus admission, forced player walk and delayed gate

Entry `$2A:D101` at file offset `$155101` in the unheadered image. Type 3 ID $5E reaches this tail through $2A:D0D4 and the mode-zero jump at $D0E5. D addresses the actor, DBR=$06, A and indices are bytes. If $0A03 bit two is clear, $D0F7 branches directly to $D109. Otherwise $D0FB clears $0880..$08BF in descending order and $D101 requests player action $3A. The direct call to $08:DD27 skips the test at $08:DD20. The second phase waits for literal $09DB=8. Clearing $1F45 and $1F4F advances to phase four. Only the following actor dispatch publishes $1F72=1 at $D124. After that phase initializes HP, the receiver and the first graphics request, the tail at $D197 sets up the two HDMA tables and starts the first 126-visit wait. These are short returns to the shared $D0D9 tail. It can replace N/Z.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$02 | 1 | Byte offset in the five-word $D0E8 phase table. | `2A:D105`, `2A:D107`, `2A:D117`, `2A:D119`, `2A:D19D`, `2A:D19F` |
| Actor at D | +$39 | 1 | Initial graphics delay. | `2A:D1A3` |
| Low WRAM | $09DB | 1 | Player step must equal eight. | `2A:D10A` |
| Low WRAM | $0A7B | 1 | Pending forced action written by $08:DD27. | `2A:D101` |
| Low WRAM | $1F45 | 1 | First byte cleared only on acknowledgement. Its wider purpose is unresolved. | `2A:D111` |
| Low WRAM | $1F4F | 1 | Second byte cleared on the same path. | `2A:D114` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `2A:D102` | `27 DD 08` | encoded | `08:DD27` | `2A:D101` | Write $BA to $0A7B, clear bit seven in $0A7D, write $80 to $0A46 and clear $0A60 regardless of bit four. |
| `2A:D198` | `86 DA` | `2A` | `2A:DA86` | `2A:D197` | Initialize the six color and window shadows. |
| `2A:D19B` | `9D DA` | `2A` | `2A:DA9D` | `2A:D19A` | Stage the direct tables for channels four and three. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 2A:D101

Issue the forced action after the workspace clear

```asm
; Source    M   X   Instruction       Interpretation
2A:D101   8   8   JSL $08DD27       ; Write $BA to $0A7B, clear bit seven in $0A7D, write $80 to $0A46 and clear $0A60 regardless of bit four.
2A:D105   8   8   INC $02           ; Start the two-byte selector advance.
2A:D107   8   8   INC $02           ; Finish at phase two with N/Z from INC.
2A:D109   8   8   RTS               ; Also return here from the unsupported branch at $D0F7.
```

### 2A:D10A

Accept exactly the terminal player step

```asm
; Source    M   X   Instruction       Interpretation
2A:D10A   8   8   LDA $09DB         ; Read the step byte following player action $09DA.
2A:D10D   8   8   CMP #$08          ; Test for eight. C alone cannot establish completion.
2A:D10F   8   8   BNE $2A:D11B      ; Any unequal value leaves the owner waiting.
2A:D111   8   8   STZ $1F45         ; Clear the first room byte on acceptance.
2A:D114   8   8   STZ $1F4F         ; Clear the second, still before gate publication.
2A:D117   8   8   INC $02           ; Advance the selector by one.
2A:D119   8   8   INC $02           ; Finish phase four and return N/Z from INC.
2A:D11B   8   8   RTS               ; Return to the common mode tail.
```

### 2A:D197

Complete phase four and arm the first delay

```asm
; Source    M   X   Instruction       Interpretation
2A:D197   8   8   JSR $DA86         ; Initialize the six color and window shadows.
2A:D19A   8   8   JSR $DA9D         ; Stage the direct tables for channels four and three.
2A:D19D   8   8   INC $02           ; Advance toward phase six.
2A:D19F   8   8   INC $02           ; Finish the phase update.
2A:D1A1   8   8   LDA #$7E          ; Load 126 with N/Z clear.
2A:D1A3   8   8   STA $39           ; Store the initial countdown without consuming a visit.
2A:D1A5   8   8   RTS               ; Return before the $D1A6 decrement.
```

## Sources

- `docs/bosses/X2.md`
- `XSharp.Bosses.X2/Module.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/SigmaVirus.cs`
- `tools/parity/test_x2_room_effects.py`
- `docs/parity/native-code/x2/x2-shared-2ad674.md`
- `docs/parity/native-code/x2/x2-shared-2ada71.md`
- `docs/parity/native-code/x2/x2-shared-2adcb8.md`
- `docs/parity/native-code/x2/x2-shared-008707.md`
- `docs/parity/native-code/x2/x2-shared-2add04.md`
- `tools/parity/test_x2_bank2a_sigma.py`

## Open questions

- Reproduce with stage 05 event 50 ($29:E71A), loader clear, $67 replacing itself with $5E at $0D58, player at (3712,3456), HP eight, camera (3584,3328), grounded. Supply the preceding command through $08:DCDD. Count from the first $00:CE8C scan of $5E. Player acts before this owner. The player word $09DA is $041E on visit one with $0A7B=$BA after the actor. It becomes $043A on visit two and $063A on three. Visits 4..57 apply -376 units of 1/256 pixel each, reaching X=3632 plus 176/256. Visit 58 takes the player to $083A, then $D10A observes eight. On 59 the owner first sets $1F72 and $0895. The $D1A6 countdown issues request $A4 on 185, then $D1B5 reaches active mode two on 186.
- The separate stationary control holds $09DB=8 from the start and skips player scans. That accounts for the earlier visit-three result. Both gates lead to the same 424-visit delay between setup and vulnerability. Direct controls cover $09DB=0,7,8,9,$88 and $0A7D=$90. Even that last value accepts $BA and leaves $10. Keep the caller-specific entry address when sharing the walk with other rooms.
- The test seeds a grounded pose and fixed device reads. It acknowledges output queues and omits the interrupt, audio service and later small-effect pass. Verify actual landing, loader latency and camera position in a live transition. SigmaVirus is empty in this engine revision and the X2 boss module has no corresponding controller. Compare the pending command, player step and first gate publication separately.
