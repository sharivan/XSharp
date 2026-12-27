# X1 — Two-stage activation of the segmented enemy and its camera bounds

The X1 USA 1.0 image with SHA-1 449a00631208fbcc8d58209e66d0d488674b7fb1 places type 2 ID $14 twice in stage 1. Source record 46 at $85:8713 uses parameter $01 at (6032,1168). Record 52 at $85:8743 uses $00 at (6400,608). Both headers are $02 with match bits zero. Their packed X words include the last-record flag for columns 188 and 200. The first eligible controller update clears selected words in all 15 enemy records. The next eligible update creates enemy $23 and retires the controller without releasing its placement claim. The two sweeps are separate and the enemy pass precedes the type 2 pass. Actor $23 saves the requested camera bounds, removes the first matching small effect, allocates six $24 segments and one $25 end piece, then seeds a position history. The parameter $01 actor begins at (6176,1184). Parameter $00 replaces the table X with the player's integer X and sets Y to 736. Requested bounds are restored during defeat only when the global search finds no other active enemy $25. The XSharp X1/01 package retains both native placement records. The reviewed export switch and level loader have no dedicated X1 type 2 $14 route.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Stage 1 event stream $85:85AA | $85:8713 | 7 | Zero-based record 46, last in column 188. Header $02, Y 1168, ID $14, parameter one and packed X $9790. It becomes the claim record at $7E:FAE8. | `80:DD45`, `80:DD52`, `80:DD8A`, `80:DD90`, `80:DD9B` |
| Stage 1 event stream $85:85AA | $85:8743 | 7 | Zero-based record 52, last in column 200. Header $02, Y 608, ID $14, parameter zero and packed X $9900. Its claim record starts at $7E:FB06. | `80:DD45`, `80:DD52`, `80:DD8A`, `80:DD90`, `80:DD9B` |
| Expanded event array at $7E:FA02 | +$00 | 1 | Claim state in each five-byte record. Zero means eligible. After successful allocation it becomes one. The $14 retirement routine does not dereference this pointer. | `80:DD3C`, `80:DD41`, `80:DD75`, `80:DDA7` |
| Low WRAM mirror | $1F15 | 1 | Zero requests the ordinary enemy sweep. Sampled earlier than the separate type 2 gate. | `80:D267` |
| Low WRAM mirror | $1F18 | 1 | Zero selects ordinary controller dispatch. A nonzero value requires each active slot to have bit 7 set. | `80:D2A0`, `80:D2A3` |
| Type 2 records at $1D08, stride $10 | +$00 | 1 | Activity. Incrementing the leading low byte of a zero word yields one. The restricted sweep skips that value. | `80:DDA0`, `80:D3B9`, `80:D3DA`, `82:839A` |
| Type 2 records at $1D08, stride $10 | +$01 | 1 | Phase. Zero enters the clearing pass and is incremented before returning. Every nonzero value goes directly to creation. | `82:FE49`, `82:FE4D`, `82:839A` |
| Type 2 records at $1D08, stride $10 | +$05 | 2 | Placement X without the high three flags. The root never reads this word when choosing the head position. | `80:DD96`, `80:DD9D` |
| Type 2 records at $1D08, stride $10 | +$08 | 2 | Original placement Y. The head uses its own Y rules after activation. | `80:DD7E`, `80:DD84` |
| Type 2 records at $1D08, stride $10 | +$0A | 1 | ID $14. ASL converts it to word-table byte displacement $28. | `80:DD8A`, `80:D3BD`, `80:D3DE` |
| Type 2 records at $1D08, stride $10 | +$0B | 1 | Source parameter. The root passes it unchanged to enemy +$0B. A nonzero value also supplies the fixed launch height. | `80:DD90`, `82:FE5F`, `82:FE61`, `82:FE64` |
| Type 2 records at $1D08, stride $10 | +$0C | 2 | Short pointer into bank $7E for the activation record. Retirement clears +$00, +$02 and +$0E as words, leaving this pointer untouched. | `80:DDA5`, `80:DDA7`, `82:839A`, `82:839C`, `82:839E` |
| Enemy pool at $0E68, stride $40 | +$00 | 2 | Combined active and phase bytes. Clearing the word makes a record allocatable. The event then increments only the active byte. | `84:A18C`, `82:8326`, `82:FE57`, `82:C2BF`, `82:C2E8` |
| Enemy pool at $0E68, stride $40 | +$02 | 2 | Combined action and substate reset on the clearing pass. | `84:A18F` |
| Enemy pool at $0E68, stride $40 | +$0A | 1 | The event writes $23, then its actor requests six $24 records and one $25 record. Each ID indexes the enemy directory. | `82:FE5C`, `82:C2C4`, `82:C2ED`, `80:D556` |
| Enemy pool at $0E68, stride $40 | +$0E | 2 | Status and marker bytes reset on the clearing pass. | `84:A195` |
| Enemy pool at $0E68, stride $40 | +$27 | 2 | The unaligned word store clears the HP and response bytes together. | `84:A192` |
| Enemy $23 direct page | +$01 | 1 | Phase offset. Setup selects $02 and a lethal hit selects $04. | `82:BD64`, `82:827F`, `82:BE7F` |
| Enemy $23 direct page | +$02 | 1 | Action offset. Parameter one starts at the cleared $00. Parameter zero overrides it to $06. During defeat the same field takes $00, $02 and $04. | `82:BDFA`, `82:BE13`, `82:BE42`, `82:C1DE`, `82:C1EB`, `82:C220` |
| Enemy $23 direct page | +$05 | 2 | Integer X. Parameter zero takes the live player X, parameter one the second table entry. | `82:BDD1`, `82:BE01`, `82:C2D2`, `82:C2F8`, `82:C28D` |
| Enemy $23 direct page | +$08 | 2 | Integer Y, either $02E0 for zero or $04A0 for nonzero. Follower creation copies the integer word only. | `82:FE6B`, `82:BE06`, `82:C2D7`, `82:C2FD` |
| Enemy $23 direct page | +$0B | 1 | Copied parameter. The word load includes +$0C, then AND removes that byte before scaling by two. | `82:FE61`, `82:BDC7`, `82:BDC9`, `82:BDCC`, `82:BDF0` |
| Enemy $23 direct page | +$22 | 2 | Integer X snapshot before ordinary dispatch. A change causes history to advance even when Y is unchanged. | `80:D54A`, `82:C281` |
| Enemy $23 direct page | +$24 | 2 | Integer Y snapshot tested if X is unchanged. | `80:D54E`, `82:C287` |
| Enemy $23 direct page | +$27 | 1 | Initial 72 HP. A surviving terminal hit can write this byte through the owner pointer. | `82:BD91`, `82:BE70`, `82:BE77`, `82:C7BA` |
| Enemy $23 direct page | +$33 | 1 | Local mask merged with the low seven animation marker bits in each new history sample. | `82:BD9F`, `82:C29F` |
| Enemy $23 direct page | +$34 | 2 | Next byte offset in the movement history. A changed integer position advances it by five modulo 1024. | `82:BDA9`, `82:C28B`, `82:C2AD`, `82:C2B1`, `82:C6C3` |
| Enemy $23 direct page | +$36 | 1 | Defeat countdown. The initial value is 120 eligible delay updates. The restoration check runs in the following substate. | `82:C1FC`, `82:C21A`, `82:C220` |
| Enemy $23 direct page | +$39 | 1 | A nonzero value bypasses the floor test. Parameter zero increments this field during setup. | `82:BDA1`, `82:BE08`, `82:BE18`, `82:BE3E` |
| Enemy $23 direct page | +$3A | 2 | Low WRAM pointer to the terminal slot, used to propagate hit state. | `82:C2F0`, `82:BE6B`, `82:BE6D`, `82:BE72` |
| Enemy $23 direct page | +$3C | 1 | Hit indicator. A marked head is acknowledged by the terminal record. A surviving hit there writes HP back to this field as well. | `82:BDA3`, `82:BE67`, `82:C77E`, `82:C783`, `82:C7BD` |
| Linked enemy $24 or $25 | +$0B | 1 | Byte offset into the delay table. Six body entries use 0,2,4,6,8,10. The terminal initializer supplies 12. | `82:C2C9`, `82:C74E`, `82:C6BB`, `82:C6C7` |
| Linked enemy $24 or $25 | +$0C | 2 | Owner direct-page address. The follower reads the owner HP and its next history offset through this pointer. | `82:C2CF`, `82:C2F5`, `82:C3C1`, `82:C76C`, `82:C6C1` |
| Low WRAM mirror | $1E5E | 2 | Requested minimum camera X in pixels, saved and restored as a word. | `82:BDAB`, `82:BDD6`, `82:C238` |
| Low WRAM mirror | $1E60 | 2 | Requested maximum camera X origin, before adding screen width for edge-based formats. | `82:BDB2`, `82:BDDC`, `82:C23F` |
| Low WRAM mirror | $1E68 | 2 | Requested minimum camera Y in pixels. | `82:BDB9`, `82:BDE2`, `82:C246` |
| Low WRAM mirror | $1E6E | 2 | Requested maximum camera Y origin. | `82:BDC0`, `82:BDE8`, `82:C24D` |
| Bank $7F | $D700 | 8 | Four shared little-endian backup words in minimum X, maximum X origin, minimum Y, maximum Y origin order. There is no per-owner index. | `82:BDAE`, `82:BDB5`, `82:BDBC`, `82:BDC3`, `82:C234`, `82:C23B`, `82:C242`, `82:C249` |
| Bank $7F | $D200 | 1029 | History storage touched by setup. Records have X word, Y word and a flag byte. Descending seeding starts at +$0400 and ends at +$0004, so the last touched byte is $D604. Ordinary addressing masks the starting offset to ten bits. | `82:C310`, `82:C315`, `82:C31A`, `82:C28F`, `82:C295`, `82:C2A1`, `82:C6CE`, `82:C6D4`, `82:C6DC` |
| ROM bank $86 | $CCA2 | 20 | Five parallel tables, each containing two little-endian words. Initial head X, minimum camera X, maximum X origin, minimum Y and maximum Y origin. Only parameters zero and one are placed. | `82:BDCE`, `82:BDD3`, `82:BDD9`, `82:BDDF`, `82:BDE5` |
| ROM bank $86 | $CCF0 | 14 | Seven word distances from 80 to 560 in steps of 80. Subtracting them from the next write cursor selects the 16th through the 112th most recent samples in steps of 16. No history samples accrue while integer coordinates remain unchanged. | `82:C6C7`, `82:C6CA` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `85:82C4` | `AA 85` | `85` | `85:85AA` | `80:DB9D` | Stage 1 source stream. Its 67 seven-byte records are grouped by column and end at the repeated column before $85:87BB. |
| `80:DD67` | `AC 82 82` | encoded | `82:82AC` | `80:DD66` | Dispatch by the source header. |
| `82:82B5` | `07 83` | `82` | `82:8307` | `82:82AE` | Pool 2 selects a $10-byte record. |
| `80:D2A6` | `D2 D3` | `80` | `80:D3D2` | `80:D2A5` | Restricted controller sweep. |
| `80:D2AB` | `B1 D3` | `80` | `80:D3B1` | `80:D2AA` | Ordinary controller sweep. |
| `80:F5D8` | `5A F6` | `80` | `80:F65A` | `80:D3C1` | ID $14 at byte offset $28 of the ordinary directory. |
| `80:F5D8` | `5A F6` | `80` | `80:F65A` | `80:D3E2` | Restricted sweep uses the same program-bank word for ID $14. |
| `80:F65B` | `49 FE 82` | encoded | `82:FE49` | `80:F65A` | Type 2 ID $14 long-call operand at $80:F65B. |
| `82:FE50` | `87 A1 84` | encoded | `84:A187` | `82:FE4F` | First eligible pass clears selected enemy fields. |
| `82:FE54` | `21 83 82` | encoded | `82:8321` | `82:FE53` | Second eligible pass requests a regular enemy. |
| `82:FE71` | `98 83 82` | encoded | `82:8398` | `82:FE70` | Retire the small controller without rearming it. |
| `80:F939` | `76 FA` | `80` | `80:FA76` | `80:D55A` | Enemy ID $23 leads to the head wrapper. |
| `80:FA77` | `64 BD 82` | encoded | `82:BD64` | `80:FA76` | Long-call the head controller. |
| `80:F93B` | `7B FA` | `80` | `80:FA7B` | `80:D55A` | Enemy ID $24 leads to the body wrapper. |
| `80:FA7C` | `8C C3 82` | encoded | `82:C38C` | `80:FA7B` | Long-call the body controller. |
| `80:F93D` | `80 FA` | `80` | `80:FA80` | `80:D55A` | Enemy ID $25 leads to the terminal wrapper. |
| `80:FA81` | `2D C7 82` | encoded | `82:C72D` | `80:FA80` | Long-call the terminal controller. |
| `82:BD69` | `6F BD` | `82` | `82:BD6F` | `82:BD66` | Initialize after the allocator found a zero first word. |
| `82:BD6B` | `13 BE` | `82` | `82:BE13` | `82:BD66` | Active head. |
| `82:BD6D` | `DE C1` | `82` | `82:C1DE` | `82:BD66` | Defeated head. |
| `82:BE9F` | `CB BF` | `82` | `82:BFCB` | `82:BE15` | Action zero for the nonzero event parameter. |
| `82:BEA5` | `A9 BE` | `82` | `82:BEA9` | `82:BE15` | Action six for parameter zero. |
| `82:BFD0` | `D6 BF` | `82` | `82:BFD6` | `82:BFCD` | Initialize horizontal motion. |
| `82:BEAE` | `B4 BE` | `82` | `82:BEB4` | `82:BEAB` | Initialize vertical motion. |
| `82:C391` | `97 C3` | `82` | `82:C397` | `82:C38E` | Body setup. |
| `82:C393` | `B7 C3` | `82` | `82:C3B7` | `82:C38E` | Active body. |
| `82:C395` | `02 C4` | `82` | `82:C402` | `82:C38E` | Body defeat path. |
| `82:C732` | `38 C7` | `82` | `82:C738` | `82:C72F` | Terminal setup. |
| `82:C734` | `64 C7` | `82` | `82:C764` | `82:C72F` | Active terminal. |
| `82:C736` | `02 C4` | `82` | `82:C402` | `82:C72F` | Terminal defeat shares the body defeat path. |
| `82:C42F` | `A7 C4` | `82` | `82:C4A7` | `82:C404` | Final fall at offset six. |
| `82:C1E3` | `E9 C1` | `82` | `82:C1E9` | `82:C1E0` | Defeat setup. |
| `82:C1E5` | `FF C1` | `82` | `82:C1FF` | `82:C1E0` | Run the owner delay. |
| `82:C1E7` | `23 C2` | `82` | `82:C223` | `82:C1E0` | Attempt camera restoration. |
| `82:BD70` | `7D 82 82` | encoded | `82:827D` | `82:BD6F` | Common enemy initialization. |
| `82:BD78` | `3A A2 84` | encoded | `84:A23A` | `82:BD77` | List effects matching ID $18. |
| `82:C2BC` | `21 83 82` | encoded | `82:8321` | `82:C2BB` | Six calls for the ordinary followers. |
| `82:C2E5` | `21 83 82` | encoded | `82:8321` | `82:C2E4` | One call for the terminal record. |
| `82:C35D` | `07 83 82` | encoded | `82:8307` | `82:C35C` | Optional controller allocation for ID $12. |
| `82:C228` | `D0 A1 84` | encoded | `84:A1D0` | `82:C227` | Count other enemies matching ID $25. |
| `82:C251` | `98 83 82` | encoded | `82:8398` | `82:C250` | Retire the head after camera restoration. |
| `82:C4E1` | `98 83 82` | encoded | `82:8398` | `82:C4E0` | Remove a defeated follower. |
| `82:BE0D` | `B6 C2` | `82` | `82:C2B6` | `82:BE0C` | Allocate and link followers. |
| `82:BE10` | `05 C3` | `82` | `82:C305` | `82:BE0F` | Seed the position history. |
| `82:BE47` | `7D C2` | `82` | `82:C27D` | `82:BE46` | Append during ordinary movement. |
| `82:C218` | `7D C2` | `82` | `82:C27D` | `82:C217` | Append during the defeat delay. |
| `82:BECA` | `5C C3` | `82` | `82:C35C` | `82:BEC9` | Create an optional ID $12 record. |
| `82:C3E8` | `B9 C6` | `82` | `82:C6B9` | `82:C3E7` | Ordinary follower history lookup. |
| `82:C792` | `B9 C6` | `82` | `82:C6B9` | `82:C791` | Terminal history lookup. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:CCA2` | `034CA2` | `82:BDCE` | 2 | 2 | 2 | 4 | Initial head X for event parameters 0 and 1. The zero path later takes the player X. |
| `86:CCA6` | `034CA6` | `82:BDD3` | 2 | 2 | 2 | 4 | Requested minimum camera X for the two rooms. |
| `86:CCAA` | `034CAA` | `82:BDD9` | 2 | 2 | 2 | 4 | Requested maximum camera X. |
| `86:CCAE` | `034CAE` | `82:BDDF` | 2 | 2 | 2 | 4 | Requested minimum camera Y. |
| `86:CCB2` | `034CB2` | `82:BDE5` | 2 | 2 | 2 | 4 | Requested maximum camera Y. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D267

Run one enemy pass before selecting the controller pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D267   8   8   LDX $1F15
80:D26A   8   8   BEQ $80:D271      ; Zero selects the ordinary sweep.
80:D26C   8   8   JSR $D51D         ; Otherwise use the high-bit enemy sweep.
80:D26F   8   8   BRA $80:D274      ; Rejoin before the camera and event passes.
```

### 80:D271

Continue through camera and small-effect scheduling.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; The full enemy sweep occurs before event $14.
80:D274   8   8   LDA #$80
80:D276   8   8   STA $1F1C         ; Set the temporary processing flag.
80:D279   8   8   LDX $1F19
80:D27C   8   8   BNE $80:D282      ; Skip the intermediate call for a nonzero selector.
80:D27E   8   8   JSL $819D5D       ; Call the intermediate service.
80:D282   8   8   STZ $1F1C         ; Clear the temporary flag.
80:D285   8   8   LDX $1F19
80:D288   8   8   BNE $80:D293      ; Skip the camera group when $1F19 is nonzero.
80:D28A   8   8   JSR $DDF1         ; Update the foreground camera.
80:D28D   8   8   JSR $D55D         ; Run the next scheduled service.
80:D290   8   8   JSR $DEF1         ; Finish the camera group.
80:D293   8   8   LDX $1F17
80:D296   8   8   BEQ $80:D29D      ; Zero selects the ordinary small-effect pass.
80:D298   8   8   JSR $D380         ; Use the restricted small-effect pass.
80:D29B   8   8   BRA $80:D2A0      ; Both paths reach $1F18 next.
```

### 80:D29D

Sample the independent controller selector.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; Call the ordinary small-effect pass.
80:D2A0   8   8   LDX $1F18         ; Read $1F18 after the prior passes.
80:D2A3   8   8   BEQ $80:D2AA      ; Zero selects the ordinary controller sweep.
80:D2A5   8   8   JSR $D3D2         ; A nonzero selector calls the high-bit sweep.
80:D2A8   8   8   BRA $80:D2AD      ; Skip the ordinary call.
```

### 80:D2AA

Schedule the ordinary type 2 sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:D2AA   8   8   JSR $D3B1         ; Controller records with positive active byte one can run here.
```

### 80:D3B1

Visit all sixteen type 2 records in address order.

```asm
; Source    M   X   Instruction       Interpretation
80:D3B1   8   8   REP #$20
80:D3B3  16   8   LDA #$1D08        ; First direct page is $1D08.
80:D3B6  16   8   TCD
80:D3B7  16   8   SEP #$30          ; Set A and indices to eight for the controller.
80:D3B9   8   8   LDA $00
80:D3BB   8   8   BEQ $80:D3C4      ; Only a zero active byte skips dispatch.
80:D3BD   8   8   LDA $0A
80:D3BF   8   8   ASL A             ; Double +$0A for the program-bank word table.
80:D3C0   8   8   TAX
80:D3C1   8   8   JSR ($F5B0,X)     ; The $14 byte selects the word at $80:F5D8.
80:D3C4   8   8   REP #$21
80:D3C6  16   8   TDC
80:D3C7  16   8   ADC #$0010        ; Step the direct page by $10.
80:D3CA  16   8   CMP #$1E08
80:D3CD  16   8   BCC $80:D3B6      ; Stop before $1E08.
80:D3CF  16   8   SEP #$30          ; Restore byte widths.
80:D3D1   8   8   RTS
```

### 80:D3D2

Visit only high-bit controller records on the restricted pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D3D2   8   8   REP #$20
80:D3D4  16   8   LDA #$1D08        ; Use the same pool base.
80:D3D7  16   8   TCD
80:D3D8  16   8   SEP #$30          ; Use byte A and indices.
80:D3DA   8   8   LDA $00
80:D3DC   8   8   BPL $80:D3E5      ; A new $14 record with active byte one waits on this pass.
80:D3DE   8   8   LDA $0A
80:D3E0   8   8   ASL A
80:D3E1   8   8   TAX
80:D3E2   8   8   JSR ($F5B0,X)     ; Negative active bytes use the identical word table.
80:D3E5   8   8   REP #$21
80:D3E7  16   8   TDC
80:D3E8  16   8   ADC #$0010        ; Use a $10-byte stride.
80:D3EB  16   8   CMP #$1E08
80:D3EE  16   8   BCC $80:D3D7      ; The same exclusive bound applies.
80:D3F0  16   8   SEP #$30          ; Restore byte widths.
80:D3F2   8   8   RTS
```

### 80:D546

Resolve the head and follower IDs on an ordinary enemy update.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Snapshot the previous X before movement.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Snapshot the previous Y.
80:D550  16   8   SEP #$20          ; The restricted call enters here, skipping both snapshots.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear status bit 7.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A             ; Double the byte ID for bank-$80 dispatch.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; IDs $23, $24 and $25 select consecutive words beginning at $80:F939.
```

### 80:DB87

Locate the two stage 1 records before camera scanning.

```asm
; Source    M   X   Instruction       Interpretation
80:DB87   8   8   PHB
80:DB88   8   8   PHD
80:DB89   8   8   PHP               ; Save the caller status before using both widths.
80:DB8A   8   8   REP #$20
80:DB8C  16   8   LDA #$0000
80:DB8F  16   8   TCD               ; Set the direct page to zero for the stream cursors.
80:DB90  16   8   SEP #$30
80:DB92   8   8   LDA #$85
80:DB94   8   8   PHA
80:DB95   8   8   PLB               ; Use bank $85 for the directory and record stream.
80:DB96   8   8   LDA $1F7A
80:DB99   8   8   ASL A             ; Double the stage byte to select a little-endian word.
80:DB9A   8   8   TAX
80:DB9B   8   8   REP #$20
80:DB9D  16   8   LDA $82C2,X       ; Stage one selects the word at $85:82C4, pointing to $85:85AA.
80:DBA0  16   8   STA $10           ; Initialize the seven-byte source stream cursor.
80:DBA2  16   8   LDA #$F800
80:DBA5  16   8   STA $14           ; Set the WRAM column table cursor to $F800.
80:DBA7  16   8   LDA #$FA02
80:DBAA  16   8   STA $18           ; Set the five-byte placement cursor to $FA02.
80:DBAC  16   8   STZ $00
80:DBAE  16   8   DEC $00           ; Make the previous column $FFFF before the first group.
```

### 80:DD3C

Admit an unclaimed record after the 32-pixel column and vertical strip tests.

```asm
; Source    M   X   Instruction       Interpretation
80:DD3C  16  16   LDA ($14)
80:DD3E  16  16   AND #$00FF        ; The low byte of the WRAM entry is the claim state.
80:DD41  16  16   BNE $80:DDAD      ; Skip an occupied record.
80:DD43  16  16   INY
80:DD44  16  16   INY
80:DD45  16  16   LDA ($14),Y       ; At Y = 3, fetch the short address of the seven-byte ROM entry.
80:DD47  16  16   STA $18           ; Cache the ROM pointer in direct page zero.
80:DD49  16  16   PHB
80:DD4A  16  16   SEP #$20
80:DD4C   8  16   LDA #$85
80:DD4E   8  16   PHA
80:DD4F   8  16   PLB               ; Select bank $85 to read the stage stream.
80:DD50   8  16   SEP #$20
80:DD52   8  16   LDA ($18)
80:DD54   8  16   AND #$F8          ; Mask the header for the match threshold. Both $14 records yield zero.
80:DD56   8  16   CMP $1FFE
80:DD59   8  16   BEQ $80:DD5D      ; A match equal to the threshold passes.
80:DD5B   8  16   BCS $80:DDAA      ; Only a larger value is rejected.
80:DD5D   8  16   REP #$20
80:DD5F  16  16   LDA ($18)
80:DD61  16  16   AND #$000F        ; The two headers select pool 2.
80:DD64  16  16   ASL A             ; Double the pool number for the bank-$82 dispatch.
80:DD65  16  16   TAX
80:DD66  16  16   JSL $8282AC       ; The allocator returns with byte A, word X and Z set on success.
```

### 80:DD6A

Claim and initialize the small controller slot.

```asm
; Source    M   X   Instruction       Interpretation
80:DD6A   8  16   BNE $80:DDAA      ; Failure leaves the WRAM placement available.
80:DD6C   8  16   SEP #$20
80:DD6E   8  16   PHB
80:DD6F   8  16   LDA #$7E
80:DD71   8  16   PHA
80:DD72   8  16   PLB               ; Select WRAM bank $7E for the claim write.
80:DD73   8  16   LDA #$01
80:DD75   8  16   STA ($14)         ; Set the record state to one.
80:DD77   8  16   PLB               ; Restore the stage bank.
80:DD78   8  16   LDY #$0001
80:DD7B   8  16   LDA ($18),Y
80:DD7D   8  16   INY
80:DD7E   8  16   STA $0008,X       ; Copy Y low byte.
80:DD81   8  16   LDA ($18),Y
80:DD83   8  16   INY
80:DD84   8  16   STA $0009,X       ; Copy Y high byte.
80:DD87   8  16   LDA ($18),Y
80:DD89   8  16   INY
80:DD8A   8  16   STA $000A,X       ; Store ID $14 from source byte three.
80:DD8D   8  16   LDA ($18),Y
80:DD8F   8  16   INY
80:DD90   8  16   STA $000B,X       ; Store the parameter from byte four.
80:DD93   8  16   LDA ($18),Y
80:DD95   8  16   INY
80:DD96   8  16   STA $0005,X       ; Copy X low byte.
80:DD99   8  16   LDA ($18),Y
80:DD9B   8  16   AND #$1F          ; Remove the three packed flags.
80:DD9D   8  16   STA $0006,X       ; Keep only the upper five coordinate bits.
80:DDA0   8  16   INC $0000,X       ; Increment the low byte of a vacant word. The first phase remains zero.
80:DDA3   8  16   REP #$20
80:DDA5  16  16   LDA $14
80:DDA7  16  16   STA $000C,X       ; Save the placement word address for a possible rearm.
```

### 80:F65A

Bridge ID $14 to its bank-$82 controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F65A   8   8   JSL $82FE49       ; Both sweeps call this stub. The long operand names $82:FE49.
80:F65E   8   8   RTS               ; Return to the selected sweep after the long-call return.
```

### 80:FA76

Call the actor created by the event.

```asm
; Source    M   X   Instruction       Interpretation
80:FA76   8   8   JSL $82BD64       ; Long-call the head. Enemy ID $23 belongs to a different directory from type 2 ID $14.
80:FA7A   8   8   RTS
```

### 80:FA7B

Call a body follower.

```asm
; Source    M   X   Instruction       Interpretation
80:FA7B   8   8   JSL $82C38C       ; Six records share this type $24 wrapper.
80:FA7F   8   8   RTS
```

### 80:FA80

Call the terminal follower.

```asm
; Source    M   X   Instruction       Interpretation
80:FA80   8   8   JSL $82C72D       ; One linked record uses this type $25 wrapper.
80:FA84   8   8   RTS
```

### 82:827D

Initialize shared enemy fields before the head specializes them.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01           ; Set active phase $02.
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28           ; Install the shared default response.
82:8285   8   8   LDA $0A
82:8287   8   8   DEC A
82:8288   8   8   ASL A             ; Use twice the decremented enemy ID. Type $23 indexes $44.
82:8289   8   8   TAX
82:828A   8   8   LDA $A5E4,X       ; Read $30 from $86:A628 under the normal data bank.
82:828D   8   8   STA $16           ; Set the assembly byte.
82:828F   8   8   LDA $A5E5,X       ; The following byte supplies runtime-resource index $2E.
82:8292   8   8   TAX
82:8293   8   8   LDA $7F8200,X
82:8297   8   8   STA $18           ; Copy the indexed resource byte.
82:8299   8   8   LDA $7F8300,X
82:829D   8   8   STA $11           ; Copy indexed flags.
82:829F   8   8   STZ $30           ; Clear contact suppression.
82:82A1   8   8   REP #$20
82:82A3  16   8   STZ $1A           ; Clear horizontal velocity.
82:82A5  16   8   STZ $1C           ; Clear vertical velocity.
82:82A7  16   8   STZ $1E           ; Clear the two increment bytes.
82:82A9  16   8   SEP #$20          ; Return to byte A.
82:82AB   8   8   RTL
```

### 82:82AC

Dispatch allocation by the low type nibble.

```asm
; Source    M   X   Instruction       Interpretation
82:82AC  16  16   REP #$30          ; Force both widths to sixteen.
82:82AE  16  16   JMP ($82B1,X)     ; Offset four selects the type 2 allocator through $82:82B5.
```

### 82:8307

Find a zero leading word in the small record pool.

```asm
; Source    M   X   Instruction       Interpretation
82:8307  16  16   REP #$30
82:8309  16  16   LDX #$1D08        ; The first controller starts at $1D08.
82:830C  16  16   LDA $0000,X
82:830F  16  16   BEQ $82:833B      ; A zero word reaches the shared success exit.
82:8311  16  16   TXA
82:8312  16  16   CLC
82:8313  16  16   ADC #$0010        ; Advance by 16 bytes.
82:8316  16  16   TAX
82:8317  16  16   CPX #$1E08
82:831A  16  16   BCC $82:830C      ; The exclusive end is $1E08, after sixteen records.
82:831C  16  16   SEP #$20
82:831E   8  16   LDA #$01          ; Return one with Z clear if no slot was free.
82:8320   8  16   RTL
```

### 82:8321

Search the fifteen ordinary enemy slots.

```asm
; Source    M   X   Instruction       Interpretation
82:8321   8   8   REP #$30          ; Force both widths to sixteen. The event calls with byte X. Follower setup enters with word X and preserves Y.
82:8323  16  16   LDX #$0E68        ; Begin at $0E68.
82:8326  16  16   LDA $0000,X
82:8329  16  16   BEQ $82:833B      ; An empty leading word ends the search.
82:832B  16  16   TXA
82:832C  16  16   CLC
82:832D  16  16   ADC #$0040        ; Add the $40-byte stride.
82:8330  16  16   TAX
82:8331  16  16   CPX #$1228
82:8334  16  16   BCC $82:8326      ; Search below $1228.
82:8336  16  16   SEP #$20
82:8338   8  16   LDA #$01          ; Exhaustion returns A = 1 and X = $1228. Neither the root nor the follower loop checks Z.
82:833A   8  16   RTL
```

### 82:833B

Return success for both allocation pools.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z. X remains a word pointing to the matching record.
82:833D   8  16   RTL
```

### 82:8398

Retire the current direct-page record.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20          ; Force word stores. Event retirement enters with byte A. Camera restoration enters with word A.
82:839A  16   8   STZ $00           ; Clear activity and phase.
82:839C  16   8   STZ $02           ; Clear the adjacent two state bytes.
82:839E  16   8   STZ $0E           ; Clear the final two bytes of a small record. No write dereferences +$0C.
82:83A0  16   8   SEP #$20          ; Return with byte A.
82:83A2   8   8   RTL
```

### 82:BD64

Choose initialization, movement or defeat.

```asm
; Source    M   X   Instruction       Interpretation
82:BD64   8   8   LDX $01           ; Read the enemy phase as a byte displacement.
82:BD66   8   8   JMP ($BD69,X)     ; Offsets $00, $02 and $04 select the three words at $82:BD69.
```

### 82:BD6F

Save bounds and distinguish the two stage 1 parameters.

```asm
; Source    M   X   Instruction       Interpretation
82:BD6F   8   8   JSL $82827D       ; Initialize common enemy fields while +$0A is still $23.
82:BD73   8   8   LDA #$18
82:BD75   8   8   STA $0A           ; Temporarily use $18 as the small-effect search key.
82:BD77   8   8   JSL $84A23A       ; Collect matching small-effect slot addresses in low WRAM.
82:BD7B   8   8   TYA
82:BD7C   8   8   BEQ $82:BD8B      ; No matches means no destructive write to this pool.
82:BD7E   8   8   REP #$30
82:BD80  16  16   LDX $0000         ; Take only the first address, even if the result list is longer.
82:BD83  16  16   STZ $0000,X       ; Clear its leading word.
82:BD86  16  16   STZ $0002,X       ; Clear the next word too.
82:BD89  16  16   SEP #$30
82:BD8B   8   8   LDA #$23          ; The no-match path arrives with byte registers from the list helper. The match path restores them at $82:BD89.
82:BD8D   8   8   STA $0A           ; Restore ID $23 after the effect lookup.
82:BD8F   8   8   LDA #$48
82:BD91   8   8   STA $27           ; Set 72 HP.
82:BD93   8   8   LDA #$04
82:BD95   8   8   STA $26           ; Set contact damage to four.
82:BD97   8   8   LDA #$04
82:BD99   8   8   STA $12           ; Set the local byte at +$12 to four.
82:BD9B   8   8   LDA #$06
82:BD9D   8   8   STA $28           ; Use response row six.
82:BD9F   8   8   STZ $33           ; Clear the history flag contribution.
82:BDA1   8   8   STZ $39           ; Clear the terrain-suppression flag.
82:BDA3   8   8   STZ $3C           ; Clear the shared hit indicator.
82:BDA5   8   8   STZ $3E           ; Reset +$3E.
82:BDA7   8   8   REP #$20
82:BDA9  16   8   STZ $34           ; Reset the history cursor as a word.
82:BDAB  16   8   LDA $1E5E
82:BDAE  16   8   STA $7FD700       ; Back up requested minimum camera X.
82:BDB2  16   8   LDA $1E60
82:BDB5  16   8   STA $7FD702       ; Back up requested maximum camera X origin.
82:BDB9  16   8   LDA $1E68
82:BDBC  16   8   STA $7FD704       ; Back up requested minimum Y.
82:BDC0  16   8   LDA $1E6E
82:BDC3  16   8   STA $7FD706       ; Back up requested maximum Y origin.
82:BDC7  16   8   LDA $0B
82:BDC9  16   8   AND #$00FF        ; Discard adjacent +$0C and retain the parameter.
82:BDCC  16   8   ASL A             ; Twice the parameter becomes the X index. There is no local bounds check.
82:BDCD  16   8   TAX
82:BDCE  16   8   LDA $CCA2,X       ; Read initial X from $86:CCA2. Entries are 6688 and 6176.
82:BDD1  16   8   STA $05           ; Install table X before the zero-parameter override.
82:BDD3  16   8   LDA $CCA6,X
82:BDD6  16   8   STA $1E5E         ; Request minimum X of 6144 or 5600.
82:BDD9  16   8   LDA $CCAA,X
82:BDDC  16   8   STA $1E60         ; Request maximum X origin of 6400 or 5872.
82:BDDF  16   8   LDA $CCAE,X
82:BDE2  16   8   STA $1E68         ; Request minimum Y of 256 or 800.
82:BDE5  16   8   LDA $CCB2,X
82:BDE8  16   8   STA $1E6E         ; Request maximum Y origin of 536 or 1048.
82:BDEB  16   8   LDA #$CC30
82:BDEE  16   8   STA $20           ; Install collision descriptor $CC30.
82:BDF0  16   8   LDA $0B
82:BDF2  16   8   AND #$00FF
82:BDF5  16   8   BNE $82:BE0A      ; Nonzero keeps the table X, the event-provided Y and the cleared action.
82:BDF7  16   8   LDA #$0006
82:BDFA  16   8   STA $02           ; Zero parameter writes action $06 and clears its high byte.
82:BDFC  16   8   STZ $03           ; A word zero clears +$03 and +$04, including the X fraction.
82:BDFE  16   8   LDA $0BAD
82:BE01  16   8   STA $05           ; Override the nominal X with current player integer X.
82:BE03  16   8   LDA #$02E0
82:BE06  16   8   STA $08           ; Set integer Y to $02E0, or 736.
82:BE08  16   8   INC $39           ; Word INC also spans +$3A. The follower allocator subsequently replaces the pointer there.
82:BE0A  16   8   SEP #$20
82:BE0C   8   8   JSR $C2B6         ; Create six segments and the terminal follower.
82:BE0F   8   8   JSR $C305         ; Seed the history after writing the starting coordinates.
82:BE12   8   8   RTL
```

### 82:BE13

Run the current action before testing terrain.

```asm
; Source    M   X   Instruction       Interpretation
82:BE13   8   8   LDX $02
82:BE15   8   8   JSR ($BE9F,X)     ; Action $00 or $06 is selected by the two initialization paths.
82:BE18   8   8   LDA $39
82:BE1A   8   8   BNE $82:BE46      ; A set +$39 skips the floor probe.
82:BE1C   8   8   JSL $8491BE       ; Refresh terrain contacts.
82:BE20   8   8   LDA $2B
82:BE22   8   8   BIT #$04
82:BE24   8   8   BEQ $82:BE46      ; No floor bit means no vertical reversal here.
82:BE26   8   8   LDA $0B
82:BE28   8   8   BNE $82:BE30      ; A nonzero parameter goes directly to reversal on support.
82:BE2A   8   8   LDA $27
82:BE2C   8   8   CMP #$24
82:BE2E   8   8   BCS $82:BE3E      ; Parameter zero at 36 HP or above takes a different action.
82:BE30   8   8   REP #$20
82:BE32  16   8   LDA $1C
82:BE34  16   8   EOR #$FFFF
82:BE37  16   8   INC A
82:BE38  16   8   STA $1C           ; Store the two's complement of vertical speed.
82:BE3A  16   8   SEP #$20
82:BE3C   8   8   BRA $82:BE46      ; Rejoin before recording movement.
```

### 82:BE3E

Publish movement and propagate a hit to the terminal record.

```asm
; Source    M   X   Instruction       Interpretation
82:BE3E   8   8   INC $39           ; Mark the terrain bypass.
82:BE40   8   8   LDA #$06
82:BE42   8   8   STA $02           ; Select action $06.
82:BE44   8   8   STZ $03           ; Clear its substate.
82:BE46   8   8   JSR $C27D         ; Record changed coordinates before the next velocity test.
82:BE49   8   8   LDA $2E
82:BE4B   8   8   CMP #$0E
82:BE4D   8   8   BNE $82:BE5B      ; Only material $0E takes the next velocity reversal.
82:BE4F   8   8   REP #$20
82:BE51  16   8   LDA $1C
82:BE53  16   8   EOR #$FFFF
82:BE56  16   8   INC A
82:BE57  16   8   STA $1C           ; Negate the vertical word.
82:BE59  16   8   SEP #$20
82:BE5B   8   8   LDA $7F832E
82:BE5F   8   8   STA $11           ; Restore the current flag template.
82:BE61   8   8   JSL $849B43       ; Run the shared weapon scan.
82:BE65   8   8   BEQ $82:BE87      ; No result skips the linked hit writes.
82:BE67   8   8   INC $3C           ; Increment the head marker.
82:BE69   8   8   REP #$10
82:BE6B   8  16   LDX $3A           ; Read the terminal slot pointer.
82:BE6D   8  16   STA $003C,X       ; Copy the hit result to the terminal byte.
82:BE70   8  16   LDA $27
82:BE72   8  16   STA $0027,X       ; Mirror the HP byte into the terminal record.
82:BE75   8  16   SEP #$10
82:BE77   8   8   LDA $27
82:BE79   8   8   AND #$7F
82:BE7B   8   8   BNE $82:BE87      ; Nonzero low-seven-bit HP keeps the actor active.
82:BE7D   8   8   LDA #$04
82:BE7F   8   8   STA $01           ; Select defeat on zero.
82:BE81   8   8   STZ $02           ; Reset the action.
82:BE83   8   8   STZ $03           ; Reset the substate.
82:BE85   8   8   BRA $82:BE93      ; Skip body contact on this lethal branch.
```

### 82:BE87

Complete a surviving actor update.

```asm
; Source    M   X   Instruction       Interpretation
82:BE87   8   8   LDA $3C
82:BE89   8   8   BEQ $82:BE8F      ; A clear marker skips the flag change.
82:BE8B   8   8   LDA #$0E
82:BE8D   8   8   TRB $11           ; Clear bits 1 through 3 on a marked update.
82:BE8F   8   8   JSL $849B03       ; Test player body contact.
82:BE93   8   8   LDA $11
82:BE95   8   8   AND #$3F
82:BE97   8   8   ORA $33
82:BE99   8   8   STA $11           ; Keep the low six flag bits and merge the local mask.
82:BE9B   8   8   JML $8280B4       ; Tail-call the shared actor update.
```

### 82:BEA9

Dispatch the zero placement's initial vertical action.

```asm
; Source    M   X   Instruction       Interpretation
82:BEA9   8   8   LDX $03
82:BEAB   8   8   JMP ($BEAE,X)     ; Offset zero selects the vertical velocity setup.
```

### 82:BEB4

Initialize downward movement for parameter zero.

```asm
; Source    M   X   Instruction       Interpretation
82:BEB4   8   8   LDA #$02
82:BEB6   8   8   STA $03           ; Advance to substate two.
82:BEB8   8   8   REP #$20
82:BEBA  16   8   STZ $1A           ; Clear horizontal speed.
82:BEBC  16   8   LDA #$FE80
82:BEBF  16   8   STA $1C           ; Set upward-positive vertical speed to -$0180.
82:BEC1  16   8   LDA #$0010
82:BEC4  16   8   STA $0000         ; Stage a positive 16-pixel Y displacement.
82:BEC7  16   8   SEP #$20
82:BEC9   8   8   JSR $C35C         ; Try to create another type 2 event at this displacement.
82:BECC   8   8   LDA #$06
82:BECE   8   8   JSL $848F07       ; Select script six.
82:BED2   8   8   RTS
```

### 82:BFCB

Dispatch the nonzero placement's initial horizontal action.

```asm
; Source    M   X   Instruction       Interpretation
82:BFCB   8   8   LDX $03
82:BFCD   8   8   JMP ($BFD0,X)     ; Offset zero selects the horizontal velocity setup.
```

### 82:BFD6

Initialize leftward movement for parameter one.

```asm
; Source    M   X   Instruction       Interpretation
82:BFD6   8   8   LDA #$02
82:BFD8   8   8   STA $03           ; Advance to substate two.
82:BFDA   8   8   REP #$20
82:BFDC  16   8   LDA #$FE80
82:BFDF  16   8   STA $1A           ; Set horizontal speed to -$0180 in 8.8 units.
82:BFE1  16   8   STZ $1C           ; Clear vertical speed.
82:BFE3  16   8   SEP #$20
82:BFE5   8   8   LDA #$00
82:BFE7   8   8   JSL $848F07       ; Select script zero.
82:BFEB   8   8   RTS
```

### 82:C1DE

Dispatch the owner defeat steps.

```asm
; Source    M   X   Instruction       Interpretation
82:C1DE   8   8   LDX $02
82:C1E0   8   8   JMP ($C1E3,X)     ; Offsets zero, two and four select setup, delay and the final ownership test.
```

### 82:C1E9

Arm a 120-update death delay.

```asm
; Source    M   X   Instruction       Interpretation
82:C1E9   8   8   LDA #$02
82:C1EB   8   8   STA $02           ; Set the next step to two.
82:C1ED   8   8   JSR $C32A         ; Call the local small-effect producer.
82:C1F0   8   8   JSL $84A4AB       ; Call the common effect producer.
82:C1F4   8   8   STZ $29           ; Clear horizontal probe offset.
82:C1F6   8   8   LDA #$F0
82:C1F8   8   8   STA $2A           ; Use a vertical probe offset of minus sixteen.
82:C1FA   8   8   LDA #$78
82:C1FC   8   8   STA $36           ; Load 120 into the countdown.
82:C1FE   8   8   RTL
```

### 82:C1FF

Keep writing movement history during the delay.

```asm
; Source    M   X   Instruction       Interpretation
82:C1FF   8   8   JSL $8490A0       ; Sample terrain.
82:C203   8   8   CMP #$0E
82:C205   8   8   BNE $82:C213      ; Only material $0E reverses vertical speed.
82:C207   8   8   REP #$20
82:C209  16   8   LDA $1C
82:C20B  16   8   EOR #$FFFF
82:C20E  16   8   INC A
82:C20F  16   8   STA $1C           ; Store the negated word.
82:C211  16   8   SEP #$20
82:C213   8   8   JSL $82820A       ; Apply movement.
82:C217   8   8   JSR $C27D         ; Refresh the changed-position history.
82:C21A   8   8   DEC $36           ; Decrement the timer.
82:C21C   8   8   BNE $82:C222      ; Wait until the timer expires.
82:C21E   8   8   LDA #$04
82:C220   8   8   STA $02           ; Choose step four for a subsequent update.
82:C222   8   8   RTL
```

### 82:C223

Restore the old camera requests only after no other terminal piece remains.

```asm
; Source    M   X   Instruction       Interpretation
82:C223   8   8   LDA #$25
82:C225   8   8   STA $0A           ; Temporarily change the head ID to $25.
82:C227   8   8   JSL $84A1D0       ; Search the ordinary enemy pool for that ID.
82:C22B   8   8   LDA #$23
82:C22D   8   8   STA $0A           ; Restore the real ID before checking the result.
82:C22F   8   8   TYA
82:C230   8   8   BNE $82:C254      ; Any nonzero list length leaves the owner active and the bounds installed.
82:C232   8   8   REP #$20
82:C234  16   8   LDA $7FD700
82:C238  16   8   STA $1E5E         ; Restore requested minimum X.
82:C23B  16   8   LDA $7FD702
82:C23F  16   8   STA $1E60         ; Restore requested maximum X origin.
82:C242  16   8   LDA $7FD704
82:C246  16   8   STA $1E68         ; Restore requested minimum Y.
82:C249  16   8   LDA $7FD706
82:C24D  16   8   STA $1E6E         ; Restore requested maximum Y origin.
82:C250  16   8   JSL $828398       ; Clear the owner only after all restores. The helper narrows A.
```

### 82:C254

Return after waiting or retirement.

```asm
; Source    M   X   Instruction       Interpretation
82:C254   8   8   RTL               ; The wait branch arrives in byte mode. The retirement helper also restores byte A.
```

### 82:C27D

Append a history sample only on integer motion.

```asm
; Source    M   X   Instruction       Interpretation
82:C27D   8   8   REP #$30
82:C27F  16  16   LDA $05
82:C281  16  16   CMP $22
82:C283  16  16   BNE $82:C28B      ; An X change is sufficient to append.
82:C285  16  16   LDA $08
82:C287  16  16   CMP $24
82:C289  16  16   BEQ $82:C2B3      ; If both integer coordinates match their snapshots, keep the cursor.
82:C28B  16  16   LDX $34           ; Read the next byte offset.
82:C28D  16  16   LDA $05
82:C28F  16  16   STA $7FD200,X     ; Store integer X.
82:C293  16  16   LDA $08
82:C295  16  16   STA $7FD202,X     ; Store integer Y.
82:C299  16  16   SEP #$20
82:C29B   8  16   LDA $0F
82:C29D   8  16   AND #$7F
82:C29F   8  16   ORA $33
82:C2A1   8  16   STA $7FD204,X     ; Store the low seven marker bits ORed with the local mask.
82:C2A5   8  16   REP #$20
82:C2A7  16  16   TXA
82:C2A8  16  16   INC A             ; Five increments advance one sample.
82:C2A9  16  16   INC A
82:C2AA  16  16   INC A
82:C2AB  16  16   INC A
82:C2AC  16  16   INC A
82:C2AD  16  16   AND #$03FF        ; Mask the next byte address modulo 1024. The separate coordinate stores do not wrap individually.
82:C2B0  16  16   TAX
82:C2B1  16  16   STX $34           ; Publish the next write offset.
82:C2B3  16  16   SEP #$30          ; Restore byte A and indices.
82:C2B5   8   8   RTS
```

### 82:C2B6

Allocate six linked records and one terminal record.

```asm
; Source    M   X   Instruction       Interpretation
82:C2B6   8   8   REP #$10          ; Widen the loop index. The allocator preserves Y.
82:C2B8   8  16   LDY #$0000
82:C2BB   8  16   JSL $828321       ; Find an ordinary enemy record. This call enters with word X and Y. The allocator preserves Y.
82:C2BF   8  16   INC $0000,X       ; Claim immediately, without testing allocation failure.
82:C2C2   8  16   LDA #$24
82:C2C4   8  16   STA $000A,X       ; Set ID $24.
82:C2C7   8  16   TYA
82:C2C8   8  16   ASL A
82:C2C9   8  16   STA $000B,X       ; Write even subtype offsets $00 through $0A.
82:C2CC   8  16   REP #$20
82:C2CE  16  16   TDC
82:C2CF  16  16   STA $000C,X       ; Store the head direct page as an owner pointer.
82:C2D2  16  16   LDA $05
82:C2D4  16  16   STA $0005,X       ; Copy integer X.
82:C2D7  16  16   LDA $08
82:C2D9  16  16   STA $0008,X       ; Copy integer Y.
82:C2DC  16  16   SEP #$20
82:C2DE   8  16   INY
82:C2DF   8  16   CPY #$0006
82:C2E2   8  16   BNE $82:C2BB      ; Repeat until Y reaches six.
82:C2E4   8  16   JSL $828321       ; Make the seventh allocation.
82:C2E8   8  16   INC $0000,X       ; Again no failure branch intervenes.
82:C2EB   8  16   LDA #$25
82:C2ED   8  16   STA $000A,X       ; Install ID $25.
82:C2F0   8  16   STX $3A           ; Save the word address of the terminal record in the head.
82:C2F2   8  16   REP #$20
82:C2F4  16  16   TDC
82:C2F5  16  16   STA $000C,X       ; Write its owner pointer back to the head.
82:C2F8  16  16   LDA $05
82:C2FA  16  16   STA $0005,X       ; Copy integer X.
82:C2FD  16  16   LDA $08
82:C2FF  16  16   STA $0008,X       ; Copy integer Y.
82:C302  16  16   SEP #$30          ; Restore byte widths before returning.
82:C304   8   8   RTS
```

### 82:C305

Initialize five-byte history records backwards.

```asm
; Source    M   X   Instruction       Interpretation
82:C305   8   8   REP #$30
82:C307  16  16   PEA $867F         ; Push $86 followed by $7F for two separate PLB instructions.
82:C30A  16  16   PLB               ; Select bank $7F for the absolute indexed stores.
82:C30B  16  16   LDX #$0400        ; Start at byte offset $0400.
82:C30E  16  16   LDA $05
82:C310  16  16   STA $D200,X       ; Write the initial X word.
82:C313  16  16   LDA $08
82:C315  16  16   STA $D202,X       ; Write the initial Y word.
82:C318  16  16   SEP #$20
82:C31A   8  16   STZ $D204,X       ; Clear the fifth byte.
82:C31D   8  16   REP #$20
82:C31F  16  16   DEX               ; Five decrements step backwards by one record.
82:C320  16  16   DEX
82:C321  16  16   DEX
82:C322  16  16   DEX
82:C323  16  16   DEX
82:C324  16  16   BPL $82:C30E      ; Offsets 1024, 1019 down through 4 produce 205 records. The first four bytes at $7F:D200 remain untouched.
82:C326  16  16   PLB               ; Pop the constant $86 as DBR. The prior DBR was not saved.
82:C327  16  16   SEP #$30          ; Return in byte mode.
82:C329   8   8   RTS
```

### 82:C35C

Create a secondary type 2 event without a stage placement.

```asm
; Source    M   X   Instruction       Interpretation
82:C35C   8   8   JSL $828307       ; Use the same sixteen-record pool.
82:C360   8   8   BNE $82:C37B      ; A full pool skips all creation writes.
82:C362   8   8   INC $0000,X       ; Claim the record.
82:C365   8   8   LDA #$12
82:C367   8   8   STA $000A,X       ; Set controller ID $12. This path does not write a subtype.
82:C36A   8   8   REP #$21
82:C36C  16   8   LDA $08
82:C36E  16   8   ADC $0000         ; Add the staged signed offset to head Y.
82:C371  16   8   STA $0008,X       ; Write integer Y.
82:C374  16   8   LDA $05
82:C376  16   8   STA $0005,X       ; Copy head integer X.
82:C379  16   8   SEP #$20
82:C37B   8   8   SEP #$10          ; Restore byte indices on both exits.
82:C37D   8   8   RTS
```

### 82:C38C

Dispatch a type $24 follower.

```asm
; Source    M   X   Instruction       Interpretation
82:C38C   8   8   LDX $01
82:C38E   8   8   JMP ($C391,X)     ; Three word entries select setup, active motion and the shared follower defeat routine.
```

### 82:C397

Initialize a normal follower.

```asm
; Source    M   X   Instruction       Interpretation
82:C397   8   8   LDA #$02
82:C399   8   8   STA $01           ; Select phase two.
82:C39B   8   8   LDA #$04
82:C39D   8   8   STA $12           ; Set the local field at +$12 to four.
82:C39F   8   8   LDA #$18
82:C3A1   8   8   STA $27           ; Initialize HP to 24.
82:C3A3   8   8   STA $2F           ; Copy that value to +$2F.
82:C3A5   8   8   LDA $7F822E
82:C3A9   8   8   STA $18           ; Install the matching runtime resource byte.
82:C3AB   8   8   STZ $28           ; Use response row zero.
82:C3AD   8   8   LDA #$30
82:C3AF   8   8   STA $16           ; Use assembly $30.
82:C3B1   8   8   LDA #$06
82:C3B3   8   8   JML $848F07       ; Select script six and return through the script helper.
```

### 82:C3B7

Read the head HP through a word owner index.

```asm
; Source    M   X   Instruction       Interpretation
82:C3B7   8   8   STZ $2C           ; Clear the local per-update marker.
82:C3B9   8   8   LDA $7F832E
82:C3BD   8   8   STA $11           ; Restore the common flag template.
82:C3BF   8   8   REP #$10
82:C3C1   8  16   LDX $0C           ; Read the saved parent slot address.
82:C3C3   8  16   LDA $0027,X
82:C3C6   8  16   AND #$7F
82:C3C8   8  16   BNE $82:C3CF      ; A surviving owner reaches ordinary follower processing.
82:C3CA   8  16   LDA #$04
82:C3CC   8  16   STA $01           ; Otherwise select phase four. This branch returns with word indices.
82:C3CE   8  16   RTL
```

### 82:C3CF

Probe the previous follower position, then sample history.

```asm
; Source    M   X   Instruction       Interpretation
82:C3CF   8  16   LDA $003C,X
82:C3D2   8  16   BEQ $82:C3D4      ; The taken and untaken paths both reach the next instruction.
82:C3D4   8  16   LDX #$CCCC
82:C3D7   8  16   STX $20           ; Set the initial collision descriptor.
82:C3D9   8  16   LDX #$0BA8
82:C3DC   8  16   JSL $849C0E       ; Probe against the player before moving to the delayed sample.
82:C3E0   8  16   SEP #$10
82:C3E2   8   8   BCC $82:C3E7      ; Skip the local contact call on a miss.
82:C3E4   8   8   JSR $C533         ; Handle the previous position overlap.
82:C3E7   8   8   JSR $C6B9         ; Read the head history for this subtype.
82:C3EA   8   8   LDA $2C
82:C3EC   8   8   BEQ $82:C3F2      ; A clear local flag skips the secondary position helper.
82:C3EE   8   8   JSL $82C70E       ; Process the local contact displacement.
82:C3F2   8   8   LDA #$C2
82:C3F4   8   8   STA $20           ; The two byte stores set descriptor $CCC2.
82:C3F6   8   8   LDA #$CC
82:C3F8   8   8   STA $21
82:C3FA   8   8   JSL $849B43       ; Test weapons against the updated follower.
82:C3FE   8   8   JML $8280B4       ; Return through the shared update.
```

### 82:C402

Run the shared follower defeat dispatch.

```asm
; Source    M   X   Instruction       Interpretation
82:C402   8   8   LDX $02
82:C404   8   8   JSR ($C429,X)     ; Both follower types choose a subroutine by +$02.
82:C407   8   8   LDA $0B9C
82:C40A   8   8   LSR A
82:C40B   8   8   BCC $82:C415      ; Even clock values take the secondary counter path.
82:C40D   8   8   LDA $00
82:C40F   8   8   BEQ $82:C415      ; So does an inactive record.
82:C411   8   8   JML $8280B4       ; Otherwise use the shared presentation exit.
```

### 82:C4A7

Retire a falling follower on floor contact or below the vertical threshold.

```asm
; Source    M   X   Instruction       Interpretation
82:C4A7   8   8   JSL $828174       ; Integrate the falling motion.
82:C4AB   8   8   REP #$20
82:C4AD  16   8   LDA #$FE00
82:C4B0  16   8   CMP $1C
82:C4B2  16   8   BMI $82:C4B6      ; Use the sign of the word comparison to skip the velocity replacement.
82:C4B4  16   8   STA $1C           ; Otherwise store $FE00.
82:C4B6  16   8   LDA $1E5C
82:C4B9  16   8   CLC
82:C4BA  16   8   ADC #$0140
82:C4BD  16   8   CMP $08
82:C4BF  16   8   SEP #$20
82:C4C1   8   8   BCC $82:C4CD      ; Skip the floor probe when integer Y exceeds $1E5C plus 320.
82:C4C3   8   8   JSL $8491BE       ; Refresh contact flags.
82:C4C7   8   8   LDA $2B
82:C4C9   8   8   BIT #$04
82:C4CB   8   8   BEQ $82:C4E4      ; Return without retirement if bit 2 is clear.
82:C4CD   8   8   JSL $84A4AB       ; Place the common effect.
82:C4D1   8   8   LDA #$3C
82:C4D3   8   8   JSL $84A333       ; Request the secondary impact effect.
82:C4D7   8   8   LDA $0A
82:C4D9   8   8   CMP #$25
82:C4DB   8   8   BNE $82:C4E0      ; Only the terminal type runs the next local routine.
82:C4DD   8   8   JSR $C4E5         ; Run the final type $25 effect path.
82:C4E0   8   8   JSL $828398       ; Clear the follower slot so it no longer counts in the owner search.
82:C4E4   8   8   RTS
```

### 82:C6B9

Read the delayed five-byte sample for either follower kind.

```asm
; Source    M   X   Instruction       Interpretation
82:C6B9   8   8   REP #$30
82:C6BB  16  16   LDA $0B
82:C6BD  16  16   AND #$00FF        ; Mask the subtype to a byte before using it as an even offset.
82:C6C0  16  16   TAY
82:C6C1  16  16   LDX $0C
82:C6C3  16  16   LDA $0034,X       ; Read the next head write position through the owner pointer.
82:C6C6  16  16   SEC
82:C6C7  16  16   SBC $CCF0,Y       ; Subtract one of 80, 160, 240, 320, 400, 480 and 560 bytes from $86:CCF0.
82:C6CA  16  16   AND #$03FF        ; Wrap the starting address modulo 1024.
82:C6CD  16  16   TAX
82:C6CE  16  16   LDA $7FD200,X
82:C6D2  16  16   STA $05           ; Copy the sampled integer X.
82:C6D4  16  16   LDA $7FD202,X
82:C6D8  16  16   STA $08           ; Copy the sampled integer Y.
82:C6DA  16  16   SEP #$20
82:C6DC   8  16   LDA $7FD204,X
82:C6E0   8  16   AND #$40
82:C6E2   8  16   STA $0000         ; Save bit 6 of the sample flag byte.
82:C6E5   8  16   LDA $11
82:C6E7   8  16   AND #$3F
82:C6E9   8  16   ORA $0000
82:C6EC   8  16   STA $11           ; Replace the upper bits of the follower flags with that bit.
82:C6EE   8  16   LDY #$0012
82:C6F1   8  16   LDA $0B
82:C6F3   8  16   CMP #$0C
82:C6F5   8  16   BEQ $82:C6FA      ; Subtype $0C keeps the terminal script base $12.
82:C6F7   8  16   LDY #$0009
82:C6FA   8  16   STY $0000         ; Save the chosen base. Normal followers use nine and the terminal piece uses $12.
82:C6FD   8  16   LDA $7FD204,X
82:C701   8  16   AND #$3F
82:C703   8  16   CLC
82:C704   8  16   ADC $0000         ; Add the low six history bits.
82:C707   8  16   JSL $848F07       ; Apply the computed script.
82:C70B   8  16   SEP #$10          ; Restore byte indices.
82:C70D   8   8   RTS
```

### 82:C72D

Dispatch the type $25 end piece.

```asm
; Source    M   X   Instruction       Interpretation
82:C72D   8   8   LDX $01
82:C72F   8   8   JMP ($C732,X)     ; Phase four selects the same follower defeat handler as type $24.
```

### 82:C738

Install the terminal history index.

```asm
; Source    M   X   Instruction       Interpretation
82:C738   8   8   LDA #$02
82:C73A   8   8   STA $01           ; Select active phase two.
82:C73C   8   8   LDA #$04
82:C73E   8   8   STA $12           ; Set +$12 to four.
82:C740   8   8   LDA #$48
82:C742   8   8   STA $27           ; Initialize 72 HP.
82:C744   8   8   LDA #$04
82:C746   8   8   STA $26           ; Use contact amount four.
82:C748   8   8   LDA #$06
82:C74A   8   8   STA $28           ; Use response row six.
82:C74C   8   8   LDA #$0C
82:C74E   8   8   STA $0B           ; Set the terminal subtype offset to $0C.
82:C750   8   8   STA $2F           ; Mirror $0C in +$2F.
82:C752   8   8   STZ $3C           ; Clear the local hit indicator.
82:C754   8   8   LDA $7F822E
82:C758   8   8   STA $18           ; Install the shared resource byte.
82:C75A   8   8   LDA #$30
82:C75C   8   8   STA $16           ; Use assembly $30.
82:C75E   8   8   LDA #$0C
82:C760   8   8   JML $848F07       ; Select script $0C.
```

### 82:C764

Select terminal defeat when the owner has depleted HP.

```asm
; Source    M   X   Instruction       Interpretation
82:C764   8   8   LDA $7F832E
82:C768   8   8   STA $11           ; Restore the flag template.
82:C76A   8   8   REP #$10
82:C76C   8  16   LDX $0C           ; Read the owner pointer as a word.
82:C76E   8  16   LDA $0027,X
82:C771   8  16   AND #$7F
82:C773   8  16   BNE $82:C77E      ; Nonzero low-seven-bit HP takes normal processing.
82:C775   8  16   LDA #$04
82:C777   8  16   STA $01           ; Choose phase four.
82:C779   8  16   STZ $02           ; Clear action.
82:C77B   8  16   STZ $03           ; Clear substate. This exit also leaves word indices.
82:C77D   8  16   RTL
```

### 82:C77E

Keep terminal motion aligned with the head.

```asm
; Source    M   X   Instruction       Interpretation
82:C77E   8  16   LDA $003C,X
82:C781   8  16   BEQ $82:C78A      ; If the owner indicator is clear, leave the flags alone.
82:C783   8  16   STZ $003C,X       ; Consume the owner hit indicator.
82:C786   8  16   LDA #$0E
82:C788   8  16   TRB $11           ; Clear flag bits 1 through 3.
82:C78A   8  16   SEP #$10
82:C78C   8   8   LDX $02
82:C78E   8   8   JSR ($C7CA,X)     ; Call the terminal action by even byte offset.
82:C791   8   8   JSR $C6B9         ; Read the most delayed history entry.
82:C794   8   8   REP #$21
82:C796  16   8   LDA $0F
82:C798  16   8   AND #$000F
82:C79B  16   8   ADC #$CD09
82:C79E  16   8   STA $20           ; Install a descriptor at $CD09 plus the low marker nibble.
82:C7A0  16   8   SEP #$20
82:C7A2   8   8   JSL $849B43       ; Run the weapon scan.
82:C7A6   8   8   BEQ $82:C7C2      ; A miss goes straight to body processing.
82:C7A8   8   8   LDA $27
82:C7AA   8   8   AND #$7F
82:C7AC   8   8   BNE $82:C7B4      ; A nonlethal result propagates HP to the head.
82:C7AE   8   8   LDA #$02
82:C7B0   8   8   STA $02           ; A lethal result selects terminal action two.
82:C7B2   8   8   BRA $82:C7C2      ; Defer owner synchronization to the terminal action.
```

### 82:C7B4

Propagate a nonlethal terminal hit back to the owner.

```asm
; Source    M   X   Instruction       Interpretation
82:C7B4   8   8   REP #$10
82:C7B6   8  16   LDX $0C           ; Load the head address.
82:C7B8   8  16   LDA $27
82:C7BA   8  16   STA $0027,X       ; Copy the HP byte to the head.
82:C7BD   8  16   STA $003C,X       ; Copy that same byte to the head indicator.
82:C7C0   8  16   SEP #$10
82:C7C2   8   8   JSL $849B03       ; Test body contact.
82:C7C6   8   8   JML $8280B4       ; Return through the shared actor update.
```

### 82:FE49

First eligible update clears enemy records and returns.

```asm
; Source    M   X   Instruction       Interpretation
82:FE49   8   8   LDX $01           ; The phase is the high byte of the originally vacant word.
82:FE4B   8   8   BNE $82:FE53      ; Any nonzero phase selects the creation branch.
82:FE4D   8   8   INC $01           ; Advance the controller itself before touching another pool.
82:FE4F   8   8   JML $84A187       ; Tail-call the enemy clearing routine. It returns to $80:F65E, so creation must wait.
```

### 82:FE53

Reserve an ordinary enemy on the second eligible update.

```asm
; Source    M   X   Instruction       Interpretation
82:FE53   8   8   JSL $828321       ; Any nonzero phase calls the ordinary enemy allocator. It returns byte A and word X.
```

### 82:FE57

Use the returned word index and retire the event slot.

```asm
; Source    M   X   Instruction       Interpretation
82:FE57   8  16   INC $0000,X       ; No BNE checks the result. This increment is byte-wide at the returned X.
82:FE5A   8  16   LDA #$23
82:FE5C   8  16   STA $000A,X       ; Install enemy ID $23.
82:FE5F   8  16   LDA $0B           ; Read the original event parameter, not the placement coordinates.
82:FE61   8  16   STA $000B,X       ; Pass it unchanged to the enemy record.
82:FE64   8  16   BEQ $82:FE6E      ; The preceding LDA set Z. Parameter zero leaves enemy Y untouched until initialization.
82:FE66   8  16   REP #$20
82:FE68  16  16   LDA #$04A0
82:FE6B  16  16   STA $0008,X       ; For any nonzero parameter set integer Y to $04A0, or 1184.
82:FE6E  16  16   SEP #$30          ; The zero path enters with byte A, the other with word A. SEP restores byte A and byte indices for both.
82:FE70   8   8   JML $828398       ; Tail-call retirement without clearing the underlying placement claim.
```

### 84:A187

Clear selected words of every ordinary enemy slot.

```asm
; Source    M   X   Instruction       Interpretation
84:A187   8   8   REP #$30          ; A and X are words. Each STZ below clears two bytes.
84:A189  16  16   LDX #$0E68        ; Start at the first enemy slot.
84:A18C  16  16   STZ $0000,X       ; Clear active and phase.
84:A18F  16  16   STZ $0002,X       ; Clear action and substate.
84:A192  16  16   STZ $0027,X       ; Clear HP and the adjacent response byte.
84:A195  16  16   STZ $000E,X       ; Clear status and the adjacent marker. Position, ID and subtype remain untouched.
84:A198  16  16   TXA
84:A199  16  16   CLC
84:A19A  16  16   ADC #$0040        ; Advance one $40-byte enemy record.
84:A19D  16  16   TAX
84:A19E  16  16   CMP #$1228
84:A1A1  16  16   BCC $84:A18C      ; Stop before $1228. The final cleared base is $11E8.
84:A1A3  16  16   SEP #$30          ; Restore byte widths and return directly through the event stub.
84:A1A5   8   8   RTL
```

### 84:A1D0

Count same-ID enemies while excluding the caller.

```asm
; Source    M   X   Instruction       Interpretation
84:A1D0   8   8   REP #$30
84:A1D2  16  16   LDY #$0000        ; Y is a byte length, initially zero.
84:A1D5  16  16   LDX #$0E68        ; Start at $0E68.
84:A1D8  16  16   LDA $0000,X
84:A1DB  16  16   BEQ $84:A1F7      ; A zero leading word skips the record.
84:A1DD  16  16   SEP #$20
84:A1DF   8  16   LDA $000A,X
84:A1E2   8  16   CMP $0A           ; Match only the byte ID. No owner comparison is performed.
84:A1E4   8  16   REP #$20
84:A1E6  16  16   BNE $84:A1F7      ; Ignore other IDs.
84:A1E8  16  16   TXA
84:A1E9  16  16   STA $0000,Y       ; Stage the matching address before testing for self.
84:A1EC  16  16   TDC
84:A1ED  16  16   STA $002C         ; Cache caller D in scratch.
84:A1F0  16  16   CPX $002C
84:A1F3  16  16   BEQ $84:A1F7      ; If this is the caller, do not advance Y.
84:A1F5  16  16   INY               ; Two increments reserve one word for a different actor.
84:A1F6  16  16   INY
84:A1F7  16  16   TXA
84:A1F8  16  16   CLC
84:A1F9  16  16   ADC #$0040        ; Step over $40 bytes.
84:A1FC  16  16   TAX
84:A1FD  16  16   CMP #$1228
84:A200  16  16   BCC $84:A1D8      ; Stop before $1228.
84:A202  16  16   SEP #$30          ; Return with byte indices.
84:A204   8   8   RTL
```

### 84:A23A

Collect matching small-effect addresses.

```asm
; Source    M   X   Instruction       Interpretation
84:A23A   8   8   REP #$30          ; Set word widths for slot addresses.
84:A23C  16  16   LDY #$0000        ; Y counts bytes in the result list.
84:A23F  16  16   LDX #$1928        ; Start at $1928.
84:A242  16  16   LDA $0000,X
84:A245  16  16   BEQ $84:A261      ; Reject a zero leading word.
84:A247  16  16   SEP #$20
84:A249   8  16   LDA $000A,X
84:A24C   8  16   CMP $0A           ; The comparison uses a byte ID even though the activity test uses a word.
84:A24E   8  16   REP #$20
84:A250  16  16   BNE $84:A261      ; A different ID skips the candidate.
84:A252  16  16   TXA
84:A253  16  16   STA $0000,Y       ; Write the matching slot base at $0000 plus Y.
84:A256  16  16   TDC
84:A257  16  16   STA $002C         ; Remember the caller direct page.
84:A25A  16  16   CPX $002C
84:A25D  16  16   BEQ $84:A261      ; Self does not contribute to the count. The head is in the disjoint enemy pool.
84:A25F  16  16   INY               ; Two increments advance by one word.
84:A260  16  16   INY
84:A261  16  16   TXA
84:A262  16  16   CLC
84:A263  16  16   ADC #$0020        ; Each small-effect record occupies $20 bytes.
84:A266  16  16   TAX
84:A267  16  16   CMP #$1D08
84:A26A  16  16   BCC $84:A242      ; Stop below $1D08 after 31 candidates.
84:A26C  16  16   SEP #$30          ; Return byte indices. A maximum list length of 62 bytes fits.
84:A26E   8   8   RTL
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/entity-proximity-activation.md`
- `docs/parity/native-code/x1/x1-proximity.md`
- `docs/parity/native-code/x1/x1-camera-scroll.md`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp.LevelSandbox/Assets/Levels/X1/01.xlevel`
- `tools/parity/test_x1_stage01_emitter.py`
- `tools/parity/test_x1_terminal_segment.py`
- `tools/parity/native_notes/x1-shared-82c7ce.json`

## Open questions

- test_x1_terminal_segment selects the two original placements with controlled camera scans, object set 6 and pinned foreground. The event clears and hands off on visits one and two. The next enemy pass initializes the head, six body slots and the tail. Player movement into these rooms, streaming of graphics and live camera smoothing remain unmeasured. The numerical IDs identify the slots independently of any managed class name.
- The head initializer reads the five setup words at DBR $86, M16, X8, with X=2 on marker 46 and X=0 on marker 52. Both requested bounds pairs are verified. The probes apply the bounds explicitly and select camera positions in the resulting rectangles. This does not establish continuous DBR lifetime in every caller.
- See x1-shared-82c7ce for the separate terminal defeat, the competing weapon scans and the final history request. Remaining attacks, terrain responses, presentation and successful cartridge-dependent allocation need independent checks.
- The root and follower allocations lack a local failure branch. Their normal path follows the clearing pass. The static exhaustion result alone does not establish that a live stage ever fills these records before the requests.
