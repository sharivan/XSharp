# X2 — Slidame prior field range changes the lethal ladder visit

X2 USA, $01:D784 at headerless file offset $00D784. At Counter Hunter I marker 40, a single variable in camera follow changes the timing of the left field. A previous range request allows one-side damage in ladder action $2A on visit 323. When vertical follow removes the field from range, contact waits until visit 327 in the $26 transition.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Fifth left field at D=$15D8 | +$0E | 1 | Previous range after the high-bit clear, then the next request. | `00:CFFF`, `01:D782`, `00:D856`, `00:D882` |
| Low WRAM | $1E60 | 2 | Integer scroll Y before camera follow. | `00:D848`, `00:DE45` |
| Low WRAM | $1E5D | 2 | Integer scroll X before camera follow. | `00:D839`, `00:DE41` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:D787` | `22 D8 01` | encoded | `01:D822` | `01:D786` | Primary contact gate. |
| `01:D78B` | `51 D6 08` | encoded | `08:D651` | `01:D78A` | Secondary pass. |
| `00:DE52` | `BD DE` | `00` | `00:DEBD` | `00:DE51` | Vertical focus. |
| `00:DE55` | `9E DE` | `00` | `00:DE9E` | `00:DE54` | Horizontal focus. |
| `00:DE58` | `7F DE` | `00` | `00:DE7F` | `00:DE57` | Limit X. |
| `00:DE5B` | `60 DE` | `00` | `00:DE60` | `00:DE5A` | Limit Y. |
| `00:DE5E` | `8F E0` | `00` | `00:E08F` | `00:DE5D` | Clamp the result. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:CFFD

Regular field scan with D=$15D8 for the fifth left field.

```asm
; Source    M   X   Instruction       Interpretation
00:CFFD   8   8   LDA #$80
00:CFFF   8   8   TRB $0E           ; Clear bit seven. Previous $81 and $01 both leave one. Previous $80 and zero both leave zero.
00:D001   8   8   LDA $0A           ; Select the handler for the occupied class.
00:D003   8   8   ASL A
00:D004   8   8   TAX
```

### 01:D780

At this field the parent checks have already passed. Enter in M8/X16.

```asm
; Source    M   X   Instruction       Interpretation
01:D780   8  16   SEP #$30
01:D782   8   8   LDA $0E           ; Load the remaining range byte before the current position update.
01:D784   8   8   BEQ $01:D796      ; Zero skips both calls. A later positive range comparison does not repeat this test in the current field visit.
01:D786   8   8   JSL $01D822       ; Resolve penetration and direction. On visit 323 the enabled field pushes player X from 872 to 876.
01:D78A   8   8   JSL $08D651       ; Apply the secondary contact pass.
01:D78E   8   8   LDA $2C
```

### 00:D834

Refresh the range byte after moving this field.

```asm
; Source    M   X   Instruction       Interpretation
00:D834   8   8   REP #$20
00:D836  16   8   SEC
00:D837  16   8   LDA $05
00:D839  16   8   SBC $1E5D         ; Subtract the old camera X. The field has already reached 861 on visit 323.
00:D83C  16   8   CLC
00:D83D  16   8   ADC #$0060
00:D840  16   8   CMP #$01C0        ; Keep relative X from −96 through +351.
00:D843  16   8   BCS $00:D854
00:D845  16   8   SEC
00:D846  16   8   LDA $08
00:D848  16   8   SBC $1E60         ; Subtract the old camera Y from the field anchor 2911.
00:D84B  16   8   CLC
00:D84C  16   8   ADC #$0050
00:D84F  16   8   CMP #$0180        ; Unsigned compare after adding 80. Relative Y from −80 through +303 qualifies. The tested moving values are $FFFC, $FFFE, $FFFF, $0001 and $0001.
00:D852  16   8   BCC $00:D87E      ; Visit 326 is the first success in this five-visit window for the vertical follow control.
00:D854  16   8   SEP #$20
00:D856   8   8   STZ $0E           ; Out of range, clear both request bits.
00:D858   8   8   RTL
```

### 00:D87E

Accepted range, M16/X8.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Record $81. Contact will see the low bit on the next scan.
```

### 00:DE41

Camera follow with D=$1E58. It runs after the field and the body.

```asm
; Source    M   X   Instruction       Interpretation
00:DE41  16   8   LDA $05
00:DE43  16   8   STA $22           ; Preserve the camera X used by the range test.
00:DE45  16   8   LDA $08
00:DE47  16   8   STA $24           ; Preserve the camera Y used by the range test.
00:DE49  16   8   LDA $0C
00:DE4B  16   8   EOR #$FFFF
00:DE4E  16   8   INC A
00:DE4F  16   8   STA $1A
00:DE51  16   8   JSR $DEBD         ; Apply vertical focus. Only the lower target changes in the main paired ascent.
00:DE54  16   8   JSR $DE9E
00:DE57  16   8   JSR $DE7F
00:DE5A  16   8   JSR $DE60         ; Cap each vertical move to eight pixels in this fixture.
00:DE5D  16   8   JMP $E08F         ; Apply the remaining limits.
```

## Sources

- `docs/parity/native-code/x2/x2-actor-slidame.md`
- `docs/parity/native-code/x2/x2-pool-f59a-03.md`
- `docs/parity/native-code/x2/x2-camera-scroll.md`
- `tools/parity/test_x2_slidame_exit.py`
- `tools/parity/test_x2_slidame_kick.py`
- `tools/parity/test_x2_slidame_pressure.py`
- `tools/parity/test_x2_slidame_contact.py`
- `XSharp.Enemies.X2/Enemies/Functional/Slidame.cs`
- `XSharp.Enemies.X2/Enemies/Functional/SlidameFieldContact.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp.Enemies.X2/Enemies/Functional/SlidameSideDevice.cs`
- `tools/parity/test_x2_slidame_approach.py`

## Open questions

- The fixture supplies the actual foreground and type 3 marker, body slot, initial scroll at marker minus (128,112), player fall with +$2F=8 and 16 HP, default button mapping, clock and empty queues. Each pass from zero maps a raw pad at $00:E52E and runs $00:CE73 through its own return. The main routes have no later edits to player, actors, map, HP, contact or mode. Each independent control below specifies its intervention. Starts relative to markers 56, 55 and 40 are (0,+63), (−40,+15) and (−40,+31). The initial standing rectangle samples empty materials. The CPU still runs camera follow. The fixture supplies 0 to 256 focus bands on both axes ($1E82 and $1E86 each $0100) and verifies the original scroll after each main visit. A separate initial fork with both limits zero runs the same $00:DE41 on visit one, moves the camera by (+8,+8) and yields the same player state for these first two visits. No claim about camera admission, checkpoint bounds, adjacent events, visibility at these positions, asynchronous work, save restoration, rendering or frame time.
- Use marker 40 with neutral controls through visit 240, Right on 241–252, Down on 253–296 and neutral on 297. Fork after 297, setting only the second copy's lower vertical focus target $1E82 to zero. Hold Up from 298 in both. At the end of 322 both players are at (872 + 208/256, 2995 + 64/256) with 16 HP, upward speed 376/256 and action $2A. Both fields are at (860,2911), but scroll Y is 2816 or 2995 and the flags at $15E6 are $81 or zero respectively.
- On 323, the stable view permits contact and the body queues $8C with horizontal bits 2. The moving view skips both calls. Against the old scroll positions 2995, 2993 and 2992 on 323–325, the field stays beyond the upper margin. The updated camera reaches 2990 at the end of 325. At 326 the same field qualifies again after its contact check, while the player requests $26. On 327 player Y reaches 2967, X moves to 876 and contact $CA suffices for $8C. In both routes the initial 16 HP become $80, the direct lethal result. Neither reproduces a living lockup.
- Independently replace just the flags at $15E6 before visit 323 by zero, one, $80 or $81 in both camera states. Only one and $81 cause damage. The refreshed range byte at the end of that visit always agrees with camera position, including when the overwritten value has reversed the damage outcome.
- XSharp master 999a448e642383ac27becbd99b747a622864db12. See docs/parity/cloud-reviews/field-reports-2026-12-27.md B37–B38 and docs/parity/x2-slidame-closed-fields.md at that revision. The comparison is source-only. SlidameSideDevice.cs lines 560–589 already checks contactVisible before contact and assigns it from −96 ≤ X < 352 and −80 ≤ Y < 304 relative to camera. SlidameFieldContact.Crushes allows one side on a ladder. These controls isolate a one-visit dependency in that model. The actual managed camera sample order, admission from a checkpoint and the visibility of the ladder in a normal run are separate questions.
