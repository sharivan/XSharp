using Moq;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public class PartitionStateTests
{
    public sealed class Marker : Entity
    {
        protected override Box GetHitbox()
        {
            return new(-2, -2, 4, 4);
        }
    }
    [Theory]
    [InlineData(2, 7)]
    [InlineData(7, 2)]
    [InlineData(3, 3)]
    public void RectangularPartitionsPreserveSpatialQueriesAcrossRepeatedStateRestores(int rows, int cols)
    {
        var engine = new Mock<BaseEngine>().Object;
        typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, engine);
        try
        {
            var factory = new EntityFactory();
            typeof(BaseEngine).GetProperty("Entities")!.SetValue(engine, factory);
            typeof(BaseEngine).GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(engine,
                new Dictionary<string, PrecacheAction> { [typeof(Marker).AssemblyQualifiedName!] = new(typeof(Marker)) { Called = true } });
            var partition = new Partition<Entity>(new Box(0, 0, cols * 256, rows * 256), rows, cols);
            typeof(BaseEngine).GetField("partition", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(engine, partition);
            Marker marker = factory.Create<Marker>(new
            {
                CheckTouchingEntities = false,
                Origin = new Vector(cols * 256 - 128, rows * 256 - 128)
            });
            partition.Insert(marker);
            var hits = new EntitySet<Entity>();
            partition.Query(hits, marker.Origin, aliveOnly: false);
            Assert.Contains(marker, (IEnumerable<Entity>) hits);
            using var bytes = new MemoryStream();
            using var serializer = new BinarySerializer(bytes);
            partition.Serialize(serializer);
            var restored = new Partition<Entity>(new Box(0, 0, 256, 256), 1, 1);
            for (int rewind = 0; rewind < 2; rewind++)
            {
                bytes.Position = 0;
                restored.Deserialize(serializer);
                hits.Clear();
                restored.Query(hits, marker.Origin, aliveOnly: false);
                Assert.Contains(marker, (IEnumerable<Entity>) hits);
                restored.Clear();
                hits.Clear();
                restored.Query(hits, marker.Origin, aliveOnly: false);
                Assert.Empty(hits);
            }
        }
        finally { typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, null); }
    }
}
