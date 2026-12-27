# X2 — Rematch pad overlay follows current integer player position until the negative marker

Entry `$03:EC5E` at file offset `$01EC5E` in the unheadered image. X2 USA, type 1 ID $10. On stage 12 the pad turns off player presentation at $2A:F0A8 before trying to reserve a 32-byte effect. Offset $1A follows the player by reading $09DD and $09E0 directly. The first ordinary $00:D008 scan after creation only initializes the effect. On later visits a negative +$0F retires it before either copy. Otherwise it keeps its own fractions, takes fresh player integer coordinates, advances the animation and then attempts display. D points to the small slot, DBR=$06, M8/X8 with binary arithmetic. The last transfer is a long tail return through the common clear or display helper. Neither return owns the checkpoint change.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$02 | 1 | Follow-player displacement $1A in the type $10 table. | `03:EB03` |
| Actor at D | +$0B | 1 | One-use descriptor selector $2C. | `03:EAC9`, `03:EACB` |
| Actor at D | +$0F | 1 | Negative at entry retires the effect before the next pose update. | `03:EC5E` |
| Actor at D | +$05 | 2 | Current integer X copied after pad displacement. | `03:EC6B` |
| Actor at D | +$08 | 2 | Current integer Y copied each accepted visit. | `03:EC70` |
| Low WRAM | $09DD | 2 | Integer player X, independent of the pad's original coordinate. | `03:EC68` |
| Low WRAM | $09E0 | 2 | Integer player Y. | `03:EC6D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:EB22` | `5E EC` | `03` | `03:EC5E` | `03:EB05` | Byte offset $1A selects the pad's player-tracking receiver. |
| `03:EB00` | `90 C6 08` | encoded | `08:C690` | `03:EAFF` | Install its first record and return long without a draw. |
| `03:EC63` | `5C DB 00` | encoded | `00:DB5C` | `03:EC62` | Retire through $00:DB5C. Zero +$00..+$03 and +$0E..+$0F but retain the last position. |
| `03:EC75` | `73 C6 08` | encoded | `08:C673` | `03:EC74` | Decrement the animation duration and advance if due. A new negative marker is tested next time. |
| `03:EC79` | `59 D8 00` | encoded | `00:D859` | `03:EC78` | Display against the tight camera window and return long. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:E89F` | `03689F` | `03:EAD0`, `03:EAF7`, `03:EAFC`, `03:EAF2` | 1 | 4 | 1 + 1 + 1 + 1 | 4 | Operand `06:E7EF`, first byte index 176. Parameter $2C, resource key $8F, sheet $82, animation zero, group zero. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:EAC9

Parameter consumer, reached through $03:EAC3 on the initialization visit.

```asm
; Source    M   X   Instruction       Interpretation
03:EAC9   8   8   LDA $0B           ; Read parameter $2C from +$0B.
03:EACB   8   8   STZ $0B           ; Consume it even before reading the descriptor.
03:EACD   8   8   ASL A             ; First byte shift.
03:EACE   8   8   ASL A             ; The second yields $B0.
03:EACF   8   8   TAY               ; Use that byte index for the four fields.
03:EAD0   8   8   LDA $E7EF,Y       ; Read the resource key at $06:E89F.
03:EAD3   8   8   TAX               ; Use it for the existing graphics and palette slot lookups.
```

### 03:EAF2

Remaining descriptor fields after the common resource setup.

```asm
; Source    M   X   Instruction       Interpretation
03:EAF2   8   8   LDA $E7F2,Y       ; Read display group zero.
03:EAF5   8   8   STA $12           ; Save the group.
03:EAF7   8   8   LDA $E7F0,Y       ; Fetch sheet $82.
03:EAFA   8   8   STA $16           ; Bind that sheet for this effect.
03:EAFC   8   8   LDA $E7F1,Y       ; Select animation zero.
03:EAFF   8   8   JML $08C690       ; Install its first record and return long without a draw.
```

### 03:EB03

Existing initialized effect dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:EB03   8   8   LDX $02           ; Read the pad action byte $1A.
03:EB05   8   8   JMP ($EB08,X)     ; Index by byte offset without shifting again.
```

### 03:EC5E

Marker check before recentering.

```asm
; Source    M   X   Instruction       Interpretation
03:EC5E   8   8   LDA $0F           ; Read animation flags.
03:EC60   8   8   BPL $03:EC66      ; Nonnegative means continue, including a one-count final transition.
03:EC62   8   8   JML $00DB5C       ; Retire through $00:DB5C. Zero +$00..+$03 and +$0E..+$0F but retain the last position.
```

### 03:EC66

Accepted marker. No parent record is read here.

```asm
; Source    M   X   Instruction       Interpretation
03:EC66   8   8   REP #$20          ; Select 16-bit copies with byte indexes.
03:EC68  16   8   LDA $09DD         ; Read the player's integer X from the low-memory mirror.
03:EC6B  16   8   STA $05           ; Store it at +$05 without changing fraction +$04.
03:EC6D  16   8   LDA $09E0         ; Read player Y from the low-memory mirror.
03:EC70  16   8   STA $08           ; Store it at +$08 without changing fraction +$07.
03:EC72  16   8   SEP #$20          ; Restore M8.
03:EC74   8   8   JSL $08C673       ; Decrement the animation duration and advance if due. A new negative marker is tested next time.
03:EC78   8   8   JML $00D859       ; Display against the tight camera window and return long.
```

## Sources

- `docs/parity/native-code/x2/x2-additional-checkpoints-12.md`
- `docs/parity/native-code/x2/x2-shared-03ec25.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-service-00d834.md`
- `docs/parity/native-code/x2/x2-actor-refleczer.md`
- `tools/parity/test_x2_bank04_stag_carry.py`
- `XSharp.Bosses.X2/Module.cs`
- `XSharp/Engine/Entities/Triggers/TriggerTeleport.cs`
- `tools/parity/test_x2_late_effects.py`

## Open questions

- The regression reconstructs the floor wait of the Flame Stag hub route at visit 100. Pad $1548 is at (440,922) with subtype five and player at (440,927). Clock = visit + 1. The fixture holds camera (312,784) and inhibits player presentation with $1F2B. It runs $00:CEAB through the end of the type-one pass, leaving both the pad and effect controllers active. The pad acts before $00:D008. At 124 it clears $09E6, starts its own timer at 24 and requests ID $10 parameter $2C. A full pool of 40 occupied headers costs the overlay only. Even then it writes checkpoint five and $1F36=$80 at visit 148.
- The free $1818 record still has prior integer position (457,912) at 124. It consumes $06:E89F, selects sheet $82 and selector zero, starts at $2F:D728 with duration one and never submits on this visit. At 125 through 141 it follows X=464 on odd visits and X=416 on even visits at Y=927. Both supplied fractions survive. On 141 the marker at +$0F becomes $80 and this last pose still reaches $00:D859. On 142 the header is released before another copy, so X remains 464 when the player is at 416. The pad timer is still six. Holding the small pass with $1F29 on 124 defers the first scan, last pose and release by one each. The checkpoint write stays at 148.
- The unmodified hub controls from test_x2_bank04_stag_carry also reach this receiver. The isolated comparison fixes the display gate, earlier position and fractions to separate the overlay from player motion. TeleportTrigger.Activate changes the origin and optionally velocity directly. In the reviewed X2 module the Flame Stag factory excludes stage 12. Neither site supplies this effect lifetime or the pad countdown. A future rematch handler should keep the transfer independent of both allocation and display. Visible output, palette assignment and the corresponding effects in the other titles remain open.
