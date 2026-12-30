# P04 • X3 landing after the last fall update

Across the six Catfish recordings, eleven observations change
$09DA from $0208 to $020A. All occur in Frost Shield and Tornado
Fang. This narrow count excludes fall exits directly into walking,
wall states and other actions. Each listed landing starts one logic
visit after terrain first sets the floor bit.

## Floor correction and pose

The [recording control](../../../tools/parity/test_x3_catfish_landing_recording.py)
starts at the scheduler wait before the last falling update and
follows six consecutive observations per case. In the table, speed
is positive down in 1/256 pixel per visit. The correction is the
integer distance removed on the **previous** visit. The resulting
height is 1167 plus the fraction shown, in units of 1/256 pixel.
The final two columns give the image and +$50 at the **first**
landing update.

| Recording | Landing | Downward speed | Correction | Fraction | Image | Firing timer |
|---|---:|---:|---:|---:|---:|---:|
| Frost Shield | 3023 | 1344 | 3 | 242 | 37 | 21 |
| Frost Shield | 3144 | 1344 | 4 | 174 | 37 | 23 |
| Frost Shield | 3531 | 768 | 1 | 156 | 37 | 17 |
| Frost Shield | 3593 | 1408 | 4 | 122 | 28 | $FF |
| Frost Shield | 4130 | 832 | 3 | 161 | 37 | 20 |
| Frost Shield | 4156 | 896 | 4 | 2 | 28 | $FF |
| Frost Shield | 5399 | 1344 | 4 | 126 | 37 | 7 |
| Tornado Fang | 276 | 1216 | 1 | 131 | 37 | 15 |
| Tornado Fang | 1326 | 576 | 1 | 139 | 28 | $FF |
| Tornado Fang | 1553 | 1344 | 4 | 64 | 28 | $FF |
| Tornado Fang | 1905 | 1344 | 5 | 155 | 28 | $FF |

The fall path $04:8599 applies gravity 64. $04:B597 then calls
$04:C0F7 to correct the integer word. The previous +$5E remains
zero. The controller retains the same Y fraction and vertical
velocity. At the next player entry, $04:800E–12 publishes the
union of +$2B and +$2C to +$5E. Bit two takes $04:851D to
$04:A767. The player enters $04:85B8 on that same visit and sets
+$4E to four at $04:85D1. $04:85F0 decrements the timer before
the first input test.

Two entries bind two distinct selectors before the end of the first
landing visit. The final image index alone conceals the order.

* Frost Shield 3593 starts with firing timer zero. The first
  selector is $0A. $04:A5E0 underflows the timer and $04:A5E6
  restores bias $50, selecting $5A. The final image is 28.
* Tornado Fang 276 starts with timer $FF. Fresh Shot reaches
  $04:8514 while falling. It creates ID $0E at $10D8 and binds
  selector $07. $04:851D then requests landing. $04:85DE binds
  selector $0A. The final image is 37, with two ticks remaining.

At Frost Shield 4131 horizontal input leaves landing on the second
opportunity. Frost Shield 3025 and 3533 use the third opportunity.
In all three cases $04:860B dispatches walking immediately. The
other eight reach $04:85F6 three visits after entry and request
idle without changing vertical velocity. Setup on the following
visit zeroes it.

## Boundary controls

The [ROM tests](../../../tools/parity/test_x3_catfish_landing_order.py)
run the player and final terrain pass on the stage 05 foreground
with a fixed viewport. They keep feedback external.
Starting Y at 1164 plus 191/256 and moving by 832/256 reaches
1167 plus 255/256. One more initial fractional unit reaches the
first solid row and sets +$2B bit two. The next player dispatch
is the first to see that difference.
Starting without the +$2F override changes the first case.
$04:C188 sees zero and keeps four extra pixels of reach. A value
of eight instead takes $04:C18C and suppresses that extension.
All eleven approaches have eight before contact. $04:C61E writes
the corrected integer Y, $04:C622 clears the override and $04:C542
sets the floor bit.

A fresh Jump and Left together take $04:85FF before $04:8608
on the first three visits. On the fourth, $04:85F6 bypasses both.
For the second [dash exit](../native-x3-catfish-managed-air/README.md)
the idle request at 5402 retains image 38 and three ticks. Setup
at 5403 installs image 49 with five ticks. The firing timer stays
five on both visits and first reaches $FF at 5409.

## XSharp comparison

The [managed test](../../../tools/parity/test_x3_catfish_managed_landings.py)
uses the player controller from `999a448e` and its no-display test
fixture. At each start, $04:BE53 supplies the stage 05 collision class
for a 15 by 11 patch of cells. The fixture preserves the two position
fractions, the offset inside a cell, the velocities, the previous
buttons and the command dash. Where applicable it also sets up the
incoming firing timer and the phase and timer of the attached shield.
Only measured inputs drive later player updates. Each visit compares
both signed controller velocities and both displacements including
all low bits of the fixed-point coordinates.

Starting on the last fall update gives 80 visits across eleven
landings, including Tornado Fang 275–294. All four motion fields
and the landing state match throughout. This direct entry binds a
fresh fall row. Compare presentation from the first landing update,
when the row is known. All 69 of those image and tick pairs match.
The firing timer differs across the six visits for each of Frost
Shield 3023, 3144 and 3531. The fixture has a live pose source in
all three windows.

### A second difference appears after the fall

Start at each charged dash instead. Floor correction and subsequent
motion match through 4211 and the end of the second recording window
at 5515. These are 269 visits. Removing the cells changes only the
vertical displacement on the first differing update, by three
pixels on 4129 and four on 5398.

| Frost Shield | Incoming +$50 | First detached visit | Timer after it, CPU / managed | First expired visit, CPU / managed |
|---|---:|---:|---:|---:|
| 4099–4211 | 31 | 4117 | 33 / 16 | 4151 / 4134 |
| 5360–5515 | 19 | 5385 | 21 / 16 | 5409 / 5404 |

The earlier [dash comparison](../native-x3-catfish-managed-air/README.md)
shows why the values differ. The native attachment compensates
for the player decrement. Two requests skip that decrement but
still receive the increment. The managed active source instead
resets the elapsed firing counter to zero.

* On 4117–4129 and 5385–5398 the generic falling row uses image
  36. The CPU holds image 27, including the floor correction visit.
  The row ticks agree.
* On 4134–4150 the managed pose returns early to neutral walking,
  jumping and falling. All 17 image indexes differ, with the same
  remaining ticks.
* On 5404–5408 the managed pose already shows idle. The CPU still
  uses 49, then 50. Both show zero on 5409, with 80 ticks left on
  CPU and 75 in the fixture. The first blink begins on 5489 on
  CPU and 5484 in the fixture. The next image differences are
  5484–5492 and 5496–5504. The idle or firing row ticks differ on
  every visit from 5404 to 5515.

A separate control adds the two observed requests to the incoming
timer only when the shield changes to routine ten. No later target
values enter the calculation. The 17 walking and airborne images,
the second standing expiry and the later blink then agree. The
falling image 36 still differs from 27 in both windows. The
override is private to the test. It does not change XSharp.

The comparisons concern player movement and logical presentation
cells. The test reads the neutral standing cell through
`IdleRequestCell(false)`, after checking for an outgoing landing
pose. It does not render, dispatch the room, resolve enemy contact
or advance the weapon after its release.

## Reproduction

The first module needs `XSHARP_TEST_ROM_X3`. For the second, add
`XSHARP_TEST_X3_CAPTURES` as in the [six scene instructions](../native-x3-catfish-complete/README.md).
For the third, add `XSHARP_TEST_X3_WALL_MANAGED` pointing at a
trusted .NET 9 test build of `999a448e`.

```sh
PYTHONPATH=tools/parity python3 -B -m unittest test_x3_catfish_landing_order
PYTHONPATH=tools/parity python3 -B -m unittest test_x3_catfish_landing_recording
PYTHONPATH=tools/parity python3 -B -m unittest test_x3_catfish_managed_landings
```
