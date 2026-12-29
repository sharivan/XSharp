# Airport platforms, gate and alternate boarding route

A16 and A17 in stage 05 of X1 USA v1.0. Run the optional CPU check from the
repository root with the approved local image in `XSHARP_TEST_ROM_X1`.

```sh
python tools/parity/test_x1_airport_route.py --replay
```

The quick checks in `test_x1_airport_rearm.py`, `test_x1_boarding_overlap.py`
and `test_x1_boarding_camera.py` isolate contact, timing, camera clipping and
respawn rules. The longer check starts at checkpoint
one, runs READY and uses the reset seed store at $80:8077. Visit 175 is the
first controlled input. The player begins at (3440,0) with 16 HP and the
camera at (3312,0). The paths below share one computed prefix. No save state
or external recording is required.

## Three consecutive landings

An earlier pickup explains a difference between the first drop and the next
two. Marker 63 claims $1628 at visit 500. The actor lands at Y 184 with
fraction $DC and leaves that fraction in the slot when it retires. The
scanner replaces the integer Y on the next claim. All three supports
accelerate by 64 subpixels per visit.

| Marker | Slot | X | First Y and fraction | Claim | Top | Jump | First fall | Release |
|---|---|---:|---|---:|---:|---:|---:|---:|
| 94 | $1628 | 5440 | 288 + $DC/256 | 1858 | 1934 | 1945 | 1952 | 1981 |
| 95 | $1658 | 5504 | 272 | 1901 | 1983 | 1999 | 2001 | 2030 |
| 96 | $1688 | 5584 | 272 | 1945 | 2041 | 2052 | 2059 | 2088 |

Each contact is still phase two. The next visit sets phase four and delay
16. Sixteen decrements precede the first displacement. After n falling steps
the total Y gain is 32n(n+1) subpixels. At step 30 the integer positions
relative to the camera top are 290, 289 and 290. All three linked markers
return to zero through $82:8394.

Row 97 is already present by visit 1988. Its original placement (5632,208)
is replaced with (6208,352). The player reaches X 5712 on visit 2130.
The next visit sets $1F45 to two. A later scan at 2140 puts row 96 in
$1628 with the first support's residual $1C. On 2141 the player is to
its right. The word pull at $87:EEBB drops the local return and the tail
call rearms the marker before any rider test.

## Turning back and taking the supports again

In a separate continuation of visit 1875 the player jumps immediately
and lands on the first support at 1928. Pressing left and jump on 1929
starts motion on 1930 and leads to the wall near X 5358. During
the wall jump the first support leaves the lower margin on 1976, the 31st falling step. This
time the remaining fraction is $DC. The untouched second support leaves
the right margin on 2022. The actor runs before scrolling. Visit 2021
uses camera X 5185 and still keeps the support at a distance of 319.
Visit 2022 uses X 5183 and rejects it at 321. Both markers are
available again.

At visit 2045 the player is at (5276,207) and the camera at (5148,79).
Heading east, the scanner claims rows 94 and 95 again at 2070 and 2113.
The player lands on them at 2146 and 2195 and each arms its 16-visit
delay on the next call. The scanner also claims row 96 at 2157.
Checkpoint one and 13 HP persist throughout this branch.

## Takeoff on the first falling step

Delay the first jump until visit 1952. Both branches have the rider latch
from visit 1951 and the support advances from 288 + $DC/256 to 289 + $1C/256.

| Input on 1952 | Player Y before the support | Upward rate | Y after $84:AB9F | New rider byte |
|---|---:|---:|---:|---:|
| Right | 265 | 0 | 266 | 1 |
| Right and jump | 260 | $0513 | 261 | 0 |

Even during takeoff the support applies its integer displacement first.
The test for the next contact comes later. On the next visit the jumping
player is at Y 256 and receives no carry. The controlled checks vary the
two player contact bytes and the sign of the rate independently.

## Two routes to the same deck

Both paths reach visit 2650 at (6349,239), camera (6221,111), with nine HP.
The four contacts occurred on visits 688, 1057, 2330 and 2442. Both paths
avoid the two pickups at the east end.

| Path | Scheduler visit | CPU result |
|---|---:|---|
| Lower | 2700 | X reaches (6398,351) to the right of the pickups. |
| Lower | 2790 | X returns to (6303,351) under the upper passage. |
| Lower | 2828 | X reaches (6249,354). The deck selects checkpoint two without the gate action. |
| Gate | 2745 | Marker 99 returns in $1688. |
| Gate | 2835 | X reaches (6138,239). The gate holds the player and preserves the deck. |
| Gate | 2887 | A second opening write starts the leftward crossing. |
| Gate | 2962 | After 75 steps of 116 subpixels, X reaches 6104 + $C0/256 and closure starts. |
| Gate | 3046 | The gate restores $FE88, clears its local record and leaves the marker claimed. |
| Gate | 3070–3110 | The ladder takes X from Y 239 to 303 at X 6088. |
| Gate | 3201 | Contact at (6212,356) corrects the player to Y 354 and selects checkpoint two. |

Number the deck's capture zero in each route. On 16 the rider is at
Y 339 and the deck switches from rectangle $D29C to $D2A0. On 17,
$82:D86C corrects the rider to 338 before $82:C726 applies the deck
movement, ending at Y 337. The lower route also narrows the X offset from
41 to 35 across visits 77 to 79. The upper route retains an offset of
four. On 227 the deck reaches (6048,221). The two players stand at
(6083,207) and (6052,207), respectively.

Commands 10 through 20 issue every six visits from 290 to 350. On 410
the actor requests group seven. An unconsumed job keeps $0040 nonzero.
The next three calls still reach the wait and cannot request Storm Eagle.

The independent continuation gives the caller an available job slot
before call 411. All following times depend on that choice.

| Since capture | Observation on both routes |
|---:|---|
| 411 | $87:C200 obtains $0EA8. The new $52 entry runs in the same visit. |
| 412 | Boarding record $0E68 is released. The player remains in action $46. |
| 470 | The sixtieth boss visit finishes the delay. The previous slot coordinates are still (6190,178). |
| 471 | The boss appears in the record at (6192,47), then descends to Y 196. |
| 669–731 | $87:D95C adds one HP every second visit, reaching 32. |
| 731 | The requested horizontal limits change to 5632 and 6144 with 30 visits left on the hold. |
| 761 | $84:9FFE releases player control with nine HP. |
| 762 | The boss reaches the weapon test at $87:D9B7. |

The checks record the two external calls at $87:D884 and $87:D989 by
their entry and return only. They supply no response or device timing.

## Comparison with XSharp

The reference is `999a448e642383ac27becbd99b747a622864db12`.
The [managed controls](../native-field-controls/README.md) document the
independent checks against a matching local build.

* `XSharp.Objects.X1/X1FallingPlatform.cs` line 85 requires nonnegative
  managed Y velocity for carry. At the measured jump the SNES upward
  rate corresponds to a negative managed Y velocity. The native integer
  displacement is still applied.
* `XSharp.Bosses.X1/EagleBoarding.cs` lines 121 through 124 add only the
  route velocity to the held player. `XSharp.Tests/X1AirportRoutesTests.cs`
  line 270 expects a 13-pixel gap after folding. The CPU obtains a gap of
  14 pixels from the first moving step. The independent centered case in
  `test_x1_boarding_overlap.py` sees the same gap.

For the isolated .NET 9 checks the actor sources and relevant dependencies
were matched to the revision and to the build's portable symbols. The
fixture uses `CommonEnemyIntegrationTests`, X1Strict player and buster
profiles and the headless actor tick.

For takeoff, start the support in phase four with no delay, downward
contact, Y 288 + $DC/256 and player Y 260 + $BC/256. With managed rate
−1299/256 the player stays at that Y. At zero and +64/256 the player
reaches 261 + $BC/256. Each check stops at the presentation read on
line 99 after the displacement. A separate collision edge case on line
111 also differs. When the two integer centers both equal 283 the SNES
takes the upper path and corrects Y 284 to 276. The managed comparison
selects the underside and retains 284. At 283 and 285 starting Y the
respective results agree at 275 and 285.

For boarding, start with the player held at Y 339, step `Moving`,
segment zero, delay 64 and the deck at (6208,352). In all three samples
with X 6208, 6212 and 6249 the managed player reaches Y 338 at 17 and
208 at 227. The actor alone preserves its horizontal offset throughout.
The lower approach's six-pixel difference in horizontal offset on the
SNES occurs after the actor, during camera clipping. $80:E115 writes
6247, 6245 and 6243, each 248 pixels to the right of the camera left
edge. The movement at $82:C71A preserves integer X on those calls.

A separate comparison includes `Camera.PostThink`. Use X1Strict player
physics, focus on the held player and set the previous left and right
limits to 5584 and 6400. With initial camera left 6084 or 6121 and top
243, call `EagleRoom.SetBounds` for 5984 on both sides. Run the camera
for visit 16, then tick the held player, deck and camera in that order.

| Arrival at visit 227 | X1 CPU | Managed with camera | Managed with measured first limits |
|---|---:|---:|---:|
| Upper | (6052,207) | (6052,208) | (6052,208) |
| Lower | (6083,207) | (6072,208) | (6083,208) |

In `XSharp/Engine/Entities/Camera.cs` lines 732 through 736 neither
one-sided branch applies to this pair with zero focus offset. On 16
both active limits become 5984. The managed origin is 6076 or 6113.
The lower route reaches X 6232 by 33, losing 17 pixels before the deck
starts moving left. Leaving the initial active pair unset gives the
same result. The control in the last column instead starts visit 17
with the measured camera left unchanged and active limits 5984 and
6082 or 6119. This restores both horizontal results. The extra pixel
in Y persists. These checks isolate actors and the camera. They omit
other work in a full managed update.

## Scope

This is a sequence of bounded CPU windows. It keeps the player, scanner,
records, foreground, random state and camera from previous visits.
Controller input and work-list consumption follow the stage harness.
After READY the approach uses no player, actor, HP, terrain or camera
overrides. The separately labelled idle-job control changes only the
external availability condition.

The player action, fall, hit and allocation windows use the boundaries from
`test_x1_sky_claw_capture.py` and `test_x1_cave_path.py`. The four contacts
cannot set the high bit of the omitted contact counter. The drop path
checks only the sign of the bounded effect counter at $82:E416.

On the gate route the restoration prefix stops before the external read
at $84:9FBF. The independent caller suffix receives no external value.
The checkpoint byte is unknown from that boundary until the deck writes
two at $87:C0E3. Any intervening CPU read of that byte through any WRAM
alias fails the test. The lower route avoids this boundary.

The probe checks the actual stack pulls when the support or gate discards
a local return or the output list reaches capacity. It removes the matching
call records only from the probe's bookkeeping. No concurrent jobs, device
responses, interrupts, presentation or elapsed hardware time are inferred.
