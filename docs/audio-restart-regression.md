# Intermittent SFX truncation after native-audio playback changes

The user reported nondeterministic cuts during the Penguin demo, including
X's teleport-out after defeating the boss. The new audio implementation added
`StopPlayer()` before each source switch to protect sample-format changes.
In NAudio 2.2.1, however, `WaveOutEvent.Stop()` resets the device and signals its
worker without joining it. An immediate `Play()` reuses the same player while
the old worker may still be unwinding. The old worker's `finally` assigns
`playbackState = Stopped`, potentially stopping the newer playback. Competing
workers can also reach the shared provider. This depends on thread scheduling,
not on the deterministic gameplay input alone.

Primary evidence: [pinned WaveOutEvent implementation](https://github.com/naudio/NAudio/blob/v2.2.1/NAudio.WinMM/WaveOutEvent.cs),
particularly `Play`, `Stop`, `PlaybackThread`, and `RaisePlaybackStoppedEvent`.
No external source implementation is copied into XSharp.

## Controlled reproduction and fix

With only an injectable `IWavePlayer` seam added to the previous channel
implementation, two deferred-worker tests failed: restarting during a requested
stop and restarting after the device reported natural `Stopped` but before
worker exit. A third test confirmed that the output factory captured a UI
synchronization context. This is a bounded comparison of the channel algorithm,
not a full historical-checkout or acoustic reproduction of the boss encounter.

The fix tracks each output run's worker completion. The controlling thread
waits for `PlaybackStopped` before touching the provider or reusing/disposing
the device. Output construction temporarily clears and then restores the
caller's synchronization context; the completion callback therefore does not
need the blocked UI thread to dispatch it. Channel control operations are
serialized. A five-second timeout rejects a restart if the device fails to
finish stopping. Callback failures remain observable through
`LastPlaybackException`. Save-state restore also stops/joins before replacing
the reader's state. PCM cache ownership, manifest frames and loop selection
are unchanged.

## Validation

- Before the fix: three focused reproduction/context tests failed.
- After the fix: all 41 audio tests passed, with all optional local-data/device
  tests enabled. The added deferred-worker tests also cover format replacement
  and disposal before worker exit.
- Twelve muted physical-device repetitions replaced a sound during startup or
  buffer feeding; every finite target reached source EOF and the physical
  output position covered its complete PCM length, without output errors.
- Six muted physical-device repetitions switched the actual X1 victory file
  (`16 - MMX - X Upgrade Complete.wav`) to the actual teleport file
  (`18 - MMX - X Fade Out.wav`), on the same channel. Every teleport reached
  EOF and its complete output length without errors. The latter file contains
  72,923 frames at 44,100 Hz (approximately 1.654 seconds).
- Manifest/loop checks, the full 555-file native collection and save-state tests
  passed in the same run. This checks output lifecycle and queued sample length;
  it is not a loopback acoustic recording or a manual replay of the entire
  Penguin boss encounter.

Reproduction tests are in `XSharp.Audio.Tests/OutputRestartTests.cs`. Physical
tests are opt-in in `DevicePlaybackTests.cs`; enable `XSHARP_TEST_AUDIO_DEVICE=1`
and set `XSHARP_TEST_NATIVE_AUDIO` to the Native asset root for the real X1 files.
The normal build keeps native assets restricted to executable output directories.
Recorded counts are also available in `audio-restart-validation.json`.

## Queued game playback

The game hosts now use one serial output queue per NAudio channel. The
constructor accepting a device factory retains its synchronous contract by
default. Passing `queueDeviceOperations: true` exercises the same path as the
game and is used with controlled workers and real muted WaveOut devices.

* The game thread still owns the source, guard, cursor, loop, playback
  revision and gains. A stop detaches the old reader under the same lock
  as the PCM read. Only an in-flight read needs to finish before a source
  switch. Device initialization, format changes, Play, Stop and waiting for
  PlaybackStopped run outside that lock on the output worker.
* Each channel can have one current request and one replacement. Replacing
  a pending request completes it without playing stale audio later. The
  device reader has a fixed format. A different rate or encoding gets a
  new reader and device after the old worker exits. Setting a volume during
  device creation still affects the first buffer.
* `OutputPending` describes the current voice, including pending starts.
  After detachment it is false. Keep the previous `PlaybackCompletion`
  task to observe the device stop. A finite run completes after its queued
  buffers drain. The pause regression checks both states. Disposal joins
  the worker before closing the device.
* Initialization failures release the logical playback guard and are
  visible through `LastPlaybackException`. If stopping fails or times out,
  reuse stays blocked until the original callback arrives. A stale callback
  cannot release another run.
* The gain provider reads the format once per callback. Zero output gain
  still advances the decoded source. The worker never changes the saved
  cursor to make up for device latency.

The [video timing notes](development/video-timing.md) record the frame
measurements. The physical tests check decoded position and device progress
with muted output. They do not measure audible latency or speaker quality.
