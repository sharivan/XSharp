# X2 — Pose upload requests and the eight-byte VRAM queue

Static X2 review, SHA-1 637079014421563283CDED6AEAA0604597B2E33C. $08:C9B8 consumes the pending bit on actor +$17, resolves a bank-$05 list through +$31 and expands six-byte descriptors to eight-byte queue entries. A clean pose or a zero first length publishes no entries. An active list adds a per-resource source offset and a per-actor destination page, then publishes the new queue end only at the last record. The service builds transfer requests without advancing the animation script. The queue reader at ROM $08:8239..827E executes at $7E:2239..227E in the copied interrupt routine. The producer itself is outside that relocated span. An accepted request leaves DBR=$06 using the second byte pushed by PEA, independent of its value on entry.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$0B | 1 | Capsule part index. The four illustrated cases use a stride of two both for the upload table pointers and the assembly/resource pairs. | `01:CD8B`, `01:CDA6` |
| Actor direct page | +$10 | 1 | Graphics resource number. The CPU masks it to a byte before doubling for the $7F:8000 word table. | `01:CDAB`, `08:C9C9`, `08:C9CB` |
| Actor direct page | +$17 | 1 | Pending upload flag in bit 7 and local pose index in the low seven bits. A caller may request the same pose again by setting only bit 7. | `07:B875`, `08:C9BB`, `08:C9C1`, `08:C9D7` |
| Actor direct page | +$18 | 1 | Unsigned destination adjustment in units of 16 VRAM words. This service obtains it as the high byte of the word read at +$17. | `08:CA23`, `08:CA25`, `08:CA2C` |
| Actor direct page | +$31 | 2 | Address within bank $05 of a table of little-endian offsets relative to its own start. The active request replaces the table bank via PLB before dereferencing the word. | `01:CD95`, `08:C9DF`, `08:C9E1` |
| Absolute low RAM mirror | +$0000 | 2 | Transient resource source base fetched from the long WRAM table. Added to the descriptor source offset modulo 65536. | `08:C9D4`, `08:CA1D` |
| Absolute low RAM mirror | +$0002 | 2 | Transient destination adjustment, 16 * actor[+$18] VRAM words. | `08:CA2C`, `08:CA35`, `08:CA4B` |
| Absolute low RAM mirror | +$00A4 | 1 | Next free byte offset in the $0500 queue. Read as an unsigned byte, updated only after the final entry. The relocated interrupt reader compares its byte offset to this end cursor. | `08:C9E4`, `08:C9E7`, `08:CA56` |
| Absolute low RAM mirror | +$1F38 | 1 | Cumulative floor(length / 2) per emitted descriptor, modulo 256. For even lengths this counts 32-byte units. | `08:C9FE`, `08:CA01` |
| Bank $05 descriptor at X, six-byte stride | +$00 | 1 | Length in 16-byte units. Only a zero first length bypasses the loop. A nonempty list ends on destination bit 15. | `08:C9ED`, `08:C9F9`, `08:CA0A` |
| Bank $05 descriptor at X, six-byte stride | +$01 | 2 | Source offset in bytes relative to the resource base, little-endian. | `08:CA19`, `08:CA1D` |
| Bank $05 descriptor at X, six-byte stride | +$03 | 1 | Source bank copied verbatim to the output record. | `08:CA04`, `08:CA07` |
| Bank $05 descriptor at X, six-byte stride | +$04 | 2 | Low 15 bits give the base VRAM word address. Bit 15 terminates the list after this entry. | `08:CA2F`, `08:CA32`, `08:CA47` |
| Queue at $0500 + Y, eight-byte stride | +$00 | 1 | Value $80 for the VRAM increment control register $2115. The reader at $7E:2249 loads this first. | `08:C9F6` |
| Queue at $0500 + Y, eight-byte stride | +$01 | 2 | Adjusted VRAM word address forwarded to $2116..2117. Both continuation and final paths write this field. | `08:CA38`, `08:CA4E` |
| Queue at $0500 + Y, eight-byte stride | +$03 | 2 | Transfer byte count, forwarded to channel zero $4305..4306. | `08:CA16` |
| Queue at $0500 + Y, eight-byte stride | +$05 | 2 | Source address low word, forwarded to $4302..4303. | `08:CA20` |
| Queue at $0500 + Y, eight-byte stride | +$07 | 1 | Source bank forwarded to $4304 before the $420B transfer trigger. | `08:CA07` |
| WRAM $7F:8000 + 2 * resource | +$00 | 2 | Unsigned resource base word at byte offset 2 * resource. Byte-sized indices address offsets $0000..$01FE. This service reads the existing mapping without constructing it. | `08:C9CF`, `08:C9D0` |
| Bank $05 table at actor +$31, indexed by pose | +$00 | 2 | Relative entry at byte offset 2 * pose. For capsule part zero, pose 0 reads $0054 at $05:A20A and reaches the empty marker $05:A25E. Pose 20 decimal reads $0048 at $05:A232 and reaches the two records at $05:A252 and $05:A258. Their byte lengths are $0100 and $00E0. With zero page adjustment the destinations are $6400 and $6500. | `08:C9DD`, `08:C9DF`, `08:C9E1`, `08:C9F0`, `08:CA32` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:B878` | `B8 C9 08` | encoded | `08:C9B8` | `07:B877` | Crystal Snail requests its current pose again after setting the pending bit. |
| `01:CDAE` | `B8 C9 08` | encoded | `08:C9B8` | `01:CDAD` | Capsule marker uses the same producer after the resource selection gate. |
| `08:C9D1` | `00 80 7F` | encoded | `7F:8000` | `08:C9D0` | Long indexed base operand for source address words, two bytes per resource. |
| `01:CD93` | `CF D7` | `06` | `06:D7CF` | `01:CD92` | Absolute indexed operand in the standard caller data bank, equivalent to the $86:D7CF LoROM mirror. Four observed two-byte part entries. |
| `06:D7CF` | `0A A2` | `05` | `05:A20A` | `01:CD92` | Part zero word read from the bank-$06 directory. Saved at actor +$31 and resolved in bank $05 by $08:C9DF. |
| `06:D7D1` | `5F A2` | `05` | `05:A25F` | `01:CD92` | Part one upload table. The bank comes from the producer PLB, not the directory. |
| `06:D7D3` | `B4 A2` | `05` | `05:A2B4` | `01:CD92` | Part two upload table selected with X = 4. |
| `06:D7D5` | `09 A3` | `05` | `05:A309` | `01:CD92` | Part three upload table selected with X = 6. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:B873

Crystal Snail explicitly requests another upload of the current pose.

```asm
; Source    M   X   Instruction       Interpretation
07:B873   8   8   LDA #$80          ; The caller has returned from the status-preserving movement helper $00:DA02 in byte mode.
07:B875   8   8   TSB $17           ; Set bit 7 without replacing the low seven pose bits.
07:B877   8   8   JSL $08C9B8       ; Process the request. This call does not itself select a new script entry.
```

### 01:CD8B

Part-specific upload directory used by capsule actor $4E.

```asm
; Source    M   X   Instruction       Interpretation
01:CD8B  16   8   LDA $0B           ; Initialization at $01:CD7C widened only A. The low byte is the capsule part.
01:CD8D  16   8   AND #$00FF
01:CD90  16   8   ASL A             ; Double the part index for two-byte entries.
01:CD91  16   8   TAX               ; X remains eight bits. The four part indices produce offsets 0, 2, 4 and 6.
01:CD92  16   8   LDA $D7CF,X       ; Read a word in the caller data bank, $06 or its $86 ROM mirror.
01:CD95  16   8   STA $31           ; Save the bankless base at actor +$31. Its entries will be read in bank $05.
01:CD97  16   8   RTL
```

### 01:CDA4

Active capsule path when its animation flag requests a part-specific resource.

```asm
; Source    M   X   Instruction       Interpretation
01:CDA4   8   8   LDA $0B
01:CDA6   8   8   ASL A             ; The low byte of twice the part selects the paired data row.
01:CDA7   8   8   TAX
01:CDA8   8   8   LDA $D7D8,X       ; Read the second byte of the part row from $06:D7D7 + 2*part.
01:CDAB   8   8   STA $10           ; Replace the graphics resource identifier.
01:CDAD   8   8   JSL $08C9B8       ; The earlier branch at $01:CDA2 can also reach this call with the old resource.
```

### 08:C9B6

Clean-pose exit shared with the preceding code.

```asm
; Source    M   X   Instruction       Interpretation
08:C9B6   8   8   PLP               ; Restore P directly. No bank byte was pushed on the clean path.
```

### 08:C9B7

Return to a caller that entered with byte registers.

```asm
; Source    M   X   Instruction       Interpretation
08:C9B7   8   8   RTL               ; RTL leaves the original DBR in place.
```

### 08:C9B8

Consume the request and select the first descriptor.

```asm
; Source    M   X   Instruction       Interpretation
08:C9B8   8   8   PHP               ; Save the caller status.
08:C9B9   8   8   SEP #$30          ; Force byte accumulator and index registers before testing the pending bit.
08:C9BB   8   8   LDA $17
08:C9BD   8   8   BPL $08:C9B6      ; Bit 7 clear returns through $08:C9B6, without touching the queue.
08:C9BF   8   8   AND #$7F
08:C9C1   8   8   STA $17           ; Acknowledge the request before looking up the list, including for empty lists.
08:C9C3   8   8   PEA $0605         ; Push $06 then $05. The first PLB takes $05 and the final PLB takes $06.
08:C9C6   8   8   PLB
08:C9C7   8   8   REP #$30          ; Widen A, X and Y for word addresses. The actor direct page remains unchanged.
08:C9C9  16  16   LDA $10
08:C9CB  16  16   AND #$00FF        ; Isolate the graphics resource byte.
08:C9CE  16  16   ASL A
08:C9CF  16  16   TAX
08:C9D0  16  16   LDA $7F8000,X     ; Read a source-base word at $7F:8000 + 2*resource via long addressing.
08:C9D4  16  16   STA $0000         ; Absolute low RAM $0000 receives the base. This is distinct from actor-relative direct-page access.
08:C9D7  16  16   LDA $17
08:C9D9  16  16   AND #$00FF        ; Use only the acknowledged pose byte.
08:C9DC  16  16   ASL A
08:C9DD  16  16   TAY               ; Y = twice the pose, an even byte offset from 0 to $FE.
08:C9DE  16  16   CLC
08:C9DF  16  16   LDA ($31),Y       ; Read a relative word through the actor pointer in DBR=$05.
08:C9E1  16  16   ADC $31           ; Add the table base to the relative word, retaining the low 16 bits as X.
08:C9E3  16  16   TAX
08:C9E4  16  16   LDA $00A4         ; Load the queue end cursor.
08:C9E7  16  16   AND #$00FF
08:C9EA  16  16   TAY               ; Y is now the zero-extended byte offset into the queue.
08:C9EB  16  16   SEP #$20          ; Return to byte A while retaining wide X and Y.
08:C9ED   8  16   LDA $0000,X       ; Inspect the first descriptor length only.
08:C9F0   8  16   BEQ $08:CA59      ; Zero selects the bank and status epilogue. No cursor or accounting update follows.
```

### 08:C9F2

Expand a descriptor into one request for DMA channel zero.

```asm
; Source    M   X   Instruction       Interpretation
08:C9F2   8  16   SEP #$20          ; The first iteration arrives in byte A. Subsequent iterations jump here in word A and narrow immediately.
08:C9F4   8  16   LDA #$80
08:C9F6   8  16   STA $0500,Y       ; Queue +0 receives $80, the value consumed by the $2115 write.
08:C9F9   8  16   LDA $0000,X
08:C9FC   8  16   LSR A             ; Shift the 16-byte length count right once.
08:C9FD   8  16   CLC
08:C9FE   8  16   ADC $1F38
08:CA01   8  16   STA $1F38         ; Accumulate floor(length / 2) in the byte at $1F38, wrapping on overflow.
08:CA04   8  16   LDA $0003,X       ; Read the explicit source bank from descriptor +3.
08:CA07   8  16   STA $0507,Y       ; Write that bank to queue +7 independently of source-word addition.
08:CA0A   8  16   LDA $0000,X
08:CA0D   8  16   REP #$21          ; Widen A and clear carry before scaling the unsigned length.
08:CA0F  16  16   AND #$00FF
08:CA12  16  16   ASL A
08:CA13  16  16   ASL A
08:CA14  16  16   ASL A
08:CA15  16  16   ASL A
08:CA16  16  16   STA $0503,Y       ; Four shifts convert the count to bytes at queue +3.
08:CA19  16  16   LDA $0001,X       ; Read the 16-bit relative source offset.
08:CA1C  16  16   CLC
08:CA1D  16  16   ADC $0000
08:CA20  16  16   STA $0505,Y       ; Queue +5 receives the low word of the resource base plus that offset. Carry cannot increment the separately stored bank.
08:CA23  16  16   LDA $17           ; This word spans the pose byte and actor +$18.
08:CA25  16  16   AND #$FF00        ; Isolate the high byte before four right shifts.
08:CA28  16  16   LSR A
08:CA29  16  16   LSR A
08:CA2A  16  16   LSR A
08:CA2B  16  16   LSR A
08:CA2C  16  16   STA $0002         ; Store 16 * actor[+$18] as a VRAM word adjustment at absolute $0002.
08:CA2F  16  16   LDA $0004,X       ; Read the descriptor destination and last-entry bit as one word.
08:CA32  16  16   BMI $08:CA47      ; Bit 15 marks the final descriptor and selects the publish path.
```

### 08:CA34

Nonfinal destination and continuation.

```asm
; Source    M   X   Instruction       Interpretation
08:CA34  16  16   CLC
08:CA35  16  16   ADC $0002         ; Add the word adjustment to the untagged destination.
08:CA38  16  16   STA $0501,Y       ; Queue +1 receives the resulting VRAM word address.
08:CA3B  16  16   TYA
08:CA3C  16  16   ADC #$0008        ; Add eight to the queue byte offset, inheriting ADC carry.
08:CA3F  16  16   TAY
08:CA40  16  16   TXA
08:CA41  16  16   ADC #$0006        ; Advance six bytes in the descriptor list with the carry left by the Y increment.
08:CA44  16  16   TAX
08:CA45  16  16   BRA $08:C9F2      ; Continue at record expansion, bypassing the initial zero-length test.
```

### 08:CA47

Strip the final marker and publish the queue end.

```asm
; Source    M   X   Instruction       Interpretation
08:CA47  16  16   AND #$7FFF        ; Remove bit 15 before adding the destination adjustment.
08:CA4A  16  16   CLC
08:CA4B  16  16   ADC $0002
08:CA4E  16  16   STA $0501,Y       ; Store the last adjusted word address.
08:CA51  16  16   SEP #$20          ; Narrow the accumulator. Index registers remain wide.
08:CA53   8  16   TYA
08:CA54   8  16   ADC #$08          ; Add one queue stride to the low byte of the current Y cursor.
08:CA56   8  16   STA $00A4         ; Commit the new byte cursor only after the final descriptor has been expanded.
```

### 08:CA59

Leave the bank-$05 request path.

```asm
; Source    M   X   Instruction       Interpretation
08:CA59   8  16   PLB               ; Pop the $06 saved by PEA for both empty and nonempty lists.
08:CA5A   8  16   PLP               ; Restore original processor flags and register widths.
```

### 08:CA5B

Return to the illustrated byte-mode callers.

```asm
; Source    M   X   Instruction       Interpretation
08:CA5B   8   8   RTL               ; The pending request bit is now clear.
```

## Sources

- `EnemyExtractor/X2DynamicSpriteTiles.cs`
- `EnemyExtractor/README.md`
- `docs/parity/x2-capsule-overlay-source.json`
- `docs/parity/x2-capsule-world.md`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-crystal-snail.md`
- `docs/parity/native-code/x2/x2-capsule.md`

## Open questions

- No emulator, graphics extraction or hardware timing test. The consumer is identified for field interpretation only. Its channel setup and drain loop belong to the relocated NMI review. Queue ownership, interrupt ordering and limits imposed by callers have not been proved here.
- EnemyExtractor/X2DynamicSpriteTiles.cs applies descriptors to a predecoded resource, retaining prior content on an empty list. It restricts source bank to $7F, rejects partial tiles and caps traversal at 128 records. This CPU producer has no equivalent validation in its loop. Its page adjustment, resource base and live queue cursor must be considered separately from a canonical forward-frame replay.
- The normal +8 queue stride and +6 source stride assume no arithmetic carry into the next ADC. The native loop does not clear carry between the adjusted nonfinal destination, Y increment and X increment. A valid 15-bit destination and an 8-bit page cannot overflow the 16-bit destination sum. The final cursor is stored as one byte. No guard against a full queue or an unterminated list was found in this producer.
- Pose indexing is limited to 0..127 by the request bit. This does not guarantee that every actor has 128 entries or that all computed offsets are valid LoROM addresses. The four capsule bindings are examples with part values 0..3. Other table bases, dynamic source placement, and the policy associated with $1F38 remain caller dependent.
