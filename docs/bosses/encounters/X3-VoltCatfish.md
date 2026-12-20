# Volt Catfish encounter integration (X3)

Static review of the supplied X3 image (SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`) and LevelSandbox packages.
See [body timing](../review/X3-VoltCatfish.md) for the isolated controller. These notes describe the stage and rematch requirements. See the [stage integration](../review/volt-catfish/README.md) for implemented paths.

## Admission and camera

- Register `$58` through `X3BossesModule.Register`. Both packages use `original_object` with no game override, so `LevelEntityLoader` calls `BaseEngine.AddObjectEvent` and then `Content.TryCreate`.
- `05.xlevel` event 150 at `$3C:E4B7` maps to entity 132 at (3488,2928). Doors at (3064,2967) and (3320,2967) target left scroll 3072 and 3328 through `BossDoor.LockDestination`. Check scroll equality before closing against `$81:E199/E1C8`.
- `12.xlevel` event 71 at `$3C:FA8E` maps to entity 43 at (3200,1152), colocated with three palette events. Both boss events have subtype zero and flags 4. Select rematch from stage `$0C` as at `$04:D8CF`.
- `$13:EAA5` checks normal clear bit 6 of `$1FC0`. Rematch waits for player state `$09DA == 0`. The independent `$13:EAEB` transition gate waits for `$0040 == 0`. Feed these separately into `VoltCatfishInput`.
- Construct `VoltCatfishControl` from the placement. Pass `Camera.LeftTop` and integer player X to `Step`. Facing at `$13:EB0D` uses the original position before relocation.
- Acquire `Boss.TryBeginPlacedEncounter(rematch)` once after admission. Coordinate with `BossDoor.OnEndClosing` so `StartBossBattle` cannot schedule a second spawn. Mirror health to the HUD and end the lock on the transition from `Fill` to `JumpStart`.
- Observe entry into `Defeated` once. `$13:F0B6` sets `$1FC0` and increments `$1F36` for the stage, or sets bit 4 of `$1FDA` for a rematch. The engine rematch callback alone does not persist the room clear.

## Damage and contact

- The body at `$86:ECF2` has centered half-extents (24,24). The integer overlap checks at `$04:CC5C..CD64` include touching edges. Use contact damage 2, then 6 during the dash until its wall impact.
- `$04:CEDE` reads a receiver-relative offset from `$86:E4A5`, then indexes by weapon. Check `INativeWeaponAttack.WeaponGame` and `UsesOriginalWeaponDamage` first. Row `$16` at `$86:E7E3` gives basic, semi, charged and dash busters 1/1/2/1 and saber melee, beam and pulse 16/8/4.
- `X3TornadoFangWeapon.NativeWeaponIndex` gives `$0E/$17`. Normal row damage is 2/3, while `GetBaseDamage` supplies 2/1. Set `Weakness` for those IDs. Row `$0D` at `$86:E667` deflects both through `$04:CFEC`. `$13:EC14..EC40` still removes two HP and stuns survivors.
- Recovery row `$01` at `$86:E641` ignores both Fangs but deflects beam `$04`. Preserve the response independently of damage. On `StunStart` the receiver timer becomes 180, separate from the 60 grounded stun ticks.
- `Step` restores the receiver before `Act` and accepts resolved inputs in `ApplyHit`. Resolve after the action on the same update, especially as `$13:F01C..F04B` restores receiver `$16` at the dash wall. Avoid a second HP deduction through generic boss damage.

## Child acknowledgements and sound

- Projectile `$27` dispatches through `$80:F926` and `$80:F9FC` to `$08:AE6A`. Form table `$08:AE88` distinguishes the six requests. Create `ProjectileCount` children using `ProjectileIndex(i)` and retain their owner as at `$13:F1BF`. Charge effect `$0D` at `$13:F1F9` uses a separate allocation.
- `$08:B03B..B06D` signals `First` on side contact for either volley. Form 4 adds `Second` on its following dispatch at `$08:B0BF`. Deliver these bits to the owning body's `Signals` input even during windup.
- Form 2 waits for `$1F56 == $0A`, reverses X and waits ten updates. `$08:B092..B0B5` calls the proximity helper at `$08:B170` before signalling `Finish`. Do not fabricate an acknowledgement on allocation failure.
- `$08:AF4A` consumes three RNG draws per allocated pulse. Charge children at `$08:B104` track parent X plus or minus 40 and parent Y. Test partial allocation with live children through save and restore.
- `$13:EE10/EE47/EE7E` request panned `$3C/$3D/$3E` before allocation, including zero-slot attempts. Centered calls at `$13:EF6B/EF7C/EFAF/EFD9` request `$74/$70/$71/$48`. The last fires on every group boundary, including the final one.
- Add explicit cue outputs to the adapter. `BaseEngine.PlayNativeSound` and `NativeSoundRequested` support playback and headless assertions. Panning and cue availability require separate verification.

## Terrain and regression targets

- Supply corrected integer origins for `FloorY` and `WallX`, retaining subpixels as at `$04:C0F7`. Use `World.ForegroundLayout.GetMapFrom` with `Consts.WORLD_OFFSET` once. Verify probes on both maps.
- Ordinary jump release at `$13:ED12` skips its first probe. Charge release probes immediately. At a corner apply both corrections, then rebound with horizontal speed intact. The dash integrates only X even with stored Y speed.
- Apply `PlayerDeltaX` to the low X byte once when movement permits. Keep `PullBlocked` independent of child signals. Check real wall contacts, low-byte wrap, receiver expiry and the 24 pulse requests across 328 updates. Existing `X3VoltCatfishControlTests` supply synthetic terrain and signals.
