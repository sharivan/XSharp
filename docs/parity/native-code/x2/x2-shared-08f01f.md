# X2 — Overdrive Ostrich recoil terrain gate, landing and volley transition

Entry `$08:F01F` at file offset `$04701F` in the unheadered image. X2 USA. D selects type 3 ID $35 and DBR=$06. Decimal clear. M8 X8. Recoil preparation at $08:EFCC falls through to the movement callback on the same dispatch. Subsequent visits use the phase-two word at $08:EFC8. A nonzero flight flag from an interrupted hop suppresses four pixels of extra downward probing. Floor takes priority over side contact. After landing, 65 further visits request five shards and renew the hit timer before the Volley action.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $35 at D | +$02 | 1 | Volley action offset ten on release. | `08:F081` |
| Type 3 ID $35 at D | +$03 | 1 | Ground wait phase four or reset to zero for Volley. | `08:F03B`, `08:F083` |
| Type 3 ID $35 at D | +$11 | 1 | Attribute palette bits $0C while the recoil script owns the color. | `08:F01F`, `08:F025`, `08:F051`, `08:F057` |
| Type 3 ID $35 at D | +$1A | 2 | Signed X speed, cleared on side contact without floor. | `08:F049`, `08:F04B` |
| Type 3 ID $35 at D | +$1C | 2 | Signed upward rate, cleared on floor contact. | `08:F035`, `08:F037` |
| Type 3 ID $35 at D | +$2B | 1 | Terrain results. Bit two outranks bits zero and one. | `08:F02F`, `08:F043` |
| Type 3 ID $35 at D | +$34 | 1 | Ground wait counted from the visit after landing. | `08:F03F`, `08:F059` |
| Type 3 ID $35 at D | +$35 | 1 | Response timer refreshed before the weapon gate. | `08:F07D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:F028` | `8D D9 00` | encoded | `00:D98D` | `08:F027` | Integrate the current horizontal speed and downward acceleration. |
| `08:F02C` | `5E CD 08` | encoded | `08:CD5E` | `08:F02B` | Resolve terrain against the saved prior position. The incoming +$2F can outlive Hop mode. |
| `08:F04E` | `C9 F6` | `08` | `08:F6C9` | `08:F04D` | Advance the selected pose after the movement and contact checks. |
| `08:F060` | `91 F6 08` | encoded | `08:F691` | `08:F05F` | Request the first $8E shard. |
| `08:F066` | `91 F6 08` | encoded | `08:F691` | `08:F065` | Request a second $8E even when the first failed. |
| `08:F06C` | `91 F6 08` | encoded | `08:F691` | `08:F06B` | Request the first $8F. |
| `08:F072` | `91 F6 08` | encoded | `08:F691` | `08:F071` | Request the second $8F. |
| `08:F078` | `91 F6 08` | encoded | `08:F691` | `08:F077` | Request the final $8F. |
| `08:F086` | `C9 F6` | `08` | `08:F6C9` | `08:F085` | Advance the current script even on release. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:F01F

Move on the activation visit and on every airborne recoil visit.

```asm
; Source    M   X   Instruction       Interpretation
08:F01F   8   8   LDA $11           ; Read the current attribute before selecting the recoil palette bits.
08:F021   8   8   AND #$F1
08:F023   8   8   ORA #$0C          ; Merge $0C into the cleared field.
08:F025   8   8   STA $11
08:F027   8   8   JSL $00D98D       ; Integrate the current horizontal speed and downward acceleration.
08:F02B   8   8   JSL $08CD5E       ; Resolve terrain against the saved prior position. The incoming +$2F can outlive Hop mode.
08:F02F   8   8   LDA $2B
08:F031   8   8   AND #$04          ; Select the floor bit.
08:F033   8   8   BEQ $08:F043      ; Without floor, consider the two horizontal bits.
08:F035   8   8   STZ $1C           ; Clear both bytes of upward velocity, retaining horizontal speed.
08:F037   8   8   STZ $1D
08:F039   8   8   LDA #$04
08:F03B   8   8   STA $03           ; Wait at phase four from the next dispatch.
08:F03D   8   8   LDA #$41
08:F03F   8   8   STA $34           ; Load 65 on the landing visit without decrementing it.
08:F041   8   8   BRA $08:F04D      ; Advance the pose without testing the side bits.
```

### 08:F043

Block horizontal recoil only on a side-only contact.

```asm
; Source    M   X   Instruction       Interpretation
08:F043   8   8   LDA $2B
08:F045   8   8   AND #$03          ; Mask both side bits.
08:F047   8   8   BEQ $08:F04D      ; With no side contact retain both velocities.
08:F049   8   8   STZ $1A           ; Zero horizontal velocity in two byte stores.
08:F04B   8   8   STZ $1B
08:F04D   8   8   JSR $F6C9         ; Advance the selected pose after the movement and contact checks.
08:F050   8   8   RTS               ; Return to the body response selector.
```

### 08:F051

Wait on the ground, request five children, then choose Volley.

```asm
; Source    M   X   Instruction       Interpretation
08:F051   8   8   LDA $11
08:F053   8   8   AND #$F1          ; Preserve attribute bits outside $0E.
08:F055   8   8   ORA #$0C          ; Select the recoil palette again.
08:F057   8   8   STA $11
08:F059   8   8   DEC $34           ; Consume one grounded visit.
08:F05B   8   8   BNE $08:F085      ; Skip all release work until zero.
08:F05D   8   8   LDY #$0E
08:F05F   8   8   JSL $08F691       ; Request the first $8E shard.
08:F063   8   8   LDY #$0E
08:F065   8   8   JSL $08F691       ; Request a second $8E even when the first failed.
08:F069   8   8   LDY #$0F
08:F06B   8   8   JSL $08F691       ; Request the first $8F.
08:F06F   8   8   LDY #$0F
08:F071   8   8   JSL $08F691       ; Request the second $8F.
08:F075   8   8   LDY #$0F
08:F077   8   8   JSL $08F691       ; Request the final $8F.
08:F07B   8   8   LDA #$3C
08:F07D   8   8   STA $35           ; Refresh hit cooldown to 60 before the common decrement.
08:F07F   8   8   LDA #$0A
08:F081   8   8   STA $02           ; Enter Volley on the next body dispatch.
08:F083   8   8   STZ $03           ; Start its phase at zero.
08:F085   8   8   JSR $F6C9         ; Advance the current script even on release.
08:F088   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-boss-damage.md`
- `XSharp/Engine/Entities/Enemies/Bosses/Boss.cs`
- `XSharp/Engine/Entities/Sprite.cs`
- `tools/parity/test_x2_boss_victory.py`
- `docs/parity/native-code/x2/x2-overdrive-ostrich.md`
- `docs/parity/native-code/x2/x2-shared-08e9e9.md`
- `docs/parity/native-code/x2/x2-actor-tiranos.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-07.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/bosses/review/X2-OverdriveOstrich.md`
- `XSharp.Bosses.X2/OverdriveOstrich.cs`
- `XSharp.Bosses.X2/Controllers/OverdriveOstrichControl.cs`
- `XSharp.Tests/X2OverdriveOstrichControlTests.cs`
- `docs/parity/native-code/x2/x2-pool-f653-24.md`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `docs/parity/native-code/x2/x2-pool-fa37-24.md`
- `XSharp.Bosses.X2/OverdriveTerrain.cs`
- `tools/parity/test_x2_bank08_ostrich_hop.py`

## Open questions

- recoil_samples uses stage 7 foreground, camera (6056,812), $09CC=t and a right-facing Hop from (6184,908) with 24 HP. Align a launched Crystal Hunter on t44 before movement. At body return the integer position with fractions is (6187+48/256,903+64/256), flight +$2F=1, hop phase +$36=2 and hit timer 59. On t45 recoil moves with velocity (-256,-64 upward) in 8.8. Its standing box retains the flight gate through t61. Terrain at $08:CDEF chooses zero lookahead. Landing on t62 clears +$2F via $08:D265 and leaves (6169+48/256,941), phase four, 65 ticks and +$36=2.
- Repeat with clear_flight=True. The only intervention before recoil is clearing +$2F just before t45. At t61 both trajectories have (6170+48/256,941+128/256), but only the control has +$2B=4 and phase four. It requests shards on t126 instead of t127. On either expiry the action is ten, phase zero, and the refreshed hit timer has already fallen to 59 after $08:F477.
- Stage-seven terrain controls at Y=940 start with velocity -256, zero upward rate and +$2F=1. From X=6200 or 6276 the final contact bits are five or six. Horizontal velocity survives both. From X=6340 the side-only flags equal two. Horizontal velocity is zeroed and vertical remains -64. Those isolated samples exercise flag precedence without asserting an approach route into each wall.
- OverdriveOstrichControl.Recoil orders floor before side and uses 65 visits. Its HopInFlight property requires Hop mode, so the host can pass false to OverdriveTerrain.Resolve immediately on entering Recoil. Compare +$2B on t61 before comparing shard timing. The existing RecoilWaitsForLandingAndSixtyFiveUpdatesThenRequestsShards test uses a simplified floor. Its Emission.IceShards assertion does not exercise the small-slot walker or subsequent random draws.
