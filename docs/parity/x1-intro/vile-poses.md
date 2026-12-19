# Intro Vile armor poses

The passenger in the Intro fight is enemy `$32`, assembly `$52`. Its slot keeps
the current image in the low seven bits of `+$17` and the remaining ticks in
`+$13`. In X1 USA revision 1, `$83:D408` selects animation `$0F`.
`$83:D415` tests the terminal bit before advancing through `$84:8EEA`.
The terminal path calls `$83:D725` and leaves the last pose in place on the
shot update. The movie records two ten-sample sequences, 683–692 and
783–792. The image sequence at `$AF:C72B` is 42, 43, 44, 43, 43 in decimal,
two samples each. The final two samples both read two ticks.

## Composition

The original object table at `$8D:9533` references the shooting assemblies at
`$8F:D6DB`, `$8F:D79C` and `$8F:D84D`. The existing Vile sheet separates
the cockpit from four pilot poses. For a left-facing passenger, image 42 adds
the muzzle flash from x = −32 through −17 and y = −37 through −23 relative to
the actor. Images 43 and 44 shift the cockpit right one and two pixels and
the pilot right two and three pixels. The shoulder overlaps the cockpit by a
3 × 2 patch. Draw offsets reverse horizontally when facing right and leave
the collision origin unchanged. The same actor and palette supply all layers
through the arrival, fight and disarmed retreat.

## Reproduction and scope

`audit_vile_poses` compares slot presence, image, timer, direction, sheet cell,
pilot, flash and recoil. The seven-movie run found 1,806 active passenger
samples with zero mismatches, including one pending spawn. Of these, 1,796
had the native display flag set. The pending sample has no initialized pose.

During the $24 music upload at $83:D6D2, +$0E falls from $81 to $01
at 628 and returns to $81 at 637. OAM and the displayed PNG remain
byte-identical from 627 through 637. The display check therefore uses
the previous completed dispatch for visibility while the call is on
the stack. The current pose and timer are still checked against live
WRAM on those nine samples. The raw flag count is tracked separately
as `vilePoseDrawFlag`.

Run `python -B -m unittest tools.parity.test_x1_vile_poses`. With
`XSHARP_TEST_X1_INTRO_VIDEO` set to the capture root, the test also checks
the WRAM digest and projects the supplied sheet onto the normal-speed
`6/normal` PNGs 784, 786, 788, 794, 798, 807 and 971. Those displays latch
the preceding sample's pose. The test checks RGB555 for the projected opaque
pixels. This covers unobscured shots, idle, walking and the punch windup.
It does not establish full framebuffer equality, priority against X while
held, or every pose outside this recording. The C# test
`VilePosesKeepThePilotAndFlashAlignedInBothDirections` checks the live
animation selection, offsets and layer visibility in both directions.
