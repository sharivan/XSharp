# Tunnel Rhino encounter integration (X3)

Static review of the supplied X3 image (SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`) and LevelSandbox packages.
See [body timing](../review/X3-TunnelRhino.md) for the isolated controller. The [stage 07 integration](../review/tunnel-rhino/README.md) supersedes the original host checklist below. The stage 12 rematch remains open.

## Admission and camera

- Register event `$55` in `X3BossesModule.Register`. The supplied `original_object` entries omit a game override, so `LevelEntityLoader` calls `BaseEngine.AddObjectEvent` and then `Content.TryCreate`.
- In `07.xlevel`, native event 137 at `$3C:EC85` maps to entity 122 at (5920,384). In `12.xlevel`, event 76 at `$3C:FAB3` maps to entity 45 at (3968,896). Both use subtype zero.
- Stage doors at (5624,423) and (5880,423) request left scroll 5632 and 5888. Compare `BossDoor.LockDestination` and `OnPlayerCrossing` to `$81:E199/E1C8`. The second door calls `StartBossBattle` on closing, which can schedule another spawn if the adapter has already set `Engine.Boss`.
- At `$3F:E622`, stage `$0C` selects rematch. Require room `$1FE0 == $0A` for `CorrectRoom`, then wait for player state `$09DA == 0`. Blast Hornet occupies (3968,1152) in the adjacent room. Normal admission checks bit 6 of `$1FCA`.
- Keep the original placement in `TunnelRhinoControl` until `WaitForPlayer` checks transition word `$0040` and grounded bit 2 of `$0A03` at `$3F:E675`. Supply `Camera.LeftTop` and player position before relocation.
- Use `Boss.TryBeginPlacedEncounter(rematch)` once on accepted admission, with a host latch if busy. Later `LockPlayer` requests can also mean impact restraint. Mirror `HealthPulse` to the HUD without a second fill timer. Complete the intro at the release into `ChargeStart`.
- Handle `BeginDefeat` once. The ordinary cleanup at `$3F:EB0A` writes `$1FCA` and increments `$1F36`. The rematch sets bit 6 of `$1FDA`. The engine rematch callback releases the player but does not record that bit. Distinguish wrong-room dismissal from a cleared stage.

## Damage and contact

- Use `INativeWeaponAttack.WeaponGame`, `UsesOriginalWeaponDamage` and `NativeWeaponIndex`. At `$04:CEDE`, receiver entries are 16-bit offsets relative to `$86:E4A5`. Apply the weapon column to the selected row.
- Normal row `$18` at `$86:E82F` gives basic, semi, charged and dash busters 1, 1, 2 and 1. Stagger IDs `$07/$10/$18/$21` deal 3/5/2/1. Saber melee, beam and pulse deal 16/8/4.
- Rush row `$0D` at `$86:E667` has no positive damage. Flash row `$01` at `$86:E641` is zero except beam `$04`. A value of `$80` invokes the projectile response at `$04:CFEC` without HP loss.
- `Tick` restores an expired receiver, runs `Fight`, then consumes resolved damage. Add a resolution point between action and reaction to handle same-update rush changes. Avoid double subtraction or imposing `Boss.OnDamaged`'s default 68 ticks over the controller's 60 and stagger reset to 90.
- Both body records at `$86:EC87` have center offset (0,-3) and radii (30,26). Mirror `ContactDamage` including the rush change from 3 to 5.

## Drills and sound

- `$3F:EC48` assigns projectile `$26` and its owner. Dispatch through `$00:F924` and `$00:F9F7` reaches `$08:AB9B`. Expose `INativeProjectileContact` on child adapters and use the projectile slot budget for `FreeSlots`.
- Schedule `Output.Drills` in order with an owner reference. Decrement via `NotifyDrillRemoved()` once on `DrillEffect.Release` only. Carry landing and owner defeat return `Retire`. Preserve the three-count spread reservation under partial allocation.
- Line and spread number 1 use 24 by 16 at `$86:EFC2`. Other spread shots use 16 by 16 at `$86:EFB8`. Both damaging forms use contact 4 and receiver `$0D`. Carry uses 16 by 32 at `$86:EFCC`.
- Add cue requests alongside the body outputs. Centered cues include `$15` for fill, `$49` on either wall impact and `$70` at `$3F:EA89` even when no spread shot allocates. `$3F:E826/E8D3` use panned `$21/$72`. `BaseEngine.PlayNativeSound` has no pan argument.
- Embedded cue `$73` at `$08:ADFB` precedes the hit check. `Drill.Tick` currently loses a coincident pulse when destroyed. Emit sound independently of removal and observe `NativeSoundRequested`.

## Motion and regression targets

- Resolve terrain during the same update. `Output.ProbeTerrain` arrives after `Input.Correction` is consumed. Use `World.ForegroundLayout.GetMapFrom` with `Consts.WORLD_OFFSET` once. Validate the actual probe offsets on both maps.
- `$02:D7F3` moves X only despite stored Y speed 3. Braking checks world X bit 7 without a wall probe. Forced charges still probe. Only advance the shared RNG for the draws reported by `RandomReads`.
- Test rush overlap immediately before wall correction. A carry and 60-tick shake can coincide. At `$08:ACED..AD4B`, apply `MovePlayer` from the corrected drill origin. Check simultaneous ground and wall contact, then save and restore with a live child.
- Existing `X3TunnelRhinoControlTests` inject inputs. Door timing, room ownership, native contacts, defeat progression, palette completion and sound playback still need integrated coverage.
