# B195. Charge particles at the wall

The charge object in $0B48 explains the six positions left outside
the selected [five-group projection](b195-kaiser-engine-page.md).
On t182 and t183 it takes three opaque positions from X on each
visit. Those six remain in the earlier counters. This comparison
uses the same two [lift captures](b195-kaiser-engine-trails.md)
and the same accelerated first fight and starting slot history.

## Native evidence

The [observer](../../../tools/parity/test_x3_kaiser_charge_display.py)
checks every OAM transfer from t1 through t185. The first charge
draw is on t21. The next 163 are consecutive and it leaves the list
on t185. The state digest includes integer X and Y, the frame selected
by the group and pose and the palette row. The effect changes from
group 111 to 112 at t82. It is in queue two with OBJ priority two.

VRAM and display samples exist in seven windows during the effect.
They cover t21, t66..70, t102..105, t126..131, t141..144, t150..154
and t174..184. The observer checks the mode, color settings, OAM and
row budget on those 36 displays. The charge wins all 122 positions
shared with the player before applying map priority.

| Final source at a particle position | Count |
| --- | ---: |
| Charge | 729 |
| High foreground | 182 |
| High BG2 | 54 |
| Player health gauge | 81 |
| Total | 1,046 |

Two of the 184 high foreground positions fall behind the gauge on
t176. Slots 0..4 hold that gauge. The final color digest comes from
the native images at the 1,046 positions. It uses one BGR555 word
with an opacity bit per position and zeros elsewhere.

## Standing jump

The first stage test passed the final gauge and display digests in
both package modes. The overlap digest still failed. At t126 X was
already in the first moving jump pose, which shared three pixels
with the charge. The physical command retained the idle pose for that
visit and shared just one. This also exposed an earlier idle timing
error. The walk ends against the wall at t34 with its last image
still visible. The tired row starts at t35 with one tick at $CF53.
The engine was two visits ahead at $CF56 with eight ticks left.

The CPU replay starts at the captured release and compares the
action, timer, pointer, image and firing timer with WRAM for every
visit through t127. It branches at eleven idle ages, once with the
recorded three HP and once with sixteen HP supplied only to the CPU
fixture. All 22 jumps keep the previous image and timer on $06/00.
The first moving visit installs image 23 with three ticks. At t125
the three-HP route reads $CF77, image 0, ten ticks. The healthy
control reads $CEC3, image 2, two ticks. Its firing timer stays at
$FF on the stop. The first implementation repeated the neutral
initialization and left three ticks in the blink on that control.

The correction feeds the side stop through the existing idle hold
and bypasses the extra neutral reload when coming from a walk.
A regular X3 standing jump retains the selected idle image until
launch. Fresh shots, immediate walk jumps and the dedicated dash
and wall requests retain their paths. The [unit and packaged cases](../../../XSharp.Tests/X3StandJumpRequestTests.cs)
check the timer edges and launch.

## Stage control

The [test](../../../XSharp.Tests/DopplerSigmaChargeDisplayTests.cs)
compares the state, submission after X, overlap, raw coverage and
colors, the two high tile maps, the gauge mask and the final colors.
It uses the actual submitted full and empty gauge segments with their
vertical repetition. Run `ChargeParticlesCoverThePlayer` in the
Release test project. Both the original package and its extension
are covered. The projection does not evaluate the full RGB24 image
or the intervals without VRAM. An additional player-only comparison
matched X coverage and colors at t103, t104 and t126 after the fix.
It still found color differences on t20, t21 and t141..143 with
matching coverage. These positions on X are outside the particle
projection.

To regenerate [the digests](b195-kaiser-engine-particles.json), use
the [same private paths](b195-kaiser-engine-trails.md) from
`tools/parity`.

```sh
python -B test_x3_kaiser_charge_display.py --write
python -B -m unittest test_x3_kaiser_charge_display test_x3_kaiser_engine_trails
```
