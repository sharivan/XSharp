# X2 stage-five entry through the first spawn request

`X2StageEntryScheduler` is an optional headless diagnostic for the US revision
`637079014421563283CDED6AEAA0604597B2E33C`. It starts at the VBlank edge with
the ordinary selector's stage list already published and ends after
`$00:98D2` requests the player. The first player update at `$98D6` belongs to
the next admission.

## Caller contract

* Pass the result of `X2StageProgress.PrepareStage`, its corresponding
  `X2StageEntrySource`, a single-resource list provider, the NTSC clock, RNG,
  sampled pad and the existing comparison word. The reviewed path uses a
  fresh stage-five visit at checkpoint zero, variant zero, an idle Cx4 and
  the original imported camera and placement metadata. The scheduler rejects
  other entry paths or incomplete source descriptors. The caller owns
  revision verification of the supplied work buffers.
* At `Field`, call `AdvanceField` with the next pad sample and applicable
  normal NMI command work. A busy interrupt polls the pad and leaves the
  graphics queues pending. `Admissions` counts resumed game passes separately
  from `Nmis`. The two seed stores at `$97CA` and `$985C` copy the RNG word.
* At `PortComparison`, supply the result of exactly one outstanding receiver
  comparison via `ReplyToPort`. Inspect `PortSelector` and `PortPoll` for the
  request. A negative comparison costs another poll. No receiver latency or
  payload is built into the diagnostic.
* Stop at `SpawnRequest`. The player checkpoint is installed and the
  `$1F39` request is posted. The player routine has yet to run. The
  diagnostic does not import emulator state or change a running campaign.
  A caller with a separate loader and transfer service can instead advance
  `X2StageEntryControl` on admitted visits starting at `$97E6`.

## Reviewed control path

| Source | Operation |
| --- | --- |
| `$9785..97DB` | Consume the pending `$0E` upload. Perform the clears, idle vector, list `$20`, fixed fills, extra requester wait and player list `$2A`. |
| [Point loader](x2-opening-point.md) | The stage-five branch at `$9DB1` uses `$A155`, which fills 2,048 words, updates a 12 by 12 rectangle and leaves the comparison word at `$2000`. The two layouts cost 4,593,688 intrinsic master clocks. Only the two ordinary camera layers are filled. |
| `$9EBC..9F3B` | Common list zero, five object jobs, an empty tile-list wait, one final palette row and the event index. The source has 64 groups and 119 records through column 238. |
| `$97E6..9818` | Set camera Y to 256 pixels above the checkpoint. Retain previous Y another 32 pixels above that. Scan ten vertical bands per 32-pixel step, including equality. The fourth scan reaches the two [type-one $33 placements](native-code/x2/x2-pool-f653-33.md) in package order. |
| `$9819..984C` | Overshoot restores both camera coordinates. `$E65B` installs the point's player position and offsets `+64` and `+69`. Command `$13` uses the [reviewed framing](native-port-transfers/x2.json) for five dependencies and the head. |
| `$984F..98B4` | Restore the selected maximum life, allocate READY and start the fade. The HUD allocation precedes its first service. |
| `$98B7..98D5` | The small pool initializes the two distinct palette jobs before their first write. The [READY task](native-code/x2/x2-pool-f653-0a.md) initializes, waits, visits the script and releases its slot. The camera holds the checkpoint's initial upper limit while the background tracks half the foreground Y plus the point's offset, at most 16 pixels per visit. The released HUD permits the spawn request. |

The scheduler measures the jobs that span display edges. Placement searches,
display submission and the remaining ordinary main-loop work are treated as
single-admission work. It does not provide a cycle-exact instruction position
inside those passes. The transfer service is a genuine external boundary.
A synthetic immediate receiver exercises the full control path and yields a
CPU-only lower bound. It cannot establish when an actual receiver responds.

## Tests

`X2StageEntryControlTests` and `X2StageEntryPortTests` exercise the local level
package, invalid routes, camera scans, interrupted command handoff, READY
release and transfer framing. `X2StageEntrySchedulerTests` additionally accepts
`XSHARP_TEST_ROM_X2` for the supplied US source and `XSHARP_TEST_X2_OPENING`
for the reviewed external capture directory.

The two capture comparisons are intentionally separate. Observations
2682–2762 check the pre-transfer display states and 2763 checks the installed
point. The second comparison begins at READY allocation, observations
2812–2976. It checks the two palette scripts, camera and tile queue, fade,
HUD cursor and spawn request on each admission. Observation 2977 confirms
the distinct initial player update in the reference. These checks establish
no absolute transfer duration and do not bridge the earlier selector services.
