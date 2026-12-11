using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

public enum MissileTilePattern { AlternatingColumns, BlankColumns }

/// <summary>X1 event46 at87:BC8B: invisible map receiver with strip destruction.</summary>
public sealed class Missile : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Missile),
        new(EnemyMotion.Stationary, Health:32, Damage:0))
    { HasSpriteBody=false, PlacementParameters=Placement };
    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    public override bool InitializeInCurrentUpdate => true;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override bool UseX1StandardBusterDamage => true;
    [Property] public Vector CenterOffset { get; set; }
    [Property] public Box DamageBounds { get; set; } = new(-52,-32,104,64);
    [Property] public Vector DestructionOffset { get; set; } = new(-48,-32);
    [Property] public int DestructionStrips { get; set; } = 6;
    [Property] public MissileTilePattern TilePattern { get; set; }
    [Property] public string ReplacementTilemap { get; set; } = "ForegroundTilemap";
    [Property] public int[] EvenColumnMaps { get; set; } = [.. X1MissileData.EvenColumn];
    [Property] public int[] OddColumnMaps { get; set; } = [.. X1MissileData.OddColumn];
    [Property] public int[] BlankColumnMaps { get; set; } = [.. X1MissileData.BlankColumn];
    public X1MissileControl OriginalControl { get; } = new();
    private long initializedFrame;
    private int age;
    public override int ControllerAge => age;

    private static object Placement(ushort selector, Vector origin)
    {
        if (selector >= X1MissileData.Variants.Length)
            return new { Origin=origin }; // Custom defaults, never an out-of-table ROM read.
        var v = X1MissileData.Variants[selector];
        return new { Origin=origin, CenterOffset=v.Target-origin, DamageBounds=v.Bounds,
            DestructionOffset=v.StripStart-v.Target, DestructionStrips=v.Strips,
            TilePattern=v.Blank?MissileTilePattern.BlankColumns:MissileTilePattern.AlternatingColumns };
    }
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<MissileTremor>();
    }
    protected override void OnCreate() { base.OnCreate(); SpawnFacedToPlayer=false; MirrorAnimationFromDirection=false; }
    protected override void OnSpawn()
    {
        base.OnSpawn(); age=0;
        CheckCollisionWithWorld=CheckCollisionWithSolidSprites=false;
        Respawnable=false; ContactDamage=0; Visible=false; Animating=false;
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn(); initializedFrame=Engine.FrameCounter;
        // Keep the imported activation point in initParams. Native initialization
        // moves only the active damage receiver to its fixed target center.
        OriginalControl.Initialize(Origin+CenterOffset,DestructionOffset,DestructionStrips,TilePattern==MissileTilePattern.BlankColumns,
            EvenColumnMaps,OddColumnMaps,BlankColumnMaps);
        Origin=OriginalControl.Origin; Visible=false;
    }
    protected override Box GetHitbox() => DamageBounds;
    protected override Box GetCollisionBox() => DamageBounds;
    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics() { }
    protected override void UpdateController()
    {
        age++;
        if (Engine.FrameCounter != initializedFrame)
            OriginalControl.Advance(Engine.RNG.NextAccumulatorValue,Explode,ReplaceMaps,()=>MissileTremor.Request(Engine));
        Origin=OriginalControl.Origin; Velocity=Vector.NULL_VECTOR; Visible=false;
        if (!OriginalControl.Alive) Kill();
    }
    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
        => OriginalControl.Phase==0 && base.OnTakeDamage(attacker,ref damage);
    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
        => damage>0 && attacker is INativeWeaponAttack {UsesOriginalWeaponDamage:true,WeaponGame:OriginalGame.X1,NativeWeaponIndex:<30} hit
            ? X1MissileData.Damage[hit.NativeWeaponIndex] : base.GetWeaponDamage(attacker,damage);
    protected override bool OnBreak()
    {
        OriginalControl.RequestDestruction(); HitResponse=XSharp.Engine.Entities.Enemies.HitResponse.IGNORE;
        if (Health>0) Health=0;
        return false; // Native subphases own the delayed destruction and removal.
    }
    protected override void DropItems() { }
    private void Explode(Vector origin)
    {
        Engine.PlayNativeSound(OriginalGame.X1,0x23,"Missile strip explosion",GetType().FullName,deduplicate:false);
        Engine.SpawnExplosion(origin,ExplosionEffectSound.NONE,OriginalGame.X1);
    }
    private void ReplaceMaps(X1MissileMapWrite[] writes)
    {
        var layout=Engine.World.ForegroundLayout;
        var resolved=writes.Select(w=>(w.Position, Map:Engine.ResolveLevelMap(ReplacementTilemap,w.Map))).ToArray();
        foreach (var write in resolved)
        {
            var position=write.Position+Consts.WORLD_OFFSET;
            if (position.X>=0 && position.Y>=0 && position.X<layout.Width && position.Y<layout.Height)
                layout.SetMapLocal(position,write.Map);
        }
    }
}

/// <summary>The original horizontal effect is global and outlives its requester.</summary>
internal sealed class MissileTremor : Entity, ICameraShakeSource
{
    public X1HorizontalShakeControl Control { get; } = new();
    private long requestedFrame;
    public override bool InitializeInCurrentUpdate => true;
    protected override bool AutomaticallyRetireOffscreen => false;
    public Vector CameraShakeOffset => new(Control.Offset,0);
    [Precache] internal static void Precache() { }
    internal static void Request(BaseEngine engine)
    {
        var effect=engine.Entities.OfType<MissileTremor>().FirstOrDefault(e=>(e.Alive || e.Spawning) && !e.MarkedToRemove);
        if (effect==null)
        {
            if (!engine.Entities.TryCreate<MissileTremor>(out var created)) return;
            effect=created.Target; effect.Spawn();
        }
        effect.Control.Begin(6,5,2); effect.Control.Advance(); effect.requestedFrame=engine.FrameCounter;
    }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.FrameCounter!=requestedFrame) Control.Advance();
        if (!Control.Active) Kill();
    }
}
