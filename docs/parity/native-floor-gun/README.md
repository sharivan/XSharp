# X2 buster on a vertical landing

[Fall and Land](../native-code/x2/x2-shared-0898cd.md) ·
[CPU test](../../../tools/parity/test_x2_bank08_landing.py) ·
[Managed fixture](../../../tools/parity/native_floor_gun.py) ·
[Comparison](comparison.json)

7 of 24 single-shot branches differ. Each row
gives the byte displacement for the gun pose and the initial projectile
position in pixels. A separate [CPU file](native.csv) records the first
weapon slot and all preceding player visits. The [managed file](managed.csv)
retains the associated controller samples.

| Visit | Buttons | CPU pose · (X, Y) | C# pose · (X, Y) |
| ---: | --- | --- | --- |
| 80 | Shot | 12 · (153, 937) | 14 · (153, 938) |
| 80 | Shot + Left | 12 · (101, 937) | 14 · (101, 938) |
| 80 | Shot + Right | 12 · (154, 937) | 14 · (154, 938) |
| 80 | Shot + Left + Jump | 12 · (153, 937) | 14 · (103, 938) |
| 81 | Shot + Left + Jump | 14 · (153, 938) | 14 · (103, 938) |
| 82 | Shot + Left + Jump | 14 · (153, 938) | 14 · (103, 938) |
| 84 | Shot + Left + Jump | 0 · (144, 940) | 0 · (112, 940) |

## Which update owns the shot

The first physical floor correction occurs on visit 79. The weapon has
already used the requested position, two pixels below the eventual
player position. On visit 80, the Fall body still has first access to
the shot request. The contact bit then enters Land. With Left held,
the CPU tries the common fire helper a third time in Walk. Only one
weapon is initialized. The first reservation retains pose 12.

On that visit, inspect the timing of the X2 ground pose capture in
[Player](../../../XSharp/Engine/Entities/Player.cs) relative to
[PlayerWeaponController.Create](../../../XSharp.Gameplay.X2/PlayerWeaponController.cs).
The managed gun uses pose 14 in this recording. The contact result,
player coordinates and requested position match. The one-pixel vertical
difference is already present in pose selection.

A simultaneous Jump and Left edge exposes another decision. On visits
80..82 the CPU takes Jump before processing held Left. Visit 84 also
selects Jump before changing facing in the idle dispatcher. Check the
facing supplied at weapon creation separately from the gun pose. On
visit 83 the CPU still processes fire before landing expires. It ignores
both Jump and Left on this visit, and both implementations agree.

## Reproduction and limits

- Start X2 USA stage 12 at checkpoint zero with the selector, completed
  map and task boundaries of the [pad test](../../../tools/parity/test_x2_crab_rematch.py).
  Count from the first gameplay visit. Hold B on visits 44..59 only.
  Fork the neutral route before each visit 79..84. Press Y once alone,
  with Left, with Right or with Left and B. Each fork ends after that visit.
- The .NET 9 test uses the production X2 profile, a local solid floor,
  starting player (128,303) and the same input from visit 40. Add 640
  to Y for comparison. The CPU fixture checks the traversed floor
  columns against the real map. No actor or event comparison is implied.
- The engine test brackets player input and physics with the weapon
  observer. The registered request callback invokes the X2 controller’s
  real creation method for one lemon and retains its pose and facing.
  It returns without spawning a live weapon. Apply the production
  X2BusterControl.GunOrigin to RequestedPhysicsOrigin after movement,
  with zero slot fractions as in the CPU trial. Later projectile motion,
  video, sound and the optional module’s installation are outside this test.
- Source coordinates and velocities are in 1/256 pixels, positive Y down.
  Compare source and shot positions only on the firing visit. The count
  is the landing timer. The two managed upward states map to ROM action 6.
  The managed columns after the case name are `visit x y vx vy state count allocations pose shotRight sourceX sourceY shotX shotY facing`.

Run `python -B tools/parity/native_floor_gun.py` with
`XSHARP_TEST_ROM_X2` set. Use `--compare-managed` for a fresh comparison
and add `--write` to update the recording.
