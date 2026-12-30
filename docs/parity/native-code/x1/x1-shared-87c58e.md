# X1 — Sky Claw timeout, blast admission and actual damage order

X1 USA v1.0, $87:C58E at headerless file offset $03C58E. With no input after the claim, expiry allocates a $4A in the next body slot. Visibility delays contact. A subsequent overlap reaches the three-point damage suffix before the last parent placement. The parent frees its marker on the following visit.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$33 | 1 | Four-visit wait. | `87:C553`, `87:C588` |
| Actor direct page | +$37 | 1 | Claim in the anchor low byte. | `87:C591`, `87:C5E4` |
| Blast | +$0F | 1 | Contact bit and termination flag. | `87:C747` |
| Blast | +$20 | 2 | Contact descriptor. | `87:C744` |
| Blast | +$26 | 1 | Damage. | `87:C729`, `84:9D23` |
| Low WRAM | $0BAA | 1 | Player action. | `84:9D31` |
| Low WRAM | $0BCF | 1 | Player HP and high bit. | `84:9D4B`, `84:9D54`, `84:9D68` |
| Low WRAM | $0C26 | 1 | Claim bit. | `87:C58E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `87:C556` | `45 A4 84` | encoded | `84:A445` | `87:C555` | Allocate blast. |
| `84:A446` | `21 83 82` | encoded | `82:8321` | `84:A445` | Body slot search. |
| `87:C70F` | `7D 82 82` | encoded | `82:827D` | `87:C70E` | Initialize blast. |
| `87:C730` | `07 8F 84` | encoded | `84:8F07` | `87:C72F` | Select blast sequence. |
| `87:C753` | `03 9B 84` | encoded | `84:9B03` | `87:C752` | Contact. |
| `87:C757` | `EA 8E 84` | encoded | `84:8EEA` | `87:C756` | Advance sequence. |
| `87:C75B` | `B4 80 82` | encoded | `82:80B4` | `87:C75A` | Visibility. |
| `87:C59A` | `B1 C6` | `87` | `87:C6B1` | `87:C599` | Last placement. |
| `87:C5E2` | `46 C6` | `87` | `87:C646` | `87:C5E1` | Spawn fragments. |
| `87:C5EF` | `FE C6 87` | encoded | `87:C6FE` | `87:C5EE` | Parameter test. |
| `87:C707` | `87 83 82` | encoded | `82:8387` | `87:C706` | Free body. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 87:C54D

Expire on visit 590.

```asm
; Source    M   X   Instruction       Interpretation
87:C54D   8   8   LDA #$06
87:C54F   8   8   STA $03
87:C551   8   8   LDA #$04
87:C553   8   8   STA $33           ; Four further body visits.
87:C555   8   8   JSL $84A445       ; Try to spawn a blast.
87:C559   8   8   RTS               ; Skip movement and placement on this visit.
```

### 84:A445

Request a slot.

```asm
; Source    M   X   Instruction       Interpretation
84:A445   8   8   JSL $828321       ; Returns with X wide.
```

### 84:A449

X=$0EA8 on success.

```asm
; Source    M   X   Instruction       Interpretation
84:A449   8  16   BNE $84:A45F
84:A44B   8  16   INC $0000,X
84:A44E   8  16   LDA #$4A
84:A450   8  16   STA $000A,X       ; ID $4A.
84:A453   8  16   REP #$20
84:A455  16  16   LDA $05
84:A457  16  16   STA $0005,X       ; Copy integer X.
84:A45A  16  16   LDA $08
84:A45C  16  16   STA $0008,X       ; Copy integer Y.
84:A45F  16  16   SEP #$30
84:A461   8   8   RTL
```

### 87:C70A

Blast constructor in the same scheduler pass.

```asm
; Source    M   X   Instruction       Interpretation
87:C70A   8   8   LDX $01
87:C70C   8   8   BNE $87:C747      ; Future visits take the active branch.
87:C70E   8   8   JSL $82827D
87:C712   8   8   LDA $0BB9
87:C715   8   8   AND #$30
87:C717   8   8   STA $0000
87:C71A   8   8   LDA $11
87:C71C   8   8   AND #$01
87:C71E   8   8   ORA $0000
87:C721   8   8   ORA #$04
87:C723   8   8   STA $11
87:C725   8   8   STZ $12
87:C727   8   8   LDA #$03
87:C729   8   8   STA $26           ; Contact damage three.
87:C72B   8   8   STA $27           ; Three hit points.
87:C72D   8   8   LDA #$00
87:C72F   8   8   JSL $848F07
87:C733   8   8   JSL $82806E
87:C737   8   8   BCS $87:C73F
87:C739   8   8   LDA #$23
87:C73B   8   8   JSL $8088A2
87:C73F   8   8   REP #$20
87:C741  16   8   LDA #$D2F5
87:C744  16   8   STA $20           ; Install descriptor $D2F5.
87:C746  16   8   RTL               ; Return before the first contact call.
```

### 87:C747

Active blast.

```asm
; Source    M   X   Instruction       Interpretation
87:C747   8   8   LDA $0F
87:C749   8   8   BPL $87:C74F      ; The observed prefix remains active.
```

### 87:C74F

Contact depends on the old sequence flags.

```asm
; Source    M   X   Instruction       Interpretation
87:C74F   8   8   LSR A
87:C750   8   8   BCC $87:C756      ; Skip if bit zero is clear.
87:C752   8   8   JSL $849B03       ; Contact attempts on visits 591 through 604.
87:C756   8   8   JSL $848EEA       ; Advance after the test.
87:C75A   8   8   JML $8280B4       ; Update next visit's visibility.
```

### 84:9D23

Blast contact suffix on visit 592.

```asm
; Source    M   X   Instruction       Interpretation
84:9D23   8  16   LDA $26
84:9D25   8  16   BEQ $84:9D79      ; Positive damage goes through the hurt path.
84:9D27   8  16   BMI $84:9D79
84:9D29   8  16   INC $0BD8
84:9D2C   8  16   INC $0C32         ; Guard later contacts.
84:9D2F   8  16   LDA #$0E
84:9D31   8  16   STA $0BAA         ; Action fourteen.
84:9D34   8  16   STZ $0BAB
84:9D37   8  16   LDA $26
84:9D39   8  16   STA $0000
84:9D3C   8  16   LDA $1F99
84:9D3F   8  16   BIT #$04
84:9D41   8  16   BEQ $84:9D4B      ; No reduction here.
```

### 84:9D4B

Subtract three from sixteen.

```asm
; Source    M   X   Instruction       Interpretation
84:9D4B   8  16   LDA $0BCF
84:9D4E   8  16   AND #$7F
84:9D50   8  16   SEC
84:9D51   8  16   SBC $0000
84:9D54   8  16   STA $0BCF         ; Store thirteen.
84:9D57   8  16   BEQ $84:9D5B
84:9D59   8  16   BPL $84:9D66      ; Player survives.
```

### 84:9D66

Signal the hit before returning to the blast.

```asm
; Source    M   X   Instruction       Interpretation
84:9D66   8  16   LDA #$80
84:9D68   8  16   TSB $0BCF         ; Set the upper bit temporarily.
84:9D6B   8  16   LDA #$00
84:9D6D   8  16   LDY $05
84:9D6F   8  16   CPY $0BAD
84:9D72   8  16   BCC $84:9D76
84:9D74   8  16   LDA #$40
84:9D76   8  16   STA $0C11         ; Write the hurt direction.
84:9D79   8  16   SEP #$10
84:9D7B   8   8   LDA #$01          ; Success.
84:9D7D   8   8   RTL
```

### 87:C588

Parent visits 591 through 594.

```asm
; Source    M   X   Instruction       Interpretation
87:C588   8   8   DEC $33
87:C58A   8   8   BNE $87:C599
87:C58C   8   8   LDA #$01
87:C58E   8   8   TRB $0C26         ; Clear the player claim.
87:C591   8   8   TRB $37           ; Clear the local bit.
87:C593   8   8   LDA #$04
87:C595   8   8   STA $01           ; Set the outer phase for retirement.
87:C597   8   8   STA $02
87:C599   8   8   JMP $C6B1         ; Still place on the expiry visit.
```

### 87:C5D9

Retirement on visit 595.

```asm
; Source    M   X   Instruction       Interpretation
87:C5D9   8   8   LDX $02
87:C5DB   8   8   BNE $87:C5E1      ; Nonzero phase selects the fragment path.
```

### 87:C5E1

The claim is already clear.

```asm
; Source    M   X   Instruction       Interpretation
87:C5E1   8   8   JSR $C646         ; Eight small-slot requests.
87:C5E4   8   8   LDA $37
87:C5E6   8   8   LSR A
87:C5E7   8   8   BCC $87:C5EE      ; Take the ordinary parameter test.
```

### 87:C5EE

Dispatch retirement.

```asm
; Source    M   X   Instruction       Interpretation
87:C5EE   8   8   JML $87C6FE       ; Check parameter.
```

### 87:C6FE

Parameter zero.

```asm
; Source    M   X   Instruction       Interpretation
87:C6FE   8   8   LDA $0B
87:C700   8   8   BPL $87:C706      ; Take the standard release path.
```

### 87:C706

Free the slot and its marker.

```asm
; Source    M   X   Instruction       Interpretation
87:C706   8   8   JML $828387       ; Marker nine becomes available again.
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
- The ordinary fall-entry prefix stops at $81:8526. The independent continuation starts at $81:8542 with the action return still on the stack. No external bookkeeping between the two entries is modeled.
- With no input after visit 528, fall entry occurs on 531 and the struggle counter stays at fifteen. At timeout the blast is at (480,1650) and the player at (474,1671). Its first attempt on 591 encounters a zero visibility byte and never calls $84:9C0E. That pass leaves $81 in the visibility byte. Visit 592 reaches the collision boundary. The continuation then sets action fourteen and the end-of-pass HP value is thirteen. No additional HP loss through visit 608.
- On visit 594 the parent clears its claim before moving the player from (473,1664) to (474,1666). The player ends at (473,1665) on 595 with the parent slot and $7E:FA2F both clear. Blast retirement and allocation failure are outside this prefix.
- A05 in docs/parity/cloud-reviews/field-reports-2026-12-27.md. Source comparison to XSharp master 999a448e642383ac27becbd99b747a622864db12. Carry calls Place before Release on the fourth blast wait. The native claim clears before placement. The host requires matching ownership for placement. Separate these orders when checking the last player coordinate. No managed runtime check.
