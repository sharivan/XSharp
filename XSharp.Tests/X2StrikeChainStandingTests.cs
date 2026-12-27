using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe PrepareX2StandingChain(bool arms, Keys held)
    {
        engine.PlayerProfile = PlayerProfile.X2;
        engine.PlayerBuster = BusterProfile.X2;
        const string id = BaseEngine.StrikeChainWeaponId;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine,
            new DemoGameManager(id, new LevelDefinition("test", () => new MemoryStream())));
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2, held);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        engine.RegisterSpecialWeapon(new(id, id, 7168, 256)
            { SourceGame = OriginalGame.X2, ChargeGame = OriginalGame.X2, ChargedShotCost = 768 },
            new SpecialWeaponController(_ => false) { ChargedFire = _ => false });
        Assert.True(engine.TryUnlockWeapon(id));
        Assert.True(engine.TrySelectWeapon(id));
        if (arms)
            engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X2));

        player.Walk(Direction.RIGHT);
        player.ConfirmFloorContact();
        return player;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2StrikeChainStandingShotKeepsItsFirstCellThroughFastResume(bool arms)
    {
        // Moth (slope jumps) 65..69. The chain has already retracted.
        // $2F:A540 is selected on idle entry even with X2 arms equipped.
        using var sheet = X2LadderSheet();
        var player = PrepareX2StandingChain(arms, Keys.RIGHT);
        int energy = engine.GetWeaponEnergy(BaseEngine.StrikeChainWeaponId);
        byte[] slot = new byte[0x80];
        slot[3] = 2;
        slot[0x0F] = 2;
        slot[0x13] = 1;
        slot[0x50] = 6;
        player.RestoreWalkingPresentation(slot);

        player.Tick(Keys.NONE, animate: true);
        Assert.True(player.X2GroundRequestPresentation is { Image: 15, Ticks: 1 });
        player.Tick(Keys.NONE, animate: true);
        Assert.True(player.X2StandingBusterPresentation is { Image: 49, Ticks: 4 });
        Assert.Equal(0, player.CurrentAnimation.CurrentFrame);
        if (!arms)
            CheckX2StandingCell(player, sheet, "Shooting", 0);

        player.Tick(Keys.LEFT, animate: true);
        Assert.True(player.WalkingOnly);
        Assert.True(player.X2GroundRequestPresentation is { Image: 49, Ticks: 4 });
        Assert.Equal((byte)4, player.X2MovementRequestTicks);
        if (!arms)
            CheckX2StandingCell(player, sheet, "Shooting", 0);

        player.Tick(Keys.LEFT, animate: true);
        Assert.Null(player.X2GroundRequestPresentation);
        Assert.Equal(0, player.WalkingPresentationIndex);
        Assert.Equal((byte)2, player.WalkingPresentationTicks);
        Assert.Equal(energy, engine.GetWeaponEnergy(BaseEngine.StrikeChainWeaponId));
    }

    [Theory]
    [InlineData(false, 79, 71)]
    [InlineData(true, 80, 170)]
    public void X2StrikeChainHeldChargePreservesTheIdleCountdownOnFastResume(
        bool immediate, byte ticks, byte charge)
    {
        // Moth (slope jumps) 108..110 and 208..209. The idle row gets
        // one active visit in the first case and none in the second.
        using var sheet = X2LadderSheet();
        ObserveWeaponRequestsWithoutAllocatingEntities();
        engine.UseOriginalObjectSlots = true;
        var player = PrepareX2StandingChain(true, Keys.RIGHT | Keys.SHOT);
        byte[] slot = new byte[0x80];
        slot[3] = 2;
        slot[0x0F] = immediate ? (byte)4 : (byte)3;
        slot[0x13] = 2;
        slot[0x50] = 0xFF;
        slot[0x6F] = 0x49;
        player.RestoreWalkingPresentation(slot);
        if (immediate)
            player.RestoreNativeBusterCharge(new(168, 8, 1, 1, 4, 1, 1));
        else
            player.RestoreNativeBusterCharge(new(68, 4, 4, 2, 2));

        player.Tick(Keys.SHOT, animate: true);
        Assert.True(player.Standing);
        if (!immediate)
            player.Tick(Keys.SHOT, animate: true);
        player.Tick(Keys.LEFT | Keys.SHOT, animate: true);

        Assert.True(player.WalkingOnly);
        Assert.False(player.Shooting);
        Assert.Equal(charge, player.NativeBusterChargeState.Counter);
        Assert.Equal(new Player.X1AirPose(0, ticks, "Stand", immediate ? 0 : 1),
            player.X2GroundRequestPresentation);
        Assert.Equal(ticks, player.X2MovementRequestTicks);
        player.Tick(Keys.LEFT | Keys.SHOT, animate: true);
        Assert.Null(player.X2GroundRequestPresentation);
    }
}
