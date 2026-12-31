# P01 · X2 USA · Disk Boy and shield in the Burner recording

**Budget two separate enemy visits after capture.** At display
420 the shield rejects its owner in 702 master clocks. Its slot
remains occupied until another 414 clocks on 421. The captured
body keeps running routine `06` for **86 visits**, even when no
longer drawn. The body loses visibility on 503. The
[ordinary crystal](p01-burner-crystal.md) loses it on 505 and
removes the body before the enemy scan on 506.

This extends [the player timing](p01-burner-player.md). All costs
below include the long-call trampoline and RTS. Supply one value
per occupied slot to the [actor planner](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/XSharp.Gameplay.X2/X2MainActorWorkPlanner.cs#L20-L33).
It charges the outer scan separately. The two receivers contribute
476,824 and 206,160 intrinsic master clocks respectively.

## Order of the two hits

The Reploid leaves slot `0D18` on 382. Disk Boy ID `49` takes that
address. During 383 its initialization finds the first three slots
occupied and reserves `0DD8` for ID `4A`. The shield already runs
in the same scan with owner word `0D18` at `+37`. Both first take
the hidden contact paths on 384. The guard wait starts at 60 and
immediately decrements to 59.

The following pairs repeat each complete receiver with only the
`10D8` weapon header cleared. The scan cost includes the JSL to
`$08:D79A`. The empty visible scan costs 2,186.

| Display | Receiver | With shot | Without | Weapon scan | Extra work after the scan |
|---:|---|---:|---:|---:|---:|
| 401 | Body | 9,336 | 6,954 | 4,568 | 0 |
| 401 | Shield | 9,624 | 7,242 | 4,568 | 0 |
| 402 | Body | 9,336 | 6,954 | 4,568 | 0 |
| 402 | Shield | 16,406 | 7,242 | 10,334 | 1,016 |
| 419 | Body | 15,306 | 6,894 | 10,528 | 70 |
| 419 | Shield in flight | 3,202 | 3,202 | 0 | 0 |

- **402.** The body decrements `+35` to 41 and returns with `+36=01`.
  The negative response at `$05:8EE7` lets the shield issue request
  `3E` at `$05:8EEB` (810 clocks with byte indexes). `STZ $0036,X`
  at `$05:8EF3` clears the owner's condition later in the same scan.
  The remaining 206 clocks include the branch difference and state writes.
- **403–409.** The body pauses the timer and selects pose 4. Advancing
  it takes 806 clocks per call on 404–409. Only on 409 does it also
  select pose 5 and enter step 6. The shield starts at (708,896)
  on 403. For each of the next 16 visits subtract 24 from upward
  velocity, then subtract that velocity from raw Y. The last point is
  Y 836.75, velocity +768 in native units. The animation loop on 417
  costs 914, including 108 for the signed jump.
- **419.** The body has 15 HP remaining. The positive result after
  `$05:8C90` clears attribute bits `0E` via `TRB $11`. This path
  takes 92 clocks after the scan instead of 22. The shield has
  already left the contact routine and continues upward.

## Independent timing controls

The [annotated actor disassembly](../native-code/x2/x2-actor-disk-boy08.md)
contains the full state tables. Entry is A8, X8, DB `06` with D
pointing to the receiver. The table gives headerless LoROM offsets.

| Bus | File | Instruction or transition | Measured consequence |
|---|---|---|---|
| `00:FDC7` | `007DC7` | `JSL $058C1F` | Body dispatcher. Initial work is 4,560. |
| `00:FDCC` | `007DCC` | `JSL $058E83` | Shield dispatcher. Initial work is 1,966. |
| `05:8D65` | `028D65` | `LDA $36` | The guard timer stops when condition becomes zero. |
| `05:8E57` | `028E57` | `LDA $33 / TSB $11` | Mode 6 restores attributes, resets pose 4 and skips both contacts. |
| `05:8F3D` | `028F3D` | `JSL $08C673 / JSL $00D98D` | During ascent, 2,970 plus 232, 806 or 914 for animation. |
| `05:8FD8` | `028FD8` | `REP #$10 / LDX $37` | Inspect owner using X16. `SEC` marks a rejected owner. |
| `05:8ED3` | `028ED3` | `LDA #$04 / STA $01` | Schedule removal and return without motion. |
| `05:8FB6` | `028FB6` | `JML $00DB5C` | Clear this child on its next pass. |

The invalid-owner probes give 536 clocks for vacancy, 606 for wrong
ID, 676 for owner routine 4 and 702 for routine 6. A valid owner
with `+37=0` takes 798 and retains the child in routine 2. Allowing
the shield to move instead of rejecting the frozen owner would cost
3,776 and raise it by another 744 subpixels on 420.

The frozen body reselects script `F30E`, countdown one, every time.
The measured prefix inside the trampoline is 166 clocks. Add 62 for
the pose JSL and 1,178 for the assignment, then use the existing
[submission helper](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/XSharp.Gameplay.X2/X2DiskBoyGuardWork.cs#L95-L103).
The 83 visible visits each cost 2,384. The three vertical misses cost
2,000 each. At 503 the body has Y 896 against camera Y 655, while
the crystal is at integer Y 890. Direct boundary probes admit relative
Y −16 and 239. They reject −17 and 240. A horizontal miss costs 1,836.

## Per-display evidence

Call 1 is display 189. State columns give lifecycle, action and step
in hex. Timer and condition are body `+35` and `+36`. Draw is body
`+0E` after its handler. The shield goes through a final clear on 421.

| Display | Call | Body | Shield | Body state | Shield state | Timer | Condition | Draw |
|---:|---:|---:|---:|---|---|---:|---|---|
| 383 | 195 | 4,560 | 1,966 | `02/00/00` | `02/00/00` | 0 | `01` | `00` |
| 384 | 196 | 4,728 | 2,916 | `02/02/02` | `02/00/00` | 59 | `01` | `81` |
| 385 | 197 | 6,954 | 7,242 | `02/02/02` | `02/00/00` | 58 | `01` | `81` |
| 400 | 212 | 6,954 | 7,242 | `02/02/02` | `02/00/00` | 43 | `01` | `81` |
| 401 | 213 | 9,336 | 9,624 | `02/02/02` | `02/00/00` | 42 | `01` | `81` |
| 402 | 214 | 9,336 | 16,406 | `02/02/02` | `02/02/00` | 41 | `00` | `81` |
| 403 | 215 | 8,196 | 4,050 | `02/02/04` | `02/02/02` | 41 | `00` | `81` |
| 404 | 216 | 7,814 | 3,202 | `02/02/04` | `02/02/02` | 41 | `00` | `81` |
| 406 | 218 | 7,814 | 3,776 | `02/02/04` | `02/02/02` | 41 | `00` | `81` |
| 408 | 220 | 7,814 | 3,202 | `02/02/04` | `02/02/02` | 41 | `00` | `81` |
| 409 | 221 | 9,110 | 3,776 | `02/02/06` | `02/02/02` | 41 | `00` | `81` |
| 410 | 222 | 6,894 | 3,202 | `02/02/06` | `02/02/02` | 41 | `00` | `81` |
| 417 | 229 | 6,894 | 3,884 | `02/02/06` | `02/02/02` | 41 | `00` | `81` |
| 419 | 231 | 15,306 | 3,202 | `02/02/06` | `02/02/02` | 41 | `00` | `81` |
| 420 | 232 | 2,384 | 702 | `06/00/06` | `04/02/02` | 41 | `00` | `81` |
| 421 | 233 | 2,384 | 414 | `06/00/06` | `00/00/00` | 41 | `00` | `81` |
| 502 | 314 | 2,384 | 0 | `06/00/06` | — | 41 | `00` | `81` |
| 503 | 315 | 2,000 | 0 | `06/00/06` | — | 41 | `00` | `00` |
| 505 | 317 | 2,000 | 0 | `06/00/06` | — | 41 | `00` | `00` |

## XSharp and limits

At `654638a98` the [guard timing helper](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/XSharp.Gameplay.X2/X2DiskBoyGuardWork.cs)
matches the no-weapon projection for both actors on 383–402, including
initialization. The normal-weapon adapter has the separate limitation
recorded in the contact review. [DiskBoyMotion](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/XSharp.Enemies.X2/Enemies/Functional/DiskBoyMotion.cs)
and [DiskBoyShieldMotion](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/XSharp.Enemies.X2/Enemies/Functional/DiskBoyShieldMotion.cs) agree on
12 body and 11 shield fields per visit from 383 through 419 once the
lethal event is supplied on 402. The independent shield control also
stops without moving when its owner is invalidated on 420.

The [host adapter](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/XSharp.Enemies.X2/Enemies/Functional/DiskBoyShield.cs#L64-L100) checks
`IsCrystallized` before motion. Its kill request does not determine
how much CPU work belongs to each native visit. The diagnostic uses
the existing [animation helper](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/XSharp.Gameplay.X2/X2ActorAnimationWork.cs) for
403–419 and the explicit frozen prefix above for 420–505.
The calculations expose the missing timing branches. They do not
test full host scheduling, the composed image or other games.

The [receipt](p01-burner-guard.json) checks 162 actor calls by
restarting each trampoline with its measured entry registers and
memory. The direct calls reproduce all 31,104 bytes checked across
the three 64-byte records per visit, plus the clocks and ordered
execution markers. The continuous replay checks 318 low-WRAM
observations of 8 KiB, transfer requests and 9,284 common callbacks
through 506. The complete paired reference has 24,357 callbacks.

Rows give display, then two groups of handler, empty-weapon projection,
player and weapon contact clocks. Next come body and shield reaction
animation clocks, then body routine, action, step, timer, condition,
draw, HP and pose. Through 421 they also include shield routine,
action, step, draw, HP, raw X/Y, native VY and pose. Poses list
script, countdown, frame flags and animation flags.

```sh
cd tools/parity
python -B native_x2_burner_guard.py --verify
python -B -m unittest test_x2_burner_guard
python -B native_x2_burner_guard.py --verify --rom
python -B native_x2_burner_guard.py --verify --private "$PAIRED" \
  --reference-dir "$LOW_SERIES" --build "$TRUSTED_ENEMY_BUILD"
```

The private check needs the approved `XSHARP_TEST_ROM_X2`,
paired Moth captures, independent scene-memory series and a trusted
Release build with gameplay, enemy and shared assemblies plus portable
symbols. It verifies 12 source documents and two embedded metadata
hashes. Use `--write` with the private arguments to regenerate.
Keep recordings, raw memory, images and binaries private.
