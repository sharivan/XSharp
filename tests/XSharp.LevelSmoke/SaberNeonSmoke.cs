using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class SaberNeonSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var player = engine.Player;
        void Call(string name, object value) => typeof(Player).GetMethod(name, flags)!.Invoke(player, [value]);
        void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
        void Tick(Keys keys) { input(keys); BaseEngine.RunSingleFrame(); }
        int Cached(string name) => ((System.Collections.ICollection)typeof(BaseEngine).GetField(name, flags)!.GetValue(engine)!).Count;
        int sheets = Cached("spriteSheets"), sounds = Cached("precachedSounds");
        engine.PlayerGodMode = true; engine.PlayerHasZSaber = true;
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X3));
        engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X3));
        engine.TryUnlockWeapon("saber-smoke");
        engine.Camera.NoConstraints = true;
        int weapons = 0;
        foreach (bool upward in new[] { false, true })
        {
            // The preceding upgraded slash can leave its travelling beam
            // alive. Retire only this fixture's weapons before preparing a
            // separate route; their native ownership must still gate requests.
            foreach (var weapon in engine.Entities.OfType<Weapon>().Where(w => w.Shooter == player).ToArray())
                weapon.Kill();
            Tick(Keys.NONE);
            engine.TrySelectWeapon(null!);
            player.State = PlayerState.FALL;
            player.Origin = (128, 256); player.Direction = Direction.RIGHT;
            // This integration fixture isolates free-flight from Penguin's
            // unrelated geometry. Original collision is covered separately.
            foreach (string property in new[] { "CheckCollisionWithWorld", "CheckCollisionWithSolidSprites" })
                typeof(Sprite).GetProperty(property)!.SetValue(player, false);
            engine.Camera.SetOrigin(player.Origin, false);
            typeof(Player).GetField("baseHSpeed", flags)!.SetValue(player, ArmorAirDashControl.Speed);
            player.Velocity = (ArmorAirDashControl.Speed, 1);
            Call("RestoreArmorAirDash", new ArmorAirDashControl.State(ArmorAirDashPhase.Dash, true, true,
                13, 0, player.Velocity, Vector.NULL_VECTOR, OriginalGame.X3, upward));
            Call("RestoreNativeBusterCharge", new SnesBusterChargeControl.State(201, 12, 1, 1, 8, 0, 0, 128));
            var start = player.Origin;
            Tick(Keys.RIGHT | Keys.SHOT | Keys.DASH | (upward ? Keys.UP : 0));
            Require(player.SaberSlashing && player.Velocity.Y == FixedSingle.FromSubpixels(-0x553) && player.Origin == start,
                $"The dash-to-saber request lost its impulse: up={upward}, active={player.SaberSlashing}, velocity={player.Velocity}, origin={player.Origin}, start={start}, state={player.State}, landed={player.Landed}, buster={engine.PlayerBuster.Name}.");
            Tick(Keys.RIGHT);
            Require(player.Origin == start, "Air saber entry moved one update early.");
            Tick(Keys.RIGHT | Keys.JUMP);
            Require(player.Velocity.Y == FixedSingle.FromSubpixels(-0x513), "Request+2 held Jump missed Saber Neon.");
            for (int i = 0; i < 12; i++) Tick(Keys.RIGHT | Keys.JUMP);
            weapons += engine.Entities.OfType<X3SaberWeapon>().Count(w => !w.Wave && w.Alive);
            Tick(Keys.RIGHT | Keys.JUMP | Keys.DASH);
            Require(player.SaberSlashing && !player.AirDashing, "An active saber admitted another dash.");
            Tick(Keys.RIGHT | Keys.JUMP);
            Require(engine.TrySelectWeapon("saber-smoke") && !player.SaberSlashing, "Weapon selection failed to cancel the slash.");
            Tick(Keys.RIGHT | Keys.JUMP | Keys.DASH);
            Require(player.AirDashing, "Cancelled saber still blocked the next air dash.");
        }
        Require(weapons == 2, "The prepared saber did not emit in both dash routes.");
        Require(sheets == Cached("spriteSheets") && sounds == Cached("precachedSounds"), "Saber Neon loaded late assets.");
        Console.WriteLine(JsonSerializer.Serialize(new { saberNeon = true, routes = 2, requestPlusTwoJump = true,
            blocksDashUntilCancelled = true, weaponCancellation = true, realWeaponEmissions = weapons,
            noLateAssets = true, noRom = engine.ROMPath == null, muted = true,
            scope = "Production DX9/assets with world collision disabled; native free-flight trace comparison is a separate hosted-Player test." }));
        return 0;
    }
}
