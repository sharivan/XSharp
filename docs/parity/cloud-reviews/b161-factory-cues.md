# B161 · X2 USA factory requests and charge level

**The middle belt member can request `$72` every eight logic visits.**
Its call uses a horizontal displacement byte. The held buster sends
one start and one stop in the tested 222 visits. It uses the centered
entry. These are separate candidates for the [opening-stage reports
R08, R09 and R12](https://github.com/sharivan/XSharp/blob/b278f85d130287be3f85d863e2b8356148211937/docs/parity/cloud-reviews/field-reports-2026-12-29.md#r08-high-pitched-sound-in-the-factory-b161).
The picture alone leaves the exact effect unidentified.

## Native requests

The [CPU control](../../../tools/parity/test_x2_factory_cues.py)
extends the [assembly line](../native-code/x2/x2-event-06.md) and the
[existing six clock samples](../../../tools/parity/test_x2_banks04_07.py)
through the actual ring writer. X2 USA has SHA-1
`637079014421563283cded6aeaa0604597b2e33c`. For the type 0 ID 09
tail, D selects the child at `$1518` in this control. DB is `$06`,
A is 8 bits and indexes are 16 bits, with an additional 8-bit index
control. Enter immediately after the active child handler. Stop before
`$07:F299`. The contact routine still runs on middle-member visits
that skip the request.

```asm
; CPU       file     A   instruction      effect
07:F283    03F283   8   LDA $0B          ; batch member
07:F285    03F285   8   CMP #$02         ; Z set only for the middle member
07:F287    03F287   8   BNE $07:F299     ; bypass request and contact
07:F289    03F289   8   LDA $09CC        ; low logic counter
07:F28C    03F28C   8   AND #$07         ; select one phase in eight
07:F28E    03F28E   8   BNE $07:F296     ; Z clear skips the request
07:F290    03F290   8   LDA #$72
07:F292    03F292   8   JSL $00851E      ; publish a positional pair
07:F296    03F296   8   JSR $F50F        ; player contact follows publication
```

Across five member values and 256 clock values, member 2 writes on
0, 8, …, 248. The other four write nothing. The test fixes the member
at this tail each visit. Estimating how many requests occur in a room
also requires the lifetime of each active batch.

The [spatial entry](../native-code/x2/x2-service-00851e.md) at file
`$0051E` takes the signed 16-bit X difference, halves it rounding down
and clamps it to −127 through 127. X=3000 against player X=3055 yields
−28, stored as `$E4`. Changing the displacement changes this byte while
the command stays `$72`. The [writer](../native-code/x2/x2-service-008549.md)
publishes `$09A2+cursor`, then `$09A3+cursor`, then `$09D3`. A cursor
of 30 wraps to zero. No separate volume value is present in that pair.

For the buster, start from the [charge-switch control](../../../tools/parity/test_x2_bank08_charge_switch.py)
with selection zero. Count visits to `$08:BBD1` starting at zero. Hold
through 219 and release on 220. With `$1FD0` set to either 0 or 2,
`$08:BC4E` at file `$043C4E` calls `$00:8549` on visit 20 with
`02 00`. `$08:BD4A` at file `$043D4A` sends `03 00` on release.
No intervening write appears. The test resets the write cursor between
visits to isolate producers. It does not execute the audio processor.

## Muted host checks

The [managed control](../../../tools/parity/test_x2_factory_mix.py)
uses `ca446c28`. It checks the relevant call sites and gain settings
also at `b278f85d`. The assembly line sends a non-looping request for
`$72` in context `Song-19`. The request includes neither a displacement
nor a channel reservation. The test obtains the request through the
engine event and routes it through `NativeSoundPlayback`. Empty streams
and a channel that counts starts replace audio output. No waveform,
device, user setting or private capture is required.

| Pending condition | Visit | Chosen channel |
|---|---:|---:|
| None | 0 | 4 |
| 4 | 8 | 6 |
| 4 and 6 | 16 | 7 |
| 4, 6 and 7 | 24 | 4 |
| 4 and 6 | 32 | 7 |
| None | 40 | 4 |
| Charge with dedicated channel | 40 | 2 |

The test controls pending flags. A request can overlap an earlier
instance if its output lasts long enough. The table establishes the
channel policy. Actual durations and overlap in the reported run remain
open.

For the native effect path, the compiled channel reports playback gain
2.75. At base volume 0.25, master and transition gains 1 and no mute,
the [NAudio expression](https://github.com/sharivan/XSharp/blob/b278f85d130287be3f85d863e2b8356148211937/XSharp.Audio.NAudio/NAudioSoundChannel.cs)
clamps the product before applying the cue gain. These are computed
coefficients, independent of the muted test output.

| Case | Cue gain | Computed coefficient |
|---|---:|---:|
| Belt | 1 | 0.6875 |
| Charge before fade | 0.5 | 0.34375 |
| Charge after fade | 0.125 | 0.0859375 |

The charge control uses the default 1.75 seconds, 105 updates. Its
first maximum update enters at zero. Update 105 reaches one quarter of
the initial cue gain. The channel test uses the default request fields
and exercises the compiled envelope at all 107 sampled updates.

## First comparison on Windows

With output muted from channel creation, log command, context, source,
frame, pending flags, assigned channel and gain fields at the reported
location. In the matching console run check the `$72` cadence, the
signed second byte and voice activity before comparing levels. If the
command differs, identify its producer first. Check the effect's own
level at extraction, individual voice and mixer gains, and simultaneous
voices. Keep the charge start, held maximum and release separate.
The coefficients do not establish perceived loudness, clipping or a
specific volume correction.

Run from `tools/parity` with `XSHARP_TEST_ROM_X2` pointing to the
private USA image and `XSHARP_TEST_CA_BUILD` to a trusted .NET 9 test
output with portable PDBs. Set `XSHARP_TEST_FIELD_SOURCE=1` when both
source revisions are available.

```sh
python -B -m unittest -v test_x2_factory_cues test_x2_factory_mix
```
