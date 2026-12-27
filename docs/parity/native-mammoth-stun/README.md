# X1 Flame Mammoth landing and player recovery

Flame Mammoth offers 30 visits of stagger on landing. On the SNES the player spends 32 visits preparing, launching and returning to the ground before the first countdown visit. The body can offer fewer than 30 if the player is initially unavailable.

Each pair is **SNES / XSharp**. Visits start at the admitted boss, including its entrance. First free means the first end-of-visit sample after an accepted request without action $36 or ownership by this boss. A dash indicates no such sample. It does not mean the player has already processed new controls.

| Blocked visits | Accepted | Count sent | First decrease | First free | Held visits |
|---:|---|---|---|---|---|
| 0 | 285 / 285 | 30 / 30 | 318 / 286 | 347 / 315 | 62 / 30 |
| 1 | 286 / 286 | 29 / 29 | 319 / 287 | 347 / 315 | 61 / 29 |
| 29 | 314 / 314 | 1 / 1 | 347 / 315 | 347 / 315 | 33 / 1 |
| 30 | — / — | — / — | — / — | — / — | 0 / 0 |

Boss step, remaining offer and both coordinates agree on 260 of 260 paired visits. The post-admission count differs on 153 visits and ownership differs on 96 visits.

## Original visit order

Use stage 04 event 94, seed $1234, camera (7807,656) and the stage terrain. Reuse the first 209 entrance visits from test_x1_boss_victory. Join an active player at (7879,687) with ground contact. Press Right on 232 through 272, then release. With an empty queue on each visit, map the raw input, refresh previous integer positions and run $81:8136 up to $81:8167, then $80:D267 up to $80:D285. This includes the enemy walker before the final floor pass. The camera and queue reset are supplied. There is no video clock here.

At t285 the actor lands at (7889 + 96/256, 671 + 255/256). $87:9732 calls $84:A008 with the remaining count. The player does not process the new action until t286. The initial script marker appears on t290. On t291 the player sets upward speed to 864. Motion starts at t292. The next floor result appears on t316 and is visible in +$5E at t317. Only step 6 at $81:92BE decrements +$85. The release on t347 clears action and step. Ordinary idle resumes at t348.

A separate native control presses Jump only on t285. The landing actor still observes the prior floor bit. On t286 action $36 sees no floor, takes step 2, rebounds on t303 and starts step 6 on t307. It releases on t337. This input case and the two wall senders are tested in test_x1_player_stagger and are outside the managed comparison.

## Controlled actor comparison

The .NET 9 fixture uses the real Mammoth.OnThink, its FlameMammothControl, the actor terrain resolver and the player's encounter ownership API. It starts at the last airborne sample t284 in combat, jump step 6, 32 HP, X = 7890 + 192/256, Y = 668 + 130/256, horizontal speed −480 and upward speed −1357. The next call resolves the landing. The supporting tiles at Y=704 are right conveyor $38 from X=7808 through the tile at X=8064. The native tile reader also verifies empty cells at X=7808..8031, Y=624..703 above the sampled belt.

The managed player is a stationary target at (7972,687) with the strict X1 profile and a supplied downward solid contact. Player motion, drawing, resource loading, prior actor admission and stage travel are outside the fixture. On nonzero controls the native $1F0C or managed InputLocked is set before t285 and cleared after the specified number of actor visits. Neither gate is inferred from normal stage play.

In build 3f93d11e the accepted request calls BeginEncounterHold. On the very next Mammoth.OnThink the private stun decreases. On t315 ReleaseStun ends the hold even for the last accepted offer of one. The comparison isolates the countdown and ownership window. It does not equate XSharp's held flag with the individual launch and rebound substates.

## Replay

Both CSV files use the native.csv column order. X and Y are absolute boss positions in 1/256 pixels. Offer is the unclaimed boss counter. Count is the player timer or the actor's private stun. Held reports whether the native action is $36 or Player.IsEncounterHeldBy returns true. Input hashes and per-field differences are in comparison.json.

Set XSHARP_TEST_ROM_X1 to the approved private image. The second command also requires .NET 9.

~~~sh
python -B tools/parity/native_mammoth_stun.py
python -B tools/parity/native_mammoth_stun.py --compare-managed
python -B -m unittest discover -s tools/parity -p 'test_x1_player_stagger.py'
python -B -m unittest discover -s tools/parity -p 'test_native_mammoth_stun.py'
~~~
