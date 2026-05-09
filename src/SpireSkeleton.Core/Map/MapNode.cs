namespace SpireSkeleton.Core.Map;

public class MapNode
{
    public int Floor { get; init; }
    public int Column { get; init; }
    public RoomType Type { get; set; }
    public List<MapNode> Connections { get; } = new();
    public bool Visited { get; set; }
    public bool IsCurrent { get; set; }

    public MapNode(int floor, int column, RoomType type)
    {
        Floor = floor;
        Column = column;
        Type = type;
    }

    public void Connect(MapNode other)
    {
        if (!Connections.Contains(other))
            Connections.Add(other);
    }

    public override string ToString() => $"({Floor},{Column}) {Type}";
}
