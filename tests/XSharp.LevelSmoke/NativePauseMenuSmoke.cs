using System.Reflection;
using System.Text;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Games;
using XSharp.Engine.Menus;
using XSharp.Engine.Players;
using XSharp.Engine.Content;

internal static class NativePauseMenuSmoke
{
    public static void Configure(BaseEngine engine, OriginalGame game = OriginalGame.X2)
    {
        engine.PauseMenu = PauseMenuProfile.FromName(game.ToString());
        engine.CommonAudio = CommonAudioProfile.FromName(game.ToString());
        engine.RegisterSpecialWeapon(new("native-menu-fixture", "Native menu fixture", 28, 1), _ => false);
        engine.BindNativePauseMenuWeapon(1, "native-menu-fixture");
    }
    public static int Run(BaseEngine engine, Action<XSharp.Engine.Keys> input, string? capture, OriginalGame game = OriginalGame.X2)
    {
        var manager = (CampaignGameManager)engine.GameManager;
        var player = engine.Player;
        player.Invincible = true;
        Require(engine.LevelAssetsPrecached && engine.TryUnlockWeapon("native-menu-fixture"), "Native equipment was not prepared.");
        Require(manager.TryCollect(PersistentItemKind.SubTank, "native-menu-tank"), "Failed to acquire a reserve.");
        manager.Context.SubTankEnergy["native-menu-tank"] = 14;
        manager.Context.Armor = ArmorParts.Helmet | ArmorParts.Legs;
        if (game == OriginalGame.X3) manager.Context.RideArmors = RideArmorModels.Chimera | RideArmorModels.Hawk;
        player.Health = engine.HealthCapacity - 4;
        void Tick(XSharp.Engine.Keys keys) { input(keys); BaseEngine.RunSingleFrame(); }
        void Press(XSharp.Engine.Keys keys) { Tick(keys); Tick(XSharp.Engine.Keys.NONE); }
        var controller = (INativePauseMenuController)typeof(BaseEngine).GetField("nativePauseController", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        Press(XSharp.Engine.Keys.START); Require(engine.Paused && controller.Cursor == 0, "Native menu failed to open.");
        long frame = engine.FrameCounter; var rng = engine.RNG.Value; var position = engine.Player.Origin;
        Press(XSharp.Engine.Keys.DOWN);
        Require(controller.Cursor == 1 && engine.SelectedSpecialWeapon == null, "Cursor preview changed the equipped weapon before closing.");
        using var saved = new MemoryStream();
        using (var writer = new BinaryWriter(saved, Encoding.UTF8, true)) engine.Serialize(writer);
        var enterTank = game == OriginalGame.X1 ? XSharp.Engine.Keys.DOWN : XSharp.Engine.Keys.RIGHT;
        int tankCursor = game == OriginalGame.X1 ? 10 : 11;
        Press(enterTank); Require(controller.Cursor == tankCursor, "Reserve navigation did not enter the native grid.");
        saved.Position = 0;
        using (var reader = new BinaryReader(saved, Encoding.UTF8, true)) engine.Deserialize(reader);
        Require(engine.Paused && controller.Cursor == 1, "Save/load lost the native cursor.");
        typeof(BaseEngine).GetMethod("ResetDevice", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(engine, null);
        Tick(XSharp.Engine.Keys.NONE);
        Require(engine.Paused && controller.Cursor == 1, "Device recreation lost the native menu state.");
        Press(enterTank); Press(XSharp.Engine.Keys.SHOT);
        Require(manager.Context.ActiveSubTank?.Game == game,
            "Menu reserve cadence followed the stage instead of the selected menu profile.");
        if (game == OriginalGame.X1) Require(manager.Context.ActiveSubTank?.NativeHealthPerStep == 1,
            "X1 activation did not preserve the original HP-dependent reserve lookup.");
        using var transferSaved = new MemoryStream();
        using (var writer = new BinaryWriter(transferSaved, Encoding.UTF8, true)) engine.Serialize(writer);
        Tick(XSharp.Engine.Keys.NONE); Tick(XSharp.Engine.Keys.NONE); Tick(XSharp.Engine.Keys.NONE);
        transferSaved.Position = 0;
        using (var reader = new BinaryReader(transferSaved, Encoding.UTF8, true)) engine.Deserialize(reader);
        Require(manager.Context.ActiveSubTank?.Game == game && (game != OriginalGame.X1 || manager.Context.ActiveSubTank.NativeHealthPerStep == 1),
            "Save/load lost native reserve activation state.");
        for (int tick = 0; tick < 64; tick++) Tick(XSharp.Engine.Keys.NONE);
        Require(engine.Player.Health == engine.HealthCapacity && manager.Context.ActiveSubTank == null, "Native reserve transfer did not finish.");
        Require(engine.FrameCounter == frame && engine.RNG.Value == rng && engine.Player.Origin == position,
            "Menu input advanced the stage simulation.");
        if (capture != null)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(capture)!);
            using var surface = ((DX9Engine)engine).Device.GetRenderTarget(0);
            SharpDX.Direct3D9.Surface.ToFile(surface, capture, SharpDX.Direct3D9.ImageFileFormat.Png);
            using var image = new System.Drawing.Bitmap(capture);
            var expected = (uint[])typeof(BaseEngine).GetField("nativePausePixels", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
            Require(image.Width % 256 == 0 && image.Height % 224 == 0, "Expected integer-scale GPU capture.");
            int sx = image.Width / 256, sy = image.Height / 224, matches = 0;
            for (int y = 0; y < 224; y++) for (int x = 0; x < 256; x++)
                if (unchecked((uint)image.GetPixel(x * sx + sx / 2, y * sy + sy / 2).ToArgb()) == expected[y * 256 + x]) matches++;
            Require(matches == expected.Length, $"GPU menu readback differed from CPU pixels: {matches}/{expected.Length}.");
        }
        if (game == OriginalGame.X1)
        {
            Require(controller.Cursor == 0 && controller.PreviewWeapon == 1, "X1 did not restore the equipped cursor while retaining the palette preview.");
            Press(XSharp.Engine.Keys.DOWN);
        }
        else Press(XSharp.Engine.Keys.LEFT);
        Require(controller.Cursor == 1, "Return from reserve lost the weapon cursor.");
        Press(XSharp.Engine.Keys.START);
        Require(!engine.Paused && engine.SelectedSpecialWeapon?.Id == "native-menu-fixture", "Closing did not commit the selected weapon.");
        Console.WriteLine(JsonSerializer.Serialize(new { nativePause = game.ToString(), stage = engine.CurrentGame.ToString(),
            precached = true, saveLoad = true, transferSaveLoad = true, deviceReset = true, reserveUsesMenuProfile = true, simulationFrozen = true, selectionCommittedOnClose = true,
            gpuPixelsCompared = capture == null ? 0 : 256 * 224 }));
        return 0;
    }
    private static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
}
