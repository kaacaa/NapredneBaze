using Cassandra;
using System.Text.Json;
using Backend.Cassandra.Models;

namespace Backend.Cassandra;

public class CassandraService
{
    private readonly global::Cassandra.ISession _session;

    private readonly PreparedStatement _insertStmt;

    public CassandraService(string[] contactPoints, string keyspace)
    {
        var cluster = Cluster.Builder()
            .AddContactPoints(contactPoints)
            .Build();

        _session = cluster.Connect(keyspace);

        _insertStmt = _session.Prepare(@"
            INSERT INTO strokes_by_snapshot (
                user_id,
                room_name,
                save_id,
                stroke_id,
                stroke_date,
                points_json,
                color,
                size,
                saved_at
            )
            VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?)
            USING TTL ?
        ");
    }

    public async Task SaveSnapshotAsync(
        Guid userId,
        string roomName,
        Guid saveId,
        List<string> redisStrokes,
        int ttlSeconds = 7 * 24 * 3600
    )
    {
        var savedAt = DateTime.UtcNow;
        var batch = new BatchStatement();

        foreach (var strokeJson in redisStrokes)
        {
            var stroke = JsonSerializer.Deserialize<Stroke>(strokeJson);
            if (stroke == null) continue;

            var entity = new StrokeEntity
            {
                UserId = userId,
                RoomName = roomName,
                SaveId = saveId,
                StrokeId = Guid.NewGuid(),

                PointsJson = JsonSerializer.Serialize(stroke.Points),
                Color = stroke.Color,
                Size = stroke.Size,

                StrokeDate = stroke.StrokeDate,
                SavedAt = savedAt
            };

            var bound = _insertStmt.Bind(
                entity.UserId,
                entity.RoomName,
                entity.SaveId,
                entity.StrokeId,
                entity.StrokeDate,
                entity.PointsJson,
                entity.Color,
                entity.Size,
                entity.SavedAt,
                ttlSeconds
            );

            batch.Add(bound);
        }

        await _session.ExecuteAsync(batch);
    }
}
