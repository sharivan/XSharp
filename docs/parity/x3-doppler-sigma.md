# X3 USA · Doppler IV · Sigma and Kaiser

## The room owns one encounter

The final stage contains one enemy placement `$5E/00`. The
[hatch](x3-doppler-hatch.md) admits the offscreen record while the
player is moving into the room. Camera admission, movement of both
door panels, the first visible body and combat all occur on separate
updates. `$05:93D1` waits for the loader, the floor and the approach.
At the ordinary room edge, player X 1858 is still waiting and 1857
publishes the encounter. The opening derives that comparison from the
camera and tests the unsigned word. The shield is an independent
projectile admitted after publication.

The [room trace](https://github.com/sharivan/XSharp/blob/2e80c0b5432b1cb12e05b7a3060127255b1dac78/docs/parity/cloud-reviews/b195-doppler-objects.md)
identifies the change to `$5F/08` inside the existing record.
`DopplerSigma` keeps the placement and the same enemy slot across
both halves of the fight. Registering a second placed boss would
allow the scanner to allocate another body before the blackout.
The player and the stage retain their current session.

## Controls

The programs use requests, animation flags, collision results, grants
from the graphics worker, messages and health awards. The numbers
below index the controlled tests from the first call to the corresponding
actor. They describe those inputs only. Gameplay does not use an
absolute display number.

| Control | Observations |
| --- | --- |
| First introduction | The diminishing vertical displacement precedes message `$32`. With the controlled window duration, the message request is at visit 36 and the end of the 32-HP fill is at 569. |
| Second introduction | The three linked `$44` actors join at 28. Message `$33` starts at 128. The controlled animation, signed countdown, palette paths and health fill admit combat at 827. |
| Weapon response | The [two damage rows](https://github.com/sharivan/XSharp/blob/74450d041d5028ea15fe079eb2277ca8ec1b4578/docs/parity/native-x3-sigma-policy/README.md) are 31 and 32. Buster columns 0, 1, 3 and 6 select 1, 1, 2, 1 and then 128, 1, 2, 128. Response 128 denotes reflection. The flash has its own gate. |
| Defeat | The [defeat study](https://github.com/sharivan/XSharp/blob/460f12fee862db36d99ea7e0b71fa32285f098e7/docs/parity/cloud-reviews/x3-b52-sigma-flashes.md) distinguishes the two replacement visits, 94 and 153. The shared burst worker keeps its own phase. The first defeat darkens all background palettes. The reveal preserves the backdrop. |
| Beam | The collision reader uses the previous even page. Ordinary health drain samples every eight visits and armor changes the divisor to sixteen. The window closes before reporting completion to the body. |

The combat controls test the apex and the side decision separately.
They also cover a full projectile pool, acknowledgements from the
independent parts and the backward scan for the periodic caller.
Failing an allocation cannot produce feedback from an absent actor.

## Graphics and remaining evidence

The stage graphics transfer `$7C` supplies tiles 299 through 418.
The `$DA` command in the `$06:F3C3` directory selects a 2,048-byte
BG2 map with word destination `$5800`. Its 123 occupied cells use
palette five, sourced from `$0C:E40E`. The resource task checks the
tile range, palette, map geometry and the hashes of the two generated
object banks. The source image and all extracted resources stay local.

The presentation projects this map across the horizontal wrap. It
still needs a graphical comparison of beam windows, scroll phase,
priority, blackout and overlapping pieces against the original display.
The position and message tests cannot establish raster equivalence.

The second defeat releases the player and waits for a free enemy slot.
The `$60` controller handles the initial rotation and scale sequence,
then requests a type 2 `$20` ascent controller from the same pool used
by camera markers. The dynamic event has no placement. Its allocation
can retry and its lifetime is independent of the departing body.

## Pursuit timing and contact

Once the event is admitted, `$05:A0DC` runs the motion subroutine before
storing the new world coordinates in `+05,+08`. The chase at `$05:A129`
checks `$0A62` and then tests the **previous** center against the player's
current rectangle. The `$06:EDAF` rectangle extends 24 pixels in each
direction. Inclusive offsets from that center are as follows.

| Player rectangle | Horizontal | Vertical |
| --- | --- | --- |
| X, `$B404` | −30 to 30 | −37 to 39 |
| X dashing, `$B418` | −30 to 30 | −37 to 27 |
| Alternate player, `$B40E` | −30 to 30 | −45 to 39 |

An overlap posts cue `$0D` and changes the face to phase 4. The call to
`$04:D1CA` requests wait `$9E` when the player is alive and available.
It leaves HP alone. A nonzero `$0A62` skips the test and motion while
the scale timer continues. On a miss, the pursuit compares low bytes.
X wraps on subtraction. Y stops tracking once bit 7 is set. In phase 6
a move **up** to 32 returns at `$05:A1AE` before the scale check, even
on a multiple of four. The gameplay clock for both paths is `$09CC`.

The [CPU checks](../../tools/parity/test_x3_sigma_pursuit.py) and
[controller tests](../../XSharp.Tests/DopplerSigmaVirusTests.cs)
compare action, phase, X, Y, scale, activity and contact across 513
synthetic inputs, with additional checks on both sides of the thresholds.
These controls drive the camera and player independently. The stage
applies the movement, rebound and scale rules when the optional plane
is present. The hold requires the separate rising surface described
below. The ending remains open.
This stage is outside the six X3 movie comparisons.

With the authorized X3 USA image available at build time, run

```sh
python -B tools/parity/test_x3_sigma_pursuit.py
XSHARP_MUTE_AUDIO=1 dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~DopplerSigma|FullyQualifiedName~DopplerHatch|FullyQualifiedName~DopplerFlash|FullyQualifiedName~DopplerVirus|FullyQualifiedName~Cx4Wireframe'
```

The packaged-room test requires the hatch and both boss banks.
The tests use a device-free sound sink. A desktop graphics review needs
BSNESv115+ in BizHawk at normal speed, no skipped frames, 256 × 224 and
8:7 display. Keep the local recordings and captures outside the repository.

## Two command 08 lists and the BG3 map

The two records from `$05:A216` refer to X3 headers 0 and 4 in the
[CX4 input directory](native-cx4-inputs/README.md#x3). The first list
clears the 2,304-byte tile area, then draws 114 segments. The second
keeps the pixels and adds 31 segments. A continuation reuses the end
of the previous segment in the same list. Both use the same rotation
about Y, scale and depth origin. A zero rotation still multiplies by
65,535 and shifts right by 16. Moving that rounding step changes the
result. The minor line step multiplies by a **truncated** reciprocal.

The [command tests](../../tools/parity/test_x3_sigma_wireframe.py)
use the private X3 image and CX4 data ROM. The host publishes the two
lists and the device executes each pair synchronously. The test varies
the rotation and scale to cover 112 growth steps, 15 more rotations at
full size, and 113 sizes at angle zero. For each of the 240 inputs, the
[managed test](../../XSharp.Tests/Cx4WireframeTests.cs) compares the
combined digest of both tile states, including the first before the
additional lines are drawn. No frame or point arrays are stored here.

| Routine | Observed work |
| --- | --- |
| `$00:A4BD` | Fill both pages with character `$0200`. Place tiles 0 through 143 with high priority in the top-left 12 × 12 cells. |
| `$00:872F` | Commands `$A2` and `$A4` request 2,048 bytes each from `$7F:D000` and `$7F:D800` to VRAM words `$0800` and `$0C00`. |
| `$05:A28B` | Write the same word to the three visible BG3 colors. |
| `$08:8388` | Consume the transfer request at `$1F67` and copy 2,304 bytes from `$00:6300` to VRAM word zero. |
| `$02:DAE7` | Write 48 minus each screen coordinate to `$BD,$BF`. Enable BG3 at `$C1` when in range. |

`$05:A037` sets mode 1 with BG3 priority. `$08:80E6` writes the scroll
and mode to `$2111,$2112,$2105`. The 96 × 96 page is separate from
the ascending BG2 scenery and from the enemy OBJ queue. These checks
do not establish live transfer latency or prove the final composite.
The build reads the two lists and palette only from the local image.

To repeat the device comparison with both fixture variables set, run

```sh
python -B tools/parity/test_x3_sigma_wireframe.py
```

### Host overlay

`$05:A066` sets up the first device request while BG3 is off.
`$05:A27C` sets the screen mask on the next visit. The high priority
page is submitted through the scene overlay pass after the world and
before the HUD. Its top-left is the previously published center minus
(48, 49), accounting for the first visible scanline. Retirement hides
the plane. The [packaged stage test](../../XSharp.Tests/DopplerVirusStageTests.cs)
checks the position, the three palette entries and the complete 96 × 96
index buffer at three stages of the rotation.

| Angle | Scale | Occupied pixels |
| ---: | ---: | ---: |
| 3 | 1 | 4 |
| 40 | 56 | 331 |
| 0 | 112 | 639 |

The test uses the original inputs through the level package and a
memory texture. It does not compare a frame captured from the emulator.
Check window masking, the first visible scanline and the transfer
latency against a normal-speed display capture. A package without the
optional resource skips the overlay and supplies no contact rectangle.

## Wait and rising surface in the original

The [CPU controls](../../tools/parity/test_x3_sigma_rise.py) enter
`$39:C1A1` and `$07:F71E`. The first word of each 64-byte enemy record
must be zero. An occupied pool prevents the first `$2E` request. With
just one record available, the main body starts alone. It does not
retry the second allocation after an update frees a slot.

Both records follow the effective left bound plus 128. The first starts
444 pixels below the effective top and moves up one pixel on each of
248 visits. This includes the final decrement, even if the bound has
moved. Only the next visit follows the effective top plus 196. The other
record follows top plus 240. The two active records separately schedule
retirement at player X 2304 and release on the following visit.

The contact control runs the player at `$04:8000` with the floor flag
supplied. After the face requests a wait, the grounded action is
`$041E` and the airborne action is `$021E`. Four player visits leave all
16 HP. At that point the test introduces the **visible** first surface
at a controlled overlap. Its `$04:CB31` scan reaches `$04:CD6A`, sets
HP to 15 with the high marker and requests `$8E`. On the next player
visit the wait latch clears, the action becomes `$020E` and vertical
speed becomes `$0200` in the original upward-positive convention.
The stage controls below follow the two collision actors separately.

## Rising BG2 after Kaiser

On admission, event `$20` writes `$5A` to BG2SC. It selects two
vertically stacked 32 × 32 screens at VRAM word `$5800`. The request
at `$39:C18D` sets `$F2` to `$90`. The
[original worker test](../../tools/parity/test_x3_sigma_rise.py)
checks the dispatch, then runs the two decompressions separately,
assuming no later write has replaced the selector.

| Input | Range | Use |
| --- | --- | --- |
| Stage 13, resource `$7C` | `$11E..$12A` | Thirteen resident 4bpp tiles |
| Resource `$75` | Rows 0 through 52 | Empty, including the high-priority zero tiles in row 52 |
| Resource `$75` | Rows 53 through 63 | BG2 high priority, CGRAM row 7 |

The [render pass](../../XSharp/Engine/X3AscentScenery.cs) replaces the
room grid while the event controls the background. It uses the stage
palette and draws the occupied rows after the lower object pass and
before upper foreground tiles. Screen Y of the strip is
`53 × 8 − 1 − scrollY`. At scroll 200 the first row of the strip is
at 223, still transparent. Once scroll stops at 247, the first opaque
pixels are at 181. A 256-pixel horizontal period repeats across the seam.

The [packaged scene check](../../XSharp.Tests/DopplerSurfaceStageTests.cs)
tests both passes, the visibility switch, the wrap at X 1810 and all
22,528 indices in the 256 × 88 strip. This is a texture check against
the decoded data. Display latency, the palette over time and final
compositing still require a normal-speed capture.

## Two collision records in the ascent

The [two surface actors](../../XSharp.Bosses.X3/DopplerSigmaSurface.cs)
use separate enemy reservations. The first is requested once by the event,
the second once by the first. A later slot gets its setup immediately.
A freed earlier slot must wait until the next sweep. Neither retries a
failed allocation. The optional background resource is required before
adding the collision records, and the face only holds X when a live
damage record can end the wait.

- The first tests the current location against the previous submission
  bit. With X standing, the inclusive range is ±134 horizontally and
  −29 through 31 vertically. Dash changes the upper numeric limit to 19.
- The second uses the previous location. It resolves a bounded push on
  either side, above or below, and transfers both integer deltas only to
  a rider on top. It suppresses crush and never requests contact damage.
- The face uses the same wait request as the ice attack. Only a successful
  damage request ends the wait with recoil. Removal and debug protection
  release the controller without forcing a hit.

The [controlled CPU sweep](../../tools/parity/test_x3_sigma_rise.py)
runs `$00:D957` with the two actors, primary camera and event active.
It omits the player dispatcher and unrelated jobs. X starts at
(1856, 2735) and moves clear after the first hit. The
[managed room check](../../XSharp.Tests/DopplerSigmaStageTests.cs)
starts at the hatch, defeats both forms and enables protection after
the first recoil to isolate the remaining ascent. It checks both object
allocation modes. The table counts dispatches from event setup at zero.

| Dispatch | Camera Y | Effective top | Damage Y | Support Y | Condition |
| ---: | ---: | ---: | ---: | ---: | --- |
| 1 | 2560 | 2560 | 3004 | 2800 | Both initial positions |
| 241 | 2560 | 2560 | 2764 | 2800 | First hit, one HP |
| 249 | 2560 | 2559 | 2756 | 2800 | Last damage decrement and first limit change |
| 1272 | 1537 | 1536 | 1733 | 1777 | Bounds reach the top |
| 1273 | 1536 | 1536 | 1732 | 1776 | Camera catches up |

The checks cover all 1,274 updates of the selected fields. Those two
tests use different player inputs after the first contact.

## Corridor after the ascent

The second [room test](../../XSharp.Tests/DopplerSigmaStageTests.cs)
repeats the controlled hatch approach and the two defeats. The setup
still protects X and supplies damage to the bosses. At the start of
event `$20` it turns protection off. From there the test replays 76
fixed button runs including three dash kicks on the right wall. There
are no position corrections or button changes in response to game state.
All 1,426 updates check health, control locks, the position of X within
the viewport, and the collision rectangle against solid foreground cells.
X can ride the moving surface with his collision rectangle extending
three pixels below the view. The position check uses his origin.

| Update | Observation in both allocation modes |
| ---: | --- |
| 789–806 | First control lock |
| 807–808 | Health reaches 15 while falling, then recoil begins |
| 974–991 | Second control lock |
| 992–993 | Health reaches 14 while falling, then recoil begins |
| 1424 | X walks at (2303, 1695), event still running |
| 1425 | X reaches (2304, 1695), primary camera at (2176, 1536), BG2 at (2175, 247). The event and both bands enter action 4 |
| 1426 | The normal background source returns, both bands are gone and X walks to (2306, 1695) |

The [original CPU check](../../tools/parity/test_x3_sigma_rise.py)
tests the exit separately. The event selects secondary mode 12 at setup.
With the player and previous scroll supplied, two calls to `$00:D957`
preserve the primary and secondary camera passes. `$00:E0C6` copies
the prior secondary scroll into `$B9/$BB` before `$39:C176` stores
the new horizontal position. X at 2297 or 2303 keeps the event active.
At 2304 or 2305 it selects action 4 and the following scan writes
`$59` to BG2SC and releases the record. This independently checks the
transition and the one-update scroll delay. The CPU test omits player
motion and unrelated jobs. Matching the whole input sequence on the
original, display capture and the ending remain open.
