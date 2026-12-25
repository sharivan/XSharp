# X2 — Checkpoint marker admission, axis tests and retirement

X2 USA SHA-1 637079014421563283cded6aeaa0604597b2e33c. Type 2 marker $0B is dispatched through a 16-byte controller record. Its low six parameter bits name the checkpoint. Only the first visit requires that number to exceed $1FB4. Bit 6 selects the coordinate, and bit 7 selects which side of the marker qualifies. A successful comparison updates $1FB4 before any camera test. Failure preserves the slot only while the marker remains within the expanded camera rectangle. This is a sampled half-plane test and does not require a prior crossing or overlap. All 32 matching records in the 13 checked stage streams use a strict X test. Their checkpoint counts are 13 for point one, 13 for two, five for three and one for four. They select 29 distinct stage/point combinations and 29 distinct physical record starts. No $0B marker was found in stage $0C.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Seven-byte source event in bank $29 | +$00 | 1 | Type in bits 0..3, doubled to address the allocator table. All 32 checked checkpoint markers have the complete first byte $02. | `00:DD4A`, `00:DD4C`, `00:DD4F`, `00:DA72` |
| Seven-byte source event in bank $29 | +$01 | 2 | Little-endian integer Y copied to controller +$08. The camera scanner separately caches it at row offset one. | `00:DD21`, `00:DD66`, `00:DD69`, `00:DD6C`, `00:DD6F` |
| Seven-byte source event in bank $29 | +$03 | 1 | Event identifier $0B. In a type two slot the ID is doubled to access $F838 + $16. | `00:DD72`, `00:DD75`, `00:D06A`, `00:D06C` |
| Seven-byte source event in bank $29 | +$04 | 1 | Unmodified parameter. Bits 0..5 identify the point. $40 selects Y. $80 accepts equality and the lesser side on the selected axis. | `00:DD78`, `00:DD7B`, `01:FC6C`, `01:FC7B`, `01:FC96` |
| Seven-byte source event in bank $29 | +$05 | 2 | Packed X. The low thirteen bits survive in the slot. The top three bits are excluded by the high-byte mask. | `00:DD7E`, `00:DD81`, `00:DD84`, `00:DD86`, `00:DD88` |
| Five-byte camera row in $7E | +$00 | 1 | A zero status admits a request. Allocation stores one and the linked release restores zero. Eligibility for a later scan is separate from immediate reallocation. | `00:DD34`, `00:DD36`, `00:DD39`, `00:DD60`, `00:DB58` |
| Five-byte camera row in $7E | +$03 | 2 | Bank-$29 offset of the original record. The scanner reaches this word by advancing from Y index one by two. | `00:DD15`, `00:DD3B`, `00:DD3C`, `00:DD3D`, `00:DD3F` |
| Controller at $1D18 + $10 * slot, slot 0..15 | +$00 | 1 | Activation byte checked together with +$01 for a free record. A fresh allocation writes one. Only sign-set values run in the restricted pass. | `00:DAD0`, `00:DD8B`, `00:D066`, `00:D068`, `00:D087`, `00:D089`, `00:DB5E` |
| Controller direct page | +$01 | 1 | Initialization latch. Incremented before admission and retained while waiting. It excludes a second target-versus-current test in the same slot lifetime. | `01:FC64`, `01:FC66`, `01:FC68`, `00:DB5E` |
| Controller direct page | +$02 | 1 | Axis cache, zero for X or $40 for Y. It is read with a byte index even during word-sized coordinate comparison. | `01:FC7D`, `01:FC81`, `01:FC83`, `00:DB60` |
| Controller direct page | +$05 | 2 | Integer X of the marker, independent of the fractional byte at +$04. Used both for activation and for the camera distance test. | `00:DD81`, `00:DD88`, `01:FC85`, `00:D816` |
| Controller direct page | +$08 | 2 | Integer marker Y used for the optional vertical mode and the second camera distance test. | `00:DD69`, `00:DD6F`, `01:FC8C`, `00:D825` |
| Controller direct page | +$0A | 1 | Event code for the local word table. The supplied directory has one veneer targeting $01:FC64, selected by $0B. | `00:DD75`, `00:D06A`, `00:D08B`, `00:D06E`, `00:D08F` |
| Controller direct page | +$0B | 1 | The target and direction are read again on eligible updates. $00..3F accepts player X greater than marker X. $40..7F uses Y greater than marker Y. $80..BF accepts player X at or before marker X. $C0..FF accepts player Y at or before marker Y. | `00:DD7B`, `01:FC6A`, `01:FC79`, `01:FC96`, `01:FC9C`, `01:FC9E` |
| Controller direct page | +$0C | 2 | Pointer to the status byte of the source row in $7E. Zero bypasses the external clear. The pointer itself survives the local word clears. | `00:DD92`, `00:DB4F`, `00:DB51`, `00:DB58` |
| Low work RAM | $1F2A | 1 | Zero selects the ordinary controller pass. Nonzero selects sign-enabled slots only. | `00:CF3C`, `00:CF3F`, `00:CF41`, `00:CF46` |
| Low work RAM | $09DD | 2 | Player integer X for an unsigned marker-first comparison. | `01:FC87` |
| Low work RAM | $09E0 | 2 | Player integer Y for the vertical variant. | `01:FC8E` |
| Low work RAM | $1E5D | 2 | Camera X origin. After subtracting and adding 64, retain unsigned differences below 384. | `00:D818`, `00:D81C`, `00:D81F` |
| Low work RAM | $1E60 | 2 | Camera Y origin. After subtracting and adding 64, retain unsigned differences below 352. | `00:D827`, `00:D82B`, `00:D82E` |
| Low work RAM | $1FAD | 1 | Stage byte used separately for the event stream and the checkpoint directory. Each lookup advances by two bytes per stage. | `00:DB9A`, `00:DB9D`, `00:E69C`, `00:E6A2` |
| Low work RAM | $1FB4 | 1 | Checkpoint index. The marker compares it only at admission and replaces it on a successful side test. The separate loading path reads it before resolving the selected record. | `01:FC6E`, `01:FCA0`, `00:E692`, `00:E695` |
| Checkpoint directory at $06:A4C5 | +2 * stage | 2 | Relative offset to the stage's selector list. For stage $08, the word $006C at $06:A4D5 locates the list at $06:A531. | `00:E6A4`, `00:E6A8` |
| Selector list for stage $08 at $06:A531 | +2 * point | 2 | Second offset relative to $06:A4C5. Words at $06:A533 and $06:A537 are $05AE and $05EC, resolving to $06:AA73 and $06:AAB1. The selector list and record offsets use the same base. | `00:E699`, `00:E6A8`, `00:E6AC`, `00:E6AF`, `00:9D7B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F8B2` | `64 FC 01` | encoded | `01:FC64` | `80:F8B1` | The sole long entry for event $0B in the 35-word X2 type two directory. |
| `80:F84E` | `B1 F8` | `00` | `00:F8B1` | `00:D06E` | Program bank $00 selects this near word using X=$16. The supplied $80 directory and veneer are LoROM mirrors of the bytes executed through bank zero. |
| `01:FC76` | `4B DB 00` | encoded | `00:DB4B` | `01:FC75` | Release for an equal or lower point at first dispatch. |
| `01:FCA4` | `4B DB 00` | encoded | `00:DB4B` | `01:FCA3` | Release after a successful checkpoint write. |
| `01:FCA8` | `13 D8 00` | encoded | `00:D813` | `01:FCA7` | Camera test only on the still-waiting side. |
| `01:FCAE` | `4B DB 00` | encoded | `00:DB4B` | `01:FCAD` | Release when the waiting marker exits the expanded camera rectangle. |
| `29:D3D1` | `F1 D3` | `29` | `29:D3F1` | `00:DBA1` | The first stage stream in bank $29 contains the first two checkpoint markers at $29:D422 and $29:D5D5. |
| `29:D3D7` | `05 DE` | `29` | `29:DE05` | `00:DBA1` | Stage $03 contains two distinct placements of point two at $29:E183 and $29:E1CF. |
| `29:D3E1` | `B0 F0` | `29` | `29:F0B0` | `00:DBA1` | Stage $08 contains five placements, including two different targets on one X coordinate. |
| `00:DD52` | `70 DA 00` | encoded | `00:DA70` | `00:DD51` | Select the free-record search through the source type nibble. |
| `00:DA79` | `CB DA` | `00` | `00:DACB` | `00:DA72` | Type two uses the third program-bank word in the allocation table. |
| `00:CF42` | `7F D0` | `00` | `00:D07F` | `00:CF41` | Restricted controller pass skips the fresh value $01. |
| `00:CF47` | `5E D0` | `00` | `00:D05E` | `00:CF46` | Ordinary pass can dispatch a fresh marker. |
| `00:9D79` | `90 E6` | `00` | `00:E690` | `00:9D78` | Resolve the stage and checkpoint selector during loading. The marker itself never calls this helper. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:F8B1

Use the table's LoROM mirror for the local-to-long call bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F8B1   8   8   JSL $01FC64       ; Slot $80:F84E contains $F8B1. The illustrated bank-$00 dispatch sees the same bytes at $00:F8B1. D is the selected controller base and M/X are eight-bit.
80:F8B5   8   8   RTS               ; After a direct RTL or a tail transfer to the release service, return to the local scheduler. Widths do not affect RTS.
```

### 01:FC64

Reject an equal or older checkpoint only during initialization.

```asm
; Source    M   X   Instruction       Interpretation
01:FC64   8   8   LDA $01           ; Read the controller's initialization byte.
01:FC66   8   8   BNE $01:FC7F      ; A nonzero value skips both the checkpoint admission and the axis latch.
01:FC68   8   8   INC $01           ; Mark the slot initialized before doing the comparison.
01:FC6A   8   8   LDA $0B           ; Load the original parameter, independent of the event ID at +$0A.
01:FC6C   8   8   AND #$3F          ; Limit the checkpoint number to the low six bits.
01:FC6E   8   8   CMP $1FB4         ; Unsigned comparison against the current checkpoint byte.
01:FC71   8   8   BEQ $01:FC75      ; Equality jumps to release even though CMP sets carry on equality.
01:FC73   8   8   BCS $01:FC79      ; With equality excluded, carry set means the proposed checkpoint is strictly larger.
01:FC75   8   8   JML $00DB4B       ; A lower or equal number releases the linked source row and clears the controller.
```

### 01:FC79

Cache the axis once, then evaluate the current integer X when horizontal.

```asm
; Source    M   X   Instruction       Interpretation
01:FC79   8   8   LDA $0B           ; Read the parameter again on first admission only.
01:FC7B   8   8   AND #$40          ; Retain bit 6 without shifting.
01:FC7D   8   8   STA $02           ; Store $00 for X or $40 for Y.
01:FC7F   8   8   REP #$20          ; Later visits enter here. Widen A only to compare integer coordinates.
01:FC81  16   8   LDX $02           ; Use a byte index load to read just the cached axis.
01:FC83  16   8   BNE $01:FC8C      ; Nonzero tests the vertical coordinate instead.
01:FC85  16   8   LDA $05           ; Read the integer part of marker X, omitting its subpixel byte.
01:FC87  16   8   CMP $09DD         ; Set carry when marker X is greater than or equal to player X as unsigned words.
01:FC8A  16   8   BRA $01:FC91      ; Share the side test without disturbing carry.
```

### 01:FC8C

Evaluate a vertical marker using the same comparison direction.

```asm
; Source    M   X   Instruction       Interpretation
01:FC8C  16   8   LDA $08           ; Read marker Y as an integer word.
01:FC8E  16   8   CMP $09E0         ; Set carry when marker Y is at or beyond the player's integer Y.
```

### 01:FC91

Apply the direction bit and commit before considering camera distance.

```asm
; Source    M   X   Instruction       Interpretation
01:FC91  16   8   SEP #$20          ; Return A to byte mode, preserving the coordinate carry.
01:FC93   8   8   LDA #$00          ; Load zero without changing carry.
01:FC95   8   8   ROR A             ; Rotate the comparison carry into bit 7 of the cleared accumulator.
01:FC96   8   8   EOR $0B           ; Compare that bit with parameter bit 7.
01:FC98   8   8   AND #$80          ; Ignore the axis and target bits in this decision.
01:FC9A   8   8   BNE $01:FCA7      ; Mismatch means wait or retire. Bit 7 clear accepts player > marker, bit 7 set accepts player <= marker.
01:FC9C   8   8   LDA $0B           ; Read the live parameter again. No second comparison against $1FB4 occurs here.
01:FC9E   8   8   AND #$3F          ; Drop both axis and direction bits.
01:FCA0   8   8   STA $1FB4         ; Publish the six-bit checkpoint value. This store does not itself load the respawn record.
01:FCA3   8   8   JML $00DB4B       ; Release the slot and source link immediately after writing.
```

### 01:FCA7

Cull only after the side comparison fails.

```asm
; Source    M   X   Instruction       Interpretation
01:FCA7   8   8   JSL $00D813       ; Test the marker against the wider camera rectangle on either axis.
01:FCAB   8   8   BCC $01:FCB1      ; Clear carry keeps the active slot and its source claim.
01:FCAD   8   8   JML $00DB4B       ; Set carry releases it without changing the checkpoint.
```

### 01:FCB1

Wait for another eligible controller visit.

```asm
; Source    M   X   Instruction       Interpretation
01:FCB1   8   8   RTL               ; Keep +$01 nonzero and retain the axis byte, bypassing the initial checkpoint comparison next time.
```

### 00:9D78

Show when a later stage-load path consumes the selected checkpoint.

```asm
; Source    M   X   Instruction       Interpretation
00:9D78   8  16   JSR $E690         ; The loader supplies X16 for the returned record offset.
00:9D7B   8  16   LDA $A4C5,X       ; Read the first byte at DB:$A4C5 plus that offset.
00:9D7E   8  16   STA $1F18         ; Store the first load selector. The next three bytes are read consecutively.
00:9D81   8  16   LDA $A4C6,X
00:9D84   8  16   STA $1F19         ; Store the second selector.
00:9D87   8  16   LDA $A4C7,X
00:9D8A   8  16   STA $1F1A         ; Store the third selector.
00:9D8D   8  16   LDA $A4C8,X
00:9D90   8  16   STA $1F1B         ; Store the fourth selector.
00:9D93   8  16   SEP #$10          ; Return to byte index registers.
```

### 00:CF3C

Choose the restricted or ordinary controller pass.

```asm
; Source    M   X   Instruction       Interpretation
00:CF3C   8   8   LDX $1F2A         ; Read the separate gate for this class of actors.
00:CF3F   8   8   BEQ $00:CF46      ; Zero selects the ordinary pass.
00:CF41   8   8   JSR $D07F         ; The restricted pass requires a negative activation byte, so a newly allocated $01 is skipped.
00:CF44   8   8   BRA $00:CF49      ; Continue to the next actor group.
```

### 00:CF46

Invoke ordinary controller updates.

```asm
; Source    M   X   Instruction       Interpretation
00:CF46   8   8   JSR $D05E         ; The ordinary pass admits all nonzero activation bytes.
```

### 00:D05E

Dispatch active controllers in ascending slot order.

```asm
; Source    M   X   Instruction       Interpretation
00:D05E   8   8   REP #$20
00:D060  16   8   LDA #$1D18        ; Start at $1D18.
00:D063  16   8   TCD               ; Transfer the current base to D before narrowing registers.
00:D064  16   8   SEP #$30          ; Select byte widths on every iteration, including after the release path returns with X16.
00:D066   8   8   LDA $00
00:D068   8   8   BEQ $00:D071      ; Inactive slots proceed to the stride calculation.
00:D06A   8   8   LDA $0A           ; Read event ID $0B from the current direct page.
00:D06C   8   8   ASL A             ; Form byte displacement $16 for the table of near words.
00:D06D   8   8   TAX
00:D06E   8   8   JSR ($F838,X)     ; The bank-zero word at $F84E transfers to $00:F8B1, mirrored at the supplied $80:F8B1.
00:D071   8   8   REP #$21          ; Widen A and clear carry. X width can differ across handlers and is normalized at $00:D064.
00:D073  16   8   TDC
00:D074  16   8   ADC #$0010        ; Advance the direct-page candidate by sixteen bytes.
00:D077  16   8   CMP #$1E18
00:D07A  16   8   BCC $00:D063      ; Visit all sixteen slots through $1E08.
00:D07C  16   8   SEP #$30          ; Leave the pass with both widths set to eight bits.
00:D07E   8   8   RTS
```

### 00:D07F

Distinguish the restricted dispatch test from the ordinary one.

```asm
; Source    M   X   Instruction       Interpretation
00:D07F   8   8   REP #$20
00:D081  16   8   LDA #$1D18        ; Use the same first slot as the ordinary pass.
00:D084  16   8   TCD               ; Install its base as D.
00:D085  16   8   SEP #$30
00:D087   8   8   LDA $00
00:D089   8   8   BPL $00:D092      ; Skip any activation byte whose sign bit is clear, including $01.
00:D08B   8   8   LDA $0A           ; Use the same ID field as the ordinary pass.
00:D08D   8   8   ASL A
00:D08E   8   8   TAX
00:D08F   8   8   JSR ($F838,X)     ; Only a sign-enabled controller reaches the shared table here.
00:D092   8   8   REP #$21
00:D094  16   8   TDC
00:D095  16   8   ADC #$0010        ; Advance by the same sixteen-byte stride.
00:D098  16   8   CMP #$1E18
00:D09B  16   8   BCC $00:D084      ; Loop while the next address is below $1E18.
00:D09D  16   8   SEP #$30
00:D09F   8   8   RTS
```

### 00:D813

Return carry set outside the expanded camera rectangle.

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8   8   REP #$20          ; Widen the accumulator to word size. All coordinate arithmetic wraps modulo $10000.
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D         ; Subtract the camera X origin from marker X.
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040        ; Bias by 64 before the unsigned test.
00:D81F  16   8   CMP #$0180        ; A biased X of $0180 or more is outside.
00:D822  16   8   BCS $00:D831      ; Preserve carry and skip Y when X is already outside.
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60         ; Subtract the camera Y origin from marker Y.
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040        ; Apply the same 64-pixel bias.
00:D82E  16   8   CMP #$0160        ; A biased Y of $0160 or more is outside.
00:D831  16   8   SEP #$20          ; Narrow A without disturbing carry. For ordinary signed differences the retained intervals are X from -64 to +319 and Y from -64 to +287 inclusive.
00:D833   8   8   RTL
```

### 00:DA70

Select the allocation routine by type nibble.

```asm
; Source    M   X   Instruction       Interpretation
00:DA70  16  16   REP #$30          ; Select word widths for pool traversal.
00:DA72  16  16   JMP ($DA75,X)     ; Type two selects the program-bank word at $00:DA79.
```

### 00:DACB

Reserve the first empty controller word in a 16-record pool.

```asm
; Source    M   X   Instruction       Interpretation
00:DACB  16  16   REP #$30
00:DACD  16  16   LDX #$1D18        ; Start at the first controller base $1D18.
00:DAD0  16  16   LDA $0000,X       ; Require the full leading word to be zero, including the initialization byte.
00:DAD3  16  16   BEQ $00:DAFF      ; Branch with the free address in X.
00:DAD5  16  16   TXA
00:DAD6  16  16   CLC
00:DAD7  16  16   ADC #$0010        ; Move forward $10 bytes per controller.
00:DADA  16  16   TAX
00:DADB  16  16   CPX #$1E18        ; The last base examined is $1E08, before the exclusive limit $1E18.
00:DADE  16  16   BCC $00:DAD0      ; Continue for another candidate only below that limit.
00:DAE0  16  16   SEP #$20          ; The failure return narrows A but leaves X wide.
00:DAE2   8  16   LDA #$01          ; Return one with zero flag clear. The scanner then leaves the row unclaimed.
00:DAE4   8  16   RTL
```

### 00:DAFF

Indicate allocation success through processor status.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M and Z together. The success result is carried in Z, while X retains the slot address.
00:DB01   8  16   RTL
```

### 00:DB4B

Rearm the source row and clear selected controller words.

```asm
; Source    M   X   Instruction       Interpretation
00:DB4B   8   8   SEP #$20          ; Force a byte store for the linked status.
00:DB4D   8   8   REP #$10          ; Widen the index for the source-row offset.
00:DB4F   8  16   LDX $0C           ; Load the two-byte link from the actor direct page.
00:DB51   8  16   BEQ $00:DB5C      ; A null link skips the external write only.
00:DB53   8  16   PHB               ; Save DB and switch to bank $7E.
00:DB54   8  16   LDA #$7E
00:DB56   8  16   PHA
00:DB57   8  16   PLB
00:DB58   8  16   STZ $0000,X       ; Release the linked event by clearing its status byte.
00:DB5B   8  16   PLB               ; Restore DB before clearing local state.
00:DB5C   8  16   REP #$20          ; Use word clears for the slot itself.
00:DB5E  16  16   STZ $00           ; Clear activation and initialization together.
00:DB60  16  16   STZ $02           ; Clear the cached axis and the following byte.
00:DB62  16  16   STZ $0E           ; Clear the last two bytes of the sixteen-byte controller. Coordinates, ID, parameter and link are not explicitly zeroed.
00:DB64  16  16   SEP #$20          ; Return with A8 and X16. The scheduler normalizes widths before inspecting the next slot.
00:DB66   8  16   RTL
```

### 00:DB96

Locate the original event stream during setup, with D already zero.

```asm
; Source    M   X   Instruction       Interpretation
00:DB96   8   8   LDA #$29          ; Select bank $29 for the stage event data.
00:DB98   8   8   PHA
00:DB99   8   8   PLB               ; In this bank the low RAM mirror also exposes $1FAD.
00:DB9A   8   8   LDA $1FAD         ; Use the stage byte.
00:DB9D   8   8   ASL A             ; Double it for a near-pointer table of stage streams.
00:DB9E   8   8   TAX
00:DB9F   8   8   REP #$20          ; Read one word at a time with a byte index.
00:DBA1  16   8   LDA $D3D1,X       ; Read the stage's stream start. Stage $08 uses the word at $29:D3E1.
00:DBA4  16   8   STA $10           ; Keep the selected stream offset in direct-page scratch $10..11.
```

### 00:DD15

Bound a camera column by two row pointers and select the Y field.

```asm
; Source    M   X   Instruction       Interpretation
00:DD15  16  16   LDY #$0001        ; Start at byte one of the row, the low byte of its integer Y.
00:DD18  16  16   LDA $14
00:DD1A  16  16   CMP $10           ; Compare the current five-byte row address with the exclusive end of this column.
00:DD1C  16  16   BNE $00:DD21      ; A nonempty range continues into the Y test.
00:DD1E  16  16   JMP $DDB3         ; Stop when the two offsets match.
```

### 00:DD21

Select rows whose integer Y lies in the entering strip.

```asm
; Source    M   X   Instruction       Interpretation
00:DD21  16  16   LDA ($14),Y       ; Read the row Y using index one.
00:DD23  16  16   SEC
00:DD24  16  16   SBC $02           ; Subtract the start of the vertical interval using word arithmetic.
00:DD26  16  16   CMP $04           ; Compare the unsigned result with the strip extent.
00:DD28  16  16   BCC $00:DD34      ; Only a difference below the extent reaches the status check.
00:DD2A  16  16   LDA $14
00:DD2C  16  16   CLC
00:DD2D  16  16   ADC #$0005        ; Skip one five-byte row after a miss.
00:DD30  16  16   STA $14
00:DD32  16  16   BRA $00:DD1A      ; Repeat the end test with A and $14 advanced.
```

### 00:DD34

For a row selected by a camera strip, require an unclaimed status before requesting a slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DD34  16  16   LDA ($14)         ; D is zero. Read the candidate row through DB=$7E and the pointer at $14.
00:DD36  16  16   AND #$00FF
00:DD39  16  16   BNE $00:DD98      ; Any nonzero status excludes the row from this scan.
00:DD3B  16  16   INY
00:DD3C  16  16   INY
00:DD3D  16  16   LDA ($14),Y       ; Read the source pointer at row +$03 after advancing Y twice.
00:DD3F  16  16   STA $18           ; Save the original seven-byte record's offset.
00:DD41  16  16   PHB               ; Preserve the row bank while accessing the source.
00:DD42  16  16   SEP #$20
00:DD44   8  16   LDA #$29
00:DD46   8  16   PHA
00:DD47   8  16   PLB               ; Read the record through bank $29.
00:DD48   8  16   REP #$20
00:DD4A  16  16   LDA ($18)         ; Load the original type byte and its neighbor.
00:DD4C  16  16   AND #$000F        ; Only the type nibble is retained.
00:DD4F  16  16   ASL A             ; Double type two to select offset four in the allocation table.
00:DD50  16  16   TAX
00:DD51  16  16   JSL $00DA70       ; The allocator returns Z set with a free slot in X, or Z clear when full.
```

### 00:DD55

Publish the row claim, placement fields and return link on success.

```asm
; Source    M   X   Instruction       Interpretation
00:DD55   8  16   BNE $00:DD95      ; Z clear skips both the link and slot writes.
00:DD57   8  16   SEP #$20
00:DD59   8  16   PHB
00:DD5A   8  16   LDA #$7E
00:DD5C   8  16   PHA
00:DD5D   8  16   PLB               ; Temporarily switch back to bank $7E for the status.
00:DD5E   8  16   LDA #$01
00:DD60   8  16   STA ($14)         ; Set the row's status byte to one before writing the actor.
00:DD62   8  16   PLB               ; Return to bank $29 to read the seven-byte source record.
00:DD63   8  16   LDY #$0001        ; Skip the leading type byte.
00:DD66   8  16   LDA ($18),Y
00:DD68   8  16   INY
00:DD69   8  16   STA $0008,X       ; Write the integer Y low byte into slot +$08.
00:DD6C   8  16   LDA ($18),Y
00:DD6E   8  16   INY
00:DD6F   8  16   STA $0009,X       ; Write the integer Y high byte.
00:DD72   8  16   LDA ($18),Y
00:DD74   8  16   INY
00:DD75   8  16   STA $000A,X       ; Copy the event ID to +$0A, including $0B for this service.
00:DD78   8  16   LDA ($18),Y
00:DD7A   8  16   INY
00:DD7B   8  16   STA $000B,X       ; Copy the entire parameter to +$0B without discarding direction or axis bits.
00:DD7E   8  16   LDA ($18),Y
00:DD80   8  16   INY
00:DD81   8  16   STA $0005,X       ; Copy the low byte of integer X.
00:DD84   8  16   LDA ($18),Y
00:DD86   8  16   AND #$1F          ; Keep the five coordinate bits of the packed high byte. Column flags do not enter the coordinate.
00:DD88   8  16   STA $0006,X       ; Complete the 13-bit X word at +$05.
00:DD8B   8  16   INC $0000,X       ; Increment the empty activation byte from zero to one. Bit 7 is clear on this new slot.
00:DD8E   8  16   REP #$20
00:DD90  16  16   LDA $14           ; Recover the offset of the five-byte status row.
00:DD92  16  16   STA $000C,X       ; Store it at +$0C so release can rearm the same source.
```

### 00:DD95

Restore the scan context after attempting allocation.

```asm
; Source    M   X   Instruction       Interpretation
00:DD95  16  16   REP #$20          ; The success path already has word A. Failure enters with byte A. REP restores word size on either path.
00:DD97  16  16   PLB               ; Restore the caller's row bank.
```

### 00:E690

Resolve the selected stage and point through two table-relative words.

```asm
; Source    M   X   Instruction       Interpretation
00:E690   8  16   REP #$20          ; Widen A, with X already wide on this call.
00:E692  16  16   LDA $1FB4         ; Read the updated checkpoint and the adjacent byte.
00:E695  16  16   AND #$00FF        ; Keep the low byte, with no further six-bit mask at this consumer.
00:E698  16  16   ASL A
00:E699  16  16   STA $0000         ; Save twice the checkpoint number as a byte displacement.
00:E69C  16  16   LDA $1FAD         ; Read the stage number and mask it in the same manner.
00:E69F  16  16   AND #$00FF
00:E6A2  16  16   ASL A
00:E6A3  16  16   TAX
00:E6A4  16  16   LDA $A4C5,X       ; DB=$06 on the reviewed load path. Read a stage-relative offset from $06:A4C5 + 2 * stage.
00:E6A7  16  16   CLC
00:E6A8  16  16   ADC $0000         ; Add the point displacement to the first offset.
00:E6AB  16  16   TAX
00:E6AC  16  16   LDA $A4C5,X       ; Read the second offset from the same table origin. It locates the checkpoint record relative to $06:A4C5.
00:E6AF  16  16   TAX               ; Return the final byte displacement in X.
00:E6B0  16  16   SEP #$20          ; Narrow A without truncating the record index.
00:E6B2   8  16   RTS
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/native-spatial-triggers.md`
- `docs/levels/entity-proximity-activation.md`
- `tools/levels/regenerate_levels.py`
- `XSharp/Engine/Entities/Triggers/CheckpointTriggerOnce.cs`
- `XSharp.Tests/StreamedCheckpointTests.cs`
- `XSharp.Tests/X2CheckpointTeleportTests.cs`
- `docs/parity/native-code/x2/x2-proximity.md`
- `docs/parity/native-code/x2/x2-checkpoint-loader.md`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/Entity.cs`

## Open questions

- Static decoding and an independent parse of the bank-$29 streams reproduced all 529 type two inventory rows in order, including 32 checkpoint markers in stages $00..0B. The stage counts in order are 2, 4, 2, 4, 2, 3, 3, 2, 5, 2, 1, 2 and 0 for $00..0C. Vertical and reversed modes are present in code, with no matching placements here. No emulator or host execution was run.
- The delivery guard differs deliberately. CheckpointTriggerOnce.OnThink checks CurrentCheckpoint.Point >= Checkpoint.Point on each visit before comparing coordinates. Native $01:FC66 skips $01:FC6E once initialized. A waiting native marker can therefore write an older point if the current value changes while it waits. The local spatial-trigger notes identify the managed guard as a safeguard. No actual rollback is demonstrated.
- Stage $08 has the only distinct-target pair that can both pass the camera test for a single camera origin. Comparing all same-stage pairs for absolute X difference below 384 and Y difference below 352 gives two pairs, one for repeated point two and one for points one and three. At X=3712, $29:F4A4 selects point one at Y=1384 and $29:F4C0 selects point three at Y=1440. Their status rows are $7E:FCA0 and $7E:FCB4. Ascending source order and physical slot order can differ after allocation. The earlier marker at X=1568 may already suppress the later point-one placement. Neither simultaneous admission nor reversed slot order has been observed.
- LevelEntityLoader.cs pairs an exported point and origin with the original parameter and maps the four direction modes. BaseEngine.RecordRespawnCheckpoint records the reference alone. The retained StreamedCheckpointTests exercise equality and existing progress, but the cited cases do not prove the two-slot waiting scenario. The managed optional slot limit and camera scanning are separate from the native capacity check.
- The checkpoint consumer assumes the normal data bank $06 and the event stream uses an explicit bank $29. A reachable row still requires camera-strip admission, an empty controller word and a suitable dispatch pass. Stage stream presence is not proof of a playable route or that no other routine can change $1FB4.
