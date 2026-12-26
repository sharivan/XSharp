# X2 Overdrive Ostrich opening order

[Body request](../native-code/x2/x2-shared-08e78b.md) ·
[Running actor](../native-code/x2/x2-shared-08f152.md) ·
[Jumping actor](../native-code/x2/x2-shared-08f2c9.md) ·
[Comparison](comparison.json) · [Probe](../../../tools/parity/native_ostrich_runner.py)

The managed controllers deliver the falling body **one actor visit later**
than the ROM with the body in the first slot and two free slots after it.
Both reach (6226,775) with upward rate -768. The difference first appears
on the creation visit. The ordinary ROM scan reaches the new runner immediately.

| Order | Run | Anticipation | Jump | Wait | Signal | Fall |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| ROM | 0 | 89 | 111 | 142 | 172 | 173 |
| Host order | 1 | 91 | 113 | 144 | 174 | 174 |
| Admit jump on transfer | 1 | 90 | 112 | 143 | 173 | 173 |
| Follow the three slots | 0 | 89 | 111 | 142 | 172 | 173 |

## Reproducing the comparison

Use the X2 USA stage-seven placement 99 at (6184,908) and hold the
camera at (6048,792) with the grounded player at (6184,908). The room
and resource gates are ready. Visit zero begins when the primary
requests the runner, after the player lock. The global low clock is
the visit modulo 256. The comparison ends at the handoff, before the
body's first ordinary fall movement.

- The [CPU test](../../../tools/parity/test_x2_bank08_ostrich_runner.py)
  runs `$00:CEE4` through the return of the ordinary type-three scan
  before `$00:CEF1`. It drains queues, intercepts the two room command
  calls and uses the actual relocated Cx4 helper with ready status and
  zero result buffers. Other pools do not advance. There is no pixel,
  audio or hardware timing comparison.
- The [host](../../../XSharp.Bosses.X2/OverdriveOstrich.cs) advances an
  active runner before advancing the body, uses the default child
  admission argument and initializes the runner from the body output.
  The .NET 9 probe checks these call sites and runs the actual
  [runner](../../../XSharp.Bosses.X2/Controllers/OverdriveRunnerControl.cs)
  and [body](../../../XSharp.Bosses.X2/Controllers/OverdriveOstrichControl.cs)
  in this order, omitting unrelated scene callbacks. It does not launch
  the full engine.
- The middle control changes only the admission of the jump actor on
  transfer. The body now starts falling on the ROM visit, although the
  jump cue and publication still arrive one visit later.
- The final control also runs setup immediately on creation and retains
  the signal for the next body read. This reproduces the primary at
  `$0D18`, the runner at `$0D58` and the child at `$0D98`. When the
  child precedes the primary, the primary may read a new signal in the
  same scan. The CPU tests cover both orders.

## Reading the evidence

The host order differs on 91 runner X samples,
32 raw Y samples and 7 visibility flags
over the 174 shared visits. Counts are by field. The
additional host visit ends at the same handoff coordinates. The
slot-order control agrees through retirement except for the inactive
marker. `$00:DB5C` clears the adjacent display and marker bytes while
the managed runner retains flag 128. The host switches away from the
runner once it is inactive.

[Native rows](native.csv) carry the column names. [Managed rows](managed.csv)
prefix the same columns with the case name. Modes 1 through 8 mean setup,
delay, run, transfer, anticipation, jump, wait and finished. Positions use
integer pixels except `y256` in 1/256 pixels. The rates are signed 8.8,
positive upward for `up` and `bodyUp`. The transfer preserves the
departing runner's three-visit trail. Visibility denotes the submitted
role's in-window flag. The marker is byte `+$0F`. The scale is the raw
word, and `command` is the numeric jump request. `signal` and `fall`
are one-visit events. The final dormant coordinates are retained for
inspection.

Run `python -B tools/parity/native_ostrich_runner.py` with
`XSHARP_TEST_ROM_X2` set for the recorded comparison. Add
`--compare-managed` to compile the listed source files using .NET 9.
Use that flag with `--write` to replace the report.
