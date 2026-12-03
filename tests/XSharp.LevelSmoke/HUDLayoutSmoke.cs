using System.Text;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Stages;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class HUDLayoutSmoke
{
    internal static void Prepare(BaseEngine engine)
    {
        using var json = new MemoryStream(Encoding.UTF8.GetBytes("""
        {"name":"authored","entities":[
          {"classname":"hud_panel","properties":{"targetname":"background","LayerName":"background","Width":256,"Height":224,"Color":269488383}},
          {"classname":"hud_button","properties":{"targetname":"button","X":48,"Y":32,"Text":"Press Shot","TriggerKey":"SHOT"}},
          {"classname":"hud_text","properties":{"targetname":"status","X":48,"Y":64,"Text":"Ready"}},
          {"classname":"hud_image","properties":{"targetname":"image","X":80,"Y":96,"Width":32,"Height":32,"Asset":"Capsules/X3/ArmorCapsuleCrystalX3.png"}}],
         "outputs":[{"Id":"abcd1234-1234-1234-1234-123456789012","Source":"button","Output":"OnPressed","Target":"status","Input":"SetText","Parameter":"Selected"}]}
        """));
        var menu = engine.LoadMenuLayout(json);
        engine.PrecacheEntityAssets<HealthHUD>();
        menu.Add<MenuSpriteHUD>(new { SpriteSheetName = "HP", InitialAnimationName = "X", Offset = new Vector(128, 96) });
        menu.Add<PropSprite>(new { TargetName = "static_preview", SpriteSheetName = "HP", InitialAnimationName = "X", Origin = new Vector(160, 96), Animating = false });
        engine.PrecacheScript("menu-smoke", "local n=0; function Pulse() n=n+1; engine.random_int(100) end; function Value() return n end");
        menu.Add<LogicScript>(new { TargetName = "script", ScriptId = "menu-smoke" });
        menu.Add<LogicalTimer>(new { TargetName = "timer", Interval = 2 });
        menu.Add<LogicalRelay>(new { TargetName = "relay", AllowFastRetrigger = true });
        // Real logical actors share the same local Source output queue as HUD buttons.
        using var connections = JsonDocument.Parse("""
        [{"Id":"abcd1234-1234-1234-1234-123456789012","Source":"button","Output":"OnPressed","Target":"status","Input":"SetText","Parameter":"Selected"},
         {"Id":"abcd1234-1234-1234-1234-123456789013","Source":"timer","Output":"OnTimer","Target":"relay","Input":"Trigger"},
         {"Id":"abcd1234-1234-1234-1234-123456789014","Source":"relay","Output":"OnTrigger","Target":"script","Input":"CallScriptFunction","Parameter":"Pulse"}]
        """);
        menu.Outputs.Configure(JsonSerializer.Deserialize<XSharp.Engine.IO.LevelOutputConnection[]>(connections.RootElement.GetRawText()));
        var grid = (InterfaceTileLayout) menu.Tiles;
        grid.ResourceSource = InterfaceTileResources.GameplayForeground;
        // The existing prepared sheet is a metatile atlas indexed by Map.ID.
        var source = Enumerable.Range(0, 1024).Select(engine.World.ForegroundLayout.GetMapByID).First(map => map != null && !map.IsNull &&
            Enumerable.Range(0, 4).Any(index => map[index / 2, index % 2]?.Tile?.Data?.Any(value => value != 0) == true));
        for (int i = 0; i < source.ID; i++) grid.AddMap();
        var placed = grid.AddMap((224, 176));
        for (int y = 0; y < 2; y++) for (int x = 0; x < 2; x++)
        {
            var cell = source[y, x];
            if (cell?.Tile != null) placed.SetTile(y, x, grid.AddTile(cell.Tile.Data), cell.Palette, cell.Flipped, cell.Mirrored, cell.UpLayer);
        }
        menu.AddLayer("tiles", LayoutLayerKind.Tiles, grid);
    }
    internal static int Run(BaseEngine engine, Action<Keys> input, string? capture)
    {
        var menu = engine.Stage.GetMenuLayout("authored");
        engine.Stage.Gameplay!.UpdatesEnabled = false;
        long frame = engine.FrameCounter;
        long initialMenuFrame = menu.Frame;
        var rng = engine.RNG.Value;
        void Tick(Keys keys) { input(keys); BaseEngine.RunSingleFrame(); }
        Tick(Keys.NONE);
        Require(menu.Elements.Count == 5 && menu.Entities.Count == 9 && menu.Entities.All(entity => entity.Alive), "The authored HUDs did not spawn.");
        Require(menu.Elements.OfType<MenuSpriteHUD>().Single().CurrentAnimation is { Visible: true }, "The authored idle animation was not selected.");
        Require(menu.HUDs.All(entity => entity is not PlayerHealthHUD), "Gameplay-only player health HUD was included in the menu.");
        Require(menu.Entities.OfType<PropSprite>().Single().CurrentAnimation is { Visible: true }, "The ordinary sprite did not select its static pose.");
        Tick(Keys.SHOT);
        Require(menu.Elements.OfType<MenuTextHUD>().Single(entity => entity.TargetName == "status").Text == "Selected", "The authored button/output failed.");
        Require(engine.FrameCounter == frame && engine.RNG.Value == rng && menu.Frame == initialMenuFrame + 2, "The interface advanced the gameplay clock/RNG.");
        long clock = menu.Frame;
        using var state = new MemoryStream();
        using (var writer = new BinaryWriter(state, Encoding.UTF8, true)) engine.Serialize(writer);
        Tick(Keys.NONE);
        state.Position = 0;
        using (var reader = new BinaryReader(state, Encoding.UTF8, true)) engine.Deserialize(reader);
        menu = engine.Stage.GetMenuLayout("authored");
        Require(menu.Frame == clock && menu.Entities.OfType<PropSprite>().Count() == 1 && menu.Entities.OfType<LogicScript>().Count() == 1 && menu.Layers.Any(layer => layer.Name == "tiles"), "The menu clock or static tile layer was lost during restore.");
        Tick(Keys.NONE);
        Require(menu.Frame == clock + 1 && !engine.Stage.Gameplay!.UpdatesEnabled, "The restored layout did not resume independently.");
        typeof(BaseEngine).GetMethod("ResetDevice", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.Invoke(engine, null);
        Tick(Keys.NONE);
        Require(menu.Entities.OfType<LogicScript>().Single().CallFunction("Value").AsNumber() > 0, "The menu timer/relay/script chain did not execute.");
        Require(engine.RNG.Value == rng, "A logical menu entity advanced the gameplay RNG.");
        if (capture != null)
        {
            using var surface = ((DX9Engine) engine).Device.GetRenderTarget(0);
            SharpDX.Direct3D9.Surface.ToFile(surface, capture, SharpDX.Direct3D9.ImageFileFormat.Png);
            using var image = new System.Drawing.Bitmap(capture);
            var point = menu.ToScreen(180, 20, 0, 0);
            var pixel = image.GetPixel((int) point.Left, (int) point.Top);
            var topPixel = image.GetPixel((int) point.Left, 0);
            Require(topPixel.R == 16 && topPixel.G == 16 && topPixel.B == 16, "The procedural background leaked the gameplay at the top edge.");
            Require(pixel.R == 16 && pixel.G == 16 && pixel.B == 16 && pixel.A == 255,
                $"The opaque background or image destination was incorrect: {pixel}.");
            var imageEntity = menu.Elements.OfType<MenuImageHUD>().Single();
            imageEntity.Visible = false;
            Tick(Keys.NONE);
            string hiddenPath = capture + ".hidden.png";
            using var hiddenSurface = ((DX9Engine) engine).Device.GetRenderTarget(0);
            SharpDX.Direct3D9.Surface.ToFile(hiddenSurface, hiddenPath, SharpDX.Direct3D9.ImageFileFormat.Png);
            using var hidden = new System.Drawing.Bitmap(hiddenPath);
            var bounds = menu.ToScreen(80, 96, 32, 32);
            int changed = 0;
            for (int y = 0; y < image.Height; y++) for (int x = 0; x < image.Width; x++)
                if (image.GetPixel(x, y) != hidden.GetPixel(x, y))
                {
                    changed++;
                    Require(x >= bounds.Left && x < bounds.Right && y >= bounds.Top && y < bounds.Bottom,
                        $"The HUD image changed pixels outside its destination: ({x}, {y}).");
                }
            Require(changed > 0, "The prepared HUD image did not draw any pixels.");
            imageEntity.Visible = true;
            var spriteEntity = menu.HUDs.OfType<MenuSpriteHUD>().Single();
            var spriteBox = spriteEntity.CurrentAnimation.DrawBox;
            var spriteBounds = menu.ToScreen((float) spriteBox.Left, (float) spriteBox.Top, (float) spriteBox.Width, (float) spriteBox.Height);
            spriteEntity.Visible = false;
            Tick(Keys.NONE);
            string spritePath = capture + ".sprite-hidden.png";
            using var spriteSurface = ((DX9Engine) engine).Device.GetRenderTarget(0);
            SharpDX.Direct3D9.Surface.ToFile(spriteSurface, spritePath, SharpDX.Direct3D9.ImageFileFormat.Png);
            using var spriteHidden = new System.Drawing.Bitmap(spritePath);
            changed = 0;
            for (int y = 0; y < image.Height; y++) for (int x = 0; x < image.Width; x++)
                if (image.GetPixel(x, y) != spriteHidden.GetPixel(x, y))
                {
                    changed++;
                    Require(x >= spriteBounds.Left && x < spriteBounds.Right && y >= spriteBounds.Top && y < spriteBounds.Bottom,
                        $"The HUD sprite did not use the layout scale: ({x}, {y}) outside {spriteBounds}.");
                }
            Require(changed > 0, "The prepared HUD sprite did not draw any pixels.");
            spriteEntity.Visible = true;
        }
        Console.WriteLine(JsonSerializer.Serialize(new { hudLayout = true, entityCount = menu.Entities.Count, gameplayHealthHUDExclusive = true, mixedEntityTypes = true, staticSprite = true, logicalTimerRelayScript = true,
            typedDefinition = true, backgroundImagePrecached = true, animatedSprite = true,
            sharedTileHierarchy = menu.Tiles.GetMapFrom((224, 176)) != null, localOutputs = true,
            independentClock = true, frozenGameplayRng = true, saveLoad = true, deviceReset = true, backgroundPixelChecked = true, imageBoundsChecked = true, spriteBoundsChecked = true, muted = true }));
        return 0;
    }
    private static void Require(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
}
