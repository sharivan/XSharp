# X2 — Request selection, transfer cursor and port acknowledgement

Static CPU control only, X2 USA SHA-1 637079014421563283cded6aeaa0604597b2e33c. The long wrapper at $00:8457 saves processor status and direct page. It invokes the byte selector with direct page zero. A nonzero descriptor head triggers dependent transfers first, while a zero head compares the caller X byte with a cached selector and can tail-jump to a queue producer. The loader forms a source pointer from a three-byte record, clears the pending buffer on nonzero selectors, and waits for acknowledgements. It uses the overflow flag to distinguish a nonempty block from the terminal header. The documented entry and caller operands are ROM bus addresses. Long WRAM references here are state bytes, not relocated execution targets.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Zero direct page | +$02 | 1 | Mode byte supplied in Y for the loader, reused on the retry path. The reviewed calls use an eight-bit Y at the store. | `00:837B`, `00:83BB`, `00:847A`, `00:8493`, `00:84A2` |
| Inherited data bank | $8077+Y | 1 | Byte offset indexed by the request low byte. The routine does not verify the request range. | `00:8467`, `00:8468` |
| Inherited data bank | $8087+Y | 1 | Descriptor head selected using the offset from the first lookup. Zero selects the incoming X comparison. | `00:846B`, `00:846C`, `00:846F` |
| Inherited data bank | $8088+Y | 1 | Dependent entry at the head index plus one, advanced one byte for every request until the sentinel. | `00:848B`, `00:848E`, `00:8499` |
| Long WRAM | $7EFFFD | 1 | Cached selector used only by the zero-head comparison here. Written before the main transfer on a nonzero descriptor or a changed X. | `00:8476`, `00:8480`, `00:8484` |
| Zero direct page | +$00 | 2 | Zero-extended selector used only in the three-byte record offset calculation here. | `00:837F`, `00:8382`, `00:8385` |
| Zero direct page | +$10 | 3 | Long pointer with base word $8000 and bank nine plus the record bank component. Y adds an unsigned offset 0 to $7FFF. On crossing a 32 KiB window Y becomes zero and the bank increments. | `00:8393`, `00:839E`, `00:83D0`, `00:83D5`, `00:83D8`, `00:8405`, `00:8410`, `00:841C`, `00:8427` |
| Explicit bank $09 | $8000+3n | 3 | Address-building record. The leading word contributes its low fifteen bits and byte two contributes a bank offset. The code supplies no directory length check. No records or payload were sampled. | `00:8385`, `00:8388`, `00:838C`, `00:8397`, `00:839C` |
| Low WRAM mirror | $09A2 | 32 | Request buffer cleared at offsets $1F through zero, only on nonzero transfer selectors. | `00:83A1`, `00:83A3`, `00:83A6`, `00:83AA` |
| Low WRAM mirror | $09D3 | 2 | Two consecutive byte cursors reset separately after clearing the request buffer. | `00:83AC`, `00:83AF` |
| Long WRAM | $7EFFFE | 1 | Handshake shadow. The nonzero path samples it once and waits for the matching port byte. A completed transfer writes one. | `00:83B2`, `00:83B6`, `00:83B9`, `00:8452` |
| CPU-visible port pair | $2140 | 2 | Byte mode command and acknowledgement at the low address, combined readiness comparison as a word, and packed sequence with data during each transfer. | `00:83BD`, `00:83C5`, `00:83F3`, `00:83FB`, `00:843E`, `00:8444`, `00:8447` |
| CPU-visible port pair | $2142 | 2 | The low port first supplies a handshake comparison. Header byte four is written to the high port before byte three goes to the low port. | `00:83B6`, `00:8429`, `00:8435` |
| Explicit bank zero | $1F39 | 1 | Nonzero admits the optional request at the reviewed Magna Centipede caller. The wrapper does not retest this field. | `04:AC8A`, `04:AC8E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:AC93` | `57 84 00` | encoded | `00:8457` | `04:AC92` | Long call from the Magna Centipede gauge completion path. |
| `04:B86E` | `57 84 00` | encoded | `00:8457` | `04:B86D` | Long tail jump from Agile initialization. |
| `29:9B4E` | `57 84 00` | encoded | `00:8457` | `29:9B4D` | Long tail jump from Serges initialization. |
| `29:A313` | `57 84 00` | encoded | `00:8457` | `29:A312` | Long tail jump from Violen initialization. |
| `00:8460` | `65 84` | `00` | `00:8465` | `00:845F` | Bank zero near call under a temporary zero direct page. |
| `00:8473` | `8B 84` | `00` | `00:848B` | `00:8472` | Near call to walk dependent requests. |
| `00:847D` | `7B 83` | `00` | `00:837B` | `00:847C` | Tail jump to the primary transfer. |
| `00:8489` | `07 85` | `00` | `00:8507` | `00:8488` | Tail jump to the alternate queue producer on equality. |
| `00:8496` | `7B 83` | `00` | `00:837B` | `00:8495` | Near call to transfer one dependent item. |
| `00:84A5` | `7B 83` | `00` | `00:837B` | `00:84A4` | Direct transfer wrapper uses the same bank zero loader. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:837B

Build the source cursor, reset pending requests when necessary and wait for the port pair.

```asm
; Source    M   X   Instruction       Interpretation
00:837B   8   8   STY $02           ; All selected entries supply Y as a single mode byte with direct page zero.
00:837D   8   8   REP #$30          ; Widen both A and the indexes for address construction.
00:837F  16  16   AND #$00FF        ; Use only the incoming low byte as unsigned selector n.
00:8382  16  16   STA $00           ; Save zero-extended n.
00:8384  16  16   ASL A             ; Doubling an eight-bit value in a word clears carry.
00:8385  16  16   ADC $00           ; Add n to obtain the three-byte record offset 3n in binary arithmetic.
00:8387  16  16   TAX
00:8388  16  16   LDA $098000,X     ; Read the leading word using an explicit bank-nine address. No source records were inspected.
00:838C  16  16   AND #$7FFF        ; Keep a 15-bit initial offset for the high half of the bank.
00:838F  16  16   TAY
00:8390  16  16   LDA #$8000
00:8393  16  16   STA $10           ; Set the low word of the long indirect base to $8000.
00:8395  16  16   SEP #$20          ; Narrow A only. X and Y remain words.
00:8397   8  16   LDA $098002,X     ; Read record byte two using the same three-byte stride.
00:839B   8  16   CLC
00:839C   8  16   ADC #$09          ; Add nine to the bank component modulo 256.
00:839E   8  16   STA $12           ; Complete the long pointer at direct page $10 through $12.
00:83A0   8  16   TXA               ; Test the low byte of 3n. Since 3 is odd and n is one byte, zero identifies exactly n=0.
00:83A1   8  16   BEQ $00:83C0      ; Selector zero bypasses reset and the initial shadow comparison, entering the readiness check directly.
00:83A3   8  16   LDX #$001F        ; Start at the last byte of the 32-byte request buffer.
00:83A6   8  16   STZ $09A2,X       ; Clear one byte per iteration with A8 and X16.
00:83A9   8  16   DEX
00:83AA   8  16   BPL $00:83A6      ; Count down through index zero inclusive.
00:83AC   8  16   STZ $09D3         ; Reset the producer cursor.
00:83AF   8  16   STZ $09D4         ; Clear the adjacent cursor as well.
00:83B2   8  16   LDA $7EFFFE       ; Sample the long WRAM shadow once.
00:83B6   8  16   CMP $2142         ; Compare the sampled byte with the CPU-visible port.
00:83B9   8  16   BNE $00:83B6      ; Poll the port without rereading the shadow.
00:83BB   8  16   LDA $02
00:83BD   8  16   STA $2140         ; Submit the saved mode byte to port zero.
00:83C0   8  16   REP #$20
00:83C2  16  16   LDA #$BBAA        ; Prepare a 16-bit readiness comparison.
00:83C5  16  16   CMP $2140         ; Compare the two adjacent port bytes with $BBAA.
00:83C8  16  16   SEP #$20
00:83CA   8  16   BNE $00:83BB      ; On mismatch resend the mode, even for selector zero.
00:83CC   8  16   LDA #$CC          ; Seed the first header handshake.
00:83CE   8  16   BRA $00:8404      ; Begin with the header reader, not a payload byte.
```

### 00:83D0

Prime the first payload transfer with sequence byte zero.

```asm
; Source    M   X   Instruction       Interpretation
00:83D0   8  16   LDA [$10],Y       ; Read the first byte only after the header acknowledged a nonzero count.
00:83D2   8  16   INY
00:83D3   8  16   BPL $00:83DA      ; A negative postincrement cursor crossed the 32 KiB window.
00:83D5   8  16   LDY #$0000        ; Restart the offset at zero.
00:83D8   8  16   INC $12           ; Advance the source bank.
00:83DA   8  16   XBA               ; Put the fetched byte in the hidden high half of A.
00:83DB   8  16   LDA #$00          ; Initialize the low sequence byte to zero.
00:83DD   8  16   BRA $00:83F1      ; The first transfer needs no prior payload acknowledgement.
```

### 00:83DF

Transfer one byte per acknowledged sequence and derive the next header token.

```asm
; Source    M   X   Instruction       Interpretation
00:83DF   8  16   XBA               ; Retain the previous sequence in the hidden byte before the next fetch.
00:83E0   8  16   LDA [$10],Y       ; Fetch the next source byte from the long cursor.
00:83E2   8  16   INY
00:83E3   8  16   BPL $00:83EA      ; Skip the bank increment while Y remains positive or zero.
00:83E5   8  16   LDY #$0000        ; Restart Y after reaching $8000.
00:83E8   8  16   INC $12           ; Increment only the bank byte.
00:83EA   8  16   XBA               ; Recover the previous sequence in A low and move the payload to A high.
00:83EB   8  16   CMP $2140         ; Compare the prior sequence against port zero.
00:83EE   8  16   BNE $00:83EB      ; Wait until it matches.
00:83F0   8  16   INC A             ; Increment the sequence modulo 256.
00:83F1   8  16   REP #$20          ; Widen A to expose both bytes.
00:83F3  16  16   STA $2140         ; Write the sequence to port zero and the data byte to port one in a single word operation.
00:83F6  16  16   SEP #$20          ; Narrow A while retaining the full count in X.
00:83F8   8  16   DEX               ; Consume one byte of the unsigned transfer count.
00:83F9   8  16   BNE $00:83DF      ; Fetch the next byte if the count remains nonzero.
00:83FB   8  16   CMP $2140
00:83FE   8  16   BNE $00:83FB      ; After the final word, wait for the last sequence to be acknowledged too.
00:8400   8  16   ADC #$03          ; The successful compare set carry. In binary mode this adds four to the final sequence.
00:8402   8  16   BEQ $00:8400      ; An exact wrap to zero keeps carry set. Add four once more to avoid a zero header token.
```

### 00:8404

Read the four-byte transfer header, issue a command and select payload or return.

```asm
; Source    M   X   Instruction       Interpretation
00:8404   8  16   PHA               ; Keep the header token on the stack during header parsing.
00:8405   8  16   LDA [$10],Y       ; First header byte is count low.
00:8407   8  16   XBA               ; Move the low count byte out of the way.
00:8408   8  16   INY
00:8409   8  16   BPL $00:8410      ; Check the 15-bit cursor after every header read.
00:840B   8  16   LDY #$0000        ; Reset the offset at the end of a bank window.
00:840E   8  16   INC $12           ; Increment the source bank.
00:8410   8  16   LDA [$10],Y       ; Read the high count byte.
00:8412   8  16   XBA               ; Restore little-endian byte order in the full accumulator.
00:8413   8  16   TAX               ; TAX uses the 16-bit destination width to retain the whole count.
00:8414   8  16   INY
00:8415   8  16   BPL $00:841C      ; Continue in this bank if Y has not reached $8000.
00:8417   8  16   LDY #$0000        ; Restart the offset at zero.
00:841A   8  16   INC $12           ; Advance the bank.
00:841C   8  16   LDA [$10],Y       ; Read the first destination byte.
00:841E   8  16   XBA               ; Preserve it in the hidden accumulator high byte.
00:841F   8  16   INY
00:8420   8  16   BPL $00:8427      ; Skip the bank rollover unless Y became negative.
00:8422   8  16   LDY #$0000        ; Restart Y at zero.
00:8425   8  16   INC $12           ; Advance the source bank.
00:8427   8  16   LDA [$10],Y       ; Read the second destination byte.
00:8429   8  16   STA $2143         ; Send the high destination byte first.
00:842C   8  16   INY
00:842D   8  16   BPL $00:8434      ; Perform the same window test after byte four.
00:842F   8  16   LDY #$0000        ; Reset the offset when crossing banks.
00:8432   8  16   INC $12           ; Advance the source bank for the first payload byte.
00:8434   8  16   XBA               ; Restore the low destination byte.
00:8435   8  16   STA $2142         ; Send it to port two.
00:8438   8  16   CPX #$0001        ; Set carry exactly when the unsigned count is nonzero.
00:843B   8  16   LDA #$00
00:843D   8  16   ROL A             ; Rotate that carry into a cleared byte. Carry out is now zero.
00:843E   8  16   STA $2141         ; Write one for a nonzero count or zero for the terminal header.
00:8441   8  16   ADC #$7F          ; Adding $7F sets signed overflow only for the one case in binary mode. V survives the pull and compare.
00:8443   8  16   PLA               ; Recover the saved header token.
00:8444   8  16   STA $2140         ; Submit the token.
00:8447   8  16   CMP $2140
00:844A   8  16   BNE $00:8447      ; Wait for its echo on the same port.
00:844C   8  16   BVS $00:83D0      ; V set starts a nonempty payload. Zero count instead terminates the transfer.
00:844E   8  16   SEP #$30          ; Finish with byte widths on both indexes and A.
00:8450   8   8   LDA #$01
00:8452   8   8   STA $7EFFFE       ; Set the long WRAM shadow to one for a subsequent request.
00:8456   8   8   RTS               ; Return through the near frame established by the wrapper or its descriptor walker.
```

### 00:8457

Save the caller status and replace the actor direct page with page zero.

```asm
; Source    M   X   Instruction       Interpretation
00:8457   8   8   PHP               ; The reviewed boss callers use byte widths. PHP saves the entry flags, including M and X.
00:8458   8   8   REP #$20          ; Widen A before saving the active direct page. The inner routine will force byte widths.
00:845A  16   8   PHD               ; Save the actor direct page.
00:845B  16   8   PEA $0000         ; Push a literal zero word.
00:845E  16   8   PLD               ; Temporarily make the direct page zero.
00:845F  16   8   JSR $8465         ; Call with A16 and X8. The selector returns with A8 and X8, even when it ends in a tail jump.
```

### 00:8462

Restore the saved direct page and status after the byte-mode selector.

```asm
; Source    M   X   Instruction       Interpretation
00:8462   8   8   PLD               ; Restore the direct page from the stack.
00:8463   8   8   PLP               ; Restore caller status. This restores widths and flags, not the values of A, X or Y.
```

### 00:8464

Return under the saved caller status.

```asm
; Source    M   X   Instruction       Interpretation
00:8464   8   8   RTL               ; The illustrated callers entered in A8 and X8. A tail-jump caller has no extra frame.
```

### 00:8465

Resolve a byte selector and run the dependent requests before the primary transfer.

```asm
; Source    M   X   Instruction       Interpretation
00:8465  16   8   SEP #$30          ; Force A8 and X8. Direct internal callers also need a suitable direct page.
00:8467   8   8   TAY               ; Use the request low byte as an unsigned index.
00:8468   8   8   LDA $8077,Y       ; Fetch the descriptor offset from DBR:$8077 plus Y. The wrapper did not change DBR.
00:846B   8   8   TAY               ; Use that byte offset as the new Y.
00:846C   8   8   LDA $8087,Y       ; Read the descriptor head from DBR:$8087 plus Y.
00:846F   8   8   BEQ $00:847F      ; A zero head takes the alternate comparison using the incoming low byte of X.
00:8471   8   8   PHA               ; Preserve the nonzero head across the dependent transfers.
00:8472   8   8   JSR $848B         ; Walk the descriptor tail, preserving its byte index around each transfer.
00:8475   8   8   PLA               ; Restore the head as the primary transfer selector.
00:8476   8   8   STA $7EFFFD       ; Publish the chosen byte to long WRAM before the transfer, including the changed-X path.
00:847A   8   8   LDY #$FA          ; Prepare the primary transfer mode.
00:847C   8   8   JMP $837B         ; Reuse the existing near return address for the loader.
```

### 00:847F

Compare the incoming X byte with the last published selector.

```asm
; Source    M   X   Instruction       Interpretation
00:847F   8   8   TXA               ; X has not been assigned by the selector. TXA reads the low byte supplied by the caller.
00:8480   8   8   CMP $7EFFFD       ; Compare with the previously stored selector using long addressing.
00:8484   8   8   BNE $00:8476      ; On mismatch rejoin the store and transfer at $00:8476 with A equal to X.
00:8486   8   8   LDA #$FB          ; Prepare the alternate command only on equality.
00:8488   8   8   JMP $8507         ; Tail-jump to the command producer. Its RTS satisfies the selector caller.
```

### 00:848B

Visit descriptor tail bytes in order until the terminator.

```asm
; Source    M   X   Instruction       Interpretation
00:848B   8   8   LDA $8088,Y       ; Read one byte past the current head-relative index. DBR is inherited from the caller.
00:848E   8   8   CMP #$FF          ; Test for $FF before submitting a dependent request.
00:8490   8   8   BEQ $00:849C      ; The terminator is not submitted.
00:8492   8   8   PHY               ; Save the one-byte descriptor index because the loader uses Y as a 16-bit cursor.
00:8493   8   8   LDY #$F9          ; Prepare the dependent transfer mode.
00:8495   8   8   JSR $837B         ; The loader ends with both register widths narrowed to bytes.
00:8498   8   8   PLY               ; Recover the saved byte offset.
00:8499   8   8   INY               ; Advance one byte modulo 256. No length bound is checked in this loop.
00:849A   8   8   BRA $00:848B      ; Read the next descriptor element.
```

### 00:849C

Return at the end of the descriptor tail.

```asm
; Source    M   X   Instruction       Interpretation
00:849C   8   8   RTS               ; RTS leaves the head available to the original caller on its stack.
```

### 00:849D

Use the loader directly without consulting the selector directory.

```asm
; Source    M   X   Instruction       Interpretation
00:849D   8   8   PHD               ; This neighboring entry saves direct page but does not save status.
00:849E   8   8   PEA $0000
00:84A1   8   8   PLD               ; Install a zero direct page.
00:84A2   8   8   LDY #$F9          ; Set the mode before the direct call.
00:84A4   8   8   JSR $837B         ; Enter the same loader with an already selected byte.
00:84A7   8   8   PLD               ; Restore the previous direct page.
00:84A8   8   8   RTL               ; Return with the loader byte widths.
```

### 04:AC8A

Admit the optional request only under the global gate.

```asm
; Source    M   X   Instruction       Interpretation
04:AC8A   8   8   LDA $001F39       ; Read the gate with explicit bank-zero addressing.
04:AC8E   8   8   BEQ $04:AC96      ; Zero goes straight to RTS. Otherwise the caller loads its request byte and reaches the long call.
```

### 04:AC92

Magna Centipede uses a long call after the gauge completion gate.

```asm
; Source    M   X   Instruction       Interpretation
04:AC92   8   8   JSL $008457       ; Call the common wrapper with byte registers once the caller gate has admitted this path.
04:AC96   8   8   RTS               ; The wrapper returns here. This routine still owes its own caller an RTS.
```

### 04:B86D

Agile initializer uses a tail jump.

```asm
; Source    M   X   Instruction       Interpretation
04:B86D   8   8   JML $008457       ; JML adds no return address. The wrapper RTL uses the existing long-call frame.
```

### 29:9B4D

Serges initializer also exits through the common wrapper.

```asm
; Source    M   X   Instruction       Interpretation
29:9B4D   8   8   JML $008457       ; Tail-jump with byte widths. The request helper restores the status flags saved at entry.
```

### 29:A312

Violen joins the same service after the stage comparison.

```asm
; Source    M   X   Instruction       Interpretation
29:A312   8   8   JML $008457       ; The existing long-call frame is used by the eventual RTL.
```

## Sources

- `docs/bosses/review/wheel-gator/Timing.md`
- `docs/bosses/review/flame-stag/Contact.md`
- `docs/levels/native-level-animation.md`
- `MegaEDXCore/Research/mmx2-magna-centipede.json`
- `docs/bosses/X2.md`
- `EnemyExtractor/Cpu65816.cs`

## Open questions

- Only CPU instruction flow and flags were reviewed. No descriptor contents, transfer payloads, audio material, downstream processor code or specific requests were examined for content. The queue producer at $00:8507 and the independent direct callers of $00:8465 are outside this slice.
- The selector and hardware port accesses rely on inherited DBR. The $06 bank used in local layout research is a conditional interpretation here because this wrapper does not set DBR. Low WRAM and port decoding require an appropriate bank. Arithmetic assumes native binary mode.
- The loops provide no timeout, length cap for the dependent list or fallback if an acknowledgement never arrives. Actual acknowledgements, completion timing and host-side behavior have not been tested.
