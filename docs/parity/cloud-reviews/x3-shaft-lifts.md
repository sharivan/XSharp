# X3 USA · Shaft elevators

The stage 01 event 8 ($05/00, 1104,1198) and stage 03 event 70
($19/11, 4432,2464) run [the same routine](../native-code/x3/x3-actor-05.md).
They take one normal object slot each. The event column stays at the
left edge. Initialization adds 48 to X, saves the starting Y and skips
drawing. The cabin has its own culling rules, even above the viewport.

## Contact and travel

* $04:BFAE tests the first box of $06:BCC3, centered 14 pixels below the
  anchor with half-extents 48 and 16. The top is two pixels above the anchor.
  The last accepted horizontal center separation is 54. Standing and dashing
  put the feet at the same level. Only a top response starts the trip.
* $07:9851 tests integer Y before subtracting half a pixel. This produces
  1,021 and 1,985 moves respectively. X receives the next contact correction
  on the next visit. On arrival the engine holds pose 2 for the 40-step
  shake. The 39 displacements alternate −2 and +2 starting upwards.
  X is carried immediately during these displacements. The final (cabin, X)
  integer Y pairs are (685,670) and (1469,1454).
* When the rider falls, a cabin more than 48 pixels above the viewport
  waits 96 updates, moves to the camera top plus 256, then resumes its
  climb or returns to the original landing. The low position fraction
  survives. The upper stop checks object load 2 for deferred release.
* $07:9931 submits the deck in −55…312 horizontally and −32…255
  vertically. The three poses from group $02 use OBJ priority 2, queue
  $0A. Object set 0 in Blast Hornet uses palette 6. Set 6 in Gravity
  Beetle uses palette 4. Both use GFX $00, with different VRAM addresses.

## Controller reference

BizHawk 2.11, BSNESv115+, user-supplied CX4, X3 USA. Controller-only
routes from power-on, resumed from states reached on those routes.
Output muted, normal clock, no skipped frames, fast-forward or turbo.
For each interval we compared the normal run to consecutive paused frame
advances. Hashes cover the button log, memory digest log (WRAM, VRAM,
CGRAM, OAM, APURAM), and full 256 × 224 RGBA frames. The paired runs
test reproducibility. The separate engine tests check controller updates
and graphics independently of emulator lag.

| Frames | Input | Memory | RGBA |
| --- | --- | --- | --- |
| 18451–19350 | `f1b26c00f907edc7cea1a0a49632de6b5d93a23bb1359875c3e3e80ace4d5e0c` | `adc55cb846e05516ca9af65a2b86445508b7409309161a37b5f2c3dcb63bb737` | `ddbdbc4018b9b1ad2d49a8d584294107a49fc5705576ec23e9bbd4d841f19383` |
| 19351–20000 | `7311108a071e9671dcfb819f1baab348d08a0294de207b78a07920d3c3dfcce1` | `60c6298c8c2989f49d0e80a4ed78415d059fb3c0e2d3231aee6dd68966876ab6` | `19799035435e5f4c25349bdf43e8a41d08a02664aa33074c4c3c3f6e79a82ea2` |
| 22951–23700 | `42e0f3b986230112cdf9e43893950b60e2c242d922ec9edf0be6ce4eb8321fe2` | `3a4baa01c27f4023f1a0497230fe1f35f3e3aec60aa7b4449e9f4ced02fd7b2e` | `02971c2d251b5b2e450b670b184b09bd7999add529a7204ddf5ebdd5fcdbc311` |
| 23701–25650 | `b49d6a262404b160bd54f77b78ac0fc04127df95d12199d99e86c47afe0795e9` | `f1c488ff87d3d572b9b64ec4a9cb485a77d2b7a9d685155dd6a7ae844ec7f908` | `baefbd37156880d51d1f75d6cc276dbbfcf913b3e80845e08e84c11ae599671a` |
The first two intervals cover Blast Hornet. The last two cover
Gravity Beetle. In addition to the controller tests, compare the
three assembled OBJ poses from both stages (frames 18546–18548 and
23220–23222) to the six indexed graphics rendered by the engine.
Each comparison resolves tile offsets, OAM order, the source palette
and both end posts on an actor-centered transparent canvas. The
visible deck is 96 pixels wide. The room camera and door timing are
separate from the lift's contact and travel.

In stage 03 the rider reaches integer Y=1470 on frame 25103. The
upper region changes the requested maximum scroll Y from 2304 to 1280.
The viewport reaches Y=1280 on 25151 and the cabin stops shaking on
25171. X reaches the door at 25316. The requested horizontal position
changes on 25408, the camera first moves on 25409, and reaches 4608
on 25525. The door releases on 25619. The camera stays at Y=1280
throughout the crossing, including the change of requested minimum
Y to 1024 on release.
