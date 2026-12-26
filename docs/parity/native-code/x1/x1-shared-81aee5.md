# X1 — RT-55J alternate claw, wall impact and owner death

X1 USA v1.0, $81:AEE5 at headerless file offset $00AEE5. A negative projectile subtype selects phase fourteen after the chain constructor. It immediately moves the player to the claw and converts the existing six-pixel speed to eight while keeping the sign. A later wall hit submits two damage without moving the player to the contact-corrected X. Body death instead sends a surviving claw to phase sixteen and releases an attached player.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Group $16 at $AF:AD94 | +$000C | 2 | Selector $06. Add the word to the group base for $AF:AE0F. Initial duration 3, marker $00 and image $0E. | `81:AEEF`, `81:B0A5` |
| Group $16 at $AF:AD94 | +$0018 | 2 | Selector $0C. Add the word to the group base for $AF:AE2B. Initial duration 2, marker $80 and image $10. | `81:AEEF`, `81:B0A5` |
| Claw direct page | +$01 | 1 | Claw phase. | `81:AEE7`, `81:B097` |
| Claw direct page | +$02 | 1 | Death-flight substate. | `81:B0B9`, `81:B0D3`, `81:B0F0` |
| Claw direct page | +$0E | 1 | Visibility status before this visit's presentation. | `81:B0BE` |
| Claw direct page | +$1A | 2 | Signed horizontal rate. | `81:AEF5`, `81:AF00` |
| Claw direct page | +$1C | 2 | Signed upward rate. | `81:B0DA`, `81:B0F7` |
| Claw direct page | +$1E | 2 | Vertical then horizontal acceleration bytes. | `81:B0E0`, `81:B0E2` |
| Claw direct page | +$2B | 1 | Terrain contact. Side bits zero and one, floor bit two. | `81:B086`, `81:B0E8` |
| Claw direct page | +$38 | 1 | Claw wall delay. Distinct from the body's +$38. | `81:B09B` |
| Claw direct page | +$3A | 1 | Claw holding flag for the post-dispatch release on body death. | `81:AEEB` |
| Low WRAM | $0BAD | 2 | Player integer X. | `81:AF04`, `81:B0AE` |
| Low WRAM | $0BB0 | 2 | Player integer Y. | `81:AF09`, `81:B0B3` |
| Low WRAM | $0BCE | 1 | Damage before optional armor reduction. | `81:B08E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:AEF0` | `07 8F 84` | encoded | `84:8F07` | `81:AEEF` | Select pose twelve. |
| `81:B07F` | `3E 82 82` | encoded | `82:823E` | `81:B07E` | Integrate only horizontal motion. |
| `81:B083` | `BE 91 84` | encoded | `84:91BE` | `81:B082` | Terrain can correct the claw's integer X. |
| `81:B092` | `2A 9F 84` | encoded | `84:9F2A` | `81:B091` | Hurt processing includes the Body armor bit. |
| `81:B0A0` | `11 A3 84` | encoded | `84:A311` | `81:B09F` | Request horizontal camera shake with amplitude byte sixteen. |
| `81:B0A6` | `07 8F 84` | encoded | `84:8F07` | `81:B0A5` | Select pose six. No player position write on this branch. |
| `81:B0C5` | `A3 83 82` | encoded | `82:83A3` | `81:B0C4` | A hidden claw is released after running its movement this visit. |
| `81:B0E5` | `BE 91 84` | encoded | `84:91BE` | `81:B0E4` | Check terrain before integrating. |
| `81:B0FC` | `E8 81 82` | encoded | `82:81E8` | `81:B0FB` | Integrate with gravity. Initial free motion uses 960 and a rebound uses 704. |
| `81:AE78` | `8A AE` | `81` | `81:AE8A` | `81:AE26` | Setup. |
| `81:AE86` | `7E B0` | `81` | `81:B07E` | `81:AE26` | Carry or impact. |
| `81:AE88` | `B9 B0` | `81` | `81:B0B9` | `81:AE26` | Owner dead. |
| `81:B0CB` | `D1 B0` | `81` | `81:B0D1` | `81:B0BB` | Offset $00. Launch. |
| `81:B0CD` | `E4 B0` | `81` | `81:B0E4` | `81:B0BB` | Offset $02. Terrain. |
| `81:B0CF` | `FB B0` | `81` | `81:B0FB` | `81:B0BB` | Offset $04. Move. |
| `AF:A042` | `94 AD AF` | encoded | `AF:AD94` | `81:AEEF` | Group $16. Each selector addresses a relative word from this base. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:AE26

D the projectile, DBR $86, byte registers in binary mode. The common setup and segment allocation are already in x1-pool-f3cf-0d.

```asm
; Source    M   X   Instruction       Interpretation
81:AE26   8   8   JSR ($AE78,X)     ; Read the phase through the nine-word table. Its short return resumes at $81:AE29.
```

### 81:AEE5

Negative subtype continuation after the ten possible segment allocations.

```asm
; Source    M   X   Instruction       Interpretation
81:AEE5   8   8   LDA #$0E
81:AEE7   8   8   STA $01           ; Override the ordinary phase two.
81:AEE9   8   8   LDA #$01
81:AEEB   8   8   STA $3A           ; Record the attachment in claw +$3A.
81:AEED   8   8   LDA #$0C
81:AEEF   8   8   JSL $848F07       ; Select pose twelve.
81:AEF3   8   8   REP #$20
81:AEF5  16   8   LDA $1A
81:AEF7  16   8   ASL A             ; Capture horizontal speed sign in carry.
81:AEF8  16   8   LDA #$0800
81:AEFB  16   8   BCC $81:AF00      ; Retain +2048 for a nonnegative input.
81:AEFD  16   8   LDA #$F800        ; Use -2048 for a negative input.
81:AF00  16   8   STA $1A           ; The velocity is not integrated on this visit.
81:AF02  16   8   LDA $05
81:AF04  16   8   STA $0BAD         ; Snap integer player X to the 36-pixel anchor.
81:AF07  16   8   LDA $08
81:AF09  16   8   STA $0BB0         ; Snap integer player Y to the claw, eleven below its owner at allocation.
81:AF0C  16   8   SEP #$20
81:AF0E   8   8   RTS
```

### 81:B07E

Phase fourteen.

```asm
; Source    M   X   Instruction       Interpretation
81:B07E   8   8   JSL $82823E       ; Integrate only horizontal motion.
81:B082   8   8   JSL $8491BE       ; Terrain can correct the claw's integer X.
81:B086   8   8   LDA $2B
81:B088   8   8   AND #$03
81:B08A   8   8   BEQ $81:B0AA      ; Both side bits clear allows positioning.
81:B08C   8   8   LDA #$02
81:B08E   8   8   STA $0BCE         ; Either side hit sets pending damage two.
81:B091   8   8   JSL $849F2A       ; Hurt processing includes the Body armor bit.
81:B095   8   8   LDA #$06
81:B097   8   8   STA $01           ; Switch to phase six.
81:B099   8   8   LDA #$1E
81:B09B   8   8   STA $38           ; Wait thirty. The other wall path set sixty.
81:B09D   8   8   LDA #$10
81:B09F   8   8   JSL $84A311       ; Request horizontal camera shake with amplitude byte sixteen.
81:B0A3   8   8   LDA #$06
81:B0A5   8   8   JSL $848F07       ; Select pose six. No player position write on this branch.
81:B0A9   8   8   RTS
```

### 81:B0AA

Without a wall.

```asm
; Source    M   X   Instruction       Interpretation
81:B0AA   8   8   REP #$20
81:B0AC  16   8   LDA $05
81:B0AE  16   8   STA $0BAD         ; Only integer player X changes.
81:B0B1  16   8   LDA $08
81:B0B3  16   8   STA $0BB0         ; Replace integer Y. Neither player fraction is replaced.
81:B0B6  16   8   SEP #$20
81:B0B8   8   8   RTS
```

### 81:B0B9

Phase sixteen follows the death test in x1-pool-f3cf-0d.

```asm
; Source    M   X   Instruction       Interpretation
81:B0B9   8   8   LDX $02
81:B0BB   8   8   JSR ($B0CB,X)     ; Step dispatch via three program-bank words.
81:B0BE   8   8   LDA $0E
81:B0C0   8   8   AND #$7F          ; Test the lower seven bits of the prior visibility status.
81:B0C2   8   8   BNE $81:B0CA
81:B0C4   8   8   JSL $8283A3       ; A hidden claw is released after running its movement this visit.
81:B0C8   8   8   SEP #$10
81:B0CA   8   8   RTS
```

### 81:B0D1

Step zero.

```asm
; Source    M   X   Instruction       Interpretation
81:B0D1   8   8   LDA #$02
81:B0D3   8   8   STA $02           ; Select step two.
81:B0D5   8   8   REP #$20
81:B0D7  16   8   LDA #$0400
81:B0DA  16   8   STA $1C           ; Set upward rate 1024.
81:B0DC  16   8   SEP #$20
81:B0DE   8   8   LDA #$40
81:B0E0   8   8   STA $1E           ; Gravity 64.
81:B0E2   8   8   STZ $1F           ; Clear the acceleration byte, retaining horizontal velocity.
```

### 81:B0E4

Step two, including the fallthrough on setup.

```asm
; Source    M   X   Instruction       Interpretation
81:B0E4   8   8   JSL $8491BE       ; Check terrain before integrating.
81:B0E8   8   8   LDA $2B
81:B0EA   8   8   AND #$04
81:B0EC   8   8   BEQ $81:B0FB      ; Without floor bit two keep the current step.
81:B0EE   8   8   LDA #$04
81:B0F0   8   8   STA $02           ; Offset four subsequently skips terrain.
81:B0F2   8   8   REP #$20
81:B0F4  16   8   LDA #$0300
81:B0F7  16   8   STA $1C           ; Set upward rebound rate 768 before applying gravity.
81:B0F9  16   8   SEP #$20
```

### 81:B0FB

Step four, also reached after either terrain result.

```asm
; Source    M   X   Instruction       Interpretation
81:B0FB   8   8   JSL $8281E8       ; Integrate with gravity. Initial free motion uses 960 and a rebound uses 704.
81:B0FF   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-event-1d.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-0d.md`
- `docs/parity/native-code/x1/x1-service-849b03.md`
- `docs/parity/native-code/x1/x1-service-84a333.md`
- `docs/parity/native-code/x1/x1-shared-81c7cd.md`
- `docs/levels/x1-chameleon-arena.md`
- `tools/levels/hooks/chameleon.py`
- `XSharp.Bosses.X1/Module.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp/Engine/Players/ArmorProfile.cs`
- `tools/parity/test_x1_rt55j.py`

## Open questions

- Regression case. After the six stage 02 pieces settle, supply an accepted capture return and run both handlers. The negative subtype initializes at X 1708, reaches side contact after seventeen horizontal moves and leaves the player at the previous X of 1580. Recheck with Body armor and compare the single-point debit against the ordinary two.
- There is no matching RT-55J carry in the temporary hook. Keep the last successful player position on the damage branch. A future host implementation should compare player-mode handoff, position and armor-rounded damage separately, including a body death while the claw is still attached.
- The contact fixture supplies the nonzero return contract at $81:AE31 independently of cartridge feedback. Death movement probes isolate the claw from competing projectile and effect updates. Timing against the full stage and possible analogues in X2 or X3 remain open.
