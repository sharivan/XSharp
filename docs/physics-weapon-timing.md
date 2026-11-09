# X2 player-weapon controller phase

The Gap Jumps scene comparison exposed incorrect damage at movie frame 609. In X2, the shot already executes at 608 and removes the Scriver before the next player contact pass. XSharp deferred shot activation until 609 and processed the player before the new shot. The player therefore took damage from an enemy that the original had already removed.

Read-only BizHawk CPU observations at 608–610 confirm source shot `$10D8` initialization (`$01:88D1`) and movement (`$01:8919`), followed by Scriver `$0D18` health removal (`$08:DB2A`) and slot removal (`$00:DB60`) on 608. Source hashes, callback semantics and the observed writes are retained in `parity/gap-weapon-phase-source.json` and `gap-weapon-phase-writes.csv`.

`BaseEngine.UpdatePlayerWeaponsAfterPlayer` selects an explicit controller order: player, player-owned weapons, then other entity controllers. It activates newly queued player shots before their controller pass, sharing the normal lifecycle/render-list/partition registration path. Existing shots update once. Non-weapon effects and shots owned by other entities keep their ordinary pending lifecycle. Sprite-freeze exceptions remain effective. The default is false; the comparison host selects true. This runtime game-logic policy is separate from player physics and camera configuration, and must remain fixed when comparing a save replay.

Device-free scheduler tests cover both policies, existing/new shots, allocation order, unrelated pending objects and frozen sprites. The native production-engine comparison runs all 4,186 inputs and passes a 20-update state restore from 608, including entity observations. Player X/Y/VX/VY match through **634**, camera through **642**, and health through **2487**. RNG still differs from **1**. The full report is `parity/gap-jumps-weapon-phase.json`.

This fixes the activation/collision phase only. Original projectile type, charge thresholds, damage, animation and trajectory are not yet all equivalent. The next player difference is frame **635**, during wall-slide entry, while original and engine health still agree. Complete scene/actor/RNG parity remains pending.
