using StravaStats.Helper;
using System.ComponentModel.DataAnnotations;

namespace StravaStats.Model;

public struct EdgeKey : IEquatable<EdgeKey>
{
    public Coordinate StartNodeKey { get; set; }

    public Coordinate EndNodeKey { get; set; }

    public EdgeKey() { }

    public EdgeKey(Coordinate startNodeKey, Coordinate endNodeKey)
    {
        StartNodeKey = startNodeKey;
        EndNodeKey = endNodeKey;
    }

    public bool Equals(EdgeKey other)
    {
        return (StartNodeKey.Equals(other.StartNodeKey) && EndNodeKey.Equals(other.EndNodeKey))
            || (StartNodeKey.Equals(other.EndNodeKey) && EndNodeKey.Equals(other.StartNodeKey));
    }

    public override bool Equals(object? obj)
    {
        return obj is EdgeKey other && Equals(other);
    }

    public override int GetHashCode()
    {
        return StartNodeKey.GetHashCode() ^ EndNodeKey.GetHashCode();
    }

    public double GetDirection()
    {
        return StartNodeKey.GetDirection(new Coordinate(1, 0));
    }

    public static bool operator ==(EdgeKey left, EdgeKey right) => left.Equals(right);
    public static bool operator !=(EdgeKey left, EdgeKey right) => !left.Equals(right);

    public override string ToString()
    {
        return $"{StartNodeKey.Latitude:F6};{StartNodeKey.Longitude:F6};{EndNodeKey.Latitude:F6};{EndNodeKey.Longitude:F6}";
    }

    public static EdgeKey FromString(string value)
    {
        var values = value.Split(';');
        if (values.Length != 4)
            throw new Exception($"Invalid string {value}");

        double startLat = double.Parse(values[0]);
        double startLon = double.Parse(values[1]);
        double endLat = double.Parse(values[2]);
        double endLon = double.Parse(values[3]);
        return new(new(startLat, startLon), new(endLat, endLon));
    }
}

public class EdgeKeyConverter : Microsoft.EntityFrameworkCore.Storage.ValueConversion.ValueConverter<EdgeKey, string>
{
    public EdgeKeyConverter() : base(
        v => v.ToString(),
        v => EdgeKey.FromString(v))
    { }
}

public class Edge
{
    [Key]
    public EdgeKey EdgeKey { get; set; }

    public HashSet<long> ActivityIds { get; set; } = new();

    public Metrics AllMetrics { get; set; } = new();

    public Metrics UphillMetrics { get; set; } = new();

    public Metrics DownhillMetrics { get; set; } = new();

    public void AddDataPoint(TrackingPoint trackingPoint)
    {
        AllMetrics.AddDataPoint(trackingPoint);
        if (trackingPoint.Grade > 0)
        {
            UphillMetrics.AddDataPoint(trackingPoint);
        }
        else
        {
            DownhillMetrics.AddDataPoint(trackingPoint);
        }
    }

    public void AddEdge(Edge edge)
    {
        ActivityIds.UnionWith(edge.ActivityIds);
        AllMetrics.AddMetrics(edge.AllMetrics);
        UphillMetrics.AddMetrics(edge.UphillMetrics);
        DownhillMetrics.AddMetrics(edge.DownhillMetrics);
    }

    public double DistanceToPoint(Coordinate node, Dictionary<Coordinate, Coordinate> nodes)
    {
        var startNode = nodes[EdgeKey.StartNodeKey];
        var endNode = nodes[EdgeKey.EndNodeKey];
        double x = node.Longitude;
        double y = node.Latitude;
        double x1 = startNode.Longitude;
        double y1 = startNode.Latitude;
        double x2 = endNode.Longitude;
        double y2 = endNode.Latitude;

        double dx = x2 - x1;
        double dy = y2 - y1;

        if (dx == 0 && dy == 0)
        {
            return GeoUtils.CalculateDistance(node, startNode);
        }

        double t = ((x - x1) * dx + (y - y1) * dy) / (dx * dx + dy * dy);

        t = Math.Max(0, Math.Min(1, t));

        double closestLon = x1 + t * dx;
        double closestLat = y1 + t * dy;

        Coordinate closestPointOnSegment = new Coordinate(closestLat, closestLon);

        return GeoUtils.CalculateDistance(node, closestPointOnSegment);
    }

    public OpenLayers.Blazor.Coordinate GetCenter(Graph graph)
    {
        var center = GeoUtils.Interpolate(
            graph.Nodes[EdgeKey.StartNodeKey],
            graph.Nodes[EdgeKey.EndNodeKey],
            0.5);
        return new(center.Longitude, center.Latitude);
    }
}
