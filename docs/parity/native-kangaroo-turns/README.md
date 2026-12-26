# X3 Kangaroo turns from idle

Action or facing differs in 7 of 18 input combinations during the first three visits. The [observations](comparison.json) include the native X coordinate and managed velocity. The comparison only uses action and facing.

| Initial facing | Held | Extra | Native actions | Managed actions | First difference |
| --- | --- | --- | --- | --- | ---: |
| Left | Right | None | idle → walk → walk | walk ×3 | 1 |
| Left | Right | Shot | punch ×3 | walk ×3 | 1 |
| Left | Right | Jump | jump ×3 | jump ×3 | – |
| Left | Left | None | walk ×3 | walk ×3 | – |
| Left | Left | Shot | walk ×3 | walk ×3 | – |
| Left | Left | Jump | walk ×3 | jump ×3 | 1 |
| Left | Both | None | walk ×3 | walk ×3 | – |
| Left | Both | Shot | walk ×3 | walk ×3 | – |
| Left | Both | Jump | walk ×3 | jump ×3 | 1 |
| Right | Right | None | walk ×3 | walk ×3 | – |
| Right | Right | Shot | walk ×3 | walk ×3 | – |
| Right | Right | Jump | walk ×3 | jump ×3 | 1 |
| Right | Left | None | walk ×3 | walk ×3 | – |
| Right | Left | Shot | walk ×3 | walk ×3 | – |
| Right | Left | Jump | walk ×3 | jump ×3 | 1 |
| Right | Both | None | walk ×3 | walk ×3 | – |
| Right | Both | Shot | walk ×3 | walk ×3 | – |
| Right | Both | Jump | walk ×3 | jump ×3 | 1 |

## Reproduce the decision

Use the mounted stage 07 fixture at (4224,1440) after boarding. Supply an initial facing of 0 (left) or 64 (right). Hold a horizontal mask of 1 (right), 2 (left) or 3 (both), plus 0, 64 (shot) or 128 (jump). Supply the corresponding edge only on the first visit. Run the native fixed-slot code from `$00:D96E` to `$00:D9D5` on each visit. The both-directions case checks the bit priority and makes no claim about a physical D-pad.

The [idle routine](../native-code/x3/x3-shared-039683.md) uses the Z flag left by `$03:A389`. Left clears bit 6, then increments A from $40 to $41 to clear Z. Right sets bit 6 and retains the zero test of its previous value. A turn from left to right can therefore reach the shot or jump test in idle. Right alone leaves the armor idle for that first visit. X first changes by 304/256 pixels on visit 3. Facing right and pressing left starts walking on visit 1 and moves the armor on visit 2.

The .NET test calls `ReadRiderInput` and `OnThink` on the actual Kangaroo in Idle at local (128,159). A zero-depth contact supplies ground support. The player, synthetic pose and device-free entity setup come from the managed tests. The fixture omits physics, terrain sweeps, rendering and movement of the pilot. Check the order of the jump, shot and horizontal tests in `ChimeraRideArmor.UpdateVehicle` when revisiting this decision.

Native rows contain action, substep, facing and absolute X in 1/256 pixels. Managed rows contain normalized action, facing, movement request, raw VX and raw VY in 1/65536 pixels per update. Actions 2, 4, 6 and 8 mean idle, walk, punch and jump. The two sides have different coordinate origins and only the native fixture integrates X.

## Verification

Run `python -B tools/parity/native_kangaroo_turns.py` to check the pinned image against the recorded managed visits. Use `--compare-managed` to run the 18 cases in a temporary .NET 9 project, and `--compare-managed --write` to record a reviewed result.
