using GamePlayerStatsManager.Domain;
using Xunit;

namespace GamePlayerStatsManager.Tests
{
    public class UnitTest1
    {
        [Fact]
        public void AddPlayTime_IncreasesHoursPlayed()
        {
            var stats = new PlayerGameStats(1, 1);

            stats.AddPlayTime(2.5);

            Assert.Equal(2.5, stats.HoursPlayed);
        }

        [Fact]
        public void UpdateHighScore_HigherScore_ReplacesOld()
        {
            var stats = new PlayerGameStats(1, 1);
            stats.UpdateHighScore(100);

            stats.UpdateHighScore(150);

            Assert.Equal(150, stats.HighScore);
        }
    }
}