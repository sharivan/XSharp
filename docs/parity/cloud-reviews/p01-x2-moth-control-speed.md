# P01 X2 · Ground control and magnetic resistance

X2 keeps the horizontal magnitude at player +$5C. The teleport leaves
the newly allocated word clear until $08:96C0 initializes idle control.
Sustained walking installs the same $0178 at $08:97BE. See the
[control paths](../native-code/x2/x2-player-states.md).

The beam and its pending idle request previously reported walking speed.
Pre-walk and slope motion then replaced the reported magnitude with their
ground speed. Both entrances first differed on the teleport. Slope Jumps
first differed on the downhill section.

| Unassisted playback | First difference | Prior errors | Active positions checked |
| --- | ---: | ---: | ---: |
| Begin with Neons | 189 | 70 | 729 |
| Begin with Burner | 189 | 70 | 609 |
| Slope Jumps | 69 | 14 | 569 |

An initialized import restores its own magnitude from the startup slot.
A new beam clears it and the first idle dispatch restores ordinary control.
Ground motion still uses its pre-walk or slope velocity. A jump can take
that slope speed into the air. Both directions, slope speeds and the dash
control are checked separately.

All 1,907 active samples now agree after the
[Speed Burner correction](p01-x2-moth-burner-magnitude.md). The 2,285 recorded
states keep identical diagnostic traces, including motion and draw order.
This check concerns the stored magnitude only.
