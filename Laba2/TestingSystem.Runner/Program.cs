using TestingSystem.Core.Exceptions;
using TestingSystem.Runner;

if (args.Length == 0)
{
    Console.WriteLine("Usage: TestingSystem.Runner <path-to-test-dll>");
    return;
}

string dllPath = Path.GetFullPath(args[0]);

if (!File.Exists(dllPath))
{
    Console.WriteLine($"Error: File not found at {dllPath}");
    return;
}

Console.WriteLine("=== Testing System Runner ===");
var engine = new TestEngine();

try
{
    Console.WriteLine("\n[STAGE 1]: SEQUENTIAL EXECUTION (MaxParallelism = 1)");
    Console.WriteLine("--------------------------------------------------");
    engine.RunTests(dllPath, maxParallelism: 1);

    Console.WriteLine("\n" + new string('*', 50) + "\n");
        
    int threads = Environment.ProcessorCount;
    Console.WriteLine($"[STAGE 2]: PARALLEL EXECUTION (MaxParallelism = {threads})");
    Console.WriteLine("--------------------------------------------------");
    engine.RunTests(dllPath, maxParallelism: threads);
}
catch (TestRunnerException ex)
{
    Console.ForegroundColor = ConsoleColor.Magenta;
    Console.WriteLine($"\n[RUNNER ERROR]: {ex.Message}");

    if (ex.InnerException != null)
    {
        Console.WriteLine($"Inner Exception: {ex.InnerException.Message}");
    }

    Console.ResetColor();
}
catch (Exception ex)
{
    Console.WriteLine($"\n[UNEXPECTED ERROR]: {ex.Message}");
}