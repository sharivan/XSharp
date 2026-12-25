# X3 — Unplaced BG3 scroll bands

X3 USA revision byte $00, SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Type 2 selector $06 has a unique veneer at $80:F733 and reaches $03:F95C. All 15 ROM streams located through $3C:CE4B agree with the placement inventory for all 673 type 2 records. None uses $06. The same absence was checked across the 14 primary packages and their one alternate Vile-alive stream. The controller rejects a second instance, reserves an HDMA descriptor and updates three moving BG3 scroll bands and a one-line tail while camera X is in [$0B00, $1680). The first out-of-range update selects cleanup, and the next dispatch releases the descriptor. Initialization and cleanup have different return widths. The standard pass at $00:DB5D tests a nonzero active byte. The restricted pass at $00:DB7E requires bit 7. Both select byte widths and double the ID for an indexed JSR through $00:F6CF. Both widen A and clear carry after the veneer before advancing D by $10. The bank $08 interrupt image runs in bank $7E. Its descriptor loop at ROM $08:8156 visits seven rows at $08D1 + 7*i for channels 7 through 1. On the ordinary display path $08:8314..8329 publishes the channel mask and, when nonzero, copies $50 bytes from $00:0952 to $00:0902. This links the controller staging rows to the HDMA source.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 slot direct page | +$01 | 1 | Even state byte used as a table offset. $00 initializes, $02 updates, $04 deactivates the reserved descriptor. | `03:F95C`, `03:F95E`, `03:F970`, `03:F9A4` |
| Type 2 slot direct page | +$02 | 1 | Byte displacement from $08D1 for the reserved seven-byte descriptor. The normal consumer reads offsets $00, $07, $0E, $15, $1C, $23 and $2A. | `03:FA42`, `03:F988`, `03:F98A` |
| Type 2 slot direct page | +$03 | 1 | Initialized to one. This routine does not branch on it. | `03:F974` |
| Type 2 slot direct page | +$05 | 2 | Wrapping horizontal phase. Reset before allocation and decremented once per in-range update. Logical divisions by two, four and eight control the first three horizontal scroll words. | `03:F97E`, `03:F9AF`, `03:F9B5`, `03:F9B7`, `03:F9CA`, `03:F9D4`, `03:F9DE` |
| Type 2 slot direct page | +$08 | 2 | Zeroed on initialization. The running branch obtains its vertical input from camera Y instead. | `03:F980`, `03:F9E7` |
| Camera origin | $1E5D | 2 | Unsigned camera X. Updates run from $0B00 inclusive to $1680 exclusive. Half the displacement from the lower bound becomes the base scroll. | `03:F993`, `03:F996`, `03:F99B`, `03:F9B8`, `03:F9BC`, `03:F9BF` |
| Camera origin | $1E60 | 2 | Camera Y. The difference from $0400 wraps as a 16-bit word before logical division by sixteen. | `03:F9E7`, `03:F9EB`, `03:F9FB`, `03:F9FF` |
| Low WRAM | $00BD..$00C0 | 4 | BG3 horizontal and vertical scroll shadows. Initialization clears both words. In-range updates write only the horizontal word here. | `03:F978`, `03:F97B`, `03:F9C0` |
| Low WRAM | $0000..$0003 | 4 | Two absolute scratch words, distinct from the slot direct page. The first holds D and then V. The second holds H and then V >> 1. | `03:F9C3`, `03:F9EE`, `03:F9FF`, `03:FA03`, `03:FA1F` |
| HDMA descriptor at $08D1 + X | +$00 | 1 | Active marker. A zero value allows allocation. Increment publishes the descriptor. Normal cleanup clears only this byte. | `03:FA36`, `03:FA39`, `03:FA62`, `03:F98A` |
| HDMA descriptor at $08D1 + X | +$01 | 2 | DMAP $03 and BBAD $11 select two consecutive writes to $2111 followed by two to $2112. | `03:FA46`, `03:FA4B` |
| HDMA descriptor at $08D1 + X | +$03 | 3 | Direct table address assembled from $02, $09 and $00 in little-endian order. The table is in low WRAM, distinct from its producer buffer. | `03:FA50`, `03:FA55`, `03:FA5A` |
| HDMA descriptor at $08D1 + X | +$06 | 1 | Indirect bank byte set to zero even though the controller uses direct mode. | `03:FA5F` |
| Scroll staging rows at $0952 + 5*i | +$00 | 1 | Line-control byte. Rows 0 through 2 use ($20 - lowByte(V)) modulo $100, row 3 uses $01. A zero control ends the table, so the four stored records need not all be consumed. | `03:FA1F`, `03:FA22`, `03:FA25`, `03:FA28`, `03:FA2D` |
| Scroll staging rows at $0952 + 5*i | +$01 | 2 | Horizontal scroll word. The moving rows add phase shifted by one, two or three bits to H. The last row uses H. | `03:F9D0`, `03:F9DA`, `03:F9E4`, `03:F9C6` |
| Scroll staging rows at $0952 + 5*i | +$03 | 2 | Vertical word. Rows 0, 1 and 2 use V, 2V and 3V. The last uses the wrapped difference cameraY - $05A8. | `03:FA09`, `03:FA10`, `03:FA17`, `03:F9F5`, `03:FA67`, `03:FA6A`, `03:FA6D`, `03:FA70` |
| Scroll staging buffer | $0966 | 1 | Zero terminator immediately after four five-byte records. | `03:FA30` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F734` | `5C F9 03` | encoded | `03:F95C` | `80:F733` | Three-byte little-endian operand for the only selector in the X3 type 2 directory that calls this controller. |
| `03:F961` | `67 F9` | `03` | `03:F967` | `03:F95E` | Entry +$00 initializes the slot if no other active slot has the same ID. |
| `03:F963` | `91 F9` | `03` | `03:F991` | `03:F95E` | Entry +$02 tests horizontal camera bounds before building the scroll table. |
| `03:F965` | `88 F9` | `03` | `03:F988` | `03:F95E` | Entry +$04 disables the reserved descriptor before retiring the slot. |
| `03:F968` | `E8 D3 04` | encoded | `04:D3E8` | `03:F967` | Long call to the matching-ID scan. Its comparison excludes the current direct page from the returned count. |
| `03:F985` | `34 FA` | `03` | `03:FA34` | `03:F984` | Bank $03 local call to reserve a direct HDMA descriptor. |
| `03:F98E` | `17 D9 02` | encoded | `02:D917` | `03:F98D` | Long tail jump to the marker-rearming retirement entry. Its RTL uses the return address supplied by the veneer. |
| `03:F9AA` | `AD F9` | `03` | `03:F9AD` | `03:F9A9` | Near call to the four-record scroll table builder in bank $03. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:F733

Enter the controller through the selector $06 veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F733   8   8   JSL $03F95C       ; The directory word at $80:F6DB is $F733. The bank $00 dispatch uses the same LoROM bytes as this bank $80 mirror. JSL sets PBR to $03.
80:F737   8   8   RTS               ; RTS returns to the indexed JSR. This fixed-width opcode is unaffected by the returning M and X flags.
```

### 03:F95C

Dispatch on the current controller state.

```asm
; Source    M   X   Instruction       Interpretation
03:F95C   8   8   LDX $01           ; The slot is direct page. The normal dispatcher supplies 8-bit X for this unscaled offset.
03:F95E   8   8   JMP ($F961,X)     ; Read a 16-bit target in PBR $03 from the three consecutive words at $F961. There is no local index check.
```

### 03:F967

Reject a duplicate or initialize the scrolling controller.

```asm
; Source    M   X   Instruction       Interpretation
03:F967   8   8   JSL $04D3E8       ; The shared scan checks the sixteen slots at $1D18..$1E17 for the same +$0A ID and returns Y as twice the number of other matches. SEP #$30 at $04:D41A leaves byte widths.
03:F96B   8   8   TYA
03:F96C   8   8   BNE $03:F98D      ; Nonzero Y jumps straight to retirement at $03:F98D. It skips descriptor release because this slot has not reserved one.
03:F96E   8   8   LDA #$02
03:F970   8   8   STA $01           ; Set state $02. The camera range is first checked on a later dispatch.
03:F972   8   8   LDA #$01
03:F974   8   8   STA $03           ; Write $01 to the local byte at +$03.
03:F976   8   8   REP #$20          ; Use word clears for both scroll shadows and both local words.
03:F978  16   8   STZ $00BF         ; Reset the BG3 vertical scroll shadow.
03:F97B  16   8   STZ $00BD         ; Reset the BG3 horizontal scroll shadow.
03:F97E  16   8   STZ $05           ; Initialize the wrapping phase to zero.
03:F980  16   8   STZ $08           ; Zero the word at +$08. No subsequent use is visible here.
03:F982  16   8   SEP #$20          ; Return to byte mode for the descriptor search.
03:F984   8   8   JSR $FA34         ; The local helper returns with 16-bit A and 8-bit indexes.
```

### 03:F987

Return from initialization with word A.

```asm
; Source    M   X   Instruction       Interpretation
03:F987  16   8   RTL               ; The final REP #$20 of the allocation helper is still in effect. The veneer RTS is width independent.
```

### 03:F988

Release a reserved row and retire the event.

```asm
; Source    M   X   Instruction       Interpretation
03:F988   8   8   LDX $02           ; Recover the descriptor byte offset saved at allocation.
03:F98A   8   8   STZ $08D1,X       ; Clear only that row’s active byte, leaving its transfer settings and the shared scroll data untouched.
03:F98D   8   8   JML $02D917       ; The duplicate branch joins here. $02:D917 clears the bank $7E marker if the +$0C pointer is nonzero, clears words at +$00, +$02 and +$0E, and returns with byte A and word X.
```

### 03:F991

Check the unsigned camera interval and defer release on exit.

```asm
; Source    M   X   Instruction       Interpretation
03:F991   8   8   REP #$20
03:F993  16   8   LDA $1E5D         ; Read the horizontal camera origin as a word.
03:F996  16   8   CMP #$0B00
03:F999  16   8   BCC $03:F9A0      ; Below $0B00, branch to the state change without updating any bands.
03:F99B  16   8   CMP #$1680
03:F99E  16   8   BCC $03:F9A7      ; Only a value strictly below $1680 after the lower test reaches the update branch.
03:F9A0  16   8   SEP #$20
03:F9A2   8   8   LDA #$04
03:F9A4   8   8   STA $01           ; Select state $04. Cleanup runs on a subsequent dispatch, even if camera X returns to range.
03:F9A6   8   8   RTL
```

### 03:F9A7

Run the scroll update on the in-range branch.

```asm
; Source    M   X   Instruction       Interpretation
03:F9A7  16   8   SEP #$20          ; The upper comparison leaves A wide. Restore byte A before calling.
03:F9A9   8   8   JSR $F9AD         ; Compute the next table at $0952. The helper finishes with M8 and X8.
03:F9AC   8   8   RTL               ; Return to the veneer without changing the active state.
```

### 03:F9AD

Compute three scrolling rows, the final fixed row and the terminator.

```asm
; Source    M   X   Instruction       Interpretation
03:F9AD   8   8   REP #$30          ; Use 16-bit A and Y for all positions. The arithmetic below assumes binary mode.
03:F9AF  16  16   LDA $05
03:F9B1  16  16   CLC
03:F9B2  16  16   ADC #$FFFF        ; Add $FFFF with carry clear to decrement the phase modulo $10000. The first update changes zero to $FFFF.
03:F9B5  16  16   STA $05
03:F9B7  16  16   TAY               ; Keep the phase in Y. Its subsequent divisions are logical shifts.
03:F9B8  16  16   LDA $1E5D
03:F9BB  16  16   SEC
03:F9BC  16  16   SBC #$0B00        ; Subtract the accepted left boundary $0B00.
03:F9BF  16  16   LSR A             ; Compute horizontal base H = (cameraX - $0B00) >> 1, in the range $0000 through $05BF.
03:F9C0  16  16   STA $00BD         ; Store H in the BG3 horizontal shadow.
03:F9C3  16  16   STA $0002         ; Use the absolute scratch word at $0002 for H.
03:F9C6  16  16   STA $0962         ; The last row takes H directly.
03:F9C9  16  16   TYA
03:F9CA  16  16   LSR A             ; Shift the unsigned phase right once. The first update changes $FFFF to $7FFF.
03:F9CB  16  16   TAY
03:F9CC  16  16   CLC
03:F9CD  16  16   ADC $0002
03:F9D0  16  16   STA $0953         ; Write row 1 X as H + (phase >> 1).
03:F9D3  16  16   TYA
03:F9D4  16  16   LSR A             ; Shift the previous quotient again.
03:F9D5  16  16   TAY
03:F9D6  16  16   CLC
03:F9D7  16  16   ADC $0002
03:F9DA  16  16   STA $0958         ; Write row 2 X as H + (phase >> 2).
03:F9DD  16  16   TYA
03:F9DE  16  16   LSR A             ; One further logical shift divides the original phase by eight.
03:F9DF  16  16   TAY
03:F9E0  16  16   CLC
03:F9E1  16  16   ADC $0002
03:F9E4  16  16   STA $095D         ; Write row 3 X as H + (phase >> 3).
03:F9E7  16  16   LDA $1E60
03:F9EA  16  16   SEC
03:F9EB  16  16   SBC #$0400        ; Form D = (cameraY - $0400) modulo $10000. No vertical admission check precedes this subtraction.
03:F9EE  16  16   STA $0000         ; Save the unscaled difference temporarily.
03:F9F1  16  16   CLC
03:F9F2  16  16   ADC #$FE58        ; Add $FE58, equivalent to subtracting $01A8 modulo $10000.
03:F9F5  16  16   STA $0964         ; The last row uses cameraY - $05A8 modulo $10000.
03:F9F8  16  16   LDA $0000
03:F9FB  16  16   LSR A             ; Four logical shifts form V = D >> 4.
03:F9FC  16  16   LSR A
03:F9FD  16  16   LSR A
03:F9FE  16  16   LSR A
03:F9FF  16  16   STA $0000         ; Replace the temporary with V for both vertical steps and the count calculation.
03:FA02  16  16   LSR A
03:FA03  16  16   STA $0002         ; Store V >> 1 over H in scratch. This routine does not read the new value again.
03:FA06  16  16   LDA $0000
03:FA09  16  16   STA $0955         ; First-row Y is V.
03:FA0C  16  16   CLC
03:FA0D  16  16   ADC $0000
03:FA10  16  16   STA $095A         ; Second-row Y is twice V.
03:FA13  16  16   CLC
03:FA14  16  16   ADC $0000
03:FA17  16  16   STA $095F         ; Third-row Y is three times V.
03:FA1A  16  16   SEP #$30          ; Restore byte widths for the control bytes.
03:FA1C   8   8   LDA #$20
03:FA1E   8   8   SEC
03:FA1F   8   8   SBC $0000         ; Compute ($20 - lowByte(V)) modulo $100. There is no clamp or separate repeat-bit mask.
03:FA22   8   8   STA $0952         ; Store the same raw line-control byte in all three moving row headers.
03:FA25   8   8   STA $0957
03:FA28   8   8   STA $095C
03:FA2B   8   8   LDA #$01
03:FA2D   8   8   STA $0961         ; Set the last row control to one.
03:FA30   8   8   STZ $0966         ; Terminate the table with a zero control byte.
03:FA33   8   8   RTS
```

### 03:FA34

Search for an unused seven-byte HDMA descriptor.

```asm
; Source    M   X   Instruction       Interpretation
03:FA34   8   8   LDX #$00          ; Start with byte X = 0.
03:FA36   8   8   LDA $08D1,X       ; Test the active marker of the current row.
03:FA39   8   8   BEQ $03:FA42      ; Reserve only a zero row.
03:FA3B   8   8   TXA
03:FA3C   8   8   CLC
03:FA3D   8   8   ADC #$07          ; Advance by seven modulo 256. No check limits this search to the seven rows consumed by the display loop.
03:FA3F   8   8   TAX
03:FA40   8   8   BRA $03:FA36      ; Test the next candidate.
```

### 03:FA42

Set the BG3 HDMA parameters before publishing the row.

```asm
; Source    M   X   Instruction       Interpretation
03:FA42   8   8   STX $02           ; Save the descriptor byte offset at +$02 for retirement.
03:FA44   8   8   LDA #$03
03:FA46   8   8   STA $08D2,X       ; DMAP = $03 selects direct mode 3, two writes each to the first and next ports.
03:FA49   8   8   LDA #$11
03:FA4B   8   8   STA $08D3,X       ; BBAD = $11 selects BG3 horizontal and vertical scroll ports $2111 and $2112.
03:FA4E   8   8   LDA #$02
03:FA50   8   8   STA $08D4,X       ; Set the table address low byte to $02.
03:FA53   8   8   LDA #$09
03:FA55   8   8   STA $08D5,X       ; The high byte $09 gives address $0902.
03:FA58   8   8   LDA #$00
03:FA5A   8   8   STA $08D6,X       ; The table bank is $00, giving the low WRAM mirror $00:0902.
03:FA5D   8   8   LDA #$00
03:FA5F   8   8   STA $08D7,X       ; Set the indirect bank field to zero. The selected mode is direct.
03:FA62   8   8   INC $08D1,X       ; Increment the zero marker to one after writing all six transfer parameters, before clearing the vertical staging words.
03:FA65   8   8   REP #$20          ; Widen A for the four initial word clears.
03:FA67  16   8   STZ $0955         ; Clear the first vertical field at $0955.
03:FA6A  16   8   STZ $095A         ; Clear the second vertical field at $095A.
03:FA6D  16   8   STZ $095F         ; Clear the third vertical field at $095F.
03:FA70  16   8   STZ $0964         ; Clear the last vertical field at $0964. This helper writes neither the control bytes nor the horizontal words.
03:FA73  16   8   RTS               ; Return without narrowing A.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/x3-event-review.md`
- `tools/parity/test_native_event_handlers.py`
- `docs/parity/native-code/x3/x3-interrupts.md`
- `docs/parity/native-code/x3/x3-proximity.md`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `XSharp/Engine/Entities/Logical/ScrollingOverlay.cs`

## Open questions

- Static control flow and queue format only. No placement establishes a stage, no dynamic creator has been confirmed and no live HDMA timing or rendered result was observed. The camera interval is a sustain check after the controller exists, not evidence of activation.
- The descriptor search has no local capacity check. The normal display consumer examines seven rows. Which producer or scheduling rule guarantees a free row is unresolved.
- The packed event parameter at +$0B is not consulted by the reviewed handler. No enabled XSharp route or behavioral discrepancy is inferred for this unplaced ID.
- A generated zero count stops HDMA immediately and bit 7 can change transfer behavior. No observed camera Y range proves that the stored rows are always displayed as four ordinary bands.
- XSharp ScrollingOverlay.Advance handles activation boxes and a dedicated snowfall branch. Similar scrolling effects do not establish a mapping for $06.
