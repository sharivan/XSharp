# X2 first opening point timing

[X2OpeningPointLoader](../../XSharp.Gameplay.X2/X2OpeningPointLoader.cs) covers
the US opening at `$00:A1F0` through the return at `$A1F6`. It handles stage
zero, point three and selector zero for both serialized tasks. This scripted
point belongs to [the opening](x2-opening-sequence.md). It is outside the
ordinary stage-zero respawn list.

## Calling contract

Give the [opening scheduler](x2-opening-scheduler.md) a new loader when the
actor request and command `$25` have returned. The first call shares that
admission. Supply bounded list requests, layer counts, prepared object
jobs and the retained comparison word. Only the test adapter opens the
source image. The caller keeps those job buffers unchanged through return.

For isolated use, pass the same absolute NTSC clock to every `Advance` call.
A false return requires one NMI. With `BusyNmi` set, the existing `$09CE`
post blocks transfers. Leave the queues intact and run the gated NMI.
Otherwise service `PendingUploads`, `PendingTiles` and `PendingPalette`.
The next call acknowledges them. `AdmittedPass` counts a new ordinary
admission, including the one that returns to the caller. A display edge
during a decoder step is charged through its next checkpoint.

## Work and yield boundaries

| Source | Behavior |
| --- | --- |
| [Checkpoint lookup](native-code/x2/x2-checkpoint-loader.md) and [common list](native-code/x2/x2-shared-009d98.md) | `$DB74` and `$ADD3` each clear 512 words. The requester waits at `$9DAE` after list `$20` and again at `$9E63` even though stage zero skips all additional lists. |
| [Layer expansion](native-code/x2/x2-service-08cb60.md) and [masked setup](native-code/x2/x2-shared-0087af.md) | Descriptor `$60` precedes uninterrupted layout work. The requester remains active through all display edges. During `$87AF`, charge CPU work through re-enabling NMI before delivering a pending edge. `DisplayResetCrossing` exposes this interval. The next explicit wait is `$9E7F`. |
| [Row pairs](native-code/x2/x2-shared-00b347.md) | The two initial layers share a queue at the boundary. Each layer suspends after each of its first seven pairs and returns on its eighth. The stage-zero branch shifts background X by 256 for a further layer and restores it after the wait. At the aligned origins, each pair occupies 320 inline bytes, including headers. The combined queue holds 640. |
| [Two tasks](native-code/x2/x2-shared-009eee.md) | The common palette requests surround list zero. After `$9F11`, [slot one](../../XSharp.Gameplay.X2/X2ObjectGraphicsLoader.cs) drives slot six and the shared upload budget. The [slot-two list](native-code/x2/x2-service-00b110.md) starts with a zero length. The foreground still waits once. |
| `$9F25..9F3B` | Two palette rows, camera activation, the event index and one masked setup precede the final wait. `$A1F6` and the preload remain with the caller. |

## Independent layout check

[The calculator](../../XSharp.Gameplay.X2/X2OpeningLayoutWork.cs) counts
compressed runs, incrementing cells, the padded grid and all 8 by 8 scene
definitions. Its [two directories](native-layouts/x2.md) use three-byte
entries. The narrow indexed reads at `$B857` and `$B85C` each add a six-clock
idle cycle for selectors three through twelve. The independent stage-five layout
check also supports the [stage-five entry scheduler](x2-stage-entry.md).

| Stage | Cells | Runs | Incrementing cells | Scenes | Intrinsic master clocks |
| --- | ---: | ---: | ---: | ---: | ---: |
| 0 | 310 | 82 | 164 | 57 | 3,367,228 |
| 5 | 656 | 84 | 108 | 77 | 4,593,688 |

[The independent probe](../../tools/parity/test_x2_opening_layout_work.py)
counts bus and internal cycles by executed instruction and branch direction.
Set `XSHARP_TEST_ROM_X2` to the unheadered US revision for both source tests.
The managed tests additionally accept a copier header. Set
`XSHARP_TEST_X2_OPENING` to the reviewed BSNESv115+ capture directory for
the optional low-WRAM comparison.

```powershell
python -B -m unittest discover -s tools/parity -p test_x2_opening_layout_work.py -v
dotnet test XSharp.Tests -c Release --filter "FullyQualifiedName~X2OpeningPoint|FullyQualifiedName~X2ObjectGraphics|FullyQualifiedName~X2CameraTileQueue"
```

[The managed comparison](../../XSharp.Tests/X2OpeningPointLoaderTests.cs)
aligns once at publication of `$20`, then checks consecutive samples through
the final point wait. It checks admission changes, NMI gates, active resource,
object slot, palette request, upload lengths, inline queue size, camera
origins and camera activation. The earlier actor and port service, intermediate
decoder byte counts, exact interrupt positions, rendered output and full
movie parity remain outside this check. Short task paths require enough
time to reach the next worker or explicit wait. Unexpected crossings there
raise an error.
