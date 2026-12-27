# X2 Overdrive Ostrich body

Event `35` enters at `08:E6F9` in the supplied US revision
`637079014421563283CDED6AEAA0604597B2E33C`. Stage 07 event 99 and
stage 12 event 24 place the primary role. The controller advances one
admitted body update. Coordinates use the original integer and fraction
fields. Speeds are signed 8.8, positive upward. The fixed-point host
projection sign-extends the native integer word.

| Source | Reviewed behavior |
|---|---|
| `08:E708..E97C` | Ground and room gates, ownership bypass on stage 12, opening runner request, landing, turn, call, 60-update hold and two-update health increments. The final 32 HP check takes two more updates before the initial run. |
| `08:EA62..EAFA`, `06:CF40..CF5F` | Decision draw, special low-health volleys below 11 HP, repeat rejection and player-height override. An offscreen decision takes the return route before consuming a draw. |
| `08:EAFC..EDCA`, `08:F644` | Straight and hopping charges, health-scaled speed, acceleration phases, 32-pixel crossing and braking. The hop consumes the previous ground result. |
| `08:EDCB..EFC0`, `08:F55A..F5E2` | Single launch and five-blade volley. The single moves during release. The volley uses the low byte of distance for division by 48 and pauses movement through release. |
| `08:E97D..EA51`, `08:EFC1..F151` | Accepted hit handoff, Crystal Hunter recoil and 65-update grounded wait, offscreen runner, defeat and separate stage/rematch completion. |
| `08:F152..F3EB`, `08:F4A1..F537`, `08:F625` | Runner mailbox contract, effect requests, dust draws and facing comparison. |
| `2F:CC97`, `08:C673/C690`, `00:D98D` | Group 49 durations, markers, image indexes and loops. Landing and attack dispatch check the current marker before advancing. Gravity is applied before integration. |

## Host boundary

The host supplies the integer player and camera positions, the logic counter,
room flags, resolved terrain, a random byte supplier and optional accepted hit.
The caller owns rejection and HP debit. A Crystal Hunter hit uses the existing
damage-only contract in `XSharp/Engine/Entities/Enemies/Enemy.cs`. A shot or
runner output is a request. The runner result supplies the integer coordinates
and orientation published by the linked actor. The common defeat task signals
completion. Room outputs summarize the required admission/load/release actions.

The optional ROM regression pins the body, helper and timing regions by hash.
Other cases drive admission, movement, marker timing, health, attack selection,
emission offsets, recoil, return, defeat and serialization with synthetic terrain.

## Stage and fortress host

The X2 module binds the existing placement events to the [body](../../../XSharp.Bosses.X2/OverdriveOstrich.cs)
and the [rocket](../../../XSharp.Bosses.X2/OverdriveRocket.cs). The package
already retains both events. No hand edit of the exported maps is required.
The stage 07 gate is a regular door. The rocket delivers the player to the
upper room. Only the placed body takes ownership of the fight, on landing.
Stage 12 uses the same body with the rematch flag and no rocket. The caller
selects the rematch from the stage number. On defeat it releases the room
and requests track 2C. The stage 07 boss uses the game manager victory route.

- [Rocket](X2-OverdriveRocket.md) covers the launch, transport and palette change.
- [Runner](X2-OverdriveRunner.md) covers the arrival and return handoff.
- [Blades](X2-OverdriveBlade.md) covers both attack formations.
- [Terrain](X2-OverdriveTerrain.md) covers the arena collision probes.
- [Presentation](X2-OverdriveAtlas.md) identifies the existing sheet and limitations.

### Arena restart

The [stage 07 selector review](../../parity/native-code/x2/x2-additional-checkpoints-07.md)
identifies a fourth playable checkpoint. The body writes 3 on the
`LoadIntro` request after the room admits the encounter. Boarding, flight,
the first player lock and the stage 12 rematch leave the previous point
intact. Recording the point leaves the live camera and resources alone.
The ordinary life reload selects record 3 at $06:AA16. The separate
bank $00 sequence selects record 4 and is outside this route.

| Reload field | Value |
| --- | --- |
| X and camera | (6120,792) and (6056,792) |
| Camera bounds | X from 6056 through 7680, Y fixed at 792 |
| Background | (0,256), no force, selector $10 writes Hold through $06:A4BF |
| Graphics selectors and teleport collision delay | (0,0,2) and 8 |

The exporter counts the type 3, ID $35, subtype 0 body. The type 1
Ride Chaser shares the ID. Older exports lack the fourth record and
OBJ 0. The loader requires the supported revision, the original event
paired with a body at the same origin and matching palette-2 maps for
OBJ 1 and 9. It keeps authored records and resource sets intact.
The scenery validator requires the fourth Hold mode on a new export
and retains the three explicit modes in the original archive.

`X2OstrichArrivalTests.cs` reproduced the missing record in the exporter
and package, the unchanged point after admission and the incorrect
Half mode on restart. It checks the selectors, bounds, spawn fields,
admission and several edited packages. The full death, life decrement,
fresh encounter and first actionable frame still need a muted Windows
run alongside the rematch and the pre-admission death.

### Combat

The body receives contacts in its controller update, after movement. The
previous visibility test admits the body at screen X from -32 through 287
and Y from -16 through 239 inclusive. The regression checks all 38 entries
of each receiver row against the optional source fixture. Row 13 accepts
column 7 for three HP. Row 5 reflects it while the timer still runs.
The hit timer continues to count down inside recoil. The two internal
checks under 08:F47F..F494 let protection expire before the wait ends.

## Reproduction and limitations

Run the muted LevelSmoke host with X2/07 checkpoint 2 or X2/12 checkpoint 0
and `--ostrich-rocket` using the packaged level and Sandbox asset assemblies.
The stage regression starts X west of the door and holds Right to cross it.
X then walks into the shaft, jumps from its left wall and lands on the left
shoulder of the rocket. No position write or camera repositioning is made by
the test after the initial staging. The transport takes 695 updates from
boarding to transfer. For the fortress the test exposes the placement
column with a controlled camera. From admission onwards the
host drives the approach and HP gauge. The combat probe enables god mode
and injects Crystal Hunter shots at the actual hitbox to isolate the
receiver, using the engine weapon and collision path.

The test takes a full engine snapshot at the first hit. The next 20 frames
must reproduce positions, HP and gauge, controller timers, animation index,
camera and RNG. The restored encounter must also survive the remaining
hits, dispatch defeat and retire the HUD. The ordinary exit enters the
victory sequence. The rematch releases the player and requests music 2C.

The isolated attacks bypass aiming and the test skips earlier stage sections. The runner
uses the body sprite for projection. Hardware slot order, BG3 scroll,
launch pose, hit effects, dust, trails, exact alignment, sound mixing,
fortress teleporter progression and whole-scene timing still require work.
Neither regression establishes movie parity.
