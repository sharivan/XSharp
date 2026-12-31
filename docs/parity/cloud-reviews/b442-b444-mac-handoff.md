# B442–B444 · Mac, the carrier and the change of pilot

## Reproduction

The paired captures used X3 USA on BSNESv115+ at 100% speed with output
muted. The [route](../../../tools/parity/linux_x3_mac_handoff.py) writes
the checkpoint selection once on the title dispatcher. It uses controller
input for the stage, two message windows, the handoff and the first steps
as Zero. A second run in paused mode produced identical results for all
2,651 consecutive visits from 3050 through 5700. Both runs reported
zero Waterbox hash mismatches and two X11 BadMatch warnings. The
emulator pixel stream and independent memory samples agreed.

| Stream | SHA-256 |
| --- | --- |
| RGBA | `58df4dcc393c1b07de92e25eec45c7ad40126a45203b9d06f175f89da922140d` |
| WRAM, CGRAM, OAM | `056c3cb649b5de953bc8a4a0be7f963624759a4d078a94f8f80108486fb78bf9` |
| OBJ VRAM | `2675e79b4e5f14c5b704f04fff99a7ac0fb6d4aa9fa04f75134584c411e23fbd` |
| Selected CPU calls | `58377962e1ba75499dd582178270c24fdb5d1f1186a784690d11af70135ee4f1` |
| Effect images in visit order | `65437ba75169e17b034a6e9b331ff1a4c549514d9cc537e64a78a9f54411bfec` |

The hashes compare the two original runs. The game tests use local banks,
real scene actors and a music channel with no device output. They do not
establish rendered-frame or audible-sample parity for the whole stage.

## Observations

* 3575. The fixed record at `$0CC8` retires the shot and starts the
  spark. The position is (4415, 1711) and the pilot attribute is
  `$62`. The effect in `$1858` reads selector 8 from `$3F:DF4D`.
  Its three images each last three visits, even while hidden.
* 4219. The device comes in from (4640, 1600), moves four pixels
  left and one down per visit, and stops moving horizontally on
  crossing the pilot. The final approach reaches (4412, 1679).
  Its attribute is `$2F`. Selector 5 uses images 6 and 7.
* 4358. Attachment hides the meter, retires the spark and restarts
  the hanger at image 0. The ordinary eight-cell sequence shares
  the same clock as the device in the rescue room. After the wait,
  the device follows the captive at a displacement of (0, −32).
* 4589. Both leave the picture. Mac departs 35 visits later.
  `$00:856D` receives `$F6` and `$F1`, in that order. The fade acts
  on the departing source and `$F1` clears the effect voices.
* 4929. The [handoff](../native-code/x3/x3-shared-03ac7c.md) sets
  `$1FFF` to 2 and clears `$1F22`. The integer coordinates written
  by `$03:AC94` and `$03:AC9A` are (4464, 1504). The camera check
  at `$04:B59D` adds 16, retaining the prior fraction. The fall
  advances by 64 subpixels per visit. Terminal velocity is 1408
  subpixels after moving 1472. Contact is recorded at 4971 and
  the first standing visit follows at 4972.
* 4930–4950. `$90` remains 3 during 17 display intervals. The
  three reader grants measured without display preemption are still
  required. `$40` first reads zero in the completed frame at 4949.
  `$50` becomes 2 one visit later to request the [intermediate
  characters](b361-mac-engine.md). The zero-interrupt CPU case
  remains covered separately.
* 5011. `$03:ACF5` retires the fixed slot, then `$08:B972` invokes
  `$00:84BC` with command `$31`. This is 82 visits after entry.

* Camera bounds. The two vertical limits stay at 1536 over the 1,457
  visits from 3555 to 5011. The falling ceiling causes 15 three-pixel
  offsets on alternate visits from 4899 to 4927. The previous harness
  allowed the camera to descend 32 pixels. This shortened the device's
  approach by exactly 32 visits. The tests now start with the measured
  viewport height and check the right-hand limit of 5376 at release.

The test route is relative to the interpreter and controller events.
Manual advancement can change the total duration of the windows.
