using System;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.IO;

/// <summary>Optional research compatibility boundary. Production hosts load level
/// assets; the engine has no reference to the ROM decoder or its implementation.</summary>
public interface IRomLevelRuntime : IDisposable
{
    byte Type
    {
        get;
    }
    ushort Level
    {
        get;
    }
    ushort Point
    {
        get;
    }
    int ObjLoad
    {
        get;
    }
    int TileLoad
    {
        get;
    }
    int PalLoad
    {
        get;
    }
    Vector CharacterPos
    {
        get;
    }
    Vector CameraPos
    {
        get;
    }
    byte TeleportCollisionDelay
    {
        get;
    }
    bool CheckpointFacesLeft => false;

    /// <summary>True when the event directory owns scripted background page changes.</summary>
    bool HasBackgroundTransitions => false;
    bool LoadNewRom(string path);
    void Init();
    byte CheckROM();
    void LoadFont();
    void LoadProperties();
    void SetLevel(ushort level, ushort point, int objLoad = -1, int tileLoad = -1, int palLoad = -1);
    void LoadLevel();
    void LoadEventsToEngine();
    void LoadToWorld(bool background = false);
    void LoadBackground();
    void UpdateVRAMCache();
    void LoadTilesAndPalettes();
    void LoadPalette(bool background = false);
    void RefreshMapCache(bool background = false);
}
