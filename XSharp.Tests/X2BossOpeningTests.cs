using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [X2DefeatSourceFact]
    public void X2BossOpeningSelectorsResolveToTheFirstSubmittedBodyPackets()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", rom.Sha1);

        // test_x2_boss_victory.test_first_death_submission_reaches_the_device_list
        // checks the actual queue. Here independently resolve its two ROM lookups.
        Check(0x50, 0x09, 0xF263, 13, 0x0FFB33); // Morph Moth
        Check(0x3E, 0x12, 0xEAC1, 40, 0x0FAE3C); // Wire Sponge
        Check(0x33, 0x11, 0xE196, 25, 0x0EECD7); // Bubble Crab
        Check(0x33, 0x1A, 0xE21A, 61, 0x0EF04B); // Airborne
        Check(0x58, 0x14, 0xC2DD, 51, 0x109A2C); // Flame Stag
        Check(0x3F, 0x12, 0xDE92, 35, 0x0FC84D); // Magna Centipede
        Check(0x2E, 0x18, 0xCA2F, 10, 0x0ECB8A); // Crystal Snail
        Check(0x2E, 0x17, 0xCAFC, 38, 0x0ED64E); // Separated
        Check(0x49, 0x15, 0xCDD9, 49, 0x0FF0FB); // Overdrive Ostrich
        Check(0x61, 0x0A, 0xC108, 33, 0x10D067); // Wheel Gator

        void Check(int group, int selector, int script, int image, int pointer)
        {
            int scripts = rom.Number(0x2FA000 + 3 * group, 3);
            int record = scripts + rom.Number(scripts + 2 * selector, 2);
            Assert.Equal(0x2F0000 | script, record);
            Assert.Equal(image, rom.Number(record + 2) & 127);
            int assemblies = rom.Number(0x0D8000 + 3 * group, 3);
            Assert.Equal(pointer, rom.Number(assemblies + 3 * image, 3));
        }
    }
}
