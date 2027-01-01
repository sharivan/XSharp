# X3 Catfish · What the capsule HUD submits

The [original comparison](p04-catfish-climb.md#what-to-compare-in-xsharp)
proved when the two hardware channels read the list. The remaining
question was which geometry the HUD actually drew. The
[display test](../../../XSharp.Tests/X3CapsuleWindowDisplayTests.cs)
now checks the texture after updating the whole scene with the
ordinary packaged capsule.

## Before the change

The first test advanced the movie logic and drew the live HUD. In
307 active visits the texture had **136 different masks** beginning
at input 968 and **136 different text surfaces** beginning at 1,058.
The body and hologram controls already agreed. Delaying the text task
or the capsule listener would move those signals too.

At input 968 the HUD was drawing the new three-by-two rectangle.
The active lists still stopped at line 80 with no interior. At
1,058 the text task queued a two-byte tile at VRAM word $08A6. The
first NMI to send that word through $2116 and trigger the transfer
at $7E:22BC belongs to 1,059. At 1,066 the task advanced the vertical
scroll from zero to two. The two writes to $2112 still carried zero.
The interrupt read two at 1,067.

A bounded replay of $02:F9E3 through closure checked all 307 pairs
of vertical scroll writes against the preceding $BF word. It checked
the destinations, sources and lengths of 181 tile transfers and
32 row clears from the previous inline queue. Scroll changed 128
times. The [scheduler](p04-x3-message-clock.md) and
[window producer](p04-x3-capsule-window-task.md) check the other
side of these boundaries.

## Publication

The [HUD](../../../XSharp/Engine/Entities/HUD/X3CapsuleDialogueHUD.cs)
retains the ordinary capsule's outgoing mask and drawing commands
until the next logic visit. A redraw consumes neither. The signal
fields and both controller states still advance on the producing
visit. Other users of the dialogue HUD keep their existing timing.
The named save format carries the queued mask and commands. The
positional format retains its existing layout.

The reference decodes each active WH0 and WH1 stream with its
previous pointer. It applies the preceding tile and row packets and
the scroll word to a separate glyph surface. The glyph decoder,
prepared font and palette are shared. This control covers the HUD texture.
Final world composition, palette provenance and desktop output remain
outside its scope.

The rendering pass submits 305 textures across 307 active displays.
The first and last displays have no interior. The test checks
17,604,608 pixel positions. An independent host save between printing
and display verifies a second render leaves the queue intact and that
restoring the named snapshot reproduces the next texture. This
requires the [propeller save fix](p04-x3-propeller-snapshot.md) for
the separate stage used in the save control.
