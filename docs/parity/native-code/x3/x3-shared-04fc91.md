# X3 — Victoroid horizontal shot, previous display flag and lifetime

$04:FC91 (headerless file offset $027C91). The first movement of a newly allocated horizontal shot cannot hit the player on the tested path. The contact helper uses the display flag from an earlier submission, then the animation and remaining lifetime decide whether to submit the new position. The shot still tests contact during skipped draws and on its final movement when that earlier flag remains set. The ordinary and Customer variants move 96 and 80 times respectively. Both wait one more dispatch before freeing the record.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile | +$01 | 2 | Phase and action. $02/$02 while moving, then $04/$04 after the last movement. | `04:FD4F`, `04:FD51` |
| Projectile | +$0E | 1 | Prior display eligibility survives the sweep as low bits. A new display request updates this byte only after collision. | `04:FC95`, `04:FD58` |
| Projectile | +$10 | 1 | Cached attributes, including bit six for the positive direction in these fixtures. The blink code compares all eight bits. | `04:FD3D` |
| Projectile | +$17 | 1 | Pose byte after the animation step. Compare only bits zero through six with the frame index. | `04:FC99` |
| Projectile | +$1A | 4 | Signed 8.8 velocities. The two speeds per direction are $0300 and $0400 in magnitude. The second word is zero. | `04:FC91` |
| Projectile | +$20 | 2 | Collision pointer $D29F in bank $06. The horizontal and vertical radii in each five-byte row are seven and three. | `04:FC95` |
| Projectile | +$26 | 2 | The tested projectile carries $04 at both +$26 and +$27. The latter must be nonzero to take the ordinary contact path. | `04:FC95` |
| Projectile | +$36 | 1 | Countdown after integration. Starts at $60, reduced by $10 for a nonzero owner subtype in the initialization routine. | `04:FD2F`, `04:FD33` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:FC92` | `C2 D7 02` | encoded | `02:D7C2` | `04:FC91` | Apply motion in the current direct page. |
| `04:FC96` | `31 CB 04` | encoded | `04:CB31` | `04:FC95` | Test player or vehicle contact before the display refresh. |
| `04:FC9A` | `4A B9 04` | encoded | `04:B94A` | `04:FC99` | Advance the current animation. |
| `04:FC9E` | `2F FD` | `04` | `04:FD2F` | `04:FC9D` | Consume lifetime, select display interval or queue silent release. |
| `04:FD59` | `36 D6 02` | encoded | `02:D636` | `04:FD58` | Update the display byte and request the selected list when inside the window. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:FC91

Body #1E launches projectile #0E/02. Active phase $02 and action $02 reach this JSR target via $04:FC34 and word $04:FC41. D is the projectile slot, DBR=$06, M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
04:FC91   8   8   JSL $02D7C2       ; Apply the velocity first. Horizontal speed is ±3 or ±4 pixels and VY is zero. The ordinary sweep saved the previous integer coordinates at +$22 and +$24.
04:FC95   8   8   JSL $04CB31       ; Check damage at the new coordinates with the surviving +$0E byte. The result does not branch to impact or stop the remaining work.
04:FC99   8   8   JSL $04B94A       ; Advance animation before testing the countdown. The selected frame, masked to seven bits, is 27 + ((movement / 2) & 1) using integer division.
04:FC9D   8   8   JSR $FD2F         ; Call the blink helper with byte registers. This is the first possible display request for this action in this visit.
04:FCA0   8   8   RTS               ; Return to $04:FC37. The caller does not use the contact result as a branch condition.
```

### 04:FD2F

Reduce the lifetime and choose an interval from the new count. The BPL tests consume N from byte subtraction.

```asm
; Source    M   X   Instruction       Interpretation
04:FD2F   8   8   DEC $36           ; Consume one movement. The initial values $60 and $50 become $5F and $4F on the first visit.
04:FD31   8   8   BEQ $04:FD4D      ; A zero result retires before any display call.
04:FD33   8   8   LDA $36
04:FD35   8   8   CMP #$30          ; In the initialized range a count of 48 or more always submits.
04:FD37   8   8   BPL $04:FD58
04:FD39   8   8   CMP #$20          ; Counts 32 through 47 use the every-other-visit branch.
04:FD3B   8   8   BPL $04:FD47
04:FD3D   8   8   CMP $10           ; Read direct-page +$10. This is the cached attribute byte. With $26 or $66 and counts 1 through 31, N is always set.
04:FD3F   8   8   BPL $04:FD54      ; A nonnegative byte difference selects the four-visit mask. Synthetic attributes zero and $10 exercise this branch.
04:FD41   8   8   AND #$07          ; For the two ordinary attributes only 24, 16 and 8 pass here.
04:FD43   8   8   BNE $04:FD5C      ; Skipping the display submission leaves the old low bits in +$0E.
04:FD45   8   8   BRA $04:FD58
```

### 04:FD47

Submit only even counts from 46 through 32.

```asm
; Source    M   X   Instruction       Interpretation
04:FD47   8   8   AND #$01          ; Test the low bit of the count. The earlier CMP changed flags without changing A.
04:FD49   8   8   BNE $04:FD5C      ; Return directly on an odd count.
04:FD4B   8   8   BRA $04:FD58
```

### 04:FD4D

Queue silent removal. The projectile remains allocated until the next sweep.

```asm
; Source    M   X   Instruction       Interpretation
04:FD4D   8   8   LDA #$04
04:FD4F   8   8   STA $01           ; Select phase four for the next dispatch.
04:FD51   8   8   STA $02           ; Action four is nonzero, so $04:FC45 branches directly to $04:FC62 and calls $02:D933 without the effect at $04:FC5E.
04:FD53   8   8   RTS               ; A=$04 and Z=N=0 on this exit.
```

### 04:FD54

Alternate mask and common display call. The call re-evaluates the window using the moved coordinates.

```asm
; Source    M   X   Instruction       Interpretation
04:FD54   8   8   AND #$03          ; Counts divisible by four pass if the earlier direct-page comparison took this route.
04:FD56   8   8   BNE $04:FD5C      ; A nonzero remainder returns with Z clear.
04:FD58   8   8   JSL $02D636       ; The display helper writes $81 inside the camera margins and zero outside. This happens after the contact helper.
04:FD5C   8   8   RTS               ; The display route returns its helper flags. The two early blink routes skip that call.
```

## Sources

- `docs/parity/native-code/x3/x3-actor-victoroid-customer.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-victoroid.md`
- `docs/parity/native-code/x3/x3-actor-atareeter.md`
- `docs/parity/native-code/x3/x3-buster-hit.md`
- `XSharp.Enemies.X3/Enemies/Functional/Victoroid.cs`
- `XSharp.Enemies.X3/Enemies/Functional/X3ProjectileSlots.cs`
- `XSharp.Tests/X3VictoroidCombatTests.cs`

## Open questions

- Regression. test_x3_victoroid_shot.py supplies an active body at (1536,1024), direction, arm and a resource attribute $26. It runs $02:E15C, $02:E13F, $07:D784, the allocator and $00:DC59. With the first projectile slot free, $1318 receives ID $0E, subtype $02, group $28 and the body subtype at +$37. The three left-facing offsets are (−49,−18), (−40,−2) and (−5,−17). Right gives (+49,−18), (+40,−2) and (+4,−17). The first sweep runs initialization without movement or submission. The next 96 or 80 sweeps give 59 or 43 calls to $02:D636 when tracking the shot. The following sweep frees the record.
- The sweep at $00:DCA9 snapshots the position and removes only bit seven of +$0E via TRB at $00:DCB7. Action two bypasses the initial submission and retention checks at $04:FC28 and $04:FC2C. With +$27 nonzero, $04:CB3A still requires nonzero +$0E before the player check. After an in-window submission the byte becomes $81. On subsequent visits it falls to one until another submission changes it. Skipped blinks therefore differ from an out-of-window request, which clears the byte. Injecting a genuine display call before the first movement enables the first contact.
- Each overlap is an independent fork with an unarmored 16 HP player and a $B404 rectangle. Place X at the previous projectile X plus a signed lead in the direction of travel, and match Y. At movements two, half life, penultimate and final, a 16-pixel lead deals four HP in both variants. A 17-pixel lead hits only for Customer, 18 misses for both. Damage gives $09FF=$8C and $0A7B=$8E. On movement one even zero lead misses. The selected bounds are also observable at camera edges. The second movement from relative X=287 to 291 can hit after the first submission. Moving from −33 to −29 cannot. The display window is [−32,288) by [−32,256).
- XSharp VictoroidBullet.OnThink uses the current InDrawWindow result. BeginPass skips frame zero for an assigned slot, then allows the first movement without testing the prior display byte. The detached fixture VictoroidBulletChecksTheMovedBoxEvenOnTheLastTick expects a four-point hit on that first movement as well as the last. The native slot controls predict only the latter under equivalent overlaps. Compare an assigned slot and player pass before changing the engine. The checked speeds, lifetimes, normal blink intervals and deferred cleanup agree with the assigned-slot implementation.
- These are isolated projectile sweeps. The test supplies the body fields and clears display queue counts between visits. It does not establish live contact at a particular placement, untested attribute ranges, vehicle or weapon interactions, or homologous X1 and X2 attacks.
