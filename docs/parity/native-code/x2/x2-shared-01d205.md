# X2 — Two recovery items, launch, post-motion clamp and animation on a miss

Entry `$01:D205` at file offset `$00D205` in the unheadered image. X2 family zero uses ID one for weapon energy and ID two for health. This pairs their previously open motion and miss paths, including the health return at $01:D4E3 (file $00D4E3). The wrappers $01:D15E and $01:D42A call their major routines and update the contact descriptor afterward. See x2-shared-01d3ed for attachment, support, contact and release. The ordinary $00:CFF1 pass saves the previous position and clears the submission mark. Here D selects a 48-byte item slot, DBR=$06 and A/X use 8/8 at action entry and return. Positive signed 8.8 vertical velocity points upward.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Item D | +$02 | 1 | Even action offset. A launch ends by selecting two at the apex or on an old ceiling bit. | `01:D1AC`, `01:D1EB`, `01:D48A`, `01:D4C9` |
| Item D | +$03 | 1 | First rising visit increments this byte. The health landing entry later resets it to allow a separate supported script. | `01:D1B9`, `01:D1BD`, `01:D497`, `01:D49B` |
| Item D | +$0B | 1 | High bit selects a placement with no launch impulse. | `01:D1C8`, `01:D1CA`, `01:D4A6`, `01:D4A8` |
| Item D | +$1A | 2 | Horizontal velocity cleared on launch. | `01:D1C1`, `01:D49F` |
| Item D | +$1C | 2 | Signed upward velocity. Reset on the apex visit and capped after downward integration. | `01:D1C6`, `01:D1ED`, `01:D230`, `01:D4A4`, `01:D4CB`, `01:D50C` |
| Item D | +$1E | 2 | Acceleration word 55. | `01:D1D2`, `01:D1D4`, `01:D4B0`, `01:D4B2` |
| Item D | +$26 | 1 | Remaining supported visits. Falling motion reads the byte for submission without consuming it. | `01:D234`, `01:D236`, `01:D510`, `01:D512` |
| Item D | +$2B | 1 | Previous contact flags. Ceiling bit three suppresses another rising step. | `01:D1D7`, `01:D1D9`, `01:D4B5`, `01:D4B7` |
| Low WRAM | $09CC | 1 | Low logic tick bit used for the falling flicker gate. | `01:D23A`, `01:D23D`, `01:D516`, `01:D519` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:D1B1` | `B9 D1` | `01` | `01:D1B9` | `01:D1AE` | Launch or rise. |
| `01:D1B3` | `0A D2` | `01` | `01:D20A` | `01:D1AE` | Fall or begin settling. |
| `01:D1B5` | `5C D2` | `01` | `01:D25C` | `01:D1AE` | Supported phase. |
| `01:D1B7` | `A5 D2` | `01` | `01:D2A5` | `01:D1AE` | Collection. |
| `01:D48F` | `97 D4` | `01` | `01:D497` | `01:D48C` | Launch or rise. |
| `01:D491` | `E4 D4` | `01` | `01:D4E4` | `01:D48C` | Fall or begin settling. |
| `01:D493` | `34 D5` | `01` | `01:D534` | `01:D48C` | Supported phase. |
| `01:D495` | `8D D5` | `01` | `01:D58D` | `01:D48C` | Collection. |
| `01:D1DE` | `19 D9 00` | encoded | `00:D919` | `01:D1DD` | Subtract acceleration and apply the new velocities. |
| `01:D1E2` | `59 D8 00` | encoded | `00:D859` | `01:D1E1` | Submit the current pose before testing the updated velocity sign. |
| `01:D206` | `73 C6 08` | encoded | `08:C673` | `01:D205` | Call the animation advance service after a failed player check. |
| `01:D221` | `19 D9 00` | encoded | `00:D919` | `01:D220` | Run signed integration even if the caller has just consumed the previous floor bit and selected phase four. |
| `01:D241` | `59 D8 00` | encoded | `00:D859` | `01:D240` | Submit the current pose. |
| `01:D258` | `73 C6 08` | encoded | `08:C673` | `01:D257` | Advance the weapon pickup script even when the flicker gate suppressed submission. |
| `01:D2A1` | `73 C6 08` | encoded | `08:C673` | `01:D2A0` | Advance the supported animation on a failed player check. Timer expiry and support loss exit before reaching this service. |
| `01:D4BC` | `19 D9 00` | encoded | `00:D919` | `01:D4BB` | Subtract acceleration and apply the new velocities. |
| `01:D4C0` | `59 D8 00` | encoded | `00:D859` | `01:D4BF` | Submit the current pose before testing the updated velocity sign. |
| `01:D4FD` | `19 D9 00` | encoded | `00:D919` | `01:D4FC` | Run signed integration even if the caller has just consumed the previous floor bit and selected phase four. |
| `01:D51D` | `59 D8 00` | encoded | `00:D859` | `01:D51C` | Submit the current pose. |
| `01:D589` | `73 C6 08` | encoded | `08:C673` | `01:D588` | Advance the supported animation on a failed player check. Timer expiry and support loss exit before reaching this service. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:D1AC

Ammo live action directory.

```asm
; Source    M   X   Instruction       Interpretation
01:D1AC   8   8   LDX $02
01:D1AE   8   8   JMP ($D1B1,X)     ; The byte at +$02 indexes four program-bank words with no additional scaling.
```

### 01:D1B9

Ammo launch setup is a separate visit.

```asm
; Source    M   X   Instruction       Interpretation
01:D1B9   8   8   LDX $03           ; Read the local substep with X8.
01:D1BB   8   8   BNE $01:D1D7      ; Nonzero enters the rising update. A fresh item increments the substep once.
01:D1BD   8   8   INC $03
01:D1BF   8   8   REP #$20          ; Clear horizontal speed and seed upward $02F5 (757/256 pixels per visit).
01:D1C1  16   8   STZ $1A
01:D1C3  16   8   LDA #$02F5
01:D1C6  16   8   STA $1C
01:D1C8  16   8   LDY $0B
01:D1CA  16   8   BPL $01:D1CE      ; N from the subtype distinguishes placements. A set high bit clears upward velocity.
01:D1CC  16   8   STZ $1C
01:D1CE  16   8   SEP #$20
01:D1D0   8   8   LDA #$37          ; The acceleration word is $0037. The setup visit ends before motion and submission.
01:D1D2   8   8   STA $1E
01:D1D4   8   8   STZ $1F
01:D1D6   8   8   RTS
```

### 01:D1D7

Ammo preexisting ceiling contact and apex transition.

```asm
; Source    M   X   Instruction       Interpretation
01:D1D7   8   8   LDA $2B           ; Read the previous contact bits before moving.
01:D1D9   8   8   BIT #$08
01:D1DB   8   8   BNE $01:D1E9      ; Bit three skips both integration and submission on this visit.
01:D1DD   8   8   JSL $00D919       ; Subtract acceleration and apply the new velocities.
01:D1E1   8   8   JSL $00D859       ; Submit the current pose before testing the updated velocity sign.
01:D1E5   8   8   LDA $1D
01:D1E7   8   8   BPL $01:D1F2      ; A nonnegative high byte continues to the existing terrain and player checks.
01:D1E9   8   8   LDA #$02          ; Select the fall action, clear both velocity bytes and return before contact or animation.
01:D1EB   8   8   STA $02
01:D1ED   8   8   STZ $1C
01:D1EF   8   8   STZ $1D
01:D1F1   8   8   RTS
```

### 01:D205

Ammo rising miss.

```asm
; Source    M   X   Instruction       Interpretation
01:D205   8   8   JSL $08C673       ; Call the animation advance service after a failed player check.
01:D209   8   8   RTS
```

### 01:D220

Ammo falling displacement and flicker before contact.

```asm
; Source    M   X   Instruction       Interpretation
01:D220   8   8   JSL $00D919       ; Run signed integration even if the caller has just consumed the previous floor bit and selected phase four.
01:D224   8   8   REP #$20
01:D226  16   8   LDA $1C
01:D228  16   8   CMP #$FB00        ; Compare the new upward word against $FB00 (−1280).
01:D22B  16   8   BPL $01:D232      ; BPL tests the sign of the difference. In the ordinary fall range, retain speeds of at most five downward pixels per visit.
01:D22D  16   8   LDA #$FB00
01:D230  16   8   STA $1C           ; Clamp only after the displacement. The following visit uses this speed.
01:D232  16   8   SEP #$20
01:D234   8   8   LDA $26
01:D236   8   8   CMP #$3C          ; Read the remaining lifetime before the supported decrement path.
01:D238   8   8   BCS $01:D240      ; At least 60 always requests submission.
01:D23A   8   8   LDA $09CC
01:D23D   8   8   LSR A
01:D23E   8   8   BCC $01:D244      ; With fewer than 60, skip submission on even logic ticks. Continue to collision either way.
01:D240   8   8   JSL $00D859       ; Submit the current pose.
```

### 01:D257

Ammo falling miss.

```asm
; Source    M   X   Instruction       Interpretation
01:D257   8   8   JSL $08C673       ; Advance the weapon pickup script even when the flicker gate suppressed submission.
01:D25B   8   8   RTS
```

### 01:D2A0

Ammo supported miss.

```asm
; Source    M   X   Instruction       Interpretation
01:D2A0   8   8   JSL $08C673       ; Advance the supported animation on a failed player check. Timer expiry and support loss exit before reaching this service.
01:D2A4   8   8   RTS
```

### 01:D48A

Health live action directory.

```asm
; Source    M   X   Instruction       Interpretation
01:D48A   8   8   LDX $02
01:D48C   8   8   JMP ($D48F,X)     ; The byte at +$02 indexes four program-bank words with no additional scaling.
```

### 01:D497

Health launch setup is a separate visit.

```asm
; Source    M   X   Instruction       Interpretation
01:D497   8   8   LDX $03           ; Read the local substep with X8.
01:D499   8   8   BNE $01:D4B5      ; Nonzero enters the rising update. A fresh item increments the substep once.
01:D49B   8   8   INC $03
01:D49D   8   8   REP #$20          ; Clear horizontal speed and seed upward $02F5 (757/256 pixels per visit).
01:D49F  16   8   STZ $1A
01:D4A1  16   8   LDA #$02F5
01:D4A4  16   8   STA $1C
01:D4A6  16   8   LDY $0B
01:D4A8  16   8   BPL $01:D4AC      ; N from the subtype distinguishes placements. A set high bit clears upward velocity.
01:D4AA  16   8   STZ $1C
01:D4AC  16   8   SEP #$20
01:D4AE   8   8   LDA #$37          ; The acceleration word is $0037. The setup visit ends before motion and submission.
01:D4B0   8   8   STA $1E
01:D4B2   8   8   STZ $1F
01:D4B4   8   8   RTS
```

### 01:D4B5

Health preexisting ceiling contact and apex transition.

```asm
; Source    M   X   Instruction       Interpretation
01:D4B5   8   8   LDA $2B           ; Read the previous contact bits before moving.
01:D4B7   8   8   BIT #$08
01:D4B9   8   8   BNE $01:D4C7      ; Bit three skips both integration and submission on this visit.
01:D4BB   8   8   JSL $00D919       ; Subtract acceleration and apply the new velocities.
01:D4BF   8   8   JSL $00D859       ; Submit the current pose before testing the updated velocity sign.
01:D4C3   8   8   LDA $1D
01:D4C5   8   8   BPL $01:D4D0      ; A nonnegative high byte continues to the existing terrain and player checks.
01:D4C7   8   8   LDA #$02          ; Select the fall action, clear both velocity bytes and return before contact or animation.
01:D4C9   8   8   STA $02
01:D4CB   8   8   STZ $1C
01:D4CD   8   8   STZ $1D
01:D4CF   8   8   RTS
```

### 01:D4E3

Health rising miss.

```asm
; Source    M   X   Instruction       Interpretation
01:D4E3   8   8   RTS               ; Return immediately. The health flight pose remains on its initial script tick.
```

### 01:D4FC

Health falling displacement and flicker before contact.

```asm
; Source    M   X   Instruction       Interpretation
01:D4FC   8   8   JSL $00D919       ; Run signed integration even if the caller has just consumed the previous floor bit and selected phase four.
01:D500   8   8   REP #$20
01:D502  16   8   LDA $1C
01:D504  16   8   CMP #$FB00        ; Compare the new upward word against $FB00 (−1280).
01:D507  16   8   BPL $01:D50E      ; BPL tests the sign of the difference. In the ordinary fall range, retain speeds of at most five downward pixels per visit.
01:D509  16   8   LDA #$FB00
01:D50C  16   8   STA $1C           ; Clamp only after the displacement. The following visit uses this speed.
01:D50E  16   8   SEP #$20
01:D510   8   8   LDA $26
01:D512   8   8   CMP #$3C          ; Read the remaining lifetime before the supported decrement path.
01:D514   8   8   BCS $01:D51C      ; At least 60 always requests submission.
01:D516   8   8   LDA $09CC
01:D519   8   8   LSR A
01:D51A   8   8   BCC $01:D520      ; With fewer than 60, skip submission on even logic ticks. Continue to collision either way.
01:D51C   8   8   JSL $00D859       ; Submit the current pose.
```

### 01:D533

Health falling miss.

```asm
; Source    M   X   Instruction       Interpretation
01:D533   8   8   RTS               ; Keep the same flight animation until the supported handler initializes its own selector.
```

### 01:D588

Health supported miss.

```asm
; Source    M   X   Instruction       Interpretation
01:D588   8   8   JSL $08C673       ; Advance the supported animation on a failed player check. Timer expiry and support loss exit before reaching this service.
01:D58C   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-shared-01d3ed.md`
- `docs/parity/native-code/x2/x2-actor-garakuta-robot.md`
- `docs/parity/native-code/x2/x2-sub-tanks.md`
- `docs/parity/native-placements/x2.md`
- `docs/parity/native-code/x1/x1-shared-82e3ff.md`
- `docs/parity/native-code/x3/x3-pool-f49b-01.md`
- `tools/parity/native_layouts.py`
- `tools/parity/native_placements.py`
- `XSharp/Engine/Entities/Items/Item.cs`
- `XSharp/Engine/NativeX1ItemDrops.cs`
- `XSharp/Engine/Entities/Items/X1DropImport.cs`
- `tools/parity/test_x2_bank01_pickups.py`

## Open questions

- The pickup_traces regression walks all 13 X2 placement streams, places each of the ten ammo and 54 health records in $1518 and uses the static foreground maps and material pointer. Parameters are $80 or $81 for ammo (7 and 3), $80 or $82 for health (41 and 13). With the camera centered on each item, no active player and zero initial slot fractions, all 64 select phase four within five to fourteen admitted visits. All retain a supported lifetime of 240 through two further visits. The comparison fixes the counts of each pair of settling visit and signed subpixel displacement. It leaves stage loading, dynamic replacements and actual camera admission unmeasured.
- On the synthetic flat floor at Y=128, initialize a large drop at (128,112). Dynamic subtype zero takes the apex branch at visit 16, first sets floor on 32 and selects supported phase four on 33. At that point Y is 121+8/256 and the timer is 240. Subtype $80 skips the launch impulse. It still integrates 55 subpixels on visit three and enters support on visit 14. Separate controls cover the ceiling bypass, speed cap, low-timer flicker, contact, expiry and the persistent timer on placed items.
- The same synthetic setup compares 17 state bytes per visit for 35 updates with X1 $80:D344 and X3 $00:DAF0 for both IDs and parameters 0 and $80. Phase, substep, position, velocity, submission status, countdown, blink and contact agree across all three titles. The comparison excludes script addresses, damage handling and other terrain classes.
- Item.AdvanceX1Recovery contains a similar rise, apex and landing model. Its selection depends on UseX1RecoveryMotion. The separate placed-health branch is specific to X3. The generic Item.OnThink increments DurationFrameCounter for side and overhead blocks as well as a landing. Compare the X2 spawn path, first supported visit and subsequent loss of support against the supplied per-visit traces before reusing a controller. These are source differences, with engine-side trajectories left for measurement.
