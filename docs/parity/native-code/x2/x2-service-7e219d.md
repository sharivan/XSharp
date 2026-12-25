# X2 — NMI fixed fills and three VRAM transfer queues

X2 copies ROM $08:8000..85DD to $7E:2000..25DD at reset. This listing uses ROM addresses. Subtract $6000 from bank $08 offsets and use bank $7E for execution, including relative branches. The NMI calls $7E:219D after the OAM and register pass. It consumes six low bits of $A3 as fixed-source DMA requests, then drains the $0500 descriptor queue, the $0600 inline queue and the larger $7E:F000 inline queue in order. Their ends at $A4, $A5 and $A6 are offsets in bytes, with different widths and bounds. Only a completed nonempty descriptor queue clears $1F38 here. The $00:8669 producer shows how a word count becomes a byte length in the short inline format. The four paths reuse channel 0 and the VRAM data port pair.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| NMI direct page with D=$0000 | +$A3 | 1 | Pending fixed fills. Bits 0 to 5 select VRAM word addresses $5000, $5800, $0800, $6000, $5A60 and $5E60, with byte counts $1000, $1000, $1000, $0400, $0300 and $0300 respectively. Each selection consumes a bit even if clear. | `00:86D2`, `08:819D`, `08:81BF`, `08:81D1`, `08:81E3`, `08:81F5`, `08:820A`, `08:821F` |
| NMI direct page with D=$0000 | +$A4 | 1 | Exclusive byte end for $0500. Zero is empty. The eight-byte stride and the carry guard allow at most 31 complete entries in a normally terminating list. | `08:8239`, `08:8271`, `08:8273`, `08:8276`, `08:827A` |
| NMI direct page with D=$0000 | +$A5 | 1 | Exclusive byte end for the short inline queue at $0600. Header and payload both count toward the end. Zero bypasses this queue. | `00:867B`, `00:86CA`, `08:827F`, `08:82C6`, `08:82CA` |
| NMI direct page with D=$0000 | +$A6 | 2 | Little-endian exclusive offset for the $7E:F000 queue. Zero denotes empty. A completing nonempty pass requires every next cursor, including the last, below $0800. | `08:840D`, `08:845A`, `08:845D`, `08:8460`, `08:8464` |
| WRAM | $1F38 | 1 | A zero store follows successful completion of the nonempty $0500 list. This routine skips the store when $A4 is zero. | `08:823B`, `08:827C` |
| WRAM | $1F66 | 1 | Probe byte read before the $0500 check. Both outcomes have the same return address in this revision. | `08:8590`, `08:8593` |
| WRAM | $7E:25DC | 1 | Repeated source byte for each fill. Reset writes the aligned ROM word beginning at $08:85DC here, which seeds this byte to zero. | `00:802B`, `00:802E`, `08:81B4`, `08:81B7`, `08:81BC` |
| Low WRAM $0500 + cursor | +$00 | 1 | VMAIN control copied directly to $2115. | `08:8249`, `08:824C` |
| Low WRAM $0500 + cursor | +$01 | 2 | Little-endian VRAM word address sent to VMADD. | `08:8251`, `08:8254` |
| Low WRAM $0500 + cursor | +$03 | 2 | Unsigned channel 0 byte count, copied as a full word. | `08:8257`, `08:825A` |
| Low WRAM $0500 + cursor | +$05 | 3 | Long source pointer split into a 16-bit address and an explicit bank byte. The source need not reside in the descriptor page. | `08:825D`, `08:8260`, `08:8265`, `08:8268` |
| Short inline record at $00:0600 + cursor | +$00 | 1 | VMAIN. The $00:8669 producer supplies $80. | `00:8691`, `08:8290`, `08:8293` |
| Short inline record at $00:0600 + cursor | +$01 | 2 | Low then high VRAM word address, written to consecutive registers. | `00:8697`, `00:869E`, `08:8296`, `08:8299`, `08:829C`, `08:829F` |
| Short inline record at $00:0600 + cursor | +$03 | 1 | Unsigned payload length in bytes, also used for the next cursor. Payload starts at +4 in the same page. The short producer doubles its word count in byte arithmetic. | `00:8686`, `08:82A2`, `08:82A5`, `08:82A8`, `08:82AF`, `08:82C0` |
| Large inline record at $7E:F000 + cursor | +$00 | 1 | VMAIN control at the current 16-bit byte offset. | `08:8421`, `08:8425` |
| Large inline record at $7E:F000 + cursor | +$01 | 2 | Little-endian VRAM word address. | `08:842A`, `08:842E` |
| Large inline record at $7E:F000 + cursor | +$03 | 1 | Unsigned byte count. The word load masks out the following payload byte. The same saved count advances the cursor after DMA from $7E:F000 plus cursor plus four. | `08:8431`, `08:8435`, `08:8438`, `08:843B`, `08:8445`, `08:844C`, `08:8457` |
| Builder direct page | +$00 | 1 | Remaining output words for a template run. A zero count in the source ends the template before a run is emitted. | `00:8681`, `00:8683`, `00:86B5`, `00:86C4` |
| Builder direct page | +$01 | 1 | Shared high byte for the current run when the selector sign bit is clear. | `00:868C`, `00:86AF`, `00:86B1` |
| Builder direct page | +$02 | 1 | Full selector. Low seven bits select a two-byte pointer in the caller's DB. Bit 7 requests an equal-length output of zero words. | `00:866B`, `00:866D`, `00:86A4`, `00:86A6` |
| Builder direct page | +$10 | 2 | Little-endian template pointer from DB:$8C6F + 2 * (selector AND $7F). The byte-sized Y cursor advances over a count, high byte, destination word and one low byte per item. | `00:8671`, `00:8674`, `00:8676`, `00:8679`, `00:867F`, `00:868A`, `00:8695`, `00:869C`, `00:86A8` |
| SNES registers via DB=$06 | $2115 | 1 | VMAIN. The fill path sets $80. Each queued record supplies its own value. | `08:81A8`, `08:824C`, `08:8293`, `08:8425` |
| SNES registers via DB=$06 | $2116 | 2 | VRAM word address, installed through one word store or two successive byte stores. | `08:81C6`, `08:8254`, `08:8299`, `08:829F`, `08:842E` |
| SNES registers via DB=$06 | $4300 | 2 | Channel 0 DMAP and BBAD. Low byte $09 selects fixed source and $01 selects incrementing source. Both use mode 1 with destination register offset $18. | `08:81B1`, `08:823F`, `08:8244`, `08:8285`, `08:828A`, `08:8413`, `08:8418` |
| SNES registers via DB=$06 | $4302 | 3 | Channel 0 source as a low word and bank byte. The two inline formats construct this pointer from the cursor instead of loading one from a descriptor. | `08:81B7`, `08:81BC`, `08:8260`, `08:8268`, `08:82AF`, `08:82B4`, `08:82B7`, `08:8445`, `08:844C` |
| SNES registers via DB=$06 | $4305 | 2 | Channel 0 transfer count in bytes. The inline queues supply a zero-extended byte. The descriptor queue supplies a full word. | `08:81C9`, `08:825A`, `08:82A5`, `08:82A8`, `08:8438` |
| SNES registers via DB=$06 | $420B | 1 | MDMAEN receives $01 to execute channel 0 after setup. | `08:81CE`, `08:81E0`, `08:81F2`, `08:8207`, `08:821C`, `08:8231`, `08:826D`, `08:82BC`, `08:8451` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:830F` | `9D 21` | `7E` | `7E:219D` | `08:830E` | Gated call in the relocated program bank. The ROM operand maps to $7E:230F. |
| `08:8343` | `9D 21` | `7E` | `7E:219D` | `08:8342` | Second JSR to the same WRAM helper from the alternate frame selector. |
| `08:81A2` | `36 22` | `7E` | `7E:2236` | `08:81A1` | Bypass fills when the pending mask is zero and enter the shared probe. |
| `08:8237` | `90 25` | `7E` | `7E:2590` | `08:8236` | Short read-only $1F66 probe before the descriptor list. |
| `08:82CD` | `08 24` | `7E` | `7E:2408` | `08:82CC` | Tail jump from the $0600 queue into the $7E:F000 queue worker. |
| `00:86CE` | `DB 86` | `00` | `00:86DB` | `00:86CD` | Local helper called immediately before the pending fill request. |
| `00:86D5` | `5F 81` | `00` | `00:815F` | `00:86D4` | Tail jump after setting the first three request bits. |
| `00:8666` | `69 86` | `00` | `00:8669` | `00:8665` | The long-call wrapper enters the bank-local short inline queue builder. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:801A

Reset copies the interrupt code and the adjacent fixed-source byte into WRAM.

```asm
; Source    M   X   Instruction       Interpretation
00:801A   8   8   LDA #$08          ; Load ROM bank $08 in the reset byte-register context.
00:801C   8   8   PHA
00:801D   8   8   PLB               ; Set DB to the source bank for the indexed read.
00:801E   8   8   REP #$30          ; Switch to 16-bit data and index registers.
00:8020  16  16   LDA #$85DD        ; Use $85DD as the inclusive upper source offset.
00:8023  16  16   SEC
00:8024  16  16   SBC #$8000        ; Subtract the bank-local start $8000 with carry set.
00:8027  16  16   AND #$FFFE        ; Round $05DD down to $05DC for the final aligned word.
00:802A  16  16   TAX
00:802B  16  16   LDA $8000,X       ; The first word read here is at $08:85DC. Its low byte is zero on this revision.
00:802E  16  16   STA $7E2000,X     ; The first write supplies $7E:25DC..25DD. Each following write descends by two bytes.
00:8032  16  16   DEX
00:8033  16  16   DEX
00:8034  16  16   BPL $00:802B      ; Continue through offset zero, copying $05DE bytes in all.
00:8036  16  16   SEP #$30          ; Restore byte widths after completing the copy.
```

### 08:830E

Gated NMI call after the $7E:2043 setup pass.

Executed from `7E:230E` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:830E  7E:230E   8   8   JSR $219D         ; The caller's $09CE OR $09D0 gate passed. The operand is a word in the relocated program bank $7E.
```

### 08:8342

The alternate frame selector calls the same transfer code.

Executed from `7E:2342` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8342  7E:2342   8   8   JSR $219D         ; The $04 selector calls the helper after $7E:2043 without the shared two-byte gate.
```

### 08:819D

At $7E:219D, inspect the fill mask before entering the queue consumers.

Executed from `7E:219D` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:819D  7E:219D   8   8   LDA $A3           ; NMI establishes D=$0000, DB=$06 and binary arithmetic. The preceding setup restores byte widths at $08:8156.
08:819F  7E:219F   8   8   BNE $08:81A4      ; Any nonzero byte enters setup, even if only high bits are set.
08:81A1  7E:21A1   8   8   JMP $2236         ; With an empty mask jump to $7E:2236 without programming the fill.
```

### 08:81A4

Keep A byte-sized and use word X and Y to configure channel 0.

Executed from `7E:21A4` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:81A4  7E:21A4   8   8   REP #$10          ; Word index stores write two consecutive hardware registers.
08:81A6  7E:21A6   8  16   LDA #$80
08:81A8  7E:21A8   8  16   STA $2115         ; VMAIN=$80 increments the VRAM word address after the high byte.
08:81AB  7E:21AB   8  16   LDY #$1000        ; Hold $1000 bytes as the default transfer size for the first three selections.
08:81AE  7E:21AE   8  16   LDX #$1809
08:81B1  7E:21B1   8  16   STX $4300         ; Set DMAP0=$09 for a fixed source in mode 1, with BBAD0=$18 for alternating $2118 and $2119 writes.
08:81B4  7E:21B4   8  16   LDX #$25DC
08:81B7  7E:21B7   8  16   STX $4302         ; Set A1T0 to $25DC, the last aligned word of the boot copy.
08:81BA  7E:21BA   8  16   LDA #$7E
08:81BC  7E:21BC   8  16   STA $4304         ; Bank $7E completes the fixed source address. DMA reads this single byte repeatedly.
```

### 08:81BF

Mask bit 0 requests a $1000-byte fill at VRAM word $5000.

Executed from `7E:21BF` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:81BF  7E:21BF   8  16   LSR $A3           ; Shift the mask in place. Carry receives the lowest remaining request bit.
08:81C1  7E:21C1   8  16   BCC $08:81D1      ; Skip this transfer if original bit 0 is clear.
08:81C3  7E:21C3   8  16   LDX #$5000
08:81C6  7E:21C6   8  16   STX $2116         ; VMADD=$5000 in words.
08:81C9  7E:21C9   8  16   STY $4305         ; Use the common $1000-byte count.
08:81CC  7E:21CC   8  16   LDA #$01
08:81CE  7E:21CE   8  16   STA $420B         ; Run channel 0 only.
```

### 08:81D1

Mask bit 1 requests a $1000-byte fill at VRAM word $5800.

Executed from `7E:21D1` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:81D1  7E:21D1   8  16   LSR $A3           ; Consume original bit 1.
08:81D3  7E:21D3   8  16   BCC $08:81E3      ; Skip the second destination if carry is clear.
08:81D5  7E:21D5   8  16   LDX #$5800
08:81D8  7E:21D8   8  16   STX $2116         ; Set VMADD=$5800.
08:81DB  7E:21DB   8  16   STY $4305         ; Reload the common count even if the first transfer ran.
08:81DE  7E:21DE   8  16   LDA #$01
08:81E0  7E:21E0   8  16   STA $420B         ; Start the second selected fill.
```

### 08:81E3

Mask bit 2 requests a $1000-byte fill at VRAM word $0800.

Executed from `7E:21E3` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:81E3  7E:21E3   8  16   LSR $A3           ; Consume original bit 2.
08:81E5  7E:21E5   8  16   BCC $08:81F5      ; Skip the third destination if carry is clear.
08:81E7  7E:21E7   8  16   LDX #$0800
08:81EA  7E:21EA   8  16   STX $2116         ; Set VMADD=$0800.
08:81ED  7E:21ED   8  16   STY $4305         ; Use $1000 bytes again.
08:81F0  7E:21F0   8  16   LDA #$01
08:81F2  7E:21F2   8  16   STA $420B         ; Start the selected fill.
```

### 08:81F5

Mask bit 3 requests a $0400-byte fill at VRAM word $6000.

Executed from `7E:21F5` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:81F5  7E:21F5   8  16   LSR $A3           ; Consume original bit 3.
08:81F7  7E:21F7   8  16   BCC $08:820A      ; Skip the fourth destination if clear.
08:81F9  7E:21F9   8  16   LDX #$6000
08:81FC  7E:21FC   8  16   STX $2116         ; Set VMADD=$6000.
08:81FF  7E:21FF   8  16   LDY #$0400
08:8202  7E:2202   8  16   STY $4305         ; Reload the shorter $0400-byte count.
08:8205  7E:2205   8  16   LDA #$01
08:8207  7E:2207   8  16   STA $420B         ; Run the selected fill.
```

### 08:820A

Mask bit 4 requests a $0300-byte fill at VRAM word $5A60.

Executed from `7E:220A` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:820A  7E:220A   8  16   LSR $A3           ; Consume original bit 4.
08:820C  7E:220C   8  16   BCC $08:821F      ; Skip the fifth destination if clear.
08:820E  7E:220E   8  16   LDX #$5A60
08:8211  7E:2211   8  16   STX $2116         ; Set VMADD=$5A60.
08:8214  7E:2214   8  16   LDY #$0300
08:8217  7E:2217   8  16   STY $4305         ; Program a $0300-byte transfer independently of earlier bits.
08:821A  7E:221A   8  16   LDA #$01
08:821C  7E:221C   8  16   STA $420B         ; Run the selected fill.
```

### 08:821F

Mask bit 5 requests a $0300-byte fill at VRAM word $5E60.

Executed from `7E:221F` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:821F  7E:221F   8  16   LSR $A3           ; The sixth shift leaves original bits 6 and 7 at positions 0 and 1. There is no final STZ $A3.
08:8221  7E:2221   8  16   BCC $08:8234      ; Skip the last transfer when carry is clear.
08:8223  7E:2223   8  16   LDX #$5E60
08:8226  7E:2226   8  16   STX $2116         ; Set VMADD=$5E60.
08:8229  7E:2229   8  16   LDY #$0300
08:822C  7E:222C   8  16   STY $4305         ; Program $0300 bytes.
08:822F  7E:222F   8  16   LDA #$01
08:8231  7E:2231   8  16   STA $420B         ; Run the final possible fill.
08:8234  7E:2234   8  16   SEP #$30          ; Restore M8/X8 before joining the no-fill path.
```

### 08:8236

Call the short $1F66 probe, then select the fixed-stride descriptor queue.

Executed from `7E:2236` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8236  7E:2236   8   8   JSR $2590         ; JSR $2590 executes in bank $7E. Both probe outcomes simply return.
08:8239  7E:2239   8   8   LDA $A4           ; Read the exclusive end offset of the $0500 queue.
08:823B  7E:223B   8   8   BEQ $08:827F      ; An empty queue bypasses both the DMA and the $1F38 clear.
08:823D  7E:223D   8   8   LDA #$18
08:823F  7E:223F   8   8   STA $4301         ; Set BBAD0 to the VRAM port pair's first register.
08:8242  7E:2242   8   8   LDA #$01
08:8244  7E:2244   8   8   STA $4300         ; Set mode 1 with an incrementing source instead of the preceding fixed source.
08:8247  7E:2247   8   8   LDX #$00          ; Begin with descriptor offset zero.
```

### 08:8590

The $7E:2590 probe has a zero-displacement branch.

Executed from `7E:2590` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8590  7E:2590   8   8   LDA $1F66         ; Read $1F66 without modifying the flag byte in memory.
08:8593  7E:2593   8   8   BEQ $08:8595      ; Both the taken and fall-through PC are $7E:2595.
08:8595  7E:2595   8   8   RTS               ; Return with no conditional work and unchanged register widths.
```

### 08:8249

Drain eight-byte descriptors and publish completion.

Executed from `7E:2249` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8249  7E:2249   8   8   LDA $0500,X
08:824C  7E:224C   8   8   STA $2115         ; Write the record's VMAIN byte.
08:824F  7E:224F   8   8   REP #$21          ; Set M16 and clear carry, keeping X8 for a byte-offset cursor.
08:8251  7E:2251  16   8   LDA $0501,X
08:8254  7E:2254  16   8   STA $2116         ; Write the two-byte VRAM word address.
08:8257  7E:2257  16   8   LDA $0503,X
08:825A  7E:225A  16   8   STA $4305         ; Write the full byte count to DAS0.
08:825D  7E:225D  16   8   LDA $0505,X
08:8260  7E:2260  16   8   STA $4302         ; Write the two-byte source offset to A1T0.
08:8263  7E:2263  16   8   SEP #$20          ; Return to byte A before the bank and trigger stores.
08:8265  7E:2265   8   8   LDA $0507,X
08:8268  7E:2268   8   8   STA $4304         ; Write the descriptor's bank to A1B0.
08:826B  7E:226B   8   8   LDA #$01
08:826D  7E:226D   8   8   STA $420B         ; Trigger channel 0 after all descriptor fields are installed.
08:8270  7E:2270   8   8   TXA
08:8271  7E:2271   8   8   ADC #$08          ; Advance by eight using carry cleared at $08:824F.
08:8273  7E:2273   8   8   BCS $08:8273      ; Carry loops at this branch. A normally completing nonempty end is an exact multiple of eight through $F8.
08:8275  7E:2275   8   8   TAX
08:8276  7E:2276   8   8   CPX $A4           ; Test for exact equality with the published end, not an entry count.
08:8278  7E:2278   8   8   BNE $08:8249      ; Fetch the next descriptor when unequal.
08:827A  7E:227A   8   8   STZ $A4           ; Zero the queue end after the final descriptor.
08:827C  7E:227C   8   8   STZ $1F38         ; Clear $1F38 only on this completion path.
```

### 08:827F

Select the short inline queue in low WRAM.

Executed from `7E:227F` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:827F  7E:227F   8   8   LDA $A5           ; Read the byte end of the inline list at $0600.
08:8281  7E:2281   8   8   BEQ $08:82CC      ; An empty list skips straight to the large queue's tail jump.
08:8283  7E:2283   8   8   LDA #$01
08:8285  7E:2285   8   8   STA $4300         ; Select incrementing-source DMA mode 1.
08:8288  7E:2288   8   8   LDA #$18
08:828A  7E:228A   8   8   STA $4301         ; Select VRAM port $2118 and its partner.
08:828D  7E:228D   8   8   CLC               ; Clear carry for the first inline advance.
08:828E  7E:228E   8   8   LDX #$00          ; Start at offset zero.
```

### 08:8290

Drain short records consisting of a four-byte header and a variable payload.

Executed from `7E:2290` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8290  7E:2290   8   8   LDA $0600,X
08:8293  7E:2293   8   8   STA $2115         ; Use the first header byte as VMAIN.
08:8296  7E:2296   8   8   LDA $0601,X
08:8299  7E:2299   8   8   STA $2116         ; Set the low VRAM word-address byte.
08:829C  7E:229C   8   8   LDA $0602,X
08:829F  7E:229F   8   8   STA $2117         ; Set the high VRAM word-address byte.
08:82A2  7E:22A2   8   8   LDA $0603,X
08:82A5  7E:22A5   8   8   STA $4305         ; Load the one-byte payload length into the low DMA count.
08:82A8  7E:22A8   8   8   STZ $4306         ; Zero the high count byte.
08:82AB  7E:22AB   8   8   INX               ; Four byte-sized increments move X from the header to its payload.
08:82AC  7E:22AC   8   8   INX
08:82AD  7E:22AD   8   8   INX
08:82AE  7E:22AE   8   8   INX
08:82AF  7E:22AF   8   8   STX $4302         ; Use the resulting offset as the source low byte.
08:82B2  7E:22B2   8   8   LDA #$06
08:82B4  7E:22B4   8   8   STA $4303         ; Use $06 as the source high byte, pointing into the $0600 page.
08:82B7  7E:22B7   8   8   STZ $4304         ; Source bank zero aliases low WRAM. This is independent of DB.
08:82BA  7E:22BA   8   8   LDA #$01
08:82BC  7E:22BC   8   8   STA $420B         ; Transfer the inline payload on channel 0.
08:82BF  7E:22BF   8   8   TXA
08:82C0  7E:22C0   8   8   ADC $05FF,X       ; Add the length at payload minus one to the payload offset. A valid continuation has carry clear from the previous CPX or initial CLC.
08:82C3  7E:22C3   8   8   BCS $08:82C3      ; An addition carrying out of the byte cursor branches to itself.
08:82C5  7E:22C5   8   8   TAX
08:82C6  7E:22C6   8   8   CPX $A5           ; Compare the next record offset with the exclusive end.
08:82C8  7E:22C8   8   8   BNE $08:8290      ; Continue while unequal. Correctly framed entries progress strictly toward the end.
08:82CA  7E:22CA   8   8   STZ $A5           ; Clear $A5 only after reaching the end.
08:82CC  7E:22CC   8   8   JMP $2408         ; Tail-jump to $7E:2408. Its RTS returns directly to the frame caller.
```

### 08:8408

Receive the tail jump and check a word-sized inline queue end.

Executed from `7E:2408` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8408  7E:2408   8   8   PHP               ; Save the incoming byte-mode flags for both exit paths.
08:8409  7E:2409   8   8   SEP #$20          ; Use byte A for the channel configuration.
08:840B  7E:240B   8   8   REP #$10          ; Select 16-bit X and Y for the larger offset range.
08:840D  7E:240D   8  16   LDX $A6           ; Read both $A6 and $A7 as the exclusive byte end.
08:840F  7E:240F   8  16   BEQ $08:8466      ; An empty queue jumps to PLP with M8/X16.
08:8411  7E:2411   8  16   LDA #$01
08:8413  7E:2413   8  16   STA $4300         ; Select mode 1 with an incrementing source.
08:8416  7E:2416   8  16   LDA #$18
08:8418  7E:2418   8  16   STA $4301         ; Set BBAD0 to $18.
08:841B  7E:241B   8  16   CLC
08:841C  7E:241C   8  16   LDX #$0000        ; Start the wide cursor at zero.
```

### 08:841F

Consume the $7E:F000 inline records with a 16-bit cursor and a byte payload length.

Executed from `7E:241F` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:841F  7E:241F   8  16   SEP #$20          ; Force M8 on each visit. Back edges arrive with M16.
08:8421  7E:2421   8  16   LDA $7EF000,X     ; Long indexed loads use WRAM bank $7E explicitly.
08:8425  7E:2425   8  16   STA $2115         ; Program VMAIN from header byte zero.
08:8428  7E:2428   8  16   REP #$20
08:842A  7E:242A  16  16   LDA $7EF001,X
08:842E  7E:242E  16  16   STA $2116         ; Set the VRAM word address from the little-endian header word at +1.
08:8431  7E:2431  16  16   LDA $7EF003,X     ; Read a word beginning at +3. Only the low byte is the count.
08:8435  7E:2435  16  16   AND #$00FF        ; Drop the neighboring payload byte before programming the count.
08:8438  7E:2438  16  16   STA $4305         ; Set the DMA count to the zero-extended length.
08:843B  7E:243B  16  16   PHA               ; Save that word for the later cursor advance.
08:843C  7E:243C  16  16   INX               ; Skip all four header bytes.
08:843D  7E:243D  16  16   INX
08:843E  7E:243E  16  16   INX
08:843F  7E:243F  16  16   INX
08:8440  7E:2440  16  16   TXA
08:8441  7E:2441  16  16   CLC
08:8442  7E:2442  16  16   ADC #$F000        ; Add $F000 to the payload offset with carry clear.
08:8445  7E:2445  16  16   STA $4302         ; Program the source address within bank $7E.
08:8448  7E:2448  16  16   SEP #$20
08:844A  7E:244A   8  16   LDA #$7E
08:844C  7E:244C   8  16   STA $4304         ; Set the source bank to $7E.
08:844F  7E:244F   8  16   LDA #$01
08:8451  7E:2451   8  16   STA $420B         ; Run channel 0 on the inline payload.
08:8454  7E:2454   8  16   REP #$20
08:8456  7E:2456  16  16   TXA
08:8457  7E:2457  16  16   ADC $01,S         ; Add the saved length at S+1 to the payload offset. Valid offsets leave carry clear from the $F000 addition.
08:8459  7E:2459  16  16   PLX               ; Discard the saved length into X before assigning the next cursor.
08:845A  7E:245A  16  16   CMP #$0800        ; The next byte offset must be strictly less than $0800.
08:845D  7E:245D  16  16   BCS $08:845D      ; The branch holds here on equality or greater, even if the end word would match.
08:845F  7E:245F  16  16   TAX               ; Accept the in-range next offset.
08:8460  7E:2460  16  16   CPX $A6           ; Compare the cursor to the published end word.
08:8462  7E:2462  16  16   BNE $08:841F      ; Process another header when unequal.
08:8464  7E:2464  16  16   STZ $A6           ; Clear both $A6 and $A7 after a nonempty queue completes.
```

### 08:8466

Restore caller flags on either exit.

Executed from `7E:2466` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8466  7E:2466  16  16   PLP               ; PLP is width-independent. The displayed widths describe nonempty completion. The empty path arrives with M8/X16.
```

### 08:8467

Return through the original NMI call frame.

Executed from `7E:2467` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8467  7E:2467   8   8   RTS               ; The saved M8/X8 flags are restored before RTS.
```

### 00:86CD

An example producer requests the first three fixed fills together.

```asm
; Source    M   X   Instruction       Interpretation
00:86CD   8   8   JSR $86DB         ; Run the shared slot reset. Its byte-sized loops leave M8/X8 in this context.
00:86D0   8   8   LDA #$07          ; Combine the first three requests in a single mask.
00:86D2   8   8   TSB $A3           ; Merge bits 0..2 into the pending byte without clearing other requests.
00:86D4   8   8   JMP $815F         ; Continue through the existing scheduler entry at $00:815F.
```

### 00:8665

Long-call wrapper for a short inline queue producer.

```asm
; Source    M   X   Instruction       Interpretation
00:8665   8   8   JSR $8669         ; Call the local builder in bank $00. The first SEP in that routine establishes both byte widths.
00:8668   8   8   RTL               ; Return across banks after the builder publishes the cursor.
```

### 00:8669

Select a template through a DB-relative word table and append to the short queue.

```asm
; Source    M   X   Instruction       Interpretation
00:8669   8   8   SEP #$30          ; Force M8/X8. This producer uses the caller's direct page and data bank.
00:866B   8   8   STA $02           ; Retain all selector bits for the later zero-fill test.
00:866D   8   8   AND #$7F          ; Use only the low seven bits for table selection.
00:866F   8   8   ASL A             ; Each pointer occupies two bytes. This masks the selector but does not establish the table's actual populated length.
00:8670   8   8   TAY
00:8671   8   8   LDA $8C6F,Y       ; Low pointer byte at DB:$8C6F + two times the selector.
00:8674   8   8   STA $10           ; Store the low byte in direct-page scratch.
00:8676   8   8   LDA $8C70,Y       ; Read the adjacent high pointer byte.
00:8679   8   8   STA $11           ; Complete the 16-bit address used by ($10),Y in the caller's DB.
00:867B   8   8   LDX $A5           ; Append at the byte cursor already published in $A5.
00:867D   8   8   LDY #$00          ; Start the template byte index at zero.
```

### 00:867F

Convert the source word count and destination into the short inline header.

```asm
; Source    M   X   Instruction       Interpretation
00:867F   8   8   LDA ($10),Y       ; Read the next count from the selected template.
00:8681   8   8   BEQ $00:86CA      ; A zero count terminates the template without emitting a DMA record.
00:8683   8   8   STA $00           ; Remember the number of output words.
00:8685   8   8   ASL A             ; Double the count in byte arithmetic to obtain a byte length.
00:8686   8   8   STA $0603,X       ; Write the length to output header +3.
00:8689   8   8   INY
00:868A   8   8   LDA ($10),Y
00:868C   8   8   STA $01           ; Save the shared high byte used for each emitted word.
00:868E   8   8   INY
00:868F   8   8   LDA #$80
00:8691   8   8   STA $0600,X       ; Write $80 as the VMAIN byte.
00:8694   8   8   INX
00:8695   8   8   LDA ($10),Y
00:8697   8   8   STA $0600,X       ; Copy the low destination byte into header +1.
00:869A   8   8   INY
00:869B   8   8   INX
00:869C   8   8   LDA ($10),Y
00:869E   8   8   STA $0600,X       ; Copy the high destination byte into header +2.
00:86A1   8   8   INY
00:86A2   8   8   INX
00:86A3   8   8   INX               ; Skip over the count already placed at header +3.
00:86A4   8   8   LDA $02
00:86A6   8   8   BMI $00:86BB      ; Selector bit 7 selects a zero-filled output while still consuming the template data.
```

### 00:86A8

Emit one varying low byte and one repeated high byte per source item.

```asm
; Source    M   X   Instruction       Interpretation
00:86A8   8   8   LDA ($10),Y
00:86AA   8   8   STA $0600,X       ; Write the next source byte as the low half of a word.
00:86AD   8   8   INY
00:86AE   8   8   INX
00:86AF   8   8   LDA $01
00:86B1   8   8   STA $0600,X       ; Append the repeated high byte.
00:86B4   8   8   INX
00:86B5   8   8   DEC $00           ; Count output words rather than bytes.
00:86B7   8   8   BNE $00:86A8      ; Repeat for the remaining items.
00:86B9   8   8   BRA $00:867F      ; Fetch another template record.
```

### 00:86BB

Alternate expansion writes zero words of exactly the same length.

```asm
; Source    M   X   Instruction       Interpretation
00:86BB   8   8   STZ $0600,X       ; Clear the low output byte.
00:86BE   8   8   INY               ; Advance the template cursor by one input item even though the byte is discarded.
00:86BF   8   8   INX
00:86C0   8   8   STZ $0600,X       ; Clear the high output byte.
00:86C3   8   8   INX
00:86C4   8   8   DEC $00
00:86C6   8   8   BNE $00:86BB      ; Repeat until all output words are written.
00:86C8   8   8   BRA $00:867F      ; Read another count at the resulting template position.
```

### 00:86CA

Publish the new short queue end once the template terminates.

```asm
; Source    M   X   Instruction       Interpretation
00:86CA   8   8   STX $A5           ; Store X as the exclusive byte end consumed at $08:827F. The builder uses byte cursors without a local capacity check.
00:86CC   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-interrupts.md`
- `docs/physics-graphics-scheduler.md`
- `docs/x2-runtime-research.md`
- `EnemyExtractor/Cpu65816.cs`

## Open questions

- The fixed source $7E:25DC is zero immediately after the boot copy in this revision. The DMA always reads the current WRAM byte. No claim that every later writer preserves it or that $A3 bits 6 and 7 are used by actual producers.
- The queue checks describe well-formed offsets for this CPU path. They do not establish which sizes are generated in each scene. No malformed queue experiment was run. The VMAIN bytes, transfer order and programmed DMA counts alone do not establish blanking budget, final VRAM content or visible frame timing.
- The inline builder uses the caller's DB and direct page. A DB of $06 and D of zero select the expected ROM table and low WRAM queue. The builder does not enforce either condition, and no table payload is reproduced. Other producers, including the full $7E:F000 construction path, are outside this note.
- Static analysis of the local X2 revision only. No emulator timing, rendered output or XSharp parity was measured. The scheduler document describes the $0500 graphics queue. This note distinguishes it from the two variable-length services.
