# X2 — Violen pre-volley effect in the forty-slot pool

Entry `$29:AE23` at file offset `$14AE23` in the unheadered image. Action $08 reaches $29:A54D while arming the ten-attempt volley. Every nonterminal interval visit calls this helper before the ordinary animation step. D points to Violen, DBR=$06 and M8/X8. Only ticks divisible by four attempt allocation through $00:DA97. Success creates small type $10 argument $26 with the parent attributes and integer coordinates. It consumes no random values. This request uses $1818..1CF8 independently of the eight-slot $1318 projectile pool. The terminal visit sets up the volley and skips the effect. All exits are short with byte registers. The skip leaves flags from the tick mask, exhaustion returns with Z clear and success retains the N/Z result of the integer Y copy.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Violen D | +$33 | 1 | Delay preceding the ten-attempt volley. | `29:A54D`, `29:A54F` |
| Violen D | +$11 | 1 | Source attributes passed without a mask. | `29:AE3D` |
| Low WRAM | $09CC | 1 | Low two bits must be zero. | `29:AE23`, `29:AE26` |
| Small slot X | +$00 | 2 | Requires a free header word, sets low byte one. | `29:AE2A`, `29:AE30` |
| Small slot X | +$04 | 6 | Fraction and integer coordinates. Only +$05 and +$08 receive word writes. | `29:AE44` |
| Small slot X | +$0A | 2 | Local ID and argument $10/$26. | `29:AE35`, `29:AE3A` |
| Small slot X | +$11 | 1 | Parent attributes, subject to later type-ten initialization. | `29:AE3F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `29:A55F` | `23 AE` | `29` | `29:AE23` | `29:A55E` | One attempt before the normal animation step. |
| `29:AE2B` | `97 DA 00` | encoded | `00:DA97` | `29:AE2A` | Search the small pool with a word status check. X returns wide. |
| `29:AE45` | `D4 E2 08` | encoded | `08:E2D4` | `29:AE44` | $08:E2D4 copies the two integer words. Fractions and +$02 are untouched. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 29:A54D

Parent countdown in x2-pool-fa37-28.

```asm
; Source    M   X   Instruction       Interpretation
29:A54D   8   8   DEC $33           ; Decrement first.
29:A54F   8   8   BNE $29:A55E      ; Only a nonzero result reaches the effect request.
```

### 29:A55E

Parent call on nonterminal visits.

```asm
; Source    M   X   Instruction       Interpretation
29:A55E   8   8   JSR $AE23         ; One attempt before the normal animation step.
```

### 29:AE23

Logic parity and free-slot gates.

```asm
; Source    M   X   Instruction       Interpretation
29:AE23   8   8   LDA $09CC
29:AE26   8   8   AND #$03          ; Modulo four.
29:AE28   8   8   BNE $29:AE4A      ; An off tick skips the entire allocator.
29:AE2A   8   8   JSL $00DA97       ; Search the small pool with a word status check. X returns wide.
```

### 29:AE2E

Small type $10, argument $26.

```asm
; Source    M   X   Instruction       Interpretation
29:AE2E   8  16   BNE $29:AE48      ; Restore byte indexes on exhaustion.
29:AE30   8  16   INC $0000,X       ; Claim the slot.
29:AE33   8  16   LDA #$10
29:AE35   8  16   STA $000A,X       ; Set the local type.
29:AE38   8  16   LDA #$26
29:AE3A   8  16   STA $000B,X       ; Set the argument consumed on initialization.
29:AE3D   8  16   LDA $11
29:AE3F   8  16   STA $0011,X       ; Copy all source attribute bits.
29:AE42   8  16   REP #$20          ; Widen A before copying coordinates.
29:AE44  16  16   JSL $08E2D4       ; $08:E2D4 copies the two integer words. Fractions and +$02 are untouched.
```

### 29:AE48

Exit after allocation. The off tick enters directly at RTS.

```asm
; Source    M   X   Instruction       Interpretation
29:AE48  16  16   SEP #$30          ; Normalize both widths after either allocator outcome.
29:AE4A   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-pool-fa37-28.md`
- `docs/parity/native-code/x2/x2-pool-f653-34.md`
- `docs/parity/native-code/x2/x2-fortress-boss.md`
- `docs/parity/native-code/x2/x2-actor-crash-roader.md`
- `docs/parity/native-code/x2/x2-shared-03909e.md`
- `docs/bosses/X2.md`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`
- `XSharp.Enemies.X2/Enemies/Functional/CannonDriverEffects.cs`
- `tools/parity/test_x2_banks15_29.py`

## Open questions

- Exercise countdown values one and two on eight tick phases. With a free slot a status increment precedes the type, argument, attribute and integer coordinate stores. Distinct fractions and a seeded +$02 survive. The ordinary zero-state fixture initializes at $03:EAC3 from the four bytes at $06:E887. The script starts at +$14=$DBE9 with duration two. Visits 2..5 advance and submit without moving. Visit six releases via $03:EB28. A nonzero retained +$02 would select another handler and is outside that lifetime claim.
- X2ActorDispatcher uses an eight-slot projectile pool for original slots. Routing this effect through that pool could change capacity during the volley. CannonDriverEffects.Ambient has the same four-tick test but draws twice after reservation and seeds an upward moving subtype. Violen copies integer positions with no such draws. The boss inventory still lists the roaming and fortress encounters separately.
- Verify the actual starting tick and retained action at the first slot reuse, including intervening restricted passes. The test reaches the last slot and full-pool exit. It stops at the animation helper boundary on the parent to keep effect admission separate from marker timing.
