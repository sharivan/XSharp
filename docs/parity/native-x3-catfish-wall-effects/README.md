# P04 • Who owns small effect $10 in Catfish

The six recordings have 148 admissions on 143 transitions, with 2,544
occupied slot observations. The [movie test](../../../tools/parity/test_x3_catfish_wall_effects.py)
locates each vacant-to-active edge, executes the complete task over that
edge and checks all 8,192 low-WRAM bytes. An instruction hook records the
ID store, source D and argument stores. After the admission, a second CPU
probe carries all 32 effect bytes through retirement. The later passes
receive the camera, logic and scan gates plus parent coordinates for the
single linked shield effect.

| ID store | Source | Argument | Group and first cursor | Admissions | Occupied |
| --- | --- | --- | --- | ---: | ---: |
| $04:B606 | Wall kick | $0E | $17, $AA1B | 35 | 105 |
| $04:B3F3 | Wall slide | $0D | $17, $A98E | 55 | 1,375 |
| $04:F776 | Head Gunner projectile $0B | Unwritten | $17, $A98E | 20 | 502 |
| $01:ABEE | Weapon $0E | $0B | $13, $8DB0 | 25 | 375 |
| $01:C058 | Weapon $17 | $0B | $13, $8DB0 | 12 | 180 |
| $01:BD75 | Frost Shield $21 | $00 | $10, $8D14 | 1 | 7 |

## Why the first cursor is ambiguous

At $04:B3F3 the [slide](../native-code/x3/x3-shared-04b162.md)
request still has +$01 zero. The effect initialization consumes +$0B
at $02:F26B and does not submit on this pass. The request at $04:F776
already has +$01 set and +$02 equal to $10. This [projectile trail](../native-code/x3/x3-shared-04f66f.md)
moves up 80 subpixels on the very first effect pass. Its +$0B retains
$00, $20, $05 or $01 in 14, 3, 2 and 1 admissions respectively. An ID,
cursor and zero argument can coincide on the first observation even
though only one path moved.

Begin supplies all 20 trails, each with 24 active visits. Their 22 held
observations account for the other 22 occupied samples. Heart Tank at
73 and Tornado Fang at 864, 868 and 52 later transitions supply the
55 stationary requests. The [kick path](../native-code/x3/x3-service-04ca52.md)
fires on the phase-zero visit, consuming the saved side and height.
It accounts for 11 flashes in Begin, 14 in Climb, two in Heart Tank,
seven in Neons and one in Tornado Fang. The Frost Shield effect at
5024 follows the integer words in weapon slot $1118.

## A separate managed difference at the left edge

The [ROM controls](../../../tools/parity/test_x3_wall_effect_dispatch.py)
include a one-pixel camera step. After the stationary record has initialized,
the first update sees relative X of −32 and sets +$0E to $81. At −33,
$02:D658 clears +$0E. The header stays $0101 and the effect keeps aging.
On returning to −32, +$0E becomes $81 again. The record releases on
update 25, after the terminal marker at update 24.

The [managed control](../../../tools/parity/test_x3_wall_managed_margin.py)
uses the no-display `LadderGapPhysicsTests` fixture at XSharp `999a448e`.
It places the emitted dust at −32 relative to the fixture camera. Keeping
the camera fixed releases slot zero at update 25. Moving the camera one
pixel on update two makes `X3WallSlideDust.AdvanceDust` mark the entity
for removal and immediately free slot zero. This isolates the lifetime
difference at the left edge. No captured wall-dust lifetime crosses that
edge. The check does not attribute a movie divergence to this case.

## Running the checks

Set `XSHARP_TEST_ROM_X3` for the USA ROM, `XSHARP_TEST_X3_CAPTURES`
for the private Catfish scene root and `XSHARP_TEST_X3_WALL_MANAGED`
for an existing trusted .NET 9 test build directory with `XSharp.Tests.dll`,
`XSharp.dll`, `XSharpShared.dll` and their dependencies at `999a448e`.
The managed check also needs the local .NET 9 SDK. Missing inputs skip
their respective checks independently.

```sh
PYTHONPATH=tools/parity python3 -B -m unittest test_x3_wall_effect_dispatch \
  test_x3_catfish_wall_effects test_x3_wall_managed_margin
```
