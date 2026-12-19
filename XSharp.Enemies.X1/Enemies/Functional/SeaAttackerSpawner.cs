using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Entities.Triggers;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>Native type2/0F event in Launch Octopus. A logical actor, not a
/// visible enemy or a single crossing trigger; it repeatedly admits groups near X.</summary>
[Entity("logic_sea_attacker_spawner")]
public sealed class SeaAttackerSpawner : Entity
{
    public bool ExtendedRise { get; set; }
    public X1SeaAttackerSpawnerControl OriginalControl { get; }=new();
    private long initializedFrame;
    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheEntityAssets<SeaAttacker>();Engine.PrecacheEntityAssets<ChangeDynamicPropertyTrigger>();
    }
    // A logical proximity placement still needs nonempty spatial bounds.
    // It never participates in contact or physical collision.
    protected override Box GetHitbox()=>new Box(-1,-1,2,2);
    protected override bool AutomaticallyRetireOffscreen=>false;
    protected override void OnCreate()
    {
        base.OnCreate();SpawnOnNear=Respawnable=KillOnOffscreen=true;
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();CheckTouchingEntities=false;
        OriginalControl.Initialize(Origin,ExtendedRise);initializedFrame=Engine.FrameCounter;
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        OriginalControl.UpdateViewport(Engine.Camera.Left.Floor(),Engine.Camera.Top.Floor(),
            Engine.Camera.Width.Floor(),Engine.Camera.Height.Floor(),KillOnOffscreen);
        if(!OriginalControl.Alive)Kill();
    }
    protected override void OnThink()
    {
        base.OnThink();if(Engine.FrameCounter==initializedFrame)return;
        OriginalControl.Advance(unchecked((ushort)(Engine.Player?.Origin.X.Floor()??Origin.X.Floor())),
            ()=>unchecked((byte)Engine.RNG.NextValue()),Emit,CreatePaletteBoundary,
            Engine.Camera.Left.Floor(),Engine.Camera.Top.Floor(),Engine.Camera.Width.Floor(),Engine.Camera.Height.Floor(),KillOnOffscreen);
        if(!OriginalControl.Alive)Kill();
    }
    private void CreatePaletteBoundary()
    {
        if(Engine.Entities.Count>=XSharp.Engine.Consts.MAX_ENTITIES)return;
        ChangeDynamicPropertyTrigger boundary=Engine.AddChangeDynamicPropertyTrigger(Origin,DynamicProperty.PALETTE,1,0,SplitterTriggerOrientation.VERTICAL);
        boundary.KillOnOffscreen=true;
    }
    private bool Emit(SeaAttackerRiseBand band)
    {
        if(Engine.Entities.Count>=XSharp.Engine.Consts.MAX_ENTITIES)return false;
        var pool=Engine.UseOriginalObjectSlots?SnesObjectPoolController.GetOrCreate(Engine,0x0E68,64,15).Pool:null;
        if(pool is {HasFree:false})return false;
        SeaAttacker body=Engine.Entities.Create<SeaAttacker>(new{Origin,ExtendedRise,RiseBand=band});
        if(pool!=null)
        {
            if(!pool.TryAllocate(body.Index,out var slot))throw new InvalidOperationException("Sea Attacker allocation changed.");
            body.NativeSlot=slot;
        }
        body.Spawn();return true;
    }
}
