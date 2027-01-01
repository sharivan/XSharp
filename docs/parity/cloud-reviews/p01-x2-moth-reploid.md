# P01 · Hanging bodies and linked supports in Moth

The stage clock previously stopped after allocating the first Reploid.
It now visits the fifteen enemy headers in order. The owner and its
support advance in separate scans on either side of camera tracking.
A support claim respects the running dust and palette. Slot reuse keeps
the old fractional coordinates. The release visit keeps the support
until the next enemy scan. Gravity, floor contact and the first wait on
the ground use the normal Reploid routines and the live foreground.

The timing reader covers six sheet `$0D` scripts. The Cx4 count also
needs vertical offsets at the bottom of the viewport. A count that
assumed full visibility had already lost coverage at display 352 when
the falling Reploid reached Y 935 and the camera top was 729.

## Controls

For each script the source reader and metadata reader agree on the
initial state and on 200 advances, including the clocks. The optional
scene comparison visits all fifteen headers after each display. It
checks pose, position, action, subdivision, placement and support link.
In Neons the first support claims `$1838` one display after the dust
leaves it. Its old Y fraction is `$40`. The body schedules retirement
on 393 and releases the header on 394.

The packaged run agrees at all 621 CPU arrivals from 189 through 395
in Neons and all 456 from 189 through 340 in Burner. The next paths
are the Disk Boy placement and the special weapon release respectively. This
range precedes the two discarded posts in Neons.
