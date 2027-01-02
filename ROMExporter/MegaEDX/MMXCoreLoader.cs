using System.Dynamic;
using System.Globalization;
using XSharp.Engine.Collision;
using XSharp.Exporter.Map;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using XSharp.MegaEDX;

using static XSharp.Engine.Consts;

using Box = XSharp.Math.Fixed.Geometry.Box;

namespace XSharp.Exporter.MegaEDX;

public partial class MMXCoreLoader(LevelWriter writer) : MMXCore
{
    internal IEnumerable<List<EventInfo>> NativeEvents => eventTable;
    private LevelWriter writer = writer;

    private MapProperties[] maps = new MapProperties[0x400];

    private void AddSnowfall(Vector origin)
    {
        // X3 $03:C392 compares the camera top-left strictly on all four sides.
        int offset = (int)Snes2pc(0x06DF70);
        int Word(int index) => ReadWord(offset + index * 2);
        Box Bounds(int i)
        {
            int left = Word(i + 1) + 1, top = Word(i + 3) + 1;
            return new Box(left, top, Word(i) - left, Word(i + 2) - top);
        }
        // $06:DF88 stores each BGR555 target as three already shifted components.
        int Tone(int i) => Word(i) | Word(i + 1) | Word(i + 2);
        writer.AddEntity("env_scrolling_overlay", new {
            origin, targetname = "buffalo_snow", Image = "animations/scenery.json",
            Snowfall = true, ActivationBounds = Bounds(0), SustainBounds = Bounds(4), PresenceBounds = Bounds(8),
            FirstTone = Tone(12), SecondTone = Tone(15), ThirdTone = Tone(18),
            ScrollStep = 1, VerticalStep = -1, StartDelay = 1,
            SpawnOnNear = true, SpawnOnCameraColumn = true, Respawnable = true, KillOnOffscreen = false
        });
    }

    internal object ReadSceneryPlane()
    {
        // Buffalo sets BG3SC to $08 (one page), the other two effects to $09.
        bool intro = Level == 0, snow = Level == 2;
        int width = snow ? 256 : 512;
        const int height = 256;
        byte[] snapshot = ReadTileSnapshot((byte)(intro ? 4 : 3));
        byte[] indices = new byte[width * height];
        // The cache starts at VRAM byte $2000 and wraps. BG3 graphics
        // start at byte zero and the map at $1000, even for the Intro
        // transfer starting eight bytes earlier. Unwritten cells stay clear.
        for (int cell = 0; cell < indices.Length / 64; cell++)
        {
            int address = 0xF000 + cell * 2;
            int word = snapshot[address] | snapshot[address + 1] << 8;
            int tile = 0xE000 + (word & 1023) * 16;
            if (snow && (word & 0x1C00) != 0x0400)
                throw new InvalidDataException("Unexpected snow palette bank.");
            int bank = snow ? 0 : (word >> 8) & 28;
            if (tile >= 0xF000 || (word & 0x2000) != 0)
                throw new InvalidDataException("Unexpected BG3 tile or priority.");
            int left = (cell / 1024) * 256 + (cell % 32) * 8;
            int top = (cell / 32 % 32) * 8;
            for (int row = 0; row < 8; row++)
            {
                int line = tile + 2 * ((word & 0x8000) == 0 ? row : 7 - row);
                for (int col = 0; col < 8; col++)
                {
                    int bit = (word & 0x4000) == 0 ? 7 - col : col;
                    int color = ((snapshot[line] >> bit) & 1) | (((snapshot[line + 1] >> bit) & 1) << 1);
                    if (color != 0)
                        indices[(top + row) * width + left + col] = (byte)(bank | color);
                }
            }
        }
        return new { width, height, indices };
    }

    new public Vector BackgroundPos
    {
        get
        {
            var pos = base.BackgroundPos;
            return new Vector(pos.X, pos.Y);
        }
    }

    new public Vector CameraPos
    {
        get
        {
            var pos = base.CameraPos;
            return new Vector(pos.X, pos.Y);
        }
    }

    new public Vector CharacterPos
    {
        get
        {
            var pos = base.CharacterPos;
            return new Vector(pos.X, pos.Y);
        }
    }

    new public Vector MinCharacterPos
    {
        get
        {
            var pos = base.MinCharacterPos;
            return new Vector(pos.X, pos.Y);
        }
    }

    new public Vector MaxCharacterPos
    {
        get
        {
            var pos = base.MaxCharacterPos;
            return new Vector(pos.X, pos.Y);
        }
    }

    private static int Transform(int color, bool notTransparent)
    {
        return !notTransparent ? 0 : (int) (((color & 0x1F) << 3) | ((color & 0x3E0) << 6) | ((color & 0x7C00) << 9) | 0xFF000000);
    }

    private TileProperties AddTile(uint tile, bool transparent = false, bool background = false)
    {
        uint image = (tile & 0x3FF) << 6;

        int count = TILE_SIZE * TILE_SIZE;
        byte[] imageData = new byte[count * sizeof(byte)];
        bool notNull = false;
        using (var ms = new MemoryStream(imageData))
        {
            using var writer = new BinaryWriter(ms);
            for (int i = 0; i < count; i++, image++)
            {
                var v = vramCache[image];
                bool notTransparent = v != 0 || !transparent;
                notNull |= notTransparent;
                writer.Write(v);
            }
        }

        TileProperties wtile = background ? writer.AddTile("BackgroundTileset", imageData) : writer.AddTile("ForegroundTileset", imageData);
        return wtile;
    }

    public void RefreshMapCache(bool background = false)
    {
        string tilesetName = background ? "BackgroundTileset" : "ForegroundTileset";
        TilemapProperties tilemap = background
            ? writer.AddTilemap("BackgroundTilemap", tilesetName)
            : writer.AddTilemap("ForegroundTilemap", tilesetName);

        Array.Clear(maps);

        uint pMap = pMaps;
        /* I didn't write this function, but basically the above loses a lot of data because size of a WORD is max 65535 and pMaps is a DWORD */
        for (int i = 0; i < 0x400; i++)
        {
            MapProperties map = tilemap.AddMap();

            byte colisionByte = rom[pCollisions + i];
            map.CollisionData = (CollisionData) colisionByte;
            // $84:912D increments the placed 16-bit map word in X1. Keep
            // that successor explicit in authored packages; it is not tile0.
            if (Type == 0 && !background && colisionByte == 0x3C && i + 1 < 0x400)
                map.BrokenReplacementID = i + 1;

            uint tileData = ReadWord(pMap);
            byte palette = (byte) ((tileData >> 10) & 7);
            bool flipped = (tileData & 0x8000) != 0;
            bool mirrored = (tileData & 0x4000) != 0;
            bool upLayer = (tileData & 0x2000) != 0;
            pMap += 2;
            var tile = AddTile(tileData, true, background);
            map.SetCell(0, 0, tile, palette, flipped, mirrored, upLayer);

            tileData = ReadWord(pMap);
            palette = (byte) ((tileData >> 10) & 7);
            flipped = (tileData & 0x8000) != 0;
            mirrored = (tileData & 0x4000) != 0;
            upLayer = (tileData & 0x2000) != 0;
            pMap += 2;
            tile = AddTile(tileData, true, background);
            // Native map words are row-major: TL, TR, BL, BR.
            // SetCell takes (row, column), not (x, y).
            map.SetCell(0, 1, tile, palette, flipped, mirrored, upLayer);

            tileData = ReadWord(pMap);
            palette = (byte) ((tileData >> 10) & 7);
            flipped = (tileData & 0x8000) != 0;
            mirrored = (tileData & 0x4000) != 0;
            upLayer = (tileData & 0x2000) != 0;
            pMap += 2;
            tile = AddTile(tileData, true, background);
            map.SetCell(1, 0, tile, palette, flipped, mirrored, upLayer);


            tileData = ReadWord(pMap);
            palette = (byte) ((tileData >> 10) & 7);
            flipped = (tileData & 0x8000) != 0;
            mirrored = (tileData & 0x4000) != 0;
            upLayer = (tileData & 0x2000) != 0;
            pMap += 2;
            tile = AddTile(tileData, true, background);
            map.SetCell(1, 1, tile, palette, flipped, mirrored, upLayer);

            maps[i] = map.IsEmpty() ? null : map;
        }
    }

    private void LoadMap(LayoutProperties layout, int x, int y, ushort index)
    {
        if (maps[index] is { } map)
            layout.SetMap(new Vector(x * MAP_SIZE + WORLD_OFFSET.X, y * MAP_SIZE + WORLD_OFFSET.Y), map);
    }

    internal string PaletteWeapon => Type == 0 ? Level switch
    {
        4 => "shotgun_ice",
        6 => "storm_tornado",
        _ => null
    } : null;

    internal void LoadPalette(bool background = false)
    {
        string name = background ? "BackgroundPalette" : "ForegroundPalette";
        ExportPalette(name);
        if (PaletteWeapon == null)
            return;

        // $00:B4FD adds ten bytes to the dynamic palette directory, not to the animation ID.
        var primary = palCache;
        var offsets = (uint[])palettesOffset.Clone();
        try
        {
            palCache = (ushort[])primary.Clone();
            LoadPaletteDynamic(5);
            ExportPalette(name + "Alternate");
        }
        finally
        {
            palCache = primary;
            offsets.CopyTo(palettesOffset, 0);
        }
    }

    // CGRAM zero is the backdrop, even though each tile's index zero is transparent.
    internal int BackdropRgb => Transform(palCache[0], true) & 0xFFFFFF;

    private void ExportPalette(string name)
    {
        Color[] colors = new Color[256];
        int k = 0;

        for (int i = 0; i < 16; i++)
        {
            for (int j = 0; j < 16; j++)
                colors[k++] = Color.FromBgra(Transform(palCache[(i << 4) | j], j != 0));
        }

        writer.AddPalette(name, colors);
    }

    internal object[] ForegroundVariants()
    {
        if (Type == 0 && Level is 2 or 4 or 6)
        {
            // $80:BC72 copies bytes (or pairs) in the expanded 32-column
            // scene buffer. Mandrill has only 31 columns in the source.
            (int Source, int Target, int Count)[] copies = Level switch
            {
                2 => [(0xA0, 0x64, 4), (0xA4, 0x41, 4)],
                4 => [(0x60, 0x40, 1)],
                _ => [(0x80, 0x60, 1)]
            };
            return [new
            {
                weapon = Level == 2 ? "homing_torpedo" : PaletteWeapon,
                tilemap = "ForegroundTilemap",
                original = CaptureForegroundDirectory(),
                copies = copies.Select(copy => new { source = copy.Source, target = copy.Target, count = copy.Count }).ToArray()
            }];
        }
        if (Type == 2 && Level is 6 or 10)
        {
            var writes = new List<object>();
            // $01:CDAD seals the Crawfish passage. $3A:FA55 opens the upper
            // Doppler route and closes the lower one using $06:E0A1..AA.
            if (Level == 6)
                AppendPatch(7, 0xC68, 0x6C8);
            else
            {
                int routes = (int)Snes2pc(0x06E0A1);
                for (int i = 0; i < 2; i++)
                    AppendPatch(rom[routes + i], ReadWord(routes + 2 + i * 4) - 16, ReadWord(routes + 4 + i * 4) - 32);
            }
            string condition = Level == 6 ? "VileUnavailable" : "BitAndByteDestroyed";
            return [new { condition, tilemap = "ForegroundTilemap", changes = writes }];

            void AppendPatch(int selector, int left, int top)
            {
                int table = (int)Snes2pc(0x05E739);
                int patch = (int)Snes2pc(0x050000 | ReadWord(table + ReadWord(table + 2 * Level) + 2 * selector));
                foreach (var (x, y, to) in ForegroundCells(patch, left, top))
                {
                    int col = x >> 4, row = y >> 4;
                    int scene = sceneLayout[(row >> 4) * levelWidth + (col >> 4)];
                    int from = mapping[scene * 256 + (row & 15) * 16 + (col & 15)];
                    writes.Add(new { col, row, from, to });
                }
            }
        }
        // $00:BE98 selects a scene directory independently of the event ID.
        if (Type != 2 || Level is not (2 or 3 or 11))
            return [];
        int directory = Level == 11 ? 16 : Level + 12;
        var original = CaptureForegroundDirectory();
        var alternate = ReadForegroundDirectory(directory);
        if (Level == 11)
            return [new { condition = "VileAlive", directory, tilemap = "ForegroundTilemap", original, alternate }];
        return [new { weapon = Level == 2 ? "triad_thunder" : "parasitic_bomb", directory, tilemap = "ForegroundTilemap", original, alternate }];
    }

    public void LoadToWorld(bool background = false)
    {
        LoadPalette(background);

        var layout = writer.AddLayout(background ? "BackgroundLayout" : "ForegroundLayout", levelWidth, levelHeight);

        RefreshMapCache(background);

        VisitLayoutMaps(background, maps.Length, (x, y, word) => LoadMap(layout, x, y, word));
    }

    private static string BackgroundMode(byte mode) => mode switch
    {
        2 => "Half",
        4 => "Full",
        12 => "Hold",
        14 => "HalfX",
        16 => "HalfY",
        _ => throw new InvalidDataException($"Unsupported background follow mode {mode}.")
    };

    private (Vector Offset, string Mode) ReadBackgroundCrossing(int table, int index)
    {
        // JSR (abs,X) reads its pointers from the program bank, unlike the axis table.
        int pc = (int)Snes2pc(0x030000 | ReadWord((int)Snes2pc(table) + 2 * index));
        var code = rom.AsSpan(pc, 20);
        if (code[0] != 0xA9 || !code[3..7].SequenceEqual(new byte[] { 0x8D, 0xA2, 0x1E, 0xA9 }) ||
            !code[9..12].SequenceEqual(new byte[] { 0x8D, 0xA4, 0x1E }) ||
            code[12] != 0x60 && (!code[12..15].SequenceEqual(new byte[] { 0xE2, 0x20, 0xA9 }) ||
                !code[16..20].SequenceEqual(new byte[] { 0x8D, 0x99, 0x1E, 0x60 })))
            throw new InvalidDataException($"Unexpected X3 background routine at file offset {pc:X}.");
        return (new Vector((short)ReadWord(pc + 1), (short)ReadWord(pc + 7)),
            code[12] == 0x60 ? "Unchanged" : BackgroundMode(code[15]));
    }

    private string ReadX1BackgroundMode(byte offset)
    {
        // $80:E612 selects half speed first. The checkpoint byte indexes
        // a pointer to a list of register writes interpreted by $81:80E7.
        int pc = (int)Snes2pc(0x860000 | ReadWord((int)Snes2pc(0x86A6DE) + offset));
        if (rom[pc] == 0) return BackgroundMode(2);
        if (rom[pc] != 1 || rom[pc + 1] != 1 || ReadWord(pc + 2) != 0x1E89 || rom[pc + 5] != 0)
            throw new InvalidDataException($"Unexpected X1 checkpoint scroll program at offset {offset:X2}.");
        return BackgroundMode(rom[pc + 4]);
    }

    public void LoadEventsToEngine()
    {
        // Build shared receivers once. Each entrance competes with the other
        // type 2 rows in its column, so emit the markers in the main pass.
        var terrainMembers = Type == 2 ? ExportTerrainMembers() : null;
        if (Type == 0 && eventTable.SelectMany(group => group).Any(e => e.type == 2 && e.eventId == 4 && e.eventSubId is 1 or 2))
            writer.AddEntity("env_foreground_blend", new { Active = false });
        string x1Scenery = Type == 0 ? Level switch
        {
            5 when eventTable.SelectMany(group => group).Any(e => e.type == 2 && e.eventId == 3) => "airport_background",
            6 when eventTable.SelectMany(group => group).Any(e => e.type == 2 && e.eventId == 13) => "power_plant_background",
            _ => null
        } : null;
        if (Type == 0 && (x1Scenery != null || checkpointInfoTable.Any(point => ReadByte(point.scroll) != 0)))
        {
            string modes = string.Join(",", checkpointInfoTable.Select(point => ReadX1BackgroundMode(ReadByte(point.scroll))));
            if (x1Scenery != null)
                writer.AddEntity("env_background_follow", new { targetname = x1Scenery, CheckpointModes = modes });
            else
                writer.AddEntity("env_background_follow", new { CheckpointModes = modes });
        }
        const string greenhouse = "greenhouse_background";
        if (Type == 1 && Level == 2 && eventTable.SelectMany(group => group).Any(e => e.type == 2 && e.eventId == 0x0C))
            writer.AddEntity("env_background_follow", new { targetname = greenhouse });
        const string desert = "desert_background";
        if (Type == 1 && Level == 7 && eventTable.SelectMany(group => group).Any(e => e.type == 2 && e.eventId is 0x0E or 0x0F))
        {
            // $00:E64E selects the tracking program independently of the initial page.
            // The underground checkpoint starts displaced and converges during READY.
            string modes = string.Join(",", checkpointInfoTable.Select(c => ReadByte(c.scroll) switch
            {
                0 => "Half",
                0x10 => "Hold",
                var selector => throw new InvalidDataException($"Unsupported desert background selector {selector}.")
            }));
            writer.AddEntity("env_background_follow", new { targetname = desert, CheckpointModes = modes });
        }
        // $00:E552 also installs checkpoint tracking on stages without
        // any transition markers. The default renderer halves both axes.
        if (Type == 2 && (eventTable.SelectMany(group => group).Any(e => e.type == 2 && e.eventId == 4) ||
            checkpointInfoTable.Any(c => rom[c.objLoad + 31] is 4 or 12 or 14 or 16)))
        {
            string modes = string.Join(",", checkpointInfoTable.Select(c => BackgroundMode(rom[c.objLoad + 31])));
            writer.AddEntity("env_background_follow", new { CheckpointModes = modes });
        }
        for (ushort point = 0; point < checkpointInfoTable.Count; point++)
        {
            CheckPointInfo info = checkpointInfoTable[point];

            uint minX = ReadWord(info.minX);
            uint minY = ReadWord(info.minY);
            uint maxX = ReadWord(info.maxX);
            uint maxY = ReadWord(info.maxY);
            writer.AddCheckpoint(
                point,
                new Box(minX, minY, maxX - minX + SCREEN_WIDTH, maxY - minY + SCREEN_HEIGHT),
                new Vector(ReadWord(info.chX), ReadWord(info.chY)),
                new Vector(ReadWord(info.camX), ReadWord(info.camY)),
                new Vector(ReadWord(info.bkgX), ReadWord(info.bkgY)),
                new Vector(ReadShort(info.forceX), ReadShort(info.forceY)),
                ReadByte(info.scroll),
                Type is 0 or 1 or 2 ? ReadByte(info.telDwn) : (byte) 0,
                ReadByte(info.objLoad), ReadByte(info.tileLoad), ReadByte(info.palLoad),
                Convert.ToHexString(rom.AsSpan((int) info.objLoad, Type == 0 ? 29 : Type == 1 ? 31 : 32))
            );
        }

        bool highwayLightAdded = false;
        foreach (List<EventInfo> list in eventTable)
        {
            foreach (EventInfo info in list)
            {
                writer.AddOriginalEvent(info.type, info.eventId, info.eventSubId, info.xpos, info.ypos, info.match, info.eventFlag);
                dynamic props = new ExpandoObject();

                switch (info.type)
                {
                    case 0x00:
                    {
                        props.origin = new Vector(info.xpos, info.ypos);

                        switch (info.eventId)
                        {
                            case 0x01:
                                if (info.eventSubId == 0x80)
                                    writer.AddEntity("big_ammo_recover", props);
                                else
                                    writer.AddEntity("small_ammo_recover", props);

                                break;

                            case 0x02:
                                if (info.eventSubId == 0x80)
                                    writer.AddEntity("big_health_recover", props);
                                else
                                    writer.AddEntity("small_health_recover", props);

                                break;

                            case 0x04:
                                writer.AddEntity("life_up", props);
                                break;

                            case 0x05:
                                writer.AddEntity("sub_tank", props);
                                break;

                            case 0x06 when Type == 1 && Level == 0:
                            case 0x11 when Type == 2:
                            case 0x07:
                                var doorMaps = ReadBossDoorMaps(info.eventId, info.eventSubId);
                                props.OpeningMaps = doorMaps.Opening;
                                props.ClosingMaps = doorMaps.Closing;
                                props.secondDoor = doorMaps.SecondDoor;
                                if (info.eventId == 0x06)
                                {
                                    props.Orientation = "HORIZONTAL";
                                    props.FinalSound = doorMaps.FinalSound;
                                    props.MaximumScroll = doorMaps.MaximumScroll;
                                }
                                else if (info.eventId == 0x11)
                                {
                                    props.Style = "Room";
                                    if (doorMaps.PostCloseHoldFrames != 0)
                                        props.PostCloseHoldFrames = doorMaps.PostCloseHoldFrames;
                                }
                                writer.AddEntity("boss_door", props);
                                break;

                            case 0x08 when Type == 2 && Level == 0:
                                // $01:E5BF signals the pulse independently of the door at this position.
                                props.SpawnOnNear = true;
                                props.SpawnOnCameraColumn = true;
                                props.Respawnable = false;
                                writer.AddEntity("logic_x3_intro_signal", props);
                                break;

                            case 0x09 when Type == 0 && Level == 0:
                                ExportHighwayCollapse(new Vector(info.xpos, info.ypos), info.eventSubId);
                                break;

                            case 0x0B:
                                writer.AddEntity("heart_tank", props);
                                break;

                            case 0x17 when Type == 2:
                                // X3 $00:F4C9 -> $01:F0F5. The placement is one model bit,
                                // independent of the high-nibble chip flags in $1FD7.
                                props.Model = info.eventSubId switch
                                {
                                    2 => "Kangaroo",
                                    4 => "Hawk",
                                    8 => "Frog",
                                    _ => throw new InvalidDataException("Unknown X3 Ride Armor module.")
                                };
                                props.SpawnOnNear = true;
                                props.Respawnable = true;
                                writer.AddEntity("item_ride_armor_module", props);
                                break;
                        }

                        break;
                    }

                    case 0x01:
                        if (Type == 0 && Level == 0 && info.eventId == 0x19)
                        {
                            // $82:F0D9 (Rev 1) checks for an existing $11 via $84:A20A.
                            // The checkpoint entrances share one persistent controller.
                            if (highwayLightAdded)
                                break;

                            // Both USA revisions read the same sixteen foreground positions.
                            int table = (int)Snes2pc(0x86E4BC);
                            props.origin = new Vector(info.xpos, info.ypos);
                            props.Anchors = string.Join(" ", Enumerable.Range(0, 16)
                                .Select(i => ReadWord(table + 2 * i).ToString(CultureInfo.InvariantCulture)));
                            writer.AddEntity("env_highway_light", props);
                            highwayLightAdded = true;
                        }
                        else if (Type == 0 && Level == 0 && info.eventId == 0x21)
                        {
                            // X1 $82:F54D (rev 1.0). The model and lane are independent.
                            int lane = info.eventSubId & 7;
                            props.origin = new Vector(info.xpos, info.ypos);
                            props.Model = ((info.eventSubId >> 4) & 3) switch
                            {
                                0 => "Standard",
                                1 => "Compact",
                                2 => "Damaged",
                                _ => throw new InvalidDataException("Unknown X1 highway vehicle.")
                            };
                            props.SpeedSubpixels = -(short)ReadWord((int)Snes2pc(0x86DEA6) + lane * 2);
                            props.DrawBehindPlayer = (rom[(int)Snes2pc(0x86DE9E) + lane] & 0x80) == 0;
                            props.SpawnOnNear = true;
                            props.Respawnable = true;
                            writer.AddEntity("prop_highway_car", props);
                        }
                        else if (Type == 2 && Level == 0 && info.eventId == 0x12)
                        {
                            // 02:F59A scrolls the camera limit, then switches to the gameplay row.
                            int endX = ReadWord((int)Snes2pc(0x02F5AC));
                            int endY = ReadWord((int)Snes2pc(0x02F5B2));
                            int point = checkpointInfoTable.FindIndex(c =>
                                ReadWord(c.camX) == endX && ReadWord(c.camY) == endY);
                            if (point <= 0 || endX != ReadWord((int)Snes2pc(0x02F5A7)))
                                throw new InvalidDataException("Missing X3 intro destination checkpoint.");
                            props.origin = new Vector(info.xpos, info.ypos);
                            props.StartPoint = 0;
                            props.DestinationPoint = point;
                            props.PixelsPerFrame = ReadWord((int)Snes2pc(0x02F5A1));
                            writer.AddEntity("logic_camera_intro", props);
                        }
                        else if (Type == 1 && info.eventId == 0x3B)
                        {
                            props.origin = new Vector(info.xpos, info.ypos);
                            writer.AddEntity("info_item_tracer_target", props);
                        }
                        break;

                    case 0x02:
                        switch (info.eventId)
                        {
                            case 0x03 when Type == 0 && Level == 5:
                            case 0x0D when Type == 0 && Level == 6:
                            {
                                // $81:F875 seeds the previous Y band at the airport. The plant
                                // ($88:EBE7) always acts on its first sample inside the X window.
                                int Word(int address) => ReadWord((int)Snes2pc(address));
                                byte Byte(int address) => rom[(int)Snes2pc(address)];
                                bool airport = info.eventId == 3;
                                props.origin = new Vector(info.xpos, info.ypos);
                                props.Target = x1Scenery;
                                props.BandMode = "Vertical";
                                props.MinimumY = Word(airport ? 0x06E459 : 0x06E479);
                                props.RiseAbove = airport;
                                props.HideDuringRise = !airport;
                                props.FollowMode = BackgroundMode(Byte(airport ? 0x01F8EC : 0x08EC22));
                                props.HiddenTicks = 0;
                                if (airport)
                                    props.InitialBand = info.eventSubId switch
                                    {
                                        0 => "Rising",
                                        2 => "Following",
                                        _ => throw new InvalidDataException("Unsupported airport background band.")
                                    };
                                else
                                {
                                    props.MinimumX = Word(0x08EC04);
                                    props.MaximumX = Word(0x08EBFB);
                                }
                                int pageY = Word(airport ? 0x01F8B9 : 0x08EC49);
                                int pageX = airport ? 0x01F8CF : 0x08EC64;
                                props.FirstPage = new Vector(Word(airport ? 0x01F8B3 : 0x08EC43), pageY);
                                props.SecondPage = new Vector(Byte(pageX) | Byte(pageX + 5) << 8, pageY);
                                props.RisePixels = Word(0x00DFFF);
                                props.RiseStep = Word(0x00E00C);
                                writer.AddEntity("env_background_transition", props);
                                break;
                            }
                            case 0x03 when Type == 2 && Level == 2:
                                // Preserve order against camera locks in the same column.
                                AddSnowfall(new Vector(info.xpos, info.ypos));
                                break;

                            case 0x0D when Type == 2 && Level == 0:
                                // $39:BACE competes with the following scroll marker for a small slot.
                                props.origin = new Vector(info.xpos, info.ypos);
                                props.SpawnOnNear = true;
                                props.SpawnOnCameraColumn = true;
                                props.Respawnable = false;
                                writer.AddEntity("env_x3_intro_pulse", props);
                                break;

                            case 0x21 when Type == 0 && Level == 6:
                            {
                                // $87:FDC7 installs one of the two $3A lighting regions.
                                int area = info.eventSubId;
                                if (area > 1) throw new InvalidDataException("Unknown power plant light area.");
                                int Word(int address) => ReadWord((int)Snes2pc(address));
                                int span = area == 0 ? 0x87FDF8 : 0x87FE1C;
                                int point = area == 0 ? 0x87FE9B : 0x87FEC4;
                                int limits = 0x86E40A + area * 4;
                                props.origin = new Vector(info.xpos, info.ypos);
                                props.Circuit = "power_plant";
                                props.ActivationLeft = Word(span);
                                props.ActivationRight = Word(span + 5);
                                props.EffectOrigin = new Vector(Word(point), Word(point + 6));
                                props.DarkLeft = Word(limits);
                                props.DarkRight = Word(limits + 2);
                                props.OutageLeft = Word(limits + 8);
                                props.OutageRight = Word(limits + 10);
                                props.OutageWeapon = "storm_tornado";
                                props.SpawnOnNear = true;
                                props.Respawnable = true;
                                writer.AddEntity("env_power_plant_light", props);
                                break;
                            }

                            case 0x1F when Type == 0 && Level == 6:
                                // $87:FCE7 controls the interval. $87:BC13 decodes the low nibble.
                                props.origin = new Vector(info.xpos, info.ypos);
                                props.TravelDirection = (info.eventSubId & 15) switch
                                {
                                    1 => "Right", 2 => "Left", 4 => "Down", 8 => "Up",
                                    _ => throw new InvalidDataException("Unknown power plant discharge direction.")
                                };
                                props.Interval = (info.eventSubId & 16) == 0 ? 32 : 64;
                                props.DisabledByWeapon = "storm_tornado";
                                props.SpawnOnNear = true;
                                props.Respawnable = true;
                                writer.AddEntity("env_electric_discharge", props);
                                break;

                            case 0x1E when Type == 0 && Level == 7:
                                // One camera event owns two regular children and a small effect.
                                // The gun and the base must not consume separate placement rows.
                                props.origin = new Vector(info.xpos, info.ypos);
                                props.FacesRight = info.eventSubId != 0;
                                writer.AddEntity("logic_slide_cannon_spawner", props);
                                break;
                            case 0x0C when Type == 1 && Level == 2:
                            {
                                // X2 $04:DC71 shares a persistent scroll receiver between two entrances.
                                // Read the operands of the stage code and the camera's rise routine.
                                int Word(int address) => ReadWord((int)Snes2pc(address));
                                int Byte(int address) => rom[(int)Snes2pc(address)];
                                int pageY = Word(0x04DD04);
                                props.origin = new Vector(info.xpos, info.ypos);
                                props.Target = greenhouse;
                                props.MinimumX = Word(0x04DCA4);
                                props.FirstX = Word(0x06F170);
                                props.SecondX = Word(0x06F172);
                                props.MaximumX = Word(0x04DC98);
                                props.MaximumY = Word(0x04DC90);
                                props.HiddenTicks = Byte(0x04DCCA);
                                props.FirstPage = new Vector(Word(0x04DCFE), pageY);
                                props.SecondPage = new Vector(Byte(0x04DD1F) | Byte(0x04DD24) << 8, pageY);
                                props.RisePixels = Word(0x00DFEA);
                                props.RiseStep = Word(0x00DFF7);
                                writer.AddEntity("env_background_transition", props);
                                break;
                            }
                            case 0x0E or 0x0F when Type == 1 && Level == 7:
                            {
                                // X2 $03:F615 and $03:F6F5. Each controller uses
                                // its own comparison operands and page requests.
                                int Word(int address) => ReadWord((int)Snes2pc(address));
                                int Byte(int address) => rom[(int)Snes2pc(address)];
                                bool horizontal = info.eventId == 0x0E;
                                int rise = horizontal ? 0x03F68C : 0x03F759;
                                int pageY = Word(rise + 13);
                                props.origin = new Vector(info.xpos, info.ypos);
                                props.Target = desert;
                                props.BandMode = horizontal ? "Horizontal" : "Vertical";
                                props.MinimumY = Word(horizontal ? 0x03F634 : 0x06F17A);
                                if (horizontal)
                                {
                                    props.FirstX = Word(0x06F176);
                                    props.SecondX = Word(0x06F178);
                                }
                                props.HiddenTicks = Byte(horizontal ? 0x03F65A : 0x03F72A);
                                props.FirstPage = new Vector(Word(rise + 7), pageY);
                                props.SecondPage = new Vector(Byte(rise + 40) | Byte(rise + 45) << 8, pageY);
                                props.RisePixels = Word(0x00DFEA);
                                props.RiseStep = Word(0x00DFF7);
                                writer.AddEntity("env_background_transition", props);
                                break;
                            }
                            case 0x0C when Type == 2:
                            {
                                int limits = (int)Snes2pc(0x06E043) + info.eventSubId * 4;
                                props.origin = new Vector(info.xpos, info.ypos);
                                props.MinimumScrollX = ReadWord(limits);
                                props.MaximumScrollX = ReadWord(limits + 2);
                                props.Members = terrainMembers[info.eventSubId];
                                writer.AddEntity("logic_camera_group", props);
                                break;
                            }

                            case 0x00: // camera lock
                            {
                                uint pBase;
                                if (expandedROM && expandedROMVersion >= 4)
                                {
                                    pBase = Snes2pc((int) (lockBank << 16) | (0x8000 + Level * 0x800 + info.eventSubId * 0x20));
                                }
                                else
                                {
                                    var borderOffset = ReadWord((int) (Snes2pc(pBorders) + 2 * info.eventSubId));
                                    pBase = Snes2pc(borderOffset | ((pBorders >> 16) << 16));
                                }

                                int right = ReadWord(pBase);
                                pBase += 2;
                                int left = ReadWord(pBase);
                                pBase += 2;
                                int bottom = ReadWord(pBase);
                                pBase += 2;
                                int top = ReadWord(pBase);
                                pBase += 2;

                                var boudingBox = new Box(left, top, right - left, bottom - top);

                                ushort? screenMask = null;
                                ushort? colorMath = null;

                                var extensions = new List<Vector>();
                                while (((expandedROM && expandedROMVersion >= 4) ? ReadWord(pBase) : rom[pBase]) != 0)
                                {
                                    ushort camOffset;
                                    ushort camValue;

                                    if (expandedROM && expandedROMVersion >= 4)
                                    {
                                        camOffset = ReadWord(pBase);
                                        pBase += 2;
                                        camValue = ReadWord(pBase);
                                        pBase += 2;
                                    }
                                    else
                                    {
                                        ushort offset = (ushort) ((rom[pBase] - 1) << 2);
                                        camOffset = ReadWord(pLocks + offset + 0x0);
                                        camValue = ReadWord(pLocks + offset + 0x2);
                                        pBase++;
                                    }

                                    if (Type > 0)
                                        camOffset -= 0x10;

                                    // Preserve the register's edge identity. Its world value may
                                    // equal or cross the activation region's center.
                                    switch (camOffset)
                                    {
                                        case 0x00C0 when Type == 0: screenMask = camValue; break;
                                        case 0x00C9 when Type == 0: colorMath = camValue; break;
                                        case 0x1E5E: props.MinimumX = (int)camValue; break;
                                        case 0x1E60: props.MaximumX = camValue + SCREEN_WIDTH; break;
                                        case 0x1E68: props.MinimumY = (int)camValue; break;
                                        case 0x1E6E: props.MaximumY = camValue + SCREEN_HEIGHT; break;
                                    }
                                }

                                // X1 86:EC82 selects both video writes alongside the camera limits.
                                if (screenMask == 0x1517 && colorMath == 0x7F02)
                                    props.targetname = "fortress_blend_lock";

                                // The source placement can lie outside the activation rectangle.
                                props.CameraEntryOffset = new Vector(info.xpos, info.ypos) - boudingBox.Origin;
                                props.boudingBox = boudingBox;
                                props.extensions = extensions;
                                writer.AddEntity("trigger_camera_lock", props);
                                break;
                            }

                            case 0x08 when Type == 2 && Level == 4 && info.eventSubId == 0x80:
                            {
                                // X3 $39:B6C4 sends the high bit to $B9D4, outside the BG3 water path.
                                // $B9DF selects the X1 foreground/object half-add. $BA6D compares player X.
                                int range = (int)Snes2pc(0x39BA6D);
                                var setup = rom.AsSpan((int)Snes2pc(0x39B9E4), 20);
                                if (setup[1] != 0x13 || setup[6] != 0x10 || setup[11] != 0x02 || setup[16] != 0x4B ||
                                    rom[range + 5] != 0xC9 || rom[range + 8] != 0x90 ||
                                    rom[range + 10] != 0xC9 || rom[range + 13] != 0xB0)
                                    throw new InvalidDataException("Unexpected X3 foreground blend program.");
                                props.origin = new Vector(info.xpos, info.ypos);
                                props.MinimumPlayerX = (int)ReadWord(range + 6);
                                props.MaximumPlayerX = (int)ReadWord(range + 11);
                                props.SpawnOnNear = true;
                                props.SpawnOnCameraColumn = true;
                                props.Respawnable = true;
                                props.KillOnOffscreen = false;
                                writer.AddEntity("env_foreground_blend", props);
                                break;
                            }

                            case 0x04 when Type == 0 && info.eventSubId is 1 or 2:
                            {
                                int index = info.eventSubId;
                                bool ReadBlend(int table) => ReadWord((int)Snes2pc(table) + index * 2) switch
                                {
                                    0xFA66 => true,
                                    0xFA7D => false,
                                    _ => throw new InvalidDataException("Unknown X1 foreground blend routine.")
                                };
                                props.origin = new Vector(info.xpos, info.ypos);
                                props.Orientation = "Vertical";
                                props.BlendBackward = ReadBlend(0x81F976);
                                props.BlendForward = ReadBlend(0x81F98E);
                                writer.AddEntity("trigger_foreground_blend", props);
                                break;
                            }

                            case 0x04 when Type == 0 && Level == 3 && info.eventSubId == 0:
                            {
                                // $81:F9A7 moves the view to the next shaft on the downward crossing.
                                props.origin = new Vector(info.xpos, info.ypos);
                                props.Orientation = "Horizontal";
                                props.Destination = new Vector(256, 2048);
                                writer.AddEntity("trigger_scene_transfer", props);
                                break;
                            }

                            case 0x04 when Type == 2:
                            {
                                int index = info.eventSubId;
                                if (index >= 45)
                                    throw new InvalidDataException("Unknown X3 background crossing.");
                                var backward = ReadBackgroundCrossing(0x03F50C, index);
                                var forward = ReadBackgroundCrossing(0x03F566, index);
                                props.origin = new Vector(info.xpos, info.ypos);
                                props.Orientation = rom[Snes2pc(0x86DFBE) + index] switch
                                {
                                    5 => "Vertical",
                                    8 => "Horizontal",
                                    _ => throw new InvalidDataException("Unknown X3 crossing axis.")
                                };
                                props.BackwardOffset = backward.Offset;
                                props.BackwardMode = backward.Mode;
                                props.ForwardOffset = forward.Offset;
                                props.ForwardMode = forward.Mode;
                                writer.AddEntity("trigger_background_scroll", props);
                                break;
                            }

                            case 0x02 when Type == 0 && info.eventSubId < 7:
                            {
                                int index = info.eventSubId;
                                int maps = (int)Snes2pc(0x86E41A) + 6 * index;
                                props.origin = new Vector(info.xpos, info.ypos);
                                props.TopMap = ReadWord(maps);
                                props.MiddleMap = ReadWord(maps + 2);
                                props.BottomMap = ReadWord(maps + 4);
                                props.CameraRight = ReadWord((int)Snes2pc(0x86E444) + 2 * index) + SCREEN_WIDTH;
                                props.RespawnPoint = (int)(sbyte)rom[Snes2pc(0x86E452) + index];
                                writer.AddEntity("logic_clear_gate", props);
                                break;
                            }

                            case 0x02:
                            case 0x0B: // checkpoint trigger
                            {
                                props.id = (ushort) (info.eventSubId & (info.eventId == 0x0B ? 0x3F : 0x0F));
                                props.origin = new Vector(info.xpos, info.ypos);
                                writer.AddEntity("trigger_checkpoint", props);
                                break;
                            }

                            case 0x05 when Type == 0 && info.eventSubId == 0:
                                // X1 81:FC47 creates airborne object 10 relative to the camera.
                                props.origin = new Vector(info.xpos, info.ypos);
                                writer.AddEntity("logic_sine_faller_spawner", props);
                                break;

                            case 0x0E when Type == 0 && Level == 0:
                                // $80:F63C -> $82:FB2F starts the Intro carrier encounter.
                                props.origin = new Vector(info.xpos, info.ypos);
                                props.targetname = "intro_road_carrier";
                                writer.AddEntity("logic_road_attacker_carrier", props);
                                break;

                            case 0x0F when Type == 0:
                                // X1 80:F641 ->82:FB6D: a recurring Sea Attacker
                                // group emitter, not a camera/palette crossing.
                                props.origin = new Vector(info.xpos, info.ypos);
                                props.ExtendedRise = info.eventSubId != 0;
                                writer.AddEntity("logic_sea_attacker_spawner", props);
                                break;

                            case 0x15: // dynamic change object/enemy tiles (vertical)
                            {
                                props.origin = new Vector(info.xpos, info.ypos);
                                props.prop = "objectTile";
                                props.forward = info.eventSubId & 0xf;
                                props.backward = (info.eventSubId >> 4) & 0xf;
                                props.orientation = "vertical";
                                writer.AddEntity("trigger_change_dynamic_property", props);
                                break;
                            }

                            case 0x16: // dynamic change background tiles tiles (vertical)
                            {
                                props.origin = new Vector(info.xpos, info.ypos);
                                props.prop = "backgroundTile";
                                props.forward = info.eventSubId & 0xf;
                                props.backward = (info.eventSubId >> 4) & 0xf;
                                props.orientation = "vertical";
                                writer.AddEntity("trigger_change_dynamic_property", props);
                                break;
                            }

                            case 0x17: // dynamic change palette (vertical)
                            {
                                props.origin = new Vector(info.xpos, info.ypos);
                                props.prop = "palette";
                                props.forward = info.eventSubId & 0xf;
                                props.backward = (info.eventSubId >> 4) & 0xf;
                                props.orientation = "vertical";
                                writer.AddEntity("trigger_change_dynamic_property", props);
                                break;
                            }

                            case 0x18: // dynamic change object/enemy tiles (horizontal)
                            {
                                props.origin = new Vector(info.xpos, info.ypos);
                                props.prop = "objectTile";
                                props.forward = info.eventSubId & 0xf;
                                props.backward = (info.eventSubId >> 4) & 0xf;
                                props.orientation = "horizontal";
                                writer.AddEntity("trigger_change_dynamic_property", props);
                                break;
                            }

                            case 0x19: // dynamic change background tiles tiles (horizontal)
                            {
                                props.origin = new Vector(info.xpos, info.ypos);
                                props.prop = "backgroundTile";
                                props.forward = info.eventSubId & 0xf;
                                props.backward = (info.eventSubId >> 4) & 0xf;
                                props.orientation = "horizontal";
                                writer.AddEntity("trigger_change_dynamic_property", props);
                                break;
                            }

                            case 0x1A: // dynamic change palette (horizontal)
                            {
                                props.origin = new Vector(info.xpos, info.ypos);
                                props.prop = "palette";
                                props.forward = info.eventSubId & 0xf;
                                props.backward = (info.eventSubId >> 4) & 0xf;
                                props.orientation = "horizontal";
                                writer.AddEntity("trigger_change_dynamic_property", props);
                                break;
                            }
                        }

                        break;

                    case 0x03:
                        props.origin = new Vector(info.xpos, info.ypos);
                        // Native packed bytes belong to the importer, not the authored entity API.
                        if (Type == 1 && info.eventId == 0x2F && info.eventSubId is 0 or 1 or 0x80)
                        {
                            // $03:9790 uses the event as a marker. Approach and
                            // vehicle occupancy are resolved only on admission.
                            if (info.eventSubId == 1)
                            {
                                props.OffsetFromApproach = true;
                                writer.AddEntity("vehicle_rabbit_ride_armor", props);
                            }
                            else
                            {
                                props.StartsMounted = info.eventSubId == 0x80;
                                writer.AddEntity("enemy_rideroid_g", props);
                            }
                            break;
                        }
                        if (Type == 2 && info.eventId == 0x2F && Level is >= 1 and <= 14)
                        {
                            // $03:D6C4 keeps the event column but relocates the deck.
                            int station = (int)Snes2pc(0x06B0BC) + (Level - 1) * 4;
                            props.StationCenter = new Vector(ReadWord(station), ReadWord(station + 2));
                            props.SelectorOffsetX = unchecked((sbyte)rom[Snes2pc(0x06B0F4) + Level - 1]);
                            props.SpawnOnNear = true;
                            props.SpawnOnCameraColumn = true;
                            writer.AddEntity("func_ride_armor_station", props);
                            break;
                        }
                        if (Type == 0 && info.eventId == 0x4D && Level is 2 or 4 or 5 or 8)
                        {
                            var capsule = X1CapsulePlacement.Read(Level,
                                address => rom[Snes2pc(address)], address => ReadWord((int)Snes2pc(address)));
                            props.Game = Type == 0 ? "X1" : "X3";
                            props.Part = capsule.Sequence == "HyperChip" ? "Helmet, Arms, Body, Legs" : capsule.Sequence.Replace("Chip", "");
                            props.Enhanced = capsule.Sequence.EndsWith("Chip", StringComparison.Ordinal);
                            props.HyperChip = capsule.Sequence == "HyperChip";
                            props.origin = capsule.Origin;
                            props.CameraTarget = capsule.CameraTarget;
                            props.RequireStrictX1Dash = Level == 8;
                            writer.AddEntity("func_capsule", props);
                            break;
                        }
                        if (Type == 1 && info.eventId == 0x4D && Level is 1 or 6 or 7 or 8)
                        {
                            var capsule = X2CapsulePlacement.Read(Level,
                                address => rom[Snes2pc(address)], address => ReadWord((int)Snes2pc(address)));
                            props.Game = "X2";
                            props.Part = capsule.Sequence;
                            props.origin = capsule.Origin;
                            props.CameraTarget = capsule.CameraTarget;
                            props.InitialCameraMinimumX = capsule.InitialCameraMinimumX;
                            writer.AddEntity("func_capsule", props);
                            break;
                        }
                        if (Type == 2 && info.eventId == 0x4D && Level is >= 1 and <= 8 or 10)
                        {
                            var capsule = X3CapsulePlacement.Read(Level,
                                address => rom[Snes2pc(address)], address => ReadWord((int)Snes2pc(address)));
                            props.Game = Type == 0 ? "X1" : "X3";
                            props.Part = capsule.Sequence == "HyperChip" ? "Helmet, Arms, Body, Legs" : capsule.Sequence.Replace("Chip", "");
                            props.Enhanced = capsule.Sequence.EndsWith("Chip", StringComparison.Ordinal);
                            props.HyperChip = capsule.Sequence == "HyperChip";
                            props.origin = capsule.Origin;
                            props.CameraTarget = capsule.CameraTarget;
                            writer.AddEntity("func_capsule", props);
                            break;
                        }
                        if (Type == 0 && Level == 0 && info.eventId == 0x22 && info.eventSubId < 2)
                        {
                            ExportBeeBlader(new Vector(info.xpos, info.ypos), info.eventSubId);
                            break;
                        }
                        if (Type == 0 && Level == 6 && info.eventId == 3)
                        {
                            writer.AddEntity("miniboss_thunder_slimer", props);
                            break;
                        }
                        if (Type == 0 && info.eventId == 0x29)
                        {
                            props.KillOnOffscreen = (info.eventSubId & 0x80) == 0;
                            props.SpawnOnlyOnDirection = (info.eventSubId & 0x80) != 0 ? "BOTH" : "RIGHT, BOTH_VERTICAL";
                            writer.AddEntity("enemy_gunvolt", props);
                            break;
                        }
                        if (Type == 0 && info.eventId is 0x0B or 0x51)
                        {
                            props.SpawnOnNear = true;
                            props.SpawnOnCameraColumn = true;
                            props.Respawnable = true;
                            writer.AddEntity(info.eventId == 0x0B ? "enemy_axe_max" : "enemy_raybit", props);
                            break;
                        }
                        if (Type == 1 && info.eventId == 0x09)
                        {
                            props.FacesRight = (info.eventSubId & 0x40) != 0;
                            props.WaitForProximity = (info.eventSubId & 15) != 0;
                            writer.AddEntity("enemy_scriver", props);
                            break;
                        }
                        if (Type == 1 && info.eventId == 0x5B && (info.eventSubId & 15) == 0)
                        {
                            props.FacesRight = (info.eventSubId & 0x40) != 0;
                            writer.AddEntity("enemy_aclanda", props);
                            break;
                        }
                        if (Type == 1 && XSharp.Engine.Levels.NativeBreakableCatalog.TryGetX2(info.eventId, out _))
                        {
                            foreach (var property in XSharp.Engine.Levels.NativeBreakableCatalog.GetX2Properties(info.eventId, info.eventSubId))
                                ((IDictionary<string, object>)props)[property.Key] = XSharp.Engine.Levels.NativeBreakableCatalog.PropertyValue(property.Value);
                            writer.AddEntity("func_breakable", props);
                            break;
                        }
                        props.id = info.eventId;
                        props.subid = info.eventSubId;
                        bool drivesSnow = Type == 2 && Level == 2 && info.eventId == 0x24;
                        if (drivesSnow) props.targetname = "buffalo_turbine";
                        var actor = writer.AddEntity("original_object", (object)props);
                        if (drivesSnow)
                        {
                            // $07:E26F sets the latch tested by $03:C21D and $03:C2E7.
                            actor.Outputs = [new {
                                id = new Guid("65f2b9b2-3d82-4572-ba26-338065f3fbb4"),
                                output = "OnKilled", target = "buffalo_snow", input = "StopSnowfall", delay = 0.0
                            }];
                        }
                        break;
                }
            }
        }
    }
}
