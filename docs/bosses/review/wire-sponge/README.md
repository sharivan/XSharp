# Wire Sponge in the X2 stage 02 room

The placed event at (6272,135) is type 3, object $23, variant zero. The
existing packaged and editable maps retain that event. The X2 module registers
the body for the second door. Stage 12 still needs a teleporter dispatcher.
Selecting the first placed rematch would bind the wrong boss in a shared room.

The [room study](../../encounters/X2-WireSponge.md) records the CPU entry
points. The [body controller](../X2-WireSponge.md) handles decisions and
movement. The following studies cover the services around it.

| Study | Scope |
| --- | --- |
| [Terrain](Terrain.md) | Room geometry, landing and the floor probe |
| [Contact](Contact.md) | Mirrored hitboxes, receivers and accepted damage |
| [Hooks](Hooks.md) | Entry, pull, guard, ceiling, links, sparks and debris |
| [Projectiles](Projectiles.md) | Seeds, segments, lightning, flash and aura |
| [Art](Art.md) | Group $3E, 113 poses, hotspots and palettes |
| [Timing](Timing.md) | 54 selectors, marker clocks and the split finish |

## Host ordering

The body acts first. It tests player contact, then the current receiver against
weapons before decrementing hit time. The hook publishes its acknowledgement
for the following body update. Links read their corresponding hook.
Projectile and small-effect slots use the optional original slot policy at
$1318 and $1818. The room uses the common X2 sound bank and overlay $58.
The $04:A56E and $04:A5B7 cues fire even if the effect cannot allocate.
On an ordinary defeat, $04:A6F3 selects the pose on the update after
the hit. The next visit starts a 60-update hold. The palette task starts
63 body updates after the hit. Column $0B inserts a fall, landing pause,
cut and two-piece drift before handing off. See the [shared X2 defeat
timeline](../X2-BossDefeat.md) for the effect and completion clocks.

## Repeatable checks

Run the X2/02 checkpoint 2 case with `--wire-sponge` in XSharp.LevelSmoke.
The packaged stage runs without a ROM. The test walks X through the second
door and observes the following milestones, counted from the settled checkpoint.

| Update | Observation |
| ---: | --- |
| 295 | Boss admitted after door closure |
| 296 | Descent starts at (6352,0) |
| 378 | Landing at (6352,166) after 82 movements |
| 400 | Entry hook snaps to the body |
| 499 | Two-tick health cadence begins |
| 565 | Battle music, 32 HP and unlocked player |
| 685 | First combat hook in this run |
| 1207 | Seed allocation |
| 3025 | Six-hundred-update boost starts |
| 4159 | Standard defeat clears the encounter |

The smoke test uses God Mode after the introduction, places buster shots
and injects a $0B receiver probe for the alternate final hit. It verifies
114 consecutive body, player, camera, RNG and projectile samples after
restoring a hook snapshot. A second snapshot at two HP exercises both
finishes. In this run the cut reached the explosion after 184 updates.

These are regression observations for XSharp. Whole-scene movie parity,
rendered layer order, audible mixing, competition for scarce slots and
the stage 12 teleporter remain unverified. The [symbol catalog](../../../../MegaEDXCore/Research/mmx2-wire-sponge.json)
identifies 95 spans of the reviewed US image. HunterBaseStudio imports the
same catalog and the textual studies through `tools/parity/sync_studio_research.py`.
