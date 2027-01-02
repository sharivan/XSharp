using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

public partial class Player
{
    // The two atlas rows repeat the same ten poses at identical offsets.
    // $AF:A39E and $AF:A424 give those poses different durations. Use
    // the clock shared with the gun and DMA calculations without changing
    // animation events, physical contact boxes or the input timing.
    private static System.ReadOnlySpan<byte> WalkAtlasFrames => [0, 1, 3, 6, 9, 12, 14, 16, 19, 22];

    internal byte? WalkingPresentationTicks => UsesOriginalWalkClock &&
        WalkingOnly && !initializeWalkingAfterTransition && x1WalkGunRemaining != 0
        ? x1WalkGunRemaining : null;

    internal int? WalkingPresentationIndex =>
        WalkingPresentationTicks.HasValue ? WalkAtlasFrames[x1WalkGunFrame] : null;

    public byte? X1WalkingPresentationTicks => Physics is StrictMegaManXPhysicsProfile ? WalkingPresentationTicks : null;

    public int? X1WalkingPresentationIndex => Physics is StrictMegaManXPhysicsProfile ? WalkingPresentationIndex : null;

    public override Palette Palette
    {
        get => Camouflaged ? Engine.GetPaletteByName(StingCloak.CloakPalette) :
            Engine?.GetPlayerPaletteEffect(this) is { } name ? Engine.GetPaletteByName(name) : base.Palette;
        set => base.Palette = value;
    }

    // Jump and stop requests exit before advancing the horizontal dash script.
    // The following controller initializes its own image on the next update.
    private byte? horizontalDashRequestPose;

    // Keep the original names in named snapshots of the X2 controller.
    [XSharp.Serialization.NamedSnapshotOnly] private byte? x2HeldDashTicks;
    [XSharp.Serialization.NamedSnapshotOnly] private byte? x2PostDashAge;

    private bool UsesGroundDashClock =>
        Physics is (StrictMegaManXPhysicsProfile or MegaManX2PhysicsProfile) || UsesX3GroundPresentation;

    // X1 $AF:A4BB/A4D1, X2 $2F:A614/A62A and X3 $3F:D03E/D06E
    // advance 2,1,1 and repeat the final two-tick cell. Row changes
    // retain +$13 through X2 $08:B93F and X3 $04:A5D9.
    private static byte DashCellTicks(int elapsed) =>
        (byte)(elapsed == 0 || elapsed >= 4 && (elapsed & 1) == 0 ? 2 : 1);

    private byte? ActiveDashTicks => UsesGroundDashClock && Dashing &&
        dashFrameCounter > 0 ? DashCellTicks(dashFrameCounter) : null;

    [XSharp.Serialization.NamedSnapshotOnly] private byte? x1DoorDashTicks;

    // Rev 1 $81:8B4D returns during opening. $81:8B4E reaches $84:8EEA
    // while scrolling with +$2F clear. These neutral sustained cells
    // ($AF:A4C4 and $AF:A3D7) loop on the same image.
    private void AdvanceX1DoorScrollPose()
    {
        if (x1DoorDashTicks is byte remaining)
            x1DoorDashTicks = remaining == 1 ? (byte)2 : (byte)1;
        else if (Falling && !Shooting && x1FallGunAge >= 8)
            AdvanceOriginalGunClock();
    }

    private bool UsesX2HorizontalAirClock =>
        Physics is MegaManX2PhysicsProfile && ArmorAirDashState is { Game: OriginalGame.X2, Upward: false };

    private bool UsesX3HorizontalAirClock =>
        UsesX3GroundPresentation && ArmorAirDashState is { Game: OriginalGame.X3, Upward: false };

    private bool UsesHorizontalAirClock => UsesX2HorizontalAirClock || UsesX3HorizontalAirClock;

    private byte? HorizontalDashTicks(byte pose)
    {
        if (!UsesGroundDashClock || !Physics.UseOriginalDashStopTiming)
            return null;
        if (armorAirDashMotionPrepared || armorAirDashControl?.Active == true)
        {
            if (!UsesHorizontalAirClock)
                return null;
            // X2 $54 and X3 $04:8B18/$8B20 preserve the outgoing
            // horizontal dash cell on release or underflow.
            // The last movement sets +$52 to $FF but holds cell 16.
            if (pose != 46)
            {
                // A $5E exit into $56 holds the Burner cell. Its elapsed
                // script time cannot be inferred from the air dash timer.
                if (UsesX2HorizontalAirClock && horizontalDashRequestPose.HasValue && x2HeldDashTicks.HasValue)
                    return x2HeldDashTicks;
                int timer = ArmorAirDashState.Timer;
                return DashCellTicks(timer == byte.MaxValue ? 16 : 16 - timer);
            }
        }
        else if (pose != 46)
            return horizontalDashRequestPose.HasValue ? x2HeldDashTicks : ActiveDashTicks;

        // X1 $AF:A4C9, X2 $2F:A622/A638 and X3 $3F:D066/D096 hold
        // the same image for two then six ticks.
        return x2PostDashAge switch
        {
            0 => 2,
            1 => 1,
            >= 2 and <= 7 => (byte)(8 - x2PostDashAge.Value),
            _ => null
        };
    }

    private void AdvanceDashStopClock(bool wasShooting, bool entering, bool advancing)
    {
        // X1 $81:89E0 keeps the outgoing stop cell. Its firing rebind
        // has not been verified, so leave that countdown unavailable.
        if (Physics is StrictMegaManXPhysicsProfile && (wasShooting || Shooting))
        {
            x2PostDashAge = null;
            return;
        }
        // $08:9D9B binds the stop row. $B79A restarts it on accepted fire.
        // $9DB8, $9DC1 and $9DCA request a new action before $B957.
        // X3 $04:8B48 binds the stop row before testing the exit.
        // Air recovery $04:8B9D binds the same row. $8BB3 skips
        // the tick when steering or timeout requests fall.
        // The drill holds +$50. Attached ice may extend it above 16.
        // Neither effect rebinds the row on every recovery visit.
        bool held = Physics is MegaManX3PhysicsProfile && wasShooting && shotFrameCounter <= 0;
        if (entering || Shooting && shotFrameCounter <= 1 && !held)
            x2PostDashAge = 0;
        if (!advancing)
            return;
        if (wasShooting && !Shooting)
            x2PostDashAge = 0; // $B95F rebinds the idle row without advancing.
        else
            x2PostDashAge++;
    }

    internal (OriginalGame Game, byte Image, string Sequence, byte? Ticks)? HorizontalDashPresentation
    {
        get
        {
            if (Physics is not (StrictMegaManXPhysicsProfile or MegaManX2PhysicsProfile or MegaManX3PhysicsProfile) ||
                !Engine.PlayerProfile.UsesLegacyVisualProjection || TakingDamage || Dying || NoClip || WallSliding || WallJumping ||
                CrossingBossDoor && !x1DoorDashTicks.HasValue)
                return null;
            var pose = horizontalDashRequestPose ?? ReadHorizontalDashPose();
            if (pose == null)
                return null;
            // X1 $AF:A4BB/A4D1, X2 $2F:A614/A62A and X3 $3F:D03E/D06E.
            var game = Physics switch
            {
                StrictMegaManXPhysicsProfile => OriginalGame.X1,
                MegaManX3PhysicsProfile => OriginalGame.X3,
                _ => OriginalGame.X2
            };
            int offset = pose switch { 40 or 42 => 1, 44 => 2, _ => 0 };
            string sequence = pose switch
            {
                46 => Shooting ? "ShootPostDashing" : "PostDashing",
                44 => Shooting ? "ShootDashing" : "Dashing",
                _ => Shooting ? "ShootPreDashing" : "PreDashing"
            };
            var ticks = CrossingBossDoor ? x1DoorDashTicks : HorizontalDashTicks(pose.Value);
            return (game, (byte)((Shooting ? 57 : 54) + offset), sequence, ticks);
        }
    }

    // The airborne controller keeps FALL for physics. Its own clock selects the
    // rendered row, including the tick which exits recovery. X3 $3F:D03E/D06E
    // and $3F:D066/D096. The shared atlas is only a fallback.
    internal string HorizontalDashSequence
    {
        get
        {
            if (HorizontalDashPresentation is { } pose)
                return pose.Sequence;
            if (armorAirDashControl == null || armorAirDashControl.Upward ||
                !(armorAirDashMotionPrepared || armorAirDashControl.Active))
                return null;
            if (!ArmorAirDashUsesDashPose)
                return Shooting ? "ShootPostDashing" : "PostDashing";
            if (ArmorAirDashState.Timer is 15 or 14 or 13)
                return Shooting ? "ShootPreDashing" : "PreDashing";
            return Shooting ? "ShootDashing" : "Dashing";
        }
    }

    internal bool TryGetNativeArmorPose(out NativeArmorPose pose) =>
        TryGetNativeArmorPose(out pose, out _);

    internal bool TryGetNativeArmorPose(out NativeArmorPose pose, out byte? armorTicks)
    {
        // Active arm shots already expose their script through the
        // arm controller. Other poses can outlive that controller.
        armorTicks = null;
        if (nativeArmFiring?.Active == true)
        {
            pose = new(nativeArmFiring.Game, nativeArmFiring.Snapshot.UsesUpwardSheet, nativeArmFiring.Image);
            return true;
        }
        if (x1RequestImage is byte outgoing && HasNativeArmUpgrade &&
            (PreservingNativeArmFall || X3GroundArmIdleRequest || (WallSliding && wallSlideFrameCounter == 0 ||
                WallJumpAge == 1 && UsesX3ArmInterruptions) && RequestPose(outgoing) == null))
        {
            pose = new(NativeChargeGame, false, outgoing);
            if (UsesX2ArmInterruptions || UsesX3GroundPresentation && NativeChargeGame == OriginalGame.X3)
                armorTicks = x2MovementRequestTicks;
            return true;
        }
        if (armorAirDashControl is { Upward: true } vertical &&
            (vertical.Active || armorAirDashMotionPrepared && armorAirDashEntryUpward))
        {
            // $04:8BCA keeps the vertical sheet through recovery and the
            // $08/00 steering or expiry request. The gun reads the same cell.
            pose = new(OriginalGame.X3, true, vertical.UpwardGunImage);
            if (UsesX3GroundPresentation && vertical.UpwardGunTicks != 0)
                armorTicks = vertical.UpwardGunTicks;
            return true;
        }
        pose = default;
        return false;
    }

    [XSharp.Serialization.NamedSnapshotOnly] private Direction? x3DefeatRiseFacing;

    private bool UsesX3ContactArt => Physics is MegaManX3PhysicsProfile && !PlayingX3Zero &&
        Engine.CurrentGame == OriginalGame.X3 && Engine.PlayerProfile.SourceGame == OriginalGame.X3 &&
        Engine.PlayerProfile.UsesLegacyVisualProjection;

    private bool RenderX3DefeatPose(Animation animation, IRenderTarget target, Direction facing)
    {
        if (animation.CurrentFrame == 0)
            return facing != Direction.NONE && RenderX1Cell(animation, target, "ShootGoingUp", 0, facing);
        // The shared defeat cut sits two pixels below image 51.
        return Engine.RenderX3ContactPose(animation, target, dying: true) ||
            RenderX1Cell(animation, target, "Dying", 0, presentationOrigin: animation.DrawOrigin - (0, 2));
    }

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        if (Camouflaged && StingCloak.Hidden) return;
        if (animation == CurrentAnimation && StaggerPoseIndex is int stagger &&
            RenderX1Cell(animation, target, "Stagger", stagger))
            return;
        if (animation == CurrentAnimation && Dying && x3DefeatRiseFacing is { } facing && UsesX3ContactArt &&
            RenderX3DefeatPose(animation, target, facing))
            return;
        if (animation == CurrentAnimation && Standing && InputLocked && !Shooting &&
            Engine.Boss is IX3PlayerWaitPose { PlayerWaitImage: byte idle })
        {
            // The bare head keeps the ordinary open-eye pose under
            // a small mouth tile. Helmet variants have their own face cuts.
            if (idle == 99 && Engine.PlayerArmorEquipment.Helmet is null &&
                animation.SpriteSheet.GetFrameSequence("X3Talking") is { Count: > 1 } talk &&
                RenderX1Cell(animation, target, "Stand", 0))
            {
                animation.Render(target, talk[1]);
                return;
            }
            var (sequence, index) = idle switch
            {
                99 => ("X3Talking", 0),
                1 => ("Stand", 80),
                2 => ("Stand", 84),
                _ => ("Stand", 0)
            };
            if (RenderX1Cell(animation, target, sequence, index)) return;
        }
        if (animation == CurrentAnimation && X2CapturePresentation is { } heldPose)
        {
            // The X2 held images $33/$34 sit above the shared recoil cuts.
            // Keep the actor, contact box and the other recoil actions in place.
            Vector? origin = captiveAction == CaptiveAction.Held
                ? animation.DrawOrigin - (0, heldPose.Image == 0x33 ? 2 : 1) : null;
            if (RenderX1Cell(animation, target, heldPose.Sequence, heldPose.Index, presentationOrigin: origin))
                return;
        }
        if (Engine.RenderPlayerPoseEffect(this, animation, target)) return;
        if(saberMotionPrepared && Engine.RenderSaberPlayer(animation,target,saberImage))return;
        if (hadoukenMotionPrepared && Engine.RenderHadouken(this, animation, target, hadoukenImage))
            return;
        if(shoryukenMotionPrepared && Engine.RenderShoryuken(animation,target,shoryukenImage))return;
        // Presentation reads the accepted simulation pose. Render calls never
        // advance the native controller or replace the player's hitbox/animation.
        if (animation == CurrentAnimation && (TriadCastImage ?? RayCastImage) is byte image &&
            (image == 27 ? RenderX1Cell(animation, target, "Falling", 4) : Engine.RenderTriadCastPlayer(animation, target, image)))
            return;
        if (GigaCrushInvulnerable && Engine.RenderGigaCrushPlayer(animation, target, GigaCrush.Image))
            return;
        if (TryGetNativeArmorPose(out var pose))
        {
            if (Engine.RenderNativePlayerArmor(animation, target, pose))
                return;
            // $3F:D25F ends on $33/$34 image 40. It shares the normal
            // fall's image 27 transfer at $05:D082. Its chest differs, so
            // limit this projection to the matching X3 layers.
            if (animation == CurrentAnimation && pose is { Game: OriginalGame.X3, Upward: true, Image: 40 } &&
                Engine.PlayerArmorEquipment is
                {
                    Legs.Game: OriginalGame.X3, Body: null,
                    Helmet: null or { Game: OriginalGame.X3 }, Arms: null or { Game: OriginalGame.X3 }
                } && RenderX1Cell(animation, target, "Falling", 4))
                return;
        }
        if (animation == CurrentAnimation)
        {
            if (X1VictoryPresentation is { } victory && RenderX1Cell(animation, target, victory.Sequence, victory.Index))
                return;
            if (X2VictoryPresentation is { } exit && Engine.PlayerProfile.UsesLegacyVisualProjection &&
                (Engine.RenderX2HelmetTeleport(animation, target, exit.Pose.Image) ||
                 RenderX1Cell(animation, target, exit.Sequence, exit.Index)))
                return;
            if (HorizontalDashPresentation is { } horizontal && animation.SpriteSheet.GetFrameSequence(horizontal.Sequence) is { Count: > 0 } row)
            {
                Engine.RenderHorizontalDash(animation, target, horizontal.Game, horizontal.Image, row[0]);
                return;
            }
            // X2 can request the wall state before replacing the recoil
            // cell. Keep its pivot for this draw without prolonging damage
            // or the independent spark effect.
            var recoilCell = NativeRecoilPresentation;
            if (Standing && UsesX2RecoilArt &&
                MovementRequestPresentation is { Sequence: "TakingDamage", Image: 0x33 })
                recoilCell = RecoilCell(RecoilTerminalAge);
            if (WallSliding && UsesX2RecoilArt &&
                MovementRequestPresentation is { Sequence: "TakingDamage" } outgoing &&
                x1RecoilEntry?.Image == outgoing.Image)
                recoilCell = x1RecoilEntry;
            if (recoilCell is { Sequence: "TakingDamage" } hit &&
                (SeparateX1Recoil || UsesX2RecoilArt))
            {
                if (hit.Image is >= 0x4D and <= 0x4F)
                {
                    Engine.RenderX1BodyRecoil(animation, target, hit.Image - 0x4D, X1RecoilFacing);
                    return;
                }
                if (hit.Image == 0x35)
                {
                    var parts = animation.SpriteSheet.GetFrameSequence("X1BrightRecoil");
                    animation.Render(target, parts[0]);
                    animation.Render(target, parts[1]);
                    return;
                }
                // The clean cuts for $33 and $34 have different baselines.
                bool first = hit.Image == 0x33;
                if (RenderX1Cell(animation, target, hit.Sequence, first ? 0 : 4, X1RecoilFacing,
                        animation.DrawOrigin - (0, first ? 2 : 1)))
                    return;
            }
            if (NativeRecoilPresentation is { } recoil &&
                RenderX1Cell(animation, target, recoil.Sequence, recoil.Index, X1RecoilFacing))
                return;
            var x2Landing = X2LandingPresentation;
            if (x2Landing is { Sequence: "SpawnEnd" } arrival &&
                Engine.RenderX2HelmetTeleport(animation, target, arrival.Image))
                return;
            // X2 $2F:A4AF selects image $3F. Its last opaque row stays on
            // the same scanline as both neighbours in the shared atlas.
            Vector? anchor = x2Landing is { Image: 0x3F, Sequence: "SpawnEnd" }
                ? animation.DrawOrigin - (0, 1) : null;
            if ((x2Landing ?? X3LandingPresentation ?? X2LadderRequestPresentation ?? X2GroundRequestPresentation ??
                X1PreWalkFiringPresentation) is { } held &&
                RenderX1Cell(animation, target, held.Sequence, held.Index, presentationOrigin: anchor))
                return;
            if ((MovementRequestPresentation ?? WallSlidePresentation) is { Image: 0x4D, Sequence: "TakingDamage" } last && SeparateX1Recoil)
            {
                Engine.RenderX1BodyRecoil(animation, target, 0, WallAtlasDirection(last));
                return;
            }
            if ((MovementRequestPresentation ?? WallSlidePresentation) is { } request &&
                RenderX1Cell(animation, target, request.Sequence, request.Index, WallAtlasDirection(request),
                    request is { Image: 0x33, Sequence: "TakingDamage" } && SeparateX1Recoil
                        ? animation.DrawOrigin - (0, 2) : null))
                return;
            if (X1LandingPresentation is { } landing && RenderX1Cell(animation, target, landing.Sequence, landing.Index))
                return;
            if ((X1StandPresentation ?? TiredStandPresentation ?? X2PreWalkShotPresentation ?? X3StandingShotPresentation) is { } stand &&
                RenderX1Cell(animation, target, stand.Sequence, stand.Index))
                return;
            if (HorizontalDashSequence is { } dash && RenderX1Cell(animation, target, dash, 0))
                return;
            if (AirPresentation is { } air &&
                (UsesX3ContactArt && Engine.RenderX3FallPose(animation, target, air.Image) ||
                 RenderX1Cell(animation, target, air.Sequence, air.Index)))
                return;
        }
        int? poseFrame = animation == CurrentAnimation ? WalkingPresentationIndex : null;
        if (Engine.RenderPlayerArmor(animation, target, poseFrame ?? animation.CurrentFrame))
            return;
        if (poseFrame.HasValue)
            animation.RenderFrame(target, poseFrame.Value);
        else
            base.RenderAnimation(target, animation);
    }

    internal bool SeparateX2Recoil => TakingDamage && UsesX2RecoilArt;

    private bool UsesX2RecoilArt => Physics is MegaManX2PhysicsProfile &&
        UsesX23RecoilClock && Engine.CurrentGame == OriginalGame.X2 &&
        Engine.PlayerArmorEquipment.Parts == XSharp.Engine.Games.ArmorParts.None &&
        SpriteSheet?.GetFrameSequence("X1BrightRecoil") is { Count: 2 };

    internal bool SeparateX1Recoil => UsesX1RecoilScript && Engine.CurrentGame == OriginalGame.X1 &&
        Engine.PlayerArmorEquipment is
        {
            Helmet: null or { Game: OriginalGame.X1 }, Arms: null or { Game: OriginalGame.X1 },
            Body: null or { Game: OriginalGame.X1 }, Legs: null or { Game: OriginalGame.X1 }
        } &&
        SpriteSheet?.GetFrameSequence("X1BrightRecoil") is { Count: 2 };

    private bool RenderX1Cell(Animation animation, IRenderTarget target, string sequence, int index,
        Direction? presentationDirection = null, Vector? presentationOrigin = null)
    {
        if (sequence == "ShootGoingUp" && index == 0 && !presentationOrigin.HasValue && UsesX3ContactArt &&
            Engine.RenderX3ContactPose(animation, target, dying: false, presentationDirection))
            return true;
        if (animation.SpriteSheet.GetFrameSequence(sequence) is not { } row || index >= row.Count)
            return false;
        var frame = row[index];
        if (!Engine.RenderPlayerArmor(animation, target, frame, presentationDirection, presentationOrigin))
            animation.Render(target, frame, presentationOrigin, presentationDirection);
        return true;
    }
}
