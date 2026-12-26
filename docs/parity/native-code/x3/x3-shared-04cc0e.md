# X3 — Charged Frost Shield projectile scan, response codes and reused rotor slot

$04:CC0E (headerless file offset $024C0E). The held shield calls with M8, DBR=$06 and D at the weapon after decrementing the timer. The first overlapping eligible slot can stop the search, be skipped, or lose four words. No owner backlink is cleared. The active Earth Commander scenario shows that a newly allocated arc can still present its predecessor's bounds before its first projectile visit.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Held parent at D | +$30 | 1 | Nonzero suppresses the search. | `04:CC10` |
| Held parent at D | +$0E | 1 | Nonzero previous status permits the search. | `04:CC14` |
| Projectile at X | +$00 | 2 | Live byte and mode. Skip slots with active bit 6 set. Preserve other eligible flag combinations until interception. | `04:CC1B`, `04:CC35` |
| Projectile at X | +$02 | 2 | Substate and adjacent state byte. | `04:CC38` |
| Projectile at X | +$0E | 2 | Submission and marker cleared together. | `04:CC3B` |
| Projectile at X | +$28 | 1 | Contact response, independent of the damage byte at +$26. | `04:CC2A` |
| Projectile at X | +$2C | 2 | Only the first two bytes of this area are reset. | `04:CC3E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:CC25` | `5C CC 04` | encoded | `04:CC5C` | `04:CC24` | Shared primary overlap comparator, signed offsets and inclusive edges. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:CC0E

Gate on the weapon's receiver lock and previous submission.

```asm
; Source    M   X   Instruction       Interpretation
04:CC0E   8   8   REP #$10          ; Called by $01:BC29 for a dry held parent. Only X and Y widen. This path leaves +$27 untouched.
04:CC10   8  16   LDA $30
04:CC12   8  16   BNE $04:CC57      ; A nonzero +$30 returns zero without examining a projectile.
04:CC14   8  16   LDA $0E
04:CC16   8  16   BEQ $04:CC57      ; Check the entire +$0E byte after the weapon walker clears its high bit. The new pose has not been sampled yet.
04:CC18   8  16   LDX #$1318        ; First of eight hostile projectile slots.
```

### 04:CC1B

Classify live slots in address order.

```asm
; Source    M   X   Instruction       Interpretation
04:CC1B   8  16   LDA $0000,X
04:CC1E   8  16   BEQ $04:CC49      ; Skip a zero active byte regardless of +$01.
04:CC20   8  16   BIT #$40
04:CC22   8  16   BNE $04:CC49      ; Skip bit 6. Bit 7 alone is eligible.
04:CC24   8  16   JSL $04CC5C       ; The existing $04:CC5C listing covers the geometry. Both descriptor pointers must be nonzero. Neither the projectile lock nor its prior submission byte gates this call.
04:CC28   8  16   BCC $04:CC49
04:CC2A   8  16   LDA $0028,X       ; Read +$28 after contact. Zero stops without clearing anything.
04:CC2D   8  16   BEQ $04:CC46
04:CC2F   8  16   CMP #$0D
04:CC31   8  16   BEQ $04:CC49      ; $0D continues to later slots. Any other nonzero byte clears the matching slot.
```

### 04:CC33

Clear only four words and return A=1.

```asm
; Source    M   X   Instruction       Interpretation
04:CC33   8  16   REP #$20
04:CC35  16  16   STZ $0000,X       ; Zero activity and primary mode.
04:CC38  16  16   STZ $0002,X       ; Clear the substate pair.
04:CC3B  16  16   STZ $000E,X       ; Clear submission and marker.
04:CC3E  16  16   STZ $002C,X       ; Clear +$2C..2D. Position, ID, descriptor, response and owner fields survive.
04:CC41  16  16   SEP #$30
04:CC43   8   8   LDA #$01          ; Return A=1 with N=Z=0. C still reflects the response comparison against $0D, so it cannot serve as a success bit.
04:CC45   8   8   RTL
```

### 04:CC46

Return zero with both N and Z set.

```asm
; Source    M   X   Instruction       Interpretation
04:CC46   8  16   SEP #$B0          ; A=0 from the response load, Z set. SEP forces N as well as byte widths. The next slot is untouched.
04:CC48   8   8   RTL
```

### 04:CC49

Advance by 64 through $14D8.

```asm
; Source    M   X   Instruction       Interpretation
04:CC49   8  16   REP #$21          ; Clear carry while widening A.
04:CC4B  16  16   TXA
04:CC4C  16  16   ADC #$0040
04:CC4F  16  16   TAX
04:CC50  16  16   CMP #$1518        ; Compare against the exclusive boundary $1518.
04:CC53  16  16   SEP #$20          ; Restore byte A without disturbing carry.
04:CC55   8  16   BCC $04:CC1B
```

### 04:CC57

Return zero without the blocked-contact sign flag.

```asm
; Source    M   X   Instruction       Interpretation
04:CC57   8  16   SEP #$30          ; Gate failure or exhaustion returns A=0, Z=1 and N=0. The Frost Shield caller does not branch on the result.
04:CC59   8   8   LDA #$00
04:CC5B   8   8   RTL
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/x3-frost-shield/README.md`
- `docs/parity/x3-frost-shield/native/charged.asm`
- `XSharp/Engine/Players/X3ChargedFrostShieldControl.cs`
- `XSharp.Tests/X3ChargedFrostShieldTests.cs`
- `XSharp/Engine/Entities/Weapons/X3FrostShieldWeapon.cs`
- `docs/parity/native-code/x3/x3-buster-hit.md`
- `docs/parity/native-code/x3/x3-actor-earth-commander.md`
- `docs/parity/native-code/x3/x3-pool-f8d8-03.md`
- `docs/parity/native-code/x3/x3-pool-f8d8-04.md`
- `docs/parity/native-code/x1/x1-rolling-shield.md`
- `docs/parity/native-code/x2/x2-pool-f90d-16.md`
- `docs/parity/x23-movies/shield-scan.csv`
- `tools/parity/extract_x23_movie_checks.py`
- `XSharp/Engine/Entities/INativeProjectileContact.cs`
- `XSharp.Enemies.X3/Enemies/Functional/EarthCommanderParts.cs`
- `XSharp.Tests/FrostShieldIntegrationTests.cs`

## Open questions

- Regression in test_x3_frost_scan.py. Reverse a held shield after two shots touch the old corner. The first is cleared before $01:8C24 moves the shield. The second survives the next scan. Nine independent reconstructions of the 29 center-offset records in shield-scan.csv reproduce clears at (frame,slot) (2972,0), (2973,5), (3137,4). The CSV describes centers. The tests invert the unflipped bank-$06 offsets and establish geometry at the supplied sample, without replaying the movie.
- The X1 $84:9BC8 and X2 $08:D81F controls also stop on response zero. Both clear the first colliding slot for response $0D or live flag $41, where X3 skips that slot and clears the next.
- Timed CPU case. Use stage 01 footing (2495,1439), a formed left-facing shield at (2481,1435), and admit Earth Commander at (2481,1469) on visit 45. On 46 the projectile pass installs $D14D, then the body copies Y=1468 to the rotor. Its center is now 21 pixels below the shield, an inclusive hit. Starting one pixel farther delays removal to 47. The body keeps writing to the released slot through its +$3C link.
- On 54 the regular volley reuses $1318 for $04/00. The weapon scan still sees the old $D14D and clears the new slot. The second arc at $1358 has no initial descriptor. Clearing just $1318+$20 before allocation lets both reach $04:EC1E on 55. This is a controlled placement with the real enemy, projectile and delayed weapon walkers. It makes no claim about spawn coordinates in the movie.
- XSharp. The historical EarthCommanderRotor sets ContactDamage to zero. Native initialization $04:EB42..46 separately sets +$26=0 and +$28=3. X3FrostShieldWeapon.Intercept falls back to ContactDamage for a null ShieldResponse. The existing FrostShieldIntegrationTests use a synthetic projectile with the response as damage. Exercise the real rotor, then test stale descriptor reuse separately before asserting parity.
