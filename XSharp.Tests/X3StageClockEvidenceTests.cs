using System.Buffers.Binary;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3StageClockEvidenceTests
{
    private static string Clock(string part) => Path.Combine(
        Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CLOCK") ?? "", "Frost Shield", part + ".jsonl");
    private static string Movie => Path.Combine(
        Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CAPTURES") ?? "", "Frost Shield", "recording.bk2");

    private sealed class EvidenceFactAttribute : FactAttribute
    {
        public EvidenceFactAttribute()
        {
            if (!File.Exists(Movie) || !File.Exists(Clock("continuous")) || !File.Exists(Clock("continuation")) ||
                !File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_X3_CAPTURES, XSHARP_TEST_ROM_X3 and XSHARP_TEST_X3_CLOCK for the full CPU export.";
        }
    }

    [EvidenceFact]
    public void ProjectedSweepsRespectTheIndependentCpuAndDeviceBudgets()
    {
        var measured = new Dictionary<int, X3StageTaskClock.Work>();
        var movie = Bk2MovieFile.Read(Movie);
        var commands = new CommandDashControl.State[movie.FrameCount + 1];
        using var stage = new PackagedStage(true);
        stage.LoadMovie(MovieSceneTrace.RequireStartup(movie));
        var game = stage.Game;
        MovieSceneTrace.WaitForStand(game, 1200);
        game.Demo.StartPartialPlayback(movie);
        try
        {
            Assert.Equal(0, game.Demo.CapturedHolds);
            for (int row = 1; row <= movie.FrameCount; row++)
            {
                game.AdvanceMovieLogic();
                if (game.Player is { } player) commands[row] = player.CommandDashSnapshot.Parser;
                if (game.Demo.X3TaskWork is { } work) measured.Add(row - 1, work);
            }
        }
        finally { game.Demo.StopPlayback(); }

        // Open the reference work and source only after recording the
        // entire unassisted pass. An unsupported sweep has no estimate.
        HashSet<int> exact =
        [
            268, 270, 726, 733, 832, 2913, // Relative branches, including two in one task.
            883, 885, 890, 892,             // Held full charge rewrites the counter to 201.
            267, 740,                       // The walking tail crosses a page.
            343, 835, 837, 1631, 1643,       // Both recovery sizes and their loop words.
            758, 759, 760, 2672,            // Item ticks around the repeated dash image.
            319, 320, 337, 338, 2658, 2663,  // Direction window and expiration.
            374, 376, 389, 391,              // Sustained leftward dash.
            3953, 3984, 4018,                // Negative vertical gun offset.
            282, 387, 730, 3991,             // Paired arcs, the last with dust.
            373, 795, 854,                   // Terminal dust, alone or with shell fragments.
            382, 845, 2688, 2902,            // Ground spark during a sustained dash.
            782, 813, 855, 1641, 2681,       // One and two ice fragments, and mixed removals.
            3958, 4345,                      // Explosion tick and release.
            265, 713, 774, 3973,             // Delayed rotor initialization.
            273, 378, 746, 777, 1649,        // Volley with several projectile layouts.
            4327, 4352,
            809, 838, 2891, 2914, 3988, 4356, // Counterclockwise turn.
            839, 841,                       // Rotor loss, released owner and an arc slot reclaimed by a later volley.
            842, 849, 856, 884, 898,         // Hover reversal and clockwise turns.
            1626, 4360,                     // Braking reaches the wait state.
            332, 756, 827, 889, 2670, 2704, // Ground dash entry reloads active armor.
            2916, 3101,                     // The rising jump also reloads it.
            2857, 2884, 3091,               // Leftward dash with the shield.
            2968, 3982, 4004, 4017, 4028,   // Rightward counterparts.
            364,                            // Direction pressed on the held pickup release.
            721, 787, 2838, 2904, 4322,     // Both row-seven rewards and both positional branches.
            722, 789, 2839, 2906, 4323,     // First item pass.
            723, 791, 2840, 4324,           // Launch after binding.
            738, 810, 3952, 4029,           // Vertical sign crossing.
            2887, 3094, 3955, 4007, 4020,   // Held weapon, three distinct spark addresses.
            314, 799, 2657, 2702, 4344,     // Start walking from three different strips.
            365, 800, 803, 804,             // Ice growth rebind, first and repeated cue.
            388, 395, 398, 1514, 1536,      // Last growth cells, including the standing shield.
            2372, 2373, 2374, 2375, 2376, 2377, // Early charge and release with a pending tap.
            2385, 2386, 2387, 2388,         // The same path after the window elapsed.
            2495, 2496, 2497,               // Two hidden health visits around a visible blink.
            1448, 1449, 1454, 1460, 1461,   // Slow windup alongside an earlier falling shield.
            2491, 2493, 2494,               // Repeated cue and installation of the flight strip.
            315, 317, 347, 1482, 1487,      // Lateral sparks, alone and in pairs.
            392, 393, 797, 798, 2700, 2701, // Ground dash release and return to walking.
            2842, 2843, 3977, 4000, 4001,  // Carried weapon, with and without spark retirement.
            4013, 4014, 4024, 4025,
            720, 785, 786,                  // Ordinary impact and a second-slot hit on the first visible visit.
            1494, 1495, 1697, 1698, 3986, 3987, // Hidden setup, then a miss.
            811,                            // Ordinary shield release while a second one falls.
            309, 310, 312, 313, 1442, 1446, // Walk lead-in from idle and the end of a firing strip.
            2652, 2653, 2656,               // Rightward lead-in with held fire.
            3159, 3160, 3161, 3162, 3163, 3164, 3165, // Carried shield and lateral spark.
            1385, 1386, 1393, 1793, 1794, 1795, 1801, 1802, 4314, 4315, // Crablaster patrol pauses.
            2861, 2862, 2918, 2919, 2922, 3102, 3107, 4032, 4033, 4034, // Rising with the shield.
            4138, 4139, 4140, 4141, 4142, // Fragments still active as jump is released.
            3593, 3594, 3595, 3596, 3597, 4130, 4131, 4156, 4157, 4158, 4159, 4160, // Firing expiry and neutral landings.
            105, 510, 882, 931, 3023, 3024, 3025, 3144, 3145, 3146, 3147, 3148, // Ground contact and landing recovery.
            2825, 2834, 2972, 3027, 3086, 3135, 3921, // Late projectile reservations retain the previous descriptor.
            3978, 3981, 4647, 4654, 4726, 4740, 4912,
            4985, 4986, 4987, 4988, 4989, // Detached ice brushes the ceiling without cancelling its rise.
            3275, 3276, 3643, 3644, 4192, 4193, 5056, 5057, 5462, 5463, // Last fragment, then separate release of each ice slot.
            80, 3535, 3536, 4089, 4094, 5340, // Dash and jump together, then vertical rise and steering.
            1394, 2097, 3694, 4758, // Seventh patrol step and offscreen release before the patrol tick.
            1843, 2033, 2058, 2059, 4465, 4466, 4486, // Arc reuse, lethal impacts and timed detonation.
            4045, 3212, 3137, 2974, // Resume in the air, recoil on the floor and two shield interceptions.
            2760, 3508, 3819, 4573, 5294, // Charged releases during a jump, dash and walk.
            4099, 5360, // A firing fall enters the horizontal dash with or without steering.
            3265, 3611, // Firing during a dash while one or both slots wait for fragments.
            1928, 2417, 2612, // Grounded shield timeout before visibility and terrain.
            90, 112, 996, 997, 1219, 1255, // Buster, Fang and shield changes on the shoulder buttons.
            847, 3167, 4151, // Immediate reserve credit and the return to the unarmed dash or fall.
            3166, 4976, // Timer expiry reserves the detached body in the same weapon pass.
            5024, 5025, 5026, 5027, 5028, 5029, 5030, 5031, // Detached ice slides, emits a trail and retires its marker.
            5032, 5033, // The shell separates one visit after the ice hit.
            5034, 5035, 5036, 5037, 5038, 5039, // Impact tick, final marker and slot release.
            3963, 3964, 3965, 3966, 3967, 3968, 3969, 3970, // Recovery with a carried shield.
            4036, 4037, 4038, 4039, 4040, 4041, 4042, 4043, // Airborne while the pickup owns the action.
            764, 765, 766, 767, 4364, 4365, 4366, 4367, // Full meter releases and charging effects.
            349, 763, 3962, 4035, 4363, // Item contact changes the walker for later pools.
            358, 768, 3971, 4044, 4368, // Release allows the camera and remaining actors to run.
            350, 351, 352, 353, 354, 355, 356, 357, // Held health item, disappearing spark and moving ice.
            3255, 3294, 4512, // Natural dash expiry integrates the final step.
            526, 527, 528, 529, 3295, 3734, 3735, 3736, 4513, // Dash without steering, reversal and held recovery.
            359, 396, 769, 848, 3028, 3682, 3972, 4026, 4369, 4467, 4741, 5108, // Health releases and offscreen Commanders.
            103, 127, 264, 402, 516, 547, 907, 1377, 3330, 3375, 5060, 5112, // Palette, tile and background markers.
            583, 590, 609, 620, 1426, 1960, 2157, 2370, 2424, 2434, 2442, // Second weapon and saturated requests.
            168, 573, 1295, 1925, 2134, 4212, // Ordinary shield setup with and without the initial upload.
            5058, 5065, 5066, 5067, 5068, 5069, 5071, 5072, 5095, 5096, 5097, // Broken shell and attached discharge.
            4759, 5105, 5110, 5115, 5119, 5120, 5121, 5122, // Patrol and the staggered exits of body and ring.
            286, 287, 322, 323, 562, 563, 4066, 4067, 4086, 4087, // Walk release, retained speed and idle setup.
            176, 459, 1281, 4515, 4765, // Stopping on entry and after a dash.
            326, 937, 1790, 4074, 4768, 4799, // Resume before the window expires.
            360, 424, 1296, 1297, 4213, 4214, // Reversal, deferred graphics and steering during early charge.
            169, 170, 174, 175, 425, 426, 427, 451, 452, 457, 458, // Dash recovery while standing and late steering.
            916, 917, 918, 919, 2719, 2720, 2721, // Dash beyond the ledge, request and deferred fall.
            840, // The last arc projection uses the retiring owner.
            499, 500, 3695, 3696, 5133, 5134, // Ceiling request, then the deferred fall script.
            866, 951, 2947, 3346, 3647, 5203, // Early release and steering from a vertical fall.
            89, 2939, 3002, 3064, 3123, 3341, 3558, 3642, 5201, 5359, // Rebind the first fall cell even if the image repeats.
            3060, 3061, 3063, 3517, 3518, 3519, 3544, 3547, 3557, 4091, 5347, 5351, 5358, // Vertical rise while carrying ice.
            3216, 3217, 3219, 3220, // Neutral lead-in with ice still active.
            1120, 1121, 1122, 1123, 1124, 1125, 1126, // Stored arm windup and its last cell before emission.
            1127,                            // Four fresh weapons and six history readers.
            1128, 1129, 1134, 1135, 1136, 1137, // Stored arm shot recovery and return to idle.
            1138, 1139, 1142, 1143, 1144, 1153, 1158, 1159, 1160, // Rightward orbit and the acceleration latch.
            1171, 1172, 1173, 1174, 1175, 1176, 1177, 1178, 1179, // Window exits, sentinels and readers.
            1180, 1198, 1203, 1204, 1205, 1206, // Pending slots block selection until the last release.
            1490, 1491, 1660, 1661, 1662, 1663, 2499, 2500, 2501, 2502, 2864, // Reserve delay and release.
            1489, 1659, 2498,              // Visible pickup before the reserve delay.
            4430, 4435, 4436, 4440, 4446, 4452, 4458, // Rotating arcs and ground acceleration.
            2976, 2977, 2978, 4382, 4385, 4393, 4428, 4429, // Body and rotor shatter pieces.
            2973,                          // Shield damage followed by the upper arc clear.
            288, 289, 1581, 1582, 1583, 1584, 1585, // Neutral visits during walk recovery and projectile sweeps.
            2120, 2124, 2128, 2132, 2306, 2314, 2318, 2322, // Blinks, including an empty upload and the loop.
            2865, 2866, 2867, 2871, 2924, 2927, 2928, 2938, // Continued rise, fall and the last upward acceleration.
            2944, 2945, 2946, 2950, 4143, 4145, 4146, 4148, 4149, 4150, // Zero steering and the fall loop.
            13, 14, 47, 51, 55, 59, 75, 76, // Two property lines and a background marker on the first blinks.
            125, 126, 128, 145, 146, 191, 682, 684, // Steady sides of the palette line.
            5489, 5493, 5501, 5505, 5513, 5514, // The three markers on return.
            4100, 4101, 4103, 4104, 4105, 4110, 4113, 4114, 4115, // Air dash, loop, last move and spark release.
            2872, 2933, 2957, 3077, 4102, 4111, 4112, // Launches after the projectile pass.
            3168, 3169, 3172, 3173, 3174, 3175, 3176, 3177, 3178, 5012, // Detached ice.
            4138, // Cancellation without the timeout lock.
            2436, 2437, 2438, 2439, 2440, 2441, // Armed walk, timer expiry and ordinary cell.
            2844, 2876, 2877, 2878, 2879, 3158, 3979, 4002, 4015, 4075, // Both directions and entries.
            1100, 1803, 3610, 3614, 3615, // Stride starts and protected contacts.
            4220, 4221, 4222, 4225, 4229, 4233, 4234, 4238, 4239, 4242, 4243, 4248, // Intact patrol.
            683, 998, 2492, 3277, 3665, 4232, // Slot reuse, first edge and charge restart.
            177, 185, 186, 599, 1311, 1438, 1439, 1440, 1941, 1964, 1965, // Armed idle and image reuse.
            1966, 1967, 1968, 1969, 1976, 2150, 4215, 4216, 4217, 4218, 4219, 4977, 5409, // Lead-in and expiry.
            369, 370, 397, 1492, 1493, 1612, 1613, 1639, 1640, 1826, 1827, // Spark impact and release.
            1842, 2162, 2163, 2195, 2196, 3612, 3613, 4230, 4231, 4257, 4258,
            2761, 2762, 2765, 2766, 2768, 2769, 2770, 2771, // Charge cells, empty lists and dry bind.
            2774, 2775, 2778, 2782, 2783, 2798, 2802, 2803, // Dry shield forming before the scan.
            3598, 3605, 4161, 4191, 5410, 5461, // Neutral idle while the parent waits for fragments.
            4978, 4984, 4990, 5005, 5015, 5023, // Two occupied weapon slots after firing expiry.
            3184, 3185, 3186, 3187, 3188, 3189, 3190, // Recoil marker and repeated image.
            3562, 3563, 3564, 3565, 3566, 3567, 3568, 3569, 3570, 3571, 3572, 3573, 3574,
            3575, 3576, 3577, 3578, 3579, 3580, 3581, 3582, 3583, 3584, 3585, 3586, 3587, 3588, 3589, 3590,
            2034, 2035, 2044, 2045, 2060, 2975, 4027, 4376, 4377, // Rotor and body breakup or release.
            2043, 4375, // Rotor hits in opposite directions.
            91, 97, 4118, 4128, 5386, 5388, // Unarmed fall and repeated last cell.
            2805, 2814, 2836, 3935, 4975, 5376, // Dry shield before and across a hit.
            2804, 3863, 4617, 5338, // Inherited receiver lock on the first dry scan.
            4117, 5385, // Late shield breakup after steering or timed recovery.
            4116, 5377, 5378, 5379, 5380, 5381, 5382, 5383, 5384, // Horizontal recovery.
            290, 291, 1042, 1043, 1395, 1396, 1542, 1543, // Crablaster reservations and starts.
            1414, 1569, 2253, 2837, 2903, 3018, 3139, 4321, // Volley and patrol defeats.
            213, 308, 1057, 1441, 3215, 3606, 4862, 5006, // Walk requests, turns and idle rebind.
            132, 574, 844, 906, 1427, 1961, 2841, 3240, // Recoil and shield component lists.
            81, 82, 859, 860, 945, 3179, 3623, 5191, 5198, 5199, 5200, // Unarmed rise, release and loop.
            495, 858, 944, 2915, 2979, 4030, 4088, 4137, 5339, // Ground jump and spark retirement.
            104, 498, 2959, 3022, 3211, 3592, 4129, 5132, // Floor and ceiling after integration.
            2863, // The newly allocated body also starts at zero health.
            3191, 3192, 3193, // Flying commander hits detached ice, then shatters and releases.
            3194, 3195, 3196, 3197, 3198, 3199, 3200, 3201, 3202, 3203, 3204, 3205, 3206, 3207, 3208, 3209, 3210,
            3221, 3222, 3223, 3224, 3225, 3226, 3227, 3228, 3229, 3230, 3231, 3232, 3233, 3234, 3235, 3236, 3237,
            3238, 3239, 3241, 3242, 3243, 3244, 3245, 3247, 3248, 3249, 3250, 3251, 3252, 3253, 3254, 3256, 3257,
            3258, 3259, 3260, 3261, 3262, 3263, 3264, 3266, 3267, 3268, 3269, 3270, 3271, 3272, 3273, 3274
        ];
        foreach (int task in exact) Assert.Contains(task, measured.Keys);
        Assert.Contains(2910, measured.Keys);
        Assert.Contains(4011, measured.Keys);
        Assert.Contains(4354, measured.Keys);
        // Single and paired rows at the lower edge, a partially
        // clipped pair, and a spark crossing the upper edge.
        int[] clipped = [337, 364, 774, 835, 845, 1632];
        foreach (int task in clipped) Assert.Contains(task, measured.Keys);
        int previousTask = -2, previousBytes = 0, transfers = 0;
        int exactCpu = 0, exactDevice = 0, commandVisits = 0;
        byte[] source = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        foreach (var line in File.ReadLines(Clock("continuous")).Concat(File.ReadLines(Clock("continuation"))))
        {
            using var record = JsonDocument.Parse(line);
            var row = record.RootElement;
            int task = row.GetProperty("Sample").GetInt32();
            // The parser is live on the current player visit. Work
            // becomes visible on the next post, including a held one.
            var ram = row.GetProperty("Memory").GetBytesFromBase64();
            int mask = ram[0xA2C] == 2 ? ram[0xA2B] : 0;
            Keys direction = ((mask & 1) != 0 ? Keys.RIGHT : Keys.NONE) |
                ((mask & 2) != 0 ? Keys.LEFT : Keys.NONE) | ((mask & 8) != 0 ? Keys.UP : Keys.NONE);
            var expected = new CommandDashControl.State(direction, ram[0xA29]);
            Assert.True(expected == commands[task], $"Command at {task} expected {expected}, got {commands[task]}.");
            ++commandVisits;
            // This post consumes the preceding sweep's $A4 list. Do
            // not bridge a hold or a gap in the independent CPU export.
            bool priced = measured.Remove(task, out var work);
            if (priced && previousTask + 1 == task)
            {
                Assert.True(work.PoseBytes == previousBytes,
                    $"Task {task}, projected DMA {work.PoseBytes} bytes, expected {previousBytes}.");
                transfers++;
            }
            previousTask = task;
            previousBytes = 0;
            for (int offset = 0; offset < ram[0xA4]; offset += 8)
                previousBytes += Word(ram, 0x503 + offset);
            if (!priced) continue;
            int reference = row.GetProperty("Front").GetInt32();
            if (exact.Contains(task)) Assert.Equal(reference, work.Front);
            if (work.Front == reference) ++exactCpu;
            Assert.True(work.Front <= reference, $"Task {task}, projected CPU {work.Front} exceeds {reference}.");
            var records = Records(ram).ToArray();
            Assert.Equal(records.Length, work.Records);
            var device = Cx4SpriteWork.Measure(source, Word(ram, 0x1E60), 16, records);
            if (clipped.Contains(task)) Assert.Equal(device.DeviceCycles, work.Device);
            if (work.Device == device.DeviceCycles) ++exactDevice;
            Assert.True(work.Device <= device.DeviceCycles,
                $"Task {task}, projected device {work.Device} exceeds {device.DeviceCycles}.");
        }
        Assert.Empty(measured);
        Assert.True(transfers >= 5451, $"Only {transfers} consecutive upload budgets compared.");
        Assert.True(commandVisits >= 5481, $"Only {commandVisits} player command visits compared.");
        // Future projections can still have conservative estimates.
        Assert.True(exactCpu >= 5473, $"Only {exactCpu} supported sweeps matched the CPU budget.");
        Assert.True(exactDevice >= 5473, $"Only {exactDevice} supported sweeps matched the CX4 budget.");
    }

    private static ushort Word(byte[] ram, int at) => BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(at));

    private static IEnumerable<Cx4SpriteRecord> Records(byte[] ram)
    {
        Cx4SpriteRecord Read(int page) =>
            new(ram[page + 22], ram[page + 23], ram[page + 17], Word(ram, page + 8));
        for (int group = 0; group < 6; group++)
        {
            if (group == 3)
            {
                foreach (int slot in new[] { 0xB08, 0xB28, 0xAE8 })
                    if (ram[slot] != 0 && ram[slot + 14] != 0) yield return Read(slot);
                if (ram[0x9E6] != 0) yield return Read(0x9D8);
            }
            for (int index = 0; index < ram[0xE8 + group]; index++)
                yield return Read(Word(ram, 0x700 + 64 * group + 2 * index));
        }
    }
}
