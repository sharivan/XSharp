# X1 — X1 type 1 ID $18 water-surface follower and periodic child

The $80:F3CF slot at $80:F3FF reaches $82:EF0D via $80:F4C7. SEP #$30 at $80:D361 and $80:D386 establishes byte A/X. Type 1, parameter 0 records occur at $85:85AB (stage 01 index 0 at 128,352), $85:87CB and $85:8847 (stage 02 indices 2 and 18 at 128,624 and 1456,672). Raw packed X flags are 0, 4 and 4. The first call rejects any other occupied matching ID. Later calls follow the player and use a rounded Y plus eight for the full $0E water-surface comparison. This differs from the direct player marker probe. Repeated player modes 4, 2 or $14 can create ID $0C parameter $83 once per four clock phases. Mode history also advances on skipped frames. A comparison with XSharp should include the no-draw branches, clock phase, pool pressure and temporary write across record boundaries.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Small actor direct page | +$00 | 1 | Active byte of the $20-byte slot. Duplicate retirement clears it. | `82:839A` |
| Small actor direct page | +$01 | 1 | Zero requests duplicate check and initialization. Nonzero tracks the player. | `82:EF0D`, `82:EF1C` |
| Small actor direct page | +$02 | 1 | Local mode. Values 0, 2 and 4 are set. Only 4 has a distinct status check. | `82:EF8D`, `82:EFAE`, `82:EFC2`, `82:EFE0`, `82:EFF0` |
| Small actor direct page | +$03 | 1 | Byte latch incremented on sequence selection. Branch tests zero versus nonzero, including wrap. | `82:EF93`, `82:EFB0`, `82:EFC4`, `82:EFE2`, `82:EFF2` |
| Small actor direct page | +$05 | 2 | Tracked X coordinate, used to seed the child. | `82:EF3A`, `82:F021` |
| Small actor direct page | +$08 | 2 | Rounded Y coordinate, used for the material sample and child placement. | `82:EF45`, `82:F00F` |
| Small actor direct page | +$0A | 1 | Pool-local type byte used for dispatch and duplicate comparison. | `80:D36B`, `80:D392`, `84:A24C` |
| Small actor direct page | +$0F | 1 | Sign bit releases mode 4 before the next sequence step. | `82:EFEC` |
| Small actor direct page | +$11 | 1 | Output attribute $25 or $65 according to player bit 6. | `82:EFA2` |
| Small actor direct page | +$12 | 1 | Presentation byte explicitly cleared on entry. | `82:EF24` |
| Small actor direct page | +$16 | 1 | Sequence group $2B. | `82:EF2C` |
| Small actor direct page | +$18 | 1 | Copy of long RAM $7F8229. | `82:EF22` |
| Small actor direct page | +$1F | 1 | Last player mode even when drawing was skipped. Starts at $FF. | `82:EF28`, `82:EF64`, `82:EF71`, `82:EF7E`, `82:EF89`, `82:EFAB` |
| Small actor direct page | +$29 | 2 | Borrowed probe bytes beyond the slot. For adjacent records these alias the next +$09 and +$0A. The original word is restored before any branch. | `82:EF47`, `82:EF4D`, `82:EF55` |
| Allocated child indexed by X | +$00 | 1 | Occupancy incremented only when the allocator succeeds. | `82:F000` |
| Allocated child indexed by X | +$0A | 1 | Child ID $0C. | `82:F005` |
| Allocated child indexed by X | +$0B | 1 | Child parameter $83. | `82:F00A` |
| Allocated child indexed by X | +$05 | 2 | Integer X displaced by -8 through +7. | `82:F02B` |
| Allocated child indexed by X | +$08 | 2 | Integer Y displaced by +16. | `82:F014` |
| Low RAM | $0B9C | 1 | Two low clock bits gate the spawn attempt. | `82:EFCE` |
| Low RAM | $0BAA | 1 | Player state compared against 4, 2, $14 and zero. | `82:EF5F`, `82:EF6C`, `82:EF79`, `82:EF84`, `82:EFA8` |
| Low RAM | $0BAD | 2 | Player integer X. | `82:EF37` |
| Low RAM | $0BB0 | 2 | Player integer Y. | `82:EF3C` |
| Low RAM | $0BB9 | 1 | Bit 6 selects the submitted orientation. | `82:EF9B` |
| Low RAM | $0000 | 2 | Scratch word for the masked displacement. | `82:F01E`, `82:F028` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F3FF` | `C7 F4` | `80` | `80:F4C7` | `80:D36F` | Local ID $18 selects this word in table $F3CF. |
| `80:F4C8` | `0D EF 82` | encoded | `82:EF0D` | `80:F4C7` | Long entry of the selected controller. |
| `82:EF12` | `3A A2 84` | encoded | `84:A23A` | `82:EF11` | Same-pool duplicate test. |
| `82:EF19` | `98 83 82` | encoded | `82:8398` | `82:EF18` | Duplicate rejection. |
| `82:EF50` | `A0 90 84` | encoded | `84:90A0` | `82:EF4F` | Probe with saved offsets. |
| `82:EFA5` | `B4 80 82` | encoded | `82:80B4` | `82:EFA4` | Submit a visible record. |
| `82:EFD6` | `FA EF` | `82` | `82:EFFA` | `82:EFD5` | Optional child allocation. |
| `82:EFFB` | `D3 82 82` | encoded | `82:82D3` | `82:EFFA` | Small-slot allocator. |
| `82:F018` | `86 90 84` | encoded | `84:9086` | `82:F017` | Source of the four-bit X displacement. |
| `82:EF31` | `07 8F 84` | encoded | `84:8F07` | `82:EF30` | Start a sequence for selector $2B. |
| `82:EFB5` | `07 8F 84` | encoded | `84:8F07` | `82:EFB4` | Start a sequence for selector $2B. |
| `82:EFC9` | `07 8F 84` | encoded | `84:8F07` | `82:EFC8` | Start a sequence for selector $2B. |
| `82:EFE7` | `07 8F 84` | encoded | `84:8F07` | `82:EFE6` | Start a sequence for selector $2B. |
| `82:EFBB` | `EA 8E 84` | encoded | `84:8EEA` | `82:EFBA` | Step the current sequence. |
| `82:EFD9` | `EA 8E 84` | encoded | `84:8EEA` | `82:EFD8` | Step the current sequence. |
| `82:EFF5` | `EA 8E 84` | encoded | `84:8EEA` | `82:EFF4` | Step the current sequence. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D36B

Dispatch an active slot using a doubled byte ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D36B   8   8   LDA $0A           ; Read the current direct-page ID.
80:D36D   8   8   ASL A             ; Double it for a word index.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Index the $80:F3CF program-bank table.
```

### 80:D392

Dispatch an active slot using a doubled byte ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D392   8   8   LDA $0A           ; Read the current direct-page ID.
80:D394   8   8   ASL A             ; Double it for a word index.
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Index the $80:F3CF program-bank table.
```

### 80:F4C7

Long-call bridge for local ID $18.

```asm
; Source    M   X   Instruction       Interpretation
80:F4C7   8   8   JSL $82EF0D       ; Enter this controller with the slot as direct page.
80:F4CB   8   8   RTS               ; Return to the slot dispatcher.
```

### 82:EF0D

Admit only when no other matching small slot exists.

```asm
; Source    M   X   Instruction       Interpretation
82:EF0D   8   8   LDA $01           ; Nonzero initialization byte goes straight to the tracking pass.
82:EF0F   8   8   BNE $82:EF35
82:EF11   8   8   JSL $84A23A       ; Count other occupied slots of the same ID in units of two.
82:EF15   8   8   TYA               ; TYA sets Z from the final byte count.
82:EF16   8   8   BEQ $82:EF1C
82:EF18   8   8   JML $828398       ; Retire the duplicate by clearing three local words.
```

### 82:EF1C

Initialize the admitted slot and return before tracking.

```asm
; Source    M   X   Instruction       Interpretation
82:EF1C   8   8   INC $01           ; Mark this slot initialized.
82:EF1E   8   8   LDA $7F8229       ; Copy the runtime byte from long RAM.
82:EF22   8   8   STA $18
82:EF24   8   8   STZ $12           ; Clear presentation byte +$12.
82:EF26   8   8   LDA #$FF
82:EF28   8   8   STA $1F           ; Seed previous player mode with $FF.
82:EF2A   8   8   LDA #$2B
82:EF2C   8   8   STA $16           ; Use selector $2B.
82:EF2E   8   8   LDA #$03
82:EF30   8   8   JSL $848F07       ; Start sequence 3. No direct submission on this call.
82:EF34   8   8   RTL
```

### 82:EF35

Align to player, probe material and restore borrowed storage.

```asm
; Source    M   X   Instruction       Interpretation
82:EF35   8   8   REP #$21          ; Clear carry and switch A to a word. Indices stay bytes.
82:EF37  16   8   LDA $0BAD
82:EF3A  16   8   STA $05           ; Copy the player integer X.
82:EF3C  16   8   LDA $0BB0
82:EF3F  16   8   ADC #$0008        ; Round Y with (Y + 8) AND $FFF0, wrapping at 16 bits.
82:EF42  16   8   AND #$FFF0
82:EF45  16   8   STA $08
82:EF47  16   8   LDA $29           ; Save the word past the end of this $20-byte slot.
82:EF49  16   8   PHA
82:EF4A  16   8   LDA #$0800
82:EF4D  16   8   STA $29           ; Set signed probe offsets X = 0 and Y = +8.
82:EF4F  16   8   JSL $8490A0       ; Sample at the aligned origin plus the temporary offsets.
82:EF53  16   8   TAX               ; Keep only the low result byte in X before restoring +$29.
82:EF54  16   8   PLA
82:EF55  16   8   STA $29
82:EF57  16   8   SEP #$20
82:EF59   8   8   CPX #$0E          ; Any material except $0E updates history and skips drawing.
82:EF5B   8   8   BNE $82:EFA8
```

### 82:EF5D

Compare player mode $04.

```asm
; Source    M   X   Instruction       Interpretation
82:EF5D   8   8   LDA #$04
82:EF5F   8   8   CMP $0BAA         ; Mismatch tries the next case.
82:EF62   8   8   BNE $82:EF6A
82:EF64   8   8   CMP $1F           ; Equality with the saved mode takes the periodic path.
82:EF66   8   8   BEQ $82:EFCE
82:EF68   8   8   BRA $82:EFC0      ; A newly observed match starts sequence 3.
```

### 82:EF6A

Compare player mode $02.

```asm
; Source    M   X   Instruction       Interpretation
82:EF6A   8   8   LDA #$02
82:EF6C   8   8   CMP $0BAA         ; Mismatch tries the next case.
82:EF6F   8   8   BNE $82:EF77
82:EF71   8   8   CMP $1F           ; Equality with the saved mode takes the periodic path.
82:EF73   8   8   BEQ $82:EFCE
82:EF75   8   8   BRA $82:EFC0      ; A newly observed match starts sequence 3.
```

### 82:EF77

Compare player mode $14.

```asm
; Source    M   X   Instruction       Interpretation
82:EF77   8   8   LDA #$14
82:EF79   8   8   CMP $0BAA         ; Mismatch tries the next case.
82:EF7C   8   8   BNE $82:EF84
82:EF7E   8   8   CMP $1F           ; Equality with the saved mode takes the periodic path.
82:EF80   8   8   BEQ $82:EFCE
82:EF82   8   8   BRA $82:EFC0      ; A newly observed match starts sequence 3.
```

### 82:EF84

Handle player mode zero and suppress other modes.

```asm
; Source    M   X   Instruction       Interpretation
82:EF84   8   8   LDA $0BAA
82:EF87   8   8   BNE $82:EFA8      ; Skip rendering for remaining nonzero modes.
82:EF89   8   8   LDA $1F
82:EF8B   8   8   BNE $82:EFDE      ; Transition into zero starts sequence 5.
82:EF8D   8   8   LDA $02
82:EF8F   8   8   CMP #$04
82:EF91   8   8   BEQ $82:EFEC      ; During state 4, test sequence status before stepping.
82:EF93   8   8   LDX $03           ; A nonzero latch steps the active sequence. Zero restarts sequence 4.
82:EF95   8   8   BNE $82:EFBA
82:EF97   8   8   BRA $82:EFAE
```

### 82:EF99

Choose orientation, submit and record player mode.

```asm
; Source    M   X   Instruction       Interpretation
82:EF99   8   8   LDA #$25
82:EF9B   8   8   BIT $0BB9         ; BIT copies player flags bit 6 into V.
82:EF9E   8   8   BVC $82:EFA2
82:EFA0   8   8   LDA #$65
82:EFA2   8   8   STA $11           ; Store $25 if V clear or $65 if set.
82:EFA4   8   8   JSL $8280B4       ; Draw this record.
82:EFA8   8   8   LDA $0BAA         ; Even suppressed updates refresh the remembered mode.
82:EFAB   8   8   STA $1F
82:EFAD   8   8   RTL
```

### 82:EFAE

Enter the latched mode-zero loop.

```asm
; Source    M   X   Instruction       Interpretation
82:EFAE   8   8   STZ $02           ; Clear local mode, increment the latch and select sequence 4.
82:EFB0   8   8   INC $03
82:EFB2   8   8   LDA #$04
82:EFB4   8   8   JSL $848F07
82:EFB8   8   8   BRA $82:EF99      ; Join submission.
```

### 82:EFBA

Continue the latched sequence.

```asm
; Source    M   X   Instruction       Interpretation
82:EFBA   8   8   JSL $848EEA       ; Advance the existing sequence before submission.
82:EFBE   8   8   BRA $82:EF99
```

### 82:EFC0

Enter one of the three tracked nonzero modes.

```asm
; Source    M   X   Instruction       Interpretation
82:EFC0   8   8   LDA #$02
82:EFC2   8   8   STA $02           ; Store local mode 2 and increment the latch.
82:EFC4   8   8   INC $03
82:EFC6   8   8   LDA #$03
82:EFC8   8   8   JSL $848F07       ; Select sequence 3 for the new player mode.
82:EFCC   8   8   BRA $82:EF99
```

### 82:EFCE

Use the global clock to gate an optional child.

```asm
; Source    M   X   Instruction       Interpretation
82:EFCE   8   8   LDA $0B9C
82:EFD1   8   8   BIT #$03          ; Only clock phases divisible by four attempt the child.
82:EFD3   8   8   BNE $82:EFD8
82:EFD5   8   8   JSR $EFFA         ; Ignore pool exhaustion and continue.
82:EFD8   8   8   JSL $848EEA       ; Step the sequence on every repeated match.
82:EFDC   8   8   BRA $82:EF99
```

### 82:EFDE

Observe the transition to player mode zero.

```asm
; Source    M   X   Instruction       Interpretation
82:EFDE   8   8   LDA #$04
82:EFE0   8   8   STA $02           ; Set local mode 4 and increment the latch.
82:EFE2   8   8   INC $03
82:EFE4   8   8   LDA #$05
82:EFE6   8   8   JSL $848F07       ; Start sequence 5.
82:EFEA   8   8   BRA $82:EF99
```

### 82:EFEC

Check state 4 completion before stepping.

```asm
; Source    M   X   Instruction       Interpretation
82:EFEC   8   8   LDA $0F
82:EFEE   8   8   BPL $82:EFF4      ; When status is nonnegative keep state 4 and its latch.
82:EFF0   8   8   STZ $02           ; A set sign bit clears both local mode and latch.
82:EFF2   8   8   STZ $03
82:EFF4   8   8   JSL $848EEA       ; Even the clearing pass still steps the sequence before drawing.
82:EFF8   8   8   BRA $82:EF99
```

### 82:EFFA

Try the same small-slot pool.

```asm
; Source    M   X   Instruction       Interpretation
82:EFFA   8   8   JSL $8282D3       ; The allocator returns byte A and word X.
```

### 82:EFFE

Test the allocator result.

```asm
; Source    M   X   Instruction       Interpretation
82:EFFE   8  16   BNE $82:F030      ; Nonzero skips every child write and restores byte indices.
```

### 82:F000

Publish a child with randomized integer X.

```asm
; Source    M   X   Instruction       Interpretation
82:F000   8  16   INC $0000,X       ; Activate the reserved record.
82:F003   8  16   LDA #$0C
82:F005   8  16   STA $000A,X       ; Child ID $0C in this pool.
82:F008   8  16   LDA #$83
82:F00A   8  16   STA $000B,X       ; Child parameter $83.
82:F00D   8  16   REP #$21
82:F00F  16  16   LDA $08
82:F011  16  16   ADC #$0010
82:F014  16  16   STA $0008,X       ; Place it sixteen pixels below the aligned Y.
82:F017  16  16   JSL $849086       ; Obtain a variable word for the horizontal displacement.
82:F01B  16  16   AND #$000F        ; Retain a value from zero through fifteen.
82:F01E  16  16   STA $0000
82:F021  16  16   LDA $05
82:F023  16  16   SEC
82:F024  16  16   SBC #$0008
82:F027  16  16   CLC
82:F028  16  16   ADC $0000
82:F02B  16  16   STA $0005,X       ; X = tracked X - 8 + low nibble, giving -8 through +7.
82:F02E  16  16   SEP #$20
```

### 82:F030

Restore dispatcher widths on both outcomes.

```asm
; Source    M   X   Instruction       Interpretation
82:F030   8  16   SEP #$10          ; SEP returns indices to bytes.
82:F032   8   8   RTS
```

### 84:A23A

Count other matching records across the small pool.

```asm
; Source    M   X   Instruction       Interpretation
84:A23A   8   8   REP #$30          ; Both register classes become words.
84:A23C  16  16   LDY #$0000
84:A23F  16  16   LDX #$1928
84:A242  16  16   LDA $0000,X       ; Skip records whose initial word is zero.
84:A245  16  16   BEQ $84:A261
84:A247  16  16   SEP #$20
84:A249   8  16   LDA $000A,X       ; Compare byte IDs against the current record.
84:A24C   8  16   CMP $0A
84:A24E   8  16   REP #$20
84:A250  16  16   BNE $84:A261
84:A252  16  16   TXA
84:A253  16  16   STA $0000,Y       ; Save the matching base at low RAM indexed by Y before testing self.
84:A256  16  16   TDC
84:A257  16  16   STA $002C
84:A25A  16  16   CPX $002C
84:A25D  16  16   BEQ $84:A261      ; The current record does not advance the count.
84:A25F  16  16   INY               ; Increment twice per other match.
84:A260  16  16   INY
84:A261  16  16   TXA
84:A262  16  16   CLC
84:A263  16  16   ADC #$0020        ; Stride $20 from $1928 up to but excluding $1D08.
84:A266  16  16   TAX
84:A267  16  16   CMP #$1D08
84:A26A  16  16   BCC $84:A242
84:A26C  16  16   SEP #$30          ; Return both classes as bytes.
84:A26E   8   8   RTL
```

### 82:8398

Clear three words without recycling a placement here.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear occupancy and first-run state, the local mode/latch and +$0E/$0F.
82:839C  16   8   STZ $02
82:839E  16   8   STZ $0E
82:83A0  16   8   SEP #$20          ; Restore byte A.
82:83A2   8   8   RTL
```

### 82:82D3

Look for an empty two-byte header.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30          ; Enter word mode.
82:82D5  16  16   LDX #$1928
82:82D8  16  16   LDA $0000,X       ; First zero word wins.
82:82DB  16  16   BEQ $82:833B
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Each record spans $20 bytes.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8
82:82E8  16  16   SEP #$20          ; Full pool returns A=1 with Z clear and X still a word.
82:82EA   8  16   LDA #$01
82:82EC   8  16   RTL
```

### 82:833B

Report success with a word-sized index.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set Z and restore byte A while leaving X at the free record.
82:833D   8  16   RTL
```

## Sources

- `docs/parity/native-code/x1/x1-service-8490a0.md`
- `docs/parity/native-code/x1/x1-player-states.md`
- `docs/parity/native-code/x1/x1-water-surface.md`
- `XSharpShared/Engine/Collision/CollisionData.cs`
- `XSharp.LevelSandbox/Assets/Levels/X1/01.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X1/02.xlevel`

## Open questions

- Static X1 review. Stage tuples do not establish which record survives simultaneous admission. The duplicate service writes a scratch list even before testing self.
- No runtime check of the final slot borrowing the next pool, visibility of the child or C# equivalence. The initialization shown here does not explicitly reset +$02 or +$03.
