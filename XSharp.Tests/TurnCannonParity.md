# Turn Cannon behavior audit

This audit uses the headerless Mega Man X USA ROM with SHA-1 `449A00631208FBCC8D58209E66D0D488674B7FB1`. Addresses below are SNES LoROM addresses; parenthesized values are offsets in that ROM file. The local USA disassembly and the original bytes were checked together. The FredYeye Rockman X Japan disassembly is useful for navigation, but its data pointers differ from the USA revision.

## Corrected behavior

Horizontal shots use signed X velocity `FE00/0200` in 8.8 fixed point, or -2/+2 pixels per tick. The USA code loads those immediates at `87:9AB3` and `87:9AB8` (`0x39AB3`, `0x39AB8`).

Diagonal shots use X/Y components `FE90/0170`, or -1.4375/+1.4375 pixels per tick. They are loaded at `87:9AFC`, `87:9B01`, `87:9B0C` and `87:9B17` (`0x39AFC`, `0x39B01`, `0x39B0C`, `0x39B17`). The engine previously calculated each component as `2 / sqrt(2)`. That produces a different path even when the first rendered pixel happens to match. The implementation now stores the exact component as `TurnCannon.DIAGONAL_SHOT_SPEED`. SNES positive vertical speed points upward; XSharp positive Y points downward, so the vertical sign is inverted when constructing engine velocity.

The projectile table at `86:CA5C` (`0x34A5C`) and smoke table at `86:CA7C` (`0x34A7C`) specify separate origins relative to the cannon:

| Firing direction | Left projectile | Right projectile | Left smoke | Right smoke |
| --- | --- | --- | --- | --- |
| Horizontal | (-16, 0) | (+16, 0) | (-20, 0) | (+20, 0) |
| Diagonal upward | (-9, -8) | (+9, -8) | (-12, -11) | (+12, -11) |
| Diagonal downward | (-9, +8) | (+9, +8) | (-12, +11) | (+12, +11) |

The engine previously spawned smoke at the projectile's origin despite already declaring the correct smoke constants. It now uses the dedicated smoke offsets. The routines at `87:9A26` and `87:9A5B` allocate the left projectile, left smoke, right projectile and right smoke in that order; the engine now follows that order as well. The original's allocation-failure and global object-pool rules still need separate coverage.

These changes introduce no serialized instance fields. Existing projectile velocities in a loaded save state retain their stored values; newly emitted projectiles use the corrected components. A protected shot-emission method lets unit tests inspect the production firing callback without creating native devices.

## Animation, firing cycle and parent pause

A controlled original-ROM capture confirmed that the previous 52/30/66 engine timers drifted from the original animation-driven cycle. Ages below are zero-based, with age 0 being the object's first initialized update. The cycle repeats every **227 accepted entity updates**:

| Age within cycle | Behavior |
| --- | --- |
| 0–48 | Initial rotation toward diagonal firing |
| 49–80 | Diagonal firing preparation |
| 81–85 | Diagonal muzzle image; projectile pair emitted at 81 |
| 86–117 | Diagonal recovery |
| 118–157 | Rotation toward horizontal firing |
| 158–189 | Horizontal firing preparation |
| 190–194 | Horizontal muzzle image; projectile pair emitted at 190 |
| 195–226 | Horizontal recovery |
| 227 | Restart at age 0 of the next cycle |

Rotating images last eight updates. Each shooting phase lasts 32 + 5 + 32 updates; the original five-update muzzle image consists of a one-update firing command followed by a four-update hold. Initial rotation takes 49 updates because the original countdown of 48 waits for an animation flag already loaded by the preceding update. The intermediate rotation takes 40 updates.

The mounted cannon writes its parent's pause flag at ages **50–117** and **158–226**. At age 49 it sets the shooting animation and returns before writing that flag. The engine now preserves this one-update distinction. The firing order is diagonal then horizontal for both stationary and mounted cannons. The old mounted implementation started horizontally and selected a different sprite row; it now uses the same logical image order, with `Sprite.UpsideDown` controlling vertical orientation.

`TurnCannonCycle.Sample` derives the phase, animation position, firing events and pause signal from the already serialized entity age. Per-state counter resets cannot insert extra boundary updates. Existing animation names, state IDs and named state delegates remain available, and no instance timer is added. On the first update after loading an older snapshot, phase and animation adopt the corrected cycle at that stored entity age. This intentionally changes the continuation of snapshots recorded with the old timing.

## Original-ROM capture and provenance

`Fixtures/TurnCannon` contains 500 updates for each subtype `00`, `01`, `80` and `81`, plus ROM/core hashes and CSV hashes in `capture.json`. The local capture used **Snes9x 1.63, build 185488c**, through the installed libretro DLL. It runs without creating a graphics window, audio device or elevation dialog.

The probe boots the original intro stage with a fixed input sequence, checks its expected player/camera state, snapshots that scene, and injects one cannon at WRAM `7E:0E68`. For mounted cases it points to an inactive slot and observes the pause byte at `7E:0EDE`. This controlled experiment isolates the cannon update routine. It does not reproduce the rolling base's movement or certify natural stage spawning. Only the emulator instance's WRAM is changed; ROM, core and user configuration files are untouched.

Reproduce the capture with your own local ROM/core:

```powershell
python tools/parity/capture_turn_cannon.py `
    --rom 'C:\path\to\Megaman X (USA).sfc' `
    --core 'C:\path\to\snes9x_libretro.dll' `
    --output "$env:TEMP\xsharp-turn-cannon-capture"
```

The probe rejects a different ROM SHA-1 or an unexpected startup scene. Captured fields include the original state bytes, animation flags/countdown/pointer/image and parent pause signal. The routine at `87:99C3` loads the countdown `30` hex; `87:99C8` decrements it and waits on flag bit 1. Original animation table `8D` resolves through `AF:A1A7` to `AF:DCE0`; animations 0/1 and 8/9 provide the two orientations. The optional source test interprets these ROM animation commands and original flag branches independently of the sampled production timeline, then checks every captured field.

## Tests

```powershell
$env:XSHARP_TEST_ROM_X1 = 'C:\path\to\Megaman X (USA).sfc'
dotnet test XSharp.Tests/XSharp.Tests.csproj
```

`TurnCannonTests` calls both production shooting callbacks at absolute entity ages, checks no early or duplicate firing within a shooting phase, and verifies both orientations, barrel order, projectile origins, exact velocities and smoke origins. A 256-tick arithmetic check covers diagonal subpixels. `TurnCannonCycleTests` compares every tick of the four 500-update captures, including phase, image, shot and pause edges, and checks fixture provenance and very large entity ages. Optional ROM tests check the speed/offset tables and reproduce the captured animation commands. Source tests are explicitly skipped when the ROM variable is absent; the captured-frame tests always run.

The Windows integration probe exercises actual factory creation, precaching, projectile/effect spawning, native engine ticks and save-state restoration:

```powershell
dotnet build tests/XSharp.EnemySmoke/XSharp.EnemySmoke.csproj
Push-Location tests/XSharp.EnemySmoke/bin/Debug/net9.0-windows7.0
try {
    New-Item -ItemType Directory -Force Assets/ROMs | Out-Null
    Copy-Item -LiteralPath 'C:\path\to\Megaman X (USA).sfc' -Destination Assets/ROMs/ShittyDash.mmx
    .\XSharp.EnemySmoke.exe
} finally {
    Pop-Location
}
```

The asset path uses the current `Consts.ROM_NAME`; adjust it if that constant changes. This probe requires the normal Direct3D 9 and audio runtime. It checks all four angle/orientation combinations, actual projectile and smoke allocation order, and preservation of projectile positions and velocities through state restoration. It then compares **454 consecutive entity updates per variant** with the original captures, checking the selected image texture, phase, shot ages and parent's pause signal. Restoring a snapshot at age 96 and continuing through age 453 must reproduce those same observations and remaining shots. A stationary controllable parent isolates the pause contract; this test does not validate full platform motion.

## Remaining parity work

Natural stage spawning, full moving-base motion, offscreen handling, global object-pool exhaustion and projectile/effect lifetime and first-update alignment still require original-runtime comparisons. The captured cycle establishes the documented timing/image/pause signals and firing boundaries in the controlled scene, without asserting complete Turn Cannon parity in every game situation.
