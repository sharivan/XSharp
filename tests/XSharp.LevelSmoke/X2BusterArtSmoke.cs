using System.Runtime.InteropServices;
using System.Security.Cryptography;
using XSharp.Engine;
using Color = XSharp.Graphics.Color;

internal static class X2BusterArtSmoke
{
    // X2 USA groups $0E and $9E. Each digest includes signed left/top, width,
    // height and the right-facing RGBA pixels from the ROM, in row-major order.
    private static readonly string[] Expected =
    [
        "9F01A2BFD6BAF03B342BEEB5AC83EF6C82B631887D7179CA7D972DA6B0F6EB36",
        "3187A5CCCF9F1283D071E9B4922B07E18208E956BA8D24493572243361907BE7",
        "85390C85162B4EA6209F330E28A8A82C8837F5E6DBEAB0930871E84985110050",
        "F2ACA554826700076832501463B0FEFBE46E31BADC351A67F908A1387E9D7722",
        "4B9A6C9ACA4A0A65F9564595CAB418BABC31D81007C80CEF2319E64A1282FBE9",
        "A4271C4A66AB0E292A22F908D28C4810F11F7D2F7BCD1146B89C4AE8465E9BA8",
        "4BB112A8AEED27273D060B22F6115B0508C980543AB85ED0797C9D05A28050D3",
        "753E3EFF9278BC5E8B30B892B671BBA20B5735BFE9D826E8319F231945E121A4",
        "595ACAEB6921C90C22C639DD6F83DDABBA1FA4FBE0C273D78E94A96F58066F3C",
        "498A494D23FB2C2CF738A6A5575E6F76EAA81C75BF32E4FB1E3BE72588B5A5D0",
        "9249E960D66F0F125E96E14BC72223A71D6F1CD6BAE56A492943AF8D959EB6A3",
        "B0A254B48800CB3442FDF73B09B21D409E21F970998474F466ADE85BBFA8E79E",
        "90891EF7AEA3D6BA3F077614A432AB142674AE2062B0C943665F36E56A5FDD90",
        "1C406208D4B6A5EB0D97F08FFD3B388BF245A7648977D30DCE058C8D92CCB912",
        "2E4A6D2238041C629034AEE5AC508D059E0FABA819BB2A44042D0679242813F3",
        "30037DE12A5DE7432DB977125B678DB6631A957EA03490599E527BDB470182C0",
        "BFAD9D32746368C605C09C0C824F6E75A1B693B317D012C8BD46D39802CF04D9",
        "4A0CC8B3D8A25F904733C9152022E0126EA9259EF0FE373B66CEA7B685627055",
        "03B446AA18B963649F14B5107F9DB03A0F5708D17A88F657D3B2AE323E29202F",
        "4F4CA0481FF5E5524156A3C761CD0523B734D85CE8B921C97922B1775FCD353A",
        "2E9087599CD9D2E2498B7C5C54ACD35C2F743CB492B6A592B2BC32BC86CDE9C5",
        "7E1A75F4754BC987E8F7D87B034012495952EE01DF24E118A0FA534194E3711D",
        "79672589C331D899439D02300025E0D403A29DE5427007BE9A9603D579DCF44D",
        "D5F238A61451B7291618BCF12DDD2142B51C0B7F3F23AE2EAEB103F4EBE0B79B"
    ];

    internal static void Verify(BaseEngine engine)
    {
        var sheet = engine.GetSpriteSheetByName("X Weapons");
        var colors = new Color[256];
        engine.GetPaletteByName("X2 Buster").CopyColors(colors);
        int index = 0;
        foreach (string name in new[] { "X2/SemiChargedShotNative", "X2/ChargedShotNative" })
        {
            var sequence = sheet.GetFrameSequence(name);
            if (sequence.Count != 12) throw new InvalidDataException($"Incomplete {name} sequence.");
            for (int i = 0; i < sequence.Count; i++)
            {
                var frame = sequence[i];
                var box = frame.BoundingBox;
                int w = box.Width.Floor(), h = box.Height.Floor();
                var pixels = new byte[4 + 4 * w * h];
                pixels[0] = unchecked((byte)box.Left.Floor());
                pixels[1] = unchecked((byte)box.Top.Floor());
                pixels[2] = (byte)w;
                pixels[3] = (byte)h;
                var texture = frame.Texture;
                var data = texture.LockRectangle();
                try
                {
                    for (int y = 0; y < h; y++)
                    for (int x = 0; x < w; x++)
                    {
                        byte entry = Marshal.ReadByte(data.DataPointer, y * data.Pitch + x);
                        var color = colors[entry];
                        if (color.A == 0) continue;
                        int p = 4 + (y * w + x) * 4;
                        pixels[p] = color.R;
                        pixels[p + 1] = color.G;
                        pixels[p + 2] = color.B;
                        pixels[p + 3] = color.A;
                    }
                }
                finally { texture.UnlockRectangle(); }
                if (Convert.ToHexString(SHA256.HashData(pixels)) != Expected[index++])
                    throw new InvalidDataException($"{name} image {i} differs from X2. Check its pivot, crop and palette.");
            }
        }
    }
}
