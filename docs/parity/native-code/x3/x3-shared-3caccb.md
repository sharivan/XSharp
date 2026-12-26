# X3 — Ganseki Carrier destruction before the fifth reward draw

$3C:ACCB (headerless file offset $1E2CCB). Type 3 ID $35, outer four at $3C:ACBF. With +$02 zero, the carrier calls four fragment services, requests a centered effect, and only then reads the weapon column at $1F2F. The tested seed $1273 becomes $829A on the drop. The direct-page slot remains the carrier through all five draws. The nonzero substate instead bypasses the destructive path. The marker cleanup after either path still depends on the placement byte.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | +$0000 | 2 | Shared effect arguments, populated before the four calls. | `3C:ACCD`, `3C:ACD2` |
| Low WRAM | +$1F2F | 1 | Current weapon column, sampled after the effects. | `3C:ACF1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `3C:ACD8` | `6D D9 02` | encoded | `02:D96D` | `3C:ACD7` | Fragment request, column 0. |
| `3C:ACDE` | `6D D9 02` | encoded | `02:D96D` | `3C:ACDD` | Fragment request, column 1. |
| `3C:ACE4` | `6D D9 02` | encoded | `02:D96D` | `3C:ACE3` | Fragment request, column 2. |
| `3C:ACEA` | `6D D9 02` | encoded | `02:D96D` | `3C:ACE9` | Fragment request, column 3. |
| `3C:ACEE` | `E0 D6 04` | encoded | `04:D6E0` | `3C:ACED` | Centered effect. |
| `3C:AD07` | `E5 D5 04` | encoded | `04:D5E5` | `3C:AD06` | Weighted reward selector. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:BC26` | `033C26` | `3C:ACF4` | 38 | 1 | 1 | 38 | Weapon overrides. Columns 13, 22 and 33 give selector 1. Columns 7 and 16 give 2. All remaining tested columns give zero. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 3C:ACCB

D on carrier, DBR $06, M8/X8. Begin after the link clear and +$02 test in x3-actor-ganseki-carrier.

```asm
; Source    M   X   Instruction       Interpretation
3C:ACCB   8   8   LDA #$02
3C:ACCD   8   8   STA $0000         ; Set the low shared argument to 2.
3C:ACD0   8   8   LDA #$2B
3C:ACD2   8   8   STA $0001         ; High argument byte $2B.
3C:ACD5   8   8   LDA #$00
3C:ACD7   8   8   JSL $02D96D       ; Column 0 of the parent effect row. $02:D96D consumes one draw on this path.
3C:ACDB   8   8   LDA #$01
3C:ACDD   8   8   JSL $02D96D       ; Column 1.
3C:ACE1   8   8   LDA #$02
3C:ACE3   8   8   JSL $02D96D       ; Column 2.
3C:ACE7   8   8   LDA #$03
3C:ACE9   8   8   JSL $02D96D       ; Column 3.
3C:ACED   8   8   JSL $04D6E0       ; Centered effect request. In the tested path it consumes no further draw.
3C:ACF1   8   8   LDX $1F2F         ; Only now read shared weapon column $1F2F.
3C:ACF4   8   8   LDA $BC26,X       ; Read the selector at $06:BC26 + column. X is one byte.
3C:ACF7   8   8   BEQ $3C:AD04      ; Selector zero uses default row 4.
3C:ACF9   8   8   DEC A
3C:ACFA   8   8   BEQ $3C:AD00      ; Original value 1, after DEC, selects row 7.
3C:ACFC   8   8   LDA #$08          ; Any other nonzero selector gives row 8. Only 2 is observed within columns 0..37.
3C:ACFE   8   8   BRA $3C:AD06
```

### 3C:AD00

Apply the health override.

```asm
; Source    M   X   Instruction       Interpretation
3C:AD00   8   8   LDA #$07          ; Row 7 has 128 inputs for each health size.
3C:AD02   8   8   BRA $3C:AD06
```

### 3C:AD04

Default path.

```asm
; Source    M   X   Instruction       Interpretation
3C:AD04   8   8   LDA #$04          ; Row 4 has 128 empty inputs, 88 small health and 40 big health.
```

### 3C:AD06

Rejoin the weighted selector.

```asm
; Source    M   X   Instruction       Interpretation
3C:AD06   8   8   JSL $04D5E5       ; The fifth draw is independent of the following placement-specific release.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-ganseki-carrier.md`
- `docs/parity/native-code/x3/x3-shared-07cb3f.md`
- `docs/parity/native-code/x3/x3-actor-blady.md`
- `docs/parity/native-code/x3/x3-actor-hamma-hamma.md`
- `XSharp.Enemies.X3/Enemies/Functional/GansekiCarrier.cs`
- `XSharp.Enemies.X3/Enemies/Functional/X3WeaponDrops.cs`

## Open questions

- Regression. test_x3_drop_rows supplies outer four at $3C:AB43 with D=$0D18. At seed $1273 the fifth byte is 154. Columns 0, 7 and 13 produce small health, big ammo and big health respectively. With +$02=2 there are no draws. Verify release through $02:D917 for placement zero, clearing the synthetic marker at $7E:FA08 and leaving X16, versus $02:D928 for placement four, retaining the marker and X8. Both clear the exhaust link.
- XSharp. GansekiCarrier records a drop row using the attacking sprite on damage. X3WeaponDrops.SelectRow agrees with these 38 indexed choices in the controlled comparison. The native instruction reloads a global after the effects. No competing write or visible mismatch for this carrier is proved by this isolated release.
