# P01 · X2 weapon selection after the first carrier

The previous input-only task stopped at Burner 368. The player was
falling with a released weapon slot and no longer had a running charge.
The next visit now reads the live stock and uses the selector shared
with teleport. It keeps the old charge counter and accounts for the
selection requests, transfers and armor update during the air dash.

The checks follow the switch from Speed Burner to Strike Chain on
377, the return to the buster on 379, the air dash on 394 and the
selection of Crystal Hunter on 395. They verify the active weapon
and the first guard's placement, shield slot and countdown. The memory
comparison also checks the selected stock and the positions and poses
of each live enemy.

Burner now agrees on 636 CPU arrivals across 212 updates from 189
through 400. The launch of Crystal Hunter on 401 is outside this check.
