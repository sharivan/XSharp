# B343 · Rangda Bangda in all six destruction orders

**When the nose dies before the last eye, keep the walls closed.**
The room starts a fresh eye round. It requests opening only when a
live nose has returned to its socket and an eye remains. A surviving
nose with both eyes gone launches again from the closed room.

These X1 USA 1.0 checks answer [R196](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/docs/parity/cloud-reviews/field-reports-2026-12-29.md#r196-full-rangda-bangda-encounter-review-b343).
They extend the [fortress tests](../../../tools/parity/test_x1_fortress_victory.py)
with unreserved pools, a projectile sweep, actual room choices, two
surviving-nose branches and paired defeat timings. They use SHA-1
`449a00631208fbcc8d58209e66d0d488674b7fb1`.

## Room and first images

t0 starts with the admitted stage 10 event 76, ID `$5D`, at (5344,128)
from `$85:A2B3`, file `$02A2B3`. The camera is (5120,0). Player X starts
at 5200. At t2 the room at `$0E68` links left, right and nose through
`+$33/35/37` to `$0EE8/$0EA8/$0F28`. Their initial HP is 10, 10 and 12.
The full gauge points to the room at t101. The first count draw is t102.
The room issues its first eye command on t103.

[Event 74](../native-code/x1/x1-event-15.md) at
`85:A2A3`, file `02A2A3`,
requests set 7 from both directions at X=4896. Sets 7 and 8 stage
the same body resource. Before t0 their OBJ row 7 differs, including
`$7716` versus `$7196` at index 1. On t0 the room writes palette
program `$0112` and selects set 8 without calling the loading task in
that pass. Both resident starting sets now give the same OBJ rows
4–7 through t34.

The paired program at `$88:AA09` updates foreground row 3 and OBJ row 4
on each of four visits. The foreground sources run from `$85:F880`
through `$85:F8E0` in 32-byte steps. The earlier `$0112` entry also
touches OBJ row 7. The table gives OBJ row 4 for both resident sets.

| t | Program | OBJ source bus / file | Index 1 | Index 15 |
| ---: | --- | --- | --- | --- |
| 0 | `$112` | 85:CA40 / 02CA40 | `$0000` | `$1885` |
| 10 | `$B8` | 85:CA20 / 02CA20 | `$0461` | `$1885` |
| 18 | `$BA` | 85:CA00 / 02CA00 | `$08E2` | `$1885` |
| 26 | `$BC` | 85:C9E0 / 02C9E0 | `$0D43` | `$1885` |
| 34 | `$BE` | 85:C960 / 02C960 | `$0DA3` | `$1885` |

With resource `$8F`, t2 has no submitted parts. The first closed pose
at t3 has six pieces per eye and eight for the nose. Each eye has
456 opaque positions, including 86 at index 15. The nose has 1,042,
including 422 at index 15. Those 594 positions across the three
objects retain `$1885` when all other used indices become black. The
t9 result is identical. A separate timing control installs set 8
**after** t0. It leaves all 1,954 opaque positions nonblack at t3
and t9. Both orders agree from t10 through t34. Capturing the loader
completion relative to t0 remains necessary for an exact first picture.
The [host shade](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X1/RangdaPart.cs#L130-L139) applies a single
factor to the complete sprite. Index 15 provides an independent check
of the [reveal](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X1/RangdaRoom.cs#L55-L66).

## Eye commands, timing and destruction

R and L mean the right and left sockets on screen. N is the nose.
The numbers after an eye are the command and the stored count. The
count does not necessarily equal the number of emitted projectiles.
The probe sets the seed once, leaves all subsequent choices to the CPU
and fires an ordinary centered pellet on the first visit after the
target's exclusion byte has cleared. Each target gets one HP before
the hit. The gate column records map command 2 removing the six spikes.

| Order | Seed | Eye commands | Fatal visits in order | Nose issued | Back to eyes after N dies | Fragment allocations | Gate |
| --- | --- | --- | --- | ---: | ---: | --- | ---: |
| RLN | `$1239` | R2×2 L8×5 | 133, 166, 315 | 235 | — | 16, 15, 16 | 317 |
| LRN | `$1204` | L2×4 R6×5 | 133, 166, 315 | 235 | — | 16, 15, 16 | 317 |
| LNR | `$1200` | L2×4 R6×4 | 133, 282, 316 | 202 | 284 | 16, 16, 15 | 318 |
| RNL | `$122D` | R2×2 L8×3 | 133, 282, 316 | 202 | 284 | 16, 16, 15 | 318 |
| NLR | `$1210` | L4×4 L6×3 R6×4 | 414, 448, 483 | 334 | 416 | 16, 15, 11 | 485 |
| NRL | `$120D` | R4×5 L2×2 L2×4 L2×3 R4×5 L6×3 | 482, 926, 959 | 402 | 484 | 16, 16, 15 | 961 |

The first eye issue spends three draws for pair, side and count.
A reduced issue spends two and writes both saved eye addresses. The
table records the active recipient. The [managed eye controls](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Tests/X1RangdaEyeTests.cs)
and [four forced commands](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/tools/parity/test_x1_fortress_victory.py#L252-L282)
already test the color choices. Here debris and surviving attacks can
consume random draws between commands. The seed alone does not predict
a later eye from the reduced table without that intervening work.

A stationary hit can land **one visit earlier** than the table's
conservative trigger. In independent LNR branches, a pellet on the
left eye misses at t131, then succeeds at either t132 or t133. The
nose rejects t280 and accepts t281 or t282. On t132 and t281 `+$30`
changes from one to zero before the receiver checks the pellet. Each
lethal hit leaves lifecycle four for the rest of that pass. The next
visit publishes `$80` to the corresponding byte in `$1F3F..41` and
releases the part. The room sees the last retirement one visit later.

## Wall and nose branches

The closure command `$03` runs twice, two visits apart. The shared
`$1F42` acknowledgement from the first wall starts the nose on the
second command visit, before both walls have retired. Columns 1–4
and 11–14 cover rows 1–11. The two inner columns use 601 and 599.
The other 66 cells use 600. Tests compare all 88 words, independently
of the six spikes in row 13.

* **LNR, lethal nose.** The left eye falls at t133. The room orders
  the nose at t202. At t282 the pellet lands, t283 publishes the
  negative nose flag and t284 takes `$88:ABD1`. The room resets
  `+$02/03` and issues R6 at t286. All 88 cells still match the closed
  state at the spike command and the t870 handoff.
* **LNR, same state before t282, no shot.** The nose records terrain
  contacts at 303, 346, 356, 389, 432, 463, 475.
  It enters the socket box on t492 and finishes its closing script on
  t577. Idle clears the signal on t578. Opening begins at t579.
  At t581/597/613/629 the closed-cell counts fall to 66/44/22/0.
  The other wall repeats each program one visit later. The original
  88 words are back before the next eye command at t648.
* **RLN, same state before t315, no shot.** Both eyes have retired.
  The nose reaches the box on t525 and finishes closing on t610.
  On t612 the room returns to the old close poll and on t613 it
  orders another launch. No reopening or fresh wall pair is required.

The [host room](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X1/RangdaRoom.cs#L165-L179) selects Opening whenever
an eye survives and the nose is no longer busy. The ROM separates
a retired nose from a returned one. The [host wall wait](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X1/RangdaRoom.cs#L230-L244)
also waits for both walls, and each [host restoration](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X1/RangdaWall.cs#L109-L138)
writes only one column. Compare the first visit of each pair in addition
to its final map. The [packaged test](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/tests/XSharp.LevelSmoke/RangdaSmoke.cs#L56-L94)
covers a live return and the restored map. A nose-first death with an
active eye is a separate regression case.

## Shared effects and terminal clock

The LNR run below keeps all 31 small slots available initially.
The first numeric column counts occupied records after the sweep.
The next columns count pointers consumed by the OAM writer. A pointer
can describe several pieces. The probe independently checks the
projected entries and their high table. These counts do not measure
final pixel visibility.

| t | Occupied | Fragments `$2B` | Nose follower `$3B` | Burst `$02` |
| ---: | ---: | ---: | ---: | ---: |
| 133 | 17 | 0 | 0 | 1 |
| 134 | 17 | 8 | 0 | 1 |
| 281 | 1 | 0 | 1 | 0 |
| 282 | 18 | 0 | 1 | 1 |
| 283 | 18 | 8 | 1 | 1 |
| 284 | 18 | 8 | 1 | 1 |
| 285 | 17 | 8 | 0 | 1 |
| 316 | 31 | 8 | 0 | 0 |
| 317 | 31 | 16 | 0 | 0 |
| 318 | 31 | 15 | 0 | 0 |
| 319 | 31 | 15 | 0 | 0 |

The t282 impact creates 16 fragments and one burst. At t316 the
surviving fragments leave only 15 vacancies. The final eye fills those
slots and the centered burst gets none. These impact visits consume
48 and 45 random draws respectively. With NLR the third hit creates
only 11 fragments. Pool occupancy matters before the room starts its
own sequence.

| Order | Player `$18` | Player `$1E` | Scatter calls | Attempts | Allocated | RNG draws | Flash cue | `$1F23` |
| --- | ---: | ---: | --- | ---: | ---: | ---: | ---: | ---: |
| RLN | 318 | 358 | 360–614 | 64 | 64 | 192 | 632 | 868 |
| LNR | 319 | 359 | 361–615 | 63 | 60 | 189 | 633 | 870 |

Each 255-visit scatter tests the low two bits of `$0B9C`. In LNR the
attempts on t364, t368 and t372 find no slot. Each still consumes
three draws, one for the command and two for the coordinates.
The [host counter](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X1/RangdaRoom.cs#L181-L205) tests the remaining
duration from 255 through one. That gives 63 requests every time,
with two explicit coordinate draws before the [impact helper](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/X1SmallEffectSlots.cs#L33-L39).
The ROM varies with global alignment. The room is still allocated when
the request and progression bytes become 1 and 2. Neither clock proves
when the next screen is presented.

## CPU boundaries and reproduction

D follows the current slot. DBR is `$86`. The room and regular pool
run in ascending address order after the hostile projectile sweep.
The small sweep follows in the same update. The multiplier control
returns the unsigned product of the last two operand writes. The
player and camera services remain gated. There is no full scheduler
RNG tick, no weapon travel between shots and no interrupt or device
simulation. On a successful small burst, the [separate suffix](../../../tools/parity/test_x1_cave_path.py) resumes at `$84:A484` after
stopping at the cartridge boundary. The omitted counter cannot be
consulted. The blocking command service is omitted.

| Bus | Headerless file | M/X bits | Instruction | Meaning |
| --- | --- | --- | --- | --- |
| 83:FE15 | 01FE15 | 8/8 | JSL $80B087 | Request the group written by either side of event 74. |
| 88:A9AD | 0429AD | 8/16 | LDY #$0112 | Palette program before the room selects object set 8. |
| 88:A9B8 | 0429B8 | 8/8 | STA $1F08 | Set the selector to 8 without launching that task here. |
| 88:AA09 | 042A09 | 8/8 | JSL $828011 | Run the next paired foreground and component program. |
| 88:AA71 | 042A71 | 8/8 | LDA #$04 | Victory precedes the ordinary command and gauge calculation. |
| 88:B1E8 | 0431E8 | 8/16 | STA $000A,X | Write one eye fragment ID at X. |
| 88:B257 | 043257 | 8/8 | JSL $849B43 | Scan immediately after clearing the exclusion byte. |
| 88:B3EE | 0433EE | 8/16 | STA $000A,X | Tag a small follower with ID $3B. |
| 88:B424 | 043424 | 8/16 | STA $000A,X | Install a nose fragment, one slot per success. |
| 88:B3DC | 0433DC | 8/8 | STA $1F41 | Publish $80 before retiring the nose. |
| 88:ABB5 | 042BB5 | 8/8 | BNE $88:ABCF | Z clear sends the nose flag to its sign check. |
| 88:ABCF | 042BCF | 8/8 | BPL $88:ABD5 | N clear here means positive and still busy. |
| 88:ABD1 | 042BD1 | 8/8 | STZ $02 | A negative flag goes back to eyes without allocating walls. |
| 88:ABBF | 042BBF | 8/8 | BNE $88:ABC6 | A returned nose with surviving eyes requests opening. |
| 88:ABC3 | 042BC3 | 8/8 | STA $03 | With both eyes gone, poll the old close signal again. |
| 88:B678 | 043678 | 8/8 | JSL $848000 | Call a restoration program for a pair of columns. |
| 88:AC3E | 042C3E | 8/8 | JML $84A4C6 | Tail-call scatter even on the last timer decrement. |
| 84:A4CC | 0224CC | 8/8 | AND $0008 | Mask the global clock before taking any draws. |
| 88:ACCF | 042CCF | 8/8 | STA $1F23 | Signal the handoff while the controller is allocated. |

Follow the adjacent [room](../native-code/x1/x1-actor-5d.md),
[eye](../native-code/x1/x1-actor-5e.md), [nose](../native-code/x1/x1-actor-5f.md),
[wall](../native-code/x1/x1-rangda-bangda.md) and
[follower](../native-code/x1/x1-pool-f3cf-3b.md) notes for field layouts.
The pinned host comparison is source-level. Remaining checks include
a continuous-input clear, exact object-load timing, host update ordering,
debris rendering and the final HDMA image. These results apply to X1 only.

Run `python -B tools/parity/native_x1_rangda_orders.py --write` to
regenerate with the private image. Omit `--write` to compare, add
`--check-host` to inspect `79557df3a` when available locally and
run `python -B tools/parity/test_x1_rangda_orders.py` for regressions.
