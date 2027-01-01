# X3 shield comparisons during a late launch

The [horizontal dash](p02-x3-shield-air-dash.md) exposed three new
projectile claims during the shield scan. At $07:9971 a new rotor takes
the body position and facing. At $07:9BC9 the first arc faces away from
the second one. Both routines run after the projectile pass. The shield
still reads the previous occupant's descriptor at +$20 until the next
dispatch. For example at input 4102 slot $1318 still holds $D17D even
though the new rotor will use $D14D.

Keep the last dispatched shape for each projectile slot across ordinary
visits, including those outside the supported budget. A new claim is
priced only with a known shape and matching owner. The rotor setup checks
the free slot, position and facing against the commander clock. An
isolated CPU test changes just the retained descriptor for each of five
allocations. It checks the collider used by $04:CC0E with the updated
position and facing for both choices.

Seven previously unpriced cases now match the CPU, including 135,344
at 4102, 206,438 at 4111 and 166,904 at 4112. All 21 additions agree
on CPU, device and record count. The 2,797 earlier projections and
21 holds are unchanged. Of 5,481 visits, 2,813 match CPU time and
2,818 match device time and record count. Five remain lower bounds
and 2,663 visits are outside the projection.
