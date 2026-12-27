# X1 — Fire Wave hold timer, synthetic Shot presses and an aliased decrement

X1 USA v1.0, $81:9FD7 at headerless file offset $009FD7. Player initialization seeds four. Each eligible Fire Wave visit subtracts one and emits a Shot edge at zero, then reloads two. Releasing Shot, changing selector, nonzero charged ownership or level one suspends this local clock. Admission is separate. A temporary weapon path at $84:9DE0 can decrement the same byte for actor column eight. That column and equipped offset eight are different domains. The first stage 03 demonstration provides a second test at the actual input site. In a 202-visit segment the raw playback reader and the post-player edge word differ exactly 93 times. All differences set $4000. The repeat timer continues through damage and a recovery hold. The hold pauses the separate charge timer, changing the last injected edge.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D = $0BA8 | +$33 | 1 | Equipped offset. $08 is distinct from the uncharged actor ID $0A. | `81:9FD7`, `81:9448` |
| D = $0BA8 | +$37 | 1 | Held high byte before the caller's later changes. | `81:9FDF`, `81:815A`, `81:815E` |
| D = $0BA8 | +$3B | 1 | Press high byte. Set bit six on expiry. | `81:9FF7`, `81:832B` |
| D = $0BA8 | +$78 | 1 | Repeat countdown shared with the absolute byte at $0C20. | `81:81B9`, `81:9FED`, `81:9FF3`, `84:9DE0` |
| D = $0BA8 | +$7D | 1 | Charged ownership. | `81:9FE3`, `81:944E` |
| D = $0BA8 | +$5B | 1 | Charge level sampled before the running player controller. The player pass reads this before charge progression. On the final synthetic edge, level two enters and level one leaves. | `81:9FE7` |
| D = $0BA8 | +$35 | 1 | Active count. | `81:943D`, `81:9476` |
| D = $0BA8 | +$67 | 1 | Local active limit. | `81:943F` |
| D = $0BA8 | +$3D | 1 | Local activation gate. | `81:9472` |
| Low WRAM | $1F0D | 1 | One-based marker for this update. $09 maps to temporary column eight, $0B to ordinary Fire Wave. | `81:9443`, `81:945E`, `84:9DD3` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:819A` | `9E 81` | `81` | `81:819E` | `81:8162` | Offset $00. Initialization. |
| `81:819C` | `58 82` | `81` | `81:8258` | `81:8162` | Offset $02. Running path. |
| `81:814F` | `23 9B` | `81` | `81:9B23` | `81:814E` | Preceding helper. |
| `81:8152` | `D7 9F` | `81` | `81:9FD7` | `81:8151` | Repeat. |
| `81:8337` | `2B 94` | `81` | `81:942B` | `81:8336` | Grounded attempt. |
| `81:9453` | `3E 83 82` | encoded | `82:833E` | `81:9452` | Find a weapon slot. |
| `81:9459` | `A5 94` | `81` | `81:94A5` | `81:9458` | Map request. |
| `81:9462` | `FA 9F` | `81` | `81:9FFA` | `81:9461` | Command. |
| `84:9DCE` | `3E 83 82` | encoded | `82:833E` | `84:9DCD` | Temporary slot search. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:812E

Player entry.

```asm
; Source    M   X   Instruction       Interpretation
81:812E   8   8   PHP
81:812F   8   8   PHD
81:8130   8   8   SEP #$30          ; Normalize widths.
81:8132   8   8   PEA $0BA8
81:8135   8   8   PLD               ; Install D = $0BA8. DBR $86 maps the same low RAM for absolute access.
```

### 81:9B6E

Immediately preceding helper return.

```asm
; Source    M   X   Instruction       Interpretation
81:9B6E   8  16   SEP #$30          ; Restore byte indexes and accumulator.
81:9B70   8   8   RTS
```

### 81:814E

The repeat helper sees the mapped input before the following two changes to held bits.

```asm
; Source    M   X   Instruction       Interpretation
81:814E   8   8   JSR $9B23
81:8151   8   8   JSR $9FD7         ; No register arguments. The caller replaces A immediately afterward.
81:8154   8   8   LDA $02
81:8156   8   8   CMP #$40
81:8158   8   8   BNE $81:815C
81:815A   8   8   STZ $37           ; Action $40 can clear the held high byte after the repeat decision.
81:815C   8   8   LDA $8C
81:815E   8   8   TSB $37           ; Merge additional held bits without changing the press latch.
81:8160   8   8   LDX $01
81:8162   8   8   JSR ($819A,X)     ; Select initialization or the running player controller.
```

### 81:819E

Initialization through offset zero. The call at $8151 precedes this setup on a first dispatch.

```asm
; Source    M   X   Instruction       Interpretation
81:819E   8   8   LDA #$FF
81:81A0   8   8   STA $10
81:81A2   8   8   STZ $18
81:81A4   8   8   STZ $73
81:81A6   8   8   LDA #$40
81:81A8   8   8   STA $69
81:81AA   8   8   LDA $1F7F
81:81AD   8   8   BEQ $81:81B1
81:81AF   8   8   STZ $69
81:81B1   8   8   LDA #$FF
81:81B3   8   8   STA $10
81:81B5   8   8   STZ $64
81:81B7   8   8   LDA #$04          ; Initial delay four.
81:81B9   8   8   STA $78           ; Write player +$78, absolute $0C20.
81:81BB   8   8   STZ $04
81:81BD   8   8   STZ $07
81:81BF   8   8   LDA #$22
81:81C1   8   8   STA $6F
81:81C3   8   8   LDA #$02
81:81C5   8   8   STA $01           ; Select the running controller at offset two.
81:81C7   8   8   LDA #$22
81:81C9   8   8   STA $02
```

### 81:9FD7

Repeat test under D = $0BA8 and M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
81:9FD7   8   8   LDA $33
81:9FD9   8   8   CMP #$08          ; Equipped byte offset $08 is menu position four, Fire Wave.
81:9FDB   8   8   BNE $81:9FF9
81:9FDD   8   8   LDA #$40
81:9FDF   8   8   BIT $37           ; Memory BIT tests the $40 Shot mask through Z. N/V reflect the held high byte.
81:9FE1   8   8   BEQ $81:9FF9
81:9FE3   8   8   LDA $7D           ; Any charged owner suspends the timer.
81:9FE5   8   8   BNE $81:9FF9
81:9FE7   8   8   LDA $5B
81:9FE9   8   8   CMP #$01          ; Only level one blocks it. Other nonzero levels can count.
81:9FEB   8   8   BEQ $81:9FF9
81:9FED   8   8   DEC $78           ; Predecrement modulo 256. Zero at entry becomes $FF.
81:9FEF   8   8   BNE $81:9FF9      ; A nonzero result leaves the press word untouched.
81:9FF1   8   8   LDA #$02
81:9FF3   8   8   STA $78           ; Reload two independently of the later allocation result.
81:9FF5   8   8   LDA #$40
81:9FF7   8   8   TSB $3B           ; OR in Shot while preserving every other edge. TSB sets Z exactly when Shot was previously clear. The 93 observed changes all set bit six on previously clear input edges.
81:9FF9   8   8   RTS               ; On expiry A = $40, N clear, V set from the successful BIT and C from the level compare. No B, index, width, direct-page or bank changes.
```

### 81:8327

One grounded consumer after action dispatch. A pending release request also reaches the same call.

```asm
; Source    M   X   Instruction       Interpretation
81:8327   8   8   LDA $59
81:8329   8   8   BNE $81:8331      ; Skip the edge check if a request is pending.
81:832B   8   8   LDA $3B
81:832D   8   8   BIT #$40          ; Read the augmented Shot edge.
81:832F   8   8   BEQ $81:8339
81:8331   8   8   LDA #$00
81:8333   8   8   CLC
81:8334   8   8   ADC $73
81:8336   8   8   JSR $942B         ; Submit through the pose-specific admission path.
```

### 81:943D

Local gates in x1-pool-f6a5-0a.

```asm
; Source    M   X   Instruction       Interpretation
81:943D   8   8   LDA $35
81:943F   8   8   CMP $67
81:9441   8   8   BCS $81:94A0      ; The active count must be below the local cap.
81:9443   8   8   LDA $1F0D
81:9446   8   8   BNE $81:94A0      ; An existing one-based marker blocks a second submission.
81:9448   8   8   LDA $33
81:944A   8   8   CMP #$08
81:944C   8   8   BNE $81:9452
81:944E   8   8   LDA $7D           ; Fire Wave rechecks charged ownership at admission.
81:9450   8   8   BNE $81:94A0
```

### 81:9452

Attempt a weapon allocation.

```asm
; Source    M   X   Instruction       Interpretation
81:9452   8   8   JSL $82833E       ; First vacant word in the separate eight-slot weapon pool.
```

### 81:9456

Post-allocation path, M8/X16.

```asm
; Source    M   X   Instruction       Interpretation
81:9456   8  16   BNE $81:94A0
81:9458   8  16   JSR $94A5         ; The mapper can spend energy before local activation.
81:945B   8  16   BEQ $81:94A0
81:945D   8  16   INC A
81:945E   8  16   STA $1F0D         ; Publish the one-based marker. Ordinary Fire Wave is $0B.
81:9461   8  16   JSR $9FFA         ; Command selection in x1-shared-819ffa.
81:9464   8  16   BIT $87
81:9466   8  16   BVC $81:9472
81:9468   8  16   LDA #$40
81:946A   8  16   TRB $87
81:946C   8  16   LDA #$17
81:946E   8  16   JSL $8088CD
81:9472   8  16   LDA $3D
81:9474   8  16   BNE $81:94A0      ; A nonzero +$3D can prevent activation even after charge and publication.
81:9476   8  16   INC $35           ; Increment ownership only if locally activated.
81:9478   8  16   INC $0000,X
81:947B   8  16   STZ $000B,X
```

### 84:9DC8

A different writer to the timer address in x1-pool-f6a5-05, using a receiver direct page.

```asm
; Source    M   X   Instruction       Interpretation
84:9DC8   8   8   PHP
84:9DC9   8   8   SEP #$20
84:9DCB   8   8   REP #$10
84:9DCD   8  16   JSL $82833E       ; Reserve a temporary candidate.
84:9DD1   8  16   BNE $84:9E0E
84:9DD3   8  16   LDA $1F0D         ; Only the valid nonzero marker path is used in the tests.
84:9DD6   8  16   DEC A
84:9DD7   8  16   BMI $84:9DD7      ; BMI targets itself. Do not enter with a negative post-decrement byte.
84:9DD9   8  16   STA $000A,X
84:9DDC   8  16   CMP #$08          ; Compare the actor column, derived as marker minus one.
84:9DDE   8  16   BNE $84:9DE3
84:9DE0   8  16   DEC $0C20         ; Absolute $0C20 aliases the timer even with D on another object. There is no local reload here.
```

## Sources

- `docs/parity/native-code/x1/x1-player-states.md`
- `docs/parity/native-code/x1/x1-shared-819ffa.md`
- `docs/parity/native-code/x1/x1-pool-f6a5-0a.md`
- `docs/parity/native-code/x1/x1-pool-f6a5-13.md`
- `docs/parity/native-code/x1/x1-pool-f6a5-05.md`
- `docs/parity/native-code/x1/x1-actor-gulpfer.md`
- `docs/parity/native-code/x1/x1-service-80e596.md`
- `tools/parity/native_notes/x2-pool-f90d-08.json`
- `XSharp/Engine/NativePauseMenu.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp/Engine/Entities/PlayerSpecialWeaponCharge.cs`
- `XSharpShared/Engine/Players/X1/X1BusterChargeControl.cs`
- `XSharp/Engine/Players/X2BubbleProgram.cs`
- `tools/parity/test_x1_control_transfers.py`
- `tools/parity/test_x1_attract_edges.py`
- `tools/parity/native_attract_inputs.py`
- `docs/parity/native-code/x1/x1-shared-80e3df.md`
- `docs/parity/native-code/x1/x1-buster-charge.md`
- `docs/parity/native-code/x1/x1-sub-tanks.md`

## Open questions

- Regression case. Press then hold for six eligible visits with the initial count four. The repeat helper injects on visits four and six. Verify a release freezes the remaining count, an already-set edge survives, and a denied shot still consumes the repeat. Separately, marker nine with countdown one in the temporary receiver path produces zero and the next eligible repeat wraps to 255.
- PlayerSpecialWeaponCharge passes PressedShot directly to X1BusterChargeControl.StepSpecial on the X1 branch. Its X2 Bubble Splash branch separately synthesizes repeated input. The X1 call site does not supply this Fire Wave countdown or the temporary-hit decrement. Correlate higher-level forced input and weapon availability before claiming a gameplay mismatch.
- X2 $08:C452 tests equipped offset four and otherwise shares these local repeat gates. The X2BubbleProgram managed helper initializes zero to four, while the native decrement wraps a literal zero. Do not apply that host initialization rule to a restored X1 counter without checking its origin.
- The absolute alias and the synthetic edge are verified independently. Whether a live column-eight temporary hit precedes Fire Wave selection with no timer initialization in between requires an input trace. The press alone does not imply a shot.
- Regression case. rapid_trace starts with the pair at byte cursor 824 already selected, remaining five, logic 72, HP30 of 32, $1F99=$FF from setup, $33=8, $0E=1 and repeat four from $81:81B9. For each sample, $80:9074 reaches the playback read, $81:8151 calls the repeater and $81:97C8 runs charge. In the first Snes9x sample frames 12184..12385 include a hold from 12188. The extra presses are frames 12191..12375 inclusive, every two. The first real button edge is never counted as an injected one.
- After the charge step at frame 12275, the isolated ID $02 pass at $82:E33B reaches $82:E4CE and saves action four in $0C16 via $84:9F8F. $81:9831 skips charge progression on the following nine visits while the repeater runs. HP reaches 31 at 12279 and 32 at 12283. Restore clears $0C16 at $84:9FB3 after the player visit at 12284. The item probe stops before $84:9FBF. The charge level becomes three at 12218, two at 12297 and one at 12375. The next visit fails the repeat gate.
- Controls. With no pickup or with saved action zero, level one arrives at 12366 and only 88 extra edges are emitted. Active projectile count three leaves the input changes intact. Both pickup sizes yield the same two HP increases and delay. The fixture does not identify the item origin, measure projectile allocation or run a full player simulation. Match host input before and after the equivalent player update separately.
