# X3 — Small effect $33 admission, palette clock and banked word copy

In X3 US the first dispatch checks inventory and other slots. It returns in state 2 without reading a script. The first successful player test enters state 4 and writes immediately, even if $1F2C is nonzero. Later writes require the same gate, $1F2C clear and an expiring clock. Preserve selector identity in XSharp. Selectors $00 and $11 share a script, but their activation rectangles and stage $02 inventory tests differ. Static inspection of the 104 directory words found 77 distinct headers. Of these, 71 contain 435 timed records in total and each loops back to its first frame. Six headers begin with the zero marker. These counts describe the directory, not the number of programs placed in levels.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Small effect slot at D | +$00 | 1 | Activity byte. A zero byte skips ordinary dispatch. Successful admission sets bit 7. The duplicate scan tests the entire word starting here. | `00:DB0F`, `02:FEA2`, `02:FECA`, `02:D92A` |
| Small effect slot at D | +$01 | 1 | Byte offset for the state table. Values $00, $02 and $04 select admission, waiting and running. | `02:FE6C`, `02:FECE`, `02:FED9` |
| Small effect slot at D | +$0A | 2 | ID in the low byte and selector in the high byte. The scan checks both, so equal script pointers need not mean duplicate placements. | `00:DB17`, `02:FEB0`, `02:FEB3` |
| Small effect slot at D | +$0B | 1 | Selector indexing two independent tables. The rectangle stride is eight bytes and the program directory stride is two. | `02:FE85`, `02:FE97`, `02:FEDB`, `02:FEFF`, `02:FF07`, `04:BC37` |
| Small effect slot at D | +$0C | 2 | Optional 16-bit offset of an event marker in bank $7E. Inventory rejection writes $87 and duplicate rejection writes zero. | `02:D906`, `02:D911`, `02:D91B`, `02:D924` |
| Small effect slot at D | +$0F | 1 | Destination byte offset relative to $0300. Selector $35 starts at offset $58, equivalent to color index 44. | `04:BC42`, `04:BC75` |
| Small effect slot at D | +$13 | 1 | Remaining eligible advances. No decrement on a failed player gate or while $1F2C is set. | `02:FEE4`, `04:BC08`, `04:BC0A`, `04:BC5C` |
| Small effect slot at D | +$14 | 2 | Bank $05 cursor. While running it points to the current duration byte, not the next record. Each ordinary instruction is three bytes. | `04:BC3C`, `04:BC56`, `04:BC19`, `04:BC29`, `04:BC5A`, `04:BC62` |
| Small effect slot at D | +$18 | 1 | Color count in words, zero-extended for the copy loop. | `04:BC4F`, `04:BC6D`, `04:BC6F`, `04:BC72` |
| Low WRAM | $1FAE | 1 | Stage selector. Only value $02 activates the inventory filter here. | `02:FE79`, `02:FE7C` |
| Low WRAM | $1FC0 | 1 | Bit 6 indicates Triad Thunder ownership for stage $02. The other bits do not affect the branch. | `02:FE80`, `02:FE83` |
| Low WRAM | $09FF | 1 | Player health in bits 0 through 6 for this gate. | `02:FEF1`, `02:FEF4` |
| Low WRAM | $1F5F | 1 | Bit 7 suppresses both waiting and running writes before either coordinate is tested. | `02:FEF8`, `02:FEFB` |
| Low WRAM | $09DD | 2 | Player integer X in pixels, compared as an unsigned word. | `02:FF08`, `02:FF0B`, `02:FF10` |
| Low WRAM | $09E0 | 2 | Player integer Y in pixels, compared as an unsigned word. | `02:FF15`, `02:FF18`, `02:FF1D` |
| $06:DBE1 + selector * 8 | +$00 | 8 | Left, right, top and bottom in unsigned pixel words. Selector $00 covers X [$0100,$0580) and Y [$0700,$0900). Selector $11 uses X [$0600,$0BFF) and Y [$0100,$037F) despite its shared header. | `02:FF0B`, `02:FF10`, `02:FF18`, `02:FF1D` |
| Low WRAM | $1F2C | 1 | Any nonzero value inhibits the running clock. Initial writes do not read it. | `04:BC05`, `04:BC08`, `02:FEDD` |
| $05:8000 + selector * 2 | +$00 | 2 | Little-endian script header offset in bank $05. The reviewed directory has selectors $00 through $67. The code itself has no bounds check. | `04:BC37`, `04:BC39` |
| Program header in bank $05 | +$00 | 2 | Destination byte offset followed by color count in words. The next byte begins the frame sequence. | `04:BC40`, `04:BC4D`, `04:BC56` |
| Frame in bank $05 | +$00 | 3 | Duration byte and a little-endian source offset in bank $0C. On advance only, a zero duration makes the following word a relative displacement based at that word. | `04:BC1B`, `04:BC20`, `04:BC22`, `04:BC27`, `04:BC62` |
| Low WRAM | $0010 | 3 | Temporary 24-bit color pointer. The 16-bit store at $0012 also clears $0013, outside the pointer. | `04:BC64`, `04:BC6A`, `04:BC7E` |
| Low WRAM | $0002 | 2 | Scratch word count for the copy. Both source and destination advance two bytes per iteration. | `04:BC72`, `04:BC87`, `04:BC8A` |
| Low WRAM | $0300 | 256 | Palette buffer range addressed by these programs using an eight-bit byte offset and aligned word stores. | `04:BC75`, `04:BC80` |
| Low WRAM | $00A1 | 1 | Request byte incremented after the copy. The actual transfer occurs outside this routine. | `04:BC8F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:F58D` | `A4 F6` | `00` | `00:F6A4` | `00:DB1B` | Effect $33 indexes the program-bank words at $00:F527 by $66 bytes. |
| `00:F6A5` | `6C FE 02` | encoded | `02:FE6C` | `00:F6A4` | Long call from the wrapper to the palette actor. |
| `02:FE71` | `77 FE` | `02` | `02:FE77` | `02:FE6E` | State $00 starts the inventory and duplicate checks. |
| `02:FE73` | `D1 FE` | `02` | `02:FED1` | `02:FE6E` | State $02 waits for the player gate. |
| `02:FE75` | `E1 FE` | `02` | `02:FEE1` | `02:FE6E` | State $04 retests the gate before stepping. |
| `02:FE94` | `02 D9 02` | encoded | `02:D902` | `02:FE93` | Inventory rejection stores the $87 event marker when present. |
| `02:FEB8` | `17 D9 02` | encoded | `02:D917` | `02:FEB7` | Duplicate rejection clears the marker when present. |
| `02:FED2` | `EF FE` | `02` | `02:FEEF` | `02:FED1` | Near call to test first-write eligibility. |
| `02:FEE2` | `EF FE` | `02` | `02:FEEF` | `02:FEE1` | Near call to test continued eligibility. |
| `02:FEDE` | `2D BC 04` | encoded | `04:BC2D` | `02:FEDD` | Long jump into program initialization. |
| `02:FEE7` | `02 BC 04` | encoded | `04:BC02` | `02:FEE6` | Long jump into the active countdown. |
| `05:8000` | `71 83` | `05` | `05:8371` | `04:BC39` | Selector $00 reads a header with a byte offset of $B4 and a count of six words. |
| `05:8022` | `71 83` | `05` | `05:8371` | `04:BC39` | Selector $11 aliases selector $00 in the directory but has a different rectangle. |
| `05:806A` | `64 84` | `05` | `05:8464` | `04:BC39` | Selector $35 has three four-tick frames and loops via the displacement at $05:8470. |
| `05:806C` | `95 84` | `05` | `05:8495` | `04:BC39` | Selector $36 has four durations of 4, 4, 4 and 63. The fourth starts at $05:84A0. |
| `05:807E` | `70 85` | `05` | `05:8570` | `04:BC39` | Selector $3F is a directory example whose first duration is zero. Gameplay use is unconfirmed. |
| `05:8467` | `DC D0` | `0C` | `0C:D0DC` | `04:BC62` | Selector $35 frame zero supplies this source offset. The writer supplies bank $0C separately. |
| `05:84A1` | `66 D1` | `0C` | `0C:D166` | `04:BC62` | Selector $36 frame three supplies the offset for a 16-word copy. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DB07

Visit active small effects. REP forces 16-bit A before loading D, then SEP sets 8-bit A and indexes for dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:DB07   8   8   REP #$20
00:DB09  16   8   LDA #$1818        ; Begin at the first 32-byte slot.
00:DB0C  16   8   TCD               ; Select the current slot as the direct page.
00:DB0D  16   8   SEP #$30
00:DB0F   8   8   LDA $00
00:DB11   8   8   BEQ $00:DB1E      ; A zero activity byte skips the handler.
00:DB13   8   8   LDA #$80
00:DB15   8   8   TRB $0E           ; Clear bit 7 of the slot byte at +$0E.
00:DB17   8   8   LDA $0A           ; Double the effect ID to index program-bank words.
00:DB19   8   8   ASL A
00:DB1A   8   8   TAX
00:DB1B   8   8   JSR ($F527,X)     ; ID $33 selects the word at $00:F58D.
```

### 00:DB1E

Advance after the ordinary state-2 wait or successful palette update. Cleanup can return with 16-bit indexes, unused here before SEP.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1E   8   8   REP #$21          ; Clear carry and widen A for slot address arithmetic.
00:DB20  16   8   TDC
00:DB21  16   8   ADC #$0020        ; Step by $20 bytes.
00:DB24  16   8   CMP #$1D18
00:DB27  16   8   BCC $00:DB0C      ; Repeat below $1D18 for a total of 40 slots.
00:DB29  16   8   SEP #$30
00:DB2B   8   8   RTS
```

### 00:F6A4

Call the palette actor from its effect-table wrapper.

```asm
; Source    M   X   Instruction       Interpretation
00:F6A4   8   8   JSL $02FE6C       ; The long return goes back to $00:F6A8.
```

### 00:F6A8

Return to the small-effect pass. RTS has no width-dependent operand.

```asm
; Source    M   X   Instruction       Interpretation
00:F6A8   8   8   RTS               ; Return to $00:DB1E on the ordinary pass.
```

### 02:FE6C

Use the 8-bit indexes supplied by the small-effect pass.

```asm
; Source    M   X   Instruction       Interpretation
02:FE6C   8   8   LDX $01           ; The state is already a byte offset into three words.
02:FE6E   8   8   JMP ($FE71,X)     ; Jump in bank $02 without pushing another return address.
```

### 02:FE77

Apply the stage $02 inventory rule before searching for duplicates.

```asm
; Source    M   X   Instruction       Interpretation
02:FE77   8   8   SEP #$30
02:FE79   8   8   LDA $1FAE
02:FE7C   8   8   CMP #$02
02:FE7E   8   8   BNE $02:FE9D      ; All other stages bypass the inventory filter.
02:FE80   8   8   BIT $1FC0         ; BIT copies bit 6 of the Triad Thunder ownership byte into V.
02:FE83   8   8   BVS $02:FE97      ; Take the acquired path when V is set.
02:FE85   8   8   LDA $0B
02:FE87   8   8   CMP #$11
02:FE89   8   8   BCC $02:FE9D      ; Without the weapon, selectors below $11 pass.
02:FE8B   8   8   CMP #$58
02:FE8D   8   8   BCS $02:FE93      ; Selectors from $58 upward fail this path.
02:FE8F   8   8   CMP #$20
02:FE91   8   8   BCS $02:FE9D      ; Accept $20 through $57. The remaining $11 through $1F fall through to rejection.
02:FE93   8   8   JML $02D902       ; Reject this placement using the $87 marker path.
```

### 02:FE97

Check the acquired-weapon branch.

```asm
; Source    M   X   Instruction       Interpretation
02:FE97   8   8   LDA $0B
02:FE99   8   8   CMP #$11
02:FE9B   8   8   BCC $02:FE93      ; Reject selectors below $11. All other values enter the scan.
```

### 02:FE9D

Compare ID and selector as a word in other occupied slots.

```asm
; Source    M   X   Instruction       Interpretation
02:FE9D   8   8   REP #$30          ; Use 16-bit A and indexes for the full scan.
02:FE9F  16  16   LDX #$1818
02:FEA2  16  16   LDA $0000,X       ; Read both activity and state from the candidate.
02:FEA5  16  16   BEQ $02:FEBB      ; Skip a zero word.
02:FEA7  16  16   TDC
02:FEA8  16  16   STA $0000         ; Save the current direct-page address for CPX.
02:FEAB  16  16   CPX $0000
02:FEAE  16  16   BEQ $02:FEBB      ; Skip this actor's own address.
02:FEB0  16  16   LDA $000A,X       ; Read the candidate ID and selector, irrespective of its coordinates.
02:FEB3  16  16   CMP $0A
02:FEB5  16  16   BNE $02:FEBB      ; A different key continues the scan.
02:FEB7  16  16   JML $02D917       ; A matching key uses the zero marker path.
```

### 02:FEBB

Finish admission without initializing the clock.

```asm
; Source    M   X   Instruction       Interpretation
02:FEBB  16  16   TXA
02:FEBC  16  16   CLC
02:FEBD  16  16   ADC #$0020        ; Advance to the next 32-byte effect.
02:FEC0  16  16   TAX
02:FEC1  16  16   CMP #$1D18
02:FEC4  16  16   BCC $02:FEA2      ; Continue until the exclusive end at $1D18.
02:FEC6  16  16   SEP #$30
02:FEC8   8   8   LDA #$80
02:FECA   8   8   TSB $00           ; Set activity bit 7 while preserving the other bits.
02:FECC   8   8   LDA #$02
02:FECE   8   8   STA $01           ; State 2 waits for player eligibility on a later dispatch.
02:FED0   8   8   RTL               ; No header or frame has been read yet.
```

### 02:D902

Handle inventory rejection for a placement with an optional event marker.

```asm
; Source    M   X   Instruction       Interpretation
02:D902   8   8   SEP #$20
02:D904   8   8   REP #$10
02:D906   8  16   LDX $0C           ; Read the slot's 16-bit event marker offset.
02:D908   8  16   BEQ $02:D928      ; Skip the marker write for a null offset.
02:D90A   8  16   PHB
02:D90B   8  16   LDA #$7E
02:D90D   8  16   PHA
02:D90E   8  16   PLB               ; Use bank $7E while addressing the marker.
02:D90F   8  16   LDA #$87
02:D911   8  16   STA $0000,X       ; Write $87 at $7E:0000 plus the offset.
02:D914   8  16   PLB
02:D915   8  16   BRA $02:D928      ; Continue to shared slot cleanup.
```

### 02:D917

Handle a duplicate from the 16-bit scan.

```asm
; Source    M   X   Instruction       Interpretation
02:D917  16  16   SEP #$20
02:D919   8  16   REP #$10
02:D91B   8  16   LDX $0C           ; Read the same optional marker offset.
02:D91D   8  16   BEQ $02:D928      ; A null offset goes straight to cleanup.
02:D91F   8  16   PHB
02:D920   8  16   LDA #$7E
02:D922   8  16   PHA
02:D923   8  16   PLB               ; Select WRAM bank $7E.
02:D924   8  16   STZ $0000,X       ; Clear the marker byte for the duplicate.
02:D927   8  16   PLB               ; Restore the incoming data bank.
```

### 02:D928

Release only selected slot words on either rejection path.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8  16   REP #$20
02:D92A  16  16   STZ $00           ; Clear activity and state.
02:D92C  16  16   STZ $02           ; Clear the word at +$02.
02:D92E  16  16   STZ $0E           ; Clear +$0E and +$0F. The timer and script pointer survive as stale bytes.
02:D930  16  16   SEP #$20
02:D932   8  16   RTL               ; Return with 8-bit A and 16-bit indexes.
```

### 02:FED1

Test for the first eligible write.

```asm
; Source    M   X   Instruction       Interpretation
02:FED1   8   8   JSR $FEEF         ; Call the player gate, which returns carry and restores 8-bit A and indexes.
02:FED4   8   8   BCS $02:FED7      ; Carry set admits this placement to state 4.
02:FED6   8   8   RTL               ; Keep waiting without consuming a frame.
```

### 02:FED7

Start the program on the successful waiting update.

```asm
; Source    M   X   Instruction       Interpretation
02:FED7   8   8   LDA #$04
02:FED9   8   8   STA $01           ; Set state 4 before loading the header.
02:FEDB   8   8   LDA $0B           ; Pass the selector in A.
02:FEDD   8   8   JML $04BC2D       ; Tail-call initialization, bypassing the running clock and $1F2C test.
```

### 02:FEE1

Recheck the same conditions on every running dispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:FEE1   8   8   JSR $FEEF         ; Test health, the global bit and position again.
02:FEE4   8   8   BCC $02:FEEA      ; On failure, preserve the timer and current instruction.
02:FEE6   8   8   JML $04BC02       ; Only eligible updates reach the decrement path.
```

### 02:FEEA

Return from a failed running gate.

```asm
; Source    M   X   Instruction       Interpretation
02:FEEA   8   8   RTL               ; Leave state 4 intact.
```

### 02:FEEF

Test player eligibility and the selector's unsigned half-open rectangle. Absolute table reads assume DB=$06.

```asm
; Source    M   X   Instruction       Interpretation
02:FEEF   8   8   SEP #$20
02:FEF1   8   8   LDA $09FF
02:FEF4   8   8   AND #$7F          ; Ignore the high bit when testing player health.
02:FEF6   8   8   BEQ $02:FF25      ; Zero health fails the gate.
02:FEF8   8   8   BIT $1F5F
02:FEFB   8   8   BMI $02:FF25      ; Bit 7 of $1F5F also suppresses the writer.
02:FEFD   8   8   REP #$30
02:FEFF  16  16   LDA $0B
02:FF01  16  16   AND #$00FF        ; Keep only the selector despite the 16-bit read.
02:FF04  16  16   ASL A
02:FF05  16  16   ASL A
02:FF06  16  16   ASL A
02:FF07  16  16   TAX               ; Multiply by eight for four little-endian boundary words.
02:FF08  16  16   LDA $09DD
02:FF0B  16  16   CMP $DBE1,X
02:FF0E  16  16   BCC $02:FF25      ; Reject player X below the left edge.
02:FF10  16  16   CMP $DBE3,X
02:FF13  16  16   BCS $02:FF25      ; Reject X at or beyond the right edge.
02:FF15  16  16   LDA $09E0
02:FF18  16  16   CMP $DBE5,X
02:FF1B  16  16   BCC $02:FF25      ; Reject player Y above the top edge.
02:FF1D  16  16   CMP $DBE7,X
02:FF20  16  16   BCS $02:FF25      ; Reject Y at or beyond the bottom edge.
02:FF22  16  16   SEP #$31          ; Set carry and return both register widths to eight bits.
02:FF24   8   8   RTS
```

### 02:FF25

Fail the gate. Coordinate failures enter with both widths at 16 bits and the same SEP normalizes either path.

```asm
; Source    M   X   Instruction       Interpretation
02:FF25   8   8   SEP #$30          ; Restore 8-bit A and indexes for the caller.
02:FF27   8   8   REP #$01          ; Clear carry without changing either width.
02:FF29   8   8   RTS
```

### 04:BC02

Advance an active program only on an eligible expiration.

```asm
; Source    M   X   Instruction       Interpretation
04:BC02   8   8   PHP
04:BC03   8   8   SEP #$30
04:BC05   8   8   LDA $1F2C         ; Read the inhibit byte before touching the timer.
04:BC08   8   8   BNE $04:BC00      ; Nonzero takes the shared status restore without changing DB.
04:BC0A   8   8   DEC $13           ; Decrement the byte with wraparound.
04:BC0C   8   8   BNE $04:BC00      ; A nonzero result holds the current frame without rewriting its words.
04:BC0E   8   8   PEA $0605         ; Push $06 then $05. The first PLB selects the script bank and the second later sets DB to $06.
04:BC11   8   8   PLB
04:BC12   8   8   REP #$21          ; Clear carry and widen only A.
04:BC14  16   8   LDA $14
04:BC16  16   8   ADC #$0003        ; Skip the previous duration and 16-bit color pointer.
04:BC19  16   8   STA $14           ; Save the candidate instruction address.
04:BC1B  16   8   LDA ($14)         ; Read through the slot pointer in bank $05.
04:BC1D  16   8   AND #$00FF
04:BC20  16   8   BNE $04:BC58      ; A nonzero low byte is a duration. Go directly to the writer.
04:BC22  16   8   INC $14           ; Move from the zero marker to the first displacement byte.
04:BC24  16   8   LDA $14
04:BC26  16   8   CLC
04:BC27  16   8   ADC ($14)         ; Add the stored displacement modulo $10000 to its own address. In selector $35 the word $FFF6 at $05:8470 leads to $05:8466.
04:BC29  16   8   STA $14           ; Replace the cursor with the loop target.
04:BC2B  16   8   BRA $04:BC58      ; Use that target immediately without another zero test.
```

### 04:BC00

Restore saved flags when inhibited or when holding a frame.

```asm
; Source    M   X   Instruction       Interpretation
04:BC00   8   8   PLP               ; Pop the status saved at $04:BC02.
```

### 04:BC01

Resume the effect wrapper with its original widths.

```asm
; Source    M   X   Instruction       Interpretation
04:BC01   8   8   RTL               ; No script bank was selected on this exit.
```

### 04:BC2D

Initialize from the selector supplied at $02:FEDB.

```asm
; Source    M   X   Instruction       Interpretation
04:BC2D   8   8   PHP
04:BC2E   8   8   PEA $0605         ; Arrange $05 for script reads and $06 for exit.
04:BC31   8   8   PLB               ; Select DB=$05.
04:BC32   8   8   REP #$30
04:BC34  16  16   AND #$00FF        ; Ignore the hidden high byte of A after widening.
04:BC37  16  16   ASL A             ; Each directory entry takes two bytes.
04:BC38  16  16   TAX
04:BC39  16  16   LDA $8000,X       ; Read the header address from $05:8000 plus selector times two.
04:BC3C  16  16   STA $14           ; Keep the header pointer in the effect slot.
04:BC3E  16  16   SEP #$20
04:BC40   8  16   LDA ($14)         ; Read the destination as a byte, not a color index.
04:BC42   8  16   STA $0F           ; Store the offset from $0300.
04:BC44   8  16   REP #$20
04:BC46  16  16   LDA $14
04:BC48  16  16   INC A
04:BC49  16  16   STA $14           ; Advance by one byte to the word count.
04:BC4B  16  16   SEP #$20
04:BC4D   8  16   LDA ($14)         ; Read an unsigned count of colors.
04:BC4F   8  16   STA $18           ; Cache the count for subsequent writes.
04:BC51   8  16   REP #$20
04:BC53  16  16   LDA $14
04:BC55  16  16   INC A
04:BC56  16  16   STA $14           ; Header plus two points to the first frame. Fall straight into its write.
```

### 04:BC58

Copy a frame on initialization or expiration. Advance arrives with 8-bit indexes and initialization with 16-bit indexes. SEP normalizes both.

```asm
; Source    M   X   Instruction       Interpretation
04:BC58  16  16   SEP #$30          ; Narrow A and both indexes.
04:BC5A   8   8   LDA ($14)         ; The current instruction starts with a duration, unconditionally read even on initialization.
04:BC5C   8   8   STA $13           ; Reload the remaining count in the slot.
04:BC5E   8   8   LDY #$01
04:BC60   8   8   REP #$20
04:BC62  16   8   LDA ($14),Y       ; Read the 16-bit source offset one byte after the duration.
04:BC64  16   8   STA $0010         ; Set the low word of the global source pointer.
04:BC67  16   8   LDA #$000C
04:BC6A  16   8   STA $0012         ; Set source bank $0C and zero the adjacent byte.
04:BC6D  16   8   LDA $18
04:BC6F  16   8   AND #$00FF        ; Only the low byte of the slot count participates.
04:BC72  16   8   STA $0002         ; Set a 16-bit loop counter.
04:BC75  16   8   LDX $0F           ; X is an 8-bit byte offset from the palette base.
04:BC77  16   8   LDY #$00
04:BC79  16   8   PHD               ; Save the actor's direct page.
04:BC7A  16   8   PEA $0000
04:BC7D  16   8   PLD               ; D becomes zero so [$10] uses the global scratch pointer.
04:BC7E  16   8   LDA [$10],Y       ; Read a 16-bit color from bank $0C at source plus Y.
04:BC80  16   8   STA $0300,X       ; Write one word at $0300 plus X in low RAM.
04:BC83  16   8   INX               ; Increment X twice for the next output word.
04:BC84  16   8   INX
04:BC85  16   8   INY               ; Increment Y twice for the next input word.
04:BC86  16   8   INY
04:BC87  16   8   DEC $0002         ; Decrement after the copy.
04:BC8A  16   8   BNE $04:BC7E      ; Repeat until the word count reaches zero.
04:BC8C  16   8   PLD               ; Restore the effect slot as D.
04:BC8D  16   8   SEP #$20
04:BC8F   8   8   INC $00A1         ; Increment the request byte once per completed copy.
04:BC92   8   8   PLB               ; Load the remaining stacked byte, $06, into DB.
04:BC93   8   8   PLP               ; Restore the entry status.
```

### 04:BC94

Return to the wrapper after a completed write.

```asm
; Source    M   X   Instruction       Interpretation
04:BC94   8   8   RTL               ; The palette actor itself used a long jump into this routine.
```

## Sources

- `docs/levels/native-level-animation.md`
- `ROMExporter/NativePalettePrograms.cs`
- `XSharp/Engine/Demos/MoviePaletteImport.cs`

## Open questions

- Static decoding only. No live checks of dispatch cadence, competing palette writers, hardware uploads or visible timing.
- The spatial comparisons assume DB=$06, consistent with the bank setup at $00:8036 and the address used in NativePalettePrograms.Bounds. The full call chain was not traced for every caller.
- Selectors $3F, $40, $41, $46, $47 and $5A through $5C have no ordinary first frame. Their initial duration is zero and their following word is $FFFF. NativePalettePrograms.Read would reject the self-target before any frame is recorded. This does not establish whether those selectors reach the native writer in gameplay.
- The meaning of the global inhibit bits beyond the tested conditions and the later consumer of $00A1 remain open.
