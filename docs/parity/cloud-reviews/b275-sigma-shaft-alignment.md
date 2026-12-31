# B275. Two entries into the X2 shaft

This follows the [original dispatches](b275-sigma-descent.md),
[compiled comparison](b275-sigma-descent-host.md) and
[palette change](b275-sigma-descent-engine.md). Keep their original
revisions and timestamps. D0 below is the player release at
`$29:C3D8` in the CPU experiment and Zero reaching Done in the
packaged stage. D1 is the next player dispatch.

## What caused the two-pixel difference

At checkpoint zero of stage 5, final variant, recover all three parts.
In the packaged run, wait 370 visits, set the player to (start,440)
and the camera to (3282,272), then wait 450 visits. Hold Right until
Zero takes over, give the dialogue HUD Start, then hold Right for
the indicated number of visits starting on D1. The CPU harness
begins in the controlled upper room with the integer position reached
at takeover. It runs the existing text and graphics workers. Set both
current and previous X once before dispatch. All columns marked Q8
are integer counts of 1/256 pixel.

| Start | Takeover X | Upper steps left | CPU release | Release X Q8 | Right through | D354 X Q8 | Lower steps left | Final X Q8 |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 3409 | 3648 | 10 | 2136 | 930128 | D52 | 948072 | 48 | 930024 |
| 3410 | 3649 | 11 | 2135 | 930008 | D54 | 948704 | 49 | 930280 |

The second approach walks one extra step of 376/256 pixel. It starts
one pixel farther right, leaving a net −120/256 pixel at release.
D51 loses support. D52 changes the motion state. Holding Right
through D54 adds two airborne updates of 376/256 pixel. That accounts
for the entire difference between 3703 + 104/256 and 3705 + 224/256.
The same inputs give the same X in both implementations.

## The missing player command

With the new assertions alone on the previous engine, all three
corridor runs first diverged on D319. Expected Y was 489792/256.
The player kept falling to 491264/256. Input lock by itself allowed
ordinary movement to integrate another 1472/256 pixel.

| Visit | CPU observation and engine check |
| --- | --- |
| D318 | `$08:DCED` posts command `$9E`. The normal falling pose is still visible. |
| D319 | `$08:C664`, `$08:A757`, `$08:BE8C` and `$08:BE91` begin action `$021E`, zero both speeds and keep the position fixed. |
| D320–342 | `$00:D928` accelerates by 64/256 per visit. `$08:A78A` retains 1408/256 after the first 1472/256 movement. |
| D354 | Y reaches 2051.25, with BG1 at (3584,1923) and BG2 at (1792,1089). The old crossing was D342. |
| D367, D380, D393, D406 | Row six advances after each 13 eligible visits. |
| D554 | Y reaches 3201.25. Nine visits remain on the suspended clock. |
| D607 | `$08:D199` records floor contact at Y 3503 after the boss update. The falling pose remains active. |
| D608 | `$08:A776` consumes support, switches to `$041E` and allows Neo Sigma to seal the shaft. |
| D639–642 | `$08:DD29` requests `$BA`. Action `$3A` takes over on D640 and the first leftward step occurs on D642. |
| D735–795 or D736–796 | Five arena lighting changes are 15 visits apart. The longer walk takes one extra visit. |

The test compares X, Y and support on every visit through the final
lighting change. The shaft now uses the existing wait adapter, including
its helmet-dependent air and ground poses. The direct arena and full
small pool controls exercise admission and failed allocation separately.

## Speeds during the three walks

At revision `2d73749ed`, the position checks passed but a second
comparison found a speed difference during grounded action `$3A`.
Both Zero checks and all seven virus routes reported (0,0) instead
of (−376,0) after accepting the target. All three lower corridor
checks reported (0,0) instead of (0,1408) on D640.

Trace the grounded branch of `$08:B634` at offsets 45, 47, 48,
49 and 51 from the left camera edge, with four incoming speed
pairs. Only `$08:B68A` writes `$09F2–3` in the eight visits after
takeover. It sets the horizontal speed on entry to phase 6. The
test before `$08:B6C0` allows one pixel on either side. Accepting
the target switches the phase and facing without clearing either
speed. The engine now keeps these stored speeds separate from
the displacement requested for the visit.

* The historical CPU start at Y 440 reaches Y 447 by falling.
  A second CPU setup puts the player on that floor, walking right,
  as in the packaged approach to Zero. It preserves vertical
  speed zero and reaches the same two release positions. The
  first visit of ordinary movement after release resets the speed.
* In Neo Sigma's room the player retains the terminal speed 1408.
  D641 selects −376 and D642 begins walking. The player stops
  on D690 or D691 and faces right. Both speeds remain stored
  through the last lighting update.
* At the start of the virus encounter the player is already at
  X 3633 + 232/256. The second visit selects −376. The third
  visit faces the player right again without taking a step.
  The packaged test checks the stationary position, direction
  and speed through the release on visit 427, counting from zero.

## Indexed layers

`test_x2_sigma_descent_alignment.py --write` generates
[the six references](b275-sigma-shaft-alignment.json) from the private
X2 image. It checks the initial pattern writes at `$00:87AF`, the
28,160-byte stage upload and the absence of a further character job.
Each 256 × 224 sample starts one scanline below vertical scroll.
Each plane retains tile priority in bit 7, the palette row and ink,
with zero for transparent pixels. Resolve high before low and BG1
before BG2 at equal priority. Hash the visible row-six words in
little-endian BGR555 raster order.

The packaged run checks the low and high calls to `RenderLayer`,
their origins, atlas and palette. Its projections read the loaded
texture and map priorities. Row six covers 57,344 positions in the
first five samples, then 32,512 at D554. These two-background checks
exclude OBJ, hardware presentation, final RGB frames and audio.

## Lower fight and Shoryuken

The corrected descent adds twelve visits before landing and one
before sealing the ceiling. The two previous finishing-hit checks
then saw 54 and 46 HP in reverse order. A one-visit wait after
Zero restored the original phases without changing the sword strike.
The escape path still exercises its independent exit.

In the CPU contact control, use the live actor after 710 virus visits,
the lower room's actual collision map and a prepared action `$42`.
The starting positions reproduce the measured contact at
X = 3687 + 74/256, Y = 3503 and virus X = 3695 + 213/256, Y = 3471.
Run the player, weapon, boss and tile sweeps together at `$00:CE73`.
Hold `$09CB` equal between trials and start `$09CC` at 0, 1,
247 or 248. This isolates the contact and the byte wrap. It does
not replay the preceding fights in the CPU harness.

`$01:8C96` branches to `$01:8C9F` on odd `$09CC`. Even visits
reach `$08:D8A5`. The first accepted contact uses receiver 28
and costs two HP, then receiver 5 costs eight. Five consecutive
overlaps have the following results in both controls. The first
counter values here are observations of the packaged run.

| Path | First weapon counter | Virus HP after each overlap |
| --- | ---: | --- |
| Duel | 113 | 64, 62, 62, 54, 54 |
| Recovered parts | 188 | 62, 62, 54, 54, 46 |
| Duel + one neutral after Zero | 114 | 62, 62, 54, 54, 46 |
| Recovered parts + one neutral after Zero | 189 | 64, 62, 62, 54, 54 |
| B409 duel + five before Zero | 118 | 62, 62, 54, 54, 46 |
| B409 recovered parts + eight before Zero | 196 | 62, 62, 54, 54, 46 |

Set HP to eight after these overlaps in both harnesses. The next
even visit finishes the fight. The CH1 Violen check keeps its own
rise, hold and dialogue boundaries.

After READY, the ordinary packaged controls happened to have the
same parity on the host frame and the logic counter. With the
first weapon visit aligned to 255 and the host frame at 380, the
uncorrected attack reported 48 damage instead of zero. The adjacent
254 case already passed. The attack now reads the layout's logic
counter for initialization and subsequent visits in X2. The guard
against doing two updates on the spawn frame still uses the host
frame number.

## Reproduction

Set `XSHARP_TEST_ROM_X2` to the local USA image. From `tools/parity`
run the CPU tests below. Generate references only after inspecting
the decoded sources.

```sh
python -B test_x2_sigma_descent_alignment.py --write
python -B -m unittest test_x2_sigma_descent_alignment test_x2_sigma_descent test_x2_hunter_walk test_x2_direct_background test_x2_bank08_shoryuken test_x2_bank2a_virus_combat
```

The Release packaged checks are `X2SigmaShaftTests`,
`X2FinalRouteTests`, `X2ShoryukenClockTests` and
`X2ShoryukenFinishTests`. They use the original object pools where
specified and memory graphics. No full movie or Direct3D comparison
is implied.
