# Controller connection lifecycle

DX9 and both SDL-based hosts (DX11/OpenGL) use the shared DirectInput controller
provider. It enumerates **attached** game controllers every 500 milliseconds of
host wall time. A pad can be connected after startup or reconnected after a
disconnect without restarting the application or resetting graphics.

Every inventory connection/disconnection edge calls `ShowInfoMessage`, which
both displays a temporary in-game notice and records it in the developer console.
Host notices are drawn after the equipment menu, so a full-screen native menu
cannot cover a connection/disconnection message.
Discovery precedes the simulation's pause, console capture, frame advance and
movie EOF gates. It does not consume demo frames or modify simulation RNG.
The currently opened device remains selected when inventory order changes. If
it disappears, its handle is disposed and another attached device can take over.
When several pads are attached at startup, gamepads have precedence, followed
by a stable name/instance ordering. Only one pad controls the player at a time.

Acquisition/input errors release the handle and retry after the discovery
interval. Inventory comparison determines physical disconnection: focus loss
alone must not produce a disconnect notice. Repeated identical driver errors
produce one warning per monitor lifetime. Sparse/null button and POV arrays
are tolerated, retaining the existing normal/14-button layouts. Input is merged
only after a successful complete read, preventing partial reads from retaining
buttons. DirectInput also attempts reacquisition for InputLost/NotAcquired.

Input handles survive graphics resets and are disposed before the native input
context on final shutdown. Device identities, discovery deadlines and handles
are host state, excluded from movie/save-state serialization. Hardware handling
has no rendering or audio dependency. Custom hosts can override the optional
`CreateJoystickProvider` with `IJoystickProvider`; existing hosts implementing
only `CreateJoystick` retain a retrying legacy path, with generic notifications
and disconnection inferred from read failure.

## Validation

- 24 device-free regression cases cover edge notifications, reconnection,
  failover, stable selection, 500ms throttling, failed discovery/open/read,
  disposal, legacy compatibility, all eight POV directions and sparse buttons.
- 46 focused controller/console/command-dash regression cases passed together.
- DX9 smoke with `--controller-hotplug` uses synthetic device inventory and the
  production OnFrame/render/console paths on Sponge's packaged level. Connection,
  removal and reconnect passed with the console pausing simulation, during game
  pause and across graphics reset. Both notification destinations and handle
  disposal are checked. Audio is muted; no runtime ROM is used.
- Add `--demo-native-menu` with the Penguin demo to verify the notice against
  actual GPU pixels over the full-screen X1 pause menu. The fixture compares the
  top screen region with the menu raster and rejects a covered notification.
- 375 controller/native-menu/page regressions passed after the overlay change.
- DX9 smoke host, DX11 and OpenGL builds passed. Actual physical USB/Bluetooth
  hotplug and vendor driver behavior have not been exercised by this fixture.

Example (from the repository, with regenerated native assets available):

```powershell
dotnet test XSharp.Tests/XSharp.Tests.csproj --filter FullyQualifiedName~ControllerHotplugTests
dotnet run --project tests/XSharp.LevelSmoke --no-build -- XSharp.LevelSandbox/Assets/Levels/X2/02.xlevel 0 --content-root=XSharp --controller-hotplug
```
