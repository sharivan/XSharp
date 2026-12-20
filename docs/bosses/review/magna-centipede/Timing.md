# Magna Centipede timing and dispatch

The [symbol catalog](../../../../MegaEDXCore/Research/mmx2-magna-centipede.json)
records 244 spans for X2 USA SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`.
Each span has a SHA-256 digest. Addresses, flags, selectors and commands below
use hex. Ages and counts use decimal logic updates. This is a static analysis.
Live audio, image timing and complete fight parity still need a reference run.

## Animation clock

`08:C690` uses the entry at `2F:A000 + 3 * assembly` to find a table of
relative words. A selected script immediately supplies duration, marker and
pose at age zero. `08:C673` decrements the duration on an animation advance.
When the timer expires, the old marker's bit 7 selects a signed displacement
after the triple. Otherwise the next triple follows directly.

Assembly `3F` uses `2F:DD30`. Its 51 selectors have 50 distinct destinations
because `28` and `29` both point to `2F:DFB3`. Assembly `42` uses `2F:E037`.
Both of its scripts hold a single pose. The changing scale comes from
`04:B740`, which passes the transform parameters to the Cx4.

| Body script | First age with bit 7 | Action |
| --- | ---: | --- |
| `08` | 48 | Start gauge sequence. |
| `06` | 70 | The single bit-6 tick at age 46 requests all three shots. |
| `0A`, `0B` | 53, 44 | The second terminal marker requests the four tail segments. |
| `0C` | 6 | This loops until `1F53` is `F0`. |
| `0E`, `13` | 55, 32 | The first transition sounds the pull cue and the second creates role 2. |
| `10`, `11` | 7, 16 | Grip loops use marker `82` on the second pose. |
| `14` | 40 | Marker `46` at age 24 requests role 3. Age 25 starts the detached pose. |

Body actions read the current marker before advancing. `04:B352` writes the
selector with bit 7 set to the linked actor. `04:B364` consumes the mailbox,
adds `1C` and starts its own animation. Without a request the linked actor
advances independently. For example, the linked pose `24` reaches its first
terminal marker at age 64 and the body pose `08` reaches it at age 48.

## Gates within a combat turn

1. `04:ACA5` checks player HP then dispatches the current action. `04:ACAE`
   invokes terrain resolution even in grab and teleport. `08:CD5E` clears
   contact bits and invokes horizontal correction before vertical correction.
   `08:CD8D` checks the integer Y delta. When zero, `08:CD85` checks stored
   vertical velocity. The next landing or teleport action reads these flags.
   Ground wins if both floor and ceiling are set at `04:B164`.
2. `04:B379` aligns the tail before `08:D79A` scans weapons. The scan
   checks masked HP, the lock at `+30` and the active flag at `+0E`.
   Idle can select teleport on one tick and still accept a hit. Its setup
   writes `42` to `+30` on the following tick. The lock persists over
   retries. Successful reentry clears it before the scan on that same turn.
3. Lethal damage exits after cue `21`, script `12` and tail cleanup.
   A surviving hit switches from row 6 to row 5 for 90 updates or 120
   on a tail break. `04:B48D` decrements on the hit turn itself. Bit 1
   of `09CC` controls the palette flash. Expiry restores row 6 after
   that update's weapon scan.
4. `04:AD45` tests the resulting action for grab or teleport before
   contacting X. `04:B6A2` reapplies cumulative drain effects before draw.
   This branch also runs while the teleport flight suppresses body drawing.

## Sound routing

`00:851E` pans by half the source's horizontal displacement from X, clamped
to the signed range -127 through 127. `00:8549` starts at zero pan. The
following requests occur in the supplied revision.

| Command | Source | Condition |
| --- | --- | --- |
| `5B` | Overlay selection | Arrival at `04:ABCF`. |
| `27`, `1A` | Music | Only when `1F39` is nonzero, first at arrival then two ticks after the last gauge increment. |
| `70`, `71` | Body | Initial appearance or teleport landing, and end of the teleport delay respectively. |
| `15`, `09`, `21` | Body | Each gauge increment, ordinary landing and each accepted hit respectively. |
| `7B`, `51` | Body, centered respectively | Issued before attempting projectile allocation. |
| `52` | Segment | Positive multiples of 16 left in orbit. |
| `53` | Segment | Strike launch and arrival back at the tail. |
| `72`, `73` | Body | Pull windup transition and each drain pulse reaching `70`. |
| `03` | Centered | Repeated charge cancellation on the first and subsequent drain tiers. |

The 30-tick teleport countdown includes setup. Expansion submits the current
scale before changing it. Reentry decrements both scales before testing the
horizontal threshold. `04:B147` and `04:B154` draw the movement directions
separately. `04:B1AA` makes a new draw for the retry.
