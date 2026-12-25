# X1 — Reset vector, register stream and first task

On X1 USA 1.0 the hardware reset word at $00:FFFC is $8000. Reset begins in emulation mode with 8-bit registers, clears carry before XCE, then jumps to the high-bank mirror in native mode. The startup parser consumes nine records from $86:8000, issuing 75 byte writes to 61 register addresses. A separate low-WRAM clear precedes seven task stack initializers and the registration of a single entry at $80:852C. XSharp startup comparisons must distinguish live stack state from the per-task stack tops and the register stream from a flat register image.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Register record at $86:8000 + cursor | +$00 | 1 | A zero byte ends the stream. For each actual record, the upper seven bits count consecutive registers and bit 0 selects one or two writes per register. Record size is 3 + (header >> 1) * (1 + (header & 1)) bytes. | `80:8024`, `80:8027`, `80:8029`, `80:803F` |
| Register record at $86:8000 + cursor | +$01 | 2 | Little-endian register address. The high-bank WRAM and hardware mirror is selected by DBR = $86. The decoder increments the address once for each group of one or two writes. | `80:802D`, `80:8033`, `80:8036`, `80:803C`, `80:804A` |
| Register record at $86:8000 + cursor | +$03 | 1 | First payload byte. For odd headers the next byte goes to the same register. The records at $86:8012 and $86:802F use this format for eight and six registers respectively. | `80:8039`, `80:803C`, `80:8041`, `80:8044` |
| Direct page at $00:0000 | +$00 | 1 | Temporary remaining register count. It reaches zero before the terminating header and lies immediately below the word-clear loop's lowest byte. | `80:802A`, `80:804C`, `80:8057` |
| Direct page at $00:0000 | +$10 | 2 | Temporary destination pointer used by indirect byte stores. The 16-bit LDY, INY and STY sequence advances the entire word. | `80:8030`, `80:8036`, `80:803C`, `80:8044`, `80:8047`, `80:804A` |
| Stack top table at $86:8067 | +$00 | 14 | Seven little-endian words, two bytes apart. Entry i initializes the stack at $013F + $40 * i for i = 0 through 6. | `80:8066`, `80:8069`, `80:8075` |
| Task record at $00:0030 + 16 * slot | +$00 | 1 | State byte. Registration writes one, and fresh dispatch replaces it with three before changing the stack. | `80:8143`, `80:80DE` |
| Task record at $00:0030 + 16 * slot | +$01 | 1 | Adjacent counter byte initialized to one by the high half of the registration store. | `80:8143` |
| Task record at $00:0030 + 16 * slot | +$02 | 2 | Entry address within program bank $80. The first registered task stores $852C here for JMP ($0032,X). | `80:807F`, `80:813E`, `80:80E6` |
| Task record at $00:0030 + 16 * slot | +$06 | 2 | Initial stack pointer. Low and high bytes are loaded separately on fresh dispatch and TCS consumes the combined 16-bit value. | `80:8069`, `80:80E0`, `80:80E3`, `80:80E5` |
| Direct page at $00:0000 | +$A0 | 1 | Current task's byte offset in the seven-slot array, in units of $10 bytes. | `80:80DA` |
| Direct page at $00:0000 | +$B4 | 12 | Six contiguous words cleared after registering the first task and before the explicit PPU writes. | `80:88EE`, `80:88F0`, `80:88F2`, `80:88F4`, `80:88F6`, `80:88F8` |
| Direct page at $00:0000 | +$C2 | 1 | WRAM copy of the interrupt-control byte, initialized to $B1 at the same time as NMITIMEN. | `80:808E`, `80:8090` |
| CPU I/O mirror | $4200 | 1 | NMITIMEN. The reset code first disables all sources and later sets bits 7, 5, 4 and 0 before CLI. | `80:8007`, `80:8090` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:8004` | `07 80 80` | encoded | `80:8007` | `00:8003` | Long jump selecting the high-bank reset continuation. |
| `00:FFA5` | `68 81 80` | encoded | `80:8168` | `00:FFA4` | Native NMI handler entered through the bank-zero trampoline. |
| `00:FFA9` | `A1 84 80` | encoded | `80:84A1` | `00:FFA8` | Native IRQ handler entered through the bank-zero trampoline. |
| `00:FFAD` | `97 80 80` | encoded | `80:8097` | `00:FFAC` | Fallback vector destination, a branch to itself. |
| `80:8080` | `2C 85` | `80` | `80:852C` | `80:80E6` | The immediate word at $80:807F is installed via $80:813E into slot zero and consumed by JMP ($0032,X) with X = 0. |
| `80:8083` | `3B 81` | `80` | `80:813B` | `80:8082` | Program-bank-relative task registration call. |
| `80:8086` | `EC 88` | `80` | `80:88EC` | `80:8085` | Program-bank-relative display setup call returning with byte widths. |
| `80:8095` | `99 80` | `80` | `80:8099` | `80:8094` | Enter the scheduler after enabling interrupts. |
| `86:8001` | `00 21` | `86` | `86:2100` | `80:803C` | DBR-relative hardware register pointer loaded through $10..$11. The record covers 4 registers with one byte per address. |
| `86:8008` | `05 21` | `86` | `86:2105` | `80:803C` | DBR-relative hardware register pointer loaded through $10..$11. The record covers 8 registers with one byte per address. |
| `86:8013` | `0D 21` | `86` | `86:210D` | `80:803C` | DBR-relative hardware register pointer loaded through $10..$11. The record covers 8 registers with two consecutive writes per address. |
| `86:8026` | `15 21` | `86` | `86:2115` | `80:803C` | DBR-relative hardware register pointer loaded through $10..$11. The record covers 3 registers with one byte per address. |
| `86:802C` | `1A 21` | `86` | `86:211A` | `80:803C` | DBR-relative hardware register pointer loaded through $10..$11. The record covers 1 register with one byte per address. |
| `86:8030` | `1B 21` | `86` | `86:211B` | `80:803C` | DBR-relative hardware register pointer loaded through $10..$11. The record covers 6 registers with two consecutive writes per address. |
| `86:803F` | `21 21` | `86` | `86:2121` | `80:803C` | DBR-relative hardware register pointer loaded through $10..$11. The record covers 1 register with one byte per address. |
| `86:8043` | `23 21` | `86` | `86:2123` | `80:803C` | DBR-relative hardware register pointer loaded through $10..$11. The record covers 17 registers with one byte per address. |
| `86:8057` | `00 42` | `86` | `86:4200` | `80:803C` | DBR-relative hardware register pointer loaded through $10..$11. The record covers 13 registers with one byte per address. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8000

Enter native mode from the reset vector.

```asm
; Source    M   X   Instruction       Interpretation
00:8000   8   8   SEI               ; Mask IRQ during initialization. The hardware reset vector supplies this address without executing a ROM call instruction.
00:8001   8   8   CLC               ; Set C to zero so the following exchange clears E.
00:8002   8   8   XCE               ; Enter native mode. M and X retain the 8-bit widths from emulation.
```

### 00:8003

Select the high-bank execution mirror.

```asm
; Source    M   X   Instruction       Interpretation
00:8003   8   8   JML $808007       ; Change the program bank to $80. The data bank is still zero.
```

### 80:8007

Disable interrupts and DMA, then interpret the register initialization stream.

```asm
; Source    M   X   Instruction       Interpretation
80:8007   8   8   STZ $4200         ; Disable NMI, timer IRQ and automatic controller reads during setup.
80:800A   8   8   STZ $420C         ; Clear the HDMA enable mask.
80:800D   8   8   STZ $420B         ; Write an empty DMA channel mask.
80:8010   8   8   LDA #$00
80:8012   8   8   STA $7EFFFF       ; Clear just the last byte of WRAM bank $7E by long addressing.
80:8016   8   8   LDA #$01
80:8018   8   8   STA $420D         ; Set MEMSEL to one for fast ROM access.
80:801B   8   8   LDA #$86
80:801D   8   8   PHA
80:801E   8   8   PLB               ; Load DBR with $86. The indexed reads fetch ROM and the indirect stores reach the I/O mirror in this bank.
80:801F   8   8   REP #$10          ; Widen X and Y while retaining byte loads, stores and decrements.
80:8021   8  16   LDX #$8000        ; Begin at DBR:X = $86:8000.
80:8024   8  16   LDA $0000,X       ; Read a header byte without advancing the cursor.
80:8027   8  16   BEQ $80:8052      ; A zero header at $86:8066 terminates the stream before the next table.
80:8029   8  16   LSR A             ; Carry captures the double-write flag. Bits 7..1 give the number of successive register addresses.
80:802A   8  16   STA $00           ; Save the register count as a byte. None of the nine records has a zero count.
80:802C   8  16   INX
80:802D   8  16   LDA $0000,X
80:8030   8  16   STA $10           ; Store the little-endian destination low byte in direct-page scratch.
80:8032   8  16   INX
80:8033   8  16   LDA $0000,X
80:8036   8  16   STA $11           ; Complete the destination word. DBR supplies the bank when writing through this pointer.
80:8038   8  16   INX
80:8039   8  16   LDA $0000,X       ; Fetch the next payload byte at $86:0000 + X.
80:803C   8  16   STA ($10)         ; Write that byte through the current 16-bit register pointer.
80:803E   8  16   INX
80:803F   8  16   BCC $80:8047      ; When the header is even, skip the second write. Loads, stores, increments and DEC preserve the carry from LSR throughout the record.
80:8041   8  16   LDA $0000,X
80:8044   8  16   STA ($10)         ; With carry set, write another payload byte to the same register before incrementing the address.
80:8046   8  16   INX
80:8047   8  16   LDY $10           ; Read the full destination pointer using 16-bit Y.
80:8049   8  16   INY
80:804A   8  16   STY $10           ; Advance the pointer by one register in both formats.
80:804C   8  16   DEC $00
80:804E   8  16   BNE $80:8039      ; Repeat for each remaining register in this record.
80:8050   8  16   BRA $80:8024      ; Fetch the following header at the current X.
```

### 80:8052

Clear low WRAM, assign stack tops and register the first task.

```asm
; Source    M   X   Instruction       Interpretation
80:8052   8  16   REP #$30          ; The zero header reaches this point with 16-bit indexes. Widen A for word stores.
80:8054  16  16   LDX #$1F9F        ; The first low-WRAM word begins at odd offset $1F9F.
80:8057  16  16   STZ $00,X         ; Clear a pair of bytes with D = 0. The loop writes $0001 through $1FA0 inclusive, excluding the already exhausted count at $0000.
80:8059  16  16   DEX
80:805A  16  16   DEX
80:805B  16  16   BPL $80:8057      ; Two decrements step from $0001 to $FFFF on the last iteration.
80:805D  16  16   LDX #$02FF
80:8060  16  16   TXS               ; Set the scheduler stack pointer to $02FF.
80:8061  16  16   SEP #$10          ; Keep A at 16 bits but use byte indexes to walk the two tables.
80:8063  16   8   LDX #$00
80:8065  16   8   TXY
80:8066  16   8   LDA $8067,Y       ; Read seven little-endian stack tops from $86:8067 through $86:8074, increasing by $40 from $013F to $02BF.
80:8069  16   8   STA $36,X         ; Write one word at offset +$06 in each 16-byte task record.
80:806B  16   8   INY
80:806C  16   8   INY
80:806D  16   8   TXA
80:806E  16   8   CLC
80:806F  16   8   ADC #$0010        ; Advance the destination index by a whole task record while Y advances by two.
80:8072  16   8   TAX
80:8073  16   8   CPX #$70
80:8075  16   8   BNE $80:8066      ; Stop at X = $70 after indices $00 through $60.
80:8077  16   8   LDA #$0D37
80:807A  16   8   STA $0BA6         ; Initialize the WRAM word at $0BA6 to $0D37. Its later interpretation is outside this path.
80:807D  16   8   LDX #$00          ; Choose the first task record.
80:807F  16   8   LDA #$852C        ; Load the 16-bit entry address used by the fresh-task jump in program bank $80.
80:8082  16   8   JSR $813B         ; Register the task. This callee restores the incoming status with PLP.
80:8085  16   8   JSR $88EC         ; Reset display state. The callee returns with both register widths set to eight bits.
```

### 80:8088

Arm the interrupt sources and transfer control to the scheduler.

```asm
; Source    M   X   Instruction       Interpretation
80:8088   8   8   LDA #$80          ; The SEP at $80:88FA makes this an 8-bit immediate.
80:808A   8   8   STA $B3           ; Seed the byte at $B3 with $80.
80:808C   8   8   LDA #$B1
80:808E   8   8   STA $C2           ; Retain a copy of the interrupt-control value at $C2.
80:8090   8   8   STA $4200         ; Write $B1 to NMITIMEN, enabling NMI, combined horizontal and vertical timer IRQ, and automatic controller reads.
80:8093   8   8   CLI               ; Clear the CPU IRQ mask after configuring the hardware.
80:8094   8   8   JMP $8099         ; Enter the scheduler at $80:8099. This jump skips the default vector loop.
```

### 80:8097

Handle the common unused-vector destination.

```asm
; Source    M   X   Instruction       Interpretation
80:8097   8   8   BRA $80:8097      ; Branch to this instruction indefinitely. This branch has a fixed size regardless of interrupted register widths.
```

### 80:80DA

Dispatch a fresh task with byte indexes and the initialized stack.

```asm
; Source    M   X   Instruction       Interpretation
80:80DA   8   8   STX $A0           ; Record the task offset in $A0 when the scheduler selects a slot in state one.
80:80DC   8   8   LDA #$03
80:80DE   8   8   STA $30,X         ; Mark the selected slot with state three before entering the task.
80:80E0   8   8   LDA $37,X         ; Load the high byte of the initial stack pointer first.
80:80E2   8   8   XBA               ; Place it in the hidden high byte of the accumulator.
80:80E3   8   8   LDA $36,X         ; Complete the stack word from the low byte at record offset +$06.
80:80E5   8   8   TCS               ; TCS transfers the full accumulator to S in native mode, even with M set.
80:80E6   8   8   JMP ($0032,X)     ; Indirect jump via the slot entry word in the program-bank WRAM mirror. Slot zero initially resolves to $80:852C.
```

### 80:813B

Install an entry word and initialize the slot state.

```asm
; Source    M   X   Instruction       Interpretation
80:813B  16   8   PHP               ; Preserve the caller's status. This instance is the $80:8082 call with X = 0.
80:813C  16   8   REP #$20          ; Force word stores independent of the caller's accumulator width.
80:813E  16   8   STA $32,X         ; Install the program-bank-relative task entry word.
80:8140  16   8   LDA #$0101
80:8143  16   8   STA $30,X         ; Write $01 to the slot state and $01 to its neighboring counter with one word store.
80:8145  16   8   PLP               ; Restore the original widths, which here are M16 and X8.
```

### 80:8146

Return to the display setup call.

```asm
; Source    M   X   Instruction       Interpretation
80:8146  16   8   RTS               ; The reset caller continues at $80:8085.
```

### 80:88EC

Reset six WRAM words and explicitly restore byte-width operation.

```asm
; Source    M   X   Instruction       Interpretation
80:88EC  16   8   REP #$20          ; The reset caller uses a 16-bit accumulator, and the callee explicitly enforces that width.
80:88EE  16   8   STZ $B4           ; Clear the first of six adjacent words at $B4 through $BF.
80:88F0  16   8   STZ $B6
80:88F2  16   8   STZ $B8
80:88F4  16   8   STZ $BA
80:88F6  16   8   STZ $BC
80:88F8  16   8   STZ $BE           ; The final word covers $BE and $BF.
80:88FA  16   8   SEP #$30          ; Set both register widths to eight bits. The new widths persist across RTS.
80:88FC   8   8   LDA #$09
80:88FE   8   8   STA $2105         ; Write $09 to BGMODE.
80:8901   8   8   LDA #$51
80:8903   8   8   STA $2107         ; Begin the three background screen base writes with $51, $59 and $0A.
80:8906   8   8   LDA #$59
80:8908   8   8   STA $2108
80:890B   8   8   LDA #$0A
80:890D   8   8   STA $2109
80:8910   8   8   LDA #$11
80:8912   8   8   STA $210B         ; Set BG12NBA to $11.
80:8915   8   8   LDA #$00
80:8917   8   8   STA $210C         ; Clear BG34NBA.
80:891A   8   8   RTS               ; Return to the two-byte immediate load at $80:8088.
```

### 00:FFA4

Resolve the native NMI vector trampoline.

```asm
; Source    M   X   Instruction       Interpretation
00:FFA4   8   8   JML $808168       ; The native vector at $00:FFEA supplies $FFA4. JML fixes the target bank regardless of the interrupted widths.
```

### 00:FFA8

Resolve the native IRQ vector trampoline.

```asm
; Source    M   X   Instruction       Interpretation
00:FFA8   8   8   JML $8084A1       ; The native vector at $00:FFEE supplies $FFA8. This long jump has no M/X-dependent operands.
```

### 00:FFAC

Resolve the shared fallback vector trampoline.

```asm
; Source    M   X   Instruction       Interpretation
00:FFAC   8   8   JML $808097       ; The native COP, BRK and ABORT vectors point here, as do the emulation COP, ABORT, NMI and IRQ/BRK vectors. The jump leads to a permanent self-branch.
```

## Sources

- `docs/parity/x1-snes9x-start/README.md`
- `EnemyExtractor/Cpu65816.cs`

## Open questions

- This is a static startup path for USA 1.0. It does not establish the first interrupt time, first displayed frame, READY timing or a complete save-state import.
- The M8/X8 labels on vector trampolines and the self-branch are representative. These instructions have fixed lengths for all incoming widths. No interrupted status is assumed.
- Only the fresh-task path is covered here. A suspended task can use a different saved stack and register widths. Later consumers of $0BA6 and $B3 are outside this review.
