# X3 — Spinning Blade pair, reversal and final movement

$01:A08F (headerless file offset $00A08F). Ordinary ID $0A selects $01:A035 from $00:F826. The initialization, direction helpers and sibling allocation are in x3-service-018ca4. This continuation completes setup and follows both blades through motion, hit and release. D is the current weapon record, DBR $06. The two entries for phases $00 and $02 of active motion both point to $01:A109. Passing horizontal speed zero changes the phase but keeps the same equation.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Blade D | +$02 | 1 | Active byte offset zero, then two at the exact horizontal zero crossing. | `01:A100`, `01:A12D`, `01:A12F` |
| Blade D | +$0B | 1 | Primary zero or vertical sibling one. | `01:A0B3`, `01:A182` |
| Blade D | +$0E | 1 | Prior camera result, sampled after the signed movement call. | `01:A13F`, `01:A14C` |
| Blade D | +$11 | 1 | High bit selects the vertical clamp. High pair feeds hit effects. | `01:A10F`, `01:A164` |
| Blade D | +$1A | 4 | Horizontal and upward speeds, signed in 1/256 pixels. The vertical clamp applies to the stored word. | `01:A109`, `01:A116`, `01:A125`, `01:A127` |
| Blade D | +$20 | 2 | Collision rectangle pointer in DBR $06. | `01:A0AC` |
| Blade D | +$31 | 2 | Per-image transfer directory offset. | `01:A0B1` |
| Low WRAM | $0A82 | 1 | Count consulted once before the three calls, increased only on successful effect allocations. | `01:A158`, `01:A16D`, `01:A177` |
| Low WRAM | $0A0D | 1 | One active-weapon count per successfully spawned blade. | `01:A184` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:A092` | `2B 80 01` | encoded | `01:802B` | `01:A091` | Queue the spawn command. |
| `01:A0BB` | `A2 BC 04` | encoded | `04:BCA2` | `01:A0BA` | Primary transfer request. |
| `01:A0BF` | `36 D6 02` | encoded | `02:D636` | `01:A0BE` | Initial area test. |
| `01:A10A` | `C2 D7 02` | encoded | `02:D7C2` | `01:A109` | Signed acceleration and position. |
| `01:A149` | `4A B9 04` | encoded | `04:B94A` | `01:A148` | Animation update. |
| `01:A14D` | `36 D6 02` | encoded | `02:D636` | `01:A14C` | Post-movement area test. |
| `01:A155` | `E0 D6 04` | encoded | `04:D6E0` | `01:A154` | Common impact effect. |
| `01:A16E` | `A8 D9 02` | encoded | `02:D9A8` | `01:A16D` | First fragment request. |
| `01:A174` | `A8 D9 02` | encoded | `02:D9A8` | `01:A173` | Second fragment request. |
| `01:A178` | `A8 D9 02` | encoded | `02:D9A8` | `01:A177` | Third fragment request. |
| `01:A17F` | `2B 80 01` | encoded | `01:802B` | `01:A17E` | Cleanup command. |
| `01:A188` | `33 D9 02` | encoded | `02:D933` | `01:A187` | Release the weapon slot. |
| `01:A105` | `09 A1` | `01` | `01:A109` | `01:A102` | Initial motion. |
| `01:A107` | `09 A1` | `01` | `01:A109` | `01:A102` | Same motion after the turn. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:A08F

Post-acceleration command

```asm
; Source    M   X   Instruction       Interpretation
01:A08F   8   8   LDA #$3F          ; Both subtypes send $3F. Each request gets its own queue word.
01:A091   8   8   JSL $01802B       ; The command routine preserves widths. Continue through the speed stores at $A095..A0A7 in x3-service-018ca4.
```

### 01:A0A9

Install collision and transfer records

```asm
; Source    M   X   Instruction       Interpretation
01:A0A9  16   8   LDA #$B9BC        ; Both use the bank-$06 rectangle at $B9BC with half-extents 13 and 10.
01:A0AC  16   8   STA $20
01:A0AE  16   8   LDA #$E0E4        ; The transfer reader resolves this offset in bank $05.
01:A0B1  16   8   STA $31
01:A0B3  16   8   LDA $0B
01:A0B5  16   8   AND #$00FF        ; Ignore the adjacent byte in the subtype load. The vertical sibling skips only this direct transfer request.
01:A0B8  16   8   BNE $01:A0BE
01:A0BA  16   8   JSL $04BCA2
01:A0BE  16   8   JML $02D636       ; Long jump to common visibility and submission.
```

### 01:A100

Dispatch active blade by phase

```asm
; Source    M   X   Instruction       Interpretation
01:A100   8   8   LDX $02           ; Both valid offsets lead to the same signed acceleration call.
01:A102   8   8   JMP ($A105,X)
```

### 01:A109

Integrate both axes, then cap stored downward speed

```asm
; Source    M   X   Instruction       Interpretation
01:A109   8   8   JSL $02D7C2       ; Sign-extend +$1E and +$1F and subtract each from the corresponding velocity. Integrate the resulting velocities before the clamp.
01:A10D   8   8   REP #$20
01:A10F  16   8   BIT $10           ; With M16, BIT tests bit seven of +$11 via N.
01:A111  16   8   BMI $01:A11E
01:A113  16   8   LDA #$FF40        ; For the lower blade cap upward-positive velocity at −192. On update 13 the position already used −208.
01:A116  16   8   CMP $1C
01:A118  16   8   BMI $01:A127      ; BMI skips the store when $FF40 minus velocity is negative.
01:A11A  16   8   STA $1C
01:A11C  16   8   BRA $01:A127
```

### 01:A11E

Upper blade counterpart

```asm
; Source    M   X   Instruction       Interpretation
01:A11E  16   8   LDA #$00C0        ; BPL skips the store while signed upward speed is at most 192 in this range.
01:A121  16   8   CMP $1C
01:A123  16   8   BPL $01:A127
01:A125  16   8   STA $1C
```

### 01:A127

Record the zero crossing

```asm
; Source    M   X   Instruction       Interpretation
01:A127  16   8   LDA $1A           ; The exact launch sequence reaches zero on movement visit 32.
01:A129  16   8   BNE $01:A131
01:A12B  16   8   SEP #$20
01:A12D   8   8   INC $02           ; Advance the phase byte by two, once. Launch +$38 remains 30 throughout the tested trajectories.
01:A12F   8   8   INC $02
01:A131   8   8   BRA $01:A13D      ; The horizontal nonzero branch reaches the same BRA with M16.
```

### 01:A13D

Read the previous visibility after motion

```asm
; Source    M   X   Instruction       Interpretation
01:A13D  16   8   SEP #$20          ; The zero-crossing visit arrives M8, the other trajectories M16.
01:A13F   8   8   LDA $0E
01:A141   8   8   BNE $01:A148
01:A143   8   8   LDA #$0A          ; One more integration already occurred. Defer counters and release until the next weapon dispatch.
01:A145   8   8   STA $01
01:A147   8   8   RTL
```

### 01:A148

Advance pose and publish visibility

```asm
; Source    M   X   Instruction       Interpretation
01:A148   8   8   JSL $04B94A       ; The camera tail updates +$0E for the next visit.
01:A14C   8   8   JML $02D636
```

### 01:A150

Shared hit states $04, $06 and $08

```asm
; Source    M   X   Instruction       Interpretation
01:A150   8   8   LDA #$0A          ; Enter cleanup mode at once. The sibling follows its own dispatch.
01:A152   8   8   STA $01
01:A154   8   8   JSL $04D6E0       ; Issue the common hit effect before consulting the fragment count.
01:A158   8   8   LDA $0A82
01:A15B   8   8   CMP #$0A
01:A15D   8   8   BPL $01:A17B      ; BPL after subtracting ten rejects ordinary counts ten and above. It tests N, so the rule is range-dependent.
01:A15F   8   8   LDA #$04
01:A161   8   8   STA $0000         ; Pass priority four and the two orientation bits through scratch.
01:A164   8   8   LDA $11
01:A166   8   8   AND #$C0
01:A168   8   8   STA $0001
01:A16B   8   8   LDA #$01
01:A16D   8   8   JSL $02D9A8       ; The first call attempts effect $37, parameter one.
01:A171   8   8   LDA #$02
01:A173   8   8   JSL $02D9A8       ; Two further requests use parameter two on successful allocation.
01:A177   8   8   JSL $02D9A8       ; No new count check. At nine entries all three can be admitted, reaching twelve.
01:A17B   8   8   RTL
```

### 01:A17C

Release one blade

```asm
; Source    M   X   Instruction       Interpretation
01:A17C   8   8   LDA #$39          ; Send command $39 on cleanup.
01:A17E   8   8   JSL $01802B
01:A182   8   8   STZ $0B           ; Clear the subtype and decrement the player weapon count before the shared slot reset.
01:A184   8   8   DEC $0A0D
01:A187   8   8   JML $02D933
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-service-018ca4.md`
- `docs/parity/native-code/x3/x3-service-04bca2.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-13.md`
- `docs/parity/native-code/x3/x3-actor-earth-commander.md`
- `XSharp/Engine/Entities/Weapons/X3SpinningBladeWeapon.cs`
- `XSharp/Engine/NativeSpinningBlade.cs`
- `XSharp.Tests/SpinningBladeTests.cs`

## Open questions

- Regression. test_x3_bank01_successors uses Shot with and without Right on the original stage $01 floor. It runs both records in the launch pass and holds the camera fixed for the weapon-only tail. Both reverse after 32 steps. Left launch loses visibility on 85, requests release on 86 and clears both slots on 87. Right launch reaches the same milestones at 101, 102 and 103. A full sibling pool is a separate injected control.
- A supplied Earth Commander overlap selects mode six. It tests the fragment threshold at 9 and 10 and zero, one, two or three available fragment records. On failure of the second call, the last attempt receives one and also fails. Determine whether another caller ever reaches the decrement fragment at $01:A133. The normal two-word directory has no such entry.
- The tested motion and image sequence agree with X3SpinningBladeWeapon.Sample before visibility loss. OnThink checks the camera before incrementing age. The ROM performs another step on the first dispatch with +$0E already zero. Measure managed release, the $39 cleanup command and the final hit window together before inferring a gameplay difference.
