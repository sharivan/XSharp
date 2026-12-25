# X3 — Two-byte command ring and interrupt handshake

X3 USA $01:802B queues the low byte of A with a zero parameter. It writes both bytes before publishing the new producer cursor. There is no full test. The matching NMI consumer at ROM $08:8409 runs at $7E:2409 and takes at most one pair per eligible call, after both scheduler gates, a nonempty check and a port comparison. It advances the read cursor only after the command store. For a CPU-side XSharp model, distinguish a submitted request from one delivered to the hardware ports. All addresses in the copied routine use the ROM source in the blocks. Subtract $6000 from its word address and use bank $7E for execution. The NMI establishes DBR $06 for the low WRAM and I/O mirrors. Other callers must supply a bank mapping the same low WRAM.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | +$09A2 | 32 | Sixteen two-byte records with even byte offsets from $00 to $1E. The first byte is the request and the second is its parameter. The last pair occupies $09C0 and $09C1. | `01:8037`, `01:803B`, `00:8400`, `00:8580`, `00:8584`, `08:8421`, `08:8427` |
| Low WRAM | +$09D3 | 1 | Producer byte displacement. Normal append stores (old + 2) & $1E after both payload writes. There is no pre-index mask or consumer comparison on either append path. | `01:8034`, `01:8043`, `00:857D`, `00:858C`, `00:8406`, `08:840E` |
| Low WRAM | +$09D4 | 1 | Consumer byte displacement, advanced by two modulo 32 only after delivery. Equality with $09D3 suppresses reads. | `00:8409`, `08:840B`, `08:844A` |
| Low WRAM | +$09CE | 1 | Nonzero task request suppresses this NMI consumer call. This control path subsequently posts $FF. | `08:8027`, `08:8034` |
| Low WRAM | +$09D0 | 1 | Second NMI gate, ORed with the task byte before the call and cleared after the decision. | `08:802A`, `08:8037` |
| WRAM bank $7E | +$FFFE | 1 | Expected unsigned handshake byte. It must equal the input read at $2142. A successful comparison advances it by one modulo 256 before the pair is sent. | `00:840C`, `08:8416`, `08:841D` |
| CPU I/O mirror | +$2140 | 1 | Final output store for accepted requests. The consumer increments its read cursor after this write. | `08:8442` |
| CPU I/O mirror | +$2141 | 1 | Parameter output byte written first on all accepted requests. | `08:8424` |
| CPU I/O mirror | +$2142 | 1 | Input is compared to $7E:FFFE. The CPU also writes zero to this port for the upper two command ranges. Input and output behavior of the attached device is not inferred. | `00:8410`, `08:8413`, `08:8432`, `08:843C` |
| CPU I/O mirror | +$2143 | 1 | Extra parameter output for values at least $F0. The uppermost two command values select fixed output $02 instead. | `08:8437`, `08:843F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:9D4D` | `2B 80 01` | encoded | `01:802B` | `01:9D4C` | Long operand at the outgoing arc caller. The callee supplies parameter zero. |
| `01:BE9F` | `2B 80 01` | encoded | `01:802B` | `01:BE9E` | Long operand in the charged projectile initialization path. |
| `00:8573` | `7D 85` | `00` | `00:857D` | `00:8572` | Bank-zero short call bypassing the default parameter load. |
| `08:8030` | `09 24` | `7E` | `7E:2409` | `08:802F` | The operand is in the ROM copy source. The short call uses execution program bank $7E and reaches the copied consumer. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:9D4C

Observe a byte-mode caller continuing after submission.

```asm
; Source    M   X   Instruction       Interpretation
01:9D4C   8   8   JSL $01802B       ; The caller sets both registers to byte width at $01:9D48 before loading A. This long call does not return a queue admission flag.
01:9D50   8   8   LDA #$04          ; The caller immediately replaces A, discarding the returned cursor.
01:9D52   8   8   STA $02           ; Continue the caller state update without testing delivery.
```

### 01:BE9E

Confirm the same entry from the charged projectile path.

```asm
; Source    M   X   Instruction       Interpretation
01:BE9E   8   8   JSL $01802B       ; The charged path also uses the byte-width long call.
01:BEA2   8   8   LDA #$EE          ; Replace A without checking a result flag.
01:BEA4   8   8   STA $20           ; The actor continues initializing local state independently of the interrupt consumer.
```

### 01:802B

Save the caller indices and append a zero-parameter pair.

```asm
; Source    M   X   Instruction       Interpretation
01:802B   8   8   PHX               ; Push X and Y at their original widths. Both sampled callers have byte indices.
01:802C   8   8   PHY
01:802D   8   8   PHP               ; Save status before narrowing the index registers.
01:802E   8   8   SEP #$10          ; Set the index-width flag before loading Y. This instruction does not change the accumulator width.
01:8030   8   8   LDY #$00          ; Default parameter for this entry is zero.
01:8032   8   8   SEP #$31          ; Force byte A and indices and set carry. INX does not consume carry. The shared tail uses the current Y value.
01:8034   8   8   LDX $09D3         ; Load the existing write displacement without comparing the read cursor. It must already be in range.
01:8037   8   8   STA $09A2,X       ; Store the low byte of A at the first byte of this slot.
01:803A   8   8   TYA
01:803B   8   8   STA $09A3,X       ; Store the parameter in the following byte, before making the pair visible through the write cursor.
01:803E   8   8   INX               ; Two increments skip one complete pair.
01:803F   8   8   INX
01:8040   8   8   TXA
01:8041   8   8   AND #$1E          ; Keep bits 1 through 4. The last valid offset $1E wraps to zero.
01:8043   8   8   STA $09D3         ; Publish the next write displacement. The low accumulator byte still holds it.
01:8046   8   8   PLP               ; Restore caller status including carry and original register widths before pulling Y and X.
```

### 01:8047

Complete the long return in the sampled byte-width context.

```asm
; Source    M   X   Instruction       Interpretation
01:8047   8   8   PLY               ; Pull Y, then X using the restored index width.
01:8048   8   8   PLX               ; PLX sets N and Z from the restored X, overriding the N and Z loaded by PLP. These flags do not describe queue occupancy.
01:8049   8   8   RTL               ; Return with the original indices. A was not saved.
```

### 00:856D

The bank-zero long wrapper forwards an explicit low Y parameter.

```asm
; Source    M   X   Instruction       Interpretation
00:856D   8   8   PHX               ; Save both indices using the incoming width. Byte mode is shown, and none of the pushes uses a width-dependent immediate.
00:856E   8   8   PHY
00:856F   8   8   PHP               ; Save incoming widths and arithmetic flags.
00:8570   8   8   SEP #$30          ; Force byte A and indices, retaining the low parameter byte in Y.
00:8572   8   8   JSR $857D         ; Bypass the default-parameter load at $00:857B and enter the equivalent producer in this bank.
00:8575   8   8   PLP               ; Restore the caller widths before pulling the saved indices.
```

### 00:8576

Return from the explicit-parameter wrapper.

```asm
; Source    M   X   Instruction       Interpretation
00:8576   8   8   PLY               ; Restore Y and X in reverse push order. As at $01:8048, the final PLX supplies N and Z.
00:8577   8   8   PLX
00:8578   8   8   RTL               ; Long return to the caller.
```

### 00:8579

Compare the bank-zero short entry and shared append code.

```asm
; Source    M   X   Instruction       Interpretation
00:8579   8   8   SEP #$30          ; Normalize both register widths. No carry flag is required by this version.
00:857B   8   8   LDY #$00          ; The short entry supplies a zero parameter. The explicit-parameter wrapper skips this load.
00:857D   8   8   LDX $09D3         ; Read the same write cursor used at $01:8034.
00:8580   8   8   STA $09A2,X       ; Store the request byte.
00:8583   8   8   TYA
00:8584   8   8   STA $09A3,X       ; Store the parameter with a one-byte displacement.
00:8587   8   8   INX
00:8588   8   8   INX
00:8589   8   8   TXA
00:858A   8   8   AND #$1E          ; Mask the incremented displacement to the same sixteen even choices.
00:858C   8   8   STA $09D3         ; Publish without a full check, leaving X incremented and A masked.
00:858F   8   8   RTS
```

### 00:83FD

Clear the entire ring and both cursors on one initialization branch.

```asm
; Source    M   X   Instruction       Interpretation
00:83FD   8  16   LDX #$001F        ; Load $001F in a word index. The earlier SEP at $00:83EF narrows only A.
00:8400   8  16   STZ $09A2,X       ; Clear one byte at a time, starting at $09C1 and ending at $09A2.
00:8403   8  16   DEX
00:8404   8  16   BPL $00:8400      ; Continue through index zero. DEX from zero makes the 16-bit index negative.
00:8406   8  16   STZ $09D3         ; Reset producer to zero.
00:8409   8  16   STZ $09D4         ; Reset consumer to zero. The ring now compares empty.
00:840C   8  16   LDA $7EFFFE       ; Sample the expected handshake byte once.
00:8410   8  16   CMP $2142
00:8413   8  16   BNE $00:8410      ; This initialization branch waits by rereading the port. The interrupt consumer instead returns on a mismatch.
```

### 08:8027

Gate the consumer in the relocated NMI routine.

Executed from `7E:2027` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8027  7E:2027   8   8   LDA $09CE         ; The interrupt setup selected DBR $06 and byte registers. Read the task request byte.
08:802A  7E:202A   8   8   ORA $09D0         ; Combine it with the other transfer inhibit byte.
08:802D  7E:202D   8   8   BNE $08:8032      ; If either byte is nonzero, skip the consumer for this pass.
08:802F  7E:202F   8   8   JSR $2409         ; The short call executes at $7E:202F. Its word operand targets $7E:2409, copied from $08:8409.
08:8032  7E:2032   8   8   LDA #$FF
08:8034  7E:2034   8   8   STA $09CE         ; Both the skipped and serviced paths post $FF to the task byte.
08:8037  7E:2037   8   8   STZ $09D0         ; Clear the second inhibit byte after the gate.
```

### 08:8409

Reject an empty queue or a pending handshake, then select the extra port writes.

Executed from `7E:2409` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8409  7E:2409   8   8   SEP #$30          ; Execution starts at $7E:2409. Use byte A, X and Y for the queue and hardware registers.
08:840B  7E:240B   8   8   LDX $09D4         ; Take the next read displacement, an even byte offset.
08:840E  7E:240E   8   8   CPX $09D3
08:8411  7E:2411   8   8   BEQ $08:844D      ; Equal cursors return immediately to the common RTS without touching any port.
08:8413  7E:2413   8   8   LDA $2142         ; Read the handshake port only for a pending pair.
08:8416  7E:2416   8   8   CMP $7EFFFE       ; Compare the port byte to the expected value at the explicit long WRAM address.
08:841A  7E:241A   8   8   BNE $08:844D      ; A mismatch returns without consuming, incrementing the expected value or writing the ports.
08:841C  7E:241C   8   8   INC A             ; Increment the matched value modulo 256.
08:841D  7E:241D   8   8   STA $7EFFFE       ; Publish the next expected byte before any parameter or command write.
08:8421  7E:2421   8   8   LDY $09A3,X       ; Load the second slot byte as the parameter.
08:8424  7E:2424   8   8   STY $2141         ; Write the parameter first for every accepted request.
08:8427  7E:2427   8   8   LDA $09A2,X       ; Load the first slot byte for unsigned control comparisons.
08:842A  7E:242A   8   8   CMP #$F0
08:842C  7E:242C   8   8   BCC $08:8442      ; Below $F0, omit the additional two writes and go to the final store.
08:842E  7E:242E   8   8   CMP #$FE
08:8430  7E:2430   8   8   BCC $08:843C      ; For $F0 through $FD, clear $2142 and forward the queued parameter to $2143.
08:8432  7E:2432   8   8   STZ $2142         ; For $FE and $FF, clear $2142 first.
08:8435  7E:2435   8   8   LDY #$02
08:8437  7E:2437   8   8   STY $2143         ; Those two values force $02 at $2143. The earlier $2141 write still used the actual parameter.
08:843A  7E:243A   8   8   BRA $08:8442      ; Skip the parameter-forwarding branch without changing the command in A.
```

### 08:843C

Commit the command and advance the read displacement once.

Executed from `7E:243C` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:843C  7E:243C   8   8   STZ $2142         ; The middle range clears $2142.
08:843F  7E:243F   8   8   STY $2143         ; Forward the original Y parameter to $2143.
08:8442  7E:2442   8   8   STA $2140         ; All accepted requests converge here. Write the command last.
08:8445  7E:2445   8   8   INX               ; Step to the next two-byte pair only after the port store.
08:8446  7E:2446   8   8   INX
08:8447  7E:2447   8   8   TXA
08:8448  7E:2448   8   8   AND #$1E          ; Wrap the read displacement with the same $1E mask as the producer.
08:844A  7E:244A   8   8   STA $09D4         ; Publish the consumed pair by changing the read cursor. The prior slot bytes remain in memory.
08:844D  7E:244D   8   8   RTS               ; Return to NMI on success, an empty ring or a mismatched handshake. There is no inner draining loop.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-interrupts.md`
- `docs/parity/x3-triad-thunder/native/arc.asm`
- `docs/parity/x3-tornado-fang/charged.asm`

## Open questions

- Static CPU control flow only. No port response, peripheral operation, timing, payload contents or output was examined. The meaning of the command values is outside this review.
- Equal cursors are treated as empty. Sixteen uninterrupted writes from equal cursors can return to equality without an explicit overflow indication. Whether normal gameplay reaches that state was not measured.
- The clear loop documents one reset path, not every initialization path. The bank-zero wrapper is shown in byte mode as one possible entry. Its stack operations also work for word indices when the incoming status is restored before the pulls.
