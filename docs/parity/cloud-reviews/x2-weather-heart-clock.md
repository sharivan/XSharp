# B90 · Wire Sponge weather during Heart Tank acquisition

X2 USA $00:CF2F reads $1F29 at the start of the small-slot scan.
The [Heart Tank](../native-code/x2/x2-life-cycle.md) runs later in the
item pass. The contact update still visits the positive weather owner.
The restricted loop at $00:D039 skips that owner up to and including
the update on which the item clears the gate. The logic counter advances
throughout the hold.

In the old engine a freeze on pickup suppressed the normal post-camera
selection. Both tested capacities consumed zero candidate draws on
contact instead of one. Resuming the normal update on release would
visit the weather controller one scan early. The pickup now closes
the ordinary weather visit before freezing. Each restricted update
records only the advancing logic counter. A second caller in that
same release update cannot run the selector. Unaccounted counter
gaps still invalidate the reconstructed queue.

## Boundaries

| Basic Movements sample | Incoming gate | Visit | Reconstructed refresh word |
|---:|---:|---|---:|
| 3401 | 0 | Region change | 600 |
| 3705 | 0 | Contact | 296 |
| 3706 | 1 | First omitted scan | 296 |
| 3794 | 1 | Final omitted scan, release | 296 |
| 3795 | 0 | First ordinary scan | 295 |
| 4090 | 0 | Expiry | 600 |
| 6842 | 0 | Last sample | 248 |

In CPU controls, clearing the gate or setting bit 7 of the owner
status at 3706 permits a decrement. Forcing the gate at 3795 omits
that decrement. A positive owner at capacity 26 skips 89 updates.
Capacity 31 reaches the cap after one increment and skips 85.
A full capacity rejects the pickup. Other stages keep their own
update path.

`X2WeatherHeartTests` exercises the engine callbacks and checks
the candidate draws, queue, release and next visit.
`X2WeatherHeartTraceTests` replays 6,842 steps from the initial
[Basic Movements capture](../movie-wram-receipts.json), including a
second pass with a named snapshot during the hold. There are 6,746 owner
visits, 89 omitted scans and seven repeated admissions. Checks compare
the published weather, action, phase, transition, hold, toggle and row
timer against low WRAM. The refresh word at $7F:CDB0 is absent from
that capture. Its first known reload is the region change at 1890.
The values above are reconstructed and checked at selected CPU
boundaries. The movie control supplies the captured player coordinates
and entry gates. It does not establish player physics, the complete
actor list, rain, lightning or rendered scene parity.
