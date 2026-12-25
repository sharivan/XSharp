# X2 — Overdrive Ostrich lower-route background switch

X2 USA, headerless SHA-1 637079014421563283cded6aeaa0604597b2e33c. Type 2 ID $0E has one veneer and two stage 07 markers. A newly admitted slot rejects a duplicate before checking player Y. Y below 1152 retires the slot but leaves the linked status byte alone. Otherwise X in [1600,5936) requests two hidden BG2 pages, finishing in hold mode. The outer regions select half-speed following and restore BG2 after twenty later countdown calls. Every change of region restarts control, including an outer-to-outer jump. An unchanged region idles after completion. No event parameter selects the thresholds.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 slot, D=$1D18 + 16*n, n=0..15 | +$00 | 1 | Slot occupancy. The ordinary iterator tests this byte, while the duplicate scan treats the pair at +$00 as occupied when either byte is nonzero. | `80:D066`, `08:DE52`, `00:DB5E` |
| Type 2 slot, D=$1D18 + 16*n, n=0..15 | +$01 | 1 | Zero on a newly dispatched event. A unique entry increments it and later updates skip duplicate rejection. | `03:F615`, `03:F624`, `00:DB5E` |
| Type 2 slot, D=$1D18 + 16*n, n=0..15 | +$02 | 1 | Even byte offset into four action words. $00 and $04 share tracking, $02 runs the page sequence and $06 idles. | `03:F628`, `03:F645`, `03:F6F0`, `03:F67E`, `03:F6C9`, `00:DB60` |
| Type 2 slot, D=$1D18 + 16*n, n=0..15 | +$03 | 1 | Outer phase zero or one. The middle dispatcher uses $00, $02 and $04. Any new band resets the phase to zero. | `03:F653`, `03:F657`, `03:F681`, `03:F68E`, `03:F6B1`, `03:F6F2`, `00:DB60` |
| Type 2 slot, D=$1D18 + 16*n, n=0..15 | +$04 | 1 | Current horizontal band. The seed $06 cannot occur as a scan result, which forces the first action to start immediately. | `03:F62C`, `03:F63E`, `03:F6EA` |
| Type 2 slot, D=$1D18 + 16*n, n=0..15 | +$05 | 1 | Previous band copied before each comparison. Action completion alone does not reset this memory. | `03:F640`, `03:F6EC` |
| Type 2 slot, D=$1D18 + 16*n, n=0..15 | +$06 | 1 | Unsigned countdown for outer tracking. Load 20 on entry and decrement once per later update while the band remains unchanged. | `03:F65B`, `03:F673` |
| Type 2 slot, D=$1D18 + 16*n, n=0..15 | +$0A | 1 | Type 2 selector. Other occupied records are duplicates only when this byte matches. The stage 07 selector $0F uses a different handler. | `80:D06A`, `08:DE59`, `08:DE5C` |
| Type 2 slot, D=$1D18 + 16*n, n=0..15 | +$0C | 2 | Offset of the linked event status in bank $7E, or zero if unlinked. Only the duplicate exit clears that status. | `00:DB4F`, `00:DB51`, `00:DB58` |
| Type 2 slot, D=$1D18 + 16*n, n=0..15 | +$0E | 2 | Trailing word cleared on both exits. The handler assigns it no further interpretation. | `00:DB62` |
| Low WRAM through the current data bank | $0000 | 32 | Temporary 16-bit slot list used by the same-ID scan. Y advances by two per other match. A write for the current slot can be overwritten or remain beyond the returned list length. | `08:DE63`, `08:DE6D`, `08:DE70` |
| Low WRAM through the current data bank | $002C | 2 | Caller direct-page address used to exclude the current slot from the duplicate count. | `08:DE67`, `08:DE6A` |
| Low WRAM through the current data bank | $00C1 | 1 | Main-screen layer-enable mask. Bit $02 controls BG2. TRB hides the layer and TSB restores it, preserving all other bits. | `03:F65F`, `03:F679`, `03:F6A2`, `03:F6CD`, `08:8334` |
| Low WRAM through the current data bank | $09DD | 2 | Integer player X in pixels. The band scan compares this as an unsigned word. | `03:F6DB` |
| Low WRAM through the current data bank | $09E0 | 2 | Integer player Y in pixels. Values below $0480 trigger retirement before the horizontal test. | `03:F630` |
| Low WRAM through the current data bank | $1E98 | 1 | Background control byte. The tracking action writes one and the final hold helper clears it. | `03:F66F`, `00:E014` |
| Low WRAM through the current data bank | $1E99 | 1 | Background mode selector. $02 follows the camera at half speed, $06 runs a page request, $0C holds the finished page. | `03:F664`, `00:E020`, `00:E02C`, `00:E00E` |
| Low WRAM through the current data bank | $1E9A | 1 | Service substate reset on each new page request. | `00:E02F` |
| Low WRAM through the current data bank | $1E9B | 1 | Saved nontransition mode. A repeated request while mode $06 is already selected leaves this byte intact. | `00:E027` |
| Low WRAM through the current data bank | $1E9D | 2 | BG2 X in pixels. First request writes $0000, second request writes $0100 as two separate byte stores. | `03:F695`, `03:F6B5`, `03:F6BA` |
| Low WRAM through the current data bank | $1EA0 | 2 | BG2 Y in pixels. The first request seeds $0100. The second request changes X only. | `03:F69B` |
| Low WRAM through the current data bank | $1EAA | 1 | Secondary control byte cleared for half tracking and set to $0C by the hold helper. | `03:F667`, `00:E011` |
| Low WRAM through the current data bank | $1F3A | 1 | Pending page flag as accessed by this event. The request writes $06. Both wait phases require zero. An outer band interrupts the request by clearing this byte. | `03:F66A`, `03:F6AA`, `03:F6C2`, `00:E032` |
| ROM $06:F176 | +$00 | 4 | Two unsigned little-endian pixel thresholds $0640 and $1730. Data bank $06 is used for absolute indexed reads. X offsets 0 and 2 select the words. The third band is the exhausted result and does not read $06:F17A. | `03:F6D9`, `03:F6DE`, `03:F6E4`, `03:F6E6` |
| Type 2 slot, D=$1D18 + 16*n, n=0..15 | +$05 | 2 | The camera reader writes the 13-bit marker X here. This handler overwrites both bytes as previous-band storage and a countdown, independently of the player X read. | `00:DD81`, `00:DD88`, `03:F640`, `03:F65B` |
| Type 2 slot, D=$1D18 + 16*n, n=0..15 | +$08 | 2 | Marker Y from the source row. Player Y at $09E0 drives retirement instead. | `00:DD69`, `00:DD6F`, `03:F630` |
| Type 2 slot, D=$1D18 + 16*n, n=0..15 | +$0B | 1 | Parameter copied from source offset four. Both placements have zero. The ID, player coordinates and shared flags determine behavior without consulting this parameter. | `00:DD7B` |
| ROM $29:EDCD | +$00 | 7 | Stage 07 native index 32, column $30. Type $02, X 1536, Y 4784, selector $0E and parameter $00. Packed X is $0600 with no upper flags. | `00:DD4A`, `00:DD66`, `00:DD72`, `00:DD78`, `00:DD7E`, `00:DD84` |
| ROM $29:EDF2 | +$00 | 7 | Stage 07 native index 37, column $35. Type $02, X 1696, Y 5312, selector $0E and parameter $00. Packed X is $86A0. The high bit ends the column and is discarded for the slot X. | `00:DD4A`, `00:DD66`, `00:DD72`, `00:DD78`, `00:DD7E`, `00:DD86` |
| Low WRAM through the current data bank | $1F2A | 1 | Zero selects the ordinary type 2 scan. Other values select only negative occupancy bytes. | `80:CF3C`, `80:CF3F` |
| Low WRAM through the current data bank | $1F2B | 1 | A nonzero value skips the background service group before the event pass. | `80:CF21`, `80:CF24` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:F64B` | `53 F6` | `03` | `03:F653` | `03:F647` | Band $00, left of the inner interval. |
| `03:F64D` | `81 F6` | `03` | `03:F681` | `03:F647` | Band $02, the two-page transition. |
| `03:F64F` | `53 F6` | `03` | `03:F653` | `03:F647` | Band $04, right of the inner interval. Shares the outer action. |
| `03:F651` | `A9 F6` | `03` | `03:F6A9` | `03:F647` | Action $06 is the shared RTS after completion. Position tests still run on later updates. |
| `03:F686` | `8C F6` | `03` | `03:F68C` | `03:F683` | Offset $00 starts page one. |
| `03:F688` | `AA F6` | `03` | `03:F6AA` | `03:F683` | Offset $02 waits for the first completion before starting page two. |
| `03:F68A` | `C2 F6` | `03` | `03:F6C2` | `03:F683` | Offset $04 waits for the final completion and holds the second page. |
| `80:F8C1` | `15 F6 03` | encoded | `03:F615` | `80:F8C0` | Only selector $0E in the checked directory calls this handler. |
| `03:F61A` | `4A DE 08` | encoded | `08:DE4A` | `03:F619` | Count other same-ID slots on activation. |
| `03:F621` | `4B DB 00` | encoded | `00:DB4B` | `03:F620` | Release the duplicate and clear its linked status. |
| `03:F63B` | `5C DB 00` | encoded | `00:DB5C` | `03:F63A` | Retire on Y below $0480 without clearing status. |
| `03:F643` | `D5 F6` | `03` | `03:F6D5` | `03:F642` | Recompute the player X band. |
| `03:F6A6` | `19 E0 00` | encoded | `00:E019` | `03:F6A5` | Request the first BG2 page. |
| `03:F6BE` | `19 E0 00` | encoded | `00:E019` | `03:F6BD` | Request the second BG2 page. |
| `03:F6D1` | `09 E0 00` | encoded | `00:E009` | `03:F6D0` | Finish in hold mode. |
| `00:E01A` | `1D E0` | `00` | `00:E01D` | `00:E019` | Local entry for setting mode $06 and the pending flag. |
| `80:F854` | `C0 F8` | `80` | `80:F8C0` | `80:D06E` | Directory base $80:F838 plus 2*$0E. The restricted pass uses this same word. Only this selector resolves to $03:F615. |
| `00:DA79` | `CB DA` | `00` | `00:DACB` | `00:DA72` | Type 2 allocation word at base $00:DA75 plus four. The word is data, not an instruction. |
| `00:DD52` | `70 DA 00` | encoded | `00:DA70` | `00:DD51` | Allocate using the doubled type nibble. |
| `80:CF42` | `7F D0` | `80` | `80:D07F` | `80:CF41` | Restricted pass through the selected mirror. |
| `80:CF47` | `5E D0` | `80` | `80:D05E` | `80:CF46` | Ordinary pass through the selected mirror. |
| `29:D3DF` | `D6 EC` | `29` | `29:ECD6` | `00:DBA1` | Stage 07 entry at $29:D3D1 + 2*7. Source bytes use DBR=$29. Two of 128 packed records in this stream are type 2 selector $0E. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:F8C0

Type 2 selector $0E, sole JSL veneer to this entry in the 35-word directory.

```asm
; Source    M   X   Instruction       Interpretation
80:F8C0   8   8   JSL $03F615       ; The dispatcher has selected a 16-byte slot as D and forced M8/X8. Enter the bank-$03 handler.
80:F8C4   8   8   RTS               ; Return to the type 2 iterator. Duplicate retirement can leave the index registers wide until the next SEP.
```

### 03:F615

Entry uses the byte at slot +$01 to distinguish activation from a resident update.

```asm
; Source    M   X   Instruction       Interpretation
03:F615   8   8   LDX $01           ; Index width is eight bits from the outer slot pass.
03:F617   8   8   BNE $03:F62E      ; An initialized slot goes straight to the vertical retirement guard.
03:F619   8   8   JSL $08DE4A       ; Count other occupied records sharing this ID, independent of their parameter or position.
03:F61D   8   8   TYA               ; Y is twice the number of other matching slots. TYA tests it as a byte.
03:F61E   8   8   BEQ $03:F624      ; Only a zero count initializes this record.
03:F620   8   8   JML $00DB4B       ; Discard the duplicate and clear its linked status byte when present. Bypass both the Y test and the screen writes.
```

### 03:F624

First-time setup and common vertical retirement test.

```asm
; Source    M   X   Instruction       Interpretation
03:F624   8   8   INC $01           ; Advance the initialization byte from zero to one.
03:F626   8   8   LDA #$04
03:F628   8   8   STA $02           ; Seed the action with $04 before the position check.
03:F62A   8   8   LDA #$06
03:F62C   8   8   STA $04           ; Set the previous band to $06, outside all valid comparison results.
03:F62E   8   8   REP #$20          ; Widen A for the full integer player coordinate.
03:F630  16   8   LDA $09E0         ; Read player Y at player direct-page base $09D8 plus $08, independent of the marker Y.
03:F633  16   8   CMP #$0480        ; Unsigned threshold $0480 is 1152 pixels.
03:F636  16   8   SEP #$20          ; Restore byte A and preserve comparison carry.
03:F638   8   8   BCS $03:F63E      ; Equality and greater Y remain resident.
03:F63A   8   8   JML $00DB5C       ; Below the Y threshold, clear the slot without touching its linked status. No layer cleanup occurs on this exit.
```

### 03:F63E

Select a band before executing the resident action on every admitted update.

```asm
; Source    M   X   Instruction       Interpretation
03:F63E   8   8   LDA $04
03:F640   8   8   STA $05           ; Keep the previous band for comparison.
03:F642   8   8   JSR $F6D5         ; Sample X and replace the action only on a band change.
03:F645   8   8   LDX $02           ; Use a raw even byte offset, $00, $02, $04 or $06.
03:F647   8   8   JSR ($F64B,X)     ; JSR through program-bank words. The table starts immediately after RTL.
03:F64A   8   8   RTL               ; Return to the veneer when the action returns.
```

### 03:F6D5

Unsigned player X scan. Two little-endian words, step two. M16/X8 through the comparison loop.

```asm
; Source    M   X   Instruction       Interpretation
03:F6D5   8   8   REP #$20          ; Only widen A. X and Y stay byte-sized.
03:F6D7  16   8   LDX #$00          ; Begin at byte offset zero.
03:F6D9  16   8   LDY #$02          ; Limit the scan to two comparisons.
03:F6DB  16   8   LDA $09DD         ; Read integer player X, independent of the placement X.
03:F6DE  16   8   CMP $F176,X       ; With DBR=$06 compare against $0640 then $1730 at $06:F176 and $06:F178.
03:F6E1  16   8   BCC $03:F6E8      ; Unsigned less-than finishes. Equality advances to the next band.
03:F6E3  16   8   INX
03:F6E4  16   8   INX               ; Two increments advance X by one word and produce an even action index.
03:F6E5  16   8   DEY
03:F6E6  16   8   BNE $03:F6DE      ; At most two reads. Exhausting the count selects band $04.
03:F6E8  16   8   SEP #$20          ; Return A to eight bits before the slot writes.
03:F6EA   8   8   STX $04           ; Store band $00, $02 or $04 even when it did not change.
03:F6EC   8   8   CPX $05
03:F6EE   8   8   BEQ $03:F6F4      ; On equal band preserve the active action, phase and countdown, including idle action $06.
03:F6F0   8   8   STX $02           ; A changed band always starts its own action. The two outer values are distinct even though they share a handler.
03:F6F2   8   8   STZ $03           ; Restart the phase at zero. The selected action runs immediately after this return.
03:F6F4   8   8   RTS
```

### 03:F653

Outer bands initialize half-speed tracking and hide BG2.

```asm
; Source    M   X   Instruction       Interpretation
03:F653   8   8   LDX $03
03:F655   8   8   BNE $03:F673      ; A nonzero phase goes to the countdown.
03:F657   8   8   INC $03           ; Set phase one for the next update.
03:F659   8   8   LDA #$14
03:F65B   8   8   STA $06           ; Start a decimal 20 countdown. This initialization does not decrement it.
03:F65D   8   8   LDA #$02
03:F65F   8   8   TRB $00C1         ; Clear only bit $02 of the main-screen layer mask.
03:F662   8   8   LDA #$02
03:F664   8   8   STA $1E99         ; Select background mode $02.
03:F667   8   8   STZ $1EAA         ; Clear the secondary mode byte.
03:F66A   8   8   STZ $1F3A         ; Explicitly cancel the pending request flag, including an interrupted page rise.
03:F66D   8   8   LDA #$01
03:F66F   8   8   STA $1E98         ; Write $01 into the background control byte.
03:F672   8   8   RTS
```

### 03:F673

Outer countdown execution.

```asm
; Source    M   X   Instruction       Interpretation
03:F673   8   8   DEC $06           ; Decrement the byte once per call in the unchanged region.
03:F675   8   8   BNE $03:F680      ; Keep BG2 hidden until zero.
03:F677   8   8   LDA #$02
03:F679   8   8   TSB $00C1         ; Restore bit $02 without changing the other layer bits.
03:F67C   8   8   LDA #$06
03:F67E   8   8   STA $02           ; Switch to action $06, leaving the slot resident and preserving its last band.
03:F680   8   8   RTS
```

### 03:F681

Middle action phase dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
03:F681   8   8   LDX $03           ; Read an even byte offset. Normal entries are $00, $02 and $04.
03:F683   8   8   JMP ($F686,X)     ; Tail-dispatch through three bank-$03 words. The selected RTS returns to $03:F64A.
```

### 03:F68C

Middle action starts its first page.

```asm
; Source    M   X   Instruction       Interpretation
03:F68C   8   8   LDA #$02
03:F68E   8   8   STA $03           ; Advance the phase to $02 before submitting the request.
03:F690   8   8   REP #$20          ; Widen A for the coordinate pair.
03:F692  16   8   LDA #$0000
03:F695  16   8   STA $1E9D         ; Set BG2 X to zero.
03:F698  16   8   LDA #$0100
03:F69B  16   8   STA $1EA0         ; Set BG2 Y to $0100, decimal 256.
03:F69E  16   8   SEP #$20          ; Restore byte A for the layer mask.
03:F6A0   8   8   LDA #$02
03:F6A2   8   8   TRB $00C1         ; Hide BG2.
03:F6A5   8   8   JSL $00E019       ; Start the shared background service with mode $06 and a nonzero pending flag.
```

### 03:F6A9

Return shared with the completed action.

```asm
; Source    M   X   Instruction       Interpretation
03:F6A9   8   8   RTS               ; The action-$06 table entry points at this exact RTS. It does not clear the record.
```

### 03:F6AA

Advance to page two only after the first completion.

```asm
; Source    M   X   Instruction       Interpretation
03:F6AA   8   8   LDA $1F3A         ; Read the shared pending byte.
03:F6AD   8   8   BNE $03:F6C1      ; Any nonzero value keeps this phase waiting without local progress.
03:F6AF   8   8   LDA #$04
03:F6B1   8   8   STA $03           ; Select phase $04.
03:F6B3   8   8   LDA #$00
03:F6B5   8   8   STA $1E9D         ; Write the low byte of BG2 X as zero.
03:F6B8   8   8   LDA #$01
03:F6BA   8   8   STA $1E9E         ; Write the high byte as one. The resulting X is 256. Y is inherited from the completed rise.
03:F6BD   8   8   JSL $00E019       ; Request the same service again. The layer remains hidden.
03:F6C1   8   8   RTS
```

### 03:F6C2

Complete the middle action.

```asm
; Source    M   X   Instruction       Interpretation
03:F6C2   8   8   LDA $1F3A         ; Read the same global completion flag for the second page.
03:F6C5   8   8   BNE $03:F6D4      ; Do nothing until the flag clears.
03:F6C7   8   8   LDA #$06
03:F6C9   8   8   STA $02           ; Select idle action $06 for this band.
03:F6CB   8   8   LDA #$02
03:F6CD   8   8   TSB $00C1         ; Restore BG2 on the main screen.
03:F6D0   8   8   JSL $00E009       ; Select the common hold settings. No further placement is allocated.
03:F6D4   8   8   RTS
```

### 08:DE4A

Same-ID scanner. Iterate the whole type 2 pool using 16-bit registers, temporarily switching A to byte width to compare IDs.

```asm
; Source    M   X   Instruction       Interpretation
08:DE4A   8   8   REP #$30          ; Select A16/X16 for the slot scan.
08:DE4C  16  16   LDY #$0000        ; Start the match-list byte offset at zero.
08:DE4F  16  16   LDX #$1D18        ; First of sixteen records at $1D18.
08:DE52  16  16   LDA $0000,X       ; Test the entire first word, including the initialized byte.
08:DE55  16  16   BEQ $08:DE71      ; Skip empty slots.
08:DE57  16  16   SEP #$20          ; Compare one ID byte.
08:DE59   8  16   LDA $000A,X
08:DE5C   8  16   CMP $0A           ; Compare candidate +$0A with caller +$0A. Neither marker position nor parameter participates.
08:DE5E   8  16   REP #$20          ; Restore A16 without changing Z.
08:DE60  16  16   BNE $08:DE71      ; Skip records carrying a different selector. In particular $0F is not a duplicate of $0E.
08:DE62  16  16   TXA
08:DE63  16  16   STA $0000,Y       ; Write the matched slot address into the absolute scratch list before testing for self.
08:DE66  16  16   TDC
08:DE67  16  16   STA $002C         ; Store the current direct page, the caller slot address, at absolute $002C.
08:DE6A  16  16   CPX $002C
08:DE6D  16  16   BEQ $08:DE71      ; The caller can write a temporary list word but does not advance the returned count.
08:DE6F  16  16   INY
08:DE70  16  16   INY               ; Each other match advances Y by two bytes, up to $1E for a valid occupied caller.
08:DE71  16  16   TXA
08:DE72  16  16   CLC
08:DE73  16  16   ADC #$0010        ; Advance the slot address by sixteen.
08:DE76  16  16   TAX
08:DE77  16  16   CMP #$1E18
08:DE7A  16  16   BCC $08:DE52      ; Stop at the exclusive address $1E18.
08:DE7C  16  16   SEP #$30          ; Restore M8/X8. TYA in the root needs only the low byte.
08:DE7E   8   8   RTL
```

### 00:DB4B

Duplicate exit clears the linked event status when an address is present.

```asm
; Source    M   X   Instruction       Interpretation
00:DB4B   8   8   SEP #$20          ; Force byte stores while selecting a 16-bit X index.
00:DB4D   8   8   REP #$10
00:DB4F   8  16   LDX $0C           ; Read the linked status address from the 16-byte record.
00:DB51   8  16   BEQ $00:DB5C      ; A null address skips the linked status clear.
00:DB53   8  16   PHB               ; Save the previous data bank.
00:DB54   8  16   LDA #$7E
00:DB56   8  16   PHA
00:DB57   8  16   PLB               ; Set DBR to $7E using the pushed byte.
00:DB58   8  16   STZ $0000,X       ; Clear one byte in WRAM, permitting later camera re-admission if the other conditions are met.
00:DB5B   8  16   PLB               ; Restore DBR and fall through with X16.
```

### 00:DB5C

Common slot release. Illustrated with X8 from the direct Y exit. The duplicate path arrives with X16. There are no index operands in this tail.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20          ; Select A16 independently of the incoming index width.
00:DB5E  16   8   STZ $00           ; Clear occupancy and initialization.
00:DB60  16   8   STZ $02           ; Clear action and phase.
00:DB62  16   8   STZ $0E           ; Clear the final two slot bytes. This leaves offsets $04 through $0D intact.
00:DB64  16   8   SEP #$20          ; Return to M8 without changing X width.
00:DB66   8   8   RTL               ; Return to the RTS in the original veneer.
```

### 00:E019

Long-call wrapper for both page requests.

```asm
; Source    M   X   Instruction       Interpretation
00:E019   8   8   JSR $E01D         ; Call the local mode request and return long to the slot action.
00:E01C   8   8   RTL
```

### 00:E01D

Enter mode $06 while preserving a previous nontransition mode.

```asm
; Source    M   X   Instruction       Interpretation
00:E01D   8   8   PHP               ; Save the caller flags.
00:E01E   8   8   SEP #$30          ; Use byte widths for these adjacent fields.
00:E020   8   8   LDA $1E99
00:E023   8   8   CMP #$06
00:E025   8   8   BEQ $00:E02A      ; Re-requesting $06 must preserve the earlier saved mode.
00:E027   8   8   STA $1E9B         ; Save an outgoing mode other than $06.
00:E02A   8   8   LDA #$06
00:E02C   8   8   STA $1E99         ; Select $06 for the background service.
00:E02F   8   8   STZ $1E9A         ; Restart the service substate at zero.
00:E032   8   8   STA $1F3A         ; Set the shared pending byte to $06. Both waiting actions test for nonzero.
00:E035   8   8   PLP               ; Restore the original flags, M8/X8 on this event path.
```

### 00:E036

Return after restoring status.

```asm
; Source    M   X   Instruction       Interpretation
00:E036   8   8   RTS               ; Return to $00:E01C, which returns to the initiating action.
```

### 00:E009

Final hold settings.

```asm
; Source    M   X   Instruction       Interpretation
00:E009   8   8   PHP               ; Save the incoming status.
00:E00A   8   8   SEP #$20          ; Use one-byte writes.
00:E00C   8   8   LDA #$0C
00:E00E   8   8   STA $1E99         ; Set mode $0C, hold.
00:E011   8   8   STA $1EAA         ; Set the secondary byte at $1EAA to the same value.
00:E014   8   8   STZ $1E98         ; Clear $1E98. The page positions remain intact.
00:E017   8   8   PLP               ; Restore the caller flags.
```

### 00:E018

Return after restoring status.

```asm
; Source    M   X   Instruction       Interpretation
00:E018   8   8   RTL               ; Return to the end of the final phase with the original M8/X8.
```

### 80:D05E

Ordinary slot pass. Shown through the $80 ROM mirror used in the event directory. The same bytes are mapped at $00:D05E.

```asm
; Source    M   X   Instruction       Interpretation
80:D05E   8   8   REP #$20
80:D060  16   8   LDA #$1D18        ; Set the first slot address.
80:D063  16   8   TCD               ; Install the current slot as the direct page.
80:D064  16   8   SEP #$30          ; Force M8/X8 before every slot, including after a duplicate release.
80:D066   8   8   LDA $00
80:D068   8   8   BEQ $80:D071      ; Zero occupancy skips the handler.
80:D06A   8   8   LDA $0A           ; Read the raw event selector.
80:D06C   8   8   ASL A             ; Multiply by two for a word offset. No local bounds check.
80:D06D   8   8   TAX
80:D06E   8   8   JSR ($F838,X)     ; The indexed JSR reads a program-bank pointer. $0E selects the word at $80:F854 in this mirror.
80:D071   8   8   REP #$21          ; Set A16 and clear carry. If the last handler returned with X16 the following address arithmetic is still A-only.
80:D073  16   8   TDC
80:D074  16   8   ADC #$0010        ; Add $10 for the next slot.
80:D077  16   8   CMP #$1E18
80:D07A  16   8   BCC $80:D063      ; Repeat below exclusive bound $1E18.
80:D07C  16   8   SEP #$30          ; Restore both byte widths.
80:D07E   8   8   RTS
```

### 80:D07F

Restricted slot pass uses the same directory but requires the high occupancy bit.

```asm
; Source    M   X   Instruction       Interpretation
80:D07F   8   8   REP #$20
80:D081  16   8   LDA #$1D18        ; Start at the same first slot.
80:D084  16   8   TCD               ; Set D to the current record.
80:D085  16   8   SEP #$30          ; Use byte A and indexes.
80:D087   8   8   LDA $00
80:D089   8   8   BPL $80:D092      ; Skip all slots with bit 7 clear, including fresh $01 slots.
80:D08B   8   8   LDA $0A
80:D08D   8   8   ASL A             ; Double the selector for the shared table.
80:D08E   8   8   TAX
80:D08F   8   8   JSR ($F838,X)     ; Dispatch only eligible slots through the same veneer directory.
80:D092   8   8   REP #$21
80:D094  16   8   TDC
80:D095  16   8   ADC #$0010        ; Advance one 16-byte slot.
80:D098  16   8   CMP #$1E18
80:D09B  16   8   BCC $80:D084      ; Repeat while below $1E18.
80:D09D  16   8   SEP #$30          ; Restore byte widths before return.
80:D09F   8   8   RTS
```

### 00:DA70

Source type allocator dispatch. This table is in the program bank, separate from the ID dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:DA70  16  16   REP #$30          ; Widen A and indexes for allocation.
00:DA72  16  16   JMP ($DA75,X)     ; Use the doubled low type nibble in X, selecting $00:DA79 for type 2.
```

### 00:DACB

Type 2 allocation scans for the first empty leading word.

```asm
; Source    M   X   Instruction       Interpretation
00:DACB  16  16   REP #$30
00:DACD  16  16   LDX #$1D18        ; Begin at slot zero.
00:DAD0  16  16   LDA $0000,X       ; Read both occupancy and initialization.
00:DAD3  16  16   BEQ $00:DAFF      ; A completely zero word is free.
00:DAD5  16  16   TXA
00:DAD6  16  16   CLC
00:DAD7  16  16   ADC #$0010        ; Advance by sixteen bytes.
00:DADA  16  16   TAX
00:DADB  16  16   CPX #$1E18
00:DADE  16  16   BCC $00:DAD0      ; Continue below the exclusive pool end.
00:DAE0  16  16   SEP #$20          ; Restore byte A on failure and keep X16.
00:DAE2   8  16   LDA #$01          ; A nonzero result leaves the source row available.
00:DAE4   8  16   RTL
```

### 00:DAFF

Return an available slot with X16 unchanged.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M and Z. The reader tests the zero flag, without requiring a literal zero in A.
00:DB01   8  16   RTL
```

### 08:8334

Layer-mask output. ROM $08:8334 corresponds to $7E:2334 in the copied routine, running with D zero and byte A.

Executed from `7E:2334` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8334  7E:2334   8   8   LDA $C1           ; Read the direct-page main-screen mask affected by TRB and TSB at absolute $00C1.
08:8336  7E:2336   8   8   STA $212C         ; Write the main-screen layer mask to $212C. BG2 is bit $02.
08:8339  7E:2339   8   8   LDA $C2           ; Read the distinct subscreen mask.
08:833B  7E:233B   8   8   STA $212D         ; Write $212D. The event has no direct store to this mask.
08:833E  7E:233E   8   8   RTS
```

### 00:DD34

Activation after a camera strip accepts a row. A16/X16 under the scanner. The source bank is selected explicitly.

```asm
; Source    M   X   Instruction       Interpretation
00:DD34  16  16   LDA ($14)         ; Read the WRAM row addressed by +$14.
00:DD36  16  16   AND #$00FF
00:DD39  16  16   BNE $00:DD98      ; Skip any row whose status byte is nonzero.
00:DD3B  16  16   INY
00:DD3C  16  16   INY
00:DD3D  16  16   LDA ($14),Y       ; Y has advanced from one to three, the source pointer in a five-byte row.
00:DD3F  16  16   STA $18           ; Save the 16-bit source offset.
00:DD41  16  16   PHB               ; Save the row data bank.
00:DD42  16  16   SEP #$20
00:DD44   8  16   LDA #$29
00:DD46   8  16   PHA
00:DD47   8  16   PLB               ; Select bank $29 for the seven-byte source event.
00:DD48   8  16   REP #$20
00:DD4A  16  16   LDA ($18)
00:DD4C  16  16   AND #$000F        ; Only the low type nibble enters allocator selection.
00:DD4F  16  16   ASL A             ; Multiply type two by two to select a word.
00:DD50  16  16   TAX
00:DD51  16  16   JSL $00DA70       ; The allocator returns X16 and A8, with Z set on success.
```

### 00:DD55

Link the selected event row to its slot. M8/X16 from the allocator until REP at $DD8E.

```asm
; Source    M   X   Instruction       Interpretation
00:DD55   8  16   BNE $00:DD95      ; Failure skips the status and slot writes.
00:DD57   8  16   SEP #$20
00:DD59   8  16   PHB
00:DD5A   8  16   LDA #$7E
00:DD5C   8  16   PHA
00:DD5D   8  16   PLB               ; Switch to $7E for the event status write only.
00:DD5E   8  16   LDA #$01
00:DD60   8  16   STA ($14)         ; Mark the source row active with $01.
00:DD62   8  16   PLB               ; Restore the source bank $29. Low addresses mirror WRAM for slot stores.
00:DD63   8  16   LDY #$0001
00:DD66   8  16   LDA ($18),Y
00:DD68   8  16   INY
00:DD69   8  16   STA $0008,X       ; Copy Y low from source offset one.
00:DD6C   8  16   LDA ($18),Y
00:DD6E   8  16   INY
00:DD6F   8  16   STA $0009,X       ; Copy Y high from offset two.
00:DD72   8  16   LDA ($18),Y
00:DD74   8  16   INY
00:DD75   8  16   STA $000A,X       ; Copy the selector to slot +$0A.
00:DD78   8  16   LDA ($18),Y
00:DD7A   8  16   INY
00:DD7B   8  16   STA $000B,X       ; Copy the parameter to +$0B. The $0E handler does not read it.
00:DD7E   8  16   LDA ($18),Y
00:DD80   8  16   INY
00:DD81   8  16   STA $0005,X       ; Copy marker X low to slot +$05.
00:DD84   8  16   LDA ($18),Y
00:DD86   8  16   AND #$1F          ; Strip the three upper packed bits, including the end-of-column flag.
00:DD88   8  16   STA $0006,X       ; Copy marker X high to +$06. Event $0E later reuses +$05 and +$06.
00:DD8B   8  16   INC $0000,X       ; Turn the free occupancy byte from zero to one.
00:DD8E   8  16   REP #$20          ; Use a word for the event link.
00:DD90  16  16   LDA $14
00:DD92  16  16   STA $000C,X       ; Keep the WRAM row offset in +$0C for selective retirement.
```

### 00:DD95

Allocation cleanup, shown with the failure path M8. Success enters with M16 and the same X16.

```asm
; Source    M   X   Instruction       Interpretation
00:DD95   8  16   REP #$20          ; Ensure A16 for either path.
00:DD97  16  16   PLB               ; Restore the row bank for the next candidate.
```

### 80:CF21

Order in the player and object pass. Shown in the same ROM mirror as the directory.

```asm
; Source    M   X   Instruction       Interpretation
80:CF21   8   8   LDX $1F2B
80:CF24   8   8   BNE $80:CF2F      ; A nonzero $1F2B bypasses the camera and background group.
80:CF26   8   8   JSR $DDDC         ; Run the foreground camera work.
80:CF29   8   8   JSR $D228         ; Run the intervening helper.
80:CF2C   8   8   JSR $DEDC         ; Process the background before the type 2 pass. A new page request therefore waits for a later service call.
80:CF2F   8   8   LDX $1F29
80:CF32   8   8   BEQ $80:CF39      ; Select the ordinary preceding object pass when $1F29 is zero.
80:CF34   8   8   JSR $D02D         ; Run the alternate preceding pass.
80:CF37   8   8   BRA $80:CF3C      ; Rejoin at the type 2 gate.
```

### 80:CF39

Select the type 2 pass by $1F2A.

```asm
; Source    M   X   Instruction       Interpretation
80:CF39   8   8   JSR $D008         ; Run the ordinary preceding pass.
80:CF3C   8   8   LDX $1F2A         ; Read the type 2 restriction byte.
80:CF3F   8   8   BEQ $80:CF46      ; Zero permits the ordinary nonzero-occupancy scan.
80:CF41   8   8   JSR $D07F         ; Nonzero visits only records with sign bit set.
80:CF44   8   8   BRA $80:CF49      ; Skip the ordinary scan.
```

### 80:CF46

Ordinary type 2 call.

```asm
; Source    M   X   Instruction       Interpretation
80:CF46   8   8   JSR $D05E         ; Run the ordinary slot iterator after the background group.
```

### 00:802B

The reset copy accounts for the relocated mask writer. A16/X16 in the word copy loop.

```asm
; Source    M   X   Instruction       Interpretation
00:802B  16  16   LDA $8000,X       ; Read the word at DBR=$08 and offset $8000 + X.
00:802E  16  16   STA $7E2000,X     ; Copy into $7E:2000 + X.
00:8032  16  16   DEX
00:8033  16  16   DEX
00:8034  16  16   BPL $00:802B      ; Continue down to the first source word.
00:8036  16  16   SEP #$30          ; Switch to byte widths for the data bank selection.
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Select DBR=$06, the bank expected by the threshold comparisons.
```

### 00:DB94

Select the stage event stream for the WRAM column index. The direct page was set to zero. SEP establishes byte widths for the bank and stage number.

```asm
; Source    M   X   Instruction       Interpretation
00:DB94  16   8   SEP #$30          ; Select byte accumulator and indexes.
00:DB96   8   8   LDA #$29
00:DB98   8   8   PHA
00:DB99   8   8   PLB               ; Install source data bank $29.
00:DB9A   8   8   LDA $1FAD         ; Load the stage byte, seven for Overdrive Ostrich.
00:DB9D   8   8   ASL A             ; Double the stage index for a word-table offset.
00:DB9E   8   8   TAX
00:DB9F   8   8   REP #$20          ; Select A16 while retaining X8.
00:DBA1  16   8   LDA $D3D1,X       ; For stage seven, read the word at $29:D3DF.
00:DBA4  16   8   STA $10           ; Keep the source offset for the column builder.
00:DBA6  16   8   LDA #$F800
00:DBA9  16   8   STA $14           ; Use $F800 for the WRAM column directory.
00:DBAB  16   8   LDA #$FA02
00:DBAE  16   8   STA $18           ; Rows start at $FA02 after the directory.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/native-event-handlers.md`
- `docs/levels/native-spatial-triggers.md`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/x2-open-event-audit.md`
- `docs/levels/x2-event-review.md`
- `XSharp.LevelSandbox/Assets/Levels/X2/07.xlevel`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/Entities/Logical/BackgroundTransition.cs`
- `XSharp/Engine/Entities/Logical/BackgroundFollow.cs`
- `XSharp.Tests/X2BackgroundTransitionTests.cs`
- `docs/parity/native-code/x2/x2-proximity.md`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-interrupts.md`

## Open questions

- The current stage 07 package retains both rows in events/native.json but contains neither env_background_transition nor env_background_follow in entities/entities.json. ROMExporter/MegaEDX/MMXCoreLoader.cs lines 414-416 and 654-673 route the greenhouse receiver and markers for stage 02 ID $0C. This is a missing route in the reviewed stage 07 export. No runtime experiment was performed.
- BackgroundTransition.cs lines 60-96 compares by shared target, applies X exit gates and uses an upper-Y condition for middle and right changes. The native $0E entry compares IDs, retires anywhere below Y=$0480 numerically, and accepts all three bands at or above that Y. BackgroundFollow.Change at lines 61-68 preserves an interruption flag for the greenhouse. The Ostrich outer action instead clears $1F3A at $03:F66A. Existing greenhouse tests do not establish stage 07 behavior.
- The background service runs before these actions when permitted. $00:DFE4 and $00:DFF3 perform the page movement and completion outside the slot. The service first adds 256 to Y and then subtracts 16 on each of sixteen updates. This timing assumes uninterrupted calls. It can change with service gates, other writers or band changes. Neither retirement path restores visibility or cancels an already pending request.
- Stage 07 also contains selector $0F. The same-ID scan allows both to coexist. Their shared flags and screen mask can interact, but no concurrent play sequence or frame of visibility is asserted here. Availability of the two $0E markers is verified statically. Actual admission still depends on camera strips, row status and the shared pool.
- The dispatcher is shown in the $80 mirror of the low ROM bank to match the directory inventory. The $08:8334 mask writer is the ROM source of code relocated to $7E:2334. The threshold reads assume the standard preserved gameplay DBR=$06. The exact retention of that bank across every external caller was not retraced.
