using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using XSharp.Engine;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class ChameleonStingSmoke
{
    private const string Sheet = "X1 Chameleon Sting";

    // SHA-256 of one local palette index per pixel, row-major before OBJ flips.
    // X1 USA $86:99E1 / $86:99E8 load $AE:D220 and $AE:D3A0 into two OBJ rows.
    private static readonly (int Tile, int Size, string Hash)[] Crops =
    [
        (0x22, 16, "D1605CCF9161B0204630D10F637AE5AE7F8F3C9C367B2D1BCE1FA6ACABB9223E"),
        (0x24, 16, "376E5F6FAFE4E6140DED0B1DAD5E572834DC3F5304F21E38B6D32AE4A8F17E11"),
        (0x25, 8, "4A0B2C63E33444C23DC31B07B78D253FE321250752EEE2A5BADFA14F5F597839"),
        (0x26, 16, "70B440D195DD4C2D74F94705C17B5C843F2D4A0EB5729C72F9C191A4D8539298"),
        (0x28, 16, "ECE7718A8A7188B526DBD43FDA4A3C891EAD71B066C1D9F01BC5DD84476676AD"),
        (0x2A, 8, "F6E2672185EC39F4103F7ABF1533D0FED7A6DE8DAF15529C5A43275F55A0354A"),
        (0x2B, 8, "ADFF32D13E58194AF3F3C8E7FC94A37CC96EC26E83B12255D84FF20C19D122C8"),
        (0x35, 8, "8476133DEF2D7C605AE5EEE824FB80083DB22F160F24E18D2911051DE578B1A3"),
        (0x3A, 8, "295F9082063B796C28664AD8B162CAB0E795B42479DCE173E93C772179225E7D")
    ];

    private static void Require(bool ok, string message)
    {
        if (!ok) throw new InvalidOperationException(message);
    }

    private static void CheckCrops(BaseEngine engine)
    {
        var resources = Assembly.Load("XSharp.Assets.X1").GetManifestResourceNames();
        Require(resources.Contains("Weapons/X1/ChameleonStingX1.json") &&
            !resources.Contains("Weapons/X1/ChameleonStingX1.png"), "Unexpected Sting asset package.");
        var sheet = engine.GetSpriteSheetByName(Sheet) ?? throw new InvalidOperationException("Missing Sting sheet.");
        Require(sheet.FrameCount == Crops.Length && sheet.GetFrameSequence("Original").Count == 13,
            $"Expected nine Chameleon Sting OBJ crops for thirteen images, found {sheet.FrameCount} crops.");
        // Compare the prepared palette colors too. $85:B900, $85:CC60 and
        // the eight $85:CD40 rows, RGBA for the 15 opaque entries of each.
        var rgba = new List<byte>();
        foreach (var name in new[] { Sheet, Sheet + " Player" }.Concat(Enumerable.Range(0, 8).Select(i => Sheet + i)))
        {
            var palette = engine.GetPaletteByName(name) ?? throw new InvalidOperationException($"Missing palette {name}.");
            for (int index = 1; index < 16; index++)
            {
                var c = palette.GetColor(index);
                rgba.AddRange([c.R, c.G, c.B, c.A]);
            }
        }
        Require(Convert.ToHexString(SHA256.HashData(rgba.ToArray())) ==
            "8E7857CE67BD5725C762A84FED1E108E90B47EB184440C581DAFFDA35D3E5212", "Sting palette colors.");
        for (int i = 0; i < Crops.Length; i++)
        {
            var (tile, size, hash) = Crops[i];
            var frame = sheet.GetFrame(i);
            Require(frame.BoundingBox.Width == size && frame.BoundingBox.Height == size &&
                frame.BoundingBox.Left == -size / 2 && frame.BoundingBox.Top == -size / 2, $"Sting OBJ ${tile:X2} pivot.");
            var indices = new byte[size * size];
            var texture = frame.Texture;
            var locked = texture.LockRectangle();
            try
            {
                for (int y = 0; y < size; y++)
                    Marshal.Copy(IntPtr.Add(locked.DataPointer, y * locked.Pitch), indices, y * size, size);
            }
            finally { texture.UnlockRectangle(); }
            Require(Convert.ToHexString(SHA256.HashData(indices)) == hash, $"Sting OBJ ${tile:X2} indices.");
        }
    }

    // $8D:8645 groups 0..12, right-facing. The first OBJ wins at each overlap.
    private static readonly string[] VisibleFrames =
    [
        "FE071815319343E1BBC31F9871A47B6829A2F1C0319B25C90E1A788ABDD0E0F1",
        "27CB1E08FDDAB53D3F476A83DD5574CDCFC77B9274582C8167E2B2BA8CABEFD7",
        "51398F0D11FDE9AEEC8F9926F5D7F4DFCD3CBB4D8AD836D91BADB2A7E3F3E2FE",
        "A4E869A281F26836DCF4649564F6A8DC97CEC81659E6B6AC50914C60129AE0E0",
        "ACAA0D61FE381788D62474147AA5EE66578EA8FCC2D2D6B6DD1BDC5673CD9F4C",
        "91C4E93F1566E59756AB93D917DC665F8D2931823047172482EA2369426164E3",
        "25DDFC65D6611F645F18CF2A61E0C02C0A5A41E3D2CFB37E8A13D231EC38CE83",
        "29BB679C51C9911CF105706B32DFCCB1BFDA09EC15CAC74B62DF542AA6CA3990",
        "5728C043ADDE806E80AD91BF70FC14AC38CD2107F04CAB7995587B0FB4951D47",
        "8E5E4049601BED055AB38D81866665661D7808C5EAAA29A60559BC4DBDD897F8",
        "16A053F885E6B4D1DC1AD1342FCE1C489CC41B995CE3BC0D88AA28C1CAA02D91",
        "82841DB612A5296AD320E438EC53E27D59F952470D3DF030D4FD7C9AA3B73E11",
        "DAE2E522B917EA2A5F6CC06801750B45D5B953D9F031D7F100D1ACB94D888073",
    ];

    internal static int Run(BaseEngine engine, Action<Keys> input, Action<XSharp.Engine.Entities.Sprite, string, bool> checkProjectile)
    {
        const string id = BaseEngine.ChameleonStingWeaponId;
        void Tick(Keys keys = Keys.NONE)
        {
            input(keys);
            BaseEngine.RunSingleFrame();
        }
        X1ChameleonStingWeapon[] Shots() => engine.Entities.OfType<X1ChameleonStingWeapon>()
            .Where(w => !w.MarkedToRemove && (w.Alive || w.Spawning)).OrderBy(w => w.FragmentNumber).ToArray();

        CheckCrops(engine);
        engine.PlayerGodMode = true;
        Require(engine.LevelAssetsPrecached && engine.Player.Landed, "Expected grounded startup.");
        if (!engine.UnlockedSpecialWeapons.Any(w => w.Id == id))
            Require(engine.TryUnlockWeapon(id), "Cannot unlock Sting.");
        Require(engine.TrySelectWeapon(id), "Cannot select Sting.");
        foreach (var enemy in engine.Entities.OfType<Enemy>().Where(e => e.Alive).ToArray()) enemy.Kill();
        void CheckVolley(Direction facing)
        {
            bool left = facing == Direction.LEFT;
            int sign = left ? -1 : 1;
            var verified = new HashSet<int>();
            void CheckImage(X1ChameleonStingWeapon actor, int image)
            {
                Require(actor.Visible && actor.Direction == facing && actor.CurrentAnimation.CurrentFrame == image &&
                    actor.PaletteName == Sheet, $"Sting image {image} facing {facing}.");
                if (verified.Add(image))
                    checkProjectile(actor, VisibleFrames[image], left);
            }

            Tick(left ? Keys.LEFT : Keys.RIGHT);
            Tick();
            Tick(Keys.SHOT);
            var emitter = Shots().Single();
            var start = emitter.Origin;
            Require(!emitter.Charged && !emitter.Visible, "Sting init must wait for the first camera request.");
            int[] images = [0, 1, 1, 2, 2, 3, 3, 4, 4, 5, 5, 6, 6, 5, 5, 7, 7, 8, 8, 9, 9];
            for (int i = 0; i < images.Length; i++)
            {
                Tick();
                Require(emitter.Origin == start, $"Sting emitter moved on tick {i + 1}.");
                CheckImage(emitter, images[i]);
                if (i == 19)
                    Require(Shots().Skip(1).All(w => !w.Visible), "Rays became visible during setup.");
            }
            var rays = Shots().Where(w => w.FragmentNumber > 0).ToArray();
            Require(rays.Length == 3, $"Expected three rays, got {rays.Length}.");
            Vector[] offsets = [(40 * sign, -1), (34 * sign, -15), (34 * sign, 12)];
            Vector[] velocities = [(6 * sign, 0), (6 * sign, -3), (6 * sign, 3)];
            for (int tick = 0; tick <= 1; tick++)
            {
                if (tick != 0) Tick();
                Require(emitter.Alive && !emitter.MarkedToRemove, "The terminal burst should still be queued.");
                CheckImage(emitter, 9);
                for (int i = 0; i < rays.Length; i++)
                {
                    var ray = rays[i];
                    CheckImage(ray, 10 + i);
                    var expected = start.RoundToFloor() + offsets[i] + (tick == 0 ? Vector.NULL_VECTOR : velocities[i]);
                    Require(ray.Origin.RoundToFloor() == expected && ray.Velocity == velocities[i],
                        $"Sting ray {i + 1} tick {tick}, got {ray.Origin}, {ray.Velocity}, expected {expected}.");
                }
            }
            Require(verified.Count == 13, $"Checked {verified.Count} Sting images facing {facing}.");
            Tick();
            Require(!Shots().Contains(emitter), "Sting emitter survived the release visit.");
            for (int i = 0; i < 60; i++) Tick();
            Require(Shots().Length == 0, "Sting rays leaked.");
        }

        CheckVolley(Direction.RIGHT);
        for (int i = 0; i < 190; i++) Tick(Keys.SHOT);
        Tick();
        var cloak = Shots().Single(w => w.Charged);
        for (int i = 0; i <= 480; i++)
        {
            string expected = i < 6 ? Sheet + " Player" : Sheet + (i / 6 % 8);
            Require(engine.Player.Camouflaged == (i < 480) && !cloak.Visible && cloak.ProtectionRemaining == 480 - i &&
                engine.Player.Palette == engine.GetPaletteByName(expected), $"Sting cloak palette at tick {i}.");
            Tick();
        }
        Require(Shots().Length == 0 && engine.Player.Palette == engine.GetPaletteByName(Sheet + " Player"),
            "Sting retirement must restore the ordinary palette.");

        // Image 8 reaches 56 px left of the muzzle. Move clear of the left
        // viewport edge before firing so the isolated draw includes every OBJ.
        for (int i = 0; i < 90 && engine.WorldVectorToScreen(engine.Player.PixelOrigin, false).X < 100; i++)
            Tick(Keys.RIGHT);
        CheckVolley(Direction.LEFT);
        Console.WriteLine("PASS Chameleon Sting OBJ crops, 13 DX9 images per facing, three rays and cloak palette cycle.");
        return 0;
    }
}
