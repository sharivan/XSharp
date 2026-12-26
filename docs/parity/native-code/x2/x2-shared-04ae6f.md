# X2 — Magna Centipede floor and ceiling landing command on original terrain

Entry `$04:AE6F` at file offset `$022E6F` in the unheadered image. X2 USA, DBR=$06, M8/X8 and binary arithmetic at the event dispatch. D selects the type 3 ID $34 body or its indicated companion. This joins the contact branch and marker checks in x2-service-04b394. The body reads the previous terrain result before preparing its next marker. A floor or ceiling bit triggers one command $09 and selects animation four. The later terrain sweep can already clear the same bit on this call. Lateral contact alone cannot trigger the command.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $34 role 0 | +$03 | 1 | Landing phase zero starts the animation, two moves until contact and four waits for completion. | `04:AE51`, `04:AE5E`, `04:AE6D` |
| Type 3 ID $34 role 0 | +$0F | 1 | Body marker. Negative permits a return to idle. | `04:AE80` |
| Type 3 ID $34 role 0 | +$2B | 1 | Prior contact byte. Either bit two or bit three admits the landing sound. | `04:AE65`, `04:AE67` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:AE56` | `5C AE` | `04` | `04:AE5C` | `04:AE53` | Landing phase offset $00. |
| `04:AE58` | `65 AE` | `04` | `04:AE65` | `04:AE53` | Landing phase offset $02. |
| `04:AE5A` | `80 AE` | `04` | `04:AE80` | `04:AE53` | Landing phase offset $04. |
| `04:AE63` | `52 B3` | `04` | `04:B352` | `04:AE62` | Request body script three and the matching tail script. |
| `04:AE72` | `1E 85 00` | encoded | `00:851E` | `04:AE71` | Enqueue the positional request in the body context. |
| `04:AE78` | `52 B3` | `04` | `04:B352` | `04:AE77` | Issue the linked request then initialize the body. No integration here. |
| `04:AE7B` | `EB B3` | `04` | `04:B3EB` | `04:AE7A` | Integrate with the current gravity orientation. |
| `04:AE7E` | `94 B3` | `04` | `04:B394` | `04:AE7D` | Advance the body script. |
| `04:AE85` | `99 B3` | `04` | `04:B399` | `04:AE84` | Face the current player, preserving inversion. |
| `04:AE8A` | `8F B3` | `04` | `04:B38F` | `04:AE89` | Reset the action and phase to zero. |
| `04:AE8D` | `94 B3` | `04` | `04:B394` | `04:AE8C` | Advance without movement. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:AE51

Existing landing step dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:AE51   8   8   LDX $03           ; Read the even phase offset from the body.
04:AE53   8   8   JMP ($AE56,X)     ; Dispatch by a local word pointer.
```

### 04:AE5C

First landing visit.

```asm
; Source    M   X   Instruction       Interpretation
04:AE5C   8   8   LDA #$02
04:AE5E   8   8   STA $03           ; Switch to phase two before the script request.
04:AE60   8   8   LDA #$03
04:AE62   8   8   JMP $B352         ; Request body script three and the matching tail script.
```

### 04:AE65

First floor or ceiling result.

```asm
; Source    M   X   Instruction       Interpretation
04:AE65   8   8   LDA $2B           ; Read the previous terrain flags.
04:AE67   8   8   BIT #$0C          ; BIT masks the two vertical contacts. Z is set on sides alone.
04:AE69   8   8   BEQ $04:AE7A      ; Continue motion when neither vertical bit is present.
04:AE6B   8   8   LDA #$04
04:AE6D   8   8   STA $03           ; Latch phase four before any requests.
04:AE6F   8   8   LDA #$09          ; Select command nine.
04:AE71   8   8   JSL $00851E       ; Enqueue the positional request in the body context.
04:AE75   8   8   LDA #$04          ; Select body script four.
04:AE77   8   8   JMP $B352         ; Issue the linked request then initialize the body. No integration here.
```

### 04:AE7A

In flight.

```asm
; Source    M   X   Instruction       Interpretation
04:AE7A   8   8   JSR $B3EB         ; Integrate with the current gravity orientation.
04:AE7D   8   8   JMP $B394         ; Advance the body script.
```

### 04:AE80

Terminal marker and recovery.

```asm
; Source    M   X   Instruction       Interpretation
04:AE80   8   8   LDA $0F           ; Only a marker with bit seven set ends recovery.
04:AE82   8   8   BPL $04:AE8C      ; Continue advancing while clear.
04:AE84   8   8   JSR $B399         ; Face the current player, preserving inversion.
04:AE87   8   8   LDA #$00
04:AE89   8   8   JMP $B38F         ; Reset the action and phase to zero.
```

### 04:AE8C

Recovery continuation.

```asm
; Source    M   X   Instruction       Interpretation
04:AE8C   8   8   JMP $B394         ; Advance without movement.
```

## Sources

- `docs/parity/native-code/x2/x2-magna-centipede.md`
- `docs/parity/native-code/x2/x2-shared-04b740.md`
- `docs/parity/native-code/x2/x2-service-04b394.md`
- `docs/bosses/review/X2-MagnaCentipede.md`
- `docs/bosses/review/magna-centipede/Timing.md`
- `XSharp.Bosses.X2/Controllers/MagnaCentipedeControl.cs`
- `XSharp.Bosses.X2/Controllers/MagnaCentipedeAnimation.cs`
- `XSharp.Bosses.X2/MagnaCentipedeTail.cs`
- `XSharp.Tests/X2MagnaCentipedeControlTests.cs`
- `tools/parity/test_x2_bank01_pickups.py`
- `XSharp.Bosses.X2/Controllers/MagnaCentipedeContact.cs`
- `XSharp.Bosses.X2/Controllers/X2FlatTerrain.cs`
- `XSharp.Bosses.X2/MagnaCentipede.cs`
- `tools/parity/test_x2_bank04_centipede.py`

## Open questions

- Run landing_samples from the original admissions in both rooms. Keep only type-three scans. Use zero for the initial action RNG and place the player at local X=64. Both rooms release at 206. The two draws on 227 and 320 select volleys. The three-projectile requests occur on 275 and 368. At 412 both idle timers read one. Change only local player Y just before 413. Jump wins the timer tie at 176, flip at 177. Both launch on 443 with upward word 2048. The ordinary horizontal word is −1024 and the flip uses −512.
- At 176, landing begins on 465 at local (104,105+224/256). In both rooms the corner flags are six at (51,187+160/256) on 486. The next visit issues $09 and selects script four. Idle resumes on 516 facing right. At 177 the flip toggles inversion on 472 at (136,115+64/256). Stage 5 reaches flags ten at (99,68+192/256) on 497 and issues the request on 498. Stage 12 reaches eight at (80,36) on 501 and requests on 502. Both clear the contact byte on the request visit. Idle resumes inverted on 527 or 531.
- JumpWinsTheTimerTieAndUsesThePageRelativeVerticalThreshold checks the same page-relative boundary with supplied markers. MagnaCentipedeControl.Landing consumes Ground or Ceiling before the next resolve callback. Keep the unmodified stage-five and stage-twelve material maps distinct in an engine test. These results exclude independent projectile scans, player responses and elapsed display time.
