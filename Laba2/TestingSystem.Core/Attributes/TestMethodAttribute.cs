namespace TestingSystem.Core.Attributes
{
    [AttributeUsage(AttributeTargets.Method)]
    public class TestMethodAttribute(string description = "") : Attribute
    {
        public string Description { get; } = description;
    }
}
