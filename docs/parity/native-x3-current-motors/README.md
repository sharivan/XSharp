# X3 stage 04 current motor contacts

In 6 of 6 cases the recorded implementations differ.
The shot centers agree through the first defeat in 6 of 6
cases. The two clocks to compare are the visit that reduces motor HP to zero
and the visit that publishes destruction. Each column after ΔX is a visit
number. A dash means no observation in the window.

| Motor Y | Frog start X | ΔX at SNES hit | SNES box | SNES zero HP | SNES bit | XSharp box | CanHit | XSharp zero HP | Broken | First difference |
|---|---|---|---|---|---|---|---|---|---|---|
| 1120 | 3887 | 25 | 42 | 42 | 43 | 43 | 44 | 44 | 44 | 42 |
| 1120 | 3888 | 25 | 41 | 41 | 42 | 42 | 43 | 43 | 43 | 41 |
| 1120 | 3889 | 25 | 40 | 40 | 41 | 41 | 42 | 42 | 42 | 40 |
| 1184 | 3887 | 25 | 57 | 57 | 58 | 58 | 59 | 59 | 59 | 57 |
| 1184 | 3888 | 24 | 57 | 57 | 58 | 57 | 58 | 58 | 58 | 57 |
| 1184 | 3889 | 23 | 57 | 57 | 58 | 57 | 58 | 58 | 58 | 57 |

## Native route

The [group controller](../native-code/x3/x3-event-0c.md) installs two
15 HP motors at X=4048. The test supplies an underwater Frog and pilot at
Y=1183, loads marker 42 on a leftward column crossing and marker 72 on a
rightward crossing, then holds the camera at (3776,1024). These are separate
admission steps. A checkpoint test also exercises the group in the first
three scene visits at camera X=2304. The comparison starts after boarding
is requested. It maps Dash on visit 1 and Shot on 14 and 46 and runs
`$00:D96E` up to `$00:DA30` with drained queues between passes.

Both [volleys](../native-code/x3/x3-pool-f7a8-24.md) include near and far
shots. The two observed hits come from the far slots `$1118` and `$1158`.
The native box column projects center separations |ΔX|≤25 and |ΔY|≤37
on integer coordinates from the original descriptors. The actual damage
path reaches `$04:CEDC` and `$04:CF0E`. Response row 12 column 36 yields
16 against 15 HP. The receiver takes phase 4 on this pass, then writes
its bit at `$07:BA80` on the next pass before `$39:BB61`. Once both bits
are set, the current controller releases its link. Each receiver requests
104 bytes of foreground work four visits after its own bit. Omitting either
pulse leaves that half active. The comparison counts only the bit for
the selected motor, independently of the lifetime of the other half.

## Managed controls

The historical fixture used code assemblies from `62966228` with a test
host and blank poses. It launches the far `X3RideArmorShot` from the
corresponding Frog pose at X=start+19 and Y=1152 for the upper motor, or
X=start+64 and Y=1163 for the lower. Each replay has one `Breakable` in
the partition. The native test checks exported stage 04 properties including
the bounds, 15 HP, bit, Frog damage rule and delayed patch output. In the
fixture the target has just that weapon rule. The game and stage selectors
are supplied, with an inert level and audio host. Touch checks execute via
`PreThink`, `DoFrame` and `PostThink` for the shot then the motor. No hit
callback or damage result is supplied. Shot visits stop after damage.
The motor can still receive visits until marked for removal.

The historical `Box.IsOverlaping` check excluded exact edge contact after
flooring. A displacement of 25 therefore still missed at the upper motor.
The box column samples `IntersectsHitboxes` after movement. `CanHit` is
read before each shot visit. The historical touch pass ran before the
displacement and `Broken` was emitted during damage. Recheck all three
events independently on newer builds. The motor's general behavior,
deferred output processing, other actors, level traversal, frame scheduling,
audio and video are outside the managed comparison.

## Reproduction

The 144 paired rows compare HP and the destruction bit against
`Broken` count. The first difference also includes X and Y in 1/256 pixel
units for 120 rows through the earlier zero HP visit in each pair.
Released slots and retained projectile coordinates are excluded afterward.
The two box columns describe geometry and are diagnostics only.

* [Native rows](native.csv) use `case, visit, xQ8, yQ8, shotPhase, hp, targetPhase, targetStep, signal, wait, link`.
* [Managed rows](managed.csv) use `case, visit, xQ8, yQ8, shotVisit, canHitBefore, intersectsAfter, hpAfterShot, hpAfterMotor, broken, marked`.
* [Outcomes](comparison.json) include the revision, recorded source hashes,
  first differences and the individual fields that differ.

Run `python -B tools/parity/native_x3_current_motors.py` with the private
X3 image configured to replay the CPU side against the historical managed
capture. Add `--compare-managed` for a fresh isolated .NET run. Use
`--compare-managed --write` only for an intentional new baseline.
`test_native_x3_current_motors.py` rebuilds the report from numeric rows
alone. `test_x3_current_motors.py` verifies original actor order, linked
slots, button controls and both patch requests with the image.
