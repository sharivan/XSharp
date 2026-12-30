# B190 · Return command, completion mask and death

ENG-20261229-14, R42–46. X3 USA requests **command `$29`** for the
return to the stage `$0C` pad room. The command is posted before
checkpoint 1, the short reload request and the new completion bit.
The `nativeCommand` field in the host's `12.xlevel` is also `$29`.

## Eight CPU completion paths

Start with the existing controlled lethal-contact setup for each body.
Supply the completed defeat selector, stage 12 and the corresponding
checkpoint. Exercise the first win and final win separately. Record the
command ID and control state at entry to `$00:84CA` and treat everything
after that boundary in the command service as external. No command
payload or device state is read.

1. `$04:D8E1` loads `$06:8917` with DBR `$06`. `$04:D8E4` calls
   `$00:84BC`. At `$00:84C4` the low accumulator byte is `$29` and
   D is zero. The prior checkpoint and prior `$1FDA` are still visible.
   `$1F36` is zero.
2. `$04:D8EA` writes checkpoint 1 to `$1FB5`. `$04:D8EF` writes
   `$80` to `$1F36`.
3. The caller sets one completion bit, then retires the actor through
   `$02:D928`. The previous seven bits survive.

| Pad | Actor | Prior checkpoint | Commit PC | Added bit |
| ---: | --- | ---: | --- | --- |
| 1 | `$53` | 3 | `$39:A159` | `$01` |
| 2 | `$52` | 4 | `$03:CDAA` | `$02` |
| 3 | `$57` | 6 | `$13:E9D5` | `$04` |
| 4 | `$56` | 6 | `$13:E3B8` | `$08` |
| 5 | `$58` | 5 | `$13:F0CC` | `$10` |
| 6 | `$59` | 6 | `$13:F7CF` | `$20` |
| 7 | `$55` | 8 | `$3F:EB20` | `$40` |
| 8 | `$54` | 6 | `$03:D5C1` | `$80` |

At `$00:9C5D`, player HP 16 selects phase `$0E` from the pending
negative request. HP zero takes phase 6 before that request is tested.
Both keep the already committed mask.

## Retry and game over

For each checkpoint 0–8, begin at `$00:9D1C` with mask `$7F` and
zero, one or two reserve lives. Treat the display transition at
`$00:8641` as complete. One or two reserves allow a retry with one
reserve debited. `$00:9D2F–9D3D` preserves checkpoint zero and rewrites
every nonzero checkpoint to 1. The mask is unchanged. With zero reserves,
`$00:9D56` selects inner state `$0A`. The mask remains until `$00:A185`
clears it. The old checkpoint is still visible at that store.

## Compiled comparison

At `b278f85d`, the test calls `FinishDopplerRematch` with each of the
eight real boss types, the selected pad and the last bit outstanding.
When the transfer queue is free, `HubReturn` is queued, the mask becomes
`$FF` and the active rematch clears. A prior request in the same slot
prevents all three changes. The `NativeSoundRequested` event count
during the callback is zero for all 16 invocations. The control stops
at this queue boundary.

Source inspection extends the comparison. `DopplerRoom.HubReturn.Complete`
calls `TryReloadRoom(1)`. `RoomReload.cs` sets `ReloadingRoom` around
`LoadLevel`. In `BaseEngine.cs` the room branch clears the black-screen
state and resets fading. It skips `OnSpawningBlackScreenComplete`, the
ordinary call site for `customLevel.PlayMusic`. This explains why a
correct package ID alone need not restore the stage command. No playback
or later audio state is asserted.

`PrepareDopplerProgress` agrees with the CPU checkpoint and mask outputs
for both retry and game over across all nine points. Its room-reload
guard preserves checkpoint 6, the active third pad and mask `$7F` in a
separate control. See the [gate and body tests](b190-doppler-gate.md)
for what happens after an incomplete return.

Run `python -B -m unittest -v test_x3_doppler_return` from `tools/parity`
with `XSHARP_TEST_ROM_X3` and, for the compiled check,
`XSHARP_TEST_X3_DOPPLER_B2_MANAGED` pointing to the private matching
.NET 9 `XSharp.Tests` output. The build excluded
`X3GravityWellLightTests.cs` for missing `StepGravityPlatform` (CS0103).
The probe skips sprite precaching. No engine source was modified.
