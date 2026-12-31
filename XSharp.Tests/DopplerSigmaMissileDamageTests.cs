using XSharp.Bosses.X3;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class DopplerSigmaLayerTests
{
    private sealed class Attack(OriginalGame game, byte column, bool native = true) : Sprite, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => game;
        public byte NativeWeaponIndex => column;
        public bool UsesOriginalWeaponDamage => native;
    }

    private static DopplerSigmaShot ReadyMissile(PackagedStage stage, int kind)
    {
        var game = stage.Game;
        CapturedFight(stage, 16, kind == 6 ? 1 : 0);
        game.RNG.UpdateSeed(0);
        var player = game.Player;
        player.Invincible = true;
        if (kind == 8)
        {
            player.AlignX3LogicClock(59);
            player.NoClip = true;
            player.Origin = (1856, 2743);
        }
        for (int n = 1; n <= (kind == 6 ? 108 : 239); n++) stage.Tick();
        var targets = game.Entities.OfType<DopplerSigmaShot>()
            .Where(s => s.Alive && s.Kind == kind).OrderBy(s => s.CameraEventSlotAddress).ToArray();
        Assert.Equal(kind == 6 ? 1 : 4, targets.Length);
        return targets[0];
    }

    [FinalRoom]
    [InlineData(6)]
    [InlineData(8)]
    public void MissileDamageComesFromReceiverTwoForEveryNativeColumn(int kind)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        var target = ReadyMissile(stage, kind);
        var row = X3EnemyDamageData.Receiver02;
        for (byte column = 0; column < row.Length; column++)
        {
            var attack = new Attack(OriginalGame.X3, column);
            Assert.Equal((column, (FixedSingle)row[column]), (column, target.ResolvePersistentWeaponDamage(attack, 99)));
            Assert.Equal((FixedSingle)0, target.ResolvePersistentWeaponDamage(attack, 0));
        }
        foreach (var attack in new[]
        {
            new Attack(OriginalGame.X1, 0), new Attack(OriginalGame.X2, 0),
            new Attack(OriginalGame.X3, 38), new Attack(OriginalGame.X3, 3, false)
        })
            Assert.Equal((FixedSingle)7, target.ResolvePersistentWeaponDamage(attack, 7));
        foreach (byte column in new byte[] { 12, 21 })
        {
            var before = target.Health;
            new Attack(OriginalGame.X3, column) { Alive = true }.Hurt(target, 7);
            Assert.Equal(before, target.Health);
        }
    }

    [FinalRoom]
    [InlineData(6, 1, 0)]
    [InlineData(8, 14, 0)]
    [InlineData(8, 3, 0)]
    [InlineData(8, 3, 1)]
    public void MissileDamageFromALiveBusterRetiresOnlyTheFatalReceiver(int kind, int health, int offset)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        var game = stage.Game;
        var target = ReadyMissile(stage, kind);
        target.Health = health;
        NativeX3Buster bullet = game.Entities.Create<NativeX3Buster>(new
        {
            PlayerOwner = game.Player, WeaponId = (byte)0,
            OverrideProfile = BusterProfile.X3, Origin = target.Origin + (offset, 0)
        });
        bullet.Spawn();
        stage.Tick();
        bool lethal = health <= 3;
        Assert.Equal((FixedSingle)(lethal ? 0 : 11), target.Health);
        Assert.True(target.Alive && target.Visible && !target.MarkedToRemove);
        // Lethal contact leaves +$30 clear. At x=1912 the next slot
        // also touches the pellet. One pixel farther right it misses.
        bool next = kind == 8 && lethal && offset == 0;
        Assert.Equal((FixedSingle)(lethal && !next ? 3 : 0), bullet.Damage);
        if (kind == 8)
        {
            var others = game.Entities.OfType<DopplerSigmaShot>()
                .Where(s => s != target && s.Alive && s.Kind == 8).OrderBy(s => s.CameraEventSlotAddress);
            Assert.Equal(new[] { next ? 11 : 14, 14, 14 }, others.Select(s => s.Health.Floor()));
        }
        var impacts = game.Entities.OfType<X3SmallExplosionEffect>().Where(s => s.Alive).ToArray();
        if (lethal)
        {
            Assert.Equal(target.PixelOrigin, Assert.Single(impacts).Origin);
            Assert.Equal(0, impacts[0].CurrentAnimation.CurrentFrame);
        }
        else Assert.Empty(impacts);
        stage.Tick();
        Assert.Equal(!lethal, target.Alive);
        if (kind == 8 && !lethal)
        {
            Assert.Equal((490235, 670421), Raw(target.Origin));
            Assert.Equal(33, target.CurrentAnimation.CurrentFrame);
        }
    }

    [FinalRoom]
    [InlineData(14, true, 16, 12)]
    [InlineData(14, false, 17, 12)]
    [InlineData(23, true, 16, 8)]
    [InlineData(23, false, 17, 8)]
    public void MissileDamageFromTornadoFangPausesTheSteeringVisit(byte column, bool selected, int ticks, int hp)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        var game = stage.Game;
        var target = ReadyMissile(stage, 8);
        stage.Tick();
        new Attack(OriginalGame.X3, column) { Alive = true }.Hurt(target, column == 14 ? 2 : 6);
        if (selected)
        {
            game.TryUnlockWeapon(BaseEngine.TornadoFangWeaponId);
            Assert.True(game.TrySelectWeapon(BaseEngine.TornadoFangWeaponId));
        }
        for (int i = 0; i <= ticks; i++)
        {
            if (i != 0) stage.Tick();
            Assert.Equal((i, hp), (i, target.Health.Floor()));
            Assert.True(target.Alive && target.Visible);
            Assert.Equal((489928, 670830), Raw(target.Origin));
            Assert.Equal((307, -409), Raw(target.Velocity));
            Assert.Equal(32, target.CurrentAnimation.CurrentFrame);
            if (i == 2) new Attack(OriginalGame.X3, 0) { Alive = true }.Hurt(target, 3);
        }
        stage.Tick();
        Assert.Equal((490235, 670421), Raw(target.Origin));
        Assert.Equal(33, target.CurrentAnimation.CurrentFrame);
        new Attack(OriginalGame.X3, 0) { Alive = true }.Hurt(target, 3);
        Assert.Equal((FixedSingle)(hp - 3), target.Health);
    }
}
