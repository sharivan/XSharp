# X1 Sting Chameleon arena and Body capsule

## Scope and source

Static review of Mega Man X (USA 1.0), headerless SHA-1
`449A00631208FBCC8D58209E66D0D488674B7FB1`. Addresses below use the SNES
bus for this revision. Timers count controller updates. No emulator replay
or whole-scene parity is claimed.

The [event inventory](native-event-handlers-source.json) and
`XSharp.LevelSandbox/Assets/Levels/X1/02.xlevel` contain the only placement
of type 2 selector `$1D` in the exported X1 stages. In `events/native.json`
it is record 23, parameter 0, flags 4, at (1536, 320). The type 2 pool at
`$80:D3B1` scans 16-byte records from `$1D08` through `$1DF8`. Its table at
`$80:F5B0` resolves entry `$80:F5EA` through `$80:F687` to `$87:FB40`.
This event runs a room controller independently of the camera locks and
foreground blend crossings in this stage.

The SHA-256 of the contiguous controller and helpers in
`[$87:FB40, $87:FCE7)` is
`0FFB73B80F87D4469A5B399A68574BBB78B5363E0E1D4A48CD595A89AFA1ADF8`.

## Room sequence

The jump table at `$87:FB45` selects eight phases. Coordinates and times in
the table are decimal. Hexadecimal selectors belong to the source only.

| Phase | Entry | Behavior |
| --- | --- | --- |
| `00` | `$87:FB55` | Compare the unsigned 16-bit result of player X minus 48 with the event X. On the normal approach the threshold is X 1584. Until then, `$82:806E` can retire the event via `$82:8387` outside its camera range. On admission increment `$1F49`, request player action `$1E` via `$84:9FE6` and set both requested X limits to 1536 and both Y limits to 256. |
| `02` | `$87:FB91` | Wait for current camera X at `$1E4D` to equal requested X at `$1E60`. Clear `$1F49`, set count 6 and timer 60. |
| `04` | `$87:FBAE` | Every 60 updates request a falling piece of kind `$11` at (1552, 256) through the 48-byte allocator `$82:82B9`. On allocation failure retry next update. After six successes release the player via `$84:9FFE` and request enemy `$09` at (1744, 224) through `$82:8321`. Store its slot in the room record at offset `$0C`. |
| `06` | `$87:FC08` | Wait for the recorded enemy slot to become inactive. Set timer 96, write 9 to `$1F08` and call `$80:B087`. |
| `08` | `$87:FC1E` | At timer expiry request actor `$4D` through `$82:8321`. Its initializer reads the stage binding to place the Body capsule at (1752, 496). A failed allocation here takes the short exit at `$87:FC37`. |
| `0A` | `$87:FC44` | Wait for the Body bit (`$1F99 & $04`). Start a 180-update delay, reset the count to six and set the effect origin to (1552, 272). Already owning Body also satisfies this test. |
| `0C` | `$87:FC64` | When the delay expires apply foreground programs 6 through 1 in descending order, with 20 updates between programs. Call the effect routine at `$84:A4AB`. The helper at `$87:FC92` attempts up to eight small effects of kind `$2B` with randomized variants per row. Increase effect Y by 32 per row. |
| `0E` | `$87:FCC2` | After 255 updates set bit 0 of `$1F3F`, request camera X range 0..7424 and Y range 256..543, then terminate via `$82:8398`. |

If the enemy allocation fails, `$87:FBFE` selects phase `0C` directly.
The capsule allocation failure instead initializes six steps with a delay of
two updates. These paths need independent tests. The enemy slot is drawn
from the 15 entries at `$0E68`, stride 64. The dispatcher at `$80:F8F3`
selects `$80:F9F4` for enemy `$09`, entering `$81:CC03`. Its six entries
at `$81:CC67` start at `$81:CC73`, `$81:CCA9`, `$81:CD01`, `$81:CD5C`,
`$81:CDB4` and `$81:CEC6`. Initialization writes 64 HP. The final phase
counts down 120 updates before freeing the slot. Triggering the 96-update
capsule timer at the killing hit would therefore start it too soon.

## Foreground edits

The 48-byte dispatcher uses `$80:F336`. Entry `$80:F358` reaches
`$87:EF19` through `$80:F3B1`. On floor contact the falling piece bounces
while its signed speed is below `$FE00` (-512 subpixels per update).
Otherwise `$87:EF69` applies program 0 via `$84:8011` at the piece's
integer position minus (8, 8) and releases it.

`$84:8000` selects the stage table at `$84:B8A2`. The stage 2 displacement
is `$63`. Each program below contains two horizontal pairs of 16-pixel
foreground maps. Program 0 uses a relative origin. The six exit edits use
absolute coordinates. Map IDs are hexadecimal.

| Program | Address | Top left | Top pair | Bottom pair |
| --- | --- | --- | --- | --- |
| 0 | `$84:BBCF` | relative (0, 0) | 316 317 | 318 319 |
| 6 | `$84:BC2F` | (1536, 256) | 048 048 | 048 048 |
| 5 | `$84:BC1F` | (1536, 288) | 048 048 | 048 048 |
| 4 | `$84:BC0F` | (1536, 320) | 048 04C | 048 048 |
| 3 | `$84:BBFF` | (1536, 352) | 048 048 | 06E 048 |
| 2 | `$84:BBEF` | (1536, 384) | 048 048 | 068 070 |
| 1 | `$84:BBDF` | (1536, 416) | 043 044 | 055 055 |

## Engine coverage and next steps

The [Chameleon hook](../../tools/levels/hooks/chameleon.py) currently
exposes one `func_capsule` named `$chameleon.body-capsule` using the
[stage binding](../parity/x1-capsule-world-source.json). The existing
`ArmorCapsule.SpawnX1` and `X1ArmorCapsuleWorldControl` handle the capsule
itself. The hook allows it to appear by proximity before the encounter.
The reviewed package has no room controller for selector `$1D` and
`X1BossesModule` has no factory for RT-55J.

1. Implement and test RT-55J, its dependent actors and its retirement
   sequence in the optional X1 module. Retain native controller and
   collision evidence for the full fight before claiming parity.
2. Convert the single `$1D` placement into a named room controller with
   camera-column admission at its original coordinates. Test the lower
   route, the entrance threshold, retreat before activation, camera
   convergence, player control, allocation failure and checkpoint reload.
3. Replace the temporary proximity hook with a deferred, precached
   capsule request from phase `08`. Setting `SpawnOnNear=false` alone
   causes immediate spawning in `LevelEntityLoader`. Reuse the existing
   capsule and check ownership in addition to any `OnUpgradeGranted`
   listener so returning with Body cannot leave the exit closed.
4. Decode all seven foreground programs from the ROM when exporting.
   Reuse `ForegroundWrites` in
   [MMXCoreLoader.Breakables.cs](../../ROMExporter/MegaEDX/MMXCoreLoader.Breakables.cs)
   and `env_map_patch` with explicit outputs, accounting for the falling
   piece's final position. Preserve the different map IDs at the bottom.
5. Replace the temporary count exception in `regenerate_levels.py` with
   checks for the controller, capsule admission and patch wiring. Verify
   that repeated exports produce the same binary and editable level, then
   compare scene state and update timing against an original recording.
