# Falling bridge sections in X3

The [stage $03 placements](native-code/x3/x3-actor-25.md) at (5008,
1472) and (5264, 1504) request six sections each. The enemy factory
formerly skipped type 3 ID $25. The resource binder lacked the single
pose used by projectile $10.

## Allocation and motion

The invisible owner at $07:E322 requests one section on its first
visit. Each successful call reserves one of eight independent enemy
projectile slots, copies the integer origin, sets Y one pixel higher
and advances the next offset by 32 pixels. The allocator retains the
fractions of the reused slot. A full pool consumes the request. Freeing
a slot later leaves the owner waiting.

The projectile pass precedes the owner's pass. Entry $05:CC42 chooses
one of two waits on the section's first visit. The leading section
requires player integer X strictly past its own. The others wait 48
visits. The transition signals the owner and adds 64/256 to the first
downward step. One visit later the section first submits its image
and replaces two foreground columns. The first and last use maps
$1D6 and $1D1, while the middle sections use $1D2 on both sides.
Each column extends four cells from Y minus 24. The original map
recipe reads the **current** integer Y, including any carry from the
retained fraction.

Each visit tests for a drop of at least 80 integer pixels before
integrating. With a zero starting fraction, visit 25 reaches 81 +
64/256 pixels of drop and visit 26 still integrates through 87 +
192/256. The next dispatch frees the slot. The invisible owner
releases independently on the visit after its last request.

## Support

The two support calls at $05:CCB5 and $05:CCC1 still run during the
invisible waits. The second checks the vehicle's collision box even
when its boarding sensor has different dimensions. If either record
has top support, $04:C07F and $04:C09E add the same integer shift to
both coordinate pairs. A one-pixel gap removes support. The fractions
of the two riders remain independent.

## Verification and limits

The [native tests](../../tools/parity/test_x3_beetle_bridge.py) run the
entries in the original stage layout and the [managed tests](../../XSharp.Tests/X3BeetleBridgeTests.cs)
exercise the activation threshold, all six sections of both events,
loss of a request, retained fractions, the last integration and support
with the pilot or armor. The [local build](../../build/StageEffectResources.targets)
verifies transfer $3D, palette $9A and pose zero of group $40. Only
the source rule and digest are tracked.

```sh
export XSHARP_MUTE_AUDIO=1 XSHARP_TEST_AUDIO_DEVICE=0
(cd tools/parity && python3 -B -m unittest test_x3_beetle_bridge)
dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release --filter 'FullyQualifiedName~BeetleBridge|FullyQualifiedName~TombortChecksRider|FullyQualifiedName~CatfishFloor'
```

No current movie reaches this stage. Continuous camera entry, pool
pressure with other actors, effects of a checkpoint restart, and
the exact displayed overlap with both foreground layers and the
player still require a live reference.
