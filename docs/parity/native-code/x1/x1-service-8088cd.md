# X1 — Boss gauge updates and the interrupt-driven command queue

X1 USA v1.0. The gauge paths call $80:88CD to append a two-byte record, then increment their own HP. The helper never reads the HP field or waits for acknowledgement. It advances the write cursor only after both bytes are stored. The native NMI path conditionally calls $80:8822, which can consume at most one record per invocation. It requires unequal cursors and a matching handshake byte. Each cursor is an even offset modulo 32, with no full-queue check in this producer. From equal cursors, 16 uninterrupted appends would make them equal again, which the reader treats as empty. The mask implies this behavior. Actual overflow was not measured.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Boss actor direct page | +$27 | 1 | Boss HP during fill. Both callers store (old HP AND $7F) + 1, then compare the unsigned result with 32. | `87:92B5`, `87:92BA`, `88:9D21`, `88:9D26` |
| Boss actor direct page | +$34 | 1 | Flame Mammoth local counter. A newly odd value admits one fill operation. | `87:92A8`, `87:92AA` |
| Low WRAM | $0B9C | 1 | Spark Mandrill reads bit 0 to decide whether to advance the gauge. | `88:9D15`, `88:9D18` |
| Queue in low WRAM | $0B72 | 32 | Sixteen records of two bytes each through $0B91. Even offsets hold the first byte. Odd offsets hold the auxiliary byte, zero for this producer. The consumer writes the auxiliary byte first. | `80:88D9`, `80:88DD`, `80:883A`, `80:8840` |
| Queue in low WRAM | $0BA3 | 1 | Write offset. From an aligned starting offset the next is (old + 2) AND $1E. The unit is a byte relative to $0B72. | `80:88D6`, `80:88E5`, `80:8827` |
| Queue in low WRAM | $0BA4 | 1 | Read offset in bytes. Only a completed port transaction advances it, using the same two-byte stride and mask. | `80:8824`, `80:8863` |
| Interrupt gate in low WRAM | $0B9D | 1 | First gate. OR with $0BA0 must be zero to attempt a read. Set to $FF after the decision. | `80:8188`, `80:8195` |
| Interrupt gate in low WRAM | $0BA0 | 1 | Second gate. Any set bit prevents the consumer call. Set to $FF after the decision. | `80:818B`, `80:8198` |
| WRAM bank $7E | $FFFE | 1 | Expected handshake byte at $7E:FFFE. Incremented on a match when a record is pending. | `80:882F`, `80:8836` |
| CPU hardware registers | $2140 | 1 | Last port write of an accepted record. Receives byte zero before the read offset advances. | `80:885B` |
| CPU hardware registers | $2141 | 1 | First port write of an accepted record. Receives byte one. | `80:883D` |
| CPU hardware registers | $2142 | 1 | Read to compare the handshake. Some accepted control paths also write zero. Reads and writes need not represent the same latch. | `80:882C`, `80:884B`, `80:8855` |
| CPU hardware registers | $2143 | 1 | Extra control write for the two upper intervals. The middle interval uses the auxiliary byte and the highest interval uses two. | `80:8850`, `80:8858` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `87:92B2` | `CD 88 80` | encoded | `80:88CD` | `87:92B1` | Flame Mammoth fill uses a direct long call. |
| `88:9D1E` | `CD 88 80` | encoded | `80:88CD` | `88:9D1D` | Spark Mandrill fill uses the same long call. |
| `00:FFA5` | `68 81 80` | encoded | `80:8168` | `00:FFA4` | Native interrupt trampoline selects the bank $80 handler. |
| `80:8186` | `D9 83` | `80` | `80:83D9` | `80:8185` | Interrupt service dispatched immediately before the gate. |
| `80:8191` | `22 88` | `80` | `80:8822` | `80:8190` | The gated same-bank call services at most one pending record. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 87:92A8

Flame Mammoth advances a local counter to gate the fill.

```asm
; Source    M   X   Instruction       Interpretation
87:92A8   8   8   INC $34           ; Increment the local counter before testing parity.
87:92AA   8   8   LDA $34
87:92AC   8   8   LSR A             ; Shift bit 0 into carry.
87:92AD   8   8   BCC $87:92D7      ; Even values skip both the enqueue and HP increment. The intervening argument load is omitted.
```

### 87:92B1

Flame Mammoth owns the gauge increment after the call.

```asm
; Source    M   X   Instruction       Interpretation
87:92B1   8   8   JSL $8088CD       ; Enqueue through the long-call wrapper with byte accumulator and indices.
87:92B5   8   8   LDA $27           ; Discard the returned queue cursor and read the actor HP byte.
87:92B7   8   8   AND #$7F          ; Strip bit 7 before incrementing.
87:92B9   8   8   INC A
87:92BA   8   8   STA $27           ; Write HP in the caller independently of the consumer.
87:92BC   8   8   CMP #$20
87:92BE   8   8   BCC $87:92D7      ; An unsigned value below 32 takes the wait path.
```

### 88:9D15

Spark Mandrill gates the same operation on a shared byte.

```asm
; Source    M   X   Instruction       Interpretation
88:9D15   8   8   LDA $0B9C         ; Read the shared timing byte instead of incrementing a local counter.
88:9D18   8   8   LSR A             ; Test parity through carry.
88:9D19   8   8   BCC $88:9D34      ; Even updates bypass the operation. The intervening argument load is omitted.
```

### 88:9D1D

Spark Mandrill also updates HP locally after enqueue.

```asm
; Source    M   X   Instruction       Interpretation
88:9D1D   8   8   JSL $8088CD       ; The same byte-mode wrapper is called.
88:9D21   8   8   LDA $27           ; Reload local HP without testing the returned cursor.
88:9D23   8   8   AND #$7F          ; Retain the low seven bits before adding one.
88:9D25   8   8   INC A
88:9D26   8   8   STA $27           ; Store the new gauge value.
88:9D28   8   8   CMP #$20
88:9D2A   8   8   BCC $88:9D34      ; Remain on the fill path while the unsigned value is below 32.
```

### 80:88CD

Publish one record with a zero second byte.

```asm
; Source    M   X   Instruction       Interpretation
80:88CD   8   8   PHX               ; Save X using the incoming index width.
80:88CE   8   8   PHY               ; Save Y before replacing its low byte.
80:88CF   8   8   PHP               ; Save the status before forcing byte widths.
80:88D0   8   8   SEP #$10          ; Set the index width to eight bits before the immediate LDY.
80:88D2   8   8   LDY #$00          ; Supply zero for the record second byte.
80:88D4   8   8   SEP #$31          ; Set M and X to byte widths and set carry. No carry input is needed to step the cursor.
80:88D6   8   8   LDX $0BA3         ; Fetch the write offset. This entry does not compare against the read offset.
80:88D9   8   8   STA $0B72,X       ; Store the low input byte in the first byte of this slot.
80:88DC   8   8   TYA
80:88DD   8   8   STA $0B73,X       ; Store zero in the second byte.
80:88E0   8   8   INX               ; Two increments advance one record.
80:88E1   8   8   INX
80:88E2   8   8   TXA
80:88E3   8   8   AND #$1E          ; Keep only bits 1 through 4, wrapping $1E to zero after the two increments.
80:88E5   8   8   STA $0BA3         ; Publish the new write offset after both data stores.
80:88E8   8   8   PLP               ; Restore status and the original index width before popping the registers.
```

### 80:88E9

Return to the two byte-width boss callers.

```asm
; Source    M   X   Instruction       Interpretation
80:88E9   8   8   PLY               ; Restore Y. The pulls update N and Z after PLP.
80:88EA   8   8   PLX               ; Restore X. Its value determines final N and Z.
80:88EB   8   8   RTL               ; The new write offset remains in the low accumulator byte.
```

### 00:FFA4

Native NMI vector trampoline.

```asm
; Source    M   X   Instruction       Interpretation
00:FFA4   8   8   JML $808168       ; The little-endian native vector word at $00:FFEA is $FFA4. This long jump selects program bank $80.
```

### 80:8168

Normalize the interrupted context before the queue service gate.

```asm
; Source    M   X   Instruction       Interpretation
80:8168   8   8   REP #$38          ; The interrupted widths may vary. Clear decimal mode and set both register widths to 16 bits before saving registers.
80:816A  16  16   PHA               ; Save the full accumulator.
80:816B  16  16   PHX
80:816C  16  16   PHY
80:816D  16  16   PHD               ; Preserve the interrupted direct page.
80:816E  16  16   PHB               ; Preserve the interrupted data bank.
80:816F  16  16   LDA #$0000
80:8172  16  16   TCD               ; Install direct page zero.
80:8173  16  16   PHK               ; Push program bank $80.
80:8174  16  16   PLB               ; Install it as the data bank for low WRAM and hardware access.
80:8175  16  16   SEP #$30          ; Switch to byte registers before processing interrupt state.
```

### 80:8177

Interrupt bookkeeping precedes the consumer gate.

```asm
; Source    M   X   Instruction       Interpretation
80:8177   8   8   STZ $1E08         ; Clear the byte at $1E08.
80:817A   8   8   INC $0B9E         ; Increment the byte at $0B9E.
80:817D   8   8   LDA $4210         ; Read the NMI status register.
80:8180   8   8   LDA #$80
80:8182   8   8   STA $2100         ; Write $80 to $2100.
80:8185   8   8   JSR $83D9         ; The preceding interrupt service selects among the normal $83EB table entries. The reviewed return paths use byte registers.
```

### 80:8188

Invoke the queue reader only when both interrupt gate bytes are zero.

```asm
; Source    M   X   Instruction       Interpretation
80:8188   8   8   LDA $0B9D         ; Read the first gate after the preceding service.
80:818B   8   8   ORA $0BA0         ; Combine both gates with a byte OR.
80:818E   8   8   BNE $80:8193      ; Any set bit skips the queue service.
80:8190   8   8   JSR $8822         ; Call the consumer once. No loop retries a blocked record here.
80:8193   8   8   LDA #$FF          ; Both paths load $FF regardless of whether a record was consumed.
80:8195   8   8   STA $0B9D         ; Set the first gate.
80:8198   8   8   STA $0BA0         ; Set the second gate.
```

### 80:8822

Check the cursors and handshake before publishing a record to the ports.

```asm
; Source    M   X   Instruction       Interpretation
80:8822   8   8   SEP #$30          ; Force byte accumulator and indices.
80:8824   8   8   LDX $0BA4         ; Load the read cursor as a byte offset.
80:8827   8   8   CPX $0BA3         ; Compare it with the writer.
80:882A   8   8   BEQ $80:8866      ; Equal cursors return without touching ports or advancing the reader.
80:882C   8   8   LDA $2142         ; Sample the CPU-facing handshake port.
80:882F   8   8   CMP $7EFFFE       ; Compare against the explicit long WRAM address.
80:8833   8   8   BNE $80:8866      ; A mismatch returns without consuming this record.
80:8835   8   8   INC A             ; Advance the matching token modulo 256.
80:8836   8   8   STA $7EFFFE       ; Save the next expected token before the port writes.
80:883A   8   8   LDY $0B73,X       ; Fetch the second byte of the current record first.
80:883D   8   8   STY $2141         ; Publish this byte on port 1.
80:8840   8   8   LDA $0B72,X       ; Read the first byte for the remaining decisions.
80:8843   8   8   CMP #$F0
80:8845   8   8   BCC $80:885B      ; Below $F0 skip the two additional control writes.
80:8847   8   8   CMP #$FE
80:8849   8   8   BCC $80:8855      ; Values $F0 through $FD take the branch that keeps Y as the second byte.
80:884B   8   8   STZ $2142         ; For $FE or $FF clear port 2.
80:884E   8   8   LDY #$02          ; Override Y for this control path only.
80:8850   8   8   STY $2143         ; Write two to port 3.
80:8853   8   8   BRA $80:885B      ; Join the common port 0 write with A still holding the first byte.
```

### 80:8855

Middle control range preserves the auxiliary byte.

```asm
; Source    M   X   Instruction       Interpretation
80:8855   8   8   STZ $2142         ; Clear port 2.
80:8858   8   8   STY $2143         ; Mirror the second byte from Y to port 3.
```

### 80:885B

Commit the first byte before advancing the consumer.

```asm
; Source    M   X   Instruction       Interpretation
80:885B   8   8   STA $2140         ; All accepted paths write port 0 last.
80:885E   8   8   INX               ; Two increments advance by two bytes.
80:885F   8   8   INX
80:8860   8   8   TXA
80:8861   8   8   AND #$1E          ; Use the same even offset mask as the producer.
80:8863   8   8   STA $0BA4         ; Publish the next read offset once.
```

### 80:8866

Return on empty, busy or successful service.

```asm
; Source    M   X   Instruction       Interpretation
80:8866   8   8   RTS               ; An early return leaves both cursors unchanged. The successful path has already advanced the reader.
```

## Sources

- `docs/parity/native-code/x1/x1-flame-mammoth.md`
- `docs/parity/native-code/x1/x1-spark-mandrill.md`
- `docs/bosses/review/X1-FlameMammoth.md`
- `docs/bosses/review/X1-SparkMandrill.md`
- `XSharp.Bosses.X1/Controllers/FlameMammothControl.cs`
- `XSharp.Bosses.X1/Controllers/SparkMandrillControl.cs`

## Open questions

- Static CPU control only. The hardware peer, payload meanings, latency, maximum observed backlog and all producers of the two interrupt gate bytes were not traced. The queue layout alone does not establish a per-frame service rate.
- The two XSharp controllers advance HP on their respective odd updates and compare for equality with 32. Neither shown fill branch explicitly masks bit 7 or checks queue state. The source compares unsigned after masking and incrementing. Verify any divergence using reachable HP states before changing the controllers.
- The interrupt can arrive with different register widths. The listing uses an interrupted 8-bit case through the initial REP. The interrupt code then sets its own widths. The producer examples assume the usual low WRAM mirror in the data bank. No live register capture was made.
