# X2 power-on task and opening handoff

[`X2BootstrapControl`](../../XSharp.Gameplay.X2/X2BootstrapControl.cs) starts at
the [registered $81D7 task](native-code/x2/x2-boot-scheduler.md) on the X2 USA
NTSC path. On `OpeningReady`, run the first `X2OpeningSequenceControl.Advance`
with `boot.Pad` in the **same** pass. The jump at `$835C` precedes the ordinary
task scan's acknowledgement of `$09CE`.

The [optional power-on clock](x2-bootstrap-clock.md) owns reset, the first
two list workers and display setup through the call at `$CE5B`. The rest of
the sequence accepts service boundaries from its caller.

## Host contract

* Supply actual [normal NMIs](native-code/x2/x2-interrupts.md) with
  `PostNmi` and the decoded port-one sample. The eight-bit interrupt count
  advances even with a pending signal. A later poll replaces the edges.
* `TryRunPass` consumes one available admission. Slot zero cannot re-enter
  while its synchronous service or the graphics worker is still running.
  The scheduler pass count, interrupt count and unmodified gameplay counter
  are distinct. The caller keeps the RNG initialized at `$0D37`.
* [List $20 and list $2C](native-code/x2/x2-service-00afde.md) each issue a
  [slot-six request](native-code/x2/x2-resource-worker.md). At a checkpoint
  observing a new post, `YieldGraphics` preserves the post for the next pass.
  `CompleteGraphics` clears an outstanding signal at the final store.
  The connected clock preserves a later post after that store. The next
  admitted ordinary pass publishes one upload. The [display refresh](native-code/x2/x2-shared-0087fc.md)
  and each explicit one-count wait are separate.
* At `Service`, the caller runs the named operation. `YieldDiagnostic`
  suspends the requester once. `CompleteService` resumes at the normal
  return inside the current pass. The diagnostic is wholly external.
  The [cold marker](native-code/x2/x2-shared-0081df.md) starts at zero,
  is read again after the cold hold and is set before transfer one.
  Port acknowledgement and [request execution](native-code/x2/x2-service-008457.md)
  belong to the caller. A running transfer permits further normal polls.
* The host supplies the [header comparison](native-code/x2/x2-shared-0082b4.md).
  A mismatch adds 30 ordinary visits before queuing the setting. The
  [skip latch](native-code/x2/x2-shared-0084f5.md) folds the **held** bytes
  only after completed ramp steps and copies. The first and last holds
  have no poll. Direction buttons cannot skip. The final ascent retains
  the current level on its first visit, then stops before writing level 31.

## Optional graphics work

[`X2BootstrapGraphics`](../../XSharp.Gameplay.X2/X2BootstrapGraphics.cs)
reuses the [existing cooperative dispatcher and CPU clock](../physics-graphics-scheduler.md).
After a new request, construct one worker from its `GraphicsSource` bytes
and the retained validation word. Call `Advance` with the clock after NMI
service. On a crossing, perform the next NMI service, call `PostNmi`, then
call the same worker's `Advance` again. It handles the requester admission
and worker release itself. The preceding upload count is available **before**
`PostNmi` clears it.

Nominal CPU work before `$812B` uses the following intrinsic master clocks.

| Path | Work | Clocks |
| --- | --- | ---: |
| First list | 110 admission + 278 fresh + 468 list + 702 registration + 360 wait + 1236 empty tail | 3154 |
| Second list | Same, replacing 278 with 430 for byte-index resumption | 3306 |
| Worker still busy | 82 scheduler restart + 110 admission + 430 resume + 54 busy branch + 360 wait + 1236 empty tail | 2272 |

The standalone `X2BootstrapGraphics` worker finishes a decoder checkpoint
when a display edge falls inside it. This bounds its estimate to task
admissions. The [connected clock](x2-bootstrap-clock.md#startup-graphics-interrupts)
instead stops at the instruction that accepts NMI and resumes the remaining
work after RTI. Neither interface exposes register snapshots during a copy.
Both assume normal display mode, clear gates, ordinary OAM and no competing
jobs.

## Display admissions without resource bodies

Use [X2BootstrapDisplayControl](../../XSharp.Gameplay.X2/X2BootstrapDisplayControl.cs)
for the X2 USA NTSC controls from reset through admission at `$CE5B`.
Call `Advance` once per physical input row. The two reset intervals consume
rows without polling. The first normal NMI starts slot zero. At
`AtDiagnostic`, stop with the current post still pending. The exact master
clock remains unavailable because the interrupting instructions inside
the decoder depend on token order.

The [resource inventory](native-resource-streams/x2.json) gives group,
literal, copy and paired-checkpoint counts, plus the terminal token kind.
The work calculation uses only those counts and the existing output sizes.
For each list, the earliest completion allows every `$B2F7` comparison to
match, saving eight clocks per copy. The latest allows none to match. No
retained word, compressed data, controller trace or busy flag enters this
calculation.

| Resource | Groups | Literals | Copies | Paired polls | Final token | Uninterrupted work at mismatch |
| --- | ---: | ---: | ---: | ---: | --- | ---: |
| `$0F` | 126 | 497 | 506 | 60 | Literal | 1,321,442 |
| `$24` | 87 | 497 | 199 | 25 | Copy | 635,778 |

Subtracting refresh leaves 346,884 to 346,888 intrinsic clocks per
display. The [normal NMI planner](../../XSharp.Gameplay.X2/X2NormalNmiWorkPlanner.cs)
bounds handler work over all four even DMA divider phases. Including
vector entry and RTI, service costs 11,914 to 11,922 clocks without an
upload or 33,116 to 33,130 while consuming the first upload. Each worker
retry adds 2,926 scheduler clocks and up to two clocks for a replaced
idle. The decoder already accounts for the interrupted instruction.

A retry requires enough remaining work to guarantee another signal read,
even if the interrupt arrived after BIT. A completed worker must leave
time for the 82-clock stack restart before the next VBlank. A bound that
cannot distinguish the two cases requires the instruction clock. These
two lists meet both conditions. The final visits leave at least 5,758 and
5,994 clocks respectively. This yields four and two worker admissions.
The requester publishes on the following pass. The two waits and the
brightness rise reuse the same setup path as the instruction clock.

## Regression scope

```powershell
dotnet test XSharp.Tests -c Release --filter FullyQualifiedName~X2Bootstrap
```

With `XSHARP_TEST_ROM_X2`, the source test verifies both descriptors and
tests the four- and two-pass occupancies across both field parities, two
poll residues and both validation-word branches. Each request starts at an
assumed display edge following a free-running wait. The second request's
NMI processes the preceding 2560-byte upload. No busy flags drive this test.

With `XSHARP_TEST_X2_OPENING` pointing to the reviewed BSNESv115+ power-on
capture, the test checks the reset stubs and registration, then compares
the control fields through the first opening handoff. It reads inputs from
the BK2. It uses observed service yields and return boundaries, including
the interval with masked normal NMIs. The capture omits the high-WRAM
header and marker, so the cold mismatch path is an explicit assumption.

The full comparison is **timing-assisted** after the diagnostic handoff.
The startup tests predict reset, registration, graphics retirement and
pending palette and fill flags without observing any slot-six checkpoints.
A separate capture test always runs the display-only path through the
diagnostic admission, even when the source image is available.
The comparison excludes initial memory residue, service internals, output
devices, tile data, actor state and complete scene parity. It does not
enable power-on playback in the movie host.
