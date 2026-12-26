# X2 — Crystal Snail ejection expiry, trail reuse and small-slot display visits

Entry `$03:EBB3` at file offset `$01EBB3` in the unheadered image. X2 USA. D selects a 32-byte slot from $1818..$1D17, DBR=$06, M8/X8. The ordinary type-one walker at $00:D008 runs after the boss. ID $10 consumes a four-byte row on its first visit. Subsequent action $0E visits decrement +$1F before animation and display. Zero releases the header via $00:DB5C. By contrast the already listed action $10 at $03:EBC3 checks the prior animation sign, then advances, moves and submits. This comparison connects both Crystal Snail constructors to the shared effect code without assigning their lifetimes to other users of ID $10.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Small ID $10 at D | +$12 | 1 | Display routing byte zero for ejection or six for the trail. | `03:EAF5` |
| Small ID $10 at D | +$16 | 1 | Group $2E for both effects. | `03:EAFA` |
| Small ID $10 at D | +$1F | 1 | Remaining ejection countdown, decremented only after setup. | `03:EBB3` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:EB16` | `B3 EB` | `03` | `03:EBB3` | `03:EB05` | Action $0E uses the ejection countdown. |
| `03:EBB8` | `5C DB 00` | encoded | `00:DB5C` | `03:EBB7` | Tail call header and display retirement without a final submit. |
| `03:EBBC` | `73 C6 08` | encoded | `08:C673` | `03:EBBB` | Advance the current script even if the marker sign is already set. |
| `03:EBC0` | `59 D8 00` | encoded | `00:D859` | `03:EBBF` | Submit at the stored position without integrating velocity. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:E82B` | `03682B` | `03:EAD0`, `03:EAF7`, `03:EAFC`, `03:EAF2` | 2 | 4 | 1 + 1 + 1 + 1 | 8 | Operand `06:E7EF`, first byte index 60. Subtypes $0F and $10 select the four fields at $06:E82B and $06:E82F, in resource, group, selector and routing order. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:EACD

Identify the descriptor index and its first field on the existing setup path.

```asm
; Source    M   X   Instruction       Interpretation
03:EACD   8   8   ASL A             ; The setup path has already consumed +$0B into A and cleared it.
03:EACE   8   8   ASL A             ; Four bytes per row.
03:EACF   8   8   TAY               ; Y indexes the row.
03:EAD0   8   8   LDA $E7EF,Y       ; Read the resource key.
```

### 03:EAF2

Tie the remaining row fields to the ejection and trail fixtures.

```asm
; Source    M   X   Instruction       Interpretation
03:EAF2   8   8   LDA $E7F2,Y       ; Read the fourth byte first.
03:EAF5   8   8   STA $12           ; Store the display routing value.
03:EAF7   8   8   LDA $E7F0,Y       ; Read the second byte.
03:EAFA   8   8   STA $16           ; Save program group.
03:EAFC   8   8   LDA $E7F1,Y       ; Read the third byte as the initial selector. The existing $03:EAFF tail submits it to $08:C690.
```

### 03:EB05

Link the ejection branch to the established dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
03:EB05   8   8   JMP ($EB08,X)     ; X is the even action byte loaded from +$02. Other ID $10 paths have independent lifetimes.
```

### 03:EBB3

Consume the ejection counter before testing for expiry.

```asm
; Source    M   X   Instruction       Interpretation
03:EBB3   8   8   DEC $1F           ; Decrement a byte. The creator writes 90.
03:EBB5   8   8   BNE $03:EBBB      ; A nonzero remainder advances the script.
03:EBB7   8   8   JML $00DB5C       ; Tail call header and display retirement without a final submit.
```

### 03:EBBB

Keep animating until the counter expires.

```asm
; Source    M   X   Instruction       Interpretation
03:EBBB   8   8   JSL $08C673       ; Advance the current script even if the marker sign is already set.
03:EBBF   8   8   JML $00D859       ; Submit at the stored position without integrating velocity.
```

## Sources

- `docs/parity/native-code/x2/x2-actor-beetron.md`
- `docs/parity/native-code/x2/x2-actor-66.md`
- `docs/parity/native-code/x2/x2-actor-jelly-seeker.md`
- `docs/parity/native-code/x2/x2-shared-03909e.md`
- `docs/parity/native-code/x2/x2-shared-07c021.md`
- `docs/parity/native-code/x2/x2-shared-08c375.md`
- `docs/parity/native-code/x2/x2-crystal-snail.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `MegaEDXCore/Research/mmx2-crystal-snail.json`
- `docs/bosses/review/crystal-snail/Projectiles.md`
- `docs/bosses/review/crystal-snail/Timing.md`
- `XSharp.Bosses.X2/CrystalSnailShot.cs`
- `XSharp.Bosses.X2/Controllers/CrystalSnailControl.cs`
- `tools/parity/test_x2_bank07_snail_effects.py`

## Open questions

- ejection_samples starts the stage-six actor fixture at (5584,681+76/256), camera (5376,512), player (5547,687), HP 32 and an admitted pose-two Magnet Mine. Each unhooked pass starts at $00:CEAB and stops before $00:CF3C. Clock starts at one on the hit turn t0. $07:BF68 creates ID $10/$0F with action $0E and count 90 at t10. $00:CF39 dispatches that slot on the same turn. Initialization consumes the subtype and selects group $2E program ten. No $00:D859 submission is made for that effect on t10.
- There are 89 submissions at t11..99. The negative marker at t97 does not end action $0E. At t100 the boss sets $1F56 for the physical shell before $03:EBB3 decrements the effect to zero and clears the first two words and +$0E word. A directed $1F29 hold at t10,11,13,16 makes $00:D02D skip the positive header each time. Only t16 can resubmit a previous image. The effect now expires t104 despite the same t100 launch.
- rise_samples uses player (5400,687), $09D6=31, clock zero and a forced-rush latch of eight through t1, clear thereafter. The first trail allocation at t32 enters action $10 with subtype $10 and group $2E program nineteen. Its first visit initializes. Visits two through nine move and submit. The tenth clears the header at t41, preserving fractions 232 and 168. The next allocation at t42 returns to $1818 and replaces integer coordinates with (5584,637). With signed velocity (−99,−501 upward) the t43 submission has (5584+133/256,639+157/256). No fractions or allocation results are injected.
- CrystalSnailShot.Allocate rounds the origin down. Starting from zero fractions would instead yield (5583+157/256,638+245/256) for that movement. OnThink marks the Eject role visible on calls 1..91 and Trail on 1..9, with removal requests on 92 and 10 respectively. Compare the pool-release callback and first visible draw independently. CPU submissions do not prove visible pixels or a one-to-one mapping between controller calls, creation frames and rendering.
