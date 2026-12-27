# X2 Slidame after wall closure

B37 and B38 concern two mechanisms that share the same encounter. The
changed foreground marks persistent terrain. A separate row of actors
draws the leading edge, resolves penetration and reports contacts. The
head leaving the camera does not retire those fields.

## Reproduction

Use the Intro and Counter Hunter Stage I packages with their actual
foreground and event records. The C# fixture starts the encounter at the
event marker with X 73 pixels to its left and the camera 128 pixels left
and above it. NoClip is used during setup only. Falling probes enable
ordinary world and sprite collision. One neutral input is followed by a
fresh Jump in the X2 player controller.

| Stage | Event index | Layout | Rise visits | Fields | First wall kick after parking, before / after |
| --- | ---: | ---: | ---: | ---: | --- |
| 00 | 56 | 0 | 105 | 6 | no / yes |
| 09 | 55 | 1 | 154 | 8 | no / yes |
| 09 | 40 | 2 | 175 | 10 | no / yes |
| 09 | 21 | 3 | 175 | 10 | no / yes |
| 09 | 82 | 4 | 212 | 11 | yes / yes |

All five originally kept two invisible SOLID devices. The last, narrower
channel also allowed the regular terrain probe. The other four failed the
first kick in the lower opening. These cases check admission at the
stopped fields. Some also set the ceiling bit. They do not guarantee a
clear path through an occupied cell.

The upper openings provide a separate ascent test. Move the camera to
the row, allow one draw request, then start a fall 16 pixels in from each
field center. The left and right contacts are $C2 and $81 respectively.
At integer Y 423 in Intro and 1471 in layout 3, position rises by five
pixels after six further held updates and by nineteen after nine. The
center control falls nine pixels in the first six updates. Neither the
controller nor the player uses the event coordinates to decide contact.

A separate synthetic placement directly at the Intro event (6528,688)
still exposes a difference in the order of the player ceiling check.
This probes an occupied cell, 24 pixels above the first kick probe.
The neutral visit and the first three visits of an ordinary Jump end
at integer Y 680, 672, 659 and 646 on both sides. On the fourth,
$00:D9CC integrates Y 641. The fields move X to (6532,638) before
$08:D0E6 corrects the ceiling to (6532,642). In the engine the player
already has Y 642 when the fields run and ends at (6524,638). The
CPU test keeps the expected endpoint. The engine still needs a review
of player and terrain ordering before asserting that path.

## Contact and arm lifecycle

* [$01:D780 and $01:D7EC](native-code/x2/x2-pool-f59a-03.md) both resolve
  penetration and call [$08:D651](native-code/x2/x2-service-08d651.md).
  The second test sees the corrected player and the field before motion.
  It also runs on the stationary branch. The last successful publication
  supplies the side on the following player visit. The body retains its
  separate paired crush gate. Movement, column writes and repeated
  closure cues do not restart after departure.
* A depth-one overlap at 17 pixels still publishes the side with zero
  displacement. At 18 pixels only ordinary terrain can admit the jump.
  See the original [moving-field comparison](native-slidame-kick/README.md)
  for the controls that distinguish those paths.
* [$01:AE7B](native-code/x2/x2-actor-slidame.md) reserves small objects
  $03 and $05 together. Their clocks follow scripts 0 and 3, while the
  body switches from 1 to 2 on admission. The arm mount skips its
  animation tick when it constructs the pair and stops drawing at the
  anchor. Its slot remains occupied. The arms, trails and mount do not
  supply additional rectangular terrain.
* [$01:B252 and $01:AFAC](native-code/x2/x2-actor-slidame.md) share
  a low stop bit. One-sided trail failures are cleared on the next body
  visit. With 0, 1, 16, 17, 18 and 38 free trail slots the release counts
  are 0, 6, 0, 6, 6 and 6. These include the two formerly divergent
  [pressure cases](native-slidame-pressure/README.md).
* The first terrain write still claims each cell. A second half-step
  request for the same stamp skips only cells whose live map is already
  identical. A tessellated nine-row column issued 18 layer refreshes
  before this change and nine afterwards. This counts calls in a memory
  fixture. Hardware rendering time requires a separate measurement.

## Presentation and evidence

The existing group $02 PNG has the correct indices and pivots for all
32 poses. The stage set at $2A:B4C4 and $2A:BC94 selects palette $04.
The build supplies that row and two additional banks through the usual
stage-effect resource target. The load sets at $2A:B4CA and $2A:BC9A
select groups $04 and $95 with palettes $08 and $158. The transfers
at $2A:FC5B and $2A:FFD1 place 14 or 6 tiles in each of two OBJ rows
with a stride of 16. Each leading-edge script repeats a single pose.
The shape and orientation follow $06:E31F and the release records at
$06:BF3D. The tests fingerprint pivots, extents and every composed pixel
of the 3 and 16 poses independently of body animation.

Run with audio disabled.

```sh
export XSHARP_MUTE_AUDIO=1
dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~Slidame'
python3 -B -m unittest discover -s tools/parity -p 'test_x2_slidame_*.py'
```

The CPU controls and the original table check use the local X2 USA
image through XSHARP_TEST_ROM_X2. The CPU setup selects the reviewed
marker, actual foreground and actor scans. Jump probes fork that state
and run the input and actor update. They do not replay a movie. Keep
the original [exit analysis](native-slidame-exit/README.md) and
[defeat analysis](native-slidame-defeat/README.md) separate from these
tests. They describe their own observation windows.

Windows still needs a live approach through both shafts, a save and
restore during motion and teardown, inspection of the arm layering and
the moving seams, and a frame-time comparison with scene meshes active.
The closed-field tests do not establish full parity of all actor slots,
random drops, camera movement or player states over a complete stage.
