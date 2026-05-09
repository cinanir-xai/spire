namespace SpireSkeleton.Core.Map;

public class GameMap
{
    public int FloorCount { get; }
    public int Width { get; }
    public List<List<MapNode>> Floors { get; } = new();
    public MapNode BossNode { get; private set; } = null!;
    public MapNode? CurrentNode { get; set; }
    public int Act { get; }

    public GameMap(int act, int floorCount, int width)
    {
        Act = act;
        FloorCount = floorCount;
        Width = width;
        for (var i = 0; i < floorCount; i++)
        {
            Floors.Add(new List<MapNode>());
        }
    }

    public void SetBoss(MapNode boss) => BossNode = boss;

    public IEnumerable<MapNode> AvailableMoves()
    {
        if (CurrentNode == null)
        {
            return Floors[0];
        }
        return CurrentNode.Connections;
    }

    public bool MoveTo(MapNode target)
    {
        if (CurrentNode != null && !CurrentNode.Connections.Contains(target))
        {
            if (CurrentNode.Floor != -1) return false;
        }
        if (CurrentNode == null && !Floors[0].Contains(target)) return false;
        if (CurrentNode != null) CurrentNode.IsCurrent = false;
        CurrentNode = target;
        target.IsCurrent = true;
        target.Visited = true;
        return true;
    }
}
