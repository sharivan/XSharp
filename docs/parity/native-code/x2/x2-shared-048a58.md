# X2 — Pararoid S-38 ordinary Buster center and competing reflectors

X2 USA, $04:8A58 at headerless file offset $020A58. Both deployments take a three-point center hit and reflect above and below it with the same ordinary Buster. The early body slot can block a centered approach. Slot order and the two independent +$30 bytes govern which eligible pair resolves first.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$20 | 2 | Center interaction record. | `04:8A0F` |
| Actor direct page | +$27 | 1 | Low seven HP bits plus the transient numeric-hit bit. | `04:8A15`, `04:8A62`, `08:D7A0`, `08:DB09`, `08:DB36` |
| Actor direct page | +$28 | 1 | Response row. | `04:8A03`, `08:DAB2` |
| Actor direct page | +$30 | 1 | Receiver scan gate. | `08:D7A4` |
| Weapon indexed by X | +$30 | 1 | Separate weapon gate. | `08:D7B6`, `08:DB23`, `08:DB93` |
| Weapon indexed by X | +$01 | 1 | Weapon phase. Set to eight on damage or four on reflection. | `08:DB13`, `08:DB82` |
| Low WRAM | $1F2F | 1 | Current weapon column. | `08:DAC9` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:89FE` | `22 DA 00` | encoded | `00:DA22` | `04:89FD` | Initialize. |
| `04:8A30` | `90 C6 08` | encoded | `08:C690` | `04:8A2F` | Initial pose. |
| `04:8A59` | `9A D7 08` | encoded | `08:D79A` | `04:8A58` | Weapon scan. |
| `04:8A81` | `52 D7 08` | encoded | `08:D752` | `04:8A80` | Player contact. |
| `04:8A8A` | `73 C6 08` | encoded | `08:C673` | `04:8A89` | Advance. |
| `08:D7BC` | `65 D8 08` | encoded | `08:D865` | `08:D7BB` | Test the two records. |
| `08:D7C2` | `9B DA` | `08` | `08:DA9B` | `08:D7C1` | Resolve the overlap. |
| `04:8A0D` | `C5 C3` | `06` | `06:C3C5` | `04:8A0C` | Center contact record. |
| `08:DB79` | `7D DB` | `08` | `08:DB7D` | `08:DADF` | Row zero, ordinary shot response. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:F3A4` | `0373A4` | `08:DAB9` | 1 | 2 | 2 | 2 | Outer directory word. |
| `06:F3AA` | `0373AA` | `08:DAB9` | 1 | 2 | 2 | 2 | Operand `06:F3A4`, first byte index 6. Attached center directory word. |
| `06:F456` | `037456` | `08:DAD4` | 1 | 1 | 1 | 1 | Operand `06:F3A4`, first byte index 178. Outer row, weapon zero. |
| `06:F4C8` | `0374C8` | `08:DAD4` | 1 | 1 | 1 | 1 | Operand `06:F3A4`, first byte index 292. Center row, weapon zero. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:89FD

Initialize the separate armor, ID $14/04 at $0E58.

```asm
; Source    M   X   Instruction       Interpretation
04:89FD   8   8   JSL $00DA22
04:8A01   8   8   LDA #$05
04:8A03   8   8   STA $28           ; Initially row five. Both attached encounters later use row three.
04:8A05   8   8   REP #$20
04:8A07  16   8   LDA #$A523
04:8A0A  16   8   STA $31
04:8A0C  16   8   LDA #$C3C5        ; Bank $06 record (-1,-13) with radii (14,22).
04:8A0F  16   8   STA $20
04:8A11  16   8   SEP #$20
04:8A13   8   8   LDA #$1E
04:8A15   8   8   STA $27           ; Initial HP 30.
04:8A17   8   8   LDA #$02
04:8A19   8   8   STA $26           ; Player contact amount two.
04:8A1B   8   8   LDA #$01
04:8A1D   8   8   TRB $11
04:8A1F   8   8   LDA #$04
04:8A21   8   8   STA $12
04:8A23   8   8   STZ $18
04:8A25   8   8   LDA #$1F
04:8A27   8   8   STA $10
04:8A29   8   8   LDA #$23
04:8A2B   8   8   STA $16
04:8A2D   8   8   LDA #$04
04:8A2F   8   8   JSL $08C690       ; Selector four.
04:8A33   8   8   LDA $35
04:8A35   8   8   TSB $11
04:8A37   8   8   REP #$30
04:8A39  16  16   LDX $33           ; Chassis pointer.
04:8A3B  16  16   LDA $0000,X
04:8A3E  16  16   BNE $04:8A45      ; Both encounters retain a live owner.
```

### 04:8A45

Follow the current position and scan the player weapon slots.

```asm
; Source    M   X   Instruction       Interpretation
04:8A45  16  16   LDA $0005,X
04:8A48  16  16   STA $05           ; Same integer X.
04:8A4A  16  16   LDA $0008,X
04:8A4D  16  16   STA $08           ; Same integer Y.
04:8A4F  16  16   SEP #$20
04:8A51   8  16   LDA $0011,X
04:8A54   8  16   STA $11           ; Copy chassis flags without ORing bit zero.
04:8A56   8  16   SEP #$10
04:8A58   8   8   JSL $08D79A       ; Third scanner after body and upper.
04:8A5C   8   8   BEQ $04:8A80      ; No hit proceeds to player contact.
04:8A5E   8   8   LDA #$0E
04:8A60   8   8   TRB $11
04:8A62   8   8   LDA $27
04:8A64   8   8   AND #$7F          ; Mask the hit bit. The observed center hit leaves 27.
04:8A66   8   8   BNE $04:8A80      ; Remaining HP proceeds to player contact.
```

### 04:8A80

Continue the active path.

```asm
; Source    M   X   Instruction       Interpretation
04:8A80   8   8   JSL $08D752       ; The center tests player contact after the weapon call.
04:8A84   8   8   LDX $02
04:8A86   8   8   JSR ($8A8E,X)     ; Continue pose logic.
04:8A89   8   8   JSL $08C673
04:8A8D   8   8   RTS
```

### 08:D79A

Separate eligibility checks with D at the receiver and X at the weapon.

```asm
; Source    M   X   Instruction       Interpretation
08:D79A   8   8   REP #$50          ; Clear overflow and widen X/Y.
08:D79C   8  16   LDA $27
08:D79E   8  16   AND #$7F
08:D7A0   8  16   STA $27           ; Clear the old hit bit before checking the HP value.
08:D7A2   8  16   BEQ $08:D7D0
08:D7A4   8  16   LDA $30
08:D7A6   8  16   BNE $08:D7D0      ; The receiver gate skips its entire pass.
08:D7A8   8  16   LDA $0E
08:D7AA   8  16   BEQ $08:D7D0      ; Require a nonzero range flag.
08:D7AC   8  16   LDX #$10D8        ; Start at the first player weapon.
08:D7AF   8  16   SEP #$20
08:D7B1   8  16   LDA $0000,X
08:D7B4   8  16   BEQ $08:D7C4      ; Skip empty slots.
08:D7B6   8  16   LDA $0030,X
08:D7B9   8  16   BNE $08:D7C4      ; Skip a gated weapon even if a receiver is ready.
08:D7BB   8  16   JSL $08D865       ; Test geometry. The observed ordinary Buster uses $B5DA, offset (0,0) and radii (4,4).
08:D7BF   8  16   BCC $08:D7C4
08:D7C1   8  16   JMP $DA9B         ; First overlap leaves the loop.
```

### 08:D7C4

Continue scanning on a miss.

```asm
; Source    M   X   Instruction       Interpretation
08:D7C4   8  16   REP #$21
08:D7C6  16  16   TXA
08:D7C7  16  16   ADC #$0040        ; Next $40-byte slot.
08:D7CA  16  16   TAX
08:D7CB  16  16   CMP #$1318        ; Stop before $1318.
08:D7CE  16  16   BCC $08:D7AF
```

### 08:D7D0

No result.

```asm
; Source    M   X   Instruction       Interpretation
08:D7D0   8  16   SEP #$30
08:D7D2   8   8   LDA #$00          ; A=0 with M8/X8.
08:D7D4   8   8   RTL
```

### 08:DAB2

DBR=$06. Convert a receiver row and weapon column to the response.

```asm
; Source    M   X   Instruction       Interpretation
08:DAB2  16  16   LDA $28
08:DAB4  16  16   AND #$00FF
08:DAB7  16  16   ASL A
08:DAB8  16  16   TAY
08:DAB9  16  16   LDA $F3A4,Y       ; Row zero selects $00B2. Row three selects $0124.
08:DABC  16  16   CLC
08:DABD  16  16   ADC $0000         ; Ordinary Buster column zero.
08:DAC0  16  16   TAY
08:DAC1  16  16   SEP #$20
08:DAC3   8  16   STZ $0005
08:DAC6   8  16   LDA $0000
08:DAC9   8  16   STA $1F2F
08:DACC   8  16   LDA #$01
08:DACE   8  16   STA $0004
08:DAD1   8  16   LDA #$00
08:DAD3   8  16   XBA
08:DAD4   8  16   LDA $F3A4,Y       ; Read $80 for body, upper or lower and $03 for the center.
08:DAD7   8  16   BPL $08:DAE7      ; Nonnegative enters the numeric path.
08:DAD9   8  16   STX $0000
08:DADC   8  16   AND #$7F          ; For $80 the dispatch offset is zero.
08:DADE   8  16   TAX
08:DADF   8  16   JSR ($DB79,X)     ; Reflect at $08:DB7D.
08:DAE2   8  16   LDX $0000
08:DAE5   8  16   BRA $08:DB38
```

### 08:DAFD

Nonlethal center hit.

```asm
; Source    M   X   Instruction       Interpretation
08:DAFD   8  16   LDA $27
08:DAFF   8  16   AND #$7F
08:DB01   8  16   SEC
08:DB02   8  16   SBC $F3A4,Y       ; 30 minus three.
08:DB05   8  16   BMI $08:DB28
08:DB07   8  16   BEQ $08:DB28
08:DB09   8  16   STA $27           ; Store 27 before the transient high bit.
08:DB0B   8  16   LDA #$20
08:DB0D   8  16   JSL $00851E
08:DB11   8  16   LDA #$08
08:DB13   8  16   STA $0001,X       ; Set weapon phase eight.
08:DB16   8  16   STZ $0002,X
08:DB19   8  16   STZ $0003,X
08:DB1C   8  16   LDA $000A,X
08:DB1F   8  16   CMP #$0F
08:DB21   8  16   BEQ $08:DB34
08:DB23   8  16   INC $0030,X       ; Increment the weapon gate before the lower scan.
08:DB26   8  16   BRA $08:DB34
```

### 08:DB34

Tag the numerical result.

```asm
; Source    M   X   Instruction       Interpretation
08:DB34   8  16   LDA #$80
08:DB36   8  16   TSB $27           ; $1B becomes $9B through the rest of the impact visit.
```

### 08:DB7D

Outer response.

```asm
; Source    M   X   Instruction       Interpretation
08:DB7D   8  16   LDX $0000
08:DB80   8  16   LDA #$04
08:DB82   8  16   STA $0001,X       ; Set weapon phase four.
08:DB85   8  16   STZ $0002,X
08:DB88   8  16   LDA $000A,X
08:DB8B   8  16   CMP #$04
08:DB8D   8  16   BEQ $08:DB96
08:DB8F   8  16   CMP #$0F
08:DB91   8  16   BEQ $08:DB96
08:DB93   8  16   INC $0030,X       ; For ID zero, raise this weapon gate.
08:DB96   8  16   STZ $0004         ; Suppress the normal numeric result.
08:DB99   8  16   INC $0005         ; Set the alternate result.
08:DB9C   8  16   LDA #$2A
08:DB9E   8  16   JSL $00851E
08:DBA2   8  16   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-actor-pararoid-s38.md`
- `docs/parity/native-code/x2/x2-actor-15.md`
- `docs/parity/native-code/x2/x2-shared-048607.md`
- `docs/parity/native-code/x2/x2-shared-0489e9.md`
- `docs/parity/native-code/x2/x2-actor-51.md`
- `docs/parity/native-code/x2/x2-boss-damage.md`
- `tools/parity/test_x2_pararoid_tube.py`
- `tools/parity/test_x2_bank01_buster.py`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Components.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38ComponentMotion.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Limb.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Armor.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Junk.cs`
- `tools/parity/test_x2_pararoid_receivers.py`

## Open questions

- Stage 01 markers 62 and 118, using the aligned single-encounter fixture from test_x2_pararoid_tube. Map the raw pad and run $00:CE73 from visit 2197 through 2821 or 2588. On #62 press Jump on 2213 and 2536–2540. On #118 leave input neutral. Fork for each separately timed single shot. The time labels are local to this fixture. The regular runs have no direct writes to player, enemy or weapon slots after setup. They retain the initial zero draw state and omit other stage actors, including the separate magnetic field marker. No full checkpoint or display capture is implied.
- Single-visit held input $4000, then release. No weapon injection in these seven branches. At #62 the launches on 2554, 2726 and 2800 reach upper, center and lower on 2569, 2743 and 2819. The respective shot positions relative to the actual receivers are (-23,-19), (-19,-6) and (-5,+31). At #118 launches on 2463, 2492, 2522 and 2552 reach upper, center, center and lower on 2478, 2507, 2537 and 2569 at (-20,-23), (-18,-8), (-18,+7) and (-7,+22). On the following visit the reflected weapon returns to phase two. The center hit clears the weapon. Body HP stays 36.
- Geometry controls branch just after launch 2554. All four left-facing origins coincide at (3022,444). Move the existing weapon before one enemy pass. For the priority controls only, set individual +$30 gates or copy the active weapon into adjacent slots. The center and half sizes at $06:C33E, C3FD, C3C5 and C41B are (+9,-14,8,25), (-5,-28,16,8), (-1,-13,14,22) and (+5,+25,9,14) in scanner order. $08:D8A5..D958 compares summed radii inclusively. For a single ordinary pellet at this snapshot the implied center window is dx -19 through -4 and dy -15 through +13 after earlier reflectors. The tests sample all four corners and adjacent misses or reflections. Delays and facing changes move the boundaries.
- At (0,-16) the body wins. Suppress it and the upper wins. Suppress both and armor wins. At (-4,+13) the center precedes the lower reflector, which receives the shot with the center suppressed. Gating the pellet itself prevents all four. Four coincident pellets at (0,-16) give phases 4,4,8,2 in slot order. Body, upper and center resolve one each. The lower is outside the overlap. At (+22,+6) and (-25,+14) neither delayed limb scans the weapon despite player-contact calls.
- XSharp master 999a448e642383ac27becbd99b747a622864db12, docs/parity/cloud-reviews/field-reports-2026-12-27.md B95 and B97. Source comparison only. PararoidS38Armor.GetHitbox agrees with the center geometry. The assembled body has Invincible set and CheckTouchingEntities cleared in the reviewed path. PararoidS38Limb has contact boxes and Invincible set. Check whether managed weapons bypass the body and upper or lower reflectors or resolve against a contact-only limb. This probe does not establish managed dispatch, other weapon columns, detached behavior or the center kill path.
