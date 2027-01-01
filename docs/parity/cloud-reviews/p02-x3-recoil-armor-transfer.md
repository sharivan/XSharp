# P02. Armor transfer requests after ground and airborne recoil

At $04:8090 the transfer cache can keep the current image while
+$17 retains a new request. Both active armor components copy that
bit in the fixed pass. The pose and timer alone did not distinguish
a reload from an ordinary advance in two Frost Shield transitions.

On the ground, $04:8376 reaches $A61F when +$50 underflows. The
first pre-walk request keeps the full first idle duration. The same
image is requested again, including its high bit. With one extra
timer unit, $A627 consumes a tick and leaves that bit clear.

Airborne recovery at $04:86AE already installed the neutral fall
row. With +$50 still positive the next visit advances the row.
A zero timer instead enters $A5E6 and requests the same image again.
Both branches leave three ticks, but only the reload sets the bit.

Use `test_x3_frost_player_recoil` to run both timer values on the
65816. `X3StageTaskAdmissionTests` checks the two armor records around
3215 and 3592 in unassisted playback. The two `X3SparkRecoil` controls
also exercise steering and late arm refresh separately. These tests
observe the request bit and do not certify the transfer payload.
