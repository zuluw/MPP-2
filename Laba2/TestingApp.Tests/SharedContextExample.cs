using TestingSystem.Core.Attributes;
using TestingSystem.Core;

namespace TestingApp.Tests
{
    [TestClass]
    public class SharedContextExample
    {
        public static MyDbConnection Db;

        [BeforeAll]
        public static void GlobalSetup()
        {
            Db = new MyDbConnection();
            Console.WriteLine("Database created");
        }

        [BeforeEach]
        public void Setup() => Db.ResetCounter();

        [TestMethod]
        public void Test1()
        {
            Db.Increment();
            Assert.AreEqual(1, Db.Counter);
        }

        [TestMethod]
        public void Test2()
        {
            Db.Increment();
            Assert.AreEqual(1, Db.Counter);
        }

        [AfterAll]
        public static void Cleanup()
        {
            Db.Dispose();
            Db = null;
            Console.WriteLine("Database closed and disposed");
        }
    }

    public class MyDbConnection : IDisposable
    {
        public int Counter { get; private set; }
        public void Increment() => Counter++;
        public void ResetCounter() => Counter = 0;
        public void Dispose() => Console.WriteLine("Dispose...");
    }
}