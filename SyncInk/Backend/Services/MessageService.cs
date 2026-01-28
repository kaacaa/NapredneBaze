using Backend.Redis;



namespace Backend.Services
{
    

    public class MessageService
    {
        private readonly RedisService _redis;

        public MessageService(RedisService redis)
        {
            _redis = redis;
        }

        public void SaveMessage(Message msg, string room)
        {
            _redis.SaveMessage(msg, room);
        }

        public async Task<List<string>> GetMessageHistory(string room)
        {
            var history = await _redis.GetAllMessages(room);
            return history;
        }
    }
}



