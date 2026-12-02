# Runtime fixture contracts after the master refactor

Validated on 2026-12-02 on `feature/player-armors` after merging current master.
The complete `XSharp.Tests` run passes 5,017 cases, with zero failures and 34
existing skips. The first complete run exposed 49 failures beyond the earlier
focused groups; those cases are included in the passing run, not disabled.

## Runtime properties and positional serialization

Tests now configure `CurrentStage`, `CurrentLevelPackage` and the native pool's
`Pool` property instead of private fields removed by the refactor. The physics
serialization guard locates the single PlayerPhysicsProfile storage field by
its type and still requires the engine's NotSerializable marker. The test keeps
its uninitialized-player legacy fallback check; it does not assume the old
private spelling survives an auto-property conversion.

## Reviewed native actors and their fixtures

- Amenhopper's initialization already reads the player; its fixture provides one.
- Armor Soldier fixtures prepare their Ride Armor and effects. Their death test
  starts from zero HP, observes the native delay and checks their dedicated
  explosion without creating a second pilot. Crusher's lethal-hit test preserves
  its delayed carrier death and surviving head signal instead of forcing Break.
- Planty and Gas Pipe start with zero contact damage; their source controllers
  enable it later. Damage checks preserve native invulnerability on top of the
  common shot-response flag, rather than forcing vulnerable states.
- Attack fixtures supply attachment walls for Dodge Blaster and Barite Laser,
  the collision-3B obstacle for Morgun, the explicit Ray Trap activation and
  enough updates for native approach/reload/windup scripts. Crag Man uses the
  reviewed RNG seed0109, whose next value030C passes its gate; seed0001 is a fixed
  point and can never pass that gate. Unreviewed actors still must remain idle.
- Actual projectiles must differ from their owner type and initialize their own
  animation. Profile-declared child types are checked when applicable; native
  companions are not required to match a null generic-brain ChildType entry.
- Notor Banger's jumping test enables its native bit0 option. Floor assertions
  inspect the integer support pixel, not the exclusive edge of a combat box.
  Ball de Voux uses its extracted five-byte terrain descriptor and WORLD_OFFSET,
  independently of its taller damage box, and its native airborne state.
- Compressor owns terrain resolution and disables the generic Landed flag.
  Its sound fixture places X below the plate, observes native impact state08,
  then checks a stationary impact and one cue across subsequent updates.
- The mocked arena supplies the shared Enemy precache prerequisite, an explosion
  frame sequence and a silent sound channel. This keeps the fixture independent
  of real audio devices/decoding while exercising projectiles and effects that
  reach collision and death. Separate hosted smokes validate real asset loading.

These changes repair the fixtures' inputs and assertions; no enemy or player
controller was altered to make these tests pass. Original-game frame parity and
full legacy cross-build binary compatibility remain separate validation work.

Run from the repository root:

```powershell
dotnet test XSharp.Tests/XSharp.Tests.csproj --no-restore
```
