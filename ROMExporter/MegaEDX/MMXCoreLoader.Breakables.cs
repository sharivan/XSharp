using System.Security.Cryptography;
using System.Text;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Exporter.MegaEDX;

public partial class MMXCoreLoader
{
    // X3 03:C7B3. Multiple approach markers reference the same group.
    private void ExportTerrainGroups()
    {
        foreach (var group in eventTable.SelectMany(block => block)
                     .Where(e => e.type == 2 && e.eventId == 12).Select(e => e.eventSubId).Distinct())
        {
            if (Level == 4 && group == 3) continue; // x3_current.py wires motors to current fields.
            if (group >= 8) throw new InvalidDataException("Invalid X3 terrain group.");
            int table = (int)Snes2pc(0x06E02B) + group;
            int actor = rom[table];
            int first = rom[table + 16];
            for (int n = rom[table + 8] - 1; n >= 0; n--)
                ExportTerrainBlock(first + n, actor);
        }
    }

    private Box TerrainBox(int pointer)
    {
        int pc = (int)Snes2pc(0x060000 | pointer);
        int x = (sbyte)rom[pc], y = (sbyte)rom[pc + 1], w = rom[pc + 2], h = rom[pc + 3];
        return new Box(Vector.NULL_VECTOR, (x - w, y - h), (x + w, y + h));
    }

    private void ExportTerrainBlock(int index, int actor)
    {
        int record = (int)Snes2pc(0x06BE51) + index * 16;
        var origin = new Vector(ReadWord(record), ReadWord(record + 2));
        int primary = ReadWord(record + 4), secondary = ReadWord(record + 14);
        int stats = (int)Snes2pc(0x06E28E) + 5 * (actor - 1);
        string name = $"terrain_{index}";
        var props = new System.Dynamic.ExpandoObject();
        dynamic block = props;
        block.origin = origin;
        block.targetname = name;
        block.Bounds = TerrainBox(primary == 0 ? secondary : primary);
        block.StartingHealth = rom[stats + 3];
        block.RejectedWeapons = "Reflect";
        block.KillOnOffscreen = false;
        block.ReplaceMapOnBreak = false;
        // 07:BA27 checks the primary area first and switches to row 0F for the second.
        const string fragile = "buster:normal=3;buster:semi_charged=5;buster:charged=8;buster:dash=5;tornado_fang=1;ride_armor:punch=16;ride_armor:dash_punch=32";
        if (primary == 0)
        {
            block.AcceptedWeapons = "buster,tornado_fang,ride_armor";
            block.WeaponDamage = fragile;
        }
        else if (rom[stats + 4] == 12)
        {
            block.AcceptedWeapons = "ride_armor";
            block.WeaponDamage = "ride_armor=16";
        }
        else
        {
            block.AcceptedWeapons = "tornado_fang,ride_armor";
            block.WeaponDamage = "tornado_fang:normal=2;tornado_fang:charged=4;ride_armor:punch=16;ride_armor:dash_punch=32";
            if (secondary != 0)
            {
                block.SecondaryBounds = TerrainBox(secondary);
                block.SecondaryDamage = fragile;
            }
        }
        string target = name + "_patch";
        var id = new Guid(SHA256.HashData(Encoding.UTF8.GetBytes($"X3/{Level}/{target}")).AsSpan(0, 16));
        writer.AddEntity("func_breakable", props).Outputs =
            [new { id, output = "OnBreak", target, input = "Apply", delay = 4.0 / 60 }];
        writer.AddEntity("env_map_patch", new { origin, targetname = target, MapReplacements = TerrainWrites(record) });
    }

    // 02:C411. A run references map IDs relative to the beginning of the patch.
    private string TerrainWrites(int record)
    {
        int table = (int)Snes2pc(0x05E739);
        int patch = (int)Snes2pc(0x050000 | ReadWord(table + ReadWord(table + 2 * Level) + 2 * rom[record + 10]));
        if (rom[patch] != 1) throw new InvalidDataException("Expected an X3 foreground patch.");
        var writes = new List<string>();
        for (int run = patch + 1; (rom[run] & 127) != 0; run += 7)
        {
            int x = (short)ReadWord(record + 6) + (short)ReadWord(run + 1);
            int y = (short)ReadWord(record + 8) + (short)ReadWord(run + 3);
            int data = patch + ReadWord(run + 5);
            int count = (rom[run] & 127) >> 1;
            for (int i = 0; i < count; i++)
            {
                writes.Add($"{x},{y},{ReadWord(data + i * 2)}");
                if ((rom[run] & 1) == 0) x += 16;
                else y += 16;
            }
        }
        return string.Join(";", writes);
    }
}
