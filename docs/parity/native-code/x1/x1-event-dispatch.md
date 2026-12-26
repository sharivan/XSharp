# X1 — Type 2 slot dispatch, retirement and camera admission

X1 USA 1.0, headerless SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. The gameplay path at $80:9116 runs the controller scheduler before the camera event scan at $80:9119. Both type 2 loops walk sixteen 16-byte slots in ascending address order. Dispatch tests only the activity byte. A nonzero $1F18 limits dispatch to activity bytes with bit 7 set. Both loops call a program-bank word table with byte indexes, even after a handler returns with wide indexes. Allocation instead checks the first word of each slot with 16-bit X and A. The column reader marks a placement only after a successful reservation. Full capacity skips that attempt and leaves the placement available to a future scan. The rearming exit clears a linked WRAM occupancy byte before releasing the record. Direct release skips that clear. All 35 directory words and JSL/RTS veneers matched the pinned inventory, resolving to 30 distinct handlers. Parsing the 13 stage streams independently reproduced all 417 ordered type 2 placements for 26 IDs. The checked cold preloads allocate 146 slots across 44 checkpoint starts. Stage $01 reaches water through a short-slot handler before the first general type 2 pass. Stage $06 can admit the lighting controller and its first Hotarion at camera X 32 and 1248 on separate horizontal crossings.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Global low RAM | $1F18 | 1 | Independent type 2 pass selector. Zero dispatches nonzero activity bytes. Any other value requires activity bit 7. | `80:D2A0`, `80:D2A3`, `80:D2A5`, `80:D2AA` |
| Slot pool at $00:1D08 | +$00 | 256 | Sixteen contiguous 16-byte records, ending at $1E08 exclusive. Allocation uses X as an address. Dispatch keeps the address in D and uses X for the doubled event ID. | `80:D3B3`, `80:D3B6`, `80:D3C7`, `80:D3CA`, `80:D3D4`, `80:D3EB`, `82:8309`, `82:8317` |
| Type 2 slot | +$00 | 1 | Activity byte. The camera reader increments zero to one after copying the payload. The restricted pass tests bit 7. | `80:DDA0`, `80:D3B9`, `80:D3BB`, `80:D3DA`, `80:D3DC` |
| Type 2 slot | +$00 | 2 | First word includes the activity and first local phase bytes. Allocation requires both bytes zero. A zero activity byte with a nonzero phase is neither dispatchable nor free. | `82:830C`, `82:830F`, `82:839A` |
| Type 2 slot | +$02 | 2 | Two further local state bytes reset on either release route. | `82:839C` |
| Type 2 slot | +$0A | 1 | Unsigned event ID used directly by both loops. IDs $00 through $22 cover the 35 reviewed directory words. | `80:DD8A`, `80:D3BD`, `80:D3DE` |
| Type 2 slot | +$0C | 2 | Offset of the occupancy byte in bank $7E. A zero link suppresses the external clear. Release leaves this word unchanged. | `80:DDA7`, `82:838B`, `82:838D`, `82:8394` |
| Type 2 slot | +$0E | 2 | Trailing word zeroed together with local state on release. | `82:839E` |
| Global low RAM | $1F7A | 1 | Stage number used to select the original event stream through a two-byte ROM offset. | `80:DB96`, `80:DB99`, `80:DB9D` |
| Stage stream in bank $85 | Record +$00 | 7 | Header byte, little-endian integer Y, event ID, parameter and packed integer X. Bits 0 through 4 of the last byte supply high X. Its bit 7 ends the current column. The original stream has a column byte before each group. | `80:DBDF`, `80:DBE1`, `80:DBEA`, `80:DC22`, `80:DC26`, `80:DD52`, `80:DD8A`, `80:DD90`, `80:DD9B` |
| WRAM bank $7E | $F800 | 514 | 257 little-endian row offsets including the sentinel at $FA00. The pair at indices k and k+1 bounds column k. Identical adjacent values represent an empty column. | `80:DBA2`, `80:DBC9`, `80:DC39`, `80:DC43`, `80:DD0C`, `80:DD11`, `80:DD19` |
| WRAM bank $7E | $FA02 | 1024 | Workspace cleared by the conditional setup pass. Rows are five bytes each. The largest of the 13 parsed streams uses 156 rows, or 780 bytes. The clear span alone does not impose an allocator bound. | `80:DB78`, `80:DB7B`, `80:DBA7`, `80:DC0E`, `80:DC15` |
| WRAM placement row | +$00 | 1 | Occupancy marker. A rebuild retains $87. A nonzero byte prevents admission. Successful camera admission writes one. Rearming clears this byte via the link in the slot. | `80:DC00`, `80:DC03`, `80:DC08`, `80:DD41`, `80:DD75`, `82:8394` |
| WRAM placement row | +$01 | 2 | Cached integer Y coordinate used for the unsigned band test before reading the ROM record. | `80:DC0E`, `80:DD29`, `80:DD2C`, `80:DDBC` |
| WRAM placement row | +$03 | 2 | Little-endian source record offset in bank $85. It points to the header byte, not to the column byte. | `80:DBDF`, `80:DC15`, `80:DD45`, `80:DD47` |
| Global low RAM | $1F20 | 1 | Source of the threshold byte. The scan shifts it left four bits before using it. | `80:DC51`, `80:DC58` |
| Global low RAM | $1FFE | 1 | Header threshold compared unsigned to source header masked by $F8. All 417 type 2 source headers in the 13 parsed streams were $02, so the masked value is zero. | `80:DC58`, `80:DD54`, `80:DD56`, `80:DD59`, `80:DD5B` |
| Camera scan scratch, D = 0 | $00 | 2 | Horizontal pixel sample. The reader aligns it to a 32-pixel column and rejects aligned values outside 0 through $1FE0. | `80:DC7B`, `80:DC95`, `80:DCD7`, `80:DCE7`, `80:DCFA`, `80:DCFF` |
| Camera scan scratch, D = 0 | $02 | 2 | Inclusive band top in pixels. Membership uses unsigned word subtraction from the row's cached Y. | `80:DC9E`, `80:DCB9`, `80:DCC9`, `80:DD2C`, `80:DDBF` |
| Camera scan scratch, D = 0 | $04 | 2 | Band height in pixels, 288 for horizontal entry or 32 for a vertical strip. The upper end is excluded. | `80:DCA3`, `80:DCBE`, `80:DCCE`, `80:DD2E`, `80:DDC1` |
| Camera scan scratch, D = 0 | $10 | 2 | Directory pointer during lookup, then exclusive end offset of the WRAM rows for one column. | `80:DD0F`, `80:DD1B`, `80:DD22`, `80:DDB5` |
| Camera scan scratch, D = 0 | $14 | 2 | Current row offset in WRAM bank $7E, copied to slot +$0C when admitted. | `80:DD13`, `80:DD38`, `80:DD75`, `80:DDA5`, `80:DDA7`, `80:DDB3` |
| Camera scan scratch, D = 0 | $18 | 2 | Original ROM record offset, read from the cached row and dereferenced under DB = $85. | `80:DD47`, `80:DD52`, `80:DD5F`, `80:DD7B`, `80:DD99` |
| Type 2 slot | +$05 | 2 | Initial integer X in pixels from the low 13 bits of source bytes five and six. The payload can later be repurposed by a handler. | `80:DD96`, `80:DD9B`, `80:DD9D` |
| Type 2 slot | +$08 | 2 | Initial integer Y in pixels from source bytes one and two. Slot +$07 is untouched by the row copy. | `80:DD7E`, `80:DD84` |
| Type 2 slot | +$0B | 1 | Initial per-event parameter read from source byte four. Its interpretation depends on the selected handler. | `80:DD8D`, `80:DD90` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:9117` | `03 D2` | `80` | `80:D203` | `80:9116` | Main scheduler called before camera admission on this path. |
| `80:911A` | `4C DC` | `80` | `80:DC4C` | `80:9119` | Camera admission follows the actor update on the same path. |
| `80:D299` | `80 D3` | `80` | `80:D380` | `80:D298` | Preceding restricted effect scan, whose exit forces narrow indexes. |
| `80:D29E` | `5B D3` | `80` | `80:D35B` | `80:D29D` | Preceding ordinary effect scan, whose exit forces narrow indexes. |
| `80:D2A6` | `D2 D3` | `80` | `80:D3D2` | `80:D2A5` | Nonzero $1F18 selects the restricted scan. |
| `80:D2AB` | `B1 D3` | `80` | `80:D3B1` | `80:D2AA` | Zero $1F18 selects the ordinary scan. |
| `80:D2AE` | `D3 D2` | `80` | `80:D2D3` | `80:D2AD` | Separate scan after the type 2 loop. |
| `80:90BE` | `70 DB` | `80` | `80:DB70` | `80:90BD` | Optional clear of the placement workspace. |
| `80:90C1` | `B4 9D` | `80` | `80:9DB4` | `80:90C0` | Stage setup with a tail jump to the row builder. |
| `80:9E7C` | `87 DB` | `80` | `80:DB87` | `80:9E7B` | Jump to the stage column and row builder. |
| `85:82C2` | `E2 82` | `85` | `85:82E2` | `80:DB9D` | Stage 00. The stream reproduced 20 type 2 rows. |
| `85:82C8` | `0B 8A` | `85` | `85:8A0B` | `80:DB9D` | Stage 03, byte offset six in the bank $85 table. The stream has 156 original rows including 38 type 2 rows. |
| `85:82DA` | `6D A5` | `85` | `85:A56D` | `80:DB9D` | Stage 12 decimal, byte offset $18. Five original rows include two type 2 placements. |
| `80:DCA6` | `F1 DC` | `80` | `80:DCF1` | `80:DCA5` | Full-height entering column. |
| `80:DCDF` | `F1 DC` | `80` | `80:DCF1` | `80:DCDE` | One call for each column in the vertical strip. |
| `80:DD67` | `AC 82 82` | encoded | `82:82AC` | `80:DD66` | Long call into the pool allocator directory with X equal to twice the low type nibble. |
| `82:82B5` | `07 83` | `82` | `82:8307` | `82:82AE` | Type 2 allocator word at $82:82B1 + 4. The JMP shares the caller's long return. |
| `80:F5B0` | `F6 F5` | `80` | `80:F5F6` | `80:D3C1` | ID $00. Both scans index this bank $80 word with byte offset $00. Its five-byte target is a JSL followed by RTS. |
| `80:F5B2` | `FB F5` | `80` | `80:F5FB` | `80:D3C1` | ID $01. Both scans index this bank $80 word with byte offset $02. Its five-byte target is a JSL followed by RTS. |
| `80:F5B4` | `00 F6` | `80` | `80:F600` | `80:D3C1` | ID $02. Both scans index this bank $80 word with byte offset $04. Its five-byte target is a JSL followed by RTS. |
| `80:F5B6` | `05 F6` | `80` | `80:F605` | `80:D3C1` | ID $03. Both scans index this bank $80 word with byte offset $06. Its five-byte target is a JSL followed by RTS. |
| `80:F5B8` | `0A F6` | `80` | `80:F60A` | `80:D3C1` | ID $04. Both scans index this bank $80 word with byte offset $08. Its five-byte target is a JSL followed by RTS. |
| `80:F5BA` | `0F F6` | `80` | `80:F60F` | `80:D3C1` | ID $05. Both scans index this bank $80 word with byte offset $0A. Its five-byte target is a JSL followed by RTS. |
| `80:F5BC` | `14 F6` | `80` | `80:F614` | `80:D3C1` | ID $06. Both scans index this bank $80 word with byte offset $0C. Its five-byte target is a JSL followed by RTS. |
| `80:F5BE` | `19 F6` | `80` | `80:F619` | `80:D3C1` | ID $07. Both scans index this bank $80 word with byte offset $0E. Its five-byte target is a JSL followed by RTS. |
| `80:F5C0` | `1E F6` | `80` | `80:F61E` | `80:D3C1` | ID $08. Both scans index this bank $80 word with byte offset $10. Its five-byte target is a JSL followed by RTS. |
| `80:F5C2` | `23 F6` | `80` | `80:F623` | `80:D3C1` | ID $09. Both scans index this bank $80 word with byte offset $12. Its five-byte target is a JSL followed by RTS. |
| `80:F5C4` | `28 F6` | `80` | `80:F628` | `80:D3C1` | ID $0A. Both scans index this bank $80 word with byte offset $14. Its five-byte target is a JSL followed by RTS. |
| `80:F5C6` | `2D F6` | `80` | `80:F62D` | `80:D3C1` | ID $0B. Both scans index this bank $80 word with byte offset $16. Its five-byte target is a JSL followed by RTS. |
| `80:F5C8` | `32 F6` | `80` | `80:F632` | `80:D3C1` | ID $0C. Both scans index this bank $80 word with byte offset $18. Its five-byte target is a JSL followed by RTS. |
| `80:F5CA` | `37 F6` | `80` | `80:F637` | `80:D3C1` | ID $0D. Both scans index this bank $80 word with byte offset $1A. Its five-byte target is a JSL followed by RTS. |
| `80:F5CC` | `3C F6` | `80` | `80:F63C` | `80:D3C1` | ID $0E. Both scans index this bank $80 word with byte offset $1C. Its five-byte target is a JSL followed by RTS. |
| `80:F5CE` | `41 F6` | `80` | `80:F641` | `80:D3C1` | ID $0F. Both scans index this bank $80 word with byte offset $1E. Its five-byte target is a JSL followed by RTS. |
| `80:F5D0` | `46 F6` | `80` | `80:F646` | `80:D3C1` | ID $10. Both scans index this bank $80 word with byte offset $20. Its five-byte target is a JSL followed by RTS. |
| `80:F5D2` | `4B F6` | `80` | `80:F64B` | `80:D3C1` | ID $11. Both scans index this bank $80 word with byte offset $22. Its five-byte target is a JSL followed by RTS. |
| `80:F5D4` | `50 F6` | `80` | `80:F650` | `80:D3C1` | ID $12. Both scans index this bank $80 word with byte offset $24. Its five-byte target is a JSL followed by RTS. |
| `80:F5D6` | `55 F6` | `80` | `80:F655` | `80:D3C1` | ID $13. Both scans index this bank $80 word with byte offset $26. Its five-byte target is a JSL followed by RTS. |
| `80:F5D8` | `5A F6` | `80` | `80:F65A` | `80:D3C1` | ID $14. Both scans index this bank $80 word with byte offset $28. Its five-byte target is a JSL followed by RTS. |
| `80:F5DA` | `5F F6` | `80` | `80:F65F` | `80:D3C1` | ID $15. Both scans index this bank $80 word with byte offset $2A. Its five-byte target is a JSL followed by RTS. |
| `80:F5DC` | `64 F6` | `80` | `80:F664` | `80:D3C1` | ID $16. Both scans index this bank $80 word with byte offset $2C. Its five-byte target is a JSL followed by RTS. |
| `80:F5DE` | `69 F6` | `80` | `80:F669` | `80:D3C1` | ID $17. Both scans index this bank $80 word with byte offset $2E. Its five-byte target is a JSL followed by RTS. |
| `80:F5E0` | `6E F6` | `80` | `80:F66E` | `80:D3C1` | ID $18. Both scans index this bank $80 word with byte offset $30. Its five-byte target is a JSL followed by RTS. |
| `80:F5E2` | `73 F6` | `80` | `80:F673` | `80:D3C1` | ID $19. Both scans index this bank $80 word with byte offset $32. Its five-byte target is a JSL followed by RTS. |
| `80:F5E4` | `78 F6` | `80` | `80:F678` | `80:D3C1` | ID $1A. Both scans index this bank $80 word with byte offset $34. Its five-byte target is a JSL followed by RTS. |
| `80:F5E6` | `7D F6` | `80` | `80:F67D` | `80:D3C1` | ID $1B. Both scans index this bank $80 word with byte offset $36. Its five-byte target is a JSL followed by RTS. |
| `80:F5E8` | `82 F6` | `80` | `80:F682` | `80:D3C1` | ID $1C. Both scans index this bank $80 word with byte offset $38. Its five-byte target is a JSL followed by RTS. |
| `80:F5EA` | `87 F6` | `80` | `80:F687` | `80:D3C1` | ID $1D. Both scans index this bank $80 word with byte offset $3A. Its five-byte target is a JSL followed by RTS. |
| `80:F5EC` | `8C F6` | `80` | `80:F68C` | `80:D3C1` | ID $1E. Both scans index this bank $80 word with byte offset $3C. Its five-byte target is a JSL followed by RTS. |
| `80:F5EE` | `91 F6` | `80` | `80:F691` | `80:D3C1` | ID $1F. Both scans index this bank $80 word with byte offset $3E. Its five-byte target is a JSL followed by RTS. |
| `80:F5F0` | `96 F6` | `80` | `80:F696` | `80:D3C1` | ID $20. Both scans index this bank $80 word with byte offset $40. Its five-byte target is a JSL followed by RTS. |
| `80:F5F2` | `9B F6` | `80` | `80:F69B` | `80:D3C1` | ID $21. Both scans index this bank $80 word with byte offset $42. Its five-byte target is a JSL followed by RTS. |
| `80:F5F4` | `A0 F6` | `80` | `80:F6A0` | `80:D3E2` | ID $22. Both scans index this bank $80 word with byte offset $44. Its five-byte target is a JSL followed by RTS. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:9112

Ordering on the gameplay branch that passes the $1F24 check at $80:9110.

```asm
; Source    M   X   Instruction       Interpretation
80:9112   8   8   JSL $849086       ; This call preserves status with PHP at $84:9086 and PLP at $84:909E.
80:9116   8   8   JSR $D203         ; Enter the actor scheduler, including type 2 dispatch and any handler-directed retirement.
80:9119   8   8   JSR $DC4C         ; Read newly exposed camera bands only after the scheduler returns. Freed records are now available.
```

### 80:D203

Preserve the scheduler caller's status and direct page before selecting slot records.

```asm
; Source    M   X   Instruction       Interpretation
80:D203   8   8   PHP               ; Save status for $80:D2B1.
80:D204   8   8   PHD               ; Save the caller's direct page. During dispatch, D becomes the base of a slot.
80:D205   8   8   REP #$20
80:D207  16   8   SEP #$10          ; Begin with byte indexes. Further pool-specific loops reset both widths.
```

### 80:D285

Run the optional camera calls and choose the small-effect pass before type 2 events.

```asm
; Source    M   X   Instruction       Interpretation
80:D285   8   8   LDX $1F19
80:D288   8   8   BNE $80:D293      ; When $1F19 is nonzero the camera calls are skipped. Type 2 dispatch still follows the effect pass.
80:D28A   8   8   JSR $DDF1         ; Run the camera controller under its own saved status.
80:D28D   8   8   JSR $D55D         ; The intermediate adjustment routine returns through SEP #$30 at $80:D582.
80:D290   8   8   JSR $DEF1         ; The next controller preserves caller status with PHP and PLP.
80:D293   8   8   LDX $1F17         ; $1F17 selects the preceding effect pool, separately from $1F18.
80:D296   8   8   BEQ $80:D29D      ; Zero calls the ordinary effect scan.
80:D298   8   8   JSR $D380         ; The alternate effect scan ends with SEP #$30 at $80:D3AE.
80:D29B   8   8   BRA $80:D2A0      ; Join the common type 2 selector.
```

### 80:D29D

Select exactly one type 2 pass with byte X.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; The ordinary effect scan returns through SEP #$30 at $80:D37D. A newly requested short effect from the later type 2 pass has already missed this sweep.
80:D2A0   8   8   LDX $1F18         ; Both effect paths leave X 8-bit. Read only $1F18, excluding the independent byte at $1F19.
80:D2A3   8   8   BEQ $80:D2AA      ; Zero selects the ordinary activity test.
80:D2A5   8   8   JSR $D3D2         ; Any nonzero value calls the bit-7-only pass.
80:D2A8   8   8   BRA $80:D2AD      ; Do not run the ordinary pass as well.
```

### 80:D2AA

Run the ordinary pass or join from the restricted one, then restore the scheduler context.

```asm
; Source    M   X   Instruction       Interpretation
80:D2AA   8   8   JSR $D3B1         ; Call the ordinary loop for all nonzero activity bytes. Stage $06 therefore visits the $3A effect before the $21 owner on the next ordinary sweep.
80:D2AD   8   8   JSR $D2D3         ; Both loops return with byte registers. The next scan starts at $0C38 and is separate from type 2.
80:D2B0   8   8   PLD               ; Restore the caller's D after all the selected pools have run.
80:D2B1   8   8   PLP               ; Restore the saved processor status.
```

### 80:D2B2

Return on the reviewed gameplay path.

```asm
; Source    M   X   Instruction       Interpretation
80:D2B2   8   8   RTS               ; Resume at $80:9119 for the camera scan on this call site.
```

### 80:D3B1

Ordinary scan. D is the cursor and X holds the event table index only during dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D3B1   8   8   REP #$20          ; Widen A to load the record address.
80:D3B3  16   8   LDA #$1D08        ; Start at the first 16-byte slot.
80:D3B6  16   8   TCD               ; Set D to this slot on every iteration.
80:D3B7  16   8   SEP #$30          ; Force A, X and Y to 8 bits even if a previous handler left X wide.
80:D3B9   8   8   LDA $00           ; Read just the first byte. A nonzero phase at +$01 does not activate an empty slot.
80:D3BB   8   8   BEQ $80:D3C4      ; Zero skips the table call.
80:D3BD   8   8   LDA $0A           ; Load the event ID from the slot, independently of its phase.
80:D3BF   8   8   ASL A             ; Double the ID in byte A to form the little-endian word offset.
80:D3C0   8   8   TAX               ; X is the doubled offset, not the slot address.
80:D3C1   8   8   JSR ($F5B0,X)     ; Use a word from program bank $80 at $F5B0 + X. The selected veneer executes JSL and then RTS to $D3C4.
```

### 80:D3C4

Advance the ordinary cursor without relying on the handler's X register.

```asm
; Source    M   X   Instruction       Interpretation
80:D3C4   8   8   REP #$21          ; Widen A and clear carry. This join also accepts a 16-bit X after a handler returns.
80:D3C6  16   8   TDC               ; Recover the current base from D.
80:D3C7  16   8   ADC #$0010        ; Advance by $10, without compacting the pool.
80:D3CA  16   8   CMP #$1E08        ; The last valid base is $1DF8. The exclusive limit is $1E08.
80:D3CD  16   8   BCC $80:D3B6      ; Continue while below the limit. The next TCD and SEP prepare the next slot.
80:D3CF  16   8   SEP #$30          ; Return to the scheduler with both widths narrow.
80:D3D1   8   8   RTS
```

### 80:D3D2

Restricted scan. The slot geometry and table are unchanged.

```asm
; Source    M   X   Instruction       Interpretation
80:D3D2   8   8   REP #$20
80:D3D4  16   8   LDA #$1D08        ; Use the same start address as the ordinary scan.
80:D3D7  16   8   TCD               ; Replace the direct page with the next record address.
80:D3D8  16   8   SEP #$30          ; Reassert byte widths before reading activity and ID.
80:D3DA   8   8   LDA $00           ; Load the activity byte, setting N from bit 7.
80:D3DC   8   8   BPL $80:D3E5      ; Skip $00 through $7F. A newly streamed activity value of one is therefore skipped.
80:D3DE   8   8   LDA $0A           ; Read the ID only for records whose activity byte has bit 7 set.
80:D3E0   8   8   ASL A             ; Double the byte for the program-bank pointer table.
80:D3E1   8   8   TAX
80:D3E2   8   8   JSR ($F5B0,X)     ; Dispatch through the same 35 documented words with 8-bit X.
```

### 80:D3E5

Advance the restricted cursor. No draw fallback or flag update occurs on a skipped record.

```asm
; Source    M   X   Instruction       Interpretation
80:D3E5   8   8   REP #$21          ; Widen A and clear carry, allowing either returning index width.
80:D3E7  16   8   TDC               ; Use the current direct page, regardless of the handler's final X.
80:D3E8  16   8   ADC #$0010        ; Step by the same 16 bytes.
80:D3EB  16   8   CMP #$1E08        ; Check the exclusive end of the same 256-byte pool.
80:D3EE  16   8   BCC $80:D3D7      ; Keep scanning in ascending order.
80:D3F0  16   8   SEP #$30          ; Restore byte widths before RTS.
80:D3F2   8   8   RTS
```

### 82:8387

Rearm the linked placement before clearing the slot. The entry itself forces the required widths.

```asm
; Source    M   X   Instruction       Interpretation
82:8387   8   8   SEP #$20          ; Use byte A for the occupancy marker.
82:8389   8   8   REP #$10          ; Use word indexes for the full WRAM offset.
82:838B   8  16   LDX $0C           ; Load the slot's link to its five-byte placement row.
82:838D   8  16   BEQ $82:8398      ; A null link bypasses the memory write and still releases the record.
82:838F   8  16   PHB               ; Save the current data bank.
82:8390   8  16   LDA #$7E
82:8392   8  16   PHA
82:8393   8  16   PLB               ; Select bank $7E for the linked row.
82:8394   8  16   STZ $0000,X       ; Clear exactly the first byte at $7E:X. The adjacent cached Y word remains intact.
82:8397   8  16   PLB               ; Restore the caller's data bank before clearing slot state.
```

### 82:8398

Common release path. Entering directly here consumes the slot without rearming a linked row.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8  16   REP #$20          ; Widen A so each clear affects two bytes. X stays wide on the $8387 route.
82:839A  16  16   STZ $00           ; Clear the first word, making the record eligible for the allocator.
82:839C  16  16   STZ $02           ; Clear +$02 and +$03.
82:839E  16  16   STZ $0E           ; Clear +$0E and +$0F. This routine does not clear coordinates, ID, parameter or link.
82:83A0  16  16   SEP #$20          ; Narrow only A. The rearming entry returns with 16-bit indexes.
82:83A2   8  16   RTL               ; A tail call to this helper returns to the original long caller.
```

### 80:90B2

One setup route conditionally clears occupancy storage before loading the stage.

```asm
; Source    M   X   Instruction       Interpretation
80:90B2   8   8   LDX $3C
80:90B4   8   8   BNE $80:90DB      ; Skip this initialization when the setup latch is already nonzero.
80:90B6   8   8   INC $3C           ; Advance the latch before acting.
80:90B8   8   8   LDA $1F82
80:90BB   8   8   BNE $80:90C0      ; A nonzero $1F82 bypasses the bulk clear on this route.
80:90BD   8   8   JSR $DB70         ; Clear the WRAM row area in 16-bit stores.
80:90C0   8   8   JSR $9DB4         ; Call stage setup. Its tail at $80:9E7B enters the index builder.
```

### 80:DB70

Optional bulk clear of the placement workspace.

```asm
; Source    M   X   Instruction       Interpretation
80:DB70   8   8   PHB
80:DB71   8   8   PHD
80:DB72   8   8   LDA #$7E
80:DB74   8   8   PHA
80:DB75   8   8   PLB               ; Use data bank $7E.
80:DB76   8   8   REP #$30          ; Widen the accumulator and the indexes.
80:DB78  16  16   LDX #$03FE        ; Start at even displacement $03FE.
80:DB7B  16  16   STZ $FA02,X       ; Clear a word at a time from $7E:FE00 down to $7E:FA02 inclusive.
80:DB7E  16  16   DEX
80:DB7F  16  16   DEX
80:DB80  16  16   BPL $80:DB7B      ; Repeat after stepping down by two bytes until X underflows.
80:DB82  16  16   SEP #$30          ; Narrow both widths and restore D and DB.
80:DB84   8   8   PLD
80:DB85   8   8   PLB
80:DB86   8   8   RTS
```

### 80:9E7B

Stage setup tail call.

```asm
; Source    M   X   Instruction       Interpretation
80:9E7B   8   8   JMP $DB87         ; Jump to the builder in bank $80. Its RTS returns to the caller of setup.
```

### 80:DB87

Build a WRAM column directory and a five-byte row per seven-byte stage record.

```asm
; Source    M   X   Instruction       Interpretation
80:DB87   8   8   PHB               ; Preserve the caller's bank, direct page and processor status.
80:DB88   8   8   PHD
80:DB89   8   8   PHP
80:DB8A   8   8   REP #$20
80:DB8C  16   8   LDA #$0000
80:DB8F  16   8   TCD               ; Set D to zero for temporary pointers.
80:DB90  16   8   SEP #$30          ; Read the stage as one byte.
80:DB92   8   8   LDA #$85
80:DB94   8   8   PHA
80:DB95   8   8   PLB               ; Select ROM bank $85 for the stage streams.
80:DB96   8   8   LDA $1F7A         ; Load the stage number.
80:DB99   8   8   ASL A             ; Double it for 16-bit stage pointers.
80:DB9A   8   8   TAX
80:DB9B   8   8   REP #$20
80:DB9D  16   8   LDA $82C2,X       ; Read the start word from $85:82C2 + 2 * stage.
80:DBA0  16   8   STA $10           ; Install the source cursor in zero-page scratch.
80:DBA2  16   8   LDA #$F800
80:DBA5  16   8   STA $14           ; Set the directory write cursor to $F800.
80:DBA7  16   8   LDA #$FA02
80:DBAA  16   8   STA $18           ; Set the row write cursor to $FA02.
80:DBAC  16   8   STZ $00
80:DBAE  16   8   DEC $00           ; Seed the previous column with $FFFF.
80:DBB0  16   8   REP #$30          ; Use 16-bit X for the original ROM record address.
80:DBB2  16  16   LDA ($10)         ; Read the next column byte and discard the neighboring byte.
80:DBB4  16  16   AND #$00FF
80:DBB7  16  16   STA $02
80:DBB9  16  16   INC $10           ; Move past the column byte.
80:DBBB  16  16   CMP $00
80:DBBD  16  16   BEQ $80:DC2D      ; A repeated column terminates the stream and starts sentinel filling.
80:DBBF  16  16   SEP #$20
80:DBC1   8  16   LDA #$7E
80:DBC3   8  16   PHA
80:DBC4   8  16   PLB               ; Select WRAM for the column directory.
80:DBC5   8  16   REP #$20
80:DBC7  16  16   LDA $18
80:DBC9  16  16   STA ($14)         ; Point this column at the current row cursor, repeating for intervening empty columns.
80:DBCB  16  16   INC $14
80:DBCD  16  16   INC $14
80:DBCF  16  16   INC $00           ; Advance the column number after each pointer word.
80:DBD1  16  16   LDA $00
80:DBD3  16  16   CMP $02
80:DBD5  16  16   BNE $80:DBC7      ; Stop after writing the new column's entry.
80:DBD7  16  16   SEP #$20
80:DBD9   8  16   LDA #$85
80:DBDB   8  16   PHA
80:DBDC   8  16   PLB               ; Restore bank $85 for the next original record.
80:DBDD   8  16   REP #$20
80:DBDF  16  16   LDX $10           ; Save the record's original 16-bit source offset in X.
80:DBE1  16  16   LDA ($10)
80:DBE3  16  16   AND #$00FF
80:DBE6  16  16   STA $04           ; Cache the low header byte.
80:DBE8  16  16   INC $10
80:DBEA  16  16   LDA ($10)
80:DBEC  16  16   STA $06           ; Cache the two-byte Y coordinate read at source +1.
80:DBEE  16  16   INC $10
80:DBF0  16  16   INC $10
80:DBF2  16  16   PHB               ; Preserve the source bank across the WRAM row write.
80:DBF3  16  16   SEP #$20
80:DBF5   8  16   LDA #$7E
80:DBF7   8  16   PHA
80:DBF8   8  16   PLB               ; Use bank $7E for row storage.
80:DBF9   8  16   REP #$20
80:DBFB  16  16   LDA ($18)
80:DBFD  16  16   AND #$00FF        ; Isolate the existing occupancy marker.
80:DC00  16  16   CMP #$0087
80:DC03  16  16   BEQ $80:DC0A      ; If the marker is $87, retain it while refreshing the rest of the row.
80:DC05  16  16   LDA #$0000
80:DC08  16  16   STA ($18)         ; Otherwise clear the marker and the next byte. The following word write immediately replaces that next byte.
80:DC0A  16  16   INC $18
80:DC0C  16  16   LDA $06
80:DC0E  16  16   STA ($18)         ; Store cached Y at row +1.
80:DC10  16  16   INC $18
80:DC12  16  16   INC $18
80:DC14  16  16   TXA
80:DC15  16  16   STA ($18)         ; Store the original record offset at row +3.
80:DC17  16  16   INC $18
80:DC19  16  16   INC $18           ; The row cursor has advanced by five bytes in total.
80:DC1B  16  16   PLB               ; Return to bank $85.
80:DC1C  16  16   INC $10
80:DC1E  16  16   INC $10
80:DC20  16  16   INC $10
80:DC22  16  16   LDA ($10)         ; Read the high X byte at source +6.
80:DC24  16  16   INC $10           ; Advance to the next record or column byte.
80:DC26  16  16   AND #$0080        ; Bit 7 terminates this column's records.
80:DC29  16  16   BEQ $80:DBDF      ; A clear bit starts another seven-byte record in the same column.
80:DC2B  16  16   BRA $80:DBB2      ; A set bit fetches the next column byte.
```

### 80:DC2D

Fill trailing directory entries through the extra end pointer.

```asm
; Source    M   X   Instruction       Interpretation
80:DC2D  16  16   SEP #$20
80:DC2F   8  16   LDA #$7E
80:DC31   8  16   PHA
80:DC32   8  16   PLB               ; Select WRAM for the remaining directory words.
80:DC33   8  16   REP #$20
80:DC35  16  16   LDA $00
80:DC37  16  16   LDA $18           ; Use the end of the row list as the pointer for every remaining column.
80:DC39  16  16   STA ($14)         ; Store the same terminal row offset at consecutive directory words.
80:DC3B  16  16   INC $14
80:DC3D  16  16   INC $14
80:DC3F  16  16   INC $00           ; Advance the column count.
80:DC41  16  16   LDA $00
80:DC43  16  16   CMP #$0100        ; Stop once the sentinel at index $100 has been written.
80:DC46  16  16   BNE $80:DC37      ; Continue filling until the final boundary exists.
80:DC48  16  16   PLP               ; Restore the saved caller status.
```

### 80:DC49

Complete the index builder on the selected setup route.

```asm
; Source    M   X   Instruction       Interpretation
80:DC49   8   8   PLD               ; Restore the caller's direct page and data bank before returning.
80:DC4A   8   8   PLB
80:DC4B   8   8   RTS
```

### 80:DC4C

Set up the camera scan and identify the entering horizontal column.

```asm
; Source    M   X   Instruction       Interpretation
80:DC4C   8   8   PHB               ; Preserve the caller's data bank, D and status.
80:DC4D   8   8   PHD
80:DC4E   8   8   PHP
80:DC4F   8   8   SEP #$20
80:DC51   8   8   LDA $1F20         ; Read the current header-filter selector as a byte.
80:DC54   8   8   ASL A
80:DC55   8   8   ASL A
80:DC56   8   8   ASL A
80:DC57   8   8   ASL A
80:DC58   8   8   STA $1FFE         ; Store the selector shifted left four, truncated to one byte.
80:DC5B   8   8   REP #$30          ; Use 16-bit A and indexes for column coordinates and offsets.
80:DC5D  16  16   LDA #$0000
80:DC60  16  16   TCD               ; Set D to zero. This is a new scratch layout, distinct from the stage builder.
80:DC61  16  16   LDA $1E6A         ; Read the previous camera X.
80:DC64  16  16   CMP $1E4D
80:DC67  16  16   BMI $80:DC7F      ; A negative 16-bit difference of previous minus current selects the right-edge case.
80:DC69  16  16   AND #$FFE0        ; Align old and new X to multiples of 32 pixels.
80:DC6C  16  16   STA $00
80:DC6E  16  16   LDA $1E4D
80:DC71  16  16   AND #$FFE0
80:DC74  16  16   CMP $00
80:DC76  16  16   BEQ $80:DCA8      ; Unchanged column skips the horizontal scan.
80:DC78  16  16   LDA $1E4D
80:DC7B  16  16   STA $00           ; In the other direction use the current camera X.
80:DC7D  16  16   BRA $80:DC97      ; Build the full-height entering band.
```

### 80:DC7F

Check the right edge, scan a changed column, then consider vertical movement.

```asm
; Source    M   X   Instruction       Interpretation
80:DC7F  16  16   AND #$FFE0
80:DC82  16  16   STA $00           ; Keep the aligned previous X.
80:DC84  16  16   LDA $1E4D
80:DC87  16  16   AND #$FFE0
80:DC8A  16  16   CMP $00
80:DC8C  16  16   BEQ $80:DCA8      ; Skip the full-height band if the aligned column did not change.
80:DC8E  16  16   LDA $1E4D
80:DC91  16  16   CLC
80:DC92  16  16   ADC #$0100        ; Add 256 pixels to current X to reach the right edge.
80:DC95  16  16   STA $00           ; The reader will align the resulting X to the 32-pixel grid.
80:DC97  16  16   LDA $1E50
80:DC9A  16  16   SEC
80:DC9B  16  16   SBC #$0020        ; Subtract 32 pixels from current camera Y.
80:DC9E  16  16   STA $02           ; Store the inclusive top.
80:DCA0  16  16   LDA #$0120
80:DCA3  16  16   STA $04           ; Set the height to $0120, or 288 pixels.
80:DCA5  16  16   JSR $DCF1         ; Scan the horizontal entry before any vertical strips. For stage $06 crossing X=1247 to 1248 this selects column 47 and its event 24. The accepted Y offset is -32 through 255.
80:DCA8  16  16   LDA $1E50         ; Compare current and previous camera Y.
80:DCAB  16  16   CMP $1E6C
80:DCAE  16  16   BEQ $80:DCED      ; No vertical change ends this scan.
80:DCB0  16  16   BPL $80:DCC2      ; A positive difference takes the lower strip.
80:DCB2  16  16   LDA $1E50
80:DCB5  16  16   SEC
80:DCB6  16  16   SBC #$0020        ; For upward movement scan the 32 pixels above the camera.
80:DCB9  16  16   STA $02           ; Set the upper strip's top.
80:DCBB  16  16   LDA #$0020
80:DCBE  16  16   STA $04           ; Set the strip height to 32 pixels.
80:DCC0  16  16   BRA $80:DCD0      ; Join the ten-column loop.
```

### 80:DCC2

Scan a 32-pixel vertical strip across ten columns.

```asm
; Source    M   X   Instruction       Interpretation
80:DCC2  16  16   LDA $1E50
80:DCC5  16  16   CLC
80:DCC6  16  16   ADC #$00F0        ; The lower strip begins 240 pixels below the camera top.
80:DCC9  16  16   STA $02           ; Store its top coordinate.
80:DCCB  16  16   LDA #$0020
80:DCCE  16  16   STA $04           ; Set height to 32 pixels.
80:DCD0  16  16   LDA $1E4D
80:DCD3  16  16   SEC
80:DCD4  16  16   SBC #$0020        ; Begin 32 pixels left of the current camera X.
80:DCD7  16  16   STA $00           ; Write the first horizontal sample coordinate.
80:DCD9  16  16   LDA #$000A
80:DCDC  16  16   STA $06           ; Set the column count to ten.
80:DCDE  16  16   JSR $DCF1         ; Run the common reader. Its occupancy check prevents a duplicate after a successful horizontal admission. Eight downward preloads make 80 such calls. Each evaluates one column against a 32-pixel vertical strip.
80:DCE1  16  16   LDA $00
80:DCE3  16  16   CLC
80:DCE4  16  16   ADC #$0020        ; Advance X by one 32-pixel column.
80:DCE7  16  16   STA $00
80:DCE9  16  16   DEC $06           ; Decrement the word counter.
80:DCEB  16  16   BNE $80:DCDE      ; Visit all ten columns in ascending order.
80:DCED  16  16   PLP               ; Restore the caller's processor status.
```

### 80:DCEE

Leave the camera scanner on the gameplay path.

```asm
; Source    M   X   Instruction       Interpretation
80:DCEE   8   8   PLD               ; Restore D and DB, then return to $80:911C on this path.
80:DCEF   8   8   PLB
80:DCF0   8   8   RTS
```

### 80:DCF1

Select the WRAM directory and reject out-of-range columns.

```asm
; Source    M   X   Instruction       Interpretation
80:DCF1  16  16   PHB               ; Save the incoming data bank for the final PLB.
80:DCF2  16  16   SEP #$20
80:DCF4   8  16   LDA #$7E
80:DCF6   8  16   PHA
80:DCF7   8  16   PLB               ; Use $7E for directory and row reads.
80:DCF8   8  16   REP #$20
80:DCFA  16  16   LDA $00
80:DCFC  16  16   AND #$FFE0        ; Clear the five low pixel bits.
80:DCFF  16  16   BIT #$E000        ; Reject any aligned sample with a bit set in mask $E000, including left-edge word wrap.
80:DD02  16  16   BEQ $80:DD07      ; In-range values produce one of 256 directory indices.
80:DD04  16  16   JMP $DDC8         ; Leave through the shared bank restore without touching a row.
```

### 80:DD07

Load two adjacent directory words for the requested column.

```asm
; Source    M   X   Instruction       Interpretation
80:DD07  16  16   LSR A             ; Four shifts of an already aligned pixel X give two times the column number.
80:DD08  16  16   LSR A
80:DD09  16  16   LSR A
80:DD0A  16  16   LSR A
80:DD0B  16  16   CLC
80:DD0C  16  16   ADC #$F800        ; Add the first directory address.
80:DD0F  16  16   STA $10           ; Use scratch $10 as the temporary directory pointer.
80:DD11  16  16   LDA ($10)
80:DD13  16  16   STA $14           ; Store the first eligible WRAM row address for this column.
80:DD15  16  16   INC $10
80:DD17  16  16   INC $10           ; Advance to the adjacent word.
80:DD19  16  16   LDA ($10)
80:DD1B  16  16   STA $10           ; Replace $10 with the exclusive end row offset.
80:DD1D  16  16   LDY #$0001        ; Use one as the offset of cached Y within each row.
80:DD20  16  16   LDA $14
80:DD22  16  16   CMP $10
80:DD24  16  16   BNE $80:DD29      ; Distinct row pointers permit a band check.
80:DD26  16  16   JMP $DDC8         ; Equal pointers end the scan immediately.
```

### 80:DD29

Seek the first row in the requested Y interval.

```asm
; Source    M   X   Instruction       Interpretation
80:DD29  16  16   LDA ($14),Y       ; Read cached Y from row +1.
80:DD2B  16  16   SEC
80:DD2C  16  16   SBC $02           ; Subtract the inclusive top modulo 65536.
80:DD2E  16  16   CMP $04
80:DD30  16  16   BCC $80:DD3C      ; A difference strictly below the band height is in range.
80:DD32  16  16   LDA $14
80:DD34  16  16   CLC
80:DD35  16  16   ADC #$0005        ; Otherwise advance by the five-byte row stride.
80:DD38  16  16   STA $14           ; Save the next row pointer.
80:DD3A  16  16   BRA $80:DD22      ; Return to the end test before the next comparison.
```

### 80:DD3C

Check row occupancy and header threshold, then select the pool by source type.

```asm
; Source    M   X   Instruction       Interpretation
80:DD3C  16  16   LDA ($14)
80:DD3E  16  16   AND #$00FF        ; Only the row's first byte is the occupancy marker.
80:DD41  16  16   BNE $80:DDAD      ; Nonzero skips the source read and proceeds to the next row in the band.
80:DD43  16  16   INY
80:DD44  16  16   INY               ; Two increments move Y from row +1 to row +3.
80:DD45  16  16   LDA ($14),Y
80:DD47  16  16   STA $18           ; Retain the 16-bit source record pointer.
80:DD49  16  16   PHB               ; Save WRAM bank $7E before switching to source data.
80:DD4A  16  16   SEP #$20
80:DD4C   8  16   LDA #$85
80:DD4E   8  16   PHA
80:DD4F   8  16   PLB               ; Select bank $85 for the ROM record.
80:DD50   8  16   SEP #$20
80:DD52   8  16   LDA ($18)
80:DD54   8  16   AND #$F8          ; Mask the source header for the threshold check.
80:DD56   8  16   CMP $1FFE
80:DD59   8  16   BEQ $80:DD5D      ; Equality is accepted.
80:DD5B   8  16   BCS $80:DDAA      ; An unsigned value above the threshold bypasses allocation and restores WRAM.
80:DD5D   8  16   REP #$20          ; Use word A for the dispatch offset.
80:DD5F  16  16   LDA ($18)
80:DD61  16  16   AND #$000F        ; Retain only the type nibble. All reviewed type 2 records yield two.
80:DD64  16  16   ASL A             ; Double the type to index a table of words.
80:DD65  16  16   TAX               ; Transfer the byte offset to 16-bit X. Type 2 supplies $0004.
80:DD66  16  16   JSL $8282AC       ; Call the bank $82 pool selector. It returns byte A, wide X and a success indication in Z.
```

### 82:82AC

Select a pool-specific allocator with a program-bank word.

```asm
; Source    M   X   Instruction       Interpretation
82:82AC  16  16   REP #$30          ; Force wide A and indexes before indirect dispatch.
82:82AE  16  16   JMP ($82B1,X)     ; Type 2 indexes $82:82B5. The four consecutive verified pool words begin at $82:82B1.
```

### 82:8307

Find the first empty type 2 record. The allocation probe itself does not reserve it.

```asm
; Source    M   X   Instruction       Interpretation
82:8307  16  16   REP #$30          ; Both A and X are 16-bit throughout the vacancy test.
82:8309  16  16   LDX #$1D08        ; Start at $1D08, the same lower bound as the scheduler.
82:830C  16  16   LDA $0000,X       ; Load the word spanning activity and the first phase byte.
82:830F  16  16   BEQ $82:833B      ; A zero word branches to the shared success exit with X unchanged.
82:8311  16  16   TXA
82:8312  16  16   CLC
82:8313  16  16   ADC #$0010        ; Advance by 16 bytes on an occupied record.
82:8316  16  16   TAX
82:8317  16  16   CPX #$1E08        ; Compare X to the exclusive end $1E08.
82:831A  16  16   BCC $82:830C      ; Continue while another slot remains.
82:831C  16  16   SEP #$20          ; On exhaustion narrow A only, leaving X at the exclusive end.
82:831E   8  16   LDA #$01          ; Return A = 1 with Z clear. X does not identify a usable record.
82:8320   8  16   RTL
```

### 82:833B

Return with the free slot address.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; SEP #$22 sets Z and selects byte A while retaining 16-bit indexes. X is the free slot base.
82:833D   8  16   RTL               ; Return through the long call made at $80:DD66.
```

### 80:DD6A

Commit only a successful allocation. Unindexed direct-page operands still use the camera scratch area.

```asm
; Source    M   X   Instruction       Interpretation
80:DD6A   8  16   BNE $80:DDAA      ; A nonzero result skips the occupancy write, the slot initialization and the link store.
80:DD6C   8  16   SEP #$20
80:DD6E   8  16   PHB               ; Preserve source bank $85 across the row update.
80:DD6F   8  16   LDA #$7E
80:DD71   8  16   PHA
80:DD72   8  16   PLB               ; Use WRAM bank $7E.
80:DD73   8  16   LDA #$01
80:DD75   8  16   STA ($14)         ; Mark the row with one only after finding a free slot. Stage $06 event 24 sets $7E:FA7A. A subsequent Hotarion rejection with $1F2C=$C0 clears that byte and releases the slot.
80:DD77   8  16   PLB               ; Return to the source bank. Absolute low slot addresses access the RAM mirror.
80:DD78   8  16   LDY #$0001        ; Start copying at byte one of the ROM record.
80:DD7B   8  16   LDA ($18),Y
80:DD7D   8  16   INY
80:DD7E   8  16   STA $0008,X       ; Write integer Y low byte.
80:DD81   8  16   LDA ($18),Y
80:DD83   8  16   INY
80:DD84   8  16   STA $0009,X       ; Write integer Y high byte.
80:DD87   8  16   LDA ($18),Y
80:DD89   8  16   INY
80:DD8A   8  16   STA $000A,X       ; Copy the event ID to +$0A.
80:DD8D   8  16   LDA ($18),Y
80:DD8F   8  16   INY
80:DD90   8  16   STA $000B,X       ; Copy its parameter to +$0B.
80:DD93   8  16   LDA ($18),Y
80:DD95   8  16   INY
80:DD96   8  16   STA $0005,X       ; Write integer X low byte.
80:DD99   8  16   LDA ($18),Y
80:DD9B   8  16   AND #$1F          ; Use just five high bits for the remaining X coordinate. Column termination is excluded.
80:DD9D   8  16   STA $0006,X       ; Finish integer X. Neither fractional byte is initialized here.
80:DDA0   8  16   INC $0000,X       ; Increment the zero activity byte to one. Do not change the phase byte.
80:DDA3   8  16   REP #$20          ; Widen A for the row link.
80:DDA5  16  16   LDA $14
80:DDA7  16  16   STA $000C,X       ; Store the WRAM row offset at slot +$0C, independent of the ROM source offset.
```

### 80:DDAA

Resume the in-band iteration after a successful admission or a skip.

```asm
; Source    M   X   Instruction       Interpretation
80:DDAA  16  16   REP #$20          ; Normalize A to 16 bits. The header rejection and full-pool paths arrive with byte A.
80:DDAC  16  16   PLB               ; Pop bank $7E so the next row read comes from WRAM.
80:DDAD  16  16   LDA $14           ; Occupied rows arrive here directly, with DB already $7E.
80:DDAF  16  16   CLC
80:DDB0  16  16   ADC #$0005        ; Advance by the five-byte stride even when the pool was full.
80:DDB3  16  16   STA $14           ; Publish the new row cursor.
80:DDB5  16  16   CMP $10
80:DDB7  16  16   BEQ $80:DDC8      ; Stop at the column's exclusive end.
80:DDB9  16  16   LDY #$0001        ; Return to row offset one.
80:DDBC  16  16   LDA ($14),Y       ; Read the next cached Y.
80:DDBE  16  16   SEC
80:DDBF  16  16   SBC $02
80:DDC1  16  16   CMP $04
80:DDC3  16  16   BCS $80:DDC8      ; After entering the band, the first out-of-band row ends the scan. All parsed stage columns were ordered by Y.
80:DDC5  16  16   JMP $DD3C         ; Otherwise process the next row, checking occupancy again.
```

### 80:DDC8

Return from the shared column reader.

```asm
; Source    M   X   Instruction       Interpretation
80:DDC8  16  16   PLB               ; Restore the original data bank from the first PHB.
80:DDC9  16  16   RTS               ; Both A and indexes remain wide for the camera loop.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/native-event-handlers.md`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/native-spatial-triggers.md`
- `docs/parity/native-code/x1/x1-camera-lock.md`
- `XSharp/Engine/Levels/CameraEventScanner.cs`
- `XSharp/Engine/Entities/CameraEventSpawner.cs`
- `XSharp/Engine/Entities/SnesObjectPoolController.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Demos/X1IntroCameraLocks.cs`
- `XSharp.Tests/X1SharedControllerSlotTests.cs`
- `tools/parity/native_camera_preload.py`
- `tools/parity/test_native_camera_preload.py`
- `tools/parity/test_x1_stage_admission.py`
- `docs/parity/native-camera-preload/README.md`
- `docs/parity/native-x1-stage-composition/README.md`
- `docs/parity/native-code/x1/x1-shared-809a07.md`
- `docs/parity/native-code/x1/x1-event-10.md`
- `docs/parity/native-code/x1/x1-event-21.md`
- `docs/parity/native-code/x1/x1-actor-hotarion.md`

## Open questions

- The listing and CPU cases use USA 1.0. A bounded call to the preloader at $80:9976 (file $001976) is t0. The eight scans occupy t1 through t8. The fixture provides the original foreground, completes concurrent resource jobs at their first waits, skips unrelated graphics work and stops at the t9 audio command boundary. The READY slot appears at t10. These are scheduler visits with controlled waits, independent of elapsed video frames.
- The ordinary caller is shown with byte registers. Each loop begins its slot test with SEP #$30. The loop advance is shown on the skipped-slot path with byte indexes. The same advance is valid with wide indexes after retirement. The camera and stage-load wrappers save and restore incoming status. Other width combinations at mode-independent joins are possible.
- CameraEventSpawner supports optional X1 limits for specific controller types. X1SharedControllerSlotTests covers two stage 03 records competing for the last slot. BaseEngine.RetireX1Splitters removes selected controllers before camera observers run. These paths do not establish universal X1 slot-order, restricted-pass or rearming equivalence.
- The observed camera call follows the actor pass. The camera scan does not rerun that pass immediately. A handler allocating a child during an ongoing scan is a separate case and may populate a later slot before it is inspected.
- The dispatcher does not clamp its doubled ID to the 35 documented words. This review covers known IDs and valid stage streams. The origin of every global selector change and every nonzero occupancy marker remains outside scope.
- On stage $01 the three preloads admit short $19 at $1968, $1948 or $1928 on t5, t4 or t4. At t11 the READY call $80:9A53 runs only the short pass. $82:F033 makes a type 2 event $10 in $1D08, $1D18 or $1D28 and calls $82:FCA9 immediately. The emitter is released. The screen controls become $17/$13/$02/$7F and the BG3 vertical word becomes 111, 111 or 256. After changing camera Y from 287 to 328 the next READY call holds 111. A separate ordinary event sweep gives 152.
- Only the middle stage $06 preload admits fallback event 45 at $1D28 on t5. It remains dormant through the first READY short pass. A direct general event sweep with no other $21 creates $3A/04. The first checkpoint instead requires camera movement. With the camera at Y=768, the crossing X=31 to 32 admits event 2. Player X=303 makes no request. X=304 requests $3A after the short sweep. Its next visit sets CGADSUB to $AF.
- For the first powered corridor, player X=1255 holds the low level. X=1256 selects the rising phase. Visits 3, 5 through 45 in steps of two publish levels 1 through 22. Visit 47 clamps the internal count to 23, leaving the three shadows at 22. This uses the normal power state and nonzero player health.
- A separate controlled camera crossing from X=1247 to 1248 at Y=512 admits stage $06 event 24. With the camera held there and the player at (1376, 655), the first leftward Hotarion has relative X=224 on visit 10 and 218 on visit 11. The published HDMA mask changes from zero to $C0 on 11. CGWSEL becomes $20 on 12. Row 56 has boundaries 230 and 255 on visits 11 to 13 and 224 and 255 on 14. The test reads the indirect edge lists after the publisher. Continuous travel, other actors, camera movement and interrupt timing can change these observations.
- The camera preload comparison exercises CameraEventScanner with stream-ordered inputs in isolation. A fresh scan matches 28 of 44 admission sequences. Fourteen differ only in order and two in membership. Supplying the eight native positions matches all 352 steps. Check how the active engine constructs and orders its full candidate sets before generalizing this result.
