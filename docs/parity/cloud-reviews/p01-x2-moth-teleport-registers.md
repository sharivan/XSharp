# P01 · X2 teleport velocity and terrain countdown

The first player pose exposed the descent speed before the action ran, gravity
before the first terrain scan, and an empty shared skip byte throughout the
bypass. Both entrances failed once for speed at display 189 and 19 times each
for gravity and skip through 207. These 78 mismatches were visible even when
position and dispatch cost agreed.

The pose now reports the pre-dispatch speed until $08:A5E7, carries the actual
+$64 countdown across the $08:C314 bypass and exposes gravity on the first
dry-air scan. The standalone teleport test checks each step of the countdown.

The independent player checks in X2RuntimeReadyTests now include 42 more input,
background, checkpoint, motion, animation, timer and collision fields on every
captured state. All 56,196 values matched across Neons 189–917 and Burner
189–797, including the two retained Neons displays. Arm and weapon state need
separate checks. This is a player-state result only.
