using System.Security.Cryptography;
using XSharp.Enemies.Common.Native;
using XSharp.Enemies.X2;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X2TeleportPlayerTests
{
    // Independent actor observations at the end of the pool pass. The
    // camera scan that places a new actor runs after the current visit.
    internal sealed class Entrants(Func<ushort, ushort, byte> terrain,
        X2AirborneSearchTests.ActorPages pages) : IDisposable
    {
        private X2ActorGraphics reploidPage, diskPage;
        private readonly MemoryStream visits = new();
        private readonly Dictionary<int, HangedReploidMotion> bodies = [];
        private readonly Dictionary<int, SnesObjectSlot> retiredBodies = [];
        private sealed class Hanging
        {
            internal bool Visible, Alerted;
            internal X2ReploidSupport? Support;
        }

        private readonly Dictionary<int, Hanging> hanging = [];
        public List<int> EnemyWork { get; } = [];
        public List<X2Cx4SpriteRecord> Behind { get; } = [];
        public ulong Small;

        public X2SteadyMagneticField? Field;
        public int VisitField(X2NormalGameplayClock run, byte[] image, ref ulong occupied, Span<int> handlers)
        {
            if (Field == null) return 0;
            ushort x = (ushort)(run.Player.Motion.XRaw >> 8), y = (ushort)(run.Player.Motion.YRaw >> 8);
            X2ActorGraphics Page() => X2ActorGraphics.ResolveResource(image, run.Loader, pages.Stage,
                pages.Set, pages.LastResource, 0x3A, 0x3B);
            int count = Field.VisitChildren(true, ref occupied, FractionsY, run.CameraX, run.CameraY,
                x, y, 26, run.Loader.Queue, image, Page, run.NextRandom, handlers, Behind);
            if (!Field.Owner.Retired)
            {
                int? prior = Field.GraphicsSlot;
                handlers[count++] = Field.VisitOwner(ref occupied, Occupied, x, y,
                    image.AsSpan(6 * 32768, 32768), run.Loader.Queue, run.NextRandom, out byte? gravity);
                if (prior.HasValue && Field.Owner.Retired) Occupied &= (ushort)~(1 << prior.Value);
                if (Field.GraphicsActive && Field.GraphicsSlot is int slot) Occupied |= (ushort)(1 << slot);
                if (gravity.HasValue) run.SetFieldGravity(gravity.Value);
            }
            return count + Field.VisitChildren(false, ref occupied, FractionsY, run.CameraX, run.CameraY,
                x, y, 26, run.Loader.Queue, image, Page, run.NextRandom, handlers[count..], Behind);
        }

        public int[] VisitSupports(X2NormalGameplayClock run, ReadOnlySpan<byte> bank)
        {
            var costs = new List<int>();
            foreach (var owner in hanging.Values.OrderBy(h => h.Support?.Slot))
            {
                if (owner.Support is not X2ReploidSupport child) continue;
                var work = X2ReploidWork.VisitSupport(ref child, run.CameraX, run.CameraY, bank);
                owner.Support = child;
                costs.Add(work.HandlerMasterCycles);
                if (work.Sprite is { } sprite)
                    Behind.Add(reploidPage.Pose(sprite));
            }
            return costs.ToArray();
        }

        private readonly List<X2PendingEnemy> queued = [];
        private readonly Dictionary<int, ushort> links = [];
        private readonly List<int> retiring = [];
        private readonly HashSet<int> exploding = [];
        public int SupportsReleased { get; private set; }
        public int BodiesDepleted { get; private set; }
        public readonly X2NormalStageTasks.DashEffect?[] Effects = new X2NormalStageTasks.DashEffect?[40];
        public readonly byte[] FractionsY = new byte[40];
        private readonly List<X2DebrisMotion> fragments = [];
        private readonly List<int> fragmentSlots = [];
        private Vector? explosion;
        private X2ExplosionControl? flash;
        private int flashSlot, expectedFlashSlot;
        private byte flashFlags;
        private int? releasingBody;
        private ulong expectedDebris;
        public bool StartedBurst { get; private set; }
        public readonly List<int> BurstCosts = [];
        public readonly List<X2Cx4SpriteRecord> Chips = [];
        public X2Cx4SpriteRecord? FlashSprite { get; private set; }
        private DiskBoyMotion? disk;
        private GarakutaRobotMotion? robot;
        private int robotSlot;
        private X2ActorGraphics robotPage;
        private X2GarakutaWork robotWork;
        public BinaryWriter? GarakutaLog { private get; init; }

        // $DD57 changes the integer coordinates. Even a dormant
        // header can supply the low bytes for the next placement.
        public void RetainFractions(ReadOnlySpan<byte> ram)
        {
            for (int i = 0; i < 15; i++)
            {
                ushort a = (ushort)(0xD18 + 64 * i);
                retiredBodies[i] = new(a, ram[a + 4], ram[a + 7]);
            }
        }

        private void VisitGarakuta(X2NormalGameplayClock run, ReadOnlySpan<byte> bank, ReadOnlySpan<X2ArmFlightActor> weapons)
        {
            var body = robot!;
            int playerX = run.Player.Motion.XRaw >> 8;
            int priorX = body.Origin.X.RawValue >> 8, priorY = body.Origin.Y.RawValue >> 8;
            short vy = (short)-(body.Velocity.Y.RawValue >> 8);
            byte gravity = body.Gravity;
            if (body.Mode == 4)
            {
                EnemyWork.Add(X2GarakutaWork.Retire(links.Remove(robotSlot)));
                retiredBodies[robotSlot] = new((ushort)(0x0D18 + 64 * robotSlot), (byte)priorX, (byte)priorY);
                Occupied &= (ushort)~(1 << robotSlot);
                robot = null;
                return;
            }
            bool first = body.Mode == 0;
            if (!first && X2GarakutaWork.BeginRetirement((ushort)(priorX >> 8), (ushort)(priorY >> 8),
                run.CameraX, run.CameraY) is int retirement)
            {
                body.RetireForCamera();
                EnemyWork.Add(retirement);
                return;
            }
            body.Advance(playerX, run.LogicCounter, Material, _ => throw new InvalidOperationException(),
                () => throw new InvalidOperationException(), () => throw new InvalidOperationException());
            if (first)
                robotWork = X2GarakutaWork.Initialize((ushort)(priorX >> 8), (ushort)playerX, bank);
            else
            {
                robotWork = X2GarakutaWork.Approach(priorX, priorY, vy, gravity,
                    body.Facing == XSharp.Engine.Direction.RIGHT, run.CameraX, run.CameraY,
                    robotWork.Sprite.HasValue, run.LogicCounter, robotWork.Animation, bank, run.Player, weapons,
                    terrain, out var result);
                Assert.Equal(body.Origin.X.Floor(), result.X);
                Assert.Equal(body.Origin.Y.Floor(), result.Y);
                Assert.Equal(body.Contact, result.Contacts2B);
            }
            if (GarakutaLog != null)
                X2GarakutaWorkTests.Record(GarakutaLog, body, robotWork, robotPage.Flags11);
            EnemyWork.Add(robotWork.HandlerMasterCycles);
            Assert.Equal(Pose(body.Animation), robotWork.Animation);
            if (robotWork.Sprite is { } sprite)
                Behind.Add(robotPage.Pose(sprite).InEnemySlot(robotSlot));
        }

        private DiskBoyProjectileMotion? projectile;
        private X2DiskBoyProjectileWork diskFlight;
        private bool launched;
        public BinaryWriter? FlightLog { private get; init; }
        public int DiskFlightClocks { get; private set; }

        private void VisitDiskFlight(X2NormalGameplayClock run, ReadOnlySpan<byte> bank)
        {
            DiskFlightClocks = 0;
            if (projectile == null) return;
            byte? state = null;
            if (launched)
            {
                state = projectile.State;
                projectile.Advance(new(run.Player.Motion.XRaw >> 8, run.Player.Motion.YRaw >> 8));
            }
            // The measured case has one $1318 projectile. Its owner
            // retains ID $49 when $DB5C clears the placement header.
            launched = true;
            diskFlight = X2DiskBoyProjectileWork.Measure((ushort)projectile.Origin.X.Floor(),
                (ushort)projectile.Origin.Y.Floor(), projectile.Facing == XSharp.Engine.Direction.RIGHT,
                run.CameraX, run.CameraY, state, projectile.State, projectile.Lifetime,
                (short)(projectile.Velocity.X.RawValue >> 8), (short)-(projectile.Velocity.Y.RawValue >> 8),
                run.LogicCounter, diskFlight, run.Player, bank);
            DiskFlightClocks = diskFlight.HandlerMasterCycles;
            Assert.Equal(Pose(projectile.Animation), diskFlight.Animation);
            if (FlightLog != null) X2DiskBoyThrowTests.Record(FlightLog, projectile, diskFlight);
            if (diskFlight.Sprite is { } sprite)
                Behind.Add(diskPage.Pose(sprite) with { OwnerAddress = 0x1318 });
            if (!projectile.Finished) return;
            projectile = null;
            if (disk != null) disk.DiskOutstanding = false;
        }

        private DiskBoyShieldMotion? shield;
        private bool shieldReceiver, removingShield, retiringDisk;
        private int diskSlot, shieldSlot;
        private X2PlayerAnimationState diskPose, shieldPose;
        public X2Cx4SpriteRecord? DiskSprite { get; private set; }
        public X2Cx4SpriteRecord? ShieldSprite { get; private set; }
        public byte? EnemyCue { get; private set; }
        public ushort Occupied { get; private set; }
        public ushort[] Links => links.Values.ToArray();

        public void Place(X2PendingEnemy placement)
        {
            links.Add(placement.Slot, placement.PlacementAddress);
            queued.Add(placement);
            Occupied |= (ushort)(1 << placement.Slot);
        }

        private CollisionData Material(Vector at) =>
            (CollisionData)terrain((ushort)at.X.Floor(), (ushort)at.Y.Floor());

        public void Visit(X2NormalGameplayClock run, byte floor, byte[] game, X2AirborneBusterTask? shot = null,
            Box? box = null, ReadOnlySpan<X2ArmFlightActor> weapons = default, X2CrystalHunterTask? crystal = null)
        {
            EnemyWork.Clear();
            EnemyCue = null;
            StartedBurst = false;
            Behind.Clear();
            VisitDiskFlight(run, game.AsSpan(0x2F * 32768, 32768));
            bool diskDrawn = DiskSprite.HasValue;
            DiskSprite = ShieldSprite = null;
            int x = run.Player.Motion.XRaw >> 8;
            if (crystal?.ReleasedBodySlot is int released)
            {
                Assert.Equal(diskSlot, released);
                Assert.NotNull(disk);
                Assert.Null(shield);
                Assert.True(links.Remove(released));
                retiredBodies[released] = new((ushort)(0x0D18 + 64 * released),
                    (byte)(disk.Origin.X.RawValue >> 8), (byte)(disk.Origin.Y.RawValue >> 8));
                Occupied &= (ushort)~(1 << released);
                disk = null;
            }
            foreach (int slot in retiring)
            {
                if (releasingBody == slot)
                {
                    EnemyWork.Add(X2ReploidWork.EndBurst(links.ContainsKey(slot), Small, out expectedDebris));
                    releasingBody = null;
                }
                else
                    EnemyWork.Add(X2ReploidWork.Retire(links.ContainsKey(slot)));
                Assert.Null(hanging[slot].Support);
                hanging.Remove(slot);
                // $00:DB5C clears the header, leaving the subpixels available
                // when $00:DD63 later overwrites only the integer coordinates.
                var origin = bodies[slot].Origin;
                retiredBodies[slot] = new((ushort)(0x0D18 + 64 * slot),
                    (byte)(origin.X.RawValue >> 8), (byte)(origin.Y.RawValue >> 8));
                bodies.Remove(slot);
                links.Remove(slot);
                Occupied &= (ushort)~(1 << slot);
            }
            retiring.Clear();
            bool entering = false;
            foreach (var placement in queued)
            {
                var origin = new Vector(placement.X, placement.Y);
                if (retiredBodies.TryGetValue(placement.Slot, out var retained))
                    origin = retained.ApplyFractions(origin);
                if (placement.Id == 0x16)
                {
                    Assert.Null(robot);
                    robotSlot = placement.Slot;
                    robotPage = X2ActorGraphics.Resolve(game, run.Loader, pages.Stage,
                        pages.Set, pages.LastResource, 0x16, 0x1F);
                    robot = new(origin);
                }
                else if (placement.Id == 0x11)
                {
                    reploidPage = pages.Reploid(game, run.Loader);
                    bodies.Add(placement.Slot, new(origin));
                }
                else
                {
                    Assert.Equal(0x49, placement.Id);
                    diskPage = pages.DiskBoy(game, run.Loader);
                    Assert.Null(disk);
                    Assert.Null(projectile);
                    entering = true;
                    diskSlot = placement.Slot;
                    disk = new(origin, x);
                    shieldSlot = Enumerable.Range(0, 15).First(i => (Occupied & (1 << i)) == 0);
                    Occupied |= (ushort)(1 << shieldSlot);
                    shield = new(default, disk.Facing);
                }
            }

            X2DiskBoyHopWork? retirement = null;
            if (disk != null && shield != null && !entering && crystal == null)
                retirement = retiringDisk
                    ? X2DiskBoyHopWork.Retire(links.ContainsKey(diskSlot))
                    : X2DiskBoyHopWork.BeginRetirement((ushort)disk.Origin.X.Floor(), (ushort)disk.Origin.Y.Floor(),
                        run.CameraX, run.CameraY);
            for (int i = 0; i < 15; i++)
            {
                if (retirement is { } leaving && (i == diskSlot || i == shieldSlot))
                    EnemyWork.Add(i == diskSlot ? leaving.BodyMasterCycles : leaving.ShieldMasterCycles);
                else if (robot != null && i == robotSlot)
                    VisitGarakuta(run, game.AsSpan(0x2F * 32768, 32768), weapons);
                else if (bodies.TryGetValue(i, out var body))
                    VisitBody(run, i, body, shot, box, game,
                        crystal?.Weapon is { } current ? [current] : weapons);
                else if (Field?.GraphicsSlot == i && Field.GraphicsActive)
                {
                    EnemyWork.Add(Field.VisitGraphics(Occupied, run.CameraX, game, run.Loader.Queue));
                    if (!Field.GraphicsActive) Occupied &= (ushort)~(1 << i);
                }
                else if (disk != null && i == diskSlot)
                {
                    if (crystal is { Captured: true } && crystal.TargetSlot == i)
                    {
                        var frozen = X2DiskBoyGuardWork.Frozen((ushort)disk.Origin.X.Floor(),
                            (ushort)disk.Origin.Y.Floor(), disk.Facing == XSharp.Engine.Direction.RIGHT,
                            run.CameraX, run.CameraY, game.AsSpan(0x2F * 32768, 32768));
                        EnemyWork.Add(frozen.HandlerMasterCycles);
                        DiskSprite = frozen.InSlot(diskPage, i);
                        diskPose = frozen.Animation;
                        continue;
                    }
                    byte timer = disk.Timer;
                    byte oldStep = disk.Step;
                    bool hopping = disk.State == 6;
                    bool throwing = disk.State == 4;
                    byte fired = 0;
                    if (!entering)
                        fired = disk.Advance(x, 0, floor, run.NextRandom, Material);
                    var bank = game.AsSpan(0x2F * 32768, 32768);
                    X2DiskBoyGuardWork work;
                    if (disk.State == 6)
                    {
                        ushort at = (ushort)disk.Origin.X.Floor();
                        bool right = disk.Facing == XSharp.Engine.Direction.RIGHT;
                        if (!hopping)
                            work = X2DiskBoyGuardWork.StartHop(at, (ushort)disk.Origin.Y.Floor(), right,
                                diskDrawn, run.CameraX, run.CameraY, timer, disk.ProximityBand, bank,
                                run.Player, weapons);
                        else
                        {
                            var hop = X2DiskBoyHopWork.Measure(at, disk.Origin.Y.RawValue >> 8,
                                (short)-(disk.Velocity.Y.RawValue >> 8), right, diskDrawn, 0,
                                run.CameraX, run.CameraY, run.Player, weapons, terrain);
                            work = new(hop.BodyMasterCycles, diskPose, hop.Sprite);
                        }
                    }
                    else if (throwing || disk.State == 4)
                    {
                        ushort px = (ushort)disk.Origin.X.Floor(), py = (ushort)disk.Origin.Y.Floor();
                        bool right = disk.Facing == XSharp.Engine.Direction.RIGHT;
                        int? slot = null;
                        work = throwing
                            ? X2DiskBoyGuardWork.Throw(px, py, right, diskDrawn, run.CameraX, run.CameraY, diskPose,
                                bank, run.Player, weapons, (byte)(projectile == null ? 0 : 1), out slot)
                            : X2DiskBoyGuardWork.StartThrow(px, py, right, diskDrawn, run.CameraX, run.CameraY,
                                timer, disk.ProximityBand, bank, run.Player, weapons);
                        Assert.Equal(disk.RequestsDisk, slot.HasValue);
                        if (disk.RequestsDisk)
                        {
                            EnemyCue = fired;
                            Assert.Equal(0, slot);
                            // Enemy projectiles run before their owners. A new
                            // child first initializes on the following visit.
                            Assert.Null(projectile);
                            launched = false;
                            projectile = new(disk.Origin, disk.Facing);
                        }
                    }
                    else if (entering)
                    {
                        work = X2DiskBoyGuardWork.Initialize(bank, (ushort)(Occupied & ~(1 << shieldSlot)), out int child);
                        Assert.Equal(shieldSlot, child);
                    }
                    else if (crystal != null && disk.ShieldCondition == 0)
                    {
                        work = X2DiskBoyGuardWork.Unshielded((ushort)disk.Origin.X.Floor(),
                            (ushort)disk.Origin.Y.Floor(), disk.Facing == XSharp.Engine.Direction.RIGHT, diskDrawn,
                            run.CameraX, run.CameraY, oldStep, diskPose, bank, run.Player, crystal.Weapon, out bool hit);
                        if (hit)
                        {
                            crystal.CaptureBody(i, disk.Origin);
                            EnemyCue = 0x20;
                        }
                    }
                    else
                    {
                        Assert.Equal((2, 2), ((int)disk.State, (int)disk.Step));
                        work = X2DiskBoyGuardWork.Guard((ushort)disk.Origin.X.Floor(), (ushort)disk.Origin.Y.Floor(),
                            disk.Facing == XSharp.Engine.Direction.RIGHT, diskDrawn, run.CameraX, run.CameraY,
                            timer, diskPose, bank, run.Player, weapons);
                    }
                    EnemyWork.Add(work.HandlerMasterCycles);
                    DiskSprite = work.InSlot(diskPage, i);
                    diskPose = work.Animation;
                    Assert.Equal(Pose(disk.Animation), diskPose);
                    Record(i, 0x49, disk.State, disk.Step, disk.Origin, disk.Animation);
                }
                else if (disk != null && shield != null && i == shieldSlot)
                {
                    bool right = disk.Facing == XSharp.Engine.Direction.RIGHT;
                    if (crystal is { Captured: true } && crystal.TargetSlot == diskSlot)
                    {
                        EnemyWork.Add(X2DiskBoyGuardWork.FrozenOwnerShield(removingShield));
                        if (removingShield)
                        {
                            shield = null;
                            Occupied &= (ushort)~(1 << shieldSlot);
                        }
                        removingShield = true;
                        continue;
                    }
                    var owner = new DiskBoyShieldOwner(disk.Origin, disk.Facing, disk.Animation.Flags,
                        disk.ShieldCondition, disk.ShieldVisible, true);
                    X2DiskBoyGuardWork work;
                    if (crystal != null && shield.State == 0)
                    {
                        work = X2DiskBoyGuardWork.ShieldContact((ushort)disk.Origin.X.Floor(),
                            (ushort)disk.Origin.Y.Floor(), right, shieldReceiver, run.CameraX, run.CameraY,
                            shieldPose, run.Player, crystal.Weapon, out bool lost);
                        if (lost)
                        {
                            shield.QueueLethalHit();
                            crystal.DepleteShield((ushort)disk.Origin.X.Floor(), (ushort)disk.Origin.Y.Floor(), right);
                        }
                        byte cue = shield.Advance(owner);
                        if (cue != 0) EnemyCue = cue;
                        if (shield.OwnerConditionWrite is byte condition) disk.ShieldCondition = condition;
                    }
                    else if (crystal != null && shield.State == 2)
                    {
                        byte step = shield.Step;
                        shield.Advance(owner);
                        work = X2DiskBoyGuardWork.LiftShield((ushort)shield.Origin.X.Floor(),
                            (ushort)shield.Origin.Y.Floor(), right, run.CameraX, run.CameraY,
                            step, shieldPose, game.AsSpan(0x2F * 32768, 32768));
                    }
                    else
                    {
                        if (!entering) shield.Advance(owner);
                        work = disk.State is 6 or 4
                            ? new X2DiskBoyGuardWork(X2DiskBoyHopWork.HiddenShieldMasterCycles, shieldPose, null)
                            : entering ? X2DiskBoyGuardWork.InitializeShield(game.AsSpan(0x2F * 32768, 32768))
                            : X2DiskBoyGuardWork.Follow((ushort)shield.Origin.X.Floor(), (ushort)shield.Origin.Y.Floor(),
                                right, shieldReceiver, run.CameraX, run.CameraY, shieldPose, run.Player, weapons);
                    }
                    EnemyWork.Add(work.HandlerMasterCycles);
                    ShieldSprite = work.Sprite is { } sprite ? diskPage.Pose(sprite).InEnemySlot(i) : null;
                    // $8ECC clears only the draw bit during a hop or throw.
                    if (disk.State is not (4 or 6)) shieldReceiver = ShieldSprite.HasValue;
                    shieldPose = work.Animation;
                    Assert.Equal(Pose(shield.Animation), shieldPose);
                    Record(i, 0x4A, shield.State, shield.Step, shield.Origin, shield.Animation);
                }
            }
            if (retiringDisk)
            {
                Assert.NotNull(disk);
                Assert.True(links.Remove(diskSlot));
                Occupied &= (ushort)~((1 << diskSlot) | (1 << shieldSlot));
                disk = null;
                shield = null;
                shieldReceiver = false;
            }
            retiringDisk = retirement != null && !retiringDisk;
            visits.WriteByte(0xFF);
            queued.Clear();
        }

        private static X2PlayerAnimationState Pose(NativeSpriteAnimation anim) =>
            new(anim.Remaining, anim.Flags, (byte)(anim.Frame | 128), (ushort)anim.ScriptAddress);

        private void VisitBody(X2NormalGameplayClock run, int slot, HangedReploidMotion body,
            X2AirborneBusterTask? shot, Box? box, byte[] game, ReadOnlySpan<X2ArmFlightActor> weapons)
        {
            // $01:C27B and $01:C291 keep the last pose and location.
            // This digest observes the original body slot, excluding the
            // separately allocated explosion, pickup and fragment slots.
            if (exploding.Remove(slot))
            {
                Assert.Null(explosion);
                Assert.Equal(0, HangedReploid.SelectRowZeroDrop((byte)run.NextRandom()));
                Assert.Equal(0x79B9, run.Seed);
                EnemyWork.Add(X2ReploidWork.BeginBurst((ushort)body.Origin.X.Floor(),
                    (ushort)(run.Player.Motion.XRaw >> 8), Small, out int? index));
                Assert.True(index.HasValue);
                expectedFlashSlot = index.Value;
                StartedBurst = true;
                releasingBody = slot;
                explosion = body.Origin;
                Record(slot, 0x11, 2, body.Step, body.Origin, body.Animation);
                retiring.Add(slot);
                return;
            }

            int playerX = run.Player.Motion.XRaw >> 8;
            byte state = body.State, step = body.Step;
            bool initial = queued.Any(placement => placement.Slot == slot);
            var previous = Pose(body.Animation);
            ushort priorX = (ushort)body.Origin.X.Floor();
            int priorY = body.Origin.Y.RawValue >> 8;
            var field = new X2ReploidField(0, (byte)(Field?.Applied ?? 0));
            field.Sample(priorX, out byte gravity);
            byte hop = body.Hop, wait = body.Wait;
            bool right = body.Facing == XSharp.Engine.Direction.RIGHT;
            short priorXSpeed = (short)(body.Velocity.X.RawValue >> 8);
            int priorXRaw = body.Origin.X.RawValue >> 8;
            short priorVelocity = (short)-(body.Velocity.Y.RawValue >> 8);
            byte cue = 0;
            if (!initial)
                cue = body.Advance(playerX, Material, gravity, checkHangingShots: position =>
                {
                    if (box is not Box weapon) return;
                    var zone = HangedReploid.SelectHitZone(weapon, position, body.State, body.Step);
                    if (zone == HangedReploidHitZone.None) return;
                    Assert.Equal(HangedReploidHitZone.Support, zone);
                    body.QueueHit(zone);
                    Assert.True(shot!.ConfirmPrimaryDepletion(position + HangedReploid.SupportBox));
                    SupportsReleased++;
                });

            var bank = game.AsSpan(0x2F * 32768, 32768);
            if (initial) hanging.Add(slot, new());
            var info = hanging[slot];
            var x = (ushort)body.Origin.X.Floor();
            var y = (ushort)body.Origin.Y.Floor();
            X2ReploidWork cost;
            if (initial)
                cost = X2ReploidWork.Initialize(bank);
            else if (state == 0)
            {
                cost = X2ReploidWork.RequestSupport(x, y, run.CameraX, run.CameraY,
                    previous, bank, ref Small, out info.Support, field);
                if (!cost.Retiring)
                    Assert.NotNull(info.Support);
            }
            else if (state == 2)
            {
                var support = info.Support!.Value;
                cost = X2ReploidWork.Hanging(x, y, run.CameraX, run.CameraY, info.Visible, previous,
                    bank, run.Player, ref support, ref info.Alerted, weapons, field, priorX);
                info.Support = cost.KeepSupport(ref Small, support);
            }
            else if (state == 4 && step == 0)
            {
                cost = X2ReploidWork.Unlink(x, y, run.CameraX, run.CameraY, info.Visible, previous,
                    bank, run.Player, info.Support!.Value, ref Small, weapons, field);
                info.Support = null;
            }
            else if (state == 4 && step == 2)
            {
                cost = X2ReploidWork.Fall(x, priorY, priorVelocity, run.CameraX, run.CameraY,
                    info.Visible, previous, bank, run.Player, terrain, out int expectedY,
                    out short expectedVelocity, out bool landed, weapons);
                Assert.Equal(expectedY, body.Origin.Y.RawValue >> 8);
                Assert.Equal(expectedVelocity, -(body.Velocity.Y.RawValue >> 8));
                Assert.Equal(landed, body.Step == 4);
            }
            else if (state == 4 && step == 10)
            {
                cost = X2ReploidWork.Jump(priorXRaw, priorY, priorXSpeed, priorVelocity, right, info.Visible,
                    run.CameraX, run.CameraY, previous, bank, run.Player, terrain, out var next, weapons, field);
                Assert.Equal((body.Origin.X.RawValue >> 8, body.Origin.Y.RawValue >> 8), (next.XRaw, next.YRaw));
                Assert.Equal(body.Step == 12, next.Landed);
            }
            else if (state == 4 && step is 4 or 6 or 8 or 12)
            {
                cost = X2ReploidWork.PrepareHop(step, x, y, right, info.Visible, run.CameraX, run.CameraY,
                    previous, bank, run.Player, weapons, out byte after, out bool facing, field, hop, wait);
                Assert.Equal((body.Step, body.Facing == XSharp.Engine.Direction.RIGHT), (after, facing));
            }
            else
                throw new InvalidOperationException("Unreviewed Reploid action in the entrance.");

            if (cue != 0)
            {
                Assert.Null(EnemyCue);
                EnemyCue = cue;
            }
            Assert.Equal(Pose(body.Animation), cost.Animation);
            EnemyWork.Add(cost.HandlerMasterCycles);
            info.Visible = cost.Sprite.HasValue;
            if (cost.Sprite is { } sprite)
                Behind.Add(reploidPage.Pose(sprite).InEnemySlot(slot));

            if (body.Released && body.Step != 0 && box is Box active)
            {
                var receiver = body.Origin + new Box(-5, -16, 10, 32);
                if (X2BusterControl.Intersects(active, receiver))
                {
                    // The ordinary $11 row accepts one full arm shot.
                    Assert.Equal(8, body.Health);
                    Assert.True(BusterProfile.X2.GetDamage(PlayerWeaponKind.Charged) >= body.Health);
                    Assert.True(shot!.ConfirmPrimaryDepletion(receiver));
                    exploding.Add(slot);
                    BodiesDepleted++;
                }
            }

            if (X2ActorCulling.IsOutsideCamera(body.Origin.X.Floor(), body.Origin.Y.Floor(),
                    run.CameraX, run.CameraY))
                retiring.Add(slot);
            Record(slot, 0x11, exploding.Contains(slot) ? (byte)0 : body.State, body.Step, body.Origin, body.Animation);
        }

        public void VisitExplosion(X2NormalGameplayClock run, ref ulong occupied, ReadOnlySpan<byte> bank)
        {
            static X2PlayerAnimationState State(X2AnimationCursor animation) =>
                new(animation.Remaining, animation.Flags, (byte)(animation.Frame | 128), animation.ScriptAddress);

            BurstCosts.Clear();
            Chips.Clear();
            FlashSprite = null;
            for (int n = 0; n < fragments.Count; n++)
            {
                var piece = fragments[n];
                var before = State(piece.Animation);
                Assert.True(piece.Step(run.CameraX, run.CameraY));
                var work = X2ReploidWork.Fragment((ushort)(0x1818 + fragmentSlots[n] * 32), piece.Counter,
                    piece.Origin.X.RawValue >> 8, piece.Origin.Y.RawValue >> 8, piece.VelocityX, piece.VelocityY,
                    false, run.CameraX, run.CameraY, before, bank);
                Assert.Equal(State(piece.Animation), work.Animation);
                BurstCosts.Add(work.HandlerMasterCycles);
                if (work.Sprite is { } chip) Chips.Add(reploidPage.Pose(chip));
            }
            if (explosion is not Vector origin) return;
            if (flash == null) flashFlags = (byte)((run.Player.Flags11 & 0x30) | 4);
            var light = X2ReploidWork.VisitFlash((ushort)origin.X.Floor(), (ushort)origin.Y.Floor(),
                run.CameraX, run.CameraY, flashFlags, flash == null ? null : State(flash.Animation), bank);
            BurstCosts.Insert(0, light.HandlerMasterCycles);
            if (flash == null)
            {
                // $01:C27B has allocated the explosion before this
                // small-object pass. Its fragments start one visit later.
                flashSlot = Reserve(ref occupied);
                Assert.Equal(expectedFlashSlot, flashSlot);
                flash = new();
                FlashSprite = light.Sprite?.InSmallSlot(flashSlot);
                Assert.Equal(State(flash.Animation), light.Animation);
                return;
            }
            FlashSprite = light.Sprite?.InSmallSlot(flashSlot);
            bool live = flash.Step(previouslyVisible: true);
            Assert.Equal(State(flash.Animation), light.Animation);
            Assert.Equal(live, light.Sprite.HasValue);
            if (!live)
            {
                occupied &= ~(1UL << flashSlot);
                explosion = null;
                flash = null;
                return;
            }
            if (fragments.Count > 0) return;
            ulong previous = occupied;
            for (byte id = 0x99; id >= 0x94; id--)
            {
                int i = Reserve(ref occupied);
                // The slot's old fractional Y survives both the earlier
                // dash smoke and the stationary air-dash effects.
                var slot = new SnesObjectSlot((ushort)(0x1818 + i * 32), 0,
                    FractionsY[i]);
                var piece = new X2DebrisMotion();
                piece.Initialize(slot.ApplyFractions(origin), id, run.NextRandom);
                var work = X2ReploidWork.StartFragment(id, bank);
                Assert.Equal(State(piece.Animation), work.Animation);
                Assert.Null(work.Sprite);
                BurstCosts.Add(work.HandlerMasterCycles);
                fragments.Add(piece);
                fragmentSlots.Add(i);
            }
            Assert.Equal(expectedDebris, occupied ^ previous);
            Assert.Equal(0x2F44, run.Seed);

            static int Reserve(ref ulong used)
            {
                int slot = System.Numerics.BitOperations.TrailingZeroCount(~used);
                Assert.InRange(slot, 0, 39);
                used |= 1UL << slot;
                return slot;
            }
        }

        // $02 releases its slot on the end marker. A later $3B scan
        // sees that vacancy, even while the six fragments remain live.
        public void RecordSmallOwners(BinaryWriter writer, X2TracerPlacement? tracer)
        {
            if (flash != null)
            {
                var animation = flash.Animation;
                writer.Write((byte)flashSlot);
                writer.Write((byte)2);
                writer.Write((byte)5);
                writer.Write(animation.Remaining);
                writer.Write(animation.ScriptAddress);
                writer.Write(animation.Frame);
                writer.Write(animation.Flags);
            }
            if (tracer is { } marker)
            {
                writer.Write(marker.Slot);
                writer.Write((byte)0x3B);
                writer.Write((byte)0);
                writer.Write(marker.X);
                writer.Write(marker.Y);
                writer.Write(marker.PlacementAddress);
            }
            writer.Write((byte)0xFF);
        }

        public void RecordFragments(BinaryWriter writer)
        {
            for (int i = 0; i < fragments.Count; i++)
            {
                var piece = fragments[i];
                writer.Write((byte)fragmentSlots[i]);
                writer.Write((byte)((fragmentSlots[i] & 1) << 5)); // $F10F stores slot parity.
                foreach (int raw in new[] { piece.Origin.X.RawValue, piece.Origin.Y.RawValue })
                {
                    writer.Write((byte)(raw >> 8));
                    writer.Write((ushort)(raw >> 16));
                }
                writer.Write(piece.VelocityX);
                writer.Write(piece.VelocityY);
                writer.Write(piece.Animation.Remaining);
                writer.Write(piece.Animation.Frame);
                writer.Write(piece.Animation.Flags);
            }
            writer.Write((byte)255);
        }

        public X2AirborneSearchTests.Approach Transfer(ushort seed)
        {
            Assert.Equal(6, fragments.Count);
            Assert.Equal(new[] { 2, 3, 4, 5, 6, 7 }, fragmentSlots);
            Assert.Null(flash);
            Assert.Empty(queued);
            return new(Assert.Single(bodies.Values), disk!, shield!, shieldReceiver, fragments.ToArray(), seed)
            {
                RetiredBodies = retiredBodies,
                DiskSlot = diskSlot, ShieldSlot = shieldSlot, SurvivorSlot = Assert.Single(bodies.Keys),
                Pages = pages, DiskPage = diskPage, ReploidPage = reploidPage
            };
        }

        public void RestartDigest() => visits.SetLength(0);

        private void Record(int slot, byte id, byte action, byte step, Vector at, NativeSpriteAnimation animation)
        {
            visits.WriteByte((byte)slot);
            visits.WriteByte(id);
            visits.WriteByte(action);
            visits.WriteByte(step);
            foreach (int raw in new[] { at.X.RawValue, at.Y.RawValue })
            {
                visits.WriteByte((byte)(raw >> 8));
                visits.WriteByte((byte)(raw >> 16));
                visits.WriteByte((byte)(raw >> 24));
            }
            visits.WriteByte(animation.Frame);
            visits.WriteByte(animation.Remaining);
            visits.WriteByte(animation.Flags);
        }

        public string Digest() => Convert.ToHexString(SHA256.HashData(visits.ToArray()));

        public void Dispose() => visits.Dispose();
    }
}
