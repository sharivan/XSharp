# X2 Croaker Hopper projectile admission and reuse

**A second volley reuses the fractions from the first flight.** Both controllers release
three shots on visits 87 and 222 with the open budget. At 222 the first two shots start
at different coordinates. The managed controller also leaves the dispatcher slots free,
so a later allocation can use a slot that the ROM would still consider occupied.

The [actor listing](../native-code/x2/x2-actor-croaker-hopper.md) covers $07:A99B
and $01:CE56. The table shows admitted shots and remaining vacancies at visit 87,
in CPU / managed order. Bit i marks a free slot at $1318 + 64i. The last column counts
visits with any difference, including slot ownership.

| Facing | Initial mask | Recycled | Bias | Shots | Free mask | Different / measured |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| -1 | `FE` | 0 | 0 | 3 / 3 | `F0` / `FE` | 100 / 138 |
| -1 | `FE` | 0 | 1 | 3 / 3 | `F0` / `FE` | 97 / 98 |
| -1 | `00` | 1 | 0 | 0 / 3 | `00` / `00` | 98 / 98 |
| -1 | `10` | 1 | 0 | 1 / 3 | `00` / `10` | 98 / 98 |
| -1 | `42` | 1 | 0 | 2 / 3 | `00` / `42` | 98 / 98 |
| -1 | `92` | 1 | 0 | 3 / 3 | `00` / `92` | 98 / 98 |
| +1 | `FE` | 0 | 0 | 3 / 3 | `F0` / `FE` | 100 / 138 |
| +1 | `FE` | 0 | 1 | 3 / 3 | `F0` / `FE` | 97 / 98 |
| +1 | `00` | 1 | 0 | 0 / 3 | `00` / `00` | 98 / 98 |
| +1 | `10` | 1 | 0 | 1 / 3 | `00` / `10` | 98 / 98 |
| +1 | `42` | 1 | 0 | 2 / 3 | `00` / `42` | 98 / 98 |
| +1 | `92` | 1 | 0 | 3 / 3 | `00` / `92` | 98 / 98 |

## Earliest differences

- **Visit 87**. The actor reads three word pairs backwards from $06:C4DB. Each successful
  $00:DB1C takes the first vacant word. The manager imported the same eight-slot budget
  with original slots enabled, but CroakerHopper.Shoot only checks the global entity count.
  It produces all three shots even on mask 00. The single command $2E agrees in every
  case, including complete failure.
- **Visit 169**. With one extra initial count the dispatcher and $09CC both read 170.
  The CPU submits the shot at remaining time 15. The host checks FrameCounter=169 and
  hides it. This inverts all 15 final draw decisions per shot. With equal clocks all
  movement, timer and draw fields agree through expiration on 184.
- **Visit 222**. With no prepared fractions, the first two right-facing shots inherit
  (32,160) and (96,128) in units of 1/256 pixel. Facing left yields (224,160) and
  (160,128). These are the low bytes left by 96 steps of the previous volley.
  The third shot moves by whole pixels. All three managed shots start at (432,938).
  Separate recycled-slot controls show the same integer-only overwrite on the first
  release. No input corrects either trajectory after release.

## Conditions and limits

Visit zero places the first stage 02 marker at (432,948) with the player target
50 pixels to either side. The camera center is (432 ± 64,864), shifted in that direction.
[Weather](../native-croaker-weather/README.md) occupies slot zero and supplies scene 1.
The linked body starts pose 10 on visit 3. Marker 85, decision 86 and release 87 occur
after the preceding projectile scans. Initialization follows on 88 and movement on 89.
Both open cases without a counter bias run through 224. The CPU schedules both actor
pools, projectile scans and weather. The fixture supplies FireOnly, ticks the real owner
and its shots, completes their spawns at the next scan and removes them after expiration.
It reserves the weather slot on import. This is a controlled encounter, with no player
traversal, host camera streaming or measurement of rendered pixels.

The shorter runs isolate the first projectile lifetime after the same release gate.
Bias 1 changes the initial logic count. Recycled controls fork the CPU immediately
before release and assign (+4,+7)=(16+16i,240−16i) to slots 1 through 7. A reserved
slot there has header $0200, forcing the word test despite an inactive low byte.
The dispatcher receives those inactive records before simulation. A separate CPU test
covers all 256 vacancy masks at the release entry.

Each [managed record](managed.csv) starts with its case ID and carries
visit, logic, cues, admitted, free, vx0, vy0, x0, y0, timer0, alive0, draw0, vx1, vy1, x1, y1, timer1, alive1, draw1, vx2, vy2, x2, y2, timer2, alive2, draw2. Velocities and coordinates use 1/256 pixel, positive Y down.
Missing shots use seven −1 values. The expiration row retains final coordinates and
sets alive to zero. Draw is −1 outside the live movement window. The comparison uses
the CPU draw branch and host visibility for in-range centers. It excludes pixel output.

Run `python -B tools/parity/native_croaker_volley.py` with the pinned X2 USA image
to check the [recorded comparison](comparison.json). Add `--compare-managed` to run
the fixture with the current assemblies.
