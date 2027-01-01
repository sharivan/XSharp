# P01 · The first run through Moth

The previous clock reached the last teleport pose and detached on the
first ordinary player visit. The new continuation restores the running
charge from that pose. It keeps the effect actor, small-slot headers
and Y fractions through the dash and the first jump. Movement and
terrain use the normal dispatchers. Their input comes from the live
pad, and the horizontal camera crossing comes from tracking the player.

The sprite pass visits dust on `$E9`, followed by the charge and sparks
on `$EA`. For a fully visible sheet the Cx4 timer needs the component
count and flips. Its metadata covers 605 frames on the two X sheets,
three armor sheets and two small-effect sheets. The accepted origin
range for each sheet is the intersection of the component windows.
The existing descent clipping and narrower landing poses retain their
separate checks.

## Controls

The seven complete sheets match the source reader at both endpoints
and in both horizontal orientations. The first enemy placement links
`$0D18` to `$FA0C` at (373, 872). Neons reaches it at display 288 and
Burner at 287. The packaged host matches 300 and 297 CPU arrivals at
`$CF49`, `$D25A` and `$812B` from 189 through the respective searches.
The position comparison includes the ramp, dash and initial jump.
The pending Reploid has no body visit on its allocation display.
Later actor work and the two discarded posts in Neons remain open.
