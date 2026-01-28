using StackExchange.Redis;
using System.Text.Json;

namespace Backend.Redis
{
    public class RedisService
    {
        private readonly IDatabase _db;

        public RedisService(string connectionString)
        {
            var redis = ConnectionMultiplexer.Connect(connectionString);
            _db = redis.GetDatabase();
        }

        public void SaveStroke(Stroke stroke, string room)
        {
            long res1 = _db.ListRightPush($"room:{room}:strokes", JsonSerializer.Serialize(stroke));
        }

        public async Task<List<string>> GetAllStrokes(string room)
        {
            string redisKey = $"room:{room}:strokes";
            var values = await _db.ListRangeAsync(redisKey, 0, -1);
            return values.Select(v => v.ToString()).ToList();
        }

        public void SaveMessage(Message msg, string room)
        {
            long res2=_db.ListRightPush($"room:{room}:messages", JsonSerializer.Serialize(msg));
        }

        public async Task<List<string>> GetAllMessages(string room)
        {
            string redisKey = $"room:{room}:messages";
            var values = await _db.ListRangeAsync(redisKey, 0, -1);
            return values.Select(v => v.ToString()).ToList();
        }
    }
}