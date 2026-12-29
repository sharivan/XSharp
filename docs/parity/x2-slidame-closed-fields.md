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

## Jump, kick and final terrain pass

A controlled drop at the Intro event (6528,688), 24 pixels above the
first kick probe, exposed the order of the ceiling check. The neutral
visit and the first three visits of an ordinary Jump end at integer Y
680, 672, 659 and 646. On the fourth, $00:D9CC integrates Y 641.
The fields at $01:D822 move X to (6532,638) before $08:D0E6 corrects
the ceiling to (6532,642). Previously the engine entered the fields
at Y 642 and ended at (6524,638). It now preserves the final fractional
byte 199 and upward speed 1171/256. The following controller requests
fall without motion. Fields and terrain still run on that visit and on
the subsequent landing. Three landing visits precede idle.

In the other stage, dropping on markers 55, 40 and 21 admits the kick
but sets the ceiling bit too. The preparation visits stand still.
The sixth sets upward speed 1363/256. The seventh requests fall at the
same position and speed. Entry to fall restores downward speed 64/256.
Before this change the first travel step displaced X and lost that
retained speed. Three probes 147 pixels above marker 82, at horizontal
offsets −9, −8 and −7, converge at (1910,669) after $08:CF94 corrects
the left edge by one pixel. A drop at the marker itself is clear and
keeps falling for all thirteen visits.

The player samples previous contacts in its existing entity pass.
Under X2 controller timing the stopped fields advance once after
integration and before the final head probe. A push moving to a new
integer column rechecks the [wall material](native-code/x2/x2-service-08ceb5.md).
A field lifting X can require a new ceiling check even if motion was
suppressed. The head still owns the field visit when no eligible player
moved. The terrain rule has no stage, event or recorded input tests.

`X2SlidameTerrainOrderTests` and `test_x2_slidame_ceiling.py` also
exercise three drops 24 pixels above the Intro, lower and upper markers.
The fields can still push sideways or vertically during the fall request.
These are isolated inputs after parking.

## Legal starts and the landing edge

`X2SlidameReachabilityTests` and `test_x2_slidame_reachability.py`
separate a position in the open channel from coordinates deep in a
rewritten cell. The CPU control checks every 16-pixel cell intersected
by the standing probes from X−6 through X+6 and Y−18 through Y+16.

* At offset (−8,−147) from events 56 and 40 the markers begin over
  empty terrain. The final foreground covers the whole player in $3B
  after visits 307 and 345 respectively, counting the admission visit
  as zero. At that height the Intro has no clear start within the
  inner 129 columns. Event 40 has four, X = 918 through 921. All four
  advance to (918,2777) and then (918,2773) with fresh Jump. Holding
  it continues up through integer Y 2767 and 2762. The two injected
  positions deep in $3B still give different Y corrections. There
  is no evidence for changing overlap handling from these injections.
* At (0,+24) from event 55, the feet are already nine pixels into the
  floor. Start the fall at offsets 0, 7, 11, 13, 14 and 15 instead.
  All are clear. [Loss of support](native-code/x2/x2-player-states.md)
  sets +$2F to 8. That disables the six-pixel lookahead in the
  [floor pass](native-code/x2/x2-terrain-slopes.md) until the contact
  at $08:D261. The six falls take 11, 8, 6, 5, 4 and 3 visits to
  reach integer Y 3759. A control that leaves +$2F at zero reaches
  the floor immediately from offset 10 but still misses from 9.

With $04 in the terrain contact and $8B from the fields,
[$08:98DC](native-code/x2/x2-shared-0898cd.md) enters Land. The
[fresh edge](native-code/x2/x2-service-08b9c8.md) at $08:99B3
requests Jump directly. Holding Jump or remaining neutral without
that edge stays in Land. Each of the six starts previously missed
the edge. The player now accepts it while landing on the world
beneath a stopped field. The next rise reads the head contact and
requests fall, retaining upward speed 1363/256 through both requests.
The upward request does not renew the previous floor bit. Retaining it
across these two stationary visits made the next update stand still.
Releasing it when the field requests fall lets gravity apply 64/256
on entry while retaining the previous fraction.

Repeat with the button delayed after first floor contact. Delays of
one or two still reach the landing branch. Three reaches the transition
to idle and the held button on the following update cannot supply a
new edge. From delay four onward, idle calls $08:D5B5. It checks three
map samples above the head, independently of the field contact. Before
the correction, the engine lost the idle edge at delays 4, 5 and 7.
The active field can reject upward travel on the next update. The world
ceiling and ordinary sprite ceiling continue to block admission.

The continuous neutral control enables player collision from the
initial open floor through the incoming panels. It supplies the
camera and clock and runs the player and objects on each update.
X stays at his original integer Y on all three approaches. Health 16
lasts through the update before both contacts arrive. On the paired
contact the CPU sets the lethal marker and the engine reduces health
to zero. All three approaches end before the parked probes.

| Event | Starting offset | Final paired contact |
| --- | --- | ---: |
| Intro #56 | (0,+63) | 290 |
| Counter Hunter #55 | (−40,+15) | 339 |
| Counter Hunter #40 | (−40,+31) | 360 |

These tests confirm local movement rules and the neutral route. A
clear starting cell alone does not prove that X can enter that cell
in a full playthrough.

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

## Lethal hits with active attachments

The [earlier controlled hits](native-slidame-defeat/README.md) retain
the old engine readings. The two live attachments now own their
small-object records through the body hit. $01:AD64 reserves the
explosion and fragments before those records can be freed. $01:AD88
selects row two. $08:DFFA draws once even when the field pool is
full. The later small-object pass takes two draws per admitted fragment.
The side device has its own fragment and does not repeat the body roll.

`SlidameControlTests` and `test_x2_slidame_defeat.py` cover the last
miss at 189, small health at 190 and 231, and large health at 232.
With seed 188 and zero or one free small record the final seed is
702. With two free records one fragment fits and the seed is 6,880.
Six free records admit five fragments and leave 18,206, including
when all sixteen item records are busy. The rising and anchored
controls now finish the first batch at 25,877 and 65,062.

This changes the lethal path. The reported inability to jump after
closure still needs a reproducible input path. The ceiling sample
during ladder ascent is a separate check.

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

## The rewritten cell above the ladder

B37 and B38 include a return up the shaft after the arms have closed it.
The original X2 ladder controller samples the live foreground at the
previous integer player X and Y minus 22. At `$08:B337`, a tile code
of at least `$33` skips the upward speed store. This probe uses raw
map coordinates. Applying the world offset a second time changes the
sample at a row boundary.

The first 24 Up inputs reach the same positions. The 24th still reads
`$13` and moves up by 376/256. On the next visit the cell is `$3B`.
The engine used to apply another upward step. The first wrong visits
were 340 in opening event 56, 389 in fortress event 55 and 410 in
fortress event 40. Holding Up now keeps the ladder pose and zero vertical
speed. Jump can release X and the next fall step is 64/256.

`SlidameChecksTheRewrittenCellBeforeAscending` covers each approach with
both 26 and 64 Up inputs. All six comparisons first failed. Each digest
uses the uninterrupted positions, both stored velocities, action, health
and three map cells through the two Jump inputs. All 2,416 visits now
agree with the CPU projections. The 61 managed Slidame cases include
these six. This check leaves moving-wall crushes and ledge approaches
outside the sampled routes open.
