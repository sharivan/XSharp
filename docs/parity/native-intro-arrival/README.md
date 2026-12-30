# B107 · X2 Intro Stage arrival

The [CPU listing](../native-code/x2/x2-shared-08954c.md) and
[retry tests](../../../tools/parity/test_x2_intro_arrival.py) distinguish a
new stage load, a retry at point zero and retries at both later points. All
three [package coordinates](../native-checkpoints/README.md) agree with
the native initial copy. Only point zero changes X before Ready ends.

## First difference to check in XSharp

In the XSharp source at `999a448e642383ac27becbd99b747a622864db12`,
`ReadyHUD.OnAnimationEnd` calls `SpawnPlayer` at
`XSharp/Engine/Entities/HUD/ReadyHUD.cs:115`. The package path at
`XSharp/Engine/BaseEngine.cs:2838–2855` takes both origins from the
checkpoint. `XSharp/Engine/Entities/Player.cs:1711–1806` sets the
downward teleport speed and enters `SPAWN`. The subsequent
`FinishX2Ready` in `XSharp/Engine/Demos/X2SceneryImport.cs:80` advances
the clock and scenery.

**At the ordinary package handoff for 00/0**, those checkpoint origins
are player (128,384) and camera (0,512). The CPU is already at **(660,384)**
and **(652,512)**. The first drift relative to the copied coordinates occurs
on the second repeated Ready visit. This is a source comparison. Test the
actual host at the same boundary before attributing an empty screen to
rendering.

Count Ready visits at `$00:98B7`, after the initial allocation. The
resource byte at `$1F18` and stage at `$1FAD` are both zero. The camera
uses the old effective left limit before advancing it by four. Its X equals
four times the number of preceding visits. Player X is the greater of 128
and camera X plus eight.

| Repeated visit | Player X | Camera X | Left limit on return |
| ---: | ---: | ---: | ---: |
| 1 | 128 | 0 | 4 |
| 2 | 128 | 4 | 8 |
| 31 | 128 | 120 | 124 |
| 32 | 132 | 124 | 128 |
| 164 | 660 | 652 | 656 |

## Checkpoint controls

`$00:976C` explicitly resets a supplied point two on a fresh load.
With a spare life, `$00:99AA` takes a different path. The clear loop
erases the old riders and `$1F53` while retaining `$1FB4`, `$1FB5`
and the logic clock. Each marker was admitted by a separate horizontal
camera sweep starting from the same setup. Its controller sampled the
prior pixel, equality and the next pixel.

| Arrival | Marker condition | Player and camera at release | First two player actions | New ID $14 records on visit two |
| --- | --- | --- | --- | --- |
| Fresh point zero | Stage reset, override zero | (660,384), (652,512) | $5A/00 → $5A/02 | Parameters 0 and 1 |
| Retry at zero | Neither marker committed | (660,384), (652,512) | $5A/00 → $5A/02 | Parameters 0 and 1 |
| Retry at one | Event 6, $29:D422, X > 4192 | (4288,512), (4160,512) | $22/00 → $22/02 | None |
| Retry at two | Event 63, $29:D5D5, X > 7232 | (7304,0), (7168,0) | $22/00 → $22/02 | None |

At `$08:954C` the player tests stage OR checkpoint. That check is
independent of the Ready resource test. The three scripted points
[00/3 through 00/5](../native-code/x2/x2-additional-checkpoints-00.md)
also bypass this ride. A single free small slot creates only the bike.
With no free slots the player still receives the scripted position.

## When the partner arrives

Count gameplay visits again from one. Submission means that the CPU
wrote a slot address to a display queue. A renderer still has to draw it.

| Visit | Actor and order |
| ---: | --- |
| 1 | X is 664. Action $5A is selected. Neither ID $14 record exists yet. |
| 2 | Player placement starts at (624,659), then camera correction moves X to 668. The bike at $1838 submits to $07C0. The partner at $1858 starts at (612,649), 48 pixels behind camera X. |
| 147 | Player X reaches 1538. The partner arms eight pixels per visit at X 1362. |
| 155 | The partner first submits to $0840, at X 1426 with camera X 1458. |
| 256 | The partner passes player X plus 32, creates parameter two and exchanges slot pointers. The later record at $1918 moves four pixels left immediately. |
| 258–289 | The linked record submits to $07C0. Crossing on 268 reaches the command request at $08:E0F3. The partner replaces its link with two counters and reduces speed to five. The other record pauses for visit 269. |
| 290–292 | The linked slot loses the submission flag, marks retirement, then clears. |
| 358 | At camera X plus 96 the partner stays at X 2772 and starts a 30-visit delay. |
| 388–389 | At X 2917 the partner makes one last submission and requests one $2B record in this run. On the next visit it clears. |
| 528–692 | The [bike, enemy and player handoff](../native-intro-effects/README.md) proceeds separately. The bike posts four and reaches the request site at $2A:F6C3 on 556. The enemy consumes four on 557. Player action clears on 692. |

The partner enters the submission queue 153 visits after creation.
Showing both vehicles at the same time from the first update would
change their entrance. The source-level `X2IntroBikeSignal` in
`XSharp.Enemies.X2` tracks one origin and one release. Its caller in
`X2ActorDispatcher.cs:550–558` can request command $29. The registration
test in `Roster.cs:61–65` checks an introductory Cannon Driver and stage
zero. It has no checkpoint condition there. As a separate control, if a
fresh signal receives a stationary player at 4288 or 7304, its first
three calls enter Following, Detached and Broken. Check whether the
signal is actually armed on those retries before treating that conditional
result as a runtime failure.

## Scope

Run `python -B tools/parity/test_x2_intro_arrival.py` and
`python -B tools/parity/test_x2_intro_effects.py` with
`XSHARP_TEST_ROM_X2` pointing at the verified headerless USA image.
The first test supplies the loader inputs, drained presentation queues,
brightness completion, marker camera samples, life count and final death
wait. For partner timing the generator starts at $634B and the player
receives the same protection as the retained Cannon Driver capture from
gameplay visit 202. Commands are identified only by CPU request sites.
No live sound, graphics, hardware timing or complete movie comparison is
claimed. Check Windows output on a fresh load and all three retries,
including restoration while the partner is still off camera.
