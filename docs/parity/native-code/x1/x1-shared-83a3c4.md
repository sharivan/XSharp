# X1 — Shotgun Ice sled, signed gun offsets and cap rearming

X1 USA v1.0, $83:A3C4 at headerless file offset $01A3C4. Setup reads a pair of bytes with different signedness. Direction only mirrors X. The sled retains the slot fractions and enters the phase loop on the next update. The probes follow the full controller on a synthetic floor through 66 grounded movements and a second landing. The first sustained cap overshoot is leftward only. Landing again at speed rearms acceleration on either side.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D = weapon slot at $1228 + $40 times index | +$01 | 1 | Primary state. | `83:A39A`, `83:A3AB`, `83:A425` |
| D = weapon slot at $1228 + $40 times index | +$05 | 2 | Integer sled X. | `83:A3F2` |
| D = weapon slot at $1228 + $40 times index | +$08 | 2 | Integer sled Y. | `83:A3FB` |
| D = weapon slot at $1228 + $40 times index | +$10 | 2 | Resource byte and attributes. Word BIT reads the high-byte direction bit. | `83:A3B8`, `83:A3E6` |
| D = weapon slot at $1228 + $40 times index | +$18 | 1 | Request displacement. | `83:A3AF` |
| D = weapon slot at $1228 + $40 times index | +$30 | 1 | Interruption field. | `83:A3BA`, `83:A427` |
| D = weapon slot at $1228 + $40 times index | +$37 | 1 | Initial value and later ground wait. | `83:A3C6` |
| D = weapon slot at $1228 + $40 times index | +$3C | 1 | Double the selected pose number. | `83:A3C8` |
| Low WRAM | $0BB9 | 1 | Player attributes. | `83:A3B1` |
| Low WRAM | $0BAD | 2 | Player integer X. | `83:A3EF` |
| Low WRAM | $0BB0 | 2 | Player integer Y. | `83:A3F4` |
| Low WRAM | $0000 | 2 | Zero-extended horizontal magnitude. | `83:A3CD`, `83:A3D0`, `83:A3E3` |
| Low WRAM | $0002 | 2 | Sign-extended vertical offset. | `83:A3D3`, `83:A3D9`, `83:A3DE`, `83:A3F8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F755` | `91 A3 83` | encoded | `83:A391` | `80:F754` | The sled head tests $1F49 before primary dispatch. |
| `80:F6D3` | `54 F7` | `80` | `80:F754` | `80:D44D` | Weapon selector $17. |
| `83:A39F` | `A9 A3` | `83` | `83:A3A9` | `83:A39C` | Offset $00. Setup. |
| `83:A3A1` | `29 A4` | `83` | `83:A429` | `83:A39C` | Offset $02. Active phases. |
| `83:A3A3` | `F5 A4` | `83` | `83:A4F5` | `83:A39C` | Offset $04. Break. |
| `83:A3A5` | `23 A4` | `83` | `83:A423` | `83:A39C` | Offset $06. Resume. |
| `83:A3A7` | `F1 A4` | `83` | `83:A4F1` | `83:A39C` | Offset $08. Contact service and break. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:BE39` | `033E39` | `83:A3CA`, `83:A3D6` | 34 | 2 | 1 + 1 | 68 | Pairs of unsigned X and signed Y for the 34 pose indices in X1ShotgunIceData.Gun. The two loads use the same even byte index. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D44D

Weapon selector $17 enters $80:F754 after the snapshot at $80:D439. D selects the weapon slot. M8/X8, DBR $86 and binary arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
80:D44D   8   8   JMP ($F6A5,X)     ; Offset $2E in the weapon directory.
```

### 80:F754

Bridge in x1-shotgun-ice.

```asm
; Source    M   X   Instruction       Interpretation
80:F754   8   8   JSL $83A391       ; The sled head tests $1F49 before primary dispatch.
80:F758   8   8   RTS
```

### 83:A39A

Use the existing dispatch to distinguish setup from resume.

```asm
; Source    M   X   Instruction       Interpretation
83:A39A   8   8   LDX $01           ; Primary byte, possibly forced to four.
83:A39C   8   8   JMP ($A39F,X)     ; Primary zero starts here and six resumes below.
```

### 83:A3A9

Initialize before the resource and group fields at $83:A3BC in x1-service-848fca.

```asm
; Source    M   X   Instruction       Interpretation
83:A3A9   8   8   LDA #$02
83:A3AB   8   8   STA $01           ; Next visit enters active processing.
83:A3AD   8   8   LDA #$08
83:A3AF   8   8   STA $18           ; Request displacement.
83:A3B1   8   8   LDA $0BB9         ; Copy player bits four through six.
83:A3B4   8   8   AND #$70
83:A3B6   8   8   ORA #$06          ; Add the same low attributes as the cutter.
83:A3B8   8   8   STA $11
83:A3BA   8   8   STZ $30           ; Clear interruption field.
```

### 83:A3C4

M8/X8 after setting +$10 to $FF and +$16 to $95.

```asm
; Source    M   X   Instruction       Interpretation
83:A3C4   8   8   LDA #$01
83:A3C6   8   8   STA $37           ; Setup writes one. The first landing later replaces this value with thirty.
83:A3C8   8   8   LDX $3C           ; Byte offset produced at $81:941E or $81:9496 after a pose gate.
83:A3CA   8   8   LDA $BE39,X       ; Unsigned horizontal distance.
83:A3CD   8   8   STA $0000
83:A3D0   8   8   STZ $0001         ; Zero-extend X in absolute scratch.
83:A3D3   8   8   STZ $0003         ; Default high byte for Y.
83:A3D6   8   8   LDA $BE3A,X       ; Signed vertical offset.
83:A3D9   8   8   STA $0002
83:A3DC   8   8   BPL $83:A3E1      ; STA preserves N. Nonnegative Y is ready.
83:A3DE   8   8   DEC $0003         ; Negative Y needs high byte $FF.
83:A3E1   8   8   REP #$20
83:A3E3  16   8   LDA $0000         ; Load unsigned X as a word.
83:A3E6  16   8   BIT $10           ; Word BIT copies bit six of +$11 into V.
83:A3E8  16   8   BVS $83:A3EE      ; Right-facing keeps the distance positive.
83:A3EA  16   8   EOR #$FFFF        ; Left-facing takes the two's complement.
83:A3ED  16   8   INC A
83:A3EE  16   8   CLC
83:A3EF  16   8   ADC $0BAD         ; Add to player X.
83:A3F2  16   8   STA $05           ; Replace the integer word only.
83:A3F4  16   8   LDA $0BB0
83:A3F7  16   8   CLC
83:A3F8  16   8   ADC $0002         ; Add signed Y in both orientations.
83:A3FB  16   8   STA $08           ; Preserve +$07. Continue to the velocity and contact setup in x1-shotgun-ice.
```

### 83:A423

Primary six resumes active processing on this visit.

```asm
; Source    M   X   Instruction       Interpretation
83:A423   8   8   LDA #$02
83:A425   8   8   STA $01           ; Restore primary two.
83:A427   8   8   STZ $30           ; Clear interruption and continue at the existing phase dispatch $83:A429.
```

## Sources

- `docs/parity/native-code/x1/x1-shotgun-ice.md`
- `docs/parity/native-code/x1/x1-service-81942b.md`
- `docs/parity/native-code/x1/x1-service-848fca.md`
- `docs/parity/native-code/x1/x1-shared-83a55b.md`
- `XSharp/Engine/Players/X1ShotgunIceControl.cs`
- `XSharp/Engine/Players/X1ShotgunIceData.g.cs`
- `XSharp/Engine/NativeShotgunIce.cs`
- `XSharp.Tests/ShotgunIceTests.cs`
- `XSharp/Engine/Entities/Weapons/X1ShotgunIceWeapon.cs`
- `tools/parity/test_x1_bank83_weapons.py`

## Open questions

- Regression case. Both directions exercise all 34 table pairs with preserved fractions. Pose zero gives (±16,-3), while pose 21 gives (±36,1). X1ShotgunIceControl.Muzzle uses the same signedness with an explicit range guard. Actual player actions may use a subset of these entries.
- From sled center (128,80) above a solid row at Y 96 and no rider, setup is visit zero. Phase two begins at 50, phase four at 57 with Y 86 and timer 30, and phase six at 87. Ground step 64 stores ±1024 and clears +$1F only on the right. Step 65 moves +1024 or -1040. From step 66 both magnitudes are 1024 until acceleration is rearmed. X1ShotgunIceControl.StepSled adds another 16 in every phase-six update before clamping, predicting repeated 1040-unit moves after step 64.
- Removing support for one update after step 66 then restoring it produces phases 8, 8, 8, 6, 6. The landing leaves Y at 86.5 and rearms +$1F to 16. The next horizontal step moves 1040 subpixels in either direction, then clears +$1F. Stored velocity stays at magnitude 1024 throughout.
- The flat floor uses real collision helpers against a synthetic foreground. No player descriptor, moving platform, enemy, external break or real stage traversal is involved. Rider latches and interruption timing remain distinct from the grounded motion comparison.
