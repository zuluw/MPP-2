using TestingSystem.Core;
using TestingSystem.Core.Attributes;

namespace TestingApp.Tests
{
    [TestClass]
    public class PerformanceTests
    {
        [TestMethod("Performance Test 1")]
        public async Task LongRunningTest_1()
        {
            await Task.Delay(1000);
        }

        [TestMethod("Performance Test 2")]
        public async Task LongRunningTest_2()
        {
            await Task.Delay(1000);
        }

        [TestMethod("Performance Test 3")]
        public async Task LongRunningTest_3()
        {
            await Task.Delay(1000);
        }

        [TestCase(1000)]
        [TestCase(1000)]
        [TestCase(1000)]
        [TestMethod("Parameterized Performance Test")]
        public async Task Parameterized_LongRunning(int delay)
        {
            await Task.Delay(delay);
            Assert.IsTrue(true);
        }
    }
}