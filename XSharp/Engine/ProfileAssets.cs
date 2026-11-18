using System;
using System.Text.Json;
using XSharp.Engine.Content;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private JsonDocument ReadProfileAsset(string path,string kind)
    {
        using var stream=OpenAssetForPrecache(path);
        var document=JsonDocument.Parse(stream);
        try
        {
            if(document.RootElement.GetProperty("schema").GetInt32()!=1 || document.RootElement.GetProperty("kind").GetString()!=kind)
                throw new System.IO.InvalidDataException("Unsupported profile asset schema or kind.");
            return document;
        }
        catch { document.Dispose(); throw; }
    }
    public BusterProfile LoadBusterProfileAsset(string path)
    {
        using var document=ReadProfileAsset(path,"buster");var root=document.RootElement;
        var profile=BusterProfile.FromName(root.GetProperty("base").GetString());
        var motion=root.GetProperty("motion");var damage=root.GetProperty("damage");
        profile=profile with
        {
            Name=root.GetProperty("name").GetString(),
            SourceGame=root.GetProperty("sourceGame").ValueKind==JsonValueKind.Null ? null : Enum.Parse<OriginalGame>(root.GetProperty("sourceGame").GetString(),true),
            SpritePrefix=root.GetProperty("spritePrefix").GetString(),MaximumShots=root.GetProperty("maximumShots").GetInt32(),
            MinimumChargeFrames=root.GetProperty("minimumChargeFrames").GetInt32(),FullChargeFrames=root.GetProperty("fullChargeFrames").GetInt32(),
            LemonInitialSpeed=FixedSingle.FromSubpixels(motion.GetProperty("lemonInitialSubpixels").GetInt32()),
            LemonAcceleration=FixedSingle.FromSubpixels(motion.GetProperty("lemonAccelerationSubpixels").GetInt32()),
            LemonMaximumSpeed=FixedSingle.FromSubpixels(motion.GetProperty("lemonMaximumSubpixels").GetInt32()),
            ChargedInitialSpeed=FixedSingle.FromSubpixels(motion.GetProperty("chargedInitialSubpixels").GetInt32()),
            ChargedSpeed=FixedSingle.FromSubpixels(motion.GetProperty("chargedSubpixels").GetInt32()),
            LemonDamage=damage.GetProperty("lemon").GetInt32(),SemiChargedDamage=damage.GetProperty("semiCharged").GetInt32(),ChargedDamage=damage.GetProperty("charged").GetInt32()
        };
        profile.Validate();return profile;
    }
    public CommonAudioProfile LoadCommonAudioProfileAsset(string path)
    {
        using var document=ReadProfileAsset(path,"common-audio");var root=document.RootElement;
        var profile = CommonAudioProfile.FromName(root.GetProperty("base").GetString()) with
        {
            Name = root.GetProperty("name").GetString()
        };
        if (root.TryGetProperty("collection", out var collection))
        {
            NativeAudioCue ReadCue(string action)
            {
                if (!collection.TryGetProperty(action, out var cue)) return null;
                return new NativeAudioCue(
                    Enum.Parse<OriginalGame>(cue.GetProperty("game").GetString(), true),
                    cue.GetProperty("command").GetByte(),
                    cue.TryGetProperty("context", out var context) ? context.GetString() : "Common");
            }

            profile = new CustomCollectionAudioProfile
            {
                Name = profile.Name, SourceGame = profile.SourceGame,
                HealthFill = ReadCue("healthFill"), WeaponEnergyFill = ReadCue("weaponEnergyFill"),
                ExtraLife = ReadCue("extraLife"), HeartTank = ReadCue("heartTank"), SubTank = ReadCue("subTank")
            };
        }
        profile.Validate();return profile;
    }
    public PlayerProfile LoadPlayerProfileAsset(string path)
    {
        using var document=ReadProfileAsset(path,"player");var root=document.RootElement;
        var profile=XSharp.Engine.Players.PlayerProfile.FromName(root.GetProperty("base").GetString()) with
        {
            Name=root.GetProperty("name").GetString(),Physics=root.GetProperty("physics").ValueKind==JsonValueKind.Null ? null : PlayerPhysicsProfile.FromName(root.GetProperty("physics").GetString()),
            Buster=LoadBusterProfileAsset(root.GetProperty("buster").GetString()),
            Audio=LoadCommonAudioProfileAsset(root.GetProperty("commonAudio").GetString()),
            SpriteSheetName=root.GetProperty("spriteSheet").GetString(),NormalPaletteName=root.GetProperty("normalPalette").GetString()
        };
        profile.Validate();return profile;
    }
    public ArmorProfile LoadArmorProfileAsset(string path)
    {
        using var document = ReadProfileAsset(path, "armor");
        var root = document.RootElement;
        var profile = new ArmorProfile
        {
            DashRequiresLegs = root.TryGetProperty("dashRequiresLegs", out var requiresLegs) && requiresLegs.GetBoolean(),
            BodyDamagePercent = root.TryGetProperty("bodyDamagePercent", out var damage) ? damage.GetInt32() : 100,
            BodyPaletteName = root.TryGetProperty("bodyPaletteName", out var palette) ? palette.GetString() : null
        };
        profile.Validate();
        return profile;
    }
    public SpecialWeaponDefinition LoadSpecialWeaponAsset(string path)
    {
        using var document = ReadProfileAsset(path, "special-weapon");
        var root = document.RootElement;
        var definition = new SpecialWeaponDefinition(root.GetProperty("id").GetString(),
            root.GetProperty("name").GetString(), root.GetProperty("energyCapacity").GetInt32(),
            root.GetProperty("shotCost").GetInt32());
        definition.Validate();
        return definition;
    }
    public PauseMenuProfile LoadPauseMenuAsset(string path)
    {
        using var document = ReadProfileAsset(path, "pause-menu");
        var root = document.RootElement;
        var defaults = new PauseMenuProfile();
        string Text(string name, string fallback) =>
            root.TryGetProperty(name, out var value) ? value.GetString() : fallback;
        XSharp.Graphics.Color Color(string name, XSharp.Graphics.Color fallback)
        {
            if (!root.TryGetProperty(name, out var value)) return fallback;
            if (value.GetArrayLength() != 4) throw new System.IO.InvalidDataException("Expected RGBA color values.");
            return new(value[0].GetByte(), value[1].GetByte(), value[2].GetByte(), value[3].GetByte());
        }

        var profile = defaults with
        {
            Title = Text("title", defaults.Title), BusterLabel = Text("busterLabel", defaults.BusterLabel),
            ResumeLabel = Text("resumeLabel", defaults.ResumeLabel),
            Panel = Color("panel", defaults.Panel), Selection = Color("selection", defaults.Selection),
            Text = Color("text", defaults.Text)
        };
        profile.Validate();
        return profile;
    }
}
