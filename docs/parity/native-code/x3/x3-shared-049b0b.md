# X3 — Airborne second arm shot after the emission check

$04:9B0B (headerless file offset $021B0B). Action $50, D=$09D8, DBR $06. M8 and usually X8. Reach $04:9B0B from the bit-6 test at $04:9AF2, the failed word scan at $04:9AF8 with X16, or a successful allocation followed by SEP #$10 at $04:9B09. The instruction boundaries in this tail agree for both index widths. The listing shows the ordinary X8 case. Neither an exhausted scan nor a successful shot bypasses this visit's animation and movement decision.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player at D | +$0F | 1 | Current animation flags. Negative means finish without advancing the sequence. | `04:9B0B` |
| Player at D | +$87 | 1 | Set mask $04 when the airborne sequence finishes. | `04:9B11` |
| Player at D | +$1C | 2 | Signed vertical speed. Positive means upward. | `04:9B20`, `04:9B24` |
| Player at D | +$5F | 2 | Vertical limit compared before acceleration. | `04:9B1E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:99FD` | `2E 9B` | `04` | `04:9B2E` | `04:99F6` | Third substate, offset $04. |
| `04:9B14` | `F7 9C` | `04` | `04:9CF7` | `04:9B13` | Clear the action lock. |
| `04:9B17` | `5B A7` | `04` | `04:A75B` | `04:9B16` | Select fall. |
| `04:9B1A` | `FB B8` | `04` | `04:B8FB` | `04:9B19` | Advance the pose. |
| `04:9B29` | `6C B8` | `04` | `04:B86C` | `04:9B28` | Integrate movement. |
| `04:9B2C` | `40 B5` | `04` | `04:B540` | `04:9B2B` | Apply the extra horizontal term. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:9B0B

Test completion before advancing the pose. Negative current flags take the immediate fall exit.

```asm
; Source    M   X   Instruction       Interpretation
04:9B0B   8   8   LDA $0F           ; Reload the pose flags. Do not reuse N from the allocator or weapon initializer.
04:9B0D   8   8   BPL $04:9B19      ; If bit 7 is clear, advance the pose even when the allocator just failed.
04:9B0F   8   8   LDA #$04
04:9B11   8   8   TSB $87           ; OR $04 into +$87, preserving other bits.
04:9B13   8   8   JSR $9CF7         ; Clear bit 0 of +$7E through $04:9CF7.
04:9B16   8   8   JMP $A75B         ; $04:A75B sets M8/X8, selects action $08 with substate zero and sets +$2F to 8. No movement through this branch.
```

### 04:9B19

Ongoing animation, downward clamp, movement and extra horizontal displacement.

```asm
; Source    M   X   Instruction       Interpretation
04:9B19   8   8   JSR $B8FB         ; $04:B8FB wraps the pose advance. The index width survives the call.
04:9B1C   8   8   REP #$20          ; Widen A only.
04:9B1E  16   8   LDA $5F           ; Read the vertical limit. The stage 01 path uses $FA80, or -1408 in units of 1/256 pixel.
04:9B20  16   8   CMP $1C
04:9B22  16   8   BMI $04:9B26      ; Skip replacement on N from limit minus velocity. This is a wrapped subtraction, including at a difference of $8000.
04:9B24  16   8   STA $1C           ; Clamp before the unsigned $40 acceleration step. $02:D6F8 can take $FA80 to $FA40 and then displace Y.
04:9B26  16   8   SEP #$20          ; Narrow A only. X remains wide on the failed allocation path.
04:9B28   8   8   JSR $B86C         ; $04:B86C invokes $02:D6F8 to update velocities and positions.
04:9B2B   8   8   JMP $B540         ; $04:B540 adds the signed +$79 term into the horizontal coordinate before returning to $04:8244.
```

### 04:9B2E

Substate offset $04, isolated dispatch only.

```asm
; Source    M   X   Instruction       Interpretation
04:9B2E   8   8   RTS               ; Immediate return. The jump scenarios exercised $00 and $02 in gameplay.
```

### 04:99F6

Dispatcher operand retained to verify the previously unlisted third destination.

```asm
; Source    M   X   Instruction       Interpretation
04:99F6   8   8   JMP ($99F9,X)     ; Read a word at $04:99F9 plus the even offset from +$03. Earlier offsets are listed in x3-shared-049c31.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-049c31.md`
- `docs/parity/native-code/x3/x3-service-04ad76.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-01.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-03.md`
- `XSharp/Engine/Players/SnesArmFiringControl.cs`
- `XSharp/Engine/Entities/PlayerArmFiring.cs`
- `XSharp/Engine/PlayerArmBuster.cs`
- `XSharp.Tests/PlayerArmFiringTests.cs`

## Open questions

- Regression. test_x3_arm_secondary uses stage $01 checkpoint 1, t0 on the first gameplay visit after READY. Give X the arm upgrade at t40 and hold Shot for t40..180. t188 creates four $1D records and leaves the second tier at one. No later positioning edits. Hold Jump from t221 and press Shot once at t225. The t232 flags $43 permit a second shot at t233. The first free slot is $11D8, ID $01, pose $92 at (2904,1430). Support sampled at t237 transfers action $50 to $4C at t238. The preserved offset five resumes at $CE02 with 15 visits at t239.
- Open air control. Walk right t221..410, pause t411..420, hold Jump from t421 and press Shot once at t433. The same marker emits at t441 at (3178,1382). The t454 flags $86 finish on t455 with Y 1400+160/256 unchanged. The fall integrates on t456 and the floor is sampled at t465.
- Capacity controls at t233. Duplicate the fourth live $1D record into the remaining slots and adjust the count, or set only their mode bytes. One vacancy at $12D8 is enough. With all nine words occupied, $02:D8C4 returns failure and X16 survives to $04:B3C1. Both widths then become 8. The failed branch preserves +$8F and leaves +$A5 bit 3 clear. Clearing the five synthetic modes on t234 does not retry the marker. A new Shot at t257 fires from the ground at t266. This does not establish all nine records arising from the tested inputs.
- XSharp SnesArmFiringControl.Step checks canEmit and the pose flags before advancing. PlayerArmFiring consumes stock only after FireX3StoredArmShot succeeds. Distinguish the capacity of the native word scan from managed entity limits. X2 uses different selectors and staging. Compare test_x2_bank08_arm_shaft separately from the X3 tunnel.
