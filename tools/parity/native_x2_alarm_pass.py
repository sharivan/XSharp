"""B62/B63. Bound the Centipede pass and check color math without a display device."""

import argparse
from hashlib import sha256
import os
import sys
from pathlib import Path

from managed_clock_control import run_control
from managed_field_symbols import DEC29, SYMBOL_CHECK, documents

SOURCES = (
    "XSharp/Engine/BaseEngine.cs",
    "XSharp/Engine/CentipedeAlarmColor.cs",
    "XSharp/Engine/SnesColorComposition.cs",
    "XSharpShared/Engine/Consts.cs",
    "XSharpShared/Graphics/Snes/SnesWindowColorFrame.cs",
)


def passes(planes, *, rear=False, interleaved=False, active=True):
    """All map planes enabled. Each iterable contains eligible visible sprites in actual draw order."""
    if not active:
        return 0, 0
    if len(planes) != 4 or (not rear and any(planes[:2])):
        raise ValueError("Supply planes -2, -1, 0 and 1, with rear enabled for negative planes")
    objects = 0
    for plane in planes:
        pending = False
        for palette in plane:
            high = palette is not None and 4 <= palette <= 7
            objects += int(high and not pending)
            pending = high
    return (4 if rear and interleaved else 2), objects


def extent(scale, count):
    """One transfer from and one to a 32-bit render surface per completed pass."""
    if not isinstance(scale, int) or scale <= 0 or not isinstance(count, int) or count < 0:
        raise ValueError("Invalid scale or pass count")
    pixels = (256*scale)*(224*scale)
    return pixels * count, pixels * 8 * count


def expand(channel):
    return channel*8 + channel//4


def opaque_pixels(red):
    """Opaque 15-bit SNES colors. R is the low five bits of the index."""
    if not 0 <= red <= 31:
        raise ValueError("Red outside five-bit range")
    block = bytearray()
    for raw in range(32768):
        block.extend((expand(raw//1024), expand((raw//32) % 32), expand(min(31, raw % 32 + red)), 255))
    return bytes(block)


def rgb_reference(red):
    return sha256(opaque_pixels(red)).hexdigest()


def alpha_pixels(red, *, original=False):
    """A valid premultiplied BGRA input or an independently resolved color for each alpha."""
    if not 0 <= red <= 31:
        raise ValueError("Red outside five-bit range")
    result = bytearray()
    for alpha in range(256):
        for index in range(256):
            pixel = [min(index, alpha), (255-index)*alpha//255, index*alpha//255]
            if not original and alpha:
                straight = [(c*255+alpha//2)//alpha for c in pixel]
                pixel = [expand(n//8) for n in straight[:2]]+[expand(min(31, straight[2]//8+red))]
            result.extend([*pixel, alpha])
    return bytes(result)


PROGRAM = r"""
using XSharp.Graphics.Snes;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
#nullable disable
PREAMBLE

var engine = typeof(XSharp.Engine.BaseEngine);
if (engine.GetMethod("FinishSnesPass", instance) == null || engine.GetMethod("LowerPasses", hidden) == null)
    throw new InvalidOperationException("Different composition boundaries");
var frame = new SnesWindowColorFrame();
if (!BitConverter.IsLittleEndian) throw new InvalidOperationException("Require BGRA byte order");
byte[] blank = new byte[448];
void Configure(byte red) => frame.Configure(0x13,0,0,0,0,0,0,0,0x13,red,0,0,blank,blank);
int Expand(int n) => (n<<3)|(n>>2);
int Input(int n) => unchecked((int)0xff000000)|(Expand(n&31)<<16)|(Expand(n>>5&31)<<8)|Expand(n>>10&31);
int[] source = Enumerable.Range(0,32768).Select(Input).ToArray();
int[] buffer = new int[source.Length];
frame.Prepare(256);
foreach (var layer in new[]{SnesColorLayer.Bg1,SnesColorLayer.Bg2,SnesColorLayer.ObjectHigh,
                            SnesColorLayer.ObjectLow,SnesColorLayer.Backdrop})
{
    for (byte red=0; red<32; red++)
    {
        Configure(red);
        source.CopyTo(buffer,0);
        frame.Apply(buffer,256,128,layer);
        string digest=Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(buffer.AsSpan()))).ToLowerInvariant();
        Console.WriteLine($"hash {layer} {red} {digest}");
    }
}

int[] alpha = new int[256*256];
foreach (byte red in new byte[]{0,1,14,17,18,31})
{
    Configure(red);
    for (int a=0;a<256;a++)
        for (int i=0;i<256;i++)
            alpha[256*a+i] = (a<<24)|((i*a/255)<<16)|(((255-i)*a/255)<<8)|Math.Min(a,i);
    frame.Apply(alpha,256,256,SnesColorLayer.ObjectHigh);
    string digest=Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(alpha.AsSpan()))).ToLowerInvariant();
    Console.WriteLine($"hash Alpha {red} {digest}");
}

int repeats = int.Parse(Console.ReadLine());
if (repeats==0) return;
if (!OperatingSystem.IsLinux() || !Environment.Is64BitProcess)
    throw new PlatformNotSupportedException("Use zero repeats for portable color checks");
// Linux CLOCK_THREAD_CPUTIME_ID excludes time descheduled on a shared host.
[DllImport("libc", EntryPoint="clock_gettime")]
static extern int ReadThreadClock(int id, out Stamp time);
long Clock()
{
    if (ReadThreadClock(3,out var t)!=0) throw new InvalidOperationException("Missing CPU clock");
    return t.Sec*1000000000+t.Ns;
}
foreach (int scale in new[]{1,2,4})
{
    int width=256*scale, height=224*scale;
    int[] src=new int[width*height], dst=new int[width*height];
    frame.Prepare(width);
    Configure(14);
    IntPtr staging = Marshal.AllocHGlobal(src.Length*4);
    try
    {
        foreach (int fixture in new[]{0,1,2})
        {
            // Opaque scaled view, sparse scaled layer and varying physical texels.
            for (int y=0;y<height;y++)
                for (int x=0;x<width;x++)
                {
                    int sx = x/scale, sy = y/scale;
                    src[y*width+x] = fixture switch
                    {
                        1 when ((sx+sy)&31)!=0 => 0,
                        2 => Input((x*17 + y*271)&32767),
                        _ => Input((sx*17 + sy*271)&32767)
                    };
                }
            int[] sample=(int[])src.Clone();
            frame.Apply(sample,width,height,SnesColorLayer.Bg1,true,256,224);
            for (int r=-5; r<repeats; r++)
            {
                Marshal.Copy(src,0,staging,src.Length);
                long allocated = GC.GetAllocatedBytesForCurrentThread();
                long a=Clock();
                for (int y=0;y<height;y++)
                    Marshal.Copy(IntPtr.Add(staging,y*width*4),dst,y*width,width);
                long b=Clock();
                frame.Apply(dst,width,height,SnesColorLayer.Bg1,true,256,224);
                long c=Clock();
                for (int y=0;y<height;y++)
                    Marshal.Copy(dst,y*width,IntPtr.Add(staging,y*width*4),width);
                long d=Clock();
                allocated=GC.GetAllocatedBytesForCurrentThread()-allocated;
                if (!dst.AsSpan().SequenceEqual(sample))
                    throw new InvalidDataException("Color drift");
                if (r < 0) continue;
                Console.WriteLine($"timing {scale} {fixture} {r} {b-a} {c-b} {d-c} {allocated}");
            }
        }
    }
    finally { Marshal.FreeHGlobal(staging); }
}
[StructLayout(LayoutKind.Sequential)]
struct Stamp { public long Sec, Ns; }
""".replace("PREAMBLE", SYMBOL_CHECK)


def compiled(build, revision, repeats=0):
    if not 0 <= repeats <= 100:
        raise ValueError("Expected a bounded run")
    lines = run_control(build, PROGRAM, [*documents(build, SOURCES, revision=revision), str(repeats)])
    hashes, times = {}, []
    for line in lines:
        kind, *row = line.split()
        if kind == "hash":
            layer, red, value = row
            key = layer, int(red)
            if key in hashes:
                raise ValueError("Repeated color check")
            hashes[key] = value
        elif kind == "timing":
            times.append(tuple(map(int, row)))
        else:
            raise ValueError("Unexpected output")
    if len(hashes) != 166 or len(times) != 9*repeats:
        raise ValueError("Incomplete control")
    return hashes, times


def verify(hashes):
    transparent = sha256(bytes(32768*4)).hexdigest()
    for red in range(32):
        reference = rgb_reference(red)
        for layer in ("Bg1", "Bg2", "ObjectHigh"):
            if hashes[layer, red] != reference:
                raise ValueError(f"RGB mismatch on {layer} at {red}")
        if hashes["ObjectLow", red] != hashes["Backdrop", red] or hashes["Backdrop", red] == transparent:
            raise ValueError("Changed low OBJ or backdrop")
        if hashes["Backdrop", red] != hashes["Bg1", 0]:
            raise ValueError("Color added on an excluded layer")
    for red in (0, 1, 14, 17, 18, 31):
        if hashes["Alpha", red] != sha256(alpha_pixels(red)).hexdigest():
            raise ValueError(f"Premultiplied input mismatch at red {red}")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--build", type=Path, default=os.getenv("XSHARP_TEST_DEC29_BUILD"), required=False)
    parser.add_argument("--repeats", type=int, default=11 if sys.platform == "linux" else 0)
    args = parser.parse_args()
    if not args.build:
        parser.error("supply --build or XSHARP_TEST_DEC29_BUILD for the ec8ed7b1 assembly directory")
    hashes, rows = compiled(args.build, DEC29, args.repeats)
    verify(hashes)
    print("scale pattern iteration read_ns color_ns write_ns allocated_bytes")
    for row in rows:
        print(*row)
