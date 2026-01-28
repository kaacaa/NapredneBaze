namespace Backend.Cassandra.Models;

public class MessageEntity
{
    // Partition key: room name
    public string RoomName { get; set; } = null!;
    
    // Clustering key: timestamp to order messages
    public DateTime SentAt { get; set; }

    // Data
    public Guid UserId { get; set; }
    public string Username { get; set; } = null!;
    public string TextMessage { get; set; } = null!;
}