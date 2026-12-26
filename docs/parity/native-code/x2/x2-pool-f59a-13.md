# X2 — Morph Moth thread head and strand allocation

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Family 0 ID $13 has no direct placement in the supplied event tuples. Two cocoon routines create the head dynamically. After its stationary setup it rises four pixels per update and probes the ceiling before attempting a new small effect $2E. Exhaustion of the effect pool clears vertical speed and rewinds the extension counter by two. This keeps the previous length and retries at the same height two calls later. On contact, $1F55 signals the body, while $1F5B is the separate signal read by strands. The latter remains ten until expiry. The $2E bridge points to $03:E86E, one byte before the address in Thread.md.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Head direct page | +$01 | 1 | Primary byte offset 0 or 2. | `03:E768`, `03:E7A9` |
| Head direct page | +$02 | 1 | Extension or ten-call hold, already scaled to a word offset. | `03:E7AB`, `03:E7B0`, `03:E7D9` |
| Head direct page | +$1A | 1 | Wrapping cadence byte, changed to a hold countdown on ceiling contact. | `03:E79B`, `03:E7DF`, `03:E7F1`, `03:E7F3`, `03:E82F` |
| Head direct page | +$1C | 2 | Positive-up signed speed in units of 1/256 pixel per call. Zero stalls the head during allocation retries. | `03:E797`, `03:E7ED`, `03:E7EF`, `03:E80C` |
| Head direct page | +$20 | 2 | Shape pointer $E6C4 in the enemy data bank. | `03:E792` |
| Head direct page | +$2B | 1 | Ceiling status in bit 3 after terrain resolution. | `03:E7C5` |
| Low WRAM | $1F55 | 1 | Body catch signal. The spawners clear it and contact writes $FF. | `03:AE61`, `03:B102`, `03:E7CD`, `03:AE7A` |
| Low WRAM | $1F56 | 1 | Number of published strands, reduced by the body while pulling. | `03:E79D`, `03:E81C`, `03:E82B`, `03:AEBE`, `03:B151` |
| Low WRAM | $1F5B | 1 | Strand transition signal set to ten, held constant until head retirement. | `03:E7A0`, `03:E7D4`, `03:E834`, `03:E8A6` |
| Low WRAM | $1F5C | 2 | Saved head slot address for the ordinary catch path. | `03:AE37` |
| Cocoon direct page | +$36 | 1 | Byte cursor into the strand address table, incremented twice per removal. | `03:AEA3`, `03:AEB6`, `03:B13A`, `03:B14D` |
| Small strand record | +$0B | 1 | Logical index derived from the head cadence after increment. | `03:E801` |
| Small strand record | +$02 | 1 | Strand action offset 0 or 2. Value 2 bypasses future mirror changes. | `03:E818`, `03:E884`, `03:E88A`, `03:E8B7` |
| Bank $7F | $BE00 | 60 | Thirty two-byte WRAM addresses covered by the body cleanup loop. | `03:E825`, `03:AEA9`, `03:B140`, `03:B468`, `03:B478` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F5C0` | `2B F6` | `80` | `80:F62B` | `80:D005` | Family 0 word at $F59A plus twice $13. |
| `03:E76D` | `71 E7` | `03` | `03:E771` | `03:E76A` | Head setup. |
| `03:E76F` | `B0 E7` | `03` | `03:E7B0` | `03:E76A` | Head update. |
| `03:E7B9` | `BD E7` | `03` | `03:E7BD` | `03:E7B2` | Extension at offset zero. |
| `03:E7BB` | `2F E8` | `03` | `03:E82F` | `03:E7B2` | Hold at offset two. |
| `80:F6AF` | `BD F7` | `80` | `80:F7BD` | `80:D01C` | Effect table word at $F653 plus twice $2E. |
| `03:E873` | `77 E8` | `03` | `03:E877` | `03:E870` | Strand setup. |
| `03:E875` | `8A E8` | `03` | `03:E88A` | `03:E870` | Strand update. |
| `03:E893` | `97 E8` | `03` | `03:E897` | `03:E88C` | Active mirror and hold-signal test. |
| `03:E895` | `B9 E8` | `03` | `03:E8B9` | `03:E88C` | Persistent return-only action. |
| `80:CFAE` | `F1 CF` | `80` | `80:CFF1` | `80:CFAD` | Snapshot this active record and dispatch it. |
| `80:F62C` | `68 E7 03` | encoded | `03:E768` | `80:F62B` | Long call to the family 0 head. |
| `03:AE34` | `7D DA 00` | encoded | `00:DA7D` | `03:AE33` | Scan the family 0 pool. |
| `03:B0E0` | `7D DA 00` | encoded | `00:DA7D` | `03:B0DF` | Scan the same pool. This caller does not refresh $1F5C. |
| `03:E7BE` | `02 DA 00` | encoded | `00:DA02` | `03:E7BD` | The vertical helper subtracts the signed speed from the fixed-point Y coordinate and restores caller status. |
| `03:E7C2` | `5E CD 08` | encoded | `08:CD5E` | `03:E7C1` | Refresh collision flags using the installed shape. |
| `03:E7E8` | `97 DA 00` | encoded | `00:DA97` | `03:E7E7` | Both exits return byte A with word X and Y. Z set means a free record. |
| `03:E838` | `5C DB 00` | encoded | `00:DB5C` | `03:E837` | Clear the object state through the shared release service. |
| `80:F7BE` | `6E E8 03` | encoded | `03:E86E` | `80:F7BD` | Its three operand bytes select $03:E86E. |
| `03:E878` | `21 E9` | `03` | `03:E921` | `03:E877` | Install the shared selectors. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:CFA1

Family 0 iterates sixteen $30-byte records.

```asm
; Source    M   X   Instruction       Interpretation
80:CFA1   8   8   REP #$20
80:CFA3  16   8   LDA #$1518        ; Start at low WRAM $1518.
80:CFA6  16   8   TCD               ; D identifies the current record.
80:CFA7  16   8   SEP #$30          ; Restore byte A and indices on each iteration.
80:CFA9   8   8   LDA $00
80:CFAB   8   8   BEQ $80:CFB0      ; Skip a zero status.
80:CFAD   8   8   JSR $CFF1         ; Snapshot this active record and dispatch it.
80:CFB0   8   8   LDA $1F28
80:CFB3   8   8   BNE $80:CFDE      ; A nonzero gate enters the alternate continuation.
80:CFB5   8   8   REP #$21
80:CFB7  16   8   TDC
80:CFB8  16   8   ADC #$0030        ; Advance by 48 bytes.
80:CFBB  16   8   CMP #$1818
80:CFBE  16   8   BCC $80:CFA6      ; Stop at the exclusive limit $1818.
80:CFC0  16   8   SEP #$30
80:CFC2   8   8   RTS
```

### 80:CFF1

Select an item through its program-bank word.

```asm
; Source    M   X   Instruction       Interpretation
80:CFF1   8   8   REP #$20
80:CFF3  16   8   LDA $05
80:CFF5  16   8   STA $22           ; Save the old integer X.
80:CFF7  16   8   LDA $08
80:CFF9  16   8   STA $24           ; Save the old integer Y.
80:CFFB  16   8   SEP #$20          ; Restore byte A before reading the ID.
80:CFFD   8   8   LDA #$80
80:CFFF   8   8   TRB $0E           ; Clear the old submission flag.
80:D001   8   8   LDA $0A
80:D003   8   8   ASL A             ; Double the ID to a byte offset.
80:D004   8   8   TAX
80:D005   8   8   JMP ($F59A,X)     ; $13 selects the word at $80:F5C0.
```

### 80:F62B

Thread head bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F62B   8   8   JSL $03E768       ; Long call to the family 0 head.
80:F62F   8   8   RTS
```

### 03:AE33

Create the head on the ordinary catch path. REP at $03:AE31 widened indices.

```asm
; Source    M   X   Instruction       Interpretation
03:AE33   8  16   JSL $00DA7D       ; Scan the family 0 pool.
03:AE37   8  16   STX $1F5C         ; Save the returned word address for interruption handling. The next write is unconditional.
03:AE3A   8  16   INC $0000,X       ; Activate this slot.
03:AE3D   8  16   LDA #$13
03:AE3F   8  16   STA $000A,X       ; Install $13 in the family 0 record.
03:AE42   8  16   STZ $000B,X
03:AE45   8  16   STZ $0001,X       ; Start at primary offset zero.
03:AE48   8  16   REP #$20
03:AE4A  16  16   STZ $0002,X       ; Clear action and substate together.
03:AE4D  16  16   LDA $05
03:AE4F  16  16   STA $0005,X       ; Copy the integer body X.
03:AE52  16  16   LDA $08
03:AE54  16  16   STA $0008,X       ; Copy the integer body Y.
03:AE57  16  16   LDA #$8000
03:AE5A  16  16   STA $1F53         ; Initialize the shared angle.
03:AE5D  16  16   STZ $38
03:AE5F  16  16   SEP #$30
03:AE61   8   8   STZ $1F55         ; Clear the catch flag before waiting.
03:AE64   8   8   LDA #$16
03:AE66   8   8   STA $28
03:AE68   8   8   STZ $37
03:AE6A   8   8   STZ $34
03:AE6C   8   8   LDA #$02
03:AE6E   8   8   STA $03           ; Advance the body substate to offset 2.
03:AE70   8   8   RTS
```

### 03:B0DF

Create the head during transformation. REP at $03:B0DD widened indices.

```asm
; Source    M   X   Instruction       Interpretation
03:B0DF   8  16   JSL $00DA7D       ; Scan the same pool. This caller does not refresh $1F5C.
03:B0E3   8  16   INC $0000,X       ; Activate the returned slot without a local failure test.
03:B0E6   8  16   LDA #$13
03:B0E8   8  16   STA $000A,X       ; Install the same ID.
03:B0EB   8  16   STZ $000B,X
03:B0EE   8  16   STZ $0001,X
03:B0F1   8  16   REP #$20
03:B0F3  16  16   STZ $0002,X       ; Clear action and substate as a word.
03:B0F6  16  16   LDA $05
03:B0F8  16  16   STA $0005,X       ; Copy body X.
03:B0FB  16  16   LDA $08
03:B0FD  16  16   STA $0008,X       ; Copy body Y.
03:B100  16  16   SEP #$30
03:B102   8   8   STZ $1F55         ; Reset the shared catch flag.
03:B105   8   8   LDA #$04
03:B107   8   8   STA $02           ; Wait in body action 4.
03:B109   8   8   RTS
```

### 00:DA7D

Resolve the family 0 allocation result.

```asm
; Source    M   X   Instruction       Interpretation
00:DA7D   8  16   REP #$30
00:DA7F  16  16   LDX #$1518        ; Use the same base as the item pass.
00:DA82  16  16   LDA $0000,X       ; Read the status and primary byte together.
00:DA85  16  16   BEQ $00:DAFF      ; A zero word selects the success exit with X still wide.
00:DA87  16  16   TXA
00:DA88  16  16   CLC
00:DA89  16  16   ADC #$0030        ; Advance exactly $30.
00:DA8C  16  16   TAX
00:DA8D  16  16   CPX #$1818
00:DA90  16  16   BCC $00:DA82      ; Keep scanning only below $1818.
00:DA92  16  16   SEP #$20
00:DA94   8  16   LDA #$01          ; Nonzero A denotes exhaustion.
00:DA96   8  16   RTL
```

### 03:E768

Primary dispatch of the dynamic thread head.

```asm
; Source    M   X   Instruction       Interpretation
03:E768   8   8   LDX $01           ; Read the primary offset with byte indices.
03:E76A   8   8   JMP ($E76D,X)     ; Offsets 0 and 2 select initialization and update.
```

### 03:E771

Initialize the head without integrating or emitting a strand.

```asm
; Source    M   X   Instruction       Interpretation
03:E771   8   8   LDA $7F824A
03:E775   8   8   STA $18           ; Cache the first shared selector.
03:E777   8   8   LDA $7F834A
03:E77B   8   8   ORA #$40
03:E77D   8   8   STA $11           ; Set attribute bit 6 on the second selector.
03:E77F   8   8   LDA #$04
03:E781   8   8   STA $12
03:E783   8   8   LDA #$4F
03:E785   8   8   STA $16           ; Set the actor group.
03:E787   8   8   LDA #$00
03:E789   8   8   JSL $08C690       ; Select script zero.
03:E78D   8   8   REP #$20
03:E78F  16   8   LDA #$E6C4
03:E792  16   8   STA $20           ; Point at $06:E6C4. The origin offsets are zero and both half extents are five.
03:E794  16   8   LDA #$0400
03:E797  16   8   STA $1C           ; Load positive-up speed $0400, four pixels per eligible update.
03:E799  16   8   SEP #$20
03:E79B   8   8   STZ $1A           ; Zero the local cadence counter.
03:E79D   8   8   STZ $1F56         ; Reset the published strand count.
03:E7A0   8   8   STZ $1F5B         ; Clear the strand switch signal separately from the body catch flag.
03:E7A3   8   8   LDA #$40
03:E7A5   8   8   STA $1B           ; Store $40 in the adjacent byte. This action uses vertical movement only.
03:E7A7   8   8   LDA #$02
03:E7A9   8   8   STA $01           ; Select primary update.
03:E7AB   8   8   STZ $02           ; Reset action and substate.
03:E7AD   8   8   STZ $03
03:E7AF   8   8   RTL               ; Return without the active path's submission call.
```

### 03:E7B0

Dispatch extension or hold and then submit.

```asm
; Source    M   X   Instruction       Interpretation
03:E7B0   8   8   LDX $02
03:E7B2   8   8   JSR ($E7B9,X)     ; Action offset zero extends. Offset 2 holds.
03:E7B5   8   8   JML $00D859       ; Tail-call the submission service after either outcome, including release. The allocator branch can arrive with word indices. This long jump has fixed width.
```

### 03:E7BD

Move and probe before scheduling a strand.

```asm
; Source    M   X   Instruction       Interpretation
03:E7BD   8   8   JSL $00DA02       ; The vertical helper subtracts the signed speed from the fixed-point Y coordinate and restores caller status.
03:E7C1   8   8   JSL $08CD5E       ; Refresh collision flags using the installed shape.
03:E7C5   8   8   LDA $2B
03:E7C7   8   8   BIT #$08
03:E7C9   8   8   BEQ $03:E7DC      ; Clear ceiling bit 3 enters the cadence test.
03:E7CB   8   8   LDA #$FF
03:E7CD   8   8   STA $1F55         ; Publish $FF for the waiting body.
03:E7D0   8   8   LDA #$0A
03:E7D2   8   8   STA $1A           ; Reuse the local counter for a hold of ten calls.
03:E7D4   8   8   STA $1F5B         ; Publish ten to the strands. Only the local byte decrements during the hold.
03:E7D7   8   8   LDA #$02
03:E7D9   8   8   STA $02           ; Select hold without emitting on this contact update.
03:E7DB   8   8   RTS
```

### 03:E7DC

Use the pre-increment parity for extension.

```asm
; Source    M   X   Instruction       Interpretation
03:E7DC   8   8   LDA $1A
03:E7DE   8   8   INC A
03:E7DF   8   8   STA $1A           ; Save the incremented counter.
03:E7E1   8   8   DEC A             ; Restore the old value in A only.
03:E7E2   8   8   AND #$01
03:E7E4   8   8   BEQ $03:E7E7      ; An old even count attempts a strand, including the first motion call.
03:E7E6   8   8   RTS               ; An old odd count returns without allocation.
```

### 03:E7E7

Request a small record.

```asm
; Source    M   X   Instruction       Interpretation
03:E7E7   8   8   JSL $00DA97       ; Both exits return byte A with word X and Y. Z set means a free record.
```

### 00:DA97

Scan a separate forty-slot pool.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8   8   REP #$30
00:DA99  16  16   LDX #$1818        ; Start at $1818.
00:DA9C  16  16   LDA $0000,X
00:DA9F  16  16   BEQ $00:DAFF      ; The first zero status word selects the free-slot exit.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Each small record occupies $20 bytes.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18
00:DAAA  16  16   BCC $00:DA9C      ; The exclusive upper limit is $1D18.
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; Exhaustion clears Z by loading one.
00:DAB0   8  16   RTL
```

### 00:DAFF

Common free-slot exit from either pool.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set byte A and Z without narrowing the index registers.
00:DB01   8  16   RTL
```

### 03:E7EB

Handle a missing strand slot.

```asm
; Source    M   X   Instruction       Interpretation
03:E7EB   8  16   BEQ $03:E7F6      ; A successful allocation branches past the stall.
03:E7ED   8  16   STZ $1C           ; Clear both speed bytes. The motion already applied on this call is retained.
03:E7EF   8  16   STZ $1D
03:E7F1   8  16   DEC $1A           ; Decrement the just-incremented counter twice.
03:E7F3   8  16   DEC $1A           ; An old even value n is now n minus one modulo 256. The next call restores n without a request and the following call retries.
03:E7F5   8  16   RTS
```

### 03:E7F6

Publish exactly one strand after success.

```asm
; Source    M   X   Instruction       Interpretation
03:E7F6   8  16   INC $0000,X       ; Activate the free record with X still wide.
03:E7F9   8  16   LDA #$2E
03:E7FB   8  16   STA $000A,X       ; Small-effect ID $2E uses a different table from the head.
03:E7FE   8  16   LDA $1A
03:E800   8  16   LSR A
03:E801   8  16   STA $000B,X       ; Store half the incremented local counter as the variant.
03:E804   8  16   STZ $0001,X       ; Initialize the primary routine to zero.
03:E807   8  16   REP #$20
03:E809  16  16   LDA #$0400
03:E80C  16  16   STA $1C           ; Restore upward speed for the next head update.
03:E80E  16  16   LDA $05
03:E810  16  16   STA $0005,X       ; Write the integer head X into the strand.
03:E813  16  16   LDA $08
03:E815  16  16   STA $0008,X       ; Write Y at the current height.
03:E818  16  16   STZ $0002,X       ; Clear both subordinate state bytes.
03:E81B  16  16   TXY               ; Preserve the allocated word address in Y.
03:E81C  16  16   LDA $1F56
03:E81F  16  16   AND #$00FF        ; Zero-extend the published count.
03:E822  16  16   ASL A             ; Multiply the count by two for a word table.
03:E823  16  16   TAX
03:E824  16  16   TYA
03:E825  16  16   STA $7FBE00,X     ; Store the small WRAM address at $7F:BE00 plus twice the old count.
03:E829  16  16   SEP #$20
03:E82B   8  16   INC $1F56         ; Increment the count only after publishing a valid link.
03:E82E   8  16   RTS
```

### 03:E82F

Consume the hold counter.

```asm
; Source    M   X   Instruction       Interpretation
03:E82F   8   8   DEC $1A           ; Decrement once per subsequent action dispatch.
03:E831   8   8   BEQ $03:E834      ; Only the tenth call enters release.
03:E833   8   8   RTS
```

### 03:E834

Release the head while preserving the body catch flag.

```asm
; Source    M   X   Instruction       Interpretation
03:E834   8   8   STZ $1F5B         ; Clear the strand switch signal. Neither $1F55 nor $1F56 is cleared here.
03:E837   8   8   JSL $00DB5C       ; Clear the object state through the shared release service.
03:E83B   8   8   RTS
```

### 80:D008

Dispatch the independently scheduled small effects.

```asm
; Source    M   X   Instruction       Interpretation
80:D008   8   8   REP #$20
80:D00A  16   8   LDA #$1818        ; Start at $1818.
80:D00D  16   8   TCD
80:D00E  16   8   SEP #$30          ; Select byte A and indices.
80:D010   8   8   LDA $00
80:D012   8   8   BEQ $80:D01F      ; Skip unused records.
80:D014   8   8   LDA #$80
80:D016   8   8   TRB $0E
80:D018   8   8   LDA $0A
80:D01A   8   8   ASL A             ; Double the effect ID.
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; The $2E entry is at $80:F6AF.
```

### 80:F7BD

Resolve the strand bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F7BD   8   8   JSL $03E86E       ; Its three operand bytes select $03:E86E.
80:F7C1   8   8   RTS
```

### 03:E86E

Primary strand dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:E86E   8   8   LDX $01           ; The opcode begins here. The next byte is the direct-page operand.
03:E870   8   8   JMP ($E873,X)     ; Two program-bank words select creation and active behavior.
```

### 03:E877

Initialize a new strand.

```asm
; Source    M   X   Instruction       Interpretation
03:E877   8   8   JSR $E921         ; Install the shared selectors.
03:E87A   8   8   LDA #$09
03:E87C   8   8   JSL $08C690       ; Select script 9 before any taut-state test.
03:E880   8   8   LDA #$02
03:E882   8   8   STA $01           ; Select active processing.
03:E884   8   8   STZ $02           ; Start with the mirror-changing action.
03:E886   8   8   JML $00D859
```

### 03:E88A

Advance an existing strand.

```asm
; Source    M   X   Instruction       Interpretation
03:E88A   8   8   LDX $02
03:E88C   8   8   JSR ($E893,X)     ; Dispatch the action using an even byte offset.
03:E88F   8   8   JML $00D859       ; Continue through normal submission even after the local action becomes inert.
```

### 03:E897

Switch from changing mirror state to a persistent taut state.

```asm
; Source    M   X   Instruction       Interpretation
03:E897   8   8   LDA #$40
03:E899   8   8   TRB $11           ; Clear the horizontal mirror bit.
03:E89B   8   8   LDA $09CC
03:E89E   8   8   AND #$02
03:E8A0   8   8   BEQ $03:E8A6      ; Shared counter bit 1 controls the temporary mirror.
03:E8A2   8   8   LDA #$40
03:E8A4   8   8   TSB $11           ; Set bit 6 in that phase.
03:E8A6   8   8   LDA $1F5B         ; Test the head hold signal rather than the body catch flag.
03:E8A9   8   8   BEQ $03:E8B9      ; Zero leaves the current action active.
03:E8AB   8   8   LDA #$40
03:E8AD   8   8   TRB $11           ; Clear the mirror on transition.
03:E8AF   8   8   LDA #$0A
03:E8B1   8   8   JSL $08C690       ; Select script 10.
03:E8B5   8   8   LDA #$02
03:E8B7   8   8   STA $02           ; Action 2 points at the return instruction. Later clearing $1F5B does not revert this strand.
03:E8B9   8   8   RTS
```

### 03:AE71

The ordinary body observes the other flag.

```asm
; Source    M   X   Instruction       Interpretation
03:AE71   8   8   LDA $34
03:AE73   8   8   CMP #$03
03:AE75   8   8   BCS $03:AE7A      ; Stop growing the local wait value at three.
03:AE77   8   8   INC A
03:AE78   8   8   STA $34
03:AE7A   8   8   LDA $1F55         ; Poll $1F55 rather than $1F5B.
03:AE7D   8   8   BNE $03:AE80      ; Nonzero enters the pull setup.
03:AE7F   8   8   RTS
```

### 03:AE94

Remove one stored strand every eighth pull call.

```asm
; Source    M   X   Instruction       Interpretation
03:AE94   8   8   JSL $00D9AF       ; Apply the body motion before consuming a link.
03:AE98   8   8   LDA $34
03:AE9A   8   8   INC A
03:AE9B   8   8   STA $34
03:AE9D   8   8   AND #$07
03:AE9F   8   8   BNE $03:AEC9      ; Skip removal when the low three count bits are nonzero.
03:AEA1   8   8   REP #$30
03:AEA3  16  16   LDA $36
03:AEA5  16  16   AND #$00FF
03:AEA8  16  16   TAX
03:AEA9  16  16   LDA $7FBE00,X     ; Read the next word from the pointer array using a byte offset.
03:AEAD  16  16   TAX
03:AEAE  16  16   STZ $0000,X       ; Clear the first four bytes of the referenced slot.
03:AEB1  16  16   STZ $0002,X
03:AEB4  16  16   SEP #$30
03:AEB6   8   8   INC $36           ; Advance the cursor by two bytes.
03:AEB8   8   8   INC $36
03:AEBA   8   8   LDA $1F56
03:AEBD   8   8   DEC A
03:AEBE   8   8   STA $1F56         ; Store the decremented active length.
03:AEC1   8   8   CMP #$0C
03:AEC3   8   8   BNE $03:AEC9      ; Continue until the post-removal count is 12.
03:AEC5   8   8   LDA #$06
03:AEC7   8   8   STA $03           ; Select the reconstruction substate.
03:AEC9   8   8   RTS
```

### 03:B125

Transformation consumes the pointer list on a different cadence.

```asm
; Source    M   X   Instruction       Interpretation
03:B125   8   8   DEC $34
03:B127   8   8   BEQ $03:B155      ; End the phase when the body timer expires.
03:B129   8   8   JSL $00D9AF
03:B12D   8   8   LDA $1F56
03:B130   8   8   BMI $03:B154      ; Negative length inhibits additional removal after underflow.
03:B132   8   8   LDA $34
03:B134   8   8   AND #$03
03:B136   8   8   BNE $03:B154      ; Only positive timer multiples of four remove a strand.
03:B138   8   8   REP #$30
03:B13A  16  16   LDA $36
03:B13C  16  16   AND #$00FF
03:B13F  16  16   TAX
03:B140  16  16   LDA $7FBE00,X     ; Read the small-record address from the same word array.
03:B144  16  16   TAX
03:B145  16  16   STZ $0000,X       ; Clear the first four record bytes.
03:B148  16  16   STZ $0002,X
03:B14B  16  16   SEP #$30
03:B14D   8   8   INC $36           ; Advance the byte cursor by two.
03:B14F   8   8   INC $36
03:B151   8   8   DEC $1F56         ; Decrement the count even from zero. The next sign check observes $FF.
03:B154   8   8   RTS
```

### 03:B463

Clear thirty pointer words and the referenced record headers.

```asm
; Source    M   X   Instruction       Interpretation
03:B463   8   8   REP #$30
03:B465  16  16   LDX #$003A        ; Start at byte offset 58, corresponding to index 29.
03:B468  16  16   LDA $7FBE00,X
03:B46C  16  16   TAY
03:B46D  16  16   BEQ $03:B478      ; An empty pointer bypasses the header writes.
03:B46F  16  16   LDA #$0000
03:B472  16  16   STA $0000,Y       ; Zero the first two words of a referenced slot.
03:B475  16  16   STA $0002,Y
03:B478  16  16   STA $7FBE00,X     ; Clear the array word as well.
03:B47C  16  16   DEX
03:B47D  16  16   DEX
03:B47E  16  16   BPL $03:B468      ; Descend in steps of two through offset zero.
03:B480  16  16   SEP #$20          ; Return with byte A and word indices.
03:B482   8  16   RTS
```

## Sources

- `docs/bosses/review/morph-moth/Thread.md`
- `docs/parity/native-code/x2/x2-morph-moth.md`
- `XSharp.Bosses.X2/Controllers/MorphMothThread.cs`
- `XSharp.Bosses.X2/MorphMoth.cs`
- `XSharp.Tests/X2MorphMothThreadTests.cs`

## Open questions

- MorphMothThread.AdvanceHead stops at 30 stored strands. The reviewed ROM append indexes by the count without a local comparison to 30. Only the clear loop proves a 30-word cleanup span. No claim is made about reaching larger counts during an ordinary fight.
- Managed geometry accepts a strand before an independent attempt to realize the effect. The ROM requires a free small slot before publishing the pointer or restoring upward speed. An exhausted-pool gameplay difference has not been measured.
- The two head creation paths do not branch on the allocator result before writing the returned slot. No successful allocation is assumed under exhaustion. The capture timing, offscreen submission and interruption ordering were not tested in a running encounter.
- The shape record uses the ordinary data bank $06 or its $86 mirror. Integer coordinates are copied without the separate fractional bytes. Their initial values across slot reuse were not traced.
