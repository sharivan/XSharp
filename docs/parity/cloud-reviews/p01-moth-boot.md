# P01 · The first 23 blocked posts in both X2 Moth recordings

The [bootstrap replay](../../../tools/parity/native_x2_moth_boot.py)
reaches the ordinary interrupt at **display 24, V225+118** from the
saved state and controller log in either recording. It reconstructs
the low 8 KiB that the [READY task](p01-moth-ready.md) needs.
The observation at 23 is now an independent check.

## Starting registers and stack

Use the [pinned Waterbox layout](p01-moth-receiver.md) and the
[processor register order](https://github.com/TASEmulators/BizHawk/blob/2.11/waterbox/bsnescore/bsnes/processor/wdc65816/wdc65816.hpp).
All addresses in the first two columns below are relative to the host
memory block. Read dirty pages in their serialized order, omitting the
invisible page. Offsets differ from raw offsets into the archive.

| Base | Displacement | Use |
| --- | --- | --- |
| `$5AE3F0` | `+$0C, +$0E, +$10` | A including its hidden high byte, X and Y, little endian |
| same | `+$14, +$16, +$18` | S, D and DBR |
| same | `+$19..+$20` | Eight booleans in C, Z, I, D, X, M, V, N order |
| same | `+$21` | Emulation off |
| `$5AE46C` | `+$0000..+$1FFF` | Low WRAM, crossing pages `$5AE` through `$5B0` |

Both controls begin at the same pending branch with P = `$65`,
S = `$0135`, D zero, DBR six and 16-bit indexes. The suspended
[loader](../native-code/x2/x2-service-008457.md) has three RTS
frames. Words at `$0136`, `$0139` and `$013C` return to `$8498`,
`$8475` and `$963E` after the increment. The two intervening bytes
hold the descriptor cursor and primary selection. Do not pop them
as part of a return. The last loader call is a tail jump.

## Interrupts and the transition to READY

1. Predict the [mode and header clocks](p01-moth-modes.md) first.
   Use the calculated comparisons to step the CPU and preserve the
   unsuccessful Z before an interrupted branch. The returns are
   `$83DF` once, `$83EB` eleven times, `$83EE` ten times and `$83CA`
   once. At `$83CA` the preceding SEP has already narrowed A.
2. Use the verified copy from `$08:8000` (file `$040000`) at
   `$7E:2000`. Push PBR, PC and P before entering the service.
   At vector entry S is `$0131` on 17 visits and `$0137` on six.
   The previous post remains set, so these services do not run DMA.
   The observed auto-read loop takes 42 through 46 retries with
   respective frequencies 2, 6, 7, 6 and 2. At 22 and 23 the return
   falls before the end of its scanline but **after** that line's
   refresh. Adding only completed lines misses 40 clocks.
3. Restore P and the 24-bit PC. At the final yield the
   [scheduler](../native-code/x2/x2-boot-scheduler.md) scans six
   descriptors and clears `$09CE` at `$00:812B` (file `$00012B`).
   At `$8100` the live registers must agree with a fresh run from
   `$80F8` using the saved Y byte at `[$34]+2`. Keep S = `$02FF`,
   A high byte 1 and the handshake shadow `$7E:FFFE` equal to one.
   The next interrupt stacks `$8103` after the load. RTI restores the
   stale zero flag, so the branch and a second load precede admission.

## Evidence and limits

Per entrance, both playback modes agree with all **109** PC and register
sets, the 23 stacked PCs and status bytes, the vector and RTI clocks
and the beam positions. The comparison covers **196,608**
low-WRAM bytes over samples 0 through 23. Of these, 8,192 check the
archived starting state. The other 188,416 test predicted states.
Across adjacent samples 199 byte positions change in total.
Only 24 positions differ between the endpoints. Checking just the
endpoints would miss most stack activity.

The [receipt](p01-moth-boot.json) contains aggregate checks only.
No queue contents are required as observed input. Device writes are
discarded, and only the timing and acknowledgment path is modeled.
This test does not compare pixels, all high WRAM or a managed engine.
The [gameplay test](p01-moth-gameplay.md) continues across the two
later Neons interruptions.

Run `python3 -B tools/parity/native_x2_moth_boot.py` to verify the
published receipt and page. For the private test on Python 3.14,
supply `--moth-pairs PAIRS --reference-dir ROOT` as in the
[entry study](p01-moth-entry.md). Add `--write` to regenerate.
Keep both archives, the image and every trace outside Git.
