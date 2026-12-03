namespace XSharp.Engine.Players;

/// <summary>X1 USA87:CB20..CB51 always resolves the upper and lower volumes,
/// then each expanded side probe. Unlike X3, action1E does not skip the upper
/// pass. Actor flag80 suppresses crushing before either displacement helper.</summary>
public static class X1CapsuleCollisionControl
{
    public static X3CapsuleCollisionControl.BodyResolution ResolveBody(ushort actorX, ushort actorY,
        ushort playerX, ushort playerY, X3CapsuleCollisionControl.Rectangle player,
        bool open, bool playerWasOnFloor)
        => X3CapsuleCollisionControl.ResolveBody(actorX, actorY, playerX, playerY, player,
            open, skipUpper: false, playerWasOnFloor, X1CapsuleWorldData.Colliders, suppressCrush: true);
}
