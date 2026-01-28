using System.IdentityModel.Tokens.Jwt;
using System.Text.Json;
using Backend.Redis;
using Backend.Services;
using Microsoft.AspNetCore.SignalR;

namespace SyncInk.Hubs
{
    public class SyncInkHub : Hub
    {
        private static Dictionary<string, string> connectionRoomMap = new Dictionary<string, string>();

        // connectionId -> username
        private static Dictionary<string, string> connectionUserMap = new Dictionary<string, string>();

        // room -> usernames
        private static Dictionary<string, HashSet<string>> roomUsersMap = new Dictionary<string, HashSet<string>>();

        private StrokeService strokeService;
        private MessageService messageService;
        public SyncInkHub(StrokeService _strokeService, MessageService _messageService)
        {
            strokeService=_strokeService;
            messageService=_messageService;
        }
        public async Task SendStroke(Stroke stroke)
        {
            if (stroke == null) return;
            string connectionId = Context.ConnectionId;
            
            if (connectionRoomMap.TryGetValue(connectionId, out var room))
            {
                await Clients.OthersInGroup(room).SendAsync("ReceiveStroke", stroke);
                strokeService.SaveStroke(stroke, room);
            }
        }

        public async Task SendMessage(Message msg)
        {
            if (msg == null || string.IsNullOrEmpty(msg.TextMessage)) return;

            // uzmi cookie
            var jwtCookie = Context.GetHttpContext()?.Request.Cookies["auth_token"];
            if (string.IsNullOrEmpty(jwtCookie)) return;

            // parsiraj JWT
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(jwtCookie) as JwtSecurityToken;
            var username = jsonToken?.Claims.FirstOrDefault(c => c.Type == "unique_name")?.Value;

            if (string.IsNullOrEmpty(username)) return;
            msg.User = username;
            msg.SentAt = DateTime.UtcNow;

            if(msg==null) return;
            string connectionId = Context.ConnectionId;

            if (connectionRoomMap.TryGetValue(connectionId, out var room))
            {
                await Clients.OthersInGroup(room).SendAsync("ReceiveMessage", msg);
                messageService.SaveMessage(msg, room);
                //await cassandraMessageService.SaveMessageAsync(msg, room, userId);
            }
        }
        public async Task<string> MakeRoom()
        {

            string connectionId = Context.ConnectionId;
            //string userName = Context.User?.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
            string roomName = Guid.NewGuid().ToString("N")[..4];

            connectionRoomMap[connectionId] = roomName;
            //connectionUserMap[connectionId] = userName;

            //if (!roomUsersMap.ContainsKey(roomName))
            //    roomUsersMap[roomName] = new HashSet<string>();

            await Groups.AddToGroupAsync(connectionId, roomName);
            Console.WriteLine(connectionId + " made " + roomName);
            return roomName;
        }
        public async Task<string> JoinRoom(string roomName)
        {

            string connectionId = Context.ConnectionId;
            //string userName = Context.User?.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
            //Console.WriteLine("Joining " + userName + " to room " + roomName);
            connectionRoomMap[connectionId] = roomName;
            //connectionUserMap[connectionId] = userName;

            //if (!roomUsersMap.ContainsKey(roomName))
            //    roomUsersMap[roomName] = new HashSet<string>();

            await Groups.AddToGroupAsync(connectionId, roomName);

            return roomName;
        }

        public async Task GetHistory(string roomName)
        {
            var history = await strokeService.GetHistory(roomName);
            foreach (var item in history )
            {
                var stroke = JsonSerializer.Deserialize<Stroke>(item!);
                await Clients.Caller.SendAsync("ReceiveStroke", stroke);
            }
        }

        public async Task GetHistoryMessages(string roomName)
        {
            var history = await messageService.GetMessageHistory(roomName);
            foreach (var item in history )
            {
                var msg = JsonSerializer.Deserialize<Message>(item!);
                await Clients.Caller.SendAsync("ReceiveMessage", msg);
            }
        }
        public async Task LeaveRoom()
        {
            string userName = Context.ConnectionId;
            string roomName = connectionRoomMap[userName];
            if (userName == null || roomName == null)
            {
                throw new Exception("failed to find in dictionary");
            }
            connectionRoomMap.Remove(userName);
            await Groups.RemoveFromGroupAsync(userName, roomName);
        }
        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            string userName = Context.ConnectionId;

            if (connectionRoomMap.TryGetValue(userName, out var roomName))
            {
                connectionRoomMap.Remove(userName);
                await Groups.RemoveFromGroupAsync(userName, roomName);

                await Clients.Group(roomName)
                    .SendAsync("UserLeft", userName);
            }

            await base.OnDisconnectedAsync(exception);
        }
    }
}