# P02 / P04, X3 Frost Shield in the managed Catfish control

ENG-20261231-01, engine `2be5ebaed041f79c030de4468007b8c237e3418b`.
The first unequal field at 3166 is the Y fraction of `$1978`.
`X3WeaponFragment.OnSpawn` imports `$A0` where the recording has `$20`.
The first two pieces are controls. The fourth also has an unequal Y fraction.

## Boundary of the first write

All four `X3FrostFragment` instances enter `ObserveFragment` with
`Alive=false` and the same integer origin, X `$078C` and Y `$0490`.
The camera passed to this call is (553, 128) in host coordinates.
Add (1280, 896) to recover the game coordinates. On this update,
`NativeFrostShield.cs` lines 64–86 rounds the origin down.
`SnesObjectSlotPool.TryAllocate` reads the two fractions from the free
record at offsets +4 and +7. `X3FrostFragment.cs` lines 66–93 applies them
in `X3WeaponFragment.OnSpawn` before `motion.Begin`. The same-frame
guard then returns without `motion.Step`. The owner survives the visit.
No fragment was active at 3165.

The following coordinates are hexadecimal integer and fractional bytes.
The last column gives host minus recorded Y in signed 1/256 pixels.

| Observation | Slot | Both X | Host Y | Recorded Y | Difference |
| ---: | --- | --- | --- | --- | ---: |
| 3166 | $1938 | 078C.00 | 0490.20 | 0490.20 | +0 |
| 3166 | $1958 | 078C.90 | 0490.B0 | 0490.B0 | +0 |
| 3166 | $1978 | 078C.60 | 0490.A0 | 0490.20 | +128 |
| 3166 | $1998 | 078C.00 | 0490.70 | 0490.B0 | -64 |
| 3167 | $1978 | 078B.60 | 048B.D0 | 048B.50 | +128 |
| 3167 | $1998 | 078E.00 | 048C.A0 | 048C.E0 | -64 |
| 3168 | $1978 | 078A.60 | 0487.30 | 0486.B0 | +128 |
| 3168 | $1998 | 0790.00 | 0489.00 | 0489.40 | -64 |

All four Y offsets stay constant through 3190. The first
integer discrepancy is at 3168. Look at the previous owners before
changing the gravity, visibility boundary or release test.

## Previous owners in the host

Each row starts with a new allocation and ends at the first observed
vacancy. Fractions are hexadecimal X/Y. The last pair survives until
the next owner. The change observer samples after the player, before
small effects, at the end of the pass and at the next loop entry.

| Slot | Owner | Allocated | Initial | Vacant | Retained |
| --- | --- | ---: | --- | ---: | --- |
| $1938 | X3SmallExplosionEffect | 2974 | 00/B0 | 2995 | 00/B0 |
| $1938 | CrablasterShellPiece | 3019 | 00/B0 | 3074 | 00/20 |
| $1958 | CrablasterShellPiece | 2904 | 90/60 | 2982 | 90/B0 |
| $1958 | X3GroundDashSpark | 3034 | 90/B0 | 3041 | 90/B0 |
| $1978 | CrablasterShellPiece | 2904 | 60/B0 | 2986 | 60/60 |
| $1978 | X3DashDust | 3036 | 60/60 | 3061 | 60/A0 |
| $1998 | CrablasterShellPiece | 2904 | 00/E0 | 2982 | 00/30 |
| $1998 | X3DashDust | 3040 | 00/30 | 3065 | 00/70 |

In `X3DashDust.AdvanceDust` the 24 increments subtract
`16 × (1 + … + 24) = 4800` subpixels, or `+$40` modulo 256.
Visit 25 kills the dust before adding velocity. The pool writes the
released position in `SnesObjectSlotPool.Release`. The host gives
`$1978` to dust at 3036. The recorded last selector there is `$0B`.
The host gives `$1998` to dust at 3040. Their Y residues are already
different before the next Frost activation.

For the four `CrablasterShellPiece` reservations at each of 3019 and
3140, the host has no fifth reservation in this pool.
`Crablaster.OnExplode` calls `Enemy.OnExplode` after the four pieces.
`Enemy.cs` lines 375–389 calls `BaseEngine.CreateExplosionEffect`.
At `BaseEngine.cs` lines 5651–5685 only the X1 path reserves a small
slot. X3 creates a generic `ExplosionEffect`. The nearby 2974 event
demonstrates a reserved `X3SmallExplosionEffect` at `$1938`.
The [native allocation trace](p02-frost-reuse.md) distinguishes this
earlier occupancy difference from the activation at 3166.
The original allocates `$02/05` at `$1958` on 3019 and at
`$18D8` on 3140 through `$04:D6B9–D6DB`. Other causes of different
occupancy require independent controls.

## Later first-free choice

At 3191 four more pieces appear. The host selects
`$18D8, $18F8, $1918, $19D8`. The recording selects
`$18D8, $1918, $19D8, $19F8`. In the host, `X3GroundDashSpark`
occupies `$18F8` from 3162 until it releases the slot at 3170.
The recording reuses this slot for `$0B/00` on 3187. The two
sets differ on all 67 observations from 3191 through 3257.
The number differs only at 3251, with two in the host and three
in the recording. No retirement in this later set explains 3166.

## Reproduction and limits

The recorded controls originate at pause. The hold profile uses
`fragment-held`, including 37 frozen observations and the last camera
during recovery. The original input line has SHA-256 `d9615dcef2de0bc4ca5d18af453db6be3f33c1e75957fa3889e5b9e443acd05e`
including its final LF. Across 5,503 observations, the slot or full
position comparison differs on 92 consecutive rows, 3166–3257, and the
integer comparison differs on 83. These are counts against the private
X3 USA recording. The controlled .NET fixture omits the full level
renderer. The results cover neither X1 nor X2.

To verify privately, use the [recovery setup](../native-x3-frost-freeze/README.md)
with a trusted .NET 9 output for the revision above, its portable
symbols and the Crablaster and Earth Commander logical metadata.
The control reads the C# literal from that Git revision and checks
21 source documents against the assemblies before invoking
the test host. Here `XSharp` and `XSharp.Enemies.X3` were compiled
from the named revision. The support binaries came from `ce0f310a6`
with matching source documents for the tested paths.

From `tools/parity` run `python -B -m unittest test_x3_frost_piece_managed`.
Set `XSHARP_TEST_X3_FROST_PIECES` to the build directory and supply
`XSHARP_TEST_ROM_X3`, `XSHARP_TEST_X3_CAPTURES` and
`XSHARP_TEST_X3_FROST_INITIAL_WRAM`. To regenerate, run
`python -B managed_x3_frost_piece.py --write`. No capture data or
build artifacts belong in Git.
