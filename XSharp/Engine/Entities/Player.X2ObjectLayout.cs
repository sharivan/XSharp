namespace XSharp.Engine.Entities;

public partial class Player : IX2ObjectLayout
{
    // Share the transfer controller's current pose, including outgoing cells.
    // Native OBJ group $00. Keep the original order including transparent margins.
    private static readonly X2ObjectPiece[] Pieces00 =
    [
        new(0, -24, 8), new(-13, -8, 8), new(11, -8, 8), new(-5, -16, 16), new(-8, 0, 8), new(-16, 8, 8),
        new(-8, 8, 8), new(0, 0, 16)
    ];
    private static readonly X2ObjectPiece[] Pieces03 =
    [
        new(10, 0, 8), new(-6, -8, 8), new(4, -24, 8), new(-6, 0, 16), new(2, -16, 16)
    ];
    private static readonly X2ObjectPiece[] Pieces04 =
    [
        new(7, 0, 8), new(-1, -24, 8), new(7, -24, 8), new(-9, 0, 16), new(-1, -16, 16)
    ];
    private static readonly X2ObjectPiece[] Pieces05 =
    [
        new(4, -24, 8), new(-6, -8, 8), new(-6, -16, 8), new(-12, 0, 16), new(4, 0, 16),
        new(2, -16, 16)
    ];
    private static readonly X2ObjectPiece[] Pieces06 =
    [
        new(18, -8, 8), new(2, -24, 8), new(-6, -16, 8), new(4, 8, 8), new(12, 8, 8),
        new(2, 0, 8), new(10, 0, 8), new(-14, -8, 16), new(2, -16, 16)
    ];
    private static readonly X2ObjectPiece[] Pieces07 =
    [
        new(-6, -8, 8), new(-11, 8, 8), new(13, 8, 8), new(2, -24, 8), new(-11, 0, 8),
        new(-3, 0, 16), new(2, -16, 16)
    ];
    private static readonly X2ObjectPiece[] Pieces08 =
    [
        new(10, 0, 8), new(-14, 5, 8), new(4, -24, 8), new(-6, 0, 16), new(-1, -16, 16)
    ];
    private static readonly X2ObjectPiece[] Pieces09 =
    [
        new(2, -24, 8), new(10, -24, 8), new(-8, -8, 8), new(-8, 0, 8), new(-6, 8, 8),
        new(-14, 8, 8), new(0, 0, 8), new(8, 0, 8), new(0, -16, 16)
    ];
    private static readonly X2ObjectPiece[] Pieces0A =
    [
        new(-11, 0, 16), new(5, 0, 16), new(4, -24, 8), new(-12, -8, 8), new(-4, -8, 8),
        new(4, -8, 8), new(12, -8, 8), new(-6, -16, 8), new(2, -16, 8), new(10, -16, 8)
    ];
    private static readonly X2ObjectPiece[] Pieces0B =
    [
        new(17, -8, 8), new(2, -24, 8), new(-7, -16, 8), new(2, 0, 16), new(-14, 0, 8),
        new(-6, 0, 8), new(-15, -8, 8), new(-7, -8, 8), new(1, -16, 16)
    ];
    private static readonly X2ObjectPiece[] Pieces0C =
    [
        new(-14, 8, 8), new(-7, 8, 8), new(2, -24, 8), new(-6, -16, 8), new(-14, -8, 8),
        new(-6, -8, 8), new(-14, 0, 8), new(-6, 0, 8), new(2, 0, 16), new(2, -16, 16)
    ];
    private static readonly X2ObjectPiece[] Pieces19 =
    [
        new(-2, 0, 16), new(-2, 16, 8), new(-2, -8, 8), new(6, -8, 8), new(-10, -16, 8), new(-7, -24, 8),
        new(2, -26, 8), new(1, -24, 8), new(-2, -16, 8), new(6, -16, 8)
    ];
    private static readonly X2ObjectPiece[] Pieces27 =
    [
        new(-11, -17, 8), new(6, -12, 8), new(6, -20, 8), new(-1, 7, 16), new(-2, -1, 8), new(6, -1, 8),
        new(-3, -17, 8), new(5, -17, 8), new(-11, -9, 8), new(4, -9, 8), new(-3, -9, 8)
    ];
    private static readonly X2ObjectPiece[] Pieces28 =
    [
        new(6, -8, 8), new(-10, 16, 8), new(6, 0, 8), new(-2, -2, 8), new(-13, 0, 16), new(-10, -24, 8),
        new(6, -16, 8), new(-10, -8, 8), new(-2, -8, 8), new(-10, -16, 8), new(-2, -16, 8), new(6, -8, 8)
    ];
    private static readonly X2ObjectPiece[] Pieces29 =
    [
        new(-2, -1, 8), new(6, -1, 8), new(-14, 1, 16), new(-14, 17, 8), new(-12, -23, 8), new(-11, -7, 8),
        new(-11, -15, 8), new(-3, -15, 16)
    ];
    private static readonly X2ObjectPiece[] Pieces33 =
    [
        new(-10, -22, 16), new(-10, 2, 8), new(-18, -5, 8), new(-10, -6, 8), new(-18, 10, 8), new(-10, 10, 8),
        new(-2, 10, 8), new(6, 10, 8), new(-2, -6, 16)
    ];
    private static readonly X2ObjectPiece[] Pieces34 =
    [
        new(-17, -1, 8), new(-9, -1, 8), new(-9, 15, 8), new(-9, 7, 8), new(5, 15, 8), new(-1, 7, 8),
        new(7, 7, 8), new(-1, -9, 16), new(-17, -17, 16)
    ];
    private static readonly X2ObjectPiece[] Pieces35 =
    [
        new(-1, -17, 8), new(-17, -25, 16), new(-17, 7, 16), new(-1, 7, 16), new(-17, -9, 16), new(-1, -9, 16)
    ];
    private static readonly X2ObjectPiece[] Pieces51 =
    [
        new(-16, -8, 8), new(8, 8, 8), new(8, 0, 8), new(-16, 8, 8), new(-8, 0, 16), new(1, -24, 8),
        new(-8, -8, 8), new(-8, -16, 8), new(0, -16, 16)
    ];
    private static readonly X2ObjectPiece[] Pieces68 =
    [
        new(-8, -29, 16), new(-17, 3, 8), new(-17, -5, 8), new(-9, -5, 8), new(-16, -13, 8), new(-8, -13, 8),
        new(0, -13, 8)
    ];
    private static readonly X2ObjectPiece[] Pieces69 =
    [
        new(-19, -12, 16), new(-11, -20, 8), new(-3, -20, 8), new(-11, -36, 16)
    ];
    private static readonly X2ObjectPiece[] Pieces6A =
    [
        new(-17, -1, 8), new(-18, -17, 16), new(-2, -17, 8), new(-10, -33, 16)
    ];
    private static readonly X2ObjectPiece[] Pieces6B =
    [
        new(-7, -8, 16), new(9, -16, 8), new(-7, -24, 16)
    ];
    private static readonly X2ObjectPiece[] Pieces6C =
    [
        new(-6, -8, 8), new(9, -8, 8), new(12, -16, 8), new(-4, -24, 16)
    ];

    System.ReadOnlySpan<X2ObjectPiece> IX2ObjectLayout.ObjectPieces => X2TransferImage switch
    {
        0 => Pieces00,
        3 => Pieces03,
        4 => Pieces04,
        5 => Pieces05,
        6 => Pieces06,
        7 => Pieces07,
        8 => Pieces08,
        9 => Pieces09,
        10 => Pieces0A,
        11 => Pieces0B,
        12 => Pieces0C,
        25 => Pieces19,
        39 => Pieces27,
        40 => Pieces28,
        41 => Pieces29,
        51 => Pieces33,
        52 => Pieces34,
        53 => Pieces35,
        81 => Pieces51,
        104 => Pieces68,
        105 => Pieces69,
        106 => Pieces6A,
        107 => Pieces6B,
        108 => Pieces6C,
        _ => default
    };
}
