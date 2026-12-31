using System;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Graphics;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    /// <summary>A campaign host can supply its own ending after the last fade.
    /// Without one, prefer the authored selection level if available.</summary>
    public event Action<BaseEngine> X3FinalStageCompleted;

    /// <summary>Stage $0D has already dispatched both exits and the final $FF signal.
    /// Forward the completion without starting another victory sequence.</summary>
    public bool FinishX3Corridor(Player player)
    {
        if (CurrentGame != OriginalGame.X3 || CurrentStage != 13 || Player != player || FadingControl.Fading ||
            player is not { Alive: true, Dying: false, InputLocked: true, Teleporting: true, Visible: false } ||
            player.Health <= 0 ||
            CurrentLevelPackage?.NativeControllersEnabled == false) return false;
        if (CurrentLevelDefinition != null) GameManager?.CompleteStage(CurrentLevelDefinition.Id);
        if (GameManager is not CampaignGameManager)
            OnPlayerTeleported();
        else
        {
            FadingControl.Reset();
            FadingControl.Start(Color.Black, 60, FadingFlags.COLORS, FadingFlags.NONE, FinishX3Campaign);
        }
        return true;
    }

    private void FinishX3Campaign()
    {
        if (CurrentGame != OriginalGame.X3 || CurrentStage != 13 ||
            GameManager is not CampaignGameManager campaign) return;
        if (X3FinalStageCompleted is { } ending)
            ending(this);
        else if (campaign.StageSelectionLevelId is { } selector)
            LoadLevel(campaign.ResolveLevel(selector), 0);
        else
            campaign.OnPlayerTeleportCompleted(this);
    }
}
