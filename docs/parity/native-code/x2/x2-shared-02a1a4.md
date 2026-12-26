# X2 — Ride Chaser ascent, landing lag and direction-sensitive turn braking

Entry `$02:A1A4` at file offset `$0121A4` in the unheadered image. The three action continuations use D=$0CC8, DBR=$06, decimal clear and byte A and indexes on entry. The $02:A0EC action table routes byte offsets 6, 8 and $0A to $02:A18E, $02:A1C2 and $02:A208. A ceiling bit from the preceding terrain pass ends ascent before motion. In descent, the preceding floor bit changes action before motion. Both the fall-speed limit and the turn reversal stop apply after position integration. The $02:A258 turn tail advances the script before braking, including the visit that has already changed the action to ground.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Ride Chaser | $10 | 1 | Ascent gate bit one is cleared independently of the mounted bit. | `02:A1B4` |
| Ride Chaser | $19 | 1 | Bit three of the previous contact union suppresses upward integration. | `02:A1A4` |
| Ride Chaser | $1A | 2 | Signed horizontal speed after movement, cleared when braking has crossed the facing boundary. | `02:A62C`, `02:A636`, `02:A63A` |
| Ride Chaser | $1C | 2 | Signed upward speed in 1/256 pixel units. The sign is read separately during ascent. | `02:A1AE`, `02:A1F9`, `02:A1FD` |
| Ride Chaser | $1F | 1 | Horizontal acceleration, forced to eight and then to 32. | `02:A620`, `02:A640` |
| Ride Chaser | $32 | 2 | Word test aliases the facing bit in +$33 as V. | `02:A624` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `02:A1AB` | `19 D9 00` | encoded | `00:D919` | `02:A1AA` | Subtract the two acceleration bytes from the signed speeds and integrate. |
| `02:A1B9` | `2C A4` | `02` | `02:A42C` | `02:A1B8` | Select action eight with fresh substep zero before the common animation and turn check. |
| `02:A1F1` | `19 D9 00` | encoded | `00:D919` | `02:A1F0` | Integrate using current acceleration bytes, including the landing reset to $00 and $20. |
| `02:A259` | `73 C6 08` | encoded | `08:C673` | `02:A258` | Advance after the current marker test and any facing change. |
| `02:A25D` | `1E A6` | `02` | `02:A61E` | `02:A25C` | Tail to braking, which returns to the action dispatcher at $02:A0B1. |
| `02:A629` | `19 D9 00` | encoded | `00:D919` | `02:A628` | Facing $40 subtracts eight from horizontal speed and commits movement. |
| `02:A633` | `3A D9 00` | encoded | `00:D93A` | `02:A632` | Add eight horizontally, applying the same vertical subtraction and integration. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 02:A1A4

Rise callback after weapon arbitration at $02:A1A1.

```asm
; Source    M   X   Instruction       Interpretation
02:A1A4   8   8   LDA $19           ; Read the preceding contact union, before this visit resamples the map.
02:A1A6   8   8   BIT #$08
02:A1A8   8   8   BNE $02:A1B2      ; Prior ceiling contact skips acceleration and movement altogether.
02:A1AA   8   8   JSL $00D919       ; Subtract the two acceleration bytes from the signed speeds and integrate.
02:A1AE   8   8   LDA $1D           ; Use the sign of the updated upward word. Exactly zero stays in action six.
02:A1B0   8   8   BPL $02:A1BB
02:A1B2   8   8   LDA #$02
02:A1B4   8   8   TRB $10           ; Clear only the jump bit, independently of the mount bit.
02:A1B6   8   8   LDA #$08
02:A1B8   8   8   JSR $A42C         ; Select action eight with fresh substep zero before the common animation and turn check.
```

### 02:A1F0

Descent also arrives here after the floor branch has chosen action four.

```asm
; Source    M   X   Instruction       Interpretation
02:A1F0   8   8   JSL $00D919       ; Integrate using current acceleration bytes, including the landing reset to $00 and $20.
02:A1F4   8   8   REP #$20          ; Compare signed upward speed as a word.
02:A1F6  16   8   LDA #$FA80
02:A1F9  16   8   CMP $1C           ; Set N from $FA80 minus the already integrated speed.
02:A1FB  16   8   BMI $02:A1FF      ; Keep speeds greater than negative 1408 in the observed range.
02:A1FD  16   8   STA $1C           ; Store the terminal speed at equality or faster downward motion, leaving displacement intact.
02:A1FF  16   8   SEP #$20          ; Restore byte A for $02:A201 and the reverse input check.
```

### 02:A258

Turn script and braking tail.

```asm
; Source    M   X   Instruction       Interpretation
02:A258   8   8   JSL $08C673       ; Advance after the current marker test and any facing change.
02:A25C   8   8   JMP $A61E         ; Tail to braking, which returns to the action dispatcher at $02:A0B1.
```

### 02:A61E

Override horizontal acceleration, then test the high byte of a direct-page word.

```asm
; Source    M   X   Instruction       Interpretation
02:A61E   8   8   LDA #$08
02:A620   8   8   STA $1F           ; Force eight subpixels regardless of the previous horizontal acceleration.
02:A622   8   8   REP #$20
02:A624  16   8   BIT $32           ; Word BIT takes V from bit six of +$33, adjacent to +$32.
02:A626  16   8   BVC $02:A632      ; Facing clear uses the additive horizontal integrator.
02:A628  16   8   JSL $00D919       ; Facing $40 subtracts eight from horizontal speed and commits movement.
02:A62C  16   8   LDA $1A
02:A62E  16   8   BMI $02:A63A      ; A negative resulting speed will be cleared after the displacement.
02:A630  16   8   BRA $02:A63C      ; Keep a nonnegative speed on this facing.
```

### 02:A632

Facing zero uses the opposite acceleration.

```asm
; Source    M   X   Instruction       Interpretation
02:A632  16   8   JSL $00D93A       ; Add eight horizontally, applying the same vertical subtraction and integration.
02:A636  16   8   LDA $1A
02:A638  16   8   BMI $02:A63C      ; Keep a negative result. Nonnegative results fall into the speed reset.
```

### 02:A63A

Common exit after optional speed reset.

```asm
; Source    M   X   Instruction       Interpretation
02:A63A  16   8   STZ $1A           ; Zero the entire speed word without reversing this visit’s displacement.
02:A63C  16   8   SEP #$20          ; Narrow A on both routes.
02:A63E   8   8   LDA #$20
02:A640   8   8   STA $1F           ; Always install horizontal acceleration $20 for the next consumer.
02:A642   8   8   RTS               ; Return from the turn callback with byte widths.
```

## Sources

- `docs/parity/native-code/x2/x2-pool-f653-35.md`
- `docs/parity/native-code/x2/x2-pool-f90d-24.md`
- `docs/parity/native-code/x2/x2-pool-f90d-25.md`
- `docs/parity/native-code/x2/x2-shared-02a305.md`
- `docs/parity/native-code/x2/x2-shared-02a381.md`
- `docs/parity/native-code/x2/x2-shared-02a4ca.md`
- `docs/parity/native-code/x2/x2-shared-02a5e3.md`
- `docs/parity/native-code/x2/x2-shared-02a6b2.md`
- `docs/parity/native-code/x2/x2-shared-02a82b.md`
- `docs/parity/native-code/x2/x2-pool-f653-31.md`
- `docs/parity/native-code/x2/x2-actor-road-rider.md`
- `docs/enemies/native/review/X2-RoadRider.md`
- `XSharp.Enemies.X2/Enemies/Functional/RoadRiderMotion.cs`
- `XSharp/Engine/Entities/IPlayerVehicle.cs`
- `XSharp.Tests/PlayerVehiclePhysicsTests.cs`
- `tools/parity/test_x2_bank02_vehicle.py`

## Open questions

- Use the first stage 7 request and count $00:CE92 dispatches from zero. Press $8000 only on visit 22. The action becomes 6 with upward speed $056A. On visit 44, speed $FFEA selects 8. Visit 66 moves down 1430 subpixels before storing $FA80. Floor contact first appears at +$2B on 69 while +$19 remains zero. Visit 70 sees +$19=4, chooses action four, resets vertical speed, and still takes the $00:D919 step with accelerations $00 and $20. Terrain correction follows movement.
- If held $0800 accompanies the same jump edge, $02:A77F releases the rider before $02:A67A consumes the latched +$3A. Both the vehicle and rider receive a launch. The player stays at X=845 with upward $0553. Vehicle X=847, speed $056A and flags +$10=$02 contrast with the mounted control +$10=$42. The next dispatch suppresses new rider inputs on the unmounted branch.
- Holding left from visit 20 instead selects a turn at 22. Marker $40 on 46 reverses the projected player facing. Marker $C0 on 69 is consumed on 70, flipping +$33 from $40 to zero before the last braking step. That step moves 144 subpixels right and then stores zero. Visit 71 moves left by 32. The isolated test brackets zero and both signs of eight on both facing branches.
- The shared player vehicle interface leaves control sequencing to its implementation. RoadRiderMotion describes the enemy. A Ride Chaser implementation must preserve the old contact snapshot, latched jump on release, separate player and vehicle direction updates, and the residual displacement on a speed clamp. Other terrain grades, interactions with the global player update and visible turn timing still need live comparisons.
