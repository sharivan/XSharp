using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2WallBusterDoorTakeoverDoesNotResumeAnInterruptedShot(bool second)
    {
        var player = PrepareEquippedX3Arms("x2");
        player.ApplyConsolePhysics(PlayerPhysicsProfile.MegaManX2);
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X2));
        player.ClearFloorContact();
        player.EnableVehicleCollisions();
        player.Fall();
        player.Origin = (212, 300);
        player.RestoreNativeBusterCharge(second ? new(0, 0, 0, 0, 0, 0, 2) : new(200, 10, 1, 1, 4, 2, 2));
        player.PushKeys(second ? Keys.NONE : Keys.SHOT);
        player.Tick(second ? Keys.SHOT : Keys.NONE, true);
        Assert.True(player.NativeArmFiringState.Active);
        Assert.Equal(second, player.NativeArmFiringState.Second);
        var entry = player.Origin;
        player.StartBossDoorCrossing();
        player.InputLocked = true;
        player.Animating = false;
        for (int i = 0; i < 4; i++) player.Tick(Keys.JUMP | Keys.SHOT, true);
        Assert.Equal(entry, player.Origin);
        player.Animating = true;
        player.DoorMotion = (1, 0);
        for (int i = 0; i < 26; i++) player.Tick(Keys.NONE, true);
        Assert.Equal(entry + new Vector(26, 0), player.Origin);
        for (int x = 192; x < 288; x += 16)
            engine.World.ForegroundLayout.AddMap((x, 320), CollisionData.SOLID);
        player.BeginDoorLanding();
        for (int i = 0; i < 20 && !player.Standing; i++) player.Tick(Keys.NONE, true);
        Assert.True(player.Standing);
        player.StopBossDoorCrossing();
        player.InputLocked = false;
        for (int i = 0; i < 10; i++) player.Tick(Keys.LEFT, true);
        Assert.True(player.Origin.X < entry.X + 26);
        Assert.False(player.NativeArmFiringState.Active);
        Assert.False(player.WallJumping);
        Assert.Empty(engine.Entities.OfType<X2StoredBuster>());
        Assert.Empty(engine.Entities.OfType<X2PurpleBuster>());
    }

    private sealed class BusterWallSegment : Sprite
    {
        protected override Box GetHitbox() => new(0, 0, 16, 32);
        protected override void OnCreateResources() { }
        protected override void OnSpawn()
        {
            base.OnSpawn();
            Static = true;
            CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
            CollisionData = CollisionData.SOLID;
        }
    }

    private void PlaceBusterWall(string surface, bool left)
    {
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        foreach (var type in new[] { typeof(BusterWallSegment), typeof(WallSlideEffect) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var sheets = (List<SpriteSheet>)typeof(BaseEngine)
            .GetField("spriteSheets", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        sheets[1].AddFrameSquence("WallSlideEffect").AddFrame(new Box(0, 0, 16, 16), Consts.HITBOX, 4, true);
        var layout = engine.World.ForegroundLayout;
        int edge = left ? 96 : 224;
        if (surface == "passage")
        {
            // X2/06 at both closed doors, translated from the map. A 48px
            // shaft with a solid ceiling projecting one cell past the panel.
            for (int x = 64; x < 288; x += 16) layout.AddMap((x, 320), CollisionData.SOLID);
            for (int x = 208; x < 288; x += 16) layout.AddMap((x, 256), CollisionData.SOLID);
            for (int x = 224; x < 256; x += 16)
                for (int y = 272; y < 320; y += 16) layout.AddMap((x, y), CollisionData.DOOR);
            return;
        }
        // Four stationary ice receivers in the Snail shaft expose eight
        // foreground rows of 3B. The moving-solid controls use the same face.
        for (int x = 96; x < 256; x += 16) layout.AddMap((x, 352), CollisionData.SOLID);
        for (int y = 224; y < 352; y += 32)
        {
            if (surface == "sprite" || surface == "seam" && y >= 288)
            {
                var wall = engine.Entities.Create<BusterWallSegment>(new { Origin = new Vector(edge, y) }).Target;
                wall.Spawn();
                wall.NotifySpawn();
                wall.PostSpawn();
                continue;
            }
            var material = surface == "door" ? CollisionData.DOOR : CollisionData.SOLID;
            layout.AddMap((edge, y), material);
            layout.AddMap((edge, y + 16), material);
        }
    }

    [Theory]
    [InlineData("ice", false, 2, 2, 6, 54)]
    [InlineData("ice", true, 2, 2, 6, 54)]
    [InlineData("ice", false, 6, 4, 8, 54)]
    [InlineData("ice", true, 6, 4, 11, 56)]
    [InlineData("door", false, 2, 2, 6, 54)]
    [InlineData("passage", false, 2, 2, 6, 54)]
    [InlineData("sprite", false, 2, 2, 6, 54)]
    [InlineData("seam", false, 2, 2, 6, 54)]
    [InlineData("seam", true, 2, 2, 9, 56)]
    public void X2WallBusterKeepsTheKickThroughBothStocksAndReleasesTheWall(
        string surface, bool left, int release, int jump, int second, int pose)
    {
        var player = PrepareEquippedX3Arms("x2");
        player.ApplyConsolePhysics(PlayerPhysicsProfile.MegaManX2);
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X2));
        PlaceBusterWall(surface, left);
        player.ClearFloorContact();
        player.EnableVehicleCollisions();
        player.Fall();
        player.Origin = (left ? 119 : 217, surface == "passage" ? 294 : 300);
        player.Direction = left ? Direction.LEFT : Direction.RIGHT;
        var toward = left ? Keys.LEFT : Keys.RIGHT;
        var away = left ? Keys.RIGHT : Keys.LEFT;
        player.RestoreNativeBusterCharge(new(200, 10, 1, 1, 4, 2, 2));
        player.PushKeys(toward | Keys.SHOT);
        player.PushKeys(toward | Keys.SHOT);
        player.Velocity = (left ? -player.Physics.WalkingSpeed : player.Physics.WalkingSpeed, 1);
        int initial = player.PixelOrigin.X.Floor();
        bool anotherKick = false;
        for (int age = 0; age < 65; age++)
        {
            var input = age < 29 ? toward : away;
            if (age < release || age == second) input |= Keys.SHOT;
            // The foreground probe reaches eight pixels. A sprite needs
            // actual contact, so press again after the return to the face.
            if (age - jump is >= 0 and < 9 or >= 15 and < 21 or >= 23 and < 31)
                input |= Keys.JUMP;
            player.Tick(input, true);
            if (age == jump) Assert.Equal(1, player.WallJumpAge);
            if (age == second)
            {
                Assert.Equal(jump < release ? 54 : 48, Assert.Single(engine.Entities.OfType<X2StoredBuster>()).PoseIndex);
                Assert.False(player.NativeArmFiringState.Active);
                Assert.Equal(age - jump + 1, player.WallJumpAge);
                Assert.Equal(0, player.NativeBusterChargeState.SecondStored);
                Assert.Equal(pose, Assert.Single(engine.Entities.OfType<X2PurpleBuster>(), shot => shot.Variant == 0).PoseIndex);
            }
            if (age > second && player.WallJumpAge == 1) anotherKick = true;
        }
        Assert.False(player.WallJumping);
        Assert.False(player.WallSliding);
        Assert.False(player.Dying);
        Assert.True(left ? player.Origin.X > initial + 16 : player.Origin.X < initial - 16);
        if (surface != "passage") Assert.True(anotherKick);
    }

    [Theory]
    [InlineData(false, 0)]
    [InlineData(true, 0)]
    [InlineData(false, 1)]
    [InlineData(true, 1)]
    [InlineData(false, 2)]
    [InlineData(true, 2)]
    [InlineData(false, 3)]
    [InlineData(true, 3)]
    [InlineData(false, 10)]
    [InlineData(true, 10)]
    public void X2FullBusterOnWallAllowsAnotherKick(bool left, int release)
    {
        var player = PrepareEquippedX3Arms("x2");
        player.ApplyConsolePhysics(PlayerPhysicsProfile.MegaManX2);
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X2));
        for (int y = 128; y < 448; y += 16)
            engine.World.ForegroundLayout.AddMap((left ? 96 : 224, y), CollisionData.SOLID);
        player.ClearFloorContact();
        player.EnableVehicleCollisions();
        player.Fall();
        player.Origin = (left ? 119 : 217, 300);
        player.Direction = left ? Direction.LEFT : Direction.RIGHT;
        var toward = left ? Keys.LEFT : Keys.RIGHT;
        player.RestoreNativeBusterCharge(new(200, 10, 1, 1, 4, 2, 2));
        player.PushKeys(toward | Keys.SHOT);
        player.PushKeys(toward | Keys.SHOT);
        player.Velocity = (left ? -player.Physics.WalkingSpeed : player.Physics.WalkingSpeed, 1);
        bool kicked = false;
        for (int age = 0; age < release + 24; age++)
        {
            var input = toward | (age < release ? Keys.SHOT : Keys.NONE);
            if (age >= release + 2) input |= Keys.JUMP;
            player.Tick(input);
            kicked |= player.WallJumping;
            Assert.True(left ? player.Origin.X >= 118 : player.Origin.X <= 218,
                $"Wall penetration at {age}, {player.State}, {player.Origin}, {player.CollisionBox}");
        }
        Assert.True(kicked && player.Origin.Y < 280,
            $"kick={kicked} state={player.State} origin={player.Origin} velocity={player.Velocity} side={player.GetWallJumpDir()} arm={player.NativeArmFiringState}");
    }
}
