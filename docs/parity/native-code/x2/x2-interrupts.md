# X2 — NMI frame handshake and two-port joypad latches

On the checked X2 ROM, reset copies $08:8000..85DD to $7E:2000..25DD and installs a JML $7E:2000 stub at the native NMI vector target $00:1FEF. Blocks use ROM source addresses. For code in this copy, subtract $6000 from the source offset and select bank $7E to recover the execution PC. Relative targets printed in bank $08 map the same way. NMI counts entries at $09CF. The request byte $09CE and second gate $09D0 can suppress frame work, yet the returning NMI path still posts $FF to $09CE and calls the two-port reader. Track the controller samples separately from the $09CC logic counter in XSharp. A separate IRQ configuration repoints the WRAM interrupt stub to $7E:2468 and calls the same reader on odd $1FDA phases. It enables H/V IRQ and auto-read with NMI disabled. The two call sites alone do not imply two samples per video interval.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| WRAM $7E:0000 | +$09CE | 1 | Pending frame byte. The scheduler polls it at $00:8100 and clears it at $00:812B before checking slot $60. An empty slot returns via $00:8136, bypassing the additional clear at $00:8125 when the scan reaches $70. The NMI posts $FF even if this byte was already set. | `08:8027`, `08:8034`, `08:8303`, `08:848F` |
| WRAM $7E:0000 | +$09CF | 1 | Interrupt count, incremented modulo 256 before work selection. This is distinct from the logic count at $09CC. | `08:8014` |
| WRAM $7E:0000 | +$09D0 | 1 | Secondary work gate. Any set bit can block the gated call. The common NMI tail clears it. | `08:802A`, `08:8037`, `08:8306` |
| WRAM $7E:0000 | +$1F63 | 1 | Any nonzero value bypasses the first port triple. The 16-bit load also touches the adjacent byte, discarded by the mask. | `08:85A1`, `08:85A4` |
| WRAM $7E:0000 | +$00A8 | 2 | Port 1 held mask. If enabled, valid words use bits 4..15. Any set bit in the low nibble replaces the entire word with zero. | `08:85A9`, `08:85B9`, `08:85BE` |
| WRAM $7E:0000 | +$00AA | 2 | Last held word before this enabled port 1 poll. | `08:85AB`, `08:85BC` |
| WRAM $7E:0000 | +$00AC | 2 | Port 1 rising edges since the preceding enabled poll. Bypassing this port also preserves this word. | `08:85C0` |
| WRAM $7E:0000 | +$00AE | 2 | Port 2 held mask after identical validation of bits 0..3, refreshed even on the first-port bypass. | `08:85C2`, `08:85D2`, `08:85D7` |
| WRAM $7E:0000 | +$00B0 | 2 | Port 2 held word saved before replacement. | `08:85C4`, `08:85D5` |
| WRAM $7E:0000 | +$00B2 | 2 | Port 2 rising edges, current AND complement of previous. | `08:85D9` |
| I/O mirrors $00:0000 or $06:0000 | +$4212 | 1 | HVBJOY bit 0 reports automatic read busy. The poll spins while the bit is set. | `08:8596` |
| I/O mirrors $00:0000 or $06:0000 | +$4218 | 2 | JOY1L/H. The first read is unconditional and discarded. The second read supplies the actual enabled sample. | `08:859E`, `08:85AD` |
| I/O mirrors $00:0000 or $06:0000 | +$421A | 2 | JOY2L/H. The second port is read independently of $1F63. | `08:85C6` |
| WRAM $7E:0000 | +$09D1 | 1 | Unscaled byte offset for JMP ($22F2,X) when $09D5 is zero. Three consecutive words occupy offsets 0, 2 and 4. The selector has no local bounds check. | `08:82EC`, `08:82EF` |
| WRAM $7E:0000 | +$09D2 | 1 | Display path state cleared by the offset 0 prefix and set to $80 by offset 4. Offset 2 skips the clear. | `08:82F8`, `08:8356` |
| WRAM $7E:0000 | +$09D5 | 1 | A nonzero byte selects table offset 4 directly and skips the $C3 write to $4200. | `08:82E2`, `08:82E5` |
| WRAM $7E:0000 | +$00C4 | 1 | Channel enable mask written to $420C. Any enabled channel also triggers the 80-byte block copy on the shared path. | `08:8314`, `08:8316`, `08:8319` |
| WRAM $7E:0000 | +$0952 | 80 | Source of the conditional low-WRAM copy. MVN uses the word in X as the first source byte offset. | `08:831D`, `08:8323`, `08:8326` |
| WRAM $7E:0000 | +$0902 | 80 | Destination of the same forward copy, ending at $0951 inclusive. | `08:8320`, `08:8323`, `08:8326` |
| WRAM $7E:0000 | +$1FF4 | 3 | Little-endian IRQ JML operand following the opcode at $1FF3. The bank 07 code replaces the low word as separate byte stores and retains bank $7E. | `07:8037`, `07:803C` |
| WRAM $7E:0000 | +$1FDA | 1 | IRQ phase, incremented once per completed handler. Entry bit 0 clear increments $09CE. Entry bit 0 set polls both ports subject to the JOY1 override. | `07:804F`, `08:847D`, `08:8482`, `08:84DA`, `08:84DD` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:8025` | `E0 22` | `7E` | `7E:22E0` | `08:8024` | JSR from NMI into the frame selector at ROM $08:82E0. |
| `08:8030` | `C3 23` | `7E` | `7E:23C3` | `08:802F` | Gated subroutine beginning at ROM $08:83C3. |
| `08:803B` | `96 25` | `7E` | `7E:2596` | `08:803A` | Two-port latch helper at ROM $08:8596, reached after posting the signal. |
| `08:82F2` | `F8 22` | `7E` | `7E:22F8` | `08:82EF` | First word at $7E:22F2. Offset 0 enters ROM $08:82F8 to reset timing. |
| `08:82F4` | `32 23` | `7E` | `7E:2332` | `08:82EF` | Offset 2 enters ROM $08:8332, a branch directly to the shared gate. |
| `08:82F6` | `3F 23` | `7E` | `7E:233F` | `08:82EF` | Offset 4 enters ROM $08:833F. Nonzero $09D5 explicitly selects it. |
| `08:830C` | `43 20` | `7E` | `7E:2043` | `08:830B` | Gated display transfers starting at ROM $08:8043. |
| `08:830F` | `9D 21` | `7E` | `7E:219D` | `08:830E` | Transfer helper at ROM $08:819D. |
| `08:8312` | `88 23` | `7E` | `7E:2388` | `08:8311` | Optional VRAM transfer starting at ROM $08:8388. |
| `08:8340` | `43 20` | `7E` | `7E:2043` | `08:833F` | Offset 4 calls the same first helper without testing $09CE and $09D0 first. |
| `08:8343` | `9D 21` | `7E` | `7E:219D` | `08:8342` | Offset 4 calls the same second helper. |
| `00:882E` | `00 80 07` | encoded | `07:8000` | `00:882D` | Long call to the bank 07 path that rewrites the IRQ target word. |
| `08:84C3` | `96 25` | `7E` | `7E:2596` | `08:84C2` | The odd IRQ phase reaches the same two-port reader as the NMI. |
| `08:84C8` | `5B 25` | `7E` | `7E:255B` | `08:84C7` | Conditional VRAM transfer, source $08:855B. |
| `08:84CB` | `F4 24` | `7E` | `7E:24F4` | `08:84CA` | Conditional palette transfer, source $08:84F4. |
| `08:84CE` | `1E 25` | `7E` | `7E:251E` | `08:84CD` | Scroll register writes, source $08:851E. |
| `00:882B` | `2D 88` | `00` | `00:882D` | `00:881F` | Third word of the bank 00 dispatch table. Offset 4 reaches the wrapper calling $07:8000. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:8000

Enter NMI in the relocated copy and test the pending frame flags.

Executed from `7E:2000` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8000  7E:2000   8   8   REP #$38          ; Entry widths depend on interrupted code. REP clears decimal mode and selects 16-bit A, X and Y before the first push. The initial 8/8 listing is representative.
08:8002  7E:2002  16  16   PHA               ; Save full A, X, Y, D and DB in this order.
08:8003  7E:2003  16  16   PHX
08:8004  7E:2004  16  16   PHY
08:8005  7E:2005  16  16   PHD
08:8006  7E:2006  16  16   PHB
08:8007  7E:2007  16  16   LDA #$0000
08:800A  7E:200A  16  16   TCD               ; Set D to zero so the joypad pairs use low WRAM at $00:00A8..00B3.
08:800B  7E:200B  16  16   SEP #$30          ; Use byte registers for the NMI body.
08:800D  7E:200D   8   8   LDA #$06
08:800F  7E:200F   8   8   PHA
08:8010  7E:2010   8   8   PLB               ; DB = $06 exposes low WRAM and I/O. A later MVN can leave DB = $00, which mirrors both ranges too.
08:8011  7E:2011   8   8   STZ $1E18         ; Clear the byte at $1E18 before counting this entry.
08:8014  7E:2014   8   8   INC $09CF         ; Increment the byte at $09CF on every entry, before the work gates.
08:8017  7E:2017   8   8   LDA $4210         ; Read RDNMI to acknowledge the NMI flag.
08:801A  7E:201A   8   8   LDA #$01
08:801C  7E:201C   8   8   STA $4200         ; Set NMITIMEN to $01, keeping automatic joypad reads enabled while interrupt enables are clear.
08:801F  7E:201F   8   8   LDA #$80
08:8021  7E:2021   8   8   STA $2100         ; Set INIDISP bit 7 for forced blank.
08:8024  7E:2024   8   8   JSR $22E0         ; Call $7E:22E0 to select one of the display paths before checking the gates again.
08:8027  7E:2027   8   8   LDA $09CE         ; Read the pending byte polled by the main loop at $00:8100 and cleared at $00:8125.
08:802A  7E:202A   8   8   ORA $09D0         ; Combine with the second gate at $09D0.
08:802D  7E:202D   8   8   BNE $08:8032      ; A nonzero result skips this call. Both paths reach the post and input read.
08:802F  7E:202F   8   8   JSR $23C3         ; Call $7E:23C3 when both bytes are zero. Entry forces byte widths before comparing the $09D4 and $09D3 cursors.
```

### 08:8032

Post the frame signal and sample inputs.

Executed from `7E:2032` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8032  7E:2032   8   8   LDA #$FF
08:8034  7E:2034   8   8   STA $09CE         ; Replace $09CE with $FF, including when a prior signal is still pending.
08:8037  7E:2037   8   8   STZ $09D0         ; Clear the second gate before polling either controller.
08:803A  7E:203A   8   8   JSR $2596         ; Call $7E:2596. Its REP #$30 remains in force on return, making the saved register pulls word-sized.
```

### 08:803D

Restore the interrupted context after the reader returns.

Executed from `7E:203D` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:803D  7E:203D  16  16   PLB               ; Restore the one-byte data bank and the two-byte direct page in reverse save order.
08:803E  7E:203E  16  16   PLD
08:803F  7E:203F  16  16   PLY               ; Pull full Y, X and A with 16-bit widths.
08:8040  7E:2040  16  16   PLX
08:8041  7E:2041  16  16   PLA
08:8042  7E:2042  16  16   RTI               ; RTI restores the interrupted status, PC and native program bank.
```

### 08:82E0

Select the relocated frame routine by a byte offset into a word table.

Executed from `7E:22E0` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:82E0  7E:22E0   8   8   LDX #$04          ; Default to the third entry at byte offset 4.
08:82E2  7E:22E2   8   8   LDA $09D5
08:82E5  7E:22E5   8   8   BNE $08:82EF      ; A nonzero $09D5 forces offset 4, bypassing the $C3 restore and the $09D1 selector.
08:82E7  7E:22E7   8   8   LDA $C3
08:82E9  7E:22E9   8   8   STA $4200         ; Restore NMITIMEN from the byte at $C3.
08:82EC  7E:22EC   8   8   LDX $09D1         ; Load the byte offset directly without multiplying or checking bounds.
08:82EF  7E:22EF   8   8   JMP ($22F2,X)     ; JMP ($22F2,X) fetches the word from program bank $7E. The three entries precede code at $7E:22F8 and their RTS returns directly to $7E:2027.
```

### 08:82F8

Offset 0 initializes timing, then shares the work gate with offset 2.

Executed from `7E:22F8` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:82F8  7E:22F8   8   8   STZ $09D2         ; Clear $09D2 on this entry.
08:82FB  7E:22FB   8   8   LDA #$60
08:82FD  7E:22FD   8   8   STA $4207         ; Set the low horizontal timer byte to $60.
08:8300  7E:2300   8   8   STA $4209         ; Set the low vertical timer byte to $60.
08:8303  7E:2303   8   8   LDA $09CE         ; Offset 2 branches directly here, retaining its previous timing settings.
08:8306  7E:2306   8   8   ORA $09D0
08:8309  7E:2309   8   8   BNE $08:832B      ; Skip the three transfer calls and the $C4 work if either $09CE or $09D0 is nonzero.
08:830B  7E:230B   8   8   JSR $2043         ; Call the routine beginning at $08:8043, which programs channel 0 for OAM.
08:830E  7E:230E   8   8   JSR $219D         ; Call the transfer path beginning at $08:819D.
08:8311  7E:2311   8   8   JSR $2388         ; Call $7E:2388, guarded by $1F67.
```

### 08:8314

Publish HDMA enables and conditionally copy 80 bytes in low WRAM.

Executed from `7E:2314` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8314  7E:2314   8   8   LDA $C4
08:8316  7E:2316   8   8   STA $420C         ; Publish $C4 to HDMAEN. STA preserves Z from the load.
08:8319  7E:2319   8   8   BEQ $08:832B      ; When the mask is zero, skip the block move.
08:831B  7E:231B   8   8   REP #$30          ; Use word offsets and a word count for MVN.
08:831D  7E:231D  16  16   LDX #$0952
08:8320  7E:2320  16  16   LDY #$0902
08:8323  7E:2323  16  16   LDA #$004F        ; The A register holds the byte count minus one.
08:8326  7E:2326  16  16   MVN $00,$00       ; Copy $00:0952..09A1 to $00:0902..0951 ascending. MVN leaves DB set to destination bank $00.
08:8329  7E:2329  16  16   SEP #$30          ; Restore byte widths.
```

### 08:832B

Restore INIDISP on both shared paths.

Executed from `7E:232B` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:832B  7E:232B   8   8   LDA $B4
08:832D  7E:232D   8   8   STA $2100         ; Publish the brightness and blanking byte at $B4 to INIDISP.
08:8330  7E:2330   8   8   BRA $08:8334      ; Branch around the offset 2 trampoline.
```

### 08:8332

Enter the shared gate without resetting the timer bytes.

Executed from `7E:2332` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8332  7E:2332   8   8   BRA $08:8303      ; Table offset 2 branches back to the $09CE test at $7E:2303.
```

### 08:8334

Restore the main and sub screen masks, then return to NMI.

Executed from `7E:2334` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8334  7E:2334   8   8   LDA $C1
08:8336  7E:2336   8   8   STA $212C         ; Write $C1 to TM.
08:8339  7E:2339   8   8   LDA $C2
08:833B  7E:233B   8   8   STA $212D         ; Write $C2 to TS.
08:833E  7E:233E   8   8   RTS               ; The dispatch used JMP, so RTS returns to $7E:2027.
```

### 08:833F

Offset 4 runs its own display setup before the common NMI tail.

Executed from `7E:233F` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:833F  7E:233F   8   8   JSR $2043         ; Call $7E:2043 without the pair of gates used at $7E:2303.
08:8342  7E:2342   8   8   JSR $219D         ; Call $7E:219D, omitting the shared path's $7E:2388 call.
08:8345  7E:2345   8   8   LDA #$B1
08:8347  7E:2347   8   8   STA $4200         ; Write $B1 to NMITIMEN, enabling NMI, H/V timing and automatic controller reads.
08:834A  7E:234A   8   8   LDA #$0F
08:834C  7E:234C   8   8   STA $2100         ; Set INIDISP to brightness $0F with forced blank clear.
08:834F  7E:234F   8   8   LDA #$04
08:8351  7E:2351   8   8   STA $212C         ; Set main screen mask $04.
08:8354  7E:2354   8   8   LDA #$80
08:8356  7E:2356   8   8   STA $09D2         ; Store $80 in the byte cleared on the offset 0 path.
08:8359  7E:2359   8   8   LDA #$88
08:835B  7E:235B   8   8   STA $4207         ; Set low horizontal timer byte $88.
08:835E  7E:235E   8   8   LDA #$47
08:8360  7E:2360   8   8   STA $4209         ; Set low vertical timer byte $47.
08:8363  7E:2363   8   8   STZ $210D         ; The following six pairs of zero writes cover BG1 through BG3 horizontal and vertical offsets.
08:8366  7E:2366   8   8   STZ $210D
08:8369  7E:2369   8   8   STZ $210E
08:836C  7E:236C   8   8   STZ $210E
08:836F  7E:236F   8   8   STZ $210F
08:8372  7E:2372   8   8   STZ $210F
08:8375  7E:2375   8   8   STZ $2110
08:8378  7E:2378   8   8   STZ $2110
08:837B  7E:237B   8   8   STZ $2111
08:837E  7E:237E   8   8   STZ $2111
08:8381  7E:2381   8   8   STZ $2112
08:8384  7E:2384   8   8   STZ $2112
08:8387  7E:2387   8   8   RTS               ; Return to the common NMI tail, where the $09CE and $09D0 gate still applies.
```

### 08:8596

Wait for auto-read completion and test the first port override.

Executed from `7E:2596` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8596  7E:2596   8   8   LDA $4212         ; Read HVBJOY as a byte. LSR puts auto-read busy bit 0 in carry.
08:8599  7E:2599   8   8   LSR A
08:859A  7E:259A   8   8   BCS $08:8596      ; Loop at $7E:2596 while busy.
08:859C  7E:259C   8   8   REP #$30          ; Use 16-bit A and index registers for both input triples through RTS.
08:859E  7E:259E  16  16   LDA $4218         ; Read JOY1 once even if the first port is gated. The next load discards this word.
08:85A1  7E:25A1  16  16   LDA $1F63         ; Read $1F63 and $1F64 together.
08:85A4  7E:25A4  16  16   AND #$00FF        ; Only the byte at $1F63 controls the branch.
08:85A7  7E:25A7  16  16   BNE $08:85C2      ; When nonzero, bypass every update to $A8, $AA and $AC. Port 2 still updates.
```

### 08:85A9

Retain previous JOY1, validate the new sample and compute button presses.

Executed from `7E:25A9` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:85A9  7E:25A9  16  16   LDA $A8
08:85AB  7E:25AB  16  16   STA $AA           ; Save the old held word as previous before replacing it.
08:85AD  7E:25AD  16  16   LDA $4218         ; Read JOY1 again. This is the sample used for the first port.
08:85B0  7E:25B0  16  16   TAX
08:85B1  7E:25B1  16  16   AND #$000F        ; Inspect the low nibble while X retains the original word.
08:85B4  7E:25B4  16  16   BEQ $08:85B9      ; Accept the complete raw word in X only if bits 0..3 are all clear.
08:85B6  7E:25B6  16  16   LDX #$0000        ; Discard the entire sample on a nonzero low nibble.
08:85B9  7E:25B9  16  16   STX $A8           ; Store the accepted held mask or zero.
08:85BB  7E:25BB  16  16   TXA
08:85BC  7E:25BC  16  16   EOR $AA           ; Compute changes by XOR with the saved previous mask.
08:85BE  7E:25BE  16  16   AND $A8           ; Retain only changed bits set in the new word.
08:85C0  7E:25C0  16  16   STA $AC           ; Replace the press mask on each enabled poll, including polls producing zero.
```

### 08:85C2

Always process JOY2 with the same low-nibble filter and edge rule.

Executed from `7E:25C2` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:85C2  7E:25C2  16  16   LDA $AE
08:85C4  7E:25C4  16  16   STA $B0           ; Shift the previous held word into $B0 even if JOY1 was bypassed.
08:85C6  7E:25C6  16  16   LDA $421A         ; Read the second port as a little-endian word.
08:85C9  7E:25C9  16  16   TAX
08:85CA  7E:25CA  16  16   AND #$000F
08:85CD  7E:25CD  16  16   BEQ $08:85D2      ; Accept the original word when its low nibble is zero.
08:85CF  7E:25CF  16  16   LDX #$0000        ; Otherwise substitute zero for the entire second-port word.
08:85D2  7E:25D2  16  16   STX $AE           ; Write the new held mask to $AE.
08:85D4  7E:25D4  16  16   TXA
08:85D5  7E:25D5  16  16   EOR $B0           ; Form the changed bits against the previous second-port value.
08:85D7  7E:25D7  16  16   AND $AE
08:85D9  7E:25D9  16  16   STA $B2           ; Write (previous XOR current) AND current at $B2.
08:85DB  7E:25DB  16  16   RTS               ; Return with both register widths still 16 bits.
```

### 00:881D

Dispatch an indirect call by a byte offset stored at $38.

```asm
; Source    M   X   Instruction       Interpretation
00:881D   8   8   LDX $38           ; Load the index used by the program-bank call. The following table begins at $00:8827.
00:881F   8   8   JSR ($8827,X)     ; Offset 4 uses the third word at $00:882B. No local test determines when this value is reached.
```

### 00:882D

Locate the bank 07 setup called by the $00:8827 table's third entry.

```asm
; Source    M   X   Instruction       Interpretation
00:882D   8   8   JSL $078000       ; The entry at $00:882B contains $882D. Its long call reaches setup code with byte operands at $07:8000.
```

### 07:8035

Retarget the installed IRQ stub and initialize the alternating timer.

```asm
; Source    M   X   Instruction       Interpretation
07:8035   8   8   LDA #$68          ; The $07:8000 path uses byte immediates for independent low and high writes. The later REP #$20 at $07:8078 introduces word stores.
07:8037   8   8   STA $1FF4         ; Patch the low target byte of the JML at $00:1FF3. Reset copied it from $06:8079, and the native IRQ vector at $00:FFEE holds $1FF3.
07:803A   8   8   LDA #$24
07:803C   8   8   STA $1FF5         ; Patch the high byte. With bank $7E unchanged at $1FF6 the target becomes $7E:2468, copied from $08:8468.
07:803F   8   8   LDA #$FF
07:8041   8   8   STA $4207         ; Initialize the horizontal timer to $00FF with the following high byte clear.
07:8044   8   8   STZ $4208
07:8047   8   8   LDA #$20
07:8049   8   8   STA $4209         ; Initialize the vertical timer to $0020 with the following high byte clear.
07:804C   8   8   STZ $420A
07:804F   8   8   STZ $1FDA         ; Start in the even phase.
07:8052   8   8   LDA #$31
07:8054   8   8   STA $4200         ; Write $31 to NMITIMEN for H/V IRQ and auto-read, leaving NMI disabled. CPU interrupt acceptance is separate.
```

### 08:8468

Acknowledge the alternate IRQ and handle the even phase.

Executed from `7E:2468` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8468  7E:2468   8   8   REP #$30          ; REP forces 16-bit saves regardless of incoming widths. The listing uses 8/8 for the instruction before widths are known.
08:846A  7E:246A  16  16   PHA
08:846B  7E:246B  16  16   PHB
08:846C  7E:246C  16  16   PHD
08:846D  7E:246D  16  16   PHX
08:846E  7E:246E  16  16   PHY
08:846F  7E:246F  16  16   CLD
08:8470  7E:2470  16  16   LDA #$0000
08:8473  7E:2473  16  16   TCD               ; Restore the same zero-based direct page used by the NMI reader.
08:8474  7E:2474  16  16   SEP #$30          ; Switch to bytes before selecting data bank $06.
08:8476  7E:2476   8   8   LDA #$06
08:8478  7E:2478   8   8   PHA
08:8479  7E:2479   8   8   PLB
08:847A  7E:247A   8   8   LDA $4211         ; Read TIMEUP to acknowledge the timer IRQ.
08:847D  7E:247D   8   8   LDA $1FDA
08:8480  7E:2480   8   8   AND #$01
08:8482  7E:2482   8   8   BNE $08:8494      ; Odd $1FDA selects the input and display phase.
08:8484  7E:2484   8   8   BIT $4212         ; BIT copies HVBJOY bit 6 to V.
08:8487  7E:2487   8   8   BVC $08:8484      ; Wait for horizontal blank on the even phase.
08:8489  7E:2489   8   8   LDA $00B4
08:848C  7E:248C   8   8   STA $2100         ; Restore INIDISP from $00B4.
08:848F  7E:248F   8   8   INC $09CE         ; Increment the same pending byte that NMI overwrites with $FF. This instruction wraps modulo 256.
08:8492  7E:2492   8   8   BRA $08:84D0      ; Skip the joypad call and rearm the timer.
```

### 08:8494

Odd IRQ phases refresh display registers and use the common two-port reader.

Executed from `7E:2494` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8494  7E:2494   8   8   BIT $4212
08:8497  7E:2497   8   8   BVC $08:8494      ; Wait on HVBJOY bit 6 before forcing blank.
08:8499  7E:2499   8   8   LDA #$80
08:849B  7E:249B   8   8   STA $2100         ; Write $80 to INIDISP.
08:849E  7E:249E   8   8   LDA $00C1
08:84A1  7E:24A1   8   8   STA $212C         ; Write the main screen mask, followed by the sub screen mask.
08:84A4  7E:24A4   8   8   LDA $00C2
08:84A7  7E:24A7   8   8   STA $212D
08:84AA  7E:24AA   8   8   LDA $00CF
08:84AD  7E:24AD   8   8   STA $2105         ; Publish BG mode from $00CF.
08:84B0  7E:24B0   8   8   LDA $00CB
08:84B3  7E:24B3   8   8   STA $2132         ; Publish the fixed color byte.
08:84B6  7E:24B6   8   8   LDA $00CE
08:84B9  7E:24B9   8   8   STA $2109         ; Publish the BG3 tilemap setting.
08:84BC  7E:24BC   8   8   LDA $00C7
08:84BF  7E:24BF   8   8   STA $210C         ; Publish the BG3/BG4 character base setting.
08:84C2  7E:24C2   8   8   JSR $2596         ; Call the identical $7E:2596 helper. It waits for auto-read and returns with both register widths set to 16.
```

### 08:84C5

Return to byte mode and run the odd-phase transfers.

Executed from `7E:24C5` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:84C5  7E:24C5  16  16   SEP #$30          ; Undo the reader's word widths before the display calls.
08:84C7  7E:24C7   8   8   JSR $255B         ; Conditional VRAM transfer gated by $1FDB.
08:84CA  7E:24CA   8   8   JSR $24F4         ; Conditional palette transfer gated by $A1.
08:84CD  7E:24CD   8   8   JSR $251E         ; Restore BG scroll register pairs.
```

### 08:84D0

Rearm the timer for the next phase and restore interrupted registers.

Executed from `7E:24D0` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:84D0  7E:24D0   8   8   LDA #$80
08:84D2  7E:24D2   8   8   STA $4207         ; Set the horizontal timer to $0080 with the high byte clear.
08:84D5  7E:24D5   8   8   STZ $4208
08:84D8  7E:24D8   8   8   LDX #$0E          ; Default to vertical timer $000E.
08:84DA  7E:24DA   8   8   INC $1FDA         ; Increment the phase byte before selecting the next vertical timer.
08:84DD  7E:24DD   8   8   LDA $1FDA
08:84E0  7E:24E0   8   8   AND #$01
08:84E2  7E:24E2   8   8   BEQ $08:84E6      ; Keep $0E when the new phase is even.
08:84E4  7E:24E4   8   8   LDX #$BE          ; Use $BE when the new phase is odd.
08:84E6  7E:24E6   8   8   STX $4209         ; Write the selected vertical timer and clear its high byte.
08:84E9  7E:24E9   8   8   STZ $420A
08:84EC  7E:24EC   8   8   REP #$30          ; Restore the register widths used by the IRQ save sequence.
08:84EE  7E:24EE  16  16   PLY
08:84EF  7E:24EF  16  16   PLX
08:84F0  7E:24F0  16  16   PLD
08:84F1  7E:24F1  16  16   PLB
08:84F2  7E:24F2  16  16   PLA
08:84F3  7E:24F3  16  16   RTI               ; Return from the timer IRQ.
```

## Sources

- `docs/parity/x23-movies/README.md`
- `MegaEDXCore/Research/mmx2-usa-runtime.json`
- `EnemyExtractor/Cpu65816.cs`

## Open questions

- Static flow only. No interrupt timing, skipped frames, input latency or gameplay parity was measured. The frame and logic counters can diverge, as independently documented in the X2 clock report.
- The selectors' producers and the source of $1F63 were not traced. A skipped first-port poll leaves all three latch words untouched by this helper. Other writers may still update them.
- The alternate IRQ path depends on the installed WRAM stub, active timer settings and CPU interrupt state. Its runtime duration and the game modes using it were not established. No sampling cadence follows solely from the two call sites.
- The gates are conditional on the selected path and on subroutines returning. Transfer payloads, the gated $7E:23C3 command routine and timing within blanking were not exhaustively reviewed.
- For address precision, docs/parity/x23-movies/README.md line 357 cites $08:8032, which loads $FF, while $08:8034 performs the store to $09CE.
