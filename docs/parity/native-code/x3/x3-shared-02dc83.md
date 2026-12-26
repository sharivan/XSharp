# X3 — Gravity Well shake, charged lift and Wall Cancer handoff

$02:DC83 (headerless file offset $015C83). The second and fourth Gravity Well reactions share a first phase, then diverge at inner offset four. Reaction two keeps shaking and expires. Reaction four stops horizontal motion and accelerates upward until the outer camera check selects defeat. The common frame counter, the scan delay and each body countdown are independent. Only the first 30 movement visits consult the source.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Captured actor D | +$01 | 1 | Primary state six runs the reaction. Mode eight restores two on the next dispatch. | `07:ACC1`, `07:AD2A` |
| Captured actor D | +$30 | 1 | Initial delay and later phase timer. The first shake reloads 30 on expiry. | `07:AD15`, `02:DC97`, `02:DCCC`, `02:DCFC` |
| Captured actor D | +$33 | 1 | Sign bypass, inner phase and lift flag. | `07:AD11`, `02:DCC2`, `02:DCC8`, `02:DD2E` |
| Captured actor D | +$1A | 6 | X and Y velocity words, signed Y and X acceleration bytes in this order. | `02:DD30`, `02:DD34`, `02:DD38`, `02:DD3A` |
| WRAM | $0008 | 2 | Fragment selector one and two on the two early milestones. | `02:DC9B`, `02:DC9E`, `02:DCAF`, `02:DCB6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:ACCD` | `11 AD` | `07` | `07:AD11` | `07:ACC3` | Wall Cancer mode six. |
| `07:ACCF` | `28 AD` | `07` | `07:AD28` | `07:ACC3` | Resume after release. |
| `02:DB6E` | `83 DC` | `02` | `02:DC83` | `02:DB50` | Response two, shake. |
| `02:DB72` | `20 DD` | `02` | `02:DD20` | `02:DB50` | Response four, charged lift. |
| `02:DC89` | `82 DB` | `02` | `02:DB82` | `02:DC86` | Common setup. |
| `02:DC8B` | `8F DC` | `02` | `02:DC8F` | `02:DC86` | Checked shake. |
| `02:DC8D` | `FC DC` | `02` | `02:DCFC` | `02:DC86` | Terminal shake. |
| `02:DD26` | `2C DD` | `02` | `02:DD2C` | `02:DD23` | Stop velocity and set acceleration. |
| `02:DD28` | `8F DC` | `02` | `02:DC8F` | `02:DD23` | Checked shake. |
| `02:DD2A` | `41 DD` | `02` | `02:DD41` | `02:DD23` | Unbounded rise until the camera test fails. |
| `07:AD1A` | `8A D5 02` | encoded | `02:D58A` | `07:AD19` | Camera boundary test. |
| `07:AD24` | `3F DB 02` | encoded | `02:DB3F` | `07:AD23` | Shared field wrapper. |
| `02:DC90` | `D3 DD` | `02` | `02:DDD3` | `02:DC8F` | Source validation. |
| `02:DC95` | `97 DB` | `02` | `02:DB97` | `02:DC94` | Request release. |
| `02:DCBB` | `4D DC` | `02` | `02:DC4D` | `02:DCBA` | Request a part before shaking. |
| `02:DD01` | `D1 DB` | `02` | `02:DBD1` | `02:DD00` | Select defeat. |
| `02:DD04` | `CE DC` | `02` | `02:DCCE` | `02:DD03` | Apply the clock displacement. |
| `02:DD07` | `3A DC` | `02` | `02:DC3A` | `02:DD06` | Toggle the attribute bits. |
| `02:DD3F` | `82 DB` | `02` | `02:DB82` | `02:DD3E` | Install the first countdown. |
| `02:DD42` | `8A D5 02` | encoded | `02:D58A` | `02:DD41` | Camera gate before motion. |
| `02:DD4A` | `C2 D7 02` | encoded | `02:D7C2` | `02:DD49` | Accelerate then integrate. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:ACC1

Link the missing two callbacks in Wall Cancer’s primary dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:ACC1   8   8   LDX $01           ; D = Wall Cancer, DBR $06, byte A and indexes. The even selector at +$01 can be changed by the weapon scan.
07:ACC3   8   8   JSR ($ACC7,X)     ; Mode six waits or invokes the reaction. Mode eight resumes ordinary behavior.
07:ACC6   8   8   RTL
```

### 07:AD11

Field mode checks the sign bit before consuming a delay.

```asm
; Source    M   X   Instruction       Interpretation
07:AD11   8   8   LDA $33
07:AD13   8   8   BMI $07:AD19      ; Once started, +$33 is negative and the actor leaves +$30 to the common service.
07:AD15   8   8   DEC $30
07:AD17   8   8   BNE $07:AD33      ; An unexpired delay runs the ordinary callback at $07:AD33.
07:AD19   8   8   JSL $02D58A       ; Test the larger camera bounds. Only the in-range case sets +$0E to one here.
07:AD1D   8   8   BCS $07:AD23
07:AD1F   8   8   LDA #$01
07:AD21   8   8   STA $0E
07:AD23   8   8   JSL $02DB3F       ; Both range results call the gravity service. No ordinary callback runs on the first source-loss visit.
07:AD27   8   8   RTS
```

### 07:AD28

Next dispatch after a source-loss request.

```asm
; Source    M   X   Instruction       Interpretation
07:AD28   8   8   LDA #$02          ; Restore primary mode two before transferring to $07:AD33.
07:AD2A   8   8   STA $01
07:AD2C   8   8   BRA $07:AD33
```

### 02:DB50

Revisit the common wrapper for the two response pointers.

```asm
; Source    M   X   Instruction       Interpretation
02:DB50   8   8   JSR ($DB6C,X)     ; Low three bits of +$33 select a one-based response. $0000 holds the inner byte displacement.
02:DB53   8   8   BCS $02:DB58      ; Carry set queues the body after restoring P, clear skips the request. Both paths apply the outer camera test.
```

### 02:DC83

Reaction two.

```asm
; Source    M   X   Instruction       Interpretation
02:DC83   8   8   LDX $0000
02:DC86   8   8   JMP ($DC89,X)     ; Three words select setup, checked shake and terminal shake.
```

### 02:DC8F

Checked phase shared with lift.

```asm
; Source    M   X   Instruction       Interpretation
02:DC8F   8   8   JSR $DDD3         ; $02:DDD3 accepts either qualifying weapon ID in the first slot.
02:DC92   8   8   BCS $02:DC97
02:DC94   8   8   JMP $DB97         ; Missing source. Request mode eight and a final post through $02:DB97.
```

### 02:DC97

Decrement the delay before testing two fragment milestones.

```asm
; Source    M   X   Instruction       Interpretation
02:DC97   8   8   DEC $30
02:DC99   8   8   BEQ $02:DCC0      ; Zero switches phase without skipping this visit’s shake.
02:DC9B   8   8   STZ $0008         ; Clear both bytes of scratch before selecting a part.
02:DC9E   8   8   STZ $0009
02:DCA1   8   8   LDA $30
02:DCA3   8   8   AND #$FF
02:DCA5   8   8   CMP #$16          ; Count 22 on t8 and count 14 on t16, relative to t0 setup.
02:DCA7   8   8   BEQ $02:DCAF
02:DCA9   8   8   CMP #$0E
02:DCAB   8   8   BEQ $02:DCB4
02:DCAD   8   8   BRA $02:DCCE
```

### 02:DCAF

First part request.

```asm
; Source    M   X   Instruction       Interpretation
02:DCAF   8   8   INC $0008         ; Select one at 22. The pull milestones use the opposite selector order.
02:DCB2   8   8   BRA $02:DCB9
```

### 02:DCB4

Second part request and shared call.

```asm
; Source    M   X   Instruction       Interpretation
02:DCB4   8   8   LDA #$02          ; Select two at 14.
02:DCB6   8   8   STA $0008
02:DCB9   8   8   PHP               ; Preserve byte widths across the request.
02:DCBA   8   8   JSR $DC4D         ; Use the current integer coordinates before applying this visit’s shake.
02:DCBD   8   8   PLP
```

### 02:DCBE

Widths restored by PLP.

```asm
; Source    M   X   Instruction       Interpretation
02:DCBE   8   8   BRA $02:DCCE      ; The effect result does not gate movement.
```

### 02:DCC0

Change phase and reload 30.

```asm
; Source    M   X   Instruction       Interpretation
02:DCC0   8   8   LDA #$18          ; Replace bits 3..4 by $10 while preserving response and other flags.
02:DCC2   8   8   TRB $33
02:DCC4   8   8   LDA #$10
02:DCC6   8   8   ORA $33
02:DCC8   8   8   STA $33
02:DCCA   8   8   LDA #$1E
02:DCCC   8   8   STA $30           ; Still fall into the existing $02:DCCE shake. +$33 bit five chooses Y if set, otherwise X. The first eight reviewed actor rows leave it clear.
```

### 02:DCFC

Reaction two countdown after the transition.

```asm
; Source    M   X   Instruction       Interpretation
02:DCFC   8   8   DEC $30           ; A second 30-count timer. No source check.
02:DCFE   8   8   BNE $02:DD03
02:DD00   8   8   JMP $DBD1         ; The zero visit jumps to $02:DBD1. Set 04/00 and clear carry to skip the body post.
```

### 02:DD03

Nonzero terminal shake.

```asm
; Source    M   X   Instruction       Interpretation
02:DD03   8   8   JSR $DCCE         ; $02:DCCE applies +1, −1, −1, +1 by $09CC modulo four. It returns with A and indexes wide.
```

### 02:DD06

Shared odd/even attribute logic.

```asm
; Source    M   X   Instruction       Interpretation
02:DD06  16  16   JSR $DC3A         ; $02:DC3A narrows A and returns with carry set.
```

### 02:DD09

Back to the wrapper.

```asm
; Source    M   X   Instruction       Interpretation
02:DD09   8  16   RTS               ; Indexes remain wide until the saved P is restored.
```

### 02:DD20

Reaction four.

```asm
; Source    M   X   Instruction       Interpretation
02:DD20   8   8   LDX $0000
02:DD23   8   8   JMP ($DD26,X)     ; Charged setup, shared checked shake, then rise.
```

### 02:DD2C

Install upward acceleration only.

```asm
; Source    M   X   Instruction       Interpretation
02:DD2C   8   8   LDA #$40
02:DD2E   8   8   TSB $33           ; Mark the captured body with bit six before common setup.
02:DD30   8   8   STZ $1F           ; Zero X acceleration. Store signed −64 in Y acceleration, subtracted by the integrator.
02:DD32   8   8   LDA #$C0
02:DD34   8   8   STA $1E
02:DD36   8   8   REP #$20
02:DD38  16   8   STZ $1A           ; Clear both 8.8 velocities.
02:DD3A  16   8   STZ $1C
02:DD3C  16   8   SEP #$20
02:DD3E   8   8   JMP $DB82         ; $02:DB82 starts 30 ticks. The reviewed charged case enters with +$33 = 4 and leaves with $CC.
```

### 02:DD41

Pre-motion camera test during ascent.

```asm
; Source    M   X   Instruction       Interpretation
02:DD41   8   8   JSL $02D58A       ; $02:D58A accepts X from −64..319 and Y from −64..287 relative to the camera.
02:DD45   8   8   BCC $02:DD49
02:DD47   8   8   CLC               ; When already outside, skip motion and queue. The wrapper repeats the camera check and clears bit six on retirement.
02:DD48   8   8   RTS
```

### 02:DD49

Inside the larger window, accelerate and move before posting.

```asm
; Source    M   X   Instruction       Interpretation
02:DD49   8   8   JSL $02D7C2       ; Upward velocity increases by 64 subpixels each step. The remaining 30 does not decrement in this phase.
02:DD4D   8   8   SEC               ; A post can be requested on the same update that crosses the outer bound.
02:DD4E   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-service-02df64.md`
- `docs/parity/native-code/x3/x3-actor-blady.md`
- `docs/parity/native-code/x3/x3-actor-tombort.md`
- `docs/parity/native-code/x3/x3-actor-wall-cancer.md`
- `docs/parity/native-code/x3/x3-actor-helit.md`
- `XSharp/Engine/Players/X3GravityReaction.cs`
- `XSharp/Engine/Entities/Enemies/EnemyGravityWell.cs`
- `XSharp/Engine/Players/X3GravityWellData.g.cs`
- `EnemyExtractor/PlayerWeaponExtractor.GravityWell.cs`
- `XSharp.Tests/GravityWellReceiverTests.cs`
- `docs/parity/native-code/x3/x3-actor-37.md`
- `docs/parity/native-code/x3/x3-actor-hamma-hamma.md`
- `XSharp/Engine/Entities/Weapons/X3GravityWellWeapon.cs`
- `XSharp.Enemies.X3/Enemies/Functional/WallCancer.cs`

## Open questions

- Regression. test_x3_gravity_reactions uses real scans and enemy dispatches for the eight actor IDs listed by PlayerWeaponExtractor.GravityWell. Ordinary responses one and two enter the checked phase after a delay, charged four enters immediately with a delay of one. Tests shorten the ordinary delay to one except in the separate Blady stage 03 control. The axis-bit case is explicitly synthetic.
- With the supplied starting Y of 100, the first rise is t31. The camera gate retires at t66 after 36 accelerated moves, Y = −66.5 and velocity = 9 pixels upward. A loss on t31 does not end either this phase or the faster pull. The t1 loss requests an ordinary callback on a later dispatch.
- XSharp. The .NET 9 test receiver in docs/parity/native-gravity-reactions matches positions and velocities over the controlled inputs. EnemyGravityWell processes the normal frame on the release visit itself. The horizontal-only shake in X3GravityReaction matches the eight tested receiver rows. A naturally bound axis-bit case remains unconfirmed.
- The existing response three and five notes cover separate actors. The eight targets do not exhaust nonzero bytes in the receiver tables. Those bytes alone do not establish that a live actor can be bound and dispatch mode six.
