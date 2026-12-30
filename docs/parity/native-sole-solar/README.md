# B91. Sole Solar's stem in Wire Sponge

At stage 02 event 11, a stationary player at (1096,840) and an actor at (1032,904) are enough to see the first discrepancy in state. Count the camera crossing separately, then count initialization as visit 0. On visit 1 the original allocates a small object at $1818 and writes its address to body +$33. The body submits on this visit. The stem first submits on **visit 2**, at (1032,936), before any upward movement.

In the read-only XSharp snapshot `999a448e`, `XSharp.Enemies.X2/Enemies/Functional/SoleSolar.cs` lines 55–67 initialize the body. Lines 83–87 check capacity and enter Dormant on the first controller update. This omits the reservation, the separate selector and the subsequent stem submissions. Lines 266 and 323–327 check a global entity count and display one body pose. Inspect the missing link first when comparing the suspended turret.

## Reservation and attachment

The seven stage rows are actual camera-column admissions. Each is a separate room state with a controlled player and resource set. A second earlier row in the same column explains the exception at event 86.

| Event | Body | Player side | First stem | Anchor at rest |
|---:|---|---|---|---|
| 10 | $0D18 | right | $1818 | (904,984) |
| 11 | $0D18 | right | $1818 | (1032,936) |
| 14 | $0D18 | right | $1818 | (1224,984) |
| 19 | $0D18 | right | $1818 | (1304,984) |
| 84 | $0D18 | right | $1818 | (4608,456) |
| 86 | $0D58 | right | $1838 | (4744,464) |
| 88 | $0D18 | right | $1818 | (4912,424) |

At event 86 the preceding ID $21 in column $94 takes the first actor and small slots. The stem always uses body X and body Y + 32. The original copies whole words, leaving the slot's two fractions alone. The charge effect uses +$35 and follows X,Y with no bias.

## Key and submission order

The stage-02 loader is run separately to completion for selectors 0, 1 and 5. During its waits only the scheduler and loader advance. The camera controls use the observed key $15 pair for set 0 at events 10, 11, 14, set 1 at 19 and set 5 at 84, 86, 88. This checks selection and publication without assuming a continuous trip through the loading triggers.

| Set | Descriptor for key $15 | Wait polls | $7F8215 | $7F8315 |
|---:|---|---:|---|---|
| 0 | $2A:B65F | 12 | $60 | $2D |
| 1 | $2A:B678 | 12 | $60 | $2D |
| 5 | $2A:B6D0 | 11 | $00 | $29 |

Each also publishes $2B at key $3C for the [B90 orb](../native-weather/README.md). These are addressing and attribute bytes. No source graphics, color values or displayed pixels are compared.

The body selects sheet and key $15. At setup the stem and charge take masked flags, then read the low index and low attribute nibble by key. A controlled change between the body and small scans affects only the new object. Forcing a nonzero mask $0E in the reserved slot suppresses the low-nibble lookup. With the player on the right the body gains $40 **after** stem creation. That turn leaves the stem facing bit unchanged. Odd charging ticks briefly clear the body's palette mask while both links retain theirs.

| Object | Setup | Selector on sheet $15 | First cursor | List | Count |
|---|---|---|---|---|---|
| Body | actor $1A | $00 | $B066 | $0780 | $EA |
| Stem | effect $10, subtype $09 | $1B | $B168 | $07C0 | $EB |
| Charge | effect $10, subtype $0A | $1C | $B16D | $0740 | $E9 |

The two nested bytes both start at $0C. The low one dispatches to $03:EB98. The high one enables submission after advancing. A zero high-byte control still reaches the advance. Each visible object checks its own list. A full 32-entry stem list skips the pointer write with +$0E still $81. The next empty list accepts the same slot. These are CPU submissions, without a final pixel-priority assertion.

At body screen Y 207 both actor and stem submit. At 208 the stem alone misses because its screen Y reaches 240. Conversely at −48 and −17 the stem alone submits. The common horizontal window is −32 through 287. None of the inner misses releases the reservation.

## Full height cycle at event 11

The light value starts at 0, changes to 2 before visit 151 and returns to 0 before 250. The player remains at (1096,840). Every update checks the link, both coordinates and all three list memberships.

| Visit | Body Y | Stem Y | Observation |
|---:|---:|---:|---|
| 1 | 904 | 936 | Stem reserved and set up |
| 2 | 904 | 936 | First stem submission |
| 18–81 | 903→840 | 935→872 | 64 upward steps |
| 142 | 840 | 872 | Charge set up at $1838 |
| 143–151 | 840 | 872 | Three separate submissions |
| 152 | 840 | 872 | Charge and its link cleared |
| 222 | 840 | 872 | Downward velocity armed |
| 223–286 | 841→904 | 873→936 | 64 downward steps |
| 287–288 | 904 | 936 | Dormant then wake |
| 304 | 903 | 935 | Same stem on the next rise |

An alternative charged buster branch from visit 142 reaches fatal contact on 154. On 155 the active stem receives selector $1D in its command byte. Its established sheet, key and list stay intact while its cursor changes to $B187. The charge is released. On 157 the stem follows the first downward step.

The [annotated instructions](../native-code/x2/x2-shared-03eb98.md) and [CPU controls](../../../tools/parity/test_x2_solar_stem.py) supplement the [body review](../native-code/x2/x2-actor-sole-solar.md). The checks use the pinned USA input, the actual placement and the regular actor and small-object passes. They do not simulate a complete video frame.
