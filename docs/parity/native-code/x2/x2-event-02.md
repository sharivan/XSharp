# X2 — Enemy-clear gate and timed map replacement

X2 USA, headerless SHA-1 637079014421563283CDED6AEAA0604597B2E33C. The type 2 ID $02 gate has no placement among the 529 type 2 records in stage streams 0 through 12. On dispatch, a reached checkpoint advances the left camera bound and releases the event. Otherwise the gate waits for all 15 enemy slots to be free, then replaces three vertically adjacent 16-pixel map cells on eligible dispatches 60, 70 and 80 after arming. The last pass sets the requested right camera bound and writes a checkpoint only when the table byte has bit 7 clear. The timer states never rescan enemy occupancy. The final return avoids clearing the event because the slot has reused its link as a map cursor.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 slot direct page | +$01 | 1 | Even byte offset into four local program-bank words. Zero waits for admission. States $02, $04 and $06 count down to the top, middle and bottom writes. | `01:F5B1`, `01:F608`, `01:F640`, `01:F678` |
| Type 2 slot direct page | +$03 | 1 | Decrement-before-test timer in eligible dispatches. Initialized to 60 and then twice to ten. Occupancy is tested only before the first countdown. | `01:F604`, `01:F60B`, `01:F63C`, `01:F643`, `01:F674`, `01:F67B` |
| Type 2 slot direct page | +$05 | 2 | Integer gate X in pixels. The early exit computes (X + 16) & $FFF0. The three map writes use the unmodified X. | `01:F5CA`, `01:F5CD`, `01:F5D0`, `01:F61A`, `01:F652`, `01:F697` |
| Type 2 slot direct page | +$08 | 2 | Integer Y in pixels. Each of the first two writes copies it out before adding 16 in place. The bottom write leaves it at original Y plus 32. | `01:F61F`, `01:F628`, `01:F657`, `01:F660`, `01:F69C` |
| Type 2 slot direct page | +$0B | 1 | Full unsigned parameter. Index directly for checkpoint bytes, multiply by two for camera words or six for three map IDs. Adjacent pointer bytes are masked off during word loads. | `01:F5BE`, `01:F5EF`, `01:F5F1`, `01:F685`, `01:F687`, `01:F6AB` |
| Type 2 slot direct page | +$0C | 2 | Initially a WRAM event link when camera-allocated. The armed path overwrites it with a bank-relative ROM offset, then advances twice by two bytes. Retirement uses different services before and after this change. | `01:F5D6`, `01:F5F5`, `01:F5FE`, `01:F615`, `01:F62E`, `01:F64D`, `01:F666`, `01:F692`, `01:F6B5` |
| Enemy pool | $0D18 + 64 * i | 2 | The leading word of each of fifteen enemy slots, i from zero through fourteen. Any nonzero bit delays admission. The first excluded address is $10D8. | `01:F5DC`, `01:F5DF`, `01:F5E2`, `01:F5E6`, `01:F5EA` |
| WRAM | $1FB4 | 1 | Current checkpoint. State zero compares it unsigned against the threshold. The final state stores the threshold only if its sign bit is clear. | `01:F5C0`, `01:F5C3`, `01:F5C6`, `01:F6B0`, `01:F6B2` |
| WRAM | $1E6E | 2 | Requested minimum camera X in pixels. Only the early branch sets it, to the next 16-pixel boundary. | `01:F5D0`, `01:F5D3` |
| WRAM | $1E70 | 2 | Requested maximum camera X origin in pixels. The final state copies the selected word without adding a viewport width. | `01:F68C`, `01:F68F` |
| Map table | $06:F0EF + 6 * parameter | 6 | Three little-endian IDs per candidate record in top, middle, bottom order. Seven records fit before $F119. Parameters 2 and 4 select identical triples but distinct limits and checkpoints. | `01:F5FB`, `01:F5FE`, `01:F615`, `01:F64D`, `01:F692` |
| Camera table | $06:F119 + 2 * parameter | 2 | Seven words before $F127. Parameters 0 through 6 yield $0D00, $1400, $0200, $0400, $0600, $0A00 and $1000 respectively. | `01:F68A`, `01:F68C`, `01:F68F` |
| Checkpoint table | $06:F127 + parameter | 1 | For indices 0 through 6 the bytes are $01, $FF, $01, $02, $03, $04 and $05. Index 1 suppresses the final store and passes the initial unsigned test for every current byte below $FF. | `01:F5BE`, `01:F5C3`, `01:F6AB`, `01:F6AD`, `01:F6B0` |
| Map scratch | $0000 | 4 | Integer world X then Y, two little-endian words. The map service uses these saved positions even after the controller has advanced its local Y. | `01:F61C`, `01:F621`, `01:F654`, `01:F659`, `01:F699`, `01:F69E` |
| Map scratch | $0008 | 2 | Requested foreground map ID. The world write precedes a separate display request on every step. | `01:F617`, `01:F632`, `01:F636`, `01:F64F`, `01:F66A`, `01:F66E`, `01:F694`, `01:F6A3`, `01:F6A7` |
| Effect scratch | $0004 | 2 | Value $0508. A successful request copies the low byte to effect +$16 and the high byte to effect +$0B. | `08:E106`, `08:E0D1`, `08:E0D4`, `08:E0D7`, `08:E0DA` |
| Transient slot at X | +$0A | 2 | ID $02 and parameter $05 for a secondary effect. This slot is in the $1818 pool and is separate from the current gate at direct page. | `08:E0CE`, `08:E0DA` |
| Transient slot at X | +$05 | 2 | Integer world X before replacing the cell. | `08:E0FB`, `08:E0E5` |
| Transient slot at X | +$08 | 2 | Integer Y of the current replacement. Three successful requests would occur at Y, Y + 16 and Y + 32. | `08:E100`, `08:E0EB` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:F5B6` | `BE F5` | `01` | `01:F5BE` | `01:F5B3` | State $00, program-bank word at byte offset 0. Test the checkpoint and enemy slots. |
| `01:F5B8` | `0B F6` | `01` | `01:F60B` | `01:F5B3` | State $02, program-bank word at byte offset 2. Wait for the first replacement. |
| `01:F5BA` | `43 F6` | `01` | `01:F643` | `01:F5B3` | State $04, program-bank word at byte offset 4. Wait for the second replacement. |
| `01:F5BC` | `7B F6` | `01` | `01:F67B` | `01:F5B3` | State $06, program-bank word at byte offset 6. Set the right camera limit and finish the column. |
| `01:F5D7` | `4B DB 00` | encoded | `00:DB4B` | `01:F5D6` | Tail transfer for the reached-checkpoint path. A nonzero link clears its WRAM event byte before teardown. |
| `01:F610` | `F0 E0 08` | encoded | `08:E0F0` | `01:F60F` | Request a transient effect for the first cell. |
| `01:F633` | `CD CB 08` | encoded | `08:CBCD` | `01:F632` | Write the first cell into the level map. |
| `01:F637` | `9A B6 00` | encoded | `00:B69A` | `01:F636` | Submit the first position to the display update service. |
| `01:F648` | `F0 E0 08` | encoded | `08:E0F0` | `01:F647` | Request a transient effect for the second cell. |
| `01:F66B` | `CD CB 08` | encoded | `08:CBCD` | `01:F66A` | Write the second cell into the level map. |
| `01:F66F` | `9A B6 00` | encoded | `00:B69A` | `01:F66E` | Submit the second position to the display update service. |
| `01:F680` | `F0 E0 08` | encoded | `08:E0F0` | `01:F67F` | Request a transient effect for the last cell. |
| `01:F6A4` | `CD CB 08` | encoded | `08:CBCD` | `01:F6A3` | Write the last cell into the level map. |
| `01:F6A8` | `9A B6 00` | encoded | `00:B69A` | `01:F6A7` | Submit the last position to the display update service. |
| `01:F6B6` | `5C DB 00` | encoded | `00:DB5C` | `01:F6B5` | Final tail transfer clears the local slot and leaves the old event row status untouched. |
| `08:E0C4` | `97 DA 00` | encoded | `00:DA97` | `08:E0C3` | Long call to the first-free allocator for 32-byte slots, independent of the enemy and gate pools. |
| `08:E0F4` | `1E 85 00` | encoded | `00:851E` | `08:E0F3` | Long call to the positional command service. The request precedes effect allocation. |
| `80:F889` | `B1 F5 01` | encoded | `01:F5B1` | `80:F888` | Long call from the ID $02 veneer to the bank $01 controller. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:F888

Enter the controller through the type 2 directory.

```asm
; Source    M   X   Instruction       Interpretation
80:F888   8   8   JSL $01F5B1       ; The word at $80:F83C selects this veneer for ID $02. Dispatches at $00:D06E and $00:D08F use the doubled ID and byte registers. The ordinary pass accepts nonzero status, the restricted pass requires bit 7.
```

### 80:F88C

Return to the slot pass.

```asm
; Source    M   X   Instruction       Interpretation
80:F88C   8   8   RTS               ; RTS accepts all return widths. The busy branch can return with both widths at 16. Rearming can leave 16-bit indices. The outer loop normalizes widths before the next slot.
```

### 01:F5B1

Dispatch an even state offset from the current 16-byte slot.

```asm
; Source    M   X   Instruction       Interpretation
01:F5B1   8   8   LDX $01           ; Read the state as an eight-bit index. The ordinary and restricted dispatchers force both widths to eight before each call.
01:F5B3   8   8   JMP ($F5B6,X)     ; Use the slot byte directly as a program-bank table offset. The four observed states are $00, $02, $04 and $06. No mask or bounds test is present.
```

### 01:F5BE

An already reached checkpoint takes the early retirement route.

```asm
; Source    M   X   Instruction       Interpretation
01:F5BE   8   8   LDX $0B           ; Use the full parameter byte as an index.
01:F5C0   8   8   LDA $1FB4         ; Read the current checkpoint byte.
01:F5C3   8   8   CMP $F127,X       ; Compare against $06:F127 + parameter under the initial DB setup at $00:8038..803B. Here $FF is an unsigned threshold of 255.
01:F5C6   8   8   BCC $01:F5DA      ; Only a strictly lower checkpoint continues to the enemy scan. Equality takes the short path.
01:F5C8   8   8   REP #$20          ; Switch to a 16-bit accumulator for coordinate arithmetic.
01:F5CA  16   8   LDA $05
01:F5CC  16   8   CLC
01:F5CD  16   8   ADC #$0010        ; Add 16 pixels to integer X, modulo 65536.
01:F5D0  16   8   AND #$FFF0        ; Round down after adding. An already aligned X advances one whole cell.
01:F5D3  16   8   STA $1E6E         ; Update the requested camera minimum X only.
01:F5D6  16   8   JML $00DB4B       ; Release the original event link and clear the local slot. This path has not replaced +$0C with a ROM address.
```

### 01:F5DA

Require an empty enemy pool before starting the timer.

```asm
; Source    M   X   Instruction       Interpretation
01:F5DA   8   8   REP #$30          ; The below-threshold branch arrives in byte mode. Use 16-bit A and X for the pool scan.
01:F5DC  16  16   LDX #$0D18        ; First type 3 slot is $0D18.
01:F5DF  16  16   LDA $0000,X       ; Test its leading word, including the byte at +$01.
01:F5E2  16  16   BNE $01:F60A      ; Any nonzero word returns immediately in word mode. State zero retries the entire checkpoint and pool test next dispatch.
01:F5E4  16  16   TXA
01:F5E5  16  16   CLC
01:F5E6  16  16   ADC #$0040        ; Each enemy slot occupies 64 bytes.
01:F5E9  16  16   TAX
01:F5EA  16  16   CMP #$10D8        ; The end is exclusive. The last tested slot starts at $1098.
01:F5ED  16  16   BCC $01:F5DF      ; Repeat for all fifteen slots, without testing their coordinates.
```

### 01:F5EF

Reuse the event-link word as a pointer and arm the first delay.

```asm
; Source    M   X   Instruction       Interpretation
01:F5EF  16  16   LDA $0B           ; Load a word crossing from the parameter into the previous event link.
01:F5F1  16  16   AND #$00FF        ; Discard that adjacent byte.
01:F5F4  16  16   ASL A
01:F5F5  16  16   STA $0C           ; Temporarily replace the link with two times the parameter.
01:F5F7  16  16   ASL A
01:F5F8  16  16   ADC $0C           ; The second shift has clear carry for an eight-bit input. Add twice the parameter to four times the parameter.
01:F5FA  16  16   CLC
01:F5FB  16  16   ADC #$F0EF        ; Add the six-byte record offset to $F0EF.
01:F5FE  16  16   STA $0C           ; Store a data-bank-relative pointer to the first map ID. The prior WRAM link is lost.
01:F600  16  16   SEP #$30          ; Return to byte widths.
01:F602   8   8   LDA #$3C
01:F604   8   8   STA $03           ; Set a countdown of 60 dispatches.
01:F606   8   8   LDA #$02
01:F608   8   8   STA $01           ; Advance to state $02. No map write occurs on this setup pass.
```

### 01:F60A

Return from either setup outcome.

```asm
; Source    M   X   Instruction       Interpretation
01:F60A   8   8   RTL               ; The armed path reaches this RTL with byte widths. A busy enemy slot branches here with word widths. RTL is independent of M and X.
```

### 01:F60B

Replace the first cell when the initial countdown expires.

```asm
; Source    M   X   Instruction       Interpretation
01:F60B   8   8   DEC $03           ; Decrement an eight-bit counter before testing it.
01:F60D   8   8   BNE $01:F642      ; Skip all work while nonzero.
01:F60F   8   8   JSL $08E0F0       ; Request the effect at the current position before changing the map. Its helper restores the caller's widths.
01:F613   8   8   REP #$20          ; Use word A for IDs and positions.
01:F615  16   8   LDA ($0C)         ; Fetch the top ID from the record pointer.
01:F617  16   8   STA $0008         ; Publish the map ID in global scratch.
01:F61A  16   8   LDA $05
01:F61C  16   8   STA $0000         ; Copy integer X to the global sample.
01:F61F  16   8   LDA $08
01:F621  16   8   STA $0002         ; Copy current Y to scratch before advancing the slot.
01:F624  16   8   CLC
01:F625  16   8   ADC #$0010        ; Add one 16-pixel row.
01:F628  16   8   STA $08           ; Advance only the slot's integer Y.
01:F62A  16   8   LDA $0C
01:F62C  16   8   INC A
01:F62D  16   8   INC A
01:F62E  16   8   STA $0C           ; Advance the map pointer by two bytes.
01:F630  16   8   SEP #$20          ; Both map services are called with byte A and indices. They preserve these widths via the status saves at $08:CBD1 and $00:B6A0.
01:F632   8   8   JSL $08CBCD       ; Commit the first cell at the original position.
01:F636   8   8   JSL $00B69A       ; Request the camera-filtered graphics update for that position.
01:F63A   8   8   LDA #$0A
01:F63C   8   8   STA $03           ; Reload the countdown with ten.
01:F63E   8   8   LDA #$04
01:F640   8   8   STA $01           ; Select state $04.
```

### 01:F642

Return from the first delay or first write.

```asm
; Source    M   X   Instruction       Interpretation
01:F642   8   8   RTL               ; All paths return to the veneer in byte mode.
```

### 01:F643

Replace the middle cell ten dispatches later.

```asm
; Source    M   X   Instruction       Interpretation
01:F643   8   8   DEC $03           ; Decrement before testing.
01:F645   8   8   BNE $01:F67A      ; Continue waiting unless the timer has reached zero.
01:F647   8   8   JSL $08E0F0       ; Run the same effect request at the middle position.
01:F64B   8   8   REP #$20
01:F64D  16   8   LDA ($0C)         ; Read the second word through the live cursor.
01:F64F  16   8   STA $0008         ; Save the middle ID.
01:F652  16   8   LDA $05
01:F654  16   8   STA $0000         ; Use the unchanged X.
01:F657  16   8   LDA $08
01:F659  16   8   STA $0002         ; Publish initial Y plus 16.
01:F65C  16   8   CLC
01:F65D  16   8   ADC #$0010
01:F660  16   8   STA $08           ; Advance the slot to initial Y plus 32.
01:F662  16   8   LDA $0C
01:F664  16   8   INC A
01:F665  16   8   INC A
01:F666  16   8   STA $0C           ; Advance to the final map word.
01:F668  16   8   SEP #$20
01:F66A   8   8   JSL $08CBCD       ; Write the second map cell.
01:F66E   8   8   JSL $00B69A       ; Request its display update.
01:F672   8   8   LDA #$0A
01:F674   8   8   STA $03           ; Wait another ten dispatches.
01:F676   8   8   LDA #$06
01:F678   8   8   STA $01           ; Select the final state $06.
```

### 01:F67A

Return from the second delay or write.

```asm
; Source    M   X   Instruction       Interpretation
01:F67A   8   8   RTL               ; The next eligible update uses the current state byte.
```

### 01:F67B

Set the right bound, replace the last cell and conditionally commit the checkpoint.

```asm
; Source    M   X   Instruction       Interpretation
01:F67B   8   8   DEC $03           ; Decrement the last ten-dispatch countdown.
01:F67D   8   8   BNE $01:F6B9      ; If still waiting, return without changing the limits.
01:F67F   8   8   JSL $08E0F0       ; Request the effect at the bottom position.
01:F683   8   8   REP #$30          ; Use 16-bit accumulator and indices.
01:F685  16  16   LDA $0B
01:F687  16  16   AND #$00FF        ; Keep just the parameter. The adjacent low byte of the map cursor is discarded.
01:F68A  16  16   ASL A             ; Double the parameter for a word-stride table.
01:F68B  16  16   TAX
01:F68C  16  16   LDA $F119,X       ; Load the raw camera maximum from the data bank.
01:F68F  16  16   STA $1E70         ; Set the requested camera maximum X before the last map store.
01:F692  16  16   LDA ($0C)         ; Read the third ID. No further cursor advance occurs.
01:F694  16  16   STA $0008         ; Publish the ID.
01:F697  16  16   LDA $05
01:F699  16  16   STA $0000         ; Use the event X.
01:F69C  16  16   LDA $08
01:F69E  16  16   STA $0002         ; Sample the already advanced Y, 32 pixels below its start.
01:F6A1  16  16   SEP #$30          ; Restore byte widths for both services and the byte-indexed checkpoint lookup.
01:F6A3   8   8   JSL $08CBCD       ; Commit the bottom cell.
01:F6A7   8   8   JSL $00B69A       ; Request its display update.
01:F6AB   8   8   LDX $0B           ; Re-read the parameter after the long calls.
01:F6AD   8   8   LDA $F127,X       ; Look up the same threshold as in state zero.
01:F6B0   8   8   BMI $01:F6B5      ; This test uses bit 7. A negative value suppresses only the checkpoint write.
01:F6B2   8   8   STA $1FB4         ; Commit the selected checkpoint without comparing it again to the live value.
01:F6B5   8   8   JML $00DB5C       ; Retire directly through local teardown. The repurposed +$0C cursor must not be treated as a WRAM event link.
```

### 01:F6B9

Return from an unfinished final countdown.

```asm
; Source    M   X   Instruction       Interpretation
01:F6B9   8   8   RTL               ; Only the nonzero countdown branch reaches this RTL.
```

### 08:E0F0

Request an effect at the current gate position before each replacement.

```asm
; Source    M   X   Instruction       Interpretation
08:E0F0   8   8   PHP               ; Save the gate's byte widths and flags.
08:E0F1   8   8   LDA #$23
08:E0F3   8   8   JSL $00851E       ; Issue the positional command before attempting to reserve an effect slot. The command wrapper restores its incoming flags.
08:E0F7   8   8   REP #$20          ; Use 16-bit positions.
08:E0F9  16   8   LDA $05
08:E0FB  16   8   STA $0000         ; Publish the current cell X.
08:E0FE  16   8   LDA $08
08:E100  16   8   STA $0002         ; Publish the current cell Y before the gate moves to the next row.
08:E103  16   8   LDA #$0508
08:E106  16   8   STA $0004         ; Stage $08 and $05 as two consecutive bytes for the effect slot.
08:E109  16   8   BRA $08:E0BF      ; Join the shared allocator after its alternate status-save entry.
```

### 08:E0BF

Attempt one transient allocation independently of the gate state.

```asm
; Source    M   X   Instruction       Interpretation
08:E0BF  16   8   REP #$10          ; Use a word index and byte accumulator for a slot reference.
08:E0C1  16  16   SEP #$20
08:E0C3   8  16   JSL $00DA97       ; Search the separate $1818 pool of 40 slots with a $20 stride. Success leaves Z set.
08:E0C7   8  16   BNE $08:E0EE      ; If full, skip all slot writes and return to the unconditional map step.
08:E0C9   8  16   INC $0000,X       ; Activate the selected slot.
08:E0CC   8  16   LDA #$02
08:E0CE   8  16   STA $000A,X       ; Assign ID $02 in this separate pool. This does not allocate another type 2 gate.
08:E0D1   8  16   LDA $0004
08:E0D4   8  16   STA $0016,X       ; Copy the low staged byte to effect +$16.
08:E0D7   8  16   LDA $0005
08:E0DA   8  16   STA $000B,X       ; Copy the high staged byte to effect +$0B.
08:E0DD   8  16   STZ $0018,X       ; Clear effect +$18.
08:E0E0   8  16   REP #$20          ; Switch to word stores for the coordinates.
08:E0E2  16  16   LDA $0000
08:E0E5  16  16   STA $0005,X       ; Set effect X.
08:E0E8  16  16   LDA $0002
08:E0EB  16  16   STA $0008,X       ; Set effect Y.
```

### 08:E0EE

Restore the calling gate's status after either allocation result.

```asm
; Source    M   X   Instruction       Interpretation
08:E0EE  16  16   PLP               ; Success reaches PLP with A and indices at 16 bits. Failure reaches it with byte A and word indices. Both restore byte widths for these callers.
```

### 08:E0EF

Resume the foreground step.

```asm
; Source    M   X   Instruction       Interpretation
08:E0EF   8   8   RTL               ; The gate continues regardless of effect allocation.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `docs/levels/native-spatial-triggers.md`
- `docs/parity/native-code/x2/x2-proximity.md`
- `XSharp/Engine/Entities/Logical/ClearGate.cs`
- `docs/levels/entity-proximity-activation.md`
- `docs/bosses/review/x2-intro-door/Logic.md`

## Open questions

- The stage scan gives no evidence of an active instance. Direct long calls to the type 2 allocator at $01:FB0E, $01:FE32 and $04:DC3A create IDs $03, $1B and $06 respectively. Other indirect construction or alternate state paths have not been ruled out.
- The seven aligned records below are inferred from adjacent table starts under the usual data bank $06. The handler never sets DB itself or bounds-checks the parameter. No observed placement establishes a live parameter or a stage association.
- MMXCoreLoader restricts the logic_clear_gate case to X1. An X2 ID $02 row reaching the type 2 fallback would instead emit trigger_checkpoint with only the low parameter nibble. The scanned X2 stages supply no such row, so this is a conditional importer difference with no demonstrated gameplay regression.
- The existing ClearGate.Occupied checks the X1 pool at $0E68 plus active or spawning enemy entities. This X2 controller checks only the fifteen slot words starting at $0D18. The X2 right-limit store precedes the final map write, while ClearGate changes its camera box after that write.
- Counts refer to calls that reach the controller, not elapsed display frames. The review does not measure slot contention, effect presentation, queued screen updates or camera convergence.
