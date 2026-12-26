# X1 — Armored Armadillo, volley admission, muzzle effect and failed shot cost

X1 USA v1.0, $83:B6D2 at headerless file offset $01B6D2. A fresh nonzero positive control decrements the volley count before testing the hostile projectile pool. Only a successful projectile request can request a muzzle effect, and the CPU command follows both allocation paths. The threat test runs even if the final turn already selected waiting. The count table extends the script evidence in x1-service-83b9c8.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D = regular actor, $0E68 in the probe | +$02 | 1 | Action. | `83:B2E8` |
| D = regular actor, $0E68 in the probe | +$03 | 1 | Volley substate. | `83:B69D` |
| D = regular actor, $0E68 in the probe | +$05 | 2 | Integer boss X. | `83:B6F7`, `83:B71F` |
| D = regular actor, $0E68 in the probe | +$08 | 2 | Integer boss Y. | `83:B6FC`, `83:B724` |
| D = regular actor, $0E68 in the probe | +$0F | 1 | Control byte. | `83:B6CA` |
| D = regular actor, $0E68 in the probe | +$11 | 1 | Attributes including direction bit six. | `83:B6E3`, `83:B718` |
| D = regular actor, $0E68 in the probe | +$17 | 1 | Pending image marker. | `83:B6C2`, `83:B6C8` |
| D = regular actor, $0E68 in the probe | +$36 | 1 | Requests left. | `83:B6B6`, `83:B6D0` |
| X = hostile projectile | +$00 | 1 | Occupancy. | `83:B6D8` |
| X = hostile projectile | +$05 | 2 | Integer X. | `83:B6F9` |
| X = hostile projectile | +$08 | 2 | Integer Y. | `83:B702` |
| X = hostile projectile | +$0A | 1 | Type four. | `83:B6DD` |
| X = hostile projectile | +$0B | 1 | Parameter zero. | `83:B6E0` |
| X = hostile projectile | +$11 | 1 | Direction bit only. | `83:B6E7` |
| X = effect | +$00 | 1 | Effect occupancy. | `83:B70B` |
| X = effect | +$05 | 2 | Integer X. | `83:B721` |
| X = effect | +$08 | 2 | Integer Y. | `83:B726` |
| X = effect | +$0A | 1 | Type $10. | `83:B710` |
| X = effect | +$0B | 1 | Parameter $0F. | `83:B715` |
| X = effect | +$11 | 1 | All boss attributes. | `83:B71A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:B3DC` | `9D B6` | `83` | `83:B69D` | `83:B2EA` | Combat action 2. |
| `83:B6AD` | `86 90 84` | encoded | `84:9086` | `83:B6AC` | Draw the number of attempts. |
| `83:B6BB` | `C8 B9` | `83` | `83:B9C8` | `83:B6BA` | Initialize the volley pose. |
| `83:B6BF` | `EA 8E 84` | encoded | `84:8EEA` | `83:B6BE` | Advance the pose once. |
| `83:B6D3` | `58 83 82` | encoded | `82:8358` | `83:B6D2` | Search eight $40-byte hostile projectile slots starting at $1428. |
| `83:B706` | `D3 82 82` | encoded | `82:82D3` | `83:B705` | Search the separate $1928 effect pool, returning M8/X16. |
| `83:B72E` | `A2 88 80` | encoded | `80:88A2` | `83:B72D` | Queue command $33 even with no projectile. |
| `80:F809` | `3B B9 83` | encoded | `83:B93B` | `80:F808` | Initialize and move immediately, as reviewed in x1-service-83b9c8. |
| `83:B6A2` | `A8 B6` | `83` | `83:B6A8` | `83:B69F` | Offset $00. Setup. |
| `83:B6A4` | `BE B6` | `83` | `83:B6BE` | `83:B69F` | Offset $02. Active. |
| `83:B6A6` | `5C B7` | `83` | `83:B75C` | `83:B69F` | Offset $04. Guard. |
| `80:F79B` | `08 F8` | `80` | `80:F808` | `80:D4FD` | Straight and radial shots use the same bridge. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:C970` | `034970` | `83:B6B3` | 16 | 1 | 1 | 16 | Attempts per volley. Sequence 4, 5, 4, 3 repeats except the last entry gives five. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:B2E8

Enemy $14 active dispatch in x1-armored-armadillo. D at the boss, DBR $86, binary mode and M8/X8. The selected action returns to the weapon response pass.

```asm
; Source    M   X   Instruction       Interpretation
83:B2E8   8   8   LDX $02           ; Even byte offset.
83:B2EA   8   8   JSR ($B3DA,X)     ; Action 2.
```

### 83:B69D

Volley dispatch.

```asm
; Source    M   X   Instruction       Interpretation
83:B69D   8   8   LDX $03           ; Even substate byte.
83:B69F   8   8   JMP ($B6A2,X)     ; Call paths for setup, active fire and guard.
```

### 83:B6AC

Count lookup after setting the active substate. Existing x1-service-83b9c8 maps request six to body selector 12 or exposed selector five.

```asm
; Source    M   X   Instruction       Interpretation
83:B6AC   8   8   JSL $849086       ; Draw the number of attempts.
83:B6B0   8   8   AND #$0F          ; Mask to 16 entries.
83:B6B2   8   8   TAX
83:B6B3   8   8   LDA $C970,X       ; Index the count table.
83:B6B6   8   8   STA $36           ; Store three, four or five attempts.
83:B6B8   8   8   LDA #$06
83:B6BA   8   8   JSR $B9C8         ; Initialize the volley pose.
83:B6BD   8   8   RTS
```

### 83:B6BE

M8/X8 at the pose latch. The allocator returns X16 on both exits.

```asm
; Source    M   X   Instruction       Interpretation
83:B6BE   8   8   JSL $848EEA       ; Advance the pose once.
83:B6C2   8   8   LDA $17
83:B6C4   8   8   BPL $83:B741      ; Old marker without a new image skips to the threat scan.
83:B6C6   8   8   AND #$7F
83:B6C8   8   8   STA $17           ; Clear the pending bit.
83:B6CA   8   8   LDA $0F
83:B6CC   8   8   BMI $83:B733      ; A negative control is the turn marker.
83:B6CE   8   8   BEQ $83:B741      ; Zero sends no shot.
83:B6D0   8   8   DEC $36           ; Spend one attempted shot.
83:B6D2   8   8   JSL $828358       ; Search eight $40-byte hostile projectile slots starting at $1428.
83:B6D6   8   8   BNE $83:B729      ; Failure skips both slot initializations.
```

### 83:B6D8

Success, M8/X16.

```asm
; Source    M   X   Instruction       Interpretation
83:B6D8   8  16   INC $0000,X       ; Activate the projectile.
83:B6DB   8  16   LDA #$04
83:B6DD   8  16   STA $000A,X       ; Hostile selector four.
83:B6E0   8  16   STZ $000B,X       ; Parameter zero chooses straight motion.
83:B6E3   8  16   LDA $11
83:B6E5   8  16   AND #$40          ; Copy only facing.
83:B6E7   8  16   STA $0011,X
83:B6EA   8  16   ASL A
83:B6EB   8  16   ASL A             ; Move facing into carry.
83:B6EC   8  16   REP #$20
83:B6EE  16  16   LDA #$000F
83:B6F1  16  16   BCS $83:B6F6      ; Right gives +15. Left gives -15.
83:B6F3  16  16   LDA #$FFF1
83:B6F6  16  16   CLC
83:B6F7  16  16   ADC $05
83:B6F9  16  16   STA $0005,X       ; Store integer X while keeping the old slot fraction.
83:B6FC  16  16   LDA $08
83:B6FE  16  16   SEC
83:B6FF  16  16   SBC #$000E        ; Fourteen pixels above the boss.
83:B702  16  16   STA $0008,X       ; Preserve the old Y fraction too.
83:B705  16  16   JSL $8282D3       ; Search the separate $1928 effect pool, returning M8/X16.
```

### 83:B709

The effect is optional and anchored on the boss.

```asm
; Source    M   X   Instruction       Interpretation
83:B709   8  16   BNE $83:B729      ; No effect leaves the projectile intact.
83:B70B   8  16   INC $0000,X
83:B70E   8  16   LDA #$10
83:B710   8  16   STA $000A,X       ; Effect type $10.
83:B713   8  16   LDA #$0F
83:B715   8  16   STA $000B,X       ; Parameter $0F.
83:B718   8  16   LDA $11
83:B71A   8  16   STA $0011,X       ; Copy all attributes, unlike the projectile.
83:B71D   8  16   REP #$20
83:B71F  16  16   LDA $05
83:B721  16  16   STA $0005,X       ; Copy integer boss X.
83:B724  16  16   LDA $08
83:B726  16  16   STA $0008,X       ; Copy integer boss Y.
```

### 83:B729

Success enters M16/X16 and either failure M8/X16.

```asm
; Source    M   X   Instruction       Interpretation
83:B729  16  16   SEP #$30          ; Restore both byte widths.
83:B72B   8   8   LDA #$33
83:B72D   8   8   JSL $8088A2       ; Queue command $33 even with no projectile.
83:B731   8   8   BRA $83:B741      ; Continue into the existing threat scan.
```

### 80:D4FD

The later hostile sweep uses a separate directory. D now selects a projectile.

```asm
; Source    M   X   Instruction       Interpretation
80:D4FD   8   8   JMP ($F793,X)     ; Doubled type four selects the bridge at $80:F808.
```

### 80:F808

Projectile bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F808   8   8   JSL $83B93B       ; Initialize and move immediately, as reviewed in x1-service-83b9c8.
80:F80C   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-armored-armadillo.md`
- `docs/parity/native-code/x1/x1-service-83b9c8.md`
- `docs/parity/native-code/x1/x1-shared-83b3c7.md`
- `docs/parity/native-code/x1/x1-shared-8088a2.md`
- `XSharp.Bosses.X1/Controllers/ArmoredArmadilloControl.cs`
- `XSharp.Bosses.X1/Armadillo.cs`
- `XSharp.Bosses.X1/ArmadilloShot.cs`
- `XSharp.Tests/X1ArmoredArmadilloControlTests.cs`
- `tools/parity/test_x1_armadillo.py`

## Open questions

- Regression case. With count roll three and no available hostile slots, both armor variants request at ages 24, 64 and 104, then turn at 28, 68 and 108. No effect lookup runs. All three commands remain. A valid new threat on age 108 with guard draw four overrides the selection of waiting and enters volley guard with zero attempts and 30 ticks.
- From (128,112), a rightward shot is at (143,98) before its own first pass and (146,98) after it. The leftward positions are (113,98) and (110,98). Fractions 91 and 123 survive. The effect uses (128,112) independently of direction. Filling its pool leaves the projectile and command unchanged.
- ArmoredArmadilloControl.Fire clamps the admitted count separately from Fired. Armadillo.CheckWeapons plays the cue on Fired and ArmadilloShot.Fire attempts the effect after reservation. Those source paths match the order. The probe invokes the projectile bridge explicitly, without establishing the live managed first-update frame or the duration of the effect.
