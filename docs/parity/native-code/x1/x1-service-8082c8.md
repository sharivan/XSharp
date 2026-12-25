# X1 — NMI display gates, VRAM clears and three DMA queues

In the pinned X1 USA 1.0 image the NMI dispatcher calls $80:82C8 after the earlier display setup returns in byte mode. The ordinary path requires both pending bytes to be clear. Dispatch offset $04 bypasses that test. Each accepted pass handles fixed-source clears first, then $0500 descriptors, $0600 inline records and finally $7E:F000 inline records. The cursors are exclusive byte ends with widths 8, 8 and 16 bits. Payload lengths use 16, 8 and 8 bits respectively. All three lists control the same channel, so later writes can replace earlier fills. The last consumer returns directly to the NMI caller. Bit 2 of $A2 fills $1000 bytes starting at VRAM word $0800 with zero. This agrees with the XSharp dialogue window request to clear the text map.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM mirror in DB $80 | $0B9D | 1 | Scheduler pending byte. A nonzero value skips both services in the ordinary display path. | `80:83FC`, `80:8402` |
| Low WRAM mirror in DB $80 | $0BA0 | 1 | Second pending byte tested alongside the scheduler flag. The alternate entry at $80:8458 bypasses this pair. | `80:83FF`, `80:8402`, `80:8458` |
| Direct page $0000 during NMI | +$A2 | 1 | Fixed-source mask. Original bits 0 to 3 request zero fills at VRAM word addresses $5000, $5800, $0800 and $6000 in that order. The first three span $0800 words each, the last $0200 words. Four shifts consume the low nibble. | `80:82C8`, `80:82E5`, `80:82F7`, `80:8309`, `80:831B` |
| Direct page $0000 during NMI | +$A3 | 1 | Exclusive end in bytes of the $0500 descriptor queue. Zero skips it. Reachable nonempty ends are multiples of eight from $08 through $F8, at most 31 descriptors before cursor wrap. | `80:8332`, `80:836A`, `80:836C`, `80:836F`, `80:8373` |
| Direct page $0000 during NMI | +$A4 | 1 | Exclusive byte offset into $0600. Each packet occupies four header bytes plus the payload. Successful traversal requires an exact byte end and no wrap. | `80:8378`, `80:83B9`, `80:83BC`, `80:83BF`, `80:83C3` |
| Direct page $0000 during NMI | +$A5 | 2 | Exclusive byte offset into $7E:F000, loaded and compared with a 16-bit X register. Zero skips the queue. Each completed next offset must be below $0800, including the final one. | `80:BA0E`, `80:BA5B`, `80:BA5E`, `80:BA61`, `80:BA65` |
| Low WRAM mirror in DB $80 | $1F25 | 1 | Companion byte cleared only when the nonempty $0500 list finishes. No read of this byte controls the local drain. | `80:8334`, `80:8375` |
| Descriptor at $0500 + X | +$00 | 1 | VMAIN control byte. The consumer passes through the addressing mode for this descriptor. | `80:8342`, `80:8345` |
| Descriptor at $0500 + X | +$01 | 2 | Little-endian VRAM destination word address. | `80:834A`, `80:834D` |
| Descriptor at $0500 + X | +$03 | 2 | Little-endian DMA transfer size in bytes. | `80:8350`, `80:8353` |
| Descriptor at $0500 + X | +$05 | 3 | Source address with a low word followed by an explicit bank byte at +7. Written to A1T0 then A1B0. | `80:8356`, `80:8359`, `80:835E`, `80:8361` |
| Inline header at $0600 + X | +$00 | 1 | VMAIN control byte. X is an unsigned byte offset from the queue start. | `80:8389`, `80:838C` |
| Inline header at $0600 + X | +$01 | 2 | VRAM word address written as two consecutive byte stores. | `80:838F`, `80:8392`, `80:8395`, `80:8398` |
| Inline header at $0600 + X | +$03 | 1 | Payload byte length N. Source starts at $00:0600 + X + 4. After advancing to the payload the consumer rereads the length at $05FF plus the updated X. | `80:839B`, `80:839E`, `80:83A1`, `80:83A8`, `80:83AD`, `80:83B0`, `80:83B9` |
| Inline header at $7E:F000 + X | +$00 | 1 | VMAIN control byte. X is a 16-bit offset, with the payload starting four bytes later. | `80:BA22`, `80:BA26` |
| Inline header at $7E:F000 + X | +$01 | 2 | VRAM word address loaded with a single long indexed word access. | `80:BA2B`, `80:BA2F` |
| Inline header at $7E:F000 + X | +$03 | 1 | Payload length N in bytes. Zero-extended to a word and kept on the stack while the DMA runs. The next header starts 4 + N bytes after this one. | `80:BA32`, `80:BA36`, `80:BA39`, `80:BA3C`, `80:BA58` |
| LoROM mirror bank $00 | $FFB0 | 1 | Fixed source byte. The pinned ROM has value zero here. The four fill requests share this source. | `80:82DC`, `80:82DF`, `80:82E2` |
| DMA and PPU registers in DB $80 | $2115 | 1 | VMAIN. Fixed fills write $80. All three queues instead supply the first byte of their own header. | `80:82D0`, `80:8345`, `80:838C`, `80:BA26` |
| DMA and PPU registers in DB $80 | $2116 | 2 | VRAM destination address in words. The DMA lengths are measured separately in bytes. | `80:82EC`, `80:82FE`, `80:8310`, `80:8322`, `80:834D`, `80:8392`, `80:8398`, `80:BA2F` |
| DMA and PPU registers in DB $80 | $4300 | 2 | DMA channel zero transfer mode and B-bus base. A fixed fill writes $1809 as a word. The queues set mode $01 and port $18 separately. | `80:82D9`, `80:8338`, `80:833D`, `80:837E`, `80:8383`, `80:BA14`, `80:BA19` |
| DMA and PPU registers in DB $80 | $4302 | 3 | Channel zero source word and bank. The four sources are the ROM zero byte, a descriptor address, local page $06 or the $7E:F000 packet arena. | `80:82DF`, `80:82E2`, `80:8359`, `80:8361`, `80:83A8`, `80:83AD`, `80:83B0`, `80:BA46`, `80:BA4D` |
| DMA and PPU registers in DB $80 | $4305 | 2 | Channel zero DMA byte count. Fixed requests use Y. The descriptor queue supplies a word and both inline queues zero-extend a byte. | `80:82EF`, `80:8328`, `80:8353`, `80:839E`, `80:83A1`, `80:BA39` |
| DMA and PPU registers in DB $80 | $420B | 1 | MDMAEN. Every selected region or nonempty record writes $01 to launch channel zero. | `80:82F4`, `80:8306`, `80:8318`, `80:832D`, `80:8366`, `80:83B5`, `80:BA52` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:83C6` | `09 BA` | `80` | `80:BA09` | `80:83C5` | Tail transfer to the $7E:F000 inline packet consumer. |
| `80:8405` | `E3 81` | `80` | `80:81E3` | `80:8404` | Normal path, first display routine in bank $80. |
| `80:8408` | `C8 82` | `80` | `80:82C8` | `80:8407` | Normal path, VRAM queue consumer in bank $80. |
| `80:8459` | `E3 81` | `80` | `80:81E3` | `80:8458` | Alternate path, first display routine in bank $80. |
| `80:845C` | `C8 82` | `80` | `80:82C8` | `80:845B` | Alternate path, same VRAM queue consumer in bank $80. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:82C8

Prepare fixed-source zero fills only when the request byte is nonzero.

```asm
; Source    M   X   Instruction       Interpretation
80:82C8   8   8   LDA $A2
80:82CA   8   8   BEQ $80:8332      ; A zero mask skips DMA setup and goes straight to the descriptor queue.
80:82CC   8   8   REP #$10          ; Widen only the index registers. A remains eight bits.
80:82CE   8  16   LDA #$80
80:82D0   8  16   STA $2115         ; VMAIN $80 advances one VRAM word after the high byte.
80:82D3   8  16   LDY #$1000        ; Keep $1000 bytes in Y for the first three request bits.
80:82D6   8  16   LDX #$1809        ; Pack fixed-source mode $09 and B-bus destination $18 as one little-endian word.
80:82D9   8  16   STX $4300         ; Write DMAP0 and BBAD0 together. Alternating writes target $2118 and $2119.
80:82DC   8  16   LDX #$FFB0
80:82DF   8  16   STX $4302         ; A1T0 points at $FFB0.
80:82E2   8  16   STZ $4304         ; A1B0 selects bank $00. The local image contains zero at $00:FFB0.
```

### 80:82E5

Clear request bit 0 targets VRAM word $5000.

```asm
; Source    M   X   Instruction       Interpretation
80:82E5   8  16   LSR $A2           ; Shift original bit 0 into carry and leave the shifted mask in memory.
80:82E7   8  16   BCC $80:82F7      ; Skip this fill if original bit 0 was clear.
80:82E9   8  16   LDX #$5000
80:82EC   8  16   STX $2116         ; Set the VRAM word address to $5000.
80:82EF   8  16   STY $4305         ; Set the DMA byte count to $1000.
80:82F2   8  16   LDA #$01
80:82F4   8  16   STA $420B         ; Start channel zero.
```

### 80:82F7

Clear request bit 1 targets VRAM word $5800.

```asm
; Source    M   X   Instruction       Interpretation
80:82F7   8  16   LSR $A2           ; Shift original bit 1 into carry and leave the shifted mask in memory.
80:82F9   8  16   BCC $80:8309      ; Skip this fill if original bit 1 was clear.
80:82FB   8  16   LDX #$5800
80:82FE   8  16   STX $2116         ; Set the VRAM word address to $5800.
80:8301   8  16   STY $4305         ; Set the DMA byte count to $1000.
80:8304   8  16   LDA #$01
80:8306   8  16   STA $420B         ; Start channel zero.
```

### 80:8309

Clear request bit 2 targets VRAM word $0800.

```asm
; Source    M   X   Instruction       Interpretation
80:8309   8  16   LSR $A2           ; Shift original bit 2 into carry and leave the shifted mask in memory.
80:830B   8  16   BCC $80:831B      ; Skip this fill if original bit 2 was clear.
80:830D   8  16   LDX #$0800
80:8310   8  16   STX $2116         ; Set the VRAM word address to $0800.
80:8313   8  16   STY $4305         ; Set the DMA byte count to $1000.
80:8316   8  16   LDA #$01
80:8318   8  16   STA $420B         ; Start channel zero.
```

### 80:831B

Clear request bit 3 targets VRAM word $6000.

```asm
; Source    M   X   Instruction       Interpretation
80:831B   8  16   LSR $A2           ; Shift original bit 3 into carry and leave the shifted mask in memory.
80:831D   8  16   BCC $80:8330      ; Skip this fill if original bit 3 was clear.
80:831F   8  16   LDX #$6000
80:8322   8  16   STX $2116         ; Set the VRAM word address to $6000.
80:8325   8  16   LDY #$0400        ; Use the shorter length for the last region.
80:8328   8  16   STY $4305         ; Set the DMA byte count to $0400.
80:832B   8  16   LDA #$01
80:832D   8  16   STA $420B         ; Start channel zero.
```

### 80:8330

Merge a completed fill pass with the empty-mask path.

```asm
; Source    M   X   Instruction       Interpretation
80:8330   8  16   SEP #$30          ; Restore 8-bit indices. Four shifts leave the original high nibble in the low nibble of $A2.
```

### 80:8332

Check the $0500 descriptor queue and prepare channel zero for incrementing source addresses.

```asm
; Source    M   X   Instruction       Interpretation
80:8332   8   8   LDA $A3           ; The queue end is a byte displacement, not a record count.
80:8334   8   8   BEQ $80:8378      ; An empty queue leaves $1F25 untouched and moves on to the inline queue.
80:8336   8   8   LDA #$18
80:8338   8   8   STA $4301         ; Select the low VRAM data port as B-bus base.
80:833B   8   8   LDA #$01
80:833D   8   8   STA $4300         ; Use mode one to alternate the low and high VRAM data ports.
80:8340   8   8   LDX #$00          ; Start at descriptor byte zero.
```

### 80:8342

Read one eight-byte descriptor and stop on exact equality with its end offset.

```asm
; Source    M   X   Instruction       Interpretation
80:8342   8   8   LDA $0500,X
80:8345   8   8   STA $2115         ; Copy VMAIN from the first byte.
80:8348   8   8   REP #$21          ; Widen A for three consecutive little-endian words and clear carry for the cursor addition.
80:834A  16   8   LDA $0501,X
80:834D  16   8   STA $2116         ; Set VMADD from descriptor +1.
80:8350  16   8   LDA $0503,X
80:8353  16   8   STA $4305         ; Set the DMA byte count from +3.
80:8356  16   8   LDA $0505,X
80:8359  16   8   STA $4302         ; Set source address within the bank from +5.
80:835C  16   8   SEP #$20          ; Return to 8-bit A before reading the bank byte.
80:835E   8   8   LDA $0507,X
80:8361   8   8   STA $4304         ; Set source bank from +7.
80:8364   8   8   LDA #$01
80:8366   8   8   STA $420B         ; Launch channel zero after writing all descriptor fields.
80:8369   8   8   TXA
80:836A   8   8   ADC #$08          ; Advance X by eight in byte arithmetic. The intervening operations preserve the cleared carry.
80:836C   8   8   BCS $80:836C      ; Carry branches back to this instruction. An ordinary queue must reach its end before byte wrap.
80:836E   8   8   TAX
80:836F   8   8   CPX $A3           ; Compare the next byte offset against the published end.
80:8371   8   8   BNE $80:8342      ; Only exact equality completes the list.
80:8373   8   8   STZ $A3           ; Clear the descriptor end offset.
80:8375   8   8   STZ $1F25         ; Clear the companion byte only after the nonempty queue drains.
```

### 80:8378

The second queue uses four-byte headers and inline data at $0600.

```asm
; Source    M   X   Instruction       Interpretation
80:8378   8   8   LDA $A4
80:837A   8   8   BEQ $80:83C5      ; No local payload pending. Proceed directly to the bank-$7E queue.
80:837C   8   8   LDA #$01
80:837E   8   8   STA $4300         ; Use channel zero in incrementing mode one.
80:8381   8   8   LDA #$18
80:8383   8   8   STA $4301         ; The B-bus base is $18 again.
80:8386   8   8   CLC               ; Start with carry clear for the first variable-size record.
80:8387   8   8   LDX #$00          ; Start at byte offset zero.
```

### 80:8389

Consume a page-local inline packet in byte mode. Continuing CPX leaves carry clear for a properly ordered end.

```asm
; Source    M   X   Instruction       Interpretation
80:8389   8   8   LDA $0600,X
80:838C   8   8   STA $2115         ; Apply the header control byte to VMAIN.
80:838F   8   8   LDA $0601,X
80:8392   8   8   STA $2116         ; Write the low VRAM word-address byte.
80:8395   8   8   LDA $0602,X
80:8398   8   8   STA $2117         ; Write the high VRAM word-address byte.
80:839B   8   8   LDA $0603,X
80:839E   8   8   STA $4305         ; Set the low byte of the payload length.
80:83A1   8   8   STZ $4306         ; Zero-extend the length into DAS0.
80:83A4   8   8   INX               ; Advance X four times past the header.
80:83A5   8   8   INX
80:83A6   8   8   INX
80:83A7   8   8   INX
80:83A8   8   8   STX $4302         ; Use the resulting payload offset as the low source byte.
80:83AB   8   8   LDA #$06
80:83AD   8   8   STA $4303         ; Fix the high source byte at $06.
80:83B0   8   8   STZ $4304         ; Source bank zero aliases low WRAM here.
80:83B3   8   8   LDA #$01
80:83B5   8   8   STA $420B         ; Start the inline transfer on channel zero.
80:83B8   8   8   TXA
80:83B9   8   8   ADC $05FF,X       ; Read the count one byte before the payload and add it to the payload offset.
80:83BC   8   8   BCS $80:83BC      ; A carry on that sum branches to itself. Valid packets stay within the byte cursor.
80:83BE   8   8   TAX
80:83BF   8   8   CPX $A4           ; Compare the next packet offset to the byte end. X below the end gives carry clear for another iteration.
80:83C1   8   8   BNE $80:8389      ; Continue unless the next offset equals the end.
80:83C3   8   8   STZ $A4           ; Clear the page-local queue end.
```

### 80:83C5

Continue to the larger WRAM queue even when the first three requests were empty.

```asm
; Source    M   X   Instruction       Interpretation
80:83C5   8   8   JMP $BA09         ; Tail jump in bank $80. The RTS at $80:BA68 returns through the original JSR.
```

### 80:83FC

NMI offsets $00 and $02 join this gate in byte mode. NMI entry sets D to zero, DB to $80 and clears decimal mode.

```asm
; Source    M   X   Instruction       Interpretation
80:83FC   8   8   LDA $0B9D         ; Read the scheduler pending byte.
80:83FF   8   8   ORA $0BA0         ; Include the separate IRQ-side pending byte.
80:8402   8   8   BNE $80:8421      ; Either pending byte skips both transfer calls. The branch lands at the brightness update.
80:8404   8   8   JSR $81E3         ; Transfer object data, service the optional palette copy and prepare display state first.
80:8407   8   8   JSR $82C8         ; Drain VRAM requests before the caller applies the HDMA mask.
```

### 80:8458

Offset $04 bypasses the pending-byte test and invokes both services with the same widths.

```asm
; Source    M   X   Instruction       Interpretation
80:8458   8   8   JSR $81E3         ; Run the display setup even when normal processing would skip it.
80:845B   8   8   JSR $82C8         ; Call the same VRAM service. This path continues into its own display setup.
```

### 80:BA09

Save the caller flags and select a 16-bit cursor for the third queue.

```asm
; Source    M   X   Instruction       Interpretation
80:BA09   8   8   PHP               ; Preserve the byte widths inherited from $80:83C5.
80:BA0A   8   8   SEP #$20
80:BA0C   8   8   REP #$10          ; Widen the index registers, leaving A at eight bits.
80:BA0E   8  16   LDX $A5           ; Read the full little-endian queue end from $A5 and $A6.
80:BA10   8  16   BEQ $80:BA67      ; An empty queue jumps straight to status restoration.
80:BA12   8  16   LDA #$01
80:BA14   8  16   STA $4300         ; Configure mode one for channel zero.
80:BA17   8  16   LDA #$18
80:BA19   8  16   STA $4301         ; Set B-bus base $18 for alternating VRAM data writes.
80:BA1C   8  16   CLC
80:BA1D   8  16   LDX #$0000        ; Initialize the 16-bit record offset to zero.
```

### 80:BA20

Walk inline records in bank $7E. The first iteration enters with byte A and later iterations with word A. SEP normalizes both before the first field read.

```asm
; Source    M   X   Instruction       Interpretation
80:BA20   8  16   SEP #$20          ; Use a byte for VMAIN, preserving the 16-bit index registers.
80:BA22   8  16   LDA $7EF000,X     ; A long indexed load selects $7E:F000 independently of DB.
80:BA26   8  16   STA $2115         ; Install the packet-specific VRAM addressing mode.
80:BA29   8  16   REP #$20          ; Use word A for the destination, count and source offset.
80:BA2B  16  16   LDA $7EF001,X
80:BA2F  16  16   STA $2116         ; Set the VRAM word address from header bytes one and two.
80:BA32  16  16   LDA $7EF003,X     ; Read a word beginning at the length byte.
80:BA36  16  16   AND #$00FF        ; Keep only the low byte so the first data byte cannot affect the transfer count.
80:BA39  16  16   STA $4305         ; Write the zero-extended count to DAS0.
80:BA3C  16  16   PHA               ; Save the 16-bit count across the transfer.
80:BA3D  16  16   INX               ; Advance X four times to the first data byte.
80:BA3E  16  16   INX
80:BA3F  16  16   INX
80:BA40  16  16   INX
80:BA41  16  16   TXA
80:BA42  16  16   CLC               ; Clear carry for the source-address calculation.
80:BA43  16  16   ADC #$F000        ; Add $F000 to the payload offset. For an in-range packet the sum leaves carry clear.
80:BA46  16  16   STA $4302         ; Write the low two bytes of the source address.
80:BA49  16  16   SEP #$20
80:BA4B   8  16   LDA #$7E
80:BA4D   8  16   STA $4304         ; Select WRAM bank $7E explicitly.
80:BA50   8  16   LDA #$01
80:BA52   8  16   STA $420B         ; Start channel zero with the inline data as source.
80:BA55   8  16   REP #$20          ; Return to word A before computing the next offset.
80:BA57  16  16   TXA
80:BA58  16  16   ADC $01,S         ; Add the saved count at stack offset one to the payload offset. Carry still comes from the source-address sum.
80:BA5A  16  16   PLX               ; Pop the count into 16-bit X to balance the stack. A keeps the calculated next offset.
80:BA5B  16  16   CMP #$0800        ; Compare the next offset with the exclusive $0800 limit.
80:BA5E  16  16   BCS $80:BA5E      ; Carry set loops here. A successful queue must finish below $0800.
80:BA60  16  16   TAX               ; Install the next 16-bit header offset.
80:BA61  16  16   CPX $A5           ; Compare against the published end word.
80:BA63  16  16   BNE $80:BA20      ; Continue until exact equality.
80:BA65  16  16   STZ $A5           ; Clear both bytes of the end offset after the final packet.
```

### 80:BA67

Common exit receives byte A for an empty queue and word A after a drain. PLP has the same length in either mode.

```asm
; Source    M   X   Instruction       Interpretation
80:BA67  16  16   PLP               ; Restore the original status saved at $80:BA09.
```

### 80:BA68

Return in the original byte widths.

```asm
; Source    M   X   Instruction       Interpretation
80:BA68   8   8   RTS               ; Return directly to $80:840A or $80:845E using the original short call frame.
```

## Sources

- `docs/parity/native-code/x1/x1-interrupts.md`
- `docs/parity/native-code/x1/x1-capsule.md`
- `docs/parity/x1-capsule-dialogue-source.json`
- `docs/parity/x1-capsule-acquisition.md`
- `XSharp/Engine/Players/X1CapsuleDialogueWindowControl.cs`
- `XSharp.Tests/X1CapsuleDialogueWindowTests.cs`
- `docs/parity/native-code/x1/x1-map-animation.md`

## Open questions

- Static CPU-side analysis only. No emulator measurements of NMI duration, visible display timing, VRAM contents after overlapping writes or remaining transfer budget were made.
- The XSharp window controller and its test expose RequestTextMapClear. That high-level request alone does not establish the order or exact update of the three native queues, or delivery when the normal display gate is closed.
- The producer policy for the high nibble of $A2, the units accumulated in $1F25 and any tighter producer limits on the queue sizes are outside this consumer trace. The cursor bounds describe successful walks with well-formed records.
