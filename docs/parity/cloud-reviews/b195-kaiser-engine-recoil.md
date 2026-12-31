# B195. Missile recoil timing and side

## Aligning the steering branch

The [wall study](b195-kaiser-engine-aim.md) used the correct target and
player motion at t240 but its CPU setup reset the periodic selector in
the wrong actor. The isolated launch harness puts Kaiser in $0D18 and
the captured room has him in $0D58. With the original setup, the first
periodic missile used selector 1 and started at (489984, 661248) on t70.
The host selected 0 and started at (492032, 657152). A new CPU check
failed on both the selector and position. The captured branch now sets
the byte at $0D58+53. The existing steering limits still pass.

Start with 16 HP, logic counter 59, task counter 91 and seed zero.
Hold left and fire, adding jump from t232. With damage enabled the
periodic missile reduces HP to 8 on t201. Both position and health match
at every visit through t240. A separate comparison found that the
host installed the recoil pose and speed one visit too soon.

| Visit | Raw 8.8 player position | Controller speed | CPU status |
| --- | --- | --- | --- |
| 201 | (464605, 700335) | (0, 0) | Standing, request $8E |
| 202 | (464605, 700335) | (138, −512) | Recoil |
| 203 | (464743, 699887) | (138, −448) | Recoil |
| 232 | (468607, 700399) | (138, 64) | Idle request |
| 240 | (467207, 700399) | (−376, 0) | Walking |

The periodic shot releases $1358, which the first steering shot then
uses. With protection enabled both periodic shots are still alive and
the first steering slot is $13D8.

## Choosing a side

Branch from protected t239, clear protection, move the overlapping
periodic shot at $1398 to x=1995 and position the steering leader at
(1812, 2702), keeping its Y fraction. Vary its X fraction on either side
of 28. It adds 228 units before collision. X is at 1813+29/256 before
wall correction and 1814+29/256 afterwards. At $04:CE2B the CPU reads
the projectile's whole X. $04:CE2D compares it to $09DD. $04:CE34
records the side in bit 6 of $0A41 for the next dispatch at $04:AF79.

| Initial X fraction | Missile X on hit | Side byte | Horizontal speed on t241 |
| --- | --- | --- | --- |
| 27 | 1812+255/256 | $00 | +138 |
| 28 | 1813 | $40 | −138 |
| 56, 57, 228 | 1813 plus 28, 29 or 200/256 | $40 | −138 |

The hit costs 14 HP. The host originally applied +138 on both sides
of the boundary during t240. The two Kaiser missile types now request
recoil for the next dispatch and choose the side from the same whole
pixels used by the player scan. Cap's shield is an independent control.
The direct death path is covered in the [held-speed study](b195-kaiser-engine-death.md).

These are controlled CPU branches from an existing room state and
packaged Release tests. The steering branches are separate from the
recorded lethal route. They do not compare full video or audio output.

Use the private X3 image and opening pair described in the
[impact study](b195-kaiser-engine-missiles.md). Run
`python -B -m unittest test_x3_kaiser_engine_shots` from `tools/parity`
and the `DopplerSigmaLayerTests`, `DopplerSigmaStageTests` and
`RecoilContact` filters in Release.
