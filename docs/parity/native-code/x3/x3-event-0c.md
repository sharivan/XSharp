# X3 — Terrain group admission, receiver rows and delayed retirement

X3 USA SHA-1 b226f7ec59283b05c1e276e2f433893f45027cac. Type 2 ID $0C tests other occupied event slots by ID alone, then consumes one descending enemy row per creation call. The first attempt is immediate. A full enemy pool consumes the attempt. After the last attempt, the next call tests a half-open scroll interval. Crossing a limit schedules retirement on the following call. Cleanup collects all occupied enemy slots of the chosen ID and clears three words in reverse discovery order, without checking group, row or origin. The nine placed entrances in decimal stages 1, 2, 3, 4, 6 and 8 select seven distinct groups and 23 distinct rows. Group two has no listed placement. Its row 16 is the only zero destruction mask in the 24-row table. A returning receiver with a latched bit requests its foreground change immediately, then consumes a retained byte at +$36 rather than a new four-count timer. At stage 04 marker 42 ($3C:DDC9, headerless file $1E5DC9), group 3 installs the lower motor before the upper one. With both active the first lethal contact selects phase 4. Its bit appears on the next receiver visit and its patch request four further visits later. Initialization and an isolated destruction phase read 379 bytes of the 24 receiver rows. The control supplies unplaced row 16 directly. Its zero mask excludes five patch bytes from this measurement.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Event D = $1D18 + $10*n, n=0..15 | +$01 | 1 | Outer byte offset. Zero creates, two tests horizontal scroll and four releases. | `03:C7B3`, `03:C7E4`, `03:C834` |
| Event D = $1D18 + $10*n, n=0..15 | +$02 | 1 | Inner byte offset. Two skips the initial duplicate check. | `03:C7BE`, `03:C7D0` |
| Event D = $1D18 + $10*n, n=0..15 | +$0A | 1 | Event ID $0C, replaced only for the cleanup scan and restored afterward. | `03:C7EC`, `03:C7F4`, `04:D3C5`, `04:D3FA` |
| Event D = $1D18 + $10*n, n=0..15 | +$0B | 1 | Group g. Decimal stage 1 uses g0, 2 g1 twice, 3 g5, 4 g3, 6 g7 twice and g6 once, 8 g4. No g2 in the inventory. | `03:C7D2`, `03:C7E7`, `03:C81A`, `03:C841` |
| Event D = $1D18 + $10*n, n=0..15 | +$0E | 1 | Remaining attempts. X3TerrainGroupStart.Read derives the consumed count from this byte in continued creation. Live members alone cannot reconstruct it. | `03:C7D7`, `03:C7D9`, `03:C7DE`, `03:C859` |
| Enemy D = $0D18 + $40*n, n=0..14 | +$00 | 2 | Occupancy and phase. Allocation increments the low byte and zeroes the high byte. Cleanup tests the word. | `03:C849`, `03:C84C`, `04:D3BB`, `03:C809` |
| Enemy D = $0D18 + $40*n, n=0..14 | +$0A | 1 | Actor type, compared during the cleanup pass independently of row. | `03:C852`, `04:D3C2` |
| Enemy D = $0D18 + $40*n, n=0..14 | +$0B | 1 | Row equals the group base plus the decremented remaining count. | `03:C855`, `03:C859`, `03:C85B`, `07:B9EC` |
| Enemy D = $0D18 + $40*n, n=0..14 | +$34 | 2 | Bank-$06 receiver row pointer set only when the actor initializes. | `07:B9F9`, `07:BAC7` |
| Enemy D = $0D18 + $40*n, n=0..14 | +$36 | 1 | Fresh destruction delay is four. A latched admission skips the fresh store and decrements the retained byte. | `07:BA89`, `07:BA9B`, `07:BAEB` |
| Enemy D = $0D18 + $40*n, n=0..14 | +$37 | 1 | Primary resistance index. The alternate box uses $0F. | `07:BA14`, `07:BA33`, `07:BA58` |
| Enemy D = $0D18 + $40*n, n=0..14 | +$3A | 4 | Two little-endian collision box pointers. The first is absent for rows zero through three, both exist for rows four and five. | `07:BA09`, `07:BA0E`, `07:BA3B`, `07:BA5E` |
| Low WRAM | $1E5D | 2 | Unsigned integer scroll X. Lower endpoint included, upper excluded. | `03:C821`, `03:C824`, `03:C829` |
| Low WRAM | $0000 | 30 | Scratch holds at most fifteen counted little-endian slot addresses. A provisional self word beyond returned Y is ignored. | `04:D3CC`, `04:D401`, `03:C805` |
| Low WRAM | $002C | 2 | Scratch for the direct page self test, then the zero-extended length in bytes. | `04:D3D0`, `04:D405`, `03:C7F6`, `03:C7F9`, `03:C7FE` |
| Low WRAM | $1FE0 | 2 | Stage-local destruction bits. Contact selects a state before a later update commits the bit. | `07:BAC9`, `07:BACC`, `07:BA80` |
| Bank $06 group tables | $E02B + g | 1 | Spawn IDs for g=0..7 in hex are $13, $12, $12, $1A, $13, $1A, $13, $1A. | `03:C84F`, `03:C852` |
| Bank $06 group tables | $E033 + g | 1 | Attempt counts are 8, 8, 1, 2, 1, 1, 1, 2. | `03:C7D4`, `03:C7D7` |
| Bank $06 group tables | $E03B + g | 1 | First row numbers are 0, 8, 16, 17, 19, 20, 21, 22 in decimal. Row order descends within each group. | `03:C855`, `03:C859` |
| Bank $06 group tables | $E043 + 4*g | 4 | Two little-endian words per group in pixels. In order, [2816,5888), [1152,1984), [4992,5632), [2304,4608), [1792,3072), [5632,6912), [4608,5376), [1280,2048). | `03:C81C`, `03:C81D`, `03:C824`, `03:C829` |
| Bank $06 group tables | $E063 + g | 1 | Independent cleanup ID table. Values equal the spawn ID array on this revision. | `03:C7E9`, `03:C7EC` |
| Receiver row $06:BE51 + 16*index | +$00 | 4 | Integer X and Y words. Fractional position bytes are untouched by these copies. | `07:B9FC`, `07:B9FF`, `07:BA01`, `07:BA04` |
| Receiver row $06:BE51 + 16*index | +$06 | 5 | Two coordinate deltas added modulo 65536 and a one-byte foreground selector. | `07:BAD4`, `07:BADD`, `07:BAED` |
| Receiver row $06:BE51 + 16*index | +$0C | 2 | Stage-local mask. The 23 distinct placed rows have one set bit each. Row 16 has none. | `07:BACC`, `07:BA7D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FA53` | `61 FB` | `00` | `00:FB61` | `00:DD24` | Enemy ID $12 at $00:FA2F plus twice the ID. |
| `00:FB62` | `C5 B9 07` | encoded | `07:B9C5` | `00:FB61` | Long call for enemy ID $12. |
| `00:FA55` | `66 FB` | `00` | `00:FB66` | `00:DD24` | Enemy ID $13 at $00:FA2F plus twice the ID. |
| `00:FB67` | `C5 B9 07` | encoded | `07:B9C5` | `00:FB66` | Long call for enemy ID $13. |
| `00:FA63` | `89 FB` | `00` | `00:FB89` | `00:DD24` | Enemy ID $1A at $00:FA2F plus twice the ID. |
| `00:FB8A` | `C5 B9 07` | encoded | `07:B9C5` | `00:FB89` | Long call for enemy ID $1A. |
| `03:C7B8` | `BE C7` | `03` | `03:C7BE` | `03:C7B5` | Outer state zero, admission and creation. |
| `03:C7BA` | `1A C8` | `03` | `03:C81A` | `03:C7B5` | Outer state two, camera test. |
| `03:C7BC` | `E7 C7` | `03` | `03:C7E7` | `03:C7B5` | Outer state four, retirement. |
| `03:C7C3` | `C7 C7` | `03` | `03:C7C7` | `03:C7C0` | Inner zero checks duplicates. |
| `03:C7C5` | `D9 C7` | `03` | `03:C7D9` | `03:C7C0` | Inner two continues creation. |
| `07:B9CC` | `D8 B9` | `07` | `07:B9D8` | `07:B9C9` | Receiver initialization. |
| `07:B9CE` | `27 BA` | `07` | `07:BA27` | `07:B9C9` | Receiver contacts. |
| `07:B9D0` | `73 BA` | `07` | `07:BA73` | `07:B9C9` | Receiver destruction. |
| `80:F749` | `B3 C7 03` | encoded | `03:C7B3` | `80:F748` | ID $0C bridge operand. |
| `03:C7C8` | `E8 D3 04` | encoded | `04:D3E8` | `03:C7C7` | Type-2 duplicate scan. |
| `03:C7DC` | `37 C8` | `03` | `03:C837` | `03:C7DB` | Attempt one row. |
| `03:C7EF` | `B3 D3 04` | encoded | `04:D3B3` | `03:C7EE` | Enemy cleanup scan. |
| `03:C817` | `17 D9 02` | encoded | `02:D917` | `03:C816` | Release the event and its association. |
| `03:C83A` | `A7 D8 02` | encoded | `02:D8A7` | `03:C839` | Allocate an enemy slot. |
| `07:B9DB` | `5C E1 02` | encoded | `02:E15C` | `07:B9DA` | Generic statistic initialization. |
| `07:BA1C` | `C5 BA` | `07` | `07:BAC5` | `07:BA1B` | Check a prior destruction. |
| `07:BA28` | `36 D6 02` | encoded | `02:D636` | `07:BA27` | Refresh bounds. |
| `07:BA40` | `74 CB 04` | encoded | `04:CB74` | `07:BA3F` | Primary contact. |
| `07:BA63` | `74 CB 04` | encoded | `04:CB74` | `07:BA62` | Secondary contact. |
| `07:BA92` | `A2 D5 04` | encoded | `04:D5A2` | `07:BA91` | Vertical shake. |
| `07:BA96` | `AA BA` | `07` | `07:BAAA` | `07:BA95` | Destruction effects. |
| `07:BAA0` | `C5 BA` | `07` | `07:BAC5` | `07:BA9F` | Delayed patch. |
| `07:BAA3` | `F7 BA` | `07` | `07:BAF7` | `07:BAA2` | Receiver follow-up. |
| `07:BAA6` | `28 D9 02` | encoded | `02:D928` | `07:BAA5` | Clear receiver header. |
| `07:BAF1` | `11 C4 02` | encoded | `02:C411` | `07:BAF0` | Request foreground change. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:E02E` | `03602E` | `03:C84F` | 1 | 1 | 1 | 1 | Operand `06:E02B`, first byte index 3. Group 3 creates actor $1A. |
| `06:E036` | `036036` | `03:C7D4` | 1 | 1 | 1 | 1 | Operand `06:E033`, first byte index 3. Two creation attempts in group 3. |
| `06:E03E` | `03603E` | `03:C855` | 1 | 1 | 1 | 1 | Operand `06:E03B`, first byte index 3. First row 17. Add one remaining attempt to obtain row 18 on the first call. |
| `06:E04F` | `03604F` | `03:C824`, `03:C829` | 1 | 4 | 2 + 2 | 4 | Operand `06:E043`, first byte index 12. Group 3 camera interval [2304,4608), in pixels. |
| `06:E066` | `036066` | `03:C7E9` | 1 | 1 | 1 | 1 | Operand `06:E063`, first byte index 3. Cleanup scans for actor $1A. |
| `06:BE51` | `033E51` | `07:B9FC`, `07:BA01`, `07:BA06`, `07:BAD4`, `07:BADD`, `07:BAED`, `07:BA16`, `07:BA7D`, `07:BA0B` | 16 | 16 | 2 + 2 + 2 + 2 + 2 + 1 + 1 + 2 + 2 | 256 | Operand `06:0000`, first byte index 48721. Rows 0–15. Integer origin, first box, deltas, foreground and effect choices, stage mask and second box. X holds the complete address within bank $06. |
| `06:BF51` | `033F51` | `07:B9FC`, `07:BA01`, `07:BA06` | 1 | 6 | 2 + 2 + 2 | 6 | Operand `06:0000`, first byte index 48977. Unplaced row 16, explicitly supplied. Only the two coordinates and first box before the five unused bytes. No mask bit permits a patch. |
| `06:BF5C` | `033F5C` | `07:BA16`, `07:BA7D`, `07:BA0B` | 1 | 5 | 1 + 2 + 2 | 5 | Operand `06:000B`, first byte index 48977. Unplaced row 16. Effect selector, zero mask and second box. No credit for the skipped deltas or foreground selector. |
| `06:BF61` | `033F61` | `07:B9FC`, `07:BA01`, `07:BA06`, `07:BAD4`, `07:BADD`, `07:BAED`, `07:BA16`, `07:BA7D`, `07:BA0B` | 7 | 16 | 2 + 2 + 2 + 2 + 2 + 1 + 1 + 2 + 2 | 112 | Operand `06:0000`, first byte index 48993. Rows 17–23. Integer origin, first box, deltas, foreground and effect choices, stage mask and second box. X holds the complete address within bank $06. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:F748

ID $0C bridge in the directory mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:F748   8   8   JSL $03C7B3       ; Both $00:DB6D and $00:DB8E use $F6CF + 2*ID. The word at $80:F6E7 is $F748. The long call enters bank $03.
80:F74C   8   8   RTS               ; Return short after the long handler returns. The $80 and $00 program bank aliases share these bytes. Index width depends on the exit and does not affect RTS.
```

### 03:C7B3

Outer state dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:C7B3   8   8   LDX $01           ; Load the unscaled state offset from the event direct page.
03:C7B5   8   8   JMP ($C7B8,X)     ; Index a bank-$03 word table using offsets zero, two or four.
```

### 03:C7BE

Separate creation substate.

```asm
; Source    M   X   Instruction       Interpretation
03:C7BE   8   8   LDX $02           ; Read the second state byte.
03:C7C0   8   8   JMP ($C7C3,X)     ; Zero tests admission. Two continues an existing group.
```

### 03:C7C7

Exclude other occupied type-2 controllers of this ID.

```asm
; Source    M   X   Instruction       Interpretation
03:C7C7   8   8   JSL $04D3E8       ; Scan all sixteen type-2 slots. The returned Y counts scratch bytes, excluding the current direct page.
03:C7CB   8   8   TYA               ; Transfer that length to A to test for any counted result.
03:C7CC   8   8   BNE $03:C816      ; A match goes straight to the event release, skipping the child cleanup scan.
03:C7CE   8   8   LDA #$02
03:C7D0   8   8   STA $02           ; Select the creation continuation.
03:C7D2   8   8   LDX $0B           ; Group is a byte index with no local range check.
03:C7D4   8   8   LDA $E033,X       ; Read the count from bank $06.
03:C7D7   8   8   STA $0E           ; Seed the counter and fall through on this same call.
```

### 03:C7D9

Consume one attempt before checking capacity.

```asm
; Source    M   X   Instruction       Interpretation
03:C7D9   8   8   DEC $0E           ; Decrement before allocating. The first attempted index is count minus one.
03:C7DB   8   8   JSR $C837         ; Try one child without restoring the count on failure.
03:C7DE   8   8   LDA $0E
03:C7E0   8   8   BNE $03:C7E6      ; If the remaining count is nonzero, return in creation state.
03:C7E2   8   8   LDA #$02
03:C7E4   8   8   STA $01           ; Switch to state two after the final attempt. The camera test is deferred.
03:C7E6   8   8   RTL               ; Return through the bridge.
```

### 03:C7E7

Collect child slots and erase selected words in reverse order.

```asm
; Source    M   X   Instruction       Interpretation
03:C7E7   8   8   LDX $0B
03:C7E9   8   8   LDA $E063,X       ; Read the cleanup ID from its own group-indexed array.
03:C7EC   8   8   STA $0A           ; Replace event ID $0C temporarily for the enemy search.
03:C7EE   8   8   JSL $04D3B3       ; Collect every occupied enemy record with this ID, regardless of row or origin.
03:C7F2   8   8   LDA #$0C
03:C7F4   8   8   STA $0A           ; Restore event ID $0C before clearing anything.
03:C7F6   8   8   STY $002C         ; Save the scratch length as a byte.
03:C7F9   8   8   STZ $002D         ; Zero-extend the length before widening registers.
03:C7FC   8   8   REP #$30
03:C7FE  16  16   LDY $002C         ; Load that word into Y.
03:C801  16  16   DEY               ; Back up two bytes to the previous pointer.
03:C802  16  16   DEY
03:C803  16  16   BMI $03:C814      ; Stop on underflow, including the empty-list case.
03:C805  16  16   LDA $0000,Y       ; Load the low WRAM slot address, not an actor index.
03:C808  16  16   TAX
03:C809  16  16   STZ $0000,X       ; Clear +$00..01.
03:C80C  16  16   STZ $0002,X       ; Clear +$02..03.
03:C80F  16  16   STZ $000E,X       ; Clear +$0E..0F. Positions, row and +$36 survive these stores.
03:C812  16  16   BRA $03:C801      ; Continue toward offset zero.
```

### 03:C814

Leave through the common event release.

```asm
; Source    M   X   Instruction       Interpretation
03:C814  16  16   SEP #$30          ; Restore both byte widths after the scan.
03:C816   8   8   JML $02D917       ; Duplicate rejection joins here. $02:D917 clears $7E:[event +$0C] if that word is nonzero, clears the same three local header words and returns M8/X16.
```

### 03:C81A

Test the unsigned horizontal camera range.

```asm
; Source    M   X   Instruction       Interpretation
03:C81A   8   8   LDA $0B
03:C81C   8   8   ASL A
03:C81D   8   8   ASL A             ; Two shifts yield a four-byte index per group.
03:C81E   8   8   TAX
03:C81F   8   8   REP #$20          ; Use word A and byte X.
03:C821  16   8   LDA $1E5D         ; Load horizontal scroll in whole pixels.
03:C824  16   8   CMP $E043,X       ; Compare with the inclusive lower bound.
03:C827  16   8   BCC $03:C830      ; Below the lower limit requests retirement.
03:C829  16   8   CMP $E045,X       ; Compare with the exclusive upper bound.
03:C82C  16   8   SEP #$20          ; Restore byte A without changing carry.
03:C82E   8   8   BCC $03:C836      ; Stay active below the upper bound. Equality exits.
03:C830   8   8   SEP #$20          ; Also restore byte A on the lower exit.
03:C832   8   8   LDA #$04
03:C834   8   8   STA $01           ; Request state four. Cleanup does not occur until the next dispatch.
03:C836   8   8   RTL               ; Return without rechecking.
```

### 03:C837

Find a free enemy record.

```asm
; Source    M   X   Instruction       Interpretation
03:C837   8   8   REP #$10          ; Widen indexes.
03:C839   8  16   JSL $02D8A7       ; $02:D8A7 scans fifteen $40-byte slots from $0D18 to $1098. It returns M8/X16 with Z set on the first zero header word, otherwise Z clear.
```

### 03:C83D

Initialize a pending enemy or return without retry.

```asm
; Source    M   X   Instruction       Interpretation
03:C83D   8  16   BNE $03:C85E      ; Z clear skips every write to the enemy slot.
03:C83F   8  16   REP #$20
03:C841  16  16   LDA $0B
03:C843  16  16   AND #$00FF        ; Isolate the byte-sized group in the widened accumulator.
03:C846  16  16   TAY
03:C847  16  16   SEP #$20          ; Preserve word indices with byte data.
03:C849   8  16   INC $0000,X       ; Increment the first byte of the free slot.
03:C84C   8  16   STZ $0001,X       ; Set its phase to zero.
03:C84F   8  16   LDA $E02B,Y
03:C852   8  16   STA $000A,X       ; Write the actor ID from $06:E02B+Y.
03:C855   8  16   LDA $E03B,Y
03:C858   8  16   CLC
03:C859   8  16   ADC $0E           ; Add the remaining attempts to the base row with carry clear.
03:C85B   8  16   STA $000B,X       ; Store the resulting descending terrain row. No position or row pointer is installed yet.
03:C85E   8  16   SEP #$30          ; Return both register groups to byte width.
03:C860   8   8   RTS               ; Return short to the creation handler.
```

### 04:D3B3

Enemy ID scan with a two-byte output stride.

```asm
; Source    M   X   Instruction       Interpretation
04:D3B3   8   8   REP #$30          ; Widen all registers.
04:D3B5  16  16   LDY #$0000        ; Start scratch cursor Y at zero.
04:D3B8  16  16   LDX #$0D18        ; Begin at enemy slot $0D18.
04:D3BB  16  16   LDA $0000,X
04:D3BE  16  16   BEQ $04:D3DA      ; Skip a zero first word.
04:D3C0  16  16   SEP #$20
04:D3C2   8  16   LDA $000A,X
04:D3C5   8  16   CMP $0A           ; Compare one ID byte with the temporary event ID.
04:D3C7   8  16   REP #$20
04:D3C9  16  16   BNE $04:D3DA      ; Ignore other IDs. REP left Z intact.
04:D3CB  16  16   TXA
04:D3CC  16  16   STA $0000,Y       ; Write the matched pointer at absolute $0000+Y.
04:D3CF  16  16   TDC
04:D3D0  16  16   STA $002C         ; Store D for the self test.
04:D3D3  16  16   CPX $002C
04:D3D6  16  16   BEQ $04:D3DA      ; A type-2 direct page is outside this pool, so no matching enemy is self on this path.
04:D3D8  16  16   INY               ; Count two output bytes per match.
04:D3D9  16  16   INY
04:D3DA  16  16   TXA
04:D3DB  16  16   CLC
04:D3DC  16  16   ADC #$0040        ; Advance $40 bytes.
04:D3DF  16  16   TAX
04:D3E0  16  16   CMP #$10D8
04:D3E3  16  16   BCC $04:D3BB      ; Stop at the exclusive end $10D8.
04:D3E5  16  16   SEP #$30          ; Return Y as a byte with at most 30 counted bytes.
04:D3E7   8   8   RTL
```

### 04:D3E8

Duplicate scan over the smaller type-2 slots.

```asm
; Source    M   X   Instruction       Interpretation
04:D3E8   8   8   REP #$30          ; Widen data and indices.
04:D3EA  16  16   LDY #$0000        ; Start scratch length at zero.
04:D3ED  16  16   LDX #$1D18        ; First type-2 slot.
04:D3F0  16  16   LDA $0000,X
04:D3F3  16  16   BEQ $04:D40F      ; Skip a zero status word.
04:D3F5  16  16   SEP #$20
04:D3F7   8  16   LDA $000A,X
04:D3FA   8  16   CMP $0A           ; Compare one ID byte, without consulting the group parameter.
04:D3FC   8  16   REP #$20
04:D3FE  16  16   BNE $04:D40F      ; Skip other IDs.
04:D400  16  16   TXA
04:D401  16  16   STA $0000,Y       ; Write the pointer before checking for self.
04:D404  16  16   TDC
04:D405  16  16   STA $002C         ; Store the direct page in scratch.
04:D408  16  16   CPX $002C
04:D40B  16  16   BEQ $04:D40F      ; Self does not advance Y. Its provisional pointer may be overwritten or lie outside the counted range.
04:D40D  16  16   INY               ; Advance two bytes for another controller.
04:D40E  16  16   INY
04:D40F  16  16   TXA
04:D410  16  16   CLC
04:D411  16  16   ADC #$0010        ; Step by $10 per slot.
04:D414  16  16   TAX
04:D415  16  16   CMP #$1E18
04:D418  16  16   BCC $04:D3F0      ; Continue to the exclusive end $1E18.
04:D41A  16  16   SEP #$30          ; Return byte registers with Y twice the number of peers.
04:D41C   8   8   RTL
```

### 00:DD20

Separate enemy dispatcher after the header checks.

```asm
; Source    M   X   Instruction       Interpretation
00:DD20   8   8   LDA $0A           ; The enemy supplies the ID. The preceding $00:DD1A narrows A.
00:DD22   8   8   ASL A             ; Double it for a word offset.
00:DD23   8   8   TAX
00:DD24   8   8   JMP ($FA2F,X)     ; Three different entries lead to the same terrain routine via distinct bridges.
```

### 00:FB61

Enemy ID $12 bridge.

```asm
; Source    M   X   Instruction       Interpretation
00:FB61   8   8   JSL $07B9C5       ; Call the shared terrain receiver.
00:FB65   8   8   RTS               ; Return short. Handler exit widths vary but the RTS has no operand.
```

### 00:FB66

Enemy ID $13 bridge.

```asm
; Source    M   X   Instruction       Interpretation
00:FB66   8   8   JSL $07B9C5       ; Call the shared terrain receiver.
00:FB6A   8   8   RTS               ; Return short. Handler exit widths vary but the RTS has no operand.
```

### 00:FB89

Enemy ID $1A bridge.

```asm
; Source    M   X   Instruction       Interpretation
00:FB89   8   8   JSL $07B9C5       ; Call the shared terrain receiver.
00:FB8D   8   8   RTS               ; Return short. Handler exit widths vary but the RTS has no operand.
```

### 07:B9C5

Dispatch the terrain receiver independently of the event.

```asm
; Source    M   X   Instruction       Interpretation
07:B9C5   8   8   SEP #$30          ; Normalize both widths.
07:B9C7   8   8   LDX $01           ; Pending slots have +$01 zero.
07:B9C9   8   8   JMP ($B9CC,X)     ; The ordinary path consumes offsets zero, two and four of the bank-$07 table.
```

### 07:B9D8

Initialize the receiver from its terrain row.

```asm
; Source    M   X   Instruction       Interpretation
07:B9D8   8   8   SEP #$30
07:B9DA   8   8   JSL $02E15C       ; $02:E15C loads statistics using $06:E28E + 5*(ID-1), sets state two and returns with byte widths.
07:B9DE   8   8   LDA #$0C
07:B9E0   8   8   STA $12
07:B9E2   8   8   STZ $02           ; Clear the inner state and the next byte. +$36 is untouched.
07:B9E4   8   8   STZ $03
07:B9E6   8   8   LDA #$30
07:B9E8   8   8   TSB $11
07:B9EA   8   8   REP #$30          ; Widen registers.
07:B9EC  16  16   LDA $0B
07:B9EE  16  16   AND #$00FF        ; Ignore the adjacent byte in the word load from +$0B.
07:B9F1  16  16   ASL A
07:B9F2  16  16   ASL A
07:B9F3  16  16   ASL A
07:B9F4  16  16   ASL A
07:B9F5  16  16   CLC
07:B9F6  16  16   ADC #$BE51        ; Add the base after four shifts, forming $BE51 + 16*row.
07:B9F9  16  16   STA $34           ; Retain the bank-relative pointer at +$34.
07:B9FB  16  16   TAX
07:B9FC  16  16   LDA $0000,X
07:B9FF  16  16   STA $05           ; Install integer X without touching +$04.
07:BA01  16  16   LDA $0002,X
07:BA04  16  16   STA $08           ; Install integer Y without touching +$07.
07:BA06  16  16   LDA $0004,X
07:BA09  16  16   STA $3A           ; Copy the first box pointer.
07:BA0B  16  16   LDA $000E,X
07:BA0E  16  16   STA $3C           ; Copy the second box pointer.
07:BA10  16  16   SEP #$20
07:BA12   8  16   LDA $28
07:BA14   8  16   STA $37           ; Save the first resistance row.
07:BA16   8  16   LDA $000B,X
07:BA19   8  16   STA $38           ; Save the row effect parameter.
07:BA1B   8  16   JSR $BAC5         ; Check the persistent destruction bit immediately.
07:BA1E   8  16   RTL
```

### 07:BA27

First contact region and destruction test.

```asm
; Source    M   X   Instruction       Interpretation
07:BA27   8   8   JSL $02D636       ; Refresh bounds before contact.
07:BA2B   8   8   SEP #$20
07:BA2D   8   8   LDA $3A
07:BA2F   8   8   ORA $3B
07:BA31   8   8   BEQ $07:BA56      ; Without a primary pointer, enter the secondary setup.
07:BA33   8   8   LDA $37
07:BA35   8   8   STA $28           ; Restore the primary resistance index.
07:BA37   8   8   REP #$20
07:BA39  16   8   LDA $3A
07:BA3B  16   8   STA $20           ; Install the first box pointer.
07:BA3D  16   8   SEP #$20
07:BA3F   8   8   JSL $04CB74       ; The weapon scan returns flags for the following branches.
07:BA43   8   8   BEQ $07:BA50      ; Zero permits a second test.
07:BA45   8   8   BVS $07:BA6E      ; Overflow skips the second box and destruction transition.
07:BA47   8   8   BPL $07:BA6E      ; Nonnegative also exits.
07:BA49   8   8   LDA #$04
07:BA4B   8   8   STA $01           ; Negative nonzero with V clear selects state four.
07:BA4D   8   8   STZ $02           ; Clear the inner state. The stage word is not changed yet.
07:BA4F   8   8   RTL
```

### 07:BA50

Secondary region with a fixed resistance row.

```asm
; Source    M   X   Instruction       Interpretation
07:BA50   8   8   LDA $3C
07:BA52   8   8   ORA $3D
07:BA54   8   8   BEQ $07:BA6E      ; A missing secondary pointer after a zero primary result exits.
07:BA56   8   8   LDA #$0F
07:BA58   8   8   STA $28           ; Use resistance $0F.
07:BA5A   8   8   REP #$20
07:BA5C  16   8   LDA $3C
07:BA5E  16   8   STA $20           ; Install the secondary pointer.
07:BA60  16   8   SEP #$20
07:BA62   8   8   JSL $04CB74       ; Call the same contact scan.
07:BA66   8   8   BEQ $07:BA6E      ; Zero exits.
07:BA68   8   8   BVS $07:BA6E      ; Overflow exits.
07:BA6A   8   8   BPL $07:BA6E      ; Nonnegative exits.
07:BA6C   8   8   BRA $07:BA49      ; Otherwise share the primary destruction transition.
```

### 07:BA6E

Ordinary contact return.

```asm
; Source    M   X   Instruction       Interpretation
07:BA6E   8   8   SEP #$20
07:BA70   8   8   STZ $0E           ; Clear the bounds byte before returning.
07:BA72   8   8   RTL
```

### 07:BA73

Commit the destruction mask and seed the countdown.

```asm
; Source    M   X   Instruction       Interpretation
07:BA73   8   8   SEP #$20
07:BA75   8   8   LDA $02
07:BA77   8   8   BNE $07:BA99      ; A nonzero inner state bypasses the fresh countdown.
07:BA79   8   8   REP #$30
07:BA7B  16  16   LDX $34           ; Load the current terrain pointer.
07:BA7D  16  16   LDA $000C,X
07:BA80  16  16   TSB $1FE0         ; Set the row bits in the stage word.
07:BA83  16  16   SEP #$30
07:BA85   8   8   INC $02           ; Advance the inner state.
07:BA87   8   8   LDA #$04
07:BA89   8   8   STA $36           ; Start a four-count delay. The first decrement is on a later call.
07:BA8B   8   8   LDA #$1E
07:BA8D   8   8   LDX #$01
07:BA8F   8   8   LDY #$01
07:BA91   8   8   JSL $04D5A2       ; Request a vertical shake for 30 updates with amplitude and interval one.
07:BA95   8   8   JSR $BAAA         ; Request row effects independently of the countdown.
07:BA98   8   8   RTL
```

### 07:BA99

Delay the foreground change.

```asm
; Source    M   X   Instruction       Interpretation
07:BA99   8   8   SEP #$20
07:BA9B   8   8   DEC $36           ; A retained zero wraps to $FF. Starting at four requires four calls, starting at zero requires 256.
07:BA9D   8   8   BNE $07:BAA9      ; Return immediately while nonzero.
07:BA9F   8   8   JSR $BAC5         ; Recheck the stage word and apply the patch on expiry. The helper widens the indices.
```

### 07:BAA2

Finish the expired receiver.

```asm
; Source    M   X   Instruction       Interpretation
07:BAA2   8  16   JSR $BAF7         ; Call the receiver follow-up.
07:BAA5   8  16   JML $02D928       ; Tail transfer to the local slot clear. This fixed long jump does not depend on index width.
```

### 07:BAA9

Return on a nonzero countdown.

```asm
; Source    M   X   Instruction       Interpretation
07:BAA9   8   8   RTL               ; No foreground write on this path.
```

### 07:BAC5

Test the stage mask and prepare the foreground patch.

```asm
; Source    M   X   Instruction       Interpretation
07:BAC5   8  16   REP #$30          ; Widen all registers.
07:BAC7  16  16   LDX $34           ; Read +$34 from the receiver, not the event.
07:BAC9  16  16   LDA $1FE0
07:BACC  16  16   AND $000C,X       ; Test the word at $1FE0 against the row mask. Row 16 has zero.
07:BACF  16  16   BEQ $07:BAF4      ; Without overlap, leave state alone.
07:BAD1  16  16   LDA $05
07:BAD3  16  16   CLC
07:BAD4  16  16   ADC $0006,X
07:BAD7  16  16   STA $002C         ; Store integer X plus the row delta at absolute $002C.
07:BADA  16  16   LDA $08
07:BADC  16  16   CLC
07:BADD  16  16   ADC $0008,X
07:BAE0  16  16   STA $002E         ; Store integer Y plus the other delta at $002E.
07:BAE3  16  16   SEP #$20
07:BAE5   8  16   LDA #$04
07:BAE7   8  16   STA $01           ; Choose outer state four.
07:BAE9   8  16   LDA #$01
07:BAEB   8  16   STA $02           ; Inner state one skips timer initialization on re-entry.
07:BAED   8  16   LDA $000A,X       ; Read the byte selector from row +$0A.
07:BAF0   8  16   JSL $02C411       ; Request the foreground change, independently of display timing.
07:BAF4   8  16   SEP #$20          ; Return to byte A.
07:BAF6   8  16   RTS
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/native-spatial-triggers.md`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `ROMExporter/MegaEDX/MMXCoreLoader.Breakables.cs`
- `XSharp/Engine/Entities/Logical/CameraGroup.cs`
- `XSharp/Engine/Demos/X3TerrainStart.cs`
- `XSharp/Engine/Entities/CameraEventSpawner.cs`
- `XSharp.Tests/X3CameraSlotTests.cs`
- `XSharp/Engine/Entities/Objects/Breakable.cs`
- `XSharp/Engine/Entities/Weapons/X3RideArmorShot.cs`
- `XSharp/Engine/Entities/Entity.cs`
- `XSharp/Engine/Entities/Sprite.cs`
- `docs/parity/native-code/x3/x3-pool-f7a8-24.md`
- `docs/parity/native-code/x3/x3-event-0e.md`

## Open questions

- The original review was static. Subsequent CPU controls bound the stage 04 admission and contact clocks below. Simultaneous admissions at all camera bands and time of first display remain open.
- CameraGroup.CanSpawnFromProximity compares Members and layout as well as the peer lifecycle. CameraGroup.OnThink retires named members. The native duplicate and enemy cleanup scans compare only ID after the occupancy and self filters. A reachable behavioral difference has not been demonstrated.
- Only stage 6 has two different placed groups. Their ranges [1280,2048) and [4608,5376) are disjoint and their child IDs differ. Camera transfers and imported state may need separate testing.
- The normal data bank is $06. No local selector or group bounds check occurs. All eight counts are nonzero. A zero count would wrap on the first decrement. ExportTerrainBlock rejects a zero mask, but the unplaced row 16 cannot establish a default package error.
- The collision, foreground and effect services are bounded here by their inputs and return tests. The visual result and persistence across a complete stage reload are not established.
- Regression. test_x3_current_motors.py loads stage 04 checkpoint 1 and runs the first three scene passes at X=2304. The controller at D=$1D28 persists on equality. Enemy D=$0D18 row 18 spawns first, D=$0D58 row 17 second, and the third pass reaches $03:C81A. In an isolated column crossing from 2175 to 2176 the same controller logic first chooses phase 4 on call three and removes both $1A slots on four. A leftward crossing from 2464 to 2463 retains both. This control sets D=$1D18 by omitting unrelated admissions.
- Contact control. After the latter crossing the test admits type 2 ID $0E at marker 72 ($3C:DEA6, file $1E5EA6), sets camera (3776,1024) and executes $00:D96E through the event pass with DBR=$06. The supplied wet Frog and pilot start at (3888,1183). Mapped Dash on t1 and Shot on t14,t46 produce upper and lower lethal contacts at t41,t57. $07:BA80 sets $1FE0 to 1 at t42 then 3 at t58, before $39:BB61. The current link $7E:FB6A clears only at t58. Each $07:BA9F reaches $02:C411 and queues 104 bytes at t46 and t62 respectively. Omit either shot to retain the controller. This is a controlled battle after separate admissions, with queues drained between visits.
- XSharp. docs/parity/native-x3-current-motors/README.md compares the actual Breakable and X3RideArmorShot visit order in isolated .NET captures at 62966228. Upper contact at horizontal separation 25 takes two visits longer to reduce HP to zero than on SNES. The historical Broken event occurs in the damage visit, one visit after the native bit in this case. At separation 24 the lower damage is late by one but Broken coincides with the bit. The fixture does not execute imported outputs or a whole stage.
