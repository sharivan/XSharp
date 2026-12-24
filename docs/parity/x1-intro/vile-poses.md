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
The test also samples landing and compression at 378, 384, 386 and 509,
the grip at 977 and 985 and the retreat at 1695, 1938 and 1939. Sample 509
matches on all 2,575 projected opaque pixels. At the other eight samples
the test checks difference count, bounds and palette against the recorded
display. This characterizes overlapping layers without determining their
owners. It does not establish full framebuffer equality, priority against
X while held, or every pose outside this recording. The C# test
`VilePosesKeepThePilotAndFlashAlignedInBothDirections` checks the live
animation selection, offsets and layer visibility in both directions.

## Long dash outside the recorded fight

In US 1.1 the decision at $83:D0DA uses absolute integer distance. At
160 pixels or more, an odd draw reaches $83:D70C. With at least four HP
on the player it selects phase $26. This is a selector number, separate
from the animation and image numbers. The phase dispatch through
$83:D03C reaches $83:D2F6. Its three steps are as follows.

- Step 0 at $83:D301 sets a 60-update countdown and animation $16.
  Assembly $52 at $AF:A0F6 points to $AF:C600. The entry at offset $2C
  resolves to $AF:C79F. Its two-tick images are 16, 0, 13, 14, 15, 14,
  13 in decimal with a signed loop displacement of -21 bytes.
- Step 2 at $83:D310 advances that loop for 59 more updates. At zero it
  sets signed horizontal speed to four pixels per update, resets dust,
  requests cue $3B and starts animation $15 with a countdown of 64.
  The call at $83:D33A consumes one tick of image 23 before any movement.
- Step 4 at $83:D33F decrements the countdown before moving. On flat
  ground it moves 63 times then enters phase $12. Each active update
  calls $83:CB6C before movement and animation advance. The fist tests
  bit 6 of the current flags and uses bits 4 and 5 as the box selector.
  $84:9C0E reads integer coordinates. $AF:C779 repeats three punches
  with identical contact windows. The last withdrawal has flags $90,
  so bit 6 is clear there too.

The previous image 41 belongs to selector $0C. No art change is required.
The source regression uses XSHARP_TEST_ROM_X1_REV1. The VileLongDash
managed tests verify both facings, a complete uninterrupted countdown,
each pose and fist interval, and targets at 48 and 52 pixels. The movie
does not exercise this branch. Check a live long dash and its interrupts
separately before claiming visual parity.
