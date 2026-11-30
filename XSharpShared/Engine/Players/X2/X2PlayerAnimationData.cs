using System;
using System.Collections.Generic;
// Generated from X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C.
// Sprite 00 animation table $2F:A222; aliases retain their original entry and shared loop.
namespace XSharp.Gameplay.X2;

internal static class X2PlayerAnimationData
{
    private static readonly Dictionary<ushort, NativeAnimationScript> Scripts = new()
    {
        [0xA32C] = new(0xA32C, [
            new(5,0x00,29),
            new(5,0x80,29),
        ], 1),
        [0xA334] = new(0xA334, [
            new(5,0x80,109),
        ], 0),
        [0xA339] = new(0xA339, [
            new(5,0x80,110),
        ], 0),
        [0xA33E] = new(0xA33E, [
            new(4,0x00,111),
            new(4,0x80,111),
        ], 1),
        [0xA346] = new(0xA346, [
            new(7,0x00,104),
            new(8,0x00,107),
            new(9,0x00,108),
            new(6,0x40,108),
            new(8,0x40,107),
            new(9,0x40,104),
            new(9,0xC0,104),
        ], 6),
        [0xA35D] = new(0xA35D, [
            new(8,0x00,104),
            new(8,0x00,106),
            new(8,0x80,105),
        ], 2),
        [0xA360] = new(0xA360, [
            new(8,0x00,106),
            new(8,0x80,105),
        ], 1),
        [0xA363] = new(0xA363, [
            new(8,0x80,105),
        ], 0),
        [0xA368] = new(0xA368, [
            new(8,0x80,104),
        ], 0),
        [0xA36D] = new(0xA36D, [
            new(8,0x00,105),
            new(8,0x00,106),
            new(8,0x80,104),
        ], 2),
        [0xA378] = new(0xA378, [
            new(8,0x00,99),
            new(6,0x00,100),
            new(255,0x80,101),
        ], 2),
        [0xA383] = new(0xA383, [
            new(1,0x00,102),
            new(3,0x00,103),
            new(1,0x00,102),
            new(3,0x00,103),
            new(1,0x00,102),
            new(3,0x00,103),
            new(1,0x00,102),
            new(3,0x00,103),
            new(255,0x80,102),
        ], 8),
        [0xA3A0] = new(0xA3A0, [
            new(2,0x00,91),
            new(5,0x01,92),
            new(1,0x42,93),
            new(1,0x03,93),
            new(12,0x04,94),
            new(255,0x95,94),
        ], 5),
        [0xA3A3] = new(0xA3A3, [
            new(5,0x01,92),
            new(1,0x42,93),
            new(1,0x03,93),
            new(12,0x04,94),
            new(255,0x95,94),
        ], 4),
        [0xA3A6] = new(0xA3A6, [
            new(1,0x42,93),
            new(1,0x03,93),
            new(12,0x04,94),
            new(255,0x95,94),
        ], 3),
        [0xA3A9] = new(0xA3A9, [
            new(1,0x03,93),
            new(12,0x04,94),
            new(255,0x95,94),
        ], 2),
        [0xA3AC] = new(0xA3AC, [
            new(12,0x04,94),
            new(255,0x95,94),
        ], 1),
        [0xA3AF] = new(0xA3AF, [
            new(255,0x95,94),
        ], 0),
        [0xA3B4] = new(0xA3B4, [
            new(2,0x00,95),
            new(5,0x01,96),
            new(1,0x42,97),
            new(1,0x03,97),
            new(12,0x04,98),
            new(255,0x85,98),
        ], 5),
        [0xA3B7] = new(0xA3B7, [
            new(5,0x01,96),
            new(1,0x42,97),
            new(1,0x03,97),
            new(12,0x04,98),
            new(255,0x85,98),
        ], 4),
        [0xA3BA] = new(0xA3BA, [
            new(1,0x42,97),
            new(1,0x03,97),
            new(12,0x04,98),
            new(255,0x85,98),
        ], 3),
        [0xA3BD] = new(0xA3BD, [
            new(1,0x03,97),
            new(12,0x04,98),
            new(255,0x85,98),
        ], 2),
        [0xA3C0] = new(0xA3C0, [
            new(12,0x04,98),
            new(255,0x85,98),
        ], 1),
        [0xA3C3] = new(0xA3C3, [
            new(255,0x85,98),
        ], 0),
        [0xA3C8] = new(0xA3C8, [
            new(2,0x00,95),
            new(3,0x01,96),
            new(2,0x02,96),
            new(1,0x43,97),
            new(1,0x04,97),
            new(12,0x05,98),
            new(255,0x86,98),
        ], 6),
        [0xA3CB] = new(0xA3CB, [
            new(3,0x01,96),
            new(2,0x02,96),
            new(1,0x43,97),
            new(1,0x04,97),
            new(12,0x05,98),
            new(255,0x86,98),
        ], 5),
        [0xA3CE] = new(0xA3CE, [
            new(2,0x02,96),
            new(1,0x43,97),
            new(1,0x04,97),
            new(12,0x05,98),
            new(255,0x86,98),
        ], 4),
        [0xA3D1] = new(0xA3D1, [
            new(1,0x43,97),
            new(1,0x04,97),
            new(12,0x05,98),
            new(255,0x86,98),
        ], 3),
        [0xA3D4] = new(0xA3D4, [
            new(1,0x04,97),
            new(12,0x05,98),
            new(255,0x86,98),
        ], 2),
        [0xA3D7] = new(0xA3D7, [
            new(12,0x05,98),
            new(255,0x86,98),
        ], 1),
        [0xA3DA] = new(0xA3DA, [
            new(255,0x86,98),
        ], 0),
        [0xA3DF] = new(0xA3DF, [
            new(2,0x00,87),
            new(5,0x01,88),
            new(1,0x42,89),
            new(1,0x03,89),
            new(16,0x04,90),
            new(255,0x85,90),
        ], 5),
        [0xA3E2] = new(0xA3E2, [
            new(5,0x01,88),
            new(1,0x42,89),
            new(1,0x03,89),
            new(16,0x04,90),
            new(255,0x85,90),
        ], 4),
        [0xA3E5] = new(0xA3E5, [
            new(1,0x42,89),
            new(1,0x03,89),
            new(16,0x04,90),
            new(255,0x85,90),
        ], 3),
        [0xA3E8] = new(0xA3E8, [
            new(1,0x03,89),
            new(16,0x04,90),
            new(255,0x85,90),
        ], 2),
        [0xA3EB] = new(0xA3EB, [
            new(16,0x04,90),
            new(255,0x85,90),
        ], 1),
        [0xA3EE] = new(0xA3EE, [
            new(255,0x85,90),
        ], 0),
        [0xA3F3] = new(0xA3F3, [
            new(2,0x00,82),
            new(5,0x01,83),
            new(1,0x42,84),
            new(1,0x03,84),
            new(7,0x04,85),
            new(7,0x95,85),
        ], 5),
        [0xA3F6] = new(0xA3F6, [
            new(5,0x01,83),
            new(1,0x42,84),
            new(1,0x03,84),
            new(7,0x04,85),
            new(7,0x95,85),
        ], 4),
        [0xA3F9] = new(0xA3F9, [
            new(1,0x42,84),
            new(1,0x03,84),
            new(7,0x04,85),
            new(7,0x95,85),
        ], 3),
        [0xA3FC] = new(0xA3FC, [
            new(1,0x03,84),
            new(7,0x04,85),
            new(7,0x95,85),
        ], 2),
        [0xA3FF] = new(0xA3FF, [
            new(7,0x04,85),
            new(7,0x95,85),
        ], 1),
        [0xA402] = new(0xA402, [
            new(7,0x95,85),
        ], 0),
        [0xA407] = new(0xA407, [
            new(2,0x00,86),
            new(2,0x01,87),
            new(5,0x02,88),
            new(1,0x43,89),
            new(1,0x04,89),
            new(16,0x05,90),
            new(255,0x86,90),
        ], 6),
        [0xA40A] = new(0xA40A, [
            new(2,0x01,87),
            new(5,0x02,88),
            new(1,0x43,89),
            new(1,0x04,89),
            new(16,0x05,90),
            new(255,0x86,90),
        ], 5),
        [0xA40D] = new(0xA40D, [
            new(5,0x02,88),
            new(1,0x43,89),
            new(1,0x04,89),
            new(16,0x05,90),
            new(255,0x86,90),
        ], 4),
        [0xA410] = new(0xA410, [
            new(1,0x43,89),
            new(1,0x04,89),
            new(16,0x05,90),
            new(255,0x86,90),
        ], 3),
        [0xA413] = new(0xA413, [
            new(1,0x04,89),
            new(16,0x05,90),
            new(255,0x86,90),
        ], 2),
        [0xA416] = new(0xA416, [
            new(16,0x05,90),
            new(255,0x86,90),
        ], 1),
        [0xA419] = new(0xA419, [
            new(255,0x86,90),
        ], 0),
        [0xA41E] = new(0xA41E, [
            new(8,0x00,80),
            new(1,0x01,80),
            new(48,0x00,80),
            new(32,0x80,80),
        ], 0),
        [0xA42C] = new(0xA42C, [
            new(4,0x00,77),
            new(1,0x01,78),
            new(1,0x00,78),
            new(2,0x40,79),
            new(2,0x00,78),
            new(2,0x40,79),
            new(2,0x00,78),
            new(2,0x40,79),
            new(4,0x00,78),
            new(4,0x80,77),
        ], 9),
        [0xA44C] = new(0xA44C, [
            new(2,0x00,51),
            new(2,0x00,52),
            new(255,0x80,52),
        ], 2),
        [0xA457] = new(0xA457, [
            new(255,0x80,75),
        ], 0),
        [0xA45C] = new(0xA45C, [
            new(2,0x00,75),
            new(2,0x80,76),
        ], 0),
        [0xA464] = new(0xA464, [
            new(6,0x00,67),
            new(255,0x80,67),
        ], 1),
        [0xA46C] = new(0xA46C, [
            new(4,0x00,72),
            new(4,0x00,73),
            new(255,0x80,73),
        ], 2),
        [0xA477] = new(0xA477, [
            new(4,0x00,73),
            new(4,0x00,72),
            new(255,0x80,72),
        ], 2),
        [0xA482] = new(0xA482, [
            new(8,0x00,71),
            new(3,0x00,70),
            new(3,0x00,69),
            new(8,0x00,68),
            new(3,0x00,69),
            new(3,0x80,70),
        ], 0),
        [0xA496] = new(0xA496, [
            new(8,0x00,74),
            new(255,0x80,74),
        ], 1),
        [0xA49E] = new(0xA49E, [
            new(255,0x80,60),
        ], 0),
        [0xA4A3] = new(0xA4A3, [
            new(2,0x00,61),
            new(1,0x00,66),
            new(1,0x00,65),
            new(1,0x00,64),
            new(1,0x00,63),
            new(1,0x00,62),
            new(255,0x80,62),
        ], 6),
        [0xA4BA] = new(0xA4BA, [
            new(1,0x00,62),
            new(1,0x00,63),
            new(1,0x00,64),
            new(1,0x00,65),
            new(1,0x00,66),
            new(2,0x00,61),
            new(255,0x80,61),
        ], 6),
        [0xA4D1] = new(0xA4D1, [
            new(80,0x00,0),
            new(4,0x00,1),
            new(8,0x00,2),
            new(4,0x00,1),
            new(48,0x00,0),
            new(4,0x00,1),
            new(4,0x00,2),
            new(4,0x00,1),
            new(4,0x00,0),
            new(4,0x00,1),
            new(4,0x00,2),
            new(4,0x80,1),
        ], 0),
        [0xA4F7] = new(0xA4F7, [
            new(2,0x00,3),
            new(2,0x01,4),
            new(3,0x02,5),
            new(3,0x03,6),
            new(3,0x04,7),
            new(2,0x05,8),
            new(2,0x06,9),
            new(3,0x07,10),
            new(3,0x08,11),
            new(3,0x89,12),
        ], 0),
        [0xA517] = new(0xA517, [
            new(4,0x00,23),
            new(4,0x01,24),
            new(4,0x82,25),
        ], 2),
        [0xA51A] = new(0xA51A, [
            new(4,0x01,24),
            new(4,0x82,25),
        ], 1),
        [0xA51D] = new(0xA51D, [
            new(4,0x82,25),
        ], 0),
        [0xA522] = new(0xA522, [
            new(8,0x00,51),
            new(8,0x80,52),
        ], 1),
        [0xA52A] = new(0xA52A, [
            new(4,0x00,25),
            new(4,0x01,26),
            new(4,0x82,27),
        ], 2),
        [0xA52D] = new(0xA52D, [
            new(4,0x01,26),
            new(4,0x82,27),
        ], 1),
        [0xA530] = new(0xA530, [
            new(4,0x82,27),
        ], 0),
        [0xA535] = new(0xA535, [
            new(3,0x00,28),
            new(3,0x01,29),
            new(3,0x81,29),
        ], 2),
        [0xA538] = new(0xA538, [
            new(3,0x01,29),
            new(3,0x81,29),
        ], 1),
        [0xA540] = new(0xA540, [
            new(5,0x00,49),
            new(2,0x80,50),
        ], 1),
        [0xA548] = new(0xA548, [
            new(1,0x40,30),
            new(9,0x00,30),
            new(10,0x00,0),
            new(10,0x00,31),
            new(10,0x00,0),
            new(1,0x40,30),
            new(9,0x00,30),
            new(10,0x00,0),
            new(10,0x00,31),
            new(10,0x00,0),
            new(1,0x40,30),
            new(9,0x00,30),
            new(10,0x00,0),
            new(10,0x00,31),
            new(2,0x00,1),
            new(6,0x00,2),
            new(2,0x80,1),
        ], 0),
        [0xA57D] = new(0xA57D, [
            new(3,0x00,13),
            new(3,0x01,14),
            new(3,0x02,15),
            new(2,0x03,16),
            new(3,0x04,17),
            new(3,0x05,18),
            new(3,0x06,19),
            new(3,0x07,20),
            new(2,0x08,21),
            new(3,0x89,22),
        ], 0),
        [0xA59D] = new(0xA59D, [
            new(3,0x00,37),
            new(3,0x01,38),
            new(3,0x81,38),
        ], 2),
        [0xA5A0] = new(0xA5A0, [
            new(3,0x01,38),
            new(3,0x81,38),
        ], 1),
        [0xA5A8] = new(0xA5A8, [
            new(4,0x00,51),
            new(1,0x01,52),
            new(1,0x00,52),
            new(2,0x40,53),
            new(2,0x00,52),
            new(2,0x40,53),
            new(2,0x00,52),
            new(2,0x40,53),
            new(13,0x00,52),
            new(4,0x80,51),
        ], 9),
        [0xA5C8] = new(0xA5C8, [
            new(4,0x00,32),
            new(4,0x01,33),
            new(4,0x82,34),
        ], 2),
        [0xA5CB] = new(0xA5CB, [
            new(4,0x01,33),
            new(4,0x82,34),
        ], 1),
        [0xA5CE] = new(0xA5CE, [
            new(4,0x82,34),
        ], 0),
        [0xA5D3] = new(0xA5D3, [
            new(4,0x00,34),
            new(4,0x01,35),
            new(4,0x82,36),
        ], 2),
        [0xA5D6] = new(0xA5D6, [
            new(4,0x01,35),
            new(4,0x82,36),
        ], 1),
        [0xA5D9] = new(0xA5D9, [
            new(4,0x82,36),
        ], 0),
        [0xA5DE] = new(0xA5DE, [
            new(4,0x00,0),
            new(4,0x00,0),
            new(4,0x80,0),
        ], 0),
        [0xA5E9] = new(0xA5E9, [
            new(8,0x80,81),
        ], 0),
        [0xA5EE] = new(0xA5EE, [
            new(4,0x00,42),
            new(255,0x81,43),
        ], 1),
        [0xA5F1] = new(0xA5F1, [
            new(255,0x81,43),
        ], 0),
        [0xA5F6] = new(0xA5F6, [
            new(6,0x00,39),
            new(6,0x41,40),
            new(6,0xC2,41),
        ], 2),
        [0xA5F9] = new(0xA5F9, [
            new(6,0x41,40),
            new(6,0xC2,41),
        ], 1),
        [0xA5FC] = new(0xA5FC, [
            new(6,0xC2,41),
        ], 0),
        [0xA601] = new(0xA601, [
            new(4,0x00,47),
            new(255,0x81,48),
        ], 1),
        [0xA604] = new(0xA604, [
            new(255,0x81,48),
        ], 0),
        [0xA609] = new(0xA609, [
            new(6,0x00,44),
            new(6,0x41,45),
            new(6,0xC2,46),
        ], 2),
        [0xA60C] = new(0xA60C, [
            new(6,0x41,45),
            new(6,0xC2,46),
        ], 1),
        [0xA60F] = new(0xA60F, [
            new(6,0xC2,46),
        ], 0),
        [0xA614] = new(0xA614, [
            new(2,0x00,54),
            new(1,0x01,55),
            new(1,0x42,55),
            new(2,0x83,56),
        ], 3),
        [0xA617] = new(0xA617, [
            new(1,0x01,55),
            new(1,0x42,55),
            new(2,0x83,56),
        ], 2),
        [0xA61A] = new(0xA61A, [
            new(1,0x42,55),
            new(2,0x83,56),
        ], 1),
        [0xA61D] = new(0xA61D, [
            new(2,0x83,56),
        ], 0),
        [0xA622] = new(0xA622, [
            new(2,0x00,54),
            new(6,0x80,54),
        ], 0),
        [0xA62A] = new(0xA62A, [
            new(2,0x00,57),
            new(1,0x01,58),
            new(1,0x42,58),
            new(2,0x83,59),
        ], 3),
        [0xA62D] = new(0xA62D, [
            new(1,0x01,58),
            new(1,0x42,58),
            new(2,0x83,59),
        ], 2),
        [0xA630] = new(0xA630, [
            new(1,0x42,58),
            new(2,0x83,59),
        ], 1),
        [0xA633] = new(0xA633, [
            new(2,0x83,59),
        ], 0),
        [0xA638] = new(0xA638, [
            new(2,0x00,57),
            new(6,0x80,57),
        ], 0),
    };
    private static readonly NativeAnimationScript[] Bindings =
    [
        Scripts[0xA540], // 00
        Scripts[0xA5C8], // 01
        Scripts[0xA5CB], // 02
        Scripts[0xA5CE], // 03
        Scripts[0xA5D3], // 04
        Scripts[0xA5D6], // 05
        Scripts[0xA5D9], // 06
        Scripts[0xA59D], // 07
        Scripts[0xA5A0], // 08
        Scripts[0xA57D], // 09
        Scripts[0xA57D] with { InitialEntry=1 }, // 0A
        Scripts[0xA57D] with { InitialEntry=2 }, // 0B
        Scripts[0xA57D] with { InitialEntry=3 }, // 0C
        Scripts[0xA57D] with { InitialEntry=4 }, // 0D
        Scripts[0xA57D] with { InitialEntry=5 }, // 0E
        Scripts[0xA57D] with { InitialEntry=6 }, // 0F
        Scripts[0xA57D] with { InitialEntry=7 }, // 10
        Scripts[0xA57D] with { InitialEntry=8 }, // 11
        Scripts[0xA57D] with { InitialEntry=9 }, // 12
        Scripts[0xA62A], // 13
        Scripts[0xA62D], // 14
        Scripts[0xA630], // 15
        Scripts[0xA633], // 16
        Scripts[0xA638], // 17
        Scripts[0xA609], // 18
        Scripts[0xA60C], // 19
        Scripts[0xA60F], // 1A
        Scripts[0xA601], // 1B
        Scripts[0xA604], // 1C
        Scripts[0xA540], // 1D
        Scripts[0xA540], // 1E
        Scripts[0xA496], // 1F
        Scripts[0xA496], // 20
        Scripts[0xA496], // 21
        Scripts[0xA496], // 22
        Scripts[0xA3DF], // 23
        Scripts[0xA3E2], // 24
        Scripts[0xA3E5], // 25
        Scripts[0xA3E8], // 26
        Scripts[0xA3EB], // 27
        Scripts[0xA3EE], // 28
        Scripts[0xA3F3], // 29
        Scripts[0xA3F6], // 2A
        Scripts[0xA3F9], // 2B
        Scripts[0xA3FC], // 2C
        Scripts[0xA3FF], // 2D
        Scripts[0xA402], // 2E
        Scripts[0xA407], // 2F
        Scripts[0xA40A], // 30
        Scripts[0xA40D], // 31
        Scripts[0xA410], // 32
        Scripts[0xA413], // 33
        Scripts[0xA416], // 34
        Scripts[0xA419], // 35
        Scripts[0xA3B4], // 36
        Scripts[0xA3B7], // 37
        Scripts[0xA3BA], // 38
        Scripts[0xA3BD], // 39
        Scripts[0xA3C0], // 3A
        Scripts[0xA3C3], // 3B
        Scripts[0xA3A0], // 3C
        Scripts[0xA3A3], // 3D
        Scripts[0xA3A6], // 3E
        Scripts[0xA3A9], // 3F
        Scripts[0xA3AC], // 40
        Scripts[0xA3AF], // 41
        Scripts[0xA3C8], // 42
        Scripts[0xA3CB], // 43
        Scripts[0xA3CE], // 44
        Scripts[0xA3D1], // 45
        Scripts[0xA3D4], // 46
        Scripts[0xA3D7], // 47
        Scripts[0xA3DA], // 48
        Scripts[0xA4D1], // 49
        Scripts[0xA517], // 4A
        Scripts[0xA51A], // 4B
        Scripts[0xA51D], // 4C
        Scripts[0xA52A], // 4D
        Scripts[0xA52D], // 4E
        Scripts[0xA530], // 4F
        Scripts[0xA535], // 50
        Scripts[0xA538], // 51
        Scripts[0xA4F7], // 52
        Scripts[0xA4F7] with { InitialEntry=1 }, // 53
        Scripts[0xA4F7] with { InitialEntry=2 }, // 54
        Scripts[0xA4F7] with { InitialEntry=3 }, // 55
        Scripts[0xA4F7] with { InitialEntry=4 }, // 56
        Scripts[0xA4F7] with { InitialEntry=5 }, // 57
        Scripts[0xA4F7] with { InitialEntry=6 }, // 58
        Scripts[0xA4F7] with { InitialEntry=7 }, // 59
        Scripts[0xA4F7] with { InitialEntry=8 }, // 5A
        Scripts[0xA4F7] with { InitialEntry=9 }, // 5B
        Scripts[0xA614], // 5C
        Scripts[0xA617], // 5D
        Scripts[0xA61A], // 5E
        Scripts[0xA61D], // 5F
        Scripts[0xA622], // 60
        Scripts[0xA5F6], // 61
        Scripts[0xA5F9], // 62
        Scripts[0xA5FC], // 63
        Scripts[0xA5EE], // 64
        Scripts[0xA5F1], // 65
        Scripts[0xA5E9], // 66
        Scripts[0xA548], // 67
        Scripts[0xA464], // 68
        Scripts[0xA46C], // 69
        Scripts[0xA477], // 6A
        Scripts[0xA482], // 6B
        Scripts[0xA5A8], // 6C
        Scripts[0xA522], // 6D
        Scripts[0xA5DE], // 6E
        Scripts[0xA49E], // 6F
        Scripts[0xA4A3], // 70
        Scripts[0xA4BA], // 71
        Scripts[0xA44C], // 72
        Scripts[0xA457], // 73
        Scripts[0xA45C], // 74
        Scripts[0xA42C], // 75
        Scripts[0xA41E], // 76
        Scripts[0xA41E], // 77
        Scripts[0xA41E], // 78
        Scripts[0xA378], // 79
        Scripts[0xA383], // 7A
        Scripts[0xA35D], // 7B
        Scripts[0xA360], // 7C
        Scripts[0xA363], // 7D
        Scripts[0xA368], // 7E
        Scripts[0xA36D], // 7F
        Scripts[0xA346], // 80
        Scripts[0xA32C], // 81
        Scripts[0xA334], // 82
        Scripts[0xA339], // 83
        Scripts[0xA33E], // 84
    ];
    internal static NativeAnimationScript Get(byte id)
    {
        return id < Bindings.Length ? Bindings[id] :
        throw new ArgumentOutOfRangeException(nameof(id));
    }

    internal static byte Find(ushort address)
    {
        for (int id = 0; id < Bindings.Length; id++)
        {
            var script = Bindings[id];
            int offset = address - script.Address;
            if (offset >= 0 && offset % 3 == 0 && offset / 3 < script.Entries.Length)
                return (byte) id;
        }
        throw new ArgumentOutOfRangeException(nameof(address));
    }
}
