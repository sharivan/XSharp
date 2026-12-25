# X2 — Two-byte command ring and NMI acknowledgement gate

The X2 US long entry at $00:8549 supplies zero as the second byte. The alternate entry at $00:84FB preserves a caller-supplied second byte for the same ring layout. Both publish the write cursor only after writing both bytes. The 16 even offsets $00 through $1E address a 32-byte ring. The producer has no read-cursor or full check. The relocated NMI reader compares the two cursors, tests an acknowledgement byte, and advances at most one record per eligible invocation. The long wrappers restore X, Y and the original register widths, but the final PLX sets N and Z from the restored X. Absolute low-memory references assume the caller DB maps low WRAM. For the NMI path DB $06 or $00 maps the same WRAM and hardware ports. All conclusions are static CPU control-flow observations.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $09A2 | 32 | Sixteen consecutive pairs at even byte offsets $00 through $1E. The last pair spans $09C0 and $09C1. The conditional reset at $00:83A3..83AF clears this area and both cursors. | `00:850E`, `00:8512`, `00:8555`, `00:8559`, `08:83DB`, `08:83E1` |
| Ring record | +$00 | 1 | Low accumulator byte. The reader compares it unsigned against two control thresholds and writes it last. | `00:850E`, `00:8555`, `08:83E1`, `08:83E4`, `08:83E8`, `08:83FC` |
| Ring record | +$01 | 1 | Second byte from Y. The zero-parameter entries explicitly initialize it. The reader transfers it first. | `00:8509`, `00:8512`, `00:854E`, `00:8559`, `08:83DB`, `08:83DE` |
| Low WRAM | $09D3 | 1 | Write offset in bytes. A successful producer advances it by two modulo 32 after writing both bytes. | `00:850B`, `00:851A`, `00:8552`, `00:8561`, `08:83C8` |
| Low WRAM | $09D4 | 1 | Read offset with the same stride and mask. Equality with the writer inhibits consumption. | `08:83C5`, `08:83C8`, `08:83CB`, `08:8404` |
| Low WRAM | $09CE | 1 | First NMI gate. It must be zero for reader entry and is set to $FF after either path. | `08:8027`, `08:802D`, `08:8034` |
| Low WRAM | $09D0 | 1 | Second NMI gate. A set bit anywhere inhibits reader entry. The byte is then cleared. | `08:802A`, `08:802D`, `08:8037` |
| WRAM | $7E:FFFE | 1 | Expected acknowledgement byte. An equal port value is incremented modulo 256 and stored back before the output sequence. | `08:83D0`, `08:83D4`, `08:83D6`, `08:83D7` |
| CPU port | $2140 | 1 | Final output store in the accepted-record path, before cursor publication. | `08:83FC` |
| CPU port | $2141 | 1 | Receives the second record byte before control-range tests. | `08:83DE` |
| CPU port | $2142 | 1 | Read for the acknowledgement gate. Output writes clear this port in the two upper ranges. Read and write directions are distinct. | `08:83CD`, `08:83EC`, `08:83F6` |
| CPU port | $2143 | 1 | Auxiliary output for upper ranges. The middle range retains Y while the highest range substitutes 2. | `08:83EF`, `08:83F1`, `08:83F9` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:BB3F` | `49 85 00` | encoded | `00:8549` | `07:BB3E` | Long zero-parameter call in the byte-width path. |
| `07:BF35` | `49 85 00` | encoded | `00:8549` | `07:BF34` | Long zero-parameter call with 16-bit A and 8-bit indexes. |
| `01:DD3F` | `FB 84 00` | encoded | `00:84FB` | `01:DD3E` | First wrapper call in a byte-width sequence. |
| `01:DD45` | `FB 84 00` | encoded | `00:84FB` | `01:DD44` | Second call reuses the restored Y. |
| `01:DD4B` | `49 85 00` | encoded | `00:8549` | `01:DD4A` | Final call selects the zero-parameter wrapper. |
| `00:8489` | `07 85` | `00` | `00:8507` | `00:8488` | Program-bank tail jump to the short-return zero-parameter entry. |
| `00:8501` | `0B 85` | `00` | `00:850B` | `00:8500` | Local JSR skips the Y initialization and writes the incoming pair. |
| `08:8030` | `C3 23` | `7E` | `7E:23C3` | `08:802F` | At runtime the call executes at $7E:202F. The two-byte operand in the ROM copy selects $7E:23C3, sourced from $08:83C3. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:BB3E

Confirm the ordinary byte-width caller.

```asm
; Source    M   X   Instruction       Interpretation
07:BB3E   8   8   JSL $008549       ; The SEP at $07:BB3A selected 8-bit A. This path enters with 8-bit indexes and calls the long zero-parameter wrapper.
```

### 07:BF34

Confirm a word-accumulator caller and its post-call width.

```asm
; Source    M   X   Instruction       Interpretation
07:BF34  16   8   JSL $008549       ; The REP at $07:BF26 selected 16-bit A. X and Y remain 8-bit. Only the low accumulator byte is queued.
07:BF38  16   8   DEC $0C           ; The return restores 16-bit A before this word decrement. DEC sets fresh N and Z.
07:BF3A  16   8   SEP #$20          ; The caller explicitly returns to 8-bit A after decrementing.
```

### 01:DD3E

Check the first parameterized long call in a byte-width sequence.

```asm
; Source    M   X   Instruction       Interpretation
01:DD3E   8   8   JSL $0084FB       ; The preceding two-byte LDY and LDA instructions at $01:DD3A and $01:DD3C establish the byte-width calling context.
```

### 01:DD44

Check reuse of the restored Y parameter.

```asm
; Source    M   X   Instruction       Interpretation
01:DD44   8   8   JSL $0084FB       ; Only A was loaded after the prior return. The wrapper restored Y for this second call.
```

### 01:DD4A

Contrast the final call in the same caller sequence.

```asm
; Source    M   X   Instruction       Interpretation
01:DD4A   8   8   JSL $008549       ; This call selects the zero-parameter entry without changing caller Y.
01:DD4E   8   8   RTS               ; Return locally after the long wrapper restores the saved index registers.
```

### 00:8488

Confirm the local zero-parameter entry.

```asm
; Source    M   X   Instruction       Interpretation
00:8488   8   8   JMP $8507         ; The path from $00:8465 selects byte widths and tail-jumps into the local writer, retaining the caller's short return address.
```

### 00:84FB

Preserve indexes and status around the local pair writer.

```asm
; Source    M   X   Instruction       Interpretation
00:84FB   8   8   PHX               ; Push X at the caller's original index width. This listing uses the $01:DD3E call context.
00:84FC   8   8   PHY               ; Preserve Y before narrowing indexes.
00:84FD   8   8   PHP               ; Save status above the two saved indexes.
00:84FE   8   8   SEP #$30          ; Select 8-bit A, X and Y without changing carry.
00:8500   8   8   JSR $850B         ; Call the local writer after the instruction that would otherwise clear Y.
00:8503   8   8   PLP               ; Restore the saved status, including index width, before pulling registers.
```

### 00:8504

Restore the parameterized caller's indexes.

```asm
; Source    M   X   Instruction       Interpretation
00:8504   8   8   PLY               ; PLY sets N and Z from the restored Y.
00:8505   8   8   PLX               ; PLX replaces N and Z with those of the saved X. The low accumulator byte remains the next write cursor.
00:8506   8   8   RTL               ; Use a long return for the external caller.
```

### 00:8507

Supply an explicit zero for a short-call or tail-jump path.

```asm
; Source    M   X   Instruction       Interpretation
00:8507   8   8   SEP #$30          ; Force byte widths before reading a one-byte index immediate.
00:8509   8   8   LDY #$00          ; Clear Y only on this path. Callers of $00:850B retain their own byte.
```

### 00:850B

Append a pair and publish the local writer cursor.

```asm
; Source    M   X   Instruction       Interpretation
00:850B   8   8   LDX $09D3         ; Read the unmodified byte cursor, normally one of 16 even offsets.
00:850E   8   8   STA $09A2,X       ; Write the low accumulator byte at the current pair base.
00:8511   8   8   TYA
00:8512   8   8   STA $09A3,X       ; Write the supplied or cleared Y byte one address higher.
00:8515   8   8   INX               ; Two increments advance by a two-byte record.
00:8516   8   8   INX
00:8517   8   8   TXA
00:8518   8   8   AND #$1E          ; Keep bits 1 through 4 so offset $1E wraps to zero.
00:851A   8   8   STA $09D3         ; Publish only after both bytes are in place. There is no comparison with the read cursor.
00:851D   8   8   RTS               ; Return locally with A holding the masked next offset. The raw X increment has not been masked.
```

### 00:8549

Save the caller's index widths and prepare a zero second byte.

```asm
; Source    M   X   Instruction       Interpretation
00:8549   8   8   PHX               ; Push X before changing any widths. The listing follows the 8-bit caller at $07:BB3E. The same opcodes accept 16-bit A from $07:BF34.
00:854A   8   8   PHY               ; Push Y at its original width.
00:854B   8   8   PHP               ; Save processor status above Y and X.
00:854C   8   8   SEP #$10          ; Set the index-width flag without narrowing A yet.
00:854E   8   8   LDY #$00          ; Set Y to zero. The branch from $00:8547 skips this initialization and lands at $00:8550.
```

### 00:8550

Write the long-entry pair and advance the ring.

```asm
; Source    M   X   Instruction       Interpretation
00:8550   8   8   SEP #$31          ; Set M, X and carry. This handles the alternate 16-bit A entry too. The following INX operations do not use carry.
00:8552   8   8   LDX $09D3         ; Read the same write cursor as $00:850B.
00:8555   8   8   STA $09A2,X       ; Store only A low, even when the caller supplied a word.
00:8558   8   8   TYA
00:8559   8   8   STA $09A3,X       ; Store Y low from the chosen entry path.
00:855C   8   8   INX               ; Advance the byte cursor twice for one pair.
00:855D   8   8   INX
00:855E   8   8   TXA
00:855F   8   8   AND #$1E          ; Mask the next offset to the even positions $00 through $1E.
00:8561   8   8   STA $09D3         ; Publish after both stores. No space test or retry occurs.
00:8564   8   8   PLP               ; Restore status including carry and widths before decoding the pulls in the caller's index mode.
```

### 00:8565

Complete the long return with caller-width pulls.

```asm
; Source    M   X   Instruction       Interpretation
00:8565   8   8   PLY               ; The two inspected bank $07 callers both saved 8-bit indexes. With 16-bit A the hidden accumulator high byte survives the byte operations.
00:8566   8   8   PLX               ; PLX restores the original X and establishes the final N and Z flags. PLP did not give complete flag preservation across the call.
00:8567   8   8   RTL               ; Return with the new masked cursor in the accumulator low byte.
```

### 08:8027

Gate consumption in the relocated NMI path.

Executed from `7E:2027` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8027  7E:2027   8   8   LDA $09CE         ; The source at $08:8027 executes at $7E:2027 after the reset copy. The prior display helper returns to the byte-width path.
08:802A  7E:202A   8   8   ORA $09D0         ; Combine the two gate bytes without writing either.
08:802D  7E:202D   8   8   BNE $08:8032      ; Skip the reader if either gate is nonzero. The runtime target is $7E:2032.
08:802F  7E:202F   8   8   JSR $23C3         ; The short call operand is $23C3. Its runtime program bank is $7E, and its ROM source begins at $08:83C3.
08:8032  7E:2032   8   8   LDA #$FF
08:8034  7E:2034   8   8   STA $09CE         ; After either path, write $FF to the first gate.
08:8037  7E:2037   8   8   STZ $09D0         ; Clear the second gate before the next NMI work.
```

### 08:83C3

Read at most one record after the cursor and acknowledgement tests.

Executed from `7E:23C3` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:83C3  7E:23C3   8   8   SEP #$30          ; Reset copies $08:8000..85DD to $7E:2000..25DD. This source executes at $7E:23C3 and immediately selects 8-bit A and indexes.
08:83C5  7E:23C5   8   8   LDX $09D4         ; Load the read offset into X.
08:83C8  7E:23C8   8   8   CPX $09D3         ; Compare the byte offset against the published write offset.
08:83CB  7E:23CB   8   8   BEQ $08:8407      ; Equal cursors return without touching the ports or advancing. The runtime return site is $7E:2407.
08:83CD  7E:23CD   8   8   LDA $2142         ; Read the acknowledgement port.
08:83D0  7E:23D0   8   8   CMP $7EFFFE       ; Compare the port byte against the explicit long-addressed mirror in WRAM.
08:83D4  7E:23D4   8   8   BNE $08:8407      ; Mismatch returns with the record still pending. There is no busy wait in this routine.
08:83D6  7E:23D6   8   8   INC A             ; Increment the matching byte modulo 256.
08:83D7  7E:23D7   8   8   STA $7EFFFE       ; Publish the updated mirror before the output writes.
08:83DB  7E:23DB   8   8   LDY $09A3,X       ; Read the second byte of the selected pair first.
08:83DE  7E:23DE   8   8   STY $2141         ; Write that byte to port $2141.
08:83E1  7E:23E1   8   8   LDA $09A2,X       ; Fetch the first byte without consuming the record yet.
08:83E4  7E:23E4   8   8   CMP #$F0
08:83E6  7E:23E6   8   8   BCC $08:83FC      ; Unsigned values below $F0 bypass both auxiliary port writes.
08:83E8  7E:23E8   8   8   CMP #$FE
08:83EA  7E:23EA   8   8   BCC $08:83F6      ; Unsigned values $F0 through $FD retain Y for the second auxiliary port.
08:83EC  7E:23EC   8   8   STZ $2142         ; For the upper two values clear the first auxiliary output.
08:83EF  7E:23EF   8   8   LDY #$02          ; Replace Y with control value 2 only for this upper range.
08:83F1  7E:23F1   8   8   STY $2143         ; Write the replacement value to the second auxiliary port.
08:83F4  7E:23F4   8   8   BRA $08:83FC      ; Join the common final store at runtime $7E:23FC.
```

### 08:83F6

Handle the middle unsigned control range.

Executed from `7E:23F6` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:83F6  7E:23F6   8   8   STZ $2142         ; Clear the first auxiliary output for the middle range.
08:83F9  7E:23F9   8   8   STY $2143         ; Forward the original Y byte to $2143 and fall through.
```

### 08:83FC

Complete the port sequence and publish the read cursor.

Executed from `7E:23FC` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:83FC  7E:23FC   8   8   STA $2140         ; Write the unmodified first byte last. Neither comparison changed A.
08:83FF  7E:23FF   8   8   INX               ; Two increments consume exactly one pair.
08:8400  7E:2400   8   8   INX
08:8401  7E:2401   8   8   TXA
08:8402  7E:2402   8   8   AND #$1E          ; Apply the same even-offset wrap mask as both writers.
08:8404  7E:2404   8   8   STA $09D4         ; Publish the new read cursor only after the port stores.
08:8407  7E:2407   8   8   RTS               ; The shared success and early-return site executes at $7E:2407. There is no loop to drain more records.
```

## Sources

- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `docs/parity/native-code/x2/x2-crystal-snail.md`
- `docs/bosses/review/crystal-snail/Timing.md`
- `EnemyExtractor/Cpu65816.cs`

## Open questions

- No execution or port trace was collected. The CPU-side comparison and port writes establish neither the peer's internal behavior nor a latency bound.
- Sixteen writes starting with equal cursors and no intervening consumption restore equality, which the reader treats as empty. This is a structural limit. Whether any real caller reaches it was not measured.
- No interpretation of individual payloads, external data or peer processing was attempted. The alternate caller at $00:8547 supplies its second byte separately before joining $00:8550.
- The normal ring invariant follows from the observed reset and masked cursor advances. Neither writer masks the initial cursor before indexing, and this review did not enumerate every possible external writer.
