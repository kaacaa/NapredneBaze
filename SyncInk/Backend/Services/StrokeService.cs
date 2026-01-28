using Backend.Redis;
using StackExchange.Redis;
using System.Text.Json;

namespace Backend.Services
{
    public class StrokeService
    {
        private readonly RedisService _redis;

        public StrokeService(RedisService redis)
        {
            _redis = redis;
        }

        public void SaveStroke(Stroke stroke, string room)
        {
            _redis.SaveStroke(stroke, room);
        }

        public async Task<List<string>> GetHistory(string room)
        {
            var history = await _redis.GetAllStrokes(room);
            return history;
        }

    }
}