# B167 · Strike Chain against the Pararoid S-38 assembly

In X2 USA, a single charged hook strikes the armor three times on the
way out. For three more visits the body intercepts the hook, then the
armor takes two hits on the way back. The armor survives at **25 HP**.
A compiled XSharp control at b278f85d follows the same tips but spends
all 30 HP by the eighth armor hit. Three separate observations help
explain this result.

* The native body can intercept while the armor is intact.
* The native armor loses one point per charged hit and five per ordinary
  hit. The tested XSharp class resolves four and two.
* A left-facing XSharp armor presents a horizontal offset two pixels to
  the right of the native receiver. This matters on an ordinary edge hit.

## Eight independent openings

The [CPU control](../../../tools/parity/native_x2_chain_assembly.py)
reuses the [marker 118 encounter](../../../tools/parity/test_x2_pararoid_tube.py)
in stage 01 and the four scan slots in
[B95/B97](../../../tools/parity/test_x2_pararoid_receivers.py). The camera
is held at (3840,1792), with the same player entry and local visit numbers
starting at 2197. Fork the neutral prefix before each branch. The controls
below use the actual input reader, player, actors and late weapon pass.
They supply weapon 12, player +$67 = 2 and energy word $1FC4 = $DC00 on
the launch visit. No placement, HP or weapon position changes follow.

* Ordinary branches walk right for the indicated number of visits before
  launch and hold fire and right from launch to retirement.
* Charged branches supply queued code 4 at player +$59 on the launch visit
  and leave the pad neutral. The player remains at (3914,1967). This
  isolates the charged release from its charge history.

| Launch | Walk | Hook | Actual accepted scans, inclusive | Armor HP left | Total energy debit |
| ---: | ---: | --- | --- | ---: | ---: |
| 2475 | 0 | Ordinary | 2493 upper | 30 | 256 |
| 2505 | 0 | Ordinary | Miss through retirement | 30 | 128 |
| 2505 | 6 | Ordinary | 2520 armor at tip (4017,1962) | 25 | 256 |
| 2505 | 12 | Ordinary | 2518 armor at tip (4014,1963) | 25 | 256 |
| 2550 | 18 | Ordinary | 2563 feet | 30 | 256 |
| 2452 | 0 | Charged | 2477–80 upper, 2481–82 body, 2483–86 upper | 30 | 288 |
| 2475 | 0 | Charged | 2500 upper, 2501–03 armor, 2504–06 body, 2507–08 armor | 25 | 272 |
| 2530 | 0 | Charged | 2556–57 armor, 2558 feet, 2559–60 body, 2561 feet | 28 | 224 |

### How the first receiver wins

At $08:D79A the order is body $0D18, upper $0D98, armor $0E58 and
feet $0F18. Their bank 06 descriptors are $C33E, $C3FD, $C3C5 and
$C41B. Use the origins **at each scan**. The first two origins can
still lag the others. At visit 2505 of the middle charged run the body
is at (4034,1973) while the armor is at (4032,1973).

The first response sets weapon +$30. No second receiver reaches the
lookup on that pass. The test counts suppressed candidates in two ways.
It measures integer overlaps independently and, only in an isolated copy
at each later scan, clears that single inhibit byte and runs the scanner.
The copy never feeds the encounter. At 2481 and 2482 of the earliest
charged run, upper and armor both qualify behind the body. At 2504–06 of
the middle run the armor qualifies behind the body. At 2559–60 of the
last run the feet qualify behind it.

At $08:DAD4 the accumulator is eight bits, indices are 16 bits, DB is 06
and X is the weapon slot $10D8. Add the row's offset and weapon ID to
$06:F3A4. Body and guards use row 0. Armor uses row 3.

| Receiver | Ordinary $0C | Charged $15 | At $08:DB38 | At $08:DB78 |
| --- | --- | --- | --- | --- |
| Body or guard | $06:F462 = $80 | $06:F46B = $80 | Routine 4, phase 0 | A low 0, NVZ mask $42 |
| Armor | $06:F4D4 = 5 | $06:F4DD = 1 | Routine 8, phase 0 | A low 1, NVZ mask 0 |

Armor +$27 goes from 30 to $9D after the first charged hit. The next
scan sees $9D, then $08:DAD4 sees 29 and the result is $9C. The high
bit does not prevent a new strike. Each charged response costs 16 after
the initial 128. The late pass restores the phase, clears inhibition and
saves the resulting phase. Even contacts on the turning visit follow
the same sequence. The ordinary hook pays 128 after contact, enters
routine 10 with inhibition still set and retires on the next visit.

## Complete controller pass in the second room

The [combined test](../../../XSharp.Tests/X2PararoidWeaponPassTests.cs)
starts the player on the stage 01 foreground and runs the approach
from visit 2197 for each of the eight branches. The dispatcher starts
at 99 before increment. On the CPU, `$00:CE8C` increments `$09CC` before
`$04:8541` checks bit 2. The first visit therefore uses 100. Starting one
count earlier shifts the two-pixel shake. Both tests keep a stationary
camera. The player moves under its own physics, with right and fire held
on the ordinary shots. The charged controls start with a prepared release.

On visit 2506, the incoming tip is at (4026,1964). The parasite begins at
(4034,1973). `$01:C6C3` reads the chassis facing and `$01:C672/$C677`
copy the integer coordinates (4032,1973) before the weapon check at
`$01:C32D`. The upper guard sees the same origin. The chassis advances
to (4034,1972). The armor copies that later pair at `$04:8A48/$8A4D`
and tests at `$04:8A58`. The feet share this position. The body intercepts
first, preserving 27 HP until the two final armor hits on 2507 and 2508.

The first engine trial left 24 HP instead of 25. It tested the parasite
two pixels too far right, so the armor also took damage on 2506. The
armor's own update then replaced the moved position with the parent's.
XSharp now reads the attached chassis before the body scan and keeps the
center at the position used by its own scan.

The [CPU replay](../../../tools/parity/test_x2_chain_assembly.py)
and the combined test compare 243 visits. Each digest contains 17
little-endian signed 32-bit integers per visit, in this order.

* Player X and Y, gun pose, tip X and Y, routine and phase after the late pass.
* Total energy spent on that visit and armor HP before the first response.
* Integer X and Y for the body, upper guard, armor and feet in scan order.

A retired hook reports routine and phase zero. The tests separately
check the weapon lifetime, final armor HP and energy cost. They do not
verify a whole movie.

## Recycled chassis and receiver order

The [second approach](b164-pararoid-return.md) can allocate the
parasite at `$0DD8` before debris frees `$0D18` for the chassis. To
isolate allocation from player movement the CPU comparison starts
marker 118 in each of five slots, then lets the game allocate all the
children. Only the initial parent slot changes. The controls cover
five positions of the body relative to the chassis and guards.
The table gives the result of the charged release at visit 2475.

| Parent | Chassis | Receiver order | Armor HP at retirement |
| --- | --- | --- | ---: |
| $0D18 | $0D58 | Body, upper, armor, feet | 25 |
| $0D58 | $0D18 | Body, upper, armor, feet | 27 |
| $0DD8 | $0D18 | Upper, body, armor, feet | 27 |
| $0E98 | $0D18 | Upper, armor, body, feet | 23 |
| $0F98 | $0D18 | Upper, armor, feet, body | 23 |

With the parent at `$0DD8` on visit 2506, the upper guard scans at
(4034,1973). The body has to read (4032,1973) from the chassis that
already moved. Reading the previous position allowed one extra hit
through and left 26 HP. With the parent at `$0E98` or `$0F98`, the armor
at `$0E18` scans before the body and can claim the same tip. The ordinary
shot at 2505 without a lead-in walk also changes. It misses the armor
in the first layout, but reaches it at 2524 and retires at 2525 with
the parent at `$0DD8`.

The dispatcher now interleaves the body scan with the three linked
receivers when the chassis runs first. It uses the center visual's
allocated slot for the armor. This only orders weapon checks.
The [fixture](../../../XSharp.Tests/Fixtures/Enemies/pararoid-s38-strike-chain.csv)
covers all eight openings at `$0D18` and `$0DD8` plus three charged
openings at each other address. That makes 25 trajectories and 908
visits including the original 243. The engine test observes each scan
without claiming the tip. It checks the identity and order of all four
slots even when the same coordinates or final HP could mask a swap.
The first and third layouts model observed allocations. The remaining
three are controlled substitutions. Charge buildup, a moving camera
and the later rebuild cycle remain separate checks.

## Compiled comparison

The [managed control](../../../tools/parity/managed_x2_chain_assembly.py)
uses revision `b278f85d130287be3f85d863e2b8356148211937`. It supplies
the player coordinates, previous X, gun poses and the four receiver
origins from the native visits. It supplies **no hook coordinates**.
The XSharp gun table and Strike Chain controller reconstruct launch,
movement and return. Of 243 incoming tip comparisons, 242 match. The
exception is the visit after the ordinary edge miss described below.

### Left-facing armor

`PararoidS38Junk.Initialize` selects left. The limbs use left as their
default, while the armor inherits right. On spawn the armor adopts the
body's left facing. `Entity.Hitbox` then mirrors the armor's local box.
Its horizontal bounds become −13 through +15. Native $06:C3C5 gives −15
through +13. Vertical bounds are −35 through +9 in both cases.

In the twelve-step approach, the tip arrives at (4014,1963) with radius
five on visit 2518. The armor is at (4034,1966). Both the XSharp
`TouchingBox` overlap and the inclusive projectile test fail at a
two-pixel gap. Undoing the mirror for the direct intersection test alone
accepts the native edge. The actual XSharp hook continues to (4020,1963)
on 2519 and hits for two. The CPU has already accepted the hit for five,
stopped at X 4014 and inhibited another hit. Six walking visits instead
of twelve place the tip inside both boxes at 2520. Both accept on that
visit, for two and five respectively. This isolates the box discrepancy
from the damage amount. The earlier [Spin Wheel control](b167-spin-assembly.md)
uses a freshly constructed armor without this left-facing spawn.

### The body during continuous overlap

In the middle charged case, 2500 goes to the upper guard in both runs.
At 2501 the XSharp armor has 26 HP against 29 in the CPU run.
At 2503–06 the XSharp weapon's direct test accepts both body and armor.
The body has `CheckTouchingEntities` off after `EnableCombat`. Applying
that candidate filter lets the armor take the hit on all four visits.
The body also has a different box, bounded by (−3,−6) and (+2,+6) in
the managed fixture. Flipping a single filter would leave that geometry
difference.

| Visit | CPU receiver | CPU armor HP | XSharp receiver | XSharp armor HP |
| ---: | --- | ---: | --- | ---: |
| 2501 | Armor | 29 | Armor | 26 |
| 2502 | Armor | 28 | Armor | 22 |
| 2503 | Armor | 27 | Armor | 18 |
| 2504 | Body | 27 | Armor | 14 |
| 2505 | Body | 27 | Armor | 10 |
| 2506 | Body | 27 | Armor | 6 |
| 2507 | Armor | 26 | Armor | 2 |
| 2508 | Armor | 25 | Armor | 0 |

XSharp requests the lethal response at 2508. Armor contact goes off,
then the next component advance disables both guards. The other charged
openings retain 30 and 22 HP, versus 30 and 28 on the CPU. In those
runs the managed guards handle the two turns that the native body
intercepts. Ordinary upper, feet and no-contact controls agree.

### Reproduction and boundaries

From the repository root, with the approved X2 USA image in
`XSHARP_TEST_ROM_X2`, use the
[opt-in checks](../../../tools/parity/test_x2_chain_assembly.py).

```sh
python tools/parity/test_x2_chain_assembly.py --replay
python tools/parity/test_x2_chain_assembly.py --managed
```

The second command includes the first. It adds .NET 9, the pinned Git
object and an existing `XSHARP_TEST_CLOCK_BUILD` with dependencies and
portable symbols. The local projection omitted the unrelated
`X3GravityWellLightTests.cs`. Assembly IDs, selected source hashes and
six enemy metadata resources are checked before the trial.

`PreparePararoidPieces` supplies the linked actors. The fixture marks
the parent live at 36 HP, enables combat, refreshes its assembled profile
and uses the spawned armor's own 30 HP. It advances attachment and
armor at the given anchors, checks all four origins and offers candidates
in native order through the enabled flag, `CheckTouching` and
`OnStartTouch` or `OnTouching`. A controller step follows each pass
in an unobstructed world with no pickups. The observer records box
overlap separately. Asset preloading and playback are outside this
fixture. It does not run a level, the complete broad phase, the
parent's later detach and rebuild sequence or an input movie.
