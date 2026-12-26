# X3 — Victoroid destruction, late weapon-column choice and same-visit release

$07:D508 (headerless file offset $03D508). Continue the ordinary body at the +$02 zero edge of $07:D504. A lethal $04:CB74 result installs +$01/$02 = 04/00 and +$36 = 64 at $07:D4F1. The first zero-count visit samples the shared column again. A hit against a second enemy can therefore change the first reward even during that last pass, depending on slot order. These are X3 enemy updates, with weapon descriptors supplied for the two stage 04 markers. They do not establish player input timing.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Enemy D | +$01 | 2 | Dispatch offsets in bytes. State 04/00 waits, 04/04 skips the wait, burst and reward. | `07:D54F`, `07:D551` |
| Enemy D | +$36 | 1 | Death countdown reusing the field from ordinary attack preparation. | `07:D52B`, `07:D56E` |
| WRAM | $0000 | 10 | Signed offset words, X/Y masks and clock mask. The burst helper may overwrite the scratch words. | `07:D50D`, `07:D513`, `07:D519`, `07:D51C`, `07:D522` |
| WRAM | $1F2F | 1 | Shared weapon column last stored by $04:CF03 on this path. The defeated body holds no private copy here. | `07:D553` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:D528` | `FB D6 04` | encoded | `04:D6FB` | `07:D527` | Gate command and effect generation on the logic clock. |
| `07:D548` | `36 D6 02` | encoded | `02:D636` | `07:D547` | Request the body in the display queue. |
| `07:D569` | `E5 D5 04` | encoded | `04:D5E5` | `07:D568` | Consume one reward draw with row in A.low. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:BC26` | `033C26` | `07:D556` | 38 | 1 | 1 | 38 | Override classes for the 38 reviewed weapon columns. There is no bounds check at this site. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:D508

Build the burst arguments before testing the timer, including the zero visit.

```asm
; Source    M   X   Instruction       Interpretation
07:D508   8   8   REP #$20          ; $07:D41D indexes $07:D423 by +$01. Arrival here has D = enemy, DBR $06, M8/X8, A.low = 0 and Z set.
07:D50A  16   8   LDA #$FFF0        ; Signed offsets −16 on both axes. Absolute stores address low WRAM through DBR.
07:D50D  16   8   STA $0000
07:D510  16   8   LDA #$FFF0
07:D513  16   8   STA $0002
07:D516  16   8   LDA #$0023        ; Mask the coordinate draws with $23 on each axis. The masked values are 0..3 and 32..35.
07:D519  16   8   STA $0004
07:D51C  16   8   STA $0006
07:D51F  16   8   LDA #$000F        ; Allow the visual request every 16 logic ticks, synchronizing it with the command gate.
07:D522  16   8   STA $0008
07:D525  16   8   SEP #$20
07:D527   8   8   JSL $04D6FB       ; $04:D6FB with M8/X8. At $09CC & $0F = 0, consume one command draw and two coordinate draws, then attempt effect $0508.
07:D52B   8   8   LDA $36
07:D52D   8   8   BEQ $07:D54D      ; Test before decrement. An initial value of 64 reaches this edge 65 enemy passes after the lethal hit.
07:D52F   8   8   CMP #$20
07:D531   8   8   BPL $07:D53D      ; Use N after CMP. For the reachable 1..64, branch at 32 and above.
07:D533   8   8   CMP #$10
07:D535   8   8   BPL $07:D543      ; For 16..31 take the four-step mask.
07:D537   8   8   AND #$07          ; For 1..15 post only at eight.
07:D539   8   8   BNE $07:D56E      ; All skipped posts still decrement.
07:D53B   8   8   BRA $07:D547
```

### 07:D53D

Every even value from 64 through 32.

```asm
; Source    M   X   Instruction       Interpretation
07:D53D   8   8   AND #$01          ; Seventeen possible queue requests in the first interval.
07:D53F   8   8   BNE $07:D56E
07:D541   8   8   BRA $07:D547
```

### 07:D543

Four-step interval and the common post.

```asm
; Source    M   X   Instruction       Interpretation
07:D543   8   8   AND #$03          ; Post at 28, 24, 20 and 16.
07:D545   8   8   BNE $07:D56E
07:D547   8   8   JSL $02D636       ; All intervals call $02:D636 without advancing the ordinary action or testing another shot for this body.
07:D54B   8   8   BRA $07:D56E      ; The helper result cannot postpone the countdown.
```

### 07:D54D

The shared column is sampled after the final burst and before drawing.

```asm
; Source    M   X   Instruction       Interpretation
07:D54D   8   8   LDA #$04          ; Repeat outer offset four and install nonzero inner offset four before the call. The release below clears both.
07:D54F   8   8   STA $01
07:D551   8   8   STA $02
07:D553   8   8   LDX $1F2F         ; X8 loads the last accepted column, including a hit in an earlier enemy slot on this very pass.
07:D556   8   8   LDA $BC26,X       ; DBR $06. Zero uses default row four. One selects health. The second nonzero class selects ammo.
07:D559   8   8   BEQ $07:D566
07:D55B   8   8   DEC A             ; Decrement only A, leaving the global column intact.
07:D55C   8   8   BEQ $07:D562
07:D55E   8   8   LDA #$08          ; Weapon columns 7 and 16 select row eight.
07:D560   8   8   BRA $07:D568
```

### 07:D562

Health override.

```asm
; Source    M   X   Instruction       Interpretation
07:D562   8   8   LDA #$07          ; Columns 13, 22 and 33 select row seven.
07:D564   8   8   BRA $07:D568
```

### 07:D566

Default and common dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:D566   8   8   LDA #$04          ; Default row four. Draw 127 yields no item. Draw 128 gives small health.
07:D568   8   8   JSL $04D5E5       ; One roll via $04:D5E5. All three rows apply the same first-free rule to any successful item request.
07:D56C   8   8   BRA $07:D571      ; Branch immediately to $07:D571. $02:D917 clears the link marker when present, then words +$00, +$02 and +$0E. Returns M8/X16.
```

### 07:D56E

The delayed path leaves the slot occupied for one more visit.

```asm
; Source    M   X   Instruction       Interpretation
07:D56E   8   8   DEC $36           ; M8/X8. DEC supplies N/Z. One becomes zero with Z set, leaving +$01 = 4 and +$02 = 0.
07:D570   8   8   RTS               ; RTS returns to the outer RTL at $07:D422. D and DBR survive. Carry, overflow and working registers are scratch.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-victoroid.md`
- `docs/parity/native-code/x3/x3-actor-victoroid-customer.md`
- `docs/parity/native-code/x3/x3-buster-hit.md`
- `docs/parity/native-code/x3/x3-actor-hamma-hamma.md`
- `docs/parity/native-code/x3/x3-shared-39954c.md`
- `XSharp.Enemies.X3/Enemies/Functional/Victoroid.cs`
- `XSharp.Enemies.X3/Enemies/Functional/X3WeaponDrops.cs`
- `XSharp.Tests/X3VictoroidCombatTests.cs`
- `XSharp.Tests/X3VictoroidReviewTests.cs`

## Open questions

- Regression. test_x3_victoroid_drop runs both ordinary stage 04 markers at (704,1968) and (928,1952) with camera (688,1808), a fixed player and a common shot box. Column zero kills a one-HP target at t0. Column 13 against the other reduces 30 to 15 HP and changes draw 127 to small health if the hit precedes the t65 selection. At t65 the $0D18 hit precedes selection by $0D58, while the reverse order leaves the first choice intact. Columns 12 and 21 stop before writing $1F2F.
- With the clock held at one, 22 body requests and one RNG draw isolate selection. With phase 15 plus elapsed visits, bursts at 1, 17, 33, 49 and 65 precede that last roll. A seed of 126 before t65 then gives final RNG word $28B8, versus $017F without a burst.
- XSharp. Victoroid.OnDamaged chooses dropRow at the fatal hit. UpdateDefeat samples that saved row on the zero visit, then the Dropped branch schedules removal on the next step. docs/parity/native-victoroid-drop compares two targets, both slot orders and fixed RNG inputs. The native slot clear and managed MarkedToRemove flag are distinct observations. Neither proves when the next allocation can reuse a slot.
- This is the ordinary subtype. Customer armor, actual weapon travel, occupancy reached by a player route and final OAM visibility are outside the fixture. No equivalent enemy or transfer of the shared column rule to X1 or X2 is assumed.
