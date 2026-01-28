
using Backend.Cassandra.Models;
using Cassandra;
namespace Backend.Cassandra
{

    public class CassandraMessageService
    {
        private readonly global::Cassandra.ISession _session;
        private readonly PreparedStatement _insertStmt;

        public CassandraMessageService(string[] contactPoints, string keyspace)
        {
            var cluster = Cluster.Builder()
                .AddContactPoints(contactPoints)
                .Build();

            _session = cluster.Connect(keyspace);

            _insertStmt = _session.Prepare(@"
                INSERT INTO messages_by_room (
                    room_name,
                    sent_at,
                    user_id,
                    username,
                    text_message
                ) VALUES (?, ?, ?, ?, ?)
            ");
        }

        public async Task SaveMessageAsync(Message msg, string roomName, Guid userId)
        {
            var bound = _insertStmt.Bind(
                roomName,
                msg.SentAt,
                userId,
                msg.User,
                msg.TextMessage
            );

            await _session.ExecuteAsync(bound);
        }
    }

}