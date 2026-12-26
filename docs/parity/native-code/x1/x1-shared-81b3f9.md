# X1 — Intro passenger stun round aim, contact and attachment

X1 USA v1.0, $81:B3F9 at headerless file offset $00B3F9. Projectile $16 continues the setup in x1-actor-scrap-robo. Thirty-two integer headings pass through a facing-dependent clamp. Only ten pairs of velocity words are reachable, with one RNG call for a possible doubling. Subsequent flight integrates before contact. A nonzero result selects the attached script and player action $2E. Each attached visit copies integer player position and retains the shot's fractional coordinates.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Group $52 at $AF:C600 | +$0024 | 2 | Selector $12. Add the word to the group base for $AF:C755. Initial duration 2, marker $00 and image $35. | `81:B43F`, `81:B471` |
| Group $52 at $AF:C600 | +$0026 | 2 | Selector $13. Add the word to the group base for $AF:C75D. Initial duration 2, marker $00 and image $37. | `81:B43F`, `81:B471` |
| Actor direct page | +$02 | 1 | Flight or attached step. | `81:B44E`, `81:B467` |
| Actor direct page | +$05 | 2 | Shot integer X, fraction at +$04. | `81:B483` |
| Actor direct page | +$08 | 2 | Shot integer Y, fraction at +$07. | `81:B488` |
| Actor direct page | +$11 | 1 | Facing in bit six. | `81:B402` |
| Actor direct page | +$1A | 2 | Signed horizontal rate. | `81:B418`, `81:B42D`, `81:B430` |
| Actor direct page | +$1C | 2 | Signed upward rate. | `81:B41D`, `81:B432`, `81:B435` |
| Low WRAM | $0000 | 1 | Bearing scratch until the clamp. | `81:B3FD`, `81:B409` |
| Low WRAM | $0BAA | 2 | Player action and step. | `84:A04F`, `84:A052` |
| Low WRAM | $0BD8 | 1 | Player restriction byte. | `84:A055` |
| Low WRAM | $0C16 | 1 | Additional action latch. | `84:A058` |
| Low WRAM | $0C2F | 1 | Bit zero set on entry. | `84:A05D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:B3FA` | `7C A0 84` | encoded | `84:A07C` | `81:B3F9` | Sample the integer origin and player point. Restore D, return the heading in A. |
| `81:B425` | `86 90 84` | encoded | `84:9086` | `81:B424` | One RNG advance after the velocity reads. Saved P restores word A. |
| `81:B440` | `07 8F 84` | encoded | `84:8F07` | `81:B43F` | Flight pose $12. Its first two ticks remain. |
| `81:B45C` | `0A 82 82` | encoded | `82:820A` | `81:B45B` | Integrate both 16.8 coordinates using the existing signed rates. No acceleration. |
| `81:B460` | `03 9B 84` | encoded | `84:9B03` | `81:B45F` | Use the prior visibility byte and the new integer position. The inclusive overlap calculation is in x1-actor-lift-cannon. |
| `81:B46C` | `A2 88 80` | encoded | `80:88A2` | `81:B46B` | Submit CPU request nine. |
| `81:B472` | `07 8F 84` | encoded | `84:8F07` | `81:B471` | Select group $52 pose $13. |
| `81:B476` | `4D A0 84` | encoded | `84:A04D` | `81:B475` | Request player action $2E via $84:A04D. |
| `81:B47A` | `EA 8E 84` | encoded | `84:8EEA` | `81:B479` | Spend a pose tick on either branch, leaving one tick of the new shock image at contact. |
| `81:B494` | `A3 83 82` | encoded | `82:83A3` | `81:B493` | Release the slot. This is a long call, so processing continues below. |
| `81:B498` | `EA 8E 84` | encoded | `84:8EEA` | `81:B497` | Advance once even after release. The caller can still submit the freed slot pointer. |
| `81:B457` | `5B B4` | `81` | `81:B45B` | `81:B450` | Offset $00. Flight. |
| `81:B459` | `7E B4` | `81` | `81:B47E` | `81:B450` | Offset $02. Follow the player. |
| `81:B420` | `D1 C2` | `86` | `86:C2D1` | `81:B41F` | Contact descriptor. The first record has zero offsets and half extents eight by eight. |
| `AF:A0F6` | `00 C6 AF` | encoded | `AF:C600` | `81:B43F` | Group $52. Each selector addresses a relative word from this base. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:C072` | `034072` | `81:B40D` | 64 | 1 | 1 | 64 | Two facing rows, 32 headings per row. |
| `86:EECF` | `036ECF` | `81:B415`, `81:B41A` | 5 | 4 | 2 + 2 | 20 | Operand `86:EEB7`, first byte index 24. Right-facing horizontal and upward word pairs. Other directions are not selected by this caller. |
| `86:EF0F` | `036F0F` | `81:B415`, `81:B41A` | 5 | 4 | 2 + 2 | 20 | Operand `86:EEB7`, first byte index 88. Left-facing horizontal and upward word pairs. Other directions are not selected by this caller. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:B3F9

D the enemy shot, DBR $86, byte A and indexes. Continue after $81:B3F7 set health to one and setup left contact damage zero.

```asm
; Source    M   X   Instruction       Interpretation
81:B3F9   8   8   JSL $84A07C       ; Sample the integer origin and player point. Restore D, return the heading in A.
81:B3FD   8   8   STA $0000         ; Save heading 0 through 31.
81:B400   8   8   LDA #$00
81:B402   8   8   BIT $11           ; BIT reads V from facing bit six even with zero A.
81:B404   8   8   BVC $81:B408
81:B406   8   8   LDA #$20          ; Right-facing table starts 32 bytes later.
81:B408   8   8   CLC
81:B409   8   8   ADC $0000         ; Index stays within 0 through 63.
81:B40C   8   8   TAX
81:B40D   8   8   LDA $C072,X       ; Left clamps to codes 22 through 26, right to 6 through 10.
81:B410   8   8   ASL A
81:B411   8   8   ASL A             ; Four bytes per velocity pair.
81:B412   8   8   TAX
81:B413   8   8   REP #$20
81:B415  16   8   LDA $EEB7,X       ; Signed horizontal rate, right positive. X stays eight bits.
81:B418  16   8   STA $1A
81:B41A  16   8   LDA $EEB9,X       ; Signed vertical rate, up positive.
81:B41D  16   8   STA $1C
81:B41F  16   8   LDA #$C2D1
81:B422  16   8   STA $20           ; DBR-relative contact descriptor.
81:B424  16   8   JSL $849086       ; One RNG advance after the velocity reads. Saved P restores word A.
81:B428  16   8   AND #$0003
81:B42B  16   8   BNE $81:B437      ; Any nonzero low pair of bits keeps the original rate.
81:B42D  16   8   LDA $1A
81:B42F  16   8   ASL A
81:B430  16   8   STA $1A           ; Double horizontal rate.
81:B432  16   8   LDA $1C
81:B434  16   8   ASL A
81:B435  16   8   STA $1C           ; Double vertical rate on the same draw.
81:B437  16   8   SEP #$20
81:B439   8   8   LDA #$52
81:B43B   8   8   STA $16           ; Group $52.
81:B43D   8   8   LDA #$12
81:B43F   8   8   JSL $848F07       ; Flight pose $12. Its first two ticks remain.
81:B443   8   8   RTL               ; No movement or presentation on setup.
```

### 81:B44E

The lifetime branch in x1-actor-scrap-robo has accepted the previous integer position.

```asm
; Source    M   X   Instruction       Interpretation
81:B44E   8   8   LDX $02
81:B450   8   8   JSR ($B457,X)     ; Offset zero flies and offset two attaches. Both return to $81:B453 for presentation.
```

### 81:B45B

Flight and conditional attachment.

```asm
; Source    M   X   Instruction       Interpretation
81:B45B   8   8   JSL $82820A       ; Integrate both 16.8 coordinates using the existing signed rates. No acceleration.
81:B45F   8   8   JSL $849B03       ; Use the prior visibility byte and the new integer position. The inclusive overlap calculation is in x1-actor-lift-cannon.
81:B463   8   8   BEQ $81:B479      ; Z set advances flight. For a nonzero contact result, attachment starts without snapping to player coordinates yet.
81:B465   8   8   LDA #$02
81:B467   8   8   STA $02           ; Step two for the next visit.
81:B469   8   8   LDA #$09
81:B46B   8   8   JSL $8088A2       ; Submit CPU request nine.
81:B46F   8   8   LDA #$13
81:B471   8   8   JSL $848F07       ; Select group $52 pose $13.
81:B475   8   8   JSL $84A04D       ; Request player action $2E via $84:A04D.
81:B479   8   8   JSL $848EEA       ; Spend a pose tick on either branch, leaving one tick of the new shock image at contact.
81:B47D   8   8   RTS
```

### 81:B47E

Already attached. No second integration or contact attempt.

```asm
; Source    M   X   Instruction       Interpretation
81:B47E   8   8   REP #$20
81:B480  16   8   LDA $0BAD
81:B483  16   8   STA $05           ; Copy the player's integer X while retaining the shot's fraction.
81:B485  16   8   LDA $0BB0
81:B488  16   8   STA $08           ; Copy integer Y in the same way.
81:B48A  16   8   SEP #$20
81:B48C   8   8   LDA $0BCF
81:B48F   8   8   AND #$7F
81:B491   8   8   BNE $81:B497      ; Zero low seven bits is the sole health release condition here.
81:B493   8   8   JSL $8283A3       ; Release the slot. This is a long call, so processing continues below.
81:B497   8   8   JSL $848EEA       ; Advance once even after release. The caller can still submit the freed slot pointer.
81:B49B   8   8   RTS
```

### 84:A04D

Player transition, program bank $84. D is still the projectile and the writes are absolute.

```asm
; Source    M   X   Instruction       Interpretation
84:A04D   8   8   LDA #$2E
84:A04F   8   8   STA $0BAA         ; Enter mode $2E. Its indexed handler is $81:8E86 in x1-service-819588.
84:A052   8   8   STZ $0BAB         ; Clear the player step, selecting $81:8E91.
84:A055   8   8   STA $0BD8         ; Write the same value to the status byte.
84:A058   8   8   STA $0C16         ; Record the selected action.
84:A05B   8   8   LDA #$01
84:A05D   8   8   TSB $0C2F         ; Set bit zero without losing unrelated bits.
84:A060   8   8   RTL
```

## Sources

- `docs/parity/native-code/x1/x1-actor-scrap-robo.md`
- `docs/parity/native-code/x1/x1-shared-84a097.md`
- `docs/parity/native-code/x1/x1-service-849b03.md`
- `docs/parity/native-code/x1/x1-actor-lift-cannon.md`
- `docs/parity/native-code/x1/x1-service-819588.md`
- `docs/parity/x1-intro/rescue-shot.md`
- `docs/parity/x1-intro/README.md`
- `XSharp.Enemies.X1/Enemies/Functional/IntroArmorCombat.cs`
- `XSharp.Enemies.X1/Enemies/Functional/IntroArmorEncounter.cs`
- `XSharpShared/Engine/Enemies/X1/X1FlammingleData.g.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharpShared/Engine/Consts.cs`
- `XSharp.Tests/IntroRoadAttackerTests.cs`
- `tools/parity/test_x1_bank81_actors.py`

## Open questions

- Regression case. Check all 32 headings on both facing rows against all four low RNG outcomes. With +$0E nonzero and player descriptor $86:A552, horizontal separation 14 or vertical separation 22 still reaches the contact-device boundary. Distances 15 and 23 fail. On a separate accepted-return fixture, the new script has one tick left and the shot follows the player on the next update.
- IntroStunMotion.Aim and Advance use the same clamp, scale and integer attachment. Its Touches predicate uses strict inequalities against the sum of half extents, rejecting both equality cases for the standing HITBOX. Compare first contact in an approach that lands exactly on an edge. The prior rescue trace does not establish these boundary cases.
- Address correction for this revision. $81:B47B is inside the call at $81:B479. Script selection is $81:B471 and the player-mode request is $81:B475, with $84:A052 clearing the step. The probes stop before $84:9D07 on actual overlap. The contact-return test is independent and establishes no cartridge response. No equivalent X2 or X3 event is claimed.
