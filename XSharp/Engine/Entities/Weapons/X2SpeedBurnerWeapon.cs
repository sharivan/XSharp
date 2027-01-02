using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
namespace XSharp.Engine.Entities.Weapons;

[NativeSoundGame(OriginalGame.X2)]
public sealed class X2SpeedBurnerWeapon : X2SpecialWeapon,INativeWeaponAttack,IX2SpeedBurnerTerrain,IPlayerControlSource,IPlayerPaletteEffect
{
    [Precache] internal new static void Precache()=>Engine.PrecacheSpeedBurnerArt();
    private X2SpeedBurnerControl fire=new();
    private X2SpeedBurnerDashControl dash=new();
    private X2SpeedBurnerAuraControl aura=new();
    private long initializedFrame;private bool motionStarted;
    [XSharp.Serialization.NamedSnapshotOnly] private bool extinguished;
    // $00:CF12..CF1E runs the player terrain pass after the weapon pass.
    // Keep this update's tile contact even if the host resolves motion first.
    [XSharp.Serialization.NotSerializable] private long playerWaterFrame = -1;
    [XSharp.Serialization.NotSerializable] private bool playerTileWater;

    internal void CapturePlayerWater(Player player)
    {
        playerWaterFrame = Engine.FrameCounter;
        playerTileWater = player.CheckCollisionWithWorld && player.WorldCollider.Underwater;
    }

    private bool PlayerTileWater => playerWaterFrame == Engine.FrameCounter
        ? playerTileWater : PlayerOwner.CheckCollisionWithWorld && PlayerOwner.WorldCollider.Underwater;

    public bool Charged {get;set;}
    // $02:B06B selects list zero for the charged aura.
    protected override int? ObjectSubmissionIndex => Charged
        ? SnesObjectPoolController.X2WeaponSubmissionIndex(this) : base.ObjectSubmissionIndex;
    protected override byte? OriginalObjectQueue => Charged && ObjectSubmissionIndex.HasValue
        ? (byte)0 : base.OriginalObjectQueue;
    public bool GroundFlame {get;set;}
    public Direction InitialDirection {get;set;}
    public OriginalGame WeaponGame=>OriginalGame.X2;
    public byte NativeWeaponIndex => Charged ? (byte)0x17 : fire.Water ? (byte)0x23 : (byte)0x0E;
    public override WeaponAttackIdentity AttackIdentity=>new("speed_burner",Charged?"charged":"normal");
    public X2SpeedBurnerControl.State OrdinaryState=>fire.Snapshot;
    internal X2SpeedBurnerAuraControl.State? AuraState => Charged && Alive ? aura.Snapshot : null;
    public bool Burning=>Charged&&dash.Active;
    public bool GroundedStart => dash.GroundedStart;
    // The weapon may exist before it gets the next player dispatch.
    internal bool DispatchingAirBurner => Burning && !GroundedStart && motionStarted;
    // $02:B06D/B078 sets player +$30. $02:B0FB clears it on immersion.
    // Alternating aura hit checks and the subsequent dry graphics are separate.
    internal bool ProtectsFromEnemyContact => Burning && !extinguished;
    public byte BurningTimer=>dash.Timer;
    public SpeedBurnerExit BurningExit=>dash.Exit;
    internal int IntegerHorizontalMotion=>Origin.X.Floor()-fire.ChildOrigin.X.Floor();
    public override bool InitializeInCurrentUpdate=>true;
    protected override FixedSingle GetBaseDamage() => Charged ? 4 : fire.Water ? 1 : 2;
    protected override void OnCreate(){base.OnCreate();SpriteSheetName=BaseEngine.SpeedBurnerSheet;SetAnimationNames("Original");}
    protected override void OnCreateResources()
    {SpriteSheetName=Charged?BaseEngine.SpeedBurnerAuraSheet:BaseEngine.SpeedBurnerSheet;base.OnCreateResources();}
    private bool OwnerInvalid=>PlayerOwner==null||!PlayerOwner.Alive||PlayerOwner.MarkedToRemove||PlayerOwner.Dying||PlayerOwner.NoClip||
        PlayerOwner.IsCaptured||PlayerOwner.MountedVehicle!=null||PlayerOwner.TakingDamage||PlayerOwner.CrossingBossDoor||PlayerOwner.TeleportSequenceActive;
    protected override void OnSpawn()
    {
        base.OnSpawn();initializedFrame=Engine.FrameCounter;DefaultDirection=Direction.LEFT;Direction=InitialDirection;
        Layer=PlayerOwner.Layer;KillOnOffscreen=false;CheckCollisionWithWorld=GroundFlame;CheckCollisionWithSolidSprites=false;AutoAdjustOnTheFloor=false;
        ReflectionSoundGame=OriginalGame.X2;
        if(Charged)
        {
            dash.Begin(PlayerOwner.HasFloorContact,Direction==Direction.RIGHT,unchecked((short)-(PlayerOwner.Velocity.Y.RawValue>>8)));
            // $02:B0A7 checks only player +$70. The moving line starts on the next dispatch.
            aura.Begin(PlayerTileWater);
            extinguished = !aura.Visible;
            motionStarted = false;
        }
        else
        {
            if (!GroundFlame) Origin = LaunchOrigin(Direction);
            // $02:AE38 enters $B018. Later checks at $02:AE65 enter $B01D instead.
            bool wet = !GroundFlame && (PlayerTileWater || Water(Origin));
            fire.Begin(Origin, Direction == Direction.RIGHT, GroundFlame, wet);
            if(fire.SoundRequested is {} cue)PlayCue(cue);
        }
        Sync();
    }
    protected override void OnPostSpawn(){base.OnPostSpawn();Sync();}
    protected override void OnThink()
    {
        base.OnThink();
        if(Charged)
        {
            if(OwnerInvalid||!Engine.AllowSimultaneousWeaponFamilies&&Engine.SelectedSpecialWeapon?.Id!=BaseEngine.SpeedBurnerWeaponId){Kill();return;}
            // X2 $02:B0B9 moves to disposal ($0A) on exit. $02:B102
            // releases the charged slot on the next weapon pass.
            if (!aura.Alive) { Kill(); return; }
            if (Engine.FrameCounter != initializedFrame)
            {
                // $02:B0B9 follows the player action, even when the scene
                // owner has replaced us and AdvancePlayerControl is skipped.
                if (dash.Active && PlayerOwner.InputLocked) dash.Cancel();
                bool tile = PlayerTileWater;
                var water = DynamicWater;
                var origin = PlayerOwner.SpeedBurnerOrigin;
                bool submerged = tile || water?.IsSubmerged(origin) == true;
                byte gate = !tile && submerged && water?.GetSurfaceY(origin) is int line
                    ? unchecked((byte)line) : (byte)1;
                aura.Step(dash.Active, submerged, Engine.FrameCounter, gate);
                if (!aura.Visible) extinguished = true;
            }
            if(aura.BubbleRequested)Engine.EmitX2WaterVapor(PlayerOwner.SpeedBurnerOrigin,Direction,Layer,scatter:true);
            if (!aura.Alive)
            {
                Damage = 0;
                Visible = false;
                return;
            }
        }
        else if(Engine.FrameCounter!=initializedFrame)
        {
            fire.Step(this,Engine.Camera.Left.Floor(),Engine.Camera.Top.Floor(),Engine.FrameCounter);
            Origin=fire.Origin;
            if(fire.GroundFlameRequested)Engine.EmitSpeedBurnerGroundFlame(this,fire.ChildOrigin);
            if(fire.TrailRequested)Engine.EmitSpeedBurnerTrail(this,fire.ChildOrigin);
            if(fire.WaterPlumesRequested)Engine.EmitSpeedBurnerWaterPlumes(this,fire.ChildOrigin);
            if(!fire.Alive){Kill();return;}
        }
        Sync();
    }
    private void Sync()
    {
        // $02:B10C follows the player's integer position without copying subpixels.
        Origin = Charged ? WeaponSlot.ApplyFractions(PlayerOwner.SpeedBurnerOrigin) : fire.Origin;
        Velocity=Charged?dash.Velocity:fire.Velocity;
        Damage=(Charged?aura.CanDamage:fire.CanDamage)?BaseDamage:0;
        Visible=Charged?aura.Visible:fire.Visible;
        SetCurrentAnimationByName("Original",Charged?aura.Image:fire.Image);Animating=false;
        PaletteName=Charged?BaseEngine.SpeedBurnerAuraSheet:BaseEngine.SpeedBurnerSheet;
    }
    public bool ControlsPlayer(Player player)=>Charged&&dash.Active&&!OwnerInvalid&&ReferenceEquals(player,PlayerOwner)&&
        (Engine.AllowSimultaneousWeaponFamilies||Engine.SelectedSpecialWeapon?.Id==BaseEngine.SpeedBurnerWeaponId)&&!player.InputLocked;
    public PlayerControlFrame AdvancePlayerControl(Player player)
    {
        player.ReadExternalActionInput();
        if(Engine.Paused)return new(player.Velocity,Vector.NULL_VECTOR,PlayerState.DASH);
        if(!Engine.AllowSimultaneousWeaponFamilies&&Engine.SelectedSpecialWeapon?.Id!=BaseEngine.SpeedBurnerWeaponId)
        {dash.Cancel();return player.FinishSpeedBurnerAction(SpeedBurnerExit.Interrupted,dash.Velocity);}
        CapturePlayerWater(player);
        bool right=Direction==Direction.RIGHT;
        dash.Step(new(player.HasFloorContact,right?player.BlockedRight:player.BlockedLeft,
            !player.InputLocked&&player.Keys.HasFlag(right?Keys.LEFT:Keys.RIGHT),player.PressedJump,!player.BlockedUp));
        if(dash.SoundRequested)PlayCue(0x3A);
        if(!dash.Active)
            return player.FinishSpeedBurnerAction(dash.Exit,dash.Velocity) with { Motion = dash.Motion };
        bool first=!motionStarted;motionStarted=true;
        player.AdvanceSpeedBurnerAction(first);
        return new(dash.Velocity,dash.Motion,PlayerState.DASH,first,first?0:-1);
    }
    public string GetPlayerPaletteName(Player player)=>ControlsPlayer(player)?aura.PalettePhase switch
        {1=>"X2 Speed Burner Charge1",2=>"X2 Speed Burner Charge2",_=>"X2 Speed Burner Player"}:null;
    private void PlayCue(byte cue)=>Engine.PlayNativeSound(OriginalGame.X2,cue,"Speed Burner",GetType().FullName);
    protected override Box GetHitbox()=>Charged?new((0,4),(-20,-20),(20,20)):
        Direction==Direction.RIGHT?fire.Hitbox.Mirror(Vector.NULL_VECTOR):fire.Hitbox;
    // $08:CD5E reads the terrain probes at $06:B7C4+5. Only enemy
    // contact uses the wider 9x7 half-extents at the start of the record.
    protected override Box GetCollisionBox() => GroundFlame
        ? new Box((0, -1), (-4, -5), (4, 5)) : GetHitbox();
    public override bool CanHit(Enemy enemy)=>Damage>0&&X2BusterControl.Intersects(Hitbox,enemy.Hitbox);
    protected override void OnStartTouch(Entity entity){if(entity is Enemy enemy&&CanHit(enemy))Hit(enemy);}
    protected override void OnTouching(Entity entity){if(entity is Enemy enemy&&CanHit(enemy))Hit(enemy);}
    protected override bool CheckTouching(Entity entity) => entity is Enemy enemy
        ? !enemy.OwnsWeaponCollisionPass && CanHit(enemy) : base.CheckTouching(entity);
    protected override void OnHit(Enemy enemy, FixedSingle damage)
    {
        base.OnHit(enemy, damage);
        bool lethal = !RegisterHit(enemy, damage).Inhibit;
        if (!Charged) fire.Hit(lethal);
    }

    public override void Reflect()
    {
        if (!Charged) fire.Hit();
        Damage = 0;
        PlayReflectionSound();
    }
    protected override void DoPhysics(){}
    bool IX2SpeedBurnerTerrain.IsWater(Vector position)=>Water(position);
    // $02:B023 masks the muzzle probe. $02:AF8A compares the raw byte 24 pixels below.
    private bool Water(Vector position) => (Material(position) & 0x3F) is 0x0D or 0x0E || InDynamicWater(position);
    private byte Material(Vector position)
    {
        var layout=Engine.World.ForegroundLayout;position+=Consts.WORLD_OFFSET;
        return position.X<0||position.Y<0||position.X>=layout.Width||position.Y>=layout.Height?(byte)0:
            (byte)(layout.GetMapFrom(position)?.CollisionData ?? CollisionData.NONE);
    }
    byte IX2SpeedBurnerTerrain.MaterialBelow(Vector position)=>Material(position+(0,24));
    X2SpeedBurnerContact IX2SpeedBurnerTerrain.ProbeGroundFlame(Vector position,Vector velocity)
    {
        Velocity=velocity;var collider=WorldCollider;Origin+=Move(collider,position-Origin,true,false);
        return new(Origin,(byte)((collider.Landed?4:0)|(collider.BlockedRight?1:0)|(collider.BlockedLeft?2:0)|(collider.BlockedUp?8:0)));
    }
    protected override void OnDeath(){dash.Cancel();base.OnDeath();}
}
