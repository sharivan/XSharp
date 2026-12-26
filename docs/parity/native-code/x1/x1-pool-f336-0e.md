# X1 — Stage 05 platform group and two closed movement paths

No type 0 placement with ID $0E appears in the X1 extraction. The stage 05 crossing logic creates these 48-byte records dynamically. Six follow a rectangle and four follow a five-leg circuit. The parameter selects an initial segment, position and remaining distance. Each movement visit translates first, decrements the segment count next and reaches the visibility gate even when changing direction. A complete rectangle takes 1152 movement visits. The route with a diagonal takes 704. These are per-controller counts, independent of the stage scheduler. The ROM probe now starts at $81:F91A on both sides of all five actual gates, stage 05 events 5, 6, 7, 8 and 32. At the low gate, X=255→256 allocates ten slots. At the high gate, X=944→943 does so. At full capacity the parameters in ascending slot order are $89,$88,$87,$86,5,4,3,2,1,0. The real $80:D2F4 pass visits the ten controllers at $83:EFFE in that order. All 11,520 movement samples, including the second lap prefix of each five-leg route, agree with the packaged airport_circuit fields. test_x1_platform_contacts executes the two calls beginning at $83:F11B with a standing player box installed by the idle initializer. Platform +$20 selects $86:DAAD then $86:DAB1 (file $035AAD..035AB4, four bytes per descriptor). At the upper inclusive edge, $84:AB77 can establish support at player Y=-32 relative to the platform and horizontal separation up to 21. The independent $84:AB4C can publish $0BD4.7 at horizontal separation up to 29 inside its own vertical interval. The earlier check resolves equal penetrations vertically and limits correction to eight integer pixels. A saved rider first receives the integer displacement unless $0BD3 or $0BD4 has bit two set. The packaged airport_circuit point uses Y offset −13 and half height 5. Its nominal top is one pixel below the primary ROM top.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Platform record at D | +$01 | 1 | Even byte offset into the primary jump table. Zero initializes, two and four choose different paths. | `83:EFFE`, `83:F04D` |
| Platform record at D | +$02 | 1 | Even segment offset read by byte X. On the five-leg route the two increments span +$02 and +$03. Valid offsets zero through eight do not carry into the neighboring byte. | `83:F025`, `83:F052`, `83:F085`, `83:F09A`, `83:F0B2`, `83:F0CB`, `83:F0DF`, `83:F0F3`, `83:F109` |
| Platform record at D | +$05 | 2 | World X in whole coordinate units. Diagonal legs update X and Y before the test. | `83:F031`, `83:F069`, `83:F077`, `83:F0C0`, `83:F0D9`, `83:F101` |
| Platform record at D | +$08 | 2 | World Y. A decrement moves upward. | `83:F036`, `83:F062`, `83:F070`, `83:F0AC`, `83:F0C5`, `83:F0ED` |
| Platform record at D | +$11 | 1 | Cached byte sourced from $7F:835A. | `83:F013`, `83:F017` |
| Platform record at D | +$12 | 1 | Display control initialized to four. | `83:F01B` |
| Platform record at D | +$16 | 1 | Display index initialized to $5B. | `83:F00B` |
| Platform record at D | +$18 | 1 | Cached byte sourced from $7F:825A. | `83:F00D`, `83:F011` |
| Platform record at D | +$20 | 2 | Shared helper offset, written twice in succession. | `83:F11E`, `83:F120`, `83:F127`, `83:F129` |
| Platform record at D | +$29 | 2 | Remaining movement visits. A zero result after decrement selects a new leg and initializes its full duration. | `83:F03B`, `83:F079`, `83:F093`, `83:F0AE`, `83:F0C7`, `83:F0DB`, `83:F0EF`, `83:F103`, `83:F10E` |
| Platform record at D | +$2C | 1 | Prior support latch cleared at setup. The first contact pass reads it before clearing and testing again. | `83:F02A`, `84:AB7A`, `84:ABA4` |
| ROM bank $86 | $DAB5 | 10 | One segment byte per ordinal. Rows zero through five start at 0, 0, 0, 4, 4, 4. Rows six through nine start at 0, 2, 6, 8. | `83:F022`, `84:ABF0` |
| ROM bank $86 | $DABF | 20 | Ten little-endian initial X coordinates, indexed by twice the ordinal. | `83:F02E` |
| ROM bank $86 | $DAD3 | 20 | Ten little-endian initial Y coordinates. | `83:F033` |
| ROM bank $86 | $DAE7 | 20 | Ten initial counts. The rectangle rows use 512, 320 and 128 twice. The second path seeds 96, 48, 160 and 176 visits. | `83:F038` |
| Platform record at D | +$22 | 2 | Previous X saved at normal dispatch, used when carrying the player. | `80:D348`, `84:AB8D` |
| Platform record at D | +$24 | 2 | Previous Y used for vertical carry. | `80:D34C`, `84:AB99` |
| Low WRAM | $1E4D | 2 | Camera X used to gate the two contact passes. | `82:8073` |
| Low WRAM | $1E50 | 2 | Camera Y used after the horizontal test passes. | `82:8082` |
| Low WRAM | $0BAD | 2 | Player X. The carry pass adds the platform X delta. | `84:AB90`, `84:AB93` |
| Low WRAM | $0BB0 | 2 | Player Y. The carry pass adds the platform Y delta. | `84:AB9C`, `84:AB9F` |
| Low WRAM | $0BD3 | 2 | Two status bytes. The OR of both bytes gates the prior carry via bit two. The second contact pass checks the high byte independently. | `84:AB7E`, `84:AB81`, `84:AB84`, `84:AB51`, `84:AB66` |
| Platform record at D | +$00 | 1 | Live flag. The creation and removal scans test a word including phase. The normal scheduler tests the low byte only. | `81:FABA`, `82:82BE`, `81:FAE1`, `80:D2FC`, `81:FAA3` |
| Platform record at D | +$0A | 1 | Directory ID $0E. One match suppresses a whole new group, including replacement of skipped rows after partial allocation. | `81:FAE6`, `81:FABF`, `81:FA98`, `80:D354` |
| Platform record at D | +$0B | 1 | Low nibble selects the row. Creation assigns $89 through $86 then $05 through $00. Bit seven is the route flag. | `81:FAEE`, `81:FAF0`, `83:F01D`, `83:F047` |
| Platform record at D | +$0E | 1 | The normal dispatcher clears bit seven. The final clipping failure clears the entire byte. | `80:D352`, `82:80D6` |
| ROM bank $86 | $DAAD | 4 | First rectangle selected through +$20. Index two contributes $0F to the sum in the shared overlap code. | `83:F11B`, `83:F11E`, `84:9C47`, `84:9C4E` |
| ROM bank $86 | $DAB1 | 4 | Second rectangle through the same field, with $17 at index two. | `83:F124`, `83:F127`, `84:9C47`, `84:9C4E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F3A3` | `FE EF 83` | encoded | `83:EFFE` | `80:F3A2` | Long operand identifying the assigned actor entry. |
| `80:F352` | `A2 F3` | `80` | `80:F3A2` | `80:D358` | Directory ID $0E uses a two-byte slot in program bank $80. |
| `83:F003` | `09 F0` | `83` | `83:F009` | `83:F000` | Even byte offset 0 selects initialize. |
| `83:F005` | `50 F0` | `83` | `83:F050` | `83:F000` | Even byte offset 2 selects rectangle. |
| `83:F007` | `98 F0` | `83` | `83:F098` | `83:F000` | Even byte offset 4 selects five legs. |
| `83:F057` | `5F F0` | `83` | `83:F05F` | `83:F054` | Even byte offset 0 selects up. |
| `83:F059` | `66 F0` | `83` | `83:F066` | `83:F054` | Even byte offset 2 selects right. |
| `83:F05B` | `6D F0` | `83` | `83:F06D` | `83:F054` | Even byte offset 4 selects down. |
| `83:F05D` | `74 F0` | `83` | `83:F074` | `83:F054` | Even byte offset 6 selects left. |
| `83:F09F` | `A9 F0` | `83` | `83:F0A9` | `83:F09C` | Even byte offset 0 selects up. |
| `83:F0A1` | `BD F0` | `83` | `83:F0BD` | `83:F09C` | Even byte offset 2 selects up and right. |
| `83:F0A3` | `D6 F0` | `83` | `83:F0D6` | `83:F09C` | Even byte offset 4 selects right. |
| `83:F0A5` | `EA F0` | `83` | `83:F0EA` | `83:F09C` | Even byte offset 6 selects down. |
| `83:F0A7` | `FE F0` | `83` | `83:F0FE` | `83:F09C` | Even byte offset 8 selects left. |
| `83:F042` | `07 8F 84` | encoded | `84:8F07` | `83:F041` | Initialize animation. |
| `83:F096` | `10 F1` | `83` | `83:F110` | `83:F095` | Post-rectangle processing. |
| `83:F113` | `6E 80 82` | encoded | `82:806E` | `83:F112` | Shared position test. |
| `83:F121` | `77 AB 84` | encoded | `84:AB77` | `83:F120` | First contact pass. |
| `83:F12A` | `4C AB 84` | encoded | `84:AB4C` | `83:F129` | Second contact pass. |
| `83:F130` | `EA 8E 84` | encoded | `84:8EEA` | `83:F12F` | Advance display state. |
| `83:F134` | `B4 80 82` | encoded | `82:80B4` | `83:F133` | Final tail transfer. |
| `80:D301` | `44 D3` | `80` | `80:D344` | `80:D300` | Normal slot dispatch with saved position. |
| `84:ABB3` | `0E 9C 84` | encoded | `84:9C0E` | `84:ABB2` | First overlap test against the player. |
| `84:AB5A` | `0E 9C 84` | encoded | `84:9C0E` | `84:AB59` | Second overlap test against the same player. |
| `81:FADC` | `B9 82 82` | encoded | `82:82B9` | `81:FADB` | Allocate from the same 48-byte pool scanned by the scheduler. |
| `83:F11C` | `AD DA` | `86` | `86:DAAD` | `83:F11B` | Primary contact and carry via platform +$20. |
| `83:F125` | `B1 DA` | `86` | `86:DAB1` | `83:F124` | Secondary status check via platform +$20. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:DAB5` | `035AB5` | `83:F022` | 10 | 1 | 1 | 10 | Initial direction byte. The ten stored parameters select rows 9 through 0 after AND #$0F. The high bit instead picks primary phase 4 or 2. |
| `86:DABF` | `035ABF` | `83:F02E` | 10 | 2 | 2 | 20 | Starting X word at +$05 after doubling the ordinal. |
| `86:DAD3` | `035AD3` | `83:F033` | 10 | 2 | 2 | 20 | Starting Y word at +$08. The two integer stores leave fraction bytes +$04 and +$07 intact. |
| `86:DAE7` | `035AE7` | `83:F038` | 10 | 2 | 2 | 20 | Initial segment distance at +$29. Decrement after moving. Integer X and Y change without writing their fraction bytes. |
| `86:DAAD` | `035AAD` | `84:9C80`, `84:9C4E`, `84:9C59` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `86:0000`, first byte index 55981. Center offsets (0, -13), half extents (15, 6). Used by $84:AB77 for displacement and support. M16 reads both offsets. The second byte is also read separately at $84:9CCE. |
| `86:DAB1` | `035AB1` | `84:9C80`, `84:9C4E`, `84:9C59` | 1 | 4 | 2 + 1 + 1 | 4 | Operand `86:0000`, first byte index 55985. Center offsets (0, -13), half extents (23, 5). Used by $84:AB4C for the second status check. M16 reads both offsets. The second byte is also read separately at $84:9CCE. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D354

Select one handler from the type 0 directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D354   8   8   LDA $0A           ; Load active item ID.
80:D356   8   8   ASL A             ; Double to a byte offset.
80:D357   8   8   TAX
80:D358   8   8   JMP ($F336,X)     ; Slot $80:F352 selects the bridge for $0E.
```

### 80:F3A2

Same-bank trampoline to the assigned controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F3A2   8   8   JSL $83EFFE       ; Enter the banked controller with the current record in D.
80:F3A6   8   8   RTS               ; Return to the dispatch caller.
```

### 83:EFFE

Dispatch on the even primary phase in D.

```asm
; Source    M   X   Instruction       Interpretation
83:EFFE   8   8   LDX $01           ; Use the phase as a byte offset.
83:F000   8   8   JMP ($F003,X)     ; The indexed jump reads a bank-$83 word.
```

### 83:F009

Initialize the display fields and choose one of ten path seeds.

```asm
; Source    M   X   Instruction       Interpretation
83:F009   8   8   LDA #$5B
83:F00B   8   8   STA $16           ; Set the display index.
83:F00D   8   8   LDA $7F825A
83:F011   8   8   STA $18           ; Cache a byte from $7F:825A.
83:F013   8   8   LDA $7F835A
83:F017   8   8   STA $11           ; Cache its companion from $7F:835A.
83:F019   8   8   LDA #$04
83:F01B   8   8   STA $12           ; Set the local display control byte.
83:F01D   8   8   LDA $0B
83:F01F   8   8   AND #$0F          ; Restrict to the low nibble. No ten-row range check appears here.
83:F021   8   8   TAX
83:F022   8   8   LDA $DAB5,X       ; Read the initial segment offset, one byte per row.
83:F025   8   8   STA $02           ; Install the segment.
83:F027   8   8   TXA
83:F028   8   8   ASL A             ; Convert the same row to a word displacement.
83:F029   8   8   TAX
83:F02A   8   8   STZ $2C           ; Clear the local auxiliary byte.
```

### 83:F02C

Read three parallel ten-word columns with DBR $86.

```asm
; Source    M   X   Instruction       Interpretation
83:F02C   8   8   REP #$20          ; Only A widens. X is the doubled ordinal.
83:F02E  16   8   LDA $DABF,X
83:F031  16   8   STA $05           ; Set world X.
83:F033  16   8   LDA $DAD3,X
83:F036  16   8   STA $08           ; Set world Y.
83:F038  16   8   LDA $DAE7,X
83:F03B  16   8   STA $29           ; Set the initial count. The first segment can be partial.
```

### 83:F03D

Set the animation and leave movement for a later dispatch.

```asm
; Source    M   X   Instruction       Interpretation
83:F03D  16   8   SEP #$20
83:F03F   8   8   LDA #$00
83:F041   8   8   JSL $848F07       ; Initialize animation zero.
83:F045   8   8   LDA #$02
83:F047   8   8   LDX $0B           ; Read the original parameter with its flag intact.
83:F049   8   8   BPL $83:F04D      ; Nonnegative selects phase two.
83:F04B   8   8   LDA #$04          ; Negative selects phase four.
83:F04D   8   8   STA $01           ; Store exactly one phase byte.
83:F04F   8   8   RTL               ; Return before the first path step.
```

### 83:F050

Four-leg path with axial steps.

```asm
; Source    M   X   Instruction       Interpretation
83:F050   8   8   REP #$20          ; Widen A for whole-coordinate movement.
83:F052  16   8   LDX $02           ; X stays narrow and reads only the low segment byte.
83:F054  16   8   JMP ($F057,X)     ; Four word targets cover offsets 0, 2, 4 and 6.
```

### 83:F05F

Rectangle leg zero.

```asm
; Source    M   X   Instruction       Interpretation
83:F05F  16   8   LDA $08
83:F061  16   8   DEC A
83:F062  16   8   STA $08           ; Move up one unit.
83:F064  16   8   BRA $83:F079      ; Join the common rectangle counter.
```

### 83:F066

Rectangle leg two.

```asm
; Source    M   X   Instruction       Interpretation
83:F066  16   8   LDA $05
83:F068  16   8   INC A
83:F069  16   8   STA $05           ; Move right one unit.
83:F06B  16   8   BRA $83:F079      ; Share the same expiration logic.
```

### 83:F06D

Rectangle leg four.

```asm
; Source    M   X   Instruction       Interpretation
83:F06D  16   8   LDA $08
83:F06F  16   8   INC A
83:F070  16   8   STA $08           ; Move down one unit.
83:F072  16   8   BRA $83:F079      ; Consume a step.
```

### 83:F074

Rectangle leg six.

```asm
; Source    M   X   Instruction       Interpretation
83:F074  16   8   LDA $05
83:F076  16   8   DEC A
83:F077  16   8   STA $05           ; Move left one unit and fall through.
```

### 83:F079

Consume one rectangle step after moving.

```asm
; Source    M   X   Instruction       Interpretation
83:F079  16   8   DEC $29           ; Decrement the word count.
83:F07B  16   8   BNE $83:F095      ; Keep the current segment if the result is nonzero.
```

### 83:F07D

Advance and wrap the byte-sized selector.

```asm
; Source    M   X   Instruction       Interpretation
83:F07D  16   8   SEP #$20          ; Narrow A for the selector.
83:F07F   8   8   LDA $02
83:F081   8   8   INC A
83:F082   8   8   INC A
83:F083   8   8   AND #$06          ; Adding two and masking by six sends leg six back to zero.
83:F085   8   8   STA $02           ; Store the new leg before choosing its duration.
83:F087   8   8   LSR A
83:F088   8   8   LSR A             ; Carry now holds bit one of the new selector.
```

### 83:F089

Reload an axial length and continue to shared processing.

```asm
; Source    M   X   Instruction       Interpretation
83:F089   8   8   REP #$20
83:F08B  16   8   LDA #$0200        ; Start with 512 steps.
83:F08E  16   8   BCC $83:F093      ; New selectors zero and four keep 512.
83:F090  16   8   LDA #$0040        ; Horizontal legs last 64 steps.
83:F093  16   8   STA $29           ; Store the next full segment duration.
83:F095  16   8   JMP $F110         ; Go to the common tail even on a nonzero old count.
```

### 83:F098

Five-leg path with one simultaneous X and Y step.

```asm
; Source    M   X   Instruction       Interpretation
83:F098   8   8   REP #$20          ; Widen A while keeping byte indices.
83:F09A  16   8   LDX $02           ; Read only the low segment byte.
83:F09C  16   8   JMP ($F09F,X)     ; The last valid selector is eight.
```

### 83:F0A9

Climb vertically then prepare the diagonal.

```asm
; Source    M   X   Instruction       Interpretation
83:F0A9  16   8   LDA $08
83:F0AB  16   8   DEC A
83:F0AC  16   8   STA $08           ; Move up one.
83:F0AE  16   8   DEC $29           ; Decrement after translation.
83:F0B0  16   8   BNE $83:F110      ; Nonzero skips the transition.
83:F0B2  16   8   INC $02           ; Both increments operate on the word at +$02.
83:F0B4  16   8   INC $02
83:F0B6  16   8   LDA #$0080
83:F0B9  16   8   STA $29           ; Give the next leg 128 visits.
83:F0BB  16   8   BRA $83:F110      ; Join the common tail.
```

### 83:F0BD

Diagonal climb with one unit on each axis per visit.

```asm
; Source    M   X   Instruction       Interpretation
83:F0BD  16   8   LDA $05
83:F0BF  16   8   INC A
83:F0C0  16   8   STA $05           ; Step right.
83:F0C2  16   8   LDA $08
83:F0C4  16   8   DEC A
83:F0C5  16   8   STA $08           ; Also step up.
83:F0C7  16   8   DEC $29
83:F0C9  16   8   BNE $83:F110      ; Keep this leg until the count reaches zero.
83:F0CB  16   8   INC $02           ; Add two to the selector word.
83:F0CD  16   8   INC $02
83:F0CF  16   8   LDA #$0040
83:F0D2  16   8   STA $29           ; Set the straight right leg to 64 visits.
83:F0D4  16   8   BRA $83:F110      ; Continue into the common tail.
```

### 83:F0D6

Short horizontal leg.

```asm
; Source    M   X   Instruction       Interpretation
83:F0D6  16   8   LDA $05
83:F0D8  16   8   INC A
83:F0D9  16   8   STA $05           ; Step right.
83:F0DB  16   8   DEC $29
83:F0DD  16   8   BNE $83:F110      ; Nonzero leaves the selector intact.
83:F0DF  16   8   INC $02           ; Start the two increments to leg six.
83:F0E1  16   8   INC $02
83:F0E3  16   8   LDA #$00E0
83:F0E6  16   8   STA $29           ; Load 224 downward steps.
83:F0E8  16   8   BRA $83:F110      ; Continue into the common tail.
```

### 83:F0EA

Vertical return leg.

```asm
; Source    M   X   Instruction       Interpretation
83:F0EA  16   8   LDA $08
83:F0EC  16   8   INC A
83:F0ED  16   8   STA $08           ; Step down.
83:F0EF  16   8   DEC $29
83:F0F1  16   8   BNE $83:F110      ; Bypass reload on all but the last visit.
83:F0F3  16   8   INC $02           ; Advance by two to leg eight.
83:F0F5  16   8   INC $02
83:F0F7  16   8   LDA #$00C0
83:F0FA  16   8   STA $29           ; Set 192 steps to the left.
83:F0FC  16   8   BRA $83:F110      ; Continue into the common tail.
```

### 83:F0FE

Return left and close the five-leg circuit.

```asm
; Source    M   X   Instruction       Interpretation
83:F0FE  16   8   LDA $05
83:F100  16   8   DEC A
83:F101  16   8   STA $05           ; Step left.
83:F103  16   8   DEC $29
83:F105  16   8   BNE $83:F110      ; Bypass wrap if steps remain.
83:F107  16   8   LDX #$00
83:F109  16   8   STX $02           ; X is narrow. Only the low selector byte is reset.
83:F10B  16   8   LDA #$0060
83:F10E  16   8   STA $29           ; Reload 96 upward steps. Net displacement is zero on both axes over all five full legs.
```

### 83:F110

Shared post-movement gate.

```asm
; Source    M   X   Instruction       Interpretation
83:F110  16   8   SEP #$30          ; Restore byte registers before the shared test.
83:F112   8   8   JSL $82806E       ; Test the translated position.
83:F116   8   8   BCC $83:F119      ; Clear carry proceeds to contact processing.
83:F118   8   8   RTL               ; Set carry returns after the step has already been consumed.
```

### 83:F119

Pass two different offsets to consecutive helpers.

```asm
; Source    M   X   Instruction       Interpretation
83:F119   8   8   REP #$20          ; Widen A for the argument words.
83:F11B  16   8   LDA #$DAAD
83:F11E  16   8   STA $20           ; Set the first offset to $DAAD.
83:F120  16   8   JSL $84AB77       ; Call the first handler.
83:F124  16   8   LDA #$DAB1
83:F127  16   8   STA $20           ; Replace the offset with $DAB1.
83:F129  16   8   JSL $84AB4C       ; Call the second handler before the display update.
```

### 83:F12D

Finish the processed visit.

```asm
; Source    M   X   Instruction       Interpretation
83:F12D  16   8   SEP #$20          ; Switch to byte A.
83:F12F   8   8   JSL $848EEA       ; Advance the display state.
83:F133   8   8   JML $8280B4       ; Tail-transfer to the shared finalizer.
```

### 80:D2F4

Walk the 16 normal item slots.

```asm
; Source    M   X   Instruction       Interpretation
80:D2F4   8   8   REP #$20
80:D2F6  16   8   LDA #$1628        ; The first direct page is $1628.
80:D2F9  16   8   TCD               ; Install the candidate record in D.
80:D2FA  16   8   SEP #$30          ; Force narrow A and indices.
80:D2FC   8   8   LDA $00
80:D2FE   8   8   BEQ $80:D303      ; Skip a zero occupancy byte.
80:D300   8   8   JSR $D344         ; Save the old position and dispatch the live slot.
80:D303   8   8   LDA $1F16
80:D306   8   8   BNE $80:D331      ; A nonzero global changes the scan path.
80:D308   8   8   REP #$21          ; Set word A and clear carry for the stride.
80:D30A  16   8   TDC
80:D30B  16   8   ADC #$0030        ; Move by $30 bytes.
80:D30E  16   8   CMP #$1928
80:D311  16   8   BCC $80:D2F9      ; Continue while the next base is below $1928.
80:D313  16   8   SEP #$30
80:D315   8   8   RTS
```

### 82:82B9

Select a free item slot or return a nonzero failure code.

```asm
; Source    M   X   Instruction       Interpretation
82:82B9   8   8   REP #$30          ; Widen A and indices before testing the occupancy and phase pair.
82:82BB  16  16   LDX #$1628
82:82BE  16  16   LDA $0000,X
82:82C1  16  16   BEQ $82:833B      ; A zero word selects this record.
82:82C3  16  16   TXA
82:82C4  16  16   CLC
82:82C5  16  16   ADC #$0030        ; Advance by $30 bytes.
82:82C8  16  16   TAX
82:82C9  16  16   CPX #$1928
82:82CC  16  16   BCC $82:82BE      ; Retry while X is below $1928.
82:82CE  16  16   SEP #$20          ; A returns to byte width. X remains a word.
82:82D0   8  16   LDA #$01          ; Signal failure with Z clear.
82:82D2   8  16   RTL
```

### 82:806E

Clip using unsigned camera-relative coordinates.

```asm
; Source    M   X   Instruction       Interpretation
82:806E   8   8   REP #$20          ; Compute in words.
82:8070  16   8   SEC
82:8071  16   8   LDA $05
82:8073  16   8   SBC $1E4D         ; Subtract the camera X word.
82:8076  16   8   CLC
82:8077  16   8   ADC #$0040
82:807A  16   8   CMP #$0180        ; Compare the biased difference with 384.
82:807D  16   8   BCS $82:808C      ; Carry set skips Y and returns clipped.
82:807F  16   8   SEC
82:8080  16   8   LDA $08
82:8082  16   8   SBC $1E50         ; Subtract the camera Y word.
82:8085  16   8   CLC
82:8086  16   8   ADC #$0040
82:8089  16   8   CMP #$0160        ; Compare the biased difference with 352.
82:808C  16   8   SEP #$20          ; Restore byte A without changing carry.
82:808E   8   8   RTL               ; The permitted signed intervals are X from -64 through 319 and Y from -64 through 287.
```

### 84:AB77

Apply the previous contact latch before running a fresh overlap test.

```asm
; Source    M   X   Instruction       Interpretation
84:AB77   8   8   PHP               ; Preserve the caller mode.
84:AB78   8   8   SEP #$30
84:AB7A   8   8   LDA $2C
84:AB7C   8   8   BEQ $84:ABA4      ; A zero latch bypasses rider translation.
84:AB7E   8   8   LDA $0BD4
84:AB81   8   8   ORA $0BD3
84:AB84   8   8   AND #$04
84:AB86   8   8   BNE $84:ABA4      ; Bit two in either player status byte also suppresses translation.
84:AB88   8   8   REP #$20
84:AB8A  16   8   LDA $05
84:AB8C  16   8   SEC
84:AB8D  16   8   SBC $22           ; Find platform X movement since the normal scheduler snapshot.
84:AB8F  16   8   CLC
84:AB90  16   8   ADC $0BAD
84:AB93  16   8   STA $0BAD         ; Add this difference to player X.
84:AB96  16   8   LDA $08
84:AB98  16   8   SEC
84:AB99  16   8   SBC $24           ; Compute the corresponding vertical difference.
84:AB9B  16   8   CLC
84:AB9C  16   8   ADC $0BB0
84:AB9F  16   8   STA $0BB0         ; Move player Y by that amount.
84:ABA2  16   8   SEP #$20
84:ABA4   8   8   STZ $2C           ; Clear old support before the next contact test.
84:ABA6   8   8   LDA $0E22
84:ABA9   8   8   ASL A
84:ABAA   8   8   ASL A
84:ABAB   8   8   BCS $84:AC29      ; Bit six of $0E22 bypasses testing.
```

### 84:ABAD

Test the player record.

```asm
; Source    M   X   Instruction       Interpretation
84:ABAD   8   8   REP #$10          ; Widen X for an absolute record address.
84:ABAF   8  16   LDX #$0BA8        ; Use the player at $0BA8.
84:ABB2   8  16   JSL $849C0E       ; Invoke the common overlap routine.
84:ABB6   8  16   BCC $84:AC29      ; A clear carry skips response.
```

### 84:AB4C

Second contact pass uses a separate rectangle.

```asm
; Source    M   X   Instruction       Interpretation
84:AB4C  16   8   PHP               ; Save caller widths.
84:AB4D  16   8   SEP #$20
84:AB4F   8   8   REP #$10
84:AB51   8  16   LDA $0BD4
84:AB54   8  16   BMI $84:AB75      ; Negative status bypasses the second test.
84:AB56   8  16   LDX #$0BA8
84:AB59   8  16   JSL $849C0E       ; Test against $0BA8 with the replaced +$20 argument.
84:AB5D   8  16   BCC $84:AB75      ; No overlap skips the flag change.
84:AB5F   8  16   LDA $0001
84:AB62   8  16   BMI $84:AB6B      ; Sign selects the opposite side.
84:AB64   8  16   LDA #$40
84:AB66   8  16   TSB $0BD4         ; Set bit six of the player status byte.
84:AB69   8  16   BRA $84:AB70      ; Continue at the common suffix.
```

### 80:D344

Capture the pre-step position on the normal path.

```asm
; Source    M   X   Instruction       Interpretation
80:D344   8   8   REP #$20
80:D346  16   8   LDA $05
80:D348  16   8   STA $22           ; Store previous X.
80:D34A  16   8   LDA $08
80:D34C  16   8   STA $24           ; Store previous Y.
80:D34E  16   8   SEP #$20          ; The alternate scheduler entry bypasses both stores.
80:D350   8   8   LDA #$80
80:D352   8   8   TRB $0E           ; Clear bit seven before dispatch.
```

### 81:FA8E

Remove the stage group by ID across the entire item pool.

```asm
; Source    M   X   Instruction       Interpretation
81:FA8E   8   8   REP #$30          ; Establish word registers locally.
81:FA90  16  16   LDX #$1628
81:FA93  16  16   LDA $0000,X
81:FA96  16  16   BEQ $81:FAA9      ; Skip unused word pairs.
81:FA98  16  16   LDA $000A,X
81:FA9B  16  16   AND #$00FF        ; Discard the adjacent parameter byte.
81:FA9E  16  16   CMP #$000E
81:FAA1  16  16   BNE $81:FAA9      ; Leave other kinds alone.
81:FAA3  16  16   STZ $0000,X       ; Clear occupancy and primary phase.
81:FAA6  16  16   STZ $0002,X       ; Clear the next two bytes, including the segment selector.
81:FAA9  16  16   TXA
81:FAAA  16  16   CLC
81:FAAB  16  16   ADC #$0030
81:FAAE  16  16   TAX
81:FAAF  16  16   CMP #$1928
81:FAB2  16  16   BCC $81:FA93      ; Stop after sixteen slots.
81:FAB4  16  16   RTS
```

### 81:FAB5

Suppress duplicate or partial group creation.

```asm
; Source    M   X   Instruction       Interpretation
81:FAB5   8   8   REP #$30          ; All three registers become words before the scan.
81:FAB7  16  16   LDX #$1628
81:FABA  16  16   LDA $0000,X
81:FABD  16  16   BEQ $81:FACB      ; Only occupied word pairs participate.
81:FABF  16  16   LDA $000A,X
81:FAC2  16  16   AND #$00FF        ; Ignore the ordinal when comparing kinds.
81:FAC5  16  16   CMP #$000E
81:FAC8  16  16   BNE $81:FACB      ; Check further records for any $0E.
81:FACA  16  16   RTS               ; One matching record suffices to return immediately.
```

### 81:FACB

Walk the slots and start allocating if the group was absent.

```asm
; Source    M   X   Instruction       Interpretation
81:FACB  16  16   TXA
81:FACC  16  16   CLC
81:FACD  16  16   ADC #$0030        ; Move one record.
81:FAD0  16  16   TAX
81:FAD1  16  16   CMP #$1928
81:FAD4  16  16   BCC $81:FABA      ; Continue through the item pool.
81:FAD6  16  16   LDY #$0009        ; Start with row nine.
81:FAD9  16  16   SEP #$30          ; Narrow both registers for the first request.
81:FADB   8   8   JSL $8282B9       ; The allocator returns byte A and word indices on both paths.
```

### 81:FADF

Commit one record per success and abandon the remaining suffix on exhaustion.

```asm
; Source    M   X   Instruction       Interpretation
81:FADF   8  16   BNE $81:FAF6      ; A nonzero return exits without rollback.
81:FAE1   8  16   INC $0000,X       ; Mark the free record occupied.
81:FAE4   8  16   LDA #$0E
81:FAE6   8  16   STA $000A,X       ; Assign the type 0 ID.
81:FAE9   8  16   TYA
81:FAEA   8  16   CMP #$06
81:FAEC   8  16   BCC $81:FAF0      ; Rows below six keep the original ordinal.
81:FAEE   8  16   ORA #$80          ; Mark rows six through nine for the five-leg path.
81:FAF0   8  16   STA $000B,X       ; Store the ordinal and route flag in one byte.
81:FAF3   8  16   DEY
81:FAF4   8  16   BPL $81:FADB      ; Retry until decrement makes word Y negative.
81:FAF6   8  16   RTS               ; Returns after success or the first allocation failure.
```

### 82:833B

Return a free item slot in X.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set byte A and Z without narrowing X or Y.
82:833D   8  16   RTL               ; The caller tests Z before writing the slot.
```

### 84:ABB8

Distinguish contact axes and clamp the vertical correction.

```asm
; Source    M   X   Instruction       Interpretation
84:ABB8   8  16   REP #$20
84:ABBA  16  16   LDA $0004
84:ABBD  16  16   CMP $0006         ; Compare two overlap measures.
84:ABC0  16  16   BEQ $84:ABC4
84:ABC2  16  16   BCC $84:ABF9      ; The smaller first measure chooses a separate horizontal branch.
84:ABC4  16  16   LDA $0002
84:ABC7  16  16   BPL $84:ABD9      ; Skip the correction when the signed displacement is nonnegative.
84:ABC9  16  16   INC A
84:ABCA  16  16   CMP #$FFF8
84:ABCD  16  16   BPL $84:ABD2      ; Keep values at least -8.
84:ABCF  16  16   LDA #$FFF8        ; Clamp a larger negative correction to -8.
84:ABD2  16  16   CLC
84:ABD3  16  16   ADC $0BB0
84:ABD6  16  16   STA $0BB0         ; Apply the result to player Y.
84:ABD9  16  16   SEP #$20
84:ABDB   8  16   LDA $0003
84:ABDE   8  16   BMI $84:ABEE      ; A negative high byte selects the support latch path.
84:ABE0   8  16   LDA $0BD3
84:ABE3   8  16   ORA $0BD4
84:ABE6   8  16   AND #$04
84:ABE8   8  16   BNE $84:AC29      ; Both status bytes can suppress the other response.
84:ABEA   8  16   LDA #$08
84:ABEC   8  16   BRA $84:ABF4      ; Merge the selected bit into player status.
```

### 84:ABEE

Record support on a qualifying vertical contact.

```asm
; Source    M   X   Instruction       Interpretation
84:ABEE   8  16   LDA #$01
84:ABF0   8  16   STA $2C           ; The next carry pass can read this latch.
84:ABF2   8  16   LDA #$04
84:ABF4   8  16   TSB $0BD4         ; Set bit two for this branch or bit three from the preceding alternate response.
84:ABF7   8  16   BRA $84:AC29      ; Go to the shared exit.
```

### 84:AB6B

Second contact pass publishes the selected side.

```asm
; Source    M   X   Instruction       Interpretation
84:AB6B   8  16   LDA #$40
84:AB6D   8  16   TRB $0BD4         ; Clear bit six on the negative side.
84:AB70   8  16   LDA #$80
84:AB72   8  16   TSB $0BD4         ; Set bit seven for either side.
84:AB75   8  16   PLP               ; Restore the saved mode, including word A.
```

### 84:AB76

Return to the caller of the second pass.

```asm
; Source    M   X   Instruction       Interpretation
84:AB76  16   8   RTL               ; Resume at $83:F12D for this controller.
```

### 84:9C0E

Reject a missing local rectangle.

```asm
; Source    M   X   Instruction       Interpretation
84:9C0E   8  16   PHY
84:9C0F   8  16   LDY $20           ; Read +$20 as a word.
84:9C11   8  16   BNE $84:9C16      ; Nonzero continues to the player rectangle.
84:9C13   8  16   PLY
84:9C14   8  16   CLC               ; A missing rectangle returns carry clear.
84:9C15   8  16   RTL
```

### 84:9C16

Reject a missing peer rectangle.

```asm
; Source    M   X   Instruction       Interpretation
84:9C16   8  16   LDY $0020,X       ; Read the word at player offset +$20.
84:9C19   8  16   BNE $84:9C1E      ; Nonzero enters overlap processing.
84:9C1B   8  16   PLY
84:9C1C   8  16   CLC               ; No counterpart implies no contact.
84:9C1D   8  16   RTL
```

### 84:9C1E

Collect positions and resolve rectangle offsets.

```asm
; Source    M   X   Instruction       Interpretation
84:9C1E   8  16   REP #$20
84:9C20  16  16   PHX
84:9C21  16  16   LDA $0005,X
84:9C24  16  16   STA $0004         ; Save the other X word.
84:9C27  16  16   LDA $0008,X
84:9C2A  16  16   STA $0006         ; Save the other Y word.
84:9C2D  16  16   LDA $05
84:9C2F  16  16   STA $000C         ; Save this X word.
84:9C32  16  16   LDA $08
84:9C34  16  16   STA $000E         ; Save this Y word.
84:9C37  16  16   SEP #$20
84:9C39   8  16   LDA $0011,X
84:9C3C   8  16   STA $0008         ; Copy the other +$11 byte.
84:9C3F   8  16   LDA $11
84:9C41   8  16   STA $0009         ; Copy this +$11 byte.
84:9C44   8  16   LDY $0020,X       ; Y selects the other rectangle.
84:9C47   8  16   LDX $20           ; X selects the platform rectangle.
84:9C49   8  16   PHD
84:9C4A   8  16   PEA $0000
84:9C4D   8  16   PLD               ; Set D to zero for shared scratch.
84:9C4E   8  16   LDA $0002,X       ; Load the platform extent byte at index two.
84:9C51   8  16   CLC
84:9C52   8  16   ADC $0002,Y       ; Add the counterpart extent.
84:9C55   8  16   STA $00           ; Store the combined low byte.
84:9C57   8  16   STZ $01           ; Clear the high byte.
```

### 82:80B4

Apply a tighter camera test after the two contact passes.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D         ; Subtract camera X.
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140        ; Compare X plus 32 against 320.
82:80C3  16   8   BCS $82:80D4      ; Fail immediately for an out-of-range X.
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50         ; Subtract camera Y.
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100        ; Compare Y plus 16 against 256.
82:80D2  16   8   BCC $82:80D9      ; Inside routes to the shared processing continuation.
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Outside clears +$0E, leaving the path and occupancy intact.
82:80D8   8   8   RTL
```

### 84:9C59

Continue the extent reads for both checks.

```asm
; Source    M   X   Instruction       Interpretation
84:9C59   8  16   LDA $0003,X       ; Half height is six for correction and five for the flag-only test.
84:9C5C   8  16   CLC
84:9C5D   8  16   ADC $0003,Y       ; Add the other half height in byte mode.
84:9C60   8  16   STA $02
84:9C62   8  16   STZ $03
```

### 84:9C80

Local X origin in x1-drop-motion, used by both contact helpers.

```asm
; Source    M   X   Instruction       Interpretation
84:9C80  16  16   LDA $0000,X       ; M16 fetches both offset bytes. The low byte is zero in these two rows.
84:9C83  16  16   AND #$00FF        ; Retain only the horizontal offset.
```

### 84:9CCE

If horizontal contact succeeded, read the second center byte separately.

```asm
; Source    M   X   Instruction       Interpretation
84:9CCE  16  16   LDA $0001,X       ; Fetch the vertical offset and half width as a word.
84:9CD1  16  16   AND #$00FF        ; Retain only the offset for signed extension.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/levels/native-spatial-triggers.md`
- `tools/levels/hooks/X1/05/Crossings.lua`
- `docs/parity/native-code/x1/x1-drop-motion.md`
- `tools/parity/test_x1_crossing_platforms.py`
- `tools/parity/test_x1_platform_contacts.py`
- `tools/levels/hooks/x1_crossings.py`
- `XSharp/Engine/Entities/Objects/PathPlatform.cs`

## Open questions

- test_x1_crossing_platforms sweeps the four X=256 placements and the X=944 placement as independent triggers with a fixed camera. It checks every free-slot prefix from zero through ten. Any surviving platform suppresses a new group. The shipping script starts points individually. Real scene admission, interference by other items and player carry in a live room remain to be observed.
- The ROM columns and rectangle offsets assume DBR $86 from $80:801B. The shared overlap listing ends after the first extent sum. The horizontal correction branch and the inner display path were not followed to completion.
- The regular scan is shown. A restricted dispatch entering $80:D34E skips the coordinate snapshots. The carry behavior in that scheduler mode and the actual availability of all ten records remain unverified.
- The direct boundary probe exercises 55 edge and corner samples per entry plus transfer and flag controls. A separate test follows the first placed route slot through the item pass. Compare the final player correction in a moving room, including other solids. Deck dimensions alone do not prove the managed collision outcome.
