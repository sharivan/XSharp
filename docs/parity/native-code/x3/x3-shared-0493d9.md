# X3 — Surface jump from fall, delayed launch and the first vertical step

$04:93D9 (headerless file offset $0213D9). In the stage 04 pool at X=2664 the unmodified foreground reads material $0E at Y=960..975. With no ground or wall latch, a fresh Jump on action $08/00 selects $48 for initial integer Y=944..975 inclusive. The new action initializes on the next dispatch. It uses two visits to prepare the ordinary jump and only the following visit changes Y.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player at D=$09D8 | +$02 | 1 | Action. The fall selector writes $48, which hands off to jump $06 after two visits. | `04:823F`, `04:A8C5`, `04:93F8` |
| Player at D=$09D8 | +$03 | 1 | Byte latch initialized by the first $48 visit. | `04:93D9`, `04:93DD` |
| Player at D=$09D8 | +$3C | 1 | Separate branch to the direct jump helper. Zero enters the surface test. | `04:8564`, `04:8568` |
| Player at D=$09D8 | +$4E | 1 | Two-visit countdown. At the ends of the two updates the values are 1 and 0. | `04:93E5`, `04:93F2` |
| Player at D=$09D8 | +$55 | 1 | Dash marker cleared on the expiration path. | `04:93F6` |
| Player at D=$09D8 | +$6F | 1 | Byte offset for the preparation pose. | `04:93ED` |
| Player at D=$09D8 | +$C2 | 1 | Set only bit 0, shared with ordinary grounded jump and cling paths. | `04:93E1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:8293` | `D9 93` | `04` | `04:93D9` | `04:8241` | Program-bank word $824B+$48. |
| `04:8569` | `FE A6` | `04` | `04:A6FE` | `04:8568` | Direct jump bypass. |
| `04:856C` | `0F A3` | `04` | `04:A30F` | `04:856B` | Two material samples in x3-service-04c988. |
| `04:8571` | `C1 A8` | `04` | `04:A8C1` | `04:8570` | Select $48. |
| `04:A8C6` | `00 B9` | `04` | `04:B900` | `04:A8C5` | Set action and clear phase. |
| `04:93E8` | `3C A6` | `04` | `04:A63C` | `04:93E7` | Current assembly. |
| `04:93F0` | `F4 B8` | `04` | `04:B8F4` | `04:93EF` | Initialize animation. |
| `04:93F9` | `FE A6` | `04` | `04:A6FE` | `04:93F8` | Ground-jump setup shared with other states. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:8564

After the wall and headroom tests

```asm
; Source    M   X   Instruction       Interpretation
04:8564   8   8   LDA $3C           ; With D=$09D8, DBR=$06, M=X=8, this fall path follows the fresh Jump check and an unsuccessful side sample.
04:8566   8   8   BEQ $04:856B
04:8568   8   8   JMP $A6FE         ; A nonzero +$3C takes the ordinary jump path before either material sample.
```

### 04:856B

Test the material only when +$3C is zero

```asm
; Source    M   X   Instruction       Interpretation
04:856B   8   8   JSR $A30F         ; The helper returns Z set for exact $0E at either Y+16 or Y, using the same X.
04:856E   8   8   BNE $04:8573      ; An unsuccessful second test returns to fall control.
04:8570   8   8   JMP $A8C1         ; Tail into the action $48 setter. This ends the action call before running the new pose.
```

### 04:A8C1

Commit the next action

```asm
; Source    M   X   Instruction       Interpretation
04:A8C1   8   8   SEP #$30          ; Force byte widths and install $48 with phase zero through $04:B900.
04:A8C3   8   8   LDA #$48
04:A8C5   8   8   JMP $B900
```

### 04:823F

Next player dispatch

```asm
; Source    M   X   Instruction       Interpretation
04:823F   8   8   LDX $02           ; Use current +$02 as an even byte offset. The JSR stacks $8243 for the action return.
04:8241   8   8   JSR ($824B,X)
```

### 04:93D9

Action $48. Setup on t=1 and expiration on t=2

```asm
; Source    M   X   Instruction       Interpretation
04:93D9   8   8   LDX $03           ; Read phase as a byte. Any nonzero phase skips initialization.
04:93DB   8   8   BNE $04:93F2
04:93DD   8   8   INC $03           ; Use phase 1 as a latch. There is no even-offset phase table here.
04:93DF   8   8   LDA #$01
04:93E1   8   8   TSB $C2           ; Set +$C2 bit 0 without disturbing other bits.
04:93E3   8   8   LDA #$02
04:93E5   8   8   STA $4E           ; Set two before the first decrement in this same visit.
04:93E7   8   8   JSR $A63C         ; Install current body and assembly.
04:93EA   8   8   LDA #$0A
04:93EC   8   8   CLC
04:93ED   8   8   ADC $6F           ; With C cleared, byte A becomes $0A plus +$6F. The control uses $50 for a result of $5A.
04:93EF   8   8   JSR $B8F4         ; Initialize the script. Neither visit waits for an animation end marker.
04:93F2   8   8   DEC $4E           ; The first DEC gives 1, the next gives zero. A supplied nonzero phase with an empty timer would wrap.
04:93F4   8   8   BNE $04:93FB
04:93F6   8   8   STZ $55           ; Clear the dash marker immediately before the jump. Any previous dash request is absent at $04:A70A.
04:93F8   8   8   JMP $A6FE         ; The ordinary $04:A6FE setup installs action $06, +$2F=$08, VX cap $0178 and native VY $0553. The next dispatch checks held Jump.
```

### 04:93FB

Wait return

```asm
; Source    M   X   Instruction       Interpretation
04:93FB   8   8   RTS               ; No launch or displacement on the first visit.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-player-states.md`
- `docs/parity/native-code/x3/x3-service-04c988.md`
- `docs/parity/native-code/x3/x3-service-04a6fe.md`
- `docs/parity/native-code/x3/x3-service-04a63c.md`
- `docs/parity/native-code/x3/x3-shared-04c469.md`
- `docs/parity/native-code/x3/x3-pool-f527-0c.md`
- `docs/parity/native-code/x3/x3-vertical-dash.md`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp/Engine/Collision/SpriteCollider.cs`
- `XSharp/Engine/Entities/PlayerWaterEffects.cs`

## Open questions

- Regression. test_x3_player_actions.surface_jump starts from fall $08/00, X=2664 and camera (2560,832). Each visit runs $00:D957 with all other slots initially clear. At t=0 supply a fresh Jump. With Jump held, Y stays unchanged through t=2. At t=3..6 the four upward steps are 1299, 1235, 1171 and 1107 subpixels. With only a one-visit pulse, t=2 still prepares the impulse, then t=3 returns to fall and moves down by 64 subpixels. The checks include no press and both outer boundaries at 943 and 976.
- The jump predicate is independent of splash timing, dynamic color math and the later terrain gravity store. For example the Y=943 fall misses both probes but still has gravity $21 available for the next visit. The dry Y=912 control retains $40. No client should infer an accepted jump from the water gravity byte alone.
- Player.cs combines TouchingWaterSurface and ground admission before GroundJumpPhysics. The native fall route has its own action and a fresh-press interval. Compare first integration and early release independently from collision-box coverage. Other X3 states can also call the material helper and are outside this replay. These ROM addresses and selector timings have not been transferred to X1 or X2.
