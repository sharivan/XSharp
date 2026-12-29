# X1 — The second floor, sequence completion and first reload

X1 USA v1.0, $83:D99C at headerless file offset $01D99C. The second floor latches support. The body keeps 127 HP while the remaining rebound sequence and the next sequence complete. The thirty-visit timer starts 97 visits after first contact. No timer decrement occurs on the setup visit.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$02 | 1 | Second floor latch until phase eight. | `83:D953`, `83:D965`, `83:D974` |
| Actor direct page | +$03 | 1 | Support state. | `83:D967`, `83:DB67` |
| Actor direct page | +$0F | 1 | Sequence completion bit. | `83:D96C`, `83:D992` |
| Actor direct page | +$27 | 1 | HP transition. | `83:D987`, `83:D98C`, `83:D9A6` |
| Actor direct page | +$28 | 1 | Response byte. | `83:D9AA` |
| Actor direct page | +$35 | 1 | Reload countdown. | `83:D99C`, `83:D9B3`, `83:DA08` |
| Projectile indexed by X | +$0C | 2 | Direct receiver link. | `83:D9E4` |
| Low WRAM | $1E50 | 2 | Camera top. | `83:D9EC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:D950` | `EA 8E 84` | encoded | `84:8EEA` | `83:D94F` | Rebound sequence. |
| `83:D958` | `E8 81 82` | encoded | `82:81E8` | `83:D957` | Movement. |
| `83:D95C` | `BE 91 84` | encoded | `84:91BE` | `83:D95B` | Floor check. |
| `83:D96A` | `67 DB` | `83` | `83:DB67` | `83:D969` | Support. |
| `83:D979` | `07 8F 84` | encoded | `84:8F07` | `83:D978` | Next sequence. |
| `83:D98F` | `EA 8E 84` | encoded | `84:8EEA` | `83:D98E` | Advance. |
| `83:D9B0` | `9B AC 84` | encoded | `84:AC9B` | `83:D9AF` | Facing. |
| `83:D9B8` | `86 90 84` | encoded | `84:9086` | `83:D9B7` | Reload draw. |
| `83:D9C2` | `58 83 82` | encoded | `82:8358` | `83:D9C1` | Shot allocator. |
| `83:D9FF` | `07 8F 84` | encoded | `84:8F07` | `83:D9FE` | Wait sequence. |
| `83:DB6C` | `BE 91 84` | encoded | `84:91BE` | `83:DB6B` | Support probe. |
| `83:D97F` | `2E D0` | `86` | `86:D02E` | `83:D97E` | Second collision record. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:D94F

Advance the rebound sequence and require a second floor.

```asm
; Source    M   X   Instruction       Interpretation
83:D94F   8   8   JSL $848EEA       ; Advance before either the movement or the support check.
83:D953   8   8   LDA $02
83:D955   8   8   BNE $83:D969      ; A latched body bypasses further integration.
83:D957   8   8   JSL $8281E8
83:D95B   8   8   JSL $8491BE
83:D95F   8   8   LDA $2B
83:D961   8   8   AND #$04
83:D963   8   8   BEQ $83:D985      ; No floor during the arc.
83:D965   8   8   INC $02           ; The second floor latches support without clearing the remaining upward word.
83:D967   8   8   STZ $03
83:D969   8   8   JSR $DB67         ; Check support again on this same visit.
83:D96C   8   8   LDA $0F
83:D96E   8   8   BPL $83:D985      ; Remain in six until the sequence sets the sign bit.
83:D970   8   8   LDA #$08
83:D972   8   8   STA $01           ; First floor plus 51 in every approach.
83:D974   8   8   STZ $02
83:D976   8   8   LDA #$05
83:D978   8   8   JSL $848F07       ; Start sequence five.
83:D97C   8   8   REP #$20
83:D97E  16   8   LDA #$D02E
83:D981  16   8   STA $20           ; Change the record to $D02E.
83:D983  16   8   SEP #$20
83:D985   8   8   LDA #$7F
83:D987   8   8   STA $27           ; Still 127 HP.
83:D989   8   8   RTS
```

### 83:D98A

Finish sequence five.

```asm
; Source    M   X   Instruction       Interpretation
83:D98A   8   8   LDA #$7F
83:D98C   8   8   STA $27           ; Write 127 before testing completion.
83:D98E   8   8   JSL $848EEA
83:D992   8   8   LDA $0F
83:D994   8   8   BPL $83:D9AC      ; Visit 46 of this phase reaches the transition.
83:D996   8   8   LDA #$0A
83:D998   8   8   STA $01           ; Select phase ten.
83:D99A   8   8   LDA #$1E
83:D99C   8   8   STA $35           ; Thirty visits until the first draw.
83:D99E   8   8   LDA #$10
83:D9A0   8   8   JSL $848F07       ; Install sequence $10.
83:D9A4   8   8   LDA #$08
83:D9A6   8   8   STA $27           ; Change HP to eight.
83:D9A8   8   8   LDA #$03
83:D9AA   8   8   STA $28           ; Set response byte three.
83:D9AC   8   8   JMP $DB67
```

### 83:D9AF

Face the player, decrement the timer and decide whether to seek a slot.

```asm
; Source    M   X   Instruction       Interpretation
83:D9AF   8   8   JSL $84AC9B
83:D9B3   8   8   DEC $35           ; First decrement one visit after setup.
83:D9B5   8   8   BNE $83:DA0A
83:D9B7   8   8   JSL $849086       ; Advance RNG only when the timer reaches zero.
83:D9BB   8   8   AND #$0F
83:D9BD   8   8   CMP #$0A
83:D9BF   8   8   BCC $83:DA06      ; Reject low nibbles zero through nine.
83:D9C1   8   8   JSL $828358       ; Try the eight-slot pool only on acceptance.
```

### 83:D9C5

Slot result and successful receiver link.

```asm
; Source    M   X   Instruction       Interpretation
83:D9C5   8  16   BNE $83:DA04      ; The saturated control skips every child write.
83:D9C7   8  16   INC $0000,X       ; Claim $1428 in all five ordinary runs.
83:D9CA   8  16   LDA #$17
83:D9CC   8  16   STA $000A,X       ; Rock $17.
83:D9CF   8  16   STZ $000B,X       ; Incoming kind zero.
83:D9D2   8  16   LDA $11
83:D9D4   8  16   STA $0011,X
83:D9D7   8  16   LDA $18
83:D9D9   8  16   STA $0018,X
83:D9DC   8  16   LDA $16
83:D9DE   8  16   STA $0016,X
83:D9E1   8  16   REP #$20
83:D9E3  16  16   TDC
83:D9E4  16  16   STA $000C,X       ; The child receives the direct page of the body.
83:D9E7  16  16   LDA $05
83:D9E9  16  16   STA $0005,X       ; Keep body integer X.
83:D9EC  16  16   LDA $1E50
83:D9EF  16  16   CLC
83:D9F0  16  16   ADC #$0008
83:D9F3  16  16   STA $0008,X       ; Use camera top plus eight for Y.
83:D9F6  16  16   SEP #$20
83:D9F8   8  16   LDA #$0C
83:D9FA   8  16   STA $01           ; Switch to the waiting phase.
83:D9FC   8  16   LDA #$07
83:D9FE   8  16   JSL $848F07       ; Start sequence seven.
83:DA02   8  16   STZ $0B           ; Clear the body reply byte.
83:DA04   8  16   SEP #$10
```

### 83:DA06

Common finish.

```asm
; Source    M   X   Instruction       Interpretation
83:DA06   8   8   LDA #$1E
83:DA08   8   8   STA $35           ; Restore thirty after rejection, pool failure or success.
83:DA0A   8   8   JMP $DB67
```

### 83:DB67

Supported branch.

```asm
; Source    M   X   Instruction       Interpretation
83:DB67   8   8   LDA $03
83:DB69   8   8   BNE $83:DB88      ; All five bodies retain support.
83:DB6B   8   8   JSL $8491BE
83:DB6F   8   8   LDA $2B
83:DB71   8   8   AND #$04
83:DB73   8   8   BNE $83:DB9A      ; Bit two returns immediately.
```

### 83:DB9A

Supported return.

```asm
; Source    M   X   Instruction       Interpretation
83:DB9A   8   8   RTS               ; Leave velocities unchanged.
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
- The second floor ages are 39, 44, 46, 44 and 42. Sequence five starts at 79, 82, 83, 82 and 81. Reload starts at 125, 128, 129, 128 and 127. The second floor therefore precedes reload by 83 to 86 visits. Successful offers are at 245, 188, 189, 218 and 187 after four, two, two, three and two draws. Each success is preceded by at least one rejection.
- The separate flat-floor control follows the CommonEnemyIntegrationTests fixture. Use solid material at Y 192, a stationary target at (150,100), a camera top of 16, Crag Man at (100,100) and the two slot bridges. Constructor visit 0 precedes trigger visit 1. Set the seed to $0109 after the second contact. This isolates the actor and rock from scheduler RNG and from the five cave approaches.
- First and second contacts in that control are visits 26 and 35. The position stays at Y 175 + 112/256 with upward word −176 and no displacement. Phase eight begins at 77 and reload at 123. The first draw on 153 yields $030C. Occupying all eight native projectile slots on a fork still spends the draw and resets the timer. The free branch offers the rock at (100,24).
- A07 in docs/parity/cloud-reviews/field-reports-2026-12-27.md. Source comparison to XSharp master 999a448e642383ac27becbd99b747a622864db12. CragMan.DoPhysics calls BeginReload on the second floor in Arrival.Rebound and zeros velocity. CragManUsesTheReloadGateAndThrowsOnlyAfterReceivingTheFallingRock requires Landed within eighty updates and tests the draw thirty updates later. The CPU control has an additional 88 visits from second floor to reload. The thirty-visit gate and resource check then agree in isolation. Native pool size and managed entity capacity differ.
