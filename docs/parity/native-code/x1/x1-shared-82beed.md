# X1 — Stage 01 linked head, descent threshold and 200-visit oscillation

X1 USA v1.0, $82:BEED at headerless file offset $013EED. The initial action of selector $23 with parameter zero commits its next step from the old integer Y and still takes the current movement. During the wait it negates the signed vertical rate only on odd global ticks. The last decrement selects action eight and still moves. The pulse at $82:C37E is shared with the later rising and diagonal paths.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D = $0E68 in the actor fixture | +$02 | 1 | Action byte. | `82:BE13`, `82:BEFE` |
| D = $0E68 in the actor fixture | +$03 | 1 | Substep byte. | `82:BEA9`, `82:BEEB`, `82:BF00` |
| D = $0E68 in the actor fixture | +$08 | 2 | Pre-motion integer Y. | `82:BEDC` |
| D = $0E68 in the actor fixture | +$0B | 1 | Unsigned parameter. | `82:BED5` |
| D = $0E68 in the actor fixture | +$1C | 2 | Signed upward rate in subpixels. | `82:BF0A`, `82:BF10` |
| D = $0E68 in the actor fixture | +$36 | 1 | Wait countdown. | `82:BEE7`, `82:BEF8` |
| Low WRAM | $0B9C | 1 | Global counter. Bit zero controls reversal. The low nibble controls the pulse. | `82:BF02`, `82:C37E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `82:BEA5` | `A9 BE` | `82` | `82:BEA9` | `82:BE15` | Action 6. |
| `82:BEEE` | `5D 82 82` | encoded | `82:825D` | `82:BEED` | Subtract the upward rate from the 24-bit Y position. The initial -384 increases Y by one and a half pixels. |
| `82:BEF2` | `EA 8E 84` | encoded | `84:8EEA` | `82:BEF1` | Advance pose six. |
| `82:BEF6` | `7E C3` | `82` | `82:C37E` | `82:BEF5` | Run the common global-counter check. |
| `82:BF15` | `5D 82 82` | encoded | `82:825D` | `82:BF14` | Vertical integration with the resulting sign. |
| `82:BF19` | `EA 8E 84` | encoded | `84:8EEA` | `82:BF18` | Advance the same pose. |
| `82:BF1D` | `7E C3` | `82` | `82:C37E` | `82:BF1C` | Tail jump even when the action changed. |
| `82:C388` | `A2 88 80` | encoded | `80:88A2` | `82:C387` | Queue a CPU request with position-derived auxiliary byte. |
| `82:BEAE` | `B4 BE` | `82` | `82:BEB4` | `82:BEAB` | Offset $00. Setup and first dynamic event. |
| `82:BEB0` | `D3 BE` | `82` | `82:BED3` | `82:BEAB` | Offset $02. Descend. |
| `82:BEB2` | `F8 BE` | `82` | `82:BEF8` | `82:BEAB` | Offset $04. Oscillate. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:CCBE` | `034CBE` | `82:BEDE` | 2 | 2 | 2 | 4 | Integer thresholds 768 and 1312 for parameter zero and one. Only the former is the observed entry from the stage event. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 82:BE13

Linked head $23, active lifecycle in x1-event-14. D is the regular actor, DBR $86, binary mode, M8 and X8.

```asm
; Source    M   X   Instruction       Interpretation
82:BE13   8   8   LDX $02           ; Even byte offset, not an ordinal.
82:BE15   8   8   JSR ($BE9F,X)     ; The selected action returns to $82:BE18 before terrain and movement history.
```

### 82:BEA9

Action six dispatcher from x1-event-14.

```asm
; Source    M   X   Instruction       Interpretation
82:BEA9   8   8   LDX $03
82:BEAB   8   8   JMP ($BEAE,X)     ; The short return belongs to the action call above.
```

### 82:BED3

Step two. Setup and the first event allocation are in x1-event-12.

```asm
; Source    M   X   Instruction       Interpretation
82:BED3   8   8   REP #$20
82:BED5  16   8   LDA $0B           ; Keep the parameter byte.
82:BED7  16   8   AND #$00FF
82:BEDA  16   8   ASL A             ; Double it for word thresholds.
82:BEDB  16   8   TAX
82:BEDC  16   8   LDA $08
82:BEDE  16   8   CMP $CCBE,X       ; Compare unsigned integer Y before movement.
82:BEE1  16   8   SEP #$20
82:BEE3   8   8   BCC $82:BEED      ; SEP did not change carry. Both sides continue to the movement helper.
82:BEE5   8   8   LDA #$C8
82:BEE7   8   8   STA $36           ; Arm 200. No decrement on this visit.
82:BEE9   8   8   LDA #$04
82:BEEB   8   8   STA $03           ; Select oscillation.
```

### 82:BEED

Step two tail.

```asm
; Source    M   X   Instruction       Interpretation
82:BEED   8   8   JSL $82825D       ; Subtract the upward rate from the 24-bit Y position. The initial -384 increases Y by one and a half pixels.
82:BEF1   8   8   JSL $848EEA       ; Advance pose six.
82:BEF5   8   8   JMP $C37E         ; Run the common global-counter check.
```

### 82:BEF8

Step four, including its final visit.

```asm
; Source    M   X   Instruction       Interpretation
82:BEF8   8   8   DEC $36           ; Byte decrement.
82:BEFA   8   8   BNE $82:BF02
82:BEFC   8   8   LDA #$08
82:BEFE   8   8   STA $02           ; Select action eight on zero.
82:BF00   8   8   STZ $03           ; Clear the substep without skipping the rest of this visit.
82:BF02   8   8   LDA $0B9C
82:BF05   8   8   LSR A             ; Shift global parity to carry.
82:BF06   8   8   BCC $82:BF14      ; Even ticks use the old speed.
82:BF08   8   8   REP #$20
82:BF0A  16   8   LDA $1C
82:BF0C  16   8   EOR #$FFFF        ; Negate the signed word on odd ticks only.
82:BF0F  16   8   INC A
82:BF10  16   8   STA $1C           ; The changed sign persists.
82:BF12  16   8   SEP #$20
```

### 82:BF14

Step four movement.

```asm
; Source    M   X   Instruction       Interpretation
82:BF14   8   8   JSL $82825D       ; Vertical integration with the resulting sign.
82:BF18   8   8   JSL $848EEA       ; Advance the same pose.
82:BF1C   8   8   JMP $C37E         ; Tail jump even when the action changed.
```

### 82:C37E

Shared by steps two and four here and by action eight.

```asm
; Source    M   X   Instruction       Interpretation
82:C37E   8   8   LDA $0B9C
82:C381   8   8   AND #$0F          ; Test low four bits of the global counter, independent of the actor countdown.
82:C383   8   8   BNE $82:C38B      ; Nonzero returns immediately.
82:C385   8   8   LDA #$35
82:C387   8   8   JSL $8088A2       ; Queue a CPU request with position-derived auxiliary byte.
82:C38B   8   8   RTS               ; Return to $82:BE18.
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

- Regression case. Start both type-two controller visits at the original stage 01 parameter-zero record. Count head visits from one and set $0B9C to the visit number modulo 256. Visit 2 emits $12 at (6400,752). Visit 24 finishes at Y 769. Visit 25 arms 200 and moves to Y 770.5. The four-visit cycle then goes through 772, 770.5, 769 and 770.5. Visit 225 reaches action eight, step zero, still at 770.5.
- The reviewed type-two export and level-loader paths do not expose this linked-head state machine. Preserve the distinction between the conditional type-two allocation, the every-sixteenth-tick CPU request and the later event's eight-tick effect cadence. A timer that alternates direction on every visit would change the path.
- The fixture copies requested bounds to effective limits, keeps the player and camera center at the placement and does not update followers or effect sprites. History and event slots do run. The second threshold is covered with a synthetic action entry. Gameplay cadence and X2 or X3 equivalents remain open.
