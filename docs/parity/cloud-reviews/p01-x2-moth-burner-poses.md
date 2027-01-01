# P01 · Charged Speed Burner images

The charged release allocates the aura on the outgoing movement row.
It leaves the firing countdown at `$FF`. Selecting the ordinary arm
pose at this point changed a rising image from `$19` to `$22` and
a wall-kick image from `$2B` to `$30`.

The two airborne launches in the full Burner recording both enter
`$5E` on the next player update. The script produces `$36`, `$37`,
`$37`, then loops on `$38`. The initial visit uses one tick of the
first two-tick entry. The last horizontal step on timer underflow
retains the outgoing image. When a Heart Tank intervenes, the second
`$37` remains selected through the hold.

The old contact test expected `$38` from the first movement. It now
checks the startup images, their durations, all 24 active visits,
underflow and recovery for both directions and the previous dash ages.
The ordinary contact, submersion and weapon-departure cases remain.

The complete unassisted trace raises image matches from 507 to 604
of 609 available. Equipped-image differences decrease from 204 to 10
and pending-bit differences from 268 to 14. Five player images during
a later special-weapon sequence and one charge particle position remain
different. All 797 display transitions still agree.
