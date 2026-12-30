# X1 — Crag Man release clock, selector control and aimed flight

X1 USA v1.0, $83:DA43 at headerless file offset $01DA43. Count body calls after the falling rock writes its collision reply. The first call accepts the rock and the sixty-second issues the shot. A selector-eight restart on a separate clone reproduces a 37-update delay. The two cave directions release at equal distances from the body with opposite horizontal rates.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$02 | 1 | Single-release latch. | `83:DA39`, `83:DA43`, `83:DA90` |
| Actor direct page | +$0F | 1 | Low nibble event and final sign bit. | `83:DA3D`, `83:DA82` |
| Actor direct page | +$11 | 1 | Facing source. | `83:DA60` |
| Projectile | +$0B | 1 | Nonzero parameter, replaced by raw direction. | `83:DA53`, `83:A76C` |
| Projectile | +$1A | 2 | Horizontal velocity. | `83:A79D` |
| Projectile | +$1C | 2 | Upward velocity. | `83:A7A3` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:DA2F` | `9B AC 84` | encoded | `84:AC9B` | `83:DA2E` | Facing. |
| `83:DA33` | `67 DB` | `83` | `83:DB67` | `83:DA32` | Support. |
| `83:DA36` | `EA 8E 84` | encoded | `84:8EEA` | `83:DA35` | Advance the sequence. |
| `83:DA46` | `58 83 82` | encoded | `82:8358` | `83:DA45` | Allocate the shot. |
| `83:DA89` | `07 8F 84` | encoded | `84:8F07` | `83:DA88` | Reset idle sequence. |
| `83:A769` | `7C A0 84` | encoded | `84:A07C` | `83:A768` | Aim. |
| `83:A804` | `0A 82 82` | encoded | `82:820A` | `83:A803` | Integrate shot. |
| `83:A808` | `03 9B 84` | encoded | `84:9B03` | `83:A807` | Check player contact. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:EE47` | `036E47` | `83:A799`, `83:A79F` | 1 | 4 | 2 + 2 | 4 | Operand `86:EE37`, first byte index 16. Flat-floor clamp. |
| `86:EE5F` | `036E5F` | `83:A799`, `83:A79F` | 1 | 4 | 2 + 2 | 4 | Operand `86:EE37`, first byte index 40. Marker 30 rightward shot. |
| `86:EE8F` | `036E8F` | `83:A799`, `83:A79F` | 1 | 4 | 2 + 2 | 4 | Operand `86:EE37`, first byte index 88. Marker 28 leftward shot. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:DA2E

Attack updates after the acceptance call.

```asm
; Source    M   X   Instruction       Interpretation
83:DA2E   8   8   JSL $84AC9B       ; Refresh facing throughout the wind-up.
83:DA32   8   8   JSR $DB67
83:DA35   8   8   JSL $848EEA       ; Advance before testing either flag.
83:DA39   8   8   LDA $02
83:DA3B   8   8   BNE $83:DA82      ; Once the release latch is set, bypass all later low-nibble events.
83:DA3D   8   8   LDA $0F
83:DA3F   8   8   AND #$0F
83:DA41   8   8   BEQ $83:DA92      ; The first nonzero nibble occurs at $A9AD.
83:DA43   8   8   INC $02           ; Latch the event before searching for a free slot.
83:DA45   8   8   JSL $828358       ; The incoming rock already vacated $1428.
```

### 83:DA49

Successful reallocation. X16 on return from the allocator.

```asm
; Source    M   X   Instruction       Interpretation
83:DA49   8  16   BNE $83:DA80
83:DA4B   8  16   INC $0000,X       ; Reactivate the slot.
83:DA4E   8  16   LDA #$17
83:DA50   8  16   STA $000A,X
83:DA53   8  16   STA $000B,X       ; Both identifier and parameter start at $17.
83:DA56   8  16   LDA $18
83:DA58   8  16   STA $0018,X
83:DA5B   8  16   LDA $16
83:DA5D   8  16   STA $0016,X
83:DA60   8  16   LDA $11
83:DA62   8  16   STA $0011,X       ; Copy facing.
83:DA65   8  16   ASL A
83:DA66   8  16   ASL A
83:DA67   8  16   REP #$20
83:DA69  16  16   LDA #$0016
83:DA6C  16  16   BCS $83:DA71      ; Use +22 for right and −22 for left.
83:DA6E  16  16   LDA #$FFEA
83:DA71  16  16   CLC
83:DA72  16  16   ADC $05
83:DA74  16  16   STA $0005,X       ; Only the integer X word changes.
83:DA77  16  16   LDA $08
83:DA79  16  16   SEC
83:DA7A  16  16   SBC #$0008
83:DA7D  16  16   STA $0008,X       ; Integer Y minus eight. Fractional Y survives from the incoming rock.
83:DA80  16  16   SEP #$30          ; Restore both short widths.
```

### 83:DA82

Completion after the throw.

```asm
; Source    M   X   Instruction       Interpretation
83:DA82   8   8   LDA $0F
83:DA84   8   8   BPL $83:DA92      ; Wait until the sign bit appears.
83:DA86   8   8   LDA #$10
83:DA88   8   8   JSL $848F07       ; Restore sequence $10.
83:DA8C   8   8   LDA #$0A
83:DA8E   8   8   STA $01           ; Back to phase ten.
83:DA90   8   8   STZ $02           ; Permit the next attack.
83:DA92   8   8   RTS
```

### 83:A764

Aimed initialization after the common rock setup.

```asm
; Source    M   X   Instruction       Interpretation
83:A764   8   8   LDA #$04
83:A766   8   8   STA $01           ; Phase four.
83:A768   8   8   JSL $84A07C       ; Aim at the current player position.
83:A76C   8   8   STA $0B           ; The stored parameter becomes the raw aim code.
83:A76E   8   8   LDA $11
83:A770   8   8   ASL A
83:A771   8   8   ASL A
83:A772   8   8   LDA $0B
83:A774   8   8   BCC $83:A786      ; Branch left if facing bit six is clear.
83:A776   8   8   CMP #$0D
83:A778   8   8   BCC $83:A77E      ; Both tested rightward codes are below thirteen.
```

### 83:A77E

Rightward lower bound.

```asm
; Source    M   X   Instruction       Interpretation
83:A77E   8   8   CMP #$04
83:A780   8   8   BCS $83:A794      ; Keep code ten in the cave.
83:A782   8   8   LDA #$04          ; Flat-floor code two uses the code-four velocity.
83:A784   8   8   BRA $83:A794
```

### 83:A786

Leftward upper bound.

```asm
; Source    M   X   Instruction       Interpretation
83:A786   8   8   CMP #$1D
83:A788   8   8   BCC $83:A78E      ; The leftward cave shot is below 29.
```

### 83:A78E

Leftward lower bound.

```asm
; Source    M   X   Instruction       Interpretation
83:A78E   8   8   CMP #$14
83:A790   8   8   BCS $83:A794      ; Keep code 22.
```

### 83:A794

Two doubled signed words per effective aim code.

```asm
; Source    M   X   Instruction       Interpretation
83:A794   8   8   ASL A
83:A795   8   8   ASL A
83:A796   8   8   TAX               ; Four-byte stride.
83:A797   8   8   REP #$20
83:A799  16   8   LDA $EE37,X
83:A79C  16   8   ASL A
83:A79D  16   8   STA $1A           ; Signed horizontal velocity.
83:A79F  16   8   LDA $EE39,X
83:A7A2  16   8   ASL A
83:A7A3  16   8   STA $1C           ; Signed upward velocity.
83:A7A5  16   8   SEP #$20
83:A7A7   8   8   JML $8280B4       ; No movement on initialization.
```

### 83:A803

Unobstructed flight while the two players jump clear.

```asm
; Source    M   X   Instruction       Interpretation
83:A803   8   8   JSL $82820A       ; Apply the rates one visit after initialization.
83:A807   8   8   JSL $849B03
83:A80B   8   8   BNE $83:A81C      ; No player impact.
83:A80D   8   8   JSL $82806E
83:A811   8   8   BCS $83:A81C      ; The two shots remain in view until the end of the test.
83:A813   8   8   JSL $8280B4
83:A817   8   8   LDA $0E
83:A819   8   8   BEQ $83:A858
83:A81B   8   8   RTL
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
- Follow markers 28 and 30 past their collisions at ages 224 and 220. Sixty-one more visits give releases at 285 and 281. The body issues (2233,679) and (2853,663) with residual Y fractions 192 and 0. Initialization one visit later sets horizontal speeds −914 and +914 and an upward speed of −456. Next comes the first movement. Jump from release plus six through plus 26. Reload phase returns at plus 25 with timer thirty and the next visit decrements it.
- The separate flat-floor control follows the CommonEnemyIntegrationTests fixture. Use solid material at Y 192, a stationary target at (150,100), a camera top of 16, Crag Man at (100,100) and the two slot bridges. Constructor visit 0 precedes trigger visit 1. Set the seed to $0109 after the second contact. This isolates the actor and rock from scheduler RNG and from the five cave approaches.
- Count the first body call after the collision write as one. It advances from $A99B to $A99E. Call 37 is still at $A9A7 with timer 20. Call 62 issues (122,167). This count applies to both orders. Counting scheduler visits instead gives collision plus 61 with projectile-first dispatch and plus 62 if the parent already ran. The isolated rightward shot stores raw code two and uses code-four rates 722 and 722.
- Two explicit counterfactuals call $84:8F07 on clones after the first body call. Selector seven restarts at $A99B with timer one and issues a shot after 62 further calls. Selector eight restarts at $A9A7 with timer 32 and issues after 37. Neither restart is part of the original acceptance path.
- A07 in docs/parity/cloud-reviews/field-reports-2026-12-27.md. Source comparison to XSharp master 999a448e642383ac27becbd99b747a622864db12. CragMan.TryCatchRock restarts selector eight during the collision. CragManUsesTheReloadGateAndThrowsOnlyAfterReceivingTheFallingRock expects release on the 37th subsequent parent update. The isolated restart reproduces that expectation. The untouched CPU path differs by 25 parent calls. This is a source comparison without a managed runtime or presentation check.
