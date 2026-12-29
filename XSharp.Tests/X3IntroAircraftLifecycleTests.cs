using System.Reflection;
using XSharp.Enemies.X3;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RetiredAircraftReturnOwnershipBeforeTheirIndexIsReused(bool native)
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = native;
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (Type type in new[] { typeof(X3IntroScene), typeof(X3IntroActor) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var sheets = Get<List<SpriteSheet>>("spriteSheets");
        foreach (string name in new[] { X3IntroActor.PlaneSheet, X3IntroActor.CarrierSheet, X3IntroActor.PartnerSheet })
        {
            Get<Dictionary<string, int>>("spriteSheetsByName")[name] = sheets.Count;
            Get<Dictionary<string, int>>("precachedPalettesByName")[name] = 0;
            var sheet = new MemorySheet();
            var sequence = sheet.AddFrameSquence("Original");
            for (int i = 0; i < 24; i++) sequence.AddFrame(new Box(0, 0, 8, 8), Box.EMPTY_BOX);
            sheets.Add(sheet);
        }
        var scene = engine.Entities.Create<X3IntroScene>().Target;
        var flight = new X3IntroControl((0, 0), (2560, 1024), 0);
        typeof(X3IntroScene).GetField("flight", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(scene, flight);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0xD18, 64, 15).Pool;
        var plane = flight.Planes[0];
        plane.Advance(true, 0, 0);
        X3IntroActor.TrySpawn(scene, X3IntroActor.Role.Plane);
        engine.CompleteGameplaySpawns();
        var actor = Assert.Single(engine.Entities.OfType<X3IntroActor>());
        int index = actor.Index;
        Assert.Equal(native ? 0xD18 : 0, actor.Address);
        Assert.Throws<InvalidOperationException>(() => pool.TryAllocate(index, out _));

        void Visit()
        {
            plane.Advance(false, 0, 0);
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
        for (int i = 0; i < 300 && plane.Active; i++) Visit();
        Assert.False(plane.Active);
        Assert.False(actor.Visible);
        Visit();
        Assert.False(actor.MarkedToRemove);
        Assert.Throws<InvalidOperationException>(() => pool.TryAllocate(index, out _));
        Visit();
        Assert.True(actor.MarkedToRemove);
        Assert.True(pool.TryAllocate(index, out var vacancy));
        Assert.Equal(native ? 0xD18 : 0, vacancy.Address);

        // Removal may run after the index was given back to the pool.
        // Neither a second Kill nor deferred cleanup owns the new reservation.
        actor.Kill();
        DrainCancelledSpawns();
        Assert.Equal(-1, actor.Index);
        Assert.Throws<InvalidOperationException>(() => pool.TryAllocate(index, out _));
        pool.Release(index, default);
        X3IntroActor.TrySpawn(scene, X3IntroActor.Role.Carrier);
        var carrier = Assert.Single(engine.Entities.OfType<X3IntroActor>());
        Assert.Equal(index, carrier.Index);
        Assert.Equal(native ? 0xD18 : 0, carrier.Address);
        actor.Kill();
        Assert.Throws<InvalidOperationException>(() => pool.TryAllocate(index, out _));
        carrier.Kill();
        DrainCancelledSpawns();
        Assert.True(pool.TryAllocate(index, out _));

        // The fixed partner at $0CC8 never claims the ordinary pool.
        X3IntroActor.TrySpawn(scene, X3IntroActor.Role.Partner);
        var partner = Assert.Single(engine.Entities.OfType<X3IntroActor>());
        Assert.Equal(index, partner.Index);
        Assert.Equal(0xCC8, partner.Address);
        partner.Kill();
        DrainCancelledSpawns();
        Assert.Throws<InvalidOperationException>(() => pool.TryAllocate(index, out _));
        pool.Release(index, default);
    }
}
