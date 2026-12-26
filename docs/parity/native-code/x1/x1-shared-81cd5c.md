# X1 — RT-55J initial fall, jump and claw choice

X1 USA v1.0, $81:CD5C at headerless file offset $00CD5C. After landing the body waits for a pose transition and sixty updates. A jump is the default. Three material tests in front, absolute horizontal distance and a one-sided height test can reject a claw without consuming any random draw. If all pass, 22 of 32 low-five-bit values choose the claw. The jump samples player X again at takeoff preparation and carries horizontal velocity across the apex.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Group $16 at $AF:AD94 | +$0000 | 2 | Selector $00. Add the word to the group base for $AF:ADAE. Initial duration 6, marker $00 and image $00. | `81:CD64`, `81:CCD5`, `81:CD12`, `81:CD38` |
| Group $16 at $AF:AD94 | +$0004 | 2 | Selector $02. Add the word to the group base for $AF:ADDF. Initial duration 16, marker $00 and image $00. | `81:CD64`, `81:CCD5`, `81:CD12`, `81:CD38` |
| Group $16 at $AF:AD94 | +$0008 | 2 | Selector $04. Add the word to the group base for $AF:ADF0. Initial duration 16, marker $80 and image $0D. | `81:CD64`, `81:CCD5`, `81:CD12`, `81:CD38` |
| Group $16 at $AF:AD94 | +$000A | 2 | Selector $05. Add the word to the group base for $AF:ADF5. Initial duration 1, marker $00 and image $00. | `81:CD64`, `81:CCD5`, `81:CD12`, `81:CD38` |
| RT-55J direct page | +$01 | 1 | Even phase. | `81:CCFC`, `81:CD53`, `81:CD72`, `81:CDAB` |
| RT-55J direct page | +$02 | 1 | Even jump and descent step, simple idle latch. | `81:CCA9`, `81:CCB6`, `81:CCE3`, `81:CD01`, `81:CD0E`, `81:CD34`, `81:CD55`, `81:CD60`, `81:CD74` |
| RT-55J direct page | +$0F | 1 | Pose marker. | `81:CCDD`, `81:CD4D` |
| RT-55J direct page | +$1A | 2 | Horizontal rate. | `81:CCCB` |
| RT-55J direct page | +$1C | 2 | Upward rate. | `81:CCC1`, `81:CCF6`, `81:CD18` |
| RT-55J direct page | +$1E | 1 | Per-visit upward rate decrement. | `81:CCD1`, `81:CD1E` |
| RT-55J direct page | +$29 | 2 | Signed point offsets X then Y. | `81:CEFB`, `81:CF07`, `81:CF1B`, `81:CF2F` |
| RT-55J direct page | +$2B | 1 | Terrain contact. | `81:CD2C` |
| RT-55J direct page | +$34 | 1 | Wait counter. | `81:CD59`, `81:CD6C` |
| Low WRAM | $0BAD | 2 | Player integer X. Sampled separately for attack choice and jump velocity. | `81:CCC3`, `81:CD82` |
| Low WRAM | $0BB0 | 2 | Player integer Y. | `81:CD93` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:CCB9` | `9B AC 84` | encoded | `84:AC9B` | `81:CCB8` | Face the player. |
| `81:CCD6` | `07 8F 84` | encoded | `84:8F07` | `81:CCD5` | Select pose two. |
| `81:CCDA` | `EA 8E 84` | encoded | `84:8EEA` | `81:CCD9` | Spend one pose tick even on setup. |
| `81:CCE6` | `E8 81 82` | encoded | `82:81E8` | `81:CCE5` | First motion. In empty terrain the upward rate becomes 1512. |
| `81:CCEA` | `BE 91 84` | encoded | `84:91BE` | `81:CCE9` | Apply terrain before returning. |
| `81:CCEF` | `E8 81 82` | encoded | `82:81E8` | `81:CCEE` | Move with the existing horizontal speed and the downward acceleration. |
| `81:CCF3` | `BE 91 84` | encoded | `84:91BE` | `81:CCF2` | Refresh terrain before reading the velocity. |
| `81:CD13` | `07 8F 84` | encoded | `84:8F07` | `81:CD12` | Select pose four. |
| `81:CD21` | `E8 81 82` | encoded | `82:81E8` | `81:CD20` | Same-visit integration on descent setup. In empty space the new rate is -48. |
| `81:CD25` | `EA 8E 84` | encoded | `84:8EEA` | `81:CD24` | Advance pose. |
| `81:CD29` | `BE 91 84` | encoded | `84:91BE` | `81:CD28` | Resolve floor against the actor descriptor. |
| `81:CD39` | `07 8F 84` | encoded | `84:8F07` | `81:CD38` | Pose five. |
| `81:CD3F` | `33 A3 84` | encoded | `84:A333` | `81:CD3E` | Request vertical camera shake with amplitude byte sixteen. |
| `81:CD45` | `A2 88 80` | encoded | `80:88A2` | `81:CD44` | Submit CPU command $1A on landing. |
| `81:CD4A` | `EA 8E 84` | encoded | `84:8EEA` | `81:CD49` | Pose advance. |
| `81:CD65` | `07 8F 84` | encoded | `84:8F07` | `81:CD64` | Pose zero. |
| `81:CD69` | `9B AC 84` | encoded | `84:AC9B` | `81:CD68` | Face the current player on every wait visit. Equality sets bit six. |
| `81:CD79` | `F9 CE` | `81` | `81:CEF9` | `81:CD78` | Test three points toward the player. |
| `81:CDA0` | `86 90 84` | encoded | `84:9086` | `81:CD9F` | Take a single draw from the shared generator. |
| `81:CDB0` | `EA 8E 84` | encoded | `84:8EEA` | `81:CDAF` | Advance the wait animation even when a new phase was selected. |
| `81:CF0A` | `A0 90 84` | encoded | `84:90A0` | `81:CF09` | Read the full material byte. |
| `81:CF1E` | `A0 90 84` | encoded | `84:90A0` | `81:CF1D` | Second point at distance 38. |
| `81:CF32` | `A0 90 84` | encoded | `84:90A0` | `81:CF31` | Final point at distance 54. |
| `81:CCAE` | `B4 CC` | `81` | `81:CCB4` | `81:CCAB` | Offset $00. Jump preparation. |
| `81:CCB0` | `D9 CC` | `81` | `81:CCD9` | `81:CCAB` | Offset $02. Wait. |
| `81:CCB2` | `EE CC` | `81` | `81:CCEE` | `81:CCAB` | Offset $04. Continue ascent. |
| `81:CD06` | `0C CD` | `81` | `81:CD0C` | `81:CD03` | Offset $00. Begin fall. |
| `81:CD08` | `20 CD` | `81` | `81:CD20` | `81:CD03` | Offset $02. Continue. |
| `81:CD0A` | `49 CD` | `81` | `81:CD49` | `81:CD03` | Offset $04. Landing. |
| `AF:A042` | `94 AD AF` | encoded | `AF:AD94` | `81:CCD5` | Group $16. Each selector addresses a relative word from this base. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:CCA9

Phase two from $81:CC09. D the actor, DBR $86. Byte widths and binary arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
81:CCA9   8   8   LDX $02
81:CCAB   8   8   JMP ($CCAE,X)     ; Use the even step as a byte offset into three program-bank words.
```

### 81:CCB4

Jump preparation and marker wait.

```asm
; Source    M   X   Instruction       Interpretation
81:CCB4   8   8   LDA #$02
81:CCB6   8   8   STA $02           ; Start step two.
81:CCB8   8   8   JSL $84AC9B       ; Face the player.
81:CCBC   8   8   REP #$20
81:CCBE  16   8   LDA #$0618
81:CCC1  16   8   STA $1C           ; Initial upward rate 1560 subpixels per update.
81:CCC3  16   8   LDA $0BAD
81:CCC6  16   8   SEC
81:CCC7  16   8   SBC $05
81:CCC9  16   8   ASL A
81:CCCA  16   8   ASL A
81:CCCB  16   8   STA $1A           ; Signed low word of four times the integer player-minus-body X displacement.
81:CCCD  16   8   SEP #$20
81:CCCF   8   8   LDA #$30
81:CCD1   8   8   STA $1E           ; Subtract 48 per movement update.
81:CCD3   8   8   LDA #$02
81:CCD5   8   8   JSL $848F07       ; Select pose two.
81:CCD9   8   8   JSL $848EEA       ; Spend one pose tick even on setup.
81:CCDD   8   8   LDA $0F
81:CCDF   8   8   BPL $81:CCED      ; Wait for a negative marker. No movement in this branch.
81:CCE1   8   8   LDA #$04
81:CCE3   8   8   STA $02           ; Switch to step four and integrate immediately.
81:CCE5   8   8   JSL $8281E8       ; First motion. In empty terrain the upward rate becomes 1512.
81:CCE9   8   8   JSL $8491BE       ; Apply terrain before returning.
81:CCED   8   8   RTS
```

### 81:CCEE

Step four.

```asm
; Source    M   X   Instruction       Interpretation
81:CCEE   8   8   JSL $8281E8       ; Move with the existing horizontal speed and the downward acceleration.
81:CCF2   8   8   JSL $8491BE       ; Refresh terrain before reading the velocity.
81:CCF6   8   8   LDA $1D
81:CCF8   8   8   BPL $81:CD00      ; The sign comes from the high byte of the upward rate. Zero still waits.
81:CCFA   8   8   LDA #$04
81:CCFC   8   8   STA $01           ; Switch to descent phase four for the next update.
81:CCFE   8   8   STZ $02
81:CD00   8   8   RTS
```

### 81:CD01

Phase four also runs immediately after the initial setup phase.

```asm
; Source    M   X   Instruction       Interpretation
81:CD01   8   8   LDX $02
81:CD03   8   8   JMP ($CD06,X)     ; Three step offsets.
```

### 81:CD0C

Descent with shared movement and landing branch.

```asm
; Source    M   X   Instruction       Interpretation
81:CD0C   8   8   LDA #$02
81:CD0E   8   8   STA $02
81:CD10   8   8   LDA #$04
81:CD12   8   8   JSL $848F07       ; Select pose four.
81:CD16   8   8   REP #$20
81:CD18  16   8   STZ $1C           ; Clear only upward velocity. X keeps its signed word from the ascent.
81:CD1A  16   8   SEP #$20
81:CD1C   8   8   LDA #$30
81:CD1E   8   8   STA $1E           ; Use gravity 48.
81:CD20   8   8   JSL $8281E8       ; Same-visit integration on descent setup. In empty space the new rate is -48.
81:CD24   8   8   JSL $848EEA       ; Advance pose.
81:CD28   8   8   JSL $8491BE       ; Resolve floor against the actor descriptor.
81:CD2C   8   8   LDA $2B
81:CD2E   8   8   AND #$04
81:CD30   8   8   BEQ $81:CD48      ; Bit two clear continues descent.
81:CD32   8   8   LDA #$04
81:CD34   8   8   STA $02           ; Step four stops motion.
81:CD36   8   8   LDA #$05
81:CD38   8   8   JSL $848F07       ; Pose five.
81:CD3C   8   8   LDA #$10
81:CD3E   8   8   JSL $84A333       ; Request vertical camera shake with amplitude byte sixteen.
81:CD42   8   8   LDA #$1A
81:CD44   8   8   JSL $8088A2       ; Submit CPU command $1A on landing.
81:CD48   8   8   RTS
```

### 81:CD49

Landing wait.

```asm
; Source    M   X   Instruction       Interpretation
81:CD49   8   8   JSL $848EEA
81:CD4D   8   8   LDA $0F
81:CD4F   8   8   BPL $81:CD5B      ; Only a negative marker completes the landing.
81:CD51   8   8   LDA #$06
81:CD53   8   8   STA $01           ; Select phase six.
81:CD55   8   8   STZ $02
81:CD57   8   8   LDA #$3C
81:CD59   8   8   STA $34           ; Seed sixty without decrementing now.
81:CD5B   8   8   RTS
```

### 81:CD5C

Phase six. The first step is a latch rather than a dispatch index.

```asm
; Source    M   X   Instruction       Interpretation
81:CD5C   8   8   LDA $02
81:CD5E   8   8   BNE $81:CD68
81:CD60   8   8   INC $02           ; Mark initialization.
81:CD62   8   8   LDA #$00
81:CD64   8   8   JSL $848F07       ; Pose zero.
81:CD68   8   8   JSL $84AC9B       ; Face the current player on every wait visit. Equality sets bit six.
81:CD6C   8   8   DEC $34           ; Decrement from sixty including the initial visit.
81:CD6E   8   8   BNE $81:CDAF
81:CD70   8   8   LDA #$02
81:CD72   8   8   STA $01           ; Jump remains selected unless every following gate accepts a claw.
81:CD74   8   8   STZ $02
81:CD76   8   8   STZ $03           ; Clear both substate bytes.
81:CD78   8   8   JSR $CEF9         ; Test three points toward the player.
81:CD7B   8   8   BCS $81:CDAF      ; A blocked lookahead preserves jump without a roll.
81:CD7D   8   8   REP #$20
81:CD7F  16   8   LDA $05
81:CD81  16   8   SEC
81:CD82  16   8   SBC $0BAD
81:CD85  16   8   BCS $81:CD8B      ; Negate on borrow to obtain unsigned magnitude.
81:CD87  16   8   EOR #$FFFF
81:CD8A  16   8   INC A
81:CD8B  16   8   CMP #$0080
81:CD8E  16   8   BCS $81:CDAD      ; A difference of 128 or greater skips the roll.
81:CD90  16   8   LDA $08
81:CD92  16   8   SEC
81:CD93  16   8   SBC $0BB0
81:CD96  16   8   BCC $81:CD9D      ; Player below the body passes regardless of vertical separation.
81:CD98  16   8   CMP #$0080
81:CD9B  16   8   BCS $81:CDAD      ; Only a player at or above the body needs distance below 128.
81:CD9D  16   8   SEP #$20
81:CD9F   8   8   JSL $849086       ; Take a single draw from the shared generator.
81:CDA3   8   8   AND #$1F
81:CDA5   8   8   CMP #$16
81:CDA7   8   8   BCS $81:CDAF      ; Values 22 through 31 keep the jump.
81:CDA9   8   8   LDA #$08
81:CDAB   8   8   STA $01           ; Values 0 through 21 switch to phase eight.
81:CDAD   8   8   SEP #$30
81:CDAF   8   8   JSL $848EEA       ; Advance the wait animation even when a new phase was selected.
81:CDB3   8   8   RTS
```

### 81:CEF9

Lookahead. D remains the body. Return the carry of the last comparison executed.

```asm
; Source    M   X   Instruction       Interpretation
81:CEF9   8   8   LDA #$0C
81:CEFB   8   8   STA $2A           ; Use Y + 12 for each material read.
81:CEFD   8   8   LDX #$16
81:CEFF   8   8   LDA $11
81:CF01   8   8   AND #$40
81:CF03   8   8   BNE $81:CF07
81:CF05   8   8   LDX #$EA          ; When facing left, negate 22.
81:CF07   8   8   STX $29
81:CF09   8   8   JSL $8490A0       ; Read the full material byte.
81:CF0D   8   8   CMP #$34
81:CF0F   8   8   BCS $81:CF37      ; At least $34 rejects the claw now.
81:CF11   8   8   LDX #$26
81:CF13   8   8   LDA $11
81:CF15   8   8   AND #$40
81:CF17   8   8   BNE $81:CF1B
81:CF19   8   8   LDX #$DA          ; Left offset -38.
81:CF1B   8   8   STX $29
81:CF1D   8   8   JSL $8490A0       ; Second point at distance 38.
81:CF21   8   8   CMP #$34
81:CF23   8   8   BCS $81:CF37      ; Same unsigned threshold.
81:CF25   8   8   LDX #$36
81:CF27   8   8   LDA $11
81:CF29   8   8   AND #$40
81:CF2B   8   8   BNE $81:CF2F
81:CF2D   8   8   LDX #$CA          ; Left offset -54.
81:CF2F   8   8   STX $29
81:CF31   8   8   JSL $8490A0       ; Final point at distance 54.
81:CF35   8   8   CMP #$34          ; Return C set on a material of $34 or greater.
81:CF37   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-event-1d.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-0d.md`
- `docs/parity/native-code/x1/x1-service-849b03.md`
- `docs/parity/native-code/x1/x1-terrain-slopes.md`
- `docs/parity/native-code/x1/x1-shared-81bf52.md`
- `docs/parity/native-code/x1/x1-service-84a333.md`
- `docs/parity/native-code/x1/x1-shared-80bad7.md`
- `docs/levels/x1-chameleon-arena.md`
- `tools/levels/hooks/chameleon.py`
- `XSharp.Bosses.X1/Module.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `tools/parity/native_placements.py`
- `docs/parity/native-placements/x1.md`
- `XSharp/Engine/RNG.cs`
- `tools/parity/test_x1_rt55j.py`

## Open questions

- Regression case. Load stage 02 and activate the single $1D event with camera aligned and free slots. Six pieces alter the foreground. With zero initial fractions and no competing actors, RT-55J lands on its visit 46 at integer (1744,415), enters the wait at 66 and chooses on 126. With player (1664,416) and zero seed it chooses the claw and allocates it on visit 182.
- The temporary XSharp capsule has no corresponding RT-55J attack choice. A host test should vary the three material bytes independently, probe both sides of 128, compare a player far above with one far below and count RNG calls including skipped draws. Keep the sampled jump rate despite later player movement.
- The clock counts actor visits in a restricted fixture, not display time. It leaves out player movement, map changes from unrelated entities, effect updates and the alternative stage layout unlocked by progression. No cross-title actor equivalence is established.
