using static XSharp.Gameplay.X2.X2ItemSlotWork;

namespace XSharp.Gameplay.X2;

/// <summary>Writes to the seven CPU-owned $6003 + 4*i HUD flags before the next redraw.</summary>
public enum X2HeartHudChange : byte { None, Toggle, Restore }

public readonly partial record struct X2PlacedHeartWork
{
    public void UpdateHudFlags(Span<byte> flags)
    {
        if (flags.Length != 7)
            throw new ArgumentException("Expected seven X2 HUD flags.", nameof(flags));
        if (HudChange == X2HeartHudChange.Toggle)
            for (int i = 0; i < flags.Length; i++) flags[i] ^= 4;
        else if (HudChange == X2HeartHudChange.Restore)
            flags.Fill(0x34);
    }

    // $01:E463 after the initial award. The held item scanner enters
    // $CFFB directly, preserving +$22..25 instead of copying the origin.
    private static X2PlacedHeartWork ContinueGrant(Span<byte> item, X2HeartInventory inventory,
        ushort cameraX, ushort cameraY)
    {
        if (item[1] != 2 || item[2] != 6 || item[3] is not (2 or 4 or 6) || item[40] != 0)
            throw new NotSupportedException("Expected a held X2 heart grant.");
        item[14] &= 0x7F;
        bool outsideX = unchecked((ushort)(Word(item, 5) - cameraX + 64)) >= 384;
        if (outsideX || unchecked((ushort)(Word(item, 8) - cameraY + 64)) >= 352)
        {
            Release(item);
            return new(outsideX ? 1008 : 1156, null, inventory.Owned)
            {
                HeldOnEntry = true, PausesActors = true, ReleasePlacement = true
            };
        }

        int clocks = 76 + 474 + 22 + 246 + 76 + 76;
        var hud = X2HeartHudChange.None;
        X2HeartInventory? award = null;
        bool held = true;
        switch (item[3])
        {
            case 2: // $E4BD
                clocks += 44 + 22;
                if (--item[39] == 0)
                {
                    item[3] = 4;
                    item[39] = 2;
                    clocks += 86;
                }
                break;

            case 4: // $E4CA. The first point can already reach capacity.
                hud = X2HeartHudChange.Toggle;
                if ((inventory.Health & 127) == 0)
                {
                    item[3] = 6;
                    clocks += 32 + 16 + 22 + 16 + 30;
                }
                else
                {
                    clocks += 32 + 16 + 16 + 44 + 22;
                    if (--item[38] == 0)
                    {
                        item[38] = 4;
                        int capacity = inventory.Capacity + 1;
                        if (capacity >= 32)
                        {
                            item[3] = 6;
                            capacity = 32;
                            clocks += 56;
                        }
                        award = inventory with
                        {
                            Health = (byte)((inventory.Health + 1) | 128),
                            Capacity = (byte)capacity
                        };
                        clocks += 874;
                        if (--item[39] == 0)
                        {
                            item[3] = 6;
                            clocks += 40;
                        }
                    }
                }
                // $E52C XORs bit two in each of seven entries.
                clocks += 22 + 16 + 7 * 164 - 6;
                break;

            case 6: // $E502 opens the gates before the late player call.
                held = false;
                hud = X2HeartHudChange.Restore;
                item[1] = 4;
                item[0] &= 127;
                clocks += 7 * 32 + 16 + 30 + 16 + 44 + 352 + 22;
                clocks += 16 + 7 * 132 - 6;
                break;
        }

        return new(X2MainActorWorkPlanner.LongHandler(clocks + 44), null, inventory.Owned)
        {
            HeldOnEntry = true, PausesActors = held, HudChange = hud, Award = award
        };
    }
}
