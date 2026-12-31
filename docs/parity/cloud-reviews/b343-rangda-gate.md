# B343. X1 Sigma II checkpoint three to the first exposed eye

The room appears in memory **101 updates before its first dispatch**.
The door admits the regular sweep on the update that finishes closing.
The room takes two further checks before it allocates any parts. Once
the gauge releases X, the round count and the eye command also run on
**separate updates**. The intervening global draw can change the eye,
attack and repeat budget.

This extends [the six elimination orders](b343-rangda-orders.md) with
the checkpoint, moving player, camera and gate. The reference is the
headerless X1 USA 1.0 image with SHA-1
`449a00631208fbcc8d58209e66d0d488674b7fb1`. All times are admitted
CPU updates. See the [tool](../../../tools/parity/native_x1_rangda_gate.py)
and [tests](../../../tools/parity/test_x1_rangda_gate.py) for the
counter and device boundaries. The host source is pinned to `79557df3a`.

## Admission and the object job

| Placement | Bus | File | Type / ID / parameter | X, Y |
| ---: | --- | --- | --- | --- |
| 74 | 85:A2A3 | 02A2A3 | `02/15/77` | 4896, 112 |
| 75 | 85:A2AB | 02A2AB | `00/07/91` | 5112, 103 |
| 76 | 85:A2B3 | 02A2B3 | `03/5D/00` | 5344, 128 |

On t0 the [checkpoint lookup](../native-code/x1/x1-shared-809e36.md)
reads group 7 at `86:AC06`, file `032C06`.
It registers the [object task](../native-code/x1/x1-service-80b087.md)
at `$80:B0A7` in slot `$40`. The first stage wait treats the job as
completed. Supply the metadata and palette writes from the independent
set 7 worker at the end of this entry call.

Placement 74 can request the same set on a crossing. CP3 starts beyond
that X and never executes the crossing request in these windows.
Placement 75 occupies `$1658` by t3. The room selects group 8 on t525.
There is no second object job request through the first exposure.
The group selector alone does not establish a reload during reveal.

## Door and controller clocks

Hold Right from t199 through t271 inclusive, then release all controls.
t0 starts the stage. t175 is the first teleport update after READY and
t198 ends with X at (4992,111). Camera top remains zero. The action is
the word at `$0BAA`. The next fields give the door and room words at
offset zero and the room word at +2. The last column gives the low HP
bits after the sweep. State words are hexadecimal.

| t | Player | Camera left | Action | Door | Room / phase | Set | HP |
| ---: | --- | ---: | --- | --- | --- | ---: | ---: |
| 199 | 4992, 111 | 4864 | `0002` | `0201` | `0000/0000` | 7 | 0 |
| 271 | 5094, 111 | 4864 | `0218` | `04FF` | `0000/0000` | 7 | 0 |
| 323 | 5094, 111 | 4864 | `021C` | `06FF` | `0000/0000` | 7 | 0 |
| 423 | 5139, 111 | 5087 | `021C` | `06FF` | `0000/0000` | 7 | 0 |
| 424 | 5140, 111 | 5089 | `021C` | `06FF` | `0001/0000` | 7 | 0 |
| 441 | 5147, 111 | 5120 | `001E` | `08FF` | `0001/0000` | 7 | 0 |
| 465 | 5147, 175 | 5120 | `041E` | `08FF` | `0001/0000` | 7 | 0 |
| 524 | 5147, 175 | 5120 | `041E` | `08FF` | `0001/0000` | 7 | 0 |
| 525 | 5147, 175 | 5120 | `001E` | `0000` | `0001/0002` | 8 | 0 |
| 526 | 5147, 175 | 5120 | `041E` | `0000` | `0001/0004` | 8 | 0 |
| 527 | 5147, 175 | 5120 | `041E` | `0000` | `0001/0006` | 8 | 0 |
| 528 | 5147, 175 | 5120 | `041E` | `0000` | `0001/0006` | 8 | 0 |
| 535 | 5147, 175 | 5120 | `041E` | `0000` | `0001/0006` | 8 | 0 |
| 559 | 5147, 175 | 5120 | `041E` | `0000` | `0001/0008` | 8 | 0 |
| 560 | 5147, 175 | 5120 | `041E` | `0000` | `0001/000A` | 8 | 0 |
| 562 | 5147, 175 | 5120 | `041E` | `0000` | `0001/000A` | 8 | 1 |
| 624 | 5147, 175 | 5120 | `041E` | `0000` | `0001/000A` | 8 | 32 |
| 625 | 5147, 175 | 5120 | `041E` | `0000` | `0001/000A` | 8 | 32 |
| 626 | 5147, 175 | 5120 | `0000` | `0000` | `0201/0000` | 8 | 32 |
| 627 | 5147, 175 | 5120 | `0200` | `0000` | `0201/0200` | 8 | 32 |
| 628 | 5147, 175 | 5120 | `0200` | `0000` | `0201/0400` | 8 | 32 |

- The [door](../native-code/x1/x1-boss-door.md) takes X on t271 and
  requests the opening command on t313. The t323 restore prefix leaves
  player action `$0204` and seed `$2B96` before the external read.
  The independent caller suffix selects action `$1C`.
- Placement 76 occupies `$0E68` on t424. The saved marker is `$FB7E`.
  X passes the player threshold before the camera reaches 5120.
  Closing starts on t441. The room remains idle through t524 while
  `$1F15` restricts the regular sweep. On t525 the door clears the lock
  before `$88:A9AD`. The room immediately locks X again.
- The X and camera checks run on t526 and t527. OAM has **zero** child
  entries on t527. From t528 through t559 the writer accepts 6, 6 and
  8 entries for right eye, left eye and nose. For delay zero, every
  t528–534 submission covers 1,954 distinct opaque child coordinates,
  with 594 nonblack at OBJ row 4 index 15. From t535–559 all 1,954 are
  nonblack. These are pre-composition measurements from the ordinary
  writer, before line limits, BG priority, brightness and color math.
- The room writes paired palette steps on t535, t543, t551 and t559.
  Gauge owner `$1F0E=$0E68` follows on t560. The room increments HP
  on even updates t562–624. Full HP still holds X on t625. Release
  follows on t626 and the first weapon gate clears at t657.

## First decision with the scheduler running

Delay the start of Right by the listed number of neutral updates and
shift the release by the same amount. Keep every other initial condition
fixed. The issue column gives the absolute time. The six hexadecimal
words are the RNG states after the two draws on the previous update
(global and round count) and four on issue (global, pair, side, repeats).
The last two columns give rounds, side, attack and repeat count.

| Delay | Issue | Committed words | ROM | Same-visit model |
| ---: | ---: | --- | --- | --- |
| 0 | 628 | `C4E1 4E2F EA19 BED7 3C13 B4C7` | 2 / R Single × 5 | 2 / R Chase × 5 |
| 1 | 629 | `4E2F EA19 BED7 3C13 B4C7 1EE5` | 3 / R Single × 3 | 3 / R Single × 5 |
| 2 | 630 | `EA19 BED7 3C13 B4C7 1EE5 5C41` | 2 / R Single × 3 | 2 / R Single × 3 |
| 3 | 631 | `BED7 3C13 B4C7 1EE5 5C41 1455` | 1 / R Chase × 3 | 1 / R Single × 3 |
| 6 | 634 | `1EE5 5C41 1455 3C91 B546 1F65` | 2 / L Volley × 3 | 2 / R Chase × 4 |
| 15 | 643 | `0237 063D 124F 3685 A328 E911` | 2 / L Split × 3 | 2 / R Chase × 2 |

The [host tables](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X1/Controllers/RangdaPattern.cs#L8-L22) match
`$86:D4F4` (16 counts) and `$86:D504` (16 command pairs), at file
`0354F4` and `035504`. The [host chooser](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X1/RangdaRoom.cs#L155-L164)
consumes the count and the three attack draws in one call when both
eyes are active. Its [gameplay draw](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/BaseEngine.cs#L2582-L2589)
is outside this call. For a controlled comparison begin immediately
before the same count draw. Feed the chooser words 2–5. The original
uses words 2, 4, 5 and 6. The [host RNG](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/RNG.cs#L38-L44) and
[update rule](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharpShared/Engine/SnesRandom.cs#L7-L11) suffice
because each selection masks only the low byte.

At delay 0 this changes Single to Chase. Delay 2 is a coincidental
match. Delays 6 and 15 change sides. Check the attack **and** the
committed state after the count-only update before diagnosing an
incorrect table. This comparison holds the incoming seed fixed. It
does not assume both systems reach that seed after the door.

## Handoff to the engine

The [CP3 smoke test](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/tests/XSharp.LevelSmoke/RangdaSmoke.cs#L17-L45)
waits for the door, requires 33 updates to fill setup and another 65
to release, then accepts either eye. The [host door](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/Entities/Objects/BossDoor.cs#L835-L854)
invokes [battle admission](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/BaseEngine.cs#L7435-L7456) at the end
of closing. Use **end of closing** as the first comparison point. The
native intervals are 35 updates to publishing the gauge and 66 more
to releasing X. Confirm the exact host marker positions before adjusting
timers. The [room](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X1/RangdaRoom.cs#L130-L164) combines the player
and camera checks and starts filling on the last reveal step. Check
the first increment in the [shared fill](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/Entities/Enemies/Bosses/Boss.cs#L365-L394)
against native t562. Compare the [part tint](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X1/RangdaPart.cs#L131-L138)
to the indexed result on the seven early submissions.

| Bus | File | M/X bits | Instruction | Interpretation |
| --- | --- | --- | --- | --- |
| 80:9DBC | 001DBC | 8/16 | LDA $A780,X | Fetch the CP3 object selector through the stage and checkpoint row. |
| 80:9E5C | 001E5C | 8/8 | JSR $B08B | Publish the object worker in slot $40 before the wait. |
| 81:E788 | 00E788 | 8/8 | JSL $849FAD | Restore action and draw once. Stop before the external read. |
| 81:E78C | 00E78C | 8/8 | JSL $849FC9 | Independent caller suffix requests traversal. |
| 81:E7DE | 00E7DE | 8/8 | JSL $849FE6 | Enter the closing lock after camera equality. |
| 81:E80E | 00E80E | 8/8 | STZ $1F15 | Clear the regular sweep restriction before the room runs. |
| 88:A9B8 | 0429B8 | 8/8 | STA $1F08 | Select group 8. No request to the object task here. |
| 88:A9D1 | 0429D1 | 16/8 | STX $02 | Advance to camera check after the unsigned player test. |
| 88:A9F4 | 0429F4 | 8/8 | JSR $ACDD | Admit both eyes before the nose. |
| 88:AA27 | 042A27 | 16/8 | STA $1F0E | Publish the room direct page to the gauge. |
| 80:9A96 | 001A96 | 8/8 | JSL $849086 | Advance the global stream on each admitted update. |
| 88:AAD0 | 042AD0 | 8/8 | JSL $849086 | Draw rounds. No attack draw follows this visit. |
| 88:AAEB | 042AEB | 8/16 | JSL $849086 | Use bits 1 through 4 as an even pair offset. |
| 88:AAF6 | 042AF6 | 8/16 | JSL $849086 | Bit zero becomes carry. Set selects right. |
| 88:AB15 | 042B15 | 8/16 | JSL $849086 | Take the low two bits plus two as the repeat budget. |
| 88:AE4E | 042E4E | 8/8 | STZ $30 | Clear the exclusion gate with V clear after BIT. |

## Reproduction and limits

Run `python -B tools/parity/native_x1_rangda_gate.py --write --check-host`
with the approved private image and pinned commit. Omit `--write` to
check the report, or omit `--check-host` on a shallow checkout.
Run `python -B tools/parity/test_x1_rangda_gate.py` for the six routes.

Use [the admission hooks](../../../tools/parity/test_x1_stage_admission.py)
and [the player windows](../../../tools/parity/test_x1_sky_claw_capture.py).
As in the [airport release control](../../../tools/parity/test_x1_airport_route.py),
the independent restore prefix stops before `$84:9FBF`. Every later checkpoint read must fail until a
fresh write. No cartridge result is supplied. The [aim helper](../native-code/x1/x1-shared-80ceb0.md)
reads the unsigned product of the last two operands. Blocking command calls
are observed at the interface. No audio, DMA timing, interrupt, movie
or final picture is modeled. These are conditional CPU results for X1.
The host comparison uses source and arithmetic, without a running host.
No X2 or X3 behavior or complete gameplay parity is inferred.
