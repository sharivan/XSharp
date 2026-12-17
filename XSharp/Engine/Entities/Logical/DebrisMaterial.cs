namespace XSharp.Engine.Entities.Logical;

/// <summary>Local material selected by checkpoint or directional boundary for debris-based effects.</summary>
[Entity("env_debris_material")]
public sealed class DebrisMaterial : LogicalEntity
{
    [Property] public string CheckpointMaterials { get; set; } = "";
    public int Material { get; private set; }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckTouchingEntities = false;
        Reset();
    }

    [Input]
    public void Reset()
    {
        int point = Engine.CurrentCheckpoint?.Point ?? 0;
        var materials = CheckpointMaterials?.Split(',') ?? [];
        Material = point < materials.Length && int.TryParse(materials[point], out int value) && value >= 0
            ? value : 0;
    }

    [Input]
    public void SetMaterial(int value)
    {
        if (Enabled && value >= 0)
            Material = value;
    }
}
