using System;
using System.IO;
using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

/// <summary>Optional character graphics provider. A host without the
/// corresponding stage module retains the ordinary player and palette.</summary>
public interface IX3ZeroPresenter
{
    bool CanPresentZero { get; }
    void PresentZero(Player player);
}

public partial class Player
{
    private bool X3DopplerCrew => Engine.CurrentGame == OriginalGame.X3 && Engine.CurrentStage == 11 &&
        Engine.Player == this && Physics is MegaManX3PhysicsProfile &&
        Engine.PlayerProfile.SourceGame == OriginalGame.X3;

    /// <summary>Begin the stage's alternate-character run. A restored
    /// active record is independent of the menu's replacement permission.</summary>
    public bool TryDeployX3Zero(int health = 28)
    {
        if (Engine.X3ZeroUnavailable || Engine.PlayerHasZSaber || health is < 1 or > 28 ||
            !Alive || Dying || Health <= 0 || InputLocked || MountedVehicle != null ||
            IsCaptured || CrossingBossDoor || Spawning || PlayerSpawning)
            return false;
        return EnterDopplerZero(Health.Floor(), health, Engine.HealthCapacity.Floor());
    }

    private bool EnterDopplerZero(int reserve, int health, int capacity)
    {
        if (!X3DopplerCrew || PlayingX3Zero || x3IntroPreviousCapacity > 0 || reserve < 1 ||
            reserve > capacity || health is < 1 or > 28 || capacity is < 1 or > 32)
            return false;
        var presenter = Engine.Entities.OfType<IX3ZeroPresenter>().FirstOrDefault(p => p.CanPresentZero);
        if (presenter == null) return false;
        string weapon = Engine.SelectedSpecialWeapon?.Id;
        if (weapon != null && !Engine.TrySelectWeapon(null)) return false;
        x3IntroPreviousWeapon = weapon;
        x3IntroPreviousCapacity = capacity;
        x3IntroPreviousHealth = reserve;
        CancelSaberAction();
        CancelBusterCharge();
        PlayingX3Zero = true;
        Engine.HealthCapacity = 28;
        Health = health;
        PaletteName = Engine.NormalPlayerPalette;
        presenter.PresentZero(this);
        return true;
    }

    // $03:B2B9..B314. X arrives at the top of the camera with one HP.
    // The saved health and the permanent flags change after Zero leaves.
    public bool TryBeginX3Rescue(Entity owner, Vector entry, Direction facing)
    {
        if (!X3DopplerCrew || !PlayingX3Zero || !Alive || Dying || x3IntroPreviousCapacity <= 0 ||
            owner is not { Alive: true, MarkedToRemove: false } || sceneInputOwner?.Target != owner)
            return false;
        CancelSaberAction();
        CancelBusterCharge();
        PlayingX3Zero = false;
        PaletteName = Engine.NormalPlayerPalette;
        Direction = facing;
        Origin = entry.RoundToFloor() + (Origin - Origin.RoundToFloor());
        WasLanded = false;
        spawning = true;
        spawnCollisionUpdatesRemaining = SpawnCollisionDelay;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        SetState(PlayerState.SPAWN, 0);
        return true;
    }

    public bool TryFinishX3Rescue(Entity owner)
    {
        if (!X3DopplerCrew || PlayingX3Zero || !Alive || Dying || x3IntroPreviousCapacity <= 0 ||
            owner is not { Alive: true, MarkedToRemove: false } || sceneInputOwner?.Target != owner ||
            Engine.GameManager?.Context is not { } context)
            return false;
        EndX3Intro(refill: false, retiring: false);
        context.X3ZeroUnavailable = true;
        Engine.PlayerHasZSaber = true;
        return true;
    }

    internal void RestoreX3Story(ReadOnlySpan<byte> ram, bool active)
    {
        if (ram.Length < 8192 || Engine.GameManager?.Context is not { } session) return;
        session.X3BossIntroductions = (X3BossIntroduction)ram[0x1FB2] & X3BossIntroduction.All;
        session.X3ZeroUnavailable = (ram[0x1FB2] & 0x40) != 0;
        Engine.PlayerHasZSaber = (ram[0x1FB2] & 0x80) != 0;
        if (!active || ram[0x0A8E] != 2 || !X3DopplerCrew) return;
        int capacity = Consts.X_INITIAL_HEALT_CAPACITY.Floor() + 2 * session.HeartTanks.Count;
        if (!EnterDopplerZero(ram[0x0A95], ram[0x09FF] & 0x7F, capacity))
            throw new InvalidDataException("The recorded Doppler II pilot requires its character module and a valid X reserve.");
    }
}
