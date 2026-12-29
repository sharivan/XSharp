# B187 · Volt Kurageil upper ports and orange volley

**The first different field is the projectile X at allocation.** The compiled
left port launches 24 pixels too far left for index 0, the right port 24 too
far right. The seed angles agree. Keep the angle selection and invert only the
coordinate selection in the Spiral branch of `KurageilShotControl.Start`.
That also corrects a one-pixel Y difference on index 2.

The [CPU and compiled tests](../../../tools/parity/test_x3_volt_upper.py)
extend the [port transfer fixture](../native-kurageil-ports/README.md).
These are two forced player positions in the US stage 11 chamber. Visit
98 is the first choice. No recording frame was attached to R39. Keep
these visit numbers local to this fixture.

## Origin at the first release

At choice the core is (4608,536). The fixed player offsets (−8,−1) and
(0,−1) select upper left and upper right respectively. At visit 165 the
port holds image 11 and changes from substate 2 to 4 with a 48-visit
timer. Three calls to `$3C:BCF4` arrive with Y = 0, 1, 2. Each success
reserves one projectile of ID `$1A`, subtype 2, linked to the port
through `+$3E`. All coordinates below are integer world pixels.

| Port and origin | Index | US allocation | b278f85d Start | Both seeds |
|---|---:|---:|---:|---:|
| Left $0D58 (4571,517) | 0 | 4583,502 | 4559,502 | 3 |
| | 1 | 4591,502 | 4551,502 | 14 |
| | 2 | 4587,509 | 4555,510 | 24 |
| Right $0D98 (4645,517) | 0 | 4633,502 | 4657,502 | 14 |
| | 1 | 4625,502 | 4665,502 | 3 |
| | 2 | 4629,510 | 4661,509 | 24 |

Flipping only port `+$11` bit 6 before visit 165 swaps both the offset
and seed choices. The parent, origin, and shared aim at `$7F:CD91`
stay fixed. Aim is 10 on the left and 22 on the right. Free slots 2,
5 and 6 take the three indices in order. With only slot 7 free, only
index 0 lands. With all eight occupied the three requests still run and
the same 48-visit wait begins.

## Submission versus selected frame

The probe runs `$00:D992` through the actor pass, including the earlier
weapon and projectile passes, and observes each `$02:D636` call.
Only the selected upper attachment submits. Its assembly is `$A0`, its
`+$11` is `$39` on the left or `$79` on the right. These are logical
submissions. Final pixels and clipping are outside this test.

* Visits 98 through 163 submit images 0 through 10 in six-visit runs.
  Image 11 starts at 164. The compiled control agrees through 330.
* The newly allocated projectiles initialize on 166. First submissions
  on 167 are three image-18 calls at the US positions above, in slot
  order, followed by the core and the selected attachment.
* Cooldown begins at 213, closing at 325. Native image 11 still submits
  on 331, then 10 on 332, 9 on 338, continuing every six visits to 0
  on 392. The first omitted attachment is 393.
* The compiled post-Advance frame reaches 10 on 331, then 9 on 337 and
  0 on 391. On 392 the controller already has Port=None. The attachment
  reads that property for visibility and the unshifted Frame for either
  upper port. Check that order in the full renderer separately.

## Reproduce

Run `python -BuP -m unittest -v test_x3_volt_upper` with `tools/parity`
on PYTHONPATH and the pinned local `XSHARP_TEST_ROM_X3`. Set
`XSHARP_TEST_B2_BUILD` to the test assembly directory to compare the
compiled controls. The private b278f85d build excluded
`X3GravityWellLightTests.cs` after CS0103. The test checks assembly,
symbol and source identity, drives the boss with local animation timing
metadata, and passes the same room origins and aim to the shot controller.
It does not require exported graphics or a display.
