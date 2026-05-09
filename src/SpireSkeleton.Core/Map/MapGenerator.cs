using SpireSkeleton.Core.Random;

namespace SpireSkeleton.Core.Map;

public class MapGenerator
{
    public const int DefaultFloorCount = 15;
    public const int DefaultWidth = 7;
    public const int DefaultPathCount = 6;

    private readonly SeededRandom _rng;

    public MapGenerator(SeededRandom rng)
    {
        _rng = rng;
    }

    public GameMap Generate(int act = 1, int floorCount = DefaultFloorCount, int width = DefaultWidth, int paths = DefaultPathCount)
    {
        var map = new GameMap(act, floorCount, width);

        for (var floor = 0; floor < floorCount; floor++)
        {
            var nodeCount = _rng.Next(3, Math.Min(width, 6));
            var positions = ChooseColumns(nodeCount, width);
            foreach (var col in positions)
            {
                var type = AssignRoomType(floor, floorCount);
                map.Floors[floor].Add(new MapNode(floor, col, type));
            }
        }

        var boss = new MapNode(floorCount, width / 2, RoomType.Boss);
        map.SetBoss(boss);

        foreach (var node in map.Floors[floorCount - 1])
        {
            node.Connect(boss);
        }

        for (var i = 0; i < paths; i++)
        {
            ForgePath(map);
        }

        EnsureFloorReachability(map);
        BalanceRoomTypes(map);
        return map;
    }

    private List<int> ChooseColumns(int count, int width)
    {
        var pool = Enumerable.Range(0, width).ToList();
        _rng.Shuffle(pool);
        return pool.Take(count).OrderBy(x => x).ToList();
    }

    private RoomType AssignRoomType(int floor, int floorCount)
    {
        if (floor == 0) return RoomType.Combat;
        if (floor == floorCount - 1) return RoomType.Rest;
        if (floor == floorCount / 2) return RoomType.Treasure;

        var roll = _rng.NextDouble();
        if (floor >= 5 && roll < 0.08) return RoomType.Elite;
        if (roll < 0.12) return RoomType.Event;
        if (roll < 0.20) return RoomType.Shop;
        if (roll < 0.32) return RoomType.Rest;
        if (roll < 0.40) return RoomType.Unknown;
        return RoomType.Combat;
    }

    private void ForgePath(GameMap map)
    {
        if (map.Floors[0].Count == 0) return;
        var current = _rng.Pick(map.Floors[0]);
        for (var floor = 0; floor < map.FloorCount - 1; floor++)
        {
            var nextFloor = map.Floors[floor + 1];
            if (nextFloor.Count == 0) continue;
            var candidates = nextFloor.Where(n => Math.Abs(n.Column - current.Column) <= 1).ToList();
            if (candidates.Count == 0) candidates = nextFloor;
            var next = _rng.Pick(candidates);
            current.Connect(next);
            current = next;
        }
        current.Connect(map.BossNode);
    }

    private void EnsureFloorReachability(GameMap map)
    {
        for (var floor = 0; floor < map.FloorCount - 1; floor++)
        {
            foreach (var node in map.Floors[floor])
            {
                if (node.Connections.Count > 0) continue;
                var next = map.Floors[floor + 1];
                if (next.Count == 0) continue;
                var ordered = next.OrderBy(n => Math.Abs(n.Column - node.Column)).ToList();
                node.Connect(ordered[0]);
            }
        }
    }

    private void BalanceRoomTypes(GameMap map)
    {
        var lastFloor = map.Floors[map.FloorCount - 1];
        foreach (var n in lastFloor)
        {
            n.Type = RoomType.Rest;
        }
    }
}
