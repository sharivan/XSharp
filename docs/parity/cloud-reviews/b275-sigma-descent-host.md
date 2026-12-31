# B275, B407 and B409 in the compiled X2 final route

The all-parts route in `12d90e3ea87b48a14846a9298e24379a6834dbf2`
leaves the shaft palette at its first step. The player and camera
Y readings match the CPU for every visit from the crossing at
2048 through the final arena light. The same run also places
Sigma after Zero in the drawing list. During the floor opening
only the upper of the two sources produces explosions.

## Reproduction

Use an existing .NET 9 Release build of `XSharp.Tests` within the
specified revision's source tree. Set `XSHARP_TEST_X2_SHAFT_BUILD`
to its `bin/Release/net9.0` directory and `XSHARP_TEST_ROM_X2` to
the private USA image. From `tools/parity` run
`python -B -m unittest test_x2_sigma_descent_host`. Regenerate
with `python -B managed_x2_sigma_descent.py --write --compare-cpu`.
The extra switch reruns the [native route](b275-sigma-descent.md)
to verify the vertical motion digest and all 442 palette selections.

The probe verifies the assembly and portable symbol pairs,
23 linked or compiled source documents and the stage 5
package SHA-256 `4d2c527cb54284e455d70d9362b759ff1c55204d82a5ed972502bf9a505c0926`.
It uses the existing `PackagedStage` test fixture with original
slots and native camera bounds. The fixture uses memory graphics.
These are simulated ticks and palette reads. Screen pixels and
presentation timing remain open.

As in `X2FinalRouteTests.BothRoutesResolveTheTwoLowerEncounters`,
load variant `X2Final` at checkpoint zero with all three parts.
After 370 idle ticks, set X and the camera to (3410,440) and
(3282,272). Follow with 450 idle ticks. T starts at zero on the
next tick. Hold Right only in Waiting. Give the text HUD Start.
Zero reaches Done on T2307. D1 is the next tick. Hold Right for
D1–54 and leave movement neutral through Fight on D1368. Continue
to give the HUD Start. The probe never adds a palette, effect
or slot. Read all actors and color tables after each tick.

## B275. Align on the second crossing

The initial descent differs in schedule. The managed route
requests graphics set 15 at D318, enters Darken on D319 and
Descent on D320. A second request for 15 occurs at D453.
Both routes reach Y = 2051 with camera Y = 1923 on their
first visit across the second palette marker. X is 3705 in
XSharp and 3703 in the CPU run. The two positions stay inside
the same activation rectangle for 200 visits. On the next
visit both reach Y = 3201. Camera X is 3584. The small pool
has 38 of 40 slots free on D318–783. No palette actor named
`animations/palette-3B.json` appears on D1–1368.

For k = 0–441 from D342 or CPU visit 2490, integer player Y
is `min(3503, 2051 + floor((23k + 1) / 4))`. Camera Y is
`min(3328, player Y − 128)`. SHA-256 over player Y then camera Y
as two little-endian words per visit is the same for both
routes, `1ae77c2d49d19ca00f4f2fa3809592d4f7e14fe41cc8ffbb8da7230a08224df4`. The first landing
in this interval is D595 or CPU visit 2743. This comparison
does not assume identical player X, subpixels, input duration
or identical actor scheduling before the crossing.

The trace checks the foreground and background independently.
For each band it takes the high five bits of the R, G and B
components and packs them in bits 0–4, 5–9 and 10–14. Index zero
of each band is recorded separately. In band 6 it is zero on
the host and `$1400` on the console. The table compares the
remaining 15 entries of band 6, indices 97–111. Each sum adds
their five-bit components. Digests cover all 30 little-endian
bytes. Only the first twelve hex digits are shown.

| D | CPU visit | Player Y | Camera Y | CPU sum | XSharp sum | CPU SHA-256 prefix |
|---:|---:|---:|---:|---:|---:|---|
| 342 | 2490 | 2051 | 1923 | 201 | 201 | `be7c23234e02` |
| 355 | 2503 | 2126 | 1998 | 155 | 201 | `48df7d210dc3` |
| 368 | 2516 | 2200 | 2072 | 128 | 201 | `3a72c80c51e0` |
| 381 | 2529 | 2275 | 2147 | 92 | 201 | `72e32eda34af` |
| 394 | 2542 | 2350 | 2222 | 75 | 201 | `e5351ec86491` |

Both XSharp copies match `be7c23234e021f8db18fddf16644d3eb925d8f675147f776829276ef5bb42f7f`
on every tick D1–1368. The first discrepancy in the 15
entries is **D355**. The missing series matches the dynamic
`$33/3B` allocation failure control in the CPU probe through
its last sample at 2542. The native allocation succeeds in the
ordinary run. XSharp has 38 free slots on
both sides of the transition out of Darken.

The two boss bands provide a positive control. The first color
of each is `$1400` on D320–341, zero on D342–722 and `$1400`
again on D723–783. The other 15 entries in each band match the
expected source hashes from `$05:F134` and `$05:F1D4` including
step zero at setup. Their independent 15-tick interval is intact.

| D | CPU visit | Band 1 sum | Band 5 sum | XSharp band 6 sum |
|---:|---:|---:|---:|---:|
| 723 | 2871 | 75 | 75 | 201 |
| 738 | 2886 | 275 | 122 | 201 |
| 753 | 2901 | 365 | 182 | 201 |
| 768 | 2916 | 476 | 234 | 201 |
| 783 | 2931 | 610 | 304 | 201 |

Check the one-shot creation at the transition out of Darken in
`X2NeoSigma`. Preserve the later paired light calls. The
`PaletteAnimation.AdvanceSequence` implementation already has
a living-player gate and half-open spatial bounds. Verify the
small slot and its initial visit separately when connecting it.

## B407. Check layer insertion during both speeches

All 312 ticks T579–890 and all 426 ticks T1090–1515 report
the actors alive and visible. The probe verifies list membership
through `GetSprites(layer)[Priority]` for every entry.

| Actor | Host slot | Layer and plane | List index | ReleasedQueue | First speech | Second speech |
|---|---|---:|---:|---|---|---|
| Zero | `0DD8` | 0 | 2 | null | 3760, 441 | 3698, 442 |
| Projection | `1318` | 0 | 3 | null | 3784, 431 | 3784, 431 |
| X | — | 1 | 0 | null | 3632, 447 | 3632, 447 |

The [CPU and CX4 probe](b407-zero-sigma-order.md) uses a
different body slot, `$0D18`. Its Zero and Sigma origins agree.
`DrawWorldActors` and `RenderSnesSprites` in `SnesColorComposition.cs`
enumerate the layer in forward order. XSharp would submit Sigma
after Zero in these passes. In the native first speech Zero
wins 130 common opaque points. In the second speech the owners
do not overlap at opaque points. Check the original queue
selectors 2 and 4 at insertion. Update order alone cannot
establish drawing order.

## B409. Account for clock phase and ownership

T2014 is H, the marker. Zero is at (3754,442) and the sampled
clock is `$03`. T2075 is H+61, the transition to Farewell.
Applying the [native masks](b409-zero-floor-bursts.md) to
this clock predicts eight lower emissions on T2019, T2027, T2035, T2043, T2051, T2059, T2067, T2075.
**None occurs**. Every active `X2EnemyExplosion` observed during
T2002–2263 belongs to the upper band. There are at least 35 free
small slots in every post-tick sample.

| T | Since H | Clock | Slot | X, Y | First tick without ownership |
|---:|---:|---|---|---|---:|
| 2027 | 13 | `10` | `1878` | 3688, 453 | 2049 |
| 2043 | 29 | `20` | `1898` | 3736, 437 | 2065 |
| 2059 | 45 | `30` | `1878` | 3736, 437 | 2081 |

Each of the three holds a slot for 22 ticks and follows the
22 native pose indices. On the next tick the effect still
appears as Alive and Visible, with MarkedToRemove true and
the slot released. Count ownership using `Pool.TryGetOwner`.
Counting Alive alone adds a spurious 23rd tick.

The auxiliary `X2FinalEffect` at (3688,437) occupies `$1858`
from H through H+59. It starts with age zero. It is marked
and releases at H+60. The native producer decrements on H
and releases on H+59. The two upper windows both admit three
requests at this phase. Moving the clock low nibble to zero
would include H only on the native path. With low nibble five
the host window instead admits H+59. These two offsets are
mask projections. They were not injected into the running host.

Preserve the H+61 check on the lower path even though the
controller has changed phase. Check the upper producer's first
visit independently. A four-versus-three comparison across
fixtures with different clock phases would conflate two issues.
