# X2 — Unplaced crossing controller and directional actions

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Type 2 ID $04 selects $80:F892 and then $01:F7B9. The bank $29 streams for stages 0 through 12 contain 529 type 2 records among 1,427 events, with zero ID $04 placements of this type. The same 13 package arrays match the inventory hashes and counts. The controller samples a side on initialization, dispatches on later changes and finally tests camera distance. With DB=$06, parameter zero compares Y and the next eleven compare X. Two 12-word tables select camera and coordinate changes, display bytes, or creation and removal of four scenery groups. A partial group survives an allocation failure, and any existing member suppresses the entire corresponding creation pass. This is a static path, with no established stage activation.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| WRAM | $1F2A | 1 | Zero selects ordinary type 2 processing. Nonzero selects the pass requiring bit 7 of the slot's active byte. | `00:CF3C`, `00:CF3F`, `00:CF41`, `00:CF46` |
| Type 2 event slot at D = $1D18 + n * $10 | +$00 | 1 | Active byte. The normal pass accepts any nonzero value. The alternate pass accepts only values with bit 7 set. The pool holds 16 entries. | `00:D066`, `00:D068`, `00:D087`, `00:D089`, `00:DB5E` |
| Type 2 event slot at D = $1D18 + n * $10 | +$01 | 1 | Primary state as an even byte offset in $01:F7CF. Zero enters the initializer and two monitors the side. | `01:F7BE`, `01:F7C0`, `01:F7D5` |
| Type 2 event slot at D = $1D18 + n * $10 | +$02 | 1 | Remembered side offset into $01:F7E5. Zero is nonnegative and two negative. Returning to zero also clears +$03 via a word store. | `01:F7DE`, `01:F7E0`, `01:F7F0`, `01:F7FF`, `00:DB60` |
| Type 2 event slot at D = $1D18 + n * $10 | +$05 | 2 | Integer event X used by the side comparison for rows $01..0B under DB=$06 and by the camera rectangle. | `01:F80B`, `01:F812`, `00:D816` |
| Type 2 event slot at D = $1D18 + n * $10 | +$08 | 2 | Integer event Y used by row zero and by the camera rectangle. | `01:F80B`, `01:F812`, `00:D825` |
| Type 2 event slot at D = $1D18 + n * $10 | +$0A | 1 | Type 2 ID doubled in byte arithmetic for the local word table at $F838. This root uses ID $04. | `00:D06A`, `00:D06C`, `00:D06E`, `00:D08B`, `00:D08F` |
| Type 2 event slot at D = $1D18 + n * $10 | +$0B | 1 | Parameter indexes the axis bytes directly. Its doubled low byte selects a word in each directional action table. The two confirmed tables each contain 12 words. | `01:F809`, `01:F7F2`, `01:F7F5`, `01:F7F6`, `01:F801`, `01:F805` |
| Type 2 event slot at D = $1D18 + n * $10 | +$0C | 2 | Optional little-endian link to a five-byte event row in WRAM bank $7E. A zero link skips row release. | `00:DB4F`, `00:DB51`, `00:DB58` |
| Type 2 event slot at D = $1D18 + n * $10 | +$0E | 2 | Trailing word cleared during actor retirement. | `00:DB62` |
| ROM data bank $06 | $F15A | 12 | Axis bytes for parameters $00 through $0B. The first is $08 for Y and the other eleven are $05 for X. Word loads are truncated by TAX in X8. | `01:F809`, `01:F80B`, `01:F80E`, `01:F80F`, `01:F812` |
| ROM data bank $06 | $F166 | 7 | Group $13 parameters consumed from index six down to zero. Each is one byte. | `01:FA1A`, `01:FA2D`, `01:FA30` |
| ROM data bank $06 | $F16D | 3 | Group $14 parameters consumed from index two down to zero. Each is one byte. | `01:FA7F`, `01:FA92`, `01:FA95` |
| Scenery slot at $1518 + n * $30 | +$00 | 2 | The first word determines occupancy. Group creation increments the low byte and removal clears both bytes. Bases span $1518 through $17E8. | `00:DA82`, `01:F932`, `01:F942`, `01:F980`, `01:F9C2`, `01:FA25`, `01:FA8A` |
| Scenery slot at $1518 + n * $30 | +$02 | 2 | Second status word cleared on group removal. The removal loop performs no event-row rearm. | `01:F945`, `01:F9EA`, `01:FA4F`, `01:FAB4` |
| Scenery slot at $1518 + n * $30 | +$0A | 1 | Scenery type ID used for whole-pool duplicate detection and removal, then written separately on creation. | `01:F937`, `01:F985`, `01:F9C7`, `01:FA2A`, `01:FA8F` |
| Scenery slot at $1518 + n * $30 | +$0B | 1 | Group parameter. ID $0E marks values 6..9 with bit 7. ID $0F uses descending indices 11..0. IDs $13 and $14 use explicit bank-$06 bytes. | `01:F98D`, `01:F98F`, `01:F9CB`, `01:FA30`, `01:FA95` |
| WRAM | $0000 | 4 | Absolute scratch words holding the old camera X and Y during the nonnegative row zero callback. | `01:F849`, `01:F84F`, `01:F886`, `01:F896`, `01:F8AB`, `01:F8BC` |
| WRAM | $09DD | 2 | Player integer X. During relocation the code subtracts old camera X and forces bit 8 of the word. | `01:F80F`, `01:F882`, `01:F88C` |
| WRAM | $09E0 | 2 | Player integer Y. During relocation the code subtracts old camera Y and forces bit 11. | `01:F80F`, `01:F892`, `01:F89C` |
| WRAM | $09FA | 4 | Previous integer X and Y words are both synchronized with the relocated player. | `01:F88F`, `01:F89F` |
| WRAM | $1E5D | 2 | Camera integer X. The relocation writes $0100 before the common retirement check. | `01:F846`, `01:F855`, `00:D818` |
| WRAM | $1E60 | 2 | Camera integer Y. The relocation writes $0800 before the common retirement check. | `01:F84C`, `01:F86A`, `00:D827` |
| WRAM | $1E66 | 4 | Effective horizontal camera minimum and maximum, set to $0100 together. | `01:F861`, `01:F864` |
| WRAM | $1E6E | 4 | Requested horizontal minimum and maximum, both set to $0100. | `01:F85B`, `01:F85E` |
| WRAM | $1E7A | 4 | Previous camera X and Y updated to the new coordinates. | `01:F858`, `01:F86D` |
| WRAM | $1E9D | 2 | Background X set to $0080. | `01:F87C` |
| WRAM | $1EA0 | 2 | Background Y set to $0380. | `01:F873` |
| WRAM | $1EBA | 4 | Previous background X and Y set to the relocated values. | `01:F876`, `01:F87F` |
| Nine bases at $10D8 + n * $40 | +$05 | 2 | Integer X rebased with addition. The same value goes to +$22 within the stride. | `01:F8A7`, `01:F8AF`, `01:F8B2`, `01:F8B5` |
| Nine bases at $10D8 + n * $40 | +$08 | 2 | Integer Y rebased with addition and also written to +$24. | `01:F8B8`, `01:F8C0`, `01:F8C3`, `01:F8C6` |
| Twelve bases at $0B48 + n * $20 | +$05 | 2 | X rebased by OR $0100. The extra store at +$22 addresses the following stride's +$02. | `01:F8D7`, `01:F8DE`, `01:F8E1`, `01:F8E4` |
| Twelve bases at $0B48 + n * $20 | +$08 | 2 | Y rebased by OR $0800. The extra word at +$24 overlaps the next iteration's X input at its low byte. | `01:F8E7`, `01:F8EE`, `01:F8F1`, `01:F8F4` |
| WRAM | $00C1 | 2 | Main and subscreen mask bytes. Parameter $0B's nonnegative action only clears the subscreen byte in this pair. | `01:F909`, `01:F90E`, `01:F920`, `01:F923`, `01:FAC7`, `01:FACC`, `01:FADC` |
| WRAM | $00C9 | 2 | Color control and operation bytes modified by parameters $01, $02 and $0B. These callbacks access RAM rather than writing the PPU directly. | `01:F913`, `01:F918`, `01:F926`, `01:F929`, `01:FAD1`, `01:FAD6`, `01:FADF`, `01:FAE2` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:CF42` | `7F D0` | `00` | `00:D07F` | `00:CF41` | Restricted pass selected by nonzero $1F2A. |
| `00:CF47` | `5E D0` | `00` | `00:D05E` | `00:CF46` | Normal type 2 pass. |
| `00:F840` | `92 F8` | `00` | `00:F892` | `00:D06E` | ID $04 selects the ninth byte of the bank-local table at $00:F838. The inventory uses the equivalent $80:F840 and $80:F892 mirror. |
| `01:F7C4` | `13 D8 00` | encoded | `00:D813` | `01:F7C3` | Post-action camera-distance test. |
| `01:F7CA` | `4B DB 00` | encoded | `00:DB4B` | `01:F7C9` | Release the linked row and deactivate the actor if outside. |
| `01:F7CF` | `D3 F7` | `01` | `01:F7D3` | `01:F7C0` | Main state zero initializes the side. |
| `01:F7D1` | `E0 F7` | `01` | `01:F7E0` | `01:F7C0` | Main state two enters the side monitor directly. |
| `01:F7D8` | `09 F8` | `01` | `01:F809` | `01:F7D7` | First side sample during initialization. |
| `01:F7E5` | `E9 F7` | `01` | `01:F7E9` | `01:F7E2` | Remembered side zero tests for a negative change. |
| `01:F7E7` | `FA F7` | `01` | `01:F7FA` | `01:F7E2` | Remembered side two tests for a nonnegative change. |
| `01:F7EA` | `09 F8` | `01` | `01:F809` | `01:F7E9` | Repeated sample from the nonnegative side. |
| `01:F7FB` | `09 F8` | `01` | `01:F809` | `01:F7FA` | Repeated sample from the negative side. |
| `01:F815` | `45 F8` | `01` | `01:F845` | `01:F7F6` | Parameter $00, entering negative side. Return without changing coordinates. |
| `01:F817` | `05 F9` | `01` | `01:F905` | `01:F7F6` | Parameter $01, entering negative side. Set display bytes $13, $10, $02, $4B. |
| `01:F819` | `1C F9` | `01` | `01:F91C` | `01:F7F6` | Parameter $02, entering negative side. Set main mask $17 and clear three bytes. |
| `01:F81B` | `2D F9` | `01` | `01:F92D` | `01:F7F6` | Parameter $03, entering negative side. Remove every $0E member. |
| `01:F81D` | `54 F9` | `01` | `01:F954` | `01:F7F6` | Parameter $04, entering negative side. Create up to ten $0E members. |
| `01:F81F` | `D2 F9` | `01` | `01:F9D2` | `01:F7F6` | Parameter $05, entering negative side. Remove every $0F member. |
| `01:F821` | `96 F9` | `01` | `01:F996` | `01:F7F6` | Parameter $06, entering negative side. Create up to twelve $0F members. |
| `01:F823` | `37 FA` | `01` | `01:FA37` | `01:F7F6` | Parameter $07, entering negative side. Remove every $13 member. |
| `01:F825` | `F9 F9` | `01` | `01:F9F9` | `01:F7F6` | Parameter $08, entering negative side. Create up to seven $13 members. |
| `01:F827` | `9C FA` | `01` | `01:FA9C` | `01:F7F6` | Parameter $09, entering negative side. Remove every $14 member. |
| `01:F829` | `5E FA` | `01` | `01:FA5E` | `01:F7F6` | Parameter $0A, entering negative side. Create up to three $14 members. |
| `01:F82B` | `C3 FA` | `01` | `01:FAC3` | `01:F7F6` | Parameter $0B, entering negative side. Set the four display bytes to $17, $15, $02, $7F. |
| `01:F82D` | `46 F8` | `01` | `01:F846` | `01:F805` | Parameter $00, entering nonnegative side. Relocate camera, player and both record ranges. |
| `01:F82F` | `1C F9` | `01` | `01:F91C` | `01:F805` | Parameter $01, entering nonnegative side. Set main mask $17 and clear three bytes. |
| `01:F831` | `05 F9` | `01` | `01:F905` | `01:F805` | Parameter $02, entering nonnegative side. Set display bytes $13, $10, $02, $4B. |
| `01:F833` | `54 F9` | `01` | `01:F954` | `01:F805` | Parameter $03, entering nonnegative side. Create up to ten $0E members. |
| `01:F835` | `2D F9` | `01` | `01:F92D` | `01:F805` | Parameter $04, entering nonnegative side. Remove every $0E member. |
| `01:F837` | `96 F9` | `01` | `01:F996` | `01:F805` | Parameter $05, entering nonnegative side. Create up to twelve $0F members. |
| `01:F839` | `D2 F9` | `01` | `01:F9D2` | `01:F805` | Parameter $06, entering nonnegative side. Remove every $0F member. |
| `01:F83B` | `F9 F9` | `01` | `01:F9F9` | `01:F805` | Parameter $07, entering nonnegative side. Create up to seven $13 members. |
| `01:F83D` | `37 FA` | `01` | `01:FA37` | `01:F805` | Parameter $08, entering nonnegative side. Remove every $13 member. |
| `01:F83F` | `5E FA` | `01` | `01:FA5E` | `01:F805` | Parameter $09, entering nonnegative side. Create up to three $14 members. |
| `01:F841` | `9C FA` | `01` | `01:FA9C` | `01:F805` | Parameter $0A, entering nonnegative side. Remove every $14 member. |
| `01:F843` | `DA FA` | `01` | `01:FADA` | `01:F805` | Parameter $0B, entering nonnegative side. Clear the three bytes other than the main mask. |
| `01:F97B` | `7D DA 00` | encoded | `00:DA7D` | `01:F97A` | Find the first available scenery slot for the next member of group $0E. |
| `01:F9BD` | `7D DA 00` | encoded | `00:DA7D` | `01:F9BC` | Find the first available scenery slot for the next member of group $0F. |
| `01:FA20` | `7D DA 00` | encoded | `00:DA7D` | `01:FA1F` | Find the first available scenery slot for the next member of group $13. |
| `01:FA85` | `7D DA 00` | encoded | `00:DA7D` | `01:FA84` | Find the first available scenery slot for the next member of group $14. |
| `80:F893` | `B9 F7 01` | encoded | `01:F7B9` | `80:F892` | Long operand of the ID $04 JSL in the X2 inventory mirror. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:CF3C

Choose the type 2 slot pass using the shared scheduler gate.

```asm
; Source    M   X   Instruction       Interpretation
00:CF3C   8   8   LDX $1F2A         ; Read the byte gate using X8.
00:CF3F   8   8   BEQ $00:CF46      ; Zero selects the ordinary pass.
00:CF41   8   8   JSR $D07F         ; A nonzero gate runs only slots with bit 7 set in the active byte.
00:CF44   8   8   BRA $00:CF49      ; Skip the ordinary pass.
```

### 00:CF46

Ordinary scheduler call.

```asm
; Source    M   X   Instruction       Interpretation
00:CF46   8   8   JSR $D05E         ; Run all type 2 slots whose active byte is nonzero.
```

### 00:D05E

Walk sixteen $10-byte type 2 slots with an ordinary active-byte test.

```asm
; Source    M   X   Instruction       Interpretation
00:D05E   8   8   REP #$20
00:D060  16   8   LDA #$1D18        ; First slot starts at $1D18.
00:D063  16   8   TCD               ; Set D to the slot base every iteration.
00:D064  16   8   SEP #$30          ; Use byte widths for the active byte and ID.
00:D066   8   8   LDA $00
00:D068   8   8   BEQ $00:D071      ; Skip a zero active byte.
00:D06A   8   8   LDA $0A           ; Read the type 2 ID at slot +$0A.
00:D06C   8   8   ASL A             ; Double the ID to select a word.
00:D06D   8   8   TAX
00:D06E   8   8   JSR ($F838,X)     ; ID $04 fetches the local word at $00:F840. Its ROM mirror is the inventory entry $80:F840.
00:D071   8   8   REP #$21          ; Select a word accumulator and clear carry before moving the direct page.
00:D073  16   8   TDC
00:D074  16   8   ADC #$0010        ; Increment D's address by the $10-byte slot size.
00:D077  16   8   CMP #$1E18        ; Use $1E18 as the exclusive end.
00:D07A  16   8   BCC $00:D063      ; Repeat for lower addresses.
00:D07C  16   8   SEP #$30          ; Finish with byte registers.
00:D07E   8   8   RTS
```

### 00:D07F

Restricted pass over the same type 2 pool.

```asm
; Source    M   X   Instruction       Interpretation
00:D07F   8   8   REP #$20
00:D081  16   8   LDA #$1D18        ; Start at $1D18.
00:D084  16   8   TCD               ; Assign the candidate slot to D.
00:D085  16   8   SEP #$30          ; Use byte widths for both tests.
00:D087   8   8   LDA $00
00:D089   8   8   BPL $00:D092      ; Skip an active byte whose bit 7 is clear, including the value one.
00:D08B   8   8   LDA $0A           ; Use the same event ID byte.
00:D08D   8   8   ASL A             ; Convert the ID to a local pointer offset.
00:D08E   8   8   TAX
00:D08F   8   8   JSR ($F838,X)     ; Use the same program-bank table as the ordinary pass.
00:D092   8   8   REP #$21
00:D094  16   8   TDC
00:D095  16   8   ADC #$0010        ; Advance by $10.
00:D098  16   8   CMP #$1E18        ; Compare to $1E18.
00:D09B  16   8   BCC $00:D084      ; Repeat below the limit.
00:D09D  16   8   SEP #$30          ; Return in byte mode.
00:D09F   8   8   RTS
```

### 00:D813

Check whether the event remains in the expanded camera rectangle.

```asm
; Source    M   X   Instruction       Interpretation
00:D813  16   8   REP #$20          ; Force M16 regardless of callback result. The register-indirect widths play no role here.
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D         ; Subtract current camera X from the event X.
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040        ; Bias the wrapped difference by 64.
00:D81F  16   8   CMP #$0180        ; Compare unsigned against 384, corresponding to -64 through +319 near the camera.
00:D822  16   8   BCS $00:D831      ; Outside X returns carry set and skips Y.
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60         ; Subtract camera Y from the event Y.
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040        ; Apply the same 64-unit bias.
00:D82E  16   8   CMP #$0160        ; Compare unsigned against 352, corresponding to -64 through +287.
00:D831  16   8   SEP #$20          ; Restore M8 without disturbing carry.
00:D833   8   8   RTL
```

### 00:DA7D

Find a first free scenery slot for the four creation callbacks.

```asm
; Source    M   X   Instruction       Interpretation
00:DA7D   8   8   REP #$30          ; The first call uses M8/X8. Further iterations already have X16. REP makes the scan identical in both cases.
00:DA7F  16  16   LDX #$1518        ; Begin at $1518 on every allocation attempt.
00:DA82  16  16   LDA $0000,X       ; Read the active and primary state bytes together.
00:DA85  16  16   BEQ $00:DAFF      ; A zero word selects this slot. The search leaves Y unchanged.
00:DA87  16  16   TXA
00:DA88  16  16   CLC
00:DA89  16  16   ADC #$0030        ; Advance by $30 bytes.
00:DA8C  16  16   TAX
00:DA8D  16  16   CPX #$1818        ; Compare with exclusive end $1818.
00:DA90  16  16   BCC $00:DA82      ; Keep searching below the end.
00:DA92  16  16   SEP #$20          ; Keep X16 when restoring a byte accumulator.
00:DA94   8  16   LDA #$01          ; Return one with Z clear when no slot is free.
00:DA96   8  16   RTL
```

### 00:DAFF

Return a free base in X with a byte accumulator.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; SEP #$22 selects M8 and sets Z, leaving both indexes 16-bit.
00:DB01   8  16   RTL
```

### 00:DB4B

Release a linked event row if present, then clear the local actor.

```asm
; Source    M   X   Instruction       Interpretation
00:DB4B   8   8   SEP #$20          ; Select a byte accumulator.
00:DB4D   8   8   REP #$10          ; Select 16-bit indexes even if the callback returned with X8.
00:DB4F   8  16   LDX $0C           ; Load the event's row address from +$0C.
00:DB51   8  16   BEQ $00:DB5C      ; Skip the remote write for a zero link.
00:DB53   8  16   PHB
00:DB54   8  16   LDA #$7E
00:DB56   8  16   PHA
00:DB57   8  16   PLB               ; Use data bank $7E temporarily.
00:DB58   8  16   STZ $0000,X       ; Clear the linked row status, allowing later readmission.
00:DB5B   8  16   PLB               ; Restore the previous data bank.
00:DB5C   8  16   REP #$20
00:DB5E  16  16   STZ $00           ; Clear the active and primary state bytes.
00:DB60  16  16   STZ $02           ; Clear the side and adjacent byte.
00:DB62  16  16   STZ $0E           ; Clear the final status word of the $10-byte slot.
00:DB64  16  16   SEP #$20          ; Return M8/X16 for the handler's PLP.
00:DB66   8  16   RTL
```

### 01:F7B9

Save caller status and dispatch on the primary state byte.

```asm
; Source    M   X   Instruction       Interpretation
01:F7B9   8   8   PHP               ; Save flags for all callback return widths.
01:F7BA   8   8   REP #$20          ; Make A a word for coordinate subtraction.
01:F7BC  16   8   SEP #$10          ; Use byte X and Y so the state indexes are byte offsets.
01:F7BE  16   8   LDX $01           ; Read +$01 directly. Valid table offsets here are zero and two.
01:F7C0  16   8   JSR ($F7CF,X)     ; JSR through the state table in bank $01. The selected callback may change M or X.
```

### 01:F7C3

All state paths call the distance test after any action.

```asm
; Source    M   X   Instruction       Interpretation
01:F7C3  16   8   JSL $00D813       ; M16/X8 is the no-action path. Other callbacks can leave M8/X8, M16/X16 or M8/X16. JSL is width-independent and the callee sets M16.
```

### 01:F7C7

Use the camera predicate's carry result.

```asm
; Source    M   X   Instruction       Interpretation
01:F7C7   8   8   BCC $01:F7CD      ; Carry clear leaves the actor active. The helper selects M8 and preserves the incoming index width.
01:F7C9   8   8   JSL $00DB4B       ; An outside result releases the linked event and clears the slot. The helper enforces X16 itself.
```

### 01:F7CD

Restore the original caller flags.

```asm
; Source    M   X   Instruction       Interpretation
01:F7CD   8   8   PLP               ; PLP also accepts the X16 return from cleanup or a group callback.
```

### 01:F7CE

Return to the type 2 veneer.

```asm
; Source    M   X   Instruction       Interpretation
01:F7CE   8   8   RTL               ; RTL uses the byte-mode context saved on entry.
```

### 01:F7D3

Initialize the main state and choose the starting side.

```asm
; Source    M   X   Instruction       Interpretation
01:F7D3  16   8   LDX #$02
01:F7D5  16   8   STX $01           ; Set +$01 to the monitor offset $02.
01:F7D7  16   8   JSR $F809         ; Compare player and event coordinates.
01:F7DA  16   8   BPL $01:F7E0      ; If N is clear, retain the prior side byte. A cleared slot starts at zero.
01:F7DC  16   8   LDX #$02
01:F7DE  16   8   STX $02           ; If N is set, initialize +$02 to two. Continue to the monitor on this same call.
```

### 01:F7E0

Select the monitor associated with the remembered side.

```asm
; Source    M   X   Instruction       Interpretation
01:F7E0  16   8   LDX $02           ; Read +$02 as an even offset.
01:F7E2  16   8   JMP ($F7E5,X)     ; Jump to one of two local handlers. Their RTS returns directly to $01:F7C3.
```

### 01:F7E9

Handle a transition to a negative difference.

```asm
; Source    M   X   Instruction       Interpretation
01:F7E9  16   8   JSR $F809         ; Read the selected axis again, including immediately after initialization.
01:F7EC  16   8   BPL $01:F7F9      ; N clear retains side zero and suppresses the action.
01:F7EE  16   8   LDX #$02
01:F7F0  16   8   STX $02           ; Set side two before dispatch. The change persists even if an allocation later fails.
01:F7F2  16   8   LDA $0B           ; This word includes the next byte at +$0C, but X8 discards the high byte after doubling.
01:F7F4  16   8   ASL A
01:F7F5  16   8   TAX               ; Use the low byte of twice the parameter.
01:F7F6  16   8   JSR ($F815,X)     ; Call through the negative-transition table at $01:F815.
01:F7F9  16   8   RTS               ; RTS is independent of the callback's outgoing widths.
```

### 01:F7FA

Handle a transition to a nonnegative difference, including equality.

```asm
; Source    M   X   Instruction       Interpretation
01:F7FA  16   8   JSR $F809         ; Test the axis selected by +$0B.
01:F7FD  16   8   BMI $01:F808      ; N set keeps the actor on side two.
01:F7FF  16   8   STZ $02           ; With M16 this clears both +$02 and +$03.
01:F801  16   8   LDA $0B           ; Load the parameter word. Only the low doubled byte reaches X.
01:F803  16   8   ASL A
01:F804  16   8   TAX
01:F805  16   8   JSR ($F82D,X)     ; Call through the nonnegative-transition table at $01:F82D.
01:F808  16   8   RTS               ; Return to the common distance check in the callback's current mode.
```

### 01:F809

Compare player minus event on the axis selected by a byte table.

```asm
; Source    M   X   Instruction       Interpretation
01:F809  16   8   LDX $0B           ; Read the undoubled parameter into X8.
01:F80B  16   8   LDA $F15A,X       ; The word read at DB:$F15A + parameter overlaps the adjacent byte. With DB=$06, row zero begins with $08 and rows $01 through $0B with $05.
01:F80E  16   8   TAX               ; Truncate to the low byte for the axis offset.
01:F80F  16   8   LDA $09D8,X       ; Offset $05 selects player X at $09DD. Offset $08 selects Y at $09E0.
01:F812  16   8   CMP $00,X         ; CMP against D+X sets N from bit 15 of the wrapped 16-bit difference. Both callers branch on N, without a signed overflow correction.
01:F814  16   8   RTS               ; Leave the comparison flags intact.
```

### 01:F845

Negative transition for parameter zero.

```asm
; Source    M   X   Instruction       Interpretation
01:F845  16   8   RTS               ; Return immediately. Only the opposite transition performs relocation.
```

### 01:F846

Replace camera bounds and background position for parameter zero.

```asm
; Source    M   X   Instruction       Interpretation
01:F846  16   8   LDA $1E5D         ; Read camera X before the move.
01:F849  16   8   STA $0000         ; Keep old camera X in absolute scratch $0000.
01:F84C  16   8   LDA $1E60
01:F84F  16   8   STA $0002         ; Keep old camera Y in absolute scratch $0002.
01:F852  16   8   LDA #$0100
01:F855  16   8   STA $1E5D         ; Set camera X to $0100.
01:F858  16   8   STA $1E7A         ; Synchronize its previous X.
01:F85B  16   8   STA $1E6E         ; Set requested minimum X to $0100.
01:F85E  16   8   STA $1E70         ; Set requested maximum X to the same value.
01:F861  16   8   STA $1E66         ; Set effective minimum X.
01:F864  16   8   STA $1E68         ; Set effective maximum X, locking horizontal motion here.
01:F867  16   8   LDA #$0800
01:F86A  16   8   STA $1E60         ; Set camera Y to $0800 without corresponding Y-bound writes in this block.
01:F86D  16   8   STA $1E7C         ; Synchronize the previous camera Y.
01:F870  16   8   LDA #$0380
01:F873  16   8   STA $1EA0         ; Set background Y to $0380.
01:F876  16   8   STA $1EBC         ; Mirror it in the previous background Y.
01:F879  16   8   LDA #$0080
01:F87C  16   8   STA $1E9D         ; Set background X to $0080.
01:F87F  16   8   STA $1EBA         ; Mirror it in the previous background X.
```

### 01:F882

Rebase the player using bitwise OR and prepare the first position loop.

```asm
; Source    M   X   Instruction       Interpretation
01:F882  16   8   LDA $09DD
01:F885  16   8   SEC
01:F886  16   8   SBC $0000         ; Subtract the old camera X from player X.
01:F889  16   8   ORA #$0100        ; Set bit 8 of the difference with OR. This differs from adding $0100 if that bit was already set.
01:F88C  16   8   STA $09DD         ; Update the player's current integer X.
01:F88F  16   8   STA $09FA         ; Update the previous integer X too.
01:F892  16   8   LDA $09E0
01:F895  16   8   SEC
01:F896  16   8   SBC $0002         ; Subtract the old camera Y from player Y.
01:F899  16   8   ORA #$0800        ; Force bit 11 with OR $0800.
01:F89C  16   8   STA $09E0         ; Write the current integer Y.
01:F89F  16   8   STA $09FC         ; Write the previous integer Y.
01:F8A2  16   8   REP #$10          ; Use 16-bit slot addresses for both loops.
01:F8A4  16  16   LDX #$10D8        ; Start with base $10D8.
```

### 01:F8A7

Transform nine records at $40-byte intervals with addition.

```asm
; Source    M   X   Instruction       Interpretation
01:F8A7  16  16   LDA $0005,X       ; Read X regardless of any active byte.
01:F8AA  16  16   SEC
01:F8AB  16  16   SBC $0000         ; Subtract old camera X.
01:F8AE  16  16   CLC
01:F8AF  16  16   ADC #$0100        ; Add $0100 to the difference, using arithmetic rather than the player OR.
01:F8B2  16  16   STA $0005,X       ; Replace integer X.
01:F8B5  16  16   STA $0022,X       ; Store the same result at +$22.
01:F8B8  16  16   LDA $0008,X
01:F8BB  16  16   SEC
01:F8BC  16  16   SBC $0002         ; Subtract old camera Y.
01:F8BF  16  16   CLC
01:F8C0  16  16   ADC #$0800        ; Add $0800.
01:F8C3  16  16   STA $0008,X       ; Replace integer Y.
01:F8C6  16  16   STA $0024,X       ; Write the same result to +$24.
01:F8C9  16  16   TXA
01:F8CA  16  16   CLC
01:F8CB  16  16   ADC #$0040        ; Advance one $40-byte record.
01:F8CE  16  16   TAX
01:F8CF  16  16   CMP #$1318        ; Stop before base $1318.
01:F8D2  16  16   BCC $01:F8A7      ; Repeat for bases $10D8 through $12D8.
```

### 01:F8D4

Transform twelve bases at $20-byte intervals with OR masks.

```asm
; Source    M   X   Instruction       Interpretation
01:F8D4  16  16   LDX #$0B48        ; Start at $0B48 and visit every base independent of occupancy.
01:F8D7  16  16   LDA $0005,X
01:F8DA  16  16   SEC
01:F8DB  16  16   SBC $0000         ; Subtract old camera X.
01:F8DE  16  16   ORA #$0100        ; Force bit 8 in the X difference.
01:F8E1  16  16   STA $0005,X       ; Store X at +$05.
01:F8E4  16  16   STA $0022,X       ; The additional word at +$22 lands at +$02 of the next $20-byte stride.
01:F8E7  16  16   LDA $0008,X
01:F8EA  16  16   SEC
01:F8EB  16  16   SBC $0002         ; Subtract old camera Y.
01:F8EE  16  16   ORA #$0800        ; Force bit 11 of the Y difference.
01:F8F1  16  16   STA $0008,X       ; Store Y at +$08.
01:F8F4  16  16   STA $0024,X       ; The additional word at +$24 lands at +$04 of the next stride, including the low byte of its X at +$05.
01:F8F7  16  16   TXA
01:F8F8  16  16   CLC
01:F8F9  16  16   ADC #$0020        ; Advance the base by $20 despite the two larger write offsets.
01:F8FC  16  16   TAX
01:F8FD  16  16   CMP #$0CC8        ; Stop before $0CC8. The last base is $0CA8, so the final extra stores begin at $0CCA and $0CCC.
01:F900  16  16   BCC $01:F8D7      ; The next iteration reads X after the preceding iteration's overlapping writes.
01:F902  16  16   SEP #$10          ; Restore X8 for return.
01:F904  16   8   RTS
```

### 01:F905

Apply the display combination shared by negative row $01 and nonnegative row $02.

```asm
; Source    M   X   Instruction       Interpretation
01:F905  16   8   SEP #$30          ; Select byte stores for display mirrors.
01:F907   8   8   LDA #$13
01:F909   8   8   STA $00C1         ; Main screen mask $13.
01:F90C   8   8   LDA #$10
01:F90E   8   8   STA $00C2         ; Subscreen mask $10.
01:F911   8   8   LDA #$02
01:F913   8   8   STA $00C9         ; Color control byte $02.
01:F916   8   8   LDA #$4B
01:F918   8   8   STA $00CA         ; Color operation byte $4B.
01:F91B   8   8   RTS
```

### 01:F91C

Apply the opposite combination for rows $01 and $02.

```asm
; Source    M   X   Instruction       Interpretation
01:F91C  16   8   SEP #$30          ; Both indexes and accumulator return in byte mode.
01:F91E   8   8   LDA #$17
01:F920   8   8   STA $00C1         ; Select main screen mask $17.
01:F923   8   8   STZ $00C2         ; Clear the subscreen mask.
01:F926   8   8   STZ $00C9         ; Clear the first color control byte.
01:F929   8   8   STZ $00CA         ; Clear the second color control byte.
01:F92C   8   8   RTS
```

### 01:F92D

Remove every occupied scenery slot with ID $0E.

```asm
; Source    M   X   Instruction       Interpretation
01:F92D  16   8   REP #$30          ; Select word widths for occupancy and address arithmetic.
01:F92F  16  16   LDX #$1518        ; Scan from $1518.
01:F932  16  16   LDA $0000,X
01:F935  16  16   BEQ $01:F948      ; A zero leading word skips the slot.
01:F937  16  16   LDA $000A,X
01:F93A  16  16   AND #$00FF        ; Keep only the low byte of the ID and parameter pair.
01:F93D  16  16   CMP #$000E        ; Match the scenery ID $0E.
01:F940  16  16   BNE $01:F948      ; Different IDs are left alone.
01:F942  16  16   STZ $0000,X       ; Clear the active and state bytes.
01:F945  16  16   STZ $0002,X       ; Clear the following state word. There is no call to the linked-event release helper.
01:F948  16  16   TXA
01:F949  16  16   CLC
01:F94A  16  16   ADC #$0030        ; Advance by $30 bytes.
01:F94D  16  16   TAX
01:F94E  16  16   CMP #$1818        ; Stop before $1818.
01:F951  16  16   BCC $01:F932      ; Continue after matches too, so removal covers all sixteen slots.
01:F953  16  16   RTS
```

### 01:F954

Suppress group $0E creation if any member already exists.

```asm
; Source    M   X   Instruction       Interpretation
01:F954  16   8   REP #$30          ; Use word indexes and occupancy reads.
01:F956  16  16   LDX #$1518        ; Start at the first scenery base.
01:F959  16  16   LDA $0000,X
01:F95C  16  16   BEQ $01:F96A      ; A free slot does not end the search for duplicates.
01:F95E  16  16   LDA $000A,X
01:F961  16  16   AND #$00FF        ; Discard the adjacent parameter byte.
01:F964  16  16   CMP #$000E        ; Compare the ID with $0E.
01:F967  16  16   BNE $01:F96A      ; Advance if the occupied slot has another ID.
01:F969  16  16   RTS               ; Return at the first matching member. A partial group is not topped up.
```

### 01:F96A

Finish the duplicate scan and start up to 10 allocations for ID $0E.

```asm
; Source    M   X   Instruction       Interpretation
01:F96A  16  16   TXA
01:F96B  16  16   CLC
01:F96C  16  16   ADC #$0030        ; Next $30-byte base.
01:F96F  16  16   TAX
01:F970  16  16   CMP #$1818        ; Exclusive limit $1818.
01:F973  16  16   BCC $01:F959      ; Repeat while another slot remains.
01:F975  16  16   LDY #$0009        ; Initialize Y to 9 for descending order.
01:F978  16  16   SEP #$30          ; Narrow both registers for the first allocator call.
01:F97A   8   8   JSL $00DA7D       ; JSL is width-independent on subsequent visits with X16. The allocator returns M8/X16 with Z set on success.
```

### 01:F97E

Publish each new ID $0E member immediately.

```asm
; Source    M   X   Instruction       Interpretation
01:F97E   8  16   BNE $01:F995      ; On failure return immediately without undoing any previously created slots.
01:F980   8  16   INC $0000,X       ; Increment the free slot's low byte from zero to one.
01:F983   8  16   LDA #$0E
01:F985   8  16   STA $000A,X       ; Install scenery ID $0E.
01:F988   8  16   TYA               ; Set bit 7 on Y values six through nine, giving $89, $88, $87 and $86 first. Values five through zero are unmodified.
01:F989   8  16   CMP #$06          ; Compare the current index with six.
01:F98B   8  16   BCC $01:F98F      ; Below six leave the high bit clear.
01:F98D   8  16   ORA #$80          ; Mark indexes six through nine with bit 7.
01:F98F   8  16   STA $000B,X       ; Publish the parameter byte.
01:F992   8  16   DEY               ; Decrement Y as a word.
01:F993   8  16   BPL $01:F97A      ; Continue while Y remains nonnegative.
01:F995   8  16   RTS
```

### 01:F996

Suppress group $0F creation if any member already exists.

```asm
; Source    M   X   Instruction       Interpretation
01:F996  16   8   REP #$30          ; Use word indexes and occupancy reads.
01:F998  16  16   LDX #$1518        ; Start at the first scenery base.
01:F99B  16  16   LDA $0000,X
01:F99E  16  16   BEQ $01:F9AC      ; A free slot does not end the search for duplicates.
01:F9A0  16  16   LDA $000A,X
01:F9A3  16  16   AND #$00FF        ; Discard the adjacent parameter byte.
01:F9A6  16  16   CMP #$000F        ; Compare the ID with $0F.
01:F9A9  16  16   BNE $01:F9AC      ; Advance if the occupied slot has another ID.
01:F9AB  16  16   RTS               ; Return at the first matching member. A partial group is not topped up.
```

### 01:F9AC

Finish the duplicate scan and start up to 12 allocations for ID $0F.

```asm
; Source    M   X   Instruction       Interpretation
01:F9AC  16  16   TXA
01:F9AD  16  16   CLC
01:F9AE  16  16   ADC #$0030        ; Next $30-byte base.
01:F9B1  16  16   TAX
01:F9B2  16  16   CMP #$1818        ; Exclusive limit $1818.
01:F9B5  16  16   BCC $01:F99B      ; Repeat while another slot remains.
01:F9B7  16  16   LDY #$000B        ; Initialize Y to 11 for descending order.
01:F9BA  16  16   SEP #$30          ; Narrow both registers for the first allocator call.
01:F9BC   8   8   JSL $00DA7D       ; JSL is width-independent on subsequent visits with X16. The allocator returns M8/X16 with Z set on success.
```

### 01:F9C0

Publish each new ID $0F member immediately.

```asm
; Source    M   X   Instruction       Interpretation
01:F9C0   8  16   BNE $01:F9D1      ; On failure return immediately without undoing any previously created slots.
01:F9C2   8  16   INC $0000,X       ; Increment the free slot's low byte from zero to one.
01:F9C5   8  16   LDA #$0F
01:F9C7   8  16   STA $000A,X       ; Install scenery ID $0F.
01:F9CA   8  16   TYA               ; Copy descending Y values $0B through zero as parameters.
01:F9CB   8  16   STA $000B,X       ; Store the per-member parameter.
01:F9CE   8  16   DEY               ; Decrement the word-sized Y index.
01:F9CF   8  16   BPL $01:F9BC      ; Continue through index zero, stopping at $FFFF.
01:F9D1   8  16   RTS
```

### 01:F9D2

Remove every occupied scenery slot with ID $0F.

```asm
; Source    M   X   Instruction       Interpretation
01:F9D2  16   8   REP #$30          ; Select word widths for occupancy and address arithmetic.
01:F9D4  16  16   LDX #$1518        ; Scan from $1518.
01:F9D7  16  16   LDA $0000,X
01:F9DA  16  16   BEQ $01:F9ED      ; A zero leading word skips the slot.
01:F9DC  16  16   LDA $000A,X
01:F9DF  16  16   AND #$00FF        ; Keep only the low byte of the ID and parameter pair.
01:F9E2  16  16   CMP #$000F        ; Match the scenery ID $0F.
01:F9E5  16  16   BNE $01:F9ED      ; Different IDs are left alone.
01:F9E7  16  16   STZ $0000,X       ; Clear the active and state bytes.
01:F9EA  16  16   STZ $0002,X       ; Clear the following state word. There is no call to the linked-event release helper.
01:F9ED  16  16   TXA
01:F9EE  16  16   CLC
01:F9EF  16  16   ADC #$0030        ; Advance by $30 bytes.
01:F9F2  16  16   TAX
01:F9F3  16  16   CMP #$1818        ; Stop before $1818.
01:F9F6  16  16   BCC $01:F9D7      ; Continue after matches too, so removal covers all sixteen slots.
01:F9F8  16  16   RTS
```

### 01:F9F9

Suppress group $13 creation if any member already exists.

```asm
; Source    M   X   Instruction       Interpretation
01:F9F9  16   8   REP #$30          ; Use word indexes and occupancy reads.
01:F9FB  16  16   LDX #$1518        ; Start at the first scenery base.
01:F9FE  16  16   LDA $0000,X
01:FA01  16  16   BEQ $01:FA0F      ; A free slot does not end the search for duplicates.
01:FA03  16  16   LDA $000A,X
01:FA06  16  16   AND #$00FF        ; Discard the adjacent parameter byte.
01:FA09  16  16   CMP #$0013        ; Compare the ID with $13.
01:FA0C  16  16   BNE $01:FA0F      ; Advance if the occupied slot has another ID.
01:FA0E  16  16   RTS               ; Return at the first matching member. A partial group is not topped up.
```

### 01:FA0F

Finish the duplicate scan and start up to 7 allocations for ID $13.

```asm
; Source    M   X   Instruction       Interpretation
01:FA0F  16  16   TXA
01:FA10  16  16   CLC
01:FA11  16  16   ADC #$0030        ; Next $30-byte base.
01:FA14  16  16   TAX
01:FA15  16  16   CMP #$1818        ; Exclusive limit $1818.
01:FA18  16  16   BCC $01:F9FE      ; Repeat while another slot remains.
01:FA1A  16  16   LDY #$0006        ; Initialize Y to 6 for descending order.
01:FA1D  16  16   SEP #$30          ; Narrow both registers for the first allocator call.
01:FA1F   8   8   JSL $00DA7D       ; JSL is width-independent on subsequent visits with X16. The allocator returns M8/X16 with Z set on success.
```

### 01:FA23

Publish each new ID $13 member immediately.

```asm
; Source    M   X   Instruction       Interpretation
01:FA23   8  16   BNE $01:FA36      ; On failure return immediately without undoing any previously created slots.
01:FA25   8  16   INC $0000,X       ; Increment the free slot's low byte from zero to one.
01:FA28   8  16   LDA #$13
01:FA2A   8  16   STA $000A,X       ; Install scenery ID $13.
01:FA2D   8  16   LDA $F166,Y       ; With DB=$06 the seven bytes at $F166 are consumed backwards, giving $1B, $16, $12, $0F, $09, $06 and $00.
01:FA30   8  16   STA $000B,X       ; Store the per-member parameter.
01:FA33   8  16   DEY               ; Decrement the word-sized Y index.
01:FA34   8  16   BPL $01:FA1F      ; Continue through index zero, stopping at $FFFF.
01:FA36   8  16   RTS
```

### 01:FA37

Remove every occupied scenery slot with ID $13.

```asm
; Source    M   X   Instruction       Interpretation
01:FA37  16   8   REP #$30          ; Select word widths for occupancy and address arithmetic.
01:FA39  16  16   LDX #$1518        ; Scan from $1518.
01:FA3C  16  16   LDA $0000,X
01:FA3F  16  16   BEQ $01:FA52      ; A zero leading word skips the slot.
01:FA41  16  16   LDA $000A,X
01:FA44  16  16   AND #$00FF        ; Keep only the low byte of the ID and parameter pair.
01:FA47  16  16   CMP #$0013        ; Match the scenery ID $13.
01:FA4A  16  16   BNE $01:FA52      ; Different IDs are left alone.
01:FA4C  16  16   STZ $0000,X       ; Clear the active and state bytes.
01:FA4F  16  16   STZ $0002,X       ; Clear the following state word. There is no call to the linked-event release helper.
01:FA52  16  16   TXA
01:FA53  16  16   CLC
01:FA54  16  16   ADC #$0030        ; Advance by $30 bytes.
01:FA57  16  16   TAX
01:FA58  16  16   CMP #$1818        ; Stop before $1818.
01:FA5B  16  16   BCC $01:FA3C      ; Continue after matches too, so removal covers all sixteen slots.
01:FA5D  16  16   RTS
```

### 01:FA5E

Suppress group $14 creation if any member already exists.

```asm
; Source    M   X   Instruction       Interpretation
01:FA5E  16   8   REP #$30          ; Use word indexes and occupancy reads.
01:FA60  16  16   LDX #$1518        ; Start at the first scenery base.
01:FA63  16  16   LDA $0000,X
01:FA66  16  16   BEQ $01:FA74      ; A free slot does not end the search for duplicates.
01:FA68  16  16   LDA $000A,X
01:FA6B  16  16   AND #$00FF        ; Discard the adjacent parameter byte.
01:FA6E  16  16   CMP #$0014        ; Compare the ID with $14.
01:FA71  16  16   BNE $01:FA74      ; Advance if the occupied slot has another ID.
01:FA73  16  16   RTS               ; Return at the first matching member. A partial group is not topped up.
```

### 01:FA74

Finish the duplicate scan and start up to 3 allocations for ID $14.

```asm
; Source    M   X   Instruction       Interpretation
01:FA74  16  16   TXA
01:FA75  16  16   CLC
01:FA76  16  16   ADC #$0030        ; Next $30-byte base.
01:FA79  16  16   TAX
01:FA7A  16  16   CMP #$1818        ; Exclusive limit $1818.
01:FA7D  16  16   BCC $01:FA63      ; Repeat while another slot remains.
01:FA7F  16  16   LDY #$0002        ; Initialize Y to 2 for descending order.
01:FA82  16  16   SEP #$30          ; Narrow both registers for the first allocator call.
01:FA84   8   8   JSL $00DA7D       ; JSL is width-independent on subsequent visits with X16. The allocator returns M8/X16 with Z set on success.
```

### 01:FA88

Publish each new ID $14 member immediately.

```asm
; Source    M   X   Instruction       Interpretation
01:FA88   8  16   BNE $01:FA9B      ; On failure return immediately without undoing any previously created slots.
01:FA8A   8  16   INC $0000,X       ; Increment the free slot's low byte from zero to one.
01:FA8D   8  16   LDA #$14
01:FA8F   8  16   STA $000A,X       ; Install scenery ID $14.
01:FA92   8  16   LDA $F16D,Y       ; With DB=$06 the three bytes at $F16D are read backwards, giving $84, $82 and $00.
01:FA95   8  16   STA $000B,X       ; Store the per-member parameter.
01:FA98   8  16   DEY               ; Decrement the word-sized Y index.
01:FA99   8  16   BPL $01:FA84      ; Continue through index zero, stopping at $FFFF.
01:FA9B   8  16   RTS
```

### 01:FA9C

Remove every occupied scenery slot with ID $14.

```asm
; Source    M   X   Instruction       Interpretation
01:FA9C  16   8   REP #$30          ; Select word widths for occupancy and address arithmetic.
01:FA9E  16  16   LDX #$1518        ; Scan from $1518.
01:FAA1  16  16   LDA $0000,X
01:FAA4  16  16   BEQ $01:FAB7      ; A zero leading word skips the slot.
01:FAA6  16  16   LDA $000A,X
01:FAA9  16  16   AND #$00FF        ; Keep only the low byte of the ID and parameter pair.
01:FAAC  16  16   CMP #$0014        ; Match the scenery ID $14.
01:FAAF  16  16   BNE $01:FAB7      ; Different IDs are left alone.
01:FAB1  16  16   STZ $0000,X       ; Clear the active and state bytes.
01:FAB4  16  16   STZ $0002,X       ; Clear the following state word. There is no call to the linked-event release helper.
01:FAB7  16  16   TXA
01:FAB8  16  16   CLC
01:FAB9  16  16   ADC #$0030        ; Advance by $30 bytes.
01:FABC  16  16   TAX
01:FABD  16  16   CMP #$1818        ; Stop before $1818.
01:FAC0  16  16   BCC $01:FAA1      ; Continue after matches too, so removal covers all sixteen slots.
01:FAC2  16  16   RTS
```

### 01:FAC3

Parameter $0B transition to a negative difference.

```asm
; Source    M   X   Instruction       Interpretation
01:FAC3  16   8   SEP #$30          ; Use byte stores.
01:FAC5   8   8   LDA #$17
01:FAC7   8   8   STA $00C1         ; Set main screen mask $17.
01:FACA   8   8   LDA #$15
01:FACC   8   8   STA $00C2         ; Set subscreen mask $15.
01:FACF   8   8   LDA #$02
01:FAD1   8   8   STA $00C9         ; Set color control $02.
01:FAD4   8   8   LDA #$7F
01:FAD6   8   8   STA $00CA         ; Set the second color byte to $7F.
01:FAD9   8   8   RTS
```

### 01:FADA

Parameter $0B transition back to a nonnegative difference.

```asm
; Source    M   X   Instruction       Interpretation
01:FADA  16   8   SEP #$30          ; Use byte stores. The main screen byte $C1 is left intact.
01:FADC   8   8   STZ $00C2         ; Clear the subscreen mask.
01:FADF   8   8   STZ $00CA         ; Clear the second color byte.
01:FAE2   8   8   STZ $00C9         ; Clear the first color byte.
01:FAE5   8   8   RTS
```

### 80:F892

Type 2 ID $04 veneer in the inventory's bank $80 ROM mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:F892   8   8   JSL $01F7B9       ; JSL to bank $01 with the event direct page still selected.
80:F896   8   8   RTS               ; RTS resumes the caller of the indexed JSR.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/native-spatial-triggers.md`
- `docs/parity/native-code/x2/x2-proximity.md`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `MegaEDXCore/Research/mmx2-usa-runtime.json`
- `tools/parity/extract_native_event_handlers.py`
- `tools/levels/hooks/x1_crossings.py`

## Open questions

- The table exists in the checked X2 ROM, but no placement triggers this root in the 13 scanned streams. Runtime construction by other handlers was not exhaustively excluded. The existing X1 crossing hook targets X1 placements and does not establish a matching X2 stage behavior.
- The normal data-bank interpretation uses $06, as set during initialization at $00:8038..803B. The handler does not set DB itself. The side and group byte tables use DB, while indexed subroutine pointers use the program bank. No bounds checks protect the state or parameter tables here.
- The second coordinate loop steps by $20 but also writes at +$22 and +$24. These addresses fall beyond each stride. Their intended role and the effect on surrounding live data are unresolved. No assumption that they are ordinary previous-coordinate fields is needed.
- No runtime evidence establishes actual character or scenery identities, display composition, intended destination, allocation success or a visual transition. Static examination does not demonstrate XSharp parity.
