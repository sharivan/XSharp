# X3 horizontal air dash, Crablaster's shell and launched ammo

This follows [the arm orbit](p04-x3-arm-orb-order.md). The first
neon allocation error happens while X moves past Crablaster. The
shell has the right launch state and the wrong four addresses.

## Order of work

On the fourth sustained horizontal air movement, X3 USA checks
`+$0F.6` at `$04:8B22` as the dash timer goes from 13 to 12. A stop
or the other pilot skips the allocation. A full pool loses the
request. The common service at `$04:B497` reserves a short slot
and records facing. After player motion `$01:F5D6..F5DE` replaces
only the integer coordinates. The spark stays there, with its old
fractions, until action `$54` ends or the script completes. Like
the ground spark it starts hidden and uses `$3F:DA26`.

On the neon route, display 193, the successful allocation at
`$04:B4A4` precedes Crablaster's break at `$07:B889`. The spark
takes `$1878` and the four shell pieces take `$1898..18F8`.
Releasing dash, clearing just the marker, or changing just the
pilot before that dispatch gives the shell `$1878..18D8` instead.
The CPU test repeats all three mutations from the preceding state.

Once the shell slots match, the impact at `$1918` and a big ammo
drop at `$1518` expose five inverted pairs in the saved lists.
The live list adds a sixth, between ammo and the Buster at
`$10D8` on display 197. Seeding the ammo selector with 8 proves
that `$01:D3FF` overwrites it with 0 for either size. Launched
ammo now uses that queue and the stage slot's physical order.
Placed ammo and life retain their previous behavior.

## Independent checks

| CPU sample | Slot | First and last occupied | Observations |
|---|---|---|---:|
| Catfish neons | 1878 | 193–205 | 13 |
| Catfish climb | 1878 | 199–204 | 6 |
| Catfish heart | 1878 | 85–92 | 8 |
| Catfish heart | 1858 | 243–255 | 13 |
| Frost Shield | 1858 | 4102–4114 | 13 |
| Frost Shield | 1858 | 5363–5375 | 13 |

`X3AirDashSparkTests` initially failed in both directions. Three
controls for stage, interruption and capacity passed. The adjacent
movement, arm, admission, Frost and Tornado tests passed 396/396,
with 45/45 in an overlapping ammo, dispenser and Buster run.
`test_x3_horizontal_air_spark` initially missed all three trace
checks. Adding the ammo checks before changing that item exposed
five inversions at display boundaries and six inside active lists.
The suite with `test_x3_movement_sparks` and the shared-dispatcher
control then passed 11/11.

Use the private X3 USA source, captures and movies with the existing
test variables. Set `XSHARP_TEST_X3_CATFISH_NEONS_TRACE`,
`XSHARP_TEST_X3_CATFISH_HEART_TRACE` and `XSHARP_TEST_X3_FROST_TRACE`
to complete unassisted traces. The tests check the movie and scene
hashes and use the CPU lists only for comparison.

* All 524 neon shell samples agree in position, velocity, image and
  draw request. Across the entire effect pool, 712 position, 308
  velocity, 357 image, 15 draw and 111 selector discrepancies fell
  to zero. All 701 available pairs on the 17 active passes from
  190 through 206 agree. Across 702 states the saved lists have
  2,512 equal, zero inverted and 400 unavailable pairs.
* The heart and Frost effect pools gained 21 and 26 links respectively,
  leaving zero unlinked effects. Their full player metrics and all
  opening metrics, including actors, stayed unchanged. No other
  control trace contained a launched ammo owner.
* Climbing still diverges on the hold at 155, before its horizontal
  spark. The changed path adds eight claims on empty slots after
  that divergence. The control for this spark is CPU only.
* The neon route still has 80 unlinked upward sparks, plus unresolved
  follower state. These checks cover logic and submission, without a
  pixel comparison or a claim of complete movie parity.
