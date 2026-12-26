# CX4 command 22 and the two window edges

A hit on X3 stage 13 can depend on an older window than the one last submitted to the screen. The player test reads the even pair before the host publishes its current results. The X2 searchlight uses the same device routine for the two display boundaries and a separate heading test for acquisition.

[Page 04](../native-cx4-programs/program.md#page-04) · [Measurements](windows.json) · [Sea Canthller replay](movie.md) · [Probe](../../../tools/parity/native_cx4_windows.py)

## X3 stage 13

Use the [projectile and parent listings](../native-code/x3/x3-pool-f8d8-2d.md). The controlled parent at D=0D18 hex enters `05:9D4C` with substep zero. The initialized projectile at D=1318 hex runs `05:8B2E`. Both use DBR 06, M8/X8. Player Y below 96 in the low byte selects 0A hex, otherwise 0E. Sixty-one more parent visits turn the request into 09 or 0F and set `$1F58`. The projectile observes the grant and sets +02 to 2. Count t0 at the following visit, when it stores the origin and issues its first command.

Keep the camera at (512, 768) and supply the player offsets below in pixels. The player starts at 63 HP. The first clock selects buffer parity. Bit 2 of `$1FD1` changes the drain mask from 7 to 15. At a matching clock the CPU requires left < low X ≤ right. It indexes the bounds by the low byte of player Y. All these trials leave more than one health unit before a hit. The final-unit damage handler is outside this comparison.

| Player offset | First clock | Mask | Growth | Hold | Closing | Width zero | First / last drain | HP lost |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| (36, 50) | 0 | 7 | 0 | 96 | 216 | 264 | 56 / 240 | 24 |
| (36, 50) | 0 | 15 | 0 | 96 | 216 | 264 | 64 / 240 | 12 |
| (64, 180) | 0 | 7 | 0 | 96 | 216 | 264 | 16 / 256 | 31 |
| (64, 180) | 1 | 15 | 0 | 95 | 215 | 263 | 15 / 255 | 16 |

The phase columns give the first visit ending in each substate. Growth increments width on even clock values. Reaching 48 loads 120 hold visits. Closing decrements every visit. The first zero still issues a command. The following cleanup disables the two descriptors, resets both buffer pairs and sets the acknowledgement sign. The parent then leaves substep 4 with a fresh delay 60.

### Why t240 matters

With X=36 and row 50 the old even pair is (35, 107), the odd pair is (38, 106) and the new even pair is (40, 106). HP goes from 40 to 39. Only the old even pair includes X=36. `05:8D88` and `05:8D91` read `$7F:E000,X` and `$7F:E100,X`. The width decrement at `05:8C66` and the window publication at `05:8CBF` follow the drain. A single current rectangle would miss this change.

Selector 09 stores (camera X + 132, camera Y + 100). It copies 100 pairs from rows 200 down through 101. Selector 0F uses 116 for the Y offset and copies rows 0 through 225 in order. Both center the angle at C0 hex and mask each endpoint to a byte. The output goes to E000/E100 on even ticks and E200/E300 on odd ticks in bank 7F.

## X3 opening windows

The [opening flight](../native-code/x3/x3-shared-049672.md) and its [player control](../../../tools/parity/test_x3_intro_flight.py) reach the first [type 0 ID 09 controller](../native-code/x3/x3-pool-f49b-09.md) at t1970 after the READY reference. Right was supplied after release at t1824. Its first command is reached at t1972. The isolated continuation repeats the two setup visits then keeps the initial scroll fixed. Later visits in this experiment are controlled inputs.

D=1518 hex, DBR 06, M8/X8. The foreground scroll is (2816, 1024), the background scroll is (896, 1024), and the source tuple is (1152, 1120). The argument builder uses the background. The first angle becomes 255. Endpoint words are 239 and 271. In this setup the Intro copies source rows 192 down through 97.

| Active visit | Clock | First staged pointer | Second staged pointer | First NMI pointer | Second NMI pointer |
| ---: | ---: | ---: | ---: | ---: | ---: |
| 1 | B5 | E200 | 0000 | E200 | 0000 |
| 2 | B6 | E000 | E100 | E000 | E100 |
| 3 | B7 | E200 | E100 | E200 | E100 |

The first odd copy at `01:E81B` transfers eight bytes. Only the first byte of the second seven-byte descriptor changes. Its pointer word at `$0964` retains zero. The even branch copies all fourteen bytes and publishes E100 hex for the second pointer. The next odd transfer retains that word even as the right-hand data goes to E300. The test runs the actual `7E:2156` descriptor and `7E:2314` copy paths on each of these three visits. The observed NMI words are `$090D` and `$0914`. No pixel effect is inferred.

### Checkpoint 5

The [checkpoint helper](../native-code/x3/x3-shared-08d53f.md) takes two setup visits before the first command. It uses `$09CB` for parity, copies 192 pairs in descending order from row 192 through 1 and replaces both pointer words each time. This probe keeps the starting working X at 511 and the scroll Y at 124. Its anchor is (911, 220). Count only submissions from one. A row is called nonempty when its left byte is no greater than its right byte. This does not test the PPU mask or visible pixels.

The first nonempty device rows appear on submission 55. The copied range first includes one on 66. It becomes empty again on 129, while the full result remains nonempty through 139.

## Device arithmetic

Both program images place command 22 at SNES `02:8444`, file `010444`. With page 02 selected through `$7F4D–4E` the host writes 22 hex to `$7F4F`. The jump reaches `04:00` at `02:8800`, file `010800`. The two cartridges share this page. X1 has no CX4.

| Register | Host port | Use |
| --- | --- | --- |
| R0 | 7F80 | X scroll in pixels, saved in R14 |
| R1 | 7F83 | Y scroll in pixels |
| R2 | 7F86 | X source, shifted left by eight into R12 |
| R3 | 7F89 | Y source. Subtract R1 for the vertical offset |
| R4 / R5 | 7F8C / 7F8F | Low angle bytes for the left and right slopes |
| R6 | 7F92 | Right start bias in subpixels, added to form R13 |

The callers clear the extension byte of each 24-bit register. `02:D9` folds an angle byte in the upper half to 255 minus that byte, then negates the 24-bit tangent. `04:05` and `04:09` shift each signed result right by eight. These two steps are stored in R8 and R9. Both accumulators advance before the first write. Negative sums clamp to zero. Subtract the scroll from the integer parts and clip each endpoint to 0 through 255. If the left position reaches the far boundary, or both lie at or left of the near boundary, `04:94` writes (255, 0).

The height difference h is source minus scroll. C after `04:16` is set when there was no borrow. Several counters end when subtraction first sets N, so an initial value of zero still executes once. The last loop always overwrites rows 223 through 255 with (255, 0).

| h | Advances before output | Leading disabled rows | Body iterations before final overwrite |
| --- | ---: | ---: | ---: |
| Negative | 1 − h | 0 | 224 |
| Zero | 0 | 0 | 225 |
| 1 through 223 | 0 | h + 1 | 225 − h |
| At least 224 | 0 | 224 | 0 |

## Verification

Each of 79 independent controls compares all 512 output bytes in both games. The direct calls reached all 155 page 04 words and both outcomes at 15 of 15 conditional sites across the command entry, lookup and output paths.
The host replay completes the command synchronously. The probes set scroll, clock and player inputs explicitly, intercept the sound driver and exclude rendering, busy timing and a complete stage.

In `windows.json` a direct row records the seven inputs, loop counts in the order advance, prefix, body, tail, the nonempty count and the digest of both pages. Each opening sample gives visit, clock, angle, turn, seven arguments, device and staged counts, first and last staged row, latch, two channel enables, two staged pointers and the two NMI pointers when probed. Hazard samples give visit, phase, half width, hold count, clock, previous even pair, previous odd pair, fresh pair and HP before and after. Digests include every visit.

Configure the private USA X2 and X3 images. Run `python -B tools/parity/native_cx4_windows.py`. Optionally pass `--cx4` with the private data ROM. The default computes the bounded quarter wave independently. Add `--write` to regenerate this report and its hashes.
