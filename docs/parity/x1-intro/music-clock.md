# X1 Intro music transfer timing

In X1 USA Rev 1, $80:87A2 can block the current actor while the video
interrupt keeps sampling the controller. The actor continues after the
upload returns. The stage clock at $0B9C can still be unchanged at that
point. The [Vile capture](README.md#audio-uploads-during-the-vile-sequence)
shows X released by $84:A003 at sample 637, two samples before the next
stage update.

## Reproduction

Run the [audit](../../../tools/parity/audit_x1_intro_music.py) from the
repository root with a local ROM and the existing Vile capture directory.
The audit verifies the ROM and low-WRAM hashes and reads the committed
Penguin reference as an independent check. It prints measurements only.

```powershell
python -B tools/parity/audit_x1_intro_music.py --rom $rom --capture "$captures/6"
$env:XSHARP_TEST_ROM_X1_REV1 = $rom
$env:XSHARP_TEST_X1_INTRO_CAPTURES = $captures
python -B tools/parity/test_audit_x1_intro_music.py
```

## Wire traffic and measured costs

At $80:87B0 the cue selects a byte at $86:806B + cue. Its value indexes
$86:807B to find the sequence ID and a list of auxiliary IDs ending in
$FF. The loader at $80:87D6 sends the auxiliaries first with command $F9,
then the sequence with $FA. At $89:8000 + 3 × ID the low 15 bits give the
offset within a 32 KiB page and the third byte selects the bank relative
to $89. Each block carries a 16-bit length, a 16-bit destination and
payload. A zero length ends the stream.

$80:8736 polls the acknowledgement at $2140. The video interrupt saves
the stream offset Y and remaining byte count X on the stack. The audit
accepts adjacent interruptions in the final data block only when the
saved PC falls in the send loop and Y + X agrees with its end, allowing
for one prefetched byte. It ignores setup waits and incomplete pairs.
At 50–55, X drops from 3450 to 455 in steps of 599. One uninterrupted
interval elsewhere carries 600 bytes. The modal rate is 599 bytes per
video interval.

* 634→635 and 1560→1561 each carry 435 payload bytes across an auxiliary
  boundary. This implies 164 bytes of equivalent setup cost.
* 1563→1564 and 2147→2148 each carry 441 bytes across the transition to
  the sequence. This gives 158 bytes of equivalent setup cost.

The estimate uses `work = payload + 164 × auxiliaryCount + 158`. It charges
one auxiliary setup against the caller's current update, giving
`ceil((work - 164) / 599)` samples inside the call and `ceil(work / 599)`
repeated logic samples overall. The first setup overlap is a modeling
assumption. These byte equivalents include handshakes and scheduling work.

| Cue | Auxiliary IDs | Payload bytes | Inside call | Repeated logic | OAM work pending at return |
| --- | --- | ---: | ---: | ---: | --- |
| $23 | $41 $43 $47 | 4,805 | 9 | 10 | Yes |
| $24 | $41 $43 | 4,913 | 9 | 10 | Yes |
| $25 | $40 $42 $44 | 8,923 | 16 | 16 | No |
| $26 | $43 | 1,461 | 3 | 3 | No |

Both columns match the independent stack and logic clock counts in these
four calls. At the first two returns the task at $30 is still running
and $013A holds $9AA5, the return from the OAM builder at $80:D56F.

## Limits

The first interrupt can occur at different points in the handshake or
data loop. For example, in [Penguin Fight](../penguin-fight/native/metadata.json)
the $21 victory cue has already sent 104 bytes at sample 2682. The model
predicts 17 in-call samples for its 9,193 payload bytes. The stack shows
16. The Intro measurements therefore support only these four transfers.
Other callers need separate validation of the starting phase and remaining
work. See also [the scheduler notes](video-holds.md) for non-audio holds.
