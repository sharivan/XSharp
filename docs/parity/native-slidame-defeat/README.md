# X2 Slidame on lethal damage

Complete agreement occurs in 1 of 13 controlled hits. Final RNG state differs in 11 cases and
item count differs in 9. Each pair below gives CPU / managed. Fragment velocities are signed 8.8 raw
units per update with up positive. The [full rows](comparison.json) also retain all five fragment triples,
command requests, allocation of the body slot, body submission or managed visibility, and remaining HP.

| Case | Visit | Initial seed | Free small | Explosion | Fragments | Items | First (X, up) | Final seed |
|---|---:|---:|---:|---:|---:|---:|---|---:|
| rise | 22 | 27942 | 38 | 1 / 1 | 5 / 5 | 0 / 0 | (-256, 1408) / (256, 1024) | 25877 / 8624 |
| rise-step | 22 | 27942 | 38 | 1 / 1 | 5 / 5 | 0 / 0 | (-256, 1408) / (-256, 1408) | 25877 / 25877 |
| moving | 193 | 8800 | 38 | 1 / 1 | 3 / 3 | 1 / 0 | (512, 1408) / (384, 512) | 65062 / 43560 |
| moving-step | 193 | 8800 | 38 | 1 / 1 | 3 / 3 | 1 / 0 | (512, 1408) / (512, 1408) | 65062 / 65062 |
| roll189 | 22 | 187 | 38 | 1 / 1 | 5 / 5 | 0 / 0 | (128, 512) / (256, 1408) | 18205 / 6102 |
| roll190 | 22 | 188 | 38 | 1 / 1 | 5 / 5 | 1 / 0 | (384, 768) / (512, 640) | 18206 / 6103 |
| roll231 | 22 | 229 | 38 | 1 / 1 | 5 / 5 | 1 / 0 | (512, 896) / (384, 512) | 14259 / 4732 |
| roll232 | 22 | 230 | 38 | 1 / 1 | 5 / 5 | 1 / 0 | (-512, 1152) / (-640, 768) | 14260 / 4733 |
| none | 22 | 188 | 0 | 0 / 0 | 0 / 0 | 1 / 0 | — / — | 702 / 188 |
| one | 22 | 188 | 1 | 1 / 1 | 0 / 0 | 1 / 0 | — / — | 702 / 188 |
| two | 22 | 188 | 2 | 1 / 1 | 1 / 1 | 1 / 0 | (384, 768) / (512, 640) | 6880 / 2246 |
| six | 22 | 188 | 6 | 1 / 1 | 5 / 5 | 1 / 0 | (384, 768) / (512, 640) | 18206 / 6103 |
| full | 22 | 188 | 38 | 1 / 1 | 5 / 5 | 0 / 0 | (384, 768) / (512, 640) | 18206 / 6103 |

## Order of operations

The [body](../native-code/x2/x2-actor-slidame.md) calls the weapon scanner after movement. Lethal damage
requests command $23 and attempts one small explosion. Then $01:AD64..AD82 attempts three subtype 6
fragments plus two subtype 7 fragments when phase differs from 6. These calls reserve slots.
At $01:AD88 the body asks for [drop row 2](../native-code/x2/x2-shared-08e07f.md). The draw at $08:DFFA
runs even on a miss or when all 16 field slots are occupied. Rolls 0..189 give nothing, 190..231 select
ID $02 subtype $02 and 232..255 select ID $02 subtype $00. $01:AD8E leaves the body in phase 10,
hidden and still allocated. Only the later small-object scan draws twice per admitted fragment,
at $01:F0C5 and $01:F0D2.

Slidame.OnBreak hides the body, calls EmitDestruction, and returns false. Sprite.Break consequently skips
Enemy.OnBroke and its generic DropItems call. X2ActorDispatcher.SpawnExplosion and QueueSlidameFragments
handle the visual and the fragment requests. X2EnemyDebris.InitializeNative uses the shared RNG.
The two step controls advance that RNG once before managed damage, keeping the same CPU reference.
They isolate a draw from the separate admission of a pickup. A correction can check the row, coordinates,
slot class and draw order together while preserving the delayed teardown of the devices.

## Controlled inputs

Visit zero starts the Intro placement at (6528, 688), with player (6455, 688), camera (6400, 560) and
clock low byte 51. The rising hit at visit 22 is at (6528, 630), the anchored hit at 193 at (6528, 410).
The CPU runs field, body and small-object scans with a prepared type 1 weapon at the post-motion center.
The host uses the original slot pool, two occupied small records for the attachments, a stationary target,
solid stops, and direct lethal Hurt. At 22 it first advances the rising body, then dispatches destruction
on the same host clock. At 193 it applies the hit before the anchored devices update. Free small counts
exclude the attachments. The full case blocks all field slots. This tests the destruction path with
controlled contact, capacity and initial seed. Actual player attacks and the full gameplay schedule
remain separate measurements.

The [archived fragment observations](../../enemies/native/slidame-encounter-source.json) give seeds
at fragment initialization. The CPU regression separately sets those seeds **after** the item roll and
checks every birth position, velocity and post-fragment seed. The table deliberately places those same
integers **before** damage in the rise and moving cases to distinguish the two boundaries.
The first device pair after the moving hit uses its own archived seed. That teardown has no body roll.

Run `python -B tools/parity/native_slidame_defeat.py` to verify the recorded comparison with the
project X2 USA image. Add `--compare-managed` for a fresh test assembly. The bounded CPU cases are in
`tools/parity/test_x2_slidame_defeat.py`.
