using SpireSkeleton.Core.Map;
using SpireSkeleton.Core.Random;
using Xunit;

namespace SpireSkeleton.Tests;

public class MapGeneratorTests
{
    [Fact]
    public void Generate_CreatesExpectedNumberOfFloors()
    {
        var gen = new MapGenerator(new SeededRandom(123));
        var map = gen.Generate(act: 1, floorCount: 15);
        Assert.Equal(15, map.Floors.Count);
    }

    [Fact]
    public void Generate_CreatesBossNode()
    {
        var gen = new MapGenerator(new SeededRandom(123));
        var map = gen.Generate();
        Assert.NotNull(map.BossNode);
        Assert.Equal(RoomType.Boss, map.BossNode.Type);
    }

    [Fact]
    public void EveryFirstFloorNode_IsCombat()
    {
        var gen = new MapGenerator(new SeededRandom(123));
        var map = gen.Generate();
        Assert.All(map.Floors[0], n => Assert.Equal(RoomType.Combat, n.Type));
    }

    [Fact]
    public void Map_IsDeterministicForSeed()
    {
        var gen1 = new MapGenerator(new SeededRandom(987));
        var gen2 = new MapGenerator(new SeededRandom(987));
        var m1 = gen1.Generate();
        var m2 = gen2.Generate();
        Assert.Equal(m1.Floors.Sum(f => f.Count), m2.Floors.Sum(f => f.Count));
        for (var i = 0; i < m1.Floors.Count; i++)
        {
            Assert.Equal(m1.Floors[i].Count, m2.Floors[i].Count);
            for (var j = 0; j < m1.Floors[i].Count; j++)
            {
                Assert.Equal(m1.Floors[i][j].Type, m2.Floors[i][j].Type);
                Assert.Equal(m1.Floors[i][j].Column, m2.Floors[i][j].Column);
            }
        }
    }

    [Fact]
    public void EachNonTopFloorNode_HasAtLeastOneConnection()
    {
        var gen = new MapGenerator(new SeededRandom(42));
        var map = gen.Generate();
        for (var f = 0; f < map.FloorCount - 1; f++)
        {
            foreach (var n in map.Floors[f])
            {
                Assert.NotEmpty(n.Connections);
            }
        }
    }

    [Fact]
    public void MoveTo_UpdatesCurrentNode()
    {
        var gen = new MapGenerator(new SeededRandom(7));
        var map = gen.Generate();
        var first = map.Floors[0][0];
        Assert.True(map.MoveTo(first));
        Assert.Equal(first, map.CurrentNode);
        Assert.True(first.Visited);
    }

    [Fact]
    public void AvailableMoves_AtStartReturnsFirstFloor()
    {
        var gen = new MapGenerator(new SeededRandom(7));
        var map = gen.Generate();
        var moves = map.AvailableMoves().ToList();
        Assert.Equal(map.Floors[0].Count, moves.Count);
    }
}
