# X1 — Wall-kick preparation, ten-update Dash reservation and release

X1 USA v1.0, $81:873C at headerless file offset $00873C. Wall kick action $10 reads the remaining Dash reservation on update six. With a right wall and a fresh Dash before the kick, three intervening updates permit VX=-885. Four yield VX=-376, even with Dash still held. The kick then moves seven times. At $81:87FC (file $0087FC) ordinary expiry reads held Jump and selects either the rise cell or pending fall without moving. Update counts include the initial request as number one.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D = $0BA8 | +$02 | 2 | Action and substep. | `81:9694`, `81:9696`, `81:870E`, `81:871D`, `81:875F`, `81:8808`, `81:880C` |
| D = $0BA8 | +$1A | 2 | Signed kick VX. | `81:8789`, `81:9942` |
| D = $0BA8 | +$1C | 2 | Upward-positive VY. | `81:9947`, `81:881B` |
| D = $0BA8 | +$37 | 1 | Held Jump bit seven. | `81:8800` |
| D = $0BA8 | +$3A | 2 | Fresh Dash and Jump in respective high bits. | `81:9795`, `81:87BC` |
| D = $0BA8 | +$4E | 1 | Four-count preparation and eight-count motion window. | `81:8721`, `81:8745`, `81:8763`, `81:87FC` |
| D = $0BA8 | +$4F | 1 | Retained wall orientation. | `81:9690`, `81:8729` |
| D = $0BA8 | +$55 | 2 | Speed marker followed by separate reservation countdown. | `81:9689`, `81:877A`, `81:8287`, `81:828B`, `81:97B9`, `81:8770` |
| D = $0BA8 | +$5C | 2 | Air magnitude. | `81:877F` |
| D = $0BA8 | +$69 | 1 | Requested orientation. Temporary reversal for the launch. | `81:872B`, `81:882D`, `81:8831`, `81:8781` |
| D = $0BA8 | +$6C | 1 | Additional speed gate cleared on admission. | `81:968B`, `81:8774` |
| D = $0BA8 | +$6F | 1 | Pose adjustment. | `81:873F`, `81:8811` |
| D = $0BA8 | +$79 | 2 | Support momentum. | `81:872D`, `81:872F` |
| D = $0BA8 | +$84 | 1 | Ceiling wait. | `81:87B0`, `81:8824` |
| Group $00 at $AF:A210 | +$0078 | 2 | Selector $3C. Add the word to the group base for $AF:A495. Initial duration 4, marker $00 and image $2A. | `81:8741` |
| Group $00 at $AF:A210 | +$004A | 2 | Selector $25. Add the word to the group base for $AF:A3C4. Initial duration 4, marker $82 and image $19. | `81:8813` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:82B1` | `0E 87` | `81` | `81:870E` | `81:829E` | Player action $10. |
| `81:8713` | `1B 87` | `81` | `81:871B` | `81:8710` | Offset $00. Initialize. |
| `81:8715` | `45 87` | `81` | `81:8745` | `81:8710` | Offset $02. Prepare. |
| `81:8717` | `90 87` | `81` | `81:8790` | `81:8710` | Offset $04. Move or expire. |
| `81:8719` | `24 88` | `81` | `81:8824` | `81:8710` | Offset $06. Ceiling wait. |
| `AF:A000` | `10 A2 AF` | encoded | `AF:A210` | `81:8741` | Group $00. Each selector addresses a relative word from this base. |
| `81:828E` | `58 A0` | `81` | `81:A058` | `81:828D` | Prior player helper. |
| `81:8291` | `C8 97` | `81` | `81:97C8` | `81:8290` | Charge processing. |
| `81:8294` | `12 97` | `81` | `81:9712` | `81:8293` | Directional command path. |
| `81:8297` | `89 97` | `81` | `81:9789` | `81:8296` | Fresh Dash path. |
| `81:829A` | `66 9A` | `81` | `81:9A66` | `81:8299` | Health check. |
| `81:97B2` | `24 9A 84` | encoded | `84:9A24` | `81:97B1` | Otherwise test both sides. |
| `81:8726` | `CD 88 80` | encoded | `80:88CD` | `81:8725` | Queue CPU request six. |
| `81:873A` | `BE 9D` | `81` | `81:9DBE` | `81:8739` | Try to place a wall effect using the probe ordinal. See x1-service-849a24. |
| `81:8742` | `07 8F 84` | encoded | `84:8F07` | `81:8741` | Select the pose. With adjustment $22 the initial cell has four ticks. |
| `81:8756` | `2B 94` | `81` | `81:942B` | `81:8755` | Fire from the fixed kick pose when requested. |
| `81:875B` | `60 95` | `81` | `81:9560` | `81:875A` | Maintain the kick pose. The first visit spends one initial tick. |
| `81:8766` | `2D 88` | `81` | `81:882D` | `81:8765` | Temporarily reverse the wall-facing bit. |
| `81:8769` | `2A 99` | `81` | `81:992A` | `81:8768` | Load movement record for action $10. The vertical impulse is $0553. |
| `81:878E` | `2D 88` | `81` | `81:882D` | `81:878D` | Restore wall-facing orientation and return without displacement. |
| `81:879D` | `A8 93` | `81` | `81:93A8` | `81:879C` | Use current pose for firing. |
| `81:87A6` | `97 9E` | `81` | `81:9E97` | `81:87A5` | Test the helmet interaction. |
| `81:87B5` | `33 A3 84` | encoded | `84:A333` | `81:87B4` | Camera response. |
| `81:87BA` | `58 96` | `81` | `81:9658` | `81:87B9` | Prepare fall. |
| `81:87CE` | `87 96` | `81` | `81:9687` | `81:87CD` | Request another kick before decrementing the current timer. |
| `81:87D1` | `58 99 84` | encoded | `84:9958` | `81:87D0` | Check headroom. |
| `81:87D7` | `24 9A 84` | encoded | `84:9A24` | `81:87D6` | Then test the two sides. |
| `81:8814` | `07 8F 84` | encoded | `84:8F07` | `81:8813` | Pose three plus adjustment. With adjustment $22, the four ticks at $AF:A3C4 are intact on return. |
| `81:8819` | `58 96` | `81` | `81:9658` | `81:8818` | Select fall substep zero and leave rates intact. |
| `81:881C` | `74 81 82` | encoded | `82:8174` | `81:881B` | Apply gravity and move. |
| `81:8822` | `36 95` | `81` | `81:9536` | `81:8821` | Maintain kick pose after displacement. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:B9E1` | `0339E1` | `81:9937`, `81:9944`, `81:994B` | 1 | 5 | 2 + 2 + 1 | 5 | Operand `86:B9B1`, first byte index 48. Five bytes read from the six-byte kick record. Horizontal magnitude 376, vertical impulse 1363, gravity 64. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:8287

Active player dispatcher. D=$0BA8, DBR $86, byte widths, binary arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
81:8287   8   8   LDA $56
81:8289   8   8   BEQ $81:828D
81:828B   8   8   DEC $56           ; Decrement a nonzero reservation before any new input can refresh it.
81:828D   8   8   JSR $A058         ; Prior player helper.
81:8290   8   8   JSR $97C8         ; Charge processing.
81:8293   8   8   JSR $9712         ; Directional command path.
81:8296   8   8   JSR $9789         ; Fresh Dash path.
81:8299   8   8   JSR $9A66         ; Health check.
81:829C   8   8   LDX $02
81:829E   8   8   JMP ($82A1,X)     ; Dispatch the resulting action.
```

### 81:9789

Button path from x1-dash-command.

```asm
; Source    M   X   Instruction       Interpretation
81:9789   8   8   LDA $1F99
81:978C   8   8   BIT #$08
81:978E   8   8   BEQ $81:9788      ; Equipment bit three must be set.
81:9790   8   8   LDA $1F23
81:9793   8   8   BNE $81:9788      ; Global lock rejects the request.
81:9795   8   8   LDA $3A
81:9797   8   8   BIT #$80
81:9799   8   8   BEQ $81:9788      ; The press byte decides. A held bit alone does not refresh the timer.
81:979B   8   8   LDA $02
81:979D   8   8   CMP #$02
81:979F   8   8   BEQ $81:97AD
81:97A1   8   8   CMP #$08
81:97A3   8   8   BEQ $81:97AD      ; Fall is eligible.
81:97A5   8   8   CMP #$10
81:97A7   8   8   BEQ $81:97AD      ; So is a kick already in progress.
81:97A9   8   8   CMP #$12
81:97AB   8   8   BNE $81:97BC
81:97AD   8   8   LDA $2C
81:97AF   8   8   BMI $81:97B7      ; An existing contact can avoid the geometry probe.
81:97B1   8   8   JSL $849A24       ; Otherwise test both sides.
81:97B5   8   8   BCC $81:97BC
81:97B7   8   8   LDA #$0A
81:97B9   8   8   STA $56           ; Set ten on this update, with no further decrement until the next visit.
81:97BB   8   8   RTS
```

### 81:9687

Accepted kick, counted as update one.

```asm
; Source    M   X   Instruction       Interpretation
81:9687   8   8   SEP #$30
81:9689   8   8   STZ $55           ; Reset dash marker.
81:968B   8   8   STZ $6C           ; Clear speed inhibitor.
81:968D   8   8   TYA
81:968E   8   8   EOR #$40          ; Invert side in Y to retain the wall-facing orientation.
81:9690   8   8   STA $4F           ; Store in the same byte used for walking resumption.
81:9692   8   8   LDA #$10
81:9694   8   8   STA $02           ; Select action $10.
81:9696   8   8   STZ $03           ; Offset zero for the next update. No displacement.
81:9698   8   8   RTS
```

### 81:870E

Kick action.

```asm
; Source    M   X   Instruction       Interpretation
81:870E   8   8   LDX $03
81:8710   8   8   JMP ($8713,X)     ; Four word addresses selected by byte offset.
```

### 81:871B

Offset zero. Update two.

```asm
; Source    M   X   Instruction       Interpretation
81:871B   8   8   LDA #$02
81:871D   8   8   STA $03           ; Advance to offset two.
81:871F   8   8   LDA #$04
81:8721   8   8   STA $4E           ; Seed four before the immediate decrement.
81:8723   8   8   LDA #$06
81:8725   8   8   JSL $8088CD       ; Queue CPU request six.
81:8729   8   8   LDA $4F
81:872B   8   8   STA $69           ; Face the wall.
81:872D   8   8   STZ $79
81:872F   8   8   STZ $7A           ; Remove both bytes of support momentum.
81:8731   8   8   LDA $11
81:8733   8   8   AND #$3F
81:8735   8   8   ORA $69
81:8737   8   8   STA $11           ; Commit sprite orientation.
81:8739   8   8   JSR $9DBE         ; Try to place a wall effect using the probe ordinal. See x1-service-849a24.
81:873C   8   8   LDA #$1A
81:873E   8   8   CLC
81:873F   8   8   ADC $6F           ; Add the current pose adjustment to $1A.
81:8741   8   8   JSL $848F07       ; Select the pose. With adjustment $22 the initial cell has four ticks.
```

### 81:8745

Offset two, also reached by fallthrough on update two.

```asm
; Source    M   X   Instruction       Interpretation
81:8745   8   8   DEC $4E           ; Write three, two, one and zero on updates two through five.
81:8747   8   8   BMI $81:875D      ; Only the negative result on update six prepares the impulse.
81:8749   8   8   LDA $59
81:874B   8   8   BNE $81:8753
81:874D   8   8   LDA $3B
81:874F   8   8   BIT #$40
81:8751   8   8   BEQ $81:8758
81:8753   8   8   LDA #$1A
81:8755   8   8   JSR $942B         ; Fire from the fixed kick pose when requested.
81:8758   8   8   LDA #$3C
81:875A   8   8   JMP $9560         ; Maintain the kick pose. The first visit spends one initial tick.
```

### 81:875D

Update six.

```asm
; Source    M   X   Instruction       Interpretation
81:875D   8   8   LDA #$04
81:875F   8   8   STA $03           ; Select offset four.
81:8761   8   8   LDA #$08
81:8763   8   8   STA $4E           ; Eight countdown visits remain.
81:8765   8   8   JSR $882D         ; Temporarily reverse the wall-facing bit.
81:8768   8   8   JSR $992A         ; Load movement record for action $10. The vertical impulse is $0553.
81:876B   8   8   REP #$20
81:876D  16   8   LDA #$0178
81:8770  16   8   LDX $56           ; Check reservation after this update's decrement.
81:8772  16   8   BEQ $81:877F      ; Zero keeps ordinary magnitude $0178.
81:8774  16   8   LDX $6C
81:8776  16   8   BNE $81:877F      ; A nonzero inhibitor also keeps ordinary magnitude.
81:8778  16   8   LDX #$10
81:877A  16   8   STX $55           ; Mark dash speed.
81:877C  16   8   LDA #$0375
81:877F  16   8   STA $5C           ; Store 885 or 376 independently of held Dash.
81:8781  16   8   BIT $68
81:8783  16   8   BVS $81:8789      ; Use the temporary direction for velocity.
81:8785  16   8   EOR #$FFFF
81:8788  16   8   INC A
81:8789  16   8   STA $1A           ; Signed horizontal launch rate.
81:878B  16   8   SEP #$20
81:878D   8   8   JMP $882D         ; Restore wall-facing orientation and return without displacement.
```

### 81:8790

Offset four. Shot processing and ceiling contact precede attempts to kick again.

```asm
; Source    M   X   Instruction       Interpretation
81:8790   8   8   LDA $59
81:8792   8   8   BNE $81:879A
81:8794   8   8   LDA $3B
81:8796   8   8   BIT #$40
81:8798   8   8   BEQ $81:879F
81:879A   8   8   LDA #$1A
81:879C   8   8   JSR $93A8         ; Use current pose for firing.
81:879F   8   8   LDA $5E
81:87A1   8   8   BIT #$08
81:87A3   8   8   BEQ $81:87BC      ; No ceiling bit reaches the fresh Jump test.
81:87A5   8   8   JSR $9E97         ; Test the helmet interaction.
81:87A8   8   8   BEQ $81:87B9      ; Failure requests fall.
81:87AA   8   8   LDA #$06
81:87AC   8   8   STA $03
81:87AE   8   8   LDA #$02          ; Successful break selects offset six.
81:87B0   8   8   STA $84           ; Set two independent wait updates.
81:87B2   8   8   LDA #$0F
81:87B4   8   8   JSL $84A333       ; Camera response.
81:87B8   8   8   RTS
```

### 81:87B9

Ceiling rejection.

```asm
; Source    M   X   Instruction       Interpretation
81:87B9   8   8   JMP $9658         ; Prepare fall.
```

### 81:87BC

Fresh Jump from x1-service-849a24.

```asm
; Source    M   X   Instruction       Interpretation
81:87BC   8   8   LDA $3B
81:87BE   8   8   BIT #$80
81:87C0   8   8   BEQ $81:87FC      ; No new edge reaches the ordinary countdown.
81:87C2   8   8   LDA $2C
81:87C4   8   8   BPL $81:87D0      ; A supplied contact skips both probes.
81:87C6   8   8   AND #$40
81:87C8   8   8   TAY
81:87C9   8   8   STZ $81
81:87CB   8   8   INC $81           ; Use the middle ordinal.
81:87CD   8   8   JMP $9687         ; Request another kick before decrementing the current timer.
```

### 81:87D0

No supplied contact.

```asm
; Source    M   X   Instruction       Interpretation
81:87D0   8   8   JSL $849958       ; Check headroom.
81:87D4   8   8   BCS $81:87FC      ; Blocked consumes one ordinary tick.
81:87D6   8   8   JSL $849A24       ; Then test the two sides.
81:87DA   8   8   BCC $81:87FC      ; No side also consumes one ordinary tick. A hit follows the existing material-specific branches.
```

### 81:87FC

Common countdown.

```asm
; Source    M   X   Instruction       Interpretation
81:87FC   8   8   DEC $4E
81:87FE   8   8   BNE $81:881B      ; Remaining values seven through one move. Expiry does not.
81:8800   8   8   LDA $37
81:8802   8   8   BIT #$80
81:8804   8   8   BEQ $81:8818      ; Held Jump decides only on the final ordinary tick.
81:8806   8   8   LDA #$06
81:8808   8   8   STA $02           ; Action six.
81:880A   8   8   LDA #$02
81:880C   8   8   STA $03           ; Substep two, skipping the normal jump initialization.
81:880E   8   8   LDA #$03
81:8810   8   8   CLC
81:8811   8   8   ADC $6F
81:8813   8   8   JSL $848F07       ; Pose three plus adjustment. With adjustment $22, the four ticks at $AF:A3C4 are intact on return.
81:8817   8   8   RTS
```

### 81:8818

Release.

```asm
; Source    M   X   Instruction       Interpretation
81:8818   8   8   JMP $9658         ; Select fall substep zero and leave rates intact.
```

### 81:881B

Nonzero wait.

```asm
; Source    M   X   Instruction       Interpretation
81:881B   8   8   JSL $828174       ; Apply gravity and move.
81:881F   8   8   LDA #$3C
81:8821   8   8   JMP $9536         ; Maintain kick pose after displacement.
```

### 81:8824

Offset six.

```asm
; Source    M   X   Instruction       Interpretation
81:8824   8   8   DEC $84
81:8826   8   8   BNE $81:882C      ; Skip movement on both wait visits.
81:8828   8   8   LDA #$04
81:882A   8   8   STA $03           ; Resume offset four on the next call.
81:882C   8   8   RTS
```

### 81:882D

Orientation toggle.

```asm
; Source    M   X   Instruction       Interpretation
81:882D   8   8   LDA $69
81:882F   8   8   EOR #$40          ; Change only bit six.
81:8831   8   8   STA $69
81:8833   8   8   RTS
```

### 81:9658

Prepare fall.

```asm
; Source    M   X   Instruction       Interpretation
81:9658   8   8   SEP #$30
81:965A   8   8   LDA #$08
81:965C   8   8   STA $02           ; Action eight.
81:965E   8   8   STZ $03           ; Select fall initialization.
81:9660   8   8   LDA #$08
81:9662   8   8   STA $2F           ; Mark airborne.
81:9664   8   8   RTS
```

### 81:992A

Movement row in x1-airborne-movement.

```asm
; Source    M   X   Instruction       Interpretation
81:992A   8   8   LDA $02
81:992C   8   8   STA $0000
81:992F   8   8   ASL A
81:9930   8   8   CLC
81:9931   8   8   ADC $0000         ; Triple action $10 to get byte offset 48.
81:9934   8   8   TAX
81:9935   8   8   REP #$20
81:9937  16   8   LDA $B9B1,X       ; Horizontal magnitude. The kick overwrites it after testing reservation.
81:993A  16   8   BIT $68
81:993C  16   8   BVS $81:9942
81:993E  16   8   EOR #$FFFF
81:9941  16   8   INC A
81:9942  16   8   STA $1A
81:9944  16   8   LDA $B9B3,X       ; Upward impulse.
81:9947  16   8   STA $1C
81:9949  16   8   SEP #$20
81:994B   8   8   LDA $B9B5,X
81:994E   8   8   STA $1E           ; Gravity 64.
```

## Sources

- `docs/parity/native-code/x1/x1-dash-command.md`
- `docs/parity/native-code/x1/x1-service-849a24.md`
- `docs/parity/native-code/x1/x1-service-80e596.md`
- `docs/parity/native-code/x1/x1-airborne-movement.md`
- `docs/parity/native-code/x1/x1-service-819e97.md`
- `docs/parity/native-code/x1/x1-service-819536.md`
- `docs/parity/native-code/x1/x1-service-84a333.md`
- `docs/parity/native-code/x1/x1-player-states.md`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp/Engine/Entities/PlayerCommandDash.cs`
- `XSharp/Engine/Entities/PlayerX1AirPresentation.cs`
- `XSharpShared/Engine/StrictMegaManXPhysicsProfile.cs`
- `XSharp.Tests/CommandDashTests.cs`
- `XSharp.Tests/X1PlayerAirPresentationTests.cs`
- `tools/parity/test_x1_bank81_successors.py`

## Open questions

- Regression case. Match CommandDashTests.ReserveStrictX1WallDash with X=230, Y=250, initial downward speed one and a wall at X=240 from Y=208 through 320. Press Dash once. Wait three or four updates before pressing Jump. Run each delay with Dash held and released. At kick age six the three-update pair has X=58880, Y=65664 subpixels, one reserved update and VX=-885. The four-update pair has X=58880, Y=66240, no reservation and VX=-376. All four have upward speed 1363.
- The strict XSharp profile agrees on the stationary impulse, seven movement visits and the held-Jump pose at age fourteen. In the same four-way measurement the managed player still has VX=-885 with four intervening updates and Dash held. Its countdown is already zero. Player.cs chooses dash speed on PressingDash or a remaining reservation. The native path tests the reservation and inhibitor only. The released cases in CommandDashTests do not expose this difference.
- The native tests execute the input mapper and active player controller against synthetic WRAM geometry, omitting the surrounding scheduler and contact pass. They also cover failed retries, successful immediate retries and Jump release at expiry. Use tools/parity/native_wall_dash_comparison.py for the managed comparison. X2 preparation tests on their own cannot validate X1's speed gate.
