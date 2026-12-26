# X3 charged Tornado Fang against Hanging Rock

The six contact paths have **84 paired visits**. The native reflection
response and managed CanHit gate differ in **0 of six cases**.
Attachment differs on 56 visits and position on 52.
Two explicit Detach controls reuse the same native contact rows and are
excluded from these totals.

The gate columns show the CPU reflection and XSharp CanHit results. The
deadline is the managed field immediately after the contact at frame 2.
First differences use t0 for the receiver response. A dash means no
difference in that field over the next thirteen weapon steps and t0.

| Case | Gate CPU / XSharp | Deadline | First attachment | First position | First clocks | t1 velocity CPU / XSharp |
| --- | --- | ---: | ---: | ---: | ---: | --- |
| left25 | 1 / 1 | 18 | 0 | 1 | 1 | (768, -704) / (0, 0) |
| left27 | 1 / 1 | 18 | 0 | 1 | 1 | (768, -704) / (0, 0) |
| left28 | 0 / 0 | 0 | – | – | – | (0, 0) / (0, 0) |
| right25 | 1 / 1 | 18 | 0 | 1 | 1 | (-768, -704) / (0, 0) |
| right27 | 1 / 1 | 18 | 0 | 1 | 1 | (-768, -704) / (0, 0) |
| right28 | 0 / 0 | 0 | – | – | – | (0, 0) / (0, 0) |
| detachLeft | manual | 0 | – | 1 | – | (768, -704) / (-768, -704) |
| detachRight | manual | 0 | – | 1 | – | (-768, -704) / (768, -704) |

## Distinguishing acceptance from response

* At horizontal distances 25 and 27 the ROM runs $3C:AA18, which calls
  $04:CB74. Response $80 reaches $04:CFEF, writing weapon mode four and
  clearing the phase. The rock retains five HP. At distance 28 normal
  attachment continues. The CPU tests include a separate stage $06
  receiver with a one-pixel wider horizontal boundary.
* At the first detached update, $01:BF1B applies $01:8CA4 to positive
  $0300. Facing left sends the projectile right. Gravity changes
  the upward speed from 768 to 704 before motion. Age stays at two and
  the graphics request count at one. The last rectangle remains $BAEE.
* In the historical .NET run at distances 25 and 27, CanHit entered
  Hit and HangingRock.OnTakeDamage invoked Reflect. It left the drill
  attached with a deadline of 18, sixteen updates after frame 2.
  The retained carrier kept advancing its two clocks. The two paths
  at distance 28 remain attached on both sides.
* The manual cases bypass the receiver and invoke Detach directly.
  That call sets velocity immediately, whereas the CPU installs it on
  the next dispatch. At t1 both vertical components agree but XSharp
  moves along the facing direction. Compare both the charged Reflect
  branch and the sign in Detach when evaluating a change.

## Reproduction limits

1. Supply charge stock in a separate short control after an idle update.
   Allow the real player prepass and both weapon passes to run. The longer
   test in `test_x3_bank01_successors` independently admits ID $17 from
   held Shot on stage $01 at visit 142.
2. Relocate the player and camera to the stage $07 subtype-zero marker
   (1912,1864). Run the actual pose lookup and receiver initializer. The
   drill center is six pixels below the marker. Its hitbox has Y offset
   −6. Keep the gun fixed after contact and advance the weapon alone.
   This exercises controlled placements. No approach, camera route or
   continuous overlap is claimed.
3. The .NET 9 fixture uses historical prebuilt assemblies, in-memory
   sprite placeholders and a mock audio channel. Center the rock at
   (128,112). Initialize the production charge controller and call
   Step twice to match age two and pose 12. Use the actual weapon
   CanHit and Hit calls, then drive Step with a fixed gun and held
   input. The test isolates response from spawn, scene scheduling,
   repeated collision passes, damage to other actors and rendering.
4. Set `XSHARP_TEST_ROM_X3` and run
   `python -B tools/parity/native_fang_ricochet.py`. Use
   `--compare-managed` for a new managed execution. Include
   `--write` only to replace the recorded result.

CSV rows have no header. Both files store case, t, X and Y relative
to the support, VX, VY, age, upload count and attachment (1 or 0).
Position and velocity use 1/256 pixels with positive Y downward. Managed
rows append the initial CanHit gate (−1 for manual Detach) and deadline.
The two manual cases compare against left25 and right25 respectively.
