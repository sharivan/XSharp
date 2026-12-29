# X3 — Reset, hardware setup stream and the first task switch

The reset word at $00:FFFC is $8000. After clearing carry and exchanging it with E, the CPU remains in 8-bit register widths until explicit REP. Reset copies two ROM ranges into WRAM, installs three long jumps below $2000, interprets nine register-write records from $06:8000 and initializes seven task stacks. The first runnable task enters $00:81DA through slot zero. The main scheduler waits for nonzero $09CE and increments $09CB once per admitted pass. Slot $60 has a separate gate-clear and resume rule. This static distinction matters when interpreting XSharp movie clocks and does not predict per-frame completion. On the first pass, selector $0F causes slot zero to install the $00:B730 worker at offset $60, then yield while testing $F5 as a word.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| $06:8000 register stream | +$00 | 1 | A zero byte ends the stream. Otherwise bits 7..1 count distinct consecutive registers and bit 0 selects two writes per register when set. The nine actual headers give 61 distinct register positions across their runs and 75 payload bytes. | `00:804C`, `00:804F`, `00:8051`, `00:8067` |
| $06:8000 register stream | +$01 | 2 | Little-endian first register, used with DBR $06. The successive records start at $2100, $2105, $210D, $2115, $211A, $211B, $2121, $2123 and $4200. Payload begins at +$03. | `00:8058`, `00:805E`, `00:8064`, `00:806C` |
| Reset direct page | +$00 | 1 | Remaining distinct registers in this record. A header of one would enter with a zero counter and wrap, but no such header is present. | `00:8052`, `00:8074`, `00:8076` |
| Reset direct page | +$10 | 2 | Current register address. Increment by one after the last write to each destination. | `00:8058`, `00:805E`, `00:8064`, `00:806C`, `00:8072` |
| $06:8067 stack template | +$00 | 14 | Seven sequential little-endian stack tops at a two-byte stride, separated by $40 in low WRAM. | `00:8091`, `00:8094` |
| $06:8075 interrupt templates | +$00 | 12 | Three four-byte long jumps copied in reverse to the WRAM mirror at $1FF3..1FFE. | `00:803E`, `00:8041`, `06:8075`, `06:8079`, `06:807D` |
| Task slot at DP+$30 + $10*n | +$00 | 1 | Status. One starts, two normally waits, and three marks dispatch. The last slot at n=6 resumes any status above one. | `00:81AB`, `00:810D`, `00:8111`, `00:8115`, `00:8137`, `00:8140`, `00:814F`, `00:817A` |
| Task slot at DP+$30 + $10*n | +$01 | 1 | Unsigned countdown decremented only in state two on the normal scan. The one-pass yield writes one. | `00:81AB`, `00:8117`, `00:8119`, `00:8169`, `00:817A` |
| Task slot at DP+$30 + $10*n | +$02 | 2 | Bank-zero entry address. The indexed jump reads a program-bank word at $0032+X, coinciding with the startup direct-page slot for D=0. | `00:80AA`, `00:81A6`, `00:8148` |
| Task slot at DP+$30 + $10*n | +$04 | 2 | Stack pointer saved after pushes on yield and restored before status and index pulls. | `00:817D`, `00:8153`, `00:8155` |
| Task slot at DP+$30 + $10*n | +$06 | 2 | Initial stack top used when entering state one, independently of the saved pointer used on resume. | `00:8094`, `00:8142`, `00:8145`, `00:8147` |
| Scheduler direct page | +$A0 | 1 | Current descriptor byte offset. Slot zero starts at $00, final slot at $60. | `00:813C`, `00:814B`, `00:8178` |
| Low WRAM | +$09CB | 1 | Scheduler pass counter, incremented after the wait succeeds. | `00:8108` |
| Low WRAM | +$09CE | 1 | Pending byte polled before the pass. Cleared on entry to the special last-slot path and again on the end-of-scan path when reached. | `00:8103`, `00:8106`, `00:8128`, `00:812E` |
| Reset direct page | +$F5 | 2 | The worker installer writes one to the low byte, but the initial waiting loop tests both bytes before proceeding. | `00:B729`, `00:B49E`, `00:B4A0` |
| Reset direct page | +$98 | 2 | Initial selector storage uses a byte write. The worker masks to eight bits for the two-byte table, but its separate offset calculation adds the entire word at $98. | `00:B494`, `00:B736`, `00:B738`, `00:B740` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:8013` | `C1 80 00` | encoded | `00:80C1` | `00:8012` | Startup register setup routine. |
| `00:8017` | `BF D8 00` | encoded | `00:D8BF` | `00:8016` | Secondary ROM-to-WRAM copy routine. |
| `06:8076` | `00 20 7E` | encoded | `7E:2000` | `06:8075` | NMI stub long operand relocated to $1FF4..1FF6. |
| `06:807A` | `C0 23 7E` | encoded | `7E:23C0` | `06:8079` | IRQ stub long operand relocated to $1FF8..1FFA. |
| `06:807E` | `F5 80 00` | encoded | `00:80F5` | `06:807D` | Fallback jump operand relocated to $1FFC..1FFE. |
| `00:80AE` | `A3 81` | `00` | `00:81A3` | `00:80AD` | Register slot zero in the current program bank. |
| `00:80B1` | `90 85` | `00` | `00:8590` | `00:80B0` | Display initialization with an 8-bit return width. |
| `00:80BF` | `FB 80` | `00` | `00:80FB` | `00:80BE` | Scheduler wait-loop entry. |
| `00:81E0` | `62 81` | `00` | `00:8162` | `00:81DF` | One-count yield from the first startup task. |
| `00:80AB` | `DA 81` | `00` | `00:81DA` | `00:8148` | The immediate at $00:80AA is saved by $00:81A6 into low WRAM $0032. The program-bank indexed jump later consumes that slot-zero pointer. |
| `00:81DD` | `7A B4` | `00` | `00:B47A` | `00:81DC` | Consume the first startup selector list. |
| `00:B499` | `11 B7` | `00` | `00:B711` | `00:B498` | Register the final-slot worker. |
| `00:B49C` | `62 81` | `00` | `00:8162` | `00:B49B` | Yield while the worker flag is set. |
| `00:B723` | `A3 81` | `00` | `00:81A3` | `00:B722` | Install a task for offset $60 via the shared initializer. |
| `06:F3E3` | `05 F5` | `06` | `06:F505` | `00:B47E` | Selector table base $06:F3C3 plus Y=$20, read as a word into DP+$10. The later indirect read uses DBR=$06. |
| `00:B71E` | `30 B7` | `00` | `00:B730` | `00:8148` | Immediate from $00:B71D written to low WRAM $0092 by $00:81A6 for X=$60. The scheduler uses that word on the status-one path. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `08:8000` | `040000` | `00:802B` | 786 | 2 | 2 | 1572 | DBR=$08 after PLB. X descends by two from $0622 to zero. The first store seeds $7E:2622 with $2400. Includes the port pair bypassed by the queue jump at $7E:22CC. The copy establishes the extent, not the reachability of every instruction. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8000

Enter native mode from the emulation reset vector.

```asm
; Source    M   X   Instruction       Interpretation
00:8000   8   8   SEI               ; Mask IRQ before device setup.
00:8001   8   8   CLC               ; Supply zero to the emulation flag.
00:8002   8   8   XCE               ; XCE leaves M and X set on this path.
```

### 00:8003

Disable interrupt sources and transfers before relocation.

```asm
; Source    M   X   Instruction       Interpretation
00:8003   8   8   STZ $4200         ; Clear NMITIMEN while the vector stubs are absent.
00:8006   8   8   STZ $420C         ; Disable HDMA channels.
00:8009   8   8   STZ $420B         ; Clear MDMAEN.
00:800C   8   8   LDA #$00
00:800E   8   8   STA $7EFFFF       ; Store zero at the last byte of bank $7E.
00:8012   8   8   JSL $0080C1       ; Configure $7Fxx registers with the low interrupt addresses.
00:8016   8   8   JSL $00D8BF       ; Copy $014F bytes to $7E:26A0 and restore 8-bit index width.
```

### 00:80C1

Program the startup register group in the reset data bank.

```asm
; Source    M   X   Instruction       Interpretation
00:80C1   8   8   STZ $7F52         ; Clear $7F52 first.
00:80C4   8   8   LDA #$F7
00:80C6   8   8   STA $7F6E         ; Write $1FF7 low byte first to $7F6E/$7F6F, matching the native IRQ vector.
00:80C9   8   8   LDA #$1F
00:80CB   8   8   STA $7F6F
00:80CE   8   8   LDA #$F3
00:80D0   8   8   STA $7F6A         ; Write $1FF3 to $7F6A/$7F6B, matching the native NMI vector.
00:80D3   8   8   LDA #$1F
00:80D5   8   8   STA $7F6B
00:80D8   8   8   LDA #$44
00:80DA   8   8   STA $7F50         ; Write the pair $44,$01 at $7F50/$7F51.
00:80DD   8   8   LDA #$01
00:80DF   8   8   STA $7F51
00:80E2   8   8   LDA #$00
00:80E4   8   8   STA $7F49         ; Write $00,$80,$02,$00 in ascending address order through $7F4C.
00:80E7   8   8   LDA #$80
00:80E9   8   8   STA $7F4A
00:80EC   8   8   LDA #$02
00:80EE   8   8   STA $7F4B
00:80F1   8   8   STZ $7F4C
00:80F4   8   8   RTL               ; Return with the caller widths unchanged.
```

### 00:D8BF

Copy a separate range before installing the bank $08 interrupt image.

```asm
; Source    M   X   Instruction       Interpretation
00:D8BF   8   8   REP #$10          ; Widen X for the descending byte offset.
00:D8C1   8  16   LDX #$014E
00:D8C4   8  16   LDA $00D770,X     ; Read $00:D770..D8BE inclusive.
00:D8C8   8  16   STA $7E26A0,X     ; Store at $7E:26A0..27EE.
00:D8CC   8  16   DEX
00:D8CD   8  16   BPL $00:D8C4      ; Repeat through offset zero before X wraps to $FFFF.
00:D8CF   8  16   SEP #$10          ; Restore the reset caller index width.
00:D8D1   8   8   RTL
```

### 00:801A

Relocate the interrupt image as descending words.

```asm
; Source    M   X   Instruction       Interpretation
00:801A   8   8   LDA #$08
00:801C   8   8   PHA
00:801D   8   8   PLB               ; DBR becomes $08 for the indexed source read.
00:801E   8   8   REP #$30          ; Use word accumulator and indices.
00:8020  16  16   LDA #$8623
00:8023  16  16   SEC
00:8024  16  16   SBC #$8000
00:8027  16  16   AND #$FFFE        ; Round $0623 down to the last even offset $0622.
00:802A  16  16   TAX
00:802B  16  16   LDA $8000,X       ; Read $08:8000+X as a word.
00:802E  16  16   STA $7E2000,X     ; Write that word at $7E:2000+X.
00:8032  16  16   DEX
00:8033  16  16   DEX
00:8034  16  16   BPL $00:802B      ; Two decrements per iteration give $0312 words including offset zero, ending at $7E:2623 inclusive.
00:8036  16  16   SEP #$30          ; Restore byte widths before changing data bank.
```

### 00:8038

Install three 4-byte interrupt stubs from bank $06.

```asm
; Source    M   X   Instruction       Interpretation
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; DBR becomes $06 and stays there for the setup stream.
00:803C   8   8   LDX #$0B          ; Start at byte index eleven.
00:803E   8   8   LDA $8075,X       ; Load byte $06:8075+X.
00:8041   8   8   STA $1FF3,X       ; Write low WRAM via the bank $06 mirror at $1FF3+X.
00:8044   8   8   DEX
00:8045   8   8   BPL $00:803E      ; Copy through index zero, leaving the three consecutive jumps at $1FF3, $1FF7 and $1FFB.
```

### 06:8075

NMI jump template, executed at $00:1FF3. Operand width is independent of M/X.

Executed from `00:1FF3` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
06:8075  00:1FF3   8   8   JML $7E2000       ; The word at $00:FFEA points to this stub after relocation. Its long destination corresponds to $08:8000 in ROM.
```

### 06:8079

IRQ jump template, executed at $00:1FF7. Operand width is independent of M/X.

Executed from `00:1FF7` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
06:8079  00:1FF7   8   8   JML $7E23C0       ; The word at $00:FFEE points to the relocated stub. Its destination corresponds to $08:83C0 in ROM.
```

### 06:807D

Shared fallback jump template, executed at $00:1FFB. Operand width is independent of M/X.

Executed from `00:1FFB` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
06:807D  00:1FFB   8   8   JML $0080F5       ; The jump already has bank byte zero at $1FFE before the later word clear.
```

### 00:8047

Interpret the variable-size register initialization records.

```asm
; Source    M   X   Instruction       Interpretation
00:8047   8   8   REP #$10          ; Keep byte data and widen the stream and destination indices.
00:8049   8  16   LDX #$8000
00:804C   8  16   LDA $0000,X       ; Read header at DBR:X, starting at $06:8000.
00:804F   8  16   BEQ $00:807A      ; A zero header ends the list at $06:8066.
00:8051   8  16   LSR A             ; Place bit 0 in carry and the target register count in A.
00:8052   8  16   STA $00           ; Hold the remaining register count at DP+$00.
00:8054   8  16   INX
00:8055   8  16   LDA $0000,X
00:8058   8  16   STA $10           ; Assemble low then high destination bytes at DP+$10..11.
00:805A   8  16   INX
00:805B   8  16   LDA $0000,X
00:805E   8  16   STA $11
00:8060   8  16   INX
00:8061   8  16   LDA $0000,X
00:8064   8  16   STA ($10)         ; Send the first payload byte to the register at DBR:($10).
00:8066   8  16   INX
00:8067   8  16   BCC $00:806F      ; An even header skips the second write. Loads, stores, index changes and DEC preserve carry across iterations.
00:8069   8  16   LDA $0000,X
00:806C   8  16   STA ($10)         ; Odd headers perform the second write at the same address, before incrementing it.
00:806E   8  16   INX
00:806F   8  16   LDY $10
00:8071   8  16   INY
00:8072   8  16   STY $10           ; Advance the destination by one register after either one or two writes.
00:8074   8  16   DEC $00
00:8076   8  16   BNE $00:8061      ; Repeat for the remaining registers.
00:8078   8  16   BRA $00:804C      ; X now selects the next header.
```

### 00:807A

Clear low memory and initialize seven separate stack tops.

```asm
; Source    M   X   Instruction       Interpretation
00:807A   8  16   REP #$30          ; Use word widths for the clear.
00:807C  16  16   LDX #$1FE0
00:807F  16  16   STZ $00,X         ; Clear words at DP+$1FE0 through DP+$0000 in reverse, covering bytes $0000..1FE1.
00:8081  16  16   DEX
00:8082  16  16   DEX
00:8083  16  16   BPL $00:807F      ; Stop after X wraps below zero. This range excludes the interrupt stubs.
00:8085  16  16   STZ $1FFE         ; Clear $1FFE..1FFF, preserving the third jump bank of zero.
00:8088  16  16   LDX #$02FF
00:808B  16  16   TXS               ; Set the scheduler stack to $02FF.
00:808C  16  16   SEP #$10          ; Keep 16-bit data with 8-bit indices.
00:808E  16   8   LDX #$00
00:8090  16   8   TXY
00:8091  16   8   LDA $8067,Y       ; Read the next word from $06:8067..8074.
00:8094  16   8   STA $36,X         ; Initialize stack top at DP+$36+X.
00:8096  16   8   INY
00:8097  16   8   INY
00:8098  16   8   TXA
00:8099  16   8   CLC
00:809A  16   8   ADC #$0010        ; Advance to the next 16-byte slot.
00:809D  16   8   TAX
00:809E  16   8   CPX #$70
00:80A0  16   8   BNE $00:8091      ; Stop at X=$70 after seven words. Stack tops are $013F plus $40 per slot through $02BF.
```

### 00:80A2

Seed task zero and invoke the display initializer.

```asm
; Source    M   X   Instruction       Interpretation
00:80A2  16   8   LDA #$0D37
00:80A5  16   8   STA $09D6         ; Write $0D37 as a word at $09D6.
00:80A8  16   8   LDX #$00
00:80AA  16   8   LDA #$81DA        ; Supply the bank-zero entry word for slot zero.
00:80AD  16   8   JSR $81A3         ; Store the entry and runnable state while preserving caller widths.
00:80B0  16   8   JSR $8590         ; The display routine changes both register groups to 8-bit before RTS.
```

### 00:81A3

Install a new task using the caller-supplied entry word and slot offset.

```asm
; Source    M   X   Instruction       Interpretation
00:81A3  16   8   PHP               ; Save P before forcing word stores.
00:81A4  16   8   REP #$20
00:81A6  16   8   STA $32,X         ; Store the bank-zero task entry at $32+X.
00:81A8  16   8   LDA #$0101
00:81AB  16   8   STA $30,X         ; Set both the state and countdown to one.
00:81AD  16   8   PLP               ; Restore the saved width flags, here M16/X8.
```

### 00:81AE

Return on the reset caller path.

```asm
; Source    M   X   Instruction       Interpretation
00:81AE  16   8   RTS               ; Continue at $00:80B0.
```

### 00:8590

Apply display configuration and return with byte widths.

```asm
; Source    M   X   Instruction       Interpretation
00:8590  16   8   REP #$20
00:8592  16   8   STZ $B5           ; Zero the first of six words spanning DP+$B5..C0.
00:8594  16   8   STZ $B7
00:8596  16   8   STZ $B9
00:8598  16   8   STZ $BB
00:859A  16   8   STZ $BD
00:859C  16   8   STZ $BF
00:859E  16   8   SEP #$30          ; Narrow data and indices for the register writes and next caller instruction.
00:85A0   8   8   LDA #$09
00:85A2   8   8   STA $00CF         ; Write $09 at $00CF.
00:85A5   8   8   LDA #$51
00:85A7   8   8   STA $2107         ; The next three stores use $51, $59 and $0A for $2107..2109.
00:85AA   8   8   LDA #$59
00:85AC   8   8   STA $2108
00:85AF   8   8   LDA #$0A
00:85B1   8   8   STA $2109
00:85B4   8   8   STA $00CE         ; Mirror the $2109 value at $00CE.
00:85B7   8   8   LDA #$11
00:85B9   8   8   STA $210B         ; Set $210B to $11.
00:85BC   8   8   LDA #$00
00:85BE   8   8   STA $210C         ; Clear $210C and its copy at $00C7.
00:85C1   8   8   STA $00C7
00:85C4   8   8   RTS
```

### 00:80B3

Enable interrupt scheduling with the initialized vector targets.

```asm
; Source    M   X   Instruction       Interpretation
00:80B3   8   8   LDA #$80
00:80B5   8   8   STA $B4           ; Set DP+$B4 to $80.
00:80B7   8   8   LDA #$B1
00:80B9   8   8   STA $C3           ; Keep a copy of $B1 at DP+$C3.
00:80BB   8   8   STA $4200         ; Write $B1 to $4200.
00:80BE   8   8   JMP $80FB         ; Enter the scheduler with DBR still $06.
```

### 00:80FB

Reset the scheduler stack and admit one pass on the pending byte.

```asm
; Source    M   X   Instruction       Interpretation
00:80FB   8   8   REP #$10          ; Temporarily widen indices for the scheduler stack pointer.
00:80FD   8  16   LDX #$02FF
00:8100   8  16   TXS               ; Discard the previous stack context on this path.
00:8101   8  16   SEP #$30          ; Use byte accesses for the scheduler.
00:8103   8   8   LDA $09CE
00:8106   8   8   BEQ $00:8103      ; Poll $09CE until nonzero.
00:8108   8   8   INC $09CB         ; Increment the pass counter once, then start scanning with slot offset zero.
00:810B   8   8   LDX #$00
```

### 00:810D

Test normal slots and advance by one descriptor.

```asm
; Source    M   X   Instruction       Interpretation
00:810D   8   8   LDA $30,X
00:810F   8   8   CMP #$01
00:8111   8   8   BEQ $00:813C      ; State one starts the task via its entry pointer.
00:8113   8   8   CMP #$02
00:8115   8   8   BNE $00:811B      ; Only state two uses the countdown in a normal slot.
00:8117   8   8   DEC $31,X         ; Decrement the countdown as one byte.
00:8119   8   8   BEQ $00:814B      ; A transition to zero resumes the saved stack.
00:811B   8   8   TXA
00:811C   8   8   CLC
00:811D   8   8   ADC #$10          ; Advance by $10.
00:811F   8   8   TAX
00:8120   8   8   CPX #$60
00:8122   8   8   BEQ $00:812E      ; Offset $60 has a separate rule, before the usual status test.
00:8124   8   8   CPX #$70
00:8126   8   8   BNE $00:810D      ; If the updated offset is not $70, scan the next descriptor.
00:8128   8   8   STZ $09CE         ; Clear the pass gate on the end-of-scan path.
00:812B   8   8   JMP $80FB         ; Wait for the next admitted pass.
```

### 00:812E

Handle the final descriptor at offset $60.

```asm
; Source    M   X   Instruction       Interpretation
00:812E   8   8   STZ $09CE         ; Clear the pending byte before reading the final status.
00:8131   8   8   LDA $30,X
00:8133   8   8   CMP #$01
00:8135   8   8   BEQ $00:813C      ; State one enters a new task as usual.
00:8137   8   8   BCS $00:814B      ; After comparing with one and excluding equality, unsigned values two and higher resume immediately, without decrementing $31+X.
00:8139   8   8   JMP $80FB         ; Status zero returns directly to the wait loop.
```

### 00:813C

Begin a fresh task using its own initial stack.

```asm
; Source    M   X   Instruction       Interpretation
00:813C   8   8   STX $A0           ; Keep the selected descriptor offset in DP+$A0.
00:813E   8   8   LDA #$03
00:8140   8   8   STA $30,X         ; Mark the slot as state three before transferring control.
00:8142   8   8   LDA $37,X
00:8144   8   8   XBA               ; Move the high stack byte into B, then load the low byte.
00:8145   8   8   LDA $36,X
00:8147   8   8   TCS               ; TCS consumes the full 16-bit accumulator pair.
00:8148   8   8   JMP ($0032,X)     ; Program-bank indexed pointer at $00:0032+X. For slot zero, startup wrote $81DA.
```

### 00:814B

Resume a task with the stack pointer recorded on yield.

```asm
; Source    M   X   Instruction       Interpretation
00:814B   8   8   STX $A0
00:814D   8   8   LDA #$03
00:814F   8   8   STA $30,X         ; Mark the slot as state three.
00:8151   8   8   REP #$30
00:8153  16  16   LDA $34,X         ; Read the saved stack pointer at DP+$34+X.
00:8155  16  16   TCS               ; Select that stack.
00:8156  16  16   PLP               ; Restore the yielding status. Subsequent pulls depend on the saved index width.
```

### 00:8157

Resume the byte-width yield path only.

```asm
; Source    M   X   Instruction       Interpretation
00:8157   8   8   PLY               ; Pop Y and X in reverse push order for an 8-bit caller.
00:8158   8   8   PLX
00:8159   8   8   RTS               ; Return through the saved call frame.
```

### 00:8162

Yield for one scheduler countdown from the byte-width startup task.

```asm
; Source    M   X   Instruction       Interpretation
00:8162   8   8   PHX               ; Save X, Y and P on this task stack.
00:8163   8   8   PHY
00:8164   8   8   PHP
00:8165   8   8   REP #$20
00:8167  16   8   SEP #$10
00:8169  16   8   LDA #$0102        ; Build state two and countdown one in a single word.
00:816C  16   8   BRA $00:8178      ; Share the saved-stack path.
```

### 00:8178

Save the yielding task and continue scanning.

```asm
; Source    M   X   Instruction       Interpretation
00:8178  16   8   LDX $A0           ; Recover the active slot offset.
00:817A  16   8   STA $30,X         ; Write the combined state and countdown.
00:817C  16   8   TSC
00:817D  16   8   STA $34,X         ; Save the pointer to the stack containing P, Y, X and the return address.
00:817F  16   8   SEP #$30
00:8181   8   8   BRA $00:811B      ; Advance to the next descriptor with byte widths.
```

### 00:81DA

The first task enters via the freshly installed pointer.

```asm
; Source    M   X   Instruction       Interpretation
00:81DA   8   8   LDY #$20          ; Supply Y=$20 on first entry.
00:81DC   8   8   JSR $B47A         ; This helper can itself yield while waiting for the worker in the last slot. Its terminator path returns at $00:B4FE with byte widths.
00:81DF   8   8   JSR $8162         ; Yield with a countdown of one after the helper returns.
```

### 00:B47A

Use the initial selector to queue work and wait for the last task slot.

```asm
; Source    M   X   Instruction       Interpretation
00:B47A   8   8   REP #$20          ; Keep 8-bit indices while reading words.
00:B47C  16   8   STZ $F9
00:B47E  16   8   LDA $F3C3,Y       ; With DBR=$06 and Y=$20, read the word at $06:F3E3.
00:B481  16   8   STA $10           ; The resulting DP+$10 pointer is $F505 on this call.
00:B483  16   8   LDY #$00
00:B485  16   8   LDX $A4
00:B487  16   8   LDA ($10),Y       ; Load the indexed word and keep only the low byte as the record selector.
00:B489  16   8   INY
00:B48A  16   8   AND #$00FF
00:B48D  16   8   CMP #$00FF
00:B490  16   8   BEQ $00:B4FA      ; A selector of $FF branches to the return path.
00:B492  16   8   SEP #$20
00:B494   8   8   STA $98           ; The first selector at $06:F505 is $0F. Store it at DP+$98.
00:B496   8   8   REP #$20
00:B498  16   8   JSR $B711         ; Set up a helper task at offset $60.
00:B49B  16   8   JSR $8162         ; Yield with M16/X8 here. The same fixed-width pushes precede REP #$20 as in the M8/X8 example.
00:B49E  16   8   LDA $F5
00:B4A0  16   8   BNE $00:B49B      ; Yield again until the full word at DP+$F5 is zero.
```

### 00:B4FA

Return from the selector loop on its terminator.

```asm
; Source    M   X   Instruction       Interpretation
00:B4FA  16   8   SEP #$20          ; Restore byte data width.
00:B4FC   8   8   STX $A4           ; Store the queue cursor at DP+$A4.
00:B4FE   8   8   RTS               ; Return to the caller at $00:81DF for the first startup invocation.
```

### 00:B711

Install a bank-zero worker in the seventh task slot.

```asm
; Source    M   X   Instruction       Interpretation
00:B711  16   8   PHX               ; Preserve the caller indices, P and direct page.
00:B712  16   8   PHY
00:B713  16   8   PHP
00:B714  16   8   PHD
00:B715  16   8   REP #$20
00:B717  16   8   SEP #$10
00:B719  16   8   LDA #$0000
00:B71C  16   8   TCD               ; Use direct page zero when setting up the new slot.
00:B71D  16   8   LDA #$B730        ; Load worker entry word $B730.
00:B720  16   8   LDX #$60          ; Offset $60 selects the special final descriptor.
00:B722  16   8   JSR $81A3         ; Use the same task installer as reset.
00:B725  16   8   SEP #$20
00:B727   8   8   LDA #$01
00:B729   8   8   STA $F5           ; Set only the low byte of the wait word to one.
00:B72B   8   8   PLD
00:B72C   8   8   PLP               ; Restore M16/X8 for this caller.
```

### 00:B72D

Return to the word-width waiting loop.

```asm
; Source    M   X   Instruction       Interpretation
00:B72D  16   8   PLY               ; The restored index width matches the saved X and Y bytes.
00:B72E  16   8   PLX
00:B72F  16   8   RTS               ; Continue at $00:B49B.
```

### 00:B730

Worker entry and the two selector-index calculations.

```asm
; Source    M   X   Instruction       Interpretation
00:B730   8   8   REP #$30          ; Begin with byte widths from fresh dispatch, then widen both register groups.
00:B732  16  16   LDA #$0000
00:B735  16  16   TCD               ; Reset the direct page.
00:B736  16  16   LDA $98
00:B738  16  16   AND #$00FF        ; Isolate the selector byte for the first index.
00:B73B  16  16   STA $00
00:B73D  16  16   ASL A
00:B73E  16  16   TAX               ; X is twice the selector.
00:B73F  16  16   ASL A
00:B740  16  16   ADC $98           ; The second shift leaves carry clear. Add the full $98 word to four times its low byte. A zero $99 gives a five-byte record stride.
00:B742  16  16   TAY
00:B743  16  16   LDA $F9
00:B745  16  16   STA $7F8000,X     ; Write the $F9 word into the table at $7F:8000 plus twice the selector.
00:B749  16  16   TYX
00:B74A  16  16   LDA $F732,X       ; Read the record offset into Y using the second index.
00:B74D  16  16   TAY
00:B74E  16  16   LDA $F733,X
00:B751  16  16   STA $F7           ; Save the overlapping word at +1 into $F7..F8.
00:B753  16  16   STZ $F6           ; Clear $F6..F7, retaining only the high byte at $F8 from the preceding read.
00:B755  16  16   LDA $F735,X
00:B758  16  16   STA $FB           ; Store the word at +3 at DP+$FB.
```

## Sources

- `docs/parity/x23-movies/README.md`
- `EnemyExtractor/Cpu65816.cs`
- `tools/parity/test_native_matrix_pair.py`

## Open questions

- Analysis is static on the pinned X3 revision. Interrupt timing, hardware effects, stack high-water marks and exact task completion relative to video frames require runtime observation.
- The $7Fxx writes and the separate copy to $7E:26A0 are recorded without interpreting the device protocol or the copied payload. The review follows task zero through its handoff to the last slot. Later startup actions and the full transfer queue are outside scope.
- The JML stubs are shown at their ROM source addresses. Actual execution uses low WRAM mirrors, and interrupted register widths can differ from the illustrative 8/8 decode without changing these fixed-width opcodes.
