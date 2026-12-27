using System;
using System.Linq;

namespace C9Ludo.Game
{
    // Starter rules engine. Board path / safe cells should be configured for the final board.
    public sealed class LudoRules
    {
        private readonly Random random;
        public LudoRules(int? seed = null) { random = seed.HasValue ? new Random(seed.Value) : new Random(); }

        public int RollDice() => random.Next(1, 7);

        public bool CanMoveFromHome(int dice) => dice == 6;

        public bool CanMove(int currentStep, int dice, int finishStep)
            => currentStep >= 0 && dice > 0 && currentStep + dice <= finishStep;

        public bool HasWon(PlayerState player)
            => player != null && player.Tokens != null &&
               player.Tokens.Count == 4 && player.Tokens.All(t => t == TokenState.Finished);

        public void AdvanceTurn(GameState state)
        {
            if (state == null || state.Players.Count == 0) return;
            state.CurrentSeat = (state.CurrentSeat + 1) % state.Players.Count;
            state.HasRolled = false;
            state.DiceValue = 0;
            state.TurnNumber++;
        }
    }
}
