# X2 — Hanged Reploid support and eight-update motion cycle

Small-slot ID $0F is allocated by the X2 Hanged Reploid. Its child starts 20 pixels above the parent, moves four pixels upward per update and resets its integer Y every eighth move before drawing. The parent reads the remaining count to choose the child X position. The support has no direct placements, independent expiry or local release. The parent holds the address and can clear it.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Small support D | +$00 | 1 | Activation is one for a normal successful allocation. Bit 7 is clear so the restricted pass skips its motion. The parent clears the first word to release it. | `01:BE5D`, `80:D010`, `80:D039`, `01:C2B3` |
| Small support D | +$01 | 1 | The parent writes zero. Initialization sets two for the cyclic motion phase. | `01:BE6F`, `01:ECFB`, `01:ED25` |
| Small support D | +$02 | 2 | Two additional child state bytes cleared during setup and release. The child does not dispatch on either. | `01:BE72`, `01:BE75`, `01:C2B6` |
| Small support D | +$05 | 2 | Child integer X supplied by the parent and refreshed during sway. The child has no local horizontal integration. | `01:BE7F`, `01:BEBD`, `00:D85C` |
| Small support D | +$07 | 3 | Fraction then integer Y. The parent copies integer Y minus 20. Every child step subtracts 1024 subpixels and wrap restores just the integer part. | `01:BE88`, `01:ED06`, `00:DA05`, `00:DA0A`, `00:DA16`, `01:ED38` |
| Small support D | +$0A | 1 | ID $0F selects this support only in the $F653 pool. No parameter byte is required. | `01:BE62`, `80:D018`, `80:D03F` |
| Small support D | +$0E | 1 | Visibility bit 7 clears on dispatch. An accepted inner camera test sets $81 even if no queue entry remains. | `80:D016`, `80:D03D`, `00:D87B`, `00:D882` |
| Small support D | +$11 | 1 | Attribute byte copied once from the parent. | `01:BE65`, `01:BE67` |
| Small support D | +$12 | 1 | Draw queue byte offset four. | `01:ED21`, `00:D886` |
| Small support D | +$16 | 1 | Selector family $0D, requested with pose $12 on initialization. | `01:ED17`, `01:ED1B` |
| Small support D | +$18 | 1 | One parent metadata byte copied on allocation. | `01:BE6A`, `01:BE6C` |
| Small support D | +$1A | 2 | Integer Y of the first update, restored after every eight active motions. | `01:ED08`, `01:ED36` |
| Small support D | +$1C | 2 | Signed step $0400 applied with subtraction. The support moves upward. | `01:ED0D`, `00:DA08`, `00:DA0E` |
| Small support D | +$1E | 1 | Cleared by the parent. The neighboring countdown is initialized in the child. | `01:BE78` |
| Small support D | +$1F | 1 | Countdown observed by the parent with a word read and low-byte mask. Reset to eight on the same update that decrements it to zero. | `01:ED13`, `01:ED2C`, `01:ED32`, `01:BEAC`, `01:BEAF` |
| Hanged Reploid D | +$02 | 1 | Action zero requests support and success alone advances it to two. The outer camera exit can override this value to four. | `01:BE1C`, `01:BE28`, `01:BE95`, `01:BE42` |
| Hanged Reploid D | +$36 | 2 | One-way child slot address. No ownership test at release. | `01:BE59`, `01:BEAA`, `01:C2AF`, `01:C2B9` |
| Hanged Reploid D | +$38 | 2 | Parent anchor X, also used as the child X when its count is below five. | `01:BE13`, `01:BEA2`, `01:BEBB` |
| Shared WRAM | $00EB | 1 | Count of addresses in the selected 32-word draw queue at $07C0. | `00:D8DA`, `00:D8E6`, `00:D8EB` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D04D` | `59 D8 00` | encoded | `00:D859` | `80:D04C` | The draw service does not call the controller. |
| `80:F727` | `FB EC 01` | encoded | `01:ECFB` | `80:F726` | The explicit long operand selects the small-slot update in bank $01. |
| `01:ED1C` | `90 C6 08` | encoded | `08:C690` | `01:ED1B` | Request selector $12. $08:C690 uses PHP and PLP to return with the calling widths. |
| `01:ED29` | `02 DA 00` | encoded | `00:DA02` | `01:ED28` | $00:DA02 preserves status and subtracts +$1C from the three-byte Y coordinate at +$07. |
| `01:ED3D` | `73 C6 08` | encoded | `08:C673` | `01:ED3C` | Advance the current pose once. Y wrap does not restart the pose. |
| `01:ED41` | `59 D8 00` | encoded | `00:D859` | `01:ED40` | Tail transfer to the inner camera test. A failed test clears visibility, leaving the slot active. There is no child call to linked retirement. |
| `80:FCB4` | `E2 BD 01` | encoded | `01:BDE2` | `80:FCB3` | The bank $01 handler keeps a link to an independently scheduled small slot. |
| `01:BE26` | `F6 C2` | `01` | `01:C2F6` | `01:BE25` | Refresh the parent acceleration byte. |
| `01:BE2E` | `73 C6 08` | encoded | `08:C673` | `01:BE2D` | The close-distance release can return X16, while the other action paths can return X8. This JSL has fixed width and the pose service preserves status. The next camera test also tolerates either X width. |
| `01:BE32` | `13 D8 00` | encoded | `00:D813` | `01:BE31` | Run an action before testing parent retirement. |
| `01:BE38` | `59 D8 00` | encoded | `00:D859` | `01:BE37` | The inner draw test is separate from the outer retirement window. |
| `01:BE3C` | `AC C2` | `01` | `01:C2AC` | `01:BE3B` | Release the stored small-slot address first. The helper saves incoming status, handling X8 and X16. |
| `01:BE50` | `97 DA 00` | encoded | `00:DA97` | `01:BE4F` | The first-word scan returns M8/X16 on both paths. The BNE at $01:BE53 sees wide indices. |
| `01:BE90` | `90 C6 08` | encoded | `08:C690` | `01:BE8F` | D is still the parent. Restart its selector one. Its saved flags restore X16 after the call. |
| `01:BDEE` | `22 DA 00` | encoded | `00:DA22` | `01:BDED` | The ordinary actor initializer selects phase two and prepares the motion fields. |
| `01:BE0C` | `90 C6 08` | encoded | `08:C690` | `01:BE0B` | Set parent selector one. The separate small child is first requested during the live dispatch. |
| `01:BEE1` | `90 C6 08` | encoded | `08:C690` | `01:BEE0` | Change the parent selector while retaining the link. |
| `01:BEEB` | `98 C2` | `01` | `01:C298` | `01:BEEA` | Parent zone zero checks the support region. A nonzero result selects release. There is no damage call from the small child. |
| `01:BEF2` | `98 C2` | `01` | `01:C298` | `01:BEF1` | Zone two selects action six on a hit. |
| `01:BEF9` | `98 C2` | `01` | `01:C298` | `01:BEF8` | Zone four selects action eight on a hit. |
| `01:BF00` | `98 C2` | `01` | `01:C298` | `01:BEFF` | Zone six can choose a separate death phase. |
| `01:BF1B` | `52 D7 08` | encoded | `08:D752` | `01:BF1A` | Schedule the intact parent death path. |
| `01:BF24` | `90 C6 08` | encoded | `08:C690` | `01:BF23` | Schedule release while leaving the link in place. |
| `01:C2A6` | `9A D7 08` | encoded | `08:D79A` | `01:C2A5` | The player weapon service returns its result in A. The following SEP restores byte widths without changing Z or N. |
| `01:BF7F` | `AC C2` | `01` | `01:C2AC` | `01:BF7E` | Clear the linked slot before assigning eight HP to the released parent. |
| `01:C0A4` | `AC C2` | `01` | `01:C2AC` | `01:C0A3` | Unlink the child before the corresponding effect request. |
| `01:C11B` | `AC C2` | `01` | `01:C2AC` | `01:C11A` | The helper is also called with M16. It restores these widths, so the following SEP explicitly returns A to byte mode. |
| `01:C127` | `AC C2` | `01` | `01:C2AC` | `01:C126` | Select step $0C after the common clear. |
| `01:C190` | `AC C2` | `01` | `01:C2AC` | `01:C18F` | The helper safely skips a zero link. |
| `01:C1DE` | `AC C2` | `01` | `01:C2AC` | `01:C1DD` | This cleanup also tests the saved link before clearing. |
| `01:C27C` | `AC C2` | `01` | `01:C2AC` | `01:C27B` | Unlinking precedes other effect allocations on this path. |
| `80:CEEA` | `E3 D1` | `80` | `80:D1E3` | `80:CEE9` | Select the parent update pass before the later small-slot pass. |
| `80:CEEF` | `C1 D1` | `80` | `80:D1C1` | `80:CEEE` | This can allocate a support before the small-slot selection at $CF2F later in the same scheduler path. |
| `80:CF35` | `2D D0` | `80` | `80:D02D` | `80:CF34` | Otherwise the restricted pass can redraw without decrementing the child countdown. |
| `80:CF3A` | `08 D0` | `80` | `80:D008` | `80:CF39` | The child reads its current local state even when allocated earlier in the same scheduler pass. |
| `80:F671` | `26 F7` | `80` | `80:F726` | `80:D01C` | Ordinary scan. Word at $F653 + 2*$0F selects this same-bank bridge. |
| `80:F671` | `26 F7` | `80` | `80:F726` | `80:D043` | Restricted scan. Word at $F653 + 2*$0F selects this same-bank bridge. |
| `01:ED00` | `04 ED` | `01` | `01:ED04` | `01:ECFD` | Phase $00 snapshots Y and configures the slot. |
| `01:ED02` | `28 ED` | `01` | `01:ED28` | `01:ECFD` | Phase $02 moves and periodically resets integer Y. |
| `80:FBB0` | `B3 FC` | `80` | `80:FCB3` | `80:D225` | Type 3 ID $11 at $FB8E + $22 reaches the Hanged Reploid. |
| `01:BE45` | `4F BE` | `01` | `01:BE4F` | `01:BE2A` | Action zero requests a free small slot. |
| `01:BE47` | `9A BE` | `01` | `01:BE9A` | `01:BE2A` | Action two uses the child countdown to choose X. |
| `01:BE49` | `3C BF` | `01` | `01:BF3C` | `01:BE2A` | Action four dispatches the released body. |
| `01:BE4B` | `8D C0` | `01` | `01:C08D` | `01:BE2A` | Action six dispatches the headless body. |
| `01:BE4D` | `EE C0` | `01` | `01:C0EE` | `01:BE2A` | Action eight dispatches the remaining head. |
| `01:BDE7` | `ED BD` | `01` | `01:BDED` | `01:BDE4` | The parent initializes. |
| `01:BDE9` | `21 BE` | `01` | `01:BE21` | `01:BDE4` | The live parent dispatches support and other actions. |
| `01:BDEB` | `70 C2` | `01` | `01:C270` | `01:BDE4` | The parent death phase has its own subdispatch. |
| `00:D893` | `DA D8` | `00` | `00:D8DA` | `00:D88C` | Draw offset four selects the third near word in the queue dispatch table. |
| `01:BEA6` | `08 C3` | `06` | `06:C308` | `01:BEA5` | Parent sway displacement table. DB=$06 and a byte offset from the masked frame field. |
| `01:C29F` | `D8 C2` | `06` | `06:C2D8` | `01:C29E` | Parent weapon-hit descriptors, selected by even offset with DB=$06. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D008

Visit occupied small slots in increasing direct-page order.

```asm
; Source    M   X   Instruction       Interpretation
80:D008   8   8   REP #$20          ; This listing uses the bank $80 mirror of bank $00. First direct page $1818.
80:D00A  16   8   LDA #$1818
80:D00D  16   8   TCD
80:D00E  16   8   SEP #$30          ; Normalize both widths before testing each slot.
80:D010   8   8   LDA $00
80:D012   8   8   BEQ $80:D01F      ; Skip zero. The ordinary pass accepts either sign for a nonzero activation byte.
80:D014   8   8   LDA #$80
80:D016   8   8   TRB $0E           ; Remove bit 7 of the previous visibility value before updating.
80:D018   8   8   LDA $0A
80:D01A   8   8   ASL A
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; The byte ID is doubled to index the program-bank word table at $F653.
```

### 80:D01F

Advance after a small-slot return.

```asm
; Source    M   X   Instruction       Interpretation
80:D01F   8   8   REP #$21          ; Word A and clear carry independently of the incoming index width. No use of X until after SEP.
80:D021  16   8   TDC
80:D022  16   8   ADC #$0020
80:D025  16   8   CMP #$1D18
80:D028  16   8   BCC $80:D00D      ; The last of 40 slots begins at $1CF8. $1D18 is exclusive.
80:D02A  16   8   SEP #$30
80:D02C   8   8   RTS
```

### 80:D02D

Use the restricted scan for the same pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D02D   8   8   REP #$20
80:D02F  16   8   LDA #$1818
80:D032  16   8   TCD
80:D033  16   8   SEP #$30
80:D035   8   8   LDA $00
80:D037   8   8   BEQ $80:D050      ; An empty slot is skipped.
80:D039   8   8   BPL $80:D048      ; Nonnegative occupied slots bypass the controller. Only an activation byte with bit 7 set reaches the call.
80:D03B   8   8   LDA #$80
80:D03D   8   8   TRB $0E
80:D03F   8   8   LDA $0A
80:D041   8   8   ASL A
80:D042   8   8   TAX
80:D043   8   8   JSR ($F653,X)     ; Use the same word directory and skip the redraw path after the call.
80:D046   8   8   BRA $80:D050
```

### 80:D048

Redraw selected positive slots without updating.

```asm
; Source    M   X   Instruction       Interpretation
80:D048   8   8   LDA $0E
80:D04A   8   8   BPL $80:D050      ; Test visibility bit 7. A clear bit skips even the inner draw.
80:D04C   8   8   JSL $00D859       ; The draw service does not call the controller.
```

### 80:D050

Advance the restricted pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D050   8   8   REP #$21          ; Normalize word A and clear carry before adding $20. Either index width works.
80:D052  16   8   TDC
80:D053  16   8   ADC #$0020
80:D056  16   8   CMP #$1D18
80:D059  16   8   BCC $80:D032      ; Loop to the direct-page transfer or finish with byte registers.
80:D05B  16   8   SEP #$30
80:D05D   8   8   RTS
```

### 80:F726

Call across banks and return to the near scan.

```asm
; Source    M   X   Instruction       Interpretation
80:F726   8   8   JSL $01ECFB       ; The explicit long operand selects the small-slot update in bank $01.
80:F72A   8   8   RTS               ; Both initialization and the tail draw return here. The near return is independent of width.
```

### 01:ECFB

Select initialization or periodic motion by even offset.

```asm
; Source    M   X   Instruction       Interpretation
01:ECFB   8   8   LDX $01           ; The small-slot pass sets M8/X8 before indexing the phase byte.
01:ECFD   8   8   JMP ($ED00,X)     ; Two program-bank words select the observed paths. The next controller begins at $01:ED44.
```

### 00:DA97

Allocate a small slot for the parent.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8   8   REP #$30
00:DA99  16  16   LDX #$1818
00:DA9C  16  16   LDA $0000,X
00:DA9F  16  16   BEQ $00:DAFF      ; First zero leading word wins. The scan does not reserve it automatically.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18
00:DAAA  16  16   BCC $00:DA9C      ; Fail after 40 slots at stride $20.
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; M8/X16 with Z clear and X at $1D18, beyond the pool.
00:DAB0   8  16   RTL
```

### 00:DAFF

Return a successful slot address.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set Z and M8 without narrowing the address in X.
00:DB01   8  16   RTL
```

### 01:ED04

Store the Y origin and set up an eight-update cycle.

```asm
; Source    M   X   Instruction       Interpretation
01:ED04   8   8   REP #$20
01:ED06  16   8   LDA $08           ; The parent supplied integer Y minus twenty at child +$08.
01:ED08  16   8   STA $1A           ; Save it at +$1A. This field is an anchor here, despite serving as horizontal velocity in other controllers.
01:ED0A  16   8   LDA #$0400
01:ED0D  16   8   STA $1C           ; Vertical step is $0400 in 8.8 fixed point. The motion helper subtracts it.
01:ED0F  16   8   SEP #$20
01:ED11   8   8   LDA #$08
01:ED13   8   8   STA $1F           ; Seed the local eight-count cycle.
01:ED15   8   8   LDA #$0D
01:ED17   8   8   STA $16           ; Set the selector family to $0D.
01:ED19   8   8   LDA #$12
01:ED1B   8   8   JSL $08C690       ; Request selector $12. $08:C690 uses PHP and PLP to return with the calling widths.
01:ED1F   8   8   LDA #$04
01:ED21   8   8   STA $12           ; Queue offset four for the later draw.
01:ED23   8   8   LDA #$02
01:ED25   8   8   STA $01           ; Use phase two next time. The initial return does not move the object or enqueue it for drawing.
01:ED27   8   8   RTL
```

### 01:ED28

Move upward first, then decrement the remaining count.

```asm
; Source    M   X   Instruction       Interpretation
01:ED28   8   8   JSL $00DA02       ; $00:DA02 preserves status and subtracts +$1C from the three-byte Y coordinate at +$07.
01:ED2C   8   8   DEC $1F
01:ED2E   8   8   BNE $01:ED3A      ; Nonzero skips the reset. The first seven post-move positions are 4 through 28 pixels above the anchor.
01:ED30   8   8   LDA #$08
01:ED32   8   8   STA $1F           ; The eighth update reloads eight. The intermediate position 32 pixels above the anchor is replaced before drawing.
01:ED34   8   8   REP #$20
01:ED36  16   8   LDA $1A
01:ED38  16   8   STA $08           ; Write only the integer word. The original fractional byte stays unchanged because every delta is an integer.
```

### 01:ED3A

Advance the pose and return through the draw service.

```asm
; Source    M   X   Instruction       Interpretation
01:ED3A  16   8   SEP #$20          ; On the reset path M16 reaches SEP. The taken branch arrives with M8. Both use X8.
01:ED3C   8   8   JSL $08C673       ; Advance the current pose once. Y wrap does not restart the pose.
01:ED40   8   8   JML $00D859       ; Tail transfer to the inner camera test. A failed test clears visibility, leaving the slot active. There is no child call to linked retirement.
```

### 00:D859

Gate drawing with the inner camera window.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140        ; The horizontal word difference plus 32 must be below 320 unsigned.
00:D868  16   8   BCS $00:D879
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100        ; The vertical difference plus 16 must be below 256 unsigned.
00:D877  16   8   BCC $00:D87E
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; Outside either bound only the visibility byte is cleared. The next small-slot pass can still update this effect.
00:D87D   8   8   RTL
```

### 00:D87E

Select the draw queue for a visible support.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Write $81 to the visibility byte.
00:D884   8   8   SEP #$30
00:D886   8   8   LDX $12           ; Read queue offset four for this child after selecting byte widths.
00:D888   8   8   BPL $00:D88C
00:D88A   8   8   LDX #$0A
00:D88C   8   8   JMP ($D88F,X)     ; Dispatch by byte offset in a word table. The child returns through this path directly to the bridge.
```

### 80:D211

Resolve the distinct parent through the type 3 table.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20          ; The normal $40-byte actor pass saves coordinates before switching back to byte A.
80:D213  16   8   LDA $05
80:D215  16   8   STA $22
80:D217  16   8   LDA $08
80:D219  16   8   STA $24
80:D21B  16   8   SEP #$20          ; The restricted pass can enter here directly with M8.
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E
80:D221   8   8   LDA $0A
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; The type 3 ID is doubled separately from small-slot ID $0F.
```

### 80:FCB3

Call the type 3 owner.

```asm
; Source    M   X   Instruction       Interpretation
80:FCB3   8   8   JSL $01BDE2       ; The bank $01 handler keeps a link to an independently scheduled small slot.
80:FCB7   8   8   RTS
```

### 01:BDE2

Locate the parent initialization and live update.

```asm
; Source    M   X   Instruction       Interpretation
01:BDE2   8   8   LDX $01
01:BDE4   8   8   JMP ($BDE7,X)     ; The parent phase is an even offset into its own table.
```

### 01:BE0F

Initialize the horizontal anchor and prepare action zero.

```asm
; Source    M   X   Instruction       Interpretation
01:BE0F   8   8   REP #$20
01:BE11  16   8   LDA $05
01:BE13  16   8   STA $38           ; Cache the parent integer X at +$38.
01:BE15  16   8   LDA #$C2F4
01:BE18  16   8   STA $20
01:BE1A  16   8   SEP #$20
01:BE1C   8   8   STZ $02           ; Clear the parent action and substep so the first active update requests support.
01:BE1E   8   8   STZ $03
01:BE20   8   8   RTL
```

### 01:BE21

Run an action before testing parent retirement.

```asm
; Source    M   X   Instruction       Interpretation
01:BE21   8   8   LDA $34
01:BE23   8   8   TSB $11
01:BE25   8   8   JSR $C2F6         ; Refresh the parent acceleration byte.
01:BE28   8   8   LDX $02
01:BE2A   8   8   JSR ($BE45,X)     ; Dispatch by even action offset. The first two entries create and position the support.
01:BE2D   8   8   JSL $08C673       ; The close-distance release can return X16, while the other action paths can return X8. This JSL has fixed width and the pose service preserves status. The next camera test also tolerates either X width.
01:BE31   8   8   JSL $00D813
01:BE35   8   8   BCS $01:BE3B      ; The outer test can retire the owner even on the update when the allocation succeeded.
01:BE37   8   8   JML $00D859       ; The inner draw test is separate from the outer retirement window.
```

### 01:BE3B

Clear a linked child before forcing the parent exit.

```asm
; Source    M   X   Instruction       Interpretation
01:BE3B   8   8   JSR $C2AC         ; Release the stored small-slot address first. The helper saves incoming status, handling X8 and X16.
01:BE3E   8   8   LDA #$04
01:BE40   8   8   STA $01           ; Select phase four and action four, overriding the result of the preceding action.
01:BE42   8   8   STA $02
01:BE44   8   8   RTL
```

### 01:BE4F

Try to reserve a small slot.

```asm
; Source    M   X   Instruction       Interpretation
01:BE4F   8   8   JSL $00DA97       ; The first-word scan returns M8/X16 on both paths. The BNE at $01:BE53 sees wide indices.
```

### 01:BE53

Activate the child and give it its initial coordinates.

```asm
; Source    M   X   Instruction       Interpretation
01:BE53   8  16   BNE $01:BE97      ; Failure jumps to the width reset. The parent remains in action zero for another attempt if still active.
01:BE55   8  16   SEP #$20
01:BE57   8  16   REP #$10
01:BE59   8  16   STX $36           ; Keep the 16-bit child address in the parent. No reciprocal parent field is installed.
01:BE5B   8  16   LDA #$01
01:BE5D   8  16   STA $0000,X       ; Activation one qualifies for the normal small-slot pass. Its sign is clear.
01:BE60   8  16   LDA #$0F
01:BE62   8  16   STA $000A,X       ; Assign ID $0F. The parent leaves +$0B untouched and the child does not read a subtype.
01:BE65   8  16   LDA $11
01:BE67   8  16   STA $0011,X       ; Copy +$11 and +$18 from the parent.
01:BE6A   8  16   LDA $18
01:BE6C   8  16   STA $0018,X
01:BE6F   8  16   STZ $0001,X       ; Clear the three child phase bytes and +$1E. The child will write +$1F itself.
01:BE72   8  16   STZ $0002,X
01:BE75   8  16   STZ $0003,X
01:BE78   8  16   STZ $001E,X
01:BE7B   8  16   REP #$20
01:BE7D  16  16   LDA $05
01:BE7F  16  16   STA $0005,X       ; Copy only integer X. The allocator leaves the previous subpixel bytes in place.
01:BE82  16  16   LDA $08
01:BE84  16  16   SEC
01:BE85  16  16   SBC #$0014
01:BE88  16  16   STA $0008,X       ; Set child integer Y to parent Y minus 20.
01:BE8B  16  16   SEP #$20
01:BE8D   8  16   LDA #$01
01:BE8F   8  16   JSL $08C690       ; D is still the parent. Restart its selector one. Its saved flags restore X16 after the call.
01:BE93   8  16   LDA #$02
01:BE95   8  16   STA $02           ; Only success changes the action to two.
01:BE97   8  16   SEP #$10          ; Both branches normalize the index width before RTS.
01:BE99   8   8   RTS
```

### 01:BE9A

Use the child countdown to choose the support X position.

```asm
; Source    M   X   Instruction       Interpretation
01:BE9A   8   8   REP #$30
01:BE9C  16  16   LDA $0F
01:BE9E  16  16   AND #$007F        ; Use the low seven bits of the parent frame as an unscaled byte offset.
01:BEA1  16  16   TAX
01:BEA2  16  16   LDA $38
01:BEA4  16  16   CLC
01:BEA5  16  16   ADC $C308,X       ; Add the word at DB:$C308 + offset to the anchor. The verified offsets 0, 2 and 4 give +1, 0 and -1 respectively.
01:BEA8  16  16   STA $05
01:BEAA  16  16   LDX $36           ; Read the saved child address with 16-bit X.
01:BEAC  16  16   LDA $001F,X       ; The word spans the end of the child record. Masking retains only the last byte, the countdown.
01:BEAF  16  16   AND #$00FF
01:BEB2  16  16   CMP #$0005
01:BEB5  16  16   BCC $01:BEBB      ; Values zero through four choose the fixed horizontal anchor. Values five through eight choose the newly updated parent X.
01:BEB7  16  16   LDA $05
01:BEB9  16  16   BRA $01:BEBD      ; Both choices share the same child X write.
```

### 01:BEBB

Install the selected support position before the proximity and hit tests.

```asm
; Source    M   X   Instruction       Interpretation
01:BEBB  16  16   LDA $38           ; Use the original parent anchor on the low-count branch.
01:BEBD  16  16   STA $0005,X       ; Overwrite only the integer child X. Integer Y remains under child control.
```

### 01:C2AC

Remove the support through the parent link.

```asm
; Source    M   X   Instruction       Interpretation
01:C2AC   8   8   PHP
01:C2AD   8   8   REP #$30
01:C2AF  16  16   LDX $36           ; Read the word address stored by the parent. There is no ID or backlink validation here.
01:C2B1  16  16   BEQ $01:C2BB      ; A zero link makes this helper a no-op.
01:C2B3  16  16   STZ $0000,X       ; Zero both words covering child bytes zero through three, making the leading word available for reuse.
01:C2B6  16  16   STZ $0002,X
01:C2B9  16  16   STZ $36           ; Zero the parent link. The child visibility byte and coordinates are not cleared.
01:C2BB  16  16   PLP               ; Restore the incoming status and widths.
```

### 01:C2BC

Return to the parent after restoring status.

```asm
; Source    M   X   Instruction       Interpretation
01:C2BC   8   8   RTS               ; The outside-camera caller used M8/X8. The near return itself is width independent.
```

### 00:DA02

Subtract signed vertical velocity from the three-byte position.

```asm
; Source    M   X   Instruction       Interpretation
00:DA02   8   8   PHP
00:DA03   8   8   REP #$20
00:DA05  16   8   LDA $07           ; The low word combines the Y fraction and low integer byte.
00:DA07  16   8   SEC
00:DA08  16   8   SBC $1C           ; Subtract the 8.8 step with no incoming borrow.
00:DA0A  16   8   STA $07
00:DA0C  16   8   SEP #$20
00:DA0E   8   8   BIT $1D           ; Inspect the sign byte without disturbing carry.
00:DA10   8   8   BMI $00:DA1A
00:DA12   8   8   LDA $09
00:DA14   8   8   SBC #$00          ; Subtract the borrow from the high position byte. This is the path for $0400.
00:DA16   8   8   STA $09
00:DA18   8   8   PLP               ; Restore caller flags and widths.
```

### 00:DA19

Return from the nonnegative step.

```asm
; Source    M   X   Instruction       Interpretation
00:DA19   8   8   RTL               ; For this support the saved caller widths are M8/X8.
```

### 00:DA1A

Propagate sign and borrow for a negative step.

```asm
; Source    M   X   Instruction       Interpretation
00:DA1A   8   8   LDA $09           ; A negative step extends through $FF. This alternate path is not selected by the fixed support step.
00:DA1C   8   8   SBC #$FF
00:DA1E   8   8   STA $09
00:DA20   8   8   PLP
```

### 00:DA21

Return after the negative step.

```asm
; Source    M   X   Instruction       Interpretation
00:DA21   8   8   RTL               ; PLP already restored the caller widths.
```

### 00:D8DA

Append the active slot address if the draw queue has space.

```asm
; Source    M   X   Instruction       Interpretation
00:D8DA   8   8   LDA $00EB
00:D8DD   8   8   CMP #$20
00:D8DF   8   8   BCS $00:D8EE      ; The queue accepts 32 entries. When full, return without clearing the visibility set at $00:D882.
00:D8E1   8   8   ASL A
00:D8E2   8   8   TAX
00:D8E3   8   8   REP #$20
00:D8E5  16   8   TDC
00:D8E6  16   8   STA $07C0,X       ; The queue stores direct page addresses at $07C0 plus twice the entry count.
00:D8E9  16   8   SEP #$20
00:D8EB   8   8   INC $00EB         ; Increment the entry count with byte A. Both paths return M8/X8 to the original bridge.
00:D8EE   8   8   RTL
```

### 01:BDED

Initialize the hanging owner on its own first update.

```asm
; Source    M   X   Instruction       Interpretation
01:BDED   8   8   JSL $00DA22       ; The ordinary actor initializer selects phase two and prepares the motion fields.
01:BDF1   8   8   LDA $11
01:BDF3   8   8   STA $34           ; Keep the initial parent attributes for restoration before actions.
01:BDF5   8   8   LDA #$02
01:BDF7   8   8   STA $28
01:BDF9   8   8   LDA #$04
01:BDFB   8   8   STA $12
01:BDFD   8   8   STZ $35
01:BDFF   8   8   STZ $3C
01:BE01   8   8   LDA #$02
01:BE03   8   8   STA $26
01:BE05   8   8   LDA #$01
01:BE07   8   8   STA $27
01:BE09   8   8   LDA #$01
01:BE0B   8   8   JSL $08C690       ; Set parent selector one. The separate small child is first requested during the live dispatch.
```

### 01:BEC0

Handle release conditions after writing the support X.

```asm
; Source    M   X   Instruction       Interpretation
01:BEC0  16  16   LDA $09DD
01:BEC3  16  16   SEC
01:BEC4  16  16   SBC $05
01:BEC6  16  16   BPL $01:BECC      ; Calculate absolute horizontal distance with 16-bit wrap.
01:BEC8  16  16   EOR #$FFFF
01:BECB  16  16   INC A
01:BECC  16  16   CMP #$0010
01:BECF  16  16   BCC $01:BF1F      ; Distances below 16 release the parent before checking any weapon zone.
01:BED1  16  16   CMP #$0040
01:BED4  16  16   SEP #$20
01:BED6   8  16   BCS $01:BEE4      ; At 64 and beyond bypass the one-time alert.
01:BED8   8  16   LDA $3C
01:BEDA   8  16   BNE $01:BEE4
01:BEDC   8  16   INC $3C
01:BEDE   8  16   LDA #$02
01:BEE0   8  16   JSL $08C690       ; Change the parent selector while retaining the link.
01:BEE4   8  16   LDA #$01
01:BEE6   8  16   STA $27
01:BEE8   8  16   LDA #$00
01:BEEA   8  16   JSR $C298         ; Parent zone zero checks the support region. A nonzero result selects release. There is no damage call from the small child.
01:BEED   8  16   BNE $01:BF1F
01:BEEF   8  16   LDA #$02
01:BEF1   8  16   JSR $C298         ; Zone two selects action six on a hit.
01:BEF4   8  16   BNE $01:BF2E
01:BEF6   8  16   LDA #$04
01:BEF8   8  16   JSR $C298         ; Zone four selects action eight on a hit.
01:BEFB   8  16   BNE $01:BF35
01:BEFD   8  16   LDA #$06
01:BEFF   8  16   JSR $C298         ; Zone six can choose a separate death phase.
01:BF02   8  16   BEQ $01:BF12
01:BF04   8  16   BMI $01:BF0C
01:BF06   8  16   LDA #$0E
01:BF08   8  16   TRB $11           ; Clear the attribute mask on the nonlethal response.
01:BF0A   8  16   BRA $01:BF12
```

### 01:BF0C

Schedule the intact parent death path.

```asm
; Source    M   X   Instruction       Interpretation
01:BF0C   8   8   LDA #$04
01:BF0E   8   8   STA $01           ; Set parent phase four. Its action zero later unlinks the child.
01:BF10   8   8   STZ $02
01:BF12   8   8   LDA #$FE          ; Restore the ordinary contact descriptor for the remainder of the update.
01:BF14   8   8   STA $20
01:BF16   8   8   LDA #$C2
01:BF18   8   8   STA $21
01:BF1A   8   8   JSL $08D752
01:BF1E   8   8   RTS
```

### 01:BF1F

Schedule release while leaving the link in place.

```asm
; Source    M   X   Instruction       Interpretation
01:BF1F  16  16   SEP #$20          ; Distance arrives M16/X16. A hit arrives M8/X8. SEP normalizes A but not X. The next selector preserves either index width.
01:BF21   8  16   LDA #$02
01:BF23   8  16   JSL $08C690
01:BF27   8  16   LDA #$04          ; Select action four and clear the step. The immediate transition does not clear the support.
01:BF29   8  16   STA $02
01:BF2B   8  16   STZ $03
01:BF2D   8  16   RTS
```

### 01:BF2E

Route the head hit to action six.

```asm
; Source    M   X   Instruction       Interpretation
01:BF2E   8   8   LDA #$06          ; Its later body initialization calls the unlink helper.
01:BF30   8   8   STA $02
01:BF32   8   8   STZ $03
01:BF34   8   8   RTS
```

### 01:BF35

Route the body hit to action eight.

```asm
; Source    M   X   Instruction       Interpretation
01:BF35   8   8   LDA #$08          ; The surviving head uses separate substeps and may retain the support until a later unlink.
01:BF37   8   8   STA $02
01:BF39   8   8   STZ $03
01:BF3B   8   8   RTS
```

### 01:C298

Select a parent hit descriptor by byte offset.

```asm
; Source    M   X   Instruction       Interpretation
01:C298   8   8   REP #$30
01:C29A  16  16   AND #$00FF
01:C29D  16  16   TAX
01:C29E  16  16   LDA $C2D8,X       ; Use DB=$06 and offset zero for the support region. The parent controls this check independently of the support position.
01:C2A1  16  16   STA $20
01:C2A3  16  16   SEP #$20
01:C2A5   8  16   JSL $08D79A       ; The player weapon service returns its result in A. The following SEP restores byte widths without changing Z or N.
01:C2A9   8  16   SEP #$30
01:C2AB   8   8   RTS
```

### 01:BF7E

Release the child on the body path.

```asm
; Source    M   X   Instruction       Interpretation
01:BF7E   8   8   JSR $C2AC         ; Clear the linked slot before assigning eight HP to the released parent.
01:BF81   8   8   LDA #$08
01:BF83   8   8   STA $27
01:BF85   8   8   STZ $1F
01:BF87   8   8   LDA #$02
01:BF89   8   8   STA $03           ; Set the next body step.
01:BF8B   8   8   RTS
```

### 01:C0A3

Release the child on the headless path.

```asm
; Source    M   X   Instruction       Interpretation
01:C0A3   8   8   JSR $C2AC         ; Unlink the child before the corresponding effect request.
```

### 01:C114

Release the child on a surviving head transition.

```asm
; Source    M   X   Instruction       Interpretation
01:C114   8   8   REP #$20
01:C116  16   8   STZ $1A
01:C118  16   8   STZ $1C
01:C11A  16   8   JSR $C2AC         ; The helper is also called with M16. It restores these widths, so the following SEP explicitly returns A to byte mode.
01:C11D  16   8   SEP #$20
01:C11F   8   8   STZ $1F
01:C121   8   8   LDA #$0A
01:C123   8   8   STA $03
01:C125   8   8   RTS
```

### 01:C126

Release the child before the alternate head step.

```asm
; Source    M   X   Instruction       Interpretation
01:C126   8   8   JSR $C2AC         ; Select step $0C after the common clear.
01:C129   8   8   LDA #$0C
01:C12B   8   8   STA $03
01:C12D   8   8   RTS
```

### 01:C18F

Unlink at a head cleanup site.

```asm
; Source    M   X   Instruction       Interpretation
01:C18F   8   8   JSR $C2AC         ; The helper safely skips a zero link.
```

### 01:C1DD

Unlink at the other head cleanup site.

```asm
; Source    M   X   Instruction       Interpretation
01:C1DD   8   8   JSR $C2AC         ; This cleanup also tests the saved link before clearing.
```

### 01:C27B

Unlink at the intact death entry.

```asm
; Source    M   X   Instruction       Interpretation
01:C27B   8   8   JSR $C2AC         ; Unlinking precedes other effect allocations on this path.
```

### 80:CEE4

Select the parent update pass before the later small-slot pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CEE4   8   8   LDA $1F27
80:CEE7   8   8   BEQ $80:CEEE      ; Zero $1F27 calls the ordinary $40-byte scan. Nonzero uses the restricted path.
80:CEE9   8   8   JSR $D1E3
80:CEEC   8   8   BRA $80:CEF1
```

### 80:CEEE

Run the ordinary enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CEEE   8   8   JSR $D1C1         ; This can allocate a support before the small-slot selection at $CF2F later in the same scheduler path.
```

### 80:CEF1

Continue after the parent scan.

```asm
; Source    M   X   Instruction       Interpretation
80:CEF1   8   8   LDA $1F35         ; The intervening weapon and camera services precede the independently gated small-slot pass.
```

### 80:CF2F

Select whether small objects can run normally.

```asm
; Source    M   X   Instruction       Interpretation
80:CF2F   8   8   LDX $1F29
80:CF32   8   8   BEQ $80:CF39      ; A zero $1F29 permits a positive child activation byte to run on this pass.
80:CF34   8   8   JSR $D02D         ; Otherwise the restricted pass can redraw without decrementing the child countdown.
80:CF37   8   8   BRA $80:CF3C
```

### 80:CF39

Call the ordinary small-slot loop.

```asm
; Source    M   X   Instruction       Interpretation
80:CF39   8   8   JSR $D008         ; The child reads its current local state even when allocated earlier in the same scheduler pass.
```

### 80:CF3C

Continue to the next pool.

```asm
; Source    M   X   Instruction       Interpretation
80:CF3C   8   8   LDX $1F2A         ; The next controller table is gated separately.
```

## Sources

- `docs/parity/native-code/x2/x2-actor-hanged-reploid.md`
- `docs/enemies/native/review/X2-HangedReploid.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `XSharp/Engine/Entities/CameraEventSpawner.cs`
- `XSharp.Enemies.X2/Enemies/Functional/HangedReploid.cs`
- `XSharp.Enemies.X2/Enemies/Functional/HangedReploidControl.cs`
- `XSharp.Enemies.X2/Enemies/Functional/HangedReploidMotion.cs`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`
- `XSharp.Tests/HangedReploidDamageTests.cs`
- `XSharp.Tests/HangedReploidMotionTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/01.xlevel`

## Open questions

- All 13 X2 event streams and the packaged native rows have zero direct type 1 placements of $0F. There are 15 type 3 placements of $11, all stage $01, all parameter zero. The first is row 2 at (373,872). The static link proves an allocation route. Which parents receive a free slot in play was not observed.
- The parent tests the child count before the later small-slot pass in the ordinary scheduler. With both running continuously, counts 8,7,6,5 choose the swaying parent X and 4,3,2,1 choose its anchor. That gives four and four writes per cycle. Under a restricted pass or delayed initialization this relationship may stall. The parent reads no child ID before using +$36.
- The prior Hanged Reploid listing leaves the support actor open. Its $01:BE53 row labels the branch X8. Both returns from $00:DA97 are X16. The branch has a fixed one-byte displacement, so the corrected width affects interpretation of the handoff without changing its target.
- HangedReploid waits on the first update, then HangedReploidMotion.Advance promotes zero to two without consulting the availability of a support slot. The reviewed host code models the support hit region, sway and release. No corresponding independently moving $0F child, eight-count cycle or retry on a full support pool was found there. X2ActorDispatcher uses the same pool size for other effects. The parent and projectile tests do not establish support occupancy or draw timing.
- No new emulator or Studio execution was performed. The analysis follows CPU state, command selectors and slot addresses only. Dynamic allocation order, visibility and any effect of stale fractional bytes remain unverified.
