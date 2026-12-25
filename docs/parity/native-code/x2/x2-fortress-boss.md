# X2 — Roaming X-Hunter selection, child allocation and shared room setup

X2 USA type 3 actor $36 selects the first matching low nibble of $1FD6..$1FD8, loads a stage-dependent resource set, then selects again after $0040 clears. Agile keeps the slot. Serges and Violen require a free slot and leave the original actor polling its address. Model a deferred retry on exhaustion. All three bodies use the same stage-indexed coordinate reset, including fortress Violen. The actor loop sets 8-bit A and indexes at $00D1C7. The allocator returns 8-bit A and 16-bit X. Absolute ROM table examples assume DBR $06 as set at $008038..$00803B. The $00 dispatch table aliases bank $80 in this LoROM image.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 slot | +$00 | 2 | Activity byte and phase. The allocator requires both zero, while the actor loop and parent poll activity alone. | `00:D1C9`, `00:DAEA`, `04:B816`, `04:BC19`, `00:DB5E` |
| Type 3 slot | +$0A | 1 | Actor ID. $36 selects the roaming route. $56 and $5A are the child body IDs. | `00:D221`, `04:B81C` |
| Type 3 slot | +$0B | 1 | Role byte. The parent explicitly clears it on successful allocation. | `04:B793`, `04:B81F`, `29:9ADB`, `29:A295` |
| Roaming selector direct page | +$01 | 1 | Phase as a byte offset into bank $04 words. $08 waits for a child and $04 follows deactivation. | `04:B79A`, `04:B826`, `04:BC22` |
| Roaming selector direct page | +$02 | 1 | Step offset. The initial write sets $02 for loading and retries. Agile advances through $04 and $06. | `04:B7A9`, `04:B7C2`, `04:B801`, `04:B833` |
| Roaming selector direct page | +$37 | 1 | Previous resource selector saved before the first Hunter lookup. | `04:B7CB` |
| Roaming selector direct page | +$38 | 2 | Little-endian child slot base in low RAM. The parent later checks its first byte. | `04:B822`, `04:BC17` |
| Absolute low RAM | $0000 | 1 | Temporary first selector, then reused to hold the requested child ID. Absolute addressing distinguishes this from slot +$00. | `04:B7D1`, `04:B7E1`, `04:B806`, `04:B80D`, `04:B819` |
| Absolute low RAM | $0040 | 1 | Busy byte set to $10 during request setup. Any nonzero value stalls the second selection. | `00:AD2D`, `04:B7EB` |
| Absolute low RAM | $1F18 | 1 | Resource selector resulting from the stage base plus the first Hunter index. | `04:B7C8`, `04:B7E4` |
| Absolute low RAM | $1FAD | 1 | Stage number used directly for assignment comparison and base lookup. The coordinate table uses four times this number. | `04:BE70`, `04:BE7B`, `04:BE86`, `04:B7DA`, `04:BE0F`, `29:A309` |
| Absolute low RAM | $1FD6 | 3 | Three consecutive placement bytes for Agile, Serges and Violen. Only bits 0 through 3 enter each comparison. | `04:BE6B`, `04:BE76`, `04:BE81` |
| Absolute low RAM | $1F1F | 2 | Direct page base of the actor that ran shared placement. This is the child for a delegated encounter. | `04:BE0C` |
| ROM with DBR $06 | $D010 + stage | 1 | Base resource selector. Stages 1 to 8 read $10, $09, $09, $06, $09, $09, $05 and $03. A row alone does not establish a placement. | `04:B7DD` |
| ROM with DBR $06 | $CF71 + 4 * stage | 4 | Two little-endian words per stage, X origin followed by Y. For stage 9 the row is $0A00 and $0000, producing body X $0AD0 and Y $0000. | `04:BE18`, `04:BE27` |
| Absolute low RAM | $1E6E | 4 | Two copies of the X origin before the body adjustment. | `04:BE1B`, `04:BE1E` |
| Absolute low RAM | $1E78 | 2 | First global Y origin copy. | `04:BE2A` |
| Absolute low RAM | $1E7E | 2 | Second global Y origin copy. | `04:BE2D` |
| Active Hunter body direct page | +$05 | 2 | Integer X initialized to the stage X origin plus $D0. | `04:BE25` |
| Active Hunter body direct page | +$08 | 2 | Integer Y initialized to the second word of the stage row. | `04:BE30` |
| Active Hunter body direct page | +$1A | 6 | Consecutive motion words initialized to zero, zero and $0040. Serges immediately replaces the middle word with $F800. | `04:BE32`, `04:BE34`, `04:BE39`, `29:9B39` |
| Active Hunter body direct page | +$20 | 2 | Per-body word set to $CF63, $D8C5 or $DA05 respectively for Agile, Serges and Violen. Its consumer remains unreviewed. | `04:B848`, `29:9B2B`, `29:A2EE` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:D1CE` | `11 D2` | `00` | `00:D211` | `00:D1CD` | Near call from the ordinary type 3 slot loop. |
| `00:FBFA` | `68 FD` | `00` | `00:FD68` | `00:D225` | Program-bank dispatch at $FB8E + 2 times ID $36. |
| `00:FD69` | `93 B7 04` | encoded | `04:B793` | `00:FD68` | Roaming selector and Agile long call from the dispatch stub. |
| `00:FC3A` | `08 FE` | `00` | `00:FE08` | `00:D225` | Program-bank dispatch at $FB8E + 2 times ID $56. |
| `00:FE09` | `DB 9A 29` | encoded | `29:9ADB` | `00:FE08` | Serges long call from the dispatch stub. |
| `00:FC42` | `1C FE` | `00` | `00:FE1C` | `00:D225` | Program-bank dispatch at $FB8E + 2 times ID $5A. |
| `00:FE1D` | `95 A2 29` | encoded | `29:A295` | `00:FE1C` | Violen long call from the dispatch stub. |
| `04:B79F` | `A9 B7` | `04` | `04:B7A9` | `04:B79C` | Phase $00 enters the introduction table. |
| `04:B7A7` | `15 BC` | `04` | `04:BC15` | `04:B79C` | Phase $08 watches the child slot. |
| `04:B7AE` | `C0 B7` | `04` | `04:B7C0` | `04:B7AB` | Initial step $00. |
| `04:B7B0` | `EB B7` | `04` | `04:B7EB` | `04:B7AB` | Step $02 waits for loading. |
| `04:B7B2` | `2B B8` | `04` | `04:B82B` | `04:B7AB` | Step $04 starts Agile in place. |
| `04:B7CE` | `69 BE 04` | encoded | `04:BE69` | `04:B7CD` | First stage lookup. |
| `04:B7D7` | `5C DB 00` | encoded | `00:DB5C` | `04:B7D6` | No matching Hunter, clear this actor. |
| `04:B7E8` | `18 AD 00` | encoded | `00:AD18` | `04:B7E7` | Loading entry used by the roaming placement. |
| `04:B7F1` | `69 BE 04` | encoded | `04:BE69` | `04:B7F0` | Repeat selection when loading has finished. |
| `04:B7F9` | `FF B7` | `04` | `04:B7FF` | `04:B7F6` | Agile after the second stage lookup. |
| `04:B7FB` | `04 B8` | `04` | `04:B804` | `04:B7F6` | Serges after the second stage lookup. |
| `04:B7FD` | `0B B8` | `04` | `04:B80B` | `04:B7F6` | Violen after the second stage lookup. |
| `04:B811` | `E5 DA 00` | encoded | `00:DAE5` | `04:B810` | Reserve a candidate by scanning type 3 slots. |
| `29:9AE0` | `E6 9A` | `29` | `29:9AE6` | `29:9ADD` | Serges role zero. |
| `29:9AEB` | `F3 9A` | `29` | `29:9AF3` | `29:9AE8` | Serges phase zero. |
| `29:9AF8` | `04 9B` | `29` | `29:9B04` | `29:9AF5` | Serges initialization step zero. |
| `29:A2A1` | `AD A2` | `29` | `29:A2AD` | `29:A29E` | Violen phase zero. |
| `29:A2B2` | `BE A2` | `29` | `29:A2BE` | `29:A2AF` | Violen initialization step zero. |
| `04:B84B` | `0B BE 04` | encoded | `04:BE0B` | `04:B84A` | Agile long call to the shared placement routine. |
| `29:9B33` | `0B BE 04` | encoded | `04:BE0B` | `29:9B32` | Serges long call to the shared placement routine. |
| `29:A2F1` | `0B BE 04` | encoded | `04:BE0B` | `29:A2F0` | Violen long call to the shared placement routine. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D1C7

Step through active type 3 slots with the current slot in D.

```asm
; Source    M   X   Instruction       Interpretation
00:D1C7  16   8   SEP #$30          ; Select byte accumulator and indexes before dispatch.
00:D1C9   8   8   LDA $00
00:D1CB   8   8   BEQ $00:D1D0      ; Ignore inactive entries, testing the first byte only.
00:D1CD   8   8   JSR $D211         ; Dispatch this slot by ID.
00:D1D0   8   8   LDA $1F27
00:D1D3   8   8   BNE $00:D1FE      ; A nonzero global selects another path.
00:D1D5   8   8   REP #$21          ; Clear carry and widen A for the slot step.
00:D1D7  16   8   TDC
00:D1D8  16   8   ADC #$0040        ; Advance D by one $40-byte record.
00:D1DB  16   8   CMP #$10D8
00:D1DE  16   8   BCC $00:D1C6      ; Loop through $10D8 exclusive via TCD at $00D1C6.
00:D1E0  16   8   SEP #$30
00:D1E2   8   8   RTS
```

### 00:D211

Snapshot coordinates and dispatch type 3 ID.

```asm
; Source    M   X   Instruction       Interpretation
00:D211   8   8   REP #$20
00:D213  16   8   LDA $05
00:D215  16   8   STA $22           ; Save integer X.
00:D217  16   8   LDA $08
00:D219  16   8   STA $24           ; Save integer Y.
00:D21B  16   8   SEP #$20
00:D21D   8   8   LDA #$80
00:D21F   8   8   TRB $0E           ; Clear bit 7 of +$0E.
00:D221   8   8   LDA $0A           ; Read the ID from the slot selected by D.
00:D223   8   8   ASL A
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; Use the doubled ID as a byte offset into program-bank words.
```

### 00:FD68

Roaming selector and Agile entry for ID $36.

```asm
; Source    M   X   Instruction       Interpretation
00:FD68   8   8   JSL $04B793       ; Call the controller with D still selecting the actor.
00:FD6C   8   8   RTS
```

### 00:FE08

Serges entry for ID $56.

```asm
; Source    M   X   Instruction       Interpretation
00:FE08   8   8   JSL $299ADB       ; Call the controller with D still selecting the actor.
00:FE0C   8   8   RTS
```

### 00:FE1C

Violen entry for ID $5A.

```asm
; Source    M   X   Instruction       Interpretation
00:FE1C   8   8   JSL $29A295       ; Call the controller with D still selecting the actor.
00:FE20   8   8   RTS
```

### 04:B793

Separate the roaming placement from other roles.

```asm
; Source    M   X   Instruction       Interpretation
04:B793   8   8   LDA $0B
04:B795   8   8   BEQ $04:B79A      ; Zero enters the normal controller.
04:B797   8   8   JMP $BBE8         ; A different role leaves the body path.
```

### 04:B79A

Dispatch the parent phase.

```asm
; Source    M   X   Instruction       Interpretation
04:B79A   8   8   LDX $01
04:B79C   8   8   JMP ($B79F,X)     ; Byte offsets $00 and $08 select initialization and child polling.
```

### 04:B7A9

Dispatch the initialization step.

```asm
; Source    M   X   Instruction       Interpretation
04:B7A9   8   8   LDX $02
04:B7AB   8   8   JMP ($B7AE,X)     ; Use the even substate directly as a word-table byte offset.
```

### 04:B7C0

Record the previous resource selector and check Hunter availability.

```asm
; Source    M   X   Instruction       Interpretation
04:B7C0   8   8   LDA #$02
04:B7C2   8   8   STA $02           ; Enter step $02 before checking availability.
04:B7C4   8   8   JSL $08DCDD       ; Invoke shared setup before even the no-match path.
04:B7C8   8   8   LDA $1F18
04:B7CB   8   8   STA $37           ; Preserve the previous $1F18 in this slot.
04:B7CD   8   8   JSL $04BE69       ; Read the first matching Hunter index.
04:B7D1   8   8   STA $0000         ; Save the byte to absolute scratch, preserving the sign flag.
04:B7D4   8   8   BPL $04:B7DA      ; Indexes 0 through 2 proceed to the loader.
04:B7D6   8   8   JML $00DB5C       ; The negative sentinel retires this slot.
```

### 04:BE69

Match low nibbles in Agile, Serges, Violen order.

```asm
; Source    M   X   Instruction       Interpretation
04:BE69   8   8   LDY #$00          ; Start with selector zero.
04:BE6B   8   8   LDA $1FD6
04:BE6E   8   8   AND #$0F          ; Discard the high nibble, including any high ownership bits.
04:BE70   8   8   CMP $1FAD
04:BE73   8   8   BEQ $04:BE8D      ; First match wins even on duplicate stage values.
04:BE75   8   8   INY               ; Advance to Serges.
04:BE76   8   8   LDA $1FD7
04:BE79   8   8   AND #$0F
04:BE7B   8   8   CMP $1FAD
04:BE7E   8   8   BEQ $04:BE8D      ; Return one if the second stage matches.
04:BE80   8   8   INY               ; Advance to Violen.
04:BE81   8   8   LDA $1FD8
04:BE84   8   8   AND #$0F
04:BE86   8   8   CMP $1FAD
04:BE89   8   8   BEQ $04:BE8D      ; Return two if the third stage matches.
04:BE8B   8   8   LDY #$FF          ; No match sets the negative sentinel.
04:BE8D   8   8   TYA               ; Transfer selector to A and refresh N and Z.
04:BE8E   8   8   RTL
```

### 00:DB5C

Retire a placement with no Hunter.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20
00:DB5E  16   8   STZ $00           ; Clear both the active byte and phase.
00:DB60  16   8   STZ $02           ; Clear the next two state bytes.
00:DB62  16   8   STZ $0E           ; Clear the pair at +$0E.
00:DB64  16   8   SEP #$20
00:DB66   8   8   RTL
```

### 04:B7DA

Select a resource set for the stage and Hunter.

```asm
; Source    M   X   Instruction       Interpretation
04:B7DA   8   8   LDX $1FAD
04:B7DD   8   8   LDA $D010,X       ; Read one base byte per stage. With DBR $06, stage 1 yields $10.
04:B7E0   8   8   CLC
04:B7E1   8   8   ADC $0000         ; Add the first lookup result with carry cleared.
04:B7E4   8   8   STA $1F18         ; Publish the resulting selector.
04:B7E7   8   8   JML $00AD18       ; Tail-call the loader. The slot remains in step $02.
```

### 00:AD18

Bridge the long loader call to its local helper.

```asm
; Source    M   X   Instruction       Interpretation
00:AD18   8   8   JSR $AD1C         ; Run the setup routine and then return to the actor stub.
00:AD1B   8   8   RTL
```

### 00:AD1C

Start the pending operation while preserving the actor direct page.

```asm
; Source    M   X   Instruction       Interpretation
00:AD1C   8   8   PHX
00:AD1D   8   8   PHY
00:AD1E   8   8   PHP
00:AD1F   8   8   PHD
00:AD20   8   8   REP #$20
00:AD22  16   8   SEP #$10          ; The helper requests 8-bit indexes.
00:AD24  16   8   LDA #$0000
00:AD27  16   8   TCD               ; Switch D to zero.
00:AD28  16   8   LDA #$AD38        ; Prepare the address of $00AD38.
00:AD2B  16   8   LDX #$10
00:AD2D  16   8   STX $0040         ; Set the busy byte to $10.
00:AD30  16   8   JSR $81A0         ; Pass control to the common request helper.
00:AD33  16   8   PLD               ; Recover D before restoring processor flags.
00:AD34  16   8   PLP
```

### 00:AD35

Restore the indexes after PLP.

```asm
; Source    M   X   Instruction       Interpretation
00:AD35   8   8   PLY               ; Pull Y under the caller widths saved at $00AD1E.
00:AD36   8   8   PLX
00:AD37   8   8   RTS
```

### 04:B7EB

Wait for a clear busy byte and choose the actor again.

```asm
; Source    M   X   Instruction       Interpretation
04:B7EB   8   8   LDA $0040
04:B7EE   8   8   BNE $04:B82A      ; Return while busy, leaving the step unchanged.
04:B7F0   8   8   JSL $04BE69       ; Re-read assignments, independent of the first lookup.
04:B7F4   8   8   ASL A             ; Double the returned byte. No sentinel check here.
04:B7F5   8   8   TAX
04:B7F6   8   8   JMP ($B7F9,X)     ; Selectors 0, 1 and 2 use three consecutive words.
```

### 04:B7FF

Retain the original slot for Agile.

```asm
; Source    M   X   Instruction       Interpretation
04:B7FF   8   8   LDA #$04
04:B801   8   8   STA $02           ; Advance to step $04 without allocating.
04:B803   8   8   RTL
```

### 04:B804

Choose Serges.

```asm
; Source    M   X   Instruction       Interpretation
04:B804   8   8   LDA #$56
04:B806   8   8   STA $0000         ; Set the child ID to $56.
04:B809   8   8   BRA $04:B810      ; Join the same allocation path as Violen.
```

### 04:B80B

Choose Violen or enter the shared request at $04B810.

```asm
; Source    M   X   Instruction       Interpretation
04:B80B   8   8   LDA #$5A
04:B80D   8   8   STA $0000         ; Set the child ID to $5A.
04:B810   8   8   JSL $00DAE5       ; Seek a slot. Both exits keep X wide.
```

### 00:DAE5

Scan fifteen $40-byte records for a zero leading word.

```asm
; Source    M   X   Instruction       Interpretation
00:DAE5   8   8   REP #$30          ; Widen A and indexes.
00:DAE7  16  16   LDX #$0D18        ; First candidate is $0D18.
00:DAEA  16  16   LDA $0000,X       ; Both the active byte and the following phase byte must be zero.
00:DAED  16  16   BEQ $00:DAFF      ; A free slot retains its base in X.
00:DAEF  16  16   TXA
00:DAF0  16  16   CLC
00:DAF1  16  16   ADC #$0040        ; Skip one record.
00:DAF4  16  16   TAX
00:DAF5  16  16   CPX #$10D8
00:DAF8  16  16   BCC $00:DAEA      ; Stop at $10D8 exclusive.
00:DAFA  16  16   SEP #$20
00:DAFC   8  16   LDA #$01          ; No slot sets A to one and clears Z.
00:DAFE   8  16   RTL
```

### 00:DAFF

Return a free slot with Z set.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M and Z, preserving the 16-bit index width.
00:DB01   8  16   RTL
```

### 04:B814

Activate the child and retain its address only on success.

```asm
; Source    M   X   Instruction       Interpretation
04:B814   8  16   BNE $04:B828      ; Failure skips all writes. The parent can retry on another update.
04:B816   8  16   INC $0000,X       ; Increment the free slot active byte from zero.
04:B819   8  16   LDA $0000
04:B81C   8  16   STA $000A,X       ; Copy the selected ID to the new slot.
04:B81F   8  16   STZ $000B,X       ; Choose role zero.
04:B822   8  16   STX $38           ; Store the entire 16-bit child address in the parent.
04:B824   8  16   LDA #$08
04:B826   8  16   STA $01           ; Switch the parent to phase $08.
04:B828   8  16   SEP #$10          ; Restore byte indexes on both allocation exits.
04:B82A   8   8   RTL               ; Also the direct return for a busy loader.
```

### 04:BC15

Poll the child until its active byte clears.

```asm
; Source    M   X   Instruction       Interpretation
04:BC15   8   8   REP #$10
04:BC17   8  16   LDX $38           ; Read the saved 16-bit slot base.
04:BC19   8  16   LDA $0000,X       ; Check only the active byte. No identity comparison.
04:BC1C   8  16   SEP #$10
04:BC1E   8   8   BNE $04:BC2C      ; Stay in this phase while that byte is nonzero.
04:BC20   8   8   LDA #$04
04:BC22   8   8   STA $01           ; When inactive, enter phase $04.
04:BC24   8   8   LDA #$0A
04:BC26   8   8   STA $02           ; Select step $0A.
04:BC28   8   8   LDA #$01
04:BC2A   8   8   STA $33           ; Seed +$33 with one.
04:BC2C   8   8   RTL
```

### 04:B82B

Initialize Agile in the placement slot.

```asm
; Source    M   X   Instruction       Interpretation
04:B82B   8   8   JSL $00DA22       ; Apply the common type 3 defaults.
04:B82F   8   8   STZ $01           ; Override the common phase.
04:B831   8   8   LDA #$06
04:B833   8   8   STA $02           ; Select step $06.
04:B835   8   8   LDA #$02
04:B837   8   8   STA $12           ; Set +$12 to two.
04:B839   8   8   STZ $27
04:B83B   8   8   STZ $34
04:B83D   8   8   LDA #$07
04:B83F   8   8   STA $28           ; Replace the default +$28 with seven.
04:B841   8   8   STZ $35
04:B843   8   8   REP #$20
04:B845  16   8   LDA #$CF63
04:B848  16   8   STA $20           ; Write the 16-bit value $CF63.
04:B84A  16   8   JSL $04BE0B       ; Place this slot from the common stage row.
04:B84E  16   8   SEP #$20
04:B850   8   8   JSR $BC3C         ; Run the first local setup helper.
04:B853   8   8   JSR $BC6B         ; Run the second local setup helper.
04:B856   8   8   STZ $10
04:B858   8   8   LDA #$14
04:B85A   8   8   STA $33           ; Initialize +$33 to $14.
04:B85C   8   8   LDA #$03
04:B85E   8   8   STA $26           ; Initialize +$26 to three.
04:B860   8   8   LDA #$00
04:B862   8   8   JSR $BC2D         ; Invoke the local helper with A zero.
04:B865   8   8   LDA #$62
04:B867   8   8   JSL $00849D       ; Pass $62 to the shared service.
04:B86B   8   8   LDA #$1B
04:B86D   8   8   JML $008457       ; Exit through the shared service with A equal to $1B.
```

### 29:9ADB

Dispatch Serges by role.

```asm
; Source    M   X   Instruction       Interpretation
29:9ADB   8   8   LDX $0B
29:9ADD   8   8   JMP ($9AE0,X)     ; The parent explicitly initialized the child role to zero.
```

### 29:9AE6

Select the Serges phase.

```asm
; Source    M   X   Instruction       Interpretation
29:9AE6   8   8   LDX $01
29:9AE8   8   8   JMP ($9AEB,X)     ; The free leading word supplied phase zero.
```

### 29:9AF3

Select the Serges initialization step.

```asm
; Source    M   X   Instruction       Interpretation
29:9AF3   8   8   LDX $02
29:9AF5   8   8   JMP ($9AF8,X)     ; Step zero starts the body. The parent does not itself clear +$02.
```

### 29:9B04

Initialize the Serges body in its own slot.

```asm
; Source    M   X   Instruction       Interpretation
29:9B04   8   8   JSL $00DA22       ; Apply the common type 3 defaults.
29:9B08   8   8   STZ $01           ; Return to phase zero.
29:9B0A   8   8   LDA #$02
29:9B0C   8   8   STA $02           ; Advance to step $02.
29:9B0E   8   8   LDA #$02
29:9B10   8   8   STA $12
29:9B12   8   8   STZ $27
29:9B14   8   8   STZ $34
29:9B16   8   8   LDA #$09
29:9B18   8   8   STA $28           ; Write nine at +$28.
29:9B1A   8   8   STZ $35
29:9B1C   8   8   STZ $39
29:9B1E   8   8   LDA #$40
29:9B20   8   8   STA $37           ; Write $40 at +$37 in the child.
29:9B22   8   8   LDA #$03
29:9B24   8   8   STA $26           ; Set +$26 to three.
29:9B26   8   8   REP #$20
29:9B28  16   8   LDA #$D8C5
29:9B2B  16   8   STA $20           ; Write the word $D8C5.
29:9B2D  16   8   LDA #$A4C9
29:9B30  16   8   STA $31           ; Write the word $A4C9.
29:9B32  16   8   JSL $04BE0B       ; Call the shared placement routine with 16-bit A.
29:9B36  16   8   LDA #$F800
29:9B39  16   8   STA $1C           ; Override the freshly cleared +$1C word with $F800.
29:9B3B  16   8   SEP #$20
29:9B3D   8   8   JSR $9E54         ; Run the first local helper after narrowing A.
29:9B40   8   8   LDA #$00
29:9B42   8   8   JSR $A286         ; Run the second local helper with A zero.
29:9B45   8   8   LDA #$61
29:9B47   8   8   JSL $00849D       ; Pass $61 to the shared service.
29:9B4B   8   8   LDA #$1B
29:9B4D   8   8   JML $008457       ; Exit through the same service as Agile with A equal to $1B.
```

### 29:A295

Separate Violen body and other roles.

```asm
; Source    M   X   Instruction       Interpretation
29:A295   8   8   LDA $0B
29:A297   8   8   BEQ $29:A29C      ; Role zero admits the body.
29:A299   8   8   JMP $A89C         ; Nonzero roles use a separate controller.
```

### 29:A29C

Dispatch the Violen phase.

```asm
; Source    M   X   Instruction       Interpretation
29:A29C   8   8   LDX $01
29:A29E   8   8   JMP ($A2A1,X)     ; Phase zero selects the introduction.
```

### 29:A2AD

Dispatch the Violen introduction step.

```asm
; Source    M   X   Instruction       Interpretation
29:A2AD   8   8   LDX $02
29:A2AF   8   8   JMP ($A2B2,X)     ; Step zero runs initialization.
```

### 29:A2BE

Initialize roaming or fortress Violen and distinguish stage 9.

```asm
; Source    M   X   Instruction       Interpretation
29:A2BE   8   8   JSL $00DA22       ; Apply common type 3 defaults.
29:A2C2   8   8   JSL $08DCDD       ; Invoke the shared setup also called by the selector.
29:A2C6   8   8   STZ $01           ; Return to phase zero.
29:A2C8   8   8   LDA #$02
29:A2CA   8   8   STA $02           ; Advance to step $02.
29:A2CC   8   8   LDA #$02
29:A2CE   8   8   STA $12
29:A2D0   8   8   STZ $27
29:A2D2   8   8   STZ $34
29:A2D4   8   8   STZ $38           ; Clear one byte at +$38 in this body.
29:A2D6   8   8   STZ $2B
29:A2D8   8   8   LDA #$FF
29:A2DA   8   8   STA $3C           ; Set +$3C to $FF.
29:A2DC   8   8   JSR $AE6D         ; Run Violen-specific setup.
29:A2DF   8   8   STZ $35
29:A2E1   8   8   LDA #$03
29:A2E3   8   8   STA $26           ; Set +$26 to three.
29:A2E5   8   8   LDA #$1E
29:A2E7   8   8   STA $33           ; Write $1E into +$33.
29:A2E9   8   8   REP #$20
29:A2EB  16   8   LDA #$DA05
29:A2EE  16   8   STA $20           ; Write the word $DA05.
29:A2F0  16   8   JSL $04BE0B       ; Call the same room placement used by Agile and Serges.
29:A2F4  16   8   SEP #$20
29:A2F6   8   8   JSR $AC59         ; Run the first local setup helper.
29:A2F9   8   8   JSR $AC7B         ; Run the next local setup helper.
29:A2FC   8   8   LDA #$03
29:A2FE   8   8   JSR $AC40         ; Pass three to the final local helper.
29:A301   8   8   LDA #$60
29:A303   8   8   JSL $00849D       ; Pass $60 to the shared service.
29:A307   8   8   LDA #$1B
29:A309   8   8   LDX $1FAD         ; Compare the stage byte with fortress stage $09.
29:A30C   8   8   CPX #$09
29:A30E   8   8   BNE $29:A312      ; Other stages retain the $1B argument.
29:A310   8   8   LDA #$26          ; Stage $09 substitutes $26.
29:A312   8   8   JML $008457       ; Exit with the stage-dependent argument.
```

### 04:BE0B

Publish the active body and read the two stage coordinates.

```asm
; Source    M   X   Instruction       Interpretation
04:BE0B  16   8   TDC               ; Take the direct page address of the current body.
04:BE0C  16   8   STA $1F1F         ; Publish that slot as a word.
04:BE0F  16   8   LDA $1FAD
04:BE12  16   8   AND #$00FF        ; Keep only the stage byte of the word read from $1FAD.
04:BE15  16   8   ASL A
04:BE16  16   8   ASL A
04:BE17  16   8   TAX               ; Use four bytes per stage. X is an 8-bit offset.
04:BE18  16   8   LDA $CF71,X       ; Read the first little-endian word of this row.
04:BE1B  16   8   STA $1E6E         ; Copy the row X origin to both global locations.
04:BE1E  16   8   STA $1E70
04:BE21  16   8   CLC
04:BE22  16   8   ADC #$00D0        ; Add $D0 with carry clear.
04:BE25  16   8   STA $05           ; Store the resulting integer X.
04:BE27  16   8   LDA $CF73,X       ; Read the second word, two bytes into the same row.
04:BE2A  16   8   STA $1E78         ; Copy the row Y origin to both global locations.
04:BE2D  16   8   STA $1E7E
04:BE30  16   8   STA $08           ; Store unadjusted integer Y.
04:BE32  16   8   STZ $1A           ; Reset the first motion word.
04:BE34  16   8   STZ $1C           ; Reset the second motion word before any caller override.
04:BE36  16   8   LDA #$0040
04:BE39  16   8   STA $1E           ; Seed the third word with $0040.
04:BE3B  16   8   RTL               ; Return with A still wide.
```

## Sources

- `docs/bosses/X2.md`
- `EnemyExtractor/RomImage.cs`
- `docs/bosses/review/X2-OverdriveRocket.md`

## Open questions

- Static decoding only. The loader callback, stage assignment writers, award paths and fight timing need independent checks. No live trace proves data bank or selector stability on every update.
- The second lookup lacks a no-match guard. A changed assignment could supply $FF and index beyond the three jump words. Reachability is unverified. Preserve both reads when testing admission.
- Non-body roles, subsequent combat states and the parent's phase $04 after the child retires are outside this slice. Slot reuse could affect the byte-only completion test.
