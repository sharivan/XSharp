# Object order within an OBJ plane

## Original submission

On the three USA releases, the attribute at +$11 and list selector at
+$12 answer different questions. Compare the priority bits first. For
two objects in the same plane, the first object sent to the packer has
precedence. The engine paints the front object last. Ranking the actor
addresses alone loses both the selected list and the sweep order.

| Game | Submit | Read lists | Packer | X | Counters | Addresses |
| --- | --- | --- | --- | --- | --- | --- |
| X1 | $82:80DF | $80:D598 | $80:D6BD | $0BA8 | $E7..EC | $0920..0A9F |
| X2 | $00:D884 | $00:D291 | $00:D42A | $09D8 | $E8..ED | $0700..087F |
| X3 | $02:D661 | $03:8DD7 | $03:8F70 | $09D8 | $E8..ED | $0700..087F |

[CPU checks](../../../tools/parity/test_original_object_order.py) enter
the submitter in a controlled order and record calls to the packer,
including the separate player call. Front to back, +$12 is $0A (also
negative values), $00, $02, X, $04, $06, $08. A list holds 32 little
endian pointers. Only its counted prefix is current. In X3 the $0C
entry at $02:D678 targets an immediate return at $02:D68E. An active
controller may still have bit 7 of +$0E set with that selector.

Both clip and movie diagnostics keep a separate pair count. Each
unique visible pair on a shared native plane contributes at most once
per state. Different queues give a relative rank directly. For ties,
require two unique pointers in a valid active prefix. Counts may
already be zero while the old addresses survive. Missing evidence,
different managed planes and tied managed positions are unavailable.
In a first difference, 1 means the reported address is in front of
the peer. The lists describe submission, including objects that never
overlap. They cannot prove individual tile coverage, clipping or the
final PPU result. Older records without draw metadata supply no pairs.

## X1 list selection and ties

The ordinary loop at $80:D23D..D29D visits shot records at $1228, the
$0C98 group, child objects at $1428, stage records at $1628, enemies
at $0E68 and finally effects at $1928. Each sweep is ascending. In
particular, an enemy and a shot on the same list can have opposite
address and submission orders. The dash spark and Snowball retain
+$12 when the allocator recycles a record. Tombot changes lists at
takeoff. At $81:B20E..B221 the rising trunk keeps its list through the
update on which it arrives. The next idle dispatch selects the other
list. Unreviewed objects retain the existing engine ordering.

The [Batton Bone trace](../native-code/x1/x1-actor-batton-bone.md)
explains the second type of small $10 effect in the opening. At
$87:A3C8, only whole coordinates are copied. The slot keeps both
fractions. At $82:ED9E the row $86:DD51 selects resource $4A, sheet
$4B, program three and list six. Bits 4..6 of +$11 survive the low
nibble merge. The initial visit has image 9 without submission.
Visits 1..18 display images 9..12, and visit 19 retires on the
existing script end bit. The animation continues independently of
the parent. The five controller replays check the script state at
every matched address, including the invisible initial visit.

## X3 stage 07

The first controlled BSNES Mercury 094 probes wrote the stage after
the initial graphics bank had loaded. They left intro tiles in VRAM
and displaced the Hell Crusher camera by 47 pixels. Exclude those
images from background and visual timing evidence. The checks below
use the USA image, normal door entry and two independent 256 × 224
BizHawk 2.11 BSNESv115+ reruns for each interval. Indices are zero based.
The [continuous route](tunnel-rhino/README.md) checks two more things
separately, the graphics bank and the entire screen on seven inputs.
It keeps moving past the shaft, so the exact OAM slots differ there.

* Drill Waying, camera (2819,1536). On the route that pauses near
  the shaft, at frame 23100 the fixed base is 26–27, moving hub
  28–29, tip 30–32 and shaft 33–38. All use OBJ2, palette 6.
  The selectors are 4, 6, 8 and 8. The projectile sweep submits
  the tip before the shaft. At rows 64–159 the first differing
  opaque overlap matches the output in 107 of 107 cases and in
  139 of 139 at frame 23280. This check excludes the lower base.
  The CPU fixture also reuses an earlier slot, delaying the first
  submission by one visit.
* Hell Crusher, camera (4096,1280), frame 26234. Arm OAM 18–29
  uses OBJ3, palette 4. Torso OAM 38–60 uses OBJ2, palette 4.
  The visible arm accounts for 1387 pixels including 385 differing
  overlap pixels, all consistent with the arm in front at the
  core's color precision. The treads use the room map and +$12 =
  $0C. The [moving high BG2 page](tunnel-rhino/README.md#hell-crusher-treads)
  covers the body on OBJ2 while the arm on OBJ3 stays in front of it.
  See [the actor sweep](../../../tools/parity/test_x3_hell_crusher.py)
  and [destruction checks](room-defeat.md).
* In the horizontal attack the head uses OBJ3 queue 0, the arm and
  chain OBJ3 queue 2. In the overhead attack the head uses OBJ2 queue
  6, the body and chain OBJ2 queue 8. The enemy sweep precedes small
  effects. The CPU test checks the first active link in both attacks
  and [the engine tests](../../../XSharp.Tests/X3ObjectDrawOrderTests.cs)
  inspect actual renderer membership and ordering. An explicit scene
  layer override still takes precedence.

See the [five X1 controller replays](x1-port-replay.md) for movie
diagnostics and their limits.
