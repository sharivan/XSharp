# P02. Crablaster discharge at the camera edge

The attached ring uses $04:F17F to submit through $02:D636. Unlike
the periodic animation restart, this path can return with a hidden
record because the muzzle is outside the drawing window. The
controller keeps its slot and current script until the owner retires.

In the US Frost Shield replay, 5118 submits the ring from $1358.
The next visit reaches $04:F184 and restarts the discharge script.
At 5120 the muzzle lies 290 pixels to the right of the previous
camera origin. The 256-pixel window with a 32-pixel margin rejects
it. The ring enters retirement on 5121 and releases the slot on 5122.

The original managed run reported a visible ring at 5120. Use
`test_x3_frost_submission_order` for the 65816 branches and
`X3StageTaskAdmissionTests` for the independent sequence.
`CrablasterDischargeUsesTheWindow` covers both horizontal edges
and a return into view. This check does not certify rendering or
the recording.
