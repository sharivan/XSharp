# X2 Crystal Snail at the west wall

B73 has two separate checks. The [contact cases](x2-crystal-contacts.md)
measure whether the crystal catches X. This capture tests what is actually
visible during the catch. All display numbers here start at 1.

## Controlled route

Repeat the [cold entry](x2-snail-shell-sampling.md#first-emergence-on-the-cold-checkpoint-route-30-december)
through 1150, including the one-time stage and checkpoint writes on 902
and 936. In this run hold Right on 1421–1595 and Left on 2520–2799.
Keep all other buttons released after 1150. Stop after 2880. The two
muted X2 USA runs on BizHawk BSNES with CX4 use clock throttle at 100%,
no frame skip, seeking or turbo. One advances normally. The other pauses
after each individual advance before sampling. Both produced the same
2,880 video buffers, hashes of WRAM, VRAM, OAM, CGRAM and APURAM for every
update, selector events, actor and tile logs and 1,508 memory slices.
Each host reported two X11 BadMatch messages, zero waterbox hash failures
and no missing or different video samples.

The first volley occupies `$1318`, `$1358` and `$1398` at 2628. At 2656
the first shot has reached (5412,677) while X is at (5398,687). It switches
to phase 8 before the player changes state. On 2657 it moves to X and
the player enters state `$16` with 16 HP. The camera is at (5376,512).

The other two shots fly past X. The actor log and paired WRAM slices
show the same two-step encounter with the wall for each shot. Both stop at
X coordinate 5402, switch to phase 6, then move to 5394 on the next visit.
They keep their signed velocity words while stationary.

| Slot | Phase 6 | Snap | Wall Y | Poses 17, 18, 19 start | Retirement | Free |
| --- | ---: | ---: | ---: | --- | ---: | ---: |
| `$1358` | 2679 | 2680 | 659 | 2680, 2683, 2688 | 2705 | 2706 |
| `$1398` | 2703 | 2704 | 630 | 2704, 2707, 2712 | 2729 | 2730 |

The actor log shows only `$1318` for all 151 observations from 2730 to
2880. An extra shot on the player in this interval would obscure the
comparison even if the central trap and X both used the right pose.

## Which object wins

The display uses the preceding WRAM sample. The test projects the assembly
for each position, flip, pose and tile bias and searches for a unique
matching OAM range. It allows unrelated submissions to move X's range.
The trap is group 48, bias 72. X is group 0, bias 0. Both use OBJ priority
2. The trap's earlier slots win overlapping pixels. For every occupied row
the conservative object and tile counts stay within the SNES limits.
Decoding the two objects with the display's own VRAM and CGRAM gives the
following opaque counts. Every pixel in their union agrees with the RGB
video across all 163 consecutive displays.

| Display | Ice pose | X pose | Ice | X before cover | X visible |
| --- | ---: | ---: | ---: | ---: | ---: |
| 2658 | 7 | 51 | 208 | 548 | 368 |
| 2659–2660 | 8 | 51 | 85 | 548 | 474 |
| 2661–2662 | 9 | 51 | 30 | 548 | 525 |
| 2663–2664 | 10 | 51 | 1,076 | 548 | 2 |
| 2665 | 11 | 51 | 502 | 548 | 350 |
| 2666–2820 | 11 | 52 | 502 | 530 | 339 |

During the two nearly opaque displays the surviving X pixels are at
(31,187) and (32,188). The next pose exposes X before the player's own
pose changes. Moving the entire player above the trap would hide this
distinction.

## Held poses in XSharp

The shared recoil images had the right ink but their top edges were
two pixels too low for image 51 and one pixel too low for image 52.
The held action now supplies a common draw origin to the base and
equipped parts. This leaves the contact point, collision box, hurt and
falling actions unchanged.

The [checkpoint test](../../../XSharp.Tests/X2SnailWestWallStageTests.cs)
enters stage 6, checkpoint 3 twice. Starting right at update 363 makes
the first projectile capture X at 1,499. All 163 following draws match
the counts above, including both exposed pixels of image 51. Starting
right at 325 makes the second projectile capture X at 1,434. That
separate control checks the first 69 draws. Each entry follows the
ordinary input and random sequence and checks all five shell contacts.

The [opposed volley tests](../../../XSharp.Tests/X2CrystalSnailTrapPresentationTests.cs)
check both walls and both arenas in isolation. They compare the
unmirrored ink of both held poses relative to X and check the crystal's
order before and after the bounce. The independent video series here
covers the west wall of the first arena.

## Verification

Set `XSHARP_TEST_X2_SNAIL_WEST` to the private directory containing
`normal/` and `paused/`. Use `XSHARP_TEST_ROM_X2` and Pillow for the
assembly and RGB comparison. From `tools/parity` run
`python3 -B -m unittest test_x2_snail_west_wall test_native_obj_order`.
The [regression](../../../tools/parity/test_x2_snail_west_wall.py)
pins the complete video and domain digests. The controlled selectors
exclude this route from unassisted movie verification. The other wall,
the rematch and graphics outside the two objects need independent checks.
