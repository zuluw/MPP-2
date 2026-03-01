namespace TestingSystem.Core.Exceptions
{
    public class TestRunnerException : Exception
    {
        public TestRunnerException(string message, Exception inner) : base(message, inner) { }
    }
}
