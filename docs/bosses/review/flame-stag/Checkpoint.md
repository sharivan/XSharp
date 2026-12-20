# X2 checkpoint descent

The X2 USA ROM payload has SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`. Static inspection of the original code and all 42 checkpoint records in the 13 packaged X2 stages established that byte 29 of each 31-byte record is a collision countdown. The older exporter preserved that byte inside `nativeRecord` but emitted zero in `teleportCollisionDelay` for every X2 checkpoint.

## Record and controller

* The directory at `$06:A4C5` contains relative pointers to per-stage pointer arrays. Each checkpoint pointer is relative to the same base. Stage 04 selects `$06:A4FB`. Entry 2 contains `$0342`, selecting `$06:A807`. The last two bytes are `$12 $40`. Only the first is the 18-update countdown.
* `$08:9591` calls `$00:E65B`. The lookup at `$00:E690` obtains the record offset in X. `$00:E663` reads `$A4E2,X` (base + 29) and stores it at player +$64, WRAM `$7E:0A3C`. The following byte goes to +$69. The player and camera positions remain the authored coordinates.
* `$08:959F` selects descriptor `$06:A153`. Its terrain center has Y offset −1 and vertical radius 17. `$08:95C4` writes 8 at +$2F, suppressing the player foot lookahead at `$08:CDE2`. The bottom sample is Y + 16.
* On a normal enabled update, `$00:CEA4` runs the player controller at `$08:9428`. `$08:9436` combines the prior +$2B and +$2C contacts into +$5E. Later in the same update `$00:CF1A` calls `$08:C314`. That routine skips `$08:CD5E` when +$64 is nonzero.
* State $22 step zero at `$08:A5E7` clears prior contacts, selects step 2, sets horizontal speed to zero and writes signed upward velocity `$F800` at +$1C. This is 8 pixels downward per movement update. It selects animation $6F without moving or decrementing the timer.
* On each step 2 update, `$08:A60A` decrements a nonzero +$64 before checking bit 2 of +$5E. With no prior floor contact, `$08:A621` jumps to `$08:C61F` and integrates via `$00:D9AF`. A prior floor contact selects step 4 and animation $70 without another movement or a velocity reset.

## Stage 04 checkpoint 2

The player starts at (3200,256), camera (3072,256). The foreground at this X is solid through Y 383, open at 384–431, then solid at 432. The following values count **movement updates** beginning at step 2. Setup updates and skipped controller calls are excluded.

| Update | Counter after decrement | World Y after collision | Result |
|---|---|---|---|
| 1–17 | 17–1 | 264–392 | Collision suppressed through the overhead wall |
| 18 | 0 | 400 | First contact check, foot at 416 |
| 19 | 0 | 408 | Foot at 424 |
| 20 | 0 | 415 | Proposed Y 416, foot at 432, corrected one pixel upward |
| 21 | 0 | 415 | Consume the floor bit and enter the end animation |

`X2CheckpointTeleportTests` compares the explicit counter with the raw record in every package. With `XSHARP_TEST_ROM_X2` set it also checks the directory, all 31 bytes of each record and the relevant instructions. `LadderGapPhysicsTests.X2FlameStagCheckpointEnablesContactOnTheLastCountdownTick` translates the column into camera coordinates for the movement regression. This is a static timing derivation and a targeted controller test, without whole-scene playback certification.
