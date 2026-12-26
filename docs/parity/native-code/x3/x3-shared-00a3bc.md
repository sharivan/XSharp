# X3 — Stage-entry refill, Hyper Charge threshold and the player flag pair

$00:A3BC (headerless file offset $0023BC). Entry follows the initial checkpoint choice with M8, X8, D zero and DBR=$06. The loop tests ownership bit 14 in each of eleven words. Ordinary owned words become $DC00. The Hyper Charge word at offset $10 also needs a masked whole-point value of 28 through 31. Passing that test sets bit one of $0A84 with a word read and write before the full replacement. A failed test leaves both the resource and any old flag intact.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D zero | +$D1 | 2 | Inner and phase offsets. The initial phase-four path is distinct from the inner offset-four retry. | `00:99F9`, `00:9A40`, `00:9A5A`, `00:9D26` |
| Low WRAM | $1FB3 | 1 | Nonzero selects checkpoint four before the refill call. | `00:9A78`, `00:9A7B` |
| Low WRAM | $1FB5 | 1 | Chosen checkpoint zero or four. | `00:9A75`, `00:9A7F` |
| Low WRAM | $1FBB | 22 | Eleven little-endian words in two-byte steps. The low byte holds fractions on the weapon records. Bit 14 gates each replacement. | `00:A3BE`, `00:A3C0`, `00:A3CC`, `00:A3E9` |
| Low WRAM | $1FCB | 2 | Special ninth word. The five-bit threshold differs from the six-bit check in phase zero. Fractions are ignored in both tests. | `00:A3C5`, `00:A3D1`, `00:A3D4`, `05:C826`, `04:AA68` |
| Low WRAM | $0A84 | 2 | Set bit one of the first byte. The following byte is also read and rewritten unchanged. | `00:A3DF`, `00:A3E2`, `05:C82B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:9A00` | `40 9A` | `00` | `00:9A40` | `00:99FB` | Initial checkpoint route. |
| `00:9A02` | `D6 9A` | `00` | `00:9AD6` | `00:99FB` | Reserve-life retry. |
| `00:9A45` | `4B 9A` | `00` | `00:9A4B` | `00:9A42` | Stage check. |
| `00:9A47` | `72 9A` | `00` | `00:9A72` | `00:9A42` | Alternate route. |
| `00:9A49` | `75 9A` | `00` | `00:9A75` | `00:9A42` | Initial checkpoint and refill. |
| `00:9A83` | `BC A3` | `00` | `00:A3BC` | `00:9A82` | Refill after both checkpoint choices. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:A3BC

Descending ownership scan.

```asm
; Source    M   X   Instruction       Interpretation
00:A3BC   8   8   REP #$20
00:A3BE  16   8   LDX #$14          ; Start at the eleventh word. The byte index is required to decode this immediate.
00:A3C0  16   8   BIT $1FBB,X       ; Memory BIT tests bit 14 through V. Z depends on A but is ignored.
00:A3C3  16   8   BVC $00:A3E7      ; No bit 14 means no write. Bit 15 alone does not qualify.
00:A3C5  16   8   CPX #$10          ; Offset $10 here is selection $12 relative to the $1FB9 weapon base.
00:A3C7  16   8   BEQ $00:A3D1      ; Hyper Charge has an extra gate.
00:A3C9  16   8   LDA #$DC00        ; Set both flags, 28 whole points and zero fractional points.
00:A3CC  16   8   STA $1FBB,X       ; Replace the complete word.
00:A3CF  16   8   BRA $00:A3E7
```

### 00:A3D1

Ninth word only.

```asm
; Source    M   X   Instruction       Interpretation
00:A3D1  16   8   LDA $1FBB,X
00:A3D4  16   8   AND #$1F00        ; Keep bits 8 through 12. This omits bit 13 included by the damage accumulator.
00:A3D7  16   8   CMP #$1C00        ; The masked range makes BMI equivalent to unsigned below 28 whole points.
00:A3DA  16   8   BMI $00:A3E7      ; Skip even a selectable $5BFF. A synthetic $6000 also fails because bit 13 was removed.
00:A3DC  16   8   LDA #$0002
00:A3DF  16   8   ORA $0A84         ; Merge with the existing word. Do not clear a previously set flag on a skipped path.
00:A3E2  16   8   STA $0A84         ; Write both bytes back, changing only bit one in the lower byte.
00:A3E5  16   8   BRA $00:A3C9      ; Apply the common $DC00 replacement after the player flag.
```

### 00:A3E7

Return status.

```asm
; Source    M   X   Instruction       Interpretation
00:A3E7  16   8   DEX
00:A3E8  16   8   DEX
00:A3E9  16   8   BPL $00:A3C0      ; The last DEX determines N set and Z clear. X ends at $FE.
00:A3EB  16   8   SEP #$20
00:A3ED   8   8   RTS               ; M8 and X8. Y, D and DBR survive. V reflects bit 14 of the original first word. C comes from the last qualifying CPX or the Hyper comparison, or survives if none qualified. B:A holds the last replacement or masked amount, or survives if none qualified.
```

### 00:99F9

Inner directory.

```asm
; Source    M   X   Instruction       Interpretation
00:99F9   8   8   LDX $D1
00:99FB   8   8   JMP ($99FE,X)     ; Offset two selects the checkpoint route. The retry at offset four bypasses this refill.
```

### 00:9A40

Initial checkpoint directory.

```asm
; Source    M   X   Instruction       Interpretation
00:9A40   8   8   LDX $D2
00:9A42   8   8   JMP ($9A45,X)     ; Phase four selects $9A75.
```

### 00:9A4B

Stage zero route.

```asm
; Source    M   X   Instruction       Interpretation
00:9A4B   8   8   STZ $1FD5
00:9A4E   8   8   LDX $1FAE
00:9A51   8   8   BNE $00:9A5D      ; Nonzero stages first consult the additional selection logic in the checkpoint review.
00:9A53   8   8   LDA #$01
00:9A55   8   8   STA $1FD5
00:9A58   8   8   LDA #$04
00:9A5A   8   8   STA $D2           ; Stage zero selects phase four for the next visit.
00:9A5C   8   8   RTS
```

### 00:9A75

Select initial checkpoint before refilling.

```asm
; Source    M   X   Instruction       Interpretation
00:9A75   8   8   STZ $1FB5         ; Start with checkpoint zero.
00:9A78   8   8   LDA $1FB3
00:9A7B   8   8   BEQ $00:9A82      ; A zero flag proceeds directly to the refill.
00:9A7D   8   8   LDA #$04
00:9A7F   8   8   STA $1FB5         ; Nonzero selects checkpoint four.
00:9A82   8   8   JSR $A3BC         ; Both choices reach the same refill before the display setup.
00:9A85   8   8   LDA #$09
00:9A87   8   8   STA $00CF         ; Replace the BG mode shadow afterward.
00:9A8A   8   8   LDA #$01
00:9A8C   8   8   STA $7EFFC6
```

### 00:9D1C

Reserve-life path from the life-cycle review.

```asm
; Source    M   X   Instruction       Interpretation
00:9D1C   8   8   LDA $1FB4
00:9D1F   8   8   BEQ $00:9D56
00:9D21   8   8   DEC $1FB4         ; A remaining reserve admits the retry.
00:9D24   8   8   LDA #$04
00:9D26   8   8   STA $D1           ; Select the later stage directory directly.
00:9D28   8   8   STZ $D2
```

### 05:C824

Related producer from the capsule review.

```asm
; Source    M   X   Instruction       Interpretation
05:C824   8   8   LDA #$FF
05:C826   8   8   TSB $1FCC         ; Arm chip and Hyper Chip set every bit in the high byte. $FF passes the refill gate.
05:C829   8   8   LDA #$02
05:C82B   8   8   TSB $0A84         ; Set the same player flag with an eight-bit operation.
```

### 04:AA68

Related phase-zero activation test.

```asm
; Source    M   X   Instruction       Interpretation
04:AA68   8   8   LDA $1FCC
04:AA6B   8   8   AND #$7F          ; Keep the selectable bit and six energy bits.
04:AA6D   8   8   CMP #$5C
04:AA6F   8   8   BEQ $04:AA8E      ; A normalized $DC00 passes. An unnormalized high byte $FF fails this separate test.
```

## Sources

- `docs/parity/native-code/x3/x3-additional-checkpoints-00.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-life-cycle.md`
- `docs/parity/native-code/x3/x3-hyper-charge.md`
- `docs/parity/native-code/x3/x3-armor-shield.md`
- `docs/parity/native-code/x3/x3-actor-4e.md`
- `docs/parity/native-code/x1/x1-shared-809f0f.md`
- `docs/parity/native-code/x2/x2-stage-route.md`
- `XSharp/Engine/Demos/BizHawkImport.cs`
- `XSharp/Engine/NativeHyperCharge.cs`
- `XSharpShared/Engine/Players/X3/X3HyperChargeControl.cs`

## Open questions

- Regression. Sweep all 256 Hyper high bytes with fractions zero and $FF. Record the player-word writes and compare the before and after activation tests. Include the fresh-session final word, mixed ownership and both checkpoint choices. A partial Hyper bar must survive stage entry.
- X1 has nine words with a uniform ownership rule. X2 skips offset $10 outright. X3 conditionally normalizes it. X3HyperChargeControl.Step tests managed energy against $1C00 for activation. RestoreMovieWeapons imports only eight boss records and NativeHyperCharge keeps a separate resource. Check stage-entry restoration of partial Hyper energy and the flag separately from the activation test.
- The high-byte sweep includes synthetic values outside a normal bar. A selected test case establishes instruction behavior only. Trace the actual incoming words across death, stage selection and arm-chip acquisition to determine which values occur in play.
