# X1 — Fixed scene record and its position behind the small-record queue

X1 USA v1.0, $80:A441 at headerless file offset $002441. The last companion binds D to $0EE8 and tests only its phase byte. On zero it chooses pose eight of group $AD at integer (93,223). Every call attempts the standard view gate. The initial negative marker never releases this record and its duration never ticks here. A visible actor joins the same pointer list as the earlier small records, after them and before the display pass.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D = $0EE8 | +$01 | 1 | Setup latch, zero to one. | `80:A445`, `80:A449` |
| D = $0EE8 | +$05 | 2 | Integer X, initialized once. | `80:A464` |
| D = $0EE8 | +$08 | 2 | Integer Y, initialized once. | `80:A469` |
| D = $0EE8 | +$0E | 1 | View result, zero on rejection and $81 on acceptance, including full lists. | `80:A46D`, `82:8123` |
| D = $0EE8 | +$0F | 1 | Initial animation marker $80. This handler ignores the sign. | `80:A45B`, `80:A46D` |
| D = $0EE8 | +$11 | 1 | Output attributes. | `80:A44D` |
| D = $0EE8 | +$12 | 1 | Word-table offset two. | `80:A451`, `82:80E1` |
| D = $0EE8 | +$13 | 1 | Initial duration 16 survives repeated submissions. | `80:A45B`, `80:A46D` |
| D = $0EE8 | +$16 | 1 | Animation group $AD. | `80:A457`, `80:A45B` |
| D = $0EE8 | +$18 | 1 | Zero additional displacement. | `80:A453` |
| Low WRAM | $00E9 | 1 | Count 0..32 before the display pass. | `82:8120`, `82:8131`, `80:D62A` |
| Low WRAM | $09A0 | 64 | 32 pointer words. If all 31 small records submit and no other writer uses this list, the last word at $09DE receives $0EE8. | `82:812C`, `80:D630` |
| Group $AD at $AF:E88C | +$0010 | 2 | Selector $08. Add the word to the group base for $AF:E938. Initial duration 16, marker $80 and image $21. | `80:A45B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:A05B` | `41 A4` | `80` | `80:A441` | `80:A05A` | Last companion. |
| `80:A062` | `85 D5` | `80` | `80:D585` | `80:A061` | Display pass. |
| `80:A45C` | `07 8F 84` | encoded | `84:8F07` | `80:A45B` | Select pose. |
| `80:A46E` | `B4 80 82` | encoded | `82:80B4` | `80:A46D` | Standard gate. |
| `80:D634` | `BD D6` | `80` | `80:D6BD` | `80:D633` | Process the next pointer. |
| `82:80EC` | `20 81` | `82` | `82:8120` | `82:80E7` | Queue displacement two. |
| `AF:A207` | `8C E8 AF` | encoded | `AF:E88C` | `80:A45B` | Group $AD. Each selector addresses a relative word from this base. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:A054

End of the enclosing dispatch under DBR $86 and M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
80:A054   8   8   JSR $A2CD         ; Earlier small records can each claim one entry in $09A0.
80:A057   8   8   JSR $A371         ; The follower uses a different list, $0960.
80:A05A   8   8   JSR $A441         ; Fixed actor attempts $09A0 last.
80:A05D   8   8   PEA $0000
80:A060   8   8   PLD               ; Install D zero.
80:A061   8   8   JSR $D585         ; Consume the lists before testing the scene latch.
80:A064   8   8   LDA $1E48
80:A067   8   8   BEQ $80:A06E      ; The fixed actor's final attempt is still made when the enclosing scene has just cleared its active byte.
80:A069   8   8   JSR $8100
80:A06C   8   8   BRA $80:A045
```

### 80:A441

Byte accumulator and indexes, binary arithmetic for the standard view test. No incoming register or flag value selects the path.

```asm
; Source    M   X   Instruction       Interpretation
80:A441   8   8   PEA $0EE8
80:A444   8   8   PLD               ; D = $0EE8 until the caller restores zero.
80:A445   8   8   LDA $01           ; Only the local byte at $0EE9 gates setup. There is no status test.
80:A447   8   8   BNE $80:A46D      ; Any nonzero value bypasses all initialization.
80:A449   8   8   INC $01           ; Zero becomes one.
80:A44B   8   8   LDA #$01
80:A44D   8   8   STA $11           ; Display attribute byte one.
80:A44F   8   8   LDA #$02
80:A451   8   8   STA $12           ; Displacement two selects $09A0, count $E9.
80:A453   8   8   STZ $18           ; No additional tile displacement.
80:A455   8   8   LDA #$AD
80:A457   8   8   STA $16           ; Pose group $AD.
80:A459   8   8   LDA #$08
80:A45B   8   8   JSL $848F07       ; Selector eight initializes a single marked row at $AF:E938.
80:A45F   8   8   REP #$20
80:A461  16   8   LDA #$005D
80:A464  16   8   STA $05           ; Integer X = 93. Retain the fractional byte.
80:A466  16   8   LDA #$00DF
80:A469  16   8   STA $08           ; Integer Y = 223. Retain its fraction too.
80:A46B  16   8   SEP #$20
80:A46D   8   8   JSL $8280B4       ; Attempt submission on setup and every later call. No frame step or sign test on the pose marker.
80:A471   8   8   RTS               ; M8/X8 and D = $0EE8. Register and flag details depend on the view and capacity results. The caller immediately changes D.
```

### 82:80DF

Queue dispatch after acceptance, detailed in x1-service-8280b4.

```asm
; Source    M   X   Instruction       Interpretation
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12           ; Select by the byte written to +$12.
82:80E3   8   8   BPL $82:80E7
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; Offset two uses the second word.
```

### 82:8120

The list shared by the small records and the fixed actor.

```asm
; Source    M   X   Instruction       Interpretation
82:8120   8   8   LDA $00E9
82:8123   8   8   CMP #$20          ; At count 32 return with C set. The actor's accepted view byte remains $81.
82:8125   8   8   BCS $82:8134
82:8127   8   8   ASL A             ; A smaller count leaves C clear after doubling.
82:8128   8   8   TAX
82:8129   8   8   REP #$20
82:812B  16   8   TDC               ; B:A becomes the pointer $0EE8.
82:812C  16   8   STA $09A0,X       ; Write only a pointer, no copied coordinates.
82:812F  16   8   SEP #$20
82:8131   8   8   INC $00E9         ; N and Z clear after incrementing the count into 1..32.
82:8134   8   8   RTL
```

### 80:D623

Display consumer under D zero and DBR $8D, after the preceding queue.

```asm
; Source    M   X   Instruction       Interpretation
80:D623   8  16   STZ $0E           ; Start from index zero.
80:D625   8  16   LDA #$00
80:D627   8  16   XBA
80:D628   8  16   LDA $0E
80:D62A   8  16   CMP $E9           ; Stop at count $E9.
80:D62C   8  16   BCS $80:D63A
80:D62E   8  16   ASL A
80:D62F   8  16   TAY
80:D630   8  16   LDX $09A0,Y       ; Reload the actor address, in insertion order.
80:D633   8  16   JSR $D6BD         ; Output still performs item clipping and shared capacity checks.
80:D636   8  16   INC $0E
80:D638   8  16   BRA $80:D625      ; Proceed in pointer order.
```

## Sources

- `docs/parity/native-code/x1/x1-shared-80891b.md`
- `docs/parity/native-code/x1/x1-service-8280b4.md`
- `docs/parity/native-code/x1/x1-service-848fca.md`
- `XSharp/Engine/Entities/Sprite.cs`
- `XSharp/Engine/Entities/Effects/X1SmallExplosionEffect.cs`
- `XSharp/Engine/X1TransferTiming.cs`
- `tools/parity/test_x1_scene_services.py`

## Open questions

- Regression case. Seed 31 visible small records. The final queue word then holds $0EE8. Check consumer order and repeat starting at capacity 32. Move the camera across the Y boundary and confirm that even a rejected submission leaves the negative marker, phase and duration intact.
- Sprite.OutsideX1Viewport matches the integer origin margins for 256 by 224. X1SmallExplosionEffect can kill on view loss. This fixed record simply retries. Use a persistent scene lifetime and distinguish an accepted origin from a pointer insertion and from actual output.
- The full-list test is synthetic. Verify live occupancy and output clipping separately. No matching fixed record was established in X2 or X3.
