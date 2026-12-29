# X3 USA · Gravity Beetle background

## The two records

[Event $05](../native-code/x3/x3-event-05.md) uses the first available
16-byte controller slot in the $1D18 pool. Its two placements come from
the stage 03 event list, independently of whether the player entered from
the previous room or loaded a later checkpoint. The second parameter
does not select another background. Both test X ≥ 2560. A duplicate
retires without resetting the running task or the $1F61 resource.

On the controller route the first marker does not start as X reaches
the trigger. The door holds the normal dispatcher. On release, step
$03:C4DA sets Hold, clears both BG2 scroll words and marks the task as
eligible for the restricted pass. For the observed idle workers:

| Frame | 09CC low | Observation |
| --- | --- | --- |
| 20736 | BA | X=2586, camera X=2560. BG2 changes from (1536,256) to (0,0). |
| 20737 | BB | Object $13, tile selector $01, resource $68. |
| 20744 | C2 | The object worker clears its busy byte. |
| 20745 | C3 | Request four 1024-byte transfers to VRAM $B000–BFFF. |
| 20749 | C7 | Tile worker clears bit 2. |
| 20750 | C8 | Clear the hold. The camera position remains zero on this visit. |
| 20751 | C9 | First horizontal step. |

While active, the horizontal word adds the current camera X minus its
preceding X and subtracts the gameplay clock's low bit. The task is
resident when its placement leaves the viewport. The engine models the
normal transfer duration. CPU tests exercise busy workers and delayed
release separately. Additional contention and the external request for
the state-four cleanup are outside this runtime check.

## Video

Stage 03 characters start at byte $2200. The first 16 characters from
$2000 are solid fills. GFX $55 supplies two screen pages using palette 1
and low BG2 priority, including horizontally flipped cells. The decoded
512 × 256 index map has SHA-256
`6dd138ae5f1e6a30f9a3aaef4a8163360eaf7be7c8e4a6de85c754a93aebd2b3`.
The live background palette and the independent $1E BG3 cloud layer are
preserved. BG1 covers the map in the lift shaft.

BizHawk 2.11, BSNESv115+, supplied CX4 firmware, output muted, 100% speed,
all frames retained, controller input only. The first interval covers the
door and transfer, the second covers the ladder exit and sloped roof.
The final two samples cover the early door approach and the indoor window.
Normal playback and consecutive paused advances matched throughout.
Each row hashes the input log, the per-frame memory digests (WRAM, VRAM,
CGRAM, OAM, APURAM), and the decoded RGBA stream, 256 × 224.

| Frames | Input | Memory | RGBA |
| --- | --- | --- | --- |
| 20401–21000 | `f330e762a98c00ad8d8f03e3ad6ad61c0441854d5eb84c7936b377e258ff49e0` | `aac839bfaf3461f6c2a5fb0f216a47e04282828b026fc23a537154674330257e` | `2f64dc65a794b42c80be3aeefb34ae65d40600e81b4adb7345fe26b8d6d8e459` |
| 21001–21450 | `b00982e444fbd1d754e260bc2e1ef73f876b2ffd9271cf3c8e981be7541752a7` | `beffca91029511d485c8abd3ff110bf5d4e758bf12b8764d2363db8b1095b602` | `9e350f0d73e0568b168c6a50981183313c8d42276dac8e2b5b9bb905d7a1dc28` |
| 25051–25350 | `94f4798ca7d916a6684c456ad025e650d3158ad55f0f28ba922abf71434ee25f` | `b0665b5f0c014a962dc5cffb3046e1dfec161704a3e73d43fb68d0e8686d5e81` | `52ddfd17e7b077929fb3c506280193b1308588b16e6324dafda0dcfd395c5354` |
| 27301–27540 | `3d0848414d859d61b9c6ea0200d386d8c2804a0f58312fdf6d1933026ba5f590` | `ab9c8487c0103e31886c6cb71af306d9c638131e9a0a0bf26cd6fe027cd9cbe3` | `f2cd731cc80ffacf79027a21ae401cd168fa358980f5b5988a8438b9941b839f` |

The private roof test recomposes all 229,376 RGB555 pixels of frames
21195, 21210, 21225 and 21255 from VRAM, CGRAM, OAM and the previous
scroll registers. It resolves OBJ order before tile priority and
applies saturated BG3 addition to BG1 and BG2. The counts of visible
BG2 pixels are 22,072, 32,346, 34,967 and 32,670. There were zero
differences in the four emulator images. Set `XSHARP_TEST_BEETLE_ROOF`
to the local directory containing `N.png`, `N-{OAM,VRAM,CGRAM}.bin` and
`(N-1)-WRAM.bin` to run the check in `test_x3_beetle_sky.py`.
The C# checks cover the indexed image and controller. This measurement
does not establish complete engine-frame or movie parity.

The indoor window uses the same map at $B000. The first slot remains
in state $06. At rest on the left platform ($1828,$038F) the BG2 scroll
changes from 195 to 180 between 27390 and 27420. Each frame shows
7,892 pixels of BG2 through the opening. The optional
`XSHARP_TEST_BEETLE_WINDOW` check uses the same files as the roof with
BG3 clouds disabled and reproduces both 256 × 224 frames exactly.

## Passing the door before the lift stops

The [normal ride](x3-shaft-lifts.md) crosses after vertical clamping
finishes. Jumping off the moving lift with a short dash jump instead
puts X at (4582,1455) when the door starts at 25112. The top scroll is
1310, the effective bottom scroll is 1308 and the requested limit is
1280. While $1F2A=1 the player stays still. [Camera $00:E2E2](../native-code/x3/x3-camera-scroll.md)
still clamps to the old effective bottom, and $00:E43C contracts the
next bound by two. Scroll Y reaches 1280 on 25127. [Door $01:E19F](../native-code/x3/x3-boss-door.md)
writes only the horizontal pair. The room panel keeps control of that
axis throughout. The separate vertical update runs under the X3 room
hold without enabling ordinary follow or camera triggers.
