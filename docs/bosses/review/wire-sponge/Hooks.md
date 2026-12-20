# Wire Sponge hooks and chain links

Source is the supplied X2 USA image, SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`. The main $10 handler dispatches through $03:D5CF. Small $1F actors dispatch independently through $03:ECC3. Use one controller per occupied slot. Run the body, then the hooks, then their links. Child acknowledgements are inputs to the next body update.

## Scheduling and geometry

| Role | Hook | Links | Behavior |
| --- | --- | --- | --- |
| Entry | $03:D968 | $03:EF88 | The head starts at (+6, −32), links at (+7, −28). Every sixth falling body update releases another index. At extension zero the hook changes state and starts falling on its next visit. Speed is 2 pixels down, then 6 when the floor signal arrives. |
| Pull | $03:D5DF | $03:ECD3 | Start the head 30 pixels forward and links 26 pixels forward. Set Y from the owner minus 7. Probe the current center, then move 7 pixels horizontally on a miss. On contact request three chips, signal 1 and hold. Anchored links disappear when the boss is fewer than 18 pixels away. |
| Guard | $03:D6AF | $03:EDA0 | Selector $23 spins at the boss origin. The final spin visit enters the casting wait. The throw begins 34 pixels forward at Y − 7. On subsequent visits, probe 16 more pixels ahead. Turn around on contact or on update 20, whichever is earlier. Signal 1 at reversal and 2 when horizontal distance is at most 34 before movement. |
| Ceiling | $03:D86E | $03:EE88 | Start at (+6, −42) facing left, mirrored facing right. The links start at (+7, −38) with the same facing rule. Travel 7 pixels up after testing the center against $00:D813 and the raw material 16 pixels below it. Either an out-of-bounds center or a nonzero material triggers the anchor. |

**Landing boundary.** $03:D9B8 subtracts 41 pixels from the owner Y. Equality still runs movement. Only a strictly greater hook Y snaps both coordinates to the owner and asserts the end bit on its animation. The snap consumes the first of 20 hidden updates. Selector $23 then draws for 59 visits and retires on the sixtieth. $04:9C01 waits for this acknowledgement. The entry links use a separate 28-pixel threshold.

**Climb and release.** Anchored ceiling links save their individual Y positions. They hide while the top of the body passes the stored location. Once the owner enters its release phase, the hook and links start falling with downward acceleration 64/256. The head acknowledges 2 only below owner Y − 40. An individual link disappears below owner Y − 28.

**Extension counter.** $7F:CD90 is an unsigned byte. Horizontal and ceiling casts decrement it on alternating updates beginning with the first outward test. Guard return increments it with the same parity. Each link compares its own zero-based allocation index for equality. For entry and anchored climb the body owns the counter. Link signal $7F:CD91 remains latched across updates. The runtime scopes the counter and signal to the current attack.

## Contact and effects

The main projectile probes the player before moving. $03:DDA9 selects 2 damage, or 4 while boosted. During the spinning guard the host passes an accepted weapon result via `Interrupt()` after checking row $0A at $06:F586. This row reflects all native columns except $0B and $16 (2 damage), $23 (1), $24 (7) and $25 (127). The hook starts at 1 HP. The $7F comparison at $03:D73D applies to remaining health. All five damaging responses interrupt the spin. This removes the hook and signals $FF. $06:DF2E, $06:DF33 and $06:DF38 define the left-facing contact boxes. The entry hook and all individual links are visual only. Cue $72 is requested when a pull, guard cast or ceiling throw starts.

$03:DD53 attempts three small $2B/$51 impact particles per pull or ceiling latch. Each successful allocation consumes one nine-bit random value. For ceiling hits subtract 256, then mirror for right-facing throws. $01:F068 and $06:EC7C select group $3E, selector $27. $01:F128–F138 tests the post-increment counter against small-slot address bit 5. Slot 0 draws on odd updates and slot 1 on even updates. $03:F242 attempts a spark on selected horizontal link updates only when boosted and the low three random bits are zero. A successful projectile allocation consumes another random bit to choose a flipped spark 4 pixels above or an upright spark 4 pixels below. $03:DC9D selects $29. It deals 2 damage before its terminal marker.

`X2WireSpongeHookTests` contains revision fingerprints, boundary and trajectory tests, save continuity, and effect timing checks. They use deterministic body stimuli and synthetic map probes. Whole-scene timing, rendering and RNG alignment in a recorded encounter remain separate validation.
