# P02 and P04 • How the charged shield holds the firing pose

At 2760 the X3 CPU and `999a448e` both load the firing timer and
consume its first unit. The first numerical difference comes later
in that **same** update. The CPU adds one in the shield pass. The
managed player has already advanced its counter when the shield
becomes a firing source. These are distinct from the [pause and
interrupt timing](../cloud-reviews/p02-frost-complete.md).

## What is comparable

The [charged control](../native-x3-frost-charged/README.md) follows
5,503 observations from 13 to 5515. Its displayed timer is a test
projection. It returns 255 when `Shooting` is false and otherwise
returns 16 minus `shotFrameCounter`. Native $0A28 is the player's
+$50 and $0A47 is +$6F, the selector bias. A negative timer can
skip the countdown. Zero is still an active value until the next
decrement. A separate clear during recoil can leave the selector
unchanged.

The [instrumented version](../native-x3-frost-fragment-camera/README.md)
keeps the prior camera profile. It samples `Shooting`, the private
counter, `HasPlayerFiringPoseSource` and freeze state before player
work, after it and after the later actors. The completed-movement
camera control agrees on those fields throughout.

| Quantity compared over the recording | Different observations | First |
| --- | ---: | ---: |
| Projected timer versus $0A28 | 1141 | 2760 |
| `Shooting` versus $0A28 other than 255 | 56 | 3167 |
| `Shooting` versus zero $0A47 | 88 | 3167 |

There are 1,026 native values between 17 and 254, first at 2842.
The managed counter stays in 0–16 whenever `Shooting` is set. The
projection therefore cannot express those values. One cannot infer
1,141 incorrect images or even 1,141 wrong firing flags. The actual
selector disagreements are 3167–3214, 3591–3592, 4134–4150, 4977–4992
and 5404–5408. The first interval ends at 3182 if $0A28 is used
instead.

## Who writes +$50

The [CPU tests](../../../tools/parity/test_x3_frost_firing_clock.py)
check 185 visits in selected windows. The load has byte A and 16-bit
indices. The countdown and the late shield writes have byte A and
byte indices. D is $09D8 for the player or $10D8 for the charged parent.

| Visits | Player | Shield | Result |
| --- | --- | --- | ---: |
| 168 and 573, ordinary controls | $04:A4B1 loads 16 and $04:A61B decrements | No increment | 15 |
| 2760, 3508, 3819, 5294 | $04:A3D8 loads 16 and $04:A5E0 decrements | $01:BB7A increments | 16 |
| 4573, post-dash | $04:A3D8 loads 16 | $01:BB7A increments | 17 |
| 2841, 2844 | $04:A5E0 decrements | $01:BBF1 increments | 16, 18 |
| 2842–2843, changing action | No decrement | $01:BBF1 increments twice in two visits | 17, 18 |
| 3962 and 4035, health pickup | $04:A5E0 decrements | Held | 15, 24 |
| 3971 and 4044, health release | Held | $01:BBF1 increments | 16, 25 |

The managed source becomes available at the end of the five launch
updates. The player had already set `Shooting` and advanced the
counter from zero to one. On the following visit it sees the source
and resets the counter to zero. Across 1,251 incoming source
observations, every unheld player pass ends with counter zero except
the recoil at 3561. Neither the counter nor `Shooting` changes between
player completion and the end of the actor pass.

See `FireSpecialWithPose` and `AdvanceWeaponFiringPoseClock` in
`XSharp/Engine/Entities/PlayerSpecialWeaponCharge.cs` and
`PlayerFiringPose.cs`, `BaseEngine.HasPlayerFiringPoseSource` in
`XSharp/Engine/PlayerFiringPose.cs`, and `HoldsFiringPose` in
`XSharp/Engine/Entities/Weapons/X3FrostShieldWeapon.cs`.
The [earlier pickup control](../native-x3-catfish-managed-health/README.md)
started close to each hold. This run has no firing-timer seed there.

## Change just one outgoing byte at each exit

Replay five windows a second time from the same incoming wait with
the original controller and scheduler inputs. In each window replace
only the result stored at $0A28 by the indicated late instruction.
Retain register and flag effects of the original instruction. At
the end of the first visit only $0A28 differs in the 8 KiB comparison.
Across all 161 paired visits, player action, position, velocity, HP,
RNG and both complete weapon records agree between CPU branches.

| Window | Actual last shield write | Trial value | Effect on zero selector bias |
| --- | --- | ---: | --- |
| 3166–3215 | $01:BC1B clears 25 to 0 | 16 | Persists 48 visits longer |
| 4976–4993 | $01:BC1B clears 33 to 0 | 16 | Persists 16 visits longer |
| 3561–3593 | $01:BBF1 increments 0 to 1 after recoil | 0 | Ends one visit earlier |
| 4117–4151 | $01:BBF1 increments 32 to 33 | 16 | Ends 17 visits earlier |
| 5385–5409 | $01:BBF1 increments 20 to 21 | 16 | Ends five visits earlier |

The first two exits emit a child. The following player decrement
underflows to 255 in the recording and $04:A5E6 or $04:A624 restores
selector bias 80. The replacements retain the managed duration.
The jump preparation at 3170 leaves the trial value at 13. The
last two exits lose their attachment without a child. At 5402 and
5403 neither counter decrements. The recording retains five while
the trial retains zero. Both are consumed again starting at 5404.

These local controls reduce the projection differences in the 161
visits from 124 to one and the selector differences from 88 to one.
The remaining observation is 3591. `PlayerX3RecoilPresentation.cs`
clears `Shooting` as the airborne recoil exits to `FALL`. The
counter remains 16. The trial CPU still has a zero timer and a zero
selector until 3592. See the [two recoil contacts](../native-x3-frost-recoil/README.md)
for the original countdown.

This isolates late writes and a player transition. It does not
establish a rendering result or prescribe replacing engine state
with a projected byte.

## Reproduction

Use `XSHARP_TEST_ROM_X3` and `XSHARP_TEST_X3_CAPTURES`. For the managed
tests also provide `XSHARP_TEST_X3_FROST_INITIAL_WRAM` and
`XSHARP_TEST_X3_EARTH_MANAGED` as in the camera control. From
`tools/parity` run

```sh
python -B -m unittest -v test_x3_frost_firing_clock
```

The camera and firing tests share the optional old profile when run
in the same process. Nothing is written to the recording or assembly
directory.
