# X2 Slidame early exit

The local X2 revision in `slidame-encounter-source.json` routes the wait
routine at `$01:AF3E`, unfinished approach at `$01:AF68` and arrival at
`$01:AF83` through the same exit gate at `$01:B01B`. Arrival snaps the body
to the anchor before that gate. The side allocator in object 05 checks for
phase 06 at `$01:E88C`, so an immediate transition to phase 0C prevents
both devices from spawning. The first map command runs on the next update.

The controller previously checked this gate only after entering the encounter
or on later paths. It now checks during waiting and after movement, using
the existing native placement, map atlas and revision restrictions.

The stage 09 regression uses placement 3 and synthetic map templates. It checks
the vertical limits, first rising step, arrival snap, retained velocity, lack
of side devices and movement on the first reset group. It does not establish
live stage timing, singleton behavior, attachment rendering or pool order.
