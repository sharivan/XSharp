using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.TurnCannon;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

public sealed partial class SnesObjectPoolController
{
    // Both $0B effects and Snowball leave +$12 intact. Retain it
    // separately from the palette at +$11 and the animation cursor.
    private void ReadX1Record(Entity actor)
    {
        if (!Pool.UsesNativeSlots || Engine.CurrentGame != Content.OriginalGame.X1) return;
        // +$2D is written only by a horizontal terrain probe. A new
        // placement can run its floor check before it moves sideways.
        if (StartAddress == 0x0E68 && SlotSize == 64 && Capacity == 15)
        {
            if (actor is Spiky wheel)
                wheel.RetainedSide = Pool.ReadRetainedByte(actor.Index, 0x2D);
            else if (actor is Enemies.RayBit.RayBit rabbit)
                rabbit.RetainedSide = Pool.ReadRetainedByte(actor.Index, 0x2D);
        }
        if (StartAddress == 0x0E68 && actor is Enemies.Snowball.Snowball snow)
            snow.RetainedQueue = Pool.ReadRetainedByte(actor.Index, 0x12);
        if (StartAddress == 0x1428 && actor is Enemies.Bosses.ChillPenguin.PenguinSnow puff)
            puff.RetainedQueue = Pool.ReadRetainedByte(actor.Index, 0x12);
        if (StartAddress == 0x1428 && actor is Enemies.Bosses.ChillPenguin.PenguinSculpture statue)
            statue.RetainedQueue = Pool.ReadRetainedByte(actor.Index, 0x12);
        if (StartAddress == 0x1928 && actor is X1MovementFlash spark)
            spark.RetainedQueue = Pool.ReadRetainedByte(actor.Index, 0x12);
        if (StartAddress == 0x1928 && actor is X1HurtPulse pulse)
            pulse.RetainedQueue = Pool.ReadRetainedByte(actor.Index, 0x12);
    }

    // $82:8398 and $82:83A3 clear only +00..03 and +0E..0F.
    // Commit the fields the outgoing X1 controller actually wrote. Leave
    // other bytes alone, including data retained from earlier owners.
    private Vector RetainX1Record(Entity actor, Vector origin)
    {
        if (!Pool.TryGetOwnedSlot(actor.Index, out var slot))
            return origin;

        if (actor is Sprite { Alive: true, ReleasedQueue: byte queue } &&
            StartAddress is 0x0E68 or 0x1928)
            Pool.WriteRetainedByte(actor.Index, 0x12, queue);
        switch (StartAddress, SlotSize, Capacity)
        {
            case (0x0E68, 64, 15) when actor is X1ArmorCapsuleHologramEffect or HUD.X1CapsulePortraitHUD:
                return Objects.X1CapsuleSceneSlots.Retain(Pool, actor, slot);
            case (0x0E68, 64, 15) when actor is Spiky { Alive: true } wheel:
                Pool.WriteRetainedByte(actor.Index, 0x2D, wheel.OriginalControl.Side);
                break;
            case (0x0E68, 64, 15) when actor is Enemies.RayBit.RayBit { Alive: true } rabbit:
                Pool.WriteRetainedByte(actor.Index, 0x2D, rabbit.OriginalControl.Side);
                break;
            case (0x0E68, 64, 15) when actor is Jamminger body:
                RetainJamminger(body);
                RetainX1Placement(body, 3, 0x36, 0);
                break;
            case (0x0E68, 64, 15) when actor is Enemies.Tombot.Tombot
                { Igloo: not null, FrameCounter: 0, OriginalControl: { Phase: 4, Alive: false } } child:
                RetainX1TombotBirth(child);
                break;
            case (0x1228, 64, 8) when actor is BusterWeapon shot:
                RetainX1Buster(shot);
                break;
            case (0x1428, 64, 8) when actor is TurnCannonShot cannon:
                RetainTurnCannonShot(cannon);
                break;
            case (0x1628, 48, 16) when actor is Item item:
                RetainX1Pickup(item, origin);
                if (item is HeartTank) RetainX1Placement(item, 0, 0x0B, null);
                if (item.X1PlacedAmmo) RetainX1Placement(item, 0, 1, 0x80);
                break;
            case (0x1928, 32, 31):
                RetainX1Effect(actor);
                break;
            case (0x1D08, 16, 16) when actor is Logical.X1ForegroundEdit edit:
                // $83:FE75 stores the patch in a single byte. +0D, +04
                // and +07 survive from the preceding controller.
                Selector(actor, 0x1B, edit.Mode);
                Pool.WriteRetainedByte(actor.Index, 0x0C, edit.Patch);
                return slot.ApplyFractions(origin);
            case (0x1D08, 16, 16) when actor is ChangeDynamicPropertyTrigger line &&
                line.Orientation is SplitterTriggerOrientation.VERTICAL or SplitterTriggerOrientation.HORIZONTAL &&
                line.Property is DynamicProperty.OBJECT_TILE or DynamicProperty.BACKGROUND_TILE or DynamicProperty.PALETTE &&
                line.Forward is >= 0 and <= 15 && line.Backward is >= 0 and <= 15:
                // X1 type 2 assigns only the integer marker words. +04 and
                // +07 are unused, even on $82:8387's placement-rearm path.
                int selector = line.Orientation == SplitterTriggerOrientation.VERTICAL ? 0x15 : 0x18;
                selector += (int)line.Property;
                int parameter = line.Backward << 4 | line.Forward;
                Selector(actor, selector, parameter);
                RetainX1Placement(line, 2, selector, parameter);
                return slot.ApplyFractions(origin);
        }
        return origin;
    }

    private void Selector(Entity actor, int id, int parameter) =>
        Pool.WriteRetainedWord(actor.Index, 0x0A, (ushort)(id | parameter << 8));

    // The ordinary $80:D348 and $80:D43D sweeps snapshot both integer
    // coordinates before dispatch, including the final release visit.
    private void PreviousWords(Entity actor, Vector position)
    {
        Pool.WriteRetainedWord(actor.Index, 0x22, unchecked((ushort)position.X.Floor()));
        Pool.WriteRetainedWord(actor.Index, 0x24, unchecked((ushort)position.Y.Floor()));
    }

    private void RetainX1Image(Entity actor, int remaining, int cursor, int assembly, int image)
    {
        Pool.WriteRetainedByte(actor.Index, 0x13, (byte)remaining);
        Pool.WriteRetainedWord(actor.Index, 0x14, (ushort)cursor);
        Pool.WriteRetainedWord(actor.Index, 0x16, (ushort)(assembly | image << 8));
    }

    // $2F/01 occupies a regular enemy record until $83:C5C7 runs once.
    // The live, independent vehicle continues in the fixed $0E18 record.
    public void ReleaseX1RideArmorPlacement(Entity actor)
    {
        if (actor is not IPlayerVehicle || !actor.UseX1CameraEventSlot ||
            (StartAddress, SlotSize, Capacity) != (0x0E68, 64, 15) ||
            !Pool.TryGetOwnedSlot(actor.Index, out var slot) || slot.Address != actor.CameraEventSlotAddress)
            throw new System.InvalidOperationException("Expected an X1 Ride Armor placement in its own enemy slot.");

        Selector(actor, 0x2F, 1);
        RetainX1Placement(actor, 3, 0x2F, 1);
        PreviousWords(actor, actor.Origin);
        int owner = actor.Index;
        // $82:827D looks up graphics through $7F8200 and $7F8300.
        // The green armor binding is known for the snowfield.
        if (Engine.CurrentStage == 8)
        {
            Pool.WriteRetainedByte(owner, 0x11, 0x2B);
            Pool.WriteRetainedByte(owner, 0x18, 0x40);
        }
        Pool.WriteRetainedByte(owner, 0x16, 0x4F);
        Pool.WriteRetainedByte(owner, 0x30, 0);
        Pool.WriteRetainedWord(owner, 0x1A, 0);
        Pool.WriteRetainedWord(owner, 0x1C, 0);
        // $83:C5CB..C5F7 updates the foot soldier fields. No image is
        // selected on this path, so preserve the preceding script bytes.
        Pool.WriteRetainedByte(owner, 0x10, 0);
        Pool.WriteRetainedByte(owner, 0x12, 4);
        Pool.WriteRetainedWord(owner, 0x1E, 0x0040);
        Pool.WriteRetainedWord(owner, 0x20, 0xCF31);
        Pool.WriteRetainedWord(owner, 0x26, 0x0302);
        Pool.WriteRetainedByte(owner, 0x28, 3);
        Pool.WriteRetainedByte(owner, 0x2F, 0);
        Pool.WriteRetainedWord(owner, 0x32, 0);
        Pool.WriteRetainedByte(owner, 0x35, 0);
        Pool.WriteRetainedWord(owner, 0x36, 0);
        Pool.WriteRetainedWord(owner, 0x38, 0);
        Pool.WriteRetainedByte(owner, 0x3B, 3);
        ReleaseSlot(actor, actor.Origin);
    }

    private void RetainJamminger(Jamminger actor)
    {
        Selector(actor, 0x36, 0);
        var body = actor.OriginalControl;
        if (!actor.Alive || body.Phase == 0) return;

        // $83:DDB3..DDDE installs the body, descriptor and home word.
        // $83:DD70 advances the script before the damage and camera exits.
        int owner = actor.Index;
        Pool.WriteRetainedByte(owner, 0x12, 4);
        RetainX1Image(actor, body.Animation.Remaining, body.Animation.ScriptAddress, 0x59, body.Animation.Frame | 0x80);
        Pool.WriteRetainedWord(owner, 0x1A, unchecked((ushort)body.Horizontal));
        Pool.WriteRetainedWord(owner, 0x1C, unchecked((ushort)body.Upward));
        Pool.WriteRetainedWord(owner, 0x20, 0xD0C2);
        PreviousWords(actor, actor.LastOrigin);
        Pool.WriteRetainedByte(owner, 0x26, 1);
        if (actor.Broke)
            Pool.WriteRetainedByte(owner, 0x27, 0x80);
        else if (actor.Health > 0)
            Pool.WriteRetainedByte(owner, 0x27, (byte)actor.Health.Floor());
        Pool.WriteRetainedByte(owner, 0x34, body.Counter);
        Pool.WriteRetainedByte(owner, 0x35, actor.PendingContact ? (byte)1 : (byte)0);
        // $83:DDB3 calls $82:827D. It sets the resistance and clears both
        // acceleration bytes. Only $83:DE1F..DE4F writes the quadrant.
        Pool.WriteRetainedByte(owner, 0x28, 3);
        Pool.WriteRetainedWord(owner, 0x1E, (ushort)(body.SlowdownUpward | body.SlowdownHorizontal << 8));
        if (body.Phase is 4 or 6 or 8 || body.SlowdownHorizontal != 0 || body.SlowdownUpward != 0)
            Pool.WriteRetainedByte(owner, 0x36, body.Quadrant);
        Pool.WriteRetainedWord(owner, 0x37, body.HomeX);
    }

    // $87:E41C..E440 can create a child already beyond the viewport.
    // $83:E450..E4EF still initializes its record before $E437 releases
    // it in the very same dispatcher. A later chase has other fields.
    private void RetainX1TombotBirth(Enemies.Tombot.Tombot child)
    {
        int owner = child.Index;
        var body = child.OriginalControl;
        Selector(child, 0x3A, body.Right ? 0x13 : 0x12);
        Pool.WriteRetainedByte(owner, 0x11, body.Right ? (byte)0x69 : (byte)0x29);
        Pool.WriteRetainedByte(owner, 0x12, 6);
        RetainX1Image(child, body.Animation.Remaining, body.Animation.ScriptAddress, 0x64, body.Animation.Frame | 0x80);
        Pool.WriteRetainedWord(owner, 0x1A, unchecked((ushort)body.Horizontal));
        Pool.WriteRetainedWord(owner, 0x1C, unchecked((ushort)body.Upward));
        Pool.WriteRetainedWord(owner, 0x1E, 0);
        Pool.WriteRetainedWord(owner, 0x20, 0xD16A);
        PreviousWords(child, child.Origin);
        Pool.WriteRetainedByte(owner, 0x26, 2);
        Pool.WriteRetainedByte(owner, 0x27, 1);
        Pool.WriteRetainedByte(owner, 0x28, 1);
        Pool.WriteRetainedByte(owner, 0x30, 0);
        Pool.WriteRetainedByte(owner, 0x33, 8);
        Pool.WriteRetainedByte(owner, 0x34, body.Counter);
        Pool.WriteRetainedByte(owner, 0x35, 0);
        Pool.WriteRetainedByte(owner, 0x37, 0);
        Pool.WriteRetainedByte(owner, 0x39, 0);
        Pool.WriteRetainedByte(owner, 0x3B, 0);
        Pool.WriteRetainedWord(owner, 0x3C, unchecked((ushort)child.Origin.X.Floor()));
    }

    private void RetainX1Buster(BusterWeapon shot)
    {
        int owner = shot.Index;
        switch (shot)
        {
            case BusterLemon { InitialX1GunPose: byte pose } lemon:
                Selector(shot, lemon.DashLemon ? 6 : 0, 0);
                Pool.WriteRetainedByte(owner, 0x3C, pose);
                if (!shot.Alive) return;
                Pool.WriteRetainedByte(owner, 0x11, shot.Direction == Direction.RIGHT ? (byte)0x64 : (byte)0x24);
                Pool.WriteRetainedWord(owner, 0x20, 0xBE1D);
                // $81:A287 retires after movement but before animation.
                // $81:A2BA retires an impact without any displacement.
                bool impact = lemon.State == LemonState.EXPLODING || lemon.PendingX1Impact.HasValue;
                PreviousWords(shot, impact ? shot.Origin : shot.LastOrigin);
                if (lemon.PendingX1Impact is { } point)
                {
                    Pool.WriteRetainedWord(owner, 0x33, unchecked((ushort)point.X.Floor()));
                    Pool.WriteRetainedWord(owner, 0x35, unchecked((ushort)point.Y.Floor()));
                }
                if (!lemon.DashLemon && shot.Velocity.Y == 0)
                {
                    Pool.WriteRetainedWord(owner, 0x1E, 0x4000);
                    int step = (int)shot.FrameCounter - (impact ? 1 : 2);
                    if (step >= 0)
                        RetainX1Image(shot, 2 - (step & 1), (step & 2) == 0 ? 0xA855 : 0xA858, 8,
                            (step & 2) == 0 ? 0x8C : 0x84);
                }
                break;
            case BusterSemiCharged { InitialX1GunPose: byte pose } semi:
                Selector(shot, 1, 0);
                Pool.WriteRetainedByte(owner, 0x3C, pose);
                if (!shot.Alive) return;
                Pool.WriteRetainedByte(owner, 0x10, 0xFF);
                Pool.WriteRetainedByte(owner, 0x11, shot.Direction == Direction.RIGHT ? (byte)0x66 : (byte)0x26);
                Pool.WriteRetainedByte(owner, 0x16, 0x0E);
                Pool.WriteRetainedWord(owner, 0x31, 0xAAF3);
                PreviousWords(shot, shot.Origin);
                // $81:A371 enters sequence one after ten muzzle visits.
                // $81:A331 queues the release one visit after leaving view.
                if (shot.FrameCounter > 10 && !semi.Hitting && !semi.Exploding)
                {
                    Pool.WriteRetainedWord(owner, 0x20, 0xBE31);
                    int tick = (int)((shot.FrameCounter - 10) % 6);
                    int cell = tick switch { 0 or 1 => 0, 2 => 1, 3 or 4 => 2, _ => 3 };
                    RetainX1Image(shot, tick is 0 or 3 ? 2 : 1, 0xAB52 + 3 * cell, 14, cell == 3 ? 5 : 4 + cell);
                }
                break;
            case X1FullCharge full:
                Selector(shot, 3, 0);
                Pool.WriteRetainedByte(owner, 0x3C, full.GunPose);
                break;
        }
    }

    private void RetainTurnCannonShot(TurnCannonShot shot)
    {
        // $87:9AA4 assigns $13/$05. $87:9AF1 writes only $27. The
        // diagonal dispatcher uses literal five and keeps the prior +$0B.
        int owner = shot.Index;
        bool diagonal = shot.Velocity.Y != 0;
        if (diagonal)
            Pool.WriteRetainedByte(owner, 0x0A, 0x27);
        else
            Selector(shot, 0x13, 5);
        Pool.WriteRetainedByte(owner, 0x16, 0x8D);
        Pool.WriteRetainedWord(owner, 0x20, 0xCA57);
        if (!shot.Alive || shot.FrameCounter < 1) return;

        // $83:A65C and $83:AE48 initialize the same combat fields.
        Pool.WriteRetainedByte(owner, 0x12, 2);
        Pool.WriteRetainedWord(owner, 0x26, 0x0202);
        Pool.WriteRetainedByte(owner, 0x28, 1);
        // Both clocks start at 96. $83:A696 advances script five once
        // per horizontal move. $83:AE69 keeps the initial image clock.
        int left = (int)System.Math.Max(0, 97 - shot.FrameCounter);
        Pool.WriteRetainedByte(owner, diagonal ? 0x38 : 0x39, (byte)left);
        int moves = diagonal ? 0 : System.Math.Min(95, 96 - left);
        RetainX1Image(shot, 8 - moves % 8, 0xDD4D, 0x8D, 0x86);
        // Both setup and expiry leave the pre-dispatch origin in place.
        PreviousWords(shot, shot.FrameCounter == 1 || left == 0 ? shot.Origin : shot.LastOrigin);
    }

    private void RetainX1Pickup(Item item, Vector origin)
    {
        int owner = item.Index;
        if (item is HeartTank)
        {
            // $81:E998. The permanent tank's placement bit and pointer
            // are independent of the actor type and are not synthesized.
            Pool.WriteRetainedByte(owner, 0x0A, 0x0B);
            if (!item.Alive) return;
            Pool.WriteRetainedByte(owner, 0x12, 0);
            Pool.WriteRetainedByte(owner, 0x16, 0x38);
            Pool.WriteRetainedWord(owner, 0x20, 0xDAA3);
            Pool.WriteRetainedByte(owner, 0x28, 0);
            if (item.FrameCounter > 1)
                Pool.WriteRetainedWord(owner, 0x1E, 0x37);
            PreviousWords(item, origin);
            if (item.CurrentAnimation?.CurrentFrame is int tick && tick is >= 0 and < 44)
            {
                int image = tick / 11;
                RetainX1Image(item, 11 - tick % 11, 0xBEB6 + 3 * image, 0x38, 0x80 | image);
            }
            return;
        }

        if (!item.UseX1RecoveryMotion || item is not (BigAmmoRecover or SmallAmmoRecover or BigHealthRecover or SmallHealthRecover))
            return;

        bool small = item is SmallAmmoRecover or SmallHealthRecover;
        bool ammo = item is BigAmmoRecover or SmallAmmoRecover;
        // The low subtype bits are also script offsets. Small ammo
        // selects one and small health selects two ($82:E37A..7F).
        int subtype = small ? (ammo ? 1 : 2) : 0;
        Selector(item, ammo ? 1 : 2, (item.SpawnOnNear ? 0x80 : 0) | subtype);
        if (!item.Alive) return;
        PreviousWords(item, origin);

        // Ammo $81:DEB3..DEEF and health $82:E347..E37F share the
        // geometry but select different sheets. Both write the acceleration
        // pair only on the second visit ($81:DF28 and $82:E3BC).
        Pool.WriteRetainedByte(owner, 0x11, 0x24);
        Pool.WriteRetainedByte(owner, 0x12, 0);
        Pool.WriteRetainedByte(owner, 0x16, ammo ? (byte)7 : (byte)0x12);
        Pool.WriteRetainedByte(owner, 0x18, 0);
        Pool.WriteRetainedWord(owner, 0x20, small ? (ushort)0xD89B : (ushort)0xD8A5);
        Pool.WriteRetainedByte(owner, 0x28, 0);
        if (item.FrameCounter > 1)
            Pool.WriteRetainedWord(owner, 0x1E, 0x37);
        if (item.DurationFrameCounter < 2)
            Pool.WriteRetainedByte(owner, 0x26, 0xFF);
        else if (item.DurationFrames is > 0 and <= 255)
            Pool.WriteRetainedByte(owner, 0x26, (byte)System.Math.Max(0, item.DurationFrames - item.DurationFrameCounter + 2));
        Pool.WriteRetainedByte(owner, 0x2F, item.DurationFrameCounter == 0 ? (byte)0x24 : (byte)0);
        if (ammo && !small && item.CurrentAnimation?.CurrentFrame is int frame && frame is >= 0 and < 8)
        {
            int cell = frame / 2;
            RetainX1Image(item, 2 - frame % 2, 0xA819 + 3 * cell, 7, cell == 3 ? 0x82 : 0x81 + cell);
        }
    }

    // $81:9C77 copies facing before the flash's first dispatch. The
    // player's facing can change before retirement, including on a wall.
    private void RetainX1EffectFacing(Entity actor)
    {
        Direction? facing = actor switch
        {
            X1MovementFlash flash => flash.Direction,
            X1DashDust or X1HurtPulse => Engine.Player?.Direction,
            _ => null
        };
        if (facing is not (Direction.LEFT or Direction.RIGHT)) return;
        int bits = actor is X1MovementFlash { WallKick: false } or X1HurtPulse ? 2 : 4;
        Pool.WriteRetainedByte(actor.Index, 0x11, (byte)((facing == Direction.RIGHT ? 0x60 : 0x20) | bits));
    }

    private void RetainX1Effect(Entity actor)
    {
        int owner = actor.Index;
        switch (actor)
        {
            case X1SmallExplosionEffect burst:
                Selector(actor, 2, 5);
                if (!actor.Alive) return;
                Pool.WriteRetainedByte(owner, 0x11, (byte)(0x24 | burst.Layer << 4));
                Pool.WriteRetainedByte(owner, 0x12, 0);
                Pool.WriteRetainedByte(owner, 0x16, 8);
                Pool.WriteRetainedByte(owner, 0x18, 0);
                // $81:EEB2 can cull the initial image. Normal expiry
                // follows the last displayed $AF:A875 entry to $A878.
                if (burst.FrameCounter == 0)
                    RetainX1Image(actor, 1, 0xA85D, 8, 0x85);
                else if (burst.FrameCounter == 21)
                    RetainX1Image(actor, 2, 0xA878, 8, 0x8D);
                break;
            case X1LemonImpact:
                Selector(actor, 9, 1);
                if (!actor.Alive) return;
                Pool.WriteRetainedByte(owner, 0x11, 0x24);
                Pool.WriteRetainedByte(owner, 0x12, 0xFF);
                Pool.WriteRetainedByte(owner, 0x16, 0x17);
                Pool.WriteRetainedByte(owner, 0x18, 0);
                // $81:F043..F053 releases only with the marker and timer 1.
                if (actor.FrameCounter == 6)
                    RetainX1Image(actor, 1, 0xAE5D, 0x17, 0x82);
                break;
            case X1MovementFlash flash:
                Selector(actor, flash.WallKick ? 0x10 : 0x0B, flash.WallKick ? 14 : 1);
                if (!actor.Alive) return;
                Pool.WriteRetainedByte(owner, 0x18, 0);
                if (flash.WallKick)
                    Pool.WriteRetainedByte(owner, 0x12, 2);
                RetainX1Image(actor, flash.Remaining, flash.Cursor, flash.WallKick ? 0x17 : 0x60, flash.Image | 0x80);
                break;
            case X1HurtPulse pulse:
                Selector(actor, 0x0B, 0);
                if (!actor.Alive) return;
                Pool.WriteRetainedByte(owner, 0x18, 0);
                RetainX1Image(actor, pulse.Remaining, pulse.Cursor, 0x60, pulse.Image | 0x80);
                break;
            case Enemies.Tombot.TombotTakeoffDust takeoff:
                // $83:E785 copies the emitter's attributes. $82:F905
                // keeps its priority and facing, then checks the old
                // marker before advancing the animation.
                Selector(actor, 0x31, 0);
                if (!actor.Alive) return;
                Pool.WriteRetainedByte(owner, 0x11, (byte)((takeoff.SourceAttributes & 0x70) | 4));
                Pool.WriteRetainedByte(owner, 0x12, 0);
                Pool.WriteRetainedByte(owner, 0x18, 0);
                Pool.WriteRetainedByte(owner, 0x1F, 0);
                var smoke = takeoff.OriginalControl.Animation;
                RetainX1Image(actor, smoke.Remaining, smoke.ScriptAddress, 0x17, smoke.Frame | 0x80);
                break;
            case Enemies.Tombot.TombotLoad load:
                // $88:EA48 replaces the spawn sequence with the display
                // toggle. $83:E749 stores only +1E, leaving +1F intact.
                var fragment = load.OriginalControl;
                bool front = load.Fragment == XSharp.Gameplay.X1.X1TombotEffectKind.FrontFragment;
                Selector(actor, 0x30, actor.Alive ? (fragment.Parity ? 1 : 0) : (front ? 6 : 5));
                Pool.WriteRetainedByte(owner, 0x11, load.SourceAttributes);
                Pool.WriteRetainedByte(owner, 0x12, front ? (byte)6 : (byte)4);
                if (!actor.Alive) return;
                var image = fragment.Animation;
                RetainX1Image(actor, image.Remaining, image.ScriptAddress, 0x64, image.Frame | 0x80);
                break;
            case Enemies.Bosses.ChillPenguin.PenguinFrozenBlock { Alive: true } ice:
                // The block consumes only the first word. Its second
                // speed word and acceleration still belong to a prior user.
                Pool.WriteRetainedWord(owner, 0x1A, (ushort)ice.Remaining);
                break;
            case Enemies.Snowball.SnowballDebrisEffect piece:
                // $83:F945 reads the variant once. $83:F9AC then replaces
                // it with the slot parity used for alternating visibility.
                var debris = piece.OriginalControl;
                Selector(actor, 0x2B, actor.Alive ? debris.Parity : 0x4B - (int)piece.DebrisType);
                Pool.WriteRetainedWord(owner, 0x0C, 0);
                Pool.WriteRetainedByte(owner, 0x1F, 0);
                if (!actor.Alive) return;
                Pool.WriteRetainedByte(owner, 0x10, debris.Tick);
                Pool.WriteRetainedByte(owner, 0x12, 0);
                RetainX1Image(actor, debris.Remaining, debris.Script, debris.Sheet, debris.Image | 0x80);
                break;
            case Enemies.Snowball.SnowballDustEffect snow:
                Selector(actor, 0x10, 0x27);
                if (!actor.Alive) return;
                // $86:DDBD uses selector 7. The eighth visit reaches the
                // terminal cell. The next visit releases without advancing.
                Pool.WriteRetainedByte(owner, 0x12, 0);
                if (snow.DrawAge < 8)
                    RetainX1Image(actor, 8 - snow.DrawAge, 0xDC8B, 0x8B, 0x8D);
                else
                    RetainX1Image(actor, 0x7F, 0xDC8E, 0x8B, 0x8D);
                break;
            case X1WallSlideDust wall:
                Selector(actor, 0x10, 0x0D);
                if (!actor.Alive) return;
                Pool.WriteRetainedByte(owner, 0x11, (byte)(wall.Direction == Direction.RIGHT ? 0x60 : 0x20));
                Pool.WriteRetainedByte(owner, 0x12, 2);
                Pool.WriteRetainedByte(owner, 0x18, 0);
                RetainX1Image(actor, wall.Flags != 0 ? 2 : wall.Remaining, wall.Cursor, 0x17, wall.Image | 0x80);
                break;
            case X1DashDust dust:
                Selector(actor, 0x31, 0);
                if (!actor.Alive) return;
                Pool.WriteRetainedByte(owner, 0x12, 0);
                Pool.WriteRetainedByte(owner, 0x18, 0);
                Pool.WriteRetainedByte(owner, 0x1F, 0);
                // $82:F905 tests the old marker before advancing again.
                // The host increments its smoke age before testing it.
                RetainX1Image(actor, dust.Flags != 0 ? 2 : dust.Remaining, dust.Cursor, 0x17, dust.Image | 0x80);
                break;
        }
    }
}
