# X2 — Camera-gated transfer controller with paired subtypes

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Type 3 ID $02 selects $80:FC70 through the word at $80:FB92 and enters $01:ACB9. This is a controller for timed transfer requests. It uses the enemy pool, but no attack, hit, movement, child allocation or ordinary sprite draw occurs in its three handlers. Admission compares the full ID and parameter word, allowing the paired $01 and $00 events at each opening marker to coexist. An existing equal pair at any coordinates prevents a second instance. Active visits check only camera X before advancing the clock and consuming a pending transfer. The marker controls admission, not the active horizontal interval. Exit stores mode four and the following ordinary dispatch releases the slot and its linked camera marker.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 direct page $0D18 + $40 * i, i = 0..14 | +$00 | 2 | Low byte marks activity. High byte is the mode. Ordinary dispatch tests only the low byte, while duplicate rejection treats the entire word as occupied when nonzero. | `00:DD8B`, `80:D1C9`, `01:ACC9`, `00:DB5E` |
| Type 3 direct page $0D18 + $40 * i, i = 0..14 | +$01 | 1 | Byte displacement into the three-word table. Zero initializes, two runs and four retires without another camera test. | `01:ACB9`, `01:ACF1`, `01:AD39` |
| Type 3 direct page $0D18 + $40 * i, i = 0..14 | +$05 | 2 | Whole-pixel marker X packed from thirteen bits by the camera reader. The running interval reads the global camera position instead. | `00:DD81`, `00:DD88`, `80:D213` |
| Type 3 direct page $0D18 + $40 * i, i = 0..14 | +$08 | 2 | Whole-pixel marker Y copied by the ordinary actor pass. No vertical test appears in this root. | `80:D217` |
| Type 3 direct page $0D18 + $40 * i, i = 0..14 | +$0A | 2 | Little-endian identity is (parameter << 8) \| $02. Expected placed keys are $0002, $0102, $0402 and $0602. The census includes other uninitialized and pending-retirement records. | `00:DD75`, `00:DD7B`, `01:ACD7`, `01:ACDA` |
| Type 3 direct page $0D18 + $40 * i, i = 0..14 | +$0B | 1 | Full parameter, unscaled for three byte arrays, doubled for the bank-$05 pointer and multiplied by four for the camera limits. No independent parameter flags are decoded here. | `01:ACF7`, `01:AD04`, `01:AD17` |
| Type 3 direct page $0D18 + $40 * i, i = 0..14 | +$0C | 2 | Offset within bank $7E of the placement flag. Cleared indirectly on duplicate rejection and delayed retirement, unless the offset is zero. | `00:DD92`, `00:DB4F`, `00:DB58` |
| Type 3 direct page $0D18 + $40 * i, i = 0..14 | +$10 | 1 | Resource number fixed to $FF. The consumer masks, doubles and indexes a WRAM word lookup. | `01:ACF5`, `08:C9C9`, `08:C9CE`, `08:C9D0` |
| Type 3 direct page $0D18 + $40 * i, i = 0..14 | +$13 | 1 | Byte countdown decremented once per in-range active call. | `08:C677`, `08:C6C7` |
| Type 3 direct page $0D18 + $40 * i, i = 0..14 | +$16 | 1 | Animation group selected by the parameter. Both opening variants select $B0. | `01:AD0E` |
| Type 3 direct page $0D18 + $40 * i, i = 0..14 | +$17 | 1 | Pending flag $80 and low seven-bit request index. The setup service sets the pending bit and the transfer service clears it before lookup. | `08:C6D2`, `08:C6D6`, `08:C9BB`, `08:C9C1` |
| Type 3 direct page $0D18 + $40 * i, i = 0..14 | +$18 | 1 | Destination adjustment in units of sixteen words. Parameter one is the only nonzero entry. | `01:AD09`, `08:CA23`, `08:CA2C` |
| Type 3 direct page $0D18 + $40 * i, i = 0..14 | +$31 | 2 | Address of a bank-$05 table of relative word offsets. Parameters zero and one share the base address $8581 but have different initial selectors and destination adjustments. | `01:AD00`, `08:C9DF`, `08:C9E1` |
| Low WRAM | $0000 | 2 | Scratch copy of D for excluding the current record. The transfer service reuses it for the source adjustment. | `01:ACCF`, `01:ACD2`, `08:C9D4` |
| Low WRAM | $1E5D | 2 | Unsigned camera-left coordinate in whole pixels. The running predicate is lower <= X < upper. | `01:AD1E`, `01:AD21`, `01:AD26` |
| ROM bank $06 | $BAFD | 8 | Eight one-byte destination adjustments. Parameter one gives six. All seven other aligned entries are zero. | `01:AD06` |
| ROM bank $06 | $BB05 | 8 | One animation group per index. In order from zero these are $B0, $B0, $B1, $B1, $B2, $B3, $B4 and $B5. | `01:AD0B` |
| ROM bank $06 | $BB0D | 8 | Initial selector by index. Only parameters one and three choose one. The remaining values choose zero. | `01:AD10`, `01:AD13` |
| ROM bank $06 | $BB15 | 32 | Eight four-byte rows of lower and exclusive upper little-endian bounds. Decimal intervals by parameter are [5184,6528) for 0 and 1, [0,8192) for 2 and 3, [1072,2688) for 4, [528,1040) for 5, [3872,4256) for 6 and [0,8191) for 7. | `01:AD19`, `01:AD21`, `01:AD26` |
| ROM bank $06 | $BB35 | 16 | Eight adjacent bank-$05 pointer words align with the preceding tables. The four placed indices use three distinct bases. No following out-of-range row is assumed. | `01:ACFD`, `01:AD00` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D1CE` | `11 D2` | `80` | `80:D211` | `80:D1CD` | The normal pass calls the actor selector. |
| `80:FB92` | `70 FC` | `80` | `80:FC70` | `80:D225` | ID $02 word. The indexed JMP uses the program bank, not the data bank. |
| `80:FC71` | `B9 AC 01` | encoded | `01:ACB9` | `80:FC70` | The three-byte JSL operand in the supplied bridge. |
| `01:ACBE` | `C4 AC` | `01` | `01:ACC4` | `01:ACBB` | Initialize or reject a duplicate. Byte offset $00. |
| `01:ACC0` | `17 AD` | `01` | `01:AD17` | `01:ACBB` | Check the camera interval and advance. Byte offset $02. |
| `01:ACC2` | `3C AD` | `01` | `01:AD3C` | `01:ACBB` | Release. Byte offset $04. |
| `01:ACDF` | `4B DB 00` | encoded | `00:DB4B` | `01:ACDE` | Duplicate rejection bypasses delayed retirement. |
| `01:AD14` | `90 C6 08` | encoded | `08:C690` | `01:AD13` | Animation setup tail transfer. |
| `01:AD2E` | `73 C6 08` | encoded | `08:C673` | `01:AD2D` | Advance the clock on an in-range active visit. |
| `01:AD32` | `B8 C9 08` | encoded | `08:C9B8` | `01:AD31` | Process pending transfer work after the advance. |
| `01:AD3D` | `4B DB 00` | encoded | `00:DB4B` | `01:AD3C` | Mode-four terminal tail transfer. |
| `06:BB35` | `81 85` | `05` | `05:8581` | `01:ACFD` | Placed parameter $00 selects this bank-$05 address. The word is read at $01:ACFD, stored at +$31 and dereferenced only after the transfer helper switches DBR. |
| `06:BB37` | `81 85` | `05` | `05:8581` | `01:ACFD` | Placed parameter $01 selects this bank-$05 address. The word is read at $01:ACFD, stored at +$31 and dereferenced only after the transfer helper switches DBR. |
| `06:BB3D` | `A1 85` | `05` | `05:85A1` | `01:ACFD` | Placed parameter $04 selects this bank-$05 address. The word is read at $01:ACFD, stored at +$31 and dereferenced only after the transfer helper switches DBR. |
| `06:BB41` | `D1 85` | `05` | `05:85D1` | `01:ACFD` | Placed parameter $06 selects this bank-$05 address. The word is read at $01:ACFD, stored at +$31 and dereferenced only after the transfer helper switches DBR. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D1C1

Ordinary enemy pass establishes the direct page and widths.

```asm
; Source    M   X   Instruction       Interpretation
80:D1C1   8   8   REP #$20
80:D1C3  16   8   LDA #$0D18        ; First candidate is $0D18.
80:D1C6  16   8   TCD               ; Point D at this 64-byte record.
80:D1C7  16   8   SEP #$30          ; Set A and indexes to eight bits for dispatch.
80:D1C9   8   8   LDA $00
80:D1CB   8   8   BEQ $80:D1D0      ; An inactive low byte skips the call.
80:D1CD   8   8   JSR $D211         ; Save the slot-loop return address before the table jump.
80:D1D0   8   8   LDA $1F27
80:D1D3   8   8   BNE $80:D1FE      ; A change to $1F27 transfers to restricted scheduling.
80:D1D5   8   8   REP #$21          ; Set word A and clear carry. A retirement may have left wide indexes, unused before the next SEP.
80:D1D7  16   8   TDC
80:D1D8  16   8   ADC #$0040        ; Advance by the 64-byte stride.
80:D1DB  16   8   CMP #$10D8        ; The exclusive end $10D8 leaves 15 possible slots.
80:D1DE  16   8   BCC $80:D1C6      ; Visit in ascending address order.
80:D1E0  16   8   SEP #$30          ; Exit in byte widths.
80:D1E2   8   8   RTS
```

### 80:D211

Choose the matching bank-$80 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20          ; Widen A for the integer position snapshot.
80:D213  16   8   LDA $05
80:D215  16   8   STA $22           ; Save integer X.
80:D217  16   8   LDA $08
80:D219  16   8   STA $24           ; Save integer Y.
80:D21B  16   8   SEP #$20          ; Narrow A. X remains eight bits.
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E           ; Clear bit $80 of +$0E.
80:D221   8   8   LDA $0A           ; Read the actor ID alone.
80:D223   8   8   ASL A             ; Double the ID to obtain the byte offset.
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Program-bank word at $FB8E + 2 * $02 is $FC70. The parameter is not part of this dispatch.
```

### 80:FC70

Type 3 ID $02 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FC70   8   8   JSL $01ACB9       ; Long call to the bank-$01 controller. D is still the actor record.
80:FC74   8   8   RTS               ; Return to the slot loop after the root or one of its long tail transfers.
```

### 01:ACB9

Three local lifecycle words.

```asm
; Source    M   X   Instruction       Interpretation
01:ACB9   8   8   LDX $01           ; Load +$01 as an even byte displacement.
01:ACBB   8   8   JMP ($ACBE,X)     ; Jump in bank $01. The following six bytes are three little-endian pointers.
```

### 01:ACC4

Reject any other occupied record with identical ID and parameter.

```asm
; Source    M   X   Instruction       Interpretation
01:ACC4   8   8   REP #$30          ; Widen A and indexes. Both the header and identity comparisons are sixteen-bit.
01:ACC6  16  16   LDX #$0D18        ; Begin at the first enemy slot.
01:ACC9  16  16   LDA $0000,X       ; Read activity and mode as one little-endian word.
01:ACCC  16  16   BEQ $01:ACE2      ; Only a completely zero header is free for this test.
01:ACCE  16  16   TDC               ; Get the current record base from D.
01:ACCF  16  16   STA $0000         ; Store it as an absolute scratch word.
01:ACD2  16  16   CPX $0000
01:ACD5  16  16   BEQ $01:ACE2      ; Skip self even when its identity matches.
01:ACD7  16  16   LDA $000A,X       ; Read the candidate word with ID low and parameter high.
01:ACDA  16  16   CMP $0A           ; Compare the same two bytes of this record. The two opening events compare as $0102 and $0002.
01:ACDC  16  16   BNE $01:ACE2      ; Different parameters coexist. Position and mode are not compared once the header is nonzero.
01:ACDE  16  16   JML $00DB4B       ; An exact match tail-releases this newly initializing record immediately.
```

### 01:ACE2

Configure a surviving controller without an ordinary actor initializer.

```asm
; Source    M   X   Instruction       Interpretation
01:ACE2  16  16   TXA
01:ACE3  16  16   CLC
01:ACE4  16  16   ADC #$0040        ; Advance one enemy slot.
01:ACE7  16  16   TAX
01:ACE8  16  16   CMP #$10D8        ; Test the exclusive limit.
01:ACEB  16  16   BCC $01:ACC9      ; Repeat while below $10D8.
01:ACED  16  16   SEP #$30          ; Return to byte widths before reading the parameter.
01:ACEF   8   8   LDA #$02
01:ACF1   8   8   STA $01           ; Select active mode two. There is no camera-X test on this visit.
01:ACF3   8   8   LDA #$FF
01:ACF5   8   8   STA $10           ; Write literal $FF as the resource index.
01:ACF7   8   8   LDA $0B           ; Read the entire unmasked parameter.
01:ACF9   8   8   ASL A             ; Double the byte for the pointer table.
01:ACFA   8   8   TAX
01:ACFB   8   8   REP #$20          ; Only A widens to read the selected word.
01:ACFD  16   8   LDA $BB35,X       ; Load the transfer-directory address at $06:BB35 + 2 * parameter.
01:AD00  16   8   STA $31           ; Keep this word at +$31 for later use in bank $05.
01:AD02  16   8   SEP #$20
01:AD04   8   8   LDX $0B           ; Reload the original byte index, without scaling.
01:AD06   8   8   LDA $BAFD,X       ; Read the destination adjustment at $06:BAFD + parameter.
01:AD09   8   8   STA $18           ; Parameter one writes six. The other placed values write zero.
01:AD0B   8   8   LDA $BB05,X       ; Read the animation group at $06:BB05 + parameter.
01:AD0E   8   8   STA $16           ; Store the group. Parameters zero and one share $B0.
01:AD10   8   8   LDA $BB0D,X       ; Fetch the initial selector at $06:BB0D + parameter.
01:AD13   8   8   JML $08C690       ; Tail-call setup with the selector in byte A. It sets the pending bit and returns to the bridge. No transfer helper is called here.
```

### 01:AD17

Advance only inside a half-open horizontal camera interval.

```asm
; Source    M   X   Instruction       Interpretation
01:AD17   8   8   LDA $0B           ; Use the original parameter byte for an independent table.
01:AD19   8   8   ASL A             ; Two byte shifts give a four-byte row offset.
01:AD1A   8   8   ASL A
01:AD1B   8   8   TAX
01:AD1C   8   8   REP #$20          ; Widen A for whole-pixel camera X and both bounds. Keep X eight bits.
01:AD1E  16   8   LDA $1E5D         ; Read camera left, not the player or either stored marker coordinate.
01:AD21  16   8   CMP $BB15,X       ; Compare against the unsigned lower bound at row offset zero.
01:AD24  16   8   BCC $01:AD35      ; Below the lower bound requests release. Equality stays active.
01:AD26  16   8   CMP $BB17,X       ; Compare the same X against the next word.
01:AD29  16   8   BCS $01:AD35      ; Equality or above the upper bound requests release.
01:AD2B  16   8   SEP #$20          ; Restore byte A for the shared clock.
01:AD2D   8   8   JSL $08C673       ; Advance the animation first. The shared helper saves and restores status and data bank.
01:AD31   8   8   JML $08C9B8       ; Tail-call the pending transfer service. This call can consume the request armed at setup or one newly set by the clock.
```

### 01:AD35

Defer release after leaving the interval.

```asm
; Source    M   X   Instruction       Interpretation
01:AD35  16   8   SEP #$20          ; Both failing bounds branches arrive with A16 and X8.
01:AD37   8   8   LDA #$04
01:AD39   8   8   STA $01           ; Set mode four without advancing or queuing work.
01:AD3B   8   8   RTL               ; Leave the active byte and marker intact on this visit.
```

### 01:AD3C

Retire on the next ordinary dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:AD3C   8   8   JML $00DB4B       ; No camera recheck. The marker and header release helper is shared with immediate duplicate rejection.
```

### 00:DD72

Success path of the camera reader for these placed records.

```asm
; Source    M   X   Instruction       Interpretation
00:DD72   8  16   LDA ($18),Y       ; With A8 and wide indexes the source cursor points to byte three of a seven-byte bank-$29 event and X addresses the allocated slot.
00:DD74   8  16   INY
00:DD75   8  16   STA $000A,X       ; Copy selector $02 into +$0A.
00:DD78   8  16   LDA ($18),Y       ; Read the following byte without masking it.
00:DD7A   8  16   INY
00:DD7B   8  16   STA $000B,X       ; Copy the complete parameter to +$0B. This becomes the high byte of the duplicate identity.
00:DD7E   8  16   LDA ($18),Y
00:DD80   8  16   INY
00:DD81   8  16   STA $0005,X       ; Copy the low byte of integer X.
00:DD84   8  16   LDA ($18),Y
00:DD86   8  16   AND #$1F          ; Strip the high event flags from X, separately from the parameter.
00:DD88   8  16   STA $0006,X       ; Write the upper five X bits.
00:DD8B   8  16   INC $0000,X       ; Mark the free record active before its first initialization.
00:DD8E   8  16   REP #$20          ; Use word A for the WRAM link.
00:DD90  16  16   LDA $14
00:DD92  16  16   STA $000C,X       ; Link this slot to its own marker status in bank $7E.
```

### 00:DB4B

Release the marker and free the record.

```asm
; Source    M   X   Instruction       Interpretation
00:DB4B  16  16   SEP #$20          ; Force A8 whether entered from the word duplicate scan or byte mode-four dispatch.
00:DB4D   8  16   REP #$10          ; Widen the link index.
00:DB4F   8  16   LDX $0C           ; Read the optional WRAM marker offset.
00:DB51   8  16   BEQ $00:DB5C      ; A null marker skips only the external clear.
00:DB53   8  16   PHB
00:DB54   8  16   LDA #$7E
00:DB56   8  16   PHA
00:DB57   8  16   PLB               ; Set DBR=$7E for the status reset.
00:DB58   8  16   STZ $0000,X       ; Clear one byte to allow later camera admission.
00:DB5B   8  16   PLB               ; Restore the previous bank.
00:DB5C   8  16   REP #$20          ; Use word clears on the actor record.
00:DB5E  16  16   STZ $00           ; Free activity and mode together.
00:DB60  16  16   STZ $02           ; Clear the second header word.
00:DB62  16  16   STZ $0E           ; Clear +$0E and +$0F. Other record bytes can survive.
00:DB64  16  16   SEP #$20          ; Return with byte A and wide indexes.
00:DB66   8  16   RTL               ; Long return directly to the bridge RTS.
```

### 08:C673

Clock gate used before the transfer request.

```asm
; Source    M   X   Instruction       Interpretation
08:C673   8   8   PHP               ; Save status and DBR.
08:C674   8   8   PHB
08:C675   8   8   SEP #$30          ; Use byte widths.
08:C677   8   8   DEC $13           ; Predecrement +$13.
08:C679   8   8   BNE $08:C6D8      ; A nonzero timer jumps to the restore sequence. The active body still calls $08:C9B8 afterward.
```

### 08:C6C1

Relevant setup and frame-change writes.

```asm
; Source    M   X   Instruction       Interpretation
08:C6C1  16  16   STA $14           ; Store the resolved control pointer. Setup arrives with word indexes and the advance path can arrive with byte indexes.
08:C6C3  16  16   SEP #$30          ; Use byte A and indexes for the control record.
08:C6C5   8   8   LDA ($14)
08:C6C7   8   8   STA $13           ; Load its duration into the clock.
08:C6C9   8   8   LDY #$01
08:C6CB   8   8   LDA ($14),Y
08:C6CD   8   8   STA $0F           ; Store the flags byte.
08:C6CF   8   8   INY
08:C6D0   8   8   LDA ($14),Y
08:C6D2   8   8   STA $17           ; Store the request index.
08:C6D4   8   8   LDA #$80
08:C6D6   8   8   TSB $17           ; Set bit $80 of +$17 to indicate pending work.
08:C6D8   8   8   PLB               ; Restore the preserved DBR.
08:C6D9   8   8   PLP               ; Restore caller status.
```

### 08:C6DA

Clock or setup return.

```asm
; Source    M   X   Instruction       Interpretation
08:C6DA   8   8   RTL               ; The reviewed controller enters both services with byte A and byte indexes.
```

### 08:C9B8

Consume the pending bit and use the selected transfer pointer.

```asm
; Source    M   X   Instruction       Interpretation
08:C9B8   8   8   PHP               ; Save processor status.
08:C9B9   8   8   SEP #$30          ; Check the request byte using narrow widths.
08:C9BB   8   8   LDA $17
08:C9BD   8   8   BPL $08:C9B6      ; Bit seven clear takes the nearby PLP and RTL with no queue work.
08:C9BF   8   8   AND #$7F          ; Mask the request to seven bits.
08:C9C1   8   8   STA $17           ; Consume the pending bit before dereferencing the table.
08:C9C3   8   8   PEA $0605         ; Push the bank pair $06 and $05.
08:C9C6   8   8   PLB               ; Pop $05 into DBR for the current transfer table.
08:C9C7   8   8   REP #$30          ; Use word A and indexes.
08:C9C9  16  16   LDA $10
08:C9CB  16  16   AND #$00FF
08:C9CE  16  16   ASL A             ; Double the masked resource number. This actor uses $FF, producing $01FE.
08:C9CF  16  16   TAX
08:C9D0  16  16   LDA $7F8000,X     ; Read the current resource adjustment from $7F:81FE for this actor.
08:C9D4  16  16   STA $0000         ; Save the source adjustment.
08:C9D7  16  16   LDA $17
08:C9D9  16  16   AND #$00FF        ; Keep only the low request byte from the word.
08:C9DC  16  16   ASL A             ; Double it to select a word.
08:C9DD  16  16   TAY
08:C9DE  16  16   CLC
08:C9DF  16  16   LDA ($31),Y       ; Use the word in +$31 as a bank-$05 table base.
08:C9E1  16  16   ADC $31           ; The selected word is relative to that same base. The subsequent queue builder is shared.
08:C9E3  16  16   TAX
```

### 08:C9B6

Clean request status restore.

```asm
; Source    M   X   Instruction       Interpretation
08:C9B6   8   8   PLP               ; Restore P on the early exit before any bank switch.
```

### 08:C9B7

Clean request return.

```asm
; Source    M   X   Instruction       Interpretation
08:C9B7   8   8   RTL               ; Return to the actor bridge with no pending-bit write.
```

### 08:CA23

Destination adjustment in a queued record.

```asm
; Source    M   X   Instruction       Interpretation
08:CA23  16  16   LDA $17           ; Load +$17 and +$18 as one word.
08:CA25  16  16   AND #$FF00        ; Discard the low byte, retaining the destination adjustment in the high byte.
08:CA28  16  16   LSR A             ; Four logical shifts divide the word by sixteen.
08:CA29  16  16   LSR A
08:CA2A  16  16   LSR A
08:CA2B  16  16   LSR A
08:CA2C  16  16   STA $0002         ; The adjustment is +$18 times sixteen destination words. Opening parameter one contributes $60 and parameter zero contributes zero.
```

### 08:CA59

Bank restore on the pending path.

```asm
; Source    M   X   Instruction       Interpretation
08:CA59   8  16   PLB               ; Pull the second byte of $0605 to return DBR to $06.
08:CA5A   8  16   PLP               ; Restore status before the long return.
```

### 08:CA5B

Pending request return.

```asm
; Source    M   X   Instruction       Interpretation
08:CA5B   8   8   RTL               ; Long return to $80:FC74 for this caller.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/levels/native-spatial-triggers.md`
- `docs/parity/event-activation-source.json`
- `docs/enemies/common-enemy-inventory.json`
- `XSharp.LevelSandbox/Assets/Levels/X2/00.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/04.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/07.xlevel`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Content/EnemyContentRegistry.cs`
- `XSharp.Enemies.X2/Module.cs`
- `XSharp.Enemies.X2/Roster.cs`
- `XSharp.Objects.X2/Module.cs`
- `XSharp.Bosses.X2/Module.cs`
- `XSharp.Gameplay.X2/Module.cs`

## Open questions

- The bank-$29 stream, events/native.json and original_object rows agree for all seven placements. Stage 00 indices 35 and 36 at (5504,832) and 46 and 47 at (6384,896) each use parameters one then zero. Stage 04 indices 39 at (1392,1664) and 81 at (2672,448) both use four. Stage 07 index 72 at (4176,4992) uses six. The corresponding seven-byte ROM records begin at $29:D500, $29:D507, $29:D555, $29:D55C, $29:E3B6, $29:E4EE and $29:EF01 respectively. Positions and event indices are decimal. Placement is not proof of an actual camera crossing or a successful allocation.
- The packages preserve the seven original_object positions with id 2 and matching subid, without an explicit game override. LevelEntityLoader passes these to BaseEngine.AddObjectEvent after its eligibility gate. EnemyContentRegistry.TryCreate checks a subtype factory and then a game/ID factory. No type 3 ID $02 handler was identified in the reviewed X2 modules or common inventory. The built-in $02 case requires X1 and the unmatched fallback returns null. The X2 gameplay module registers a stage 2 controller, which does not register this object ID. Other host extensions were not ruled out.
- The adjoining byte tables and four-byte bounds rows support eight aligned parameter indices. No bounds check occurs in this handler. Only indices zero, one, four and six were found in the supplied stage streams. The remaining rows establish data, not reachability. The exact visual identity of this controller, transfer visibility and behavior under slot exhaustion were not established by a live run.
- Normal processing uses eight-bit A and indexes with D at the current record. The duplicate scan explicitly widens both and compares the whole +$0A word. Absolute setup and bound tables use the usual DBR=$06, whereas the subsequent pointer consumer explicitly selects bank $05. The restricted scheduler can bypass ordinary processing, so a next visit need not mean the next video frame.
