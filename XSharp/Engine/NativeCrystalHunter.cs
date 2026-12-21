using System.Linq;
using System.Collections.Generic;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    public const string CrystalHunterWeaponId="crystal_hunter";
    internal const string CrystalHunterSheet="X2 Crystal Hunter";
    // Derived lookup only: capture ownership is serialized in the new weapon,
    // preserving the saved field layout of every preexisting Enemy subclass.
    private readonly List<X2CrystalHunterWeapon> crystalCaptures=[];
    private long crystalCaptureFrame=long.MinValue;
    private X2CrystalHunterTimeEffect crystalTime;
    private long crystalTimeFrame=long.MinValue;
    private void InvalidateCrystalHunterCaptures(){crystalCaptures.Clear();crystalCaptureFrame=long.MinValue;crystalTime=null;crystalTimeFrame=long.MinValue;}
    internal void TrackCrystalHunterTime(X2CrystalHunterTimeEffect effect){crystalTime=effect;crystalTimeFrame=FrameCounter;}
    private X2CrystalHunterTimeEffect CrystalHunterTime
    {
        get
        {
            if(crystalTimeFrame!=FrameCounter)
            {
                crystalTimeFrame=FrameCounter;
                crystalTime=Entities?.OfType<X2CrystalHunterTimeEffect>().FirstOrDefault(e=>e.Alive&&!e.MarkedToRemove);
            }
            return crystalTime is {Alive:true,MarkedToRemove:false}?crystalTime:null;
        }
    }
    // Source1F25..2B selects the frozen dispatchers during the distortion.
    // Keep the effect's own clock alive and release the rest when it clears HDMA.
    private bool CrystalHunterAllowsUpdate(Entity entity)=>CrystalHunterTime is not {} effect||
        !effect.Distortion.Active||ReferenceEquals(entity,effect)||
        entity is not Sprite&&entity is not IEntityUpdateOwner&&!ReferenceEquals(entity,Camera);
    private void RefreshCrystalHunterCaptures()
    {
        if(crystalCaptureFrame==FrameCounter)return;
        crystalCaptureFrame=FrameCounter;crystalCaptures.Clear();
        if(Entities!=null)crystalCaptures.AddRange(Entities.OfType<X2CrystalHunterWeapon>()
            .Where(c=>c.Alive&&!c.MarkedToRemove&&c.CapturedEnemy!=null));
    }
    internal void TrackCrystalHunterCapture(X2CrystalHunterWeapon controller)
    {
        RefreshCrystalHunterCaptures();if(!crystalCaptures.Contains(controller))crystalCaptures.Add(controller);
    }
    internal bool IsCrystalHunterCaptive(Entities.Enemies.Enemy enemy)
    {
        RefreshCrystalHunterCaptures();
        return crystalCaptures.Any(c=>c.Alive&&!c.MarkedToRemove&&ReferenceEquals(c.CapturedEnemy,enemy));
    }
    private void PrepareNativeCrystalHunter()
    {
        if(specialWeapons.ContainsKey(CrystalHunterWeaponId)||!AssetExistsForPrecache("Weapons/X2/CrystalHunterX2.json"))return;
        RegisterSpecialWeapon(LoadSpecialWeaponAsset("Profiles/X2/crystal-hunter.json"),new SpecialWeaponController(
            player=>FireCrystalHunter(player,false),engine=>engine.PrecacheEntityAssets<X2CrystalHunterWeapon>())
            {ChargedFire=player=>FireCrystalHunter(player,true)});
    }
    internal void PrecacheCrystalHunterArt()
    {
        CapsuleAtlasPresentation.Precache(this,"CrystalHunterX2",CrystalHunterSheet,0x10,16,game:"X2",category:"Weapons");
        PrecacheNativeWeaponPlayerPalette("Weapons/X2/CrystalHunterX2.json","X2 Crystal Hunter Player");
        PrecacheEntityAssets<SnesObjectPoolController>();
        PrecacheEntityAssets<X2CrystalHunterTimeEffect>();
        PrecacheEntityAssets<X2CrystalHunterFragment>();
        PrecacheEntityAssets<Entities.Items.SmallHealthRecover>();
        PrecacheEntityAssets<Entities.Items.BigHealthRecover>();
    }
    private bool FireCrystalHunter(Player player,bool charged)
    {
        if(player==null||player.Dying||player.NoClip||player.IsCaptured||player.MountedVehicle!=null||!CanAllocateSpinPart(player))return false;
        if(charged)
        {
            if(Entities.OfType<X2CrystalHunterTimeEffect>().Any(e=>!e.MarkedToRemove&&(e.Alive||e.Spawning)))return false;
            X2CrystalHunterTimeEffect effect=Entities.Create<X2CrystalHunterTimeEffect>(new{PlayerOwner=player});effect.Spawn();return true;
        }
        // AF57 allows one outgoing shot; player+AA ($0A82) additionally limits
        // all Crystal Hunter actors to three. Formation releases only the former.
        var crystals=Entities.OfType<X2CrystalHunterWeapon>().Where(e=>!e.MarkedToRemove&&(e.Alive||e.Spawning)).ToArray();
        if(crystals.Length>=3||crystals.Any(e=>e.CountsAsOutgoing))return false;
        // X2 $00:DB02 scans nine 64-byte weapon records. Integer launch
        // and capture writes retain the previous occupant's subpixels.
        var pool = UseOriginalObjectSlots
            ? SnesObjectPoolController.GetOrCreate(this, 0x10D8, 64, 9, OriginalGame.X2) : null;
        if (pool is { Pool.HasFree: false } || Entities.Count >= Consts.MAX_ENTITIES) return false;
        X2CrystalHunterWeapon shot=Entities.Create<X2CrystalHunterWeapon>(new{PlayerOwner=player,
            Origin=player.SpecialWeaponGunOrigin,Upward=player.Keys.HasFlag(Keys.UP),
            InitialDirection=player.WallSliding?player.Direction.Oposite():player.Direction});
        if (pool != null)
        {
            if (!pool.TryReserveUntilDeath(shot, out var slot))
                throw new System.InvalidOperationException("Crystal Hunter slot changed during allocation.");
            shot.Origin = slot.ApplyFractions(shot.Origin);
        }
        shot.StartingDash = player.State == PlayerState.PRE_DASH;
        shot.Spawn();return true;
    }
    private bool AdmitCrystalHunterGameplay()
    {
        var time=CrystalHunterTime;
        return time==null||time.AdmitGameplay();
    }
    internal void EmitCrystalHunterShatter(X2CrystalHunterWeapon crystal)
    {
        PlayCommonSound(CommonAudioAction.EnemyExplosion,OriginalGame.X2,"Crystal Hunter shatter explosion",crystal.GetType().FullName);
        if(Entities.Count<Consts.MAX_ENTITIES)
        {
            var explosion=CreateExplosionEffect(crystal.Origin,ExplosionEffectSound.NONE,nativeGame:OriginalGame.X2);
            explosion.Target.NativeSoundGame=null;
        }
        var pool=UseOriginalObjectSlots?SnesObjectPoolController.GetOrCreate(this,0xB48,32,12).Pool:null;
        for(int i=7;i>=0;i--)
        {
            if(Entities.Count>=Consts.MAX_ENTITIES||pool is {HasFree:false})break;
            X2CrystalHunterFragment fragment=Entities.Create<X2CrystalHunterFragment>(new{Origin=crystal.Origin.RoundToFloor(),Layer=crystal.Layer});
            if(pool!=null)
            {
                if(!pool.TryAllocate(fragment.Index,out var slot))throw new System.InvalidOperationException("Crystal fragment allocation changed.");
                fragment.NativeSlot=slot;
            }
            fragment.AlternateImage=(RNG.NextValue()&1)!=0;
            fragment.Direction=crystal.Direction==Direction.RIGHT||(RNG.NextValue()&64)!=0?Direction.RIGHT:Direction.LEFT;
            fragment.AlternateSlotPhase=(i&1)!=0;fragment.Spawn();
        }
        PlayNativeSound(OriginalGame.X2,0x2C,"Crystal Hunter shatter",crystal.GetType().FullName);
        // Source row8 chooses only health, equally small/large; one RNG draw
        // occurs even if the pickup allocator cannot reserve a slot.
        bool large=(RNG.NextValue()&255)<128;
        if(Entities.Count<Consts.MAX_ENTITIES)
        {
            if(large)DropBigHealthRecover(crystal.Origin,Consts.ITEM_DURATION_FRAMES);
            else DropSmallHealthRecover(crystal.Origin,Consts.ITEM_DURATION_FRAMES);
        }
    }
}
