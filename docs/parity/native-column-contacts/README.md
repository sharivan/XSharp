# X3 Blast Hornet stage · Columns and Hangerter

On the USA image the three linked columns choose two distinct fall paths.
One column passes below the camera, retaining its vertical fraction.
Two strike the stage and request a shake. The adjacent Hangerter uses
only a weapon scan. Its first update following initialization cannot
take a hit until the previous draw submission has been recorded.

## Reaching the actors

The [probe](../../../tools/parity/native_column_contacts.py) checks
the full stage 01 stream against `X3/01.xlevel` before following the
five zero-based records. Type 3 reads `$80:FA2F + 2×ID` at `$80:DD24`.
The two directory words are at file offsets `007AC5` and `007AC7`.
The bridges at `007C7E` and `007C83` enter the
[column](../native-code/x3/x3-actor-4b.md) at `02C378` and
[Hangerter](../native-code/x3/x3-actor-hangerter.md) at `02C5C9`.

| Index | SNES | File | ID/subtype | Position | Word → bridge → actor |
|---:|---|---|---|---|---|
| 61 | `3C:D32C` | `1E532C` | 4C/00 | (3744,1876) | `80:FAC7` → `80:FC83` → `05:C5C9` |
| 107 | `3C:D483` | `1E5483` | 4B/80 | (6656,2216) | `80:FAC5` → `80:FC7E` → `05:C378` |
| 108 | `3C:D48B` | `1E548B` | 4B/01 | (6792,2264) | `80:FAC5` → `80:FC7E` → `05:C378` |
| 110 | `3C:D49B` | `1E549B` | 4B/02 | (7000,2216) | `80:FAC5` → `80:FC7E` → `05:C378` |
| 112 | `3C:D4AB` | `1E54AB` | 4B/04 | (7208,2216) | `80:FAC5` → `80:FC7E` → `05:C378` |

The trial enters admission with the first enemy slot available. This
assumes the camera and duplicate gates already passed. It runs the
regular actor scan from `$00:D9CB` (file `0059CB`) with slot `$0D18`
first. The scan stops at `$00:D9D8` with stack `$01FF`, D=`$1098`,
DBR=6 and byte A and indexes. Visit zero includes initialization.
The stage foreground comes from the original level data for the columns.
Their camera stays at (event X−128,2048). The player starts 100 pixels
to the right at Y=2208. The Hangerter camera stays at (3624,1752)
and X starts at (3844,1876). Only the actor pool gets a turn. Player,
weapon and effect movement, input, streaming and rendering are outside
this test. Each supplied pellet is a separate ID-zero slot with
descriptor `$06:B7FB`. Extremely distant placements test comparator
edges independently of projectile culling.

## Exactly which fields were read?

The first four bytes are signed center shifts followed by unsigned
half-extents. At [`$04:CC92`](../native-code/x3/x3-buster-hit.md)
(file `024C92`) Y takes the peer pointer and X takes the receiver
pointer. The comparator switches D to zero with DBR=6 and 16-bit
indexes. Byte loads at `$04:CC9C` and `$04:CCA7` read offsets 2 and 3.
Word `$04:CCCE` reads 0–1 for X. Word `$04:CD24` reads 1–2 only on
the continuing Y path. The game masks the low byte for each center.
The inclusive subtraction retains carry at equality.

| Pointer | File | Uses | Shift | Half-extents | X / Y word loads |
|---|---|---|---|---|---:|
| `06:CC78` | `034C78` | Falling body and children | (0,0) | (18,20) | 3275 / 24 |
| `06:CC82` | `034C82` | Stationary parent | (0,0) | (24,224) | 186 / 48 |
| `06:CC8C` | `034C8C` | Ordinary Hangerter | (0,3) | (24,9) | 50 / 46 |

These counts include repeated actor calls and independent controls.
A word counts once even though both effective addresses are checked.
The [floor service](../native-code/x3/x3-service-04c0f7.md) reads
`$06:CC7D` (file `034C7D`) as a separate (0,0,22,24) tuple. At
`$04:C194` (file `024194`), `LDY $20,X` loads `$CC78`. With D=0
and byte A, `LDA $0006,Y` and `ADC $0008,Y` give the foot Y.
`LDA $0005,Y` gives the center X. Facing bit 6 can mirror this offset.
A failed center test allows `SBC $0007,Y` on the left. A second miss
allows `ADC $0007,Y` on the right. Of 218
center reads, 212 reach the left and
212 the right. All six immediate successes
correspond to the two impacts in each of three runs.

Only those four separate four-byte ranges carry physical receipts.
Fourteen other bytes between `$06:CC78` and `$06:CC95` remain outside
this measurement. Shape agreement with a neighbor would not establish
a reader. At `$04:CF3D` (file `024F3D`) a successful pellet takes
three HP from either body, using `$06:E511` (file `036511`) for the
column and `$06:E55D` (file `03655D`) for Hangerter.

## Column sequence

- Task 7 supplies the object metadata. Task 11 repeats the complete
  second column. Sixteen entry controls test masks with and without
  the corresponding bit. The `$80` marker at index 107 clears the
  entire `$7F:CD90`. A set low bit skips child creation.
- At t0 `$05:C3E8` writes `$CC82` to +`$20`. The stationary parent
  gives each child `$CC78` at `$05:C5BB` and its own address in
  +`$38`. Children occupy consecutive 64-byte slots 48 pixels apart
  vertically. The later slots reach role 3 on that same scan.
- Fresh pellets at t2, t3 and t4 reduce the parent's eight HP to
  five, two and zero. The sign bit in +`$27` marks a hit. Action
  4 requests effects on t5–10. At t11 the parent sets +`$3A` to
  `$FF`, merges the progress bit, installs `$CC78` and clears its
  phase. Children see that signal in the same pass, request effects
  on t12–17, select phase 4 on t18 and free their slots on t19.
  The requests count calls independently of allocation success.
- The parent restarts as role zero on t12 with eight HP, Y=2024
  and a 30-visit wait. At t42 it enters action 2. First integration
  on t43 sets Y=2024.25 and signed upward velocity to −64/256.
  `$05:C489` branches on N after comparing camera top + 240 with
  integer Y before integration. `$05:C49D` calls terrain only
  when the updated position has crossed the camera top.
- At X=6792 the body reaches Y=2294.25 on t88. `$05:C510` restarts
  at Y=2020.25 on t89, preserving +`$07`. Action 2 resumes on t149.
  The next restart is Y=2020.50 on t196. Neither calls the shake.
- At X=7000 and 7208 the ground sets +`$2B` to 4 at Y=2215 on
  t81 and t187. `$05:C4BB` calls `$04:D5A2` with A=`$20`, X=2
  and Y=1. Action 4 sets +`$35` to 28 but the six requests count
  in +`$36`. Restarts on t88 and t194 have no fraction. Both
  routes reload +`$35` with 60 and place the integer Y 28 pixels
  above the camera.
- Twenty-one edge controls per role at index 110 confirm inclusive
  (28,228) for the stationary parent and (22,24) for the falling
  body with an 8×8 pellet. At t32 in the pre-cleared trial the
  fall changes the fraction from 64 to 192 during that same scan.

## Hangerter sequence

Task 6 writes 47 to `$7F:8349` and leaves `$7F:8302` alone.
With no prior task or after 0, 2, 5 and 11 the latter byte holds
0, 41, 45, 43 and 43. All five center trials give the same result.
`$05:C65B` uses `TSB $11` with the saved flags at +`$10`. Neither
the general recovery path at `$02:DEA3` nor its wrapped lookup at
`$02:DEC7` executes in these trials.

The ordinary actor creates a suspended vehicle at (3744,1908).
`$05:C62D` points to `$CC8C`. A pellet present on t1 waits because
the old submission is zero. The scan reads three damage on t2.
`$05:C667` clears mask `$0E` from the flags, taking `$2F` to `$21`.
A replacement at t3 sees the flags restored to `$2F`, takes the last
two HP and selects pending phase 4. Submission and animation both
stop there. Only the next visit writes 4 to `$0CCB` and clears the
slot. The 11 positions measure a ±28 by ±13 inclusive boundary
relative to the shifted center. See the
[controller comparison](../native-hangerter-contact/README.md).

## Data and reproduction

In [observed.json](observed.json), `transitions` lists selected
visits with phase, action, role, raw HP, child signal, stage bits,
integer Y, fraction, unsigned velocity word and wait. `requests`
counts calls by visit. `markers` records task, index, input bits,
allocation, role, pointer, Y, wait, resulting bits and child count.
`edges` gives dx, dy and remaining HP. `hangerter` gives visit, HP,
phase, release byte, allocation, damage read, submission call,
animation call and flags. Timing uses actor visits throughout.

The stage export includes both IDs. Among the X3 enemy definitions
in `3f93d11e` only `Hangerter.json` covers one of these two IDs.
This check leaves other dispatch paths and a full-room comparison open.
X1 and X2 have separate actor tables. No equivalent behavior in those
games is inferred here.

With `XSHARP_TEST_ROM_X3` set to the pinned private USA image run
`python tools/parity/native_column_contacts.py`. Add `--write` to
regenerate the report and `python tools/parity/test_x3_column_contacts.py`
to check the transitions and the four measured ranges.
