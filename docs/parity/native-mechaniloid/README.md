# B109 · CF-0 assembly when the pools fill

This review starts with X2 stage 00 event 72 after its camera crossing.
It asks what can interrupt assembly once the event has already allocated
the owner. The ordinary activation and landing checks in XSharp 999a448e
remain the reference for entry timing.

**The first difference occurs during the reservation of the last foot.**
With five other actor reservations, the CPU continues the descent with
22 parts. XSharp waits for a vacancy before it advances the controller.
The controlled shortage does not establish how often this happens in play.

## Reproduction

The [CPU cases](../../../tools/parity/test_x2_cf0_links.py) use the X2 USA
event at `$29:D616`. The camera enters its column from the left. At visit
zero the owner at `$0D18` has ID `$0E`, subtype zero and position (7296,864).
The player stays at (7176,1016). The fixture clears the loading byte
`$0040` on visit 4 and supplies the visit clocks and presentation drains.
A visit runs the actor scan before the small slots. These are local CPU
visits, so transfer waits and displayed fields cannot be inferred.

| Visit | Owner | Linked records |
| --- | --- | --- |
| 1–3 | Mode 2, loading byte one | None |
| 4–36 | Mode 4 at Y 688, counter 33 through 1 | None |
| 37, 38 | Modes 6, 8 | None |
| 39 | Mode 10, action 2 | Six immediate roles, followed by group requests as those slots are visited |
| 43 | Y 689 | First integer downward step |
| 121 | Y 1200 | Two roles consume a command, refresh and start motion |
| 176, 177 | Tests status before the two acknowledgements, then enters action 22 | Normal status changes first to 8, then 12 on 176 |
| 348, 411, 412 | Issues the next group order, waits, enters action 6 | Normal status changes to 32, 34, 35, 43, 47 on 411 |

[The role assembly and movement code](../native-code/x2/x2-shared-08c7b1.md)
stores the owner mode before the first slot search at `$07:93F8`. The six
roles use subtypes 12, 10, 8, 6, 4 and 2 in scan order. Subtype 10 handles
the target separately. The other five store byte offsets 0, 4, 14, 24
and 32 into the vector at `$7F:BE00`. The final offset after success is 40.
Six roles and twenty children require ten actor records and sixteen small
records. The owner and a separate small record are outside that count.

## One vacancy before or after assembly

Reserve the five actor slots following the owner, using the second header
byte so the allocator sees them as occupied and the scheduler skips them.
Point the four unused vector entries at valid reserved small records. These
are diagnostic destinations for writes. The test makes no assumption about
the initial contents of an unused vector in the game. Change only the visit
on which the first reservation is released.

| Release | Vector bytes used | Live actors besides owner | Live small slots | Last group |
| --- | ---: | ---: | ---: | --- |
| Before search on 39 | 40 | 10 | 17 | Foot and three small links |
| After assembly on 45 | 32 | 9 | 14 | Missing through the command on 121 |

On 39 the late-release control runs all six role searches and five group
requests. Only the last request fails. Its role already stored mode 2 and
offset 32. No further assembly request occurs through 121, even after the
vacancy on 45. The four reserved destinations move to Y 2, 3 and 510 on
visits 44, 45 and 120. Their occupancy words stay unchanged.

On 121 the last role runs `$07:9B03` and `$07:9B09` before propagating its
own movement at `$07:9AAA`. In both controls the final destination now has
Y 1350 and upward speed −832 in 1/256 pixels. Only the allocated small
record then gets its own turn. It reaches Y 1353, while the reserved
destination stays at Y 1350.

The source comparison is against XSharp commit `999a448e`.

- `XSharp.Bosses.X2/Mechaniloid.cs` lines 156–175 and 213 retain accepted
  slots and leave the controller in assembly on failure. A later visit
  calls the reservation loop again.
- `MechaniloidPart.cs` lines 53–60 choose an actor slot for the six roles,
  hands and feet. The other pieces use the small pool.
- `XSharp.Tests/X2MechaniloidTests.cs` lines 113–130 create five additional
  reservations, release one later and expect 26 distinct pieces in battle.
  The test uses the engine's own loading interval. The comparison here
  holds the reservation count and release order fixed across implementations.
  It does not synchronize their clocks or report a managed test run.

## When the vector is reused

The [constructor](../native-code/x2/x2-shared-08c7b1.md#08c7b1) reads a
family offset and eight relative group offsets in bank six. In total
`$06:A15D` through `$06:A2A8` contains 18 directory bytes, eight counts and
34 nine-byte records. The count and pool reads overlap the next byte.
The CPU masks the high byte and advances one. The direct layout controls
exercise all eight selectors. Only the first five allocate during assembly.
[Refresh](../native-code/x2/x2-shared-08c861.md) keeps the existing address,
ID, subtype, fractions and queue and writes the attribute and integer position.

Pool failure and a full 64-byte vector both invoke `$08:C8D1`. It clears the
two header bytes of each slot already claimed for this group. The caller
restores the cursor and the original status. The role, addresses and later
slot fields survive. With only six available small slots, three failures
give offsets 0, 4, 4, 4 and 12. On 43 three roles apply the same one-pixel
delta to all five repeated destinations. The inactive record at `$0F18`
also moves three pixels. This explains why counting only the remaining
active slots misses the first movement error.
