# Volt Catfish stage checks

X3 USA. These checks cover specific interactions in the supplied level.

## Ceiling sensor

[Trapper](../native-code/x3/x3-actor-trapper.md) spawns the light at
$05:BE3E. $01:FB67 dispatches the three small-slot roles. In the normal
attack the terminal image has dark pixels over a 31 by 16 area. Drawing
that image above the terrain looks like a hole. No terrain replacement
is requested by the attack.

The beam uses +$11 = $2F (OBJ 2). $01:FBF4 clears the two priority
bits for role 4, leaving $0F (OBJ 0). The engine applies this to the
flash throughout its lifetime, including both mirrored orientations.

The small effect pass visits $1818..$1D17 in increasing address order.
The sensor body submits to queue 6. The scanner and the separate
segments use 4. While parent action $12 closes the scanner,
[$01:FCCE](../native-code/x3/x3-shared-01fcb5.md) selects $0C.
That record is still active but no longer submitted. A script restart
at $01:FD2C returns to 4. The endpoint uses queue 2. All four use
palette 7. Reusing a lower small slot puts the newer segment ahead of
the older one in the same queue.

### Controller-only replay

The earlier prepared Mercury scene retained the opening stage graphics.
The following check replaces it with an ordinary entry from power-on.
In BizHawk 2.11, X3 USA, BSNESv115+, start from the
[Tunnel Rhino route](tunnel-rhino/README.md) at the stage selector
through 16650. Use Down at 16680 and B at 16840. From 17850 hold Right
and press Y, A and B when the input index modulo 12, 34 and 49 is
less than 5, 27 and 37 respectively. Release unlisted buttons.
The 100% clocked and paused single-frame runs match at every input
including all five domains and complete 256 × 224 RGBA frames.
Both used muted output, no skipping and no gameplay memory writes.

| Frames | Controller | Domain digests | RGBA |
| --- | --- | --- | --- |
| 18001–18450 | `920f886f5ca0834f3a4c818935f071acd568360c21280baa862f6b1ab19af08e` | `96f711799d021877420ce8b8483bd4ccf6abc452212f430ea3552b305d2792d0` | `2d6ea9fbadd55b29011ade2a1b5971ab3f5bb1befd25d0cd6fde850f62d7399d` |

| Display frames | Small slot | Center | Three floor cells, decimal | Opaque pixels behind BG1 |
| --- | --- | --- | --- | ---: |
| 18181–18228 | $1858 | (568,2744) | 72, 70, 71 | 22,656 |
| 18305–18352 | $1878 | (808,2744) | 69, 72, 69 | 23,760 |

None of the six map cells change over 450 frames. Each displayed flash
uses two adjacent 16 × 16 OAM entries for tile $1D0. The right one
comes first and is horizontally flipped. OAM chooses the terminal
object at 46,416 pixels. The low BG1 tile then wins at every one.
Recomposing all 96 images matches all 5,505,024 RGB555 values.
No flash pixel becomes a visible floor pixel.

`test_x3_trapper_layers.py` runs all three role initializers.
`test_x3_trapper_recording.py` checks the actor lists, six map cells,
both boundaries of each flash and all displayed colors. Set
`XSHARP_TEST_VOLT_TRAPPERS` to the private folder containing
`frame.png` and `frame-domain.bin` files (full WRAM, VRAM, CGRAM
and OAM). `X3TrapperReviewTests` checks the runtime plane, queue,
orientation, reuse, sensor contact and beam timing. These are local
checks of the controller and original display, not whole-scene parity.

## Ride Armor shaft

[Actor $3A](../native-code/x3/x3-actor-3a.md), event 143 at (3280,1488),
waits for the vehicle's top contact. It takes the second rectangle,
including when the armor is open. The routine checks active status and
health. It has no drop speed, pilot or weapon requirement. X on foot
and contact from underneath or the side do not start the countdown.

The first update after contact removes the two middle columns. Sixteen
updates later both outside columns disappear. The effect calls use
Y and Y+16, while the two terrain changes use Y-8 and Y+8. A full
effect pool cannot block the opening. The next dispatch frees the
actor while keeping the event consumed. A fresh level load restores
the original map. The shaft leads to the lower route to (2944,1912).

`test_x3_catfish_floor.py` runs the contact and wave handlers on the
original CPU data. `X3CatfishRideArmorFloorTests` checks all eight cells
of the packaged level on every dispatch, vehicle separation including
fractional coordinates, the normal effect positions and exhausted slots.

## Platform below the body capsule

[Actor $37](../native-code/x3/x3-actor-37.md), stage 05 event 10 at
(1080,896), retains the original camera slot when offscreen. Its two
scripts at $3F:A047 drive seven images from OBJ group $73. Object set
04 loads $70 and palette $011E. The $08:DBE6 transfer places nine tiles
at the start of a row and eight at the start of the next. The owning
X3 package and the tests use the same build-time reader.

Only charged Gravity Well binds reaction 5 on row $11. The first
dispatch changes the animation and sets the speed. Subsequent visits
resolve X before the ascent and use the integer height difference
from the initial spawn. The upward speed is 192/256 pixel. For this
placement the cap is first seen at Y 704.75. A release still runs that
update's body handler. A hold of 60 updates follows. The return moves
224/256 pixel per visit and transfers the whole-pixel difference to X
before terrain correction. The original routine clears the descending
substate on landing, retaining its speed word and reference height.

`test_x3_catfish_platform.py` and
`CatfishGravityWellPlatformMatchesTheEntireOriginalTripAndRearms` compare
the same 538 updates of Y, fraction, signed speed and image. Additional
tests cover early release, rider movement and support, optional slot
accounting, the idle loop, all seven frame digests and a second use.
The BizHawk importer still restricts partial snapshots to recognized
stationary records. A mid-flight import needs the matching field,
script pointer and owner state.
