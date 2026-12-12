using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace StravaStats.Model;

public class TrackingPoint
{
    public int Time { get; set; }
    
    public double? HeartRate { get; set; }

    public double VelocitySmooth { get; set; }

    public double? Grade { get; set; }

    public double? Watt { get; set; }

    public double? Acceleration { get; set; }

    public bool? Moving { get; set; }

    public double? Altitude { get; set; }

    public double Latitude { get; set; }

    public double Longitude { get; set; }

    public double Distance { get; set; }

    [JsonInclude]
    private Coordinate? coordinate { get; set; }

    public double SpeedKmh => VelocitySmooth * 3.6;

    public Coordinate Coordinate
    {
        get
        {
            if (coordinate is not null)
                return coordinate.Value;

            coordinate = new(Latitude, Longitude);
            return coordinate.Value;
        }
    }

    public byte[] ToBinary()
    {
        using MemoryStream ms = new();
        using BinaryWriter writer = new(ms);
        writer.Write(Time);
        writer.Write(HeartRate ?? -1);
        writer.Write(VelocitySmooth);
        writer.Write(Grade ?? -1);
        writer.Write(Watt ?? -1);
        writer.Write(Acceleration ?? -1);
        writer.Write(Moving ?? false);
        writer.Write(Altitude ?? -1);
        writer.Write(Latitude);
        writer.Write(Longitude);
        writer.Write(Distance);
        return ms.ToArray();
    }

    public static TrackingPoint FromBinary(byte[] data)
    {
        using MemoryStream ms = new(data);
        using BinaryReader reader = new(ms);
        TrackingPoint point = new()
        {
            Time = reader.ReadInt32(),
            HeartRate = reader.ReadDouble(),
            VelocitySmooth = reader.ReadDouble(),
            Grade = reader.ReadDouble(),
            Watt = reader.ReadDouble(),
            Acceleration = reader.ReadDouble(),
            Moving = reader.ReadBoolean(),
            Altitude = reader.ReadDouble(),
            Latitude = reader.ReadDouble(),
            Longitude = reader.ReadDouble(),
            Distance = reader.ReadDouble()
        };
        if (point.HeartRate == -1)
            point.HeartRate = null;
        if (point.Grade == -1)
            point.Grade = null;
        if (point.Watt == -1)
            point.Watt = null;
        if (point.Acceleration == -1)
            point.Acceleration = null;
        if (point.Altitude == -1)
            point.Altitude = null;
        return point;
    }
}

public class TrackingPointListConverter
    : Microsoft.EntityFrameworkCore.Storage.ValueConversion.ValueConverter<List<TrackingPoint>, byte[]>
{
    public TrackingPointListConverter() : base(
        v => ToBytes(v),
        v => FromBytes(v))
    { }

    private static byte[] ToBytes(List<TrackingPoint> points)
    {
        using MemoryStream ms = new();
        using BinaryWriter writer = new(ms);
        writer.Write(points.Count);
        foreach (var p in points)
        {
            var bytes = p.ToBinary();
            writer.Write(bytes.Length);
            writer.Write(bytes);
        }
        writer.Flush();
        return ms.ToArray();
    }

    private static List<TrackingPoint> FromBytes(byte[] data)
    {
        using MemoryStream ms = new(data);
        using BinaryReader reader = new(ms);
        int count = reader.ReadInt32();
        var list = new List<TrackingPoint>(count);
        for (int i = 0; i < count; i++)
        {
            int len = reader.ReadInt32();
            list.Add(TrackingPoint.FromBinary(reader.ReadBytes(len)));
        }
        return list;
    }
}

public class TrackingPointListComparer : Microsoft.EntityFrameworkCore.ChangeTracking.ValueComparer<List<TrackingPoint>>
{
    public TrackingPointListComparer() : base(
        (a, b) => ReferenceEquals(a, b) || (a != null && b != null && a.Count == b.Count),
        v => v.Count,
        v => v.ToList())
    { }
}
