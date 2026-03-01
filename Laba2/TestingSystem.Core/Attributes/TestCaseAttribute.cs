namespace TestingSystem.Core.Attributes
{
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
    public class TestCaseAttribute(params object[] args) : Attribute
    {
        public object[] Args { get; } = args;
    }
}
