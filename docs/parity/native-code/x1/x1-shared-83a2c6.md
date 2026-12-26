# X1 — Charged cutter history, sibling scan and retention

X1 USA v1.0, $83:A2C6 at headerless file offset $01A2C6. Movement precedes the history shift. A retained nonzero-offset blade scans eight weapon slots and clears its own offset. The candidate status and selector use X, but the final offset read always uses D. This lets every retained blade submit two requests on its first active movement. x1-boomerang-cutter covers the phase bodies. The associated regression probes also exercise that report's ordinary return boundaries.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D = weapon slot at $1228 + $40 times index | +$01 | 1 | Primary state. | `83:A2BF` |
| D = weapon slot at $1228 + $40 times index | +$02 | 1 | Motion phase. | `83:A2C1` |
| D = weapon slot at $1228 + $40 times index | +$05 | 2 | Integer X. | `80:D43B` |
| D = weapon slot at $1228 + $40 times index | +$08 | 2 | Integer Y. | `80:D43F` |
| D = weapon slot at $1228 + $40 times index | +$0B | 1 | Original launch offset. Cleared on retained active movement. | `83:A2F2`, `83:A307`, `83:A31A`, `83:A322` |
| D = weapon slot at $1228 + $40 times index | +$17 | 1 | Image and pending flag. | `83:A32E`, `83:A336`, `83:A341` |
| D = weapon slot at $1228 + $40 times index | +$18 | 1 | Displacement for each request. | `83:A32C`, `83:A33E` |
| D = weapon slot at $1228 + $40 times index | +$22 | 2 | Pre-move X. | `80:D43D`, `83:A2D0` |
| D = weapon slot at $1228 + $40 times index | +$24 | 2 | Pre-move Y. | `80:D441`, `83:A2DC` |
| D = weapon slot at $1228 + $40 times index | +$28 | 2 | Recent X. | `83:A2CC`, `83:A2D2` |
| D = weapon slot at $1228 + $40 times index | +$2A | 2 | Middle X. | `83:A2C8`, `83:A2CE` |
| D = weapon slot at $1228 + $40 times index | +$2D | 2 | Oldest X. | `83:A2CA` |
| D = weapon slot at $1228 + $40 times index | +$30 | 1 | Interruption field. | `83:A2BB` |
| D = weapon slot at $1228 + $40 times index | +$3A | 2 | Recent Y. | `83:A2D8`, `83:A2DE` |
| D = weapon slot at $1228 + $40 times index | +$3C | 2 | Middle Y. | `83:A2D4`, `83:A2DA` |
| D = weapon slot at $1228 + $40 times index | +$3E | 2 | Oldest Y. | `83:A2D6` |
| X = weapon candidate | +$00 | 1 | Candidate status. | `83:A2FB` |
| X = weapon candidate | +$0A | 1 | Candidate type. | `83:A300` |
| Low WRAM | $0BDD | 1 | Weapon count. | `83:A2E8`, `83:A387` |
| Low WRAM | $0C25 | 1 | Charged count on this path. | `83:A2EB`, `83:A38A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:A2E3` | `6E 80 82` | encoded | `82:806E` | `83:A2E2` | Keep current X in [-64,320) and Y in [-64,288) relative to the camera. |
| `83:A2EF` | `A3 83 82` | encoded | `82:83A3` | `83:A2EE` | Clear slot words and return to the bridge. |
| `83:A31F` | `EA 8E 84` | encoded | `84:8EEA` | `83:A31E` | Advance the main pose before inspecting the offset again. |
| `83:A327` | `CA 8F 84` | encoded | `84:8FCA` | `83:A326` | Main request with the current marker. |
| `83:A339` | `CA 8F 84` | encoded | `84:8FCA` | `83:A338` | Second request. |
| `83:A344` | `B4 80 82` | encoded | `82:80B4` | `83:A343` | Presentation uses narrower camera bounds than retention. |
| `83:A38E` | `A3 83 82` | encoded | `82:83A3` | `83:A38D` | Same clear path as culling, without movement or pose advance. |
| `83:A347` | `4D A3` | `83` | `83:A34D` | `83:A2C3` | Offset $00. Ten launch movements. |
| `83:A349` | `5E A3` | `83` | `83:A35E` | `83:A2C3` | Offset $02. Rotate first for 28 visits. |
| `83:A34B` | `59 A3` | `83` | `83:A359` | `83:A2C3` | Offset $04. Keep final velocity. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D439

Snapshot used on the ordinary $80:D3F3 sweep. D selects a weapon, DBR $86 and binary mode. The alternate entry at $80:D443 skips this snapshot.

```asm
; Source    M   X   Instruction       Interpretation
80:D439   8   8   REP #$20          ; Word coordinates without fractions.
80:D43B  16   8   LDA $05
80:D43D  16   8   STA $22           ; Preserve X before motion.
80:D43F  16   8   LDA $08
80:D441  16   8   STA $24           ; Preserve Y before motion.
```

### 83:A2BB

Short phase call returning to $83:A2C6. Reuse the entry in x1-boomerang-cutter to distinguish primary six from primary two.

```asm
; Source    M   X   Instruction       Interpretation
83:A2BB   8   8   STZ $30           ; Primary six clears the interruption field.
83:A2BD   8   8   LDA #$02
83:A2BF   8   8   STA $01           ; Restore primary two before moving.
83:A2C1   8   8   LDX $02           ; Phase byte 0, 2 or 4.
83:A2C3   8   8   JSR ($A347,X)     ; Every phase integrates once before RTS.
```

### 83:A2C6

Post-movement history and retention test.

```asm
; Source    M   X   Instruction       Interpretation
83:A2C6   8   8   REP #$20          ; Shift integer X and Y independently.
83:A2C8  16   8   LDA $2A
83:A2CA  16   8   STA $2D           ; Middle X becomes oldest.
83:A2CC  16   8   LDA $28
83:A2CE  16   8   STA $2A           ; Recent X becomes middle.
83:A2D0  16   8   LDA $22
83:A2D2  16   8   STA $28           ; Pre-move X becomes recent.
83:A2D4  16   8   LDA $3C
83:A2D6  16   8   STA $3E           ; Middle Y becomes oldest.
83:A2D8  16   8   LDA $3A
83:A2DA  16   8   STA $3C           ; Recent Y becomes middle.
83:A2DC  16   8   LDA $24
83:A2DE  16   8   STA $3A           ; Pre-move Y becomes recent.
83:A2E0  16   8   SEP #$20
83:A2E2   8   8   JSL $82806E       ; Keep current X in [-64,320) and Y in [-64,288) relative to the camera.
83:A2E6   8   8   BCC $83:A2F2      ; Carry clear retains the blade.
83:A2E8   8   8   DEC $0BDD         ; Remove one weapon claim.
83:A2EB   8   8   DEC $0C25         ; Remove one initialized charged blade.
83:A2EE   8   8   JML $8283A3       ; Clear slot words and return to the bridge.
```

### 83:A2F2

Check other weapon records with M8/X16. D remains the moving slot throughout the scan.

```asm
; Source    M   X   Instruction       Interpretation
83:A2F2   8   8   LDA $0B
83:A2F4   8   8   BEQ $83:A31E      ; An offset of zero bypasses the search.
83:A2F6   8   8   REP #$10
83:A2F8   8  16   LDX #$1228        ; Start at slot zero even for a later blade.
83:A2FB   8  16   LDA $0000,X       ; Test only the low status byte.
83:A2FE   8  16   BEQ $83:A30B
83:A300   8  16   LDA $000A,X       ; Read the candidate type.
83:A303   8  16   CMP #$16          ; Filter for charged blades.
83:A305   8  16   BNE $83:A30B
83:A307   8  16   LDA $0B           ; Read the current blade's offset through D. No X indexing on this instruction.
83:A309   8  16   BEQ $83:A31C      ; Z cannot be set on this uninterrupted path because the earlier nonzero test uses the same byte.
83:A30B   8  16   REP #$20
83:A30D  16  16   TXA
83:A30E  16  16   CLC
83:A30F  16  16   ADC #$0040        ; Advance to the next weapon slot.
83:A312  16  16   TAX
83:A313  16  16   SEP #$20
83:A315   8  16   CPX #$1428        ; Exclusive upper bound.
83:A318   8  16   BCC $83:A2FB
83:A31A   8  16   STZ $0B           ; Exhaustion clears the current offset even with an active lead.
83:A31C   8  16   SEP #$30          ; Restore byte widths.
```

### 83:A31E

Advance pose, then repeat the paired requests from setup.

```asm
; Source    M   X   Instruction       Interpretation
83:A31E   8   8   JSL $848EEA       ; Advance the main pose before inspecting the offset again.
83:A322   8   8   LDA $0B
83:A324   8   8   BNE $83:A343      ; Nonzero bypasses both requests.
83:A326   8   8   JSL $848FCA       ; Main request with the current marker.
83:A32A   8   8   LDA #$0C
83:A32C   8   8   STA $18           ; Temporary child displacement.
83:A32E   8   8   LDA $17
83:A330   8   8   PHA               ; Save consumed main marker.
83:A331   8   8   CLC
83:A332   8   8   ADC #$08          ; Offset the child index by eight.
83:A334   8   8   ORA #$80          ; Set the pending bit.
83:A336   8   8   STA $17
83:A338   8   8   JSL $848FCA       ; Second request.
83:A33C   8   8   LDA #$08
83:A33E   8   8   STA $18           ; Restore main displacement.
83:A340   8   8   PLA
83:A341   8   8   STA $17           ; Restore main image.
83:A343   8   8   JML $8280B4       ; Presentation uses narrower camera bounds than retention.
```

### 83:A387

Immediate removal for primary states four and eight in the table at $83:A1E0.

```asm
; Source    M   X   Instruction       Interpretation
83:A387   8   8   DEC $0BDD         ; Release one weapon.
83:A38A   8   8   DEC $0C25         ; Release one initialized blade.
83:A38D   8   8   JML $8283A3       ; Same clear path as culling, without movement or pose advance.
```

## Sources

- `docs/parity/native-code/x1/x1-boomerang-cutter.md`
- `docs/parity/native-code/x1/x1-pool-f6a5-0e.md`
- `docs/parity/native-code/x1/x1-service-848fca.md`
- `docs/parity/native-code/x1/x1-shared-828538.md`
- `XSharp/Engine/Players/X1BoomerangCutterControl.cs`
- `XSharp/Engine/Entities/Weapons/X1BoomerangCutterWeapon.cs`
- `XSharp/Engine/NativeBoomerangCutter.cs`
- `XSharp/Engine/Entities/Effects/X1BoomerangCutterTrail.cs`
- `tools/parity/test_x1_bank83_weapons.py`

## Open questions

- Regression case. Four blades in the first four slots read $83:A307 twelve times on movement one. Three offsets clear, eight request calls advance $00A3 from zero to 128, and the next movement skips the scan. Relative X 319 retains without presentation and 320 retires. Presentation alone accepts X in [-32,288) and Y in [-16,240).
- The managed controller preserves discrete history and changes phase after movements ten and 38. X1BoomerangCutterWeapon.OnThink uses camera size plus 64 for each high edge, matching these culling limits with a 256 by 224 view. No equivalence is claimed for resource requests or stale history on the restricted pass.
- Ordinary control case from x1-boomerang-cutter. Forced overlap starting on movement 17 changes the phase on 17 but first calls $82:84C0 on 18. The successful contact leaves carry set for ADC #$2000, adding 8193 to integer Y. Empty cargo, positive low-seven HP and +$39 zero yield a refund byte $81 from zero. Setting +$39 prevents only the refund. Cargo or zero HP skips contact. Independent movement 19 trials from (209,112) with targets (217,110) and (201,114) produce headings 8 and 6.
- X1BoomerangCutterWeapon.OnThink tests Returning after Step. An overlapping player could therefore be considered one visit earlier in that order. The synthetic overlap and shifted camera cases do not establish reachability or collision order in a complete level.
