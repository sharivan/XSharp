# B314–317 · Storm Eagle boarding and cannon lifetime

X1 USA 1.0, SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`.
The [two existing approaches](../native-airport-route/README.md) now
include player poses, contact bytes, panel and deck OAM, and both cannon
claims. A separate control leaves **both cannons and their first shots
alive** until the gate or lift takes control. Both paths remove them.

**Clocks.** t is the stage visit from checkpoint one. u0 is lift contact
at t3201 via the gate or t2828 on the lower path. Each branch retains
the preceding input, records, terrain edits and camera. The controls use
[the route runner](../../../tools/parity/test_x1_airport_route.py) and its
existing split calls for external operations. As in the route test, the
OBJ request is available before u411. Timings are conditional on that
choice. There is no device response, movie playback or final PPU capture.

## B314 · Which side carries the tall section

The [boarding actor](../native-code/x1/x1-shared-87c242.md) sets
`+$11.6` before selecting animation 2, group `$29`. The table uses the
actor in a centered camera with stage 05 object set 6 and resource
`$26` loaded. The display writer uses `$6B`, OBJ palette 5, priority 2.
The left column counts unique opaque pixels at negative X relative to
the pivot. The right column includes X zero. On a second display copy
only, toggling `$40` flips each part's horizontal bit and maps every
opaque coordinate `(x,y)` to `(−x−1,y)`, with the same local color.

| u | Deck Y | Image | Pieces | Left pixels | Right pixels |
| ---: | ---: | ---: | ---: | ---: | ---: |
| 0 | 352 | 3 | 24 | 1793 | 501 |
| 4 | 352 | 2 | 21 | 1703 | 501 |
| 8 | 352 | 1 | 21 | 1631 | 501 |
| 12 | 352 | 0 | 18 | 1559 | 501 |
| 16 | 352 | 0 | 18 | 1559 | 501 |
| 17 | 351 | 0 | 18 | 1559 | 501 |
| 79 | 289 | 0 | 18 | 1559 | 501 |
| 80 | 289 | 0 | 18 | 1559 | 501 |
| 159 | 289 | 0 | 18 | 1559 | 501 |
| 160 | 288 | 0 | 18 | 1559 | 501 |
| 161 | 287 | 0 | 0 | 0 | 0 |
| 227 | 221 | 0 | 0 | 0 | 0 |

The submitted footprint spans X −52 through 38. The large asymmetric
part is on the **left**. The last visible deck is Y288 at u160. At
Y287 the presentation test skips the whole deck despite continued
movement. No final orientation can be read from an OBJ at u227.
The rectangles `$86:D29C` and `$86:D2A0` (file `03529C` and `0352A0`)
have signed X offset −5 before facing, +5 after facing, half width 43
and half height 8. Their Y offsets change from 23 to 7. Keep that +5
center when testing a draw correction.

At [XSharp 79557df3a](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X1/EagleBoarding.cs#L44-L61) the actor faces right and
disables direction mirroring. [The group comparison](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Tests/X1AirportTests.cs#L25-L36)
checks the packaged frames. Check the draw transform separately against
the left/right counts. [ResolveContact](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X1/EagleBoarding.cs#L188-L197) already uses +5.

## B315 · The open doorway during transit

The [gate](../native-code/x1/x1-pool-f336-16.md) is event 99 at (6120,231).
The table covers **every** visit from the last waiting step through
release. Each range has the same values. Pieces and priority come from
the ordinary display writer. The ink count uses the matching isolated
frame of group `$1B`, object set 6, resource `$19`. The unoccluded counts
apply before any overlap with X or the stage. An image number without a
submission can remain in memory.

| t | Gate phase | X action | Image | OBJ pieces | Opaque panel pixels | Map writes |
| --- | ---: | --- | ---: | ---: | ---: | ---: |
| 2834 | 2 | `$04` | 0 | 0 | 0 | 0 |
| 2835 | 4 | `$18` | 0 | 12 | 768 | 6 |
| 2836–2838 | 4 | `$18` | 0 | 12 | 768 | 0 |
| 2839–2840 | 4 | `$18` | 4 | 12 | 768 | 0 |
| 2841–2844 | 4 | `$18` | 5 | 12 | 768 | 0 |
| 2845–2846 | 4 | `$18` | 4 | 12 | 768 | 0 |
| 2847–2850 | 4 | `$18` | 1 | 12 | 768 | 0 |
| 2851–2854 | 4 | `$18` | 2 | 12 | 768 | 0 |
| 2855–2858 | 4 | `$18` | 3 | 12 | 768 | 0 |
| 2859–2862 | 4 | `$18` | 0 | 12 | 768 | 0 |
| 2863–2864 | 4 | `$18` | 1 | 12 | 768 | 0 |
| 2865–2868 | 4 | `$18` | 2 | 12 | 768 | 0 |
| 2869–2870 | 4 | `$18` | 3 | 12 | 768 | 0 |
| 2871–2872 | 4 | `$18` | 4 | 12 | 768 | 0 |
| 2873–2876 | 4 | `$18` | 5 | 12 | 768 | 0 |
| 2877–2878 | 4 | `$18` | 4 | 12 | 768 | 0 |
| 2879–2882 | 4 | `$18` | 6 | 8 | 512 | 0 |
| 2883–2886 | 4 | `$18` | 7 | 4 | 256 | 0 |
| 2887 | 6 | `$1C` | 8 | 0 | 0 | 6 |
| 2888–2961 | 6 | `$1C` | 8 | 0 | 0 | 0 |
| 2962 | 8 | `$1E` | 8 | 0 | 0 | 0 |
| 2963–2977 | 8 | `$1E` | 8 | 4 | 96 | 0 |
| 2978–2981 | 8 | `$1E` | 7 | 4 | 256 | 0 |
| 2982–2985 | 8 | `$1E` | 6 | 8 | 512 | 0 |
| 2986–2987 | 8 | `$1E` | 4 | 12 | 768 | 0 |
| 2988–2991 | 8 | `$1E` | 5 | 12 | 768 | 0 |
| 2992–2993 | 8 | `$1E` | 4 | 12 | 768 | 0 |
| 2994–3009 | 8 | `$1E` | 0 | 12 | 768 | 0 |
| 3010–3013 | 8 | `$1E` | 1 | 12 | 768 | 0 |
| 3014–3017 | 8 | `$1E` | 2 | 12 | 768 | 0 |
| 3018–3021 | 8 | `$1E` | 3 | 12 | 768 | 0 |
| 3022–3025 | 8 | `$1E` | 0 | 12 | 768 | 0 |
| 3026–3029 | 8 | `$1E` | 1 | 12 | 768 | 0 |
| 3030–3033 | 8 | `$1E` | 2 | 12 | 768 | 0 |
| 3034–3037 | 8 | `$1E` | 3 | 12 | 768 | 0 |
| 3038–3039 | 8 | `$1E` | 4 | 12 | 768 | 0 |
| 3040–3043 | 8 | `$1E` | 5 | 12 | 768 | 0 |
| 3044–3045 | 8 | `$1E` | 4 | 12 | 768 | 0 |
| 3046 | 0 | `$00` | 0 | 0 | 0 | 3 |

| t | Camera X, Y | Player X, Y |
| ---: | --- | --- |
| 2835 | 6010, 111 | 6138, 239 |
| 2887 | 6010, 111 | 6138, 239 |
| 2962 | 5976, 111 | 6104, 239 |
| 3046 | 5976, 111 | 6104, 239 |

The last opening submission is t2886. There are no panel pieces from
t2887 through t2962 inclusive. The 75 travel steps at −116/256 take
place on t2888–2962. The first closing submission follows on t2963. The opening instead leaves a two-column BG1 doorway. The
first three cells return to the original descriptors at closure.
For each cell the following priority and palette values apply to all
four open-state characters. The stage character transfer and its dynamic
writes were checked for overlap. The three old gate cells use priority
0 and palette 7. Their open replacements have priority 1 and collision 0.

| WRAM | Before and after | Open | Collision | Priority | Palette | Opaque BG pixels |
| --- | --- | --- | --- | ---: | ---: | ---: |
| `$7E33BC` | `$0081` | `$016D` | `$3D → $00` | 1 | 3 | 256 |
| `$7E33DC` | `$0082` | `$017A` | `$3D → $00` | 1 | 3 | 256 |
| `$7E33FC` | `$0083` | `$017A` | `$3D → $00` | 1 | 3 | 256 |
| `$7E33BE` | `$016F` | `$016F` | `$00 → $00` | 1 | 3 | 256 |
| `$7E33DE` | `$017C` | `$017C` | `$00 → $00` | 1 | 3 | 256 |
| `$7E33FE` | `$0188` | `$0188` | `$00 → $00` | 1 | 3 | 256 |

Every presented panel piece uses priority 3. At the pinned host revision
[the sprite is hidden during travel](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Objects.X1/X1AirportGate.cs#L84-L109). The native lack
of a panel during this interval agrees with that choice. A missing
doorway should be checked against [the map changes](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/X1AirportPrograms.cs#L69-L73),
BG priority and the first closing submission. A raw visible flag alone
cannot establish whether the assembled scene is correct.

## B316 · Contact, pose and carry are different observations

The two runs initially keep the incoming airborne image 27 on the
capture update. At u1 the player already shows image 0 with action
`$46`. The rider latch at deck `+$2C` clears on u2–16 during folding.
Support resumes on u17. Image 0 lasts through u80, then images 0–2 cycle
while held. A continuous falling pose across the fold is
inconsistent with the observed player script. Contact flags alone
would misclassify the intervening visits.

| u | Gate X, Y | Lower X, Y | Action | Image | $0BD3/$0BD4 | Rider | Player pieces | Deck pieces |
| ---: | --- | --- | --- | ---: | --- | ---: | ---: | ---: |
| -1 | 6210, 351 | 6251, 349 | `$08` | 27 | `$00/$00` | 0 | 10 | 24 |
| 0 | 6212, 354 | 6249, 354 | `$46` | 27 | `$00/$04` | 1 | 10 | 24 |
| 1 | 6212, 352 | 6249, 352 | `$46` | 0 | `$00/$04` | 1 | 8 | 24 |
| 2 | 6212, 352 | 6249, 352 | `$46` | 0 | `$00/$00` | 0 | 8 | 24 |
| 4 | 6212, 347 | 6249, 347 | `$46` | 0 | `$00/$00` | 0 | 8 | 21 |
| 8 | 6212, 343 | 6249, 343 | `$46` | 0 | `$00/$00` | 0 | 8 | 21 |
| 12 | 6212, 339 | 6249, 339 | `$46` | 0 | `$00/$00` | 0 | 8 | 18 |
| 16 | 6212, 339 | 6249, 339 | `$46` | 0 | `$00/$00` | 0 | 8 | 18 |
| 17 | 6212, 337 | 6249, 337 | `$46` | 0 | `$00/$04` | 1 | 8 | 18 |
| 79 | 6212, 275 | 6243, 275 | `$46` | 0 | `$00/$04` | 1 | 8 | 18 |
| 159 | 6052, 275 | 6083, 275 | `$46` | 0 | `$00/$04` | 1 | 8 | 18 |
| 160 | 6052, 274 | 6083, 274 | `$46` | 0 | `$00/$04` | 1 | 8 | 18 |
| 161 | 6052, 273 | 6083, 273 | `$46` | 1 | `$00/$04` | 1 | 9 | 0 |
| 227 | 6052, 207 | 6083, 207 | `$46` | 0 | `$00/$04` | 1 | 8 | 0 |
| 350 | 6052, 207 | 6083, 207 | `$46` | 0 | `$04/$04` | 1 | 8 | 0 |
| 410 | 6052, 207 | 6083, 207 | `$46` | 0 | `$04/$04` | 1 | 8 | 0 |
| 411 | 6052, 207 | 6083, 207 | `$46` | 0 | `$04/$04` | 1 | 8 | 0 |
| 412 | 6052, 207 | 6083, 207 | `$46` | 0 | `$04/$00` | — | 8 | 0 |
| 471 | 6052, 207 | 6083, 207 | `$46` | 0 | `$04/$00` | — | 8 | 0 |
| 761 | 6052, 207 | 6083, 207 | `$00` | 0 | `$04/$00` | — | 8 | 0 |
| 762 | 6052, 207 | 6083, 207 | `$00` | 0 | `$04/$00` | — | 8 | 0 |

The flags and counts shown are from the gate path. The independent
[record](b314-airport-scene.json) retains both paths. The boarding
slot is released on u412. The player's held action persists through
u760. Compare [the host hold](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X1/EagleBoarding.cs#L209-L230), [fold](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X1/EagleBoarding.cs#L89-L112)
and [release](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X1/EagleBoarding.cs#L159-L175) independently. Verify the transition
from the incoming image on the update after capture, even if the
ordinary grounded flag is clear. The host sets the rider on capture
and first resolves support again in [Moving](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X1/EagleBoarding.cs#L114-L133). Its
folding branch keeps the latch across the native gap at u2–16.

## B317 · The two cannon markers and both cleanup paths

The checkpoint-one route uses the [cannon](../native-code/x1/x1-actor-death-rogumer-cannon.md)
at events 98 and 100, coordinates (6086,178) and (6190,178). The first
two count columns track occupied `$50` bodies and `$13` rounds. The last
two are source-marker bytes. The player takes the two projectile hits
at t2330 and t2442. Both bodies are gone before the route fork.

| t | Bodies | Rounds | #98 | #100 |
| --- | ---: | ---: | ---: | ---: |
| 2100–2290 | 0 | 0 | 0 | 0 |
| 2291–2310 | 1 | 0 | 1 | 0 |
| 2311–2329 | 1 | 1 | 1 | 0 |
| 2330–2374 | 1 | 0 | 1 | 0 |
| 2375–2400 | 0 | 0 | 1 | 0 |
| 2401–2420 | 1 | 0 | 1 | 1 |
| 2421–2441 | 1 | 1 | 1 | 1 |
| 2442–2485 | 1 | 0 | 1 | 1 |
| 2486–2650 | 0 | 0 | 1 | 1 |

Both paths keep zero such actors and shots through u762, the first
boss weapon test. That observation alone cannot test cleanup of live
cannons. Four independent controls isolate what the markers mean.

* **Untouched.** Each scanner claim initializes 13 HP. Two actor
  visits with camera X 400 beyond its anchor clear visibility while
  keeping its slot and marker. Crossing the admission column again
  produces no duplicate. Restoring the camera presents the same slot.
* **Destroyed.** A centered pellet at one remaining HP with the small
  pool full takes `$87:D3FA`. The body is freed while the marker stays
  claimed. A new column scan admits no replacement in that stage state.
* **Fresh start.** READY at checkpoint one (3312,0) or two (6672,0)
  leaves both claims free. Forcing the original columns independently
  can admit each cannon. The normal [checkpoint-two route](../../../tools/parity/test_x1_eagle_checkpoint.py)
  starts east of both. A claim is local to a stage load.
* **Live pair.** Scan events 97–100. Dispatch each cannon twenty times
  with X at (6138,239), leaving shots pending in `$1428` and `$1468`.
  On copies of that exact state, gate contact at (6138,239) and lower
  lift contact at (6212,356) each remove both enemies and both shots.
  The lift survives. The upper route starts gate phase 4. The lower
  route removes the waiting gate on its next item visit. All three
  markers 98–100 stay claimed in both controls.

The host [gate](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Objects.X1/X1AirportGate.cs#L80-L87) and [lift](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X1/EagleBoarding.cs#L221-L230) both
contain removal loops. Log the two source claims, entity identities,
pending shots and any later spawn when comparing the reported build.
A global ban on future checkpoint spawns would exceed this evidence.

## Source locations and reproduction

The selected instructions have 8-bit accumulator and index widths,
DBR `$86` and direct page at the active record unless indicated.

| Bus | Headerless offset | Instruction | Effect |
| --- | --- | --- | --- |
| `87:C08F` | `03C08F` | `TSB $11` | Set facing using $40 in A. |
| `87:C0CA` | `03C0CA` | `BCC $87:C0AD` | Skip presentation when the unsigned Y comparison cleared carry. |
| `81:ECE9` | `00ECE9` | `JSL $84A1A6` | Clear eligible enemies except the boarding record. |
| `81:ECED` | `00ECED` | `JSL $84A28B` | Remove hostile shots. |
| `81:ED04` | `00ED04` | `JSL $8280B4` | Queue the panel on the contact visit. |
| `81:ED49` | `00ED49` | `JSL $82823E` | Move X with D at the player. No panel request in the travel loop. |
| `81:ED93` | `00ED93` | `JSR $EDBC` | Write the three original gate cells. |
| `87:C0E6` | `03C0E6` | `JSL $849FF2` | Start player action $46. |
| `87:C0EA` | `03C0EA` | `JSR $C35F` | Clear other regular actors at capture. |
| `87:C0ED` | `03C0ED` | `JSL $84A28B` | Clear hostile shots at capture. |
| `87:D3FA` | `03D3FA` | `JSL $828398` | Release the destroyed cannon without rearming its marker. |

The JSON uses decimal numbers. Runs include both endpoints. `prefix`
and `cannon` append counts of bodies and rounds and marker bytes 98
and 100 to t ranges. `gate` appends phase, gate frame, player action,
pieces, priority list and edit count. `travel` is t, camera XY and
player XY. Relative u ranges `contact` append action, the two contact
bytes and rider. `movement` appends deck frame, facing mask, descriptor
and piece count. `pose` appends player action, group and frame.
`samples` follows the B316 table with one route's XY and camera XY.

With the [private image](../native-code/README.md), run
`python -B tools/parity/native_x1_airport_scene.py --replay --write`
to rebuild both approaches and the report. Without `--replay` it uses
the recorded route summaries and executes the short controls. Omit
`--write` to compare and run `python -B tools/parity/test_x1_airport_scene.py`
for regression checks. X2 and X3 are outside this study.
