# X1 — Chill Penguin admission, first descent and floor timing

X1 USA v1.0, $81:B536 at headerless file offset $00B536. An enabled introduction queues one CPU command on admission. The sixty-count wait starts on the same actor visit. Its return through $81:B545 (file $00B545) on visit 60 prepares the pose and collision descriptor. Motion starts on visit 61. Both placed type-three actors land on visit 96 in a probe using each room's foreground, movement, contact, pose and material routines. The trigger type two ID $07 in x1-event-07 is unplaced and is unnecessary for either result.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Group $67 at $AF:CFE0 | +$000E | 2 | Selector $07. Add the word to the group base for $AF:D079. Initial duration 16, marker $80 and image $10. | `81:B56C`, `81:B59E` |
| Group $67 at $AF:CFE0 | +$0010 | 2 | Selector $08. Add the word to the group base for $AF:D07E. Initial duration 6, marker $00 and image $02. | `81:B56C`, `81:B59E` |
| Actor direct page | +$01 | 1 | Actor phase. | `81:B572` |
| Actor direct page | +$02 | 1 | Even entrance step. | `81:B574`, `81:B577`, `81:B59A` |
| Actor direct page | +$1E | 1 | Upward velocity decrement. | `81:B564` |
| Actor direct page | +$20 | 2 | Descriptor pointer. | `81:B55E` |
| Actor direct page | +$26 | 1 | Body damage amount. | `81:B557` |
| Actor direct page | +$2B | 1 | Terrain result, floor at bit two. | `81:B592` |
| Actor direct page | +$2F | 1 | Nonzero selects zero extra offset at $84:924F. | `81:B568` |
| Actor direct page | +$33 | 1 | Saved attribute bits. | `81:B549` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:B539` | `A2 87 80` | encoded | `80:87A2` | `81:B538` | Submit CPU command $2E. Both paths then use the existing decrement in x1-event-07. |
| `81:B56D` | `07 8F 84` | encoded | `84:8F07` | `81:B56C` | Select pose seven. The descent path does not advance it in flight. |
| `81:B58B` | `E8 81 82` | encoded | `82:81E8` | `81:B58A` | Subtract +$1E from upward velocity, then integrate the signed motion into both 16.8 coordinates. |
| `81:B58F` | `BE 91 84` | encoded | `84:91BE` | `81:B58E` | Use the descriptor and stage material. Collision adjusts the integer position but the stored velocity remains. |
| `81:B59F` | `07 8F 84` | encoded | `84:8F07` | `81:B59E` | Initialize pose eight, first cell duration six. The advance at $B5A3 occurs on a later visit. |
| `81:B55C` | `2D C4` | `86` | `86:C42D` | `81:B55B` | Collision descriptor pair. |
| `81:B580` | `8A B5` | `81` | `81:B58A` | `81:B579` | Entrance step zero. |
| `AF:A135` | `E0 CF AF` | encoded | `AF:CFE0` | `81:B56C` | Group $67. Each selector addresses a relative word from this base. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:B536

D the active boss slot, DBR $86, byte A and indexes. The $B534 branch skips both instructions for zero $1F26.

```asm
; Source    M   X   Instruction       Interpretation
81:B536   8   8   LDA #$2E          ; One request on admission. Later visits with +$02 already set go directly to $B53C.
81:B538   8   8   JSL $8087A2       ; Submit CPU command $2E. Both paths then use the existing decrement in x1-event-07.
```

### 81:B545

Return from common initializer $82:827D on the visit that decremented +$34 to zero. For actor $02 it loaded group $67 from $86:A5E6 and selected $7F:8261/$7F:8361.

```asm
; Source    M   X   Instruction       Interpretation
81:B545   8   8   LDA $11
81:B547   8   8   AND #$0E
81:B549   8   8   STA $33           ; Save only mask $0E from the newly loaded attribute.
81:B54B   8   8   LDA #$04
81:B54D   8   8   STA $12           ; Presentation queue selector four.
81:B54F   8   8   STZ $35           ; Clear the local byte independently of the entry countdown.
81:B551   8   8   STZ $30           ; Clear the collision suppression byte.
81:B553   8   8   STZ $39           ; Reset a separate boss latch.
81:B555   8   8   LDA #$06
81:B557   8   8   STA $26           ; Set contact amount six.
81:B559   8   8   REP #$20
81:B55B  16   8   LDA #$C42D        ; DBR-relative descriptor at $86:C42D. Its second record gives a vertical center offset two and half-height seventeen.
81:B55E  16   8   STA $20
81:B560  16   8   SEP #$20
81:B562   8   8   LDA #$40
81:B564   8   8   STA $1E           ; The initializer zeroed velocities. Use a downward acceleration of 64 subpixels per visit.
81:B566   8   8   LDA #$FF
81:B568   8   8   STA $2F           ; Set the floor-probe modifier.
81:B56A   8   8   LDA #$07
81:B56C   8   8   JSL $848F07       ; Select pose seven. The descent path does not advance it in flight.
81:B570   8   8   LDA #$02
81:B572   8   8   STA $01           ; Reassert entrance phase two.
81:B574   8   8   STZ $02           ; First entrance substate zero.
81:B576   8   8   RTL               ; Long return before motion or presentation submission.
```

### 81:B577

Entrance substate dispatch from x1-chill-penguin.

```asm
; Source    M   X   Instruction       Interpretation
81:B577   8   8   LDX $02
81:B579   8   8   JSR ($B580,X)     ; Offset zero enters the descent. Each substate returns to the common presentation tail.
```

### 81:B58A

Entrance descent, including the landing pose transition.

```asm
; Source    M   X   Instruction       Interpretation
81:B58A   8   8   JSL $8281E8       ; Subtract +$1E from upward velocity, then integrate the signed motion into both 16.8 coordinates.
81:B58E   8   8   JSL $8491BE       ; Use the descriptor and stage material. Collision adjusts the integer position but the stored velocity remains.
81:B592   8   8   LDA $2B
81:B594   8   8   AND #$04
81:B596   8   8   BEQ $81:B5A2      ; No floor bit keeps the same step.
81:B598   8   8   LDA #$02
81:B59A   8   8   STA $02           ; Select step two on the contact visit.
81:B59C   8   8   LDA #$08
81:B59E   8   8   JSL $848F07       ; Initialize pose eight, first cell duration six. The advance at $B5A3 occurs on a later visit.
81:B5A2   8   8   RTS               ; Return to $B57C with byte widths.
```

## Sources

- `docs/parity/native-code/x1/x1-event-07.md`
- `docs/parity/native-code/x1/x1-chill-penguin.md`
- `docs/parity/native-code/x1/x1-pool-f793-06.md`
- `docs/parity/native-code/x1/x1-pool-f336-12.md`
- `docs/parity/native-code/x1/x1-shared-8087a2.md`
- `docs/parity/native-code/x1/x1-terrain-slopes.md`
- `docs/parity/native-placements/x1.md`
- `docs/parity/penguin-fight/README.md`
- `docs/bosses/encounters/X1-PenguinRematch.md`
- `tools/parity/native_layouts.py`
- `tools/parity/native_placements.py`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/ChillPenguin/ChillPenguin.cs`
- `XSharp/Engine/Entities/Sprite.cs`
- `XSharp.Physics/VerticalPhysics.cs`
- `XSharp.Tests/BossMusicTests.cs`
- `tools/parity/test_x1_bank81_actors.py`

## Open questions

- Regression case. Use the stage 08 and 0A actor records at $85:9CE0 and $85:A12C with incoming fractions $30 and $62. Visit 96 sets Y to 428 or 1452 with fraction $E2, material $3B, velocity $F700. Visit 108 registers the boss. Visit 135 requests the lever. Advancing $0B9C once per visit selects 32 HP on visit 198 or 199 and combat one visit later.
- ChillPenguin.IntroSpawnDelay uses 59 under the host scheduler. OnPostSpawn can preserve the prior fractions when the original slot option is active. The host terminal speed of ten pixels would cap movement 41 on an empty map. The native integrator reaches 10.25 there, but both placed rooms landed earlier at nine. The probes give no evidence of that difference during these entrances.
- Counts are actor dispatches, independent of display frames or lag. Stage 08 supplies the fraction example from the prior fight trace. Applying the same fractions to the rematch is a controlled comparison. The lever does not run, request delivery is outside scope and no X2 or X3 actor equivalence is assumed.
