# X3 — Three pending commands and the scripted Buster initialization

$04:D2E1 (headerless file offset $0252E1). Three adjacent long-return setters write pending $C0, $DC or $DE. Their 39 bytes match X2 $08:DD43..DD69 exactly. No direct JSL or JML encoding to those three X3 entries was found in the image, including the $84 bank mirror. The setters are supplied entry points in the tests. Accepted $C0 reaches action $40 step zero at $04:A02C (file $02202C), clearing the weapon and shot pools before a 10-visit delay. Accepted $DC and $DE instead reach the two saber actions. This establishes callable behavior, not a stage trigger.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | +$0A7B | 1 | Player +$A3. Bit 7 marks a pending action. The setter overwrites instead of queuing. | `04:D2E3`, `04:D2EE`, `04:D2FC` |
| Low WRAM | +$0A7D | 1 | Player +$A5. Clear the phase override bit without changing +$A6. | `04:D2E8`, `04:D2F3`, `04:D301` |
| Low WRAM | +$0A08 | 1 | Player +$30. Only the two saber requests replace it with $80. No timeout is implied by the setter. | `04:D2F6`, `04:D304` |
| Low WRAM | +$1F23 | 1 | Set to 4 on the supplied action. Its later consumer is outside this test. | `04:A042` |
| Low WRAM | +$1F45 | 1 | Set to ten after the cleanup clears it. Also the high byte in the family comparison described by x3-pool-f7a8-02. | `04:A066` |
| Low WRAM | +$1F4F | 1 | Set to ten together with $1F45 and cleared alongside it at action expiration. | `04:A069` |
| Player D=$09D8 | +$03 | 1 | Even phase. Initialization stores two before any other writes. | `04:A02E` |
| Player D=$09D8 | +$33 | 1 | Weapon selection. Zero requests the basic Buster. | `04:A030` |
| Player D=$09D8 | +$58 | 4 | Cleared byte by byte. Neighboring charge count +$57 is not part of this range. | `04:A032`, `04:A034`, `04:A036`, `04:A038` |
| Player D=$09D8 | +$67 | 1 | Shot limit. Set to three, shared cleanup restores the same value. | `04:A04D`, `04:A05E` |
| Player D=$09D8 | +$8B | 1 | Delay initialized to 10. The next phase loads 200. Neither published global follows each decrement. | `04:A064` |
| Player D=$09D8 | +$8E | 2 | Both bytes reset before palette setup. | `04:A03A`, `04:A03C` |
| Player D=$09D8 | +$B7 | 1 | Saber stock byte. Cleared explicitly by X3. | `04:A03E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:A026` | `2C A0` | `04` | `04:A02C` | `04:A023` | Action $40, initialization at step zero. |
| `04:A048` | `2B 80 01` | encoded | `01:802B` | `04:A047` | Submit command 3. |
| `04:A054` | `4A 80 01` | encoded | `01:804A` | `04:A053` | Palette request. |
| `04:A05A` | `D6 B6` | `04` | `04:B6D6` | `04:A059` | Character and weapon palette. |
| `04:A05F` | `C9 D4 04` | encoded | `04:D4C9` | `04:A05E` | Selective weapon and effect cleanup. |
| `04:A06D` | `3C A6` | `04` | `04:A63C` | `04:A06C` | Character family initialization. |
| `04:A072` | `F4 B8` | `04` | `04:B8F4` | `04:A071` | Store and select the initial pose. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:D2E1

Pending $C0 for scripted Buster.

```asm
; Source    M   X   Instruction       Interpretation
04:D2E1   8   8   LDA #$C0          ; Replace any pending request with bit 7 and action $40 (scripted Buster). M8 and DBR $06 in the tests.
04:D2E3   8   8   STA $0A7B         ; Absolute access to player +$A3. D need not address the player.
04:D2E6   8   8   LDA #$80
04:D2E8   8   8   TRB $0A7D         ; Clear bit 7 of player +$A5. TRB sets Z if that bit was previously clear. Low bits survive.
04:D2EB   8   8   RTL               ; Return A=$80, N=1, C/V unchanged. Preserve B, X, Y, D, DBR and widths.
```

### 04:D2EC

Pending $DC for ground saber.

```asm
; Source    M   X   Instruction       Interpretation
04:D2EC   8   8   LDA #$DC          ; Replace any pending request with bit 7 and action $5C (ground saber). M8 and DBR $06 in the tests.
04:D2EE   8   8   STA $0A7B         ; Absolute access to player +$A3. D need not address the player.
04:D2F1   8   8   LDA #$80
04:D2F3   8   8   TRB $0A7D         ; Clear bit 7 of player +$A5. TRB sets Z if that bit was previously clear. Low bits survive.
04:D2F6   8   8   STA $0A08         ; Write $80 to player +$30. STA does not replace Z from TRB.
04:D2F9   8   8   RTL               ; Return A=$80, N=1, C/V unchanged. Preserve B, X, Y, D, DBR and widths.
```

### 04:D2FA

Pending $DE for air saber.

```asm
; Source    M   X   Instruction       Interpretation
04:D2FA   8   8   LDA #$DE          ; Replace any pending request with bit 7 and action $5E (air saber). M8 and DBR $06 in the tests.
04:D2FC   8   8   STA $0A7B         ; Absolute access to player +$A3. D need not address the player.
04:D2FF   8   8   LDA #$80
04:D301   8   8   TRB $0A7D         ; Clear bit 7 of player +$A5. TRB sets Z if that bit was previously clear. Low bits survive.
04:D304   8   8   STA $0A08         ; Write $80 to player +$30. STA does not replace Z from TRB.
04:D307   8   8   RTL               ; Return A=$80, N=1, C/V unchanged. Preserve B, X, Y, D, DBR and widths.
```

### 04:A023

Reuse the action $40 dispatch in x3-service-04a407 for its missing first word.

```asm
; Source    M   X   Instruction       Interpretation
04:A023   8   8   JMP ($A026,X)     ; X is the even byte from player +$03. The request clears the bit that would otherwise substitute +$A6.
```

### 04:A02C

Player D=$09D8, DBR $06, M8/X8. Enter substate two and reset the shot sources before starting its timer.

```asm
; Source    M   X   Instruction       Interpretation
04:A02C   8   8   LDA #$02
04:A02E   8   8   STA $03           ; Select the delay. Its decrement does not run on entry.
04:A030   8   8   STZ $33           ; Clear weapon selection before the palette service or shot-limit reload.
04:A032   8   8   STZ $58           ; Four byte resets at +$58..5B. The initializer leaves +$57 intact.
04:A034   8   8   STZ $59
04:A036   8   8   STZ $5A
04:A038   8   8   STZ $5B
04:A03A   8   8   STZ $8E           ; Clear +$8E..8F in two byte stores.
04:A03C   8   8   STZ $8F
04:A03E   8   8   STZ $B7           ; Also clear saber stock. The corresponding X2 action continues directly to LDA #$04.
04:A040   8   8   LDA #$04
04:A042   8   8   STA $1F23         ; Set $1F23 to 4. Still 4 on action expiration in the scene fixture.
04:A045   8   8   LDA #$03
04:A047   8   8   JSL $01802B       ; Submit command 3 before writing the shot limit.
04:A04B   8   8   LDA #$03
04:A04D   8   8   STA $67           ; Initial limit three. The cleanup reloads the same value for selection zero.
04:A04F   8   8   LDX #$30
04:A051   8   8   LDY #$40
04:A053   8   8   JSL $01804A       ; Request X=$30, Y=$40 through the palette service.
04:A057   8   8   REP #$10          ; Use word indices to enter the player palette refresh. A remains a byte.
04:A059   8  16   JSR $B6D6         ; Refresh the character palette with weapon zero.
04:A05C   8  16   SEP #$10
04:A05E   8   8   JSL $04D4C9       ; Clear all nine weapon headers and active count. This entry also zeroes $1F45.
04:A062   8   8   LDA #$0A
04:A064   8   8   STA $8B           ; Start ten visits in +$8B. The following two stores put the same constant in separate globals.
04:A066   8   8   STA $1F45
04:A069   8   8   STA $1F4F         ; The two global bytes stay at ten until expiration in the no-input scene.
04:A06C   8   8   JSR $A63C         ; Refresh family and player script pointers. Character selector +$B6 remains live.
04:A06F   8   8   LDA #$50
04:A071   8   8   JMP $B8F4         ; Tail-select pose $50. RTS from the selector resumes at $04:8244 in M8/X8.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-pool-f527-19.md`
- `docs/parity/native-code/x3/x3-actor-hamma-hamma.md`
- `docs/parity/native-code/x3/x3-shared-04823f.md`
- `docs/parity/native-code/x3/x3-service-04a407.md`
- `docs/parity/native-code/x3/x3-service-04d4c9.md`
- `docs/parity/native-code/x3/x3-service-04b6d6.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-02.md`
- `docs/parity/native-code/x3/x3-z-saber.md`
- `docs/parity/native-code/x2/x2-shared-01cb41.md`
- `docs/parity/native-code/x2/x2-pool-f90d-17.md`
- `tools/parity/test_x2_bank01_rocket.py`
- `XSharp/Engine/Entities/PlayerBusterCharge.cs`
- `XSharp/Engine/Entities/Weapons/X3SaberWeapon.cs`

## Open questions

- Regression. test_x3_scripted_burst supplies each command to $04:8213. Current actions $0C and $58 defer all three. On release to $1E, $04:8229 strips bit 7, $04:B900 sets phase zero and $04:823A consumes the request. The initializer test also dispatches directly with nine occupied weapon headers and nonzero player data. Verify the order of limit writes and the temporary zero at $1F45.
- The scene fixture starts from X waiting at (6976,687), camera (6912,512), original stage 00 foreground, no event and no Shot input. The first player pass after the setter is t0. Load 200 on t10, call $04:A407 exactly once each t11..209, and enter $1E/00 at t210. There are 39 builder calls at t=11+16k+j for k=0..12 and j=0..2. The first post-sweep projectile is at (6962,683). On t26 the sweep reduces the active count to two after the launcher already declined. A separate shortened countdown with nine occupied words proves that failed allocations still consume visits. Releasing a single slot at count two allows a last shot, release at count one is too late.
- In the same supplied standing fixture, $DC and $DE enter $5C and $5E with zero stock and equipment. Marker $04:9CDC is reached at t6 or t8, returning to a different action at t52 or t54. These are forced requests. The normal Shot edge and stock path is documented separately in x3-z-saber.
- Cross-game control. X2 really calls its setters at $01:CBBB, $02:B06D and $02:B078 for the Rocket and charged Speed Burner. X2 and X3 share the first 18 initialization bytes and 25 countdown bytes, with X3 adding STZ +$B7 after that common prologue. The X2 Rocket admissions in test_x2_bank01_rocket are a different moving scene. The exact 39-byte setter sequence is absent from X1. This does not exclude separate X1 implementations.
- XSharp. PlayerBusterCharge drives NativeCharge.Step from player input and checks prepared saber state. These forced calls bypass that input path. No X3 producer has been established. Do not infer an automatic weapon mode or a missing stage mechanic from the matching X2 bytes. Indirect callers, alternative writers and the role of $1F23 remain open.
