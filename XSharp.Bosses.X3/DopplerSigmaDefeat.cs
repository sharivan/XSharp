using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

public sealed partial class DopplerSigma
{
    private enum End { None, Blackout, Change, Delay, Message, Allocate }
    private End finish;
    private int exitTimer;
    internal bool PartsVisible => Exploding && ExplodingFrameCounter < X3Defeat.HideVisit;
    internal bool Closing => Exploding || finish != End.None;

    // Kaiser reloads ordinary OBJ2 on the first wait's final update, one
    // visit before the map and armor reset. The explosion counter then
    // remains fixed throughout the second wait.
    protected override bool X3DefeatReleaseFrame => finish == End.Delay && exitTimer == X3Defeat.ExitDelay;
    protected override bool X3DefeatEffectColors => Exploding && ExplodingFrameCounter >= X3Defeat.PaletteVisit - 1;

    protected override bool OnBreak()
    {
        if (Exploding || !Opening.Combat || finish != End.None) return false;
        if (Engine.Player is { Alive: true, Dying: false } player)
        {
            savedProtection = player.Invincible;
            player.Invincible = true;
            if (player.TryLockSceneInput(this)) wait = new();
        }
        // $05:956B and $05:9B97 post F6/01 on the lethal visit.
        // The common F6/03 later keeps that fade's original rate.
        BeginDefeatMusicFade(1);
        flash = 0;
        HitResponse = HitResponse.IGNORE;
        Velocity = Vector.NULL_VECTOR;
        HealthHUD.Visible = false;
        if (!Kaiser) SetCurrentAnimationByName("Original", 0);
        return base.OnBreak();
    }

    protected override void NotifyDefeated()
    {
        // Neither actor emits the ordinary stage victory. The shared
        // explosion worker has already hidden the outgoing record.
        StopDefeatMusic();
        Visible = false;
        if (Kaiser)
        {
            // $05:9E32 restores the final-stage theme on visit 673.
            // The second 30-visit hold precedes dialogue $1F alone.
            if (Consts.ENABLE_OST) Engine.ResumeStageMusic(SoundGame, 0x1B);
            finish = End.Delay;
            exitTimer = X3Defeat.ExitDelay;
        }
        else
        {
            // $05:97A8 saves the active stage colors before the blackout.
            // BG2 uses that row again at $05:999D, including the palette
            // selected when X crosses the shaft marker. Keep index 0 clear.
            if (Engine.BackgroundPalette is { Capacity: >= 96 } map &&
                Engine.GetPaletteByName(BackgroundSheet) is { } page)
            {
                Span<Color> row = stackalloc Color[15];
                for (int i = 0; i < row.Length; i++) row[i] = map.GetColor(81 + i);
                page.SetColors(1, row);
            }
            finish = End.Blackout;
            grants = 0;
            stageColors = System.Math.Max(StagePaletteFlash.FromBlackDistance(Engine.ForegroundPalette, 0, 128),
                StagePaletteFlash.FromBlackDistance(Engine.BackgroundPalette, 0, 128));
        }
    }

    private void AdvanceExit(Player player)
    {
        switch (finish)
        {
            case End.Blackout:
                Flash = new(System.Math.Min(++grants, 31), StagePaletteDirection.ToBlack);
                if (grants > stageColors) finish = End.Change;
                break;
            case End.Change:
                Opening = new(true);
                Battle = new();
                finish = End.None;
                SpriteSheetName = PaletteName = KaiserSheet;
                if (Animations["Kaiser"] == null)
                    Animations.Create("Original", Vector.NULL_VECTOR, 1, 1).Name = "Kaiser";
                break;
            case End.Delay:
                if (--exitTimer > 0) return;
                Speak(0x1F);
                finish = End.Message;
                break;
            case End.Message:
                if (Window) return;
                wait?.Cancel();
                player.ReleaseSceneInput(this);
                player.Invincible = savedProtection;
                finish = End.Allocate;
                break;
            case End.Allocate:
                // $05:9E5F keeps this actor and all three links alive
                // when no other enemy record is available.
                if (!DopplerSigmaVirus.TryEnter()) return;
                Engine.FinishBossEncounter(this);
                player.Invincible = savedProtection;
                Kill();
                break;
        }
    }
}
