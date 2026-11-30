using XSharp.Engine.Entities;
using XSharp.Engine.Parity;

namespace XSharp.Enemies.X2;

internal interface IX2PlacedEnemy
{
    Sprite Actor
    {
        get;
    }
    bool UsesNativeStreaming
    {
        get;
    }
    ushort PlacementX
    {
        get;
    }
    ushort PlacementY
    {
        get;
    }
    void AssignNativeSlot(SnesObjectSlot slot);
}
