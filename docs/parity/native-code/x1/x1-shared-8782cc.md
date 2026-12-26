# X1 — Charged cutter trail, owner history and marker timing

X1 USA v1.0, $87:82CC at headerless file offset $0382CC. The type-three effect selects a blade sample using bit zero of the old image, copies the two integer coordinates, then advances the child pose. Movement two of a rightward launch shows child image ten at X 136 and movement three shows image eleven at X 128. The corresponding blade X values are 144 and 152. The owner pointer comes from $83:A2B2 in x1-shared-83a232.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Group $97 at $AF:E13A | +$0002 | 2 | Selector $01. Add the word to the group base for $AF:E158. Initial duration 1, marker $00 and image $08. | `87:82EE` |
| D = child in $0C98..$0DF8 | +$01 | 1 | Primary state. | `87:82D2`, `87:82DD` |
| D = child in $0C98..$0DF8 | +$05 | 2 | Integer trail X. | `87:8306`, `87:8312` |
| D = child in $0C98..$0DF8 | +$08 | 2 | Integer trail Y. | `87:830B`, `87:8317` |
| D = child in $0C98..$0DF8 | +$0B | 1 | Mirrored blade offset. | `87:82D0` |
| D = child in $0C98..$0DF8 | +$0C | 2 | Blade slot address. | `87:82CE`, `87:82F5` |
| D = child in $0C98..$0DF8 | +$16 | 1 | Pose group. | `87:82EA` |
| D = child in $0C98..$0DF8 | +$17 | 1 | Old image bit zero selects the sample. | `87:82FC` |
| D = child in $0C98..$0DF8 | +$18 | 1 | Displacement. | `87:82E4` |
| Owner in $1228..$13E8 | +$00 | 1 | Owner occupancy. | `87:82F7` |
| Owner in $1228..$13E8 | +$0B | 1 | Launch offset. | `87:82CC`, `87:82CE` |
| Owner in $1228..$13E8 | +$28 | 2 | Latest integer X. | `87:8303` |
| Owner in $1228..$13E8 | +$2D | 2 | Oldest integer X. | `87:830F` |
| Owner in $1228..$13E8 | +$3A | 2 | Latest integer Y. | `87:8308` |
| Owner in $1228..$13E8 | +$3E | 2 | Oldest integer Y. | `87:8314` |
| Low WRAM | $1F31 | 1 | Effect count on this path. | `87:82DF`, `87:8321` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F78F` | `CC 82 87` | encoded | `87:82CC` | `80:F78E` | Dispatch the blade's trail. |
| `87:82EF` | `07 8F 84` | encoded | `84:8F07` | `87:82EE` | Load pose one. |
| `87:831A` | `EA 8E 84` | encoded | `84:8EEA` | `87:8319` | Advance the child pose. The helper preserves flags and DBR. |
| `87:831E` | `B4 80 82` | encoded | `82:80B4` | `87:831D` | Tail call for presentation with the selected coordinates and the new image. |
| `87:8325` | `98 83 82` | encoded | `82:8398` | `87:8324` | Clear the effect's first two words and +$0E word, then RTL. |
| `80:F77D` | `8E F7` | `80` | `80:F78E` | `80:D4A0` | Effect type three. |
| `87:82D7` | `DB 82` | `87` | `87:82DB` | `87:82D4` | Offset $00. Initialize. |
| `87:82D9` | `F3 82` | `87` | `87:82F3` | `87:82D4` | Offset $02. Follow the current slot occupant. |
| `AF:A1C5` | `3A E1 AF` | encoded | `AF:E13A` | `87:82EE` | Group $97. Each selector addresses a relative word from this base. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D4A0

Effect pass after the weapon sweep at $80:D23D. The ordinary $80:D450 pass visits all twelve $20-byte slots. With $1F13 nonzero the alternate $80:D46D pass omits positive-status child updates.

```asm
; Source    M   X   Instruction       Interpretation
80:D4A0   8   8   JMP ($F777,X)     ; D selects the effect, X holds twice the byte type. Type three indexes $80:F77D.
```

### 80:F78E

Short bridge in bank $80.

```asm
; Source    M   X   Instruction       Interpretation
80:F78E   8   8   JSL $8782CC       ; Dispatch the blade's trail.
80:F792   8   8   RTS
```

### 87:82CC

M8/X8 and DBR $86 with D at the current effect. The owner word indexes mirrored low WRAM through DBR.

```asm
; Source    M   X   Instruction       Interpretation
87:82CC   8   8   LDY #$0B          ; Offset into the blade.
87:82CE   8   8   LDA ($0C),Y       ; Read the owner's launch offset even before testing occupancy.
87:82D0   8   8   STA $0B           ; Mirror this byte every update.
87:82D2   8   8   LDX $01
87:82D4   8   8   JMP ($82D7,X)     ; Index by primary state zero or two.
```

### 87:82DB

Initialization has no position copy or presentation call.

```asm
; Source    M   X   Instruction       Interpretation
87:82DB   8   8   LDA #$02
87:82DD   8   8   STA $01           ; Activate.
87:82DF   8   8   INC $1F31         ; Count this child on initialization.
87:82E2   8   8   LDA #$0C
87:82E4   8   8   STA $18           ; Trail displacement.
87:82E6   8   8   STZ $12
87:82E8   8   8   LDA #$97
87:82EA   8   8   STA $16           ; Use the main group's second selector.
87:82EC   8   8   LDA #$01
87:82EE   8   8   JSL $848F07       ; Load pose one.
87:82F2   8   8   RTL               ; Return to $80:F792.
```

### 87:82F3

Active update. Read owner status with M8/X16. Nonzero is sufficient regardless of type.

```asm
; Source    M   X   Instruction       Interpretation
87:82F3   8   8   REP #$10
87:82F5   8  16   LDX $0C           ; Read the 16-bit blade address.
87:82F7   8  16   LDA $0000,X
87:82FA   8  16   BEQ $87:8321      ; Zero status releases the child.
87:82FC   8  16   LDA $17           ; Previous image and pending flag.
87:82FE   8  16   LSR A             ; Bit zero goes to carry.
87:82FF   8  16   REP #$20          ; M16 preserves carry.
87:8301  16  16   BCC $87:830F      ; An even old image selects the oldest pair.
87:8303  16  16   LDA $0028,X       ; Odd old image uses recent owner X.
87:8306  16  16   STA $05
87:8308  16  16   LDA $003A,X       ; Recent owner Y.
87:830B  16  16   STA $08
87:830D  16  16   BRA $87:8319      ; Join pose advance.
```

### 87:830F

Even old image.

```asm
; Source    M   X   Instruction       Interpretation
87:830F  16  16   LDA $002D,X       ; Oldest X.
87:8312  16  16   STA $05
87:8314  16  16   LDA $003E,X       ; Oldest Y.
87:8317  16  16   STA $08
```

### 87:8319

After both coordinates are stored.

```asm
; Source    M   X   Instruction       Interpretation
87:8319  16  16   JSL $848EEA       ; Advance the child pose. The helper preserves flags and DBR.
87:831D  16  16   JML $8280B4       ; Tail call for presentation with the selected coordinates and the new image.
```

### 87:8321

Empty owner, M8/X16.

```asm
; Source    M   X   Instruction       Interpretation
87:8321   8  16   DEC $1F31         ; Release one initialized effect.
87:8324   8  16   JML $828398       ; Clear the effect's first two words and +$0E word, then RTL.
```

## Sources

- `docs/parity/native-code/x1/x1-boomerang-cutter.md`
- `docs/parity/native-code/x1/x1-pool-f6a5-0e.md`
- `docs/parity/native-code/x1/x1-service-848fca.md`
- `docs/parity/native-code/x1/x1-service-80d2c1.md`
- `XSharp/Engine/Players/X1BoomerangCutterControl.cs`
- `XSharp/Engine/Entities/Weapons/X1BoomerangCutterWeapon.cs`
- `XSharp/Engine/NativeBoomerangCutter.cs`
- `XSharp/Engine/Entities/Effects/X1BoomerangCutterTrail.cs`
- `tools/parity/test_x1_bank83_weapons.py`

## Open questions

- Regression case. For both directions over 39 movements the child takes the blade center from one movement earlier on even visits and three earlier on odd visits, clamped to setup and floored to integer pixels. Four new children in the ordinary pass increment $1F31 four times, while the restricted pass at $80:D245 leaves it unchanged in the same fixture.
- X1BoomerangCutterControl.TrailPosition selects oldest on even TrailImage and recent on odd. Step advances the entry after movement. Sampling the managed property after that advance uses the opposite parity from the CPU test. X1BoomerangCutterTrail.Sync also tests object lifetime, whereas a synthetic live replacement in the native slot continues to supply history until its occupancy byte clears.
- These checks establish update order and the presentation flag. Visibility on the display, actual slot reuse, frame scheduling of the managed child and interrupts are separate questions. The probes start with clean effect records and empty queues.
