# X3 floor conveyors in Blast Hornet

## Selection

The transport is a floor response. There is no loop that moves every entity
inside a rectangle. The [terrain entry](../native-code/x3/x3-service-04c0f7.md)
at $04:C0F7 resolves motion against a descriptor. A floor visit tries its
center and then the left and right edges in order. The first accepted
sample dispatches through $04:C553. There is no enemy ID test in the
[flat belt handlers](../native-code/x3/x3-terrain-motion.md).

| Caller | When a belt can act |
| --- | --- |
| Player | When supported, after movement. The belt can carry idle X or add to a walk or dash. |
| [Notor Banger](../native-code/x3/x3-actor-notor-banger.md), $08 | $07:89D4 checks at rest, $07:8940 during motion. $07:88A8 jumps directly to shell creation and skips support on that visit. |
| [Recovery pickup](../native-code/x3/x3-shared-01d6cc.md) | $01:D61D runs the same terrain service. XSharp already handled this through the shared recovery path. |
| [Ride armor](../native-code/x3/x3-shared-03a39e.md) | $03:94F0 resolves terrain before $03:94F8 copies the integer position to the rider. Never push the rider a second time. |
| Projectile | $04:EAF0 reaches $04:C0F7 for the Notor shell. The controller may destroy the shot on impact. |
| [Head Gunner](../native-code/x3/x3-actor-head-gunner.md), $18 | $07:C51F through $07:C540 perform hit tests, animation and player contact. No floor response on that stationary path. |

An overhead strike or a side contact alone does not deliver the push.
Code $37 goes to $04:C938 and code $38 goes to $04:C92A. They correct
Y first, then add −128 or +128 to the 8.8 X position with carry into
the high byte. Stored movement speed stays unchanged. $04:C954 repeats
$04:C1E5 against the saved integer X, including after a fractional carry.

The [half slopes](../native-code/x3/x3-shared-04c627.md) give ±288
subpixels and $04:C719 through $04:C7FE give ±256 on quarter slopes
when bit 6 is set. $04:C7FF samples above a $39/$3A slope base. Only
the center redispatches to the upper slope. A corner uses the original
base's bit 6 and direction at $04:C87D. The synthetic tests distinguish
these cases. The [placed X3 maps](../native-materials/x3.md) in this
investigation use flat belts. The [X1](../native-code/x1/x1-terrain-motion.md)
and [X2](../native-code/x2/x2-shared-08d432.md) flat handlers also add
half a pixel. Their callers are game-specific.

## Side samples and control cases

For movement and post-belt wall correction $04:C20E loads descriptor
byte 6. Hotareeca's $06:C8E0 record has a center offset of −8.
After (104,100) moves to (103.25,99.25), $04:C1E5 samples the west
edge at X=63 and Y=91, 51 and 131. A single block covering Y=96–111
misses all three. The prior managed test expected contact on that row.
The cartridge probe at $04:C0F7 leaves X=103.25 there, and corrects
to 104.25 with flag 2 for rows beginning at 80, 48 and 128. The four
variants independently check body contact after movement.

## Controller recording

BizHawk 2.11, BSNESv115+, X3 USA, 256 × 224, muted. A controller-only
visit from power-on reached the shaft, then moved from its exit toward
the two belts. From update 20700, approach X=1928 while Y < 980 and
X=2024 thereafter, with a two-pixel dead zone. Hold dash when farther
than 42 pixels and the displayed update modulo 36 is below 29.
Normal speed at 100% and paused advances agreed on all 450 inputs,
full RGBA frames and each WRAM, VRAM, CGRAM, OAM and APURAM row.

| Updates | Controller SHA-256 | Domain rows SHA-256 | Raw RGBA SHA-256 |
| --- | --- | --- | --- |
| 20701–21150 | `36d076a5d348f6b2f235fbe027374665b6981906935fdbab9b399c6f32aef4be` | `3edac7837fb69a1477d9dd238622f42a75d6a45e4afb7001f0c29a432163497a` | `374acbc0b0a28426be5cc4ea556d21958c3950e6280d23dfb677b61a54553c5d` |

| Slot | Window | Support | Moving visits | Shot releases |
| --- | --- | --- | ---: | --- |
| $0DD8 | 20809–21150 | $38 at Y=1055 | 335 right | 20850, 20874, 20898, 21048, 21071, 21095 |
| $0E58 | 20851–21150 | $37 at Y=927 | 293 left | 20893, 20916, 20940, 21102, 21125, 21149 |

Both actors kept zero X and Y speeds. Both repeated update 20858 with
the logic counter held. All 12 other pauses spawned a shell in state
zero. The first nine across the two rows use offsets (±16,−25), the
last three in the second row use (0,−30). Slot $0D98 with the same ID
remained inactive at (2224,1056). X moved by exactly the belt term
on 56 idle updates and by speed plus the belt on 108 walk and 79 dash
updates with unambiguous speed words.

## Reproduction

Run `dotnet test XSharp.Tests -c Release --filter 'FullyQualifiedName~Conveyor|FullyQualifiedName~NotorBanger'`.
Set `XSHARP_TEST_ROM_X3` to the USA image for the 14 terrain cases.
For the recorded visits set `XSHARP_TEST_HORNET_CONVEYORS` to the private
directory of per-frame WRAM files and run
`python -m unittest tools.parity.test_x3_conveyors`.
The recording directly covers the two cannons, an offscreen slot and X.
The other cases have source and managed checks. This does not certify
all actor controllers, unusual non-slope stacks or a whole movie.
