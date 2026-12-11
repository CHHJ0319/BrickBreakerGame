using System;

namespace Turn
{
    public abstract class GamePhaseBase
    {
        public event Action Completed;

        public abstract void Enter();

        public abstract void Exit();

        protected void Complete()
        {
            Completed?.Invoke();
        }
    }
}