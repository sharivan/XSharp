# X1 — Sky Claw mouth overlap and the first capture write

X1 USA v1.0, $87:C62E at headerless file offset $03C62E. The live descending mouth misses at Y 1650 and reaches the collision boundary at 1652. Its zero-damage contact suffix returns success. The body takes the player claim on that visit. The first placement comes a visit later.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$1C | 2 | Upward rate. | `87:C475`, `87:C479` |
| Actor direct page | +$33 | 1 | Dive countdown. | `87:C47D`, `87:C486` |
| Actor direct page | +$20 | 2 | Contact descriptor. | `87:C61A`, `87:C61E`, `87:C63F`, `87:C643` |
| Actor direct page | +$26 | 1 | Damage amount. | `87:C616`, `84:9D23`, `87:C63B` |
| Actor direct page | +$37 | 1 | Shared low anchor and claim bit. | `87:C631` |
| Low WRAM | $0C26 | 1 | Player claim bit zero. | `87:C626`, `87:C62E` |
| Low WRAM | $0BB0 | 2 | Integer player Y. | `87:C60F` |
| Low WRAM | $1F9F | 1 | Scheduler sign gate. | `80:9A75` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `87:C467` | `6F C4` | `87` | `87:C46F` | `87:C464` | Initialize dive. |
| `87:C469` | `86 C4` | `87` | `87:C486` | `87:C464` | Descend. |
| `87:C482` | `07 8F 84` | encoded | `84:8F07` | `87:C481` | Select dive sequence. |
| `87:C49A` | `5D 82 82` | encoded | `82:825D` | `87:C499` | Vertical motion. |
| `87:C49E` | `EA 8E 84` | encoded | `84:8EEA` | `87:C49D` | Advance sequence. |
| `87:C4A2` | `08 C6` | `87` | `87:C608` | `87:C4A1` | Check mouth. |
| `87:C621` | `03 9B 84` | encoded | `84:9B03` | `87:C620` | Overlap. |
| `84:9B20` | `0E 9C 84` | encoded | `84:9C0E` | `84:9B1F` | Pair comparison. |
| `80:9A73` | `59 E5` | `80` | `80:E559` | `80:9A72` | Controller. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 87:C462

Dive subphase.

```asm
; Source    M   X   Instruction       Interpretation
87:C462   8   8   LDX $03
87:C464   8   8   JMP ($C467,X)     ; Use initial and descending entries.
```

### 87:C46F

Visit 514 initializes the dive.

```asm
; Source    M   X   Instruction       Interpretation
87:C46F   8   8   LDA #$02
87:C471   8   8   STA $03
87:C473   8   8   LDA #$00
87:C475   8   8   STA $1C
87:C477   8   8   LDA #$FE
87:C479   8   8   STA $1D           ; Upward rate $FE00 moves down two pixels.
87:C47B   8   8   LDA #$15
87:C47D   8   8   STA $33           ; Start at 21.
87:C47F   8   8   LDA #$01
87:C481   8   8   JSL $848F07
87:C485   8   8   RTS
```

### 87:C486

Countdown before movement.

```asm
; Source    M   X   Instruction       Interpretation
87:C486   8   8   DEC $33
87:C488   8   8   BNE $87:C499      ; The timer remains nonzero through contact.
```

### 87:C499

Move before checking the mouth.

```asm
; Source    M   X   Instruction       Interpretation
87:C499   8   8   JSL $82825D       ; First movement on visit 515.
87:C49D   8   8   JSL $848EEA
87:C4A1   8   8   JMP $C608         ; Enter the narrow contact pass.
```

### 87:C608

Capture requires vertical clearance, successful contact and a free claim.

```asm
; Source    M   X   Instruction       Interpretation
87:C608   8   8   REP #$21          ; Clear carry and select word accumulation.
87:C60A  16   8   LDA $08
87:C60C  16   8   ADC #$0010
87:C60F  16   8   CMP $0BB0
87:C612  16   8   SEP #$20
87:C614   8   8   BCS $87:C645      ; Skip if body Y plus 16 is at or below the player.
87:C616   8   8   STZ $26           ; Temporarily suppress ordinary damage.
87:C618   8   8   LDA #$ED
87:C61A   8   8   STA $20
87:C61C   8   8   LDA #$D2
87:C61E   8   8   STA $21
87:C620   8   8   JSL $849B03       ; Test mouth descriptor $D2ED.
87:C624   8   8   BEQ $87:C639      ; Visit 527 branches. Visit 528 falls through in the contact suffix.
87:C626   8   8   LDA $0C26
87:C629   8   8   LSR A             ; Move owner bit zero into carry.
87:C62A   8   8   BCS $87:C639
87:C62C   8   8   LDA #$01
87:C62E   8   8   TSB $0C26         ; Claim player.
87:C631   8   8   TSB $37           ; Set bit zero of the saved anchor as well.
87:C633   8   8   LDA #$04
87:C635   8   8   STA $02           ; Change to carry with subphase zero.
87:C637   8   8   STZ $03
87:C639   8   8   LDA #$02
87:C63B   8   8   STA $26           ; Restore contact damage two.
87:C63D   8   8   LDA #$E8
87:C63F   8   8   STA $20
87:C641   8   8   LDA #$D2
87:C643   8   8   STA $21           ; Restore the body descriptor.
87:C645   8   8   RTS
```

### 84:9B03

Common contact service with the enemy in direct page.

```asm
; Source    M   X   Instruction       Interpretation
84:9B03   8   8   REP #$10
84:9B05   8  16   LDA $27
84:9B07   8  16   BEQ $84:9B79
84:9B09   8  16   LDA $0E
84:9B0B   8  16   BEQ $84:9B3E      ; Reject if the previous visibility byte was zero.
84:9B0D   8  16   LDA $1F0C
84:9B10   8  16   BNE $84:9B3E
84:9B12   8  16   LDA $0C32
84:9B15   8  16   BNE $84:9B28
84:9B17   8  16   LDA $0C30
84:9B1A   8  16   BNE $84:9B28
84:9B1C   8  16   LDX #$0BA8
84:9B1F   8  16   JSL $849C0E       ; Compare the active descriptor against the player.
84:9B23   8  16   BCC $84:9B3E      ; Carry clear returns zero.
84:9B25   8  16   JMP $9D07         ; Stop before the external operation.
```

### 84:9B28

Later inhibited contact.

```asm
; Source    M   X   Instruction       Interpretation
84:9B28   8  16   LDA $0E18
84:9B2B   8  16   BEQ $84:9B3E      ; No alternate target here.
```

### 84:9B3E

Miss with byte indices restored.

```asm
; Source    M   X   Instruction       Interpretation
84:9B3E   8  16   SEP #$10
84:9B40   8   8   LDA #$00          ; Return A=0, Z=1.
84:9B42   8   8   RTL
```

### 84:9D23

Independent success suffix with word indices.

```asm
; Source    M   X   Instruction       Interpretation
84:9D23   8  16   LDA $26
84:9D25   8  16   BEQ $84:9D79      ; The mouth skips the hurt path.
```

### 84:9D79

Success return to the body.

```asm
; Source    M   X   Instruction       Interpretation
84:9D79   8  16   SEP #$10
84:9D7B   8   8   LDA #$01          ; A=1, Z=0.
84:9D7D   8   8   RTL
```

### 80:9A6A

Scheduler input and sign test.

```asm
; Source    M   X   Instruction       Interpretation
80:9A6A   8   8   INC $0B9C         ; The scheduler advances its own clock.
80:9A6D   8   8   LDA $1F7F
80:9A70   8   8   BNE $80:9A75
80:9A72   8   8   JSR $E559         ; Map the controller.
80:9A75   8   8   LDA $1F9F
80:9A78   8   8   BPL $80:9A91      ; Only the high bit matters here.
```

### 80:9A91

Resume on the nonnegative side.

```asm
; Source    M   X   Instruction       Interpretation
80:9A91   8   8   LDA $1F24
80:9A94   8   8   BNE $80:9B05      ; Continue to the actor passes.
```

## Sources

- `docs/parity/native-code/x1/x1-actor-sky-claw.md`
- `docs/parity/native-code/x1/x1-shared-87c6b1.md`
- `docs/parity/native-code/x1/x1-shared-87c646.md`
- `docs/parity/native-code/x1/x1-service-849b03.md`
- `docs/parity/native-code/x1/x1-shared-818167.md`
- `docs/parity/native-code/x1/x1-airborne-movement.md`
- `tools/parity/test_x1_chameleon_axemax.py`
- `XSharpShared/Engine/Enemies/X1/X1SkyClawControl.cs`
- `XSharp.Enemies.X1/Enemies/Functional/SkyClaw.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp.Tests/X1SkyClawControlTests.cs`
- `tools/parity/test_x1_sky_claw_capture.py`

## Open questions

- Stage 05, checkpoint zero. Use the original foreground, scanner, READY sequence and separate player windows from test_x1_chameleon_axemax. Supply right on visits 175 through 383, then release. No position, enemy, facing or capture setup. The action and suffix share WRAM. The intervening cartridge check, external feedback, interrupts, device services and presentation are outside the probes. Visit numbers count scheduler calls.
- After each actual overlap at $84:9B25 stop before $84:9D07. Independently enter $84:9D23 with the same WRAM and live CPU return stack. No device readback or counter update is supplied. From an initial zero, even two increments in either route leave the sign clear. In the later calls the probe checks that only $80:9A75 reads $1F9F and the nonnegative branch is taken. Subsequent results are conditional on these suffixes.
- Visit 528 reaches the boundary with D=$0E68, X=$0BA8, M=8 and X width 16. The continuation leaves the player at (389,1679) with 16 HP, the body at (392,1652) and $0C26 equal to one. No $87:C6B1 placement yet. An independent second claim after recovery reaches the same contact boundary on visit 581.
- A05 in docs/parity/cloud-reviews/field-reports-2026-12-27.md. Source comparison to XSharp master 999a448e642383ac27becbd99b747a622864db12. SkyClaw.CapturePlayer requests a hurt state. The native zero-damage suffix bypasses the hurt store. The next player action is input dependent.
