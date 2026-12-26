# X1 — Linked head, four eight-tick turning arcs and a signed half-step

X1 USA v1.0, $82:C125 at headerless file offset $014125. Action four chooses one of four 16-byte rows or returns to pursuit without turning. The initial vector is loaded on setup and used for seven moves. The next fourteen vectors last eight moves each. A high-bit terminator changes orientation and schedules pursuit without another move. Without a terrain interruption, that gives 119 integrations in 120 post-setup visits.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Group $30 at $AF:BAB9 | +$0000 | 2 | Selector $00. Add the word to the group base for $AF:BAEF. Initial duration 12, marker $00 and image $00. | `82:C14A`, `82:C1D9` |
| D = $0E68 in the actor fixture | +$02 | 1 | Action byte. | `82:BE13`, `82:C13E`, `82:C179` |
| D = $0E68 in the actor fixture | +$03 | 1 | Setup latch. | `82:C125`, `82:C140`, `82:C158`, `82:C17B` |
| D = $0E68 in the actor fixture | +$05 | 2 | Integer head X. | `82:C161` |
| D = $0E68 in the actor fixture | +$08 | 2 | Integer head Y. | `82:C1AB` |
| D = $0E68 in the actor fixture | +$0B | 1 | Room parameter. | `82:C180` |
| D = $0E68 in the actor fixture | +$1A | 2 | Rightward subpixel rate. | `82:C26D` |
| D = $0E68 in the actor fixture | +$1C | 2 | Upward subpixel rate. | `82:C277` |
| D = $0E68 in the actor fixture | +$27 | 1 | Whole HP byte for the threshold test. | `82:C193` |
| D = $0E68 in the actor fixture | +$33 | 1 | Orientation bit six. | `82:C142`, `82:C146`, `82:C167` |
| D = $0E68 in the actor fixture | +$36 | 1 | Current vector countdown. | `82:C129`, `82:C12F`, `82:C1D5` |
| D = $0E68 in the actor fixture | +$38 | 1 | Byte index across the four rows. | `82:C131`, `82:C1CC`, `82:C255` |
| D = $0E68 in the actor fixture | +$3E | 1 | Force marker consumed on the same-side path. | `82:C171`, `82:C173` |
| Low WRAM | $0BAD | 2 | Player X, unsigned integer. | `82:C15E` |
| Low WRAM | $0BB0 | 2 | Player Y, unsigned integer. | `82:C1AD` |
| Low WRAM | $0000 | 2 | First threshold. | `82:C18A`, `82:C1B2` |
| Low WRAM | $0002 | 2 | Second threshold, subject to HP replacement. | `82:C190`, `82:C1A0`, `82:C1C7` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `82:BEA3` | `25 C1` | `82` | `82:C125` | `82:BE15` | Action 4. |
| `82:C136` | `55 C2` | `82` | `82:C255` | `82:C135` | Return Z set for a valid vector. A high-bit sentinel returns Z clear. |
| `82:C14B` | `07 8F 84` | encoded | `84:8F07` | `82:C14A` | Restore pose zero without moving. |
| `82:C150` | `0A 82 82` | encoded | `82:820A` | `82:C14F` | Integrate signed rates without acceleration. |
| `82:C154` | `EA 8E 84` | encoded | `84:8EEA` | `82:C153` | Advance the pose. |
| `82:C1CF` | `55 C2` | `82` | `82:C255` | `82:C1CE` | Load the initial vector without integrating it. |
| `82:C1DA` | `07 8F 84` | encoded | `84:8F07` | `82:C1D9` | Initialize pose zero. |
| `AF:A090` | `B9 BA AF` | encoded | `AF:BAB9` | `82:C14A` | Group $30. Each selector addresses a relative word from this base. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:CCB6` | `034CB6` | `82:C187` | 2 | 2 | 2 | 4 | First Y thresholds 512 and 928. |
| `86:CCBA` | `034CBA` | `82:C18D` | 2 | 2 | 2 | 4 | Second Y thresholds 576 and 1120 before the HP substitution. |
| `86:CC62` | `034C62` | `82:C257` | 64 | 1 | 2 | 65 | Four rows with fifteen direction bytes and one $FF terminator each. Overlapping word loads also read $86:CCA2. That byte is not another direction. |
| `86:EE37` | `036E37` | `82:C265`, `82:C26F` | 8 | 4 | 2 + 2 | 32 | Vector indices 0 through 7. The four turn rows omit headings eight and 24. |
| `86:EE5B` | `036E5B` | `82:C265`, `82:C26F` | 15 | 4 | 2 + 2 | 60 | Operand `86:EE37`, first byte index 36. Vector indices 9 through 23. The four turn rows omit headings eight and 24. |
| `86:EE9B` | `036E9B` | `82:C265`, `82:C26F` | 7 | 4 | 2 + 2 | 28 | Operand `86:EE37`, first byte index 100. Vector indices 25 through 31. The four turn rows omit headings eight and 24. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 82:BE13

Linked head $23, active lifecycle in x1-event-14. D is the regular actor, DBR $86, binary mode, M8 and X8.

```asm
; Source    M   X   Instruction       Interpretation
82:BE13   8   8   LDX $02           ; Even byte offset, not an ordinal.
82:BE15   8   8   JSR ($BE9F,X)     ; The selected action returns to $82:BE18 before terrain and movement history.
```

### 82:C125

Turning action.

```asm
; Source    M   X   Instruction       Interpretation
82:C125   8   8   LDX $03
82:C127   8   8   BEQ $82:C158      ; Zero latch enters setup.
82:C129   8   8   DEC $36           ; Byte countdown even though action two used a word here.
82:C12B   8   8   BNE $82:C14F      ; Nonzero continues the current rate.
82:C12D   8   8   LDA #$08
82:C12F   8   8   STA $36           ; Reload eight and select the next byte.
82:C131   8   8   INC $38
82:C133   8   8   REP #$20
82:C135  16   8   JSR $C255         ; Return Z set for a valid vector. A high-bit sentinel returns Z clear.
82:C138  16   8   SEP #$20
82:C13A   8   8   BEQ $82:C14F      ; SEP leaves Z unchanged. Valid vectors move immediately.
82:C13C   8   8   LDA #$02
82:C13E   8   8   STA $02           ; A terminator selects action two.
82:C140   8   8   STZ $03
82:C142   8   8   LDA $33
82:C144   8   8   EOR #$40          ; Toggle orientation bit six.
82:C146   8   8   STA $33
82:C148   8   8   LDA #$00
82:C14A   8   8   JSL $848F07       ; Restore pose zero without moving.
82:C14E   8   8   RTS
```

### 82:C14F

Normal turn tick.

```asm
; Source    M   X   Instruction       Interpretation
82:C14F   8   8   JSL $82820A       ; Integrate signed rates without acceleration.
82:C153   8   8   JSL $848EEA       ; Advance the pose.
82:C157   8   8   RTS
```

### 82:C158

Initial side check.

```asm
; Source    M   X   Instruction       Interpretation
82:C158   8   8   INC $03           ; Mark setup complete.
82:C15A   8   8   REP #$20
82:C15C  16   8   LDX #$40          ; Default orientation toward the right, including an X tie.
82:C15E  16   8   LDA $0BAD
82:C161  16   8   CMP $05
82:C163  16   8   BCS $82:C167
82:C165  16   8   LDX #$00          ; Strictly left player changes target to zero.
82:C167  16   8   CPX $33
82:C169  16   8   BNE $82:C17E      ; A different target enters arc selection immediately.
82:C16B  16   8   SEP #$20
82:C16D   8   8   TXA
82:C16E   8   8   EOR #$40          ; For the same direction try the opposite orientation.
82:C170   8   8   TAX
82:C171   8   8   LDA $3E
82:C173   8   8   STZ $3E           ; STZ preserves Z from the force marker load.
82:C175   8   8   BNE $82:C17E      ; An earlier boundary violation can force this turn.
82:C177   8   8   LDA #$02
82:C179   8   8   STA $02           ; Otherwise choose pursuit without an arc.
82:C17B   8   8   STZ $03
82:C17D   8   8   RTS
```

### 82:C17E

Arc row selection.

```asm
; Source    M   X   Instruction       Interpretation
82:C17E   8   8   REP #$20
82:C180  16   8   LDA $0B
82:C182  16   8   AND #$007F        ; Only the low seven parameter bits matter.
82:C185  16   8   ASL A
82:C186  16   8   TAY
82:C187  16   8   LDA $CCB6,Y       ; Lower Y threshold for the parameter.
82:C18A  16   8   STA $0000
82:C18D  16   8   LDA $CCBA,Y       ; Second threshold.
82:C190  16   8   STA $0002
82:C193  16   8   LDA $27
82:C195  16   8   AND #$00FF        ; Test the entire HP byte, including any high flag.
82:C198  16   8   CMP #$0024
82:C19B  16   8   BCC $82:C1A3      ; Below 36 keeps both thresholds.
82:C19D  16   8   LDA #$7F00        ; Otherwise replace the second with $7F00.
82:C1A0  16   8   STA $0002
82:C1A3  16   8   LDY #$00
82:C1A5  16   8   CPX #$40
82:C1A7  16   8   BEQ $82:C1AB      ; Right target starts in row zero. Left target starts at byte 32.
82:C1A9  16   8   LDY #$20
82:C1AB  16   8   LDA $08
82:C1AD  16   8   CMP $0BB0
82:C1B0  16   8   BCC $82:C1C0      ; A player strictly below the head skips this first test.
82:C1B2  16   8   CMP $0000
82:C1B5  16   8   BCC $82:C1C0      ; Below the first threshold also skips it.
82:C1B7  16   8   TYA
82:C1B8  16   8   AND #$00FF
82:C1BB  16   8   CLC
82:C1BC  16   8   ADC #$0010        ; Select the adjacent row sixteen bytes later.
82:C1BF  16   8   TAY
```

### 82:C1C0

Fallback and first rate.

```asm
; Source    M   X   Instruction       Interpretation
82:C1C0  16   8   TYX
82:C1C1  16   8   BEQ $82:C1C7      ; Row zero can still take its neighbor.
82:C1C3  16   8   CPY #$20
82:C1C5  16   8   BNE $82:C1CC      ; Only row offsets zero and 32 need the second test. A is still the head's integer Y for those cases.
82:C1C7  16   8   CMP $0002
82:C1CA  16   8   BCS $82:C1B7      ; Y at or beyond the second threshold adds sixteen.
82:C1CC  16   8   STY $38           ; Save the row start.
82:C1CE  16   8   JSR $C255         ; Load the initial vector without integrating it.
82:C1D1  16   8   SEP #$20
82:C1D3   8   8   LDA #$08
82:C1D5   8   8   STA $36           ; Arm eight.
82:C1D7   8   8   LDA #$00
82:C1D9   8   8   JSL $848F07       ; Initialize pose zero.
82:C1DD   8   8   RTS
```

### 82:C255

Short helper, M16 and X8.

```asm
; Source    M   X   Instruction       Interpretation
82:C255  16   8   LDY $38           ; Byte index.
82:C257  16   8   LDA $CC62,Y       ; Read a word even at the final byte of the fourth row.
82:C25A  16   8   AND #$00FF        ; Discard the overlapping high byte.
82:C25D  16   8   BIT #$0080
82:C260  16   8   BNE $82:C27C      ; High bit terminates without changing stored velocities.
82:C262  16   8   ASL A             ; Four bytes per signed vector.
82:C263  16   8   ASL A
82:C264  16   8   TAX
82:C265  16   8   LDA $EE37,X       ; Rightward word.
82:C268  16   8   CLC
82:C269  16   8   BPL $82:C26C      ; CLC preserved N. Copy the sign to carry before rotating.
82:C26B  16   8   SEC
82:C26C  16   8   ROR A             ; Arithmetic right shift, rounding a negative odd value down.
82:C26D  16   8   STA $1A
82:C26F  16   8   LDA $EE39,X       ; Upward word.
82:C272  16   8   CLC
82:C273  16   8   BPL $82:C276
82:C275  16   8   SEC
82:C276  16   8   ROR A             ; The same signed halving.
82:C277  16   8   STA $1C
82:C279  16   8   LDA #$0000        ; Return Z set for a valid pair.
82:C27C  16   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-event-14.md`
- `docs/parity/native-code/x1/x1-event-12.md`
- `docs/parity/native-code/x1/x1-camera-scroll.md`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `tools/parity/native_placements.py`
- `tools/parity/test_x1_bank81_effects.py`
- `tools/parity/test_x1_bank82_successors.py`

## Open questions

- Regression case. Isolate all four arc choices starting at (6400,640). The two right targets move +216 horizontal subpixels over the turn, the left targets -280. A forced same-side turn at Y 576 and HP 35 chooses row 48, while HP 36 selects row 32. The original parameter-one stage fixture turns from visit 265 to 385 inclusive. The parameter-zero fixture instead reaches the floor before its sentinel and selects action six.
- No dedicated implementation of this stage 01 linked head was found in the reviewed level paths. The asymmetric result comes from signed halving of odd components and the shortened first vector. Independent rounding toward zero or spending eight steps on the first vector changes the endpoint and movement history.
- The complete arc fixtures stop at the action return before terrain and player contact. The two original placements retain terrain, with the camera center held at the placement. No full encounter, damage chronology, follower rendering or cross-title equivalence is asserted.
