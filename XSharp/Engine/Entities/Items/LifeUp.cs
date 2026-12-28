using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;

using static XSharp.Engine.Consts;

namespace XSharp.Engine.Entities.Items;

public partial class LifeUp : Item
{
    #region Precache
    [Precache]
    internal static void Precache()
    {
        Engine.CallPrecacheAction<Weapon>();
    }
    #endregion

    public LifeUp()
    {
        SpriteSheetName = "X Weapons";

        SetAnimationNames("LifeUp");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();

        CurrentAnimationIndex = 0;
        CurrentAnimation.StartFromBegin();
        if (X2PlacedLife)
        {
            // X2 $01:E369 reads the stage table, independent of current
            // scene changes and the author's player-only layer setting.
            Layer = Engine.NativePlayerLayer;
            StartX2Life();
        }
    }

    protected override void OnCollecting(Player player)
    {
        if (player.Lives < MAX_LIVES)
        {
            player.Lives++;
            Engine.PlayCollectionSound(Players.CollectionAudioAction.ExtraLife);
        }
        else if (X2PlacedLife && player.Lives > MAX_LIVES)
            player.Lives = MAX_LIVES; // $01:DA76 repairs a damaged counter without a cue.
    }
}
