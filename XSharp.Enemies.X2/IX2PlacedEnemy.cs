using XSharp.Engine.Parity;
using XSharp.Engine.Entities;

namespace XSharp.Enemies.X2;

internal interface IX2PlacedEnemy
{
    Sprite Actor { get; }
    bool UsesNativeStreaming { get; }
    ushort PlacementX { get; }
    ushort PlacementY { get; }
    void AssignNativeSlot(SnesObjectSlot slot);
}
