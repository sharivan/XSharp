using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed.Geometry;
using Keys = XSharp.Engine.Keys;

internal static class HornetBreakableSmoke
{
    // Independent of the exported patches. The third opening has one extra
    // floor cell, and the two upper corners of each pillar stay solid.
    private static readonly (int Left, int Top, int Width, int Height)[] Terrain =
    [
        (3648, 1200, 6, 3), (4096, 1200, 6, 4), (3872, 1408, 3, 4), (4320, 1408, 6, 3),
        (3728, 1360, 5, 6), (4176, 1360, 5, 6), (3584, 1360, 2, 6), (4032, 1360, 2, 6)
    ];

    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        const Keys right = Keys.RIGHT, left = Keys.LEFT, fire = Keys.SHOT, jump = Keys.JUMP, dash = Keys.DASH;
        int frame = 0;
        int firstHit = -1;
        for (; frame < 400; )
        {
            Step();
            if (engine.Player is { Alive: true, PlayerSpawning: false, Landed: true, Standing: true })
                break;
        }
        var player = engine.Player;
        Check(frame < 400 && engine.CurrentCheckpoint.Point == 0 && player.Origin.X == 384 &&
            !player.NoClip && !player.GodMode, "Expected a regular entrance at checkpoint zero");
        var group = engine.Entities.OfType<CameraGroup>().Single();
        var blocks = Blocks();
        Check(blocks.All(b => !b.Alive && !b.GroupBroken), "Terrain active before entrance");
        CheckTerrain(0);

        // Only controller input from the level entrance. Climb the shaft,
        // negotiate both overhangs, then follow the alternating conveyors.
        Move(right, 155);
        Move(right | jump | fire, 42);
        Move(right | fire, 8);
        Move(right, 10);
        for (int i = 0; i < 2; i++)
        {
            Move(right | fire, 2);
            Move(right, i == 0 ? 2 : 19);
        }
        Move(right | dash | jump, 45);
        Move(right, 31);
        Move(right | dash | jump, 56);
        Move(right, 40);
        Move(right | dash | jump, 42);
        Step(right);
        Climb(4);
        Overhang(20);
        Climb(4);
        Overhang(23);
        Move(right, 84);
        Move(right | jump, 38);
        Move(right, 397);
        Move(Keys.NONE, 66);
        Move(right, 112);
        Move(Keys.NONE, 25);
        Move(left, 106);
        Move(Keys.NONE, 26);
        Move(right | fire, 38);
        Move(right, 10);
        Move(right | fire, 2);
        Move(right, 10);
        Move(right | fire, 2);
        Move(right, 18);
        Move(right | fire, 2);

        int reserved = 0, complete = 0, checkpoint = 0;
        for (int i = 0; i < 1451; i++)
        {
            Step(right);
            if (reserved == 0 && group.Alive)
            {
                Check(player.CrossingBossDoor && engine.Camera.Left < 2816, "Group missed the door scroll");
                reserved = frame;
            }
            if (reserved == 0) continue;
            Check(group.Alive, "The door retired the terrain group");
            int count = blocks.Count(b => b.Alive);
            if (player.CrossingBossDoor)
                Check(count == 0, "A block consumed its slot during the restricted pass");
            if (count == blocks.Length && complete == 0)
            {
                Check(engine.Camera.Left == 2816 && blocks.All(b => b.Health == 10), "Wrong terrain handoff");
                complete = frame;
            }
            if (checkpoint == 0 && engine.CurrentCheckpoint.Point == 1)
                checkpoint = frame;
        }
        Check(reserved > 0 && complete > reserved && checkpoint > complete &&
            engine.Palette == 2 && blocks.All(b => b.Alive), "Missing terrain on arrival through the room");
        CheckTerrain(0);

        // Reach both stacks across the roofs. The second opens the floor.
        Climb(6);
        Move(right, 80);
        Move(right | jump, 38);
        Move(right, 160);
        ShootStack(0);
        Move(right, 111);
        Check(player.Origin.X.Floor() == 3769, "The first roof stayed obstructed");
        Move(right | jump, 38);
        Move(right, 14);
        Move(right | jump | dash, 44);
        Move(right, 254);
        ShootStack(1);
        Move(right, 116);
        Check(player.Origin.Y.Floor() == 1439, "The second stack did not open the tunnel");
        ShootStack(5); // The weak side shares health with the reinforced side.
        // A dropped health refill can hold gameplay on this walk.
        for (int i = 0; i < 220 && player.Origin.X < 4313; i++) Step(right);
        Check(player.Origin.X.Floor() == 4313, "Could not reach the lower stack");
        ShootStack(3);
        Move(right, 76);
        Move(left, 368);
        CheckTerrain(0x2B);

        // A shot to the left must rebound to the right. A miss cannot pass.
        bool reflected = false;
        for (int i = 0; i < 72; i++)
        {
            Step(i < 2 ? fire : Keys.NONE);
            reflected |= engine.Entities.OfType<NativeX3Buster>().Any(shot =>
                shot.Alive && shot.WeaponId == 0 && shot.Damage == 0 && shot.Velocity.X > 0);
        }
        Check(reflected && blocks[7].Health == 10, "The reinforced wall did not reflect the Buster");
        Check(engine.TrySelectWeapon("tornado_fang"), "Tornado Fang not available");
        Drill(180);
        Check(blocks[7].GroupBroken, "The drill failed to open the first pillar");
        Move(left, 142);
        Move(Keys.NONE, 206);
        Move(right, 44);
        Move(left, 4);
        Drill(165);
        Drill(216);
        Check(blocks[2].GroupBroken, "Missing opening above the middle shaft");
        Move(left | dash | jump, 32);
        Move(left, 89);
        Drill(222);
        Check(blocks[4].GroupBroken, "The reinforced side did not release the adjacent crates");
        Move(left, 158);
        Drill(192);
        Check(blocks.All(b => b.GroupBroken), "Some terrain survived the route");
        CheckTerrain(0xFF);
        Check(ReferenceEquals(engine.Player, player) && player.Alive && !player.Dying &&
            !player.NoClip && !player.GodMode, "The route relied on a respawn or cheat");

        // Take the left side of the open shaft. An ordinary death retains
        // all eight destruction flags and must write the map patches again.
        Move(left, 192);
        Check(player.Origin.Y > 1456, "The left passage is still solid");
        for (int i = 0; i < 800 && (ReferenceEquals(engine.Player, player) ||
            engine.Player is not { Alive: true, PlayerSpawning: false, Landed: true, Standing: true }); i++)
            Step();
        Check(!ReferenceEquals(engine.Player, player) && engine.CurrentCheckpoint.Point == 1 &&
            engine.Player is { Alive: true, PlayerSpawning: false, Standing: true } &&
            engine.Player.Origin.X == 2880, "The route did not respawn at checkpoint one");
        Check(Blocks().All(b => b.GroupBroken && !b.Alive), "A broken target respawned");
        CheckTerrain(0xFF);
        Console.WriteLine($"PASS Hornet CP0 through both panels, reserved={reserved}, active={complete}, " +
            $"checkpoint={checkpoint}, 8 targets, 157 cells, CP1 death restore.");
        return 0;

        Breakable[] Blocks() => Enumerable.Range(0, Terrain.Length).Select(i =>
            engine.Entities.OfType<Breakable>().Single(b => b.SpawnWithGroup && b.DestructionMask == (1 << i))).ToArray();

        void Step(Keys keys = Keys.NONE)
        {
            input(keys);
            BaseEngine.RunSingleFrame();
            frame++;
            int age = frame - firstHit;
            if (firstHit >= 0 && age <= 30)
            {
                var terrainShake = engine.Entities.OfType<ScreenShake>().Single(s => s.TargetName == "terrain_shake");
                int shift = age is > 0 and < 30 && age % 2 == 0 ? 1 : 0;
                Check(terrainShake.CameraShakeOffset == new Vector(0, shift) &&
                    terrainShake.CameraShakeActive == (age is > 0 and < 30),
                    $"Wrong terrain pulse at hit + {age} ({terrainShake.CameraShakeOffset})");
            }
        }

        void Move(Keys keys, int count)
        {
            for (int i = 0; i < count; i++) Step(keys);
        }

        void Climb(int jumps)
        {
            for (int i = 0; i < jumps; i++)
            {
                Move(right | jump, 25);
                Step(right);
            }
        }

        void Overhang(int slide)
        {
            Move(right, slide);
            Move(left | dash | jump, 22);
            Move(jump, 6);
            Step(right);
            Move(right | jump, 26);
            Step(right);
            Move(right | jump, 36);
            Step(right);
        }

        void ShootStack(int index)
        {
            var block = blocks[index];
            Check(block.Alive && block.Health == 10, $"Expected an intact target {index}");
            for (int i = 1; i <= 4; i++)
            {
                if (index == 0 && i == 4)
                {
                    firstHit = frame + 1;
                    int flags = 0, bursts = 0;
                    block.Broken += _ => flags++;
                    block.BreakEffects += _ => bursts++;
                    for (int n = 0; n <= 5; n++)
                    {
                        Step(n < 2 ? fire : Keys.NONE);
                        Check(n > 0 || (block.Alive && !block.MarkedToRemove && block.Health == 0),
                            "Lethal hit did not enter the pending state");
                        int expected = n == 0 ? 0 : 1;
                        Check(flags == expected && bursts == expected && block.GroupBroken == (n > 0),
                            $"Break event or burst out of phase at hit + {n}");
                        Check(block.SlotUpdates == (n > 0 && engine.UseOriginalObjectSlots ? 5 - n : 0),
                            $"Terrain slot released out of phase at hit + {n} ({block.SlotUpdates})");
                        CheckTerrain(n < 5 ? 0 : 1);
                    }
                    Move(Keys.NONE, 14);
                    return;
                }
                Move(fire, 2);
                if (i < 4)
                    Check(block.Health == 10 - 3 * i, $"Buster hit {i} missed target {index}");
                else
                {
                    Check(block.GroupBroken, $"Target {index} did not break on the fourth shot");
                }
                Move(Keys.NONE, 18);
            }
        }

        void Drill(int wait)
        {
            Move(fire, 2);
            Move(Keys.NONE, wait);
        }

        void CheckTerrain(int broken)
        {
            var layout = engine.World.ForegroundLayout;
            for (int i = 0; i < Terrain.Length; i++)
            {
                var (x, y, columns, rows) = Terrain[i];
                for (int row = 0; row < rows; row++)
                {
                    int width = i == 2 && row == 3 ? 4 : columns;
                    for (int col = 0; col < width; col++)
                    {
                        bool retained = (i == 1 && row == 3 && col is 0 or 5) ||
                            (i >= 4 && row == 0 && col >= columns - 2);
                        var pos = new Vector(x + 16 * col + 8, y + 16 * row + 8);
                        var collision = layout.GetMapFrom(pos + Consts.WORLD_OFFSET).CollisionData;
                        bool solid = retained || (broken & (1 << i)) == 0;
                        Check(solid ? collision.IsSolidBlock() : collision == CollisionData.NONE,
                            $"Target {i} cell {pos} expected solid={solid}, got {collision}");
                    }
                }
            }
        }

        void Check(bool ok, string message)
        {
            if (!ok)
                throw new InvalidOperationException($"{message}. Frame={frame} X={engine.Player?.Origin} " +
                    $"HP={engine.Player?.Health} camera={engine.Camera.LeftTop} CP={engine.CurrentCheckpoint?.Point}");
        }
    }
}
