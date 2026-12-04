using CoreSiege.Simulation.Grid;

namespace CoreSiege.Simulation.Core
{
    public class GameContext
    {
        public GridModel Grid { get; }
        public Economy Economy { get; }
        public RunData Run { get; }
        public SimulationClock Clock { get; }
        public GameSettings Settings { get; }

        public GameContext(GridModel grid, Economy economy, RunData run, SimulationClock clock, GameSettings settings)
        {
            Grid = grid;
            Economy = economy;
            Run = run;
            Clock = clock;
            Settings = settings;
        }

        public void ResetRun()
        {
            Run.Reset();
            Economy.Reset(Settings.StartingScrap);
            Clock.Reset();
            // Clear grid structures except the Core here, or rebuild the GridModel
        }
    }

    public readonly struct GameSettings
    {
        public int StartingScrap { get; }
        public int BaseWaveIncome { get; }

        public GameSettings(int startingScrap, int baseWaveIncome)
        {
            StartingScrap = startingScrap;
            BaseWaveIncome = baseWaveIncome;
        }
    }
}
