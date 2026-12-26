# X3 — Player action $72, charged Triad markers and the shared equipment triplet

$04:A6BF (headerless file offset $0226BF). This completes the X branch of $04:A68A and connects it to the charged Triad Thunder action table. The same three equipment records change for both X body assemblies. $04:A2B3 handles an immediate entry and a deferred airborne entry. No weapon data or artwork is needed for these timing checks.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player DP | +$02 | 1 | Current action, $72 during the cast. | `04:823F` |
| Player DP | +$03 | 1 | Substate 0, 2 or 4. | `04:A2B3`, `04:A2C8`, `04:A2D6`, `04:A2E9` |
| Player DP | +$0F | 1 | Bit 7 requests the idle transition. Field and side actors separately sample bits 5 and 6. | `04:A305` |
| Player DP | +$3C | 1 | Nonzero interrupts the air wait before floor classification. | `04:A2DA` |
| Player DP | +$5E | 1 | Contact snapshot from earlier publication. Bit 2 means floor. | `04:A2C0`, `04:A2E1` |
| Player DP | +$64 | 1 | Terrain check gate reset on the first action visit. | `04:A2BE` |
| Player DP | +$1C | 2 | Previous vertical speed subjected to the $FA80 floor before gravity. | `04:A2F2`, `04:A2F6` |
| Equipment $0AE8 | +$10 | 1 | Shared assembly base $35, ordinary X uses $5D. | `04:A6C1` |
| Equipment $0AE8 | +$01 | 1 | Cleared for X. The separate nonzero +$B6 branch writes $FF. | `04:A6CA` |
| Equipment $0B08 | +$10 | 1 | Shared assembly base $35, ordinary X uses $5D. | `04:A6C4` |
| Equipment $0B08 | +$01 | 1 | Cleared for X. The separate nonzero +$B6 branch writes $FF. | `04:A6CD` |
| Equipment $0B28 | +$10 | 1 | Shared assembly base $35, ordinary X uses $5D. | `04:A6C7` |
| Equipment $0B28 | +$01 | 1 | Cleared for X. The separate nonzero +$B6 branch writes $FF. | `04:A6D0` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:82BD` | `B3 A2` | `04` | `04:A2B3` | `04:8241` | Even action $72 indexes this bank-$04 word. |
| `04:A2B8` | `BE A2` | `04` | `04:A2BE` | `04:A2B5` | 00 classify the first contact. |
| `04:A2BA` | `DA A2` | `04` | `04:A2DA` | `04:A2B5` | 02 wait in the air. |
| `04:A2BC` | `05 A3` | `04` | `04:A305` | `04:A2B5` | 04 inspect the current marker, then tick. |
| `04:A2CD` | `F4 B8` | `04` | `04:B8F4` | `04:A2CC` | Select air script 57. |
| `04:A2D2` | `72 AF` | `04` | `04:AF72` | `04:A2D1` | Tail into motion setup. |
| `04:A2DF` | `5B A7` | `04` | `04:A75B` | `04:A2DE` | Return to falling. |
| `04:A2FB` | `6C B8` | `04` | `04:B86C` | `04:A2FA` | Integrate with acceleration. |
| `04:A2FE` | `8A A6` | `04` | `04:A68A` | `04:A2FD` | Select special assemblies and equipment. |
| `04:A303` | `F4 B8` | `04` | `04:B8F4` | `04:A302` | Load the grounded script. |
| `04:A30A` | `EA A6` | `04` | `04:A6EA` | `04:A309` | Request idle. |
| `04:A30D` | `FB B8` | `04` | `04:B8FB` | `04:A30C` | Advance the script. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:823F

Player dispatch edge

```asm
; Source    M   X   Instruction       Interpretation
04:823F   8   8   LDX $02           ; D=$09D8, DBR=$06, M=X=8. The previous action has already passed the charged launcher and deferred request $06 through $04:A600.
04:8241   8   8   JSR ($824B,X)     ; The new action does not run until this dispatch is visited again.
```

### 04:A2B3

Charged Triad player branch

```asm
; Source    M   X   Instruction       Interpretation
04:A2B3   8   8   LDX $03           ; Use +$03 as another raw byte offset.
04:A2B5   8   8   JMP ($A2B8,X)
```

### 04:A2BE

Classify initial contact

```asm
; Source    M   X   Instruction       Interpretation
04:A2BE   8   8   STZ $64           ; Allow the late player terrain check again.
04:A2C0   8   8   LDA $5E
04:A2C2   8   8   BIT #$04          ; Test only floor bit 2. The wind check belongs to the later wait.
04:A2C4   8   8   BNE $04:A2D4
04:A2C6   8   8   LDA #$02
04:A2C8   8   8   STA $03
04:A2CA   8   8   LDA #$57          ; Set the falling selector without consuming an animation step here.
04:A2CC   8   8   JSR $B8F4
04:A2CF   8   8   LDX #$AE
04:A2D1   8   8   JMP $AF72         ; $06:B272+$AE gives zero X and Y speeds and gravity byte $40.
```

### 04:A2D4

On the floor at entry

```asm
; Source    M   X   Instruction       Interpretation
04:A2D4   8   8   LDA #$04          ; Select phase 04 and execute it immediately.
04:A2D6   8   8   STA $03
04:A2D8   8   8   BRA $04:A2FD
```

### 04:A2DA

Airborne interruption

```asm
; Source    M   X   Instruction       Interpretation
04:A2DA   8   8   LDA $3C           ; An updraft takes precedence over a simultaneous newly published floor.
04:A2DC   8   8   BEQ $04:A2E1
04:A2DE   8   8   JMP $A75B         ; $A75B sets action 08 with substate zero and +$2F=8.
```

### 04:A2E1

Post-flight floor

```asm
; Source    M   X   Instruction       Interpretation
04:A2E1   8   8   LDA $5E           ; On floor, dispatch the same assembly and first animation tick as a grounded entry.
04:A2E3   8   8   BIT #$04
04:A2E5   8   8   BEQ $04:A2ED
04:A2E7   8   8   LDA #$04
04:A2E9   8   8   STA $03
04:A2EB   8   8   BRA $04:A2FD
```

### 04:A2ED

No floor

```asm
; Source    M   X   Instruction       Interpretation
04:A2ED   8   8   REP #$20
04:A2EF  16   8   LDA #$FA80        ; Y velocity uses negative for down. The bound is −1408 subpixels before applying gravity.
04:A2F2  16   8   CMP $1C
04:A2F4  16   8   BMI $04:A2F8      ; BMI follows the raw 16-bit subtraction. The normal falling range is safely inside the signed limits.
04:A2F6  16   8   STA $1C
04:A2F8  16   8   SEP #$20
04:A2FA   8   8   JMP $B86C         ; $02:D6F8 subtracts the acceleration byte before integrating. Final speed can reach −1472 per visit.
```

### 04:A2FD

Initialize the special pose then test the previous marker

```asm
; Source    M   X   Instruction       Interpretation
04:A2FD   8   8   JSR $A68A         ; $04:A68A selects the transfer pair and assembly, then for X writes all three +$10 values below.
04:A300   8   8   LDA #$22
04:A302   8   8   JSR $B8F4         ; With assembly $33 or $34, selector $22 resolves to $3F:D2B9. Its first duration is three.
04:A305   8   8   LDA $0F           ; A newly loaded negative marker will be seen here on the next visit.
04:A307   8   8   BPL $04:A30C
04:A309   8   8   JSR $A6EA         ; Reset the action word to zero. Ordinary assembly reinitialization is deferred to the next idle visit.
04:A30C   8   8   JMP $B8FB         ; The tick also runs on initial selection and after the idle request. The first remaining count is two.
```

### 04:A6BF

X equipment branch after $04:A6BD

```asm
; Source    M   X   Instruction       Interpretation
04:A6BF   8   8   LDA #$35          ; Helmet bit 0 in $1FD1 just selected X=$33 or $34. Both install $35 in each equipment record.
04:A6C1   8   8   STA $0AF8
04:A6C4   8   8   STA $0B18
04:A6C7   8   8   STA $0B38
04:A6CA   8   8   STZ $0AE9         ; Clear three byte markers. Adjacent fields survive. No piece ownership test in this tail.
04:A6CD   8   8   STZ $0B09
04:A6D0   8   8   STZ $0B29
04:A6D3   8   8   RTS               ; A=$35, N=Z=0 from LDA. STA and STZ preserve the other flags. D, DBR and widths are unchanged.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-service-04a407.md`
- `docs/parity/native-code/x3/x3-shared-04a873.md`
- `docs/parity/native-code/x3/x3-service-04a63c.md`
- `docs/parity/native-code/x3/x3-z-saber.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-12.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-0f.md`
- `docs/parity/native-code/x3/x3-terrain-motion.md`
- `docs/parity/native-code/x3/x3-checkpoint-loader.md`
- `docs/parity/x3-triad-thunder/README.md`
- `XSharp/Engine/Entities/PlayerTriadThunder.cs`
- `XSharp/Engine/Players/X3TriadCharged.cs`
- `XSharp/Engine/Entities/Weapons/X3TriadThunderWeapon.cs`
- `XSharp.Tests/TriadThunderPlayerTests.cs`
- `XSharpShared/Engine/Players/NativeWeaponEnergyCost.cs`

## Open questions

- Regression. test_x3_dispatch_boundaries.py runs a pending request $04, selection $06 at t0 via $00:D98B through $00:DA07 on stage 01 terrain, with the camera fixed and no enemies. $04:823F calls the live idle or falling launcher and $04:A600 installs action $72. Field $12 and both $0F sides initialize in the same slot scan. Ground markers $20, $40 and $80 first appear at t24, t84 and t210. Contact is enabled t25..210 with 24 shake requests eight visits apart. The action exits at t211, then the field retires at t212.
- Air regression. X at (2495,1342) reaches Y=1439 and publishes floor bit 2 at +$2B on t28. The player sees it at +$5E on t29. The markers, exit and retirement move later by 28 visits. The field and both sides follow the player action. In a separate direct action control, an updraft on the landing visit cancels phase 02 but does not independently cancel entry 00.
- XSharp. X3TriadCastPose.At and the grounded timing asserted by TriadThunderPlayerTests agree on those markers. Check the observation of Landed in X3TriadThunderWeapon.OnThink separately from Player.UpdateTriadCast. A floor bit in the CPU contact publisher and the later action read are distinct. Damage here means contact enabled, without a hit or a claimed match in arc terrain resolution.
- Regression. Ordinary, special then ordinary setup checks X with and without a helmet and synthetic +$B6 values 1 and $FF. The nonzero path selects $4A then $4B with equipment markers $FF but does not rewrite +$10. This only probes the shared assembly routine. It does not establish that Zero can request charged Triad Thunder.
- The two charged launches start at 7168 energy units and leave 6400 without equipment or 6656 with just a helmet, consistent with the base and extra costs in NativeWeaponEnergyCost.Calculate. No stage progression, video transfer or arbitrary combinations of status effects are modeled.
