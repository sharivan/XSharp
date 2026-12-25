# X3 — Relocated NMI and IRQ dispatch, frame gates and controller sampling

The native interrupt vectors at $00:FFEA and $00:FFEE select $00:1FF3 and $00:1FF7. The stubs installed from $06:8075 and $06:8079 jump to $7E:2000 and $7E:23C0. Boot copies the code from $08:8000 to $7E:2000, so these ROM labels identify the source bytes, while short calls and indexed jumps execute in bank $7E. Both handlers normalize widths with REP #$38 regardless of the interrupted task. The NMI increments $09CF before testing the pending-task byte $09CE. On ordinary display paths either $09CE or $09D0 can suppress transfers. The alternate display path programs a split with a sign-bit IRQ selector. All returning NMI paths set $09CE to $FF, clear $09D0 and poll the pads. In XSharp a repeated task counter therefore cannot be used to suppress controller history updates. This static reading explains how input can change without another task pass, as observed in the existing X3 movie notes.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM ($7E:0000) | +$09CE | 1 | Task request. A nonzero previous value inhibits the common display transfers and the later service. NMI writes $FF on every path, including a repeated request. | `08:8027`, `08:8034`, `08:8303` |
| Low WRAM ($7E:0000) | +$09CF | 1 | Video-interrupt count in units of NMI entries, modulo 256. It advances before the display or service tests. | `08:8014` |
| Low WRAM ($7E:0000) | +$09D0 | 1 | Additional inhibit byte ORed with $09CE at both gates. Cleared by NMI and by the IRQ zero and sign-bit paths. | `08:802A`, `08:8037`, `08:8306`, `08:83E7`, `08:83F6` |
| Low WRAM ($7E:0000) | +$09D1 | 1 | NMI display table byte offset if $09D5 is zero. The three aligned offsets are $00, $02 and $04. | `08:82EC`, `08:82EF` |
| Low WRAM ($7E:0000) | +$09D2 | 1 | IRQ selector. Bit 7 bypasses the table. With bit 7 clear, aligned byte offsets $00, $02, $04 and $06 index four little-endian words. | `08:82F8`, `08:8356`, `08:83D4`, `08:83D7`, `08:83D9`, `08:83E4` |
| Low WRAM ($7E:0000) | +$09D5 | 1 | Any nonzero value forces the offset-four NMI route. The sign-bit IRQ copies its bits masked by $17 to the main-screen enable register. | `08:82E2`, `08:82E5`, `08:83EE`, `08:83F1`, `08:83F3` |
| Low WRAM ($7E:0000) | +$00B4 | 1 | Display control shadow transferred to $2100 by the first two table entries, including their inhibited paths. | `08:832B`, `08:832D` |
| Low WRAM ($7E:0000) | +$00C1 | 2 | Consecutive single-byte main-screen and sub-screen enable shadows written to $212C and $212D. | `08:8334`, `08:8336`, `08:8339`, `08:833B` |
| Low WRAM ($7E:0000) | +$00C3 | 1 | NMITIMEN shadow copied to $4200 before table dispatch if $09D5 is clear. | `08:82E7`, `08:82E9` |
| Low WRAM ($7E:0000) | +$00C4 | 1 | HDMA channel mask. Nonzero also enables the $50-byte copy from $0952 to $0902 on the common update path. | `08:8314`, `08:8316`, `08:8319`, `08:8326` |
| Low WRAM ($7E:0000) | +$1F63 | 1 | Low-byte gate for JOY1 history. If nonzero, all three player-one words are retained while player two is still sampled. | `08:85E7`, `08:85EA`, `08:85ED` |
| Low WRAM ($7E:0000) | +$00A8 | 2 | Current JOY1 word, forced to zero for any nonzero device nibble. Read before replacement to produce the previous word. | `08:85EF`, `08:85FF`, `08:8604` |
| Low WRAM ($7E:0000) | +$00AA | 2 | Previous filtered JOY1 word for the rising-edge calculation. | `08:85F1`, `08:8602` |
| Low WRAM ($7E:0000) | +$00AC | 2 | JOY1 buttons newly pressed in this sample. Preserved when the $1F63 gate bypasses player one. | `08:8606` |
| Low WRAM ($7E:0000) | +$00AE | 2 | Current JOY2 word with the same device-nibble filter, sampled even if the player-one history is gated. | `08:8608`, `08:8618`, `08:861D` |
| Low WRAM ($7E:0000) | +$00B0 | 2 | Previous filtered JOY2 sample. | `08:860A`, `08:861B` |
| Low WRAM ($7E:0000) | +$00B2 | 2 | JOY2 rising edges computed from the current and previous filtered words. | `08:861F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:8025` | `E0 22` | `7E` | `7E:22E0` | `08:8024` | NMI display dispatcher. The short call executes in WRAM, with target code copied from $08:82E0. |
| `08:8030` | `09 24` | `7E` | `7E:2409` | `08:802F` | Secondary service gated by $09CE and $09D0. The short call executes in WRAM, with target code copied from $08:8409. |
| `08:803B` | `DC 25` | `7E` | `7E:25DC` | `08:803A` | Unconditional controller poll. The short call executes in WRAM, with target code copied from $08:85DC. |
| `08:830C` | `43 20` | `7E` | `7E:2043` | `08:830B` | Ordinary display setup. The short call executes in WRAM, with target code copied from $08:8043. |
| `08:830F` | `9D 21` | `7E` | `7E:219D` | `08:830E` | Ordinary VRAM work. The short call executes in WRAM, with target code copied from $08:819D. |
| `08:8312` | `88 23` | `7E` | `7E:2388` | `08:8311` | Conditional additional transfer. The short call executes in WRAM, with target code copied from $08:8388. |
| `08:8340` | `43 20` | `7E` | `7E:2043` | `08:833F` | Alternate display setup. The short call executes in WRAM, with target code copied from $08:8043. |
| `08:8343` | `9D 21` | `7E` | `7E:219D` | `08:8342` | Alternate VRAM work. The short call executes in WRAM, with target code copied from $08:819D. |
| `08:82F2` | `F8 22` | `7E` | `7E:22F8` | `08:82EF` | NMI byte offset $00 selects the timer setup and common transfer gate at ROM source $08:82F8. |
| `08:82F4` | `32 23` | `7E` | `7E:2332` | `08:82EF` | NMI byte offset $02 selects the short branch at ROM source $08:8332, skipping the default timer setup. |
| `08:82F6` | `3F 23` | `7E` | `7E:233F` | `08:82EF` | NMI byte offset $04 selects the alternate display routine at ROM source $08:833F, also forced when $09D5 is nonzero. |
| `08:83DC` | `E4 23` | `7E` | `7E:23E4` | `08:83D9` | IRQ offset $00 selects the two clears at ROM source $08:83E4. |
| `08:83DE` | `EC 23` | `7E` | `7E:23EC` | `08:83D9` | IRQ offset $02 selects the shared branch at ROM source $08:83EC without clearing the gate or selector. |
| `08:83E0` | `EC 23` | `7E` | `7E:23EC` | `08:83D9` | IRQ offset $04 selects the shared branch at ROM source $08:83EC without clearing the gate or selector. |
| `08:83E2` | `EC 23` | `7E` | `7E:23EC` | `08:83D9` | IRQ offset $06 selects the shared branch at ROM source $08:83EC without clearing the gate or selector. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:8000

Save the interrupted context, service the display, and publish the task request before polling.

Executed from `7E:2000` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8000  7E:2000   8   8   REP #$38          ; Entry widths depend on the interrupted instruction. REP sets both registers to 16-bit width and clears decimal mode before any width-dependent instruction.
08:8002  7E:2002  16  16   PHA
08:8003  7E:2003  16  16   PHX
08:8004  7E:2004  16  16   PHY
08:8005  7E:2005  16  16   PHD
08:8006  7E:2006  16  16   PHB
08:8007  7E:2007  16  16   LDA #$0000
08:800A  7E:200A  16  16   TCD               ; Set D to zero for the low WRAM variables used by this handler and its callees.
08:800B  7E:200B  16  16   SEP #$30
08:800D  7E:200D   8   8   LDA #$06
08:800F  7E:200F   8   8   PHA
08:8010  7E:2010   8   8   PLB               ; Set the data bank to $06 for low WRAM and I/O mirrors. The program bank remains $7E.
08:8011  7E:2011   8   8   STZ $1E18         ; Clear $1E18 unconditionally before advancing the video counter.
08:8014  7E:2014   8   8   INC $09CF         ; Increment the video-interrupt byte modulo 256 before either gate is tested.
08:8017  7E:2017   8   8   LDA $4210         ; Read RDNMI to acknowledge the NMI latch.
08:801A  7E:201A   8   8   LDA #$01
08:801C  7E:201C   8   8   STA $4200         ; Write $01 to NMITIMEN, retaining auto-joypad reads while disabling the NMI and timer interrupt enables.
08:801F  7E:201F   8   8   LDA #$80
08:8021  7E:2021   8   8   STA $2100         ; Force blank with $80 while preparing the display.
08:8024  7E:2024   8   8   JSR $22E0         ; Call the display selector at $7E:22E0, represented by $08:82E0 in ROM.
08:8027  7E:2027   8   8   LDA $09CE         ; Read the prior task request after the display routine returns.
08:802A  7E:202A   8   8   ORA $09D0
08:802D  7E:202D   8   8   BNE $08:8032      ; If either $09CE or $09D0 is nonzero, skip only the $2409 service here. The controller poll still runs.
08:802F  7E:202F   8   8   JSR $2409         ; Call $7E:2409 only when both bytes are clear. Its common RTS at $08:844D leaves byte widths.
08:8032  7E:2032   8   8   LDA #$FF
08:8034  7E:2034   8   8   STA $09CE         ; Publish $FF to the byte polled at $00:8103, including when it was already set.
08:8037  7E:2037   8   8   STZ $09D0         ; Clear the second inhibit byte independently of the preceding branch.
08:803A  7E:203A   8   8   JSR $25DC         ; Call $7E:25DC on both paths. It returns with M and X both 16-bit for the stacked registers.
```

### 08:803D

Restore the registers at the widths used to save them.

Executed from `7E:203D` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:803D  7E:203D  16  16   PLB               ; Restore DB and D before pulling the word-sized Y, X and accumulator.
08:803E  7E:203E  16  16   PLD
08:803F  7E:203F  16  16   PLY
08:8040  7E:2040  16  16   PLX
08:8041  7E:2041  16  16   PLA
08:8042  7E:2042  16  16   RTI               ; RTI restores the interrupted status and return address, including the original register width flags.
```

### 08:82E0

Select one of three relocated display routines by byte offset.

Executed from `7E:22E0` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:82E0  7E:22E0   8   8   LDX #$04          ; Preselect table offset four.
08:82E2  7E:22E2   8   8   LDA $09D5
08:82E5  7E:22E5   8   8   BNE $08:82EF      ; Any nonzero $09D5 forces offset four, bypassing both $C3 and $09D1.
08:82E7  7E:22E7   8   8   LDA $C3
08:82E9  7E:22E9   8   8   STA $4200         ; Otherwise restore the interrupt enable shadow from $C3 to NMITIMEN.
08:82EC  7E:22EC   8   8   LDX $09D1         ; Load the byte offset without a shift or range check.
08:82EF  7E:22EF   8   8   JMP ($22F2,X)     ; Index the three little-endian words at $7E:22F2 with X. The ROM copy starts at $08:82F2.
```

### 08:82F8

Set timer low bytes for offset zero and share the guarded transfer path with offset two.

Executed from `7E:22F8` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:82F8  7E:22F8   8   8   STZ $09D2         ; Reset the IRQ table offset on the offset-zero path only.
08:82FB  7E:22FB   8   8   LDA #$60
08:82FD  7E:22FD   8   8   STA $4207         ; Set the horizontal timer low byte to $60.
08:8300  7E:2300   8   8   STA $4209         ; Set the vertical timer low byte to $60. Neither high byte is written here.
08:8303  7E:2303   8   8   LDA $09CE         ; Offset two joins here without resetting $09D2 or reprogramming the timer bytes.
08:8306  7E:2306   8   8   ORA $09D0
08:8309  7E:2309   8   8   BNE $08:832B      ; If the OR of $09CE and $09D0 is nonzero, bypass the transfers and still apply the display shadows.
08:830B  7E:230B   8   8   JSR $2043         ; Call $7E:2043 for the OAM transfer and display setup, which also builds the mask in $C4.
08:830E  7E:230E   8   8   JSR $219D         ; Call $7E:219D to process pending VRAM work.
08:8311  7E:2311   8   8   JSR $2388         ; Call $7E:2388 for the additional transfer gated by $1F67.
08:8314  7E:2314   8   8   LDA $C4
08:8316  7E:2316   8   8   STA $420C         ; Write the $C4 mask to HDMAEN.
08:8319  7E:2319   8   8   BEQ $08:832B      ; A zero mask skips the block copy. STA preserved the zero flag from LDA $C4.
08:831B  7E:231B   8   8   REP #$30
08:831D  7E:231D  16  16   LDX #$0952
08:8320  7E:2320  16  16   LDY #$0902
08:8323  7E:2323  16  16   LDA #$004F
08:8326  7E:2326  16  16   MVN $00,$00       ; Move $004F + 1 bytes from $00:0952 to $00:0902. MVN leaves DB at $00, another low WRAM and I/O mirror.
08:8329  7E:2329  16  16   SEP #$30          ; Return to byte widths after the word-sized block move.
08:832B  7E:232B   8   8   LDA $B4
08:832D  7E:232D   8   8   STA $2100         ; Apply the $B4 display control byte even when the transfers were skipped.
08:8330  7E:2330   8   8   BRA $08:8334      ; Skip the offset-two branch and enter the common screen-mask writes.
```

### 08:8332

Reuse the guarded transfer path without changing the timer.

Executed from `7E:2332` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8332  7E:2332   8   8   BRA $08:8303      ; Table offset two branches directly to the common test at $08:8303.
```

### 08:8334

Apply the two screen masks and return to the NMI.

Executed from `7E:2334` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8334  7E:2334   8   8   LDA $C1
08:8336  7E:2336   8   8   STA $212C         ; Copy $C1 to the main-screen enable register.
08:8339  7E:2339   8   8   LDA $C2
08:833B  7E:233B   8   8   STA $212D         ; Copy $C2 to the sub-screen enable register.
08:833E  7E:233E   8   8   RTS               ; Return in byte mode to the independent check at $7E:2027.
```

### 08:833F

Prepare an alternate display state and arm the sign-bit IRQ path.

Executed from `7E:233F` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:833F  7E:233F   8   8   JSR $2043         ; Offset four calls $7E:2043 without the common $09CE or $09D0 test.
08:8342  7E:2342   8   8   JSR $219D         ; Call $7E:219D. This route omits the additional $2388 transfer.
08:8345  7E:2345   8   8   LDA #$B1
08:8347  7E:2347   8   8   STA $4200         ; Write $B1 to NMITIMEN, enabling NMI, horizontal and vertical IRQ comparison and automatic pad reads.
08:834A  7E:234A   8   8   LDA #$0F
08:834C  7E:234C   8   8   STA $2100         ; Leave forced blank with brightness $0F.
08:834F  7E:234F   8   8   LDA #$04
08:8351  7E:2351   8   8   STA $212C         ; Enable only BG3 on the main screen with mask $04.
08:8354  7E:2354   8   8   LDA #$80
08:8356  7E:2356   8   8   STA $09D2         ; Select the IRQ sign-bit branch by storing $80 in $09D2.
08:8359  7E:2359   8   8   LDA #$88
08:835B  7E:235B   8   8   STA $4207         ; Set the horizontal timer low byte to $88.
08:835E  7E:235E   8   8   LDA #$47
08:8360  7E:2360   8   8   STA $4209         ; Set the vertical timer low byte to $47.
08:8363  7E:2363   8   8   STZ $210D         ; Begin two zero writes per BG1, BG2 and BG3 horizontal and vertical scroll register.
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
08:8384  7E:2384   8   8   STZ $2112         ; Finish the scroll reset with the second write to BG3 vertical scroll.
08:8387  7E:2387   8   8   RTS               ; Return to the same NMI service gate as the other display modes.
```

### 08:83C0

Acknowledge the timer interrupt, then choose the sign-bit route or an indexed IRQ entry.

Executed from `7E:23C0` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:83C0  7E:23C0   8   8   REP #$38          ; As at NMI entry, the interrupted widths are variable. REP normalizes both to 16 bits for the pushes.
08:83C2  7E:23C2  16  16   PHA
08:83C3  7E:23C3  16  16   PHX
08:83C4  7E:23C4  16  16   PHY
08:83C5  7E:23C5  16  16   PHD
08:83C6  7E:23C6  16  16   PHB
08:83C7  7E:23C7  16  16   LDA #$0000
08:83CA  7E:23CA  16  16   TCD               ; Use direct page zero before narrowing both registers.
08:83CB  7E:23CB  16  16   SEP #$30
08:83CD  7E:23CD   8   8   LDA #$06
08:83CF  7E:23CF   8   8   PHA
08:83D0  7E:23D0   8   8   PLB               ; Select data bank $06 while keeping the code in $7E.
08:83D1  7E:23D1   8   8   LDA $4211         ; Read TIMEUP to acknowledge the pending timer interrupt.
08:83D4  7E:23D4   8   8   LDX $09D2         ; Fetch the IRQ selector as an eight-bit X value.
08:83D7  7E:23D7   8   8   BMI $08:83EE      ; Bit 7 set routes directly to $7E:23EE without accessing the word table.
08:83D9  7E:23D9   8   8   JMP ($23DC,X)     ; Otherwise index the four observed words at $7E:23DC by the unscaled byte offset. There is no bounds check.
```

### 08:83E4

Reset both IRQ-related bytes for selector zero.

Executed from `7E:23E4` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:83E4  7E:23E4   8   8   STZ $09D2         ; Clear the IRQ selector.
08:83E7  7E:23E7   8   8   STZ $09D0         ; Clear the second inhibit byte.
08:83EA  7E:23EA   8   8   BRA $08:83FB      ; Join the common IRQ exit.
```

### 08:83EC

Share one return for the other three aligned table entries.

Executed from `7E:23EC` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:83EC  7E:23EC   8   8   BRA $08:83FB      ; Offsets two, four and six preserve $09D2 and $09D0 and branch to the IRQ exit.
```

### 08:83EE

Apply the masked main-screen value on the sign-bit IRQ.

Executed from `7E:23EE` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:83EE  7E:23EE   8   8   LDA $09D5         ; Read the same byte that can force the alternate NMI display path.
08:83F1  7E:23F1   8   8   AND #$17          ; Retain bits 0, 1, 2 and 4, excluding BG4.
08:83F3  7E:23F3   8   8   STA $212C         ; Update the main-screen mask after the earlier BG3-only setting.
08:83F6  7E:23F6   8   8   STZ $09D0         ; Clear the second inhibit byte while leaving $09D2 unchanged.
08:83F9  7E:23F9   8   8   BRA $08:83FB      ; Join the common IRQ exit.
```

### 08:83FB

Disable timer IRQ enables, restore all saved registers and resume.

Executed from `7E:23FB` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:83FB  7E:23FB   8   8   LDA #$81
08:83FD  7E:23FD   8   8   STA $4200         ; Write $81 to retain automatic pad reads and NMI while disabling timer IRQ enables.
08:8400  7E:2400   8   8   REP #$30          ; Make all register pulls match the original word pushes.
08:8402  7E:2402  16  16   CLI               ; Clear the processor IRQ mask before the register restores.
08:8403  7E:2403  16  16   PLB
08:8404  7E:2404  16  16   PLD
08:8405  7E:2405  16  16   PLY
08:8406  7E:2406  16  16   PLX
08:8407  7E:2407  16  16   PLA
08:8408  7E:2408  16  16   RTI               ; RTI restores the interrupted status and address.
```

### 08:85DC

Wait for the automatic controller read, check device bits and update separate histories.

Executed from `7E:25DC` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:85DC  7E:25DC   8   8   LDA $4212
08:85DF  7E:25DF   8   8   LSR A             ; Shift the automatic read busy bit from HVBJOY into carry.
08:85E0  7E:25E0   8   8   BCS $08:85DC      ; Keep polling while carry is set.
08:85E2  7E:25E2   8   8   REP #$30          ; Select 16-bit data and index registers for all controller words through RTS.
08:85E4  7E:25E4  16  16   LDA $4218         ; This first read of JOY1 is overwritten by the gate load. The later read supplies the stored buttons.
08:85E7  7E:25E7  16  16   LDA $1F63
08:85EA  7E:25EA  16  16   AND #$00FF        ; Only the low byte at $1F63 matters, despite the word-sized read.
08:85ED  7E:25ED  16  16   BNE $08:8608      ; A nonzero gate preserves current, previous and edge words for player one. Player two still advances.
08:85EF  7E:25EF  16  16   LDA $A8
08:85F1  7E:25F1  16  16   STA $AA           ; Save the previous filtered JOY1 word before reading the new one.
08:85F3  7E:25F3  16  16   LDA $4218
08:85F6  7E:25F6  16  16   TAX
08:85F7  7E:25F7  16  16   AND #$000F
08:85FA  7E:25FA  16  16   BEQ $08:85FF      ; Accept the full JOY1 word only when its low nibble is zero.
08:85FC  7E:25FC  16  16   LDX #$0000        ; Replace the entire word with zero for any nonzero low nibble.
08:85FF  7E:25FF  16  16   STX $A8           ; Store the accepted or zeroed word as the current player-one sample.
08:8601  7E:2601  16  16   TXA
08:8602  7E:2602  16  16   EOR $AA
08:8604  7E:2604  16  16   AND $A8
08:8606  7E:2606  16  16   STA $AC           ; Record rising edges as (current XOR previous) AND current.
08:8608  7E:2608  16  16   LDA $AE
08:860A  7E:260A  16  16   STA $B0           ; Move the previous player-two sample to its history word, also on the path that bypasses player one.
08:860C  7E:260C  16  16   LDA $421A
08:860F  7E:260F  16  16   TAX
08:8610  7E:2610  16  16   AND #$000F
08:8613  7E:2613  16  16   BEQ $08:8618      ; Test the low nibble of JOY2 independently of JOY1.
08:8615  7E:2615  16  16   LDX #$0000        ; Use zero for a JOY2 word with any low-nibble bit set.
08:8618  7E:2618  16  16   STX $AE           ; Commit the current filtered JOY2 word.
08:861A  7E:261A  16  16   TXA
08:861B  7E:261B  16  16   EOR $B0
08:861D  7E:261D  16  16   AND $AE
08:861F  7E:261F  16  16   STA $B2           ; Record rising edges for player two with the same word operation.
08:8621  7E:2621  16  16   RTS               ; Return with both widths still 16 bits, as required by the NMI pulls.
```

## Sources

- `docs/parity/x23-movies/README.md`
- `EnemyExtractor/Cpu65816.cs`

## Open questions

- The routine does not bound-check the indexed jumps. Only the aligned entries identified here are mapped. Their observed use by stage and the producers of the selectors remain to be traced.
- The helper calls are identified by entry and use. Their complete transfer workloads and the cycle when the main task clears $09CE are outside this review. A pending byte alone does not predict the next task counter.
- The meaning of $1E18 and the producer of the $09D0 inhibit byte are unresolved. This review uses static ROM evidence and existing capture documentation, with no new IRQ trace or measured scanline timing.
