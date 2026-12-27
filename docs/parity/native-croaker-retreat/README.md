# X2 Croaker Hopper retreat

The body starts its 180-update countdown on tick 23 and finishes on 203 in both runs.
**The companion falls one tick earlier in the managed controller.** At 203 it has
already moved down 1/4 pixel. In the ROM the owner still holds the link until 204.
The particle requests also change the RNG sequence before weather selection.

The table uses CPU / managed order. Slots are free small effects out of 40.
The final seed is measured after weather selection on tick 216. Extra calls exclude
the shared one per tick. The contact column records eligibility, independently of
whether a collision or damage actually follows.

| Free at entry | Extra RNG calls | Final seed | Minimum free | First contact gate | First fall | Last active child |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 39 | 46 / 0 | `03A1` / `1756` | 35 / 39 | 22 / 203 | 204 / 203 | 213 / 212 |
| 1 | 12 / 0 | `2A6D` / `1756` | 0 / 1 | 22 / 203 | 204 / 203 | 213 / 212 |
| 0 | 0 / 0 | `1756` / `1756` | 0 / 0 | 22 / 203 | 204 / 203 | 213 / 212 |

## Release and collision

- The [weather route](../native-croaker-weather/README.md) starts the stage 02 weather
  marker and switch at tick zero. The CPU uses the reset store at $00:809F..80A4,
  target (695,854), a Buster request on tick 2 and the second mobile marker at (656,884)
  on 20. Weather changes to 0 after child allocation on 21. Decision 22 clears +$3C on the
  child, allowing its own $07:AC3D collision call. The owner selects the combined box on 23.
- The fixture supplies Retreat and runs the actual AdvanceEntityControllers pass in body,
  child order. It mirrors the local stage floor at Y=896 and calls X2WeatherSelection
  once after every pass. The companion starts hidden and CheckTouchingEntities stays
  false through 202. Detach enables it on 203. The CPU shows a separate contact gate
  through 213. These observations leave real collision outcomes open.
- The ROM queues owner phase 4 on 203, still checks collisions and sends command 4
  when freeing the body on 204. The falling companion reaches Y=897.75 after ten steps.
  The next terrain sample selects retirement. The CPU requests command $23 again
  on 215, then clears the record on 216. With the same floor the host reaches
  Y=897.75 on 212 and marks the child for removal on 213.

## Small-pool pressure

The [owner](../native-code/x2/x2-actor-croaker-hopper.md) attempts a particle every eight
logic counts from 24 through 200. Slot $1818 already belongs to weather. The constrained
cases reserve inactive slots with nonzero high header bytes. With one free record only
$1CF8 is available. The first particle initializes on tick 24, moves up one pixel per pass
on 25 through 48 and retires on 49. With room for four concurrent particles the allocator
can satisfy all 23 requests. One free record permits ticks 24, 56, 88, 120, 152 and 184.
The [effect branch](../native-code/x2/x2-shared-03909e.md) shares its reader with other
actors. The launch speed here is $0100.

On tick 24 the initial RNG word is $C8C3. Success produces $5A1D then $0E2B for the
particle at (661,879) before weather reaches $2A55. Failure leaves the first draw to
weather, yielding $5A1D. Candidate 2 agrees throughout this region despite the different
seeds. With a full pool the RNG words agree on all 197 measured ticks.
The managed run uses the actual bounded small-object pool. No particle allocation
or extra RNG draw appears in the measured controller path.

## Reproduction

Each [managed record](managed.csv) has a case ID and tick, body, retreat, child, contacts, orphan, x, y, vy, rng, draws, candidate, free, commands.
The child coordinates and vertical velocity use 1/256 pixel, positive down.
Inactive child values are −1. The commands column counts requests for $23.
Run `python -B tools/parity/native_croaker_retreat.py` with the pinned X2 USA image.
Add `--compare-managed` for fresh managed results. This controlled comparison excludes
the full player route, host switch queue, visual composition and audio output.
