using System.Dynamic;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Exporter;

public partial class LevelWriter
{
    private void LoadPaletteAnimations(byte[] rom)
    {
        // Native records stay available for research; authored actors expose
        // the decoded program, bounds and policy instead of a packed subtype.
        foreach (var list in loader.NativeEvents)
        foreach (var record in list)
        {
            if (loader.Type == 1 && loader.Level == 8 && record.type == 2 && record.eventId == 0x12)
            {
                const string sunset = "animations/gator-sunset.json";
                if (!palettePrograms.ContainsKey(sunset))
                    palettePrograms.Add(sunset, NativePalettePrograms.ReadGatorSunset(rom));
                if ((record.eventSubId & 1) != 0 || record.eventSubId / 2 >= palettePrograms[sunset].Frames.Length)
                    throw new InvalidDataException("Invalid Gator palette start offset.");
                AddEntity("env_palette_animation", new {
                    origin = new Vector(record.xpos, record.ypos), Program = sunset,
                    StartFrame = record.eventSubId / 2, InitialDelay = 0x12C0,
                    SpawnOnNear = true, SpawnOnCameraColumn = true, Respawnable = false, KillOnOffscreen = false
                });
            }
            if (loader.Type == 1 && loader.Level == 7 && record.type == 1 && record.eventId == 0x32)
            {
                // $03:F55D initializes21 immediately, advances only with BG3
                // enabled (playerX A00..14BF), and retires outside5C0..1CDF.
                const string overlay = "animations/palette-21.json";
                palettePrograms.TryAdd(overlay, NativePalettePrograms.Read(rom, 1, 0x21));
                AddEntity("env_palette_animation", new {
                    origin = new Vector(record.xpos, record.ypos), TargetName = "x2_stage07_overlay_palette", Program = overlay,
                    ActivationBounds = new Box(0xA00, 0, 0x14C0 - 0xA00, 32767),
                    PresenceBounds = new Box(0x5C0, 0, 0x1CE0 - 0x5C0, 32767),
                    InitializeImmediately = true, AdvanceOnInitialization = true, RequireLivingPlayer = false,
                    RetireBeforeLeftBoundary = true,
                    SpawnOnNear = true, SpawnOnCameraColumn = true, Respawnable = false, KillOnOffscreen = false
                });
            }
            if (record.type != 1 || record.eventId != 0x33) continue;
            string path = $"animations/palette-{record.eventSubId:X2}.json";
            if (!palettePrograms.ContainsKey(path))
                palettePrograms.Add(path, NativePalettePrograms.Read(rom, loader.Type, record.eventSubId));
            var bounds = NativePalettePrograms.Bounds(rom, loader.Type, record.eventSubId);
            // The original unsigned upper sentinel is beyond this engine's
            // signed16.16 world. Keep the full representable positive domain.
            int right = System.Math.Min(32767, bounds.Right), bottom = System.Math.Min(32767, bounds.Bottom);
            dynamic properties = new ExpandoObject();
            properties.origin = new Vector(record.xpos, record.ypos);
            properties.Program = path;
            // X1 $82:FA12 remaps the initialization program only. Keep the
            // bounds and duplicate suppression key tied to the original ID.
            if (loader.Type == 0 && loader.Level is 4 or 6)
            {
                int alternate = record.eventSubId + (loader.Level == 4 ? 10 : 14);
                string alternatePath = $"animations/palette-{alternate:X2}.json";
                if (!palettePrograms.ContainsKey(alternatePath))
                    palettePrograms.Add(alternatePath, NativePalettePrograms.Read(rom, 0, alternate));
                properties.AlternateProgram = alternatePath;
                properties.AlternateWeapon = loader.PaletteWeapon;
            }
            properties.ActivationBounds = new Box(bounds.Left, bounds.Top, right - bounds.Left, bottom - bounds.Top);
            // X1 $82:FA44 compares player X ($0BAD) only, even when the camera is locked.
            properties.GateByCamera = false;
            if (loader.Type == 0) properties.HorizontalOnly = true;
            properties.InitializeImmediately = loader.Type == 0;
            properties.RetireBeforeLeftBoundary = loader.Type == 0;
            properties.SpawnOnNear = true;
            properties.SpawnOnCameraColumn = true;
            properties.Respawnable = true;
            properties.KillOnOffscreen = false;
            properties.StartEnabled = true;
            // X3 $02:FE77 tests acquired weapon slot 3 before duplicate suppression.
            if (loader.Type == 2 && loader.Level == 2)
            {
                if (record.eventSubId < 0x11)
                    properties.ExcludedWeapon = "triad_thunder";
                else if (record.eventSubId is < 0x20 or >= 0x58)
                    properties.RequiredWeapon = "triad_thunder";
            }
            AddEntity("env_palette_animation", properties);
        }
        if (loader.Type == 2 && loader.Level == 0)
        {
            // $39:BCDF through $39:BD94. Count controller updates without queue stalls.
            backgrounds.Add(2);
            AddEntity("env_parallax_plane", new {
                Image = "animations/scenery.json", ActivationX = 0x1A10,
                BackgroundSwitchFrame = 124 + 8, BackgroundOffset = new Vector(0x100, 0x3F0),
                BackgroundTileBank = 2, BackdropRgb = loader.BackdropRgb,
                // $39:BDB5 enables the entrance at $02:E923. $02:E94B increments
                // BG2 Y once per update down to and including boss Y = $013C.
                BackgroundRiseDelay = 30, BackgroundRiseX = 0x1AFE,
                BackgroundRisePixels = 0x1D8 - 0x13C + 1,
                RestoredBackgroundOffset = new Vector(0x80, 0x180),
                StartDelay = 124 + 8 + 1 + 3 * 2 + 1, BackgroundFadeOutFrames = 124, FadeFrames = 127,
                CameraScale = new Vector(.5f, .5f), CameraOffset = new Vector(-0xA00, -0x80),
                InitialScroll = new Vector(0xC0, 0), MaxStep = 16, WrapCorrection = 256,
                SpawnOnNear = false, KillOnOffscreen = false
            });
        }
        if (loader.Type == 2 && loader.Level == 3)
        {
            // Both event 1E placements drive the same sub-screen.
            AddEntity("env_scrolling_overlay", new {
                Image = "animations/scenery.json",
                ActivationBounds = new Box(0xA00, 0, 0x400, 0xAC0),
                AdditionalBounds = new Box(0xE00, 0, 0x180, 0x880),
                ScrollStep = -2, StartDelay = 32, SpawnOnNear = false, KillOnOffscreen = false
            });
        }
        if (loader.Type == 1 && loader.Level == 8)
        {
            // Measured stage presentation update at $03:EA4B. Keep this
            // persistent controller separate from event-constructor identities.
            AddEntity("env_background_scroll", new { Speed = new Vector(1, 0), CameraScale = new Vector(0, .5f),
                WrapSize = new Vector(8192, 0), CheckpointHorizontalOrigin = true, RepeatHorizontally = true, SampleBeforeCameraUpdate = true });
            AddEntity("env_shake", new { Duration = 32, DurationVariationMask = 31, Period = 1,
                Amplitude = new Vector(2, 0), RepeatInterval = 64, MaximumPlayerX = 3840, AffectBackground = false, UseSourceLogicClock = true });
        }
    }
}
