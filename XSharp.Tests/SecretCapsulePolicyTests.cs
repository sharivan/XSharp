using System.Text.Json;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed class SecretCapsulePolicyTests
{
    [Theory]
    [InlineData(OriginalGame.X1)]
    [InlineData(OriginalGame.X2)]
    public void SemanticAdmissionMatchesOriginalInstructionsAndInventoryFlags(OriginalGame game)
    {
        var source = new NativeAdmission(game);
        var random = new Random(0xCA86);
        for (int i = 0; i < 4000; i++)
        {
            int armor = i % 3 == 0 ? 15 : random.Next(16), hearts = i % 3 == 0 ? 8 : random.Next(9);
            int tanks = i % 3 == 0 ? 4 : random.Next(5), visits = random.Next(6);
            bool bosses = i % 2 == 0, owned = i % 31 == 0;
            byte health = (byte)(i % 3 == 0 ? 32 : random.Next(256));
            var inventory = new SecretCapsuleInventory((ArmorParts)armor, hearts, tanks, bosses);
            var native = source.Run(inventory, visits, owned, health);
            ArmorCapsuleAdmission actual;
            if (game == OriginalGame.X1)
            {
                var result = SecretCapsulePolicy.VisitHadouken(visits, owned, inventory, health & 127);
                Assert.Equal(native.Visits, result.Visits);
                actual = result.Admission;
            }
            else actual = SecretCapsulePolicy.InspectShoryuken(owned, inventory, health & 127);
            Assert.Equal(native.Accepted, actual == ArmorCapsuleAdmission.Available);
            Assert.Equal(owned, actual == ArmorCapsuleAdmission.AlreadyAcquired);
        }
    }

    [Fact]
    public void FailedVisitsCountAndSaturateButOwnershipFreezesTheCounter()
    {
        var missing = new SecretCapsuleInventory();
        int visits = 0;
        for (int i = 0; i < 12; i++)
        {
            var result = SecretCapsulePolicy.VisitHadouken(visits, false, missing, 1);
            visits = result.Visits;
            Assert.Equal(System.Math.Min(i + 1, 5), visits);
            Assert.Equal(ArmorCapsuleAdmission.RequirementsNotMet, result.Admission);
        }
        var complete = new SecretCapsuleInventory((ArmorParts)15, 8, 4, true);
        Assert.Equal(ArmorCapsuleAdmission.Available, SecretCapsulePolicy.VisitHadouken(visits, false, complete, 32).Admission);
        Assert.Equal(2, SecretCapsulePolicy.VisitHadouken(2, true, complete, 32).Visits);
        Assert.Throws<ArgumentOutOfRangeException>(() => SecretCapsulePolicy.VisitHadouken(6, false, complete, 32));
        Assert.Equal(ArmorCapsuleAdmission.Available, SecretCapsulePolicy.InspectShoryuken(false, complete with { AllMavericksDefeated = false }, 32));
    }

    /// <summary>Small M8/X8 oracle executing the retained admission code and
    /// native lookup bytes. Unknown opcodes fail; no second C# gate algorithm.</summary>
    private sealed class NativeAdmission
    {
        private readonly Dictionary<int, byte> rom = new();
        private readonly byte[] ram = new byte[65536];
        private readonly bool x2;
        private readonly int bank;
        internal NativeAdmission(OriginalGame game)
        {
            x2 = game == OriginalGame.X2; bank = x2 ? 0x290000 : 0x870000;
            using var document = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures/Armor/secret-techniques-source.json")));
            foreach (var block in document.RootElement.GetProperty("games").EnumerateArray()
                .Single(g => g.GetProperty("game").GetString() == game.ToString()).GetProperty("source").EnumerateArray())
            {
                int address = Convert.ToInt32(block.GetProperty("address").GetString(), 16);
                byte[] bytes = Convert.FromHexString(block.GetProperty("bytes").GetString()!);
                for (int j = 0; j < bytes.Length; j++) rom[address + j] = bytes[j];
            }
        }
        internal (bool Accepted, int Visits) Run(SecretCapsuleInventory inventory, int visits, bool owned, byte health)
        {
            Array.Clear(ram);
            // Native armor order is helmet/arms/body/legs, unlike the engine enum.
            int armor = (inventory.Armor.HasFlag(ArmorParts.Helmet) ? 1 : 0) |
                (inventory.Armor.HasFlag(ArmorParts.Arms) ? 2 : 0) |
                (inventory.Armor.HasFlag(ArmorParts.Body) ? 4 : 0) |
                (inventory.Armor.HasFlag(ArmorParts.Legs) ? 8 : 0);
            ram[x2 ? 0x1FD0 : 0x1F99] = (byte)(armor | ((1 << inventory.SubTanks) - 1) << 4);
            ram[x2 ? 0x1FD3 : 0x1F9C] = (byte)((1 << inventory.HeartTanks) - 1);
            ram[x2 ? 0x1FB1 : 0x1F7E] = (byte)((owned ? 128 : 0) | (x2 ? 0 : visits));
            ram[x2 ? 0x1FAD : 0x1F7A] = x2 ? (byte)11 : (byte)3;
            ram[0x1F7C] = inventory.AllMavericksDefeated ? (byte)64 : (byte)0;
            ram[x2 ? 0x9FF : 0xBCF] = health;
            int pc = bank | (x2 ? 0x930B : 0xCA86), a = 0, x = 0, y = 0;
            bool z = false, n = false, c = false, v = false;
            byte Fetch() => rom[pc++];
            int Word() => Fetch() | Fetch() << 8;
            byte Read(int address) => address < 0x8000 ? ram[address] : rom[bank | address];
            void NZ(int value) { z = (value & 255) == 0; n = (value & 128) != 0; }
            void Compare(int value, int other) { c = value >= other; NZ(value - other); }
            void Branch(bool take) { sbyte displacement = (sbyte)Fetch(); if (take) pc += displacement; }
            for (int budget = 0; budget < 100; budget++)
            {
                if (pc == (bank | (x2 ? 0x933C : 0xCAC8))) return (true, ram[0x1F7E] & 127);
                if (pc == (bank | (x2 ? 0x9338 : 0xCAC4))) return (false, x2 ? visits : ram[0x1F7E] & 127);
                switch (Fetch())
                {
                    case 0xAE: x = Read(Word()); NZ(x); break;
                    case 0xBC: y = Read((Word() + x) & 65535); NZ(y); break;
                    case 0xAD: a = Read(Word()); NZ(a); break;
                    case 0xB9: a = Read((Word() + y) & 65535); NZ(a); break;
                    case 0xA9: a = Fetch(); NZ(a); break;
                    case 0x8D: ram[Word()] = (byte)a; break;
                    case 0x1A: a = (a + 1) & 255; NZ(a); break;
                    case 0xE0: Compare(x, Fetch()); break;
                    case 0xC9: Compare(a, Fetch()); break;
                    case 0x2D: a &= Read(Word()); NZ(a); break;
                    case 0x29: a &= Fetch(); NZ(a); break;
                    case 0x2C: byte value = Read(Word()); z = (a & value) == 0; v = (value & 64) != 0; n = (value & 128) != 0; break;
                    case 0xD0: Branch(!z); break;
                    case 0xF0: Branch(z); break;
                    case 0x30: Branch(n); break;
                    case 0x90: Branch(!c); break;
                    case 0x50: Branch(!v); break;
                    case 0x80: Branch(true); break;
                    default: throw new InvalidDataException($"Unreviewed capsule opcode at{pc - 1:X6}.");
                }
            }
            throw new InvalidDataException("Capsule admission exceeded its instruction budget.");
        }
    }
}
