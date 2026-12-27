# X2 opening work and scheduler boundaries

[The scheduler](../../XSharp.Gameplay.X2/X2OpeningScheduler.cs) links
[the first point](x2-opening-sequence.md), [menu](x2-opening-menu.md) and
[continuation grid](x2-continuation-grid.md) for the X2 USA opening.
It leaves the movie host unchanged. Gameplay code receives bounded
resource requests and a live clock. The image reader lives in the tests.

## Ownership

At the [bootstrap handoff](x2-bootstrap-control.md), construct the
scheduler in the already admitted `$835C` pass. Supply the latest
`X2OpeningPad`, the caller's RNG and `SnesNtscCpuClock`, a list reader
and the retained `$7F:D000` comparison word. The default timing path
requires an absolute BSNES NTSC clock. A caller checking a relative
clock can explicitly vary the number of automatic-read polling loops.

Call `AdvanceField` once per display edge while `Boundary` is `Field`.
A masked field retains the old pad. A normal-mode NMI with `$09CE`
already posted reads the pad again without reentering the ordinary
requester. An active graphics worker separately checks for a post at
its next cooperative boundary. `Admissions` includes the initial pass.
`Nmis` counts only interrupts serviced by this component.

| Boundary | Action by the owner |
| --- | --- |
| `PointCommand` | Complete the `$8908` actor request and `$8910` selector `$25` service. Use `ResumePointCommand` with the latest pad and a fresh [point loader](x2-opening-point.md). Its `$A1F0` entry shares the returning pass. |
| `ChoiceCleanup` | Account for the actual `$91BC..91D2` actor and finalizer work in the choice-one pass on the same clock. Call `ResumeChoiceCleanup` at `$91F5`. |
| `GridCommand` | Finish the `$EE2A` selector `$1E` service. Pass the latest pad and the sixteen UI cells to `ResumeGridCommand` at `$EE33`. |
| `PortPoll` | Supply the current receiver comparison to `ReplyToPort`. Read `PortSelector` and `PortPoll` before each reply. |
| `GridReady` | Take the live `Grid` at its first active wait, along with the pad and pending palette request. |
| `OtherChoice`, `Timeout` or `NextScene` | Another route owns the task. There is no automatic continuation-grid fallback. |

The two [port services](native-code/x2/x2-service-008457.md) involve
receiver acknowledgements. Owners can handle a whole command externally
or call `StartPortRequest` at `$890E` or `$EE28` to clock the
[selector walk](../../XSharp.Gameplay.X2/X2OpeningPortRequest.cs).
The latter uses only [transfer lengths](native-port-transfers/x2.md)
and selector order. Each reply runs to the next comparison or display
edge. A gated NMI still polls the pad. The original command boundary
returns on completion. No missing reply implies success. During ordinary
scene visits supply the actor-produced `$1F36` signal if it changes.

| Entry | Dependency order | Primary | Minimum intrinsic clocks |
| --- | --- | --- | --- |
| `$890E` | `$4D $50 $53 $56` | `$25` | 4,064,310 |
| `$EE28` | `$4D $4F $53 $55` | `$1E` | 4,257,768 |

The minima assume immediate success on every comparison. They exclude
refresh, interrupts and receiving-device waits. They cannot determine
port timing or the following pass's field number.

## Reviewed work

* [The work clock](../../XSharp.Gameplay.X2/X2OpeningWorkClock.cs)
  counts intrinsic slow-LoROM work and lets the NTSC clock account for
  refresh, including an odd field's short line. The [setup pair](native-code/x2/x2-shared-0087af.md),
  [actor clear](native-code/x2/x2-shared-00859d.md),
  [refresh](native-code/x2/x2-shared-0087fc.md) and
  [large clears](native-code/x2/x2-shared-0092f2.md) use their own loop
  lengths. A crossing during the long clears charges the gated NMI. The
  two modified copies and plain fill in [the menu transfer](native-code/x2/x2-shared-009248.md)
  disable the normal NMI until `$92B1`. Rewinding `$A4` removes the list
  `$28` upload before list `$78` starts in the same ordinary admission.
* [The worker](../../XSharp.Gameplay.X2/X2OpeningListWorker.cs) shares
  the bootstrap's `X2GraphicsDecodeDispatcher`. It handles a
  [single resource with one final transfer](native-code/x2/x2-service-00afde.md)
  and empty slots one through five. Decoder work depends on the compressed
  input. A final copy can discard a late post. `Publish` counts the
  `$AFDA..B03A` return path with no indirect page crossing. The worker
  sizes the actual transfer separately from the decompression output.
* [Choice one](native-code/x2/x2-shared-0084ef.md) clears the player
  block and resets the work range. [Grid initialization](native-code/x2/x2-shared-00edd8.md)
  clears that range again before the command. Each list returns through
  its own wait before the next request or first presentation.
* `InitializeGridCells` applies only the grid part of the
  [header decision](native-code/x2/x2-shared-00e56b.md). On a mismatch
  the 27-byte default copy covers `$7E:FFC0..FFDA`. Indices 11 through
  26 at `$06:F204..F213` are all zero in the reviewed image. On a match
  the retained buffer survives. Supply any intervening writes to the
  actual grid setup.

## Verification and limits

```powershell
dotnet test XSharp.Tests -c Release --filter "FullyQualifiedName~X2Opening|FullyQualifiedName~X2Bootstrap|FullyQualifiedName~X2NormalNmiWorkPlanner"
```

`XSHARP_TEST_ROM_X2` enables the revision-checked resource cases.
`XSHARP_TEST_X2_OPENING` selects the matching low-WRAM capture directory.
With both set, the tests compare these independent windows.

* First opening entry through the point-command request.
* Publication of list `$20` after that command through the menu route,
  including the loader, approach, Start interruption and menu setup.
* Publication of the first grid list through the first active yield.

Each window locates its opening condition once, then checks the counters
and control values against consecutive input fields. Synthetic preconditions
exercise each service independently. The tests never import elapsed port
durations, busy flags or pass counts into the scheduler.

The timing model covers the listed services and reviewed foreground
admissions. It does not estimate every actor execution, palette command,
queued draw, IRQ, sound readiness or instruction boundary. The transfer
worker charges a crossing through the next decoder checkpoint. The owner
still supplies real port completion and the final selection pass's actor
work. These partial checks do not establish uninterrupted power-on playback,
whole-scene equality or visual timing.
