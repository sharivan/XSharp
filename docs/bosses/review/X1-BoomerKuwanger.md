# X1 Boomer Kuwanger control

The supplied X1 revision 449A00631208FBCC8D58209E66D0D488674B7FB1 maps catalog event 05 through $80:F9E0 to $87:8A7E. The controller runs without a renderer, audio service, stage loader or ROM reader. Pass integer map coordinates and a shared random draw function to Advance. Use AdvanceHorn on projectile updates, including the initial aim update. Snapshot copies the body and horn state. Preserve the caller's random stream and update order separately.

## Source checks

- $84:AAD3 and $87:8A8B..8C19 distinguish a cleared ordinary room from a fortress rematch. The admission tick counts toward 60. The three sweeps use decreasing runs starting at 7, 9 and 7. Selector 24 reaches its end marker after 48 advances. Health increments on odd global ticks to 32 before the 30-tick release delay.
- $87:8CF2..8DE5 uses distance 128 and roll 6 for dash duration. Selector 13 starts the dash at advance 6. Horizontal contact can end it early. Recovery counts 20 ticks. The choices at $86:C5A3 and $86:C5B3 switch after nine movement ticks.
- $87:8DE6..8E59 uses selector 21. Its allocation marker occurs once at advance 38 and the end marker at 58. Allocation failure skips the horn. $83:AB58..AC69 initializes projectile 1B at the body's integer X and Y minus 24, moves it straight for 40 updates and steers one sector per update toward the body at Y minus 16. Both integer coordinate differences must be below six after movement. The shared X1 aim and velocity helpers implement the same $84:A097 and doubled $86:EE37 calculations.
- $87:8E5A..8F45 and $87:90C1..9112 select the horizontal warp target, perform the two flicker intervals and stop on obstruction or a distance below five. The next choices use $86:C5C3 and $86:C5D3. $87:8C23..8CEE decrements flicker and immunity on the tick that sets them.
- $87:8F46..8FF3 and $87:9113..91A6 check the grounded player in front first within 32 pixels, then within 40. Selector 23 checks reach on advance 5, pauses 20 updates on success, begins the lift at 19 and finishes at 43. Apply PinPlayer at PinX, then LiftPlayer upward by LiftPixels. CeilingHit requests the original four damage before armor.
- $87:8FF4..907D handles recoil and low-health repeat decisions. Supply ExtendedHurt for the two extended reactions in $87:8C7F. Selectors and action marker timings were checked against $86:C597 and the script references under $AF:D367. These are control timings only.

## Integration limits

The caller owns room selection, terrain response, player locks, collision and damage resolution, allocation, the dash trail, sounds and the shared defeat sequence at $84:A66D. Set DefeatFinished when that sequence completes. No stage registration or boss graphics are included. The controller tracks action markers and does not reproduce individual display frames or all intermediate reattachment pose changes. A hit during a hold emits the cancellation request and retains the native grab latch. Interrupted animation details, child contacts, room transitions and original-runtime comparisons remain unverified.

X1BoomerKuwangerControlTests covers admission, coordinate resets, RNG boundaries, wall termination, horn allocation and return, snapshot continuation, fade timing, both grab thresholds, hit immunity and defeat handoff. These are isolated logic regressions.
