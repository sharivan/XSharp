using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private SessionContext? PlayerInventory => GameManager?.Context;
    private bool SubTankTransferActive => PlayerInventory?.ActiveSubTank != null || PlayerInventory?.NativeX1Reserves?.Bank.Selected is >= 0;

    // Full-health pickups select the first owned slot with space. Excess never carries over.
    internal bool TryStoreSubTankHealth(int units, out bool full)
    {
        full = false;
        if (Player is not { Alive: true, Dying: false } || Player.Health != HealthCapacity ||
            PlayerInventory is not { } campaign)
            return false;

        if (PauseMenu?.SourceGame == OriginalGame.X1 && campaign.NativeX1Reserves != null)
            return TryStoreNativeX1ReserveHealth(units, out full);

        string? id = campaign.OrderedSubTanks().FirstOrDefault(id =>
            campaign.GetSubTankEnergy(id) < SessionContext.SubTankCapacity);
        if (id == null)
            return false;

        PlayCollectionSound(CollectionAudioAction.SubTankFill);
        int stored = System.Math.Min(campaign.GetSubTankEnergy(id) + units, SessionContext.SubTankCapacity);
        campaign.SubTankEnergy[id] = stored;
        full = stored == SessionContext.SubTankCapacity;
        if (full)
            PlayCollectionSound(CollectionAudioAction.SubTankFull);
        return true;
    }

    /// <summary>Begins transferring the selected reserve while the simulation stays paused.</summary>
    public bool TryUseSubTank(string? id)
    {
        if (!Paused || Freezing || id == null || Player is not { Alive: true, Dying: false } ||
            Player.Health >= HealthCapacity || PlayerInventory is not { ActiveSubTank: null } campaign ||
            SubTankTransferActive)
            return false;

        if (PauseMenu?.SourceGame == OriginalGame.X1)
        {
            if (!campaign.SubTanks.Contains(id))
                return false;
            GetNativeX1ReserveBank();
            int slot = campaign.NativeX1Reserves.SlotIds.IndexOf(id);
            return slot >= 0 && BeginNativeX1Reserve(slot);
        }
        if (!campaign.SubTanks.Contains(id))
            return false;
        int units = campaign.GetSubTankEnergy(id);
        if (units == 0)
            return false;

        bool full = units == SessionContext.SubTankCapacity;
        var game = PauseMenu?.SourceGame ?? CurrentGame;
        int steps = full && game != OriginalGame.X1 ? 2 * units : units;
        campaign.SubTankEnergy[id] = units;
        var transfer = new SubTankTransfer(id, game, full, steps, 0);
        campaign.ActiveSubTank = transfer with
        {
            TicksUntilStep = transfer.Cadence
        };
        return true;
    }

    private void AdvanceSubTankTransfer(SessionContext campaign, SubTankTransfer transfer)
    {
        if (transfer.TicksUntilStep > 1)
        {
            campaign.ActiveSubTank = transfer with
            {
                TicksUntilStep = transfer.TicksUntilStep - 1
            };
            return;
        }

        if (PauseMenu?.SourceGame is OriginalGame.X2 or OriginalGame.X3)
            PlayNativeSound(transfer.Game, 0x15, "Native reserve health tick", "Common", channelIndex: 0);
        else
            PlayCollectionSound(CollectionAudioAction.HealthFill);
        Player.Health = FixedSingle.Min(HealthCapacity, Player.Health + transfer.HealthPerStep);
        int remaining = transfer.Remaining - 1;
        if (transfer.Game == OriginalGame.X1 || !transfer.Full || (remaining & 1) != 0)
            campaign.SubTankEnergy[transfer.TankId]--;

        if (remaining > 0)
            campaign.ActiveSubTank = transfer with
            {
                Remaining = remaining,
                TicksUntilStep = transfer.Cadence
            };
        else
        {
            CompactSubTanks(campaign, transfer);
            campaign.ActiveSubTank = null;
        }
    }

    private static void CompactSubTanks(SessionContext campaign, SubTankTransfer transfer)
    {
        var slots = campaign.OrderedSubTanks().ToList();
        if (transfer.Game == OriginalGame.X1)
        {
            // X1 moves the consecutive nonempty tail into the selected slot and stops at a gap.
            for (int i = slots.IndexOf(transfer.TankId) + 1; i < slots.Count; i++)
            {
                int energy = campaign.GetSubTankEnergy(slots[i]);
                if (energy == 0)
                    break;
                campaign.SubTankEnergy[slots[i - 1]] = energy;
                campaign.SubTankEnergy[slots[i]] = 0;
            }
        }
        else
        {
            // X2 and X3 pool the remaining units and refill all owned slots from the start.
            int remaining = slots.Sum(campaign.GetSubTankEnergy);
            foreach (string id in slots)
            {
                int energy = System.Math.Min(remaining, SessionContext.SubTankCapacity);
                campaign.SubTankEnergy[id] = energy;
                remaining -= energy;
            }
        }
    }
}
