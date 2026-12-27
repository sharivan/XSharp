# X3 — Wall Hyper Charge restores the limit even after a failed launch

$04:AE9B (headerless file offset $022E9B). Player D=$09D8, DBR=$06, byte A and indexes. The second stock clears before either wall allocator. A count rejection, busy-shot gate or full pool still reaches the same limit reload and request $05. Successful ID $1D and $03 initializers call the resource helper later in the weapon pass despite the player-side debit bypass in x3-hyper-charge.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player D=$09D8 | +$02 | 1 | Action. $10 and $12 give distinct count checks. | `04:AE7D` |
| Player D=$09D8 | +$33 | 1 | Equipped weapon ID. Right shift selects the limit byte. | `04:AE9B` |
| Player D=$09D8 | +$59 | 1 | Request 6 for the first, 2 or 8 for the second in these controls. Cleared on both allocator outcomes. | `04:AB17`, `04:AE73` |
| Player D=$09D8 | +$67 | 1 | Temporary count limit, distinct from the nine physical slots. | `04:AE7B`, `04:AEA2` |
| Player D=$09D8 | +$8E | 2 | Independent byte stocks. The two STZ sites each precede allocation. | `04:AB1D`, `04:AE6A`, `04:AE77` |
| Player D=$09D8 | +$AC | 1 | Bit 3 selects the debit bypass, bit 5 blocks refire and bit 7 gates palette cleanup. | `04:AE85`, `04:AE90`, `04:AE99`, `04:AD8A` |
| Player D=$09D8 | +$B7 | 1 | Optional stock tested independently of +$AC bit 7. | `04:AD8E` |
| Player D=$09D8 | +$5A | 2 | Two palette bytes cleared together on the unguarded path. | `04:AD92`, `04:AD94` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:AB22` | `2B 80 01` | encoded | `01:802B` | `04:AB21` | First stock command before the launch. |
| `04:AE8A` | `07 A4` | `04` | `04:A407` | `04:AE89` | Wall-kick launcher. |
| `04:AE95` | `2F A3` | `04` | `04:A32F` | `04:AE94` | Slide launcher. |
| `04:AEA7` | `2B 80 01` | encoded | `01:802B` | `04:AEA6` | Second stock command after the launch attempt. |
| `04:AEAB` | `88 AD` | `04` | `04:AD88` | `04:AEAA` | Conditional palette refresh. |
| `04:AD97` | `D6 B6` | `04` | `04:B6D6` | `04:AD96` | Read the selected palette. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:B333` | `033333` | `04:AE6C` | 2 | 1 | 1 | 2 | Operand `06:B332`, first byte index 1. Two tested nonzero second-stock request bytes. |
| `06:B380` | `033380` | `04:AE9F` | 1 | 1 | 1 | 1 | Limit reload for weapon byte 00. |
| `06:B389` | `033389` | `04:AE9F` | 1 | 1 | 1 | 1 | Operand `06:B380`, first byte index 9. Limit reload for weapon byte 12. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:AB15

Connect the first-stock side of x3-hyper-charge to the player pass.

```asm
; Source    M   X   Instruction       Interpretation
04:AB15   8   8   LDA #$06
04:AB17   8   8   STA $59           ; Queue request 6 at +$59 after the action classifier returns Z=1 and V=1 for $10 or $12.
04:AB19   8   8   LDA #$08
04:AB1B   8   8   STA $A9
04:AB1D   8   8   STZ $8E           ; Invalidate stock one immediately. The downstream $02:D8C4 word search has not run yet.
04:AB1F   8   8   LDA #$05
04:AB21   8   8   JSL $01802B       ; Issue request $05 before the first launch attempt.
04:AB25   8   8   BRA $04:AB38      ; Store phase 4 at +$BE. The remaining second stock keeps that phase active.
```

### 04:AE6A

On the fresh second press with X as pilot, index by the surviving byte.

```asm
; Source    M   X   Instruction       Interpretation
04:AE6A   8   8   LDX $8F           ; Earlier gates in $AE38 require a nonzero second stock and no first stock or request.
04:AE6C   8   8   LDA $B332,X       ; Read $02 for stock 1 or $08 for stock 2. The character override at $AE71 is outside these controls.
04:AE6F   8   8   BRA $04:AE73
```

### 04:AE73

Begin the second launch. The action byte and selected weapon can each be $12 independently.

```asm
; Source    M   X   Instruction       Interpretation
04:AE73   8   8   STA $59           ; Store one request without retaining a retry token.
04:AE75   8   8   STZ $A9
04:AE77   8   8   STZ $8F           ; Clear stock two before setting the temporary count limit.
04:AE79   8   8   LDA #$05
04:AE7B   8   8   STA $67           ; Both wall paths start with +$67=5.
04:AE7D   8   8   LDA $02
04:AE7F   8   8   CMP #$12
04:AE81   8   8   BEQ $04:AE8E      ; Action $12 takes the slide launcher with selector $1F.
04:AE83   8   8   LDA #$08
04:AE85   8   8   TSB $AC
04:AE87   8   8   LDA #$22
04:AE89   8   8   JSR $A407         ; Action $10 supplies $22. $A416 rejects +$35 >= 5 even if a physical slot is free.
04:AE8C   8   8   BRA $04:AE97      ; No carry or zero test after the launcher.
```

### 04:AE8E

Wall slide and common post-attempt block.

```asm
; Source    M   X   Instruction       Interpretation
04:AE8E   8   8   LDA #$08
04:AE90   8   8   TSB $AC           ; Set +$AC bit 3, bypassing the in-builder debit at $A52F.
04:AE92   8   8   LDA #$1F
04:AE94   8   8   JSR $A32F         ; For weapon 0 or $12, nonzero +$59 takes $A344 past the count comparison. The busy and allocator gates remain.
04:AE97   8   8   LDA #$20
04:AE99   8   8   TSB $AC           ; Set bit 5 after either launcher. TSB sets Z from the previous bit and the next load replaces Z.
```

### 04:AE9B

Reset the limit and issue the same command after success or rejection.

```asm
; Source    M   X   Instruction       Interpretation
04:AE9B   8   8   LDA $33           ; Read weapon +$33 independently of action +$02.
04:AE9D   8   8   LSR A             ; Divide the byte by two. The tested weapons 0 and $12 both leave C clear here.
04:AE9E   8   8   TAX
04:AE9F   8   8   LDA $B380,X       ; DBR=$06. X=0 and 9 both load 3. These controls do not establish the entire table length.
04:AEA2   8   8   STA $67           ; Replace +$67 even when the launcher already reloaded it or returned early.
04:AEA4   8   8   LDA #$05
04:AEA6   8   8   JSL $01802B       ; Pass A=$05 on all tested capacity outcomes. No sound playback is modeled.
04:AEAA   8   8   JMP $AD88         ; Tail jump into the common palette cleanup with X still the weapon index.
```

### 04:AD88

Complete the specific byte-index return for this tail.

```asm
; Source    M   X   Instruction       Interpretation
04:AD88   8   8   PHX
04:AD89   8   8   PHP
04:AD8A   8   8   LDA $AC
04:AD8C   8   8   BMI $04:AD99      ; Negative +$AC preserves both palette bytes.
04:AD8E   8   8   LDA $B7
04:AD90   8   8   BNE $04:AD99      ; An extra stock also preserves them, even with the sign bit clear.
04:AD92   8   8   STZ $5B
04:AD94   8   8   STZ $5A
04:AD96   8   8   JSR $B6D6         ; Only the remaining path clears +$5B and +$5A and invokes the palette reader.
04:AD99   8   8   PLP               ; Recover caller status before the matching byte PLX.
```

### 04:AD9A

Return to the stored-shot dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
04:AD9A   8   8   PLX               ; PLX sets N/Z from the restored X. The tested tail returns M8/X8 and D unchanged.
04:AD9B   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-hyper-charge.md`
- `docs/parity/native-code/x3/x3-shared-04a873.md`
- `docs/parity/native-code/x3/x3-service-04a32f.md`
- `docs/parity/native-code/x3/x3-service-04a407.md`
- `docs/parity/native-code/x3/x3-service-04ad76.md`
- `docs/parity/native-code/x3/x3-service-04b6d6.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-1d.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-03.md`
- `XSharp/Engine/Entities/PlayerX3HyperCharge.cs`
- `XSharp/Engine/Entities/PlayerBusterCharge.cs`
- `XSharp/Engine/Entities/PlayerArmFiring.cs`
- `XSharp/Engine/NativeHyperCharge.cs`
- `XSharp/Engine/PlayerArmBuster.cs`
- `XSharp.Tests/PlayerWallArmFiringTests.cs`

## Open questions

- Regression. test_x3_wall_hyper.py supplies wall state and Shot edges on t1, t3 and t5. It runs $04:8000 before $00:DB9F. On acceptance $01:C102 and $01:8FB4 call $04:A556 with A=0 for the core and second shot respectively. Each costs $0400, or $0200 with both discount bits. At t3 the phase check precedes the second press and still sees stock two. Phase 2 returns at t4. A nonzero live count +$7D precludes a fresh pair at t5.
- With all nine slots reserved at t1 only, the first stock vanishes with no debit. The second shot still launches on t3. Reserving the five remaining slots on t3 only discards stock two without debit. One free slot at t1 permits the core but no orbiters. Sustained exhaustion from t1 rejects both, so +$7D stays zero and t5 can try another pair. Synthetic reservations use occupied words with inactive low bytes. Single-visit controls also use active low bytes removed before the weapon pass.
- The historical .NET control in native_x3_wall_hyper.py uses the real player weapon input and original slot pool. EmitNativeArmShot calls ConsumeStored and SpendHyperShot together only after successful emission. In full1 both stocks persist through t6. In full3 the second persists and fires at t5 after release. Open, discounted and one-free controls match for phase, stocks, primary creation counts and remaining energy. The managed test omits projectile updates and terrain motion. No complete stage or orb lifetime parity follows.
