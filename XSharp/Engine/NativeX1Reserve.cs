using System.Collections.Immutable;
using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Menus;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private NativeX1ReserveContext nativeX1ReserveContext;
    private X1ReserveBank nativeX1ReserveBank;
    private X1ReserveBank GetNativeX1ReserveBank()
    {
        if (PlayerInventory is not { } campaign)
            return null;
        if (campaign.NativeX1Reserves == null)
        {
            var ids = campaign.OrderedSubTanks().Take(4).ToList();
            var initial = new X1ReserveBank();
            for (int slot = 0; slot < 4; slot++)
            {
                if (slot < ids.Count)
                    initial.SetRaw(slot, 128 | campaign.GetSubTankEnergy(ids[slot]));
                else
                {
                    string id = "@native-x1-reserve/" + slot;
                    while (ids.Contains(id) || campaign.SubTanks.Contains(id))
                        id += "_";
                    ids.Add(id);
                }
            }
            initial.OpenMenu();
            campaign.NativeX1Reserves = new(ids.ToImmutableArray(), initial.Snapshot);
        }
        campaign.NativeX1Reserves = campaign.NativeX1Reserves.Synchronize(campaign);
        if (!ReferenceEquals(nativeX1ReserveContext, campaign.NativeX1Reserves))
        {
            nativeX1ReserveContext = campaign.NativeX1Reserves;
            nativeX1ReserveBank = new();
            nativeX1ReserveBank.Restore(nativeX1ReserveContext.Bank);
        }
        return nativeX1ReserveBank;
    }
    private void SaveNativeX1ReserveBank()
    {
        var campaign = PlayerInventory;
        for (int slot = 0; slot < 4; slot++)
        {
            string id = nativeX1ReserveContext.SlotIds[slot];
            int raw = nativeX1ReserveBank.Raw(slot);
            if ((raw & 128) != 0)
            {
                campaign.SubTanks.Add(id);
                campaign.SubTankEnergy[id] = System.Math.Min(14, raw & 15);
            }
            else
            {
                campaign.SubTanks.Remove(id);
                campaign.SubTankEnergy.Remove(id);
            }
        }
        campaign.NormalizeSubTanks();
        campaign.NativeX1Reserves = nativeX1ReserveContext = nativeX1ReserveContext with
        {
            Bank = nativeX1ReserveBank.Snapshot
        };
    }
    private void OpenNativeX1ReserveMenu()
    {
        if (PauseMenu?.SourceGame != OriginalGame.X1 || GetNativeX1ReserveBank() is not { } bank)
            return;
        bank.OpenMenu();
        SaveNativeX1ReserveBank();
    }
    private bool BeginNativeX1Reserve(int slot)
    {
        if (!Paused || Freezing || SubTankTransferActive || Player is not { Alive: true, Dying: false } ||
            GetNativeX1ReserveBank() is not { } bank || (uint) slot > 3 || Player.Health >= HealthCapacity)
            return false;
        int gain = X1PauseMenuController.ReserveHealthPerStep((X1PauseMenuView) GetNativePauseView());
        if (!bank.Begin(slot, Player.Health.Floor(), HealthCapacity.Floor(), gain))
            return false;
        SaveNativeX1ReserveBank();
        return true;
    }
    private bool AdvanceNativeX1ReserveTransfer()
    {
        if (PauseMenu?.SourceGame != OriginalGame.X1 || PlayerInventory?.NativeX1Reserves?.Bank.Selected is not >= 0 ||
            GetNativeX1ReserveBank() is not { Active: true } bank)
            return false;
        var result = bank.Advance(Player.Health.Floor(), HealthCapacity.Floor());
        if (result.Tick)
        {
            PlayNativeSound(OriginalGame.X1, 0x0C, "Native reserve health tick", "Common");
            Player.Health = result.Health;
        }
        SaveNativeX1ReserveBank();
        if (result.Finished)
        {
            nativeX1ReserveCompletedThisFrame = true;
            nativePauseController.ReserveCompleted(CurrentNativeWeaponSlot());
        }
        return true;
    }
    private bool TryStoreNativeX1ReserveHealth(int units, out bool full)
    {
        full = false;
        var bank = GetNativeX1ReserveBank();
        for (int slot = 0; slot < 4; slot++)
        {
            int raw = bank.Raw(slot);
            if ((raw & 128) == 0 || raw >= 0x8E)
                continue;
            int energy = raw & 15;
            energy = System.Math.Min(14, energy + units);
            bank.SetRaw(slot, 128 | energy);
            SaveNativeX1ReserveBank();
            PlayCollectionSound(Players.CollectionAudioAction.SubTankFill);
            full = energy == 14;
            if (full)
                PlayCollectionSound(Players.CollectionAudioAction.SubTankFull);
            return true;
        }
        return false;
    }
}
