namespace Backend.Cassandra.Models;

public class StrokeEntity
{
    // Partition key
    public Guid UserId { get; set; }
    public string RoomName { get; set; } = null!;
    public Guid SaveId { get; set; }

    // Clustering key
    public Guid StrokeId { get; set; }

    // Data
    public string PointsJson { get; set; } = null!;
    public string Color { get; set; } = null!;
    public double Size { get; set; }

    public DateTime StrokeDate { get; set; }
    public DateTime SavedAt { get; set; }
}
