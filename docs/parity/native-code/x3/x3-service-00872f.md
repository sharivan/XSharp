# X3 — X3 VRAM request queue and bank boundary handling

The USA revision's $00:872F is a graphics transfer producer. It saves the caller's direct page, uses page zero and calls $00:873B with Y already a byte offset into the bank-$06 directory. Each even length starts a seven-byte descriptor. An odd low bit stops the list. The producer marks eight-byte commands at $0500+X with $80 and advances the byte cursor at $A4. A source ending exactly at $10000 stays in one command. Only carry with a nonzero 16-bit remainder requests another command at the next bank's $8000. Static inspection of all 85 even directory offsets from $00 through $A8 found one exact-end descriptor at $06:9A86, reached via Y=$56, and no strict crossing. The split behavior follows from instructions, not a captured execution.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Direct page $0000 during $00:873B | +$00 | 2 | First byte count. Initially the descriptor length, replaced with the first chunk length on a crossing. | `00:879E`, `00:87C2`, `00:8752` |
| Direct page $0000 during $00:873B | +$02 | 2 | Continuation byte count, valid only on the carry-set path. | `00:87BB`, `00:8776` |
| Direct page $0000 during $00:873B | +$10 | 2 | List offset within DBR. The producer reads unsigned words at byte offsets indexed by Y. | `00:8740`, `00:8748`, `00:87A2`, `00:87A8`, `00:87AE` |
| Direct page $0000 during $00:873B | +$14 | 2 | First destination in VRAM words. | `00:87A4`, `00:8757`, `00:87C5` |
| Direct page $0000 during $00:873B | +$18 | 2 | Unsigned source byte offset within its bank. | `00:87AA`, `00:87B3`, `00:875C` |
| Direct page $0000 during $00:873B | +$1A | 2 | Scratch word. Low byte is the source bank. High byte is a read-ahead byte and is not emitted. | `00:87B0`, `00:8763`, `00:8788` |
| Direct page $0000 during $00:873B | +$1C | 2 | Continuation destination in VRAM words, used only on the split path. | `00:87C7`, `00:877B` |
| Direct page $0000 during $00:873B | +$A4 | 1 | Next output byte offset. An aligned cursor addresses 32 possible eight-byte slots. The worker tests only the final increment for wrap. | `00:8744`, `00:8794`, `00:879B` |
| Directory at $06:97AD | +Y | 2 | Little-endian list offset in the current data bank. The 85 observed even offsets end at $A8 immediately before the first list. This is a layout observation, not a local bounds check. | `00:873D`, `00:8740` |
| Transfer list addressed by ($10),Y | +$00 | 2 | Even transfer byte length. An odd low byte ends the list and needs no remaining fields. | `00:8748`, `00:874A`, `00:874D` |
| Transfer list addressed by ($10),Y | +$02 | 2 | Unsigned destination word address. | `00:87A2`, `00:87A4` |
| Transfer list addressed by ($10),Y | +$04 | 3 | Source low word then bank byte. The next descriptor is seven bytes from this record start. | `00:87A8`, `00:87AE`, `00:87B2` |
| Output command at $0500+X | +$00 | 1 | Producer writes $80 after filling every other field. The downstream consumer is outside this review. | `00:876A`, `00:8790` |
| Output command at $0500+X | +$01 | 2 | Destination word address for this command. | `00:8759`, `00:877D` |
| Output command at $0500+X | +$03 | 2 | Byte count for this command, not a word count. | `00:8754`, `00:8778` |
| Output command at $0500+X | +$05 | 2 | Source offset. A continuation always starts at $8000. | `00:875E`, `00:8783` |
| Output command at $0500+X | +$07 | 1 | Source bank. The continuation uses the preceding bank byte plus one modulo 256. | `00:8765`, `00:878B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:A6FC` | `2F 87 00` | encoded | `00:872F` | `01:A6FB` | Initial Frost Shield upload. |
| `01:A70C` | `2F 87 00` | encoded | `00:872F` | `01:A70B` | Later Frost Shield upload. |
| `01:86A8` | `2F 87 00` | encoded | `00:872F` | `01:86A7` | Initial body barrier upload. |
| `01:8752` | `2F 87 00` | encoded | `00:872F` | `01:8751` | Changed barrier entry. |
| `00:8737` | `3B 87` | `00` | `00:873B` | `00:8736` | Bank-$00 worker reached after saving D. |
| `00:8750` | `9E 87` | `00` | `00:879E` | `00:874F` | Decode one descriptor and return the split decision in carry. |
| `06:97D3` | `EF 98` | `06` | `06:98EF` | `00:873D` | Y=$26. Initial barrier request with two commands. |
| `06:9803` | `7F 9A` | `06` | `06:9A7F` | `00:873D` | Y=$56. Directory example whose second record ends at the bank boundary. No caller for this index is asserted here. |
| `06:980F` | `F7 9A` | `06` | `06:9AF7` | `00:873D` | Y=$62. Final nonresident Frost Shield request. |
| `06:9811` | `EF 9A` | `06` | `06:9AEF` | `00:873D` | Y=$64. Middle nonresident Frost Shield request. |
| `06:9813` | `E7 9A` | `06` | `06:9AE7` | `00:873D` | Y=$66. First nonresident Frost Shield request. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8036

Startup establishes the data bank used by the directory.

```asm
; Source    M   X   Instruction       Interpretation
00:8036  16  16   SEP #$30          ; The preceding startup copy runs with 16-bit A and indexes. Switch both to byte width.
00:8038   8   8   LDA #$06          ; Load bank $06 as one byte.
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Install it in DBR. The request service itself does not reload DBR.
```

### 01:A6F9

First nonresident Frost Shield request.

```asm
; Source    M   X   Instruction       Interpretation
01:A6F9   8   8   LDY #$66          ; The byte offset $66 selects the list at $06:9AE7.
01:A6FB   8   8   JSL $00872F       ; Use the long-call wrapper while the actor direct page is active.
01:A6FF   8   8   JMP $A9CB         ; Continue through the weapon service after the wrapper restores the actor page.
```

### 01:A702

Remaining Frost Shield requests.

```asm
; Source    M   X   Instruction       Interpretation
01:A702   8   8   LDA $38           ; Use the signed per-actor upload index.
01:A704   8   8   BMI $01:A715      ; Negative skips all remaining requests.
01:A706   8   8   ASL A
01:A707   8   8   CLC
01:A708   8   8   ADC #$62          ; The doubled index plus $62 yields offsets $64 then $62 for indexes 1 and 0.
01:A70A   8   8   TAY
01:A70B   8   8   JSL $00872F       ; Queue the current list with an 8-bit Y.
01:A70F   8   8   DEC $38           ; Decrement the actor byte after the call without testing the returned carry.
01:A711   8   8   BPL $01:A715      ; If another index remains, keep the normal countdown.
01:A713   8   8   STZ $30           ; Clear the contact gate when the index becomes negative.
```

### 01:86A5

Initial body barrier request.

```asm
; Source    M   X   Instruction       Interpretation
01:86A5   8   8   LDY #$26          ; Use directory byte offset $26.
01:86A7   8   8   JSL $00872F       ; The selected list contains two regular transfers.
```

### 01:873C

Body barrier requests only on a changed marked entry.

```asm
; Source    M   X   Instruction       Interpretation
01:873C  16   8   SEP #$20          ; The preceding animation call returns to M16/X8. Explicitly narrow A.
01:873E   8   8   BIT $17
01:8740   8   8   BPL $01:8755      ; Bit 7 clear in +$17 skips the check.
01:8742   8   8   LDA $0F
01:8744   8   8   CMP $10
01:8746   8   8   STA $10           ; Save +$0F to +$10 without altering the comparison result.
01:8748   8   8   BEQ $01:8755      ; If the byte repeats, return without queuing.
01:874A   8   8   AND #$0F          ; Retain only the low nibble.
01:874C   8   8   CLC
01:874D   8   8   ADC #$13
01:874F   8   8   ASL A             ; Double the value after adding $13, giving an even directory offset between $26 and $44.
01:8750   8   8   TAY
01:8751   8   8   JSL $00872F       ; Call the same page-saving wrapper as the first request.
01:8755   8   8   RTS
```

### 00:872F

Long-call entry for callers using nonzero direct page.

```asm
; Source    M   X   Instruction       Interpretation
00:872F   8   8   REP #$20          ; Make A 16-bit. The observed callers already have 8-bit indexes, required by the immediate LDY in the worker.
00:8731  16   8   PHD               ; Save the actor direct page.
00:8732  16   8   LDA #$0000
00:8735  16   8   TCD               ; Make the worker scratch and cursor addresses page-zero relative.
00:8736  16   8   JSR $873B         ; Call the short worker in program bank $00. It exits M8/X8 on either termination route.
```

### 00:8739

Restore caller direct page.

```asm
; Source    M   X   Instruction       Interpretation
00:8739   8   8   PLD               ; Restore D after the worker has selected byte mode. PLD affects N and Z, not carry.
00:873A   8   8   RTL               ; Return without restoring the original M/X bits.
```

### 00:873B

Resolve the directory word and load the output cursor.

```asm
; Source    M   X   Instruction       Interpretation
00:873B  16   8   REP #$20          ; The wrapper has selected M16. The short entry also forces M16 for direct callers.
00:873D  16   8   LDA $97AD,Y       ; Absolute indexed load through DBR. Y is a byte offset, so the worker neither doubles nor checks it.
00:8740  16   8   STA $10           ; Keep only the 16-bit list address. Indirect indexed reads still use DBR.
00:8742  16   8   LDY #$00          ; Reset the eight-bit source cursor relative to the list.
00:8744  16   8   LDX $A4           ; Load the next output byte offset from page zero.
```

### 00:8746

Read a candidate byte length and test the sentinel.

```asm
; Source    M   X   Instruction       Interpretation
00:8746  16   8   REP #$21          ; First entry has M16. Loop-back has M8. REP selects M16 and clears carry for either path.
00:8748  16   8   LDA ($10),Y       ; Fetch a little-endian word at the current list offset.
00:874A  16   8   BIT #$0001        ; Only the low bit matters. A byte $FF can end the list regardless of the following byte.
00:874D  16   8   BNE $00:8799      ; An odd length exits without emitting a command. Zero is even and is not rejected here.
00:874F  16   8   JSR $879E         ; Decode the record and advance Y by seven with carry clear on entry. Carry on return means a split is required.
```

### 00:8752

Write the first or sole command.

```asm
; Source    M   X   Instruction       Interpretation
00:8752  16   8   LDA $00
00:8754  16   8   STA $0503,X       ; Write the first byte count, shortened only on a strict bank crossing.
00:8757  16   8   LDA $14
00:8759  16   8   STA $0501,X       ; Set the destination word address.
00:875C  16   8   LDA $18
00:875E  16   8   STA $0505,X       ; Write the 16-bit source offset.
00:8761  16   8   SEP #$20
00:8763   8   8   LDA $1A
00:8765   8   8   STA $0507,X       ; Write just the source bank byte.
00:8768   8   8   LDA #$80
00:876A   8   8   STA $0500,X       ; Set the command marker to $80 after the payload fields.
00:876D   8   8   BCC $00:8793      ; Stores, loads and SEP preserved the decoder carry. Clear skips the continuation slot.
```

### 00:876F

Emit a second command only for a strict crossing.

```asm
; Source    M   X   Instruction       Interpretation
00:876F   8   8   CLC               ; Clear the decoder carry before advancing by exactly eight bytes.
00:8770   8   8   TXA
00:8771   8   8   ADC #$08
00:8773   8   8   TAX               ; Use the resulting eight-bit cursor. No wrap check occurs between the two writes.
00:8774   8   8   REP #$21          ; Select word A and discard any carry from that first increment.
00:8776  16   8   LDA $02
00:8778  16   8   STA $0503,X       ; Write the source overflow remainder as the second byte count.
00:877B  16   8   LDA $1C
00:877D  16   8   STA $0501,X       ; The second destination advances by the word length of the first chunk for aligned data.
00:8780  16   8   LDA #$8000
00:8783  16   8   STA $0505,X       ; Resume at $8000 in the next LoROM bank.
00:8786  16   8   SEP #$20
00:8788   8   8   LDA $1A
00:878A   8   8   INC A             ; Increment the bank as a byte. INC leaves carry unchanged.
00:878B   8   8   STA $0507,X       ; Write the incremented source bank.
00:878E   8   8   LDA #$80
00:8790   8   8   STA $0500,X       ; Mark the continuation slot $80.
```

### 00:8793

Advance past the last emitted slot.

```asm
; Source    M   X   Instruction       Interpretation
00:8793   8   8   TXA
00:8794   8   8   ADC #$08          ; Carry is clear on either incoming path. Add eight to the byte cursor.
00:8796   8   8   TAX               ; Keep the low byte in X even when it wraps.
00:8797   8   8   BCC $00:8746      ; No carry continues with the next descriptor. A final cursor wrap falls through to finish without reading more descriptors.
```

### 00:8799

Commit the cursor and return.

```asm
; Source    M   X   Instruction       Interpretation
00:8799  16   8   SEP #$30          ; An odd length branches here with M16 and carry clear. Cursor wrap arrives with M8 and carry set. Both leave M8/X8.
00:879B   8   8   STX $A4           ; Store X to $A4. No separate success flag or record count is written.
00:879D   8   8   RTS               ; Carry distinguishes these two control-flow exits. The sampled callers do not branch on it.
```

### 00:879E

Read the remaining six descriptor bytes and test the source end.

```asm
; Source    M   X   Instruction       Interpretation
00:879E  16   8   STA $00           ; Preserve the even byte length loaded by the caller.
00:87A0  16   8   INY
00:87A1  16   8   INY
00:87A2  16   8   LDA ($10),Y       ; Read destination at offset +2.
00:87A4  16   8   STA $14           ; Save the destination in word-address units.
00:87A6  16   8   INY
00:87A7  16   8   INY
00:87A8  16   8   LDA ($10),Y       ; Read the source low word at offset +4.
00:87AA  16   8   STA $18           ; Save the original source offset.
00:87AC  16   8   INY
00:87AD  16   8   INY
00:87AE  16   8   LDA ($10),Y       ; Fetch a word at offset +6. Its high byte overlaps the following length or sentinel.
00:87B0  16   8   STA $1A           ; Save both bytes, but the producer later loads only the low bank byte.
00:87B2  16   8   INY               ; Advance once here. The net descriptor stride is seven, not eight.
00:87B3  16   8   LDA $18
00:87B5  16   8   ADC $00           ; Add the byte length to the unsigned source offset using the carry cleared at $8746.
00:87B7  16   8   BCC $00:87CB      ; No carry means the end lies below $10000.
00:87B9  16   8   BEQ $00:87CB      ; Carry with a zero low word ends exactly at $10000, so no continuation is needed.
```

### 00:87BB

Calculate the split lengths and second destination.

```asm
; Source    M   X   Instruction       Interpretation
00:87BB  16   8   STA $02           ; Save the positive low-word remainder as the continuation byte count.
00:87BD  16   8   EOR #$FFFF        ; Complement the remainder while retaining carry from the overflowing addition.
00:87C0  16   8   ADC $00           ; The carried one completes two-complement subtraction from the original count.
00:87C2  16   8   STA $00           ; First count equals $10000 minus the original source offset.
00:87C4  16   8   LSR A             ; Divide by two and retain the discarded bit as carry.
00:87C5  16   8   ADC $14           ; Add to the destination with that carry. An odd first count would round up to whole words.
00:87C7  16   8   STA $1C           ; Save the resulting 16-bit destination for the continuation.
00:87C9  16   8   SEC               ; Return carry set to emit two commands.
00:87CA  16   8   RTS
```

### 00:87CB

No continuation.

```asm
; Source    M   X   Instruction       Interpretation
00:87CB  16   8   CLC               ; Return carry clear for both an in-bank end and an exact boundary.
00:87CC  16   8   RTS
```

## Sources

- `docs/parity/x3-triad-thunder/README.md`
- `docs/parity/x3-frost-shield/README.md`
- `docs/parity/x3-frost-shield/native/ordinary.asm`
- `XSharp/Engine/Players/X3FrostShieldControl.cs`
- `EnemyExtractor/PlayerWeaponExtractor.TornadoFang.cs`

## Open questions

- The service inherits DBR. Startup establishes $06 and the sampled pointers resolve there, but every intervening bank switch has not been traced. The worker has no local directory limit or Y-wrap guard.
- No strict crossing was found in the 85 inspected entries. A split starting at X=$F8 would wrap its second write to offset zero before the final carry test. Whether a caller can reach this condition is unverified. No queue drain, DMA completion or visible timing was measured.
- X3FrostShieldControl exposes graphics request IDs and timing. PlayerWeaponExtractor.TornadoFang reads descriptors offline, rejects zero and caps a list at 32 rows. Those exporter checks are not performed by this CPU producer. This review does not establish full queue simulation in the host.
