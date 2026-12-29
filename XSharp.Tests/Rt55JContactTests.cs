using XSharp.Bosses.X1;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    // Match $86:C0BC in test_x1_rt55j.py, including the two outer edges.
    private sealed class Rt55JProbe : Weapon, INativeWeaponAttack
    {
        public byte NativeWeaponIndex { get; set; }
        public OriginalGame WeaponGame => OriginalGame.X1;
        internal int Reaction { get; private set; }
        internal void Arm(Player player, Vector center)
        {
            Shooter = player;
            Origin = center;
            Damage = 1;
            Alive = true;
        }
        protected override Box GetHitbox() => new(-8, -12, 16, 24);
        public override void Reflect() { Reaction = 4; Damage = 0; }
        protected override void OnHit(Enemy enemy, FixedSingle damage) { Reaction = 8; Damage = 0; }
    }

    [Theory]
    [InlineData(-40, 0)]
    [InlineData(-39, 8)]
    [InlineData(-17, 8)]
    [InlineData(-16, 4)]
    [InlineData(0, 4)]
    [InlineData(34, 4)]
    [InlineData(35, 8)]
    [InlineData(39, 8)]
    [InlineData(40, 0)]
    public void Rt55JBothContactSweepsUseInclusiveDescriptorEdges(int dy, int response)
    {
        var (room, _) = EnterRt55JRoom(true, false);
        for (int i = 2; i <= 408; i++) AdvanceCave(i, room);
        var body = Assert.Single(engine.Entities.OfType<Rt55J>());
        var probe = typeof(Rt55JProbe);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[probe.AssemblyQualifiedName!] =
            new PrecacheAction(probe) { Called = true };
        var shot = engine.Entities.Create<Rt55JProbe>().Target;
        shot.Arm(engine.Player, body.PixelOrigin + (0, dy));
        AdvanceCave(409, room);
        Assert.Equal(response, shot.Reaction);
        Assert.Equal(response == 8 ? 63 : 64, body.Health.Floor());
        Assert.Equal(response == 8 ? 30 : 0, body.Recovery);
        shot.Origin = (0, 0);
        if (response != 8) return;
        for (int i = 0; i < 30; i++)
        {
            AdvanceCave(410 + i, room);
            Assert.Equal((5, 29 - i), (body.DamageRow, body.Recovery));
        }
        AdvanceCave(440, room);
        Assert.Equal(6, body.DamageRow);
    }
}
