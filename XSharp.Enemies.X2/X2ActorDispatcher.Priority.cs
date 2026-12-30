using XSharp.Engine.Content;
using XSharp.Engine.Entities;

namespace XSharp.Enemies.X2;

public sealed partial class X2ActorDispatcher
{
    // $00:DAE5 assigns the first available enemy slot. After an earlier
    // placement returns, managed indices can run opposite to bank order.
    // Read the live reservation so slot reuse and restored games agree.
    internal static int SlotPriority(Sprite actor)
    {
        if (!Engine.UseOriginalObjectSlots || Engine.CurrentGame != OriginalGame.X2)
            return 0;

        foreach (var entity in Engine.Entities)
        {
            if (entity is not X2ActorDispatcher { Alive: true, MarkedToRemove: false } dispatcher)
                continue;
            int priority = dispatcher.LinkedEnemyPriority(actor);
            if (priority != 0)
                return priority;
        }
        return 0;
    }
}
