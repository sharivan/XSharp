# X1 Intro video holds

A movie frame records a controller sample. A gameplay update can span two
or more of those samples. The first disagreement in the continuous opening
replay, sample 494, is an example with **unchanged input**. In the other
direction, TAScar sample 582 shows a new press during a hold that must
survive until the next gameplay update.

## Measurement

The seven private BSNESv115+ captures use X1 USA v1.1, SHA-1
`C65216760BA99178100A10D98457CF11496C2097`. The evidence here is the
8 KiB low-WRAM sample and movie input per video frame. This analysis
does not infer timing from screenshot changes. Sample 0 is the starting
state. A hold at sample *f* means that the logic byte at `$0B9C` equals
its value at *f − 1*. The video byte at `$0B9E` still advances once
modulo 256. BizHawk reports zero lag flags across all 8,720 transitions
below. The table excludes the opening before the first logic advance
(1–233) and the end of Vile after 2719.

| Clip | Inclusive samples | First hold | Holds | Pending at previous sample | Decompression tail | Input changed on hold |
| --- | --- | ---: | ---: | ---: | ---: | ---: |
| 0 First Bee Blader | 234–2415 | 494 | 53 | 51 | 2 | 20 |
| 1 Second Bee Blader | 1–703 | 605 | 7 | 7 | 0 | 1 |
| 2 Falling floor | 1–1108 | 378 | 4 | 4 | 0 | 0 |
| 3 Jamminger | 1–349 | — | 0 | 0 | 0 | 0 |
| 4 TAScar | 1–1170 | 582 | 6 | 4 | 2 | 3 |
| 5 Cars before Vile | 1–489 | — | 0 | 0 | 0 | 0 |
| 6 Vile | 1–2719 | 50 | 40 | 39 | 1 | 1 |

For clips 0–5 the full range `$0BA0..1FFF` is unchanged on all 70 holds.
This does not imply that WRAM is frozen. The video interrupt, input and
other tasks continue. Clip 6 has four holds where even that range changes.
The [audio upload analysis](README.md#audio-uploads-during-the-vile-sequence)
describes the 39 repeated samples associated with music transfers and the
distinction between returning from an upload and advancing the logic clock.

## Why the clocks separate

* The NMI at `$80:8168` advances the video clock at `$80:817A`, sets
  `$0B9D` at `$80:8195` and samples the hardware controller registers
  at `$80:81AB..81DC`. The scheduler at `$80:8099..80F7` waits for
  `$0B9D`, scans tasks and clears the flag as it finishes the pass.
  The active task offset is in `$A0`. Task records start at `$30` with
  a stride of 16. The main task is at `$30`, the last task at `$90`.
* The stage update at `$80:9A6A` increments `$0B9C`. It maps input
  via `$80:E543`, then runs the RNG, actor and presentation work.
  On the samples preceding 605, 378 and 582 in clips 1, 2 and 4,
  `$0B9D=$FF`, `$A0=0` and `$30=3`. The main stack contains return
  word `$9AA5` at `$013A` from the call to the OAM builder at
  `$80:D56F`. On the hold the main task is waiting (`$30=2`) and the
  dispatcher flag is clear. This is evidence of outstanding work at
  the video boundary. The return word alone cannot measure the cycle
  cost of any one actor.
* `$80:B23C` schedules decompression at `$80:B25B` as task `$60`.
  The descriptor at `$86:F6F7 + 5 * $98` supplies the output length
  and source pointer. The decoder writes groups of eight bytes to
  bank `$7F`. At `$80:B2C6..B2DD` it tests the remaining group count
  `$FA` modulo 32 before decrementing it. Only on a multiple of 32
  does it call `$80:8121` to check for a pending video event and yield.
  The tail can therefore finish after an interrupt without another
  check. The exit at `$80:B2E4` stores the write offset, clears
  `$F4` and finishes the task via `$80:80F8`.

**Opening 494.** Task `$60` is active from sample 488 with descriptor
`$30` (source `$A0:EE7D`, length `$0DC0`). At 493 there are 12 groups
left. At 494 the task has finished, `$F8` has changed from `$0980` to
`$1740`, `$F4` has cleared and the interrupt return bytes at
`$02BD..02BF` read `$80:B2C4` inside the copy loop. The logic clock
stays at 65, the video clock goes from 12 to 13, camera X stays at 340
and the RNG stays at 47427. The logic clock reaches 66 at 495.
Right and Y remain held throughout. Other tail holds occur at 1882
in clip 0, 714 and 726 in clip 4 and 199 in clip 6. Ordinary task
completion is insufficient to identify a hold. For example, clip 0
sample 484 ends a decode while the logic clock advances.

**TAScar 582.** The raw word at `$A7` changes from `$4100` to `$C100`
when B joins Right and Y. The raw pressed bits at `$AB` include
`$8000`. The mapped word at `$0BDE` is still `$4100` and X is walking.
At 583 the raw button is still held and the raw edge has cleared.
`$80:E543..E57F` uses the previous **mapped** word at `$0BE0` to
produce the new edge `$0BE2=$8000`. X enters state 6 with vertical
speed 1299 in the native trace. Consume the video inputs in order and
compute gameplay edges against the previous gameplay sample. Advancing
gameplay on 582 or replacing the mapped history on a held update would
move the jump or lose it.

## Reproduce the counts

Run this with Python 3 and pass the capture root containing directories
`0` through `6` as the first argument. It verifies each archived movie
and trace against its capture metadata. The two predicates read the
**previous** sample only. The assertions compare them against the actual
clock change. These are diagnostics for this corpus.

```python
from collections import Counter
import csv, hashlib, json, sys, zipfile
from pathlib import Path

for k in range(7):
    d = Path(sys.argv[1]) / str(k)
    meta = json.loads((d / 'metadata.json').read_bytes())
    assert meta['core'] == 'BSNESv115+'
    assert meta['rom_sha1'] == 'C65216760BA99178100A10D98457CF11496C2097'
    for name, field in [('scene.bin', 'scene'), ('frames.csv', 'trace'), ('source.bk2', 'movie')]:
        digest = hashlib.sha256((d / name).read_bytes()).hexdigest().upper()
        assert digest == meta[field + '_sha256']
    raw = memoryview((d / 'scene.bin').read_bytes())
    with (d / 'frames.csv').open(encoding='utf-8-sig') as stream:
        rows = list(csv.DictReader(stream))
    with zipfile.ZipFile(d / 'source.bk2') as movie:
        keys = [s for s in movie.read('Input Log.txt').splitlines() if s.startswith(b'|')]
    assert len(rows) == len(keys) + 1 == len(raw) // 8192
    counts = Counter()
    for f in range(234 if k == 0 else 1, 2720 if k == 6 else len(rows)):
        a, b = raw[8192*(f-1):8192*f], raw[8192*f:8192*(f+1)]
        assert int(rows[f]['frame']) == f and int(rows[f]['lag']) == 0
        assert (b[0xb9e] - a[0xb9e]) % 256 == 1
        pending = a[0xb9d] == 255
        tail = a[0x90] == 3 and 0 < int.from_bytes(a[0xfa:0xfc], 'little') < 32
        held = a[0xb9c] == b[0xb9c]
        assert held == (pending or tail), (k, f)
        if held:
            counts['pending' if pending else 'tail'] += 1
            counts['changedKeys'] += int(keys[f-1] != keys[f-2])
            counts['sameHighRange'] += int(a[0xba0:] == b[0xba0:])
    print(k, dict(counts))
```

## Autonomous timing

The two predicates agree with all 110 holds in the stated windows, with
zero false positives. They require original scheduler state. They do not
provide an autonomous scheduling rule for XSharp. A BK2 input log alone
does not say when a task yields or how much work remains before VBlank.

The [carrier transfer model](README.md#autonomous-transfer-timing) now
accounts for all 40 repeated samples in clip 6 from the requested music
and graphics work. The [highway model](highway-graphics.md) accounts for
decoder overruns at 494 and 1882 in clip 0 and 45 missed main-task
dispatches during the Crusher encounters. The falling decks account
for six more waits in clip 0 and seven in clip 1. Road edits account
for four waits in clip 2, with no false positives in clip 3. All 64
repeated samples in these four clips match on the tested routes.
The [car and decoder work](highway-graphics.md#group-7-needs-the-intermediate-polls)
adds four main waits and two decoder tails in clip 4. Clip 5 has no
repeated logic samples. The continuous run from READY through the cars
now covers 70 holds across 6,001 samples. The next 2,719 samples in
Vile include another 40 holds, checked both in isolation and after the
drive through the previous six movies. After that transition the stage
clock stops. The replay still checks save/restore consistency to the end.
The timing model uses estimated costs and requires strict X1 physics
and `sv_x1_transfer_timing 1`. The results
apply to these routes. Other combinations of actors, transfers and input
can still cross a different timing boundary.
Using captured holds to pace the replay remains a diagnostic comparison
and cannot establish whole-scene parity.
