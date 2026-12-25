# X2 — Checkpoint lookup, camera limits and teleport handoff

The X2 USA loader resolves two little-endian offsets relative to $06:A4C5. It reads the first four bytes as load selectors, copies geometry and runs an optional write list. The camera starts with both minimum Y words equal to camera Y. Teleport substate $04 tests player +$0F bit 7 before applying the separate minimum from +$14. These words differ in 14 of 63 stored records. For stage $04 checkpoint 0, $06:A7C9 gives $09D0 initially and $0800 later. Checkpoint 2 instead gives $0100 for both, hiding the distinction. XSharp can use the first case to test the handoff. Absolute indexed loads assume DBR $06, consistent with the bank setup at $00:8038-$803B and the $86 LoROM mirror used by MMXCore. The calls use 8-bit A and index registers at the illustrated outer entries. The loader expands the index registers before resolving a record and widens A for word copies. The resolver returns with A narrowed.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| WRAM | $1FAD | 1 | Stage index. Only the low byte of the word load participates. | `00:E69C`, `00:E69F` |
| WRAM | $1FB4 | 1 | Checkpoint index within the stage's own list. | `00:E692`, `00:E695` |
| WRAM | $0000 | 2 | Temporary byte displacement equal to twice the checkpoint index. This is absolute scratch space even with D at the player. | `00:E699`, `00:E6A8` |
| Checkpoint tables at $06:A4C5 | +$00 | 26 | Thirteen little-endian word offsets, each relative to $06:A4C5. Stage $03 uses $003C and stage $04 uses $0036, so stage order does not imply list order. | `00:E6A4` |
| Checkpoint tables at $06:A4C5 | +$1A | 126 | The 63 word entries from +$1A to +$97 resolve to all 31-byte records starting at +$98, one per offset. Stage $04 uses +$36, +$38 and +$3A. Its third entry is $0342, giving $06:A807. Neither level is an absolute CPU pointer. | `00:E6A8`, `00:E6AC`, `00:E6AF` |
| X2 checkpoint record at $06:A4C5 + X | +$00 | 4 | Object, tile, palette and fourth selector bytes copied in order to $1F18-$1F1B. MMXCore calls the fourth byte byte0. | `00:9D7B`, `00:9D7E`, `00:9D84`, `00:9D8A`, `00:9D90` |
| X2 checkpoint record at $06:A4C5 + X | +$04 | 2 | Initial integer player X in pixels. Stage $04 checkpoint 2 uses $0C80. | `00:E66F`, `00:E672` |
| X2 checkpoint record at $06:A4C5 + X | +$06 | 2 | Initial integer player Y in pixels. Stage $04 checkpoint 2 uses $0100. | `00:E674`, `00:E677` |
| X2 checkpoint record at $06:A4C5 + X | +$08 | 2 | Initial camera X in pixels. Copied to $1E5D, $1E7A and $00B5. | `00:E5F1`, `00:E5F4`, `00:E5F7`, `00:E5FA` |
| X2 checkpoint record at $06:A4C5 + X | +$0A | 2 | Initial camera Y in pixels. Also used for both minimum Y words before the player transition. | `00:E5FD`, `00:E600`, `00:E609`, `00:E60C` |
| X2 checkpoint record at $06:A4C5 + X | +$0C | 4 | Two little-endian background origin words in X then Y order, each copied to three RAM locations. | `00:E60F`, `00:E612`, `00:E61B`, `00:E61E` |
| X2 checkpoint record at $06:A4C5 + X | +$10 | 4 | Minimum and maximum X in pixels. Each word seeds both the effective and requested bounds. | `00:E627`, `00:E62A`, `00:E62D`, `00:E630`, `00:E633`, `00:E636` |
| X2 checkpoint record at $06:A4C5 + X | +$14 | 2 | Deferred minimum Y in pixels. Stage $08 checkpoint 2 at $06:AA92 has camera Y $0220 and minimum Y $0100. | `00:E685`, `00:E688`, `00:E68B` |
| X2 checkpoint record at $06:A4C5 + X | +$16 | 2 | Maximum Y in pixels, installed during the initial copy. | `00:E639`, `00:E63C`, `00:E63F` |
| X2 checkpoint record at $06:A4C5 + X | +$18 | 4 | Two parameter words copied to $1EA2 and $1EA4. The importer labels these forceX and forceY. | `00:E642`, `00:E645`, `00:E648`, `00:E64B` |
| X2 checkpoint record at $06:A4C5 + X | +$1C | 1 | Byte offset into the word table at $06:A423. Across the 63 records, 44 select $00, eight select $0E and eleven select $10. These leave $1E99 at $02 or replace it with $04 or $0C respectively. | `00:E64E`, `00:E651`, `00:E654`, `00:E655`, `01:8219` |
| X2 checkpoint record at $06:A4C5 + X | +$1D | 1 | Teleport collision delay written to player +$64. Substate $02 decrements it if positive and clears it on contact. | `00:E663`, `00:E666`, `08:A60A`, `08:A60E`, `08:A61A`, `08:C31D`, `08:C31F` |
| X2 checkpoint record at $06:A4C5 + X | +$1E | 1 | Final byte copied to player +$69, including $40 for stage $04 checkpoint 2. | `00:E668`, `00:E66B` |
| WRAM | $1E6A | 2 | Effective minimum camera Y, first from +$0A then from +$14. | `00:E609`, `00:E688` |
| WRAM | $1E78 | 2 | Requested minimum camera Y, changed at the same two sites as the effective value. | `00:E60C`, `00:E68B` |
| WRAM | $1E99 | 1 | Scroll control initialized to $02. The selected nonempty lists each contain a single one-byte assignment to this address. | `00:E5E9`, `01:8240` |
| Player direct page at $09D8 | +$03 | 1 | Byte offset into the three teleport state pointers, progressing from 0 to 2 to 4. | `08:A5DC`, `08:A5E9`, `08:A618` |
| Player direct page at $09D8 | +$0F | 1 | Bit 7 admits the minimum Y reload in teleport substate $04. | `08:A624`, `08:A626`, `08:A628` |
| Player direct page at $09D8 | +$5E | 1 | Bit 2 selects the transition out of descent. | `08:A610`, `08:A612`, `08:A614` |
| Write-list interpreter, D = $0000 | +$10 | 2 | Indirect list pointer in the current data bank, loaded from the two table bytes selected by Y. Each group starts with a destination count and a byte width. Each destination contributes a little-endian address followed by that many payload bytes. A zero destination count ends the list. | `01:8219`, `01:821C`, `01:821E`, `01:8221`, `01:8225`, `01:822C` |
| Write-list interpreter, D = $0000 | +$14 | 2 | Indirect output address. Incremented as a full word between payload bytes for one destination. | `01:8234`, `01:8239`, `01:8240`, `01:8247` |
| WRAM | $1F2B | 1 | A nonzero value skips this player collision pass and is checked again before the camera update group. | `00:CF15`, `00:CF18`, `00:CF21`, `00:CF24` |
| WRAM | $1F2E | 1 | Set to $80 across the player collision gate, then cleared regardless of the teleport delay. | `00:CF12`, `00:CF1E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:9D79` | `90 E6` | `00` | `00:E690` | `00:9D78` | Resolve the current checkpoint as an offset in X16. |
| `00:E5ED` | `90 E6` | `00` | `00:E690` | `00:E5EC` | Resolve the current checkpoint as an offset in X16. |
| `00:E661` | `90 E6` | `00` | `00:E690` | `00:E660` | Resolve the current checkpoint as an offset in X16. |
| `00:E681` | `90 E6` | `00` | `00:E690` | `00:E680` | Resolve the current checkpoint as an offset in X16. |
| `00:9E83` | `E2 E5` | `00` | `00:E5E2` | `00:9E82` | Install initial camera state from the selected record. |
| `00:9CC7` | `5B E6 00` | encoded | `00:E65B` | `00:9CC6` | Load the player's record fields with direct page $09D8. |
| `08:A629` | `7B E6 00` | encoded | `00:E67B` | `08:A628` | Resolve and write the deferred minimum Y. |
| `08:A5E1` | `E7 A5` | `08` | `08:A5E7` | `08:A5DE` | Teleport entry at byte offset 0. |
| `08:A5E3` | `0A A6` | `08` | `08:A60A` | `08:A5DE` | Descent at byte offset 2. |
| `08:A5E5` | `24 A6` | `08` | `08:A624` | `08:A5DE` | Wait for the high bit of player +$0F at byte offset 4. |
| `00:E656` | `0B 82 01` | encoded | `01:820B` | `00:E655` | Invoke the selected checkpoint write list. |
| `01:820C` | `0F 82` | `01` | `01:820F` | `01:820B` | Local interpreter called from the long-call wrapper. |
| `06:A423` | `35 A4` | `06` | `06:A435` | `01:8219` | Selector $00. Both pointer bytes are loaded separately at $01:8219 and $01:821E. A zero group count ends the list immediately. |
| `06:A431` | `B9 A4` | `06` | `06:A4B9` | `01:8219` | Selector $0E. One one-byte output to $1E99 sets $04, followed by a zero group count. |
| `06:A433` | `BF A4` | `06` | `06:A4BF` | `01:8219` | Selector $10. One one-byte output to $1E99 sets $0C, followed by a zero group count. |
| `00:CF1B` | `14 C3 08` | encoded | `08:C314` | `00:CF1A` | Read the current delay from the player direct page. |
| `08:C322` | `5E CD 08` | encoded | `08:CD5E` | `08:C321` | Invoke the actor collision solver at zero delay. |
| `00:CF27` | `DC DD` | `00` | `00:DDDC` | `00:CF26` | Follow the separate player gate into foreground camera processing. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:9D67

Resolve the checkpoint for the four load selectors.

```asm
; Source    M   X   Instruction       Interpretation
00:9D67   8   8   REP #$10          ; Widen index registers. The immediate at $9D69 is one byte.
00:9D69   8  16   LDA #$A0
00:9D6B   8  16   STA $09FF
00:9D6E   8  16   REP #$10
00:9D70   8  16   LDA #$09
00:9D72   8  16   STA $00CF
00:9D75   8  16   STZ $09D1         ; Clear the byte at $09D1 before the lookup.
00:9D78   8  16   JSR $E690         ; Return the offset to the current record in 16-bit X.
00:9D7B   8  16   LDA $A4C5,X       ; Read +$00, the object load set.
00:9D7E   8  16   STA $1F18         ; Publish the selected object set at $1F18.
00:9D81   8  16   LDA $A4C6,X
00:9D84   8  16   STA $1F19         ; Copy +$01 to the tile selector.
00:9D87   8  16   LDA $A4C7,X
00:9D8A   8  16   STA $1F1A         ; Copy +$02 to the palette selector.
00:9D8D   8  16   LDA $A4C8,X
00:9D90   8  16   STA $1F1B         ; Copy +$03 separately without interpreting its bits.
00:9D93   8  16   SEP #$10          ; Restore 8-bit index operations.
00:9D95   8   8   STZ $1F1C         ; Clear the next byte independently of record contents.
```

### 00:9E7A

Enter camera setup from the stage load sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:9E7A   8   8   LDX #$00          ; The one-byte LDX operand establishes the narrow index width here.
00:9E7C   8   8   JSR $87AF         ; Pass X = 0 to the preceding setup helper.
00:9E7F   8   8   JSR $815F         ; Call the setup service at $00:815F before entering the camera loader.
00:9E82   8   8   JSR $E5E2         ; Invoke camera setup, which saves its incoming status.
```

### 00:E690

Resolve the stage directory and then the checkpoint record.

```asm
; Source    M   X   Instruction       Interpretation
00:E690   8  16   REP #$20          ; Use A16 for both offsets. X16 is a caller requirement.
00:E692  16  16   LDA $1FB4         ; Read a word at the checkpoint byte.
00:E695  16  16   AND #$00FF        ; Discard the neighboring high byte before doubling.
00:E698  16  16   ASL A
00:E699  16  16   STA $0000         ; Save twice the checkpoint number in absolute scratch RAM, independent of D.
00:E69C  16  16   LDA $1FAD         ; Read the stage byte and its neighbor.
00:E69F  16  16   AND #$00FF        ; Keep the low byte only. ASL converts the stage number to a word offset.
00:E6A2  16  16   ASL A
00:E6A3  16  16   TAX
00:E6A4  16  16   LDA $A4C5,X       ; Load the byte offset of this stage's list, relative to $06:A4C5.
00:E6A7  16  16   CLC               ; Clear carry for the sum.
00:E6A8  16  16   ADC $0000         ; Add twice the checkpoint number to the list offset.
00:E6AB  16  16   TAX
00:E6AC  16  16   LDA $A4C5,X       ; Read the record offset at that sum. Both lookups use the same base.
00:E6AF  16  16   TAX               ; Return the full offset in X. Stage $04 checkpoint 2 yields $0342.
00:E6B0  16  16   SEP #$20          ; Restore A8 while retaining X16.
00:E6B2   8  16   RTS               ; Return within program bank $00.
```

### 00:E5E2

Install scroll origins and provisional bounds, then apply a write list.

```asm
; Source    M   X   Instruction       Interpretation
00:E5E2   8   8   PHP               ; Save the caller's widths and flags.
00:E5E3   8   8   SEP #$20
00:E5E5   8   8   REP #$10          ; Prepare X16 for resolution and Y16 for the later selector.
00:E5E7   8  16   LDA #$02
00:E5E9   8  16   STA $1E99         ; Default scroll control to $02 before processing any list.
00:E5EC   8  16   JSR $E690         ; Resolve the active record.
00:E5EF   8  16   REP #$20          ; Switch to word loads and stores.
00:E5F1  16  16   LDA $A4CD,X       ; Read camera X at record +$08.
00:E5F4  16  16   STA $1E5D         ; Seed camera X, then its copies at $1E7A and $00B5.
00:E5F7  16  16   STA $1E7A
00:E5FA  16  16   STA $00B5
00:E5FD  16  16   LDA $A4CF,X       ; Read camera Y at +$0A.
00:E600  16  16   STA $1E60         ; Seed camera Y, then $1E7C and $00B7.
00:E603  16  16   STA $1E7C
00:E606  16  16   STA $00B7
00:E609  16  16   STA $1E6A         ; Use this same Y as the effective minimum during entry.
00:E60C  16  16   STA $1E78         ; Use this same Y as the requested minimum too.
00:E60F  16  16   LDA $A4D1,X       ; Read background X at +$0C.
00:E612  16  16   STA $1E9D         ; Copy the X origin to $1E9D, $1EBA and $00B9.
00:E615  16  16   STA $1EBA
00:E618  16  16   STA $00B9
00:E61B  16  16   LDA $A4D3,X       ; Read background Y at +$0E.
00:E61E  16  16   STA $1EA0         ; Copy the Y origin to $1EA0, $1EBC and $00BB.
00:E621  16  16   STA $1EBC
00:E624  16  16   STA $00BB
00:E627  16  16   LDA $A4D5,X       ; Read +$10, the minimum X.
00:E62A  16  16   STA $1E66         ; Install the effective minimum X.
00:E62D  16  16   STA $1E6E         ; Match its requested value.
00:E630  16  16   LDA $A4D7,X       ; Read +$12, the maximum X.
00:E633  16  16   STA $1E68         ; Install the effective maximum X.
00:E636  16  16   STA $1E70         ; Match its requested value.
00:E639  16  16   LDA $A4DB,X       ; Skip +$14 here. Read maximum Y from +$16.
00:E63C  16  16   STA $1E6C         ; Install the effective maximum Y.
00:E63F  16  16   STA $1E7E         ; Match its requested value.
00:E642  16  16   LDA $A4DD,X       ; Read the word labeled forceX by MMXCore.
00:E645  16  16   STA $1EA2         ; Copy it to $1EA2.
00:E648  16  16   LDA $A4DF,X       ; Read forceY.
00:E64B  16  16   STA $1EA4         ; Copy it to $1EA4.
00:E64E  16  16   LDA $A4E1,X       ; The word read overlaps the delay at +$1D.
00:E651  16  16   AND #$00FF        ; Keep only the write-list selector at +$1C.
00:E654  16  16   TAY               ; Pass this byte offset directly in Y.
00:E655  16  16   JSL $01820B       ; Apply the selected list with D temporarily set to zero.
00:E659  16  16   PLP               ; Restore the saved outer status.
```

### 00:E65A

Return to the illustrated narrow caller.

```asm
; Source    M   X   Instruction       Interpretation
00:E65A   8   8   RTS               ; The saved flags came from $00:9E82 on this path.
```

### 00:9CBF

Bind direct page to the player for one spawn call.

```asm
; Source    M   X   Instruction       Interpretation
00:9CBF  16   8   SEP #$20          ; Narrow A before binding the direct page.
00:9CC1   8   8   PHD               ; Save D.
00:9CC2   8   8   PEA $09D8         ; Push the player base $09D8.
00:9CC5   8   8   PLD               ; Install it as D for the long call.
00:9CC6   8   8   JSL $00E65B       ; Read coordinates and two tail bytes into this player.
00:9CCA   8   8   PLD               ; Restore the previous D.
```

### 00:E65B

Install checkpoint coordinates and teleport parameters.

```asm
; Source    M   X   Instruction       Interpretation
00:E65B   8   8   PHP               ; Save status so the same routine can also accept a wider caller.
00:E65C   8   8   SEP #$20
00:E65E   8   8   REP #$10          ; Require 16-bit indices.
00:E660   8  16   JSR $E690         ; Resolve the current checkpoint again.
00:E663   8  16   LDA $A4E2,X       ; Read the delay byte at +$1D. Stage $04 checkpoint 2 gives $12.
00:E666   8  16   STA $64           ; Write the delay to player +$64.
00:E668   8  16   LDA $A4E3,X       ; Read the last byte at +$1E.
00:E66B   8  16   STA $69           ; Write the final byte to player +$69.
00:E66D   8  16   REP #$20          ; Use word copies for integer positions.
00:E66F  16  16   LDA $A4C9,X       ; Read player X at +$04.
00:E672  16  16   STA $05           ; Set the X integer at D+$05 without changing its preceding fraction.
00:E674  16  16   LDA $A4CB,X       ; Read player Y at +$06.
00:E677  16  16   STA $08           ; Set the Y integer at D+$08.
00:E679  16  16   PLP               ; Restore the caller's status.
```

### 00:E67A

Return from the player copy.

```asm
; Source    M   X   Instruction       Interpretation
00:E67A   8   8   RTL               ; Return to $00:9CCA on the illustrated path.
```

### 08:A5DC

Select a teleport handler by substate byte.

```asm
; Source    M   X   Instruction       Interpretation
08:A5DC   8   8   LDX $03           ; Read the player's even substate offset.
08:A5DE   8   8   JMP ($A5E1,X)     ; Dispatch via the three program-bank words at $08:A5E1.
```

### 08:A5E7

Start descent.

```asm
; Source    M   X   Instruction       Interpretation
08:A5E7   8   8   LDA #$02
08:A5E9   8   8   STA $03           ; Select descent substate $02 for the next dispatch.
08:A5EB   8   8   STZ $2B           ; Clear +$2B and +$2C separately.
08:A5ED   8   8   STZ $2C
08:A5EF   8   8   REP #$20          ; Switch to 16-bit velocity writes.
08:A5F1  16   8   STZ $1A           ; Zero horizontal velocity.
08:A5F3  16   8   LDA #$F800
08:A5F6  16   8   STA $1C           ; Store $F800 as signed 8.8 upward velocity, equivalent to eight pixels downward per update.
08:A5F8  16   8   SEP #$20          ; Resume byte operations.
08:A5FA   8   8   LDA $1FB2
08:A5FD   8   8   BNE $08:A605      ; A nonzero $1FB2 skips the optional request.
08:A5FF   8   8   LDA #$10
08:A601   8   8   JSL $008549       ; Submit the optional $10 request.
08:A605   8   8   LDA #$6F
08:A607   8   8   JMP $C65A         ; Select the $6F action through the common helper.
```

### 08:A60A

Count down during descent and transition on contact.

```asm
; Source    M   X   Instruction       Interpretation
08:A60A   8   8   LDA $64           ; Read the checkpoint delay.
08:A60C   8   8   BEQ $08:A610      ; Skip the decrement at zero.
08:A60E   8   8   DEC $64           ; Reduce a positive delay by one.
08:A610   8   8   LDA $5E
08:A612   8   8   BIT #$04          ; Test bit 2 of contact flags.
08:A614   8   8   BEQ $08:A621      ; If clear, follow the normal continuation at $08:A621.
08:A616   8   8   LDA #$04
08:A618   8   8   STA $03           ; Contact selects substate $04.
08:A61A   8   8   STZ $64           ; Discard any remaining delay.
08:A61C   8   8   LDA #$70
08:A61E   8   8   JMP $C65A         ; Select action $70 through the common helper.
```

### 08:A621

Continue the descent path.

```asm
; Source    M   X   Instruction       Interpretation
08:A621   8   8   JMP $C61F         ; Tail-call the continuation without reloading the camera limit.
```

### 08:A624

Choose when to apply the stored minimum Y.

```asm
; Source    M   X   Instruction       Interpretation
08:A624   8   8   LDA $0F           ; Read the current player marker byte.
08:A626   8   8   BPL $08:A62F      ; Wait while its high bit is clear.
08:A628   8   8   JSL $00E67B       ; With bit 7 set, load the separate minimum Y.
08:A62C   8   8   JMP $B9B4         ; Continue at the player handler $08:B9B4.
```

### 00:CF10

Gate the player collision pass before the camera update.

```asm
; Source    M   X   Instruction       Interpretation
00:CF10   8   8   LDA #$80          ; The frame path sets X8 at $00:CE77 and A8 at $00:CE8A. The immediate here is one byte.
00:CF12   8   8   STA $1F2E         ; Set $1F2E to $80 for this pass.
00:CF15   8   8   LDX $1F2B         ; Test the player processing gate.
00:CF18   8   8   BNE $00:CF1E      ; A nonzero byte skips the player collision call.
00:CF1A   8   8   JSL $08C314       ; Check whether the current teleport delay allows world collision.
00:CF1E   8   8   STZ $1F2E         ; Clear $1F2E on both paths.
00:CF21   8   8   LDX $1F2B         ; Reread the gate independently of the checkpoint delay.
00:CF24   8   8   BNE $00:CF2F      ; A nonzero byte also bypasses this camera update group.
00:CF26   8   8   JSR $DDDC         ; Enter the foreground camera update when the gate is clear.
```

### 08:C314

Test the checkpoint delay with D explicitly set to the player.

```asm
; Source    M   X   Instruction       Interpretation
08:C314   8   8   PHD               ; Save the direct page for both exits.
08:C315   8   8   REP #$20          ; Widen A before loading the player address.
08:C317  16   8   LDA #$09D8
08:C31A  16   8   TCD               ; Set D to $09D8.
08:C31B  16   8   SEP #$20          ; Narrow A so the delay test reads only one byte.
08:C31D   8   8   LDA $64           ; Read the delay loaded from record +$1D.
08:C31F   8   8   BNE $08:C325      ; A nonzero delay skips the actor collision solver.
08:C321   8   8   JSL $08CD5E       ; Run the solver when the delay is zero.
08:C325   8   8   PLD               ; Restore the original D.
08:C326   8   8   RTL               ; Return to the common clear at $00:CF1E.
```

### 08:A62F

Wait for the substate marker.

```asm
; Source    M   X   Instruction       Interpretation
08:A62F   8   8   JMP $C65F         ; Tail-call the regular continuation while the high bit is clear.
```

### 00:E67B

Replace the provisional minimum without rewriting camera Y.

```asm
; Source    M   X   Instruction       Interpretation
00:E67B   8   8   PHP               ; Save the caller's status.
00:E67C   8   8   SEP #$20
00:E67E   8   8   REP #$10          ; Use 16-bit indices for another lookup.
00:E680   8  16   JSR $E690         ; Resolve using the current stage and checkpoint bytes.
00:E683   8  16   REP #$20          ; Read the result as a word.
00:E685  16  16   LDA $A4D9,X       ; Read the deferred minimum Y at record +$14.
00:E688  16  16   STA $1E6A         ; Replace the effective minimum Y.
00:E68B  16  16   STA $1E78         ; Replace the requested minimum Y.
00:E68E  16  16   PLP               ; Restore the caller's status.
```

### 00:E68F

Return after updating the two limits.

```asm
; Source    M   X   Instruction       Interpretation
00:E68F   8   8   RTL               ; Return to $08:A62C on the marked path.
```

### 01:820B

Bridge the camera call to the local list interpreter.

```asm
; Source    M   X   Instruction       Interpretation
01:820B  16  16   JSR $820F         ; Enter with A16 and Y16. The interpreter saves and restores the widths.
01:820E  16  16   RTL               ; Return to the camera setup routine.
```

### 01:820F

Read groups of fixed-width writes until a zero group count.

```asm
; Source    M   X   Instruction       Interpretation
01:820F  16  16   PHD               ; Save D before using scratch addresses in page zero.
01:8210  16  16   PHP               ; Save flags and register widths.
01:8211  16  16   REP #$20
01:8213  16  16   LDA #$0000
01:8216  16  16   TCD               ; Set D to zero.
01:8217  16  16   SEP #$30          ; Use 8-bit counters, stream offsets and data writes.
01:8219   8   8   LDA $A423,Y       ; Y is already a byte offset into the word table at $06:A423.
01:821C   8   8   STA $10           ; Copy the low pointer byte.
01:821E   8   8   LDA $A424,Y
01:8221   8   8   STA $11           ; Copy the high pointer byte. Indirection retains DBR $06.
01:8223   8   8   LDY #$00          ; Restart Y at the start of this list.
01:8225   8   8   LDA ($10),Y       ; Read the number of destinations in this group.
01:8227   8   8   BEQ $01:8253      ; Zero terminates the entire list.
01:8229   8   8   INY
01:822A   8   8   STA $00           ; Store the remaining destination count.
01:822C   8   8   LDA ($10),Y       ; Read the shared number of bytes per destination.
01:822E   8   8   INY
01:822F   8   8   STA $02           ; Cache this count for each destination in the group.
01:8231   8   8   LDA ($10),Y       ; Read a little-endian destination address.
01:8233   8   8   INY
01:8234   8   8   STA $14
01:8236   8   8   LDA ($10),Y
01:8238   8   8   INY
01:8239   8   8   STA $15           ; Finish building the indirect write pointer.
01:823B   8   8   LDX $02           ; Reload the per-destination length.
01:823D   8   8   LDA ($10),Y       ; Read one payload byte.
01:823F   8   8   INY
01:8240   8   8   STA ($14)         ; Write to the selected destination. The checkpoint lists target $1E99.
01:8242   8   8   DEX
01:8243   8   8   BEQ $01:824D      ; After the final byte skip the pointer increment.
01:8245   8   8   REP #$20          ; Use A16 for a word-sized pointer increment.
01:8247  16   8   INC $14           ; Advance the indirect destination by one.
01:8249  16   8   SEP #$20
01:824B   8   8   BRA $01:823D      ; Continue copying this destination's remaining bytes.
```

### 01:824D

Consume another destination or the next group.

```asm
; Source    M   X   Instruction       Interpretation
01:824D   8   8   DEC $00           ; Consume one destination in the current group.
01:824F   8   8   BNE $01:8231      ; More destinations reuse the current width.
01:8251   8   8   BRA $01:8225      ; Read another group count.
```

### 01:8253

Restore the status saved at interpreter entry.

```asm
; Source    M   X   Instruction       Interpretation
01:8253   8   8   PLP               ; On this camera entry path both widths return to 16 bits.
```

### 01:8254

Return from the local interpreter.

```asm
; Source    M   X   Instruction       Interpretation
01:8254  16  16   PLD               ; Restore the caller's direct page.
01:8255  16  16   RTS               ; Return to the long-call bridge.
```

## Sources

- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `MegaEDXCore/Research/mmx2-usa-runtime.json`
- `MegaEDXCore/Research/mmx2-flame-stag.json`
- `EnemyExtractor/Cpu65816.cs`

## Open questions

- The 13 stage offsets and 63 record references describe the local table layout. No index bounds checks appear in the resolver. Physically present records need not all be reachable through ordinary play.
- The fourth selector, player +$69 and the downstream meaning of the scroll control values require separate consumer traces. The static calls establish the order of writes on these paths, without measuring update timing or proving scene parity.
