# B38 • A second Jump below the closed shaft

Follow [stage 09, event 40](../native-x2-slidame-ladder/README.md)
past the waiting ladder position. The CPU and packaged tests replay
the entire opening and closure. The lower ladder route has the same
16 HP and original contacts as the surviving control in the
[bank comparison](../native-x2-slidame-closure/README.md).

## Input

Count visit zero after the owner parks on visit 385. Hold Up for
1–26. Press Jump for 27–28 and release all controls for 29–71.
Press Jump for 72–81 and release for 82–87. Keep the same buttons
on both runs even if the player changes action sooner.

| Visit | X2 CPU action | Y in units of 1/256 pixel | Downward VY |
|---:|---|---:|---:|
| 26 | Ladder against the overhang | 767160 | 0 |
| 27 | Dismount into fall | 767160 | 0 |
| 28 | Fall | 767224 | 64 |
| 50 | First terminal speed | 784824 | 1472 |
| 65 | Last free fall | 806904 | 1472 |
| 66 | Floor correction | 806840 | 1472 |
| 67 | Landing | 806840 | 1472 |
| 71 | Standing | 806840 | 0 |
| 72 | Jump request | 806840 | −1363 |
| 73 | First rising displacement | 805541 | −1299 |
| 81 | Last held movement | 797453 | −787 |
| 82 | Fall after release | 797517 | 64 |

On this route the first Jump drops X off the ladder. The second
edge reaches $08:B9DD from the floor below, with no change to HP
or any repositioning between visits. The lower landing keeps the
fractional byte after the last falling movement.

## Continue with the ordinary focus band

The positive CPU run enters $00:9CA7 once at setup and stops at
$00:9CC1. This writes the 96–128 vertical band and the 128 horizontal
target. The rest of the checkpoint routine is outside the test.
The foreground controller runs on each scheduler visit. The view starts
at (768, 2816), follows the approach from the second visit and reaches
(744, 2903) as the owner parks. At the ladder obstruction the top is
2900. It reaches 3023 on the fall, then 3019 as X jumps. The active
lower scroll limit is 3040. The owner reaches the reset phase while X
is below it.

In the packaged `999a448e642383ac27becbd99b747a622864db12` fixture,
`StepSlidamePlayer` omits the camera. Each test carries its own view
forward from that run's actual player position using the same band
and eight-pixel cap. The comparison exercises the player's response
to that view. It leaves full managed camera scheduling and later
reset behavior open.

| Visit | CPU Y | Managed Y | Managed Y after the two ladder checks |
|---:|---:|---:|---:|
| 25 | 767160 | 766784 | 767160 |
| 26–27 | 767160 | 766664 | 767160 |
| 65 | 806904 | 806408 | 806904 |
| 66–72 | 806840 | 806856 | 806840 |
| 87 | 798797 | 798813 | 798797 |

The stock run retains the earlier 496/256 upward displacement at
the ladder. At 66 the integer floor correction leaves the managed
player 16/256 lower. The two runs reach the landing action at 67
and the next Jump at 72. Repeating the [headroom
control](../native-x2-slidame-ladder/README.md) at 25 and 26 removes
the movement differences through 87. The CPU rising action $06
covers both managed `JUMP` and `GOING_UP`.

## Why a fixed wide view can produce a different death

The earlier closure tests use an artificial focus interval of 256
pixels to keep the starting view fixed for longer. An additional
run retains that interval through the descent. The CPU survives to
87 with all 16 HP. During the descent, $00:E0D3 bypasses the
[fall damage test](../native-code/x2/x2-camera-scroll.md) when
the requested top is at or below the maximum permitted value.
At 52 the player is already 256 pixels below the newly published
top. In a separate one-visit control, changing only the maximum
permitted scroll from 3040 to 2816 forces the lower clamp. The
same movement now reaches $00:E0F7 with damage byte $7F. This
branch stops at the call boundary.

With the artificial interval, the stock managed player reaches
integer Y 3075 with camera top 2819 on 52. `Player.cs` lines
2584–2590 checks the distance at the beginning of the next
controller visit. It sets `DeadByAbiss` and enters `DYING` on 53.
Neither control with the ordinary focus band does so. The wide
run therefore exposes a condition in the isolated test setup.
It cannot by itself establish a death in the reported stage route.

## Reproduction

Set `XSHARP_TEST_ROM_X2` for the
[optional CPU run](../../../tools/parity/test_x2_slidame_landing.py).
It covers two 473-visit routes and the one-visit maximum-scroll
control. The [managed run](../../../tools/parity/test_x2_slidame_landing_managed.py)
requires the [verified build](../native-x2-slidame-ladder/README.md#reproduction)
and covers 1385 visits. Both begin with the isolated event placement
and its initial clock, without replaying a full level approach.

```sh
python tools/parity/test_x2_slidame_landing.py --replay
python tools/parity/test_x2_slidame_landing_managed.py
```
