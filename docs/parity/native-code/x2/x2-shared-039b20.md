# X2 — Rideroid G dash, shared punch deadline and braking

Entry `$03:9B20` at file offset `$019B20` in the unheadered image. X2 USA type 3 ID $2F with D at the pilot, DBR=$06, M8, X8 and binary arithmetic. Dash ($10) sets a 64-visit budget and signed four-pixel speed. Only ordinary Dash calls the existing trail producer before decrementing. An unsigned integer distance below 80 switches to DashPunch ($12), spending that visit without movement. DashPunch inherits the remaining budget and horizontal velocity. Both use animation before advancing to the next tick, but the punch marker never terminates this dash. Brake ($1A) returns to Walk on its own end marker.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $2F | $03 | 1 | Per-action entry latch. | `03:9B20`, `03:9B24`, `03:9B88`, `03:9B8C`, `03:9BBC`, `03:9BC0` |
| Type 3 ID $2F | $0F | 1 | Brake completion flag in bit 7. | `03:9BC8` |
| Type 3 ID $2F | $10 | 1 | Bit 7 forces Jump from ordinary Dash. | `03:9B69` |
| Type 3 ID $2F | $1A | 2 | Signed horizontal Q8 velocity shared by both dash actions. | `03:9B32` |
| Type 3 ID $2F | $1C | 2 | Upward velocity cleared on either drop. | `03:9B5A`, `03:9B5C`, `03:9B9E`, `03:9BA0` |
| Type 3 ID $2F | $2B | 1 | Prior terrain bits, ground before walls. | `03:9B54`, `03:9B63`, `03:9B98`, `03:9BA7` |
| Type 3 ID $2F | $31 | 1 | Trail success counter consumed by $03:8C66. | `03:9B36`, `03:9B48` |
| Type 3 ID $2F | $33 | 1 | Facing, tested through the adjacent word. | `03:9B2B` |
| Type 3 ID $2F | $34 | 1 | Shared 64-visit timer. | `03:9B40`, `03:9B4B`, `03:9B94` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:98CF` | `20 9B` | `03` | `03:9B20` | `03:984D` | Action $10 at $03:9B20. |
| `03:98D1` | `88 9B` | `03` | `03:9B88` | `03:984D` | Action $12 at $03:9B88. |
| `03:98D9` | `BC 9B` | `03` | `03:9BBC` | `03:984D` | Action $1A at $03:9BBC. |
| `03:9B3B` | `1E 85 00` | encoded | `00:851E` | `03:9B3A` | Queue command $30. |
| `03:9B45` | `90 C6 08` | encoded | `08:C690` | `03:9B44` | Install pose six. |
| `03:9B49` | `66 8C` | `03` | `03:8C66` | `03:9B48` | Attempt the existing clock-gated $09 trail. |
| `03:9B52` | `2E 9E` | `03` | `03:9E2E` | `03:9B51` | Expiry selects Brake. |
| `03:9B61` | `2E 9E` | `03` | `03:9E2E` | `03:9B60` | Select Fall. |
| `03:9B6E` | `2E 9E` | `03` | `03:9E2E` | `03:9B6D` | Select Jump. |
| `03:9B76` | `1B 9D` | `03` | `03:9D1B` | `03:9B75` | Compare absolute X difference. |
| `03:9B7D` | `2E 9E` | `03` | `03:9E2E` | `03:9B7C` | Select DashPunch without a motion step. |
| `03:9B80` | `E3 D9 00` | encoded | `00:D9E3` | `03:9B7F` | Apply horizontal velocity. |
| `03:9B84` | `73 C6 08` | encoded | `08:C673` | `03:9B83` | Tick pose six. |
| `03:9B91` | `90 C6 08` | encoded | `08:C690` | `03:9B90` | Install pose eight without resetting speed or timer. |
| `03:9BA5` | `2E 9E` | `03` | `03:9E2E` | `03:9BA4` | Select Fall. |
| `03:9BAE` | `2E 9E` | `03` | `03:9E2E` | `03:9BAD` | Select Brake for expiry or side contact. |
| `03:9BB1` | `5C 9D` | `03` | `03:9D5C` | `03:9BB0` | Check the fist using the pre-step pose. |
| `03:9BB4` | `E3 D9 00` | encoded | `00:D9E3` | `03:9BB3` | Apply the inherited velocity. |
| `03:9BB8` | `73 C6 08` | encoded | `08:C673` | `03:9BB7` | Tick pose eight even when no active fist remains. |
| `03:9BC5` | `90 C6 08` | encoded | `08:C690` | `03:9BC4` | Install pose seven. |
| `03:9BCF` | `2E 9E` | `03` | `03:9E2E` | `03:9BCE` | Select Walk on completion. |
| `03:9BD2` | `73 C6 08` | encoded | `08:C673` | `03:9BD1` | Tick pose seven. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:984B

Existing active pilot dispatch anchoring the action words.

```asm
; Source    M   X   Instruction       Interpretation
03:984B   8   8   LDX $02           ; Read the even action offset.
03:984D   8   8   JSR ($98BF,X)     ; Call its bank $03 handler. Body submission follows at $03:9850 even if the handler just selected another action.
```

### 03:9B20

Initialize ordinary Dash and try the trail before testing expiry.

```asm
; Source    M   X   Instruction       Interpretation
03:9B20   8   8   LDX $03
03:9B22   8   8   BNE $03:9B48      ; Later visits skip entry.
03:9B24   8   8   INC $03
03:9B26   8   8   REP #$20
03:9B28  16   8   LDA #$0400
03:9B2B  16   8   BIT $32           ; Word BIT reads +$33 bit 6 into V.
03:9B2D  16   8   BVS $03:9B32
03:9B2F  16   8   LDA #$FC00        ; Select −1024 Q8 for left.
03:9B32  16   8   STA $1A           ; Store horizontal velocity.
03:9B34  16   8   SEP #$20
03:9B36   8   8   STZ $31           ; Reset successful trail count.
03:9B38   8   8   LDA #$30
03:9B3A   8   8   JSL $00851E       ; Queue command $30.
03:9B3E   8   8   LDA #$40
03:9B40   8   8   STA $34           ; Seed the shared budget with 64.
03:9B42   8   8   LDA #$06
03:9B44   8   8   JSL $08C690       ; Install pose six.
03:9B48   8   8   JSR $8C66         ; Attempt the existing clock-gated $09 trail.
03:9B4B   8   8   DEC $34           ; Spend one visit before checking contact.
03:9B4D   8   8   BNE $03:9B54
03:9B4F   8   8   LDA #$1A
03:9B51   8   8   JMP $9E2E         ; Expiry selects Brake.
```

### 03:9B54

A drop precedes the wall test.

```asm
; Source    M   X   Instruction       Interpretation
03:9B54   8   8   LDA $2B
03:9B56   8   8   BIT #$04          ; Test ground bit.
03:9B58   8   8   BNE $03:9B63
03:9B5A   8   8   STZ $1C           ; Clear upward velocity on loss of ground.
03:9B5C   8   8   STZ $1D
03:9B5E   8   8   LDA #$16
03:9B60   8   8   JMP $9E2E         ; Select Fall.
```

### 03:9B63

Grounded ordinary Dash can jump.

```asm
; Source    M   X   Instruction       Interpretation
03:9B63   8   8   BIT #$03          ; Test both side bits.
03:9B65   8   8   BEQ $03:9B70
03:9B67   8   8   LDA #$80
03:9B69   8   8   TSB $10           ; A wall forces a nonrandom jump.
03:9B6B   8   8   LDA #$0C
03:9B6D   8   8   JMP $9E2E         ; Select Jump.
```

### 03:9B70

Near test precedes this visit’s step.

```asm
; Source    M   X   Instruction       Interpretation
03:9B70   8   8   LDA #$00
03:9B72   8   8   XBA               ; Clear B before loading 80.
03:9B73   8   8   LDA #$50
03:9B75   8   8   JSR $9D1B         ; Compare absolute X difference.
03:9B78   8   8   BCS $03:9B7F      ; Continue on equality.
03:9B7A   8   8   LDA #$12
03:9B7C   8   8   JMP $9E2E         ; Select DashPunch without a motion step.
```

### 03:9B7F

Sustained Dash.

```asm
; Source    M   X   Instruction       Interpretation
03:9B7F   8   8   JSL $00D9E3       ; Apply horizontal velocity.
03:9B83   8   8   JSL $08C673       ; Tick pose six.
03:9B87   8   8   RTS
```

### 03:9B88

DashPunch uses a fresh pose with the remaining budget.

```asm
; Source    M   X   Instruction       Interpretation
03:9B88   8   8   LDX $03
03:9B8A   8   8   BNE $03:9B94
03:9B8C   8   8   INC $03           ; Latch entry.
03:9B8E   8   8   LDA #$08
03:9B90   8   8   JSL $08C690       ; Install pose eight without resetting speed or timer.
03:9B94   8   8   DEC $34           ; Decrement the inherited budget.
03:9B96   8   8   BEQ $03:9BAB      ; Zero goes to Brake even if no longer grounded.
03:9B98   8   8   LDA $2B
03:9B9A   8   8   BIT #$04          ; Test ground.
03:9B9C   8   8   BNE $03:9BA7
03:9B9E   8   8   STZ $1C           ; Clear upward speed on a drop.
03:9BA0   8   8   STZ $1D
03:9BA2   8   8   LDA #$16
03:9BA4   8   8   JMP $9E2E         ; Select Fall.
```

### 03:9BA7

The punch wall result differs from ordinary Dash.

```asm
; Source    M   X   Instruction       Interpretation
03:9BA7   8   8   BIT #$03          ; Test side bits only after confirming ground.
03:9BA9   8   8   BEQ $03:9BB0
03:9BAB   8   8   LDA #$1A
03:9BAD   8   8   JMP $9E2E         ; Select Brake for expiry or side contact.
```

### 03:9BB0

Attack check before horizontal movement.

```asm
; Source    M   X   Instruction       Interpretation
03:9BB0   8   8   JSR $9D5C         ; Check the fist using the pre-step pose.
03:9BB3   8   8   JSL $00D9E3       ; Apply the inherited velocity.
03:9BB7   8   8   JSL $08C673       ; Tick pose eight even when no active fist remains.
03:9BBB   8   8   RTS
```

### 03:9BBC

Brake waits for its own marker.

```asm
; Source    M   X   Instruction       Interpretation
03:9BBC   8   8   LDX $03
03:9BBE   8   8   BNE $03:9BC8
03:9BC0   8   8   INC $03           ; Latch entry.
03:9BC2   8   8   LDA #$07
03:9BC4   8   8   JSL $08C690       ; Install pose seven.
03:9BC8   8   8   LDA $0F
03:9BCA   8   8   BPL $03:9BD1      ; Keep ticking while the marker is nonnegative.
03:9BCC   8   8   LDA #$0A
03:9BCE   8   8   JMP $9E2E         ; Select Walk on completion.
```

### 03:9BD1

Sustained Brake.

```asm
; Source    M   X   Instruction       Interpretation
03:9BD1   8   8   JSL $08C673       ; Tick pose seven.
03:9BD5   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-actor-rideroid-g.md`
- `docs/parity/native-code/x2/x2-pool-fa37-21.md`
- `docs/parity/native-code/x2/x2-shared-038128.md`
- `docs/parity/native-code/x2/x2-shared-038634.md`
- `docs/enemies/native/review/X2-RideroidG.md`
- `XSharp.Enemies.X2/Enemies/Functional/RideroidG.cs`
- `XSharp.Enemies.X2/Enemies/Functional/RideroidGMotion.cs`
- `XSharp.Enemies.X2/Enemies/Functional/RideroidGAnimation.cs`
- `XSharp.Tests/X2RideroidGReviewTests.cs`
- `docs/parity/native-code/x2/x2-pool-f653-09.md`
- `tools/parity/test_x2_bank03_rideroid.py`

## Open questions

- Start at X=500 with a stationary player 120 pixels ahead and supply floor only. In both directions Dash moves on visits 1 through 11, including the 80-pixel equality case. At 76 pixels it selects DashPunch on visit 12. The trail producer succeeds at clocks 4, 8 and 12. Visits 13 through 63 add 51 steps. The shared budget selects Brake at 64 with 62 total steps and Walk at 85.
- Fill the effect pool until after visit four with the player 500 pixels ahead. The failed allocation leaves +$31 at zero. Four new free slots admit ID $09 at clocks 8, 12, 16 and 20 at X=128,144,160,176 with Y=128 for a pilot initially at (100,100). Repeating with one visit left, no ground and clock four still creates a trail before choosing Brake. Otherwise losing ground clears upward speed and selects Fall before wall handling. On solid ground a wall forces Jump from Dash but selects Brake from DashPunch.
- RideroidGMotion.Advance models the shared deadline and distinct wall decisions. RideroidG.UpdateController does not request the four capacity-limited particles on this path. The isolated tests control prior terrain bits and do not measure subsequent terrain clipping or the visibility of the children.
