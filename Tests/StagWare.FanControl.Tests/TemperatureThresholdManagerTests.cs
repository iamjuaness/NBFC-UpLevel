using StagWare.FanControl.Configurations;
using System.Collections.Generic;
using Xunit;

namespace StagWare.FanControl.Tests
{
    public class TemperatureThresholdManagerTests
    {
        private static TemperatureThresholdManager CreateManager()
        {
            // Levels: 0% from the start, 30% from 50, 60% from 60, 100% from 70 (each goes down at its DownThreshold)
            return new TemperatureThresholdManager(new List<TemperatureThreshold>
            {
                new TemperatureThreshold { UpThreshold = 0, DownThreshold = 0, FanSpeed = 0 },
                new TemperatureThreshold { UpThreshold = 50, DownThreshold = 40, FanSpeed = 30 },
                new TemperatureThreshold { UpThreshold = 60, DownThreshold = 50, FanSpeed = 60 },
                new TemperatureThreshold { UpThreshold = 70, DownThreshold = 60, FanSpeed = 100 },
            });
        }

        [Fact]
        public void FirstCallWithLowTemperatureSelectsLowestLevel()
        {
            Assert.Equal(0, CreateManager().AutoSelectThreshold(30).FanSpeed);
        }

        [Fact]
        public void FirstCallWithHighTemperatureSelectsHighestLevel()
        {
            Assert.Equal(100, CreateManager().AutoSelectThreshold(75).FanSpeed);
        }

        [Fact]
        public void RisesSeveralLevelsInOneCall()
        {
            var manager = CreateManager();
            manager.AutoSelectThreshold(30);

            Assert.Equal(100, manager.AutoSelectThreshold(75).FanSpeed);
        }

        [Fact]
        public void FallsSeveralLevelsInOneCall()
        {
            var manager = CreateManager();
            manager.AutoSelectThreshold(75);

            Assert.Equal(0, manager.AutoSelectThreshold(35).FanSpeed);
        }

        [Fact]
        public void StopsAtTheLevelThatMatchesTheTemperatureWhenFalling()
        {
            var manager = CreateManager();
            manager.AutoSelectThreshold(75);

            Assert.Equal(60, manager.AutoSelectThreshold(55).FanSpeed);
        }

        [Fact]
        public void KeepsTheLevelInsideTheHysteresisBand()
        {
            var manager = CreateManager();
            manager.AutoSelectThreshold(75);

            // 65 is below the up threshold of the top level but above its down threshold (60)
            Assert.Equal(100, manager.AutoSelectThreshold(65).FanSpeed);

            // Falls to 60% at 55, then stays there at 52 because 52 is above its down threshold (50)
            Assert.Equal(60, manager.AutoSelectThreshold(55).FanSpeed);
            Assert.Equal(60, manager.AutoSelectThreshold(52).FanSpeed);
        }
    }
}
