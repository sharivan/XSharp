"""Shared X3 actor and item controls for the private Catfish .NET recordings."""
import os

from native_placements import DIRECTORIES, decode_directory
from test_x3_catfish_managed_arm import position, speed, stock, word
from test_x3_catfish_managed_fang_admission import RETAINED, SLOTS
from test_x3_catfish_managed_fang_full import LEFT, grid


BIN = os.environ.get("XSHARP_TEST_X3_EARTH_MANAGED")
FIRST = 0x0D18
ACTORS = (*range(FIRST + 64, 0x10D8, 64), *range(0x1318, 0x1518, 64))


def opening(image, r, first, energy, extra=()):
    """Build one controlled start from the save, foreground cells and four ROM placements."""
    stage = decode_directory(image, DIRECTORIES["X3"])[5][-1]
    markers = [m for m in stage if m.kind == 3 and LEFT <= m.x < 2432 and 992 <= m.y < 1280]
    if [(m.index, m.selector, m.parameter) for m in markers] != [(62, 17, 0), (63, 6, 0), (64, 6, 0), (65, 17, 0)]:
        raise ValueError("Unexpected Catfish enemy list")
    # grid() queries relative to the original Fang column, 144 px from the left.
    # Move the lookup cursor only, keeping the playfield and actual player untouched.
    cursor = bytearray(r)
    cursor[0x09DD:0x09DF] = (LEFT + 144).to_bytes(2, "little")
    return [
        first, r[0x09CC], word(r, 0x09DD) & 15, r[0x09DC], word(r, 0x09E0) & 15, r[0x09DF],
        r[0x09E9] & 64, r[0x0A27], word(r, energy) & 16383, 0, *stock(r),
        *(r[m + i] for m in SLOTS for i in RETAINED), (word(r, 0x09DD) & ~15) - LEFT, r[0x09FF], *extra,
        *(r[m + i] for m in (FIRST, *ACTORS) for i in (0, 1, 4, 7)),
        *grid(image, cursor), *(value for m in markers for value in (m.selector, m.x - LEFT, m.y - 896)),
    ]


def parse(rows, t):
    return actor_fields(*next(rows).split(";"), t)


def actor_fields(header, actors, t):
    index, state, *fields = header.split()
    if int(index) != t or len(fields) != 17:
        raise ValueError(f"Unexpected player response at {t}")
    result = {}
    for entry in actors.split("|"):
        if entry:
            slot, *record = map(int, entry.split())
            if slot in result or slot not in ACTORS:
                raise ValueError(f"Unexpected or repeated slot at {t}")
            result[slot] = record
    return state, list(map(int, fields)), result


def native(r, m):
    kind, active = r[m + 10], int(r[m + 1] != 0)
    fields = [kind, active, (position(r, m + 5) >> 8) - (LEFT << 8), (position(r, m + 8) >> 8) - (896 << 8)]
    if not active:
        return fields
    hp = r[m + 39] & 127
    fields.extend([hp, r[m + 23] & 127, int(bool(r[m + 17] & 64))])
    vx, vy = speed(r, m + 26) >> 8, speed(r, m + 28) >> 8
    if kind == 9:
        return [*fields, r[m + 19], (vx > 0) - (vx < 0), vx, vy]
    fields.extend([vx, vy])
    retiring = r[m + 1] == 4
    if kind == 17:
        return [*fields, r[m + 19], r[m + 48], r[m + 55], r[m + 2], int(bool(r[m + 58])),
                int(retiring and hp != 0), int(retiring and hp == 0)]
    if kind == 6:
        phase = {(0, 0): 0, (2, 0): 1, (2, 1): 2, (2, 2): 3, (2, 3): 4, (4, 0): 5, (6, 0): 6}[r[m + 2], r[m + 53]]
        return [*fields, phase, 4 if retiring else 0, r[m + 57], r[m + 54], r[m + 55], r[m + 56], 1 - r[m + 3]]
    if kind == 3:
        return [*fields, int(retiring), 0]  # Explosion visits are checked separately.
    if kind == 4:
        variant = r[m + 11]
        return [*fields, r[m + 57], r[m + 58], int(retiring), 1 - (variant & 1), variant >> 7]
    raise ValueError(f"Unexpected actor {kind} at {m:04X}")


PROGRAM = r"""
using XSharp.Enemies.X3;
using System.Reflection;
using System.Runtime.Loader;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.IO;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.World;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

string directory = Console.ReadLine()!;
AssemblyLoadContext.Default.Resolving += (context, name) =>
{
    string path = Path.Combine(directory, name.Name + ".dll");
    return File.Exists(path) ? context.LoadFromAssemblyPath(path) : null;
};
var tests = Assembly.LoadFile(Path.Combine(directory, "XSharp.Tests.dll"));
var type = tests.GetType("XSharp.Tests.LadderGapPhysicsTests", true)!;
const BindingFlags instance = BindingFlags.Instance | BindingFlags.NonPublic;
string? line;
while ((line = Console.ReadLine()) != null)
{
    var parts = line.Split(' ', 2);
    bool endSpark = parts[0] is "spark-owner" or "spark-both";
    bool visitSpark = parts[0] is "spark-visit" or "spark-both";
    bool inspectDash = endSpark || visitSpark || parts[0] == "spark-control";
    bool frozenEffects = inspectDash || parts[0] == "fragment-held";
    bool motionCamera = frozenEffects || parts[0] == "fragment-motion";
    bool inspectFragments = motionCamera || parts[0] == "fragment-old";
    bool mirrorAll = parts[0] == "rotor-mirror";
    bool mirrorActive = parts[0] == "rotor-flight";
    bool admitRotor = mirrorAll || mirrorActive || parts[0] is "rotor-hit" or "rotor-both";
    bool positiveResponse = mirrorAll || mirrorActive || parts[0] is "rotor-response" or "rotor-both";
    bool inspectRotor = admitRotor || positiveResponse || parts[0] == "rotor-control";
    if (inspectFragments || inspectRotor) parts[0] = "charged";
    bool deferred = parts[0] is "charged-late" or "charged";
    bool samePass = parts[0] is "charged-child" or "charged";
    bool chargeRun = parts[0] == "charged-control" || deferred || samePass;
    bool stride = parts[0] == "stride" || chargeRun;
    bool frost = parts[0] switch
    {
        "frost" or "stride" or "charged-control" or "charged-child" or "charged-late" or "charged" => true,
        "fang" => false,
        _ => throw new ArgumentException("Unknown control")
    };
    int[] v = Array.ConvertAll(parts[1].Split(' '), int.Parse);
    using var suite = (IDisposable)Activator.CreateInstance(type)!;
    var engine = (BaseEngine)type.GetField("engine", instance)!.GetValue(suite)!;
    engine.PlayerProfile = PlayerProfile.X3;
    engine.UpdatePlayerPhysicsBeforeActors = true;
    typeof(BaseEngine).GetProperty("World")!.SetValue(engine, new World(3, 5));
    typeof(BaseEngine).GetField("partition", instance)!.SetValue(
        engine, new Partition<Entity>(new Box(0, 0, 1280, 768), 3, 5));
    engine.Camera.Size = (256, 224);
    T Get<T>(string key) => (T)typeof(BaseEngine).GetField(key, instance)!.GetValue(engine)!;
    var sheets = Get<List<SpriteSheet>>("spriteSheets");
    var names = Get<Dictionary<string, int>>("spriteSheetsByName");
    sheets[names["X"]].AddFrameSquence("Shooting").AddFrame(new Box(0, 0, 32, 34), Consts.HITBOX, 6, true);
    var player = (Player)type.GetMethod("PrepareCrablasterHost", instance)!.Invoke(suite, null)!;
    type.GetMethod("Set", instance)!.Invoke(suite, new object[] {
        "mmx", DispatchProxy.Create<IRomLevelRuntime, Level>() });
    if (engine.CurrentGame != OriginalGame.X3) throw new InvalidOperationException("Expected X3");
    player.ApplyConsolePhysics(engine.PlayerPhysics);
    engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X3));
    engine.TrySetWeaponEnergy(BaseEngine.TornadoFangWeaponId, frost ? 0 : v[8]);
    var screen = typeof(BaseEngine).GetMethod("HandleScreenEffects", instance)!;
    if (frost)
    {
        engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X3));
        type.GetMethod("RegisterFrostShield", instance)!.Invoke(suite, null);
        engine.TrySetWeaponEnergy(BaseEngine.FrostShieldWeaponId, v[8]);
        engine.HealthCapacity = 22;
        type.GetMethod("Set", instance)!.Invoke(suite, new object[] { "aliveEntities", new EntitySet<Entity>() });
        // Recovery can now complete late effect spawns on a held frame.
        type.GetMethod("Set", instance)!.Invoke(suite, new object[] { "sprites",
            Enumerable.Range(0, Consts.NUM_SPRITE_LAYERS).Select(_ => new List<Sprite>()).ToArray() });
        var fading = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FadingControl))!;
        if (fading.GetValue(engine) == null)
            fading.SetValue(engine, Activator.CreateInstance(fading.PropertyType));
    }
    if (!engine.TrySelectWeapon(null!)) throw new InvalidOperationException("Expected Buster");
    var tick = player.GetType().GetMethod("Tick", instance)!;
    var effects = sheets[names["X Effects"]];
    foreach (var key in new[] { "DashSmokeEffect", "DashSparkEffect", "PreDashSparkEffect" })
        effects.AddFrameSquence(key).AddFrame(new Box(0, 0, 8, 8), Box.EMPTY_BOX, 1, false);

    void Call(string name) => player.GetType().GetMethod(name, instance)!.Invoke(player, null);
    Call("ClearFloorContact");
    player.Origin = new Vector(FixedSingle.FromPixelsAndSubPixels(v[45] + v[2], (byte)v[3]),
                               FixedSingle.FromPixelsAndSubPixels(256 + v[4], (byte)v[5]));
    int j = 18;
    var ram = new byte[8192];
    foreach (int slot in new[] { 0x10D8, 0x1118, 0x1158 })
        foreach (int offset in new[] { 4, 7, 0x13, 0x14, 0x15, 0x1A, 0x1B, 0x1C, 0x1D })
            ram[slot + offset] = (byte)v[j++];
    engine.UseOriginalObjectSlots = true;
    var poolController = typeof(SnesObjectPoolController);
    Get<Dictionary<string, PrecacheAction>>("precacheActions")[poolController.AssemblyQualifiedName!] =
        new PrecacheAction(poolController) { Called = true };
    player.Health = v[46];
    player.CheckTouchingEntities = true;
    Get<Dictionary<string, int>>("precachedSoundsByName")["X Hurt"] = 0;
    // A rotor can explode on either route. Keep both commands silent.
    Get<Dictionary<string, int>>("precachedSoundsByName")["Enemy Die (1)"] = 0;
    j += 2;
    var acts = Get<Dictionary<string, PrecacheAction>>("precacheActions");
    foreach (var kind in new[] { typeof(EarthCommander), typeof(EarthCommanderRotor),
                                 typeof(EarthCommanderArc), typeof(EarthCommanderFragment) })
        acts[kind.AssemblyQualifiedName!] = new PrecacheAction(kind) { Called = true };
    if (frost)
    {
        foreach (var kind in new[] { typeof(SmallHealthRecover), typeof(BigHealthRecover), typeof(Weapon) })
            acts[kind.AssemblyQualifiedName!] = new PrecacheAction(kind) { Called = true };
        var weapons = (SpriteSheet)Activator.CreateInstance(type.GetNestedType("Sheet", BindingFlags.NonPublic)!)!;
        Weapon.AddSequences(weapons);
        names["X Weapons"] = sheets.Count;
        sheets.Add(weapons);
        foreach (int slot in new[] { 0x10D8, 0x1118, 0x1158 })
            ram[slot + 0x3A] = (byte)v[j++];
        foreach (int offset in new[] { 4, 7, 26, 27, 28, 29, 43 })
            ram[0x1518 + offset] = (byte)v[j++];
        if (stride)
        {
            var orb = typeof(X3ArmOrbWeapon);
            acts[orb.AssemblyQualifiedName!] = new PrecacheAction(orb) { Called = true };
            foreach (int offset in new[] { 4, 7, 26, 27, 28, 29, 48, 58 })
                ram[0x1198 + offset] = (byte)v[j++];
            foreach (int slot in new[] { 0x10D8, 0x1118, 0x1158 })
                ram[slot + 48] = (byte)v[j++];
            for (int slot = 0x1818; slot < 0x1D18; slot += 32)
                foreach (int offset in new[] { 0, 1, 4, 7 }) ram[slot + offset] = (byte)v[j++];
            SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool.ImportInitialState(ram);
        }
        SnesObjectPoolController.X3StageObjects(engine).Pool.ImportInitialState(ram);
    }
    var campaign = engine.GameManager!;
    if (stride)
    {
        byte[] meters = new byte[4];
        for (var q = 0; q < 4; ++q) meters[q] = (byte)v[j++];
        var load = typeof(BaseEngine).GetMethod("RestoreMovieReserves", instance)!.CreateDelegate<ImportMeters>(engine);
        load(campaign.Context, OriginalGame.X3, meters);
    }
    var rng = new RNG(frost ? (ushort)v[j++] : (ushort)1);
    typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, rng);
    engine.X3WeaponPool().Pool.ImportInitialState(ram);
    var sheet = (SpriteSheet)Activator.CreateInstance(type.GetNestedType("Sheet", BindingFlags.NonPublic)!)!;
    XSharp.Enemies.Common.EnemyDefinition.AddSequences(sheet, EarthCommander.Data);
    names[EarthCommander.Data.Key] = sheets.Count;
    sheets.Add(sheet);
    foreach (int slot in Enumerable.Range(0, 15).Select(k => 0x0D18 + k * 64)
                .Concat(Enumerable.Range(0, 8).Select(k => 0x1318 + k * 64)))
        foreach (int offset in new[] { 0, 1, 4, 7 })
            ram[slot + offset] = (byte)v[j++];
    CameraEventSpawner.X3EnemySlots.Pool.ImportInitialState(ram);
    SnesObjectPoolController.X3EnemyProjectiles(engine).Pool.ImportInitialState(ram);
    for (int y = 96; y <= 320; y += 16)
        for (int x = 16; x <= 1152; x += 16)
        {
            var cell = (CollisionData)v[j++];
            if ((int)cell != 0) engine.World.ForegroundLayout.AddMap((x, y), cell);
        }
    Call("ConfirmFloorContact");
    if (!player.Landed) throw new InvalidOperationException("Missing support");
    player.Velocity = Vector.NULL_VECTOR;
    player.Direction = v[6] != 0 ? Direction.RIGHT : Direction.LEFT;
    player.GetType().GetProperty("WalkingResumeUpdates", instance)!.SetValue(player, v[7]);
    player.RestoreNativeBusterCharge(new((byte)v[10], (byte)v[11], (byte)v[12], (byte)v[13],
                                        (byte)v[14], (byte)v[15], (byte)v[16], (byte)v[17]));
    player.PushKeys((Keys)v[9]);
    engine.Camera.NoConstraints = true;
    engine.Camera.LeftTop = (player.Origin.X.Floor() - 128, 128);
    var start = player.Origin;
    int clock = v[1];
    void Advance(Entity shot)
    {
        shot.PreThink();
        shot.DoFrame();
        shot.PostThink();
    }
    var markersInUse = new Dictionary<int, Enemy>();
    var bodies = new List<Enemy>();
    void Admit<T>(int x, int y) where T : Enemy, new()
    {
        // Distinct X columns identify the four ROM markers uniquely here.
        if (stride && markersInUse.TryGetValue(x, out var active) && Pending(active)) return;
        var actor = engine.Entities.Create<T>(new { Origin = new Vector(x, y), SpawnOnCameraColumn = true }).Target;
        if (!CameraEventSpawner.TryReserveX3Enemy(actor) || actor.CameraEventSlotAddress == 0)
            throw new InvalidOperationException("No enemy slot");
        actor.KillOnOffscreen = true;
        actor.SmallHealthDropOdd = actor.SmallAmmoDropOdd = 0;
        actor.Spawn();
        if (stride) markersInUse[x] = actor;
        bodies.Add(actor);
    }
    static bool Pending(Entity actor) => (actor.Alive || actor.Spawning) && !actor.MarkedToRemove;

    void Spawn(Sprite actor)
    {
        // The probe owns the actor pass, including the order of first updates.
        // Remove the pending entry just as InitializeLateSpawns does. Leaving
        // it in this set lets the recovery pass spawn the same fragments again.
        engine.spawnedEntities.Remove(actor);
        actor.CreateResources();
        actor.NotifySpawn();
        actor.PostSpawn();
    }
    void Activate(Sprite actor)
    {
        if (!actor.Alive && actor.Spawning) Spawn(actor);
        Advance(actor);
    }
    static int ByteField<T>(T item, string name) =>
        Convert.ToInt32(typeof(T).GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(item));
    string Inspect(Enemy actor)
    {
        int m = actor.CameraEventSlotAddress;
        var pos = actor.Origin;
        var vel = actor.Velocity;
        int kind = actor switch { EarthCommander => 6, EarthCommanderRotor => 3, EarthCommanderArc => 4,
                                  Crablaster => 17, CrablasterShot => 9, _ => -1 };
        bool active = actor.Alive;
#if !X3_B167
        // A rotor is reserved by the body after the projectile sweep.
        // Its first hidden managed visit still corresponds to +01 = 0.
        if (actor is EarthCommanderRotor { FrameCounter: 1, Visible: false }) active = false;
#endif
        string prefix = $"{m} {kind} {(active ? 1 : 0)} {pos.X.RawValue >> 8} {pos.Y.RawValue >> 8}";
        if (!active) return prefix;
        prefix += $" {actor.Health.Floor()} {actor.CurrentAnimation?.CurrentFrame ?? -1}" +
                  $" {(actor.Direction == Direction.RIGHT ? 1 : 0)}";
        if (actor is CrablasterShot spark)
            return prefix + $" {spark.AnimationTicks} {spark.Side} {vel.X.RawValue >> 8} {-vel.Y.RawValue >> 8}";
        prefix += $" {vel.X.RawValue >> 8} {-vel.Y.RawValue >> 8}";
        if (actor is Crablaster c)
            return prefix + $" {c.AnimationTicks} {c.DrillTicks} {c.AttackTicks} {c.ActionCode}" +
                $" {(c.ShellBroken ? 1 : 0)} {(c.Retiring ? 1 : 0)} {ByteField(c, "pendingDeath")}";
        if (actor is EarthCommander d)
            return prefix + $" {ByteField(d, "phase")} {ByteField(d, "exit")} {ByteField(d, "volley")}" +
                $" {ByteField(d,"angle")} {ByteField(d,"turnDelay")} {ByteField(d,"wait")} {ByteField(d,"clockwise")}";
        if (actor is EarthCommanderRotor rotor)
            return prefix + $" {ByteField(rotor,"retiring")} {ByteField(rotor,"pendingExplosion")}";
        var arc = (EarthCommanderArc)actor;
        return prefix + $" {ByteField(arc,"remaining")} {ByteField(arc,"segment")} {ByteField(arc,"retiring")}" +
            $" {(arc.Mirrored ? 1 : 0)} {(arc.Rotating ? 1 : 0)}";
    }
    var scanner = new CameraEventScanner();
    scanner.Reset((ushort)(player.Origin.X.Floor() - 128), 128);
    var markers = new List<(int kind, ushort x, ushort y)>();
    for (int count = 0; count < 4; ++count)
        markers.Add((v[j++], (ushort)v[j++], (ushort)v[j++]));
    int mode = v[j++];
    // Only the explicit arc controls compare a second projection. The
    // stride and charge probes always consume the controller's own result.
#if X3_B167
    // The historical b278f85d receiver study used both projections.
    bool projectArc = mode != 0;
    bool reversePatrol = mode == 3;
#else
    bool projectArc = !stride && mode != 0;
    bool reversePatrol = parts[0] == "stride" && mode == 1;
#endif
    string previous = "";
    var retained = new Dictionary<int, (Vector origin, Vector velocity, bool right)>();

    List<string>? contacts = inspectRotor ? new() : null;
    EarthCommanderRotor? overlap = null;
    void VisitReceiver(Enemy actor)
    {
        // Limit the experiment to a submitted, unstunned Earth Commander
        // receiver in the existing weapon pass. The creation pass is unchanged.
        if (contacts == null || actor is not EarthCommanderReceiver receiver ||
            !receiver.Alive || !receiver.OwnsWeaponCollisionPass ||
            !((IX3WeaponTarget)receiver).ActiveForTargeting)
        {
            Activate(actor);
            return;
        }
        var ice = engine.Entities.OfType<X3FrostShieldWeapon>().SingleOrDefault(f =>
            f.Alive && !f.MarkedToRemove && f.Shooter == player && f.Charged && !f.Detached &&
            f.Damage > 0 && f.TraceController is { Phase: 4 });
        if (ice == null)
        {
            Activate(actor);
            return;
        }
        int hp = receiver.Health.Floor();
        int damage = ice.Damage.Floor();
        int number = actor.CameraEventSlotAddress;
        int index = Address(ice);
        bool inside = X3BusterControl.Intersects(ice.Hitbox, receiver.Hitbox);
        bool canHit = ice.CanHit(receiver);
        if (!X3EnemyDamage.TryReceiver03(ice, ice.Damage, out byte cell))
            throw new InvalidOperationException("Missing row 3");
        Activate(actor);
        bool after = X3BusterControl.Intersects(ice.Hitbox, receiver.Hitbox);
        if (!inside && !after) return;
        int actualHP = receiver.Health.Floor();
        bool add = false;
        if (actor is EarthCommanderRotor rotor && inside && after && !canHit &&
            receiver.Alive && !receiver.MarkedToRemove && !receiver.Retiring && ice.Damage > 0)
        {
            overlap = rotor;
            if (admitRotor)
            {
                // One extra call after the rotor pass, still before its owner's
                // turn. The damage calculation and all notifications stay live.
                ice.Hit(rotor);
                add = true;
            }
        }
        contacts.Add($"{number} {index} {damage} {cell} {(inside ? 1 : 0)} {(canHit ? 1 : 0)} " +
            $"{(after ? 1 : 0)} {hp} {actualHP} {(add ? 1 : 0)} {receiver.Health.Floor()} " +
            $"{(receiver.Retiring ? 1 : 0)} {ice.TraceController?.Routine ?? 255}");
    }

    void VisitLateWeapon(X3SpecialWeapon weapon)
    {
        List<(EarthCommanderArc arc, Direction saved)>? restore = null;
        if (contacts != null && weapon is X3FrostShieldWeapon
            { Charged: true, Detached: false, TraceController: { Phase: 4 } } held)
        {
            var box = held.Hitbox;
            foreach (var arc in engine.Entities.OfType<EarthCommanderArc>()
                .Where(a => a.Alive && !a.MarkedToRemove && a.Rotating).OrderBy(a => a.ControllerPriority))
            {
                if (System.Math.Abs(arc.Origin.X.Floor() - held.Origin.X.Floor()) > 64 ||
                    System.Math.Abs(arc.Origin.Y.Floor() - held.Origin.Y.Floor()) > 64) continue;
                var saved = arc.Direction;
                var retiring = ByteField(arc, "retiring");
                if (mirrorAll || mirrorActive && retiring == 0)
                {
                    restore ??= new();
                    restore.Add((arc, saved));
                    arc.Direction = saved == Direction.RIGHT ? Direction.LEFT : Direction.RIGHT;
                }
                var bounds = arc.Hitbox;
                contacts.Add($"-{arc.CameraEventSlotAddress} {(arc.Mirrored ? 1 : 0)} " +
                    $"{(arc.Direction == Direction.RIGHT ? 1 : 0)} {arc.Origin.X.Floor()} {arc.Origin.Y.Floor()} " +
                    $"{bounds.Left.Floor()} {bounds.Top.Floor()} {bounds.Right.Floor()} {bounds.Bottom.Floor()} " +
                    $"{box.Left.Floor()} {box.Top.Floor()} {box.Right.Floor()} {box.Bottom.Floor()} " +
                    $"{arc.ContactDamage.Floor()} {(saved == Direction.RIGHT ? 1 : 0)} {retiring}");
            }
        }
        // Change facing only for the late weapon call. Restore it even
        // when the arc has just been marked for removal.
        void AdvanceAndRestore()
        {
            try { Advance(weapon); }
            finally
            {
                if (restore != null)
                    foreach (var item in restore) item.arc.Direction = item.saved;
            }
        }
        if (contacts == null || overlap is not { } rotor ||
            weapon is not X3FrostShieldWeapon { Charged: true, Detached: false } ice)
        {
            AdvanceAndRestore();
            return;
        }
        var projectile = (IEnemyProjectile)rotor;
        if (projectile.ExcludeFromShieldScan || projectile.ShieldResponse != null || rotor.ContactDamage != 0)
            throw new InvalidOperationException("Unexpected rotor scan defaults");
        // The rotor has already taken its player and weapon checks. Substitute
        // only the fallback value exposed to Intercept in this late pass.
        if (positiveResponse) rotor.ContactDamage = 3;
        bool inside = X3BusterControl.Intersects(ice.Hitbox, rotor.Hitbox);
        try { AdvanceAndRestore(); }
        finally { rotor.ContactDamage = 0; }
        contacts.Add($"0 {(positiveResponse ? 3 : 0)} {(inside ? 1 : 0)} {(Pending(rotor) ? 1 : 0)}");
    }

    void EnemyShots()
    {
        var shots = engine.Entities.OfType<Enemy>().Where(Pending)
            .Where(f => f is CrablasterShot or EarthCommanderArc or EarthCommanderRotor).ToArray();
        foreach (var spark in shots.OfType<CrablasterShot>().OrderBy(f => f.Index))
        {
            if (spark.Alive || !spark.Spawning) continue;
            spark.KillOnOffscreen = false;
            Spawn(spark);
        }
        foreach (var shot in shots.OrderBy(f => f.ControllerPriority))
        {
            bool visiting = shot is EarthCommanderArc test && test.Owner?.Target
                is { Alive: true, MarkedToRemove: false, Retiring: false, Submitted: true };
            if (projectArc && shot is EarthCommanderArc arc && arc.Owner?.Target is { Alive: true } owner)
                retained[arc.Index] = (owner.Origin, owner.Velocity, owner.Direction == Direction.RIGHT);
            VisitReceiver(shot);
            // Only the outgoing coordinates change. The original Fang controls apply to
            // rotating arcs. The Frost controls also include ordinary arcs losing an owner.
            if (projectArc && shot is EarthCommanderArc { Alive: true, MarkedToRemove: false } retiring
                && (frost ? !visiting : retiring.Rotating) && ByteField(retiring, "retiring") != 0)
            {
                var old = retained[retiring.Index];
                int carry = mode != 2 && retiring.Rotating && old.right ? 1 : 0;
                retiring.Origin = old.origin + old.velocity + new Vector(FixedSingle.FromSubpixels(carry), 0);
            }
        }
    }

    void Bodies()
    {
        foreach (var body in bodies.OrderBy(b => b.CameraEventSlotAddress))
        {
            if (!Pending(body)) continue;
            bool walking = body is Crablaster { Alive: true, ActionCode: 0 };
            var initial = body.Origin;
            VisitReceiver(body);
            // Keep the old patrol direction as a negative control. The
            // normal controller already applies the sign from the ROM.
            if (reversePatrol && walking && body.Alive && !body.MarkedToRemove && body.Origin.X != initial.X)
                body.Origin = new Vector(initial.X - (body.Origin.X - initial.X), body.Origin.Y);
        }
        var bands = scanner.Step((ushort)(player.Origin.X.Floor() - 128), 128);
        foreach (var band in bands)
        {
            foreach (var marker in markers)
            {
                if (!band.Contains(marker.x, marker.y)) continue;
                if (marker.kind == 17) Admit<Crablaster>(marker.x, marker.y);
                else if (marker.kind == 6) Admit<EarthCommander>(marker.x, marker.y);
                else throw new InvalidOperationException("Unexpected Catfish marker");
            }
        }
    }

    static string Shield(X3FrostShieldWeapon f)
    {
        var pos = f.Origin;
        var a = f.TraceController;
        // Separate slot identity from the attack index offered to a receiver.
        var row = $"{(f.Detached ? 33 : f.NativeWeaponIndex)} {a?.Routine ?? 255} {a?.Phase ?? 255} " +
            $"{pos.X.RawValue >> 8} {pos.Y.RawValue >> 8} {a?.Timer ?? -1} {a?.Image ?? 255} {a?.Remaining ?? 255}";
        if (!f.Detached) return row;
        // Read-only row-two lookup with a positive input. No damage is applied.
        if (!X3EnemyDamage.TryReceiver02(f, 1, out byte value))
            throw new InvalidOperationException("Missing detached damage lookup");
        return row + $" {f.NativeWeaponIndex} {value} {X3EnemyDamageData.Receiver02[0x21]}";
    }

    int Address(Weapon weapon)
    {
        var pool = engine.X3WeaponPool().Pool;
        if (!pool.TryGetOwnedSlot(weapon.Index, out var slot)) throw new InvalidOperationException("Lost weapon");
        return slot.Address;
    }

    string Orb(X3ArmOrbWeapon f)
    {
        var a = f.OriginalState;
        var v = f.Velocity;
        string head = $"{Address(f)} {f.Variant} {a.Routine} {a.State} {a.Substate} " +
            $"{f.Origin.X.RawValue >> 8} {f.Origin.Y.RawValue >> 8} {v.X.RawValue >> 8} {-v.Y.RawValue >> 8} " +
            $"{a.RenderClass} {a.PatternIndex} {(f.Variant == 0 ? a.AccelerationTimer : a.PatternTimer)} {a.DamageFlags} {a.Sheet}";
        return f.Variant == 0 && a.State == 0 ? head :
            head + $" {a.AnimationRemaining} {a.AnimationFlags} {a.AnimationFrame} {a.AnimationScript}";
    }

    string Reader(X3ArmOrbTrail f)
    {
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        if (!pool.TryGetOwnedSlot(f.Index, out var slot)) throw new InvalidOperationException("Lost reader");
        return $"{slot.Address} {f.Subtype} {(f.Submitted ? 1 : 0)} {f.Origin.X.Floor()} {f.Origin.Y.Floor()} {ByteField(f,"selector")}";
    }

    static string Recovery(Item item)
    {
        return $"{item.CameraEventSlotAddress} {(item is SmallHealthRecover ? 0 : 1)} {(item.Alive ? 1 : 0)} " +
            $"{item.Origin.X.RawValue >> 8} {item.Origin.Y.RawValue >> 8} {-item.Velocity.Y.RawValue >> 8} " +
            $"{(item.Collected ? 1 : 0)}";
    }

    var effectCamera = engine.Camera.LeftTop;
    void ObserveFragment(X3FrostFragment ice, List<string> fragments)
    {
        // Isolate the camera argument for this effect. The Frost route
        // uses 128 horizontal lead and a fixed vertical camera here.
        var initial = engine.Camera.LeftTop;
        if (motionCamera)
            engine.Camera.LeftTop = effectCamera;
        var camera = engine.Camera.LeftTop;
        var origin = ice.Origin;
        int slot = ice.NativeSlot.Address;
        bool spawned = ice.Alive;
        Activate(ice);
        if (motionCamera) engine.Camera.LeftTop = initial;
        fragments.Add($"{slot} {camera.X.Floor()} {camera.Y.Floor()} " +
            $"{(spawned ? 1 : 0)} {origin.X.RawValue >> 8} {origin.Y.RawValue >> 8} " +
            $"{(Pending(ice) ? 1 : 0)} {ice.Origin.X.RawValue >> 8} {ice.Origin.Y.RawValue >> 8}");
    }

    string DashSlots()
    {
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        var seen = new List<string>();
        foreach (var f in engine.Entities.OfType<SpriteEffect>().Where(Pending)
            .Where(f => f is X3GroundDashSpark or X3DashDust))
        {
            if (!pool.TryGetOwnedSlot(f.Index, out var slot)) throw new InvalidOperationException("Lost dash slot");
            int kind = f is X3GroundDashSpark ? 11 : 49;
            int age = f is X3GroundDashSpark spark ? ByteField(spark, "age") : ByteField((X3DashDust)f, "age");
            seen.Add($"{slot.Address} {kind} {age}");
        }
        return string.Join("|", seen);
    }

    string Pose()
    {
        int counter = (int)typeof(Player).GetField("shotFrameCounter", instance)!.GetValue(player)!;
        return $"{(player.Shooting ? 1 : 0)} {counter} {(engine.HasPlayerFiringPoseSource(player) ? 1 : 0)} " +
            $"{(engine.Freezing ? 1 : 0)}";
    }

    for (int i = j; i < v.Length; ++i)
    {
        int t = v[0] + i - j;
        if ((v[i] & 65536) != 0)
        {
            Console.WriteLine($"{t} {previous}");
            continue;
        }
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long)(clock + 1));
        engine.Camera.LeftTop = (player.Origin.X.Floor() - 128, 128);
        engine.BeginEntityUpdateFrame();
        player.AlignX3LogicClock((byte)++clock);
        if (frost)
        {
            rng.NextValue();
            screen.Invoke(engine, null);
        }
        bool held = frost && (engine.Freezing || engine.IsPlayerUpdateHeld(player));
        contacts?.Clear();
        overlap = null;
        string beforePose = inspectFragments ? Pose() : "";
        if (held) player.PushKeys((Keys)v[i]);
        // Probe.Tick omits the protection countdown in Sprite.OnPostThink.
        // Retain the same player controller and use its full post-think pass.
        else if (chargeRun)
        {
            player.PushKeys((Keys)v[i]);
            Call("OnThink");
            player.PostThink();
        }
        else tick.Invoke(player, new object[] { (Keys)v[i], true });
        string afterPose = inspectFragments ? Pose() : "";
        var charge = player.NativeBusterChargeState;
        var live = engine.Entities.OfType<X3SpecialWeapon>().Where(Pending)
            .Where(f => f is X3TornadoFangWeapon or X3FrostShieldWeapon).OrderBy(f => f.Index).ToArray();
        bool heldIce = live.Any(f => f is X3FrostShieldWeapon { Charged: true, Detached: false, Alive: true });
        bool late = (deferred && heldIce) || live.Any(f => f is X3TornadoFangWeapon { Charged: true, Alive: true });
        void Children()
        {
            if (!samePass || !heldIce) return;
            foreach (var child in engine.Entities.OfType<X3FrostShieldWeapon>()
                .Where(f => f.Detached && f.Spawning && !f.Alive && !f.MarkedToRemove).ToArray())
            {
                Spawn(child);
                child.CheckTouchingEntities = false;
                Advance(child);
                live = live.Append(child).ToArray();
            }
        }
        if (!held)
        {
            foreach (var weapon in live)
            {
                if (weapon.Spawning && !weapon.Alive)
                {
                    Spawn(weapon);
                    weapon.CheckTouchingEntities = false;
                }
                if (!late) Advance(weapon);
            }
            if (!late) Children();
            // Activating the core creates the three orbiters in this same pass.
            if (stride)
            {
                foreach (var core in engine.Entities.OfType<X3ArmOrbWeapon>().Where(Pending)
                    .Where(f => f.Variant == 0).ToArray()) Activate(core);
                foreach (var orb in engine.Entities.OfType<X3ArmOrbWeapon>().Where(Pending)
                    .Where(f => f.Variant != 0).OrderByDescending(f => f.Variant).ToArray()) Activate(orb);
            }
            EnemyShots();
        }
        // Health collection can hold the later actors immediately. On release
        // the player stays held through the first resumed item and body pass.
        if (frost && !engine.Freezing)
            foreach (var item in engine.Entities.OfType<Item>().Where(Pending).ToArray()) Activate(item);
        List<string>? fragments = inspectFragments ? new() : null;
        if (!frost || !engine.Freezing)
        {
            Bodies();
#if !X3_B167
            // Complete the streamed companion's reservation update in the
            // same pass as its body. The next sweep initializes the rotor.
            foreach (var part in engine.Entities.OfType<EarthCommanderRotor>()
                .Where(f => f.Spawning && !f.MarkedToRemove).ToArray())
            {
                Activate(part);
                if (part.Visible || part.FrameCounter != 1)
                    throw new InvalidOperationException("Expected a hidden rotor reservation");
            }
#endif
            if (late)
            {
                foreach (var weapon in live) VisitLateWeapon(weapon);
                Children();
            }
            if (frost)
            {
                var chips = engine.Entities.OfType<SpriteEffect>().Where(Pending)
                    .Where(f => f is CrablasterShellPiece or X3FrostFragment or X3FrostTrail or X3GroundDashSpark
                        or X3DashDust or X3WeaponImpact || (stride && f is ExplosionEffect or EarthCommanderFragment));
                foreach (var trail in engine.Entities.OfType<X3ArmOrbTrail>().Where(Pending).ToArray())
                {
                    if (!trail.Alive && trail.Spawning)
                    {
                        engine.spawnedEntities.Remove(trail);
                        trail.NotifySpawn();
                        trail.PostSpawn();
                    }
                    if (!trail.MarkedToRemove && trail.Alive) Advance(trail);
                }
                if (motionCamera) effectCamera = (player.Origin.X.Floor() - 128, 128);
                foreach (var chip in chips.ToArray())
                {
                    if (fragments == null || chip is not X3FrostFragment ice)
                    {
                        if (endSpark && held && chip is X3GroundDashSpark) chip.Kill();
                        else Activate(chip);
                        continue;
                    }
                    ObserveFragment(ice, fragments);
                }
            }
        }
        else if (frozenEffects)
        {
            // $00:DB34 admits occupied negative headers during recovery.
            // Keep the last completed camera until normal dispatch resumes.
            foreach (var ice in engine.Entities.OfType<X3FrostFragment>().Where(Pending).ToArray())
                ObserveFragment(ice, fragments!);
            if (visitSpark)
            {
                foreach (var spark in engine.Entities.OfType<X3GroundDashSpark>().Where(Pending).ToArray())
                {
                    // The collection visit retains the prior player action.
                    // Later held visits in this comparison have action $18.
                    if (endSpark && held) spark.Kill();
                    else Activate(spark);
                }
            }
        }
        int countActive = live.Count(f => f.Alive && !f.MarkedToRemove);
        var d = player.Origin - start;
        var vel = player.ControllerVelocity;
        int gun = player.Shooting ? Consts.SHOT_DURATION - (int)typeof(Player).GetField(
            "shotFrameCounter", instance)!.GetValue(player)! : 255;
        int energy = engine.GetWeaponEnergy(frost ? BaseEngine.FrostShieldWeaponId : BaseEngine.TornadoFangWeaponId);
        int selection = engine.SelectedSpecialWeapon?.Id switch
        {
            null => 0, BaseEngine.TornadoFangWeaponId => 16, BaseEngine.FrostShieldWeaponId => 14, _ => -1
        };
        var actors = engine.Entities.OfType<Enemy>().Where(Pending)
            .Where(f => f is Crablaster or CrablasterShot or EarthCommanderSprite).Select(Inspect);
        previous = $"{player.State} {gun} {vel.X.RawValue} {vel.Y.RawValue} {d.X.RawValue} {d.Y.RawValue} " +
            $"{charge.Counter} {charge.Phase} {charge.PaletteLevel} {charge.PaletteTimer} {charge.PaletteIndex} " +
            $"{charge.FirstStored} {charge.SecondStored} {charge.SaberStored} {energy}" +
            $" {countActive} {player.Health.Floor()} {selection};" + string.Join("|", actors);
        if (frost)
        {
            var shields = live.OfType<X3FrostShieldWeapon>().Where(f => f.Alive && !f.MarkedToRemove);
            if (stride) shields = shields.OrderBy(Address);
            previous += ";" + string.Join("|", shields.Select(Shield)) + ";" +
                string.Join("|", engine.Entities.OfType<Item>().Where(Pending).Select(Recovery)) + $";{rng.Value}";
            if (stride)
            {
                var orbs = engine.Entities.OfType<X3ArmOrbWeapon>().Where(Pending);
                var readers = engine.Entities.OfType<X3ArmOrbTrail>().Where(Pending);
                var tanks = Enumerable.Range(0, 4).Select(q => campaign.Context.GetSubTankEnergy($"@movie/X3/reserve/{q}"));
                previous += ";" + string.Join("|", orbs.Select(Orb)) + ";" + string.Join("|", readers.Select(Reader)) +
                    ";" + string.Join(" ", tanks);
                if (chargeRun)
                    previous += $" {player.RemainingInvincibilityFrames} {(player.TakingDamage ? 1 : 0)}";
            }
        }
        if (contacts != null) previous += ";" + string.Join("|", contacts);
        if (fragments != null)
            previous += ";" + string.Join("|", fragments) + $";{(held ? 1 : 0)} {beforePose} {afterPose} {Pose()}";
        if (inspectDash) previous += $";{(player.Dashing ? 1 : 0)};{DashSlots()}";
        Console.WriteLine($"{t} {previous}");
    }
}
public class Level : DispatchProxy
{
    protected override object? Invoke(MethodInfo? method, object?[]? args)
    {
        if (method!.Name == "get_Type") return (byte)OriginalGame.X3;
        if (method.ReturnType == typeof(void) || !method.ReturnType.IsValueType) return null;
        return Activator.CreateInstance(method.ReturnType);
    }
}

delegate void ImportMeters(SessionContext session, OriginalGame game, ReadOnlySpan<byte> meters);
"""
