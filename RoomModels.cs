using System;
using System.Collections.Generic;

namespace C9Ludo.Rooms
{
    [Serializable]
    public sealed class RoomInfo
    {
        public string RoomId;
        public string HostPlayerId;
        public string PasswordHash;
        public int Capacity = 4;
        public bool IsPrivate;
        public string Status = "Waiting";
        public List<string> PlayerIds = new List<string>();
    }

    public interface IRoomService
    {
        System.Threading.Tasks.Task<RoomInfo> CreateRoomAsync(string playerId, bool isPrivate, string password);
        System.Threading.Tasks.Task<RoomInfo> JoinRoomAsync(string roomId, string playerId, string password);
        System.Threading.Tasks.Task LeaveRoomAsync(string roomId, string playerId);
    }
}
