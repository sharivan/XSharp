# X2 — Single-cell breakable and its four debris requests

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Type 3 ID $64 uses an invisible two-HP receiver with weapon row $19. The 17 placements split into ten $1E parameters in stage $01, three $24 in $03 and four $21 in $0A. A lethal return tries up to four independent type 1 ID $37 allocations. Each success consumes two random draws for the parameter before the map update. Each child later consumes two more on initialization for horizontal and vertical speeds, then replaces its parameter with physical slot parity. Four successful, initialized children therefore account for sixteen draws across two dispatch phases. The foreground word increments even when allocation fails or the subsequent display refresh is offscreen. Only departure from the larger camera interval rearms the source marker.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 receiver, D=$0D18+$40*i for 15 slots | +$01 | 1 | Initialization latch. A zero value installs the two-HP policy, then both first and repeated visits use the same camera check. | `02:D218`, `02:D21C`, `00:DB5E` |
| Type 3 receiver, D=$0D18+$40*i for 15 slots | +$05 | 2 | Integer X in stage pixels. Used for residence, child placement and foreground mutation. | `02:D24A`, `08:E2D4`, `00:D816` |
| Type 3 receiver, D=$0D18+$40*i for 15 slots | +$08 | 2 | Integer Y in stage pixels, increasing downward. | `02:D24F`, `08:E2D9`, `00:D825` |
| Type 3 receiver, D=$0D18+$40*i for 15 slots | +$0A | 1 | Selector $64 indexes the type 3 directory at byte offset $C8. | `80:D221` |
| Type 3 receiver, D=$0D18+$40*i for 15 slots | +$0B | 1 | Fragment base parameter. The ten stage $01 rows form two columns at X 1384 and 1400 and five Y values 920 through 984 in steps of sixteen. They use $1E. Stage $03 has X 696, 712 and 728 at Y 376 with $24. Stage $0A has X 2232 at Y 56, 72, 88 and 104 with $21. | `02:D295` |
| Type 3 receiver, D=$0D18+$40*i for 15 slots | +$0C | 2 | Nonzero bank-$7E status link. Camera departure clears the linked status. Destruction enters below that store. | `00:DB4F`, `00:DB58` |
| Type 3 receiver, D=$0D18+$40*i for 15 slots | +$0E | 1 | Receiver activity gate starts at two and therefore survives the scheduler's bit-7 clear. | `80:D21F`, `02:D222` |
| Type 3 receiver, D=$0D18+$40*i for 15 slots | +$20 | 2 | Short descriptor address $DC0B under DBR=$06. The first four bytes encode zero offsets and horizontal and vertical half-extents of nine pixels. | `02:D22F` |
| Type 3 receiver, D=$0D18+$40*i for 15 slots | +$27 | 1 | Initial HP two. Lower seven bits hold health and bit 7 marks a numeric hit. | `02:D220`, `08:DAFD`, `08:DB09`, `08:DB28`, `08:DB36` |
| Type 3 receiver, D=$0D18+$40*i for 15 slots | +$28 | 1 | Selector $19 addresses the resistance displacement at $06:F3D6. | `02:D226`, `08:DAB2` |
| Type 3 receiver, D=$0D18+$40*i for 15 slots | +$30 | 1 | Receiver scan inhibit, cleared on entry. | `02:D228` |
| Type 1 fragment, D=$1818+$20*i for 40 slots | +$00 | 1 | The allocator tests the leading word for zero. A successful caller increments its low byte to activate the child. | `00:DA9C`, `02:D274`, `00:DB5E` |
| Type 1 fragment, D=$1818+$20*i for 40 slots | +$01 | 1 | Initialization latch. First entry prepares velocity and slot parity. Later entries perform movement. | `01:F068`, `01:F06F` |
| Type 1 fragment, D=$1818+$20*i for 40 slots | +$05 | 2 | Integer child X copied from the receiver. The adjacent fractional byte is not initialized here. | `08:E2D6` |
| Type 1 fragment, D=$1818+$20*i for 40 slots | +$08 | 2 | Integer child Y, subject to an optional limit before flight updates. | `08:E2DB`, `01:F0F7`, `01:F0FB` |
| Type 1 fragment, D=$1818+$20*i for 40 slots | +$0A | 1 | Small-object ID $37 selects the $ED34 directory and bypasses the ID-$08 counter cleanup. | `02:D279`, `80:D018`, `01:F076`, `01:F114` |
| Type 1 fragment, D=$1818+$20*i for 40 slots | +$0B | 1 | Initially the source parameter plus two random bits, OR $80. The three placement groups yield $9E through $A0, $A4 through $A6 and $A1 through $A3 respectively. After selection this byte holds slot parity as zero or $20. | `02:D299`, `01:F083`, `01:F0BC`, `01:F0E8`, `01:F12A` |
| Type 1 fragment, D=$1818+$20*i for 40 slots | +$0C | 2 | Optional Y limit. A nonzero limit below the current unsigned Y clamps the fragment and is then cleared. | `01:F0F3`, `01:F0FD` |
| Type 1 fragment, D=$1818+$20*i for 40 slots | +$0E | 2 | Temporary short pointer to the fragment descriptor directory. Indexed indirect reads use the normal data bank. | `01:F07F`, `01:F090`, `01:F0EB` |
| Type 1 fragment, D=$1818+$20*i for 40 slots | +$10 | 1 | Flight update count. Compare its low bit with slot parity to alternate display requests. | `01:F0B8`, `01:F10A`, `01:F127` |
| Type 1 fragment, D=$1818+$20*i for 40 slots | +$11 | 1 | Initial flags $30 retain the middle bits and permit the cached low-nibble attributes to be merged. | `02:D27E`, `01:F099`, `01:F0A1`, `01:F0A9` |
| Type 1 fragment, D=$1818+$20*i for 40 slots | +$1A | 2 | Signed horizontal velocity in 1/256 pixel units. The initialized horizontal acceleration byte is zero. | `01:F0D0`, `00:D930`, `00:D936` |
| Type 1 fragment, D=$1818+$20*i for 40 slots | +$1C | 2 | Signed upward native velocity in 1/256 pixel units. Each flight step subtracts $30 before displacement. | `01:F0DD`, `01:F106`, `00:D922`, `00:D928` |
| Type 1 fragment, D=$1818+$20*i for 40 slots | +$1E | 2 | The initializer's word $0030 sets vertical acceleration $30 at +$1E and horizontal acceleration zero at +$1F. | `01:F0C3`, `00:D91D`, `00:D92B` |
| ROM $06:F3A4 | +$32 | 2 | Word $0383 is a relative displacement, resolving to $06:F727 before adding the weapon column. | `08:DAB9`, `08:DAD4` |
| ROM $06:F727 | +$00 | 38 | Of 38 reviewed response bytes, columns $04, $0A, $0F and $13 store 16, 1, 1 and 5. They correspond to Shoryuken, ordinary Spin Wheel, Giga Crush and charged Spin Wheel. All others are control $80. | `08:DAD4`, `08:DB02` |
| ROM $06:ED34 | +$78 | 36 | Indexed four-byte records for fragment selectors $1E through $26 span $06:EDAC through $06:EDCF. This is the reachable subset for the observed parameters, not a bound on the complete directory. | `01:F07C`, `01:F085`, `01:F08A`, `01:F0EB` |
| ROM $06:EE38 | +$00 | 16 | Eight signed horizontal velocity words selected using mask $000E. Values in subpixels are -512, -256, 128, 384, -640, -384, 256 and 512. | `01:F0C9`, `01:F0CD` |
| ROM $06:EE48 | +$00 | 16 | Eight upward velocity words. Values in subpixels are 768, 1024, 1408, 640, 896, 1152, 1280 and 512. | `01:F0D6`, `01:F0DA` |
| Low WRAM | $0000 | 4 | The loop reuses byte zero for its first random bit. The caller then overwrites words zero and two with X and Y for the foreground services. | `02:D287`, `02:D24C`, `02:D251`, `08:CC46`, `08:CC4E` |
| Low WRAM | $00A6 | 2 | Byte offset in the update queue at $7E:F000. An accepted refresh appends two eight-byte records. | `00:B6DF`, `00:B780`, `00:B787` |
| WRAM $7E:E800 | +$00 | 1024 | The coordinate masks permit 32 by 32 byte-sized layout indices. A selected screen supplies the high part of the foreground offset. | `08:CC3F`, `08:CC44`, `08:CC72`, `08:CC74` |
| WRAM $7E:2800+X | +$00 | 2 | One foreground map word addressed by screen selector times $0200 plus twice the local 16-by-16 cell index, with 16-bit indexing. | `08:CBF4`, `08:CBF9`, `08:CC7D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FC56` | `45 FE` | `80` | `80:FE45` | `80:D225` | Type 3 ID $64 indexes $80:FB8E plus twice the ID. |
| `80:FE46` | `18 D2 02` | encoded | `02:D218` | `80:FE45` | The bank-$80 veneer calls the single-cell receiver. |
| `02:D234` | `13 D8 00` | encoded | `00:D813` | `02:D233` | Test the loose retirement window. |
| `02:D23A` | `4B DB 00` | encoded | `00:DB4B` | `02:D239` | Out-of-window branch clears the linked source byte. |
| `02:D23E` | `9A D7 08` | encoded | `08:D79A` | `02:D23D` | Receiver scan returns zero, a positive surviving result or a negative lethal result. |
| `02:D246` | `69 D2` | `02` | `02:D269` | `02:D245` | Issue fragment requests before replacing the map word. |
| `02:D257` | `E5 CB 08` | encoded | `08:CBE5` | `02:D256` | Increment one foreground map word. |
| `02:D25B` | `9A B6 00` | encoded | `00:B69A` | `02:D25A` | Request a narrower display refresh after the mutation. |
| `02:D25F` | `5C DB 00` | encoded | `00:DB5C` | `02:D25E` | Destroy without resetting the source marker. |
| `02:D26F` | `97 DA 00` | encoded | `00:DA97` | `02:D26E` | Search forty small-object slots. |
| `02:D282` | `42 CB 08` | encoded | `08:CB42` | `02:D281` | Generate the first random selector bit. |
| `02:D28B` | `42 CB 08` | encoded | `08:CB42` | `02:D28A` | Generate the second random selector bit. |
| `02:D29F` | `D4 E2 08` | encoded | `08:E2D4` | `02:D29E` | Copy the receiver's integer coordinates to a new slot. |
| `80:F6C1` | `EA F7` | `80` | `80:F7EA` | `80:D01C` | Type 1 ID $37 indexes $80:F653 plus $6E. |
| `80:F7EB` | `68 F0 01` | encoded | `01:F068` | `80:F7EA` | The child veneer enters the shared fragment lifecycle. |
| `01:F0C6` | `42 CB 08` | encoded | `08:CB42` | `01:F0C5` | Generate the horizontal speed index when the child initializes. |
| `01:F0D3` | `42 CB 08` | encoded | `08:CB42` | `01:F0D2` | Generate the upward speed index on the same initialization. |
| `01:F10D` | `13 D8 00` | encoded | `00:D813` | `01:F10C` | Retirement uses the parent's larger residence window. |
| `01:F120` | `19 D9 00` | encoded | `00:D919` | `01:F11F` | Apply acceleration before integrating the new velocity. |
| `01:F135` | `59 D8 00` | encoded | `00:D859` | `01:F134` | After parity admission apply tighter display bounds. |
| `08:DB79` | `7D DB` | `08` | `08:DB7D` | `08:DADF` | Response $80 masks to byte offset zero in the control-handler directory. |
| `08:CBE6` | `E9 CB` | `08` | `08:CBE9` | `08:CBE5` | Foreground increment wrapper. |
| `08:CBF2` | `3C CC` | `08` | `08:CC3C` | `08:CBF1` | Resolve the layout and screen-local word index. |
| `00:B69B` | `9E B6` | `00` | `00:B69E` | `00:B69A` | Begin the foreground refresh eligibility check. |
| `80:CEEF` | `C1 D1` | `80` | `80:D1C1` | `80:CEEE` | Ordinary actor loop uses the shared type 3 pool. |
| `80:CF3A` | `08 D0` | `80` | `80:D008` | `80:CF39` | Later type 1 dispatch can initialize the new children. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D21B

Index the type 3 directory through its bank-$80 LoROM mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:D21B   8   8   SEP #$20          ; Restore byte A before the controller call. The ordinary slot loop established byte indexes at $D1C7.
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E           ; Clear bit 7 of the actor activity byte.
80:D221   8   8   LDA $0A           ; Load event ID $64.
80:D223   8   8   ASL A             ; Convert the ID to word-table byte offset $C8.
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; The word at $FB8E plus $C8 points to $FE45. Bank $00 mirrors the same ROM.
```

### 80:FE45

Bridge into the small breakable controller.

```asm
; Source    M   X   Instruction       Interpretation
80:FE45   8   8   JSL $02D218       ; Preserve the slot direct page across the long call into bank $02.
80:FE49   8   8   RTS               ; Return to the actor loop after the handler's long return.
```

### 02:D218

Initialize only once and check for offscreen retirement before damage.

```asm
; Source    M   X   Instruction       Interpretation
02:D218   8   8   LDX $01           ; Byte X reads the state latch only.
02:D21A   8   8   BNE $02:D233      ; Subsequent updates start at the camera check.
02:D21C   8   8   INC $01           ; A fresh slot increments the latch from zero.
02:D21E   8   8   LDA #$02
02:D220   8   8   STA $27           ; Initialize two health points.
02:D222   8   8   STA $0E           ; Reuse the same value for the nonzero receiver activity gate.
02:D224   8   8   LDA #$19
02:D226   8   8   STA $28           ; Select damage row $19.
02:D228   8   8   STZ $30           ; Allow weapon scanning by clearing the inhibit byte.
02:D22A   8   8   REP #$20          ; Widen only A for the descriptor address.
02:D22C  16   8   LDA #$DC0B
02:D22F  16   8   STA $20           ; Store $DC0B. Under DBR=$06 this is a centered rectangle of half-extents nine.
02:D231  16   8   SEP #$20          ; Restore byte A.
02:D233   8   8   JSL $00D813       ; Check the same loose camera interval used by the fragments.
02:D237   8   8   BCC $02:D23D      ; Carry clear means the receiver is still resident.
02:D239   8   8   JML $00DB4B       ; Out of range, clear linked placement status where possible and free the slot.
```

### 02:D23D

Separate zero, positive and negative weapon results.

```asm
; Source    M   X   Instruction       Interpretation
02:D23D   8   8   JSL $08D79A       ; The weapon scan restores byte registers and returns the result in A with N and Z valid.
02:D241   8   8   BEQ $02:D268      ; Zero, including a reflected attack, returns without breaking.
02:D243   8   8   BPL $02:D262      ; A positive nonzero result takes the surviving-hit path.
02:D245   8   8   JSR $D269         ; A negative result enters the fragment loop before any map mutation.
02:D248   8   8   REP #$20          ; Widen A after the loop restores byte indexes.
02:D24A  16   8   LDA $05
02:D24C  16   8   STA $0000         ; Save integer receiver X in absolute scratch.
02:D24F  16   8   LDA $08
02:D251  16   8   STA $0002         ; Save integer Y alongside it.
02:D254  16   8   SEP #$20          ; Restore byte A for the long wrappers.
02:D256   8   8   JSL $08CBE5       ; Increment the addressed foreground cell by one.
02:D25A   8   8   JSL $00B69A       ; Request an update of the changed cell through the narrower display interval.
02:D25E   8   8   JML $00DB5C       ; Retire through the unlinked clear, leaving the placement status set.
```

### 02:D262

Finish a surviving hit or an inactive scan.

```asm
; Source    M   X   Instruction       Interpretation
02:D262   8   8   LDA #$20          ; Positive response prepares the shared command argument.
02:D264   8   8   JSL $00851E       ; Forward the request. No foreground write occurs on this branch.
02:D268   8   8   RTL               ; A zero scan result lands directly on this RTL.
```

### 02:D269

Request at most four children, stopping at the first allocation failure.

```asm
; Source    M   X   Instruction       Interpretation
02:D269   8   8   REP #$10          ; Set word indexes and retain byte A.
02:D26B   8  16   LDY #$0003        ; Y counts down from three through zero. The allocator and random helper leave it intact.
02:D26E   8  16   JSL $00DA97       ; Search the type 1 pool, returning X as a word and Z as success.
02:D272   8  16   BNE $02:D2A7      ; A failed search skips both random draws and ends the entire loop.
02:D274   8  16   INC $0000,X       ; Activate the newly found slot.
02:D277   8  16   LDA #$37
02:D279   8  16   STA $000A,X       ; Assign child ID $37.
02:D27C   8  16   LDA #$30
02:D27E   8  16   STA $0011,X       ; Seed the child's flags with $30.
02:D281   8  16   JSL $08CB42       ; Draw the first selector bit.
02:D285   8  16   AND #$01          ; Retain bit zero.
02:D287   8  16   STA $0000         ; Save the first bit in absolute scratch.
02:D28A   8  16   JSL $08CB42       ; Draw the second selector bit before adding the saved bit.
02:D28E   8  16   AND #$01          ; Retain the second low bit.
02:D290   8  16   CLC
02:D291   8  16   ADC $0000         ; Add the first bit, producing zero, one or two.
02:D294   8  16   CLC
02:D295   8  16   ADC $0B           ; Add the source parameter with fresh carry.
02:D297   8  16   ORA #$80          ; Set bit 7 to request randomized fragment movement.
02:D299   8  16   STA $000B,X       ; Store the composite subtype in the child.
02:D29C   8  16   REP #$20          ; Widen A for the coordinate helper.
02:D29E  16  16   JSL $08E2D4       ; Copy both integer coordinates. No parent link is installed.
02:D2A2  16  16   SEP #$20          ; Return to byte A.
02:D2A4   8  16   DEY               ; Decrement word Y.
02:D2A5   8  16   BPL $02:D26E      ; Loop while nonnegative. Successful iterations consume two selector draws apiece.
02:D2A7   8  16   SEP #$10          ; Restore byte indexes on exhaustion and early allocation failure.
02:D2A9   8   8   RTS               ; The caller proceeds with the map increment regardless of the number allocated.
```

### 00:DA97

Find a free 32-byte type 1 slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8  16   REP #$30          ; Force word registers for the search.
00:DA99  16  16   LDX #$1818        ; Start at $1818.
00:DA9C  16  16   LDA $0000,X       ; Test the first word, including the initialization latch.
00:DA9F  16  16   BEQ $00:DAFF      ; Zero reaches the shared success return.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Advance by $20 bytes.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18        ; End at $1D18 exclusive, covering forty slots.
00:DAAA  16  16   BCC $00:DA9C      ; Keep searching in ascending address order.
00:DAAC  16  16   SEP #$20          ; Return byte A and word indexes.
00:DAAE   8  16   LDA #$01          ; Return nonzero on failure.
00:DAB0   8  16   RTL
```

### 00:DAFF

Shared success return from the type 1 allocator.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; SEP sets Z and byte A while preserving X and Y as words.
00:DB01   8  16   RTL
```

### 08:E2D4

Copy the breakable's position into one fragment.

```asm
; Source    M   X   Instruction       Interpretation
08:E2D4  16  16   LDA $05
08:E2D6  16  16   STA $0005,X       ; Store integer X at child offset five.
08:E2D9  16  16   LDA $08
08:E2DB  16  16   STA $0008,X       ; Store integer Y at offset eight. Neither fractional byte is written here.
08:E2DE  16  16   RTL
```

### 00:D813

Test residence with unsigned word comparisons.

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8   8   REP #$20          ; Widen A for both relative coordinates.
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D         ; Subtract camera X from integer actor X.
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040        ; Bias by 64 pixels.
00:D81F  16   8   CMP #$0180        ; Test unsigned X against 384. For ordinary coordinates the relative interval is [-64,320).
00:D822  16   8   BCS $00:D831      ; An X failure returns set carry immediately.
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60         ; Subtract camera Y.
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040        ; Apply the same bias to Y.
00:D82E  16   8   CMP #$0160        ; The unsigned limit 352 gives relative interval [-64,288).
00:D831  16   8   SEP #$20          ; Narrow A without changing the comparison carry.
00:D833   8   8   RTL
```

### 00:DB4B

Rearm a departing receiver before freeing it.

```asm
; Source    M   X   Instruction       Interpretation
00:DB4B   8   8   SEP #$20
00:DB4D   8   8   REP #$10          ; Use a word index for the source status link.
00:DB4F   8  16   LDX $0C           ; Read the linked offset, if any.
00:DB51   8  16   BEQ $00:DB5C      ; A zero link skips the external write.
00:DB53   8  16   PHB
00:DB54   8  16   LDA #$7E
00:DB56   8  16   PHA
00:DB57   8  16   PLB               ; Select WRAM bank $7E.
00:DB58   8  16   STZ $0000,X       ; Clear one source status byte so later admission is possible.
00:DB5B   8  16   PLB               ; Restore the data bank.
```

### 00:DB5C

Free a receiver or fragment without touching the linked row.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20          ; Widen A. The departure path can also arrive with word indexes, unused here.
00:DB5E  16   8   STZ $00           ; Clear activity and the initialization latch.
00:DB60  16   8   STZ $02           ; Clear the word at offset two.
00:DB62  16   8   STZ $0E           ; Clear offsets $0E and $0F, retaining the link and coordinate fractions.
00:DB64  16   8   SEP #$20          ; Return byte A.
00:DB66   8   8   RTL
```

### 80:D018

Type 1 dispatch for the requested child.

```asm
; Source    M   X   Instruction       Interpretation
80:D018   8   8   LDA $0A           ; Load the child ID. The small-object loop forces byte registers at $D00E.
80:D01A   8   8   ASL A             ; Double $37 to byte offset $6E.
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; The word at $F653 plus $6E selects the child veneer.
```

### 80:F7EA

Enter the shared fragment handler.

```asm
; Source    M   X   Instruction       Interpretation
80:F7EA   8   8   JSL $01F068       ; Call $01:F068 with D now pointing at the type 1 slot.
80:F7EE   8   8   RTS               ; Return to the type 1 loop.
```

### 01:F068

Distinguish first initialization from subsequent fragment updates.

```asm
; Source    M   X   Instruction       Interpretation
01:F068   8   8   LDA $01           ; Read the fragment's own latch.
01:F06A   8   8   BEQ $01:F06F      ; Zero enters initialization.
01:F06C   8   8   JMP $F0F1         ; All subsequent calls jump to the flight update.
```

### 01:F06F

Use the ID-$37 directory and draw horizontal and vertical speeds separately.

```asm
; Source    M   X   Instruction       Interpretation
01:F06F   8   8   INC $01           ; Mark the fragment initialized.
01:F071   8   8   REP #$20          ; Widen only A while X retains its byte width.
01:F073  16   8   LDA #$EB38        ; Default to the other fragment family.
01:F076  16   8   LDX $0A
01:F078  16   8   CPX #$37          ; Compare byte ID against $37.
01:F07A  16   8   BNE $01:F07F      ; Other IDs keep the default pointer.
01:F07C  16   8   LDA #$ED34        ; Every child produced by this receiver uses the $ED34 base.
01:F07F  16   8   STA $0E           ; Save the short descriptor directory address temporarily.
01:F081  16   8   REP #$10          ; Widen both indexes before using the subtype.
01:F083  16  16   LDA $0B
01:F085  16  16   AND #$007F        ; Isolate the low seven bits of the child parameter.
01:F088  16  16   ASL A             ; Two shifts select a four-byte descriptor.
01:F089  16  16   ASL A
01:F08A  16  16   TAY               ; Retain the record offset in Y across both random draws.
01:F08B  16  16   SEP #$20
01:F08D   8  16   LDA #$00
01:F08F   8  16   XBA               ; Clear the hidden high accumulator byte before TAX.
01:F090   8  16   LDA ($0E),Y       ; Read byte zero of the selected record.
01:F092   8  16   TAX
01:F093   8  16   LDA $7F8200,X
01:F097   8  16   STA $18           ; Cache the resolved attribute.
01:F099   8  16   LDA $11
01:F09B   8  16   BIT #$0E
01:F09D   8  16   BNE $01:F0AB      ; Preserve existing attribute bits if present. The parent's $30 has none in mask $0E.
01:F09F   8  16   AND #$70
01:F0A1   8  16   STA $11
01:F0A3   8  16   LDA $7F8300,X
01:F0A7   8  16   AND #$0F
01:F0A9   8  16   TSB $11           ; Merge the cached low nibble.
01:F0AB   8  16   INY
01:F0AC   8  16   INY
01:F0AD   8  16   INY
01:F0AE   8  16   LDA ($0E),Y
01:F0B0   8  16   STA $12           ; Store descriptor byte three.
01:F0B2   8  16   DEY
01:F0B3   8  16   DEY
01:F0B4   8  16   LDA ($0E),Y
01:F0B6   8  16   STA $16           ; Store descriptor byte one.
01:F0B8   8  16   STZ $10           ; Initialize the update counter.
01:F0BA   8  16   REP #$20          ; Widen A for the flag and speed operations.
01:F0BC  16  16   BIT $0A           ; Word BIT at +$0A reads the sign of subtype byte +$0B.
01:F0BE  16  16   BPL $01:F0DF      ; A clear bit skips velocity generation. The parent always sets that bit.
01:F0C0  16  16   LDA #$0030
01:F0C3  16  16   STA $1E           ; Write $0030 across +$1E and +$1F, setting vertical acceleration and zero horizontal acceleration.
01:F0C5  16  16   JSL $08CB42       ; Draw the horizontal velocity selector on this child initialization.
01:F0C9  16  16   AND #$000E        ; Retain bits 1 through 3 as an even byte offset from zero through fourteen.
01:F0CC  16  16   TAX
01:F0CD  16  16   LDA $EE38,X       ; Read one of eight signed horizontal words from DBR:$EE38.
01:F0D0  16  16   STA $1A           ; Save the horizontal velocity.
01:F0D2  16  16   JSL $08CB42       ; Draw the vertical selector separately.
01:F0D6  16  16   AND #$000E        ; Use the same even-offset mask.
01:F0D9  16  16   TAX
01:F0DA  16  16   LDA $EE48,X       ; Read one of eight positive native vertical words from DBR:$EE48.
01:F0DD  16  16   STA $1C           ; Save the upward velocity.
01:F0DF  16  16   TDC               ; Obtain the physical slot address from D.
01:F0E0  16  16   SEC
01:F0E1  16  16   SBC #$1818        ; Subtract the first type 1 slot address.
01:F0E4  16  16   SEP #$20
01:F0E6   8  16   AND #$20          ; Isolate bit 5, the parity of a $20-byte slot index.
01:F0E8   8  16   STA $0B           ; Overwrite the original subtype with either zero or $20.
01:F0EA   8  16   INY               ; Step from descriptor byte one to byte two.
01:F0EB   8  16   LDA ($0E),Y
01:F0ED   8  16   JML $08C690       ; Tail-call sequence selection. There is no position integration on this entry.
```

### 01:F0F1

Apply the optional limit and remove far fragments before motion.

```asm
; Source    M   X   Instruction       Interpretation
01:F0F1   8   8   REP #$20
01:F0F3  16   8   LDA $0C           ; Read an optional integer Y limit.
01:F0F5  16   8   BEQ $01:F108      ; Zero bypasses the limit handling.
01:F0F7  16   8   CMP $08
01:F0F9  16   8   BCS $01:F108      ; Skip correction while unsigned limit is at least current Y.
01:F0FB  16   8   STA $08           ; Clamp the current integer Y.
01:F0FD  16   8   STZ $0C           ; Consume the limit.
01:F0FF  16   8   LDA $1C
01:F101  16   8   EOR #$FFFF        ; Negate the prior velocity using EOR and INC.
01:F104  16   8   INC A
01:F105  16   8   LSR A             ; Logical shift halves the resulting word.
01:F106  16   8   STA $1C           ; Save the adjusted vertical velocity.
01:F108  16   8   SEP #$20
01:F10A   8   8   INC $10           ; Increment the byte update counter.
01:F10C   8   8   JSL $00D813       ; Check the loose residence window before applying velocity.
01:F110   8   8   BCC $01:F11F      ; A resident fragment reaches normal flight.
01:F112   8   8   LDA $0A
01:F114   8   8   CMP #$08
01:F116   8   8   BNE $01:F11B      ; ID $37 bypasses the unrelated ID-$08 cleanup.
01:F118   8   8   DEC $0A0D
01:F11B   8   8   JML $00DB5C       ; Release the child without rearming the parent's source row.
```

### 01:F11F

Advance flight and alternate display requests by physical slot.

```asm
; Source    M   X   Instruction       Interpretation
01:F11F   8   8   JSL $00D919       ; Apply acceleration and integrate the new velocity.
01:F123   8   8   JSL $08C673       ; Advance the script before determining display eligibility.
01:F127   8   8   LDA $10
01:F129   8   8   LSR A             ; Transfer the counter's low bit to carry.
01:F12A   8   8   LDX $0B           ; Load cached slot parity without changing carry.
01:F12C   8   8   BEQ $01:F132      ; An even slot uses the opposite branch.
01:F12E   8   8   BCS $01:F138      ; An odd slot omits the display call on odd counts.
01:F130   8   8   BRA $01:F134      ; Even counts for an odd slot reach the common display test.
```

### 01:F132

An even slot requests display on odd counts.

```asm
; Source    M   X   Instruction       Interpretation
01:F132   8   8   BCC $01:F138      ; Skip an even count in an even slot.
01:F134   8   8   JML $00D859       ; Apply the tighter display interval after motion.
```

### 01:F138

No display request on equal parity.

```asm
; Source    M   X   Instruction       Interpretation
01:F138   8   8   RTL               ; Movement and script advancement have already taken place.
```

### 00:D919

The fragment uses the velocity-after-acceleration update.

```asm
; Source    M   X   Instruction       Interpretation
00:D919   8   8   PHP
00:D91A   8   8   REP #$20          ; Widen A for signed velocity calculations.
00:D91C  16   8   SEC
00:D91D  16   8   LDA $1E
00:D91F  16   8   AND #$00FF        ; Keep the vertical acceleration byte, $30 for these fragments.
00:D922  16   8   SBC $1C           ; Subtract old velocity from acceleration and negate the result.
00:D924  16   8   EOR #$FFFF
00:D927  16   8   INC A
00:D928  16   8   STA $1C           ; Save old native vertical velocity minus $30.
00:D92A  16   8   SEC
00:D92B  16   8   LDA $1F
00:D92D  16   8   AND #$00FF        ; Keep only the horizontal acceleration byte, zero on this path.
00:D930  16   8   SBC $1A
00:D932  16   8   EOR #$FFFF
00:D935  16   8   INC A
00:D936  16   8   STA $1A           ; Save unchanged horizontal speed.
00:D938  16   8   BRA $00:D9B0      ; Enter the integrator. Native velocity adds to X and subtracts from Y.
```

### 00:D859

Separate display clipping from fragment retirement.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D         ; Compute relative X after motion.
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020        ; Bias by 32.
00:D865  16   8   CMP #$0140        ; Relative X must lie in [-32,288) for ordinary coordinates.
00:D868  16   8   BCS $00:D879      ; Failing X suppresses the display path.
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60         ; Compute relative Y.
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010        ; Bias by sixteen.
00:D874  16   8   CMP #$0100        ; Relative Y must lie in [-16,240).
00:D877  16   8   BCC $00:D87E      ; Carry clear continues display processing.
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; Clear activity for display only. This path does not clear the slot's leading byte.
00:D87D   8   8   RTL
```

### 08:DAB2

Resolve this receiver's damage row after a weapon overlap.

```asm
; Source    M   X   Instruction       Interpretation
08:DAB2  16  16   LDA $28           ; Mask the slot's row selector to one byte.
08:DAB4  16  16   AND #$00FF
08:DAB7  16  16   ASL A             ; Double $19 for directory offset $32.
08:DAB8  16  16   TAY
08:DAB9  16  16   LDA $F3A4,Y       ; Under DBR=$06 the relative word at $F3D6 is $0383.
08:DABC  16  16   CLC
08:DABD  16  16   ADC $0000         ; Add the weapon column, producing a relative byte index.
08:DAC0  16  16   TAY
08:DAC1  16  16   SEP #$20
08:DAC3   8  16   STZ $0005         ; Reset the secondary result byte.
08:DAC6   8  16   LDA $0000
08:DAC9   8  16   STA $1F2F
08:DACC   8  16   LDA #$01
08:DACE   8  16   STA $0004         ; Default the primary result to one.
08:DAD1   8  16   LDA #$00
08:DAD3   8  16   XBA
08:DAD4   8  16   LDA $F3A4,Y       ; Read the cell from $06:F727 plus the column.
08:DAD7   8  16   BPL $08:DAE7      ; The four nonnegative cells take the numeric response.
08:DAD9   8  16   STX $0000
08:DADC   8  16   AND #$7F          ; Each remaining reviewed cell is $80 and strips to offset zero.
08:DADE   8  16   TAX
08:DADF   8  16   JSR ($DB79,X)     ; Dispatch the reflection response through a bank-$08 word.
08:DAE2   8  16   LDX $0000
08:DAE5   8  16   BRA $08:DB38      ; Skip numeric damage and continue to common result handling.
```

### 08:DB7D

A reflected projectile yields zero to this breakable.

```asm
; Source    M   X   Instruction       Interpretation
08:DB7D   8  16   LDX $0000         ; Recover the weapon slot.
08:DB80   8  16   LDA #$04
08:DB82   8  16   STA $0001,X       ; Select weapon state four.
08:DB85   8  16   STZ $0002,X       ; Clear the weapon substate.
08:DB88   8  16   LDA $000A,X
08:DB8B   8  16   CMP #$04
08:DB8D   8  16   BEQ $08:DB96      ; Column four bypasses the inhibit increment in this common handler.
08:DB8F   8  16   CMP #$0F
08:DB91   8  16   BEQ $08:DB96      ; Column $0F also bypasses it. Both are numeric in row $19.
08:DB93   8  16   INC $0030,X       ; Increment the inhibit for an actual reflected column of this row.
08:DB96   8  16   STZ $0004         ; Clear the primary response, causing $02:D241 to return.
08:DB99   8  16   INC $0005         ; Mark the secondary flag before the common response.
08:DB9C   8  16   LDA #$2A
08:DB9E   8  16   JSL $00851E       ; Issue a command without changing the receiver's health.
08:DBA2   8  16   RTS
```

### 08:DAFD

Numeric result paths for the four accepted columns.

```asm
; Source    M   X   Instruction       Interpretation
08:DAFD   8  16   LDA $27
08:DAFF   8  16   AND #$7F          ; Use seven-bit health.
08:DB01   8  16   SEC
08:DB02   8  16   SBC $F3A4,Y       ; Subtract the damage cell from the selected row.
08:DB05   8  16   BMI $08:DB28      ; Negative result selects lethal response.
08:DB07   8  16   BEQ $08:DB28      ; Exact zero is also lethal.
08:DB09   8  16   STA $27           ; Store positive health. Starting at two, only damage one can reach this store.
```

### 08:DB28

Mark a lethal response for the caller.

```asm
; Source    M   X   Instruction       Interpretation
08:DB28   8  16   STZ $27           ; Clear the receiver health.
08:DB2A   8  16   LDA #$FF
08:DB2C   8  16   STA $0004         ; Save $FF as the negative primary result.
08:DB2F   8  16   LDA #$06
08:DB31   8  16   STA $0001,X       ; Set weapon state six.
08:DB34   8  16   LDA #$80
08:DB36   8  16   TSB $27           ; Set the high health flag on the common numeric path.
```

### 08:DB70

Restore the response flags consumed by the receiver.

```asm
; Source    M   X   Instruction       Interpretation
08:DB70  16  16   SEP #$30          ; Normalize byte A and indexes.
08:DB72   8   8   PLA               ; Restore the secondary response.
08:DB73   8   8   BEQ $08:DB77      ; Skip setting overflow if the secondary result is zero.
08:DB75   8   8   SEP #$40
08:DB77   8   8   PLA               ; Restore the primary byte last. Its sign and zero flags survive RTL.
08:DB78   8   8   RTL
```

### 08:CBE5

Enter the foreground update with absolute scratch X and Y.

```asm
; Source    M   X   Instruction       Interpretation
08:CBE5   8   8   JSR $CBE9         ; Call the local increment service.
08:CBE8   8   8   RTL               ; Return before the narrower display test.
```

### 08:CBE9

Increment exactly one addressed foreground word.

```asm
; Source    M   X   Instruction       Interpretation
08:CBE9   8   8   PHP               ; Save status and the receiver direct page.
08:CBEA   8   8   PHD
08:CBEB   8   8   REP #$30          ; Widen A and indexes.
08:CBED  16  16   LDA #$0000
08:CBF0  16  16   TCD               ; Set D to zero for coordinate scratch.
08:CBF1  16  16   JSR $CC3C         ; Resolve the foreground byte offset in X.
08:CBF4  16  16   LDA $7E2800,X     ; Read one word at the computed WRAM address.
08:CBF8  16  16   INC A             ; Increment all sixteen bits, wrapping on overflow.
08:CBF9  16  16   STA $7E2800,X     ; Store it before any decision about display refresh.
08:CBFD  16  16   PLD               ; Restore the receiver direct page.
08:CBFE  16  16   PLP               ; Restore byte registers.
```

### 08:CBFF

Exit the short increment routine.

```asm
; Source    M   X   Instruction       Interpretation
08:CBFF   8   8   RTS               ; Return to the long wrapper.
```

### 08:CC3C

Translate world pixels to a foreground screen and a local 16-pixel cell.

```asm
; Source    M   X   Instruction       Interpretation
08:CC3C  16  16   LDA #$E800
08:CC3F  16  16   STA $10           ; Install the low word $E800 of the layout pointer.
08:CC41  16  16   LDA #$007E
08:CC44  16  16   STA $12           ; Supply bank $7E through long-pointer scratch.
08:CC46  16  16   LDA $02
08:CC48  16  16   AND #$00F0        ; Isolate the local Y cell nibble.
08:CC4B  16  16   ASL A
08:CC4C  16  16   STA $04           ; Save the local row contribution, 32 bytes per row.
08:CC4E  16  16   LDA $00
08:CC50  16  16   AND #$00FF
08:CC53  16  16   LSR A
08:CC54  16  16   LSR A
08:CC55  16  16   LSR A
08:CC56  16  16   AND #$FFFE        ; After three shifts clear bit zero to get twice the local X cell number.
08:CC59  16  16   CLC
08:CC5A  16  16   ADC $04
08:CC5C  16  16   STA $06           ; Store the local byte offset within a 16 by 16 grid of words.
08:CC5E  16  16   LDA $00
08:CC60  16  16   XBA
08:CC61  16  16   AND #$001F        ; Use five high X bits for the screen column.
08:CC64  16  16   STA $04
08:CC66  16  16   LDA $02
08:CC68  16  16   AND #$1F00        ; Mask the corresponding screen Y bits.
08:CC6B  16  16   LSR A
08:CC6C  16  16   LSR A
08:CC6D  16  16   LSR A
08:CC6E  16  16   CLC
08:CC6F  16  16   ADC $04           ; Add the column to 32 times the screen row.
08:CC71  16  16   TAY
08:CC72  16  16   LDA [$10],Y       ; Read the layout entry at $7E:E800 plus this index.
08:CC74  16  16   AND #$00FF        ; Only the low byte is the screen selector.
08:CC77  16  16   TAY
08:CC78  16  16   XBA               ; Exchange bytes and shift once to multiply the selector by $0200.
08:CC79  16  16   ASL A
08:CC7A  16  16   CLC
08:CC7B  16  16   ADC $06           ; Add the local cell offset with word arithmetic.
08:CC7D  16  16   TAX               ; Return the offset in X for $7E:2800,X.
08:CC7E  16  16   RTS
```

### 00:B69A

Request a refresh after the map write.

```asm
; Source    M   X   Instruction       Interpretation
00:B69A   8   8   JSR $B69E         ; Call the display update helper with the same scratch coordinates.
00:B69D   8   8   RTL               ; Return to destruction regardless of refresh eligibility.
```

### 00:B69E

Enter the narrower foreground refresh test.

```asm
; Source    M   X   Instruction       Interpretation
00:B69E   8   8   PHB               ; Preserve data bank, direct page and status.
00:B69F   8   8   PHD
00:B6A0   8   8   PHP
00:B6A1   8   8   REP #$30          ; Widen A and both indexes.
00:B6A3  16  16   LDA #$0000
00:B6A6  16  16   TCD               ; Set D to zero.
00:B6A7  16  16   JSR $B7CC         ; Snapshot the foreground camera and layout bases.
00:B6AA  16  16   LDA $00
00:B6AC  16  16   SEC
00:B6AD  16  16   SBC $1FE0         ; Subtract sampled camera X.
00:B6B0  16  16   CLC
00:B6B1  16  16   ADC #$0010        ; Bias by sixteen pixels.
00:B6B4  16  16   BPL $00:B6B9      ; A nonnegative difference proceeds to the upper bound.
00:B6B6  16  16   JMP $B78A         ; Relative X below minus sixteen skips only the refresh.
```

### 00:B6B9

Apply the exclusive right edge.

```asm
; Source    M   X   Instruction       Interpretation
00:B6B9  16  16   CMP #$0120        ; The biased X limit is 288 pixels.
00:B6BC  16  16   BMI $00:B6C1      ; For ordinary distances this admits relative X below 272.
00:B6BE  16  16   JMP $B78A         ; Otherwise restore the caller without a queued update.
```

### 00:B6C1

Apply the upper Y edge.

```asm
; Source    M   X   Instruction       Interpretation
00:B6C1  16  16   LDA $02
00:B6C3  16  16   SEC
00:B6C4  16  16   SBC $1FE2         ; Subtract sampled camera Y.
00:B6C7  16  16   CLC
00:B6C8  16  16   ADC #$0010        ; Bias by sixteen pixels.
00:B6CB  16  16   BPL $00:B6D0      ; Continue on a nonnegative biased difference.
00:B6CD  16  16   JMP $B78A         ; Skip refresh above the interval.
```

### 00:B6D0

Finish the Y check.

```asm
; Source    M   X   Instruction       Interpretation
00:B6D0  16  16   CMP #$0100        ; Compare biased Y to 256.
00:B6D3  16  16   BMI $00:B6D8      ; Relative Y below 240 reaches the queue builder.
00:B6D5  16  16   JMP $B78A         ; Out-of-range cells are already changed in WRAM.
```

### 00:B6D8

Start two queue entries for the changed cell.

```asm
; Source    M   X   Instruction       Interpretation
00:B6D8  16  16   JSR $B78E         ; Compute the destination and screen reference.
00:B6DB  16  16   SEP #$20
00:B6DD   8  16   REP #$10
00:B6DF   8  16   LDX $00A6         ; Read the current queue byte offset.
00:B6E2   8  16   LDA #$80
00:B6E4   8  16   STA $7EF000,X     ; Write the first record header.
00:B6E8   8  16   STA $7EF008,X     ; Start the second entry eight bytes later.
```

### 00:B780

Commit the pair of eight-byte entries.

```asm
; Source    M   X   Instruction       Interpretation
00:B780  16  16   LDA $00A6         ; Read the queue offset after writing both records.
00:B783  16  16   CLC
00:B784  16  16   ADC #$0010        ; Advance by sixteen bytes.
00:B787  16  16   STA $00A6         ; Publish the new cursor.
00:B78A  16  16   PLP               ; Restore status at the common exit, also reached by the offscreen branches.
```

### 00:B78B

Restore the breakable's context.

```asm
; Source    M   X   Instruction       Interpretation
00:B78B   8   8   PLD               ; Restore D.
00:B78C   8   8   PLB               ; Restore DBR.
00:B78D   8   8   RTS
```

### 80:CEE4

Choose the type 3 pass before small-object dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:CEE4   8   8   LDA $1F27         ; Test the actor-pass restriction.
80:CEE7   8   8   BEQ $80:CEEE      ; A zero gate runs the ordinary actor loop.
80:CEE9   8   8   JSR $D1E3         ; Otherwise select the restricted loop.
80:CEEC   8   8   BRA $80:CEF1      ; Skip the ordinary call.
```

### 80:CEEE

Ordinary actor call in the reviewed gameplay loop.

```asm
; Source    M   X   Instruction       Interpretation
80:CEEE   8   8   JSR $D1C1         ; Run the receiver before the later camera and type 1 passes.
```

### 80:CF2F

Choose the later small-object pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CF2F   8   8   LDX $1F29         ; The fragment pass has a distinct restriction byte.
80:CF32   8   8   BEQ $80:CF39      ; A clear gate selects the ordinary pass.
80:CF34   8   8   JSR $D02D         ; A restricted pass may defer a newly activated fragment.
80:CF37   8   8   BRA $80:CF3C      ; Skip the ordinary call.
```

### 80:CF39

Ordinary child dispatch follows the actor pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CF39   8   8   JSR $D008         ; An active type 1 child can initialize in the same gameplay update as its parent breaks.
```

### 08:D79A

Scan the receiver's eligible weapon contacts.

```asm
; Source    M   X   Instruction       Interpretation
08:D79A   8   8   REP #$50          ; Widen the indexes and clear V while retaining byte A.
08:D79C   8  16   LDA $27
08:D79E   8  16   AND #$7F          ; Strip the old health flag.
08:D7A0   8  16   STA $27           ; Store the seven-bit value.
08:D7A2   8  16   BEQ $08:D7D0      ; Reject zero health.
08:D7A4   8  16   LDA $30
08:D7A6   8  16   BNE $08:D7D0      ; A nonzero receiver inhibit prevents contact.
08:D7A8   8  16   LDA $0E
08:D7AA   8  16   BEQ $08:D7D0      ; Require a nonzero activity byte.
08:D7AC   8  16   LDX #$10D8        ; Start with the first weapon slot.
08:D7AF   8  16   SEP #$20
08:D7B1   8  16   LDA $0000,X
08:D7B4   8  16   BEQ $08:D7C4      ; Skip an inactive weapon.
08:D7B6   8  16   LDA $0030,X
08:D7B9   8  16   BNE $08:D7C4      ; Skip a weapon with a nonzero inhibit.
08:D7BB   8  16   JSL $08D865       ; Test the two descriptors for overlap.
08:D7BF   8  16   BCC $08:D7C4      ; No overlap continues the search.
08:D7C1   8  16   JMP $DA9B         ; The first overlap transfers to weapon response handling.
```

### 08:D7C4

Advance the weapon scan or return zero.

```asm
; Source    M   X   Instruction       Interpretation
08:D7C4   8  16   REP #$21          ; Use word A with carry cleared for address arithmetic.
08:D7C6  16  16   TXA
08:D7C7  16  16   ADC #$0040        ; Move by one $40-byte weapon slot.
08:D7CA  16  16   TAX
08:D7CB  16  16   CMP #$1318        ; The exclusive limit is $1318, so there are nine slots.
08:D7CE  16  16   BCC $08:D7AF      ; Continue scanning in ascending order.
08:D7D0  16  16   SEP #$30          ; Restore both widths to eight bits on exhaustion or early rejection.
08:D7D2   8   8   LDA #$00          ; Return zero to the receiver.
08:D7D4   8   8   RTL
```

## Sources

- `docs/parity/x2-spin-wheel/drillable-blocks.md`
- `docs/parity/x2-spin-wheel/drillable-block-source.json`
- `docs/parity/native-code/x2/x2-boss-damage.md`
- `docs/parity/native-code/x2/x2-proximity.md`
- `tools/parity/extract_breakable_source.py`
- `tools/levels/x2-breakables.json`
- `tools/levels/hooks/x2_breakables.py`
- `XSharpShared/Engine/Levels/NativeBreakableCatalog.cs`
- `XSharp/Engine/Entities/Objects/Breakable.cs`
- `XSharp.Enemies.X2/X2DebrisMotion.cs`
- `XSharp.Enemies.X2/X2EnemyDebris.cs`
- `XSharp.Tests/BreakableTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/01.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/03.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/10.xlevel`

## Open questions

- The 17 packaged func_breakable entities match the source positions and the shared two-HP policy. The host preset accepts Spin Wheel, Shoryuken and Giga Crush, reflects rejected weapon projectiles and increments the local map ID. The C# OnExplode path applies the map change before PlayBreakEffects. These presets provide no explosion offsets or native type 1 debris requests, while the original prepares the children before changing the map.
- X2DebrisMotion has matching velocity tables and alternating draw logic, but Initialize excludes every raw subtype $9E through $A6 and every low-seven-bit index $1E through $26 produced here. These children use ID $37's $ED34 directory. Existing support for other debris families cannot establish these variant bindings.
- A full pool prevents further requests, and intervening updates can consume random values before any allocated child runs. No exact random sequence, child initialization cadence, allocator pressure or whole-scene timing was measured. The child checks an optional +$0C limit that the parent does not set. Slot history and map-reference sharing in other stages were not established.
- The short data reads assume normal DBR=$06. The source has explicit camera intervals for actor retirement and refreshing the changed cell. The packaged proximity flags alone do not establish identical bounds or update ordering in XSharp. This review used code and retained packages only.
