# X1 — Mine cart wreck, previous marker and descending fragment packet

X1 USA v1.0, $88:9B12 at headerless file offset $041B12. The wrecked cart tests the old signed marker before advancing selector three. With substate zero at entry it offers fragments on wreck visit nine and first moves on ten. It stops the packet on the first failed allocation. The positive $2B subtypes preserve the supplied velocities and bounce plane, unlike the negative Sky Claw subtypes.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$02 | 1 | Wreck substate. | `88:9A13`, `88:9A2B`, `88:9A5B` |
| Actor direct page | +$0F | 1 | Prior marker. | `88:9A52` |
| Actor direct page | +$11 | 1 | Cart attributes. | `88:9B2B` |
| Actor direct page | +$1A | 4 | Horizontal and upward 8.8 speeds. | `88:9A36`, `88:9A3D`, `88:9A42` |
| Fragment X or D | +$0A | 2 | Small ID and variant. | `88:9B22`, `88:9B28`, `83:F982` |
| Fragment X or D | +$0C | 2 | One-use bounce plane. | `88:9B3D`, `83:F9C1` |
| Fragment X or D | +$1A | 4 | Horizontal then upward speed. | `88:9B56`, `88:9B64`, `83:F9CA` |
| Fragment X or D | +$1E | 2 | Gravity and horizontal deceleration. | `88:9B30`, `88:9B35` |
| Group $43 at $AF:C166 | +$0006 | 2 | Selector $03. Add the word to the group base for $AF:C194. Initial duration 2, marker $00 and image $00. | `88:9A4D` |
| Group $43 at $AF:C166 | +$0008 | 2 | Selector $04. Add the word to the group base for $AF:C19F. Initial duration 2, marker $80 and image $09. | `83:F9B1` |
| Group $43 at $AF:C166 | +$000A | 2 | Selector $05. Add the word to the group base for $AF:C1A4. Initial duration 2, marker $80 and image $0A. | `83:F9B1` |
| Group $43 at $AF:C166 | +$000C | 2 | Selector $06. Add the word to the group base for $AF:C1A9. Initial duration 2, marker $80 and image $0B. | `83:F9B1` |
| Group $43 at $AF:C166 | +$000E | 2 | Selector $07. Add the word to the group base for $AF:C1AE. Initial duration 2, marker $80 and image $0C. | `83:F9B1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `88:97C3` | `09 9A` | `88` | `88:9A09` | `88:97BC` | Wreck. |
| `88:9A23` | `29 9A` | `88` | `88:9A29` | `88:9A15` | Offset $00. Setup. |
| `88:9A25` | `52 9A` | `88` | `88:9A52` | `88:9A15` | Offset $02. Wait. |
| `88:9A27` | `62 9A` | `88` | `88:9A62` | `88:9A15` | Offset $04. Motion. |
| `88:9A0A` | `6E 80 82` | encoded | `82:806E` | `88:9A09` | Check broad range before the substate. |
| `88:9A10` | `87 83 82` | encoded | `82:8387` | `88:9A0F` | Release and clear placement on failure. |
| `88:9A1F` | `B4 80 82` | encoded | `82:80B4` | `88:9A1E` | Only odd clock visits can submit. |
| `88:9A2E` | `AB A4 84` | encoded | `84:A4AB` | `88:9A2D` | Request ordinary explosion before configuring motion. |
| `88:9A4E` | `07 8F 84` | encoded | `84:8F07` | `88:9A4D` | Start selector three. |
| `88:9A57` | `12 9B` | `88` | `88:9B12` | `88:9A56` | Attempt the packet before advancing. |
| `88:9A5E` | `EA 8E 84` | encoded | `84:8EEA` | `88:9A5D` | Tick even on fragment visit. |
| `88:9A63` | `74 81 82` | encoded | `82:8174` | `88:9A62` | Apply gravity before integrating. No pose advance. |
| `88:9B18` | `D3 82 82` | encoded | `82:82D3` | `88:9B17` | Locate first free slot. |
| `88:9B4C` | `86 90 84` | encoded | `84:9086` | `88:9B4B` | Horizontal draw. |
| `88:9B5A` | `86 90 84` | encoded | `84:9086` | `88:9B59` | Vertical draw. |
| `80:F523` | `45 F9 83` | encoded | `83:F945` | `80:F522` | Shared initialization. |
| `83:F9B2` | `07 8F 84` | encoded | `84:8F07` | `83:F9B1` | Start sequence. |
| `83:F9D1` | `6E 80 82` | encoded | `82:806E` | `83:F9D0` | Range gate before motion. |
| `83:F9D7` | `98 83 82` | encoded | `82:8398` | `83:F9D6` | Release outside. |
| `83:F9DB` | `74 81 82` | encoded | `82:8174` | `83:F9DA` | Gravity and motion. |
| `83:F9DF` | `EA 8E 84` | encoded | `84:8EEA` | `83:F9DE` | Pose then parity test as in x1-shared-87c646. |
| `AF:A0C9` | `66 C1 AF` | encoded | `AF:C166` | `88:9A4D` | Group $43. Each selector addresses a relative word from this base. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:CE61` | `034E61` | `88:9B25` | 8 | 1 | 1 | 8 | DBR $86. Subtypes, read in descending order. |
| `86:CE69` | `034E69` | `88:9B53` | 4 | 2 | 2 | 8 | DBR $86. Horizontal words +256, +768, -256, -512. Index is first draw AND six. |
| `86:CE71` | `034E71` | `88:9B61` | 4 | 2 | 2 | 8 | DBR $86. Upward words +768, +1280, +384, +512. Index is next draw AND six. |
| `86:E025` | `036025` | `83:F95A`, `83:F977`, `83:F9AE`, `83:F972` | 4 | 4 | 1 + 1 + 1 + 1 | 16 | DBR $86. Variant zero through three select resource, group, sequence and queue offset. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 88:97BA

Cart $2B direct page, DBR $86, M8/X8, binary mode.

```asm
; Source    M   X   Instruction       Interpretation
88:97BA   8   8   LDX $01
88:97BC   8   8   JMP ($97BF,X)     ; Primary four.
```

### 88:9A09

Wreck as in x1-pool-f6a5-1b.

```asm
; Source    M   X   Instruction       Interpretation
88:9A09   8   8   JSL $82806E       ; Check broad range before the substate.
88:9A0D   8   8   BCC $88:9A13
88:9A0F   8   8   JML $828387       ; Release and clear placement on failure.
```

### 88:9A13

Wreck dispatch.

```asm
; Source    M   X   Instruction       Interpretation
88:9A13   8   8   LDX $02
88:9A15   8   8   JSR ($9A23,X)     ; Offsets zero, two and four.
88:9A18   8   8   LDA $0B9C
88:9A1B   8   8   LSR A             ; Global clock parity.
88:9A1C   8   8   BCC $88:9A22
88:9A1E   8   8   JSL $8280B4       ; Only odd clock visits can submit.
88:9A22   8   8   RTL
```

### 88:9A29

First wreck visit.

```asm
; Source    M   X   Instruction       Interpretation
88:9A29   8   8   LDA #$02
88:9A2B   8   8   STA $02           ; Substate two.
88:9A2D   8   8   JSL $84A4AB       ; Request ordinary explosion before configuring motion.
88:9A31   8   8   REP #$20
88:9A33  16   8   LDA #$0100
88:9A36  16   8   BIT $1A
88:9A38  16   8   BPL $88:9A3D      ; Horizontal plus one if stored speed is nonnegative, else minus one.
88:9A3A  16   8   LDA #$FF00
88:9A3D  16   8   STA $1A
88:9A3F  16   8   LDA #$0400
88:9A42  16   8   STA $1C           ; Upward four.
88:9A44  16   8   LDA #$0040
88:9A47  16   8   STA $1E           ; Gravity $40 and no horizontal deceleration.
88:9A49  16   8   SEP #$20
88:9A4B   8   8   LDA #$03
88:9A4D   8   8   JSL $848F07       ; Start selector three.
88:9A51   8   8   RTS
```

### 88:9A52

Suspended.

```asm
; Source    M   X   Instruction       Interpretation
88:9A52   8   8   LDA $0F
88:9A54   8   8   BPL $88:9A5D      ; Test prior sign.
88:9A56   8   8   JSR $9B12         ; Attempt the packet before advancing.
88:9A59   8   8   LDA #$04
88:9A5B   8   8   STA $02           ; Next substate four regardless of capacity.
88:9A5D   8   8   JSL $848EEA       ; Tick even on fragment visit.
88:9A61   8   8   RTS
```

### 88:9A62

Moving.

```asm
; Source    M   X   Instruction       Interpretation
88:9A62   8   8   JSL $828174       ; Apply gravity before integrating. No pose advance.
88:9A66   8   8   RTS
```

### 88:9B12

Fragment packet.

```asm
; Source    M   X   Instruction       Interpretation
88:9B12   8   8   REP #$10
88:9B14   8  16   LDY #$0007        ; Eight attempts maximum, descending from seven.
88:9B17   8  16   JSL $8282D3       ; Locate first free slot.
88:9B1B   8  16   BNE $88:9B6D      ; First failure aborts.
88:9B1D   8  16   INC $0000,X
88:9B20   8  16   LDA #$2B
88:9B22   8  16   STA $000A,X       ; Small $2B.
88:9B25   8  16   LDA $CE61,Y       ; Read variant sequence 1, 1, 3, 3, 2, 1, 2, 0.
88:9B28   8  16   STA $000B,X
88:9B2B   8  16   LDA $11
88:9B2D   8  16   STA $0011,X       ; Copy entire cart attribute byte.
88:9B30   8  16   STZ $001F,X       ; No horizontal deceleration.
88:9B33   8  16   LDA #$40
88:9B35   8  16   STA $001E,X       ; Gravity $40.
88:9B38   8  16   REP #$20
88:9B3A  16  16   LDA #$0C80
88:9B3D  16  16   STA $000C,X       ; Bounce Y = 3200.
88:9B40  16  16   LDA $05
88:9B42  16  16   STA $0005,X
88:9B45  16  16   LDA $08
88:9B47  16  16   STA $0008,X       ; Integer positions only.
88:9B4A  16  16   PHY               ; Save descending index around two draws.
88:9B4B  16  16   JSL $849086       ; Horizontal draw.
88:9B4F  16  16   AND #$0006
88:9B52  16  16   TAY
88:9B53  16  16   LDA $CE69,Y
88:9B56  16  16   STA $001A,X       ; Store horizontal speed.
88:9B59  16  16   JSL $849086       ; Vertical draw.
88:9B5D  16  16   AND #$0006
88:9B60  16  16   TAY
88:9B61  16  16   LDA $CE71,Y
88:9B64  16  16   STA $001C,X       ; Store upward speed.
88:9B67  16  16   PLY
88:9B68  16  16   SEP #$20
88:9B6A   8  16   DEY
88:9B6B   8  16   BPL $88:9B17      ; Decrement through zero.
88:9B6D   8  16   SEP #$10
88:9B6F   8   8   RTS               ; M8/X8, D and DBR unchanged. On completion Y = $FF, N set and Z clear. Failure Y = first unfilled index, C set, N and Z clear. A and X scratch.
```

### 80:F522

Small $2B D.

```asm
; Source    M   X   Instruction       Interpretation
80:F522   8   8   JSL $83F945       ; Shared initialization.
80:F526   8   8   RTS
```

### 83:F945

Child initialization, positive-subtype path as in x1-shared-83baca.

```asm
; Source    M   X   Instruction       Interpretation
83:F945   8   8   LDA $01
83:F947   8   8   BNE $83:F9B5
83:F949   8   8   INC $01
83:F94B   8   8   REP #$30
83:F94D  16  16   LDA $0B
83:F94F  16  16   AND #$007F
83:F952  16  16   ASL A
83:F953  16  16   ASL A
83:F954  16  16   TAY               ; Four bytes per variant.
83:F955  16  16   SEP #$20
83:F957   8  16   LDA #$00
83:F959   8  16   XBA
83:F95A   8  16   LDA $E025,Y       ; Resource $46.
83:F95D   8  16   TAX
83:F95E   8  16   LDA $7F8200,X
83:F962   8  16   STA $18
83:F964   8  16   LDA $11
83:F966   8  16   AND #$70          ; Keep bits four through six.
83:F968   8  16   STA $11
83:F96A   8  16   LDA $7F8300,X
83:F96E   8  16   AND #$0F
83:F970   8  16   TSB $11
83:F972   8  16   LDA $E028,Y       ; Queue offset two.
83:F975   8  16   STA $12
83:F977   8  16   LDA $E026,Y       ; Group $43.
83:F97A   8  16   STA $16
83:F97C   8  16   STZ $10
83:F97E   8  16   REP #$20
83:F980  16  16   BIT $0A
83:F982  16  16   BPL $83:F9A3      ; All variants here bypass velocity replacement.
```

### 83:F9A3

Resume after velocity setup.

```asm
; Source    M   X   Instruction       Interpretation
83:F9A3  16  16   TDC
83:F9A4  16  16   SEC
83:F9A5  16  16   SBC #$1928
83:F9A8  16  16   SEP #$20
83:F9AA   8  16   AND #$20
83:F9AC   8  16   STA $0B           ; Slot parity replaces variant.
83:F9AE   8  16   LDA $E027,Y       ; Selectors four through seven.
83:F9B1   8  16   JML $848F07       ; Start sequence.
```

### 83:F9B5

Later child visit.

```asm
; Source    M   X   Instruction       Interpretation
83:F9B5   8   8   REP #$20
83:F9B7  16   8   LDA $0C
83:F9B9  16   8   BEQ $83:F9CC
83:F9BB  16   8   CMP $08
83:F9BD  16   8   BCS $83:F9CC      ; Bounce only when current unsigned Y exceeds 3200.
83:F9BF  16   8   STA $08           ; Snap to plane.
83:F9C1  16   8   STZ $0C           ; Disable future bounce.
83:F9C3  16   8   LDA $1C
83:F9C5  16   8   EOR #$FFFF
83:F9C8  16   8   INC A
83:F9C9  16   8   LSR A
83:F9CA  16   8   STA $1C           ; Negate upward speed and logically halve.
83:F9CC  16   8   SEP #$20
83:F9CE   8   8   INC $10
83:F9D0   8   8   JSL $82806E       ; Range gate before motion.
83:F9D4   8   8   BCC $83:F9DA
83:F9D6   8   8   JML $828398       ; Release outside.
```

### 83:F9DA

Child within bounds.

```asm
; Source    M   X   Instruction       Interpretation
83:F9DA   8   8   JSL $828174       ; Gravity and motion.
83:F9DE   8   8   JSL $848EEA       ; Pose then parity test as in x1-shared-87c646.
```

## Sources

- `docs/parity/native-code/x1/x1-pool-f6a5-1b.md`
- `docs/parity/native-code/x1/x1-shared-83baca.md`
- `XSharp.Objects.X1/MineCart.cs`
- `XSharp.Objects.X1/MineCartFragment.cs`
- `XSharpShared/Engine/Players/X1/X1TerrainDebrisControl.cs`
- `tools/parity/native_notes/x1-shared-87c646.json`
- `tools/parity/test_x1_banks07_08.py`

## Open questions

- Regression case. With the ordinary explosion substituted, compare zero and eight free small slots. The previous sign changes on visit eight and the fragment attempt runs on nine. Visit ten moves one pixel horizontally and 960 subpixels upward. Check every capacity and verify two draws per success, no redraw at child setup and no extra claims after the first failure.
- MineCart.AdvanceCrash uses the same nine-visit delay and subsequent acceleration. X1TerrainDebrisControl.EmitMineCart reverses the subtype table and makes the two draws in this order. Native retirement explicitly checks relative X in [-64,320) and Y in [-64,288) before every wreck update. The managed method relies on the surrounding entity lifetime rules for removal.
- The crash timing test hooks $84:A4AB, which can claim an additional slot. Measure the actual free prefix after that service, external removal policy and whether the fixed bounce plane can be reached before range rejection in stage three. This receipt is X1 only.
