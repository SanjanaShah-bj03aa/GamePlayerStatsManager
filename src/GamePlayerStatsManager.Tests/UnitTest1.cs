using GamePlayerStatsManager.Algorithms;
using GamePlayerStatsManager.Domain;
using GamePlayerStatsManager.Storage;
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

        [Fact]
        public void _UpdateHighScore_LowerScore_KeepsOld()
        {
            var stats = new PlayerGameStats(1, 1);
            stats.UpdateHighScore(100);

            stats.UpdateHighScore(80);

            Assert.Equal(100, stats.HighScore);
        }

        [Fact]
        public void _SortByHoursDescending_OrdersHighestFirst()
        {
            var list = new List<PlayerGameStats>
    {
        new PlayerGameStats(1, 1),
        new PlayerGameStats(2, 1),
        new PlayerGameStats(3, 1)
    };
            list[0].AddPlayTime(1);
            list[1].AddPlayTime(5);
            list[2].AddPlayTime(3);

            SortHelper.SortByHoursDescending(list);

            Assert.Equal(5, list[0].HoursPlayed);
            Assert.Equal(3, list[1].HoursPlayed);
            Assert.Equal(1, list[2].HoursPlayed);
        }

        [Fact]
        public void Read_MissingFile_ReturnsEmptyText()
        {
            var storage = new JsonFileStorage();

            string result = storage.Read("file-that-does-not-exist.json");

            Assert.Equal("", result);
        }
    }
}