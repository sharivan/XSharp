# B90 · From an orb hit to an applied climate

The [orb](README.md) updates the pending queue on the hit visit.
The [weather owner](../native-code/x2/x2-shared-07fd27.md) can spend
hundreds of visits on earlier commands before changing the applied
light. The separate projectile can move the player only on its next
pass after the owner enters action eight.

## Conditions

The [tests](../../../tools/parity/test_x2_weather_commands.py) cross
owner marker 3 and then one pedestal column. The player stands 25 pixels
left and six below the selected orb. The starting random state is
`$0D37`. Visits 0–2 include the weapon, actor and small-slot walks.
Visit 2 includes a prepared ordinary shot. After that, the tests isolate
the small-pool owner and insert the projectile walk where the link,
motion or retirement is under test. No player input or displayed field
count is implied. All numbers in the tables are decimal.

## Four commands at two pedestals

| Marker and shot | Queue after the hit | Applied light changes at `$1F53` |
| --- | --- | --- |
| 8, Bubble Splash | 0, 2, 4, 8 | 1 on 0, 0 on 21, 1 on 138, 3 on 222 |
| 8, Strike Chain | 0, 2, 0 | 1 on 0, 0 on 21, 1 on 138, 0 again on 602 |
| 22, Crystal Hunter | 0, 4, 8, 10 | 1 on 0, 3 on 106, 2 on 188 |
| 22, Speed Burner | 0, 4, 8, 6, 2 | 1 on 0, 3 on 106, 1 on 188, 0 on 270 |

The head, the public code at `$7F:CDA3`, the current action at owner
offset 2 and the applied light provide different information. For the
Bubble Splash control, the head moves to the third entry on 89. The
outgoing action is still 2. On 137 the public code remains 2 and the
working action becomes zero. On 138 the owner loads code 4, publishes
light 1 and starts the intermediate hold. On 221 it advances the head
to the fourth entry. Action 8 and light 3 arrive on 222.

Strike Chain explicitly queues zero. At marker 8 the automatic candidate
is 2 throughout. The clock is 599 after the contact visit, 1 on 600,
then expires on 601. Only then does the owner append 2, reload 600 and
clear the outgoing phase. It publishes light zero on 602.

## One subpixel changes the queue

Crossing a region boundary can override a shot before its command takes
effect. Replay the visit after Bubble Splash with controlled player X.
At 577 the owner keeps the entire queue. At 576 it truncates to the
current head, leaving only zero. Make the same change just before 138,
when the head is 4. That transition keeps its successor 8 and the new
request extends the queue with 6 and 0.

The [movement helper](../native-code/x2/x2-shared-07fd27.md#08fd4c)
can cause this crossing. Its early visit on 222 still sees action 4.
On 223, with nonzero horizontal or vertical speed, it subtracts 128
subpixels before the owner selects a region.

| X before the pass | X after the pass | Region | Resulting queue | Timer |
| --- | --- | ---: | --- | ---: |
| 577 + 127/256 | 576 + 255/256 | 3 | 0, 2, 4, 8, 6, 0 | 600 |
| 577 + 128/256 | 577 | 6 | 0, 2, 4, 8 | 378 |

Both velocity words remain unchanged. With no motion, zero masked HP,
or player action 16, 18, 74 or 76 the helper skips displacement.
Player action 88 separately skips candidate generation and the clock
in the owner visit.

## Pressure and queue controls

- At marker 22, action eight requests an actor on 106. Success writes
  ID two with subtype three followed by subtype two before any actor
  update. The 20-count hold first decrements on 136. The owner starts
  leaving on 156, clears the linked actor and `$1F55` on 187 and applies
  Crystal Hunter's light two on 188. The actor is reserved but is not
  advanced in this owner-only control.
- Fill the remaining actor slots before 106, then free one on 107.
  The owner still publishes light three on 106, skips the hold and
  does not search again. It leaves on 137 and skips the linked cleanup
  on 168. Light two arrives on 169 with `$1F55` still set.
- Exhaust the projectile slots instead at owner initialization. The
  first automatic light change still occurs on 21. A vacancy released
  on 1 does not cause another attempt to acquire the movement helper.
- Crossing owner marker 61 while marker 3 remains active retires the
  duplicate. At player X 6016 the owner finishes the visit and retires.
  The helper retires on the following projectile walk. X 6015 preserves
  both records.

The direct writer matrix covers all 16 tail positions, six current
codes, four requests and zero, one or two vacancies. Moving between
two high codes requires two vacancies even though the final tail
advances by only one. The writer stores six and then overwrites it
with the requested high code. A full ring and a duplicate request
both renew the timer. A synthetic head of 15 reads the index byte
before masking the successor, which changes the outgoing comparison.
The tests do not establish that head position during normal play.

The outdoor selector reads nine limits and their outgoing weights.
It reaches candidate offsets 0–11 and 20–27 in the boundary controls.
The terminal word at X 8193 causes no draw and leaves scratch unchanged.
At Y 1024 the selector stores zero and retains the caller's X register.

## XSharp comparison

At `999a448e`, `X2WeatherSelection.cs` agrees with the tested threshold
and preceding-weight rule. `X2WeatherTransition.cs` lines 92–116 handle
the low bands and mark other regions unavailable. Thus event 22's region
9 is already outside that path before the weapon request.
`XSharp.Enemies.X2/X2WeatherHelper.cs` lines 6–9 and 34–39 describe
and implement link and lifetime checks. The movement that changes
the region on 223 is absent from that helper. This comparison uses
the source, without a synchronized engine trace.
