# X1 small explosion import

An active X1 small explosion (`$02/$05`) records OBJ submission in bit 7 of
`+$0E`. In the Vile movie's initial sample, `$1948` and `$1968` both hold
`$81` there, identical to sample 489 of the preceding movie. Their animation
ages are 19 and 14. The continuous replay had both sprites visible. Starting
directly at Vile used the checkpoint camera to cull them before the saved
camera was installed.

`X1SmallExplosionEffect.Import` carries the saved bit through post-spawn only.
The next update checks the live scroll again (`$81:EEB2`). A regular spawn
still tests the current viewport (`$81:EE97`, `$82:80B4`). Import neither
advances the animation nor restarts the sound.

`X1ImportedExplosionUsesSavedSubmissionBeforeFirstCameraUpdate` exercises
both Vile records and the opposite case at sample 656 of the second Bee
Blader movie. That `$1928` record is allocated but hidden until retirement.
The tests place the checkpoint camera where it would produce the wrong
answer, then change the view to verify that the saved flag expires.

After the imported camera and its shake are resolved, gameplay HUDs are
anchored to the new logical view without an update tick. This includes
hidden meters. The health and weapon energy origins on the horizontal
axis are 7228 and 7244 at the Cars before Vile start, then 7219 and 7235
at the Vile start. The independent menu layout keeps its own coordinates.
