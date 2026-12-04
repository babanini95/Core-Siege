using System;

namespace CoreSiege.States
{
    public class GameStateMachine
    {
        private const int MaxChainedTransitionsPerCall = 16;

        private IGameState pendingState;
        private bool isTransitioning;

        public IGameState Current { get; private set; }

        public event Action<IGameState, IGameState> OnStateChanged;

        public void ChangeState(IGameState next)
        {
            if (next == null) throw new ArgumentNullException(nameof(next));

            // Called from inside Enter/Exit/OnStateChanged: queue it, the loop below applies it.
            if (isTransitioning)
            {
                pendingState = next;
                return;
            }

            isTransitioning = true;
            try
            {
                int transitions = 0;
                IGameState target = next;
                while (target != null)
                {
                    if (++transitions > MaxChainedTransitionsPerCall)
                    {
                        throw new InvalidOperationException(
                            "State transition loop detected, check Enter/Exit handlers.");
                    }

                    pendingState = null;
                    IGameState previous = Current;

                    previous?.Exit();
                    Current = target;
                    Current.Enter();
                    OnStateChanged?.Invoke(previous, target);

                    // Anything requested during Exit/Enter/event is applied now, in order.
                    target = pendingState;
                }
            }
            finally
            {
                pendingState = null;
                isTransitioning = false;
            }
        }

        public void Tick()
        {
            if (isTransitioning) return;
            Current?.Tick();
        }
    }
}
