using System.Collections.Generic;
using XSharp.Engine.Content;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Players;

internal readonly record struct NativeArmorPose(OriginalGame Game, bool Upward, byte Image);

/// <summary>Reviewed native image/pivot bindings into the existing authored atlas.
/// The diagnostic receipt retains pixel differences; these bindings do not claim
/// that every authored armor pixel matches its native counterpart.</summary>
internal static class NativeArmorPoseAtlas
{
    internal static readonly IReadOnlyDictionary<NativeArmorPose, Box> Poses = new Dictionary<NativeArmorPose, Box>
    {
        [new(OriginalGame.X2, false, 82)] = new(628, 221, 611, 200, 32, 37),
        [new(OriginalGame.X2, false, 83)] = new(664, 221, 647, 200, 31, 37),
        [new(OriginalGame.X2, false, 84)] = new(694, 221, 681, 204, 36, 33),
        [new(OriginalGame.X2, false, 85)] = new(733, 221, 719, 204, 38, 33),
        [new(OriginalGame.X2, false, 86)] = new(773, 221, 760, 203, 28, 34),
        [new(OriginalGame.X2, false, 87)] = new(807, 221, 793, 204, 32, 33),
        [new(OriginalGame.X2, false, 88)] = new(844, 221, 830, 204, 29, 33),
        [new(OriginalGame.X2, false, 89)] = new(878, 221, 864, 204, 37, 33),
        [new(OriginalGame.X2, false, 90)] = new(919, 221, 904, 204, 40, 33),
        [new(OriginalGame.X2, false, 91)] = new(622, 259, 613, 240, 28, 41),
        [new(OriginalGame.X2, false, 92)] = new(657, 259, 645, 240, 28, 43),
        [new(OriginalGame.X2, false, 93)] = new(691, 259, 688, 240, 29, 42),
        [new(OriginalGame.X2, false, 94)] = new(731, 259, 725, 240, 32, 44),
        [new(OriginalGame.X2, false, 95)] = new(803, 259, 795, 241, 30, 42),
        [new(OriginalGame.X2, false, 96)] = new(843, 259, 834, 241, 27, 41),
        [new(OriginalGame.X2, false, 97)] = new(871, 259, 867, 241, 34, 43),
        [new(OriginalGame.X2, false, 98)] = new(917, 259, 911, 241, 32, 42),

        [new(OriginalGame.X3, false, 82)] = new(969, 128, 952, 108, 32, 36),
        [new(OriginalGame.X3, false, 83)] = new(1005, 128, 988, 108, 31, 36),
        [new(OriginalGame.X3, false, 84)] = new(1035, 128, 1022, 112, 36, 32),
        [new(OriginalGame.X3, false, 85)] = new(1074, 128, 1060, 112, 41, 32),
        [new(OriginalGame.X3, false, 86)] = new(1114, 128, 1101, 110, 28, 34),
        [new(OriginalGame.X3, false, 87)] = new(1148, 128, 1134, 112, 32, 32),
        [new(OriginalGame.X3, false, 88)] = new(1185, 128, 1171, 112, 29, 32),
        [new(OriginalGame.X3, false, 89)] = new(1219, 128, 1205, 112, 37, 32),
        [new(OriginalGame.X3, false, 90)] = new(1260, 128, 1245, 112, 43, 32),
        [new(OriginalGame.X3, false, 91)] = new(962, 170, 953, 152, 28, 40),
        [new(OriginalGame.X3, false, 92)] = new(1000, 170, 988, 152, 28, 42),
        [new(OriginalGame.X3, false, 93)] = new(1031, 170, 1028, 152, 29, 41),
        [new(OriginalGame.X3, false, 94)] = new(1072, 170, 1066, 152, 35, 43),
        [new(OriginalGame.X3, false, 95)] = new(1143, 170, 1135, 152, 30, 42),
        [new(OriginalGame.X3, false, 96)] = new(1181, 170, 1172, 152, 27, 41),
        [new(OriginalGame.X3, false, 97)] = new(1212, 170, 1208, 152, 34, 43),
        [new(OriginalGame.X3, false, 98)] = new(1259, 170, 1253, 152, 35, 42),
        [new(OriginalGame.X3, true, 22)] = new(1082, 80, 1075, 62, 23, 42),
        [new(OriginalGame.X3, true, 23)] = new(1106, 80, 1101, 62, 25, 37),
        [new(OriginalGame.X3, true, 24)] = new(1137, 80, 1131, 59, 16, 44),
        [new(OriginalGame.X3, true, 25)] = new(1163, 80, 1152, 61, 23, 42),
        [new(OriginalGame.X3, true, 26)] = new(1194, 81, 1182, 63, 25, 40),
        [new(OriginalGame.X3, true, 27)] = new(1227, 82, 1214, 63, 29, 38),
        [new(OriginalGame.X3, true, 28)] = new(1261, 83, 1248, 63, 29, 44),

    };
}
