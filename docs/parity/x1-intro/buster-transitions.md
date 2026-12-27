# X1 buster, walking preparation and recoil

X1 USA Rev 1 (`c65216760ba99178100a10d98457cf11496c2097`) has separate
clocks for movement and presentation. In the player at `$0BA8`,
`+$4E` is the current action timer, `+$50` is the firing countdown
and `+$6F` selects the firing or neutral controller set. The active
script cursor, remaining ticks and image are at `+$14`, `+$13` and
`+$17` respectively.

The optional `x1BusterTimer` comparison measures `+$50` on active strict
buster poses. The engine reports 16 minus its elapsed shot counter. The
reader requires both controllers to select firing, checks zero as a live
value and scores the selector independently. Neutral scripts and older
traces without a shot clock leave the timer unavailable.

## Preparing to walk

At `$81:83AD` the movement controller starts at five. The script selection
at `$81:83B1` adds the current selector. On each moving update the
preparation and firing clocks advance independently. A successful shot
at `$81:9496` reloads the firing row. The first firing cell at `$AF:A3E7`
uses image `$31` for three ticks. The next cell repeats image `$32` for
two ticks per visit. An immediate jump can retain all three ticks.

`$81:83F4` exits to walking before the next script tick. On other
updates `$81:956A` tests the firing countdown. Its underflow path at
`$81:9572` initializes `$AF:A490` without consuming a tick. The same
movement step can therefore show seven ticks of `$51` after normal
initialization or all eight after a shot expires.

In the [second Bee Blader capture](frame-advance.json), the shot at
sample 527 produces `$31` with two ticks. The following updates show
`$31` with one tick and `$32` with two ticks. The idle request at 530
retains that last cell. Sample 608 shows the final shot tick on a
preparation request. Samples 609–615 show `$51` with remaining values
8, 8, 7, 7, 6, 5 and 5, including two held video samples.

## Recoil

The hit enters `$0E/00` after the player has submitted the previous
controller's cell and flip. The attacker can already change the direction
used on the next update. The regular recoil initialization at `$81:8664`
clears `+$50` while leaving `+$6F` in place. Charge input continues.
The recoil loop advances its own animation without consuming the firing
countdown. A subsequent ordinary controller can either accept a fresh
shot or underflow the retained zero count.

The unarmored recoil row at `$AF:A44F` includes two separate one-tick
`$34` cells and a later thirteen-tick `$34` cell. Its thirtieth active
update enters `$33` with four ticks. The exit test at `$81:86A3`
preserves that cell through the idle request. The existing atlas combines
the [spark](intro-pulse.md) with the body. The presentation uses the
controller age to select that composite while leaving physics and the
animation callback clock intact.

## Checks and limits

Set `XSHARP_TEST_X1_INTRO_CAPTURES` to the directory with the original
numbered `0/scene.bin` through `6/scene.bin` files. The
[native checks](../../../tools/parity/test_x1_intro_buster_clocks.py)
verify all seven scene digests. The selected rows include 63 active
walking-preparation samples (22 firing), one underflow, two direct
walking resumes and seven recoil sequences with 210 active records.
Both firing and neutral recoil entries occur.

[Controller tests](../../../XSharp.Tests/X1BusterTransitionTests.cs)
check movement, outgoing requests, selector lifetime and recoil timing.
[Reader tests](../../../tools/parity/test_x1_buster_transitions.py)
keep the script clocks separate from the shared atlas countdown.
These checks do not establish pixel equality, alternate armored recoil,
or complete actor and scene parity.
