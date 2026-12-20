# Wheel Gator in X2 stage 08

The Sandbox consumes the paired events already in the stage package. No
replacement package or runtime ROM is required. The last door calls
`IBossRoomPreparation` when it starts the scroll. Event 45 prepares the
arena there. Event 3C is the sole boss and gets admission after the closing
marker. Stage 12 teleporter ownership remains open.

## Evidence

- [Body decisions, capture and escape](../X2-WheelGator.md)
- [Final door, task scheduling and audio requests](Timing.md)
- [Surface and wall edits](Arena.md)
- [Art and animation programs](Art.md)
- [Terrain, hitboxes and response rows](Contact.md)
- [Children and debris](Children.md)
- [Source ranges for HunterBaseStudio](../../../../MegaEDXCore/Research/mmx2-wheel-gator.json)

The post-action pass resolves player contact before weapon damage. The
temporary mouth and grab rectangles use the new position and facing. The
body uses a separate arena ring and queues a wave for its next update.
The player service saves pressed buttons at $08:9450 before forced inputs.
$03:BB93 reads the saved word at $0A78. Horizontal presses also flip the
captive. Holding a button does not add a fresh edge.

## Validation and limits

`tests/XSharp.LevelSmoke` accepts `--wheel-gator` with X2/08, checkpoint 3.
It drives the final door from the checkpoint and compares a restored wave
against an uninterrupted run. It uses controlled inputs, RNG seeds, immunity
and test attacks for separate combat branches.

While the door freezes ordinary actors, the landing controller asks the
prepared arena for its surface. Without the query, X fell to Y 1615.25 on
the first room test. With the query the landing uses Y 1472 before the wave
starts. This is a regression comparison inside XSharp.

The branch at $03:B88E checks $0A0D and $0A07. $01:84ED and $01:8F2A
increment the former on shot creation and $07:8873 decrements it on
retirement. $08:B9CC and $08:BA2E set the latter during jump and fall and
$08:BA37 clears it on landing. The adapter uses live switch-blocking shots
and ground contact. Exact equivalence for every weapon remains open.

The host uses resident art instead of waiting for a DMA task.
Wave presentation, palette changes, the exact allocation order,
audio mixing and full scene parity still need a live recording.
