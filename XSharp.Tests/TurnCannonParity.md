# Turn Cannon projectile audit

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

## Tests

```powershell
$env:XSHARP_TEST_ROM_X1 = 'C:\path\to\Megaman X (USA).sfc'
dotnet test XSharp.Tests/XSharp.Tests.csproj
```

`TurnCannonTests` calls both production shooting callbacks, checks no early or duplicate firing within the current shooting phase, and verifies both orientations, barrel order, projectile origins, exact velocities and smoke origins. A 256-tick arithmetic check covers the diagonal subpixel progression. An optional ROM test checks the original speed immediates and every signed coordinate in both tables. Source tests are explicitly skipped when the ROM variable is absent.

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

The asset path uses the current `Consts.ROM_NAME`; adjust it if that constant changes. This probe requires the normal Direct3D 9 and audio runtime. It checks all four angle/orientation combinations, actual projectile and smoke allocation order, and preservation of projectile positions and velocities through state restoration.

## Remaining parity work

Turning/shooting phase durations, animation command flags, moving-base pause/resume timing, offscreen handling, object-pool exhaustion and continuous original-game frame traces remain open. The existing 52/30/66-frame engine timers are not certified by these projectile tests. This audit establishes the listed vectors and offsets, without asserting full Turn Cannon parity.
