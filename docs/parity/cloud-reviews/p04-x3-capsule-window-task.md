# X3 Catfish · The capsule owns the next display list

The [continuous camera test](../../../XSharp.Tests/X3CameraSequenceTests.cs)
now observes just the first ordinary $2A request and its message
selector. The saved load supplies the original 80-byte shadow.
The [producer](../../../XSharp/Engine/Demos/X3CapsuleWindowTask.cs)
then runs the existing window control. Its text gate comes from the
[message scheduler](p04-x3-message-clock.md) at the end of the
preceding player visit.

## Order of operations

1. $02:F9F5 and $02:FA0D check the entire resource byte. Even a
   value of one postpones the font request or the palette backup.
   $02:FB47 checks it again before clearing the mask.
2. $02:FBDD writes two direct lists starting at $0952. Only the
   newly generated prefix is replaced. The remaining bytes survive
   a change of size. A zero half-height terminates both lists early.
   On the first zero-width mask $02:FC11 clamps the signed left edge
   to zero.
3. The current display uses the preceding shadow. At half-height 17
   the final run fits in 127 lines and WH1 moves from $090B to
   $0909. The shadow changes at input 984 and the active channel at
   985. Closing reverses the change at 1,257 and 1,258.
4. The first comparison with both extents already full installs
   $00:E624. It runs later in the same visit. The window sees its
   completion one visit later. A final single-axis decrement
   disables both descriptors while the last display is still active.
   Cleanup restores the palette in the following visit.

## Checks and boundaries

Deleting the recorded descriptors and tables without a replacement
made the first active visit 5,214 master clocks early. The new test
also deletes the window slot, previous text descriptor and stack,
message fields, gate bits and initial font request before running
the managed projection. In 311 visits it generates 307 staged and
307 active tables. All 24,560 bytes in each set agree, including
bytes after the terminators. Using the newly staged list immediately
would change 136 observations.

The same private camera and dialogue files cover the full 1,355
player visits on the climb, the eight discarded posts, Heart Tank
and Neons. All command, DMA and acknowledgement counts from the
[message check](p04-x3-message-clock.md) remain unchanged. The
producer still receives the first window request and resource status
from the scene. Actor CPU work and unrelated camera inputs remain
external. These timing checks do not certify rendered frames.
