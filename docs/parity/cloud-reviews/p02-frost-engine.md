# P02 · X3 Frost Shield from sprite lists to the next task

For the first disputed transition, start at `$03:8DAE` (file
`$018DAE`) in task 733. With the observed beam position and both
CX4 pages resident, the XSharp clock predicts the held post at 734.
The first return PC is `$03:8DF0` (file `$018DF0`). To isolate an early
return in the larger replay, compare the arrival at the lists, the
requests that are already pending there and the page state on entry.
The [clock leading into the lists](p02-frost-clock.md) and the
[interrupted slots](p02-frost-list-interrupts.md) give earlier and
later checkpoints.

## What was compared

For this [receipt](p02-frost-engine.json) I used the clock code from
XSharp `999a448e642383ac27becbd99b747a622864db12` under .NET 9. The
control runs `X3TaskReturnClock.ResumeFromSpriteLists` in a temporary
test assembly. All three runs use the same native starting conditions.
Only the CX4 treatment changes.

| Matches among 170 tasks | Both pages resident | Supplied poll counts | Both pages absent |
| --- | ---: | ---: | ---: |
| First stacked PC | 170 | 170 | 130 |
| First stack pointer | 170 | 170 | 163 |
| First vector clock | 170 | 170 | 11 |
| Whether a post was discarded | 170 | 170 | 167 |
| Accepted vector PC, stack and time | 170 | 170 | 2 |
| Next task clock | 170 | 170 | 13 |
| First PC and both clocks | 170 | 170 | 1 |
| Next task counter and stack | 170 | 170 | 170 |
| Current, previous and pressed pad | 170 | 170 | 170 |
| Transfer count and payload size | 170 | 170 | 170 |
| Submission count | 170 | 170 | 170 |
| Both CX4 read counts | 170 | supplied | 0 |

The resident and direct controls agree on the entire returned task,
interrupted record index and next clock for every case. The 1,540 page
reads and 21,038 command reads include the final successful test in
each loop. Subtract one per loop for the busy count. The direct control
uses these counts as inputs, so its agreement on the resulting task
does not independently check the CX4 timing. The absent-page control
starts cold **on every call**. Its list sizes still agree, yet it gets
all three primary checks right only once.

## Timing controls

The cold delta is the predicted next-task clock minus the observed
clock, in SNES master clocks. Transfers and bytes refer to the next
admitted NMI. The first vector can interrupt the task before that NMI.

| Task | First stacked PC | Page, command reads | Submissions | Transfers, bytes | Cold PC | Cold delta |
| ---: | --- | ---: | ---: | ---: | --- | ---: |
| 733 | `$03:8DF0` | 6, 135 | 14 | 8, 1,920 | `$03:8DF0` | +38 |
| 787 | `$03:8FDF` | 7, 152 | 24 | 4, 768 | `$03:8FDF` | -2 |
| 827 | `$00:8131` | 7, 101 | 14 | 9, 2,144 | `$03:8DF0` | +357,184 |
| 828 | `$00:8106` | 5, 118 | 14 | 4, 1,792 | `$00:8106` | +8 |

- At 787 the vector interrupts record zero. Ten cases interrupt a
  live submission. A count alone cannot identify that record.
- Task 827 reaches the clear at `$00:812E`. Its vector stacks
  `$00:8131` with a clear post and admits task 828 immediately. To
  reconstruct the latter, begin at observation 826, execute task
  827 through the saved context at `$00:817F`, compare all 8,192
  bytes and then continue through the clear. Starting directly from
  observation 827 with an idle scheduler would discard that context.
- Across 170 controls the accepted handlers consume 505 transfers
  and 180,096 payload bytes. For each one, check the general
  descriptors against the preceding independent WRAM block and its
  live hash. Count the OAM transfer, the selected palette request,
  general lengths and tile payloads. Exclude four header bytes per
  tile record. These windows have no fill or inline requests.

## Inputs, observations and limits

The two BSNESv115+ modes agree on 4,363 low-WRAM samples, 196 image
pairs and 31,377 CPU callbacks. Among the 196 vectors, 21 hold an
existing post. Each of the 175 admitted tasks reaches the lists.
The last task of each of five windows has no next vector in the
recording interval. Those five are excluded from both numerator
and denominator. The other 170 submit 2,816 sprite records.

A separate 65C816 run reads the previous low-WRAM block and the
recorded controller, executes the handler and continues from
`$00:9987` to the list entry. It checks the stack, upload cursors and
task counters there. The managed clock gets the resulting low WRAM,
tile lengths, measured beam and CPU clock. Its two input arguments
both receive the next movie input. This works here because the input
is unchanged over every held post. All 196 raw inputs independently
match the sampled controller. Future task states are comparison data.

The vector callback at `$7E:2000` comes 94 master clocks after
acceptance, including hardware entry and the long jump. Its stack
pointer is four bytes below the interrupted S. Field parity changes
at V0. The measured clock at entry, a ready port and the initial
cache state are explicit assumptions. This diagnostic does not
establish continuous phase from power-on, actual page residency,
whole-scene rendering or managed gameplay parity.

## Reproduction

Run `python3 -B tools/parity/native_x3_frost_engine.py` for the
public consistency check. For an independent comparison, set
`XSHARP_TEST_ROM_X3` to the headerless USA image and provide all
three paths with the same command.

- `--private DIR` points to the two private runs described in
  [the interrupt check](p02-frost-list-interrupts.md). Both modes
  are revalidated.
- `--reference-dir ROOT` contains the independent `Frost Shield`
  directory with `scene-memory.bin` and `source.bk2`.
- `--assembly-dir BUILD` points at a trusted compatible .NET 9
  build containing `XSharpShared.dll` and `XSharp.dll`. The temporary
  project uses the test assembly name to access internal helpers.
  It needs an installed .NET 9 SDK, no package sources and a
  temporary directory outside Git.

Add `--write` only with a full comparison to refresh the Markdown
and aggregate JSON. No movie, state, WRAM block, image, assembly or
per-frame trace belongs in the repository.
