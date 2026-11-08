using System.Text.Json;
using XSharp.Engine.Entities;
using Xunit;

namespace XSharp.Tests;

public class CommonEnemyInventoryTests
{
    [Fact]
    public void EveryInventoriedActorResolvesToAConcreteEntityAndNamesAreUniquePerGame()
    {
        using var doc=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Fixtures","common-enemy-inventory.json")));
        var keys=new HashSet<(string,string)>();
        foreach(var entry in doc.RootElement.GetProperty("Entries").EnumerateArray())
        {
            Assert.True(keys.Add((entry.GetProperty("Game").GetString()!,entry.GetProperty("Name").GetString()!)));
            var type=Type.GetType(entry.GetProperty("Actor").GetString()!,throwOnError:true)!;
            Assert.True(typeof(Sprite).IsAssignableFrom(type));Assert.False(type.IsAbstract);
            Assert.NotNull(type.GetConstructor(Type.EmptyTypes));
        }
        Assert.True(keys.Count>100);
    }
}
