using System.Diagnostics;
using System.Reflection;
using TestingSystem.Core.Attributes;
using TestingSystem.Core.Exceptions;

namespace TestingSystem.Runner
{
    public class TestEngine
    {
        private readonly object _consoleLock = new();
        private int passed = 0;
        private int failed = 0;

        public void RunTests(string assemblyPath, int maxParallelism = 4)
        {
            Assembly assembly;
            try 
            { 
                assembly = Assembly.LoadFrom(assemblyPath); 
            }
            catch (Exception ex) 
            { 
                throw new TestRunnerException($"Failed to load assembly: {assemblyPath}", ex); 
            }

            var testClasses = assembly.GetTypes()
                .Where(t => t.GetCustomAttribute<TestClassAttribute>() != null).ToList();

            passed = 0;
            failed = 0;

            using var semaphore = new SemaphoreSlim(maxParallelism);
            var totalSw = Stopwatch.StartNew();

            foreach (var type in testClasses)
            {
                Console.WriteLine($"\n[RUNNING CLASS]: {type.Name}");

                var methods = type.GetMethods();
                var beforeAllMethod = methods.FirstOrDefault(m => m.GetCustomAttribute<BeforeAllAttribute>() != null);
                var afterAllMethod = methods.FirstOrDefault(m => m.GetCustomAttribute<AfterAllAttribute>() != null);
                var setupMethod = methods.FirstOrDefault(m => m.GetCustomAttribute<BeforeEachAttribute>() != null);
                var testMethods = methods.Where(m => m.GetCustomAttribute<TestMethodAttribute>() != null).ToList();
                var cleanupMethod = methods.FirstOrDefault(m => m.GetCustomAttribute<AfterEachAttribute>() != null);

                try 
                { 
                    beforeAllMethod?.Invoke(null, null); 
                }
                catch (Exception ex) 
                { 
                    Console.WriteLine($"Global setup failed: {ex.InnerException?.Message}"); continue; 
                }

                var classTasks = new List<Task>();

                foreach (var testMethod in testMethods)
                {
                    var testCases = testMethod.GetCustomAttributes<TestCaseAttribute>().ToList();
                    var timeoutAttr = testMethod.GetCustomAttribute<TimeoutAttribute>();
                    var cases = testCases.Any() ? testCases.Select(tc => tc.Args) : new List<object[]?> { null };

                    foreach (var args in cases)
                    {
                        var task = Task.Run(async () =>
                        {
                            await semaphore.WaitAsync();
                            try
                            {
                                await ExecuteTest(type, setupMethod, testMethod, cleanupMethod, args, timeoutAttr);
                            }
                            finally
                            {
                                semaphore.Release();
                            }
                        });
                        classTasks.Add(task);
                    }
                }

                Task.WaitAll(classTasks.ToArray());

                try 
                { 
                    afterAllMethod?.Invoke(null, null); 
                }
                catch { }
            }

            totalSw.Stop();
            PrintSummary(passed, failed, totalSw.ElapsedMilliseconds);
        }

        private async Task ExecuteTest(Type type, MethodInfo? setupMethod, MethodInfo testMethod, MethodInfo? cleanupMethod, object[]? args, TimeoutAttribute? timeoutAttr)
        {
            var attr = testMethod.GetCustomAttribute<TestMethodAttribute>();
            string testName = string.IsNullOrEmpty(attr?.Description) ? testMethod.Name : attr.Description;
            string argsInfo = args != null ? $"({string.Join(", ", args)})" : "";

            var instance = Activator.CreateInstance(type);

            try
            {
                setupMethod?.Invoke(instance, null);

                if (timeoutAttr != null)
                {
                    var testTask = Task.Run(() =>
                    {
                        object? result = testMethod.Invoke(instance, args);
                        if (result is Task t)
                        {
                            t.GetAwaiter().GetResult();
                        }
                    });

                    var completedTask = await Task.WhenAny(testTask, Task.Delay(timeoutAttr.Milliseconds));
                    if (completedTask != testTask)
                    {
                        throw new Exception($"Test timed out after {timeoutAttr.Milliseconds}ms");
                    }

                    await testTask;
                }
                else
                {
                    object? result = testMethod.Invoke(instance, args);
                    if (result is Task t)
                    {
                        t.GetAwaiter().GetResult();
                    }
                }

                lock (_consoleLock)
                {
                    Console.Write($"  -> {testName}{argsInfo}... ");
                    cleanupMethod?.Invoke(instance, null);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("PASSED ");
                    Console.ResetColor();
                    Console.WriteLine();
                }
                Interlocked.Increment(ref passed);
            }
            catch (Exception ex)
            {
                var actualException = ex.InnerException ?? ex;
                lock (_consoleLock)
                {
                    Console.Write($"  -> {testName}{argsInfo}... ");

                    try 
                    { 
                        cleanupMethod?.Invoke(instance, null); 
                    } catch { }

                    Console.ForegroundColor = ConsoleColor.Red;
                    
                    if (actualException is AssertionException)
                    {
                        Console.Write($"FAILED: {actualException.Message} ");
                    }
                    else
                    {
                        Console.Write($"ERROR: {actualException.GetType().Name}: {actualException.Message} ");
                    }

                    Console.ResetColor();
                    Console.WriteLine(); 
                }
                Interlocked.Increment(ref failed);
            }
        }

        private void PrintSummary(int passed, int failed, long ms)
        {
            Console.WriteLine("\n" + new string('=', 30));
            Console.WriteLine($"TIME: {ms}ms");
            Console.WriteLine($"TOTAL TESTS: {passed + failed}");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"PASSED: {passed}");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"FAILED: {failed}");
            Console.ResetColor();
        }
    }
}