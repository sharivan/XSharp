using System.Buffers.Binary;
using System.Security.Cryptography;

using XSharp.Engine.Demos;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3StagingWorkerTests
{
    // Handler work and the RTI path come from executing the CPU across
    // the supplied vectors. DMA alignment and refresh use the original
    // acceptance phase. None of these totals are worker inputs.
    private readonly record struct Post(int Display, int Handler, int Transfers, int Bytes, int Dma,
        int Resume, int Elapsed);

    // The last JMP may cross a refresh. Each release interval starts at
    // $815A on the worker clock and ends at the next $9987 fetch.
    private readonly record struct Release(long AcceptedAt, int Empty, Post Post);

    private static void CheckPosts(string title, string sceneHash, string movieHash, Action<AtSlice, AtGrant> run,
        Grant[] grants, Post[] posts, Release[] releases)
    {
        string root = Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CAPTURES")!, title);
        string input = Path.Combine(root, "source.bk2");
        static string Digest(string path)
        {
            using var file = File.OpenRead(path);
            return Convert.ToHexString(SHA256.HashData(file));
        }

        Assert.Equal("65B03268AFAC296330E8FF8D60DD0825879E13ED658B37713C034A3BD074F1D7",
            Digest(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!));
        Assert.Equal(movieHash, Digest(input));
        var movie = Bk2MovieFile.Read(input);
        var image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        byte[] data = File.ReadAllBytes(Path.Combine(root, "scene-memory.bin"));
        Assert.Equal(sceneHash, Convert.ToHexString(SHA256.HashData(data)));
        int index = 0, next = 0, done = 0;
        SnesNtscCpuClock FromYield(long at, int id, bool restored)
        {
            var row = grants[next++];
            return row.Verify(data, image, at, id, restored);
        }

        run((clock, slice) =>
        {
            int display = grants[next - 1].Display + 1;
            int at = display * 8192;
            ushort Word(int offset) => BinaryPrimitives.ReadUInt16LittleEndian(data.AsSpan(at + offset));
            ushort joy = (ushort)X2OpeningCapture.Joy(movie[display - 1]);
            long start = clock.MasterCycles;
            var memory = data.AsSpan(at - 8192, 8192);
            X3NormalNmi handler;
            byte task;
            int stack;
            Post post;
            if (slice.Interrupt.HasValue)
            {
                post = posts[index++];
                var result = X3TaskReturnClock.ResumeFromStaging(clock, slice, memory, new(joy), portReady: true);
                Assert.Equal(post.Resume, result.RtiToPlayer);
                (handler, task, stack) = (result.NormalHandler, result.TaskCounter, result.StackPointer);
            }
            else
            {
                var release = releases[done++];
                post = release.Post;
                var result = X3TaskReturnClock.ResumeAfterStaging(clock, slice, memory, new(joy), portReady: true);
                (handler, task, stack) = (result.NormalHandler, result.TaskCounter, result.StackPointer);
                var arrival = result.NormalInterrupt;
                Assert.Equal((release.AcceptedAt, (int)Word(0x2FD), 0x2FF),
                    (arrival.AcceptedAt, arrival.ResumePc, arrival.StackPointer));
                Assert.Equal(release.Empty, result.EmptyPolls);
                Assert.Equal(358 + 54 * release.Empty + 562, result.CpuMasterCycles);
                Assert.Equal(post.Resume, arrival.ResumePc == 0x8106 ? 584 : 562);
            }
            Assert.Equal(display, post.Display);
            Assert.Equal((post.Handler, post.Transfers, post.Bytes, post.Dma),
                (handler.CpuMasterCycles, handler.DmaTransfers, handler.PayloadBytes, handler.DmaMasterCycles));
            Assert.Equal(post.Elapsed, clock.MasterCycles - start);
            Assert.Equal(new X3Pad(Word(0xA8), Word(0xAA), Word(0xAC)), handler.First);
            Assert.Equal(new X3Pad(Word(0xAE), Word(0xB0), Word(0xB2)), handler.Second);
            Assert.Equal(data[at + 0x9CF], handler.VideoCounter);
            Assert.Equal(data[at + 0x9CB], task);
            Assert.Equal(0x13D, stack);
        }, FromYield);
        Assert.Equal(grants.Length, next);
        Assert.Equal(posts.Length, index);
        Assert.Equal(releases.Length, done);
    }

    [PrivateStagingFact(captures: true)]
    public void HeartTankPostsResumeExactlyOnePlayerVisit() =>
        CheckPosts("Catfish Stage (heart tank)",
            "1287DB69CA97760A820B49A9CEAA895EF07670C69D87D690E1398E6C5B8C5D62",
            "DB12B9814498B394EE71602B56E59CED531697E8B23489EF496A8FAFF85B71DE", HeartTankJobs,
        [
            new(305, 4_908_903_218L, 4_908_907_142L, 2),
            new(306, 4_909_241_510L, 4_909_244_190L),
            new(307, 4_909_586_620L, 4_909_589_300L),
            new(308, 4_910_013_510L, 4_910_016_190L),
            new(309, 4_910_328_570L, 4_910_331_250L),
            new(310, 4_910_675_082L, 4_910_677_762L),
            new(311, 4_911_037_888L, 4_911_040_568L),
            new(316, 4_912_824_730L, 4_912_828_300L),
            new(317, 4_913_210_738L, 4_913_213_418L),
            new(318, 4_913_527_188L, 4_913_529_868L),
            new(320, 4_914_310_108L, 4_914_313_678L),
            new(321, 4_914_616_962L, 4_914_619_642L),
            new(322, 4_914_983_912L, 4_914_986_592L),
            new(323, 4_915_318_048L, 4_915_320_728L),
        ],
        [
            new(306, 9596, 4, 1184, 9576, 4128, 24020),
            new(307, 7538, 1, 544, 4384, 1266, 13588),
            new(308, 7814, 2, 640, 5168, 1930, 15352),
            new(309, 12570, 7, 1568, 12728, 1714, 27852),
            new(310, 9070, 4, 1952, 15720, 2384, 28014),
            new(311, 7538, 1, 544, 4384, 1454, 13776),
            new(317, 9334, 4, 1664, 13400, 1564, 25018),
            new(318, 9596, 4, 1184, 9576, 1364, 21176),
            new(321, 12732, 8, 1984, 16070, 1518, 31240),
            new(322, 7822, 2, 1056, 8496, 3204, 20122),
            new(323, 9312, 3, 672, 5456, 4024, 19352),
        ],
        [
            new(4_911_230_510L, 765, new(312, 9996, 5, 1888, 15220, 584, 69486)),
            new(4_913_732_048L, 1044, new(319, 7538, 1, 544, 4376, 562, 71330)),
            new(4_915_518_896L, 2782, new(324, 7814, 2, 640, 5176, 584, 169098)),
        ]);

    [PrivateStagingFact(captures: true)]
    public void NeonsPostsResumeExactlyOnePlayerVisit() =>
        CheckPosts("Catfish Stage (neons to heart tank)",
            "19AD540E9F2F1E0BCA3E0006D7050A4F4B5A33855BC536281973AA3A42B5F636",
            "931BFD02446D98FFE459958B1D9695802CA5B7F9514EEC58163419E7AE38BE88", NeonsJobs,
        [
            new(433, 4_667_082_404L, 4_667_086_328L, 2),
            new(434, 4_667_364_720L, 4_667_367_400L),
            new(435, 4_667_787_530L, 4_667_790_210L),
            new(436, 4_668_078_064L, 4_668_080_744L),
            new(437, 4_668_496_878L, 4_668_499_558L),
            new(438, 4_668_863_766L, 4_668_866_446L),
            new(439, 4_669_147_502L, 4_669_150_182L),
            new(440, 4_669_492_590L, 4_669_495_270L),
            new(441, 4_669_840_384L, 4_669_843_064L),
            new(442, 4_670_215_444L, 4_670_218_124L),
            new(443, 4_670_583_722L, 4_670_586_402L),
            new(447, 4_671_984_538L, 4_671_988_068L),
            new(448, 4_672_314_624L, 4_672_317_304L),
            new(449, 4_672_666_552L, 4_672_669_232L),
            new(451, 4_673_401_764L, 4_673_405_294L),
            new(452, 4_673_738_684L, 4_673_741_364L),
            new(453, 4_674_123_330L, 4_674_126_010L),
            new(620, 4_733_812_978L, 4_733_816_902L, 3),
            new(621, 4_734_123_978L, 4_734_126_658L),
        ],
        [
            new(434, 14460, 10, 928, 7696, 2604, 25520),
            new(435, 7822, 2, 1056, 8496, 2372, 19250),
            new(436, 14460, 10, 928, 7664, 3326, 26210),
            new(437, 7538, 1, 544, 4376, 1584, 13898),
            new(438, 14460, 10, 928, 7664, 3536, 26420),
            new(439, 14468, 10, 1344, 11024, 1104, 27396),
            new(440, 9062, 4, 1632, 13154, 5150, 28206),
            new(441, 7538, 1, 544, 4384, 2094, 14456),
            new(442, 7814, 2, 640, 5168, 1008, 14430),
            new(443, 9618, 5, 2240, 18046, 3110, 31694),
            new(448, 9448, 4, 1536, 12386, 2138, 24692),
            new(449, 7538, 1, 544, 4376, 2372, 14726),
            new(452, 9996, 5, 1888, 15224, 2422, 28482),
            new(453, 7538, 1, 544, 4376, 1350, 13664),
            new(621, 12184, 7, 1728, 14002, 2224, 29290),
        ],
        [
            new(4_670_723_172L, 1159, new(444, 7814, 2, 640, 5168, 584, 78768)),
            new(4_672_867_370L, 1125, new(450, 9062, 4, 1632, 13160, 562, 86412)),
            new(4_674_296_854L, 107, new(454, 9996, 5, 1696, 13684, 584, 31258)),
            new(4_734_334_316L, 2347, new(622, 7538, 1, 544, 4376, 562, 143812)),
        ]);

    [PrivateStagingFact(captures: true)]
    public void ClimbPostsResumeExactlyOnePlayerVisit() =>
        CheckPosts("Catfish Stage (climbing to body armor)",
            "8CDC4C7D5EB87E242F32628E42290283900E7D37C261E7BA64A7DC842FAFBCDB",
            "C1BBD12A24A9358A47CAF0CC04A63EB63F93CCE5D0CAEBBF18477EFAA48F5B9A", ClimbJobs,
        [
            new(528, 5_160_543_428L, 5_160_547_352L, 4),
            new(529, 5_160_847_654L, 5_160_850_334L),
            new(531, 5_161_656_452L, 5_161_659_982L),
            new(532, 5_161_915_640L, 5_161_918_320L),
            new(533, 5_162_271_606L, 5_162_274_286L),
            new(534, 5_162_618_084L, 5_162_620_764L),
            new(536, 5_163_328_720L, 5_163_332_250L),
            new(537, 5_163_686_096L, 5_163_688_776L),
            new(538, 5_164_025_730L, 5_164_028_410L),
        ],
        [
            new(529, 14854, 10, 1344, 10992, 1240, 27926),
            new(532, 16084, 12, 1056, 8744, 2488, 28156),
            new(533, 7822, 2, 1056, 8496, 2898, 19816),
            new(534, 7814, 2, 640, 5176, 2300, 15770),
            new(537, 10004, 5, 2240, 18046, 2154, 31124),
            new(538, 7814, 2, 640, 5176, 3018, 16488),
        ],
        [
            new(5_161_029_342L, 643, new(530, 7814, 2, 640, 5176, 584, 50072)),
            new(5_162_816_166L, 1823, new(535, 7538, 1, 544, 4384, 584, 114644)),
            new(5_164_245_620L, 776, new(539, 7538, 1, 544, 4376, 562, 56418)),
        ]);
}
