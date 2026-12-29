# X3 Intro · Mac and Zero

The original stage has two distinct events. Enemy `$62/00` starts the
capture. Type 0 `$16/00` supplies the rescue-room marker. That marker
belongs to the stage-controller pool and links the second Mac after
the door. A level package that explicitly chooses a door style keeps
it. For older stage 00 exports, the matching `$07/00` and `$07/01` native
rows select the single room panel. Both doors observe the room lock.

## Capture

The opening projectile invokes the overlap test at `$08:D4A2`. It uses
the integer centers before the shot advances. Other shots pass through
`$04:CB31`. X, the projectile, the enemy and the fixed actor retain
separate animation and loading state. The fixed actor is updated first.
The capture test follows the original routine from its initial state
and checks the full state sequence by digest. With the fixture's
message input and loader service it observes the following transitions.

| Visit | Transition |
| --- | --- |
| 213 / 279 | First message opens and closes |
| 398 / 418 | Projectile launch and contact |
| 630 / 905 | Second message opens and closes |
| 1326 / 1507 | Departure and ceiling arrival |
| 1666–1670 | Player handoff and object and background requests |

Only the active scene owner may exchange pilots or cancel the handoff.
Playable Zero uses the ordinary player entity, native charge and blade
controls, a distinct collision box, and the stage's local sheet and
palette. Switching keeps X's prior capacity, health and weapon state.
Leaving the scene restores X. The tests include an ordinary X control
and a refused handoff from an unrelated actor.

## Linked room

The player crosses the room panel before the controller starts its
delay. The linked `$62/01` routine at `$08:B97F..BC24` waits for the
first landing and rotates the four attack commands. The shot direction
uses the body coordinates. A hit during the retained activation window
is processed in the order of the native contact and object passes.
The room test admits the hanger, completes the linked fight and checks
both sides of the release condition.

The fixed actor at `$0CC8` runs `$03:AA02` before the regular actors.
A tile request on this visit delays the window reader at `$02:F9F5`
and `$02:FA0D`. The rescue digest covers 410 visits with both leads,
the return to X and the health transfer. The room and capture seeds
are separate. They do not establish an uninterrupted, pixel-verified
playthrough of the Intro.

## Reproduction

Use the private X3 USA image with `XSHARP_TEST_ROM_X3` set for local
asset extraction. The optional enemy module owns Mac, the captive,
Zero and the blade banks. Run the controls with a device-free sound
sink from startup.

```sh
XSHARP_MUTE_AUDIO=1 dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~X3Mac|FullyQualifiedName~X3IntroDoor|FullyQualifiedName~X3Zero'
python -B -m unittest discover -s tools/parity -p 'test_x3_mac_*.py'
```

The CPU controls use the supplied program locally. Compare display
output in BizHawk with BSNESv115+ at normal speed, no skipped frames,
256 × 224 and 8:7 display. The tests do not verify the composition
of every plane or the drawing order of every hidden actor.
