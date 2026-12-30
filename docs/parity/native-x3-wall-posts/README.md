# P04 • Wall kicks in the Catfish recordings

Three of the first differences listed under X3 in
`docs/parity/cloud-reviews/movie-followup.md` at XSharp `999a448e`
share one cause. The native **action byte changes on the Jump edge**.
At that moment the slide image can still be current and the body
stationary. The later kick impulse and the first displacement are two
more distinct updates.

The [consecutive CPU test](../../../tools/parity/test_x3_wall_posts.py)
checks every byte of the low 8 KiB after each of these 67 tasks.

| Recording | Initial observation | Checked | Jump requests | First launch |
| --- | ---: | ---: | ---: | ---: |
| Tornado Fang | 866 | 867–885 | 869 | 874 |
| Catfish Stage (heart tank) | 206 | 207–225 | 209 | 214 |
| Catfish Stage (neons to heart tank) | 46 | 47–75 | 49, 58 | 54 |

Each interval starts with its one listed observation. The
[stage 05 probe](../../../tools/parity/native_x3_frost_post.py)
reconstructs map and scheduler data from the pinned USA image. It executes
the NMI, resume, game task and return to the polling loop with device ports
ready. Each incoming interrupt uses the measured $00:8103 or $00:8106
poll phase retained at $02FD. The phases are supplied inputs. The test
does not choose the beam position or measure device wait time.

[Input checks](../../../tools/parity/native_x3_catfish_scenes.py) validate
the registered low-WRAM and BK2 digests independently. The six input logs
contain 11,449 P1 words. Each agrees with $00A8 at the corresponding
observation, including the first word after the initial state. The CPU
receives those independently decoded words.

## Tornado Fang at 869

At 868 the player is sliding, action/substate $12/02. Right and Shot
remain held when Jump raises the controller word from $4100 to $C100.
The [wall handler](../native-code/x3/x3-wall-contact.md) stores the
side at $04:A786 and transfers to the common setter via $04:A78A.
The kick dispatcher itself first runs one visit later. All positions and
velocities below use 1/256 pixel units. Positive native vertical speed
moves upward.

| Sample | Action/step | X | Y | VX | VY | Image | Timer |
| ---: | --- | ---: | ---: | ---: | ---: | --- | ---: |
| 869 | $10/00 | 416017 | 287777 | 256 | 0 | $29 | 3 |
| 870 | $10/02 | 416017 | 287777 | 256 | 0 | $2F | 3 |
| 874 | $10/04 | 416017 | 287777 | −376 | 1363 | $30 | 255 |
| 875 | $10/04 | 415641 | 286478 | −376 | 1299 | $30 | 254 |
| 881 | $10/04 | 413385 | 280028 | −376 | 915 | $30 | 248 |
| 882 | $06/02 | 413385 | 280028 | −376 | 915 | $22 | 4 |
| 883 | $06/02 | 413761 | 279177 | 376 | 851 | $22 | 3 |

At 870, $04:884E seeds +$4E with four and $04:887E decrements it to
three on the same visit. Underflow at 874 writes the launch speeds
and loads eight. The seven nonzero remainders enter $04:8940, where the
first step reduces VY by 64 before movement. Held Jump at zero selects
$06/02 without another displacement. Horizontal steering takes effect at
883. Gravity, the launch speeds and the motion clock agree with the
source samples throughout the first raw-state difference.

In the neons route the second edge at 58 enters another $10/00 while a
kick is already active. The first launch at 54 stores +376. The second at
63 stores +885. The [standalone terrain tests](../../../tools/parity/test_x3_wall_requests.py)
also cover a fresh edge before another active displacement, both impulse
magnitudes in the opposite direction and the released-Jump fall branch.

## Interpretation for XSharp

At `999a448e`, `XSharp/Engine/Entities/Player.cs` starts the wall-jump
counter on admission. For `MegaManX3PhysicsProfile`, the branch at
`wallJumpFrameCounter == 3` sets `PlayerState.WALL_JUMP`. This leaves
the outgoing state on the first two visits. In
`tools/parity/compare_movie_scene.py`, `controller_fields` already
reports `WALL_JUMP` as the active controller at ages one and two while
keeping `rawStateFamily` separate. The first expected differences are
therefore in the reported state. Changing the movement or gravity timing
on that evidence would disturb matching positions. A fresh managed run
is needed to count current raw-state differences or compare other owners.

## Reproduce

Set `XSHARP_TEST_ROM_X3` to the reviewed USA image. The optional movie
checks use `XSHARP_TEST_X3_CAPTURES` pointing to a private parent with
`source.bk2` and `scene-memory.bin` in each of the six scene folders.
From `tools/parity`, run the following command.

```sh
python3 -B -m unittest -v test_x3_wall_requests test_x3_wall_posts
```
