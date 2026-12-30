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
uses the movement and scale rules. The control accepts a player box and
reports the wait request separately. Wiring the request into the stage
depends on displaying the face and resolving the subsequent release.
The wireframe display, hazards and ending remain open. This stage is
outside the six X3 movie comparisons.

With the authorized X3 USA image available at build time, run

```sh
python -B tools/parity/test_x3_sigma_pursuit.py
XSHARP_MUTE_AUDIO=1 dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~DopplerSigma|FullyQualifiedName~DopplerHatch|FullyQualifiedName~DopplerFlash'
```

The packaged-room test requires the hatch and both boss banks.
The tests use a device-free sound sink. A desktop graphics review needs
BSNESv115+ in BizHawk at normal speed, no skipped frames, 256 × 224 and
8:7 display. Keep the local recordings and captures outside the repository.
