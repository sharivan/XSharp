# X1 camera admission before READY

Across 44 checkpoint records the CPU allocates 146 slots. With the same placement candidates in stream order, a new C# scanner returns exactly the same sequence at **28** records. At **14** only the order changes. At **2** the sets differ. Filtering each sequence by pool leaves 10 differences. Calling the scanner with the eight native camera positions instead reproduces all eight steps at **44 of 44** checkpoints.

The comparison isolates [CameraEventScanner.Step and InScanOrder](../../../XSharp/Engine/Levels/CameraEventScanner.cs). The [spawner](../../../XSharp/Engine/Entities/CameraEventSpawner.cs) can prefilter entities, present another enumeration order and reclaim or reserve slots during gameplay. A mismatch in an isolated scanner does not establish a visible discrepancy. The [receipts](comparison.json) retain each original slot, source address, ROM offset, stage, checkpoint, step, family and selector. All stage and selector labels are hexadecimal. Event numbers and coordinates are decimal.

## Two splitters at the vertical boundaries

| Stage / point | Event | Source | X, Y | Y relative to camera | Present in |
| --- | ---: | --- | ---: | ---: | --- |
| 01/2 | 62 | `85:8793` | 7200, 496 | -16 | fresh |
| 04/1 | 48 | `85:9039` | 4188, 523 | 267 | native |

The [splitter controller](../native-code/x1/x1-camera-lock.md) at $83:FD7B acts when a previously observed side changes. The following controlled probes isolate the selected event in its real slot.

- **01/2** starts with the camera at (7168,512), fixed by both checkpoint limits. The first eight strips never reach ID 17 at Y=496. A separate forced move to Y=511 outside that limit admits event 62 into $1D28. Starting at player X=7296 leaves palette group 4 unchanged. X=7199 requests group 3 through $80:B4FD and X=7200 requests 4 again. This measures the effect of an admission, with no claim that the normal route allows the forced camera movement.
- **04/1** starts at (4144,256). Step eight admits ID 18 into $1D38. A subsequent one-pixel downward scan covers the row again, but the occupancy byte prevents duplication. The initial player Y=256 sets side 2. After Y=522, equality at 523 requests object group 5 through $80:B087. Going back to 522 requests 2. The camera move fits the [checkpoint limits](../native-checkpoints/README.md). The player positions are controlled inputs.

## Comparing the same inputs

1. On the USA 1.0 image, use $80:DB70 to clear the event workspace and $80:DB87 to rebuild the 257 offsets and five-byte WRAM rows. Validate each pointer, Y coordinate and empty occupancy against the [source stream](../native-placements/x1.md). Each start has empty pools, $1F20=0 and no retained claims. No controller runs during the eight scans.
2. [$80:E60D](../native-code/x1/x1-checkpoint-loader.md) applies the checkpoint camera. $80:99BA sets current Y to target minus 256 and previous Y to target minus 288. Each call at $80:99D7 adds 32 before [$80:DC4C](../native-code/x1/x1-event-dispatch.md) scans. The first lower strip starts at target plus 16 and the last ends at target plus 272 exclusive. Each strip checks ten ascending columns starting at floor((X−32)/32). Out-of-range columns are rejected. All 80 requests use M16/X16 at $80:DCF1. The caller returns in M8/X8, DBR $86, D zero.
3. A fresh scanner uses ten 288-pixel bands from Y−32 through Y+255. Requests follow column order, then candidate order. In the second trial the same scanner calls `Reset(X, Y−288)` followed by eight `Step` calls at Y−224, Y−192, …, Y. This preserves the native strip order. The comparison uses the camera coordinates from the physical records. The package omits 00/2, 00/3 and 05/2.

## Different initial sequences

| Stage / point | CPU events | Fresh scanner events | Different pools |
| --- | --- | --- | --- |
| 00/1 | 53, 50, 52 | 50, 52, 53 | — |
| 01/2 | 63, 60, 61, 64, 65 | 60, 61, 62, 63, 64, 65 | 2 |
| 02/0 | 1, 0, 2 | 0, 1, 2 | — |
| 02/1 | 45, 43, 44 | 43, 44, 45 | 2 |
| 02/2 | 69, 68, 70, 71, 72, 73 | 68, 69, 70, 71, 72, 73 | — |
| 03/1 | 147, 151, 153, 154, 148, 152, 155 | 147, 148, 151, 152, 153, 154, 155 | 2 |
| 04/1 | 51, 52, 53, 54, 47, 49, 48 | 47, 49, 51, 52, 53, 54 | 2 |
| 05/0 | 1, 2, 3, 8, 4 | 1, 2, 3, 4, 8 | 2 |
| 07/1 | 74, 54, 64, 65 | 54, 64, 65, 74 | 2 |
| 09/0 | 3, 0, 4, 1 | 0, 1, 3, 4 | 2 |
| 09/1 | 37, 29, 41, 42, 43, 30 | 29, 30, 37, 41, 42, 43 | 2 |
| 09/2 | 51, 50, 52, 54, 53 | 50, 51, 52, 53, 54 | 2 |
| 0A/0 | 2, 0, 1 | 0, 1, 2 | — |
| 0A/3 | 71, 75, 72, 73, 74 | 71, 72, 73, 74, 75 | — |
| 0B/1 | 15, 8, 9, 16 | 8, 9, 15, 16 | 2 |
| 0B/4 | 58, 55, 56, 59 | 55, 56, 58, 59 | — |

The [managed recording](managed.json) stores one array per checkpoint. Its first element is the fresh scanner result and the remaining eight are incremental results. Pool 0 is the large object pool, 1 the small effects, 2 the logical controllers and 3 the regular enemies.

## Reproduce

Run `python -B tools/parity/native_camera_preload.py` with the [pinned X1 image](../native-code/README.md). Add `--compare-managed` for a fresh .NET 9 run and `--write` with that flag to replace the reports. Only the scanner and its serialization attribute are compiled in a temporary project. The project receives integer coordinates and event indices through standard input. The existing [scanner tests](../../../XSharp.Tests/NativeEventActivationTests.cs) exercise the fresh viewport boundary. Compare the real startup call site and spawner inventory before changing it.
