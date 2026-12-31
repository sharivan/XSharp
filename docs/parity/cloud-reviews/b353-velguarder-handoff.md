# X1 B353 · Velguarder defeat and Sigma's second descent

[Request B353](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/docs/parity/cloud-reviews/field-reports-2026-12-27.md#L461)
asks for the handoffs inside Sigma IV. This continuation of [Velguarder's opening](b353-velguarder-opening.md)
takes the child from 32 HP to release. **Three events have different owners and deadlines.**
The child lets go of $1F3F at t849. Sigma replaces the health source at t1081 and releases
the player at t1285, 30 visits after the second bar reaches 32.

## Eleven independent hits without assigning enemy HP

Use the same regular and small-record scans and the same t counter as the opening.
On each listed visit, run two native passes of a fresh right-facing $03 weapon in $1228.
Place X at the dog's pre-move (x−16,y−3) so the weapon starts at (x,y−6).
Each position below is measured after the dog's action. Retire only the trial weapon
between claims. The player does not run a movement or charge controller. These placements
exercise the resolver in a real actor sequence without implying a legal input route.

| t | Dog X,Y | HP low seven bits | +$02 | +$38 |
|---:|---|---:|---|---:|
| 362 | 192,191 | 29 | `0C` | 33 |
| 396 | 226,191 | 26 | `0C` | 33 |
| 430 | 214,191 | 23 | `0C` | 33 |
| 464 | 205,192 | 20 | `0C` | 33 |
| 498 | 223,191 | 17 | `0C` | 33 |
| 532 | 215,191 | 14 | `0C` | 33 |
| 566 | 219,191 | 11 | `0C` | 33 |
| 600 | 217,191 | 8 | `0C` | 33 |
| 634 | 205,192 | 5 | `0C` | 33 |
| 668 | 223,191 | 2 | `0C` | 33 |
| 702 | 201,192 | 0 | `00` | 0 |

The enemy-shot pass at `80:D24D` / `00524D` runs before each regular scan with an active
projectile. The interrupted attack leaves $29 records on t489, 491, 493, 495 and 497.
Their slots from $1428 to $1528 clear on t548, 550, 552, 554 and 556 respectively.
One more projectile reuses $1428 from t562 through t611. The two groups do not fill the
eight-shot pool. The fixture clears player contact between passes, so projectile damage to
X is outside this test.

### Why waiting for the reaction to end is insufficient

The 68 additional contacts fork one scan at a time from t363 through t396.
Both ordinary $00 and charged $03 claim the slot at every sampled visit.

* t363–384 retain +$3C. A second $03 cannot restart action $0C.
* t385 is the first $0A update. It clears +$3C and $1F1D before checking weapons.
  From t385 through t395 the charged claim can restart $0C with +$38=33 while **HP remains 29**.
  On t395 an ordinary claim instead counts +$38 down to zero.
* At t396 +$38 is zero on entry. The ordinary control removes one HP and finishes with 23
  visits on the timer. The charged one removes three and finishes with 33.
  Testing only for a published weapon pointer or changed action would overcount damage.

## Defeat gates and motion

The final $03 connects against two HP at t702. The shared resolver writes target +$27=$80
and weapon +$01=6, leaving weapon +$30 at zero. Surviving claims had +$30=1.
The next branch tests **player** HP. Gate order below is $0BD8, $1F0C, $1F13, $1F14, $1F17.

| Raw $0BCF | Dog +$01/$02 | +$38 | Five gates |
|---|---|---:|---|
| `00` | `04/0C` | 33 | 0 0 0 0 0 |
| `01` | `06/00` | 0 | 1 1 1 1 1 |
| `80` | `04/0C` | 33 | 0 0 0 0 0 |
| `81` | `06/00` | 0 | 1 1 1 1 1 |

The two zero-low-HP controls return to the hit reaction on this scan. They establish no
simultaneous-death outcome beyond it. In the main run the first two gates stay set through
t848. The other three clear at t735, one visit after +$35 counts from one to zero.
The launch uses upward VY=1152/256 and acceleration 64/256.
With player X one pixel left of the dog, VX is +640/256. At equality and one pixel right
it is −640/256. The normal control lands at (207,192) on t770.

The landing sets +$3B=1 and counts +$35 from 80 to 79 immediately. The burst asks for
up to sixteen pool-local $2B records. The observed parameters alternate $00 and $20.
The RNG values below are post-scan words at $0BA6 from the fixed starting seed $1234.

| Free small records | Burst attempts | Allocated | RNG after landing |
|---:|---:|---:|---|
| 0 | 1 | 0 | `B7A5` |
| 1 | 2 | 1 | `743F` |
| 15 | 16 | 15 | `E4D3` |
| 16 | 16 | 16 | `0B8C` |
| 17 | 16 | 16 | `0B8C` |
| 29 | 16 | 16 | `0B8C` |

The opening's $3E helper and $2A message record are retained. With all other slots free,
the independent run stops at `84:A46D` / `02246D` on t772. The longer run uses a separate
zero-capacity branch from t770, reserving all unoccupied small records with inert $0100
headers. This holds the burst and later effects out of the sequence. No omitted worker's
results are inferred. Release timing below applies to this controlled branch.

## The parent and child run in slot order

| Regular slots $65 → $26 | Lethal | Launch | Floor | Child released | Parent accepts |
|---|---:|---:|---:|---:|---:|
| `0E68` → `0EA8` | 702 | 735 | 770 | 849 | 850 |
| `0EA8` → `0E68` | 704 | 737 | 772 | 851 | 851 |

Each run starts from the matching opening order. The earlier child enters combat two scans
later but its parent sees the release **on the same scan**. In the first row the parent
has already run when the child clears $1F3F. The parent therefore waits until t850,
sets X to $3A and starts 120 visits. At t970 it starts 20 more. At t990 it resets Y to −18.
The next twelve descending runs and rewinds end with the second prompt at t1080.

## Replacing the health source

The main run frees one inert header before t1080, allowing a $2A request. Each held
visit keeps $1F2C negative until a synthetic acknowledgement. An exhausted pool skips
the request and still advances to step 6. Observe the different odd-clock alignments.

| $2A allocated | Held | Source changed | Terminal marker | First HP | Full | Player released |
|---|---:|---:|---:|---:|---:|---:|
| no | 0 | 1081 | 1191 | 1193 | 1255 | 1285 |
| yes | 0 | 1081 | 1191 | 1193 | 1255 | 1285 |
| yes | 1 | 1082 | 1192 | 1193 | 1255 | 1285 |
| yes | 2 | 1083 | 1193 | 1195 | 1257 | 1287 |

In the main run $1F0E holds the old $0EA8 address after that record is released. At t1081
the parent publishes $0E68 and switches its $3E helper to phase 4. Its own +$20 still
contains $0EA8 through t1285. The first combat dispatch at t1286 replaces +$20 with
`86:D787` / `035787` and uses receiver $12. Avoid treating a retained pointer as a live actor.

## Executed sites

See the complete [child](../native-code/x1/x1-actor-26.md) and
[parent](../native-code/x1/x1-actor-65.md) disassemblies for adjacent branches.

| SNES bus / headerless ROM | A / index bits | Instruction | Effect |
|---|---|---|---|
| `82:CD31` / `014D31` | 8/16 | `STA $000A,X` | Commit projectile ID $29 after a successful reservation. |
| `82:CFB8` / `014FB8` | 8/8 | `STZ $3C` | Action $0A rearms the reaction before the weapon check. |
| `82:C979` / `014979` | 8/8 | `LDA $3C` | A nonzero +$3C still suppresses a repeat. |
| `82:C98F` / `01498F` | 8/8 | `STA $38` | Load 34 when eligible, including a claim with zero HP loss. |
| `84:9E94` / `021E94` | 8/16 | `STZ $27` | Zero target HP on a lethal claim. |
| `84:9E9D` / `021E9D` | 8/16 | `STA $0001,X` | X is the attacking weapon. Set its phase to 6. |
| `82:C934` / `014934` | 8/8 | `BEQ $82:C95E` | Z tests X's low seven HP bits before dog defeat. |
| `82:D04D` / `01504D` | 8/8 | `BEQ $82:D054` | Branch only with zero on entry. |
| `82:D054` / `015054` | 8/8 | `STZ $1F13` | Start clearing the three update gates. |
| `82:D190` / `015190` | 16/8 | `BCS $82:D1AD` | Carry after player X minus child X selects negative VX, including equality. |
| `82:D1D0` / `0151D0` | 16/8 | `STA $1C` | Defeat uses upward VY $0480. |
| `82:D0A2` / `0150A2` | 8/8 | `BEQ $82:D0E6` | Z means no floor contact after masking bit 2. |
| `82:D15A` / `01515A` | 8/16 | `BNE $82:D185` | Stop the burst on the first failed allocation. |
| `82:D0CF` / `0150CF` | 8/8 | `DEC $35` | Landing counts immediately, even with no free effects. |
| `82:D0DF` / `0150DF` | 8/8 | `STA $1F3F` | Signal zero to the waiting parent. |
| `82:D0E2` / `0150E2` | 8/8 | `JSL $828398` | Release the child's direct page. |
| `88:C573` / `044573` | 8/8 | `BNE $88:C58B` | Keep waiting while the shared latch remains nonzero. |
| `88:C62F` / `04462F` | 8/8 | `BMI $88:C649` | The second prompt holds only while N is set. |
| `88:C63A` / `04463A` | 16/8 | `STA $1F0E` | TDC publishes the parent's own direct page. |
| `88:C643` / `044643` | 8/8 | `STA ($0C),Y` | Send phase 4 to the still-linked small helper. |
| `88:C655` / `044655` | 8/8 | `BMI $88:C65F` | The negative marker is tested after animation advances. |
| `88:C66B` / `04466B` | 8/8 | `BCC $88:C686` | Even ticks skip HP increments but still set bit 7. |
| `88:C684` / `044684` | 8/8 | `STA $33` | The last increment arms 30 before unlocking. |
| `88:C6A0` / `0446A0` | 8/8 | `STA $01` | Switch the parent to combat phase $0A. |
| `88:C6E0` / `0446E0` | 16/8 | `STA $20` | Replace the obsolete child pointer with the collision descriptor. |
| `88:C6EB` / `0446EB` | 8/8 | `JSL $849B43` | Resolve player weapons against the second boss. |

## XSharp comparison and limits

At [8a7af9301](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Enemies/Bosses/Sigma/JediSigma.cs#L427), JediSigma requests the fill at
counter 78+32. The measured native delay from t1081 to t1191 is also 110 visits.
The [host fill loop](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Enemies/Bosses/Boss.cs#L370) advances on even local counter values and calls
`OnHealthFilled` on reaching maximum. Its [base battle entry](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Enemies/Bosses/Boss.cs#L619)
unlocks input and [JediSigma](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Enemies/Bosses/Sigma/JediSigma.cs#L618) selects idle. Keep a distinct
30-visit post-fill delay and preserve the odd global clock alignment. The native damage
field becomes ten on release, consistent with the host constant. This is a source
comparison only. No compiled host timing or full boss parity is established.

This X1 USA probe excludes input playback, text completion, presentation, audio and
other scheduler tasks. The separate capacity controls do not reconstruct a normal
effect schedule. Wolf Sigma and the second boss's later attacks remain separate work.
No new ROM bytes or X2/X3 behavior are credited.

With `XSHARP_TEST_ROM_X1` set to the private project image, regenerate and verify using

```sh
python -B tools/parity/native_x1_velguarder_handoff.py --check-host --write
python -B tools/parity/test_x1_velguarder_handoff.py -v
```

Omit `--write` to compare the report. The optional source check reads the pinned Git object.
