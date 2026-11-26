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
        if (game == OriginalGame.X3)
        {
            engine.PauseMenu = engine.PauseMenu with { ExtensionPages = [new("fixture", "Host page fixture")] };
            engine.RegisterPauseMenuExtension("fixture", new FixturePausePage());
        }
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
        long beforePauseFrame = engine.FrameCounter; var beforePauseRng = engine.RNG.Value; var beforePausePosition = player.Origin;
        Press(XSharp.Engine.Keys.START); Require(engine.Paused && controller.Cursor == 0, "Native menu failed to open.");
        // A Start edge during opening is consumed rather than closing the menu or leaking into gameplay.
        Press(XSharp.Engine.Keys.START);
        for (int tick = 0; engine.NativePausePhase != NativePauseMenuPhase.Active && tick < 96; tick++) Tick(XSharp.Engine.Keys.NONE);
        Require(engine.NativePausePhase == NativePauseMenuPhase.Active, "Native opening clock did not finish.");
        Require(engine.FrameCounter == beforePauseFrame && engine.RNG.Value == beforePauseRng && player.Origin == beforePausePosition,
            "Native pause entry advanced the stage simulation.");
        long frame = engine.FrameCounter; var rng = engine.RNG.Value; var position = engine.Player.Origin;
        if (game == OriginalGame.X3)
        {
            Press(XSharp.Engine.Keys.RWS);
            Require(engine.PauseMenuPageTransitioning && engine.PauseMenuPageId == "equipment", "Extension page did not start its native slide.");
            using var slide = new MemoryStream();
            using (var writer = new BinaryWriter(slide, Encoding.UTF8, true)) engine.Serialize(writer);
            for (int i = 0; i < 5; i++) Tick(XSharp.Engine.Keys.NONE);
            slide.Position = 0;
            using (var reader = new BinaryReader(slide, Encoding.UTF8, true)) engine.Deserialize(reader);
            Require(engine.PauseMenuPageTransitioning, "Save/load lost the extension slide.");
            typeof(BaseEngine).GetMethod("ResetDevice", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(engine, null);
            for (int i = 0; engine.PauseMenuPageTransitioning && i < 40; i++) Tick(XSharp.Engine.Keys.NONE);
            Require(engine.PauseMenuPageId == "fixture", "Extension slide did not reach its host page.");
            Press(XSharp.Engine.Keys.SHOT);
            using var page = new MemoryStream();
            using (var writer = new BinaryWriter(page, Encoding.UTF8, true)) engine.Serialize(writer);
            Press(XSharp.Engine.Keys.SHOT);
            page.Position = 0;
            using (var reader = new BinaryReader(page, Encoding.UTF8, true)) engine.Deserialize(reader);
            Tick(XSharp.Engine.Keys.NONE);
            var panePixels = (uint[])typeof(BaseEngine).GetField("nativePausePixels", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
            Require(panePixels[16 * 256 + 9] == 0xFF113356u, "Host page state or raster was not restored.");
            Require(engine.FrameCounter == frame && engine.RNG.Value == rng && engine.Player.Origin == position, "Host page advanced gameplay.");
            Press(XSharp.Engine.Keys.LWS);
            for (int i = 0; engine.PauseMenuPageTransitioning && i < 40; i++) Tick(XSharp.Engine.Keys.NONE);
            Require(engine.PauseMenuPageId == "equipment" && !engine.PauseMenu.ZeroSelectionEnabled, "Host page return enabled character selection.");
        }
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
        Require(game == OriginalGame.X1 ? manager.Context.NativeX1Reserves?.Bank.Selected >= 0 : manager.Context.ActiveSubTank?.Game == game,
            "Menu reserve cadence followed the stage instead of the selected menu profile.");
        if (game == OriginalGame.X1) Require(manager.Context.NativeX1Reserves?.Bank.Gain == 1,
            "X1 activation did not preserve the original HP-dependent reserve lookup.");
        using var transferSaved = new MemoryStream();
        using (var writer = new BinaryWriter(transferSaved, Encoding.UTF8, true)) engine.Serialize(writer);
        Tick(XSharp.Engine.Keys.NONE); Tick(XSharp.Engine.Keys.NONE); Tick(XSharp.Engine.Keys.NONE);
        transferSaved.Position = 0;
        using (var reader = new BinaryReader(transferSaved, Encoding.UTF8, true)) engine.Deserialize(reader);
        Require(game == OriginalGame.X1 ? manager.Context.NativeX1Reserves?.Bank.Selected >= 0 && manager.Context.NativeX1Reserves.Bank.Gain == 1 : manager.Context.ActiveSubTank?.Game == game,
            "Save/load lost native reserve activation state.");
        for (int tick = 0; tick < 64; tick++) Tick(XSharp.Engine.Keys.NONE);
        Require(engine.Player.Health == engine.HealthCapacity && manager.Context.ActiveSubTank == null && (game != OriginalGame.X1 || manager.Context.NativeX1Reserves.Bank.Selected == -1), "Native reserve transfer did not finish.");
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
        Require(engine.Paused && engine.NativePausePhase == NativePauseMenuPhase.Closing, "Native close bypassed its transition clock.");
        using var closingSaved = new MemoryStream();
        using (var writer = new BinaryWriter(closingSaved, Encoding.UTF8, true)) engine.Serialize(writer);
        for (int tick = 0; tick < 8; tick++) Tick(XSharp.Engine.Keys.NONE);
        closingSaved.Position = 0;
        using (var reader = new BinaryReader(closingSaved, Encoding.UTF8, true)) engine.Deserialize(reader);
        Require(engine.NativePausePhase == NativePauseMenuPhase.Closing, "Save/load lost the closing clock.");
        for (int tick = 0; engine.Paused && tick < 96; tick++) Tick(XSharp.Engine.Keys.NONE);
        Require(!engine.Paused && engine.SelectedSpecialWeapon?.Id == "native-menu-fixture", "Closing did not commit the selected weapon.");
        int gate = game switch { OriginalGame.X1 => 41, OriginalGame.X2 => 42, _ => 57 };
        foreach (bool late in new[] { false, true })
        {
            closingSaved.Position = 0;
            using (var reader = new BinaryReader(closingSaved, Encoding.UTF8, true)) engine.Deserialize(reader);
            int firstHeld = gate + (late ? 1 : 0);
            // The saved clock is closing frame one; run the same physical input boundary as BizHawk.
            for (int relative = 2; engine.Paused && relative < 96; relative++)
                Tick(relative >= firstHeld ? XSharp.Engine.Keys.JUMP : XSharp.Engine.Keys.NONE);
            Require(!engine.Paused && engine.Player.PressedJump == late,
                "Unpause input history disagreed with the native sampling boundary.");
            Require(engine.FrameCounter == frame + 1, "Closing advanced more than one stage frame at resume.");
        }

        Console.WriteLine(JsonSerializer.Serialize(new { nativePause = game.ToString(), stage = engine.CurrentGame.ToString(),
            precached = true, openingClock = true, closingClock = true, transitionSaveLoad = true, unpauseHistory = true, extensionPages = game == OriginalGame.X3, saveLoad = true, transferSaveLoad = true, deviceReset = true, reserveUsesMenuProfile = true, simulationFrozen = true, selectionCommittedOnClose = true,
            gpuPixelsCompared = capture == null ? 0 : 256 * 224 }));
        return 0;
    }
    public static int RunEmptyReserve(BaseEngine engine,Action<XSharp.Engine.Keys> input)
    {
        var manager=(CampaignGameManager)engine.GameManager;
        engine.Player.Invincible=true;
        Require(engine.TryUnlockWeapon("native-menu-fixture"),"Missing fixture weapon.");
        for(int slot=0;slot<3;slot++)
        {
            Require(manager.TryCollect(PersistentItemKind.SubTank,"empty-fixture-"+slot),"Could not acquire reserve.");
            manager.Context.SubTankEnergy["empty-fixture-"+slot]=slot==2?7:0;
        }
        engine.Player.Health=10;
        void Tick(XSharp.Engine.Keys keys) { input(keys); BaseEngine.RunSingleFrame(); }
        void Press(XSharp.Engine.Keys keys) { Tick(keys); Tick(XSharp.Engine.Keys.NONE); }
        Press(XSharp.Engine.Keys.START);
        for(int i=0;engine.NativePausePhase!=NativePauseMenuPhase.Active && i<96;i++) Tick(XSharp.Engine.Keys.NONE);
        long frame=engine.FrameCounter; var rng=engine.RNG.Value; var position=engine.Player.Origin;
        Press(XSharp.Engine.Keys.DOWN); Press(XSharp.Engine.Keys.DOWN); // Weapon one, then nonempty lower-left reserve.
        Press(XSharp.Engine.Keys.RIGHT); Press(XSharp.Engine.Keys.RIGHT); // Native asymmetric branches reach empty slot zero.
        var cursor=(INativePauseMenuController)typeof(BaseEngine).GetField("nativePauseController",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(engine)!;
        Require(cursor.Cursor==10,"Controller-only navigation did not reach the empty reserve.");
        Press(XSharp.Engine.Keys.SHOT);
        for(int i=0;i<3;i++) Tick(XSharp.Engine.Keys.NONE);
        Require(manager.Context.NativeX1Reserves.Bank.Selected==0 && (manager.Context.NativeX1Reserves.Bank.Packed&255)==127 &&
            !manager.Context.SubTanks.Contains("empty-fixture-0") && engine.Player.Health==11,"Empty reserve did not borrow through its ownership bit.");
        using var saved=new MemoryStream();
        using(var writer=new BinaryWriter(saved,Encoding.UTF8,true)) engine.Serialize(writer);
        for(int i=0;i<9;i++) Tick(XSharp.Engine.Keys.NONE);
        typeof(BaseEngine).GetMethod("ResetNativePauseTransition",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(engine,null);
        Require(manager.Context.NativeX1Reserves.Bank.Selected==-1,"Level transition did not cancel the native transfer.");
        saved.Position=0; using(var reader=new BinaryReader(saved,Encoding.UTF8,true)) engine.Deserialize(reader);
        Require((manager.Context.NativeX1Reserves.Bank.Packed&255)==127,"Save/load lost underflow bytes.");
        for(int i=0;manager.Context.NativeX1Reserves.Bank.Selected>=0 && i<80;i++) Tick(XSharp.Engine.Keys.NONE);
        for(int i=0;i<4;i++) Tick(XSharp.Engine.Keys.NONE);
        Require((manager.Context.NativeX1Reserves.Bank.Packed&255)==112 && engine.Player.Health==engine.HealthCapacity &&
            cursor.Cursor==0 && engine.FrameCounter==frame && engine.RNG.Value==rng && engine.Player.Origin==position,"Underflow transfer or stage freeze diverged.");
        Press(XSharp.Engine.Keys.START); for(int i=0;engine.Paused && i<96;i++) Tick(XSharp.Engine.Keys.NONE);
        Press(XSharp.Engine.Keys.START); for(int i=0;engine.NativePausePhase!=NativePauseMenuPhase.Active && i<96;i++) Tick(XSharp.Engine.Keys.NONE);
        var view=(X1PauseMenuView)typeof(BaseEngine).GetMethod("GetNativePauseView",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(engine,null)!;
        Require(view.DisplayedTankEnergy.All(value=>value==-1) && view.TankEnergy[2]==7,"Menu reopening did not respect the first ownership gap.");
        Console.WriteLine("Native X1 empty reserve: controller route, ownership underflow, transfer save/load, 16 decrements, retained tail, reopening and frozen stage passed (muted).");
        return 0;
    }
    private sealed class FixturePausePage : IPauseMenuExtension
    {
        private int value;
        public void Update(BaseEngine engine, XSharp.Engine.Keys held, XSharp.Engine.Keys pressed)
        { if (pressed.HasFlag(XSharp.Engine.Keys.SHOT)) value++; }
        public void Render(Span<uint> pixels, int width, int height) => pixels.Fill(0xFF113355u + (uint)value);
        public string CaptureState() => value.ToString(System.Globalization.CultureInfo.InvariantCulture);
        public void RestoreState(string state) => value = int.Parse(state, System.Globalization.CultureInfo.InvariantCulture);
    }
    private static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
}
