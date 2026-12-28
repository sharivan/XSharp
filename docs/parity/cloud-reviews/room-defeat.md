# X3 room defeat and the X2 / X3 effect palette

## Hell Crusher

The stage 07 route entered through the door on the USA image with
BizHawk 2.11 BSNESv115+, CX4 present. The controller reached the fight
from power-on. Prepared reruns for measuring individual slots used
the same core and saved state from that route. No health, camera,
level or event writes were used. All graphics runs were muted at 100%
with clock throttle, no skipping and a 256 × 224 video buffer.

The lethal hit occurred at frame 29888 with X at (55,168) in the
room. Count an update when the logic counter at $09CC advances.
These are local observations. The offset from power-on is useful for
reproduction only.

| Frame | Visit | Event |
| ---: | ---: | --- |
| 29889 | 1 | The actor starts the 30-count delay. X can still move. |
| 29920 | 32 | $3F:E1E5 masks the ordinary pools and submits $F6/$03. X has reached (99,170). |
| 29980 | 92 | $3F:E2BA restores the pools and calls $04:D1CA to request the wait action. |
| 29981 | 93 | X enters $1E. The first 15 opaque OBJ 2 colors change. |
| 29982 | 94 | First explosion. The last starts at visit 580. |
| 30569 | 582 | Hide body, arm and treads. Continue the room hold. |
| 30633 | 614 | The actor advances to state 4/4. |
| 30693 | 674 | Release at $04:D1EF and select the return track via $06:890B[7], command $1F. |
| 30744 | 675 | First resumed player update. Ordinary OBJ 2 returns. |

A jump in progress at the freeze can still settle onto the floor during
the wait. X cannot initiate an action in that interval. There were 50
extra video samples with the same logic counter during the music
handoff. They do not add 50 steps to the worker. The engine advances
the worker on logic updates. It does not synthesize an audio load stall.

The small pool contained 43 distinct explosions (22 visits apiece)
and 61 right-drifting smoke particles (32 visits apiece). Smoke began
at visit 96, then every 4 visits through 336 on this route. The phase
depends on the clock at the lethal hit. A full pool can suppress a
particle. Allocation for smoke precedes the burst. The audio fade,
timed sprite mask and wait belong to the room actor. Removal releases
only the actor's own lock. Hotareeca uses the same worker with its own
final cleanup and the stage 04 return command $16.

## Effect graphics

Both games load indexed 4bpp graphics into the upper half of the common
OBJ page. The build reader in [StageEffectResources.targets](../../../build/StageEffectResources.targets)
takes the common page, the ordinary palette and the nine burst and six
smoke records from the local game packages. It never needs a live ROM
at runtime. X1 keeps its own graphics. The ordinary row starts at
$05:B220 in X2 and $0C:B0E0 in X3. The active worker selects $C8,
from $05:B9A0 and $0C:B760 respectively, replacing only the opaque
colors. Pixels retain their indices across the two rows.

At spawn the effects sample the player's plane. Within that plane,
bursts use queue 0 and smoke uses $FF. A restored active burst keeps
its recorded plane even when X is on a different one. The stage boss
and the two room actors can each supply the defeat palette without
requiring a stage boss in the room. Other actors and the HUD retain
their own rows.

## Regression scope

* [Original X3 worker](../../../tools/parity/test_x3_hell_crusher.py)
  and [X2 effects](../../../tools/parity/test_x2_boss_victory.py) cover
  the native routines. The tests read the supplied local images.
* [Room lifecycle](../../../XSharp.Tests/X3HellCrusherDefeatTests.cs)
  checks the 674 updates, cue order, interruptions, slot scarcity,
  stage music and palette phases.
* [Indexed assets](../../../XSharp.Tests/StageEffectArtTests.cs) and
  [runtime binding](../../../XSharp.Tests/DefeatArtBindingTests.cs)
  check the decoded indices, animation lengths and both palette states
  through the real loader for both games.

These checks cover the shared effects and the reviewed room handlers.
The final stage's special priority override and a visual survey of all
boss-specific destruction sequences remain separate checks. No
whole-scene engine movie has been certified here.
