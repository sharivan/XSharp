# P01 · X2 USA · Burner player calls through the jump from a crystal

**Display 440 needs the saved actor floor. Display 445 needs the Jump
edge before the floor check.** The first visit would cost 7,664 fewer
clocks and land in a different state without the crystal. On the second,
removing the old floor bit changes neither timing nor movement.
Between them, the retained actor saves 346 clocks per player visit.

This isolates the early player call at `$00:CEA4` after the
[Burner release](p01-burner-recovery.md). The separate
[Crystal Hunter control](p01-burner-crystal.md) measures the weapon
pool and enemy contacts. Only ordinary shots are in scope.

## Two equal admissions with different total costs

The dash Fire edge takes `LDA #$13` and `JSR $B6E7` at `$08:9D59`
in air or `$08:9CBA` on ground. Both calls take **5,920** intrinsic
master clocks, including JSR and RTS, with the first slot free.
The immediate load and the untaken skip branch add 10 more relative
to the held-input path. Independent stripped calls reproduce 17
ordered internal offsets and ten output fields at both returns.

| Display | Player call | Clear Fire only | Difference | Shot timer cost with / without Fire | Extra frame transfer |
|---:|---:|---:|---:|---:|---:|
| 401 | 22,938 | 12,734 | +10,204 | 168 / 108 | +4,098 |
| 419 | 19,288 | 18,924 | +364 | 168 / 1,752 | −4,098 |

Each press also adds 116 in `$08:BBD1` (1,084 against 968).
On 419, timer `+50` already reads zero. Without a press it underflows,
restores the nonfiring animation and forces the cached-frame refresh.
The shot replaces this work. Using the whole-call difference to price
the emitter would undercount the ground shot by 5,556.

### Admission order and counters

Player DP is `09D8`, DB `06`, M8 and X8 on entry. Offsets below are
for headerless LoROM. The [generic converter](../native-code/x2/x2-buster-storage.md)
also handles arm requests. Selection `+33=02` here takes the special
weapon path with `+59=00`.

| Bus | File | Instruction or test | Effect in these calls |
|---|---|---|---|
| `08:B6EA` | `0436EA` | `LDA $35 / CMP $67` | An outgoing shot at the limit of one rejects in 254 clocks. |
| `08:B6F0` | `0436F0` | `LDA $1F1E` | A busy request rejects in 302. Mask `04` in `+A5` rejects in 410 at the next gate. |
| `08:B711` | `043711` | `JSL $00DB02` | X16 returns `10D8` on the first vacancy. Eight occupied slots add 1,392. A full nine-slot search returns in 2,244 total. |
| `08:B85C` | `04385C` | `LDA $AA / CMP #$03` | Total two permits a shot. Three rejects **after** allocation search in 1,038. |
| `08:B88C` | `04388C` | `LDA $AF28,X` | A16, X16. Selection 2 reads cost `0100` at `06:AF2A` (file `032F2A`). `LSR $0002` at `08:B89D` halves this if `$1FD0 & 5` equals 5. |
| `08:B8A0` | `0438A0` | `LDA $1FB8,X / BIT #$3F00` | `40FF` fails like `4000`. `4100` is enough and stores `C000`. |
| `08:B8BB` | `0438BB` | `SBC $0002` | Carry set. Immediate stores at `08:B8C6` are `DB00` and `DA00`. End-of-display words are `5B00` and `5A00`. |
| `08:B90C` | `04390C` | `LDA $AF61,X` | A8, X16, index one. `06:AF62` (file `032F62`) supplies actor `07`. |
| `08:B71D` | `04371D` | `STA $1F1E` | Stores actor plus one. `+3D` is checked later, after the energy write. |
| `08:B735` | `043735` | `INC $35` | Start the outgoing count. The weapon pass owns `+AA`. |
| `08:B76B` | `04376B` | `STA $50` | Write 16, leave 15 after the animation visit. Weapon `+3C` receives `2C` in air and `28` on ground. |

The isolated `+3D=1` control spends energy and sets `$1F1E` but leaves
the slot inactive. Its reachability in this recording is unproven.
The other synthetic gate combinations are branch tests as well.

## What the movement clock must preserve

- At 406, releasing Dash with `+7E & $40` set exits before motion
  through `$08:C30A` and `$08:9D6D`. The [air recovery](../native-code/x2/x2-air-dash.md)
  request is `56/00`, 11,288 clocks. Keeping Dash costs 12,224,
  moves another 885 subpixels and decrements both `+50` and `+52`.
  Substituting floor mask `04` on release gives `20/00` in 11,340.
  On 407 Right exits recovery to `08/00` with no motion and sets
  `+87 & 4`. Neutral instead stays `56/01` and moves down 64 subpixels.
- At 436 the zero timer expires at `$08:B937`. The path from
  `$08:B930` through the jump to `$08:C65F` takes 1,752 clocks,
  versus 168 for a positive timer and 108 for `FF`. Expiry switches
  to `A51D`. The additional transfer at `$08:94A9` costs 4,098 net
  after the branch difference. The same net transfer occurs on 401.
- `$08:BECC` tests outgoing `+35` before global `$1F45`. They select
  286 and 394 clocks respectively, against 740 with both clear.
  On 438, outgoing is still set at the player call. Formation releases
  it later. Clearing only `$1F45` in isolated controls adds zero on
  438 and **346** on each of 439–445. All 192 player bytes still agree.
  The retained count is distinct from total `+AA`.

## Surface and Jump order

At `$08:9436` (file `041436`), `LDA $2B / ORA $2C / STA $5E` takes
90 clocks. The player later clears `+2C` at `$08:9493`. The weapon
can repopulate it before the next visit. The actual tile byte stays
zero on 440–445. Actor `C4` supplies the floor on 440–444.

On 440, releasing Jump reaches `$08:9878` with upward VY +147.
`$08:98DC` tests saved mask `04` and `$08:98E2` calls `$BA31`.
The landing state `0A/00` is transient. `$08:99C2` starts walking
to X 733, VY 0, VX 376. Clearing only the actor floor gives
`08/02`, X 735, VY −64, VX 885 in 17,088 clocks. Holding Jump
instead keeps `06/02` and VY +83 in 14,096. On all six visits
`C4` and `04` agree on 19 fields and clocks. `C0` behaves like zero.

On 445 the instruction starts at **`$08:9CBD`** (file `041CBD`).
The earlier [contact note](../x2-crystal-hunter/README.md) names
`9CBE`, the operand of `LDA $3B`. `BIT #$80` starts at `9CBF`.
The Jump edge calls `$08:D5B5`, returns with carry clear and reaches
`$08:B9C8` before `$08:9CCF` could read support. No Jump gives
`08/00` in 22,892 without support or `14/01` in 24,536 with it.
A synthetic ceiling at (743,836) also routes the jump through the
support test. The open-head branch alone costs 8,286 to `$B9C8`.

## XSharp comparison at `654638a98`

- [StepSpecial](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/XSharp/Engine/Players/SnesBusterChargeControl.cs#L102-L116)
  carries seven charge fields through 45 of 45 visits, issuing the
  two shot requests and crossing the threshold at 439. The late
  terrain planner agrees on X, Y, contact and clocks all 45 times
  with native pre-terrain input.
- [FromInitialState](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/XSharp.Gameplay.X2/X2NormalGameplayClock.cs#L105-L140)
  retains actor contact but imports default shot and arm records
  for these states. [MeasureNormal](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/XSharp.Gameplay.X2/X2PlayerDispatchWorkPlanner.cs#L80-L160)
  accepts just 415–418 with actual inputs. It tries the second
  airborne arm at 401. Three accepted visits match all 19 fields.
  On 417 image `36` and script `A614` should be `39` and `A62A`.
- The diagnostic projection removes Fire and shoulder input, resets
  the shot and arm records, restores the manual dash marker in `54`
  and supplies floor `04` only for 441–445. That last substitution
  gets past a guard, including on 445 when there was no actual floor.
  It produces 43 results, 37 exact on the checked fields. Five
  differences are confined to animation at 401, 410, 417, 421 and
  436. The sixth is the missing landing on 440. It rejects the two
  dash-recovery visits. The separate [charging projection](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/XSharp.Gameplay.X2/X2PlayerDispatchWorkPlanner.Charge.cs#L18-L55)
  on 440–445 keeps Fire. On 440 it reproduces the no-floor motion.
  On 441–445 the residual difference is entirely the selector.

The table uses intrinsic CPU master clocks. Early and late are the
two player JSL intervals. Timer zero in the cost column means the
timer path was skipped. Deltas are native minus the projected call.
No projection is reported for a rejected path.

| Display | Early | Late | Select | Charge | Timer | Mode | +50 | Δ motion | Δ charging |
|---:|---:|---:|---:|---:|---:|---|---|---:|---:|
| 401 | 22,938 | 23,960 | 740 | 1,084 | 168 | `54/01` | `0F` | +10,272 | — |
| 402 | 11,770 | 23,960 | 286 | 1,080 | 168 | `54/01` | `0E` | -214 | — |
| 404 | 12,224 | 23,960 | 740 | 1,080 | 168 | `54/01` | `0C` | +240 | — |
| 406 | 11,288 | 13,652 | 740 | 1,080 | 0 | `56/00` | `0B` | — | — |
| 407 | 16,876 | 13,674 | 740 | 1,080 | 0 | `08/00` | `0B` | — | — |
| 410 | 21,976 | 16,530 | 740 | 1,080 | 168 | `04/02` | `08` | +240 | — |
| 415 | 16,844 | 16,530 | 740 | 992 | 168 | `04/02` | `03` | +152 | — |
| 417 | 32,474 | 16,530 | 740 | 968 | 168 | `14/01` | `01` | +128 | — |
| 418 | 17,340 | 16,530 | 740 | 968 | 168 | `14/01` | `00` | +128 | — |
| 419 | 19,288 | 16,530 | 740 | 1,084 | 168 | `14/01` | `0F` | +6,174 | — |
| 420 | 19,860 | 12,044 | 286 | 1,080 | 0 | `06/00` | `0F` | -274 | — |
| 421 | 18,952 | 22,816 | 286 | 1,080 | 168 | `06/02` | `0E` | -214 | — |
| 435 | 13,306 | 22,286 | 286 | 1,080 | 168 | `06/02` | `00` | -214 | — |
| 436 | 19,670 | 22,286 | 286 | 1,080 | 1,752 | `06/02` | `FF` | +5,468 | — |
| 438 | 13,246 | 22,352 | 286 | 1,080 | 108 | `06/02` | `FF` | -274 | — |
| 439 | 14,620 | 22,286 | 394 | 2,346 | 108 | `06/02` | `FF` | +1,100 | — |
| 440 | 24,752 | 23,964 | 394 | 1,140 | 108 | `04/02` | `FF` | +7,558 | +7,318 |
| 441 | 16,294 | 23,964 | 394 | 1,140 | 108 | `04/02` | `FF` | -106 | -346 |
| 442 | 12,794 | 23,964 | 394 | 1,140 | 108 | `04/02` | `FF` | -106 | -346 |
| 443 | 31,398 | 23,964 | 394 | 6,642 | 108 | `14/01` | `FF` | +5,396 | -346 |
| 444 | 17,012 | 23,964 | 394 | 1,140 | 108 | `14/01` | `FF` | -106 | -346 |
| 445 | 31,532 | 12,044 | 394 | 6,640 | 0 | `06/00` | `FF` | +5,394 | -346 |

## Evidence and reproduction

The [receipt](p01-burner-player.json) covers 257 independent 8 KiB
low-WRAM checks through 445, 6,682 common callbacks and transfer
requests. The complete paired reference has 24,357 callbacks.
The 45 direct early calls check 8,640 player bytes. Native execution,
private paired captures and managed projections have separate roles.
These controls do not establish continuous host parity, image parity
or behavior on X1 and X3.

Rows store display, early/late/select/charge/timer/emitter/extra
transfer clocks, input mode, output mode and step, timer before
and after, charge count and phase, input outgoing/total/retained
counts, tile/actor/saved contact, frame flags and script, actual
admission, motion and charging deltas. Field differences store
index, projected and native values. The 19 fields in order are
mode, step, raw X/Y, VX/VY words, air speed, gravity, boost,
flags, fall flags, descriptor, countdown, animation flags,
frame flags, script, cached frame, dash timer and step timer.
Support alternatives store clocks, mode, step, integer X/Y and
native VX/VY. Emission offsets are relative to each JSR.

```sh
cd tools/parity
python -B native_x2_burner_player.py --verify
python -B -m unittest test_x2_burner_player
python -B native_x2_burner_player.py --verify --rom
python -B native_x2_burner_player.py --verify --private "$PAIRED" \
  --reference-dir "$LOW_SERIES" --build "$TRUSTED_BUILD"
```

Use the approved private `XSHARP_TEST_ROM_X2`, paired Moth captures,
the independent scene-memory series and a trusted Release build with
portable symbols. Fifteen source documents are checked, including
the charge sources shared with the `ce0f310a6` base assembly.
Use `--write` with all three private paths to regenerate. Keep raw
memory, media and recordings out of version control.
