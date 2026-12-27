using System;
using System.Collections.Generic;

namespace C9Ludo.Game
{
    public enum GameMode { TwoPlayers, FourPlayers, Team }
    public enum TokenState { Home, OnBoard, Finished }

    [Serializable]
    public sealed class PlayerState
    {
        public string PlayerId;
        public string DisplayName;
        public int Seat;
        public int CompletedTokens;
        public bool IsConnected = true;
        public List<TokenState> Tokens = new List<TokenState> {
            TokenState.Home, TokenState.Home, TokenState.Home, TokenState.Home
        };
    }

    [Serializable]
    public sealed class GameState
    {
        public string RoomId;
        public GameMode Mode;
        public int CurrentSeat;
        public int DiceValue;
        public bool HasRolled;
        public bool IsFinished;
        public List<PlayerState> Players = new List<PlayerState>();
        public int TurnNumber;
    }
}
