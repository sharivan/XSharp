# X1 — Axe Max retirement threshold and a second claim on the opening column

X1 USA v1.0, $81:D2C8 at headerless file offset $00D2C8. Retreat immediately after pile preparation and the children retire on the same pass as the body. Their own checks run first. The threshold is the displacement of the original pile from the previous camera. Returning through the same column reclaims the marker, replaces a stale timer and launches a new log.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1E4D | 2 | Left edge. The retention check precedes the follow update. | `80:DC64`, `80:DC6E`, `80:DC8E`, `82:8073` |
| Low WRAM | $1E6A | 2 | Previous camera edge for the strip scan. | `80:DC61` |
| Actor direct page | +$33 | 2 | Anchor X. | `81:D2B6` |
| Actor direct page | +$35 | 2 | Anchor Y. | `81:D2BA` |
| Child direct page | +$37 | 2 | Owner. | `81:B191`, `81:B35C` |
| Parent indexed by X | +$37 | 2 | Lower child address. | `81:B361`, `81:B366` |
| Parent indexed by X | +$39 | 2 | Upper child address. | `81:B36B`, `81:B370` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:DCA6` | `F1 DC` | `80` | `80:DCF1` | `80:DCA5` | Read the strip. |
| `81:B1CB` | `0E B2` | `81` | `81:B20E` | `81:B1A0` | Resting projectile state. |
| `81:B1A8` | `6E 80 82` | encoded | `82:806E` | `81:B1A7` | Child lifetime test. |
| `81:B1C2` | `53 B3` | `81` | `81:B353` | `81:B1C1` | Unlink a projectile. |
| `81:B374` | `A3 83 82` | encoded | `82:83A3` | `81:B373` | Clear a projectile. |
| `81:D2BF` | `6E 80 82` | encoded | `82:806E` | `81:D2BE` | Check the stored pile anchor. |
| `81:D2CB` | `87 83 82` | encoded | `82:8387` | `81:D2CA` | Release an event-owned body. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DC61

Camera scan direction, with word A and indexes.

```asm
; Source    M   X   Instruction       Interpretation
80:DC61  16  16   LDA $1E6A
80:DC64  16  16   CMP $1E4D         ; Compare previous and current left edges.
80:DC67  16  16   BMI $80:DC7F      ; Movement right takes the negative branch.
```

### 80:DC69

No movement or a retreat.

```asm
; Source    M   X   Instruction       Interpretation
80:DC69  16  16   AND #$FFE0
80:DC6C  16  16   STA $00
80:DC6E  16  16   LDA $1E4D
80:DC71  16  16   AND #$FFE0
80:DC74  16  16   CMP $00           ; Compare aligned columns.
80:DC76  16  16   BEQ $80:DCA8      ; Equal columns skip a horizontal strip.
80:DC78  16  16   LDA $1E4D
80:DC7B  16  16   STA $00           ; After a left crossing use the current left edge.
80:DC7D  16  16   BRA $80:DC97
```

### 80:DC7F

Movement right and common strip request.

```asm
; Source    M   X   Instruction       Interpretation
80:DC7F  16  16   AND #$FFE0
80:DC82  16  16   STA $00
80:DC84  16  16   LDA $1E4D
80:DC87  16  16   AND #$FFE0
80:DC8A  16  16   CMP $00
80:DC8C  16  16   BEQ $80:DCA8      ; The same column produces no horizontal strip.
80:DC8E  16  16   LDA $1E4D
80:DC91  16  16   CLC
80:DC92  16  16   ADC #$0100        ; Camera 161 yields 417, in the same 32-pixel column as X=440.
80:DC95  16  16   STA $00
80:DC97  16  16   LDA $1E50
80:DC9A  16  16   SEC
80:DC9B  16  16   SBC #$0020        ; Begin 32 pixels above the camera.
80:DC9E  16  16   STA $02
80:DCA0  16  16   LDA #$0120
80:DCA3  16  16   STA $04
80:DCA5  16  16   JSR $DCF1         ; First and second claims enter the same event reader.
80:DCA8  16  16   LDA $1E50
80:DCAB  16  16   CMP $1E6C
80:DCAE  16  16   BEQ $80:DCED      ; The top remains at 512.
```

### 81:B187

Child update before checking the camera.

```asm
; Source    M   X   Instruction       Interpretation
81:B187   8   8   LDA #$03
81:B189   8   8   STA $28
81:B18B   8   8   LDA $3D
81:B18D   8   8   BEQ $81:B19A      ; The initial visit has no saved activity.
81:B18F   8   8   REP #$10
81:B191   8  16   LDX $37           ; Recover the parent pointer on later visits.
81:B193   8  16   LDA $0000,X
81:B196   8  16   STA $3D           ; Remember whether it is still active.
81:B198   8  16   SEP #$10
81:B19A   8   8   LDA $3C
81:B19C   8   8   TSB $11
81:B19E   8   8   LDX $01
81:B1A0   8   8   JSR ($B1C7,X)     ; Run phase four on all three slots immediately before this retirement.
81:B1A3   8   8   JSL $8280B4
81:B1A7   8   8   JSL $82806E
81:B1AB   8   8   BCS $81:B1C1      ; Carry set requests local unlink.
```

### 81:B1C1

Retire a child.

```asm
; Source    M   X   Instruction       Interpretation
81:B1C1   8   8   JSR $B353         ; Do not use the placement workspace on this release.
81:B1C4   8   8   STZ $28
81:B1C6   8   8   RTL
```

### 81:B353

Match the current child against the lower address.

```asm
; Source    M   X   Instruction       Interpretation
81:B353   8   8   PHP
81:B354   8   8   SEP #$20
81:B356   8   8   REP #$10
81:B358   8  16   LDA $3D
81:B35A   8  16   BEQ $81:B373      ; The parent is still alive on this visit.
81:B35C   8  16   LDX $37
81:B35E   8  16   REP #$20
81:B360  16  16   TDC               ; Use the address of the current projectile.
81:B361  16  16   CMP $0037,X
81:B364  16  16   BNE $81:B36B      ; Only the lower log matches this word.
81:B366  16  16   STZ $0037,X       ; Remove it from the parent.
81:B369  16  16   BRA $81:B373
```

### 81:B36B

Upper comparison and release.

```asm
; Source    M   X   Instruction       Interpretation
81:B36B  16  16   CMP $0039,X
81:B36E  16  16   BNE $81:B373      ; The base matches neither link.
81:B370  16  16   STZ $0039,X       ; The upper log clears this word.
81:B373  16  16   JSL $8283A3       ; Clear this projectile's header.
```

### 81:B377

Restore the saved status.

```asm
; Source    M   X   Instruction       Interpretation
81:B377   8  16   PLP               ; The caller used byte indexes.
```

### 81:B378

Return to the projectile.

```asm
; Source    M   X   Instruction       Interpretation
81:B378   8   8   RTS               ; Return with both widths short.
```

### 81:D2AE

Body lifetime check after local action.

```asm
; Source    M   X   Instruction       Interpretation
81:D2AE   8   8   REP #$10
81:D2B0   8  16   LDX $05
81:D2B2   8  16   PHX               ; Preserve the offset coordinates.
81:D2B3   8  16   LDX $08
81:D2B5   8  16   PHX
81:D2B6   8  16   LDX $33
81:D2B8   8  16   STX $05           ; Replace 472 with the anchor 440.
81:D2BA   8  16   LDX $35
81:D2BC   8  16   STX $08           ; Replace 652 with 666.
81:D2BE   8  16   JSL $82806E       ; Use camera 121 at visit 348 and 120 at 349.
81:D2C2   8  16   PLX
81:D2C3   8  16   STX $08
81:D2C5   8  16   PLX
81:D2C6   8  16   STX $05           ; Restore the body without disturbing carry.
81:D2C8   8  16   BCC $81:D2CE      ; Keep the actor when carry is clear.
81:D2CA   8  16   JSL $828387       ; Release the placement and body.
81:D2CE   8  16   RTS
```

### 82:806E

Retention bounds on the body with X sixteen. The child scans enter with X eight.

```asm
; Source    M   X   Instruction       Interpretation
82:806E   8  16   REP #$20
82:8070  16  16   SEC
82:8071  16  16   LDA $05
82:8073  16  16   SBC $1E4D         ; Subtract the current camera before the follow update.
82:8076  16  16   CLC
82:8077  16  16   ADC #$0040        ; Add 64, comparing 383 and then 384.
82:807A  16  16   CMP #$0180
82:807D  16  16   BCS $82:808C      ; The unsigned upper endpoint is excluded.
82:807F  16  16   SEC
82:8080  16  16   LDA $08
82:8082  16  16   SBC $1E50
82:8085  16  16   CLC
82:8086  16  16   ADC #$0040
82:8089  16  16   CMP #$0160        ; Vertical size 352 after the same bias.
82:808C  16  16   SEP #$20          ; Carry survives the width change.
82:808E   8  16   RTL
```

## Sources

- `docs/parity/native-code/x1/x1-actor-0b.md`
- `docs/parity/native-code/x1/x1-pool-f793-08.md`
- `docs/parity/native-code/x1/x1-event-dispatch.md`
- `docs/parity/native-code/x1/x1-proximity.md`
- `docs/parity/native-code/x1/x1-shared-818167.md`
- `docs/parity/native-code/x1/x1-shared-8189f0.md`
- `tools/parity/test_x1_stage_admission.py`
- `tools/parity/test_x1_spawn_delay.py`
- `XSharpShared/Engine/Enemies/X1/X1AxeMaxCycle.cs`
- `XSharp/Engine/Entities/Enemies/AxeMax/AxeMax.cs`
- `XSharp/Engine/Entities/Enemies/AxeMax/AxeMaxLumberjack.cs`
- `XSharp/Engine/Entities/Enemies/AxeMax/AxeMaxTrunkBase.cs`
- `XSharp/Engine/Entities/Enemies/AxeMax/AxeMaxTrunk.cs`
- `tools/parity/test_x1_chameleon_axemax.py`

## Open questions

- Stage 02. Preload checkpoint zero and use the READY sequence. The phase-zero player call ends before $81:8246. Start the ordinary phase-two scheduler tests at visit 175. Supply the held controller and consume the previous queues each visit. The $81:8136 and $81:817F windows share WRAM, leaving the cartridge interval untested. No external feedback, asynchronous asset jobs, interrupts or presentation are modeled.
- At visit 319 the first pile is ready. Hold left on 320–351 and right on 352–383. At 348 all four headers still read $0401. At 349 the three projectile headers clear in ascending address order before the placement byte $7E:FA1B and body at $0EE8. The new camera is already at 118 when that visit ends.
- At 382 camera 159 advances to 161 and $0EE8 is claimed again with stale timer 35. The next update replaces that timer with thirty and reuses $1428, $1468 and $14A8. First release on this branch is visit 449, movement at 450. On the uninterrupted branch visit 449 is the second release.
- Source comparison to XSharp master 999a448e642383ac27becbd99b747a622864db12 for docs/parity/cloud-reviews/field-reports-2026-12-27.md A06. The opening column admits, retires and reclaims the pile using input only after the initial checkpoint setup. The managed AxeMax lifetime and camera spawner can be checked against these coordinates. This is a native observation, with no managed session or screen comparison.
