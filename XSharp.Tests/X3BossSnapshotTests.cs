using XSharp.Bosses.X3;
using Xunit;
using Vector = XSharp.Math.Fixed.Geometry.Vector;

namespace XSharp.Tests;

public sealed class X3BossSnapshotTests
{
    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_ROM_X3 to the supplied X3 image.";
        }
    }

    [Fact]
    public void EmbeddedBossFramesOnlyFlashBodyAndWingColors()
    {
        Check("BlastHornet", 538, 308, BlastHornetAtlas.SheetRgb, BlastHornetAtlas.FlashIndices,
            Enumerable.Range(4, 24).Select(BlastHornetAtlas.Body).Concat(Enumerable.Range(0, 3).Select(BlastHornetAtlas.Wings))
                .Select(c => (c.X, c.Y, c.Width, c.Height)));
        Check("BlizzardBuffalo", 662, 287, BlizzardBuffaloAtlas.SheetRgb, BlizzardBuffaloAtlas.FlashIndices,
            Enumerable.Range(0, 19).Select(BlizzardBuffaloAtlas.Body).Select(c => (c.X, c.Y, c.Width, c.Height)));

        static void Check(string name, int width, int height, ReadOnlySpan<int> rgb, ReadOnlySpan<byte> indices,
            IEnumerable<(int X, int Y, int Width, int Height)> cuts)
        {
            using var stream = typeof(BlastHornetAtlas).Assembly.GetManifestResourceStream($"XSharp.Bosses.X3.Assets.{name}.png");
            Assert.NotNull(stream);
            var pixels = RgbSheetReader.Read(stream, width, height);
            var body = new HashSet<int>();
            foreach (var cut in cuts)
                for (int y = cut.Y; y < cut.Y + cut.Height; y++)
                    for (int x = cut.X; x < cut.X + cut.Width; x++)
                        body.Add(pixels[y * width + x]);
            body.Remove(0x008080);
            Assert.Equal(24, body.Count);
            Assert.Equal(rgb.Length, indices.Length);
            for (int i = 0; i < rgb.Length; i++)
                Assert.Equal(body.Remove(rgb[i]), indices[i] != 0);
            Assert.Empty(body);
        }
    }

    [SourceFact]
    public void X3BossFlashUsesIndicesFromTheStagePaletteDescriptors()
    {
        var rom = XSharp.Tools.Enemies.RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        var resources = XSharp.Tools.Enemies.SpriteExtractor.ResourceContexts(rom).Values.SelectMany(r => r).ToArray();
        Check(1, 0xEC, BlastHornetAtlas.SheetRgb, BlastHornetAtlas.FlashIndices);
        Check(2, 0xFC, BlizzardBuffaloAtlas.SheetRgb, BlizzardBuffaloAtlas.FlashIndices);
        CheckIndexed(3, "GravityBeetle", 0x59, 0xFA);
        CheckIndexed(4, "ToxicSeahorse", 0x99, 0x182);
        CheckIndexed(5, "VoltCatfish", 0xCD, 0x1FE);
        CheckIndexed(6, "CrushCrawfish", 0x5F, 0xFE);
        CheckIndexed(7, "TunnelRhino", 0x1D, 0x3E);
        CheckIndexed(8, "NeonTiger", 0x26, 0x122);

        void CheckIndexed(int stage, string name, int graphics, int palette)
        {
            Assert.Contains(resources, r => r.Level == stage && r.GraphicsId == graphics &&
                r.PaletteBindingValid && r.PaletteIndex == palette);
            var assembly = typeof(BlastHornet).Assembly;
            using var stream = assembly.GetManifestResourceStream($"{assembly.GetName().Name}.Assets.Enemies.{name}.json");
            Assert.NotNull(stream);
            using var manifest = System.Text.Json.JsonDocument.Parse(stream);
            var root = manifest.RootElement;
            Assert.Equal(graphics, root.GetProperty("GraphicsId").GetInt32());
            Assert.Equal(palette, root.GetProperty("PaletteIndex").GetInt32());
            var colors = root.GetProperty("Palette");
            Assert.Equal(16, colors.GetArrayLength());
            var (address, _) = XSharp.Tools.Enemies.SpriteExtractor.ReadPalette(rom, palette);
            for (int slot = 1; slot < 16; slot++)
            {
                int word = rom.Number(address + 2 * slot, 2);
                for (int channel = 0; channel < 3; channel++)
                    Assert.Equal(((word >> (channel * 5)) & 31) * 8, colors[slot][channel].GetInt32());
            }
        }

        void Check(int stage, int palette, ReadOnlySpan<int> rgb, ReadOnlySpan<byte> indices)
        {
            Assert.Contains(resources, r => r.Level == stage && r.PaletteBindingValid && r.PaletteIndex == palette);
            var (address, _) = XSharp.Tools.Enemies.SpriteExtractor.ReadPalette(rom, palette);
            var lookup = new Dictionary<int, int>();
            for (int slot = 1; slot < 16; slot++)
            {
                int word = rom.Number(address + 2 * slot, 2);
                int color = ((word & 31) << 19) | (((word >> 5) & 31) << 11) | (((word >> 10) & 31) << 3);
                // The sheets also contain variants with four red and blue bits.
                foreach (int key in new[] { color, color & 0xF0F8F0 })
                {
                    if (lookup.TryGetValue(key, out int other)) Assert.Equal(slot, other);
                    lookup[key] = slot;
                }
            }
            for (int i = 0; i < rgb.Length; i++)
                Assert.Equal(lookup.GetValueOrDefault(rgb[i]), (int)indices[i]);
        }
    }

    [SourceFact]
    public void DamagePaletteAndGlobalClockBranchMatchX3()
    {
        var rom = XSharp.Tools.Enemies.RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        // Read $09CC, shift twice, skip restoring $38 if carry is clear.
        byte[] branch = [0xAD, 0xCC, 0x09, 0x4A, 0x4A, 0x90, 0x04, 0xA5, 0x38, 0x04, 0x11, 0xC6, 0x37];
        for (int i = 0; i < branch.Length; i++)
            Assert.Equal((int)branch[i], rom.Number(0x02DF71 + i, 1));

        var palette = XSharp.Engine.Entities.Enemies.Enemy.FLASHING_PALETTE;
        Assert.Equal(16, palette.Length);
        for (int i = 1; i < palette.Length; i++)
        {
            var color = palette[i];
            int rgb555 = (color.R >> 3) | ((color.G >> 3) << 5) | ((color.B >> 3) << 10);
            Assert.Equal(rom.Number(0x0CB100 + 2 * i, 2), rgb555);
        }
    }

    [Fact]
    public void X3BossFlashFollowsTheGlobalClockAndKeepsEveryOpaqueIndexVisible()
    {
        var boss = typeof(XSharp.Engine.Entities.Enemies.Bosses.Boss);
        var actors = typeof(BlastHornet).Assembly.GetTypes().Where(type => !type.IsAbstract && boss.IsAssignableFrom(type)).ToArray();
        Type[] expected =
        [
            typeof(Maoh), typeof(BlastHornet), typeof(BlizzardBuffalo), typeof(GravityBeetle),
            typeof(ToxicSeahorse), typeof(VoltCatfish), typeof(CrushCrawfish), typeof(TunnelRhino),
            typeof(NeonTiger), typeof(PressDisposer), typeof(Godkarmachine), typeof(VileMkII),
            typeof(VoltKurageil), typeof(BitOfficer), typeof(ByteOfficer), typeof(DoctorDoppler),
            typeof(DopplerSigma)
        ];
        Assert.Equal(expected.OrderBy(t => t.Name), actors.OrderBy(t => t.Name));
        foreach (var type in actors)
            Assert.Equal(XSharp.Engine.Content.OriginalGame.X3, XSharp.Engine.Entities.Enemies.Enemy.GetDefaultSoundGame(type));

        for (int first = 0; first < 256; first++)
        for (int tick = 0; tick <= 60; tick++)
        {
            var clock = unchecked((byte)(first + tick));
            bool white = tick == 0 || tick < 60 && clock % 4 < 2;
            Assert.Equal(white, XSharp.Engine.Entities.Enemies.Bosses.Boss.X3FlashVisible(60 - tick, tick == 0, clock));
        }
        foreach (var indices in new[] { BlastHornetAtlas.FlashIndices.ToArray(), BlizzardBuffaloAtlas.FlashIndices.ToArray() })
        {
            Assert.Equal(39, indices.Length);
            Assert.All(indices, index => Assert.InRange((int)index, 0, 15));
        }
    }

    private static void Repeat(int ticks, Action update)
    {
        for (int i = 0; i < ticks; i++)
            update();
    }

    private static void AdvanceUntil(Func<bool> reached, Action update)
    {
        for (int tick = 0; tick < 512 && !reached(); tick++)
            update();
        Assert.True(reached());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void BlastHornetResumesTheReturnFlightAndReleasesOnePartialVolley(bool named)
    {
        static object State(BlastHornetControl b) => new
        {
            b.State, b.Origin, b.Velocity, b.ReturnTarget, b.FacingRight, b.Health, b.ContactDamage,
            b.Timer, b.OrbitIndex, b.BeesRemaining, b.Animation, b.AnimationAge, b.ReleaseMarker, b.EndMarker
        };

        var body = new BlastHornetControl((210, 320));
        var input = new BlastHornetControl.Input((0, 256), (197, 425), RandomByte: 1);
        AdvanceUntil(() => body.State == BlastHornetControl.Phase.Orbit, () => body.Advance(input));
        body.Advance(input with { Damage = 12 });
        AdvanceUntil(() => body.State == BlastHornetControl.Phase.Dive, () => body.Advance(input));
        body.Advance(input with { Contact = true });
        AdvanceUntil(() => body.State == BlastHornetControl.Phase.Return, () => body.Advance(input));
        Repeat(2, () => body.Advance(input));
        Assert.Equal(BlastHornetControl.Phase.Return, body.State);
        Assert.Equal(new Vector(197, 305), body.ReturnTarget);

        var copy = BossSnapshot.Restore(body, named);
        Assert.Equal(State(body), State(copy));
        var volleys = new List<BlastHornetControl.ShotBatch>();
        var limited = input with { FreeShots = 3 };
        AdvanceUntil(() => body.State == BlastHornetControl.Phase.Orbit, () =>
        {
            var result = body.Advance(limited);
            Assert.Equal(result, copy.Advance(limited));
            Assert.Equal(State(body), State(copy));
            if (result.Shots.Attempts != 0)
                volleys.Add(result.Shots);
        });
        Assert.Equal(new BlastHornetControl.ShotBatch(BlastHornetControl.ShotKind.Volley,
            new Vector(229, 292), 5, 3, 14), Assert.Single(volleys));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CrushCrawfishResumesDashThenAlternatesClawAndTwoVolleys(bool named)
    {
        static object State(CrushCrawfishControl b) => new
        {
            b.Origin, b.Velocity, b.FacingRight, b.Mode, b.State, b.Step, b.Timer, b.Health,
            b.ContactDamage, b.Receiver, b.HitCooldown, b.Selector, b.AnimationTicks, b.Marker, b.Pose,
            b.ClawAttached, b.PlayerAboveMidpointAtWindup, b.Removed, b.EntryCommand, b.MusicCommand,
            b.SoundCommand, b.GrabStarted, b.ReleasePlayer, b.HurtHeldPlayer, b.HoldPlayer, b.HeldPlayerOrigin,
            b.RandomUsed, b.ProjectileRequest, b.ProjectileCreated, b.ProjectileOrigin, b.RequestDefeatEffect
        };

        var room = new CrushCrawfishInput((512, 256), (600, 400)) { PlayerGrounded = true, FloorY = 409 };
        var body = new CrushCrawfishControl((540, 250));
        AdvanceUntil(() => body.Mode == 2, () => body.Advance(room));
        Repeat(10 + 4, () => body.Advance(room));
        Assert.Equal(new Vector(692, 409), body.Origin);
        Assert.Equal(26, body.Timer);

        var copy = BossSnapshot.Restore(body, named);
        Assert.Equal(State(body), State(copy));
        void Step(CrushCrawfishInput input, int count = 1) => Repeat(count, () =>
        {
            body.Advance(input);
            copy.Advance(input);
            Assert.Equal(State(body), State(copy));
        });

        Step(room, 3);
        Step(room with { WallX = 681 });
        var high = room with { Player = (600, 399) };
        Step(high, 40 + 1 + 15 + 1);
        Assert.Equal(CrushCrawfishProjectile.Claw, body.ProjectileRequest);
        Assert.True(body.ProjectileCreated);
        Step(high);
        Step(high with { ClawReturned = true });
        Step(high, 31);
        for (int i = 0; i < 2; i++)
        {
            Step(high, i == 0 ? 15 : 14);
            Step(high with { ProjectileSlotFree = i == 1 });
            Assert.Equal(CrushCrawfishProjectile.Volley, body.ProjectileRequest);
            Assert.Equal(i == 1, body.ProjectileCreated);
            Assert.Equal(0x72, body.SoundCommand);
            Step(high, 4 + 1 + 30);
        }
        Assert.Equal(8, body.State);
        Assert.Equal(0, body.Timer);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void GravityBeetleResumesJumpAndConsumesBothThrowMarkersAfterLanding(bool named)
    {
        static object State(GravityBeetleControl b) => new
        {
            b.State, b.Origin, b.Velocity, b.FacingRight, b.FieldActive, b.Health, b.Receiver, b.ContactDamage,
            b.RecoveryTicks, b.LandingChecks, b.RandomSeed, b.Script, b.FrameTicks, b.Pose, b.EndMarker, b.ReleaseMarker
        };

        var body = new GravityBeetleControl((192, 152)) { RandomSeed = 1 };
        var left = new GravityBeetleControl.Input((16, 152));
        body.Tick(left with { PlayerGrounded = true });
        Repeat(8 + 61, () => body.Tick(left));
        body.Tick(left with { Grounded = true, ResolvedOrigin = new Vector(208, 152) });
        AdvanceUntil(() => body.State == GravityBeetleControl.Phase.Ready, () => body.Tick(left));
        Repeat(41, () => body.Tick(left));
        Assert.Equal(GravityBeetleControl.Phase.Jumping, body.State);

        var copy = BossSnapshot.Restore(body, named);
        Assert.Equal(State(body), State(copy));
        GravityBeetleControl.Output Step(GravityBeetleControl.Input input)
        {
            var result = body.Tick(input);
            Assert.Equal(result, copy.Tick(input));
            Assert.Equal(State(body), State(copy));
            return result;
        }

        Repeat(8, () => Step(left));
        Step(left with { Grounded = true, ResolvedOrigin = new Vector(128, 152) });
        Repeat(17 + 1, () => Step(left));
        Assert.Equal(GravityBeetleControl.Phase.DoubleThrow, body.State);
        for (int tick = 1; tick <= 206; tick++)
        {
            var shot = Step(left with { ProjectilePoolFull = tick == 73 }).Shot;
            GravityBeetleControl.Projectile? expected = tick switch
            {
                73 => new GravityBeetleControl.Projectile(GravityBeetleControl.ShotKind.Horizontal, (110, 141), (-3, 0), false),
                152 => new GravityBeetleControl.Projectile(GravityBeetleControl.ShotKind.Vertical, (142, 133), (0, -3), true),
                _ => null
            };
            Assert.Equal(expected, shot);
        }
        Assert.Equal(GravityBeetleControl.Phase.Ready, body.State);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TunnelRhinoResumesFractionalBrakingAndSpawnsOnlyTheAvailableDrills(bool named)
    {
        static object State(TunnelRhinoControl b) => new
        {
            b.State, b.Origin, b.StoredVelocity, b.FacingRight, b.Health, b.Receiver, b.ContactDamage,
            b.TicksLeft, b.FlashTicks, b.OutstandingDrills, b.Selector, b.SelectorAge, b.FireMarker, b.EndMarker
        };
        static object Requests(TunnelRhinoControl.Output result) => new
        {
            result.LockPlayer, result.ReleasePlayer, result.HealthPulse, result.ProbeTerrain, result.BeginDefeat,
            result.RotatePalette, result.RestorePalette, result.ShakeTicks, result.RandomReads
        };
        static object Drill(TunnelRhinoControl.Drill d) =>
            (d.Kind, d.Number, d.Origin, d.Velocity, d.Selector, d.Health, d.Removed);

        var body = new TunnelRhinoControl((180, 150));
        body.Tick();
        body.Tick(new TunnelRhinoControl.Input { PlayerGrounded = true });
        Repeat(61, () => body.Tick());
        body.Tick(new TunnelRhinoControl.Input { Ground = true, Correction = (0, -1) });
        AdvanceUntil(() => body.State == TunnelRhinoControl.Phase.ChargeStart, () => body.Tick());
        body.Tick(new TunnelRhinoControl.Input { Roll = 1 });
        Repeat(13 + 1 + 20, () => body.Tick());
        body.Tick(new TunnelRhinoControl.Input { Wall = true });
        body.Tick();
        Assert.Equal(TunnelRhinoControl.Phase.Brake, body.State);
        Assert.Equal(new Vector(120, 153), body.Origin);

        var copy = BossSnapshot.Restore(body, named);
        Assert.Equal(State(body), State(copy));
        TunnelRhinoControl.Output Step(TunnelRhinoControl.Input input = default)
        {
            var expected = body.Tick(input);
            var actual = copy.Tick(input);
            Assert.Equal(Requests(expected), Requests(actual));
            Assert.Equal(expected.Drills.Select(Drill), actual.Drills.Select(Drill));
            Assert.Equal(State(body), State(copy));
            return actual;
        }

        Repeat(15 + 1, () => Step());
        Assert.Equal(TunnelRhinoControl.Phase.SpreadStart, body.State);
        Step(new TunnelRhinoControl.Input { Player = (200, 0) });
        Repeat(12 + 1, () => Step());
        Assert.True(body.FireMarker);
        var spread = Step(new TunnelRhinoControl.Input { FreeSlots = 2 });
        Assert.Equal(2, spread.Drills.Count);
        Assert.Equal(3, copy.OutstandingDrills);
        Assert.Equal(new Vector(94, 153), spread.Drills[0].Origin);
        Assert.Empty(Step(new TunnelRhinoControl.Input { FreeSlots = 3 }).Drills);
    }
}
