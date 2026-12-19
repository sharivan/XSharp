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
No boss registration, art binding, runner simulation, projectile flight, resource
queue, native collision probes, player carry, camera lock writes, actual sound
mix, effect slots or stage completion is included. Native slot residue and
full-scene timing still need comparison.
