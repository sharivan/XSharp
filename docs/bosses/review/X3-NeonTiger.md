# Neon Tiger, X3 event 56

See the [stage 08 runtime and regression](../review/neon-tiger/README.md) for the subsequent implementation. The original controller and room review follows.

## Source and scope

Static review used the supplied X3 USA revision `B226F7EC59283B05C1E276E2F433893F45027CAC`. Event 56 enters `$13:DCA0`. Its five-byte record at `$06:E437` supplies assembly 79 and receiver 19. The entry routine sets contact damage to 3, clears health and fills it to 32. The optional X3 boss module contains the simulation only. No actor factory, sprites, audio playback or room registration are included.

## Update contract

Call `NeonTigerControl.Advance` once per body update. Positions and stored velocities use engine coordinates, with positive Y down. `NeonTigerInput` supplies current camera and player positions. The optional placement constructor provides the position used by the very first facing check. The following evidence determines the input and output boundaries.

- `$13:DCE0..DD92` gates the rematch on stage 0C and encounter 0B, tests the previous clear flag in normal rooms and waits for the entry lock to clear and player contact bit 04. The host translates these conditions into the room input flags. The first facing check occurs before relocation to camera plus (208, −32).
- `$13:DD93..DE3F` selects script 0B before the first three-pixel fall. The floor probe begins strictly below camera Y + 152. Landing script 0C and roar 02 wait for terminal markers. Health increases every two updates. Combat starts on the next two-update boundary after reaching 32.
- `$04:B967` and `$04:B94A` select and advance the original scripts. The assembly pointer at `$3F:816B` leads to `$3F:BC68`. The body samples the preceding marker before advancing the newly selected script. The controller keeps the selector, elapsed time and the 40/80 markers. For example, 0D and 0E repeat every 26 updates, mark release at ages 14–15 and mark completion at ages 22–25. These values describe logic timing only. The sheet bias, frame mapping, palette and visual alignment remain unresolved.
- `$13:DED0..DF4A` checks the guard predicate (`$0A0B == 0` and `$0A55 != 0`) during the 60-update wait. Input `PlayerUnavailable` represents mode 74. Supply the prospective RNG byte and commit its consumption only when `ConsumedRandom` is set. Tables `$06:ECCF..ECDA` select the low-health route below ten HP and a separate continuation after reaching a wall.
- `$13:DF4B..E04A`, `$13:E284..E329` and `$06:ECAB..ECC6` govern traversal, turn markers, wall decisions and the dive. Even legs require side contact and odd legs require vertical contact. The host reports wall, ceiling and floor results and may supply a corrected position for the move. `$02:D78E` and `$02:D6F8` distinguish constant motion from acceleration before motion.
- `$13:E0BB..E283` charges in four ten-update intervals. The ground check uses horizontal deltas in [−48, 48) and vertical deltas in [−24, 24) before horizontal motion. The aerial check follows gravity and movement. The charge attack compares the low byte of the stored target X after the dash move.
- `$13:DE40..DEBF` and `$13:E32A..E38C` place resolved damage after the action. Weapon IDs 0A and 13 enter recoil. The host supplies accepted damage, including immunity and weapon-table decisions. A lethal result stops at the defeat handoff. The common death sequence at `$13:E38D`, room cleanup, rewards, special status dispatch and effects remain outside this controller.

## Projectile ownership

`$13:E04B..E0BA` uses `$04:D308` and `$06:B42C` to lock the integer aim. Five release markers apply offsets +1, −1, 0, +3 and −3. `$13:E401..E492` allocates hostile projectile 25 or consumes the opportunity when the pool is full. The host provides pool availability and owns each returned child. The attempt and sound survive allocation failure.

The hostile dispatch word at `$80:F922` leads through `$80:F9F2` to `$08:AAB6..AB9A`. Advance each child independently, including a separate initialization update. Rays double the components from `$06:E18E` and retire on the viewport check or owner defeat. Claws copy the low position bytes and offer contact during the owner's 40 marker, retiring when it clears. Actual collision shapes, hit processing, complete slot ownership and scheduling remain host work.

## Regression scope

`X3NeonTigerControlTests` covers room acceptance, entry motion, landing and roar boundaries, fill cadence, the 9/10 HP split, guard timing, four traversal legs, wall continuation, fixed aim, release timing, pool exhaustion, child movement and retirement, both claw forms, charge recovery, recoil, defeat handoff and serialization during a wall volley. These are managed controller fixtures pending integrated execution. They provide no emulator or scene comparison.
