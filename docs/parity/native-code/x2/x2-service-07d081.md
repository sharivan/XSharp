# X2 — Bubble Crab body palette staging and full CGRAM transfer

The two barrier calls at $07:CCC9 and $07:CD07 stage a body palette, independently of the contact tests at $07:CB8E and $07:CB92. The $07:D081 helper selects a 32-byte range by testing $7F:CD92 for zero versus nonzero, copies 16 words into $0480 and increments a pending full-palette byte. A separate consumer at ROM $08:84F4 executes from WRAM $7E:24F4 under the alternate IRQ configuration. Its 512-byte transfer from $00:0300 includes the staged slice at CGRAM color indices $C0 through $CF. This static trace identifies a possible consumer of the request, without assuming the alternate IRQ runs during the fight.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Bubble Crab barrier slot direct page | +$02 | 1 | Barrier mode byte used without doubling. Offset $0A selects formation and $0C selects burst. | `07:CBA0`, `07:CCBF` |
| Bubble Crab barrier slot direct page | +$03 | 1 | Barrier phase. Zero enters setup and two bypasses it on subsequent updates. | `07:CBA2`, `07:CCC1` |
| Bubble Crab barrier slot direct page | +$27 | 1 | Health byte. The weapon result path checks the low seven bits. Formation assigns 35 after the palette call. | `07:CB98`, `07:CB9A`, `07:CD1C` |
| Bubble Crab barrier slot direct page | +$33 | 2 | 16-bit body link used to write the owner's protection byte at linked offset $30. | `07:CCCE`, `07:CCD0`, `07:CD24`, `07:CD28` |
| Bubble Crab barrier slot direct page | +$36 | 3 | Little-endian indirect-long pointer. A word store supplies $B680 and the following byte store supplies bank $05. Effective source is this base plus the byte index Y. | `07:D090`, `07:D096`, `07:D0A2` |
| Bubble Crab barrier slot direct page | +$3B | 2 | Word counter seeded at 46 immediately before staging the body row on formation. | `07:CD03` |
| WRAM bank $7F | $CD92 | 1 | Shared status. Zero skips barrier contact and selects the ordinary row. A nonzero value permits contact processing and selects the alternate row when the staging routine is called. | `07:CB88`, `07:CCC5`, `07:D083`, `07:D087` |
| ROM bank $05 | $B680 | 32 | Ordinary row of 16 little-endian words, read at offsets $00 through $1E in steps of two when status is zero. | `07:D081`, `07:D087`, `07:D090`, `07:D096`, `07:D0A2` |
| ROM bank $05 | $B6E0 | 32 | Alternate row at byte displacement $60, starting at $B6E0 and ending at $B6FF inclusive. | `07:D089`, `07:D0A2`, `07:D0A9`, `07:D0AB` |
| WRAM low mirror | $0000 | 2 | Absolute loop counter, decremented from 16 to 0. The barrier slot direct page is a different base. | `07:D09D`, `07:D0AB`, `07:D0AE` |
| WRAM low mirror | $0480 | 32 | Shared buffer slice filled in 16 word stores. Offset $180 from the DMA source translates to CGRAM word index $C0. Last index is $CF. | `07:D0A4`, `07:D0A7`, `08:8508`, `08:8511` |
| WRAM low mirror | $00A1 | 1 | Pending full transfer. The producer increments a byte, wrapping $FF to zero. The relocated consumer reads it with direct page zero and clears it after DMA. Multiple nonzero increments do not result in multiple transfers in this call. | `07:D0B2`, `08:84F4`, `08:84F6`, `08:8519` |
| WRAM low mirror | $00C1 | 2 | Two separate bytes mirroring main-screen and sub-screen layer enables. Bit 1 selects BG2 in each. Formation sets both bits and burst completion clears them. | `07:CCDA`, `07:CCE2`, `07:CD0F`, `07:CD17` |
| SNES I/O registers | $4300 | 7 | Channel 0 programming bytes in order. Control and B-bus port each occupy one byte, the little-endian source occupies three bytes, then the byte count occupies two. The palette path explicitly reprograms all seven. | `08:84FD`, `08:8502`, `08:8508`, `08:850B`, `08:8511`, `08:8516` |
| WRAM low mirror | $1FF4 | 3 | The native IRQ vector points to the copied long jump at $1FF3. Its operand starts at $1FF4. The IRQ setup changes its little-endian address from $23C0 to $2468 without altering bank $7E. The low word also has a separate restoration path. | `00:8041`, `06:8079`, `07:8037`, `07:803C`, `00:8864` |
| WRAM low mirror | $00B5 | 12 | Twelve consecutive bytes, two for each BG1, BG2 and BG3 horizontal and vertical register. Both bytes in each pair are written separately to the same destination port. | `08:851E`, `08:8525`, `08:8534`, `08:8543`, `08:854D`, `08:8557` |
| WRAM low mirror | $1FDB | 1 | Pending independent VRAM upload flag. A zero byte skips the upload and a nonzero byte is cleared before reprogramming DMA channel 0. | `08:855B`, `08:855E`, `08:8560` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `06:807A` | `C0 23 7E` | encoded | `7E:23C0` | `06:8079` | The copied IRQ trampoline initially goes to $7E:23C0. This is a literal operand in the template before runtime changes. |
| `07:CB8F` | `52 D7 08` | encoded | `08:D752` | `07:CB8E` | Player-contact call site, separate from palette staging. |
| `07:CB93` | `9A D7 08` | encoded | `08:D79A` | `07:CB92` | Weapon scan preceding the surviving-HP test. |
| `07:CCCA` | `81 D0` | `07` | `07:D081` | `07:CCC9` | Burst completion calls the shared helper in the current program bank after clearing status. |
| `07:CD08` | `81 D0` | `07` | `07:D081` | `07:CD07` | Formation uses the same program-bank subroutine and the existing shared status. |
| `08:84C8` | `5B 25` | `7E` | `7E:255B` | `08:84C7` | At $7E:24C7 the same-bank call uses the word $255B. The reviewed source starts at $08:855B. |
| `08:84CB` | `F4 24` | `7E` | `7E:24F4` | `08:84CA` | At $7E:24CA this same-bank JSR selects WRAM $7E:24F4. Source bytes for its target reside at $08:84F4. |
| `08:84CE` | `1E 25` | `7E` | `7E:251E` | `08:84CD` | The relocated scroll writer at $7E:251E has source bytes at $08:851E. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:801A

Relocate the bank $08 interrupt code and copy the low-WRAM jump stubs.

```asm
; Source    M   X   Instruction       Interpretation
00:801A   8   8   LDA #$08          ; Load the source bank in byte A.
00:801C   8   8   PHA
00:801D   8   8   PLB               ; Set DBR to $08 before the indexed ROM read.
00:801E   8   8   REP #$30          ; Use 16-bit A and indexes for word copies.
00:8020  16  16   LDA #$85DD
00:8023  16  16   SEC
00:8024  16  16   SBC #$8000        ; Subtract the source base from $85DD.
00:8027  16  16   AND #$FFFE        ; Round down to the last even offset, $05DC.
00:802A  16  16   TAX
00:802B  16  16   LDA $8000,X       ; Read one word from DBR:$8000+X.
00:802E  16  16   STA $7E2000,X     ; Write to $7E:2000+X. Thus ROM $08:84F4 becomes $7E:24F4.
00:8032  16  16   DEX               ; Two decrements move to the preceding word.
00:8033  16  16   DEX
00:8034  16  16   BPL $00:802B      ; Continue through offset zero. The complete copied source covers $08:8000 through $08:85DD inclusive.
00:8036  16  16   SEP #$30          ; Restore byte widths.
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Select DBR $06 for the following byte copy.
00:803C   8   8   LDX #$0B          ; Copy 12 bytes in descending order.
00:803E   8   8   LDA $8075,X       ; Read from $06:8075+X.
00:8041   8   8   STA $1FEF,X       ; Write the byte into the low-RAM mirror at $1FEF+X.
00:8044   8   8   DEX
00:8045   8   8   BPL $00:803E      ; Continue until the byte index becomes negative.
```

### 00:885F

Restore the original IRQ destination with a single word write.

```asm
; Source    M   X   Instruction       Interpretation
00:885F   8   8   REP #$20          ; Switch to word A for the copied target address.
00:8861  16   8   LDA #$23C0
00:8864  16   8   STA $1FF4         ; Overwrite only the two address bytes with $23C0. The entry again points at $7E:23C0.
00:8867  16   8   SEP #$20          ; Back to byte A.
00:8869   8   8   LDA #$81
00:886B   8   8   STA $00C3         ; Write the control mirror.
00:886E   8   8   JSL $08E47B       ; Invoke the common helper before masking IRQ.
00:8872   8   8   SEI               ; Disable maskable interrupts locally.
00:8873   8   8   RTS
```

### 06:8079

Decode the reset-time IRQ jump template copied to $00:1FF3.

Executed from `00:1FF3` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
06:8079  00:1FF3   8   8   JML $7E23C0       ; The original long target is $7E:23C0. The alternate IRQ requires an explicit modification of the copied address bytes.
```

### 07:8035

Modify the destination of the copied IRQ stub without changing the bank byte.

```asm
; Source    M   X   Instruction       Interpretation
07:8035   8   8   LDA #$68
07:8037   8   8   STA $1FF4         ; Write $68 over the copied low target byte at $1FF4.
07:803A   8   8   LDA #$24
07:803C   8   8   STA $1FF5         ; Write $24 over $1FF5. The copied bank byte at $1FF6 remains $7E, giving $7E:2468.
```

### 07:CB88

Separate actual barrier contact calls from the palette routine.

```asm
; Source    M   X   Instruction       Interpretation
07:CB88   8   8   LDA $7FCD92       ; Test the global status before any contact calls.
07:CB8C   8   8   BEQ $07:CBC9      ; Zero exits via RTS without reaching the barrier mode table.
07:CB8E   8   8   JSL $08D752       ; Call the player-contact service before the weapon scan.
07:CB92   8   8   JSL $08D79A       ; Call the weapon-contact service. The status test above did not test HP.
07:CB96   8   8   BEQ $07:CBA4      ; A zero result keeps the previous mode.
07:CB98   8   8   LDA $27
07:CB9A   8   8   AND #$7F          ; Keep only seven HP bits after a nonzero result.
07:CB9C   8   8   BNE $07:CBA4      ; A surviving barrier does not enter the break mode here.
07:CB9E   8   8   LDA #$0C
07:CBA0   8   8   STA $02           ; Select burst at offset $0C.
07:CBA2   8   8   STZ $03           ; Clear its phase for initialization on this same dispatch.
```

### 07:CCBD

After the final burst step, clear status before staging the unshielded row.

```asm
; Source    M   X   Instruction       Interpretation
07:CCBD  16   8   SEP #$20          ; The preceding comparison used 16-bit A. Return to byte A with byte indices still selected.
07:CCBF   8   8   STZ $02           ; Reset the barrier mode.
07:CCC1   8   8   STZ $03           ; Reset its phase.
07:CCC3   8   8   LDA #$00
07:CCC5   8   8   STA $7FCD92       ; Write zero to the single status byte before the helper reads it.
07:CCC9   8   8   JSR $D081         ; Select the ordinary body row. This call does not perform collision processing.
07:CCCC   8   8   REP #$10          ; Use a word index for the owner address.
07:CCCE   8  16   LDX $33           ; Load the linked body slot.
07:CCD0   8  16   STZ $0030,X       ; Clear the owner's protection after staging the row.
07:CCD3   8  16   SEP #$10          ; Restore byte indices.
07:CCD5   8   8   LDA $00C1
07:CCD8   8   8   AND #$FD
07:CCDA   8   8   STA $00C1         ; Clear bit 1 of the first display mirror.
07:CCDD   8   8   LDA $00C2
07:CCE0   8   8   AND #$FD
07:CCE2   8   8   STA $00C2         ; Clear bit 1 of the second display mirror.
07:CCE5   8   8   RTS
```

### 07:CCFE

Stage the row once at formation setup, before the first countdown step.

```asm
; Source    M   X   Instruction       Interpretation
07:CCFE   8   8   REP #$20          ; Widen A for the formation countdown.
07:CD00  16   8   LDA #$002E
07:CD03  16   8   STA $3B           ; Store 46 in the barrier's word counter.
07:CD05  16   8   SEP #$30          ; Select 8-bit A and index registers before the palette call.
07:CD07   8   8   JSR $D081         ; Choose the row from the current shared status. This call site itself does not set the status.
07:CD0A   8   8   LDA $00C1
07:CD0D   8   8   ORA #$02
07:CD0F   8   8   STA $00C1         ; Set bit 1 of the first display mirror.
07:CD12   8   8   LDA $00C2
07:CD15   8   8   ORA #$02
07:CD17   8   8   STA $00C2         ; Set bit 1 of the second display mirror.
07:CD1A   8   8   LDA #$23
07:CD1C   8   8   STA $27           ; Store 35 HP after the palette request.
07:CD1E   8   8   LDA #$02
07:CD20   8   8   STA $26           ; Store $02 in the child descriptor.
07:CD22   8   8   REP #$10          ; Use a word index to address the linked slot.
07:CD24   8  16   LDX $33
07:CD26   8  16   LDA #$01
07:CD28   8  16   STA $0030,X       ; Set the owner's protection byte to one.
07:CD2B   8  16   SEP #$10          ; Restore byte indices and fall through to the formation countdown.
```

### 07:D081

Copy the selected body row into the palette buffer and post a full-transfer request.

```asm
; Source    M   X   Instruction       Interpretation
07:D081   8   8   LDY #$00          ; Start Y at byte displacement zero. Both callers use byte A and byte indexes.
07:D083   8   8   LDA $7FCD92       ; Read the shared barrier status as a single byte.
07:D087   8   8   BEQ $07:D08B      ; Zero selects the base. Any nonzero status uses the alternate displacement.
07:D089   8   8   LDY #$60          ; Set Y to $60 bytes, three 32-byte rows from the base.
07:D08B   8   8   REP #$20          ; Use word A to construct the low and high address bytes together.
07:D08D  16   8   LDA #$B680
07:D090  16   8   STA $36           ; Store little-endian $B680 at direct-page offsets $36 and $37.
07:D092  16   8   SEP #$20          ; Restrict the following bank store to one byte.
07:D094   8   8   LDA #$05
07:D096   8   8   STA $38           ; Write bank $05 at +$38. The source pointer is now $05:B680 regardless of DBR.
07:D098   8   8   REP #$20          ; Use 16-bit A for the loop count and copy. Both index registers stay byte-sized.
07:D09A  16   8   LDA #$0010
07:D09D  16   8   STA $0000         ; Initialize the absolute scratch word to 16, counting words rather than bytes.
07:D0A0  16   8   LDX #$00          ; Start the destination byte displacement at zero.
07:D0A2  16   8   LDA [$36],Y       ; Long-indirect indexed read at $05:B680+Y. The last word starts at $B69E or $B6FE.
07:D0A4  16   8   STA $0480,X       ; Write the word at DBR:$0480+X. The final pair lands at $049E and $049F.
07:D0A7  16   8   INX               ; The two INX instructions advance the destination by two bytes.
07:D0A8  16   8   INX
07:D0A9  16   8   INY               ; The two INY instructions advance the selected source by two bytes.
07:D0AA  16   8   INY
07:D0AB  16   8   DEC $0000         ; Decrement a word, ending at zero after 16 stores.
07:D0AE  16   8   BNE $07:D0A2      ; Repeat until the word counter reaches zero. No index wraps in either row.
07:D0B0  16   8   SEP #$20          ; Restore byte A before posting the request.
07:D0B2   8   8   INC $00A1         ; Increment the absolute byte at $00A1 modulo 256. This is neither a fixed assignment nor an immediate transfer.
07:D0B5   8   8   RTS               ; Return with X=$20 and Y=$20 or $80.
```

### 08:84C5

Call the palette consumer between the optional VRAM upload and the scroll writes.

Executed from `7E:24C5` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:84C5  7E:24C5  16  16   SEP #$30          ; The odd $1FDA phase runs here with DP zero and DBR $06. Restore byte widths after the word-sized input reader returns.
08:84C7  7E:24C7   8   8   JSR $255B         ; Run the separate VRAM transfer if requested. Both branches return byte registers.
08:84CA  7E:24CA   8   8   JSR $24F4         ; Call the relocated full palette transfer at $7E:24F4.
08:84CD  7E:24CD   8   8   JSR $251E         ; Reapply the scroll registers using the byte values at $B5 through $C0.
```

### 08:84F4

Consume a pending full palette transfer at relocated $7E:24F4.

Executed from `7E:24F4` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:84F4  7E:24F4   8   8   LDA $A1           ; With direct page zero, read the same WRAM byte incremented at $07:D0B2.
08:84F6  7E:24F6   8   8   BEQ $08:851D      ; Zero returns immediately without programming channel 0.
08:84F8  7E:24F8   8   8   REP #$10          ; Select word indexes for address and length registers. A remains byte-sized.
08:84FA  7E:24FA   8  16   STZ $2121         ; Set the first CGRAM color index to zero.
08:84FD  7E:24FD   8  16   STZ $4300         ; Set DMA channel 0 to mode zero with incrementing source and CPU-to-PPU direction.
08:8500  7E:2500   8  16   LDA #$22
08:8502  7E:2502   8  16   STA $4301         ; Select B-bus register $22, the CGRAM data port $2122.
08:8505  7E:2505   8  16   LDY #$0300
08:8508  7E:2508   8  16   STY $4302         ; Store the 16-bit source address $0300.
08:850B  7E:250B   8  16   STZ $4304         ; Set the DMA source bank to $00.
08:850E  7E:250E   8  16   LDY #$0200
08:8511  7E:2511   8  16   STY $4305         ; Store the length $0200 bytes, covering $00:0300 through $00:04FF.
08:8514  7E:2514   8  16   LDA #$01
08:8516  7E:2516   8  16   STA $420B         ; Start DMA on channel 0. The row at $0480 lies $180 bytes into this range.
08:8519  7E:2519   8  16   STZ $A1           ; Clear only $A1 after the transfer. This particular consumer leaves $A2 untouched.
08:851B  7E:251B   8  16   SEP #$10          ; Return the index registers to byte width.
08:851D  7E:251D   8   8   RTS
```

### 08:851E

Restore three pairs of scroll coordinates after the palette check.

Executed from `7E:251E` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:851E  7E:251E   8   8   LDA $B5           ; At $7E:251E, DP is zero and the palette helper has left A byte-sized on both return paths.
08:8520  7E:2520   8   8   STA $210D         ; Write the first BG1 horizontal scroll byte.
08:8523  7E:2523   8   8   LDA $B6
08:8525  7E:2525   8   8   STA $210D         ; Follow with its second byte to the same port.
08:8528  7E:2528   8   8   LDA $B7
08:852A  7E:252A   8   8   STA $210E         ; Write the first BG1 vertical scroll byte.
08:852D  7E:252D   8   8   LDA $B8
08:852F  7E:252F   8   8   STA $210E         ; Complete the BG1 vertical pair.
08:8532  7E:2532   8   8   LDA $B9
08:8534  7E:2534   8   8   STA $210F         ; Begin the BG2 horizontal pair.
08:8537  7E:2537   8   8   LDA $BA
08:8539  7E:2539   8   8   STA $210F         ; Complete the BG2 horizontal pair.
08:853C  7E:253C   8   8   LDA $BB
08:853E  7E:253E   8   8   STA $2110         ; Begin the BG2 vertical pair.
08:8541  7E:2541   8   8   LDA $BC
08:8543  7E:2543   8   8   STA $2110         ; Complete the BG2 vertical pair.
08:8546  7E:2546   8   8   LDA $BD
08:8548  7E:2548   8   8   STA $2111         ; Begin the BG3 horizontal pair.
08:854B  7E:254B   8   8   LDA $BE
08:854D  7E:254D   8   8   STA $2111         ; Complete the BG3 horizontal pair.
08:8550  7E:2550   8   8   LDA $BF
08:8552  7E:2552   8   8   STA $2112         ; Begin the BG3 vertical pair.
08:8555  7E:2555   8   8   LDA $C0
08:8557  7E:2557   8   8   STA $2112         ; Complete the BG3 vertical pair.
08:855A  7E:255A   8   8   RTS               ; Return with byte widths to the IRQ timer programming.
```

### 08:855B

The preceding conditional VRAM transfer returns with byte registers on both branches.

Executed from `7E:255B` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:855B  7E:255B   8   8   LDA $1FDB         ; Read the independent VRAM request at absolute address $1FDB.
08:855E  7E:255E   8   8   BEQ $08:858F      ; A zero request bypasses all register changes.
08:8560  7E:2560   8   8   STZ $1FDB         ; Acknowledge the VRAM request before programming DMA.
08:8563  7E:2563   8   8   LDA #$84
08:8565  7E:2565   8   8   STA $2115         ; Set the VRAM address increment and translation mode.
08:8568  7E:2568   8   8   REP #$20          ; Use 16-bit A for consecutive register-pair writes.
08:856A  7E:256A  16   8   LDA #$6000
08:856D  7E:256D  16   8   STA $2116         ; Select VRAM word address $6000.
08:8570  7E:2570  16   8   LDA #$1801
08:8573  7E:2573  16   8   STA $4300         ; Set channel 0 mode 1 and first B-bus register $18 together.
08:8576  7E:2576  16   8   LDA #$B000
08:8579  7E:2579  16   8   STA $4302         ; Set source offset $B000.
08:857C  7E:257C  16   8   LDA #$007E
08:857F  7E:257F  16   8   STA $4304         ; Set source bank $7E and clear the low size byte before the actual size write.
08:8582  7E:2582  16   8   LDA #$2800
08:8585  7E:2585  16   8   STA $4305         ; Transfer length is $2800 bytes.
08:8588  7E:2588  16   8   SEP #$20          ; Restore byte A before using the byte DMA enable register.
08:858A  7E:258A   8   8   LDA #$01
08:858C  7E:258C   8   8   STA $420B         ; Start this transfer before the separate palette routine reprograms channel 0.
08:858F  7E:258F   8   8   RTS
```

## Sources

- `docs/bosses/review/bubble-crab/Art.md`
- `docs/bosses/review/X2-BubbleCrab.md`
- `MegaEDXCore/Research/mmx2-bubble-crab.json`
- `XSharp.Bosses.X2/Controllers/BubbleCrabControl.cs`
- `XSharp.Bosses.X2/BubbleCrab.cs`
- `XSharp.Bosses.X2/BubbleCrabAtlas.cs`
- `docs/parity/native-code/x2/x2-bubble-crab.md`
- `docs/parity/native-code/x2/x2-interrupts.md`

## Open questions

- The two reviewed calls occur on barrier formation and burst completion. A nonzero status could select the alternate row if called during a burst, but the burst path here only invokes the helper after clearing status.
- This is a static trace. Other writes may supersede the staged row or service the request first. No active interrupt route, visible frame, scanline ordering, live encounter or palette output was measured.
- BubbleCrab.cs selects the body palette from BarrierActive unless the flashing palette wins. The native path stages a row at two transition sites and later transfers the shared buffer. Compare both sides of those transitions before inferring a visible one-frame difference.
- The separate full transfer at $08:8079 also checks the pending byte. The partial transfer at $08:809A begins at $0420 and covers $60 bytes, ending before the body row.
- The interrupt entry's M and X widths are placeholders for the interrupted context. Its first REP forces both wide before any width-dependent instruction. The routine at ROM $08:8079 is a separate full-transfer consumer, and $08:809A handles a partial transfer that ends immediately before the body row.
- The buffer and request use absolute addressing in the producer. Interpreting them as low WRAM assumes the normal mirrored data bank on barrier entry. The alternate IRQ explicitly installs DBR $06 and DP zero, as recorded in the X2 interrupt review.
