# X2 Ostrich launch, camera and arena arrival

B248 to B251. Use the paired [checkpoint-two approach](x2-ostrich-projection.md).
The near shoulder accepts the player and $01:CB7B enables BG3 on
update 2594. This note counts from zero at that contact. In this capture,
the video buffer following the update displays its object positions.
The two runs had the same 3,690 images and hashes of WRAM, VRAM, OAM,
CGRAM and APURAM. The aggregate video SHA-256 was
`a59581a70e3cd68e27562fd26c7bbedece625cbb38bbd71d7b309290859311ea`.
The table uses the completed CPU update, before the next video buffer.

| Update | X’s world Y | Foreground top | Screen Y | Player action | Event |
| ---: | ---: | ---: | ---: | --- | --- |
| 1 | 4974 | 4861 | 113 | 1E/04 | Standing on the pad |
| 120 | 4974 | 4864 | 110 | 1E/04 | $C0 requested |
| 132 | 4969 | 4864 | 105 | 40/04 | First buster shot |
| 145 | 4953 | 4860 | 93 | 40/04 | First positive pulse in the ascent |
| 299 | 4043 | 4046 | -3 | 40/04 | Part of the body leaves the screen |
| 332 | 3851 | 3827 | 24 | 1E/04 | Standing again |
| 695 | 96 | 0 | 96 | 1E/04 | Transfer and checkpoint one |
| 696 | 96 | 0 | 96 | 1E/04 | Previous support |
| 697 | 96 | 0 | 96 | 1E/00 | Support lost |
| 698 | 96 | 0 | 96 | 1E/02 | Air setup |
| 699 | 96 | 0 | 96 | 1E/02 | First movement, 64 subpixels |
| 826 | 768 | 640 | 128 | 1E/02 | Turn right, begin clearing |
| 857 | 947 | 792 | 155 | 1E/02 | Normal color restored |
| 861 | 975 | 792 | 183 | 1E/02 | First ground contact |
| 862 | 975 | 792 | 183 | 1E/04 | Standing |

## Camera

$00:DE45 saves the published Y in $1E7C. $00:DEBD applies the 96 to
128 focus window, $00:DE60 limits the step to eight and $00:E08F clamps
the result. $00:E135 adds the vertical pulse **after** this clamp. The
next update reads that sum. During acceleration each pulse costs part
of the next upward step. Leaving it out of the next calculation put
the tracking camera 95 pixels too high at update 308. Purely visual
shakes do not write the foreground register.

## Arrival

$01:CC95 carries across the screen-relative integer X, writes Y=96 and
keeps the two low position bytes. They were 54 and 47 on this approach.
The preceding support, stored downward speed and $1E action survive. The player loses
support on the first sweep and resets the action step on the following
dispatch. [The airborne player](../native-code/x2/x2-shared-08a76e.md)
then accelerates by 64 subpixels per update, moving by up to 1472
and storing at most 1408 down. The rocket slot retires before the
landing. Releasing control at the transfer let a jump and a dash
carry X across the encounter boundary underneath the white cover.

$08:A765 cleared +$2F when the wait action started on the pad. The
air setup leaves it clear. The terrain pass sets $1F2E to $80 at
$00:CF12, calls $08:C314 and clears the flag at $00:CF1E. That pass
extends the foot by six pixels at $08:CDE4. For the flat cell at
(6088, 992) the descriptor adds 16. Y=969 samples 991 and misses.
Y=970 samples 992 and hits. $08:D261 writes Y=975 and preserves the
fraction. A player who entered the wait with +$2F already set does
not get this extension. [The boundary cases](../../../XSharp.Tests/PlayerControlSourceTests.cs)
exercise the difference after restoring the wait state.

$08:E722 admits X on the prior floor bit. In stage 07 the existing
$1E wait is accepted. $08:E736 posts $9E, then $08:E740 writes zero
to $1F18 and requests the arena graphics. $08:E74E waits for the
decoder and transfers before selecting checkpoint three. Stage 12
requires an idle player and skips the object set write. The
[graphics checks](../../../tools/parity/test_x2_ostrich_graphics_wait.py)
exercise both branches.

## Repeating the check

Run [test_x2_bank01_rocket.py](../../../tools/parity/test_x2_bank01_rocket.py)
with the local X2 USA image. The isolated player and rocket use the
ordinary scheduler and default bindings. The upper camera limit is
open for ascent. The test sets the clock phase once and reads the
following visits without steering the camera or the player. It holds
Right, B, A and Y from update 696. The default mapping receives $C180
and the first edge. The captured route instead used a neutral pad.
The positions, velocities, action steps, poses, shake and fade match
the reference under both inputs.

The first digest packs the little-endian words $09E0, $1E60 and $1E7C
plus the current vertical pulse byte for each visit 120 through 694.
The full digest runs through 862. It adds bytes $09CC and $09DF,
words $09F4 and $09DA, the low five bits of $CB, byte $1E8A, the low
seven bits of $09EF, word $09DD and byte $09DC on each visit.
[The packaged route](../../../XSharp.Tests/X2OstrichShaftTests.cs)
uses both object budgets, a near shoulder jump and a far shoulder
fall. It compares the first digest and the subsequent fall relative
to each actual boarding offset, including fractions, the contact and
stand updates, object and palette selection, the boss approach and
a death followed by an arena restart. Only one of the two inputs
holds the four commands in the engine. Both native and managed checks
cover actor and camera state. Whole-scene playback remains separate.
