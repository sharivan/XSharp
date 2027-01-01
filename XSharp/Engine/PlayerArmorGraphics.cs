using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    internal readonly record struct ArmorRenderLayers(SpriteSheet.Frame Base, SpriteSheet.Frame Arms, SpriteSheet.Frame Legs, SpriteSheet.Frame Body);
    private static readonly ArmorParts[] PlayerArmorSlots = [ArmorParts.Helmet, ArmorParts.Arms, ArmorParts.Legs, ArmorParts.Body];
    private readonly Dictionary<SpriteSheet.Frame, Dictionary<(ArmorParts, OriginalGame), SpriteSheet.Frame>> playerArmorFrames = new();
    private readonly Dictionary<NativeArmorPose, SpriteSheet.Frame> nativePlayerBlueFrames = new();
    private SpriteSheet.Frame x2RaisedHelmet;
    private readonly Dictionary<NativeArmorPose, Dictionary<(ArmorParts, OriginalGame), SpriteSheet.Frame>> nativePlayerArmorFrames = new();
    private readonly Dictionary<(byte Image, ArmorParts Part), SpriteSheet.Frame> gigaPlayerFrames = new();

    internal void PrecachePlayerArmorGraphics(SpriteSheet source, Palette palette)
    {
        RequireAssetPrecache("player armor graphics");
        var armor = CreateSpriteSheet("X Armor", true, true);
        armor.CurrentPalette = palette;
        armor.CurrentTexture = CreateImageTextureFromAsset("Sprites.X.ArmorAtlas.png");
        BuildPlayerArmorGraphics(source, armor);
        BuildNativePlayerArmorGraphics(armor);
        armor.ReleaseCurrentTexture();
        foreach (var game in new[] { OriginalGame.X2, OriginalGame.X3 })
        {
            armor.CurrentTexture = CreateImageTextureFromAsset($"Sprites.X.{game}NativeArmorPoses.png");
            BuildExtractedPlayerArmorGraphics(armor, game);
            armor.ReleaseCurrentTexture();
        }
        armor.CurrentTexture = CreateImageTextureFromAsset("Sprites.X.X2GigaCrush.png");
        BuildGigaCrushPlayerGraphics(armor);
        armor.ReleaseCurrentTexture();
        const string airShot = "Players/X2/AirShot.bin";
        if (AssetExistsForPrecache(airShot))
        {
            using var stream = OpenAssetForPrecache(airShot);
            BuildX2AirShotGraphics(armor, stream);
        }
        PrecacheHorizontalDashGraphics(armor);
        PrecacheX3ContactGraphics(armor);
        triadCastFrames.Clear();
        if (AssetExistsForPrecache(TriadCastResource))
        {
            using var stream = OpenAssetForPrecache(TriadCastResource);
            BuildTriadCastGraphics(armor, stream);
        }
    }

    private void BuildX2AirShotGraphics(SpriteSheet armor, Stream stream)
    {
        Span<byte> tiles = stackalloc byte[2 * 512];
        Span<byte> entries = stackalloc byte[32 * 4];
        for (byte image = 95; image <= 98; image++)
        {
            stream.ReadExactly(tiles);
            var helmet = AddIndexedPlayerFrame(armor, ReadPlayerLayer(stream, tiles, entries, false, 32, 32), 32, 32);
            var body = AddIndexedPlayerFrame(armor, ReadPlayerLayer(stream, tiles, entries, false, 32, 32), 32, 32);
            // A mixed set can reach the same X2 pieces through an X3 pose.
            foreach (var (pose, layers) in nativePlayerArmorFrames)
            {
                if (pose.Upward || pose.Image != image) continue;
                layers[(ArmorParts.Helmet, OriginalGame.X2)] = helmet;
                layers[(ArmorParts.Body, OriginalGame.X2)] = body;
            }
        }
    }

    internal void BuildGigaCrushPlayerGraphics(SpriteSheet armor)
    {
        for (byte image = 99; image <= 103; image++)
            for (int row = 0; row < 5; row++)
            {
                var box = new XSharp.Math.Fixed.Geometry.Box((image - 99) * 64 + 32, row * 64 + 32,
                    (image - 99) * 64, row * 64, 64, 64);
                var frame = armor.AddFrame(box, Consts.HITBOX);
                frame.SourceBox = box;
                ArmorParts part = row == 0 ? ArmorParts.None : PlayerArmorSlots[row - 1];
                gigaPlayerFrames[(image, part)] = frame;
            }
    }

    internal bool TryGetGigaCrushPlayerLayers(byte image, ArmorLoadout equipment, out ArmorRenderLayers layers)
    {
        layers = default;
        if (!gigaPlayerFrames.TryGetValue((image, ArmorParts.None), out var blue))
            return false;
        // These are native X2-only actions. Other games have no Giga assemblies;
        // do not splice unrelated ordinary/double-shot atlas cells into the pose.
        var helmet = equipment.Helmet?.Game == OriginalGame.X2 ? gigaPlayerFrames[(image, ArmorParts.Helmet)] : blue;
        SpriteSheet.Frame Layer(ArmorParts part) => equipment.Get(part)?.Game == OriginalGame.X2 ? gigaPlayerFrames[(image, part)] : null;
        layers = new(helmet, Layer(ArmorParts.Arms), Layer(ArmorParts.Legs), Layer(ArmorParts.Body));
        return true;
    }

    internal bool RenderGigaCrushPlayer(Animation animation, IRenderTarget target, byte image)
    {
        if (!TryGetGigaCrushPlayerLayers(image, PlayerArmorEquipment, out var layers))
            return false;
        animation.Render(target, layers.Base);
        if (layers.Arms != null)
            animation.Render(target, layers.Arms);
        if (layers.Legs != null)
            animation.Render(target, layers.Legs);
        if (layers.Body != null)
            animation.Render(target, layers.Body);
        return true;
    }

    // Shared RGB layers also fill gaps in the native firing sheets. Index each
    // layer by its equipment family, including when the player uses a mixed set.
    private SpriteSheet.Frame AddArmorAtlasLayer(SpriteSheet armor, OriginalGame game, Box crop,
        Box hitbox, Dictionary<int, byte> x2Colors, int? shiftLeftFromY = null)
    {
        var frame = game == OriginalGame.X2 && x2Colors != null
            ? AddX2AtlasFrame(armor, armor.CurrentTexture, crop, hitbox, x2Colors, shiftLeftFromY)
            : armor.AddFrame(crop, hitbox);
        frame.SourceBox = crop;
        return frame;
    }

    internal void BuildNativePlayerArmorGraphics(SpriteSheet armor)
    {
        var x2Colors = armor.CurrentTexture?.Format == XSharp.Graphics.Format.A8R8G8B8 ? PrepareX2AtlasColors() : null;
        foreach (var (pose, box) in NativeArmorPoseAtlas.Poses)
        {
            var blue = armor.AddFrame(box, Consts.HITBOX);
            blue.SourceBox = box;
            nativePlayerBlueFrames[pose] = blue;
            var layers = new Dictionary<(ArmorParts, OriginalGame), SpriteSheet.Frame>();
            foreach (var game in new[] { OriginalGame.X2, OriginalGame.X3 })
            {
                // Each family's same semantic image has its own packing and
                // pivot. A coordinate translation between panels is insufficient.
                if (!NativeArmorPoseAtlas.Poses.TryGetValue(pose with
                {
                    Game = game
                }, out var source))
                    continue;
                foreach (var part in PlayerArmorSlots)
                {
                    if (!ArmorSpriteAtlas.TrySource(source, part, game, out var crop, source))
                        continue;

                    // The authored X2 panel follows the unhelmeted sheet $00.
                    // Relative to that pivot the lower pieces of $18 and the
                    // leg overlay $5F start one pixel farther left in these poses.
                    int? lowerY = (game, pose.Upward, pose.Image, part) switch
                    {
                        (OriginalGame.X2, false, 95, ArmorParts.Helmet) => 4,
                        (OriginalGame.X2, false, 95, ArmorParts.Legs) => 2,
                        (OriginalGame.X2, false, 96, ArmorParts.Helmet) => 22,
                        _ => null
                    };
                    layers.Add((part, game), AddArmorAtlasLayer(armor, game, crop, Consts.HITBOX, x2Colors, lowerY));
                }
            }
            nativePlayerArmorFrames[pose] = layers;
        }
        BuildRideArmorPilotGraphics(armor);
    }

    internal void BuildExtractedPlayerArmorGraphics(SpriteSheet armor, OriginalGame game)
    {
        foreach (var entry in ExtractedArmorPoseLayers.Frames.Where(entry => entry.Game == game))
        {
            var frame = armor.AddFrame(entry.Source, Consts.HITBOX);
            frame.SourceBox = entry.Source;
            foreach (var pose in NativeArmorPoseAtlas.Poses.Keys.Where(pose => pose.Upward == entry.Upward && pose.Image == entry.Image))
            {
                if (entry.Part == ArmorParts.None)
                {
                    if (pose.Game == game)
                        nativePlayerBlueFrames[pose] = frame;
                }
                else if (nativePlayerArmorFrames.TryGetValue(pose, out var layers))
                    layers[(entry.Part, game)] = frame;
            }
        }
    }

    internal bool TryGetNativePlayerArmorLayers(NativeArmorPose pose, ArmorLoadout equipment, out ArmorRenderLayers result)
    {
        result = default;
        if (!nativePlayerBlueFrames.TryGetValue(pose, out var blue) ||
            !nativePlayerArmorFrames.TryGetValue(pose, out var frames))
            return false;
        foreach (var slot in PlayerArmorSlots)
            if (equipment.Get(slot) is { } part && !frames.ContainsKey((slot, part.Game)))
                // X1 has no corresponding double-arm/upward action. Retain the
                // existing mixed-armor presentation until its adaptation is defined.
                return false;
        SpriteSheet.Frame Layer(ArmorParts slot) => equipment.Get(slot) is { } part ? frames[(slot, part.Game)] : null;
        result = new(Layer(ArmorParts.Helmet) ?? blue, Layer(ArmorParts.Arms), Layer(ArmorParts.Legs), Layer(ArmorParts.Body));
        return true;
    }

    internal bool RenderNativePlayerArmor(Animation animation, IRenderTarget target, NativeArmorPose pose)
    {
        return TryGetNativePlayerArmorLayers(pose, PlayerArmorEquipment, out var layers) &&
            RenderArmorLayers(animation, target, layers);
    }

    // Group $18 keeps all eight pieces in both teleport directions.
    // The bare group $00 has a different, expanding set of components.
    internal bool TryGetX2HelmetTeleportLayers(SpriteSheet source, ArmorLoadout equipment, byte image,
        out ArmorRenderLayers layers)
    {
        layers = default;
        if (image is < 0x3F or > 0x42 || x2RaisedHelmet == null ||
            equipment.Helmet?.Game != OriginalGame.X2 || equipment.Arms is { Game: not OriginalGame.X2 } ||
            equipment.Body is { Game: not OriginalGame.X2 } || equipment.Legs is { Game: not OriginalGame.X2 } ||
            source.GetFrameSequence("SpawnEnd") is not { Count: 10 } arrival ||
            !TryGetPlayerArmorLayers(arrival[7], equipment, out layers))
            return false;
        if (image >= 0x40)
            layers = layers with { Base = x2RaisedHelmet };
        return true;
    }

    internal bool RenderX2HelmetTeleport(Animation animation, IRenderTarget target, byte image) =>
        CurrentGame == OriginalGame.X2 && PlayerProfile.SourceGame == OriginalGame.X2 &&
        TryGetX2HelmetTeleportLayers(animation.SpriteSheet, PlayerArmorEquipment, image, out var layers) &&
        RenderArmorLayers(animation, target, layers);

    private static bool RenderArmorLayers(Animation animation, IRenderTarget target, ArmorRenderLayers layers)
    {
        animation.Render(target, layers.Base);
        if (layers.Arms != null)
            animation.Render(target, layers.Arms);
        if (layers.Legs != null)
            animation.Render(target, layers.Legs);
        if (layers.Body != null)
            animation.Render(target, layers.Body);
        return true;
    }

    internal void BuildPlayerArmorGraphics(SpriteSheet source, SpriteSheet armor)
    {
        var x2Colors = armor.CurrentTexture?.Format == XSharp.Graphics.Format.A8R8G8B8 ? PrepareX2AtlasColors() : null;
        var walk = source.GetFrameSequence("Walking");
        var slide = source.GetFrameSequence("WallSliding");
        var kick = source.GetFrameSequence("WallJumping");
        var shootJump = source.GetFrameSequence("ShootJumping");
        var firstStep = walk is { Count: 26 } ? walk[0] : null;
        var secondStep = walk is { Count: 26 } ? walk[1] : null;
        var blueStride = walk is { Count: 26 } ? walk[16] : null; // X2 image $0A
        var explosion = source.GetFrameSequence("DyingExplosion");
        var excluded = explosion == null ? new HashSet<SpriteSheet.Frame>() :
            new(Enumerable.Range(0, explosion.Count).Select(i => explosion[i]));
        var poses = Enumerable.Range(0, source.FrameCount).Select(source.GetFrame).Where(frame => !excluded.Contains(frame))
            .Select(frame => frame.SourceBox).ToArray();
        for (int i = 0; i < source.FrameCount; i++)
        {
            var frame = source.GetFrame(i);
            if (excluded.Contains(frame))
                continue;
            var layers = new Dictionary<(ArmorParts, OriginalGame), SpriteSheet.Frame>();
            var cell = ArmorSpriteAtlas.PoseCell(frame.SourceBox, poses);
            int image = firstStep != null && frame.SourceBox == firstStep.SourceBox ? 0x03
                : walk is { Count: 26 } && frame == walk[12] ? 0x08
                : frame == blueStride ? 0x0A
                : shootJump is { Count: 4 } && frame == shootJump[3] ? 0x21
                : slide is { Count: 12 } && frame == slide[5] ? 0x28
                : kick is { Count: 4 } && frame == kick[0] ? 0x2A
                : kick is { Count: 4 } && frame == kick[3] ? 0x2B : -1;
            foreach (var part in new[] { ArmorParts.Helmet, ArmorParts.Arms, ArmorParts.Legs, ArmorParts.Body })
                foreach (var game in new[] { OriginalGame.X1, OriginalGame.X2, OriginalGame.X3 })
                    if (ArmorSpriteAtlas.TrySource(frame.SourceBox, part, game, out var box, cell))
                    {
                        // $10:A660 places both arm components one pixel farther right.
                        if (game == OriginalGame.X2 && part == ArmorParts.Arms && frame == secondStep)
                            box = new Box(box.Origin.X - 1, box.Origin.Y, box.Left, box.Top, box.Width, box.Height);
                        // The wall-kick boot reaches y=22 after placing tile $0E.
                        if (game == OriginalGame.X2 && image == 0x2A && part == ArmorParts.Legs && x2Colors != null)
                            box = new Box(box.Origin, box.Mins, box.Maxs + new Vector(0, 1));
                        var layer = AddArmorAtlasLayer(armor, game, box, frame.Hitbox, x2Colors);
                        if (game == OriginalGame.X2 && x2Colors != null && image >= 0)
                            RestoreX2ArmorContours(layer, image, part);
                        layers.Add((part, game), layer);
                    }
            if (layers.Count == 0)
                continue;
            playerArmorFrames[frame] = layers;
            if (x2Colors != null && source.CurrentTexture?.Format == XSharp.Graphics.Format.A8R8G8B8)
                layers[(ArmorParts.None, OriginalGame.X2)] = AddX2AtlasFrame(armor, source.CurrentTexture,
                    frame.SourceBox, frame.Hitbox, x2Colors, blueStride: frame == blueStride);
        }

        x2RaisedHelmet = null;
        if (x2Colors != null && source.GetFrameSequence("SpawnEnd") is { Count: 10 } arrival &&
            playerArmorFrames.TryGetValue(arrival[7], out var end) &&
            end.TryGetValue((ArmorParts.Helmet, OriginalGame.X2), out var idle) &&
            idle.SourceBox.Mins == new Vector(-14, -17) && idle.SourceBox.Maxs == new Vector(16, 16))
            x2RaisedHelmet = AddX2AtlasFrame(armor, armor.CurrentTexture, idle.SourceBox, idle.Hitbox,
                x2Colors, raisedHelmet: true);
    }

    private SpriteSheet.Frame X2BlueFrame(SpriteSheet.Frame frame) =>
        PlayerProfile.SourceGame == OriginalGame.X2 && playerArmorFrames.TryGetValue(frame, out var atlas)
            && atlas.TryGetValue((ArmorParts.None, OriginalGame.X2), out var blue) ? blue : null;

    internal bool RenderPlayerArmor(Animation animation, IRenderTarget target, int frameIndex)
    {
        if (PlayerArmorEquipment.Parts == ArmorParts.None && PlayerProfile.SourceGame != OriginalGame.X2)
            return false;
        var sequence = animation.SpriteSheet.GetFrameSequence(animation.FrameSequenceName);
        if (frameIndex < 0 || frameIndex >= sequence.Count)
            return false;
        return RenderPlayerArmor(animation, target, sequence[frameIndex]);
    }

    internal bool RenderPlayerArmor(Animation animation, IRenderTarget target, SpriteSheet.Frame frame,
        Direction? presentationDirection = null) =>
        RenderPlayerArmor(animation, target, frame, presentationDirection, null);

    internal bool RenderPlayerArmor(Animation animation, IRenderTarget target, SpriteSheet.Frame frame,
        Direction? presentationDirection, Vector? presentationOrigin)
    {
        var equipment = PlayerArmorEquipment;
        bool layered = TryGetPlayerArmorLayers(frame, equipment, out var layers);
        var baseFrame = layers.Base;
        if (equipment.Helmet == null && X2BlueFrame(frame) is { } blue)
            baseFrame = blue;
        else if (!layered)
            return false;
        animation.Render(target, baseFrame, presentationOrigin, presentationDirection);
        if (layers.Arms != null)
            animation.Render(target, layers.Arms, presentationOrigin, presentationDirection);
        if (layers.Legs != null)
            animation.Render(target, layers.Legs, presentationOrigin, presentationDirection);
        if (layers.Body != null)
            animation.Render(target, layers.Body, presentationOrigin, presentationDirection);
        return true;
    }

    internal bool TryGetPlayerArmorLayers(SpriteSheet.Frame frame, ArmorLoadout equipment, out ArmorRenderLayers result)
    {
        result = default;
        if (equipment.Parts == ArmorParts.None || !playerArmorFrames.TryGetValue(frame, out var layers))
            return false;
        SpriteSheet.Frame Layer(ArmorParts slot) => equipment.Get(slot) is { } part &&
            layers.TryGetValue((slot, part.Game), out var image) ? image : null;
        result = new(Layer(ArmorParts.Helmet) ?? frame, Layer(ArmorParts.Arms), Layer(ArmorParts.Legs), Layer(ArmorParts.Body));
        return true;
    }
}
