# X1 Batton M-501 review

The supplied X1 USA source has SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1.
The shared controller starts at $87:A07F. The two variants keep their own animation metadata.

- $87:A189 calls $82:FC41 with an X threshold of 128 at $86:E47D and no Y check. The routine subtracts integer coordinate words. A separation of 127.5 pixels can still be 128 between integer coordinates and must leave the bat closed.
- $87:A299 and $87:A438 store zero horizontal speed and upward speed $0280 on return. Contact at $87:A0E3 writes only the vertical speed. Movement starts on the next update through the vertical-only routine at $82:825D. Flight entry at $87:A1F3 clears both components.
- $87:A088 precedes retirement at $87:A0FA. The shared controller performs the actor-owned weapon pass here when enabled by Bone. Integrate the paired Bone change to avoid checking a second time.

The M-501 tests exercise signed wake boundaries, selector 1 timing, flight entry, movement, the horizontal pursuit limit and the contact callback. They use the supplied animation data and mock world. They do not measure live collision scheduling, ceiling sweeps or a movie. The existing M-501 reward policy stays unchanged. Reconcile the guaranteed-life test with native drop row 6 at $87:A0A7 and $86:BBCF in a separate drop-service review.
