using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Menus;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

using static XSharp.Engine.Consts;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    // Hand ownership back to the game manager only after the password has been dismissed.
    // The menu entities (including the controller) are part of the regular stage snapshot.
    public X1PasswordScreen IntroPasswordScreen =>
        liveStage?.Gameplay is { Active: false } ? Entities.OfType<X1PasswordHUD>().FirstOrDefault()?.Screen : null;

    private bool CanShowIntroPassword => GameManager?.ShowX1IntroPassword == true &&
        CurrentGame == OriginalGame.X1 && CurrentStage == 0;

    private void PrecacheIntroPassword()
    {
        if (!CanShowIntroPassword)
            return;

        PrecacheEntityAssets<X1PasswordHUD>();
        PrecacheEntityAssets<X1PasswordSlotHUD>();
        PrecacheNativeMusic(OriginalGame.X1, 0x28);
    }

    private void EnterIntroPassword()
    {
        // $80:9BCC clears the gameplay slots and both scroll controllers.
        // Retain the loaded map resources for the host and snapshot restore.
        // $0B9C and $1F81 are outside the clear. Retain the values,
        // never the destroyed player or checkpoint entity.
        var clock = Player.X1LogicCounter;
        var checkpoint = CurrentCheckpoint?.Point;
        ClearDepartedStage();
        var menu = Stage.CreateLayout("x1.password");
        menu.Add<X1PasswordHUD>().Screen.RetainStage(checkpoint, clock);
        for (int i = 0; i < X1PasswordScreen.Count; i++)
            menu.Add<X1PasswordSlotHUD>(new { Slot = i, Order = i + 1 });
        menu.Active = true;
    }

    private void ClearDepartedStage()
    {
        lastLives = Player.Lives;
        levelOutputSystem?.Reset();
        delayedConsoleInputs.Clear();
        UnloadLevelLogic();
        ClearEntities();
        checkpoints.Clear();
        currentCheckpoint = null;
        cameraConstraints.Clear();
        CameraConstraintsOrigin = Vector.NULL_VECTOR;
        partition.Clear();
        player = null;
        readyHUD = null;
        hp = null;
        ResetHeadImpactShake();
        ResetX1Transfers();
        FadingControl.Reset();
        SceneBrightness = frameBrightnessLimit = 15;
        camera = Entities.Create<Camera>(new { Width = SCREEN_WIDTH, Height = SCREEN_HEIGHT });
        Camera.NoConstraints = true;
        Camera.SetOrigin(Camera.Width * FixedSingle.HALF, Camera.Width * FixedSingle.HALF, false);
        Camera.Spawn();
        spawnedEntities.Remove(Camera);
        CompleteEntitySpawn(Camera);

        var gameplay = Stage.Gameplay;
        gameplay.Active = gameplay.Visible = gameplay.ReceivesInput = gameplay.UpdatesEnabled = false;
    }

    private void AdvanceIntroPassword(Keys keys)
    {
        if (IntroPasswordScreen is { ContinuesTask: false })
            Demo.AdvanceX1TaskClock();
        Stage.AdvanceInterfaces(keys);
        if (IntroPasswordScreen is { Finished: true })
            GameManager.OnPlayerTeleportCompleted(this);
    }
}
