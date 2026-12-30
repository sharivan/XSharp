# X1 — The falling rock posts a collision before its receiver advances

X1 USA v1.0, $83:A7DC at headerless file offset $01A7DC. The first projectile call initializes the falling rock in place. Later calls move it before checking overlap. Acceptance sets the live receiver byte and clears the projectile. The next body dispatch consumes that reply by advancing sequence seven once.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile direct page | +$0C | 2 | Receiver address. | `83:A7CD` |
| Projectile direct page | +$1E | 1 | Falling acceleration. | `83:A7B9` |
| Actor direct page | +$0B | 1 | Positive reply written by the rock and consumed by the body. | `83:A7DC`, `83:DA14` |
| Actor direct page | +$01 | 1 | New attack phase. | `83:DA1C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:A743` | `49 A7` | `83` | `83:A749` | `83:A740` | Rock phase 0. |
| `83:A745` | `BF A7` | `83` | `83:A7BF` | `83:A740` | Rock phase 2. |
| `83:A747` | `03 A8` | `83` | `83:A803` | `83:A740` | Rock phase 4. |
| `83:A74C` | `D5 C2` | `86` | `86:C2D5` | `83:A74B` | Rock collision record. |
| `83:A7C0` | `E8 81 82` | encoded | `82:81E8` | `83:A7BF` | Vertical movement. |
| `83:A7D5` | `0E 9C 84` | encoded | `84:9C0E` | `83:A7D4` | Receiver overlap. |
| `83:A7E0` | `A3 83 82` | encoded | `82:83A3` | `83:A7DF` | Rock release. |
| `83:DA12` | `67 DB` | `83` | `83:DB67` | `83:DA11` | Body support. |
| `83:DA1F` | `EA 8E 84` | encoded | `84:8EEA` | `83:DA1E` | Continue the sequence. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:A73E

Rock $17 in $1428. DBR=$86.

```asm
; Source    M   X   Instruction       Interpretation
83:A73E   8   8   LDX $01
83:A740   8   8   JMP ($A743,X)     ; Select initialization or the active motion phase.
```

### 83:A749

Common initialization.

```asm
; Source    M   X   Instruction       Interpretation
83:A749   8   8   REP #$20
83:A74B  16   8   LDA #$C2D5
83:A74E  16   8   STA $20           ; Use $C2D5.
83:A750  16   8   SEP #$20
83:A752   8   8   LDA #$0C
83:A754   8   8   JSL $848F07       ; Start sequence twelve.
83:A758   8   8   LDA #$02
83:A75A   8   8   STA $27           ; Two HP.
83:A75C   8   8   STA $26           ; Contact amount two.
83:A75E   8   8   STZ $28
83:A760   8   8   LDA $0B
83:A762   8   8   BEQ $83:A7AB      ; Parameter zero falls. The later shot has a nonzero parameter.
```

### 83:A7AB

Falling setup.

```asm
; Source    M   X   Instruction       Interpretation
83:A7AB   8   8   LDA #$02
83:A7AD   8   8   STA $01           ; Enter phase two.
83:A7AF   8   8   REP #$20
83:A7B1  16   8   STZ $1C           ; No inherited vertical rate.
83:A7B3  16   8   STZ $1A
83:A7B5  16   8   SEP #$20
83:A7B7   8   8   LDA #$40
83:A7B9   8   8   STA $1E           ; Acceleration one quarter pixel per update squared.
83:A7BB   8   8   JML $8280B4
```

### 83:A7BF

Incoming trajectory and actual collision.

```asm
; Source    M   X   Instruction       Interpretation
83:A7BF   8   8   JSL $8281E8       ; Move before testing for overlap.
83:A7C3   8   8   JSL $849B03       ; No player interception on these routes.
83:A7C7   8   8   LDA $02
83:A7C9   8   8   BNE $83:A7E7
83:A7CB   8   8   REP #$10
83:A7CD   8  16   LDX $0C           ; Receiver $0E68.
83:A7CF   8  16   LDA $0000,X
83:A7D2   8  16   BEQ $83:A7E3      ; The parent is still active.
83:A7D4   8  16   JSL $849C0E       ; Test the two collision records.
83:A7D8   8  16   BCC $83:A7E7      ; Carry clear until the successful step.
83:A7DA   8  16   LDA #$01
83:A7DC   8  16   STA $000B,X       ; Post one to the parent.
83:A7DF   8  16   JML $8283A3       ; Release the child.
```

### 83:A7E7

No receiver overlap yet.

```asm
; Source    M   X   Instruction       Interpretation
83:A7E7   8  16   SEP #$10
83:A7E9   8   8   JSL $8280B4
83:A7ED   8   8   LDA $0E
83:A7EF   8   8   BEQ $83:A7F2      ; The waiting rock remains in view.
83:A7F1   8   8   RTL
```

### 83:DA0D

Body phase twelve.

```asm
; Source    M   X   Instruction       Interpretation
83:DA0D   8   8   JSL $84AC9B       ; Maintain facing.
83:DA11   8   8   JSR $DB67
83:DA14   8   8   LDA $0B
83:DA16   8   8   BEQ $83:DA22      ; A zero reply leaves the sequence pointer and timer unchanged.
83:DA18   8   8   BMI $83:DA23      ; The overlap reply is positive.
83:DA1A   8   8   LDA #$0E
83:DA1C   8   8   STA $01           ; Enter phase fourteen.
83:DA1E   8   8   JSL $848EEA       ; Advance the existing sequence. No selector is loaded here.
83:DA22   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-actor-crag-man.md`
- `docs/parity/native-code/x1/x1-boot-scheduler.md`
- `docs/parity/native-code/x1/x1-event-dispatch.md`
- `docs/parity/native-code/x1/x1-shared-818167.md`
- `docs/parity/native-code/x1/x1-shared-8189f0.md`
- `tools/parity/test_x1_chameleon_axemax.py`
- `tools/parity/test_x1_bank83_riders.py`
- `XSharp.Enemies.X1/Enemies/Functional/CragMan.cs`
- `XSharp.Tests/CragManArrivalTests.cs`
- `XSharp.Tests/CommonEnemyIntegrationTests.cs`
- `tools/parity/test_x1_chameleon_cragman.py`

## Open questions

- Stage 02 marker indices 25, 26, 28, 29 and 30 in that order. Separate approaches use the original checkpoint-zero foreground, the READY sequence and 33 right inputs through visit 207. Each then runs the reset seed store and supplies one starting alignment. Controller data and queue consumption are the only further inputs. The scheduler uses the shared WRAM action and suffix probes from test_x1_chameleon_axemax. The intervening cartridge check, external feedback, device work, interrupts, rendering and the route between alignments remain outside these calls.
- Cave rock collisions occur at ages 280, 226, 224, 253 and 220. Count 34, 37, 34, 34 and 32 movement visits after the one-call initialization. In each scheduler trace the rock posts before the body tests the reply in that same visit. The waiting sequence stays at $A99B, timer one and pose 142. The first body update after the write reaches $A99E, timer four and pose 143.
- The separate flat-floor control follows the CommonEnemyIntegrationTests fixture. Use solid material at Y 192, a stationary target at (150,100), a camera top of 16, Crag Man at (100,100) and the two slot bridges. Constructor visit 0 precedes trigger visit 1. Set the seed to $0109 after the second contact. This isolates the actor and rock from scheduler RNG and from the five cave approaches.
- The flat-floor collision follows 32 accelerated motion calls. Rock integer Y progresses from 24 to 148 on movement 31 and 156 on movement 32. The body stays at 175 + 112/256. Calling the projectile before its parent permits same-visit consumption. A separate parent-first run initializes the child between parent and first child motion, then runs the parent before each following motion. The first receiver processing after collision is the next parent call.
- A07 in docs/parity/cloud-reviews/field-reports-2026-12-27.md. Source comparison to XSharp master 999a448e642383ac27becbd99b747a622864db12. CragMan.TryCatchRock invokes SetAttackAnimation(8). The CPU collision path has no restart. Both call orders keep the original pointer at collision until the first parent update. The selector experiment and event timing are in the companion $83:DA43 review.
