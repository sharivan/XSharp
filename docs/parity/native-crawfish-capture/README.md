# X3 Crush Crawfish and Triad Thunder on the same visit

The first body dash can request capture during the same update in which
a Triad node hits the boss. This is the body attack, separate from the
detached pincer. In the recorded trials, 126 of 126
matched visits agree on the boss's X, Y, mode, action, step, timer,
health and cooldown. There are 6 decisions where both sides
attempt to grab and disagree on the handoff.

At X=6290 with Shot on t3, the CPU first executes player action $16 at
t12. The managed controller first attempts to grab on
t11 and first requests release on t11.
At the end of t13, CPU and managed player HP are 16
and 15. With Shot on t4, the final HP
values are 15 and 16.

## First occurrences and controls

C denotes the CPU and M the managed fixture. Times count from the first
combat visit, t0. A dash means the input was absent or the condition did
not occur through t13. Hit is the first boss HP debit. Replace is an
additional nonzero write overwriting $96 on the same visit. Active is
the first CPU $16 action, owner the first managed assignment. Split
compares a retained $96 at the end of a grab visit against actual managed
ownership, even though the CPU action runs on the following visit.

| Initial X | Shot | Grab C | Grab M | Hit C | Hit M | Replace C | Active C | Owner M | Release M | Split | HP C | HP M |
|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 6290 | 2 | – | – | 10 | 10 | – | – | – | – | – | 16 | 16 |
| 6290 | 3 | 11 | 11 | 11 | 11 | – | 12 | – | 11 | 11 | 16 | 15 |
| 6290 | 4 | 11 | 11 | 12 | 12 | 11 | – | 11 | 12 | 11 | 15 | 16 |
| 6290 | – | 11 | 11 | – | – | 11 | – | 11 | – | 11 | 15 | 16 |
| 6289 | 3 | – | – | 11 | 11 | – | – | – | – | – | 16 | 16 |
| 6291 | 3 | 11 | 11 | 11 | 11 | – | 12 | – | 11 | 11 | 16 | 15 |
| 6288 | 4 | 12 | 12 | 12 | 12 | – | 13 | – | 12 | 12 | 16 | 15 |
| 6287 | 4 | 12 | 12 | 12 | 12 | – | 13 | – | 12 | 12 | 16 | 15 |
| 6286 | 4 | – | – | 12 | 12 | – | – | – | – | – | 16 | 16 |

## CPU evidence

The pinned X3 USA foreground for stage 6 supplies the floor beneath X
at Y=1711. The camera stays at (6144,1536), the player has 16 HP, the
uncharged weapon selector is 6 and $1FBF is $5C00. Family 3 event 127
at (6176,1664) supplies the $54 body. The test starts from room-ready
positioning and jumps to the final health pulse with body Y=1703.
Combat starts at (6336,1703) with 32 HP. No other placements, entrance
dialogue or physical pad polling run. The ordinary $00:D957 scheduler
sees held and fresh Shot on just one pass, with no substituted combat
calls. Transfer cursors are cleared between visits.

- At X=6290 on t11, $03:D30D accepts the 40-pixel separation after the
  dash. With X=6289 the 41-pixel gap misses. On t12 the analogous edge
  is between X=6287 and X=6286. $03:D31A (file $01D31A) calls
  $04:D034 (file $025034) and writes $96 to $0A7B after the player ran.
- With Shot on t3, the leading node reaches (6290,1671) on t11.
  $03:D1EF calls $04:CB74. Column 9 against receiver $17 removes
  three HP, bypassing $03:D20B. The nonlethal weakness test at
  $03:D296 (file $01D296) reads the current $09DA, still zero, and
  branches over $03:D29D. At t12 $04:9353 runs with the new action
  $16, while the boss takes its recovery path instead of $03:D352.
- With Shot on t4 or without a shot at X=6290, the t11 body-contact
  path reaches $04:CD74. The player loses one HP and $8E overwrites
  $96. At t12 the boss writes the held coordinates at $03:D352 while
  the player executes $0E. A weakness at that point still skips release.
- Separate CPU tests seed +$30=1 and +$6B. A count of 11 permits this
  contact. At 12, $04:801B caches the inhibition in +$8A before the
  counter expires. $04:CB46 redirects the contact to an absent alternate
  target. At 13, $03:D209 skips contact. With an established $16 at t12,
  $03:D29D calls $04:D0C0, posting $88 for t13. A separate 3-HP boss
  takes $03:D244 on t11 and posts $9E on t12. These are CPU controls
  outside the nine paired cases.

See the [body dispatch](../native-code/x3/x3-actor-54.md),
[player directory](../native-code/x3/x3-shared-04823f.md) and
[contact review](../../bosses/review/crush-crawfish/Contact.md).

## Managed measurement and limits

The fixture uses the X3 player profile and the original object slots.
It translates the camera to (0,0), supplies the player position, advances
CrushCrawfishControl through the introduction with FloorY=167, and
checks the first combat origin. A single TryFireSelectedWeapon call
creates three uncharged nodes. Their spawn and PreThink, DoFrame and
PostThink run in part order, with one common frame clock. The controller
calls CanGrab and ResolveWeapons on an actual CrushCrawfish. The latter
runs CheckFirstX3Weapon. ApplyCapture then runs on the real player.
Resource placeholders and silent mock channels satisfy the test host.

The reviewed ReceiveHit sets ReleasePlayer on simultaneous weakness
and GrabStarted. ApplyCapture checks both flags before TryCapture.
ResolveWeapons suppresses body damage while GrabStarted or HoldPlayer
is set. At X=6290 with Shot on t3, the recorded managed player first
loses HP on t12. At that point neither flag protects the managed
player. With Shot on t4 the CPU has already replaced the pending capture
by the time the weapon hits. Check the post order and the next contact
together. The managed player does not run Tick or terrain physics here.
The boss wrapper's full OnThink, the live room, rendering and inputs
after hurt or release are outside the comparison. Later position and
leader differences cannot independently establish a physics bug.

The recording used a reduced .NET 9 test project with the fixture and
matching XSharp.Tests sources linked against prebuilt research assemblies.
The managed fixture computes each path without consuming the CPU rows.
Player and node coordinates in both files are world pixels. The CPU
release column marks execution of $03:D29D. Managed release is a
controller request, which may precede any owner assignment. The native
node status is +$30 after collision and is not the managed armed flag.

- `native.csv` contains a header and the full CPU rows.
- `managed.csv` uses the shared headerless format in this order.
  `case tick x y hp bossX bossY mode state step timer health cooldown grab release hold captured accepted column nodeX nodeY armed`
- `comparison.json` stores the source fingerprints, per-case first
  occurrences and all differing visit indices for the selected fields.

Set `XSHARP_TEST_ROM_X3` and run
`python -B tools/parity/native_crawfish_capture.py` to replay.
Use `--compare-managed` for a fresh managed measurement and
`--compare-managed --write` to update the record.
