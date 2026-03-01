using TestingSystem.Core.Exceptions;

namespace TestingSystem.Core
{
    public static class Assert
    {
        public static void AreEqual(object? expected, object? actual)
        {
            if (!Equals(expected, actual))
            {
                throw new AssertionException($"Expected: {expected ?? "null"}, but got: {actual ?? "null"}");
            }
        }

        public static void IsTrue(bool condition)
        {
            if (!condition)
            {
                throw new AssertionException("Condition is False, expected True");
            }
        }

        public static void IsFalse(bool condition)
        {
            if (condition)
            {
                throw new AssertionException("Condition is True, expected False");
            }
        }

        public static void IsNull(object? obj)
        {
            if (obj != null)
            {
                throw new AssertionException("Object is not null");
            }
        }

        public static void IsNotNull(object? obj)
        {
            if (obj == null)
            {
                throw new AssertionException("Object is null");
            }
        }

        public static void StringContains(string expected, string actual)
        {
            if ((actual == null) || (!actual.Contains(expected)))
            {
                throw new AssertionException($"String '{actual}' does not contain '{expected}'");
            }
        }

        public static void IsEmpty(System.Collections.IEnumerable collection)
        {
            var enumerator = collection.GetEnumerator();
            if (enumerator.MoveNext())
            {
                throw new AssertionException("Collection is not empty");
            }
        }

        public static void GreaterThan(int actual, int expected)
        {
            if (actual <= expected)
            {
                throw new AssertionException($"{actual} is not greater than {expected}");
            }
        }

        public static void IsInstanceOf<T>(object? obj)
        {
            if (obj is not T)
            {
                throw new AssertionException($"Object is not of type {typeof(T).Name}");
            }
        }

        public static void Throws<T>(Action action) where T : Exception
        {
            try 
            { 
                action(); 
            }
            catch (T) 
            { 
                return; 
            }
            catch (Exception ex) 
            { 
                throw new AssertionException($"Expected {typeof(T).Name}, but got {ex.GetType().Name}"); 
            }
            
            throw new AssertionException($"Expected {typeof(T).Name}, but no exception was thrown");
        }
    }
}