using System;
using System.Threading.Tasks;

namespace C9Ludo.Services
{
    // Implement these contracts with Firebase Auth, Firestore/Realtime Database,
    // Cloud Functions and a trusted server before enabling public online play.
    public interface IAuthService
    {
        Task<string> SignInAnonymouslyAsync();
        Task SignOutAsync();
    }

    public interface IPlayerDataService
    {
        Task SaveDisplayNameAsync(string playerId, string displayName);
        Task<bool> IsPlayerOnlineAsync(string playerId);
    }

    public interface IChatService
    {
        Task SendTextAsync(string roomId, string playerId, string message);
    }

    public interface IVoiceChatService
    {
        Task JoinVoiceRoomAsync(string roomId);
        Task LeaveVoiceRoomAsync();
        Task SetMicrophoneMutedAsync(bool muted);
    }

    public interface IGiftService
    {
        Task SendGiftAsync(string roomId, string fromPlayerId, string toPlayerId, string giftId);
    }
}
