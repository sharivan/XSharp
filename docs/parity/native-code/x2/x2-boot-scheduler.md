# X2 — Reset, interrupt relocation and task startup

The X2 USA reset vector at $00:FFFC contains $8000. The CPU starts in emulation mode at $00:8000 with 8-bit registers, D and DB zero. CLC then XCE enters native mode with M and X still set. Reset stages two work RAM copies, installs three long-jump stubs, interprets nine variable-size hardware records, then clears low RAM only through $1FDD. Seven $10-byte task slots receive distinct stack tops. Slot zero starts at $00:81D7 after $09CE becomes nonzero. Its first command schedules slot six at $00:B25E and yields with the accumulator still wide. XSharp comparisons should keep the scheduler pass count at $09CB separate from the game's logic counter at $09CC. These are static code and table observations.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Reset vector in bank $00 | $FFFC | 2 | Little-endian reset PC $8000. Bank zero follows from reset, and the vector fetch happens before the first instruction. | `00:8000` |
| Native interrupt vectors in bank $00 | $FFEA | 2 | NMI vector $1FEF. The matching word is also written to cartridge registers $7F6A..6B before the RAM jump stubs are installed. | `00:80CD`, `00:80D2`, `00:8041` |
| Native interrupt vectors in bank $00 | $FFEE | 2 | IRQ vector $1FF3, matching the word written to cartridge registers $7F6E..6F. | `00:80C3`, `00:80C8`, `00:8041` |
| Work RAM bank $7E | $2000 | 1502 | A $05DE-byte copy of $08:8000..85DD. Relative addresses inside the copy map to ROM by subtracting $2000 from the RAM word address and adding $8000. | `00:8020`, `00:802B`, `00:802E`, `00:8034` |
| Work RAM bank $7E | $2680 | 335 | Separate $014F-byte copy from $00:CCF2..CE40. | `00:CE43`, `00:CE46`, `00:CE4A` |
| Low RAM mirror | $1FEF | 12 | Three four-byte JML stubs copied from $06:8075. At $1FEF the destination is $7E:2000, at $1FF3 it is $7E:23C0 and at $1FF7 it is $00:80F2. | `00:803E`, `00:8041`, `00:807F`, `00:80F2` |
| Bank $06 register record at X | +$00 | 1 | Zero ends the stream. Otherwise bits 7..1 give the register count and bit 0 selects one or two writes per register. These nine records have nonzero counts. | `00:804C`, `00:804F`, `00:8051`, `00:8067` |
| Bank $06 register record at X | +$01 | 2 | Destination address in the I/O window of DB $06, low byte first. The running pointer is copied into $10..11. | `00:8055`, `00:8058`, `00:805B`, `00:805E`, `00:8064` |
| Bank $06 register record at X | +$03 | 1 | First payload byte. Payload length is count * (1 + flag) bytes. The next header follows the final payload byte. | `00:8061`, `00:8064`, `00:806C`, `00:8078` |
| Direct page at reset | +$00 | 1 | Remaining distinct destination registers in the active record. Decrement once after all writes to that address. | `00:8052`, `00:8074`, `00:8076` |
| Direct page at reset | +$10 | 2 | Current register address in DB $06. Incremented as one word through Y. Reused later by the startup task helper. | `00:8058`, `00:805E`, `00:8064`, `00:806C`, `00:806F`, `00:8072`, `00:AFBD` |
| Bank $06 | $8067 | 14 | Initial stack tops in task order, as seven little-endian words spaced $40 bytes apart in RAM address space. The first is $013F and the last is $02BF. | `00:808E`, `00:8091`, `00:809D` |
| Task record at $0030 + slot * $10 | +$00 | 1 | Zero is inactive, one starts on the initial stack, two designates a suspended task and three is written upon dispatch. Slot six resumes any value above one. | `00:810A`, `00:810E`, `00:8112`, `00:8134`, `00:813D`, `00:814C`, `00:815B`, `00:8177`, `00:81A8` |
| Task record at $0030 + slot * $10 | +$01 | 1 | Unsigned delay in ordinary scheduler passes for slots zero through five. The one-scan suspension stores $01 here. | `00:8114`, `00:8116`, `00:8166`, `00:8177`, `00:81A8` |
| Task record at $0030 + slot * $10 | +$02 | 2 | Program-bank entry word for a fresh task. Slot zero receives $81D7 during reset and the dispatch reads it through bank zero. | `00:80A7`, `00:81A3`, `00:8145` |
| Task record at $0030 + slot * $10 | +$04 | 2 | Saved native stack pointer following PHX, PHY and PHP. The resume path restores S before PLP. | `00:817A`, `00:8150`, `00:8152`, `00:8153` |
| Task record at $0030 + slot * $10 | +$06 | 2 | Initial stack top for a fresh start. Assembled by loading the high and low bytes around XBA. | `00:8091`, `00:813F`, `00:8142`, `00:8144` |
| Low RAM mirror | $00A0 | 1 | Byte displacement of the active task relative to $0030. Legal offsets during this scan are $00 through $60 in steps of $10. | `00:8139`, `00:8148`, `00:8159`, `00:8175` |
| Low RAM mirror | $00C3 | 1 | Initial copy of the $B1 mask sent to $4200. | `00:80B6`, `00:80B8` |
| Low RAM mirror | $09CB | 1 | Eight-bit scheduler pass counter incremented after the wait succeeds. The runtime manifest identifies $09CC separately as the logic-update counter. | `00:8105` |
| Low RAM mirror | $09CE | 1 | Nonzero admits a scheduler pass. The scan clears it before the last slot and again if that slot reaches the end of the scan. | `00:8100`, `00:8103`, `00:8125`, `00:812B` |
| Low RAM mirror | $09D6 | 2 | RNG seed in the runtime manifest. The reset store initializes it to $0D37 little endian. | `00:80A2` |
| Direct page with D zero | +$98 | 1 | Command byte passed by the startup helper to the seventh task. That task initially masks its word read to eight bits. | `00:AFD0`, `00:B264`, `00:B266` |
| Direct page with D zero | +$F5 | 2 | Startup wait condition. Registration sets the low byte to one. The requester tests both bytes after yielding each time. | `00:B257`, `00:AFDA`, `00:AFDC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:8013` | `BE 80 00` | encoded | `00:80BE` | `00:8012` | Initial cartridge register setup. |
| `00:8017` | `41 CE 00` | encoded | `00:CE41` | `00:8016` | Work RAM byte copy. |
| `00:80AB` | `A0 81` | `00` | `00:81A0` | `00:80AA` | Register the first task using A=$81D7 and X=0. |
| `00:80AE` | `68 85` | `00` | `00:8568` | `00:80AD` | Initialize display defaults. |
| `00:80BC` | `F8 80` | `00` | `00:80F8` | `00:80BB` | First scheduler entry after enabling NMI. |
| `00:8129` | `F8 80` | `00` | `00:80F8` | `00:8128` | Restart the scheduler after the full scan. |
| `00:8137` | `F8 80` | `00` | `00:80F8` | `00:8136` | Restart when the last slot is inactive. |
| `00:81DA` | `B6 AF` | `00` | `00:AFB6` | `00:81D9` | First task helper called with Y=$20. |
| `00:81DD` | `5F 81` | `00` | `00:815F` | `00:81DC` | Yield to the scheduler with delay one. |
| `06:8001` | `00 21` | `06` | `06:2100` | `00:8064` | Four single writes beginning at this register. The word at record offset one is copied to $10..11 and used with DB $06. |
| `06:8008` | `05 21` | `06` | `06:2105` | `00:8064` | Eight single writes beginning at this register. The word at record offset one is copied to $10..11 and used with DB $06. |
| `06:8013` | `0D 21` | `06` | `06:210D` | `00:8064` | Eight pairs of writes beginning at this register. The word at record offset one is copied to $10..11 and used with DB $06. |
| `06:8026` | `15 21` | `06` | `06:2115` | `00:8064` | Three single writes beginning at this register. The word at record offset one is copied to $10..11 and used with DB $06. |
| `06:802C` | `1A 21` | `06` | `06:211A` | `00:8064` | One single write beginning at this register. The word at record offset one is copied to $10..11 and used with DB $06. |
| `06:8030` | `1B 21` | `06` | `06:211B` | `00:8064` | Six pairs of writes beginning at this register. The word at record offset one is copied to $10..11 and used with DB $06. |
| `06:803F` | `21 21` | `06` | `06:2121` | `00:8064` | One single write beginning at this register. The word at record offset one is copied to $10..11 and used with DB $06. |
| `06:8043` | `23 21` | `06` | `06:2123` | `00:8064` | Seventeen single writes beginning at this register. The word at record offset one is copied to $10..11 and used with DB $06. |
| `06:8057` | `00 42` | `06` | `06:4200` | `00:8064` | Thirteen single writes beginning at this register. The word at record offset one is copied to $10..11 and used with DB $06. |
| `06:8076` | `00 20 7E` | encoded | `7E:2000` | `06:8075` | The bank-zero NMI stub selects the copied handler without reading a separate bank byte from the vector table. |
| `06:807E` | `F2 80 00` | encoded | `00:80F2` | `06:807D` | The fallback enters the read loop in the original program bank. |
| `06:F851` | `0D F9` | `06` | `06:F90D` | `00:AFBA` | Entry selected by Y=$20 in the word table at DB:$F831. DB=$06 on the reset path. The word is moved to $10..11 before the indirect read. |
| `00:AFD5` | `3F B2` | `00` | `00:B23F` | `00:AFD4` | Set up the special task in slot six. |
| `00:AFD8` | `5F 81` | `00` | `00:815F` | `00:AFD7` | Initial suspension while the slot-six command is pending. |
| `00:B251` | `A0 81` | `00` | `00:81A0` | `00:B250` | Register the task at X=$60 with A=$B25E. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `08:8000` | `040000` | `00:802B` | 751 | 2 | 2 | 1502 | DBR=$08 after PLB. X descends by two from $05DC to zero. The first store seeds $7E:25DC with $DF00. Includes the port pair bypassed by the queue jump at $7E:22CC. The copy establishes the extent, not the reachability of every instruction. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8000

Enter native mode from the reset vector at $00:FFFC.

```asm
; Source    M   X   Instruction       Interpretation
00:8000   8   8   SEI               ; Mask IRQ before hardware setup. The reset vector is a little-endian word in bank zero.
00:8001   8   8   CLC               ; Supply zero for the emulation bit.
00:8002   8   8   XCE               ; Exchange carry with E. Accumulator and index widths remain eight bits until REP.
```

### 00:8003

Disable interrupts and DMA, then relocate the first interrupt code block.

```asm
; Source    M   X   Instruction       Interpretation
00:8003   8   8   STZ $4200         ; Disable NMI, timer IRQ selection and automatic joypad reads.
00:8006   8   8   STZ $420C         ; Clear HDMA enable.
00:8009   8   8   STZ $420B         ; Clear general DMA enable.
00:800C   8   8   LDA #$00
00:800E   8   8   STA $7EFFFF       ; Zero the byte at the end of bank $7E.
00:8012   8   8   JSL $0080BE       ; Initialize cartridge registers while DB is zero. Returns M8/X8.
00:8016   8   8   JSL $00CE41       ; Copy $014F bytes from bank zero to $7E:2680. The helper restores eight-bit indices.
00:801A   8   8   LDA #$08
00:801C   8   8   PHA
00:801D   8   8   PLB               ; Pop $08 into DB for the source side of the following copy.
00:801E   8   8   REP #$30          ; Use sixteen-bit words and indices.
00:8020  16  16   LDA #$85DD        ; Start from the inclusive source end $85DD.
00:8023  16  16   SEC
00:8024  16  16   SBC #$8000
00:8027  16  16   AND #$FFFE        ; Round the last byte displacement $05DD down to word offset $05DC.
00:802A  16  16   TAX
00:802B  16  16   LDA $8000,X       ; Read each word from $08:8000+X.
00:802E  16  16   STA $7E2000,X     ; Copy to $7E:2000+X. Destinations cover $2000 through $25DD inclusive.
00:8032  16  16   DEX
00:8033  16  16   DEX
00:8034  16  16   BPL $00:802B      ; Step backwards by two. The iteration at X=0 leaves X=$FFFE and terminates.
```

### 00:8036

Copy three four-byte jump stubs to mirrored low RAM and select the register stream.

```asm
; Source    M   X   Instruction       Interpretation
00:8036  16  16   SEP #$30          ; Switch A and X/Y to byte transfers.
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Set DB to $06. The code bank remains $00.
00:803C   8   8   LDX #$0B          ; Start at the last of twelve bytes.
00:803E   8   8   LDA $8075,X       ; Read $06:8075..8080. Each four-byte group begins with JML.
00:8041   8   8   STA $1FEF,X       ; Write $1FEF..1FFA through the low RAM mirror in bank $06.
00:8044   8   8   DEX
00:8045   8   8   BPL $00:803E      ; Stop after copying byte zero.
00:8047   8   8   REP #$10          ; Widen indices while keeping byte data.
00:8049   8  16   LDX #$8000        ; Initialize X to $8000, the first byte of the register stream.
```

### 06:8075

NMI template installed at $00:1FEF. The native vector supplies this address. The adjacent IRQ template is in the $7E:23C0 review.

Executed from `00:1FEF` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
06:8075  00:1FEF   8   8   JML $7E2000       ; Jump in the interrupted widths without changing flags, registers or the interrupt stack. The operand enters the word copy sourced at $08:8000.
```

### 06:807D

Fallback template installed at $00:1FF7. This path handles native COP, BRK and ABORT, plus the non-reset emulation vectors.

Executed from `00:1FF7` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
06:807D  00:1FF7   8   8   JML $0080F2       ; No return address or width change. The destination repeatedly reads $00:7F5E. The bank byte must remain zero.
```

### 00:804C

Interpret variable-length I/O records at $06:8000 using a count and a repeat-write flag.

```asm
; Source    M   X   Instruction       Interpretation
00:804C   8  16   LDA $0000,X       ; Load the next header through DB $06. X begins at $8000.
00:804F   8  16   BEQ $00:807A      ; The zero at $06:8066 ends the stream before the stack table.
00:8051   8  16   LSR A             ; Carry receives bit 0. The remaining bits are the number of distinct destination addresses.
00:8052   8  16   STA $00           ; Store the loop count in direct-page scratch.
00:8054   8  16   INX
00:8055   8  16   LDA $0000,X       ; Read the low byte of the destination pointer.
00:8058   8  16   STA $10
00:805A   8  16   INX
00:805B   8  16   LDA $0000,X       ; Read its high byte. DB stays $06 for indirect stores.
00:805E   8  16   STA $11
00:8060   8  16   INX
00:8061   8  16   LDA $0000,X       ; Consume one payload byte per write.
00:8064   8  16   STA ($10)         ; First write to the current I/O address.
00:8066   8  16   INX
00:8067   8  16   BCC $00:806F      ; Carry from LSR survives the loads, stores, increments and decrements. Even headers skip the second write.
00:8069   8  16   LDA $0000,X
00:806C   8  16   STA ($10)         ; Odd headers write a second byte to the same register before advancing the address.
00:806E   8  16   INX
00:806F   8  16   LDY $10           ; Load the full sixteen-bit destination address into Y.
00:8071   8  16   INY
00:8072   8  16   STY $10           ; Advance by one register regardless of whether one or two bytes were written.
00:8074   8  16   DEC $00
00:8076   8  16   BNE $00:8061      ; Repeat until the count reaches zero.
00:8078   8  16   BRA $00:804C      ; X now points to the next header.
```

### 00:807A

Clear low RAM without erasing the stubs, seed task stacks and arm the first task.

```asm
; Source    M   X   Instruction       Interpretation
00:807A   8  16   REP #$30          ; The record terminator enters this block with M8/X16. Set both widths to sixteen.
00:807C  16  16   LDX #$1FDC
00:807F  16  16   STZ $00,X         ; Clear a word at offsets $1FDC, $1FDA, down to zero. Bytes $1FDE..1FFF survive.
00:8081  16  16   DEX
00:8082  16  16   DEX
00:8083  16  16   BPL $00:807F      ; Exit after the two decrements wrap X below zero.
00:8085  16  16   LDX #$02FF
00:8088  16  16   TXS               ; Use $02FF as the scheduler stack top.
00:8089  16  16   SEP #$10          ; Narrow X and Y only. A still transfers words.
00:808B  16   8   LDX #$00
00:808D  16   8   TXY
00:808E  16   8   LDA $8067,Y       ; Read a word from the seven-entry table at $06:8067 with Y stepping by two.
00:8091  16   8   STA $36,X         ; Initialize stack tops in $36, $46, through $96 using task offsets $00..60.
00:8093  16   8   INY
00:8094  16   8   INY
00:8095  16   8   TXA
00:8096  16   8   CLC
00:8097  16   8   ADC #$0010        ; Advance to the next $10-byte task record.
00:809A  16   8   TAX
00:809B  16   8   CPX #$70
00:809D  16   8   BNE $00:808E      ; Stop at offset $70 after seven stores.
00:809F  16   8   LDA #$0D37
00:80A2  16   8   STA $09D6         ; Set the RNG seed at $09D6 to $0D37.
00:80A5  16   8   LDX #$00
00:80A7  16   8   LDA #$81D7        ; Provide the task entry address $81D7 with program bank $00.
00:80AA  16   8   JSR $81A0         ; Register slot zero and return with the caller's M16/X8 via PLP.
00:80AD  16   8   JSR $8568         ; Install initial display register values. SEP at $00:8576 selects M8/X8 for the return.
```

### 00:80B0

Enable the configured interrupt sources and jump into the main loop.

```asm
; Source    M   X   Instruction       Interpretation
00:80B0   8   8   LDA #$80
00:80B2   8   8   STA $B4           ; Write $80 to the low RAM byte at $B4.
00:80B4   8   8   LDA #$B1
00:80B6   8   8   STA $C3           ; Save the enable mask $B1 in $C3.
00:80B8   8   8   STA $4200         ; Write $B1 to NMITIMEN. This selects NMI, both timer compare bits and automatic joypad reads. IRQ service also depends on the CPU I flag.
00:80BB   8   8   JMP $80F8         ; Enter the scheduler at $00:80F8.
```

### 00:80BE

Stage cartridge register values before any data-bank change.

```asm
; Source    M   X   Instruction       Interpretation
00:80BE   8   8   STZ $7F52         ; Clear $00:7F52.
00:80C1   8   8   LDA #$F3
00:80C3   8   8   STA $7F6E         ; Write the low byte of $1FF3.
00:80C6   8   8   LDA #$1F
00:80C8   8   8   STA $7F6F         ; Complete the address matching the native IRQ vector.
00:80CB   8   8   LDA #$EF
00:80CD   8   8   STA $7F6A         ; Write the low byte of $1FEF.
00:80D0   8   8   LDA #$1F
00:80D2   8   8   STA $7F6B         ; Complete the address matching the native NMI vector.
00:80D5   8   8   LDA #$44
00:80D7   8   8   STA $7F50         ; Place $44 and then $01 in $7F50..51.
00:80DA   8   8   LDA #$01
00:80DC   8   8   STA $7F51
00:80DF   8   8   LDA #$00
00:80E1   8   8   STA $7F49         ; Start a three-byte register sequence with $00.
00:80E4   8   8   LDA #$80
00:80E6   8   8   STA $7F4A
00:80E9   8   8   LDA #$02
00:80EB   8   8   STA $7F4B         ; Together $7F49..4B now hold $00, $80, $02.
00:80EE   8   8   STZ $7F4C         ; Clear $7F4C. No width changes occur before RTL.
00:80F1   8   8   RTL
```

### 00:80F2

Identify the loop targeted by the third copied jump stub.

```asm
; Source    M   X   Instruction       Interpretation
00:80F2   8   8   LDA $007F5E       ; Repeated long read from $00:7F5E. The operand length is independent of M and X. Here M8/X8 is illustrative. Read width depends on the interrupted context.
00:80F6   8   8   BRA $00:80F2      ; Unconditional loop. The instructions here never return to the interrupted context.
```

### 00:CE41

Copy a second, separate region to work RAM while retaining byte data.

```asm
; Source    M   X   Instruction       Interpretation
00:CE41   8   8   REP #$10          ; Use sixteen-bit indices only.
00:CE43   8  16   LDX #$014E        ; The last offset is $014E, so the loop copies $014F bytes.
00:CE46   8  16   LDA $00CCF2,X     ; Read $00:CCF2..CE40, ending immediately before this helper.
00:CE4A   8  16   STA $7E2680,X     ; Write $7E:2680..27CE inclusive.
00:CE4E   8  16   DEX
00:CE4F   8  16   BPL $00:CE46      ; Count down through offset zero.
00:CE51   8  16   SEP #$10          ; Return to eight-bit X and Y.
00:CE53   8   8   RTL
```

### 00:8568

Initialize display-related words and restore byte widths before the interrupt-enable write.

```asm
; Source    M   X   Instruction       Interpretation
00:8568  16   8   REP #$20          ; Keep A wide for six word clears.
00:856A  16   8   STZ $B5           ; Clear low RAM $B5..C0 in six stores.
00:856C  16   8   STZ $B7
00:856E  16   8   STZ $B9
00:8570  16   8   STZ $BB
00:8572  16   8   STZ $BD
00:8574  16   8   STZ $BF
00:8576  16   8   SEP #$30          ; Set both M and X. No later width change occurs before RTS.
00:8578   8   8   LDA #$09
00:857A   8   8   STA $00CF         ; Store $09 in $CF.
00:857D   8   8   LDA #$51
00:857F   8   8   STA $2107         ; Initialize BG1 screen settings to $51.
00:8582   8   8   LDA #$59
00:8584   8   8   STA $2108         ; Initialize BG2 screen settings to $59.
00:8587   8   8   LDA #$0A
00:8589   8   8   STA $2109         ; Set BG3 screen settings to $0A.
00:858C   8   8   STA $00CE         ; Keep the same value in $CE.
00:858F   8   8   LDA #$11
00:8591   8   8   STA $210B         ; Set the BG1/BG2 character base register to $11.
00:8594   8   8   LDA #$00
00:8596   8   8   STA $210C         ; Clear the BG3/BG4 character base register.
00:8599   8   8   STA $00C7         ; Clear $C7 before returning.
00:859C   8   8   RTS
```

### 00:80F8

Poll the posted byte, dispatch ordinary slots and advance by the task stride.

```asm
; Source    M   X   Instruction       Interpretation
00:80F8   8   8   REP #$10          ; On first entry the reset jump supplies M8/X8. Widen indices for the stack top.
00:80FA   8  16   LDX #$02FF
00:80FD   8  16   TXS               ; Discard any previous scheduler stack contents by setting S to $02FF.
00:80FE   8  16   SEP #$30          ; Set both widths to eight bits before the task scan.
00:8100   8   8   LDA $09CE         ; Poll $09CE until it is nonzero.
00:8103   8   8   BEQ $00:8100      ; Remain in the poll while the posted byte is zero.
00:8105   8   8   INC $09CB         ; Increment the byte at $09CB once per admitted pass. This is adjacent to $09CC.
00:8108   8   8   LDX #$00
00:810A   8   8   LDA $30,X         ; Read the state byte of one of the first six slots.
00:810C   8   8   CMP #$01
00:810E   8   8   BEQ $00:8139      ; State one starts the task on its initial stack.
00:8110   8   8   CMP #$02
00:8112   8   8   BNE $00:8118      ; Skip any other state except two.
00:8114   8   8   DEC $31,X         ; Decrement the eight-bit delay for state two. A zero initial value wraps to $FF.
00:8116   8   8   BEQ $00:8148      ; Resume from the saved stack on the scan that reaches zero.
00:8118   8   8   TXA               ; Both task exit and task yield can enter here. X is the current record offset.
00:8119   8   8   CLC
00:811A   8   8   ADC #$10          ; Move to the next slot in steps of $10.
00:811C   8   8   TAX
00:811D   8   8   CPX #$60
00:811F   8   8   BEQ $00:812B      ; Slot six uses separate rules at $00:812B.
00:8121   8   8   CPX #$70
00:8123   8   8   BNE $00:810A      ; If the increment did not reach $60 or $70, return to the ordinary scan. Advancing from $60 to $70 finishes the pass.
00:8125   8   8   STZ $09CE         ; Clear the posted byte after finishing the last slot.
00:8128   8   8   JMP $80F8         ; Reset the scheduler stack and wait again.
```

### 00:812B

Handle the last slot at offset $60 with a different delay policy.

```asm
; Source    M   X   Instruction       Interpretation
00:812B   8   8   STZ $09CE         ; Acknowledge the posted byte before examining this slot.
00:812E   8   8   LDA $30,X
00:8130   8   8   CMP #$01
00:8132   8   8   BEQ $00:8139      ; State one selects the normal start path.
00:8134   8   8   BCS $00:8148      ; After excluding equality, unsigned states above one resume directly without decrementing the delay.
00:8136   8   8   JMP $80F8         ; An empty final slot returns to the poll.
```

### 00:8139

Start a freshly registered task from the entry word stored in low RAM.

```asm
; Source    M   X   Instruction       Interpretation
00:8139   8   8   STX $A0           ; Save the running slot offset.
00:813B   8   8   LDA #$03
00:813D   8   8   STA $30,X         ; Set state three before dispatch.
00:813F   8   8   LDA $37,X         ; Build the stack pointer high byte first.
00:8141   8   8   XBA               ; Move that byte to the hidden B register while A remains eight-bit.
00:8142   8   8   LDA $36,X         ; Read the low byte of the initial stack top.
00:8144   8   8   TCS               ; TCS transfers the full accumulator pair to S in native mode.
00:8145   8   8   JMP ($0032,X)     ; Jump through a program-bank word at $00:0032+X. For slot zero reset registered $00:81D7.
```

### 00:8148

Restore the stack and processor status of a suspended task.

```asm
; Source    M   X   Instruction       Interpretation
00:8148   8   8   STX $A0           ; Mark this slot as the current one.
00:814A   8   8   LDA #$03
00:814C   8   8   STA $30,X         ; Set state three, the same value used by the first-start path.
00:814E   8   8   REP #$30          ; Widen A and both indices before loading S.
00:8150  16  16   LDA $34,X         ; Read the saved stack pointer from the selected record.
00:8152  16  16   TCS               ; Switch stacks before restoring flags.
00:8153  16  16   PLP               ; Restore the status pushed by the yielding task. M and X thereafter depend on that task.
```

### 00:8154

Finish the first startup suspension with M16/X8 restored.

```asm
; Source    M   X   Instruction       Interpretation
00:8154  16   8   PLY               ; Pull Y using the restored X width. The first $00:AFD7 call saves M16/X8.
00:8155  16   8   PLX               ; Restore X using that same width.
00:8156  16   8   RTS               ; Return to the code following the yielding task's JSR.
```

### 00:8157

Release the current task and continue scanning.

```asm
; Source    M   X   Instruction       Interpretation
00:8157   8   8   SEP #$30          ; Force byte widths on entry. The caller's prior widths do not affect this instruction.
00:8159   8   8   LDX $A0           ; Read the active task offset.
00:815B   8   8   STZ $30,X         ; Clear only the state byte to mark the slot inactive.
00:815D   8   8   BRA $00:8118      ; Continue with the next record.
```

### 00:815F

Prepare a one-scan suspension on the initial helper's M16/X8 path.

```asm
; Source    M   X   Instruction       Interpretation
00:815F  16   8   PHX               ; Push X and Y with the caller's index width. $00:AFD7 enters M16/X8 and $00:81DC can also enter M8/X8.
00:8160  16   8   PHY
00:8161  16   8   PHP               ; Save the original status above both index registers.
00:8162  16   8   REP #$20          ; Use a word for state and delay.
00:8164  16   8   SEP #$10
00:8166  16   8   LDA #$0102        ; Pack state two into the low byte and a delay of one into the high byte.
00:8169  16   8   BRA $00:8175      ; Join the common save path with A16 and X8.
```

### 00:8175

Publish suspended state and stack pointer.

```asm
; Source    M   X   Instruction       Interpretation
00:8175  16   8   LDX $A0           ; Fetch the active slot offset with X8.
00:8177  16   8   STA $30,X         ; Write state and delay as one word.
00:8179  16   8   TSC               ; Capture the task's stack position after the pushes.
00:817A  16   8   STA $34,X         ; Save the pointer used by $00:8150.
00:817C  16   8   SEP #$30          ; Normalize the scheduler to M8/X8.
00:817E   8   8   BRA $00:8118      ; Continue scanning at the next slot without returning to the caller yet.
```

### 00:81A0

Register the entry pointer supplied by reset and arm a fresh task.

```asm
; Source    M   X   Instruction       Interpretation
00:81A0  16   8   PHP               ; Save the caller's M16/X8 status on the reset path.
00:81A1  16   8   REP #$20
00:81A3  16   8   STA $32,X         ; Store the entry word supplied in A.
00:81A5  16   8   LDA #$0101
00:81A8  16   8   STA $30,X         ; Set state and delay to one together.
00:81AA  16   8   PLP               ; Restore the caller's original widths before returning.
```

### 00:81AB

Return to the reset caller after PLP.

```asm
; Source    M   X   Instruction       Interpretation
00:81AB  16   8   RTS               ; The reset call site resumes at $00:80AD with M16/X8.
```

### 00:81D7

Enter the initial task with the scheduler's byte widths.

```asm
; Source    M   X   Instruction       Interpretation
00:81D7   8   8   LDY #$20          ; Slot zero begins with S initialized to $013F.
00:81D9   8   8   JSR $AFB6         ; Pass Y=$20 to the helper. Its $00:B036 exit selects M8.
00:81DC   8   8   JSR $815F         ; Yield with a delay of one. The next instruction executes after a later resume.
```

### 00:AFB6

Check the helper's first return condition for the startup task.

```asm
; Source    M   X   Instruction       Interpretation
00:AFB6   8   8   REP #$20          ; The startup call supplies byte indices. Widen only A.
00:AFB8  16   8   STZ $F9
00:AFBA  16   8   LDA $F831,Y       ; Slot zero supplies Y=$20. With DB=$06 the word at $06:F851 resolves to $F90D.
00:AFBD  16   8   STA $10           ; Reuse direct-page scratch $10 as a new source pointer after reset.
00:AFBF  16   8   LDY #$00
00:AFC1  16   8   LDX $A4
00:AFC3  16   8   LDA ($10),Y       ; Read a word at the indexed address, then mask to the low byte.
00:AFC5  16   8   INY
00:AFC6  16   8   AND #$00FF
00:AFC9  16   8   CMP #$00FF
00:AFCC  16   8   BEQ $00:B036      ; The first byte at $06:F90D is not $FF. Enter the command path first, then take this exit on a terminator.
```

### 00:B036

Record the width change on the helper's terminator branch.

```asm
; Source    M   X   Instruction       Interpretation
00:B036  16   8   SEP #$20          ; Set M before returning to the initial task. The command loop restores byte indices before revisiting the terminator test.
00:B038   8   8   STX $A4           ; Return the current index to $A4.
00:B03A   8   8   RTS               ; Return to the call site, including $00:81DC for the first task.
```

### 00:AFCE

Start a task in slot six and suspend the requesting task until the shared word clears.

```asm
; Source    M   X   Instruction       Interpretation
00:AFCE  16   8   SEP #$20          ; Narrow A for the command byte only.
00:AFD0   8   8   STA $98           ; Store that byte at $98, later read by the new task.
00:AFD2   8   8   REP #$20          ; Restore word width before task registration.
00:AFD4  16   8   JSR $B23F         ; Set slot six to state one and set the low byte of $F5.
00:AFD7  16   8   JSR $815F         ; Yield slot zero with M16/X8. This call precedes the first test of $F5.
00:AFDA  16   8   LDA $F5           ; Resume here and test the word at $F5..F6.
00:AFDC  16   8   BNE $00:AFD7      ; Yield again while either byte is nonzero.
```

### 00:B23F

Register slot six from the startup command path.

```asm
; Source    M   X   Instruction       Interpretation
00:B23F  16   8   PHX
00:B240  16   8   PHY
00:B241  16   8   PHP               ; Preserve the caller's status and direct page after both index registers.
00:B242  16   8   PHD
00:B243  16   8   REP #$20
00:B245  16   8   SEP #$10
00:B247  16   8   LDA #$0000
00:B24A  16   8   TCD               ; Set D to zero so the slot table is addressed in low RAM.
00:B24B  16   8   LDA #$B25E        ; Supply the entry word $B25E.
00:B24E  16   8   LDX #$60          ; Select the seventh task record by its $60 byte offset.
00:B250  16   8   JSR $81A0         ; Register the entry at $0092 and state/delay at $0090..91.
00:B253  16   8   SEP #$20          ; Narrow A to flag one byte.
00:B255   8   8   LDA #$01
00:B257   8   8   STA $F5           ; Set $F5 to one. The requesting task tests a full word, including $F6.
00:B259   8   8   PLD               ; Restore the saved direct page.
00:B25A   8   8   PLP               ; Restore caller status. $00:AFD4 invokes this helper with M16/X8.
```

### 00:B25B

Return from task registration with byte indices.

```asm
; Source    M   X   Instruction       Interpretation
00:B25B  16   8   PLY               ; Pull the saved Y and X bytes after PLP.
00:B25C  16   8   PLX
00:B25D  16   8   RTS               ; Return to the first yield at $00:AFD7.
```

### 00:B25E

Check the entry path taken by the seventh task.

```asm
; Source    M   X   Instruction       Interpretation
00:B25E   8   8   REP #$30          ; Fresh task dispatch starts with M8/X8 and S=$02BF. Widen both registers.
00:B260  16  16   LDA #$0000
00:B263  16  16   TCD               ; Select direct page zero.
00:B264  16  16   LDA $98           ; Read the command word, then retain the low byte stored by the requesting task.
00:B266  16  16   AND #$00FF
00:B269  16  16   STA $00           ; Save the zero-extended command in direct-page scratch.
```

## Sources

- `MegaEDXCore/Research/mmx2-usa-runtime.json`
- `EnemyExtractor/Cpu65816.cs`
- `docs/parity/native-code/x2/x2-service-7e23c0.md`
- `docs/parity/native-cartridge/README.md`
- `tools/parity/test_native_cartridge.py`
- `tools/parity/test_native_matrix_pair.py`

## Open questions

- This is a static trace of the X2 USA image. It does not establish interrupt timing, task scheduling under load, cartridge register side effects or equality with emulator execution.
- The NMI and IRQ destinations describe the bytes copied during reset. Later writes may change the stubs or the relocated code. The interrupt handlers themselves are outside this note.
- The first startup suspension saves M16/X8. A different caller can restore other widths via PLP. Only the command submission, wait, slot-six entry and terminator branch are covered. The command payload, completion writer and total number of passes remain outside this note.
- The CPU fetches the reset vector before executing code. The vector is documented as a field because no instruction in the note performs that hardware fetch.
