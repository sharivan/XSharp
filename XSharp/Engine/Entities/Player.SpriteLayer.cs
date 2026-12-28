using XSharp.Engine.IO;

namespace XSharp.Engine.Entities;

public partial class Player
{
    private SpriteLayerMode sceneLayer;
    public SpriteLayerMode SceneLayer => sceneLayer;

    /// <summary>Scripted OBJ priority, kept separately from map and checkpoint
    /// preferences. Automatic restores the stage's ordinary player priority.</summary>
    public void SetSceneLayer(SpriteLayerMode value)
    {
        if (!System.Enum.IsDefined(value)) throw new System.ArgumentOutOfRangeException(nameof(value));
        sceneLayer = value;
        RefreshSpriteLayer();
    }

    internal void RefreshSpriteLayer()
    {
        int scripted = SpriteLayers.Resolve(sceneLayer, Engine.NativePlayerLayer);
        var level = Engine.CurrentLevelPackage;
        Layer = level == null ? scripted : SpriteLayers.Resolve(level.PlayerLayer(Engine.CurrentCheckpoint), scripted);
    }
}
