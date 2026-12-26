# X2 — Magna Centipede pull and throw publish integer coordinates

Entry `$04:B538` at file offset `$023538` in the unheadered image. The role-two and role-three helpers call the same local publisher at $04:B251 and $04:B2E0. D selects the helper, DBR=$06 reaches low player WRAM, and A and indexes enter as bytes. REP widens only A for the two word copies. The caller receives full B:A equal to integer Y, its word N and Z, unchanged V and C, byte A and unchanged indexes. No player fraction or velocity is copied. The throw tests contact before its countdown and motion before publication.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Role two or three at D | +$05 | 2 | Post-motion integer X. | `04:B53A` |
| Role two or three at D | +$08 | 2 | Post-motion integer Y, left in B:A. | `04:B53F` |
| Throw helper at D | +$0C | 2 | Body pointer for the release bit. | `04:B2CC` |
| Throw helper at D | +$33 | 1 | Countdown decremented only in the absence of contact. | `04:B2C2` |
| Body at X | +$36 | 1 | Release clears bit zero while preserving the other seven. | `04:B2CE`, `04:B2D3` |
| Low WRAM | $09DD | 2 | Player integer X. $09DC survives. | `04:B53C` |
| Low WRAM | $09E0 | 2 | Player integer Y. $09DF survives. | `04:B541` |
| Low WRAM | $0A03 | 1 | Low three contact bits terminate the throw. | `04:B2BB` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:B252` | `38 B5` | `04` | `04:B538` | `04:B251` | Publish the pull helper coordinates before the next distance checks. |
| `04:B2D9` | `3C DC 08` | encoded | `08:DC3C` | `04:B2D8` | Run the separate release service with byte registers. |
| `04:B2DD` | `19 D9 00` | encoded | `00:D919` | `04:B2DC` | Apply the two accelerations and advance the helper position. |
| `04:B2E1` | `38 B5` | `04` | `04:B538` | `04:B2E0` | Publish the newly integrated integers only. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:B251

Pull helper call after its movement and resistance.

```asm
; Source    M   X   Instruction       Interpretation
04:B251   8   8   JSR $B538         ; Publish the pull helper coordinates before the next distance checks.
```

### 04:B2BB

Throw exit on contact or countdown expiry.

```asm
; Source    M   X   Instruction       Interpretation
04:B2BB   8   8   LDA $0A03         ; Read the current player contact byte.
04:B2BE   8   8   AND #$07
04:B2C0   8   8   BNE $04:B2C6      ; Any low contact bit bypasses the decrement.
04:B2C2   8   8   DEC $33           ; Zero on entry wraps and therefore continues.
04:B2C4   8   8   BNE $04:B2DC
04:B2C6   8   8   LDA #$04          ; Move the helper into phase four.
04:B2C8   8   8   STA $01
04:B2CA   8   8   REP #$10
04:B2CC   8  16   LDX $0C           ; Load the body pointer as a word.
04:B2CE   8  16   LDA $0036,X
04:B2D1   8  16   AND #$FE          ; Clear only body +$36 bit zero.
04:B2D3   8  16   STA $0036,X
04:B2D6   8  16   SEP #$10
04:B2D8   8   8   JML $08DC3C       ; Run the separate release service with byte registers.
```

### 04:B2DC

Active throw calls the publisher after integrating motion.

```asm
; Source    M   X   Instruction       Interpretation
04:B2DC   8   8   JSL $00D919       ; Apply the two accelerations and advance the helper position.
04:B2E0   8   8   JSR $B538         ; Publish the newly integrated integers only.
04:B2E3   8   8   RTL
```

### 04:B538

Shared publisher.

```asm
; Source    M   X   Instruction       Interpretation
04:B538   8   8   REP #$20          ; Widen A only.
04:B53A  16   8   LDA $05
04:B53C  16   8   STA $09DD         ; Write two bytes starting one byte above the player X fraction.
04:B53F  16   8   LDA $08
04:B541  16   8   STA $09E0         ; Write two bytes starting one byte above the player Y fraction.
04:B544  16   8   SEP #$20          ; Keep word Y flags while returning to byte A.
04:B546   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-magna-centipede.md`
- `XSharp.Bosses.X2/MagnaCentipede.cs`
- `XSharp.Bosses.X2/Controllers/MagnaCentipedeControl.cs`
- `docs/bosses/review/magna-centipede/Capture.md`
- `docs/parity/native-code/x2/x2-service-08dc3c.md`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `XSharp.Bosses.X2/MagnaCentipedeCapture.cs`
- `XSharp.Bosses.X2/Controllers/MagnaCentipedeCaptureControl.cs`
- `XSharp/Engine/Entities/Player.cs`
- `tools/parity/test_x2_banks04_07.py`

## Open questions

- MagnaCentipedeCapture.Position converts the whole helper X256 and Y256 through FromQ8. The pull assigns that vector to player.Origin, and SetCapturedPose assigns it on throw. The native copy retains each prior player fraction. Seed distinct helper and player fractions and compare again after the following player collision update to determine the observable displacement.
- For an active throw, $0A03 bits 0 through 2 release before decrement. With none set, one remaining tick releases before movement and zero wraps to 255. The probe follows the actual $00:D919 advance with fractional carry on both axes, then checks both integer writes and both untouched fraction bytes.
- The release probe stops at $08:DC3C. The pull probe starts at the publication call. Neither case assumes Cx4 normalization, controller sampling or the eventual release pose.
