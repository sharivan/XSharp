# Neon Tiger foreground probes

The supplied X3 image has SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`.
At `$13:DD7F` the body selects `$06:ECA1`. The first five bytes describe
combat. Terrain uses the following five bytes at `$06:ECA6`, with centered
radii (14,24) and a four-pixel inset. The two rectangles differ by six
pixels on each horizontal edge.

| Body action | Call to `$04:C0F7` | Sampling |
| --- | --- | --- |
| Drop | `$13:DDCB` | After a three-pixel step, strictly below camera Y + 152 |
| Dive | `$13:E01C` | After gravity and motion |
| Horizontal charge | `$13:E15E` | After horizontal motion, before checking the target byte |
| Charge landing | `$13:E231` | During descent after the claw or missed attack |
| Traversal | `$13:E2DF` | Every flight step before selecting the contact script |
| Recoil | `$13:E370` | After gravity and motion, before testing wall and floor |

The horizontal pass at `$04:C1E5` checks the leading side at center height,
then 20 pixels above and below. The vertical pass at `$04:C126` uses the
corrected X. The ordinary downward probe reaches four pixels beyond the
bottom. `$13:E2CC` sets actor byte `+$2F` to 1, suppressing that allowance
throughout the airborne leg. `$13:E2FF` clears it on the selected contact.
A recoil interrupt can keep the latch set. The flat-floor correction
at `$04:C622` clears it even when traversal was interrupted.

## Packaged rooms

Coordinates below are stage pixels. The runtime host adds its world offset
only when looking up the foreground material.

| Stage | Room origin | Body X range | Ceiling limit | Floor limit |
| --- | --- | --- | --- | --- |
| 08 | (7424,1280) | 7454 to 7649 | 1336 | 1447 |
| 12 | (2816,1024) | 2846 to 3041 | 1080 | 1191 |

Both interiors are open at relative X 16 through 239 and Y 32 through
191. The left edge at Y 144 through 191 uses door tiles `$3D` in stage 08
and solid tiles `$3B` in stage 12. Starting at relative Y -32, movement
62 reaches +154 and first probes the floor. Movement 66 reaches +166
and corrects to +167. With X to the left and a traversal decision, the
four velocity pairs from `$06:ECAB` lead to the following room-relative
contacts, excluding startup and turn poses.

| Leg | Velocity, Y positive down | Moves | Corrected origin | New script |
| --- | --- | --- | --- | --- |
| 0 | (-4,-2) | 45 | (30,77) | 7 |
| 1 | (2,-4) | 6 | (42,56) | 10 |
| 2 | (4,2) | 46 | (225,148) | 7 |
| 3 | (-2,4) | 5 | (215,167) | 12 |

`X3NeonTigerTerrainTests` runs the body controller over both packaged
foreground layouts, checks fractional corrections and records the side
and vertical sample order. A separate test applies the weakness hit on the
first flight step. On recoil movement 16 the body is at +167, still in
flight. Movement 17 reaches +169.25 and corrects to +167.25. Setting
`XSHARP_TEST_ROM_X3` enables the descriptor and call-site assertions.
These tests establish static room geometry and controller behavior.
The stage 12 portal, rematch selection and full-scene replay require
separate verification.
