# X3 — NMI channel 0 VRAM fills and three transfer queues

The X3 NMI executes the ROM image at $08:819D as $7E:219D. Relative branches keep their displacement, while the short JSR and JMP operands refer to bank $7E. With D = $0000, DBR = $06, decimal mode clear and M/X both 8 after the preceding display helper, it consumes six fixed-source fill flags and three queues in order. $A4 counts bytes of external-source descriptors. $A5 and the word at $A6 count header and payload bytes together in two distinct inline buffers. A faithful transfer trace must use the original byte offsets and compare for equality after each entry. The long queue clears both bytes of its end offset before restoring the status register. The foreground producer at $00:BB70 appends two eight-byte records to $7E:F000, with four payload bytes apiece. Its $0010 increase to the $A6 end offset accounts for both headers and both payloads.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| NMI direct page | $A3 | 1 | Six destructive low-to-high flag tests for fixed-source fills. After one pass the byte equals its entry value shifted right six places. No mask clears the two high bits before shifting. | `08:819D`, `08:81BF`, `08:81D1`, `08:81E3`, `08:81F5`, `08:820A`, `08:821F` |
| Work RAM | $7E:2622 | 1 | Fixed A-bus source byte shared by all six fill commands. Reset initializes this location from the low byte of the final copied word at $08:8622. | `08:81B1`, `08:81B7`, `08:81BC` |
| Channel 0 DMA | $4300..$4301 | 2 | DMAP and BBAD. The fill phase stores $1809 in little-endian order. The three queued phases use $01 and $18 separately. | `08:81B1`, `08:823F`, `08:8244`, `08:8285`, `08:828A`, `08:8459`, `08:845E` |
| NMI direct page | $A4 | 1 | Unsigned external descriptor end offset in bytes. Successful nonempty drains end on multiples of eight from $08 to $F8. Zero bypasses both cleanup stores. | `08:8239`, `08:8271`, `08:8273`, `08:8276`, `08:827A` |
| Low WRAM descriptor at $0500 + X | +$00 | 1 | VMAIN written as a byte for every eight-byte record. | `08:8249`, `08:824C` |
| Low WRAM descriptor at $0500 + X | +$01 | 2 | Little-endian VRAM word address copied to $2116 and $2117. | `08:8251`, `08:8254` |
| Low WRAM descriptor at $0500 + X | +$03 | 2 | Little-endian byte count passed unchanged to DAS0. | `08:8257`, `08:825A` |
| Low WRAM descriptor at $0500 + X | +$05 | 3 | A-bus source pointer assembled from a 16-bit low word and a separately loaded bank byte. | `08:825D`, `08:8260`, `08:8265`, `08:8268` |
| Low WRAM | $1F38 | 1 | Companion byte cleared after successful processing of a nonempty $0500 queue. Its producer-side meaning is outside this consumer. | `08:823B`, `08:827C` |
| NMI direct page | $A5 | 1 | Unsigned byte end offset for the small inline records at $0600. Zero bypasses the reader. | `08:827F`, `08:82C6`, `08:82CA` |
| NMI direct page | $A6 | 2 | Little-endian end offset at $A6..$A7 for the $7E:F000 queue. The consumer compares a 16-bit cursor, requires the next offset below $0800 and clears the entire word on success. | `08:8453`, `08:84A0`, `08:84A6`, `08:84AA` |
| Inline record at $0600 + X or $7E:F000 + X | +$00 | 1 | VMAIN byte. The short reader uses DBR and the long reader specifies bank $7E in its operand. | `08:8290`, `08:8293`, `08:8467`, `08:846B` |
| Inline record at $0600 + X or $7E:F000 + X | +$01 | 2 | VRAM word address. Stored as separate bytes in the small queue reader and a word in the large queue reader. | `08:8296`, `08:829C`, `08:8470`, `08:8474` |
| Inline record at $0600 + X or $7E:F000 + X | +$03 | 1 | Payload byte count. The transfer source starts at header +4, and the next header follows that many payload bytes for a well-formed record. No per-entry zero check is present. | `08:82A2`, `08:82A8`, `08:82C0`, `08:8477`, `08:847B`, `08:8481`, `08:849D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:830F` | `9D 21` | `7E` | `7E:219D` | `08:830E` | Program-bank JSR operand at runtime $7E:230F on the guarded path. The operand is a WRAM address, not a ROM offset. |
| `08:8343` | `9D 21` | `7E` | `7E:219D` | `08:8342` | Program-bank JSR operand at runtime $7E:2343 on the alternate path. |
| `08:81A2` | `36 22` | `7E` | `7E:2236` | `08:81A1` | Skip all fills and reach the same pre-queue call with both registers still in byte mode. |
| `08:8237` | `D6 25` | `7E` | `7E:25D6` | `08:8236` | Program-bank call into the probe stored at $08:85D6. Both conditional paths return immediately. |
| `08:82CD` | `4E 24` | `7E` | `7E:244E` | `08:82CC` | Program-bank jump to the reader stored at $08:844E. Its RTS returns directly to the NMI display caller. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:8303

Identify the guarded call in display modes zero and two.

Executed from `7E:2303` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8303  7E:2303   8   8   LDA $09CE         ; D = 0 and DBR = $06 were set at $08:800A and $08:8010. NMI cleared decimal mode at $08:8000.
08:8306  7E:2306   8   8   ORA $09D0
08:8309  7E:2309   8   8   BNE $08:832B      ; Nonzero $09CE OR $09D0 bypasses both calls.
08:830B  7E:230B   8   8   JSR $2043         ; The preceding display helper restores byte widths at $08:8156 and returns at $08:819C.
08:830E  7E:230E   8   8   JSR $219D         ; JSR executes from $7E:230E and calls $7E:219D. Code bytes are stored at $08:819D.
```

### 08:833F

Identify the alternate display call.

Executed from `7E:233F` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:833F  7E:233F   8   8   JSR $2043         ; Display offset four enters the same setup without testing the two inhibit bytes here.
08:8342  7E:2342   8   8   JSR $219D         ; This second caller also reaches the VRAM service with M and X both 8.
```

### 08:819D

Skip the fill setup entirely when $A3 is zero.

Executed from `7E:219D` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:819D  7E:219D   8   8   LDA $A3           ; Read the full byte before shifting any bits out.
08:819F  7E:219F   8   8   BNE $08:81A4      ; Any nonzero byte enters setup, even if only bits 6 or 7 are set.
08:81A1  7E:21A1   8   8   JMP $2236         ; Near jump to $7E:2236, which corresponds to ROM $08:8236.
```

### 08:81A4

Set fixed-source channel 0 DMA with 16-bit indexes and byte A.

Executed from `7E:21A4` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:81A4  7E:21A4   8   8   REP #$10          ; Widen X and Y for paired register stores, leaving A at eight bits.
08:81A6  7E:21A6   8  16   LDA #$80
08:81A8  7E:21A8   8  16   STA $2115         ; VMAIN = $80 advances one VRAM word after the high port.
08:81AB  7E:21AB   8  16   LDY #$1000        ; The first three requests use $1000 bytes each.
08:81AE  7E:21AE   8  16   LDX #$1809
08:81B1  7E:21B1   8  16   STX $4300         ; Write DMAP0 = $09 and BBAD0 = $18 together. The source is fixed while writes alternate between $2118 and $2119.
08:81B4  7E:21B4   8  16   LDX #$2622
08:81B7  7E:21B7   8  16   STX $4302         ; The source low word is $2622, copied during reset as the last even offset $0622 of the interrupt image.
08:81BA  7E:21BA   8  16   LDA #$7E
08:81BC  7E:21BC   8  16   STA $4304         ; A1B0 = $7E completes the source address $7E:2622. The corresponding ROM byte at $08:8622 is zero.
```

### 08:81BF

Consume original bit 0 for the fill at VRAM word $5000.

Executed from `7E:21BF` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:81BF  7E:21BF   8  16   LSR $A3           ; Shift original bit 0 of $A3 into carry.
08:81C1  7E:21C1   8  16   BCC $08:81D1      ; Carry clear skips only this transfer.
08:81C3  7E:21C3   8  16   LDX #$5000
08:81C6  7E:21C6   8  16   STX $2116         ; Set the VRAM word address to $5000.
08:81C9  7E:21C9   8  16   STY $4305         ; Load the channel count with $1000 bytes.
08:81CC  7E:21CC   8  16   LDA #$01
08:81CE  7E:21CE   8  16   STA $420B         ; Start only channel 0.
```

### 08:81D1

Consume original bit 1 for the fill at VRAM word $5800.

Executed from `7E:21D1` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:81D1  7E:21D1   8  16   LSR $A3           ; Shift original bit 1 of $A3 into carry.
08:81D3  7E:21D3   8  16   BCC $08:81E3      ; Carry clear skips only this transfer.
08:81D5  7E:21D5   8  16   LDX #$5800
08:81D8  7E:21D8   8  16   STX $2116         ; Set the VRAM word address to $5800.
08:81DB  7E:21DB   8  16   STY $4305         ; Load the channel count with $1000 bytes.
08:81DE  7E:21DE   8  16   LDA #$01
08:81E0  7E:21E0   8  16   STA $420B         ; Start only channel 0.
```

### 08:81E3

Consume original bit 2 for the fill at VRAM word $0800.

Executed from `7E:21E3` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:81E3  7E:21E3   8  16   LSR $A3           ; Shift original bit 2 of $A3 into carry.
08:81E5  7E:21E5   8  16   BCC $08:81F5      ; Carry clear skips only this transfer.
08:81E7  7E:21E7   8  16   LDX #$0800
08:81EA  7E:21EA   8  16   STX $2116         ; Set the VRAM word address to $0800.
08:81ED  7E:21ED   8  16   STY $4305         ; Load the channel count with $1000 bytes.
08:81F0  7E:21F0   8  16   LDA #$01
08:81F2  7E:21F2   8  16   STA $420B         ; Start only channel 0.
```

### 08:81F5

Consume original bit 3 for the fill at VRAM word $6000.

Executed from `7E:21F5` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:81F5  7E:21F5   8  16   LSR $A3           ; Shift original bit 3 of $A3 into carry.
08:81F7  7E:21F7   8  16   BCC $08:820A      ; Carry clear skips only this transfer.
08:81F9  7E:21F9   8  16   LDX #$6000
08:81FC  7E:21FC   8  16   STX $2116         ; Set the VRAM word address to $6000.
08:81FF  7E:21FF   8  16   LDY #$0400
08:8202  7E:2202   8  16   STY $4305         ; Load the channel count with $0400 bytes.
08:8205  7E:2205   8  16   LDA #$01
08:8207  7E:2207   8  16   STA $420B         ; Start only channel 0.
```

### 08:820A

Consume original bit 4 for the fill at VRAM word $5A60.

Executed from `7E:220A` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:820A  7E:220A   8  16   LSR $A3           ; Shift original bit 4 of $A3 into carry.
08:820C  7E:220C   8  16   BCC $08:821F      ; Carry clear skips only this transfer.
08:820E  7E:220E   8  16   LDX #$5A60
08:8211  7E:2211   8  16   STX $2116         ; Set the VRAM word address to $5A60.
08:8214  7E:2214   8  16   LDY #$0300
08:8217  7E:2217   8  16   STY $4305         ; Load the channel count with $0300 bytes.
08:821A  7E:221A   8  16   LDA #$01
08:821C  7E:221C   8  16   STA $420B         ; Start only channel 0.
```

### 08:821F

Consume original bit 5 for the fill at VRAM word $5E60.

Executed from `7E:221F` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:821F  7E:221F   8  16   LSR $A3           ; Shift original bit 5 of $A3 into carry. The original bits 6 and 7 survive at positions 0 and 1.
08:8221  7E:2221   8  16   BCC $08:8234      ; Carry clear skips only this transfer.
08:8223  7E:2223   8  16   LDX #$5E60
08:8226  7E:2226   8  16   STX $2116         ; Set the VRAM word address to $5E60.
08:8229  7E:2229   8  16   LDY #$0300
08:822C  7E:222C   8  16   STY $4305         ; Load the channel count with $0300 bytes.
08:822F  7E:222F   8  16   LDA #$01
08:8231  7E:2231   8  16   STA $420B         ; Start only channel 0.
```

### 08:8234

Exit the fill sequence.

Executed from `7E:2234` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8234  7E:2234   8  16   SEP #$30          ; Restore byte X and Y before joining the zero-mask route.
```

### 08:8236

Select the eight-byte external-source descriptor queue.

Executed from `7E:2236` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8236  7E:2236   8   8   JSR $25D6         ; Invoke the short probe at $7E:25D6 even when the fill mask was zero.
08:8239  7E:2239   8   8   LDA $A4           ; This load replaces the result and Z flag from the probe.
08:823B  7E:223B   8   8   BEQ $08:827F      ; Zero skips this queue and its completion stores.
08:823D  7E:223D   8   8   LDA #$18
08:823F  7E:223F   8   8   STA $4301         ; Select the low VRAM data port as the first B-bus register.
08:8242  7E:2242   8   8   LDA #$01
08:8244  7E:2244   8   8   STA $4300         ; Mode one alternates ports with an incrementing source.
08:8247  7E:2247   8   8   LDX #$00          ; X is a byte offset into $0500 and starts at zero.
```

### 08:85D6

Check the apparent pre-queue gate.

Executed from `7E:25D6` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:85D6  7E:25D6   8   8   LDA $1F66         ; Read the byte at $1F66.
08:85D9  7E:25D9   8   8   BEQ $08:85DB      ; The displacement is zero. Both outcomes reach the same RTS.
08:85DB  7E:25DB   8   8   RTS               ; No work is skipped in the caller as a result of this test.
```

### 08:8249

Drain the external-source descriptors and advance by eight bytes.

Executed from `7E:2249` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8249  7E:2249   8   8   LDA $0500,X
08:824C  7E:224C   8   8   STA $2115         ; Copy descriptor byte 0 to VMAIN.
08:824F  7E:224F   8   8   REP #$21          ; Clear carry and select 16-bit A while X remains eight bits.
08:8251  7E:2251  16   8   LDA $0501,X
08:8254  7E:2254  16   8   STA $2116         ; Bytes 1 and 2 give the VRAM word address.
08:8257  7E:2257  16   8   LDA $0503,X
08:825A  7E:225A  16   8   STA $4305         ; Bytes 3 and 4 are the transfer length in bytes.
08:825D  7E:225D  16   8   LDA $0505,X
08:8260  7E:2260  16   8   STA $4302         ; Bytes 5 and 6 give the source low word.
08:8263  7E:2263  16   8   SEP #$20
08:8265  7E:2265   8   8   LDA $0507,X
08:8268  7E:2268   8   8   STA $4304         ; Byte 7 gives the source bank after narrowing A.
08:826B  7E:226B   8   8   LDA #$01
08:826D  7E:226D   8   8   STA $420B         ; Start channel 0 once for this descriptor.
08:8270  7E:2270   8   8   TXA
08:8271  7E:2271   8   8   ADC #$08          ; Carry is clear from REP #$21. Advance the byte offset by eight.
08:8273  7E:2273   8   8   BCS $08:8273      ; A carry branches to the same BCS. The branch does not change carry.
08:8275  7E:2275   8   8   TAX
08:8276  7E:2276   8   8   CPX $A4
08:8278  7E:2278   8   8   BNE $08:8249      ; Continue until X equals the end offset. The next REP #$21 clears carry again.
08:827A  7E:227A   8   8   STZ $A4           ; Clear the end byte only after the equality test succeeds.
08:827C  7E:227C   8   8   STZ $1F38         ; Clear the companion byte at $1F38 only when the descriptor queue was nonempty.
```

### 08:827F

Switch to inline records at $0600.

Executed from `7E:227F` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:827F  7E:227F   8   8   LDA $A5
08:8281  7E:2281   8   8   BEQ $08:82CC      ; A zero byte end offset bypasses this buffer.
08:8283  7E:2283   8   8   LDA #$01
08:8285  7E:2285   8   8   STA $4300         ; Select incrementing mode one on channel 0.
08:8288  7E:2288   8   8   LDA #$18
08:828A  7E:228A   8   8   STA $4301         ; Start the alternating writes at VRAM data port $2118.
08:828D  7E:228D   8   8   CLC               ; Clear carry for the first cursor addition.
08:828E  7E:228E   8   8   LDX #$00          ; The first header begins at offset zero.
```

### 08:8290

Drain the small inline queue using a byte cursor.

Executed from `7E:2290` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8290  7E:2290   8   8   LDA $0600,X
08:8293  7E:2293   8   8   STA $2115         ; Copy header byte 0 to VMAIN.
08:8296  7E:2296   8   8   LDA $0601,X
08:8299  7E:2299   8   8   STA $2116         ; Header byte 1 sets the low VRAM address byte.
08:829C  7E:229C   8   8   LDA $0602,X
08:829F  7E:229F   8   8   STA $2117         ; Header byte 2 sets the high VRAM address byte.
08:82A2  7E:22A2   8   8   LDA $0603,X
08:82A5  7E:22A5   8   8   STA $4305         ; Byte 3 is the payload length.
08:82A8  7E:22A8   8   8   STZ $4306         ; Clear the high byte of the DMA count.
08:82AB  7E:22AB   8   8   INX               ; Advance X four times to point at the inline payload.
08:82AC  7E:22AC   8   8   INX
08:82AD  7E:22AD   8   8   INX
08:82AE  7E:22AE   8   8   INX
08:82AF  7E:22AF   8   8   STX $4302         ; Use that byte offset as A1T0L.
08:82B2  7E:22B2   8   8   LDA #$06
08:82B4  7E:22B4   8   8   STA $4303         ; A1T0H = $06 selects page $0600.
08:82B7  7E:22B7   8   8   STZ $4304         ; A1B0 = $00 selects the low WRAM mirror for the payload.
08:82BA  7E:22BA   8   8   LDA #$01
08:82BC  7E:22BC   8   8   STA $420B         ; Start the transfer before advancing to the next header.
08:82BF  7E:22BF   8   8   TXA
08:82C0  7E:22C0   8   8   ADC $05FF,X       ; Read length back at payload offset minus one. The first C is clear. Later additions inherit C from the preceding CPX.
08:82C3  7E:22C3   8   8   BCS $08:82C3      ; A carry out of the eight-bit ADC holds execution on this branch. The four INX instructions have no carry check.
08:82C5  7E:22C5   8   8   TAX
08:82C6  7E:22C6   8   8   CPX $A5
08:82C8  7E:22C8   8   8   BNE $08:8290      ; Repeat on inequality. A cursor below the end also leaves C clear for the next record.
08:82CA  7E:22CA   8   8   STZ $A5           ; Clear the byte end offset after consuming the last record.
08:82CC  7E:22CC   8   8   JMP $244E         ; Tail jump into the large-buffer reader without adding a new return address.
```

### 08:844E

Prepare the second inline queue at $7E:F000.

Executed from `7E:244E` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:844E  7E:244E   8   8   PHP               ; Save the incoming byte-mode status.
08:844F  7E:244F   8   8   SEP #$20
08:8451  7E:2451   8   8   REP #$10          ; Select 16-bit X and Y with A still eight bits.
08:8453  7E:2453   8  16   LDX $A6           ; Read the 16-bit end offset at $A6..$A7. The foreground producer at $00:BB70 advances this offset by $0010 for two inline records.
08:8455  7E:2455   8  16   BEQ $08:84AC      ; A zero word branches directly to PLP.
08:8457  7E:2457   8  16   LDA #$01
08:8459  7E:2459   8  16   STA $4300         ; Program channel 0 for alternating ports.
08:845C  7E:245C   8  16   LDA #$18
08:845E  7E:245E   8  16   STA $4301         ; Set the starting B-bus port to $18.
08:8461  7E:2461   8  16   CLC
08:8462  7E:2462   8  16   LDX #$0000        ; Start the 16-bit cursor at zero.
```

### 08:8465

Consume one variable-length record per iteration in bank $7E.

Executed from `7E:2465` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8465  7E:2465   8  16   SEP #$20          ; Force byte A on every pass, including the first.
08:8467  7E:2467   8  16   LDA $7EF000,X
08:846B  7E:246B   8  16   STA $2115         ; Set VMAIN from record offset zero.
08:846E  7E:246E   8  16   REP #$20
08:8470  7E:2470  16  16   LDA $7EF001,X
08:8474  7E:2474  16  16   STA $2116         ; Write the following VRAM destination word.
08:8477  7E:2477  16  16   LDA $7EF003,X     ; The word read at +3 overlaps the first payload byte.
08:847B  7E:247B  16  16   AND #$00FF        ; Mask away that high byte to recover the unsigned byte count.
08:847E  7E:247E  16  16   STA $4305         ; Store the zero-extended count in DAS0.
08:8481  7E:2481  16  16   PHA               ; Keep that word on the stack for the cursor calculation.
08:8482  7E:2482  16  16   INX               ; Advance X over the four-byte header.
08:8483  7E:2483  16  16   INX
08:8484  7E:2484  16  16   INX
08:8485  7E:2485  16  16   INX
08:8486  7E:2486  16  16   TXA
08:8487  7E:2487  16  16   CLC
08:8488  7E:2488  16  16   ADC #$F000        ; Compute the source low word as $F000 plus the payload offset. This leaves C clear for an in-range header.
08:848B  7E:248B  16  16   STA $4302         ; Program the source address low word.
08:848E  7E:248E  16  16   SEP #$20
08:8490  7E:2490   8  16   LDA #$7E
08:8492  7E:2492   8  16   STA $4304         ; Set source bank $7E.
08:8495  7E:2495   8  16   LDA #$01
08:8497  7E:2497   8  16   STA $420B         ; Start channel 0. The intervening width changes, loads and stores preserve carry.
08:849A  7E:249A   8  16   REP #$20
08:849C  7E:249C  16  16   TXA
08:849D  7E:249D  16  16   ADC $01,S         ; Add the saved count to the payload offset using the carry from the source address addition.
08:849F  7E:249F  16  16   PLX               ; Discard the count into X. A still holds the next offset.
08:84A0  7E:24A0  16  16   CMP #$0800        ; Test the next offset against $0800 after DMA.
08:84A3  7E:24A3  16  16   BCS $08:84A3      ; Unsigned offsets at or above $0800 stay on the same BCS.
08:84A5  7E:24A5  16  16   TAX
08:84A6  7E:24A6  16  16   CPX $A6
08:84A8  7E:24A8  16  16   BNE $08:8465      ; Compare the full cursor with the end word. Only equality exits the loop.
08:84AA  7E:24AA  16  16   STZ $A6           ; A is still 16-bit after REP #$20 at $08:849A, so STZ clears both $A6 and $A7.
08:84AC  7E:24AC  16  16   PLP               ; Restore caller status on both the empty and drained paths.
```

### 08:84AD

Return with the saved byte widths.

Executed from `7E:24AD` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:84AD  7E:24AD   8   8   RTS               ; The PHP at $08:844E saved M8 and X8 on the traced NMI route. This RTS uses the return address of the original $219D call.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-interrupts.md`
- `EnemyExtractor/Cpu65816.cs`

## Open questions

- Static analysis of the supplied X3 image. No live NMI, DMA timing, PPU output or XSharp transfer trace was compared. The actual values of the queued data are outside this review.
- The reset copy provides a zero byte at $7E:2622. The service uses its current value. No invariant against later WRAM writes is assumed.
- The consumer checks end offsets only after transfers. The analysis identifies its equality tests and arithmetic branches without assuming all producers maintain the bounds or submit nonzero lengths.
