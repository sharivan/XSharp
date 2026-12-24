# Weapon regression and behavior follow-ups

User observations and requirements from2026-12-06, after the HUD icon fix.
These remain active work; unchecked entries are not completion claims.

- [ ] After calibrating the pending movies, audit X1 and X3 weapon sprites.
  Compare normal and charged shots, animation frames, palettes, muzzle offsets
  and impacts against the matching reference. Preserve corrected cases in tests.
- [x] Replace oversized equipment-menu HUD symbols with the compact gameplay
  glyphs captured in all three original games; preserve their native12x11 cap.
- [x] Correct the selected-weapon palette on X, especially X2; retain the
  different native-to-carrier white-index mappings of X2 and X3.
- [x] Cycle L upward and R downward through the current pause menu's weapon
  order, skipping unavailable entries rather than alphabetizing IDs.
- [x] Audit Crystal Hunter audio: retain the silent ordinary launch and cue43
  formation; restore the missing native accepted-hit cue20.
- [x] Reflect Crystal Hunter from incompatible enemies/nonweak bosses. Reserve
  damage-only weakness for Overdrive Ostrich when implemented. Preserve the
  native internal HP debit before compatible capture, as the user confirmed.
- [x] Incompatible targets repel Crystal Hunter even at one HP. Compatible
  targets retain the ROM response01 and its lethal branch when applicable.
- [x] Confirm the original frozen actor's retained pose and display the enemy
  inside the crystal in the state it had at capture.
- [x] Block shoulder cycling while any player weapon shot, including buster,
  remains active by default. Add a convar opt-in for simultaneous weapon families
  and a configurable distinct-family limit, counting buster as a family.
- [x] Menu selection removes previous weapon shots immediately under the default
  policy; preserve them only when simultaneous weapon families are enabled.
- [x] Add configurable charge preservation when changing weapons, enabled by
  default as requested. `sv_weapon_preserve_charge` also supports native X3-style
  cancellation. See [selection and charge](../player-weapon-switching.md).
- [x] Restore saves from hosts with extra optional weapons. If the selected
  definition is absent, discard its active charge, return to the buster
  with one warning and retain the saved ammo for the missing entry.
  `MissingChargedWeaponRestoresStrictX1BusterAndKeepsAmmo` exercises X1,
  X2 and X3 charge states against a host with only the strict X1 controller.
- [ ] Recheck X1 buster damage/receiver HP policies for the actual Penguin demo
  enemy roster; the user reports multiple enemies take more shots than native.
  Common row1 is now restored for Ray Bit/Snow Shooter/Dig Labour/Tombot;
  modular Battons retain it, and Spiky has its native two-HP shell and one-HP
  bare-wheel transition. Snowball now has native4HP, size-dependent1/2/3
  contact and complete X1 resistance row3. Its movement/growth/debris controller
  and remaining receiver exceptions still need review; see
  `XSharp.Tests/X1EnemyCombatParity.md`.
  - [x] `b225001a` keeps X1 receiver overrides scoped to the X1 buster.
    Mixed and custom profiles use their configured projectile damage.
  - [x] `32464424` exercises the first Batton Bone G in the packaged cave.
    The strict X1 normal shot misses at sample 204 and deals two HP at
    sample 205 in both slot modes. The fixture supplies the starting
    positions, timing and random state. It covers this collision only.
- [x] `dbb5b40d` releases attached X2 and X3 attacks when teleportation
  begins, including delayed departure. Detached projectiles retain
  their independent lifetime.
- [x] `62f82558` follows the current NoClip position after a coordinate
  change. Ordinary movement still samples the integrated position before
  collision correction. X2 tests cover both directions and both slot modes.
- [x] `3f7ff9cb` uses the same arm pose and dash retirement for Hyper
  Charge and stored shots. Tests cover the first shot on the final recovery
  tick and the second shot during a dash with horizontal or upward Neon
  independently enabled and disabled. This is engine regression coverage.
  Direct comparison of mixed armor combinations remains outside the native
  games' equipment model.

Prefer retained source packets and ROM tables to a live emulator investigation.
Use new live-original evidence only for a concrete ambiguity that remains after
source review. Preserve small focused tests, local commits/merges and no push.

Palette validation: the carrier recipe in `EnemyExtractor/CapsuleWaitArtExporter.cs`
and `TechniqueArtExporter.PlayerCarrierPalette` remaps1/13 for X3 only. The old
weapon loader applied that remap to X2 as well. Four focused palette cases and
five HUD/cache cases pass; a muted six-weapon D3D9 selection/save smoke passes
with the corrected loader. Sandbox was rebuilt with zero warnings/errors.
