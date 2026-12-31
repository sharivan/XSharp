# P02 · Frost Shield's camera marker pass

The independent Release run at `955b8e84e` held four marker records one
observation too long. The earlier isolated controller test supplied the
new scroll before dispatch. A complete game tick updated the camera
*after* those controllers ran.

| Observation | Camera X, before → after | Records cleared by the US X3 program |
| --- | --- | --- |
| 103 | 1470 → 1473 | `$1D28`, `$1D38` |
| 264 | 1728 → 1730 | `$1D18` |
| 712 | 1728 → 1729 | `$1D18` |

## CPU control

`tools/parity/test_x3_frost_camera_markers.py` replays all three full
tasks from the preceding BizHawk observations and compares the resulting
low WRAM. In the pass starting at `$00:DA23`, `$39:BF97` (property) and
`$03:C47D` (background) call `$02:D58A`. The wrapping test accepts
`origin - scroll + 64` below 384 horizontally and 352 vertically.
`$02:D917` frees the rejected entries before the new band at `$00:DE3A`.
Replaying the marker pass alone with either the old scroll or a hold
at `$1F2A` keeps all of the departing entries.

## Engine control

On X3 with original slots, keep side checks in the controller and retire
these two streamed types when the new camera position is available.
Restrict this to placements in the type-two pool. The same 1408-pixel
placement in stage 05 survives scroll 1472 and retires at 1473. An
unrestricted placement still uses its existing controller check.

`X3FrostCameraMarkerTests` starts the packaged game from the movie's
initial state and advances only with its inputs. It checks occupancy
and the type and address of every occupied marker in all 16 records
through observation 733. All four discrepancies are gone. These checks
do not certify the later interruption at 734 or screen composition.
