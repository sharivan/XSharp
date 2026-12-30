# X2 Overdrive Ostrich room admission

The rocket [selects checkpoint one](x2-ostrich-checkpoint.md) before X falls into the arena. The body later chooses the arena restart. A private BSNESv115+ staging route showed repeated visits to the first readiness test before the checkpoint-three store. The managed controller already had both waits, but the live actor omitted the two inputs and entered its approach while graphics were still pending.

[The original branch](../native-code/x2/x2-additional-checkpoints-07.md) checks three conditions in order.

1. At $08:E74E any nonzero $0040 returns immediately. The slot stays active even between a final upload and the later release of the decoder task's owner.
2. At $08:E757 a rematch bypasses the acquisition test. On the ordinary stage, bit six in $1FC3 takes the completed-stage path before the next gate.
3. At $08:E761 any nonzero $1F38 keeps the room waiting. Once clear, only the original stage seven route writes checkpoint three. A rematch retains its selected checkpoint.

The live loader exposes its existing slot state and upload counter separately. Each descriptor contributes its own length shifted right five. Two 16-byte descriptors can coexist in the queue while the counter is zero. Polling during actor dispatch does not advance the loader, change the queue, or service the interrupt. Stage ownership and the original scheduling profile limit these reads. Existing timing hosts that supply only slot state retain their previous behavior.

`test_x2_ostrich_graphics_wait.py` checks 36 combinations against the original CPU branch. `X2OstrichTransferTests` exercises ordinary admission, the rematch, another owner, a disabled slot profile and the live budget. The timing host still owns the actual progression of both registers. An uninstrumented run alone cannot establish the number of eligible visits. A continuous managed replay through the white interval and a live retry remain open.
