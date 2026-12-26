# X2 — Bubble Crab creates small-slot ID $1C for a moving level and two transient variants

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. No direct type 1 event has ID $1C. Bubble Crab allocates it from the $1818 pool in three distinct ways. Offsets $00 and $02 share a sequence-driven effect. Offset $04 controls the height in $1F40 through a 16-row schedule. It waits after reaching each target and tests the sign of $7FCD91 only while moving. The summon command value $01 therefore does not retire this controller, whereas $FF can. The moving variant at `$04:D971` (unheadered offset `$025971`) is also exercised in a bounded CPU probe, with a separate ascending-pass test against the BG3 reader. These fixtures seed an allocated slot.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 1 record at $1818 + $20 * slot | +$00 | 1 | Positive header set to one by all three producers. Only the ordinary scan executes these positive records. | `07:C1A5`, `07:C228`, `07:CA9A`, `80:D039`, `00:DB5E` |
| Type 1 record at $1818 + $20 * slot | +$01 | 1 | Even program-bank table offset local to the selected variant. Four denotes movement only for variant four. | `04:D92F`, `04:D93A`, `04:D971`, `04:D97E`, `04:D9B4`, `04:DA0A` |
| Type 1 record at $1818 + $20 * slot | +$03 | 1 | Doubled and added to $7F8331 before setting bit 4 of +$11. Offset transient explicitly writes two. The variant zero producer leaves the byte unchanged. | `04:D942`, `04:D946`, `07:CAC3`, `07:C233` |
| Type 1 record at $1818 + $20 * slot | +$07 | 3 | Variant four fixed-point Y with the fraction at +$07. The integer portion is published only on a movement step. | `04:D99B`, `04:D9A4`, `04:DA14`, `04:DA27`, `04:DA2B` |
| Type 1 record at $1818 + $20 * slot | +$0A | 1 | ID $1C in the $F653 pool. Other pool selectors with the same numeric value have independent behavior. | `80:D018`, `07:C1AA`, `07:C22D`, `07:CA9F` |
| Type 1 record at $1818 + $20 * slot | +$0B | 1 | Unscaled even byte offset $00, $02 or $04. The first two alias but use distinct selectors under DBR $06. | `04:D924`, `04:D956`, `07:C1AF`, `07:C230`, `07:CAA5` |
| Type 1 record at $1818 + $20 * slot | +$0F | 1 | Bit 7 retires transient variants when already set at update entry. | `04:D961`, `04:D963`, `04:D965` |
| Type 1 record at $1818 + $20 * slot | +$1A | 2 | Predecrement wait. Starts at one and is consumed on initialization. Each row reloads the wait before movement and preserves it until the target matches. | `04:D98D`, `04:D9AC`, `04:D9C2` |
| Type 1 record at $1818 + $20 * slot | +$1C | 2 | Signed 8.8 operand subtracted on each mismatch. Positive moves to smaller coordinates. | `04:D999`, `04:D9D5`, `04:DA12`, `04:DA1B` |
| Type 1 record at $1818 + $20 * slot | +$1E | 1 | Row counter. Only the low four bits index the 16 rows. Incremented after exact equality. | `04:D980`, `04:D9B6`, `04:D9F2`, `04:DA04` |
| Type 1 record at $1818 + $20 * slot | +$1F | 1 | Last reached target index. Initialized to zero and used to determine velocity sign. | `04:D9A8`, `04:D9CD`, `04:DA06` |
| Absolute low WRAM | $1F29 | 1 | Selects normal scanning when zero and the restricted scan otherwise. | `80:CF2F`, `80:CF34`, `80:CF39` |
| Absolute low WRAM | $1E60 | 2 | Camera Y. The initial private height starts 240 pixels below this coordinate. | `04:D99D`, `04:D9A1`, `04:D9EA` |
| Absolute low WRAM | $1F40 | 2 | Shared integer height. Compare only the low byte of height minus camera Y against the current target. The body compares the full height against body Y. | `04:D9E6`, `04:D9EF`, `04:DA2D`, `07:C2AC`, `07:C2AF` |
| Bank $7F | $CD91 | 1 | Shared command cleared on height initialization. A negative value matters only in movement state. $01 from the summon path does not qualify. | `04:D984`, `04:D9DA`, `04:D9DE`, `07:C352`, `07:C97C` |
| Data bank $06 | $EA09 | 64 | Sixteen four-byte rows containing target byte index, speed byte offset and little-endian post-arrival delay. Row zero selects index 3, offset 2 and delay 180. Delays range from 50 to 480 admitted wait calls. | `04:D9BF`, `04:D9C4`, `04:D9CA`, `04:D9F9` |
| Data bank $06 | $EA49 | 10 | Target offsets in pixels are 160, 144, 128, 112, 96, 88, 80, 72, 64 and 48. Row zero targets 112 pixels below camera Y. | `04:D9FC` |
| Data bank $06 | $EA53 | 6 | Three magnitude words $0200, $0100 and $0040, giving 2, 1 and 0.25 pixels per movement call respectively. | `04:D992`, `04:D9C7` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F764` | `24 D9 04` | encoded | `04:D924` | `80:F763` | Controller for ID $1C. |
| `80:F68B` | `63 F7` | `80` | `80:F763` | `80:D01C` | Offset $38. ID $1C in the program-bank word table. |
| `80:F68B` | `63 F7` | `80` | `80:F763` | `80:D043` | Offset $38. ID $1C in the program-bank word table. |
| `04:D929` | `2F D9` | `04` | `04:D92F` | `04:D926` | Offset $00. Transient variant zero. |
| `04:D92B` | `2F D9` | `04` | `04:D92F` | `04:D926` | Offset $02. Transient variant two. |
| `04:D92D` | `71 D9` | `04` | `04:D971` | `04:D926` | Offset $04. Height schedule. |
| `04:D934` | `38 D9` | `04` | `04:D938` | `04:D931` | Offset $00. Initialize transient. |
| `04:D936` | `61 D9` | `04` | `04:D961` | `04:D931` | Offset $02. Check termination before stepping. |
| `04:D976` | `7C D9` | `04` | `04:D97C` | `04:D973` | Offset $00. Initialize with a one-call countdown. |
| `04:D978` | `AA D9` | `04` | `04:D9AA` | `04:D973` | Offset $02. Decrement and arm the current row. |
| `04:D97A` | `DA D9` | `04` | `04:D9DA` | `04:D973` | Offset $04. Compare and adjust the shared height. |
| `07:C0A5` | `A9 C0` | `07` | `07:C0A9` | `07:C0A2` | Offset $00. Body code contains the three type 1 ID $1C requests. |
| `07:C0AE` | `B4 C0` | `07` | `07:C0B4` | `07:C0AB` | Offset $00. Initial phase. |
| `07:C0B0` | `9F C2` | `07` | `07:C29F` | `07:C0AB` | Offset $02. Active combat consumes the height. |
| `07:C0BB` | `FC C0` | `07` | `07:C0FC` | `07:C0B6` | Offset $02. Wait for readiness and initialize. |
| `07:C0BD` | `B4 C1` | `07` | `07:C1B4` | `07:C0B6` | Offset $04. Run the entry substates. |
| `07:C1C3` | `10 C2` | `07` | `07:C210` | `07:C1B6` | Offset $06. Transient at the body position. |
| `80:CF35` | `2D D0` | `80` | `80:D02D` | `80:CF34` | Restricted scan. |
| `80:CF3A` | `08 D0` | `80` | `80:D008` | `80:CF39` | Normal scan. |
| `04:D95E` | `90 C6 08` | encoded | `08:C690` | `04:D95D` | Initialize sequence. |
| `04:D966` | `5C DB 00` | encoded | `00:DB5C` | `04:D965` | Release transient. |
| `04:D96A` | `73 C6 08` | encoded | `08:C673` | `04:D969` | Step transient. |
| `04:D96E` | `59 D8 00` | encoded | `00:D859` | `04:D96D` | Present transient. |
| `04:D9E1` | `5C DB 00` | encoded | `00:DB5C` | `04:D9E0` | Release height controller on a negative command. |
| `07:C1A0` | `97 DA 00` | encoded | `00:DA97` | `07:C19F` | Height slot allocation. |
| `07:C223` | `97 DA 00` | encoded | `00:DA97` | `07:C222` | Variant zero allocation. |
| `07:C91F` | `94 CA` | `07` | `07:CA94` | `07:C91E` | Offset transient helper. |
| `07:CA95` | `97 DA 00` | encoded | `00:DA97` | `07:CA94` | Variant two allocation. |
| `04:D95B` | `05 EA` | `06` | `06:EA05` | `04:D95A` | Two selector bytes for variants zero and two. |
| `04:D990` | `0A EA` | `06` | `06:EA0A` | `04:D98F` | Initial speed offset. |
| `04:D993` | `53 EA` | `06` | `06:EA53` | `04:D992` | Initial magnitude selected by Y. |
| `04:D9C0` | `0B EA` | `06` | `06:EA0B` | `04:D9BF` | Delay word at offset two of each four-byte row. |
| `04:D9C5` | `0A EA` | `06` | `06:EA0A` | `04:D9C4` | Byte displacement into speed table. |
| `04:D9C8` | `53 EA` | `06` | `06:EA53` | `04:D9C7` | Three 8.8 magnitudes at byte offsets 0, 2 and 4. |
| `04:D9CB` | `09 EA` | `06` | `06:EA09` | `04:D9CA` | Target index for direction selection. |
| `04:D9FA` | `09 EA` | `06` | `06:EA09` | `04:D9F9` | Target index for the active comparison. |
| `04:D9FD` | `49 EA` | `06` | `06:EA49` | `04:D9FC` | Ten target bytes indexed by the first row byte. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:EA09` | `036A09` | `04:D9CA`, `04:D9C4`, `04:D9BF` | 16 | 4 | 1 + 1 + 2 | 64 | DBR $06 and X=4*(+$1E & 15). The first byte indexes the height, the second gives a byte offset in the velocity list and the final word is the hold duration. The 4,180-visit test wraps to row zero. |
| `06:EA49` | `036A49` | `04:D9FC` | 10 | 1 | 1 | 10 | DBR $06. All ten target IDs occur in the 16 rows. Motion reads the selected byte before comparing with the published relative height. |
| `06:EA53` | `036A53` | `04:D9C7` | 3 | 2 | 2 | 6 | DBR $06. Row speed offsets 0, 2, 4 select 512, 256, 64 units of 1/256 pixel. Direction follows the target ID comparison. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D008

Normal scan of forty $20-byte records.

```asm
; Source    M   X   Instruction       Interpretation
80:D008   8   8   REP #$20
80:D00A  16   8   LDA #$1818
80:D00D  16   8   TCD               ; Use the slot address as the direct page.
80:D00E  16   8   SEP #$30          ; Byte accumulator and indexes for the handler.
80:D010   8   8   LDA $00
80:D012   8   8   BEQ $80:D01F      ; Skip an empty header.
80:D014   8   8   LDA #$80
80:D016   8   8   TRB $0E           ; Clear the presentation request bit.
80:D018   8   8   LDA $0A           ; Double the type 1 ID.
80:D01A   8   8   ASL A
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; Use a bank-$80 word and return to the scan.
80:D01F   8   8   REP #$21
80:D021  16   8   TDC
80:D022  16   8   ADC #$0020
80:D025  16   8   CMP #$1D18        ; Exclusive upper bound $1D18.
80:D028  16   8   BCC $80:D00D
80:D02A  16   8   SEP #$30
80:D02C   8   8   RTS
```

### 80:D02D

Restricted scan requires a negative header for an update.

```asm
; Source    M   X   Instruction       Interpretation
80:D02D   8   8   REP #$20
80:D02F  16   8   LDA #$1818
80:D032  16   8   TCD
80:D033  16   8   SEP #$30
80:D035   8   8   LDA $00
80:D037   8   8   BEQ $80:D050      ; Skip empty slots.
80:D039   8   8   BPL $80:D048      ; Positive activation by Bubble Crab bypasses the update here.
80:D03B   8   8   LDA #$80
80:D03D   8   8   TRB $0E
80:D03F   8   8   LDA $0A
80:D041   8   8   ASL A
80:D042   8   8   TAX
80:D043   8   8   JSR ($F653,X)     ; A negative header dispatches through the same table.
80:D046   8   8   BRA $80:D050
```

### 80:D048

Restricted presentation and loop progression.

```asm
; Source    M   X   Instruction       Interpretation
80:D048   8   8   LDA $0E
80:D04A   8   8   BPL $80:D050      ; Skip if +$0E lacks the presentation bit.
80:D04C   8   8   JSL $00D859       ; Present without advancing the state.
80:D050   8   8   REP #$21
80:D052  16   8   TDC
80:D053  16   8   ADC #$0020        ; Next record.
80:D056  16   8   CMP #$1D18
80:D059  16   8   BCC $80:D032      ; Repeat up to the exclusive bound.
80:D05B  16   8   SEP #$30
80:D05D   8   8   RTS
```

### 80:F763

Program-bank bridge for ID $1C.

```asm
; Source    M   X   Instruction       Interpretation
80:F763   8   8   JSL $04D924       ; Enter the assigned controller by long call with its record in D.
80:F767   8   8   RTS               ; Return to the slot loop.
```

### 04:D924

Three variant words in the program bank.

```asm
; Source    M   X   Instruction       Interpretation
04:D924   8   8   LDX $0B           ; Use the variant directly as a byte offset.
04:D926   8   8   JMP ($D929,X)     ; Offsets zero and two alias. Four has its own state machine.
```

### 04:D92F

Two-state transient selector.

```asm
; Source    M   X   Instruction       Interpretation
04:D92F   8   8   LDX $01           ; Read routine as a byte.
04:D931   8   8   JMP ($D934,X)     ; Index a local word by the routine offset.
```

### 04:D938

Initialize either transient and tail-call the sequence selector.

```asm
; Source    M   X   Instruction       Interpretation
04:D938   8   8   LDA #$02
04:D93A   8   8   STA $01           ; Next call tests the terminal flag.
04:D93C   8   8   LDA $7F8231
04:D940   8   8   STA $18           ; Cache the shared index.
04:D942   8   8   LDA $03
04:D944   8   8   ASL A
04:D945   8   8   CLC
04:D946   8   8   ADC $7F8331       ; Combine twice the producer-supplied +$03 byte with the shared base.
04:D94A   8   8   ORA #$10
04:D94C   8   8   STA $11           ; Force attribute bit 4.
04:D94E   8   8   LDA #$00
04:D950   8   8   STA $12
04:D952   8   8   LDA #$33
04:D954   8   8   STA $16           ; Select group $33.
04:D956   8   8   LDA $0B
04:D958   8   8   LSR A             ; Convert variant offsets zero and two into indices zero and one.
04:D959   8   8   TAX
04:D95A   8   8   LDA $EA05,X       ; DBR $06 gives respective selectors $15 and $16.
04:D95D   8   8   JML $08C690       ; Tail call returns directly to the bridge.
```

### 04:D961

Retire on a preexisting terminal marker.

```asm
; Source    M   X   Instruction       Interpretation
04:D961   8   8   LDA $0F
04:D963   8   8   BPL $04:D969      ; Nonterminal frames enter the step path.
04:D965   8   8   JML $00DB5C       ; Clear this slot before any further presentation.
```

### 04:D969

Step and present a transient.

```asm
; Source    M   X   Instruction       Interpretation
04:D969   8   8   JSL $08C673       ; A terminal marker produced here is checked on the next admitted update.
04:D96D   8   8   JML $00D859       ; Present the stepped state.
```

### 04:D971

State selector for the height schedule.

```asm
; Source    M   X   Instruction       Interpretation
04:D971   8   8   LDX $01           ; Use the independent routine byte.
04:D973   8   8   JMP ($D976,X)     ; Three words correspond to offsets zero, two and four.
```

### 04:D97C

Initialize a private coordinate and fall straight into the wait.

```asm
; Source    M   X   Instruction       Interpretation
04:D97C   8   8   LDA #$02
04:D97E   8   8   STA $01           ; Select the wait state.
04:D980   8   8   STZ $1E           ; Start at row zero.
04:D982   8   8   LDA #$00
04:D984   8   8   STA $7FCD91       ; Clear the shared command byte.
04:D988   8   8   REP #$20
04:D98A  16   8   LDA #$0001
04:D98D  16   8   STA $1A           ; Initialize the word countdown to one.
04:D98F  16   8   LDY $EA0A         ; First speed offset is read with an 8-bit Y register.
04:D992  16   8   LDA $EA53,Y
04:D995  16   8   EOR #$FFFF
04:D998  16   8   INC A
04:D999  16   8   STA $1C           ; The provisional negated speed is overwritten by the first wait expiry.
04:D99B  16   8   STZ $07           ; Zero the fractional byte and low integer byte.
04:D99D  16   8   LDA $1E60
04:D9A0  16   8   CLC
04:D9A1  16   8   ADC #$00F0
04:D9A4  16   8   STA $08           ; Initialize integer Y to $1E60 plus 240 without yet writing $1F40.
04:D9A6  16   8   SEP #$20
04:D9A8   8   8   STZ $1F           ; Previous height index starts at zero.
```

### 04:D9AA

Decrement the wait and arm one row when it expires.

```asm
; Source    M   X   Instruction       Interpretation
04:D9AA   8   8   REP #$20
04:D9AC  16   8   DEC $1A           ; Predecrement a 16-bit countdown. Initial entry reaches zero immediately.
04:D9AE  16   8   SEP #$20
04:D9B0   8   8   BNE $04:D9D9      ; SEP leaves Z unchanged. A nonzero count returns without testing the command byte.
04:D9B2   8   8   LDA #$04
04:D9B4   8   8   STA $01           ; Schedule movement for the following update.
04:D9B6   8   8   LDA $1E
04:D9B8   8   8   AND #$0F          ; Wrap the row number to 0 through 15 and multiply by four.
04:D9BA   8   8   ASL A
04:D9BB   8   8   ASL A
04:D9BC   8   8   TAX
04:D9BD   8   8   REP #$20
04:D9BF  16   8   LDA $EA0B,X       ; Fetch the delay to use after this target is reached.
04:D9C2  16   8   STA $1A
04:D9C4  16   8   LDY $EA0A,X       ; Read the byte offset into the speed words.
04:D9C7  16   8   LDA $EA53,Y       ; Fetch an unsigned magnitude.
04:D9CA  16   8   LDY $EA09,X
04:D9CD  16   8   CPY $1F           ; Compare the new target index with the last one using byte Y.
04:D9CF  16   8   BPL $04:D9D5      ; Keep the positive magnitude when the new index is at least the previous one in this range.
04:D9D1  16   8   EOR #$FFFF        ; Otherwise negate the magnitude. The movement path subtracts this word.
04:D9D4  16   8   INC A
04:D9D5  16   8   STA $1C           ; Save the signed velocity operand.
04:D9D7  16   8   SEP #$20
04:D9D9   8   8   RTL
```

### 04:D9DA

Command check is specific to the moving state.

```asm
; Source    M   X   Instruction       Interpretation
04:D9DA   8   8   LDA $7FCD91
04:D9DE   8   8   BPL $04:D9E4      ; Bit 7 clear includes $01. Continue normally.
04:D9E0   8   8   JML $00DB5C       ; Bit 7 set retires without restoring the prior height.
```

### 04:D9E4

Compare the shared relative coordinate before moving.

```asm
; Source    M   X   Instruction       Interpretation
04:D9E4   8   8   REP #$20
04:D9E6  16   8   LDA $1F40         ; Read the published coordinate rather than the private one.
04:D9E9  16   8   SEC
04:D9EA  16   8   SBC $1E60
04:D9ED  16   8   SEP #$20
04:D9EF   8   8   STA $0000         ; Retain only the low byte after subtracting camera Y.
04:D9F2   8   8   LDA $1E
04:D9F4   8   8   AND #$0F          ; Look up the same row as in the wait handler.
04:D9F6   8   8   ASL A
04:D9F7   8   8   ASL A
04:D9F8   8   8   TAX
04:D9F9   8   8   LDY $EA09,X       ; Byte zero gives the target index.
04:D9FC   8   8   LDA $EA49,Y       ; Fetch the screen-relative target from ten bytes.
04:D9FF   8   8   CMP $0000
04:DA02   8   8   BNE $04:DA0D      ; Only exact low-byte equality completes the row. Crossing a target is insufficient.
04:DA04   8   8   INC $1E           ; Advance the byte counter. Only its low nibble selects rows.
04:DA06   8   8   STY $1F           ; Remember the target index just reached.
04:DA08   8   8   LDA #$02
04:DA0A   8   8   STA $01           ; Return to waiting with the existing countdown and no coordinate write.
04:DA0C   8   8   RTL
```

### 04:DA0D

Subtract a signed 8.8 operand from a 24-bit private coordinate.

```asm
; Source    M   X   Instruction       Interpretation
04:DA0D   8   8   REP #$20
04:DA0F  16   8   LDA $07
04:DA11  16   8   SEC
04:DA12  16   8   SBC $1C           ; Subtract from fraction and low integer byte.
04:DA14  16   8   STA $07
04:DA16  16   8   SEP #$20
04:DA18   8   8   STZ $0000         ; Prepare a zero extension while preserving the borrow.
04:DA1B   8   8   BIT $1D
04:DA1D   8   8   BPL $04:DA22      ; Negative velocity requires an extension of $FF.
04:DA1F   8   8   DEC $0000
04:DA22   8   8   LDA $09
04:DA24   8   8   SBC $0000         ; Apply extension and borrow to the high byte.
04:DA27   8   8   STA $09
04:DA29   8   8   REP #$20
04:DA2B  16   8   LDA $08
04:DA2D  16   8   STA $1F40         ; Publish the new integer coordinate for the boss and next comparison.
04:DA30  16   8   SEP #$20
04:DA32   8   8   RTL
```

### 00:DB5C

Release without clearing the entire slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20
00:DB5E  16   8   STZ $00           ; Clear occupancy and state.
00:DB60  16   8   STZ $02           ; Clear auxiliary bytes.
00:DB62  16   8   STZ $0E           ; Clear presentation and terminal flags.
00:DB64  16   8   SEP #$20
00:DB66   8   8   RTL
```

### 00:DA97

Find the first free type 1 slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8   8   REP #$30
00:DA99  16  16   LDX #$1818        ; Start at $1818.
00:DA9C  16  16   LDA $0000,X
00:DA9F  16  16   BEQ $00:DAFF      ; Require the full header word to be zero.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Advance by 32 bytes.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18
00:DAAA  16  16   BCC $00:DA9C      ; Stop before $1D18.
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; Return A equal to one with Z clear on exhaustion. X stays wide.
00:DAB0   8  16   RTL
```

### 00:DAFF

Allocation success leaves the slot unclaimed.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Force byte A and set Z, preserving 16-bit X for the caller.
00:DB01   8  16   RTL
```

### 80:CF2F

Scheduler chooses the restricted path when $1F29 is nonzero.

```asm
; Source    M   X   Instruction       Interpretation
80:CF2F   8   8   LDX $1F29         ; Read the type 1 hold.
80:CF32   8   8   BEQ $80:CF39      ; Zero selects the normal pass.
80:CF34   8   8   JSR $D02D         ; Call the restricted pass.
80:CF37   8   8   BRA $80:CF3C
```

### 80:CF39

Normal update path.

```asm
; Source    M   X   Instruction       Interpretation
80:CF39   8   8   JSR $D008         ; Call the normal scan.
```

### 07:C09D

Bubble Crab role dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:C09D   8   8   LDA $0B
07:C09F   8   8   AND #$7F          ; Remove bit 7 before choosing the role.
07:C0A1   8   8   TAX
07:C0A2   8   8   JMP ($C0A5,X)     ; Follow the body word for role zero.
```

### 07:C0A9

Body lifetime dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:C0A9   8   8   LDX $01
07:C0AB   8   8   JMP ($C0AE,X)     ; Follow the entry phase for lifetime offset zero.
```

### 07:C0B4

Body entry phase dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:C0B4   8   8   LDX $02
07:C0B6   8   8   JMP ($C0B9,X)     ; Offset two creates the height slot. Offset four runs the entry sequence.
```

### 07:C0FB

Busy return.

```asm
; Source    M   X   Instruction       Interpretation
07:C0FB   8   8   RTL               ; Skip initialization while $0040 is nonzero.
```

### 07:C0FC

Start of the body initialization path.

```asm
; Source    M   X   Instruction       Interpretation
07:C0FC   8   8   LDA $0040
07:C0FF   8   8   BNE $07:C0FB      ; Busy returns before the spawn.
07:C101   8   8   JSL $00DA22       ; Initialize the body through a shared routine.
07:C105   8   8   STZ $01
07:C107   8   8   LDA #$04
07:C109   8   8   STA $02           ; Advance to phase four before attempting the small-slot allocation.
07:C10B   8   8   STZ $03           ; Start its substate at zero.
```

### 07:C183

An earlier allocation uses a distinct actor pool.

```asm
; Source    M   X   Instruction       Interpretation
07:C183   8   8   JSL $00DAE5       ; Return with byte A and word X for the preceding linked actor.
```

### 07:C187

Direct creation of ID $1C variant $04.

```asm
; Source    M   X   Instruction       Interpretation
07:C187   8  16   INC $0000,X
07:C18A   8  16   LDA #$1E
07:C18C   8  16   STA $000A,X       ; ID $1E belongs to the other allocation.
07:C18F   8  16   LDA #$02
07:C191   8  16   STA $000B,X
07:C194   8  16   REP #$20
07:C196  16  16   TDC
07:C197  16  16   STA $000033,X
07:C19B  16  16   SEP #$20
07:C19D   8  16   STX $31           ; Only the preceding actor address is retained in +$31.
07:C19F   8  16   JSL $00DA97       ; Request an independent small slot.
07:C1A3   8  16   BNE $07:C1B2      ; Failure skips initialization and still enters the body substate dispatcher.
07:C1A5   8  16   INC $0000,X       ; Increment a zero header to one.
07:C1A8   8  16   LDA #$1C
07:C1AA   8  16   STA $000A,X       ; Write the type 1 ID.
07:C1AD   8  16   LDA #$04
07:C1AF   8  16   STA $000B,X       ; Select the height controller. No coordinates are copied here.
07:C1B2   8  16   SEP #$10          ; Restore byte indexing.
```

### 07:C1B4

Body entry substate call.

```asm
; Source    M   X   Instruction       Interpretation
07:C1B4   8   8   LDX $03
07:C1B6   8   8   JSR ($C1BD,X)     ; Substate six reaches the direct transient request.
07:C1B9   8   8   JML $00D859       ; Normal continuation presents the body.
```

### 07:C210

Request the zero variant after a body sequence finishes.

```asm
; Source    M   X   Instruction       Interpretation
07:C210   8   8   LDA $0F
07:C212   8   8   BPL $07:C244      ; Without a terminal marker, just step the body.
07:C214   8   8   LDA #$08
07:C216   8   8   STA $03           ; Advance the substate before allocation.
07:C218   8   8   LDA #$50
07:C21A   8   8   STA $34           ; Load the following body delay.
07:C21C   8   8   LDA #$75
07:C21E   8   8   JSL $00851E
07:C222   8   8   JSL $00DA97       ; Allocator returns X at 16 bits.
```

### 07:C226

Conditional transient initialization.

```asm
; Source    M   X   Instruction       Interpretation
07:C226   8  16   BNE $07:C242      ; Failure converges at the width reset without retrying the request here.
07:C228   8  16   INC $0000,X       ; Mark the record live.
07:C22B   8  16   LDA #$1C
07:C22D   8  16   STA $000A,X       ; Use ID $1C.
07:C230   8  16   STZ $000B,X       ; Variant zero.
07:C233   8  16   STZ $0002,X       ; Clear child +$02. This byte store does not initialize +$03.
07:C236   8  16   REP #$20
07:C238  16  16   LDA $05
07:C23A  16  16   STA $0005,X       ; Copy body X.
07:C23D  16  16   LDA $08
07:C23F  16  16   STA $0008,X       ; Copy body Y.
```

### 07:C242

Continue after either allocation outcome.

```asm
; Source    M   X   Instruction       Interpretation
07:C242  16  16   SEP #$30          ; Normalize widths on both branches.
07:C244   8   8   JSL $08C673       ; Advance the body sequence.
07:C248   8   8   RTS
```

### 07:C8FF

An additional producer prepares variant two at an offset.

```asm
; Source    M   X   Instruction       Interpretation
07:C8FF   8   8   LDA $09CC
07:C902   8   8   AND #$0F          ; Only a zero low nibble of $09CC reaches this request.
07:C904   8   8   BNE $07:C95E
07:C906   8   8   LDA #$02
07:C908   8   8   STA $0000         ; Use variant two and the same value for the auxiliary byte.
07:C90B   8   8   STA $0006
07:C90E   8   8   REP #$20
07:C910  16   8   LDA #$FFFC        ; Prepare signed X displacement -4.
07:C913  16   8   STA $0002
07:C916  16   8   LDA #$FFF0        ; Prepare signed Y displacement -16.
07:C919  16   8   STA $0004
07:C91C  16   8   SEP #$20
07:C91E   8   8   JSR $CA94         ; Try to spawn the offset transient.
```

### 07:CA94

Offset transient allocation.

```asm
; Source    M   X   Instruction       Interpretation
07:CA94   8   8   JSL $00DA97       ; Obtain a small slot in 16-bit X.
```

### 07:CA98

Initialize variant two from scratch after a successful request.

```asm
; Source    M   X   Instruction       Interpretation
07:CA98   8  16   BNE $07:CAC6      ; Failure skips every child write.
07:CA9A   8  16   INC $0000,X
07:CA9D   8  16   LDA #$1C
07:CA9F   8  16   STA $000A,X       ; Write the shared ID.
07:CAA2   8  16   LDA $0000
07:CAA5   8  16   STA $000B,X       ; Variant from absolute $0000.
07:CAA8   8  16   STZ $0002,X
07:CAAB   8  16   REP #$21
07:CAAD  16  16   LDA $05
07:CAAF  16  16   ADC $0002
07:CAB2  16  16   STA $0005,X       ; Add the supplied X displacement.
07:CAB5  16  16   LDA $08
07:CAB7  16  16   CLC
07:CAB8  16  16   ADC $0004
07:CABB  16  16   STA $0008,X       ; Add the supplied Y displacement.
07:CABE  16  16   SEP #$20
07:CAC0   8  16   LDA $0006
07:CAC3   8  16   STA $0003,X       ; Copy absolute $0006 to the auxiliary byte used at $04D942.
07:CAC6   8  16   SEP #$10          ; Restore byte X on both outcomes.
07:CAC8   8   8   RTS
```

### 07:C2A8

Body reads the shared height after the combat substate returns.

```asm
; Source    M   X   Instruction       Interpretation
07:C2A8   8   8   REP #$20
07:C2AA  16   8   LDX #$60          ; Default to $60.
07:C2AC  16   8   LDA $1F40         ; Read the same integer word published by the child.
07:C2AF  16   8   CMP $08
07:C2B1  16   8   BPL $07:C2B5      ; Keep $60 if the comparison result has bit 15 clear.
07:C2B3  16   8   LDX #$30
07:C2B5  16   8   STX $37           ; Otherwise the value written to the body is $30.
```

### 07:C350

One body path sets the sign bit.

```asm
; Source    M   X   Instruction       Interpretation
07:C350   8   8   LDA #$FF
07:C352   8   8   STA $7FCD91       ; Write $FF. A moving variant four can now retire.
```

### 07:C970

Summon setup writes a different command.

```asm
; Source    M   X   Instruction       Interpretation
07:C970   8   8   LDA #$0A
07:C972   8   8   STA $3B
07:C974   8   8   LDA #$0F
07:C976   8   8   JSL $08C690
07:C97A   8   8   LDA #$01          ; Command one has a clear sign bit.
07:C97C   8   8   STA $7FCD91       ; This value alone cannot take the height controller release branch.
```

## Sources

- `docs/parity/native-code/x2/x2-bubble-crab.md`
- `docs/parity/native-code/x2/x2-service-04b2eb.md`
- `docs/parity/native-code/x2/x2-event-09.md`
- `docs/parity/native-code/x2/x2-service-08ba64.md`
- `docs/parity/native-code/x2/x2-pool-f653-20.md`
- `XSharp.Bosses.X2/BubbleCrab.cs`
- `XSharp.Bosses.X2/Controllers/BubbleCrabWater.cs`
- `tools/parity/test_x2_water.py`

## Open questions

- The table values use DBR $06 as in the local X2 catalog. A bank setup exists at $008038, but the complete register history from startup to each call was not traced. The two jump tables and the role table use the program bank independently.
- With camera Y=1024, shared $1F40=0 and entry counted as visit 0, the local integer starts at 1264 and $1F40 stays zero. Visit 1 publishes 1263. Visit 128 publishes 1136 and visit 129 starts the 180-visit hold. Visit 309 arms the next move. The fifth target retains fraction $C0 at visit 942. The last hold starts at 3939, then visit 4179 reuses the first row while the unmasked index is 16. These are dispatch visits. Pauses, camera changes and other writers can change elapsed frames.
- Order and teardown. $00:D008 visits small slots in ascending order. With the writer at $1818 and reader at $1838 a new height reaches BG3 on the same pass. Reversing those slots delays it by one pass. In the signed-stop test, $7F:CD91=$80/$FF during a hold leaves the slot live until the next motion call, then $00:DB5C clears it without removing the published line. $01/$7F continue motion. No complete stage route is assumed.
- Engine comparison. BubbleCrabWater.Start exposes the local camera+240 and Advance compares its own low relative byte. $04:D9E6 instead reads the shared word. If camera Y=1024 and $1F40 is already 1136 or 1392 at creation, both have low relative byte 112. The first ROM motion visit immediately enters a hold at local 1264 without a write. The C# expression using local 1264 gives 240 and moves to 1263. $1F40=0,1135,1137 all permit that move in the probe. A conflicting entry value during real gameplay remains unconfirmed.
- The earlier actor allocation at $07C183 is a separate pool with no visible failure check before actor writes. No conclusion about runtime exhaustion of that pool follows from the checked small-slot failure branches.
