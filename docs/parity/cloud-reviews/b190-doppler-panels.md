# B190–193 · Managed door style and the first output

ENG-20261229-14, X3, `b278f85d`. The stage 12 package's three
`boss_door` entities have no `Style` field. Running `AddBossDoor`
and `LevelEntityLoader.ApplyMetadata` with their actual properties
leaves all three in `READY`, `Standard`, `VERTICAL`, with `RoomPanel`
false. This matters before a crossing starts. The first lock test in
`BossDoor.OnStartTrigger` only scans live `IX3RoomDoorLock` entities
when `RoomPanel` is true.

## Compiled control

Use the real panel at X 504, 1272 or 2552. Advance a pad 8 and a
`WeaponDispenser` through their initial `OnThink` on the stage 12
host. At completion mask `$7F` both expose `BlocksRoomDoor=true`.
Give the panel a player at relative (−10,+3). Invoke `OnStartTrigger`
directly. A `StartTriggerEvent` subscriber records the output, then
locks the door to stop before any later crossing work. Reset that
instrumentation before the next invocation.

| Completion | Live actors supplied | Event with package style | Event when forcing `Room` |
| --- | --- | --- | --- |
| `$7F` | Both | yes | no |
| `$7F` | Pad only | yes | no |
| `$7F` | Dispenser only | yes | no |
| `$7F` | Neither | yes | yes |
| `$FF` | Both | yes | yes |
| `$00` | Both | yes | no |

All three panels give these six results. The test changes only the
style for the second column of observations. It supplies the lifetimes
and masks independently. It skips sprite precaching, touch detection,
map writes and movement. The first measured difference occurs at the
output, before those later effects.

The current owner properties in `DopplerPad` and `WeaponDispenser`
also read the live mask. `BossDoor` ignores removed owners. In the
[CPU control](b190-doppler-gate.md), the dispenser samples `$1FDA`
during initialization and the resulting bit survives its removal.
Changing the style in this control exposes that second distinction.
The [object dispatcher](b195-doppler-objects.md) has a separate gap
for both `$48` records.

Run `python -B -m unittest -v test_x3_doppler_panels` from `tools/parity`
with `XSHARP_TEST_X3_DOPPLER_B2_MANAGED` pointing to the matching
private .NET 9 `XSharp.Tests` output. The build excluded only
`X3GravityWellLightTests.cs` for the missing `StepGravityPlatform`
symbol (CS0103). No engine source was changed.
