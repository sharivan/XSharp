# X2 — Camera region selection, ordered limit writes and retirement

X2 USA SHA-1 637079014421563283cded6aeaa0604597b2e33c. Type 2 ID $00 is present 312 times in the 13 stage streams, with 18, 31, 26, 39, 19, 15, 24, 30, 47, 24, 14, 25 and 0 placements in stage order. The markers select 300 stage and parameter combinations, resolving to 300 distinct rectangles. Eighteen markers lie outside their own half-open rectangles. At $29:D79D, stage $01 parameter $08 has marker (2112,480) exactly on the excluded bottom edge. The slot therefore admits by marker, tests the integer player origin against the rectangle every active update, then retires by rectangle against scroll. The dispatcher and veneer use the inventory's bank $80 mirror of bank $00. The handler installs DBR $02 for all directory, rectangle and write-list accesses. It restores DBR on both exits. The ordinary slot pass accepts a newly allocated state of $01, whereas the restricted pass requires bit 7. MMXCoreLoader preserves the marker offset and edge identity. CameraLockTrigger uses the same retirement inequalities for ordinary X2 map distances and reapplies limits by default.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Packed bank $29 source row | +$03 | 2 | ID followed by its unsigned parameter. The scanner copies them to slot +$0A and +$0B. Stage 0's first lock begins at $29:D402 and has ID and parameter zero. | `00:DD72`, `00:DD75`, `00:DD78`, `00:DD7B` |
| WRAM | $1F2A | 1 | Zero selects the ordinary type 2 pass. Nonzero restricts it to slots with status bit 7 set. | `80:CF3C`, `80:CF3F`, `80:CF41`, `80:CF46` |
| Type 2 slot, D=$1D18 plus $10 times the slot index | +$00 | 1 | Status. A first-free allocation requires a zero word at +$00. The scanner increments the low byte to one. The restricted pass skips such a slot. | `00:DAD0`, `00:DD8B`, `80:D066`, `80:D087`, `80:D089`, `00:DB5E` |
| Type 2 slot, D=$1D18 plus $10 times the slot index | +$01 | 1 | Even byte offset into $02:EB2B. Zero resolves the pointer and immediately checks the player. Two tests the cached region. | `02:EB21`, `02:EB23`, `02:EB31` |
| Type 2 slot, D=$1D18 plus $10 times the slot index | +$04 | 2 | Cached 16-bit rectangle address interpreted in DBR $02. It replaces the original X fraction and low X byte after admission. | `00:DD81`, `02:EB51`, `02:EB55`, `02:EBAA` |
| Type 2 slot, D=$1D18 plus $10 times the slot index | +$06 | 2 | Temporary far boundary, signed comparison against camera axis plus 320 pixels. Replaces the original marker X high byte and the adjacent byte. | `00:DD88`, `02:EBA8`, `02:EBB3`, `02:EBCB`, `02:EBD4` |
| Type 2 slot, D=$1D18 plus $10 times the slot index | +$08 | 2 | Initially the integer marker Y, later overwritten with camera X minus 64 and then camera Y minus 64 when X passes. | `00:DD69`, `00:DD6F`, `02:EBA2`, `02:EBAF`, `02:EBC5`, `02:EBD0` |
| Type 2 slot, D=$1D18 plus $10 times the slot index | +$0A | 1 | Event ID. The loop uses twice this byte as a word displacement in the controller directory. | `00:DD75`, `80:D06A`, `80:D06C`, `80:D08B` |
| Type 2 slot, D=$1D18 plus $10 times the slot index | +$0B | 1 | Full parameter byte, multiplied by two. The adjacent link byte is discarded by AND #$00FF. | `00:DD7B`, `02:EB35`, `02:EB37`, `02:EB3A` |
| Type 2 slot, D=$1D18 plus $10 times the slot index | +$0C | 2 | Offset of the five-byte WRAM admission row in bank $7E. A nonzero link allows teardown to reset its status. | `00:DD92`, `00:DB4F`, `00:DB51`, `00:DB58` |
| Low WRAM mirror | $0000 | 2 | Scratch word holding twice the event parameter. Absolute addressing keeps it separate from the direct-page slot. | `02:EB3B`, `02:EB4A` |
| Low WRAM mirror | $1FAD | 1 | The stage byte selects a word in the stage directory. Its neighbor is masked away. | `02:EB3E`, `02:EB41`, `02:EB44` |
| Bank $02 stage directory | $EBE9 | 26 | Thirteen little-endian list addresses. Adjacent pointers imply 18, 34, 28, 31, 19, 15, 24, 30, 46, 26, 14 and 25 parameter words through stage $0B. The final pointer is $EE6F, where physical rectangles start. No $0C lock is placed. | `02:EB46` |
| Bank $02 parameter lists | $EC03 | 620 | 310 absolute rectangle pointers in the half-open span $EC03..$EE6F. Nine aliases reduce this to 301 distinct records. The source streams repeat 12 placed stage and parameter pairs twice each. Stage $02 parameter 1 appears at (1232,640) and (1232,896). Both select $F098. | `02:EB4A`, `02:EB4E`, `02:EB51` |
| Bank $02 region record | +$00 | 2 | Right X in pixels, exclusive for the player. Retirement accepts equality with camera X minus 64. | `02:EB5A`, `02:EB5D`, `02:EBAC`, `02:EBB1` |
| Bank $02 region record | +$02 | 2 | Left X in pixels, inclusive for the player. Equality with camera X plus 320 retires the slot. | `02:EB5F`, `02:EB62`, `02:EBB7`, `02:EBBC` |
| Bank $02 region record | +$04 | 2 | Bottom Y in pixels, exclusive for the player. Retirement accepts equality with camera Y minus 64. | `02:EB67`, `02:EB6A`, `02:EBCD`, `02:EBD2` |
| Bank $02 region record | +$06 | 2 | Top Y in pixels, inclusive for the player. Equality with camera Y plus 320 retires the slot. | `02:EB6C`, `02:EB6F`, `02:EBD8`, `02:EBDD` |
| Bank $02 region record | +$08 | 1 | First one-byte selector of a zero-terminated list. Among 312 placements, 154 select one write, 130 select two, 25 select three and three select four. No placed list repeats a destination. Record size is eight header bytes plus the list and terminator. | `02:EB79`, `02:EB7C`, `02:EB93`, `02:EB94` |
| Bank $02 selector table | $FAE4 | 504 | Observed address span for 126 four-byte entries. Selectors are one-based, with 122 distinct values in the placed records. Values $18, $19, $27 and $59 are unused in the observed range. A destination word precedes its value. No bounds check is present. | `02:EB83`, `02:EB85`, `02:EB88`, `02:EB8C`, `02:EB8F` |
| Low WRAM mirror | $09DD | 2 | Player integer X in pixels. Compared as an unsigned word with carry, independently of the marker and actor dimensions. | `02:EB57`, `02:EB5A`, `02:EB5F` |
| Low WRAM mirror | $09E0 | 2 | Player integer Y in pixels. Both axes must pass on this update. | `02:EB64`, `02:EB67`, `02:EB6C` |
| Low WRAM mirror | $1E62 | 2 | The handler writes a full word of value 2 on each accepted player test, before any selected edge writes. | `02:EB71`, `02:EB74` |
| Requested camera bounds in low WRAM | $1E6E | 4 | Minimum and maximum X as top-left camera coordinates in pixels. Counting each placement once gives 124 minimum and 125 maximum X writes. Unselected words remain unchanged. | `02:EB88`, `02:EB8C`, `02:EB8F` |
| Requested camera bounds in low WRAM | $1E78 | 2 | Requested minimum Y. There are 137 such writes among the 501 selected by the 312 placements, counting one successful test per placement. | `02:EB88`, `02:EB8F` |
| Requested camera bounds in low WRAM | $1E7E | 2 | Requested maximum Y, selected 115 times. The exporter adds viewport dimensions to native maxima when representing right and bottom world boundaries. | `02:EB88`, `02:EB8F` |
| Current camera position | $1E5D | 2 | Integer scroll X in pixels. At stage 0 parameter 0, right is 1312. Camera X=1376 passes the near test and X=1377 fails it. | `02:EB9B`, `02:EB9F`, `02:EBB1` |
| Current camera position | $1E60 | 2 | Integer scroll Y in pixels. The same near and far margins apply vertically. | `02:EBBE`, `02:EBC2`, `02:EBC8`, `02:EBD2`, `02:EBDD` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:DD52` | `70 DA 00` | encoded | `00:DA70` | `00:DD51` | Dispatch a source type to the pool allocator. |
| `00:DA79` | `CB DA` | `00` | `00:DACB` | `00:DA72` | Third word of the type table, selecting the 16-slot controller allocator. |
| `80:CF42` | `7F D0` | `80` | `80:D07F` | `80:CF41` | Restricted type 2 pass in the inventory mirror. |
| `80:CF47` | `5E D0` | `80` | `80:D05E` | `80:CF46` | Ordinary type 2 pass in the inventory mirror. |
| `80:F838` | `7E F8` | `80` | `80:F87E` | `80:D06E` | First word used by the ordinary loop. The restricted loop at $80:D08F uses the same table. |
| `80:F87F` | `1C EB 02` | encoded | `02:EB1C` | `80:F87E` | Long call operand of the ID $00 veneer. |
| `02:EB2B` | `2F EB` | `02` | `02:EB2F` | `02:EB23` | Substate zero resolves the rectangle then tests it in the same call. |
| `02:EB2D` | `53 EB` | `02` | `02:EB53` | `02:EB23` | Substate two skips pointer resolution. |
| `02:EB27` | `99 EB` | `02` | `02:EB99` | `02:EB26` | Run the camera-distance test once per dispatched controller. |
| `02:EBE5` | `4B DB 00` | encoded | `00:DB4B` | `02:EBE4` | Release the slot and optionally clear the linked row. |
| `02:EBE9` | `03 EC` | `02` | `02:EC03` | `02:EB46` | Stage $00 list, 18 physical parameter words up to the next stage address. |
| `02:EBEB` | `27 EC` | `02` | `02:EC27` | `02:EB46` | Stage $01 list, 34 physical parameter words up to the next stage address. |
| `02:EBED` | `6B EC` | `02` | `02:EC6B` | `02:EB46` | Stage $02 list, 28 physical parameter words up to the next stage address. |
| `02:EBEF` | `A3 EC` | `02` | `02:ECA3` | `02:EB46` | Stage $03 list, 31 physical parameter words up to the next stage address. |
| `02:EBF1` | `E1 EC` | `02` | `02:ECE1` | `02:EB46` | Stage $04 list, 19 physical parameter words up to the next stage address. |
| `02:EBF3` | `07 ED` | `02` | `02:ED07` | `02:EB46` | Stage $05 list, 15 physical parameter words up to the next stage address. |
| `02:EBF5` | `25 ED` | `02` | `02:ED25` | `02:EB46` | Stage $06 list, 24 physical parameter words up to the next stage address. |
| `02:EBF7` | `55 ED` | `02` | `02:ED55` | `02:EB46` | Stage $07 list, 30 physical parameter words up to the next stage address. |
| `02:EBF9` | `91 ED` | `02` | `02:ED91` | `02:EB46` | Stage $08 list, 46 physical parameter words up to the next stage address. |
| `02:EBFB` | `ED ED` | `02` | `02:EDED` | `02:EB46` | Stage $09 list, 26 physical parameter words up to the next stage address. |
| `02:EBFD` | `21 EE` | `02` | `02:EE21` | `02:EB46` | Stage $0A list, 14 physical parameter words up to the next stage address. |
| `02:EBFF` | `3D EE` | `02` | `02:EE3D` | `02:EB46` | Stage $0B list, 25 physical parameter words up to the next stage address. |
| `02:EC03` | `6F EE` | `02` | `02:EE6F` | `02:EB4E` | Stage $00 parameter 0. The marker at (1280,608) selects [1248,1312) by [528,672). Selectors 1 and 2 both request 512, for minimum and maximum Y respectively. |
| `02:EC6B` | `8B F0` | `02` | `02:F08B` | `02:EB4E` | Stage $02 parameter 0 at $29:DAEC. The rectangle [112,144) by [928,960) requests maximum Y=784, minimum Y=768, maximum X=2304 and minimum X=0 in that order. |
| `02:EC6D` | `98 F0` | `02` | `02:F098` | `02:EB4E` | Stage $02 parameter 1. Two markers admit this same rectangle from different vertical positions. |
| `02:ECFD` | `66 F3` | `02` | `02:F366` | `02:EB4E` | Stage $04 parameter $0E at $29:E596. It sets both X destinations to 3328 after the two Y writes. |
| `02:ED51` | `1D F5` | `02` | `02:F51D` | `02:EB4E` | Stage $06 parameter $16 at $29:EA8A. Its four selectors are $60, $1F, $01 and $41. |
| `02:EDEB` | `46 F8` | `02` | `02:F846` | `02:EB4E` | Physical stage $08 parameter $2D. Its [96,160) by [672,704) region would request minimum Y=512. No matching placement occurs in this stage stream. |
| `02:FAE4` | `78 1E` | `02` | `02:1E78` | `02:EB88` | Selector $01 loads the minimum Y destination through DBR $02. Its following value word is $0200. |
| `02:FAE8` | `7E 1E` | `02` | `02:1E7E` | `02:EB88` | Selector $02 loads maximum Y. Its following word is $0200. |
| `02:FAF0` | `6E 1E` | `02` | `02:1E6E` | `02:EB88` | Selector $04 loads minimum X. Its following word is zero. |
| `02:FB5C` | `70 1E` | `02` | `02:1E70` | `02:EB88` | Selector $1F loads maximum X. Its following word is $0900. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DD41

Dispatch an eligible column row to the type-specific allocator.

```asm
; Source    M   X   Instruction       Interpretation
00:DD41  16  16   PHB               ; Save the row bank before reading the packed source.
00:DD42  16  16   SEP #$20
00:DD44   8  16   LDA #$29
00:DD46   8  16   PHA
00:DD47   8  16   PLB               ; Switch DBR to $29.
00:DD48   8  16   REP #$20          ; Select a word read with word indices.
00:DD4A  16  16   LDA ($18)         ; Read the packed type byte together with the adjacent byte.
00:DD4C  16  16   AND #$000F        ; Keep only the low nibble.
00:DD4F  16  16   ASL A             ; Double the type for a near-pointer index.
00:DD50  16  16   TAX
00:DD51  16  16   JSL $00DA70       ; Allocate from the type 2 pool when X=$0004. Both allocation outcomes return A8 and X16.
```

### 00:DA70

Route the type offset to one of four allocator entries.

```asm
; Source    M   X   Instruction       Interpretation
00:DA70  16  16   REP #$30          ; Normalize A, X and Y to word widths.
00:DA72  16  16   JMP ($DA75,X)     ; Use the program-bank table at $00:DA75. Type 2 selects the third word.
```

### 00:DACB

Find the first free 16-byte controller slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DACB  16  16   REP #$30          ; Use word-sized header tests and indices.
00:DACD  16  16   LDX #$1D18        ; Start at $1D18.
00:DAD0  16  16   LDA $0000,X       ; Read status and substate together.
00:DAD3  16  16   BEQ $00:DAFF      ; Both bytes must be zero for allocation.
00:DAD5  16  16   TXA
00:DAD6  16  16   CLC
00:DAD7  16  16   ADC #$0010        ; Advance by one $10-byte record.
00:DADA  16  16   TAX
00:DADB  16  16   CPX #$1E18        ; The exclusive limit is $1E18. The last base is $1E08.
00:DADE  16  16   BCC $00:DAD0      ; Scan all 16 slots in ascending order.
00:DAE0  16  16   SEP #$20          ; Return A8 on failure.
00:DAE2   8  16   LDA #$01          ; Clear Z with a nonzero result.
00:DAE4   8  16   RTL               ; Return directly to the scanner.
```

### 00:DAFF

Return the selected slot in X.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set both the accumulator width bit and Z, leaving the slot index wide.
00:DB01   8  16   RTL               ; The scanner sees success through Z.
```

### 00:DD55

Claim the source row and initialize the event slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DD55   8  16   BNE $00:DD95      ; On failure skip the row claim and all slot writes.
00:DD57   8  16   SEP #$20
00:DD59   8  16   PHB               ; Save the packed-event bank.
00:DD5A   8  16   LDA #$7E
00:DD5C   8  16   PHA
00:DD5D   8  16   PLB               ; Address the WRAM row using bank $7E.
00:DD5E   8  16   LDA #$01
00:DD60   8  16   STA ($14)         ; Set its status to one.
00:DD62   8  16   PLB               ; Return to bank $29 for the event data.
00:DD63   8  16   LDY #$0001        ; Source byte zero was the packed type. Begin with Y position at byte one.
00:DD66   8  16   LDA ($18),Y
00:DD68   8  16   INY
00:DD69   8  16   STA $0008,X       ; Write marker Y low to slot +$08.
00:DD6C   8  16   LDA ($18),Y
00:DD6E   8  16   INY
00:DD6F   8  16   STA $0009,X       ; Write marker Y high.
00:DD72   8  16   LDA ($18),Y
00:DD74   8  16   INY
00:DD75   8  16   STA $000A,X       ; Write ID $00 for the lock handler.
00:DD78   8  16   LDA ($18),Y
00:DD7A   8  16   INY
00:DD7B   8  16   STA $000B,X       ; Copy the parameter to +$0B.
00:DD7E   8  16   LDA ($18),Y
00:DD80   8  16   INY
00:DD81   8  16   STA $0005,X       ; Copy marker X low to +$05.
00:DD84   8  16   LDA ($18),Y
00:DD86   8  16   AND #$1F          ; Discard the column-end bit and the other two noncoordinate bits.
00:DD88   8  16   STA $0006,X       ; Finish the 13-bit X position.
00:DD8B   8  16   INC $0000,X       ; Raise the previously free status from zero to one.
00:DD8E   8  16   REP #$20          ; Use a word for the row link.
00:DD90  16  16   LDA $14           ; Read the current row offset.
00:DD92  16  16   STA $000C,X       ; Retain the link at +$0C for rearming on retirement.
00:DD95  16  16   REP #$20          ; The skipped path enters with A8 and success with A16. Widen on either path.
00:DD97  16  16   PLB               ; Restore the data bank saved at $00:DD41.
```

### 80:CF3C

Select the restricted controller pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CF3C   8   8   LDX $1F2A         ; Test $1F2A as a byte.
80:CF3F   8   8   BEQ $80:CF46      ; Zero selects the ordinary pass.
80:CF41   8   8   JSR $D07F         ; Nonzero admits only slots with the high status bit set.
80:CF44   8   8   BRA $80:CF49      ; Rejoin the frame sequence after the pass.
```

### 80:CF46

Invoke the ordinary pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CF46   8   8   JSR $D05E         ; Run the controller array without the high-bit requirement.
```

### 80:D05E

Walk the controller slots from the lowest address upward.

```asm
; Source    M   X   Instruction       Interpretation
80:D05E   8   8   REP #$20          ; Use a word accumulator to install the first slot base.
80:D060  16   8   LDA #$1D18
80:D063  16   8   TCD               ; Set D to the current slot address.
80:D064  16   8   SEP #$30          ; Narrow both widths before each test. A prior retirement may have left X16.
80:D066   8   8   LDA $00           ; Read slot status.
80:D068   8   8   BEQ $80:D071      ; Skip only status zero.
80:D06A   8   8   LDA $0A           ; Read event ID from +$0A.
80:D06C   8   8   ASL A             ; Scale by two bytes per table word.
80:D06D   8   8   TAX
80:D06E   8   8   JSR ($F838,X)     ; Index the bank-local veneer table at $F838.
80:D071   8   8   REP #$21          ; Select word A and clear carry after dispatch. The shown X8 path retains the slot. Retirement can return X16 without changing the following arithmetic.
80:D073  16   8   TDC
80:D074  16   8   ADC #$0010        ; Advance D by 16 bytes through A.
80:D077  16   8   CMP #$1E18        ; Stop at the exclusive pool end.
80:D07A  16   8   BCC $80:D063      ; Repeat while the next address is below $1E18.
80:D07C  16   8   SEP #$30          ; Leave the loop with both widths narrow.
80:D07E   8   8   RTS               ; Return to the frame caller.
```

### 80:D07F

Apply the alternate high-bit filter to the same array.

```asm
; Source    M   X   Instruction       Interpretation
80:D07F   8   8   REP #$20          ; Expand A to set up the first controller address.
80:D081  16   8   LDA #$1D18
80:D084  16   8   TCD               ; Bind D to this record.
80:D085  16   8   SEP #$30          ; Use byte status and index operations.
80:D087   8   8   LDA $00           ; Test the slot status, distinct from its substate.
80:D089   8   8   BPL $80:D092      ; Skip every nonnegative status, including a fresh $01.
80:D08B   8   8   LDA $0A           ; Read the eligible event ID.
80:D08D   8   8   ASL A             ; Double for the table stride.
80:D08E   8   8   TAX
80:D08F   8   8   JSR ($F838,X)     ; Use the same word directory as the ordinary pass.
80:D092   8   8   REP #$21          ; Prepare addition with carry clear. The following steps do not depend on index width.
80:D094  16   8   TDC
80:D095  16   8   ADC #$0010        ; Advance by one slot.
80:D098  16   8   CMP #$1E18
80:D09B  16   8   BCC $80:D084      ; Continue below the same exclusive end.
80:D09D  16   8   SEP #$30          ; Restore byte widths.
80:D09F   8   8   RTS               ; Return to the restricted caller.
```

### 80:F87E

Bridge ID zero from the near dispatch to the bank-$02 code.

```asm
; Source    M   X   Instruction       Interpretation
80:F87E   8   8   JSL $02EB1C       ; Call the camera lock handler with D bound to this 16-byte slot.
80:F882   8   8   RTS               ; Return to the slot loop. A retained lock leaves X8 and retirement can leave X16.
```

### 02:EB1C

Select initialization or the cached player test, then perform retirement.

```asm
; Source    M   X   Instruction       Interpretation
02:EB1C   8   8   PHB               ; Save the caller's data bank.
02:EB1D   8   8   LDA #$02          ; Select bank $02 for the physical tables and low WRAM mirrors.
02:EB1F   8   8   PHA
02:EB20   8   8   PLB               ; Install DBR $02.
02:EB21   8   8   LDX $01           ; Load the even byte substate at slot +$01.
02:EB23   8   8   JSR ($EB2B,X)     ; Offset zero resolves and tests the lock. Offset two reuses the stored pointer.
02:EB26   8   8   JSR $EB99         ; Check camera distance after the player test, including when no limits were written.
02:EB29   8   8   PLB               ; Restore the data bank on either outcome. The retired path has X16 here.
02:EB2A   8   8   RTL               ; Return to the bank-$80 veneer.
```

### 02:EB2F

Resolve the stage and parameter into a bank-local record once.

```asm
; Source    M   X   Instruction       Interpretation
02:EB2F   8   8   LDA #$02
02:EB31   8   8   STA $01           ; Set substate 2 before resolving the rectangle.
02:EB33   8   8   REP #$30          ; Widen A and the two indices.
02:EB35  16  16   LDA $0B           ; This word includes the adjacent row-link byte.
02:EB37  16  16   AND #$00FF        ; Keep only the parameter in +$0B.
02:EB3A  16  16   ASL A             ; Convert the parameter to a word displacement.
02:EB3B  16  16   STA $0000         ; Store the displacement at absolute $0000, outside the slot.
02:EB3E  16  16   LDA $1FAD         ; Read the current stage.
02:EB41  16  16   AND #$00FF        ; Discard its neighbor.
02:EB44  16  16   ASL A             ; Scale by two for the stage word directory.
02:EB45  16  16   TAX
02:EB46  16  16   LDA $EBE9,X       ; Read the absolute list address from $02:EBE9 plus twice the stage.
02:EB49  16  16   CLC               ; Clear carry before adding the parameter.
02:EB4A  16  16   ADC $0000         ; Select the parameter's word within this list.
02:EB4D  16  16   TAX
02:EB4E  16  16   LDA $0000,X       ; Read the absolute rectangle offset in DBR $02.
02:EB51  16  16   STA $04           ; Cache it over +$04 and +$05. Fall through to the player test on this same dispatch.
```

### 02:EB53

Test the integer player position against a half-open rectangle.

```asm
; Source    M   X   Instruction       Interpretation
02:EB53   8   8   REP #$30          ; Normalize to word widths. The initialization fall-through arrives already wide, while direct substate 2 dispatch arrives narrow.
02:EB55  16  16   LDX $04           ; Use the cached rectangle address as X.
02:EB57  16  16   LDA $09DD         ; Read integer player X.
02:EB5A  16  16   CMP $0000,X       ; Compare against right first.
02:EB5D  16  16   BCS $02:EB96      ; Reject X greater than or equal to right.
02:EB5F  16  16   CMP $0002,X       ; Compare against left.
02:EB62  16  16   BCC $02:EB96      ; Reject X below left. Equality passes.
02:EB64  16  16   LDA $09E0         ; Read integer player Y.
02:EB67  16  16   CMP $0004,X       ; Compare with bottom.
02:EB6A  16  16   BCS $02:EB96      ; Reject Y greater than or equal to bottom.
02:EB6C  16  16   CMP $0006,X       ; Compare with top.
02:EB6F  16  16   BCC $02:EB96      ; Reject Y below top. Equality passes.
02:EB71  16  16   LDA #$0002
02:EB74  16  16   STA $1E62         ; Write the word $0002 to the camera control timer before the first selector.
```

### 02:EB77

Apply the ordered list of requested-bound writes.

```asm
; Source    M   X   Instruction       Interpretation
02:EB77  16  16   SEP #$20          ; Use an eight-bit selector while retaining word indices.
02:EB79   8  16   LDA $0008,X       ; Read the next selector at rectangle +$08 plus the byte cursor.
02:EB7C   8  16   BEQ $02:EB96      ; A zero selector ends the list.
02:EB7E   8  16   REP #$20          ; Use word operations for the table displacement and destination write.
02:EB80  16  16   AND #$00FF        ; Discard the hidden high accumulator byte.
02:EB83  16  16   DEC A             ; Convert the one-based selector to a zero-based index.
02:EB84  16  16   ASL A
02:EB85  16  16   ASL A             ; The second shift gives a four-byte stride.
02:EB86  16  16   TAY
02:EB87  16  16   PHX               ; Save the advancing rectangle cursor.
02:EB88  16  16   LDA $FAE4,Y       ; Load the destination address from $02:FAE4 plus Y.
02:EB8B  16  16   TAX               ; Use the destination temporarily as X.
02:EB8C  16  16   LDA $FAE6,Y       ; Read the value two bytes after the address.
02:EB8F  16  16   STA $0000,X       ; Store one full word at the destination in the low WRAM mirror.
02:EB92  16  16   PLX               ; Recover the rectangle cursor.
02:EB93  16  16   INX               ; Advance exactly one selector byte.
02:EB94  16  16   BRA $02:EB77      ; Read another selector until zero.
```

### 02:EB96

Return after the list or a failed player bound.

```asm
; Source    M   X   Instruction       Interpretation
02:EB96   8  16   SEP #$30          ; The terminator path enters with A8, rejected comparisons with A16. Both exit with A8 and X8.
02:EB98   8   8   RTS               ; Return to the camera-distance call.
```

### 02:EB99

Retain rectangles intersecting a padded scroll region.

```asm
; Source    M   X   Instruction       Interpretation
02:EB99   8   8   REP #$30          ; Use word operations for both axes.
02:EB9B  16  16   LDA $1E5D         ; Read camera X.
02:EB9E  16  16   SEC
02:EB9F  16  16   SBC #$0040        ; Subtract 64 pixels.
02:EBA2  16  16   STA $08           ; Save the near limit at slot +$08.
02:EBA4  16  16   CLC
02:EBA5  16  16   ADC #$0180        ; Add 384 to obtain camera X plus 320.
02:EBA8  16  16   STA $06           ; Save the far limit at +$06.
02:EBAA  16  16   LDX $04           ; Fetch the rectangle pointer, independently of the source marker.
02:EBAC  16  16   LDA $0000,X       ; Read right.
02:EBAF  16  16   CMP $08
02:EBB1  16  16   BMI $02:EBE2      ; Retire if right is strictly below the near limit. Equality survives.
02:EBB3  16  16   CMP $06
02:EBB5  16  16   BMI $02:EBBE      ; If right is below the far limit, continue to Y immediately.
02:EBB7  16  16   LDA $0002,X       ; Otherwise check left.
02:EBBA  16  16   CMP $06
02:EBBC  16  16   BPL $02:EBE2      ; Left at or beyond the far limit retires the slot.
02:EBBE  16  16   LDA $1E60         ; Repeat vertically using camera Y.
02:EBC1  16  16   SEC
02:EBC2  16  16   SBC #$0040        ; Subtract 64 pixels.
02:EBC5  16  16   STA $08           ; Replace the temporary near limit.
02:EBC7  16  16   CLC
02:EBC8  16  16   ADC #$0180        ; Use the same 384-pixel span as for X.
02:EBCB  16  16   STA $06           ; Replace the temporary far limit.
02:EBCD  16  16   LDA $0004,X       ; Read bottom.
02:EBD0  16  16   CMP $08
02:EBD2  16  16   BMI $02:EBE2      ; Bottom strictly below camera Y minus 64 retires the slot.
02:EBD4  16  16   CMP $06
02:EBD6  16  16   BMI $02:EBDF      ; When bottom is below camera Y plus 320, retain the slot.
02:EBD8  16  16   LDA $0006,X       ; Otherwise check top.
02:EBDB  16  16   CMP $06
02:EBDD  16  16   BPL $02:EBE2      ; Top at or beyond camera Y plus 320 retires the slot.
02:EBDF  16  16   SEP #$30          ; Narrow the registers for the ordinary return.
02:EBE1   8   8   RTS               ; Keep the slot and row claim intact.
```

### 02:EBE2

Release a distant region and reset its admission row.

```asm
; Source    M   X   Instruction       Interpretation
02:EBE2  16  16   SEP #$30          ; Select byte widths before calling the teardown helper.
02:EBE4   8   8   JSL $00DB4B       ; Clear the linked row and release the controller slot. The helper returns X16.
```

### 02:EBE8

Return to the wrapper after teardown.

```asm
; Source    M   X   Instruction       Interpretation
02:EBE8   8  16   RTS               ; The row release widened X. The following PLB and RTL are width independent.
```

### 00:DB4B

Rearm the linked event and free its local storage.

```asm
; Source    M   X   Instruction       Interpretation
00:DB4B   8   8   SEP #$20
00:DB4D   8   8   REP #$10          ; Use a word index for the row offset.
00:DB4F   8  16   LDX $0C           ; Read the link at D+$0C.
00:DB51   8  16   BEQ $00:DB5C      ; Skip the WRAM write when no link is present.
00:DB53   8  16   PHB               ; Preserve the handler data bank.
00:DB54   8  16   LDA #$7E
00:DB56   8  16   PHA
00:DB57   8  16   PLB               ; Select bank $7E for the five-byte row.
00:DB58   8  16   STZ $0000,X       ; Clear just the status byte so a later camera scan can claim this event again.
00:DB5B   8  16   PLB               ; Restore DBR $02 on this lock path.
00:DB5C   8  16   REP #$20          ; Use word stores to clear the slot header and the two other pairs.
00:DB5E  16  16   STZ $00           ; Free both status and substate.
00:DB60  16  16   STZ $02           ; Clear +$02 and +$03.
00:DB62  16  16   STZ $0E           ; Clear +$0E and +$0F. The link and rectangle bytes are left for the next initialization.
00:DB64  16  16   SEP #$20          ; Return to byte A while retaining X16.
00:DB66   8  16   RTL               ; Return to the camera-distance routine.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/native-spatial-triggers.md`
- `docs/parity/native-code/x2/x2-proximity.md`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/Entities/Triggers/CameraLockTrigger.cs`
- `MegaEDXCore/Research/mmx2-usa-runtime.json`

## Open questions

- The physical parameter lists contain ten entries without a corresponding ID $00 marker. Nine alias placed rectangles. Stage $08 parameter $2D is the sole unplaced distinct rectangle. Neither its physical presence nor the directory boundary at stage $0C establishes another route to it.
- A pairwise check of same-stage placements gives 13 intersecting half-open rectangle pairs. Twelve pairs use the same record and no pair disagrees on a shared destination. This checks static geometry only. It cannot establish concurrent residency, the timing of other camera writers or the effect of $1E62 through the entire frame.
- The exit comparisons use the sign of 16-bit subtraction without an overflow correction. The stated inequalities assume ordinary stage coordinates. Live slot exhaustion, exact hold timing, camera smoothing and equivalence with XSharp under every door and scheduler condition have not been tested.
