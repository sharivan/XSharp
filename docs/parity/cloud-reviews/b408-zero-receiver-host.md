# B408. X2 Zero's compiled receiver preserves the decision but changes the request

At `12d90e3ea87b48a14846a9298e24379a6834dbf2` all 114 response
bytes match the CPU tables. In the eleven controlled cases below
the compiled engine selects the same row and shot mode as the
[CPU probe](b408-zero-receiver.md). It enters retreat on the same
five cases. Only 2 of 11 impact requests agree. Those are the two
reflections. This comparison covers state and numeric metadata only.

## Matched cases

The host probe runs a fresh `PackagedStage` for each row with
native slots and camera bounds. Load level test X2 stage 5,
checkpoint 0, variant `X2Final` with no recovered parts. Follow
the approach from `X2FinalRouteTests`. Run 370 idle ticks, place
the player at (3410,440) and the camera at (3282,272), then run
450 idle ticks. Starting at T0, hold Right during Waiting and
give Start to the text HUD. The first Fight update is T1117.
The native comparison uses its own clock and first Fight update
at visit 922.

Before that update, set both host HP fields together for reduced
HP tests. For the last two cases set Flash to ten and for the
last case also set Action to Defend. The ordinary 32 HP contacts
use the state reached by the route. Place one normal pellet,
semi-charged shot or ordinary dry Speed Burner at Zero's origin,
using the appropriate game factory or reservation. All eleven
start in `$10D8`. The host body occupies `$0DD8` and the CPU
fixture uses `$0D18`. Run the ordinary collision pass with neutral
input. No hit callback, response function or command is replaced.
These controlled contacts leave muzzle-to-body travel open.

The two HP columns share one cell. The first value compares the
host sprite's HP to CPU `+$27 & $7F` immediately after the
receiver. The second compares host control HP to the low seven
bits after Zero's own decision. Modes are decimal. Weapon ID,
action, row and request are hex. Requests exclude launch codes.

| ID | HP in | Action / Flash in | Row | Shot mode | Raw / control HP | Host phase | Flash out | CPU request | Host request |
|---|---:|---|---|---:|---|---|---:|---|---|
| `00` | 32 | `00` / 0 | `1A` | 4 | 32 / 32 | Fight | 0 | `2A` | `2A` |
| `01` | 32 | `00` / 0 | `1A` | 8 | 31 / 31 | Fight | 59 | `20` | `21` |
| `0E` | 32 | `00` / 0 | `1A` | 8 | 30 / 30 | Fight | 59 | `20` | `21` |
| `01` | 3 | `00` / 0 | `1A` | 8 | 2 / 2 | Fight | 59 | `20` | `21` |
| `01` | 2 | `00` / 0 | `1A` | 8 | 1 / 1 | Shattered | 0 | `20` | `21` |
| `01` | 1 | `00` / 0 | `1A` | 6 | 0 / 1 | Shattered | 0 | — | `21` |
| `0E` | 3 | `00` / 0 | `1A` | 8 | 1 / 1 | Shattered | 0 | `20` | `21` |
| `0E` | 2 | `00` / 0 | `1A` | 6 | 0 / 1 | Shattered | 0 | — | `21` |
| `0E` | 1 | `00` / 0 | `1A` | 6 | 0 / 1 | Shattered | 0 | — | `21` |
| `01` | 32 | `00` / 10 | `05` | 8 | 32 / 32 | Fight | 9 | `20` | — |
| `01` | 32 | `0A` / 10 | `00` | 4 | 32 / 32 | Fight | 9 | `2A` | `2A` |

## Handoff

* The numeric hook `NativeSoundRequested` records commands
  `$20/$21/$2A/$34` with the issuer and both HP fields at the
  call. No external recording or device is used. The two `$2A`
  requests come from the weapon. Each of the eight `$21`
  requests comes from `X2FinalZero`.
* At `X2HunterBody.ScanWeapons` the HP loss is applied before
  the request. At that point the sprite still distinguishes
  2 → 1 from 2 → 0. Both report control HP = 1, timer 60 and
  Shattered. The native first case requests `$20` and the
  depleted case skips it. The probe also checks the 1 → 0
  overkill with a two-point weapon.
* During recovery, row `$05` column `$01` gives zero damage.
  Both trajectories put the shot into mode 8, retain 32 HP
  and decrement the counter to nine. The CPU requests `$20`.
  The compiled branch returns before requesting any impact.
  Merely changing the constant at the loss site would miss
  this case and issue an extra request after depletion.
* The compiled 38-column checks cover rows `$1A/$05/$00`.
  Only columns `$00/$01/$0E` have dynamic host controls here.
  The CPU's `$19/$1A` ordering is covered separately in the
  native report. Keep changes local to the intended receiver
  until the other Hunter classes are checked.

## Reproduction

Use a .NET 9 Release build of the pinned revision in its source
tree. The probe verifies the portable symbol pairs, 25 source
documents and the [same level package](b275-sigma-descent-host.md)
as the all-parts route. Set `XSHARP_TEST_X2_SHAFT_BUILD` to
`XSharp.Tests/bin/Release/net9.0` and `XSHARP_TEST_ROM_X2` to
the private headerless USA image. From `tools/parity` run
`python -B -m unittest test_x2_zero_receiver_host` or regenerate
with `python -B managed_x2_zero_receiver.py --write`.
