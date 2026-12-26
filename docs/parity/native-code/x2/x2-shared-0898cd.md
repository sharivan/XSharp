# X2 — Fall into Land, ladder sampling and first-shot priority

Entry `$08:98CD` at file offset `$0418CD` in the unheadered image. X2 USA. D=$09D8, DBR=$06, M8 X8 and binary arithmetic. Action 8 step 2 resumes here. Process a pending or fresh fire request with base 4 before testing combined floor bit 2. A floor hit immediately dispatches action 10, sets a four-visit countdown and processes fire again with base 7. The final decrement exits before Jump or Left/Right. With no floor, the existing fall movement path can request a ladder at the resulting position.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player at D | +$02 | 2 | Player action and step. The state helper updates both at once. | `08:98E2`, `08:98E5`, `08:9971`, `08:9979`, `08:997B`, `08:9984`, `08:99B0`, `08:99C2`, `08:99C5` |
| Player at D | +$2F | 1 | Airborne latch cleared on landing. | `08:BA37` |
| Player at D | +$37 | 1 | Held input. Up is bit 3 and the two horizontal directions are bits 0 and 1. | `08:9962`, `08:9964`, `08:99BC`, `08:99BE` |
| Player at D | +$3B | 1 | Fresh edges. Fire is bit 6. The preceding Jump check at $08:99B3 uses bit 7. | `08:98D1`, `08:98D3`, `08:999F`, `08:99A1` |
| Player at D | +$4E | 1 | Landing countdown or deferred ladder action selector, depending on state. | `08:996F`, `08:998B`, `08:99AA`, `08:99AC` |
| Player at D | +$4F | 1 | Auxiliary action byte cleared on ordinary expiry. | `08:99AE` |
| Player at D | +$55 | 1 | Movement latch cleared at Land entry and by the walk transition. | `08:BA33`, `08:99C2` |
| Player at D | +$59 | 1 | Buffered request independently of the current edge. | `08:98CD`, `08:98D9`, `08:999B`, `08:99A7` |
| Player at D | +$5C | 2 | Horizontal control speed restored to $0178 on landing initialization. | `08:9986` |
| Player at D | +$5E | 1 | Combined floor and secondary contacts from +$2B OR +$2C. | `08:98DC`, `08:98DE` |
| Player at D | +$6C | 1 | Movement latch reset at Land entry. | `08:BA35` |
| Player at D | +$6F | 1 | Pose variant added to the landing base. | `08:9996`, `08:9998` |
| Player at D | +$86 | 1 | Ladder probe displacement used by the following mount action. | `08:9968`, `08:996B`, `08:9971` |
| Low WRAM | $1F1E | 1 | Regular weapon request lock, preventing another reservation on the recorded path. | `08:98D9`, `08:99A7`, `08:99C5` |
| Weapon at X | +$3C | 1 | Gun pose byte displacement accepted before the action can change. | `08:98D9`, `08:99A7` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:997E` | `82 99` | `08` | `08:9982` | `08:997B` | First visit initializes Land. |
| `08:9980` | `9B 99` | `08` | `08:999B` | `08:997B` | Subsequent visits reuse the countdown. |
| `08:98DA` | `E7 B6` | `08` | `08:B6E7` | `08:98D9` | Attempt a reservation. The helper clears +$59 even when unavailable. |
| `08:98E3` | `31 BA` | `08` | `08:BA31` | `08:98E2` | Request action 10 with step zero. |
| `08:98E6` | `79 99` | `08` | `08:9979` | `08:98E5` | Immediately dispatch Land in this same update. |
| `08:BA3C` | `64 C6` | `08` | `08:C664` | `08:BA3B` | Store +$02 and clear +$03, returning to the instruction after the original JSR. |
| `08:9969` | `18 C4` | `08` | `08:C418` | `08:9968` | Probe material $12 at center, then +8, then −8 horizontally. The helper stores its last offset in +$86 and returns the comparison Z flag. |
| `08:9972` | `C0 BA` | `08` | `08:BAC0` | `08:9971` | Clear slope drift and request action $24, step zero. Alignment waits for its own visit. |
| `08:9977` | `30 B9` | `08` | `08:B930` | `08:9976` | Service the pose timer and advance through the shared animation path. |
| `08:9987` | `69 C6` | `08` | `08:C669` | `08:9986` | Set normal horizontal speed parameter +$5C to 376 in a temporary word operation. |
| `08:9990` | `49 85 00` | encoded | `00:8549` | `08:998F` | Enqueue the landing cue once. |
| `08:9999` | `5A C6` | `08` | `08:C65A` | `08:9998` | Select the landing animation before the second fire opportunity. |
| `08:99A8` | `E7 B6` | `08` | `08:B6E7` | `08:99A7` | Attempt fire. An earlier successful fall call already set the request lock. |
| `08:99B1` | `B4 B9` | `08` | `08:B9B4` | `08:99B0` | Request idle before Jump or direction. Stored horizontal and vertical velocity are retained. |
| `08:99C3` | `BF B9` | `08` | `08:B9BF` | `08:99C2` | Clear the movement latch, select Walk and reset step. |
| `08:99C6` | `B1 97` | `08` | `08:97B1` | `08:99C5` | Dispatch Walk immediately. Its own regular fire opportunity can occur in this same player visit. |
| `08:99CB` | `30 B9` | `08` | `08:B930` | `08:99CA` | Service the timer and animation through the shared path. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:98CD

Fall step 2, reserve fire before reading the previous contacts

```asm
; Source    M   X   Instruction       Interpretation
08:98CD   8   8   LDA $59           ; Pending request bypasses the edge test.
08:98CF   8   8   BNE $08:98D7
08:98D1   8   8   LDA $3B           ; Read fresh input edges.
08:98D3   8   8   BIT #$40          ; Test the fire edge in bit 6.
08:98D5   8   8   BEQ $08:98DC
08:98D7   8   8   LDA #$04          ; Fall base 4 is combined with the animation flag by the regular fire path.
08:98D9   8   8   JSR $B6E7         ; Attempt a reservation. The helper clears +$59 even when unavailable.
08:98DC   8   8   LDA $5E           ; Combined contact byte from the player prelude.
08:98DE   8   8   BIT #$04          ; Isolate floor bit 2.
08:98E0   8   8   BEQ $08:98E8      ; No floor reaches the previously reviewed Jump, wall and movement path.
08:98E2   8   8   JSR $BA31         ; Request action 10 with step zero.
08:98E5   8   8   JMP $9979         ; Immediately dispatch Land in this same update.
```

### 08:BA31

Request Land before continuing into its first dispatch

```asm
; Source    M   X   Instruction       Interpretation
08:BA31   8   8   SEP #$30          ; Normalize A and indexes to bytes.
08:BA33   8   8   STZ $55           ; Clear the first movement latch.
08:BA35   8   8   STZ $6C           ; Clear the second movement latch.
08:BA37   8   8   STZ $2F           ; Clear airborne byte.
08:BA39   8   8   LDA #$0A          ; Action 10.
08:BA3B   8   8   JMP $C664         ; Store +$02 and clear +$03, returning to the instruction after the original JSR.
```

### 08:9962

Airborne tail, held Up after the velocity and extra X contributions

```asm
; Source    M   X   Instruction       Interpretation
08:9962   8   8   LDA $37           ; Read held controls at the new coordinates.
08:9964   8   8   BIT #$08          ; Up is bit 3.
08:9966   8   8   BEQ $08:9974      ; No request leaves Fall active.
08:9968   8   8   JSR $C418         ; Probe material $12 at center, then +8, then −8 horizontally. The helper stores its last offset in +$86 and returns the comparison Z flag.
08:996B   8   8   BNE $08:9974      ; Z clear advances the falling pose.
08:996D   8   8   LDA #$2A          ; Decimal 42 is the later ladder action selector.
08:996F   8   8   STA $4E           ; Save it for the transition animation.
08:9971   8   8   JMP $BAC0         ; Clear slope drift and request action $24, step zero. Alignment waits for its own visit.
```

### 08:9974

No ladder admission

```asm
; Source    M   X   Instruction       Interpretation
08:9974   8   8   LDA #$4D          ; Normal fall pose family base $4D.
08:9976   8   8   JMP $B930         ; Service the pose timer and advance through the shared animation path.
```

### 08:9979

Land step dispatcher

```asm
; Source    M   X   Instruction       Interpretation
08:9979   8   8   LDX $03           ; Byte displacement 0 or 2.
08:997B   8   8   JMP ($997E,X)     ; Indexed tail jump through program bank $08 near pointers.
```

### 08:9982

Step zero, setup once

```asm
; Source    M   X   Instruction       Interpretation
08:9982   8   8   LDA #$02          ; Select step 2.
08:9984   8   8   STA $03
08:9986   8   8   JSR $C669         ; Set normal horizontal speed parameter +$5C to 376 in a temporary word operation.
08:9989   8   8   LDA #$04          ; Start with four visits, including this one.
08:998B   8   8   STA $4E
08:998D   8   8   LDA #$09          ; Load command ID 9.
08:998F   8   8   JSL $008549       ; Enqueue the landing cue once.
08:9993   8   8   LDA #$07          ; Landing pose family base 7.
08:9995   8   8   CLC
08:9996   8   8   ADC $6F           ; Add the active pose variant.
08:9998   8   8   JSR $C65A         ; Select the landing animation before the second fire opportunity.
```

### 08:999B

Land control, including the setup visit

```asm
; Source    M   X   Instruction       Interpretation
08:999B   8   8   LDA $59           ; A pending request reaches the helper without a new edge.
08:999D   8   8   BNE $08:99A5
08:999F   8   8   LDA $3B           ; Otherwise inspect the edge byte again.
08:99A1   8   8   BIT #$40          ; Test fire before expiry.
08:99A3   8   8   BEQ $08:99AA
08:99A5   8   8   LDA #$07          ; Land base 7.
08:99A7   8   8   JSR $B6E7         ; Attempt fire. An earlier successful fall call already set the request lock.
08:99AA   8   8   DEC $4E           ; Decrement even during initialization.
08:99AC   8   8   BNE $08:99B3      ; Nonzero continues at the known Jump gate, then checks direction.
08:99AE   8   8   STZ $4F           ; Expiry clears +$4F.
08:99B0   8   8   JMP $B9B4         ; Request idle before Jump or direction. Stored horizontal and vertical velocity are retained.
```

### 08:99BC

Jump absent and timer nonzero

```asm
; Source    M   X   Instruction       Interpretation
08:99BC   8   8   LDA $37           ; Read the current held directions.
08:99BE   8   8   BIT #$03          ; Test either horizontal bit.
08:99C0   8   8   BEQ $08:99C8      ; With no direction retain Land.
08:99C2   8   8   JSR $B9BF         ; Clear the movement latch, select Walk and reset step.
08:99C5   8   8   JMP $97B1         ; Dispatch Walk immediately. Its own regular fire opportunity can occur in this same player visit.
```

### 08:99C8

Neutral landing continuation

```asm
; Source    M   X   Instruction       Interpretation
08:99C8   8   8   LDA #$50          ; Normal landing pose family base $50.
08:99CA   8   8   JMP $B930         ; Service the timer and animation through the shared path.
```

## Sources

- `docs/parity/native-code/x2/x2-player-states.md`
- `docs/parity/native-code/x2/x2-wall-contact.md`
- `docs/parity/native-code/x2/x2-air-dash.md`
- `docs/parity/native-code/x2/x2-service-08b9c8.md`
- `docs/parity/native-code/x2/x2-service-08b957.md`
- `docs/parity/native-code/x2/x2-pool-f90d-06.md`
- `docs/parity/native-code/x2/x2-service-08beb3.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-service-008549.md`
- `XSharp.Tests/Fixtures/X2/gap-first-ladder-mount.json`
- `XSharp.Tests/LadderGapPhysicsTests.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp/Engine/Entities/PlayerGunOrigin.cs`
- `XSharp.Gameplay.X2/PlayerWeaponController.cs`
- `XSharp.Gameplay.X2/NativeBuster.cs`
- `tools/parity/test_x2_crab_rematch.py`
- `tools/parity/native_floor_gun.py`
- `tools/parity/test_native_floor_gun.py`
- `tools/parity/test_x2_bank08_landing.py`

## Open questions

- For the stage 12 check start at checkpoint zero, t0 at the first gameplay visit. Hold B for t44..59 and use neutral input otherwise. A late floor correction changes Y from 945+163/256 to 943+163/256 on t79. Action 8 remains active with vertical velocity −1280, positive upward. The merged contact enters Land at t80. The countdown after visits 80..83 is 3, 2, 1, 0. With no direction the stationary transition to idle retains the stored velocity until idle initializes on t84.
- Fork before each t79..84 with one Y edge, alone or combined with Left, Right or Left+B. All 24 cases produce one regular buster. At t80 with Left, Fall, Land and Walk each call $08:B6E7. Only the first reaches the regular reservation. $1F1E blocks the others. The first slot stores pose displacement 12 at +$3C and reads the new left-facing position during the subsequent weapon pass. On t83 fire is still accepted before the timer expires. Jump and lateral input are then ignored.
- The recorded .NET 9 comparison in native-floor-gun matches every sampled player position, signed velocity and landing count. Seven firing branches differ. On t80 all four inputs use pose 14 and Y=938 in the engine. The ROM uses pose 12 and Y=937. With Y+Left+B at t80..82 or t84 the CPU keeps the original right facing for the shot and the controller has already selected left. At t80..82 this changes X from 153 to 103, at t84 from 144 to 112. The timing and facing differences overlap in one case.
- The comparison observes PlayerWeaponController.Create and X2BusterControl.GunOrigin with the X2 profile, translated flat terrain, one free weapon slot and zero shot fractions. It returns from the request callback before spawning the projectile. The test covers launch selection, leaving subsequent projectile motion, display timing, other weapons and game profiles open.
- On the stage 2 gap map, reproduce the request and first eight follow-up actions from fixture frames 162..170. With Left held and air speed 885, movement from relative X=50195 to 49310 in 1/256 pixels precedes the ladder test. The next visit centers X at 51358 while keeping the fractional byte. At Y=355 the ladder occupies integer X=5536..5551, accepted post-motion centers 5528..5559. Compare 5527 and 5560 and omit Up as controls. The interval applies to the sampled foreground.
