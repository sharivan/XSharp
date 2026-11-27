using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(OriginalGame.X2)]
    [InlineData(OriginalGame.X3)]
    public void StoredArmReadinessUsesTheEquippedFamilyAndClearsWhenEquipmentChanges(OriginalGame game)
    {
        var player = PrepareEquippedX3Arms();
        engine.EquipArmor(XSharp.Engine.Games.ArmorParts.Arms, new(game));
        // Keep the base buster different: equipment owns the stored-shot cue.
        engine.PlayerBuster = game == OriginalGame.X2 ? BusterProfile.X3 : BusterProfile.X2;
        player.RestoreNativeBusterCharge(new(200, 0, 1, 2, 4, 0, 2));
        var cues = new List<XSharp.Engine.Sound.NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        var updateEffects = typeof(Player).GetMethod("UpdateNativeChargeEffects", BindingFlags.Instance | BindingFlags.NonPublic)!;
        var palettes = new HashSet<string>();
        for (int frame = 250; frame < 298; frame++)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long)frame);
            TickOnlyWeaponInput(player, Keys.NONE);
            updateEffects.Invoke(player, null);
            palettes.Add(player.PaletteName);
        }
        Assert.Equal(new long[] { 256, 272, 288 }, cues.Select(cue => cue.Frame));
        Assert.All(cues, cue =>
        {
            Assert.Equal(game, cue.Game);
            Assert.Equal(7, cue.Command);
            Assert.Equal(2, cue.ChannelIndex);
        });
        Assert.Equal(2, palettes.Count);
        Assert.Contains(engine.NormalPlayerPalette, palettes);
        Assert.Contains(game == OriginalGame.X3 ? "chargeLevel4Palette" : "chargeLevel2Palette", palettes);
        Assert.NotNull(player.ChargingEffect);
        engine.EquipArmor(XSharp.Engine.Games.ArmorParts.Arms, null);
        Assert.Equal(engine.NormalPlayerPalette, player.PaletteName);
        Assert.Null(player.ChargingEffect);
        cues.Clear();
        TickOnlyWeaponInput(player, Keys.NONE);
        Assert.Empty(cues);
    }

    private Probe PrepareNativeChargeHost()
    {
        engine.PlayerBuster = BusterProfile.X3;
        var flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var effects = new Sheet();
        foreach (string name in new[] { "ChargingLevel1", "ChargingLevel2" })
            effects.AddFrameSquence(name).AddFrame(new XSharp.Math.Fixed.Geometry.Box(0, 0, 16, 16),
                XSharp.Math.Fixed.Geometry.Box.EMPTY_BOX, 2, true);
        var sheets = (List<SpriteSheet>)typeof(BaseEngine).GetField("spriteSheets", flags)!.GetValue(engine)!;
        var names = (Dictionary<string, int>)typeof(BaseEngine).GetField("spriteSheetsByName", flags)!.GetValue(engine)!;
        sheets[names["X"]].AddFrameSquence("ShootWallSliding").AddFrame(new XSharp.Math.Fixed.Geometry.Box(0, 0, 32, 40),
            Consts.HITBOX, 1, true);
        names["X Charging Effects"] = sheets.Count; sheets.Add(effects);
        var actions = (Dictionary<string,PrecacheAction>)typeof(BaseEngine).GetField("precacheActions",flags)!.GetValue(engine)!;
        foreach (var type in new[] {typeof(Weapon),typeof(NativeX3Buster),typeof(ChargingEffect),typeof(X3ArmOrbWeapon),typeof(X3CrossShotWeapon),typeof(BusterLemon),typeof(BusterSemiCharged),typeof(BusterCharged),typeof(X2StoredBuster),typeof(X2PurpleBuster)})
            actions[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        var player = CapturePlayer();
        Set("player",engine.Entities.GetReferenceTo<Player>(player));
        return player;
    }
    private static void TickOnlyWeaponInput(Probe player,Keys keys)
    {
        player.PushKeys(keys);
        typeof(Player).GetMethod("UpdateWeaponInput",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(player,null);
    }

    [Theory]
    [InlineData(20,-1)] [InlineData(21,1)] [InlineData(80,1)] [InlineData(81,3)]
    public void ActualX3PlayerInputCreatesOnlyTheSourceSelectedBusterOnRelease(int heldFrames,int id)
    {
        var player = PrepareNativeChargeHost();
        var cues = new List<XSharp.Engine.Sound.NativeSoundRequest>(); engine.NativeSoundRequested += cues.Add;
        for (int frame = 0; frame < heldFrames; frame++)
        {
            TickOnlyWeaponInput(player,Keys.SHOT);
            if (frame == 1) Assert.Equal(1,player.NativeBusterChargeState.Counter);
        }
        TickOnlyWeaponInput(player,Keys.NONE);
        var shots = engine.Entities.OfType<NativeX3Buster>().ToArray();
        Assert.Equal(id < 0 ? new byte[] {0} : new byte[] {0,(byte)id},shots.Select(shot=>shot.WeaponId));
        Assert.Equal(0,player.NativeBusterChargeState.Phase);
        if (heldFrames >= 21)
        {
            var cue = Assert.Single(cues); Assert.Equal(OriginalGame.X3,cue.Game);
            Assert.Equal(2,cue.Command); Assert.Equal(2,cue.ChannelIndex);
        }
        else Assert.Empty(cues);
    }

    [Fact]
    public void NativeChargeSnapshotRestoresScalarStateAndLegacyGenericChargeRemainsUntouched()
    {
        var player = PrepareNativeChargeHost();
        for (int i = 0; i < 45; i++) TickOnlyWeaponInput(player,Keys.SHOT);
        var expected = player.NativeBusterChargeState;
        const BindingFlags flags = BindingFlags.Instance|BindingFlags.NonPublic;
        var capture = typeof(BaseEngine).GetMethod("CapturePlayerBusterRuntime",flags)!;
        var restore = typeof(BaseEngine).GetMethod("RestorePlayerBusterRuntime",flags)!;
        string json = (string)capture.Invoke(engine,null)!;
        using var document = JsonDocument.Parse(json);
        Assert.Equal(expected.Counter,document.RootElement.GetProperty("Counter").GetByte());
        TickOnlyWeaponInput(player,Keys.SHOT); restore.Invoke(engine,[json]);
        Assert.Equal(expected,player.NativeBusterChargeState);
        restore.Invoke(engine,[null]); Assert.Equal(default,player.NativeBusterChargeState);
        engine.PlayerBuster = BusterProfile.Custom;
        typeof(Player).GetField("charging",flags)!.SetValue(player,true);
        typeof(Player).GetField("chargingFrameCounter",flags)!.SetValue(player,37);
        restore.Invoke(engine,[null]);
        Assert.True((bool)typeof(Player).GetField("charging",flags)!.GetValue(player)!);
        Assert.Equal(37,typeof(Player).GetField("chargingFrameCounter",flags)!.GetValue(player));
        Assert.Null(capture.Invoke(engine,null));
    }

    [Fact]
    public void ChargingEffectAcceptsAnInitialFullLevelBeforeResourcesAndRejectsInvalidLevels()
    {
        PrepareNativeChargeHost();
        var effect = engine.Entities.Create<ChargingEffect>().Target;
        effect.Level = 2; Assert.Equal(2,effect.Level);
        effect.Level = 3; Assert.Equal(2,effect.Level);
        effect.Level = 1; Assert.Equal(1,effect.Level);
    }
}
