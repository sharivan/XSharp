using XSharp.Engine.Entities;

namespace XSharp.Enemies.X2;

public sealed partial class X2ActorDispatcher
{
    bool? IX2CameraActorSlotSource.IsCameraActorSlotActive(int index) =>
        enemySlots?.UsesNativeSlots == true && (uint)index < 15 ? enemySlots.IsActive(index) : null;
}
