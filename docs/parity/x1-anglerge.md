# Launch Octopus • Anglerge

## Admission and entrance

The Launch Octopus package already contains both regular actor records for ID `$21`. The first uses parameter `$80` and the second uses `$82`. Neither reached a controller before the change. The X1 object module now registers both parameters. A separate parameter seen only in direct routine calls remains outside the placement registry.

The first body update requests an eye (`$1C`), an antenna (family zero `$0A`) and a mouth (`$1E`). The eye and mouth share the small-effect pool with the sand and bubbles. The antenna occupies a stage-object slot and has a separate six-HP weapon receiver. The player's position must never reflect either the body or antenna rectangle. The regular body is centered 53 pixels right and nine pixels below the actor origin.

The camera distance has two boundaries. At 288 pixels the rising section stops publishing its foreground displacement. It can rearm below 288. At 256 it still waits, then one pixel closer constrains camera left between body X minus 160 and body X minus 144. The vertical limits are body Y minus 208 and body Y minus 128. The entrance command selects an IRQ band on BG1 between world rows 600 and 671. X keeps control. Existing foreground maps supply the body. Its initial 80-pixel displacement decreases by 264 subpixels per update and ends after 78 such updates. The linked actors update the low position word using the narrow index path. The eye returns to its nominal integer Y.

## Active behavior

After its idle timer the body chooses between a scan, suction, expulsion and four missiles. Selection uses the placement parameter, whether X is at least 64 pixels to the left, the random draw, previous choices and antenna availability. The scan expands, sweeps and closes. Two opposite corners of X can interrupt the sweep. Detection forces a later strong expulsion. Breaking the antenna cancels the window.

The current changes X's accumulated position inside the original bearing sector. It leaves horizontal velocity alone. Suction moves an airborne player 512 subpixels to the right and a grounded player 448. Weak expulsion moves X left by 512 or 320 respectively. Strong expulsion doubles the airborne rate and uses 768 on the ground. The bubble request precedes the displacement and failed reservations consume no draws.

The hostile projectile path selects one route for the entire burst. Parameters descend from three to zero and the first unavailable slot stops new launches. Each missile advances its launch and turn animations before following the signed fixed-point path. Defeat alternates the body maps with empty foreground cells, clears the local 27 cells and restores the prior camera bounds. The two rooms do not share these mutations.

## Evidence and limits

The source reviews are [the body](native-code/x1/x1-actor-21.md), [antenna](native-code/x1/x1-pool-f336-0a.md), [missile](native-code/x1/x1-pool-f793-0f.md), [bubbles](native-code/x1/x1-pool-f3cf-1b.md), [eye](native-code/x1/x1-pool-f3cf-1c.md) and [mouth](native-code/x1/x1-pool-f3cf-1e.md). The sand path also uses `$82:F4E0` and graphics transfer `$38`. The transfer places two strips of twelve tiles one page apart. The build reads only the required poses, programs and palette entries from the existing source into verified intermediate resources.

The original four admission cases in `X1AnglergeTests` failed before registration. The tests select each real marker and run against the package terrain with either slot policy. Further controls isolate body updates for comparisons with `test_x1_anglerge_window.py`. These isolate the random stream and intentionally suspend other actor updates. The three Python Anglerge suites exercise 23 routine-level cases. `X1OceanArtTests` checks pose geometry and every RGBA pixel independently of the runtime compositor.

The window is drawn as a translucent approximation. Native color math, priority masks, the exact one-frame publication delay, body flashes, death debris, stale writes beyond saturated lanes and mixed-actor update timing still need comparison. Windows playback is required to check real input, camera integration, contact reactions and the histories of all visible and invisible slots in both encounters. Passing the isolated controls does not establish whole-movie parity.
