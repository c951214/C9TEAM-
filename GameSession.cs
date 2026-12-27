using System;
using System.Linq;

namespace C9Ludo.Game
{
    public sealed class GameSession
    {
        public GameState State { get; private set; }
        public event Action<GameState> StateChanged;
        private readonly LudoRules rules = new LudoRules();

        public GameSession(GameMode mode, params PlayerState[] players)
        {
            int required = mode == GameMode.TwoPlayers ? 2 : 4;
            if (players == null || players.Length != required)
                throw new ArgumentException("Incorrect player count for selected mode.");
            State = new GameState { Mode = mode, Players = players.ToList() };
        }

        public int RollForCurrentPlayer()
        {
            if (State.IsFinished || State.HasRolled) throw new InvalidOperationException("Roll is not allowed now.");
            State.DiceValue = rules.RollDice();
            State.HasRolled = true;
            StateChanged?.Invoke(State);
            return State.DiceValue;
        }

        public void EndTurn()
        {
            if (!State.HasRolled) throw new InvalidOperationException("Roll the dice first.");
            rules.AdvanceTurn(State);
            StateChanged?.Invoke(State);
        }
    }
}
