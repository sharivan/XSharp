using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class PolymorphicArrayStateTests
{
    public static IEnumerable<object[]> NumericArrays()
    {
        object[][] values =
        [
            [byte.MinValue, byte.MaxValue], [sbyte.MinValue, sbyte.MaxValue],
            [short.MinValue, short.MaxValue], [ushort.MinValue, ushort.MaxValue],
            [int.MinValue, int.MaxValue], [uint.MinValue, uint.MaxValue],
            [long.MinValue, long.MaxValue], [ulong.MinValue, ulong.MaxValue],
            [float.NegativeInfinity, float.NaN], [double.MinValue, double.PositiveInfinity],
            [decimal.MinValue, 1.2345678901234567890123456789m],
            [Half.NegativeInfinity, Half.NaN],
            [Int128.MinValue, Int128.MaxValue], [UInt128.MinValue, UInt128.MaxValue],
            [new IntPtr(-1), new IntPtr(1234)], [new UIntPtr(0), new UIntPtr(1234)],
            [System.Numerics.BigInteger.Pow(2, 500), -System.Numerics.BigInteger.Pow(3, 200)],
            [new System.Numerics.Complex(1.25, -9), System.Numerics.Complex.Zero],
            [XSharp.Math.Fixed.FixedSingle.FromSubpixels(-1), XSharp.Math.Fixed.FixedSingle.FromSubpixels(256)],
            [(XSharp.Math.Fixed.FixedDouble)1.25, (XSharp.Math.Fixed.FixedDouble)(-19)]
        ];
        foreach (object[] pair in values)
        foreach (int rank in new[] { 1, 2, 3 })
        foreach (bool empty in new[] { false, true })
        {
            int[] lengths = Enumerable.Repeat(1, rank).ToArray();
            lengths[0] = empty ? 0 : 2;
            Array array = Array.CreateInstance(pair[0].GetType(), lengths);
            for (int i = 0; i < array.Length; i++)
            {
                var indices = new int[rank];
                indices[0] = i;
                array.SetValue(pair[i], indices);
            }
            yield return [array];
        }
    }

    [Theory]
    [MemberData(nameof(NumericArrays))]
    public void NumericArraysRoundTripThroughObjectAndTypedPaths(Array value)
    {
        foreach (bool boxed in new[] { false, true })
        {
            using var bytes = new MemoryStream();
            using var serializer = new BinarySerializer(bytes);
            if (boxed) serializer.WriteObject(value);
            else serializer.WriteValue(value.GetType(), value);
            bytes.Position = 0;
            var restored = Assert.IsAssignableFrom<Array>(boxed ? serializer.ReadObject() : serializer.ReadValue(value.GetType()));
            Assert.Equal(value.GetType(), restored.GetType());
            for (int dimension = 0; dimension < value.Rank; dimension++)
                Assert.Equal(value.GetLength(dimension), restored.GetLength(dimension));
            Assert.Equal(value.Cast<object>(), restored.Cast<object>());
            Assert.Equal(bytes.Length, bytes.Position);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void NativeDoorMapIdsRoundTripInsideObjectValues(bool empty)
    {
        ushort[] maps = empty ? [] : [0, 17, 32768, ushort.MaxValue, 201, 301];
        var values = new Dictionary<string, object> { ["OpeningMaps"] = maps, ["ClosingMaps"] = maps.ToArray() };
        using var data = new MemoryStream();
        using var serializer = new BinarySerializer(data);
        serializer.WriteValue(typeof(Dictionary<string,object>), values);
        data.Position = 0;
        var restored = Assert.IsType<Dictionary<string,object>>(serializer.ReadValue(typeof(Dictionary<string,object>)));
        Assert.Equal(maps, Assert.IsType<ushort[]>(restored["OpeningMaps"]));
        Assert.Equal(maps, Assert.IsType<ushort[]>(restored["ClosingMaps"]));
        Assert.Equal(data.Length, data.Position);
    }

    [Fact]
    public void NonzeroBoundsArePreserved()
    {
        Array source = Array.CreateInstance(typeof(ushort), [2, 3], [-1, 7]);
        source.SetValue(ushort.MaxValue, -1, 8);
        using var bytes = new MemoryStream();
        using var serializer = new BinarySerializer(bytes);
        serializer.WriteObject(source);
        bytes.Position = 0;
        var restored = Assert.IsAssignableFrom<Array>(serializer.ReadObject());
        Assert.Equal(-1, restored.GetLowerBound(0));
        Assert.Equal(7, restored.GetLowerBound(1));
        Assert.Equal(ushort.MaxValue, restored.GetValue(-1, 8));
        Assert.Equal(source.Cast<ushort>(), restored.Cast<ushort>());
    }

    [Fact]
    public void NestedObjectArrayRetainsRuntimeArrayTypesAndNulls()
    {
        object[] value = [new ushort[] { 17, ushort.MaxValue }, null!, Array.Empty<ushort>()];
        using var data = new MemoryStream();
        using var serializer = new BinarySerializer(data);
        serializer.WriteObject(value);
        data.Position = 0;
        var restored = Assert.IsType<object[]>(serializer.ReadObject());
        Assert.Equal(new ushort[] { 17, ushort.MaxValue }, Assert.IsType<ushort[]>(restored[0]));
        Assert.Null(restored[1]);
        Assert.Empty(Assert.IsType<ushort[]>(restored[2]));
        Assert.Equal(data.Length, data.Position);
    }
}
