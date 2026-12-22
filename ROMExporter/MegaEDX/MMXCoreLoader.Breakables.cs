using System.Security.Cryptography;
using System.Text;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Exporter.MegaEDX;

public partial class MMXCoreLoader
{
    // X3 03:C7B3. Multiple approach markers reference the same group.
    private Dictionary<int, string> ExportTerrainMembers()
    {
        var groups = new Dictionary<int, string>();
        foreach (var entrances in eventTable.SelectMany(block => block)
                     .Where(e => e.type == 2 && e.eventId == 12).GroupBy(e => e.eventSubId))
        {
            int group = entrances.Key;
            if (group >= 8) throw new InvalidDataException("Invalid X3 terrain group.");
            int table = (int)Snes2pc(0x06E02B) + group;
            int actor = rom[table];
            int first = rom[table + 16];
            var members = new List<string>();
            for (int n = rom[table + 8] - 1; n >= 0; n--)
                members.Add(ExportTerrainBlock(first + n, actor));
            groups.Add(group, string.Join(",", members));
        }
        // 07:BA8B restarts one shared vertical shake timer, even for simultaneous hits.
        if (groups.Count > 0)
        {
            int shake = (int)Snes2pc(0x07BA8B);
            writer.AddEntity("env_shake", new { targetname = "terrain_shake", Duration = (int)rom[shake + 1],
                Amplitude = new Vector(0, rom[shake + 3]), Period = (int)rom[shake + 5] });
        }
        return groups;
    }

    private Box TerrainBox(int pointer)
    {
        int pc = (int)Snes2pc(0x060000 | pointer);
        int x = (sbyte)rom[pc], y = (sbyte)rom[pc + 1], w = rom[pc + 2], h = rom[pc + 3];
        return new Box(Vector.NULL_VECTOR, (x - w, y - h), (x + w, y + h));
    }

    private string ExportTerrainBlock(int index, int actor)
    {
        int record = (int)Snes2pc(0x06BE51) + index * 16;
        var origin = new Vector(ReadWord(record), ReadWord(record + 2));
        int primary = ReadWord(record + 4), secondary = ReadWord(record + 14);
        int stats = (int)Snes2pc(0x06E28E) + 5 * (actor - 1);
        string name = (Level, index) switch
        {
            (4, 17) => "upper_current_motor",
            (4, 18) => "lower_current_motor",
            _ => $"terrain_{index}"
        };
        var props = new System.Dynamic.ExpandoObject();
        dynamic block = props;
        block.origin = origin;
        block.targetname = name;
        block.Bounds = TerrainBox(primary == 0 ? secondary : primary);
        block.StartingHealth = rom[stats + 3];
        block.RejectedWeapons = "Reflect";
        block.KillOnOffscreen = false;
        block.SpawnWithGroup = true;
        int mask = ReadWord(record + 12);
        if (mask == 0 || (mask & (mask - 1)) != 0)
            throw new InvalidDataException($"Invalid terrain destruction mask for {name}.");
        block.DestructionMask = mask;
        block.ReplaceMapOnBreak = false;
        block.ExplosionOffsets = TerrainExplosions(rom[record + 11]);
        // 07:BA27 checks the primary area first and switches to row 0F for the second.
        var policy = TerrainDamage(primary == 0 ? 15 : rom[stats + 4]);
        block.AcceptedWeapons = string.Join(",", policy.Keys);
        block.WeaponDamage = string.Join(";", policy.Select(pair => $"{pair.Key}={pair.Value}"));
        if (primary != 0 && secondary != 0)
        {
            block.SecondaryBounds = TerrainBox(secondary);
            block.SecondaryDamage = string.Join(";", TerrainDamage(15).Select(pair => $"{pair.Key}={pair.Value}"));
        }
        string target = name + "_patch";
        var id = new Guid(SHA256.HashData(Encoding.UTF8.GetBytes($"X3/{Level}/{target}")).AsSpan(0, 16));
        var restoreId = new Guid(SHA256.HashData(Encoding.UTF8.GetBytes($"X3/{Level}/{target}/restore")).AsSpan(0, 16));
        var shakeId = new Guid(SHA256.HashData(Encoding.UTF8.GetBytes($"X3/{Level}/{target}/shake")).AsSpan(0, 16));
        writer.AddEntity("func_breakable", props).Outputs =
        [
            new { id, output = "OnBreak", target, input = "Apply", delay = 4.0 / 60 },
            new { id = restoreId, output = "OnRestoreBroken", target, input = "Apply", delay = 0.0 },
            new { id = shakeId, output = "OnBreakEffects", target = "terrain_shake", input = "StartShake", delay = 0.0 }
        ];
        writer.AddEntity("env_map_patch", new { origin, targetname = target, MapReplacements = TerrainWrites(record) });
        return name;
    }

    // 07:BAAA indexes signed pixel pairs. The zero word terminates the list.
    private string TerrainExplosions(byte selector)
    {
        int end = (int)Snes2pc(0x06BE51);
        var points = new List<string>();
        for (int pos = (int)Snes2pc(0x06BE09) + (selector & 0x7F); pos + 1 < end; pos += 2)
        {
            if (ReadWord(pos) == 0) return string.Join(";", points);
            points.Add($"{(sbyte)rom[pos]},{(sbyte)rom[pos + 1]}");
        }
        throw new InvalidDataException("Unterminated terrain explosion list.");
    }

    // 06:E4A5 contains row offsets. A zero absorbs a hit without damaging
    // the block. Only 80 is omitted so RejectedWeapons handles reflection.
    private Dictionary<string, byte> TerrainDamage(int row)
    {
        int table = (int)Snes2pc(0x06E4A5);
        int start = table + ReadWord(table + 2 * row);
        var rules = new Dictionary<string, byte>();
        void Attack(int column, string key)
        {
            byte damage = rom[start + column];
            if (damage != 0x80) rules.Add(key, damage);
        }
        Attack(0, "buster:normal");
        Attack(1, "buster:semi_charged");
        Attack(2, "z_saber:melee");
        Attack(3, "buster:charged");
        Attack(4, "z_saber:beam");
        Attack(5, "z_saber:beam:attached");
        Attack(6, "buster:dash");
        Attack(9, "triad_thunder:normal");
        Attack(12, "gravity_well:normal");
        Attack(13, "frost_shield:normal");
        Attack(14, "tornado_fang:normal");
        Attack(15, "triad_thunder:charged:ground");
        Attack(18, "triad_thunder:charged");
        Attack(21, "gravity_well:charged");
        Attack(22, "frost_shield:charged");
        Attack(23, "tornado_fang:charged");
        Attack(25, "ride_armor:punch");
        Attack(26, "ride_armor:dash_punch");
        Attack(27, "triad_thunder:normal:arc");
        Attack(29, "buster:super_charged");
        Attack(31, "buster:cross");
        Attack(32, "buster:cross:second");
        Attack(34, "ride_armor:drill");
        Attack(35, "ride_armor:hawk");
        Attack(36, "ride_armor:frog");
        return rules;
    }

    // 02:C411. A run references map IDs relative to the beginning of the patch.
    private string TerrainWrites(int record)
    {
        int table = (int)Snes2pc(0x05E739);
        int patch = (int)Snes2pc(0x050000 | ReadWord(table + ReadWord(table + 2 * Level) + 2 * rom[record + 10]));
        return ForegroundWrites(patch, (short)ReadWord(record + 6), (short)ReadWord(record + 8));
    }

    // X1 Intro type 00/09. Single sections select one patch. Joined
    // sections choose again at release, after neighboring edits can run.
    private void ExportHighwayCollapse(Vector origin, int form)
    {
        string section = form switch
        {
            0 => "LowerLeft", 1 => "UpperLeft", 2 => "UpperRight",
            3 => "Center", 4 => "RightEnd", 5 => "LeftEnd",
            _ => throw new InvalidDataException("Unknown highway section.")
        };
        int x = origin.X.Floor(), y = origin.Y.Floor();
        string source = $"intro_road_{x}_{y}";
        var piece = writer.AddEntity("func_collapsing_road", new
        {
            origin, targetname = source, Section = section, SpawnOnNear = true,
            SpawnOnCameraColumn = true, Respawnable = false
        });
        int left = x - (form switch { 3 => 64, 4 => 96, _ => 32 });
        int top = y - (form < 3 ? 32 : 34);
        int table = (int)Snes2pc(0x04B8A2);
        int choices = (int)Snes2pc(0x06DA39);
        piece.Outputs = form switch
        {
            < 3 => [Patch("Single", form)],
            3 => [Patch("Open", 3), Patch("Right", 4), Patch("Left", 7), Patch("Both", 8)],
            4 => [Patch("Open", 3), Patch("Left", 7), Patch("LeftPair", 9)],
            _ => [Patch("Open", 3), Patch("Right", 4), Patch("RightPair", 6)]
        };

        object Patch(string variant, int selector)
        {
            int number = rom[choices + selector];
            int patch = (int)Snes2pc(0x040000 | ReadWord(table + rom[table] + 2 * number));
            string target = $"{source}_{variant}";
            var id = new Guid(SHA256.HashData(Encoding.UTF8.GetBytes($"X1/{Level}/{target}")).AsSpan(0, 16));
            writer.AddEntity("env_map_patch", new
            {
                origin = new Vector(left, top) - XSharp.Engine.Consts.WORLD_OFFSET,
                targetname = target, Variant = variant, MapReplacements = ForegroundWrites(patch, 0, 0)
            });
            return new { id, output = "OnCollapse", target, input = "ApplyVariant", once = true };
        }
    }

    private void ExportBeeBlader(Vector origin, int index)
    {
        // $82:BB10 doubles the placement index for $82:E5DA. The falling
        // section is anchored to the road even when recoil moves the ship.
        int centers = (int)Snes2pc(0x06DA31) + index * 2;
        int x = ReadWord(centers), y = ReadWord(centers + 4);
        int table = (int)Snes2pc(0x04B8A2);
        string name = $"intro_bee_blader_{index + 1}";
        var actor = writer.AddEntity("enemy_bee_blader", new
        {
            origin, targetname = name, DeckCenterX = x, DeckSurfaceY = y - 24,
            SpawnOnNear = true, SpawnOnCameraColumn = true, Respawnable = false
        });
        actor.Outputs =
        [
            Patch(0, "OnDeckBreak", "_deck", x - 128, y - 40),
            Patch(1, "OnDeckLand", "_landing", x - 112, 592),
            // $82:BB50. Unspent recoil offsets this fully recoiled position at runtime.
            Patch(2, "OnWreckSettle", "_wreck", origin.X.Floor() - 96 - 68, 544)
        ];

        object Patch(int number, string output, string suffix, int left, int top)
        {
            int patch = (int)Snes2pc(0x040000 | ReadWord(table + rom[table] + 2 * number));
            string target = name + suffix;
            var id = new Guid(SHA256.HashData(Encoding.UTF8.GetBytes($"X1/{Level}/{target}")).AsSpan(0, 16));
            writer.AddEntity("env_map_patch", new
            {
                origin = new Vector(left, top) - XSharp.Engine.Consts.WORLD_OFFSET,
                targetname = target, MapReplacements = ForegroundWrites(patch, 0, 0)
            });
            return new { id, output, target, input = number == 2 ? "ApplyWithXOffset" : "Apply", once = true };
        }
    }

    // $84:8011 (X1) and $02:C411 (X3) share the same run encoding.
    private string ForegroundWrites(int patch, int offsetX, int offsetY) =>
        string.Join(";", ForegroundCells(patch, offsetX, offsetY).Select(cell => $"{cell.X},{cell.Y},{cell.Map}"));

    private IEnumerable<(int X, int Y, int Map)> ForegroundCells(int patch, int offsetX, int offsetY)
    {
        if (rom[patch] != 1) throw new InvalidDataException("Expected a foreground patch.");
        for (int run = patch + 1; (rom[run] & 127) != 0; run += 7)
        {
            int x = offsetX + (short)ReadWord(run + 1);
            int y = offsetY + (short)ReadWord(run + 3);
            int data = patch + ReadWord(run + 5);
            int count = (rom[run] & 127) >> 1;
            for (int i = 0; i < count; i++)
            {
                yield return (x, y, ReadWord(data + i * 2));
                if ((rom[run] & 1) == 0) x += 16;
                else y += 16;
            }
        }
    }
}
