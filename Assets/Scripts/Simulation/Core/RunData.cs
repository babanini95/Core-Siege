using System.Collections.Generic;

namespace CoreSiege.Simulation.Core
{
    public class RunData
    {
        public const int FirstWaveIndex = 0;

        public int WaveIndex { get; private set; } = FirstWaveIndex;
        public int TotalWaves { get; }

        public bool IsLastWave => WaveIndex >= TotalWaves - 1;
        public int DisplayWave => WaveIndex + 1;

        // Written by Defend, read by Report
        public IncomeBreakdown LastIncome { get; set; }
        public List<int> LostStructureIds { get; } = new();
        public int EnemiesKilled { get; set; }

        public RunData(int totalWaves)
        {
            TotalWaves = totalWaves;
        }

        public void AdvanceWave() => WaveIndex++;

        public void ClearWaveReport()
        {
            LastIncome = default;
            LostStructureIds.Clear();
            EnemiesKilled = 0;
        }

        public void Reset()
        {
            WaveIndex = FirstWaveIndex;
            ClearWaveReport();
        }
    }
}