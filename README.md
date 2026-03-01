### 🛠 Tech Stack

*   **Language:** C#
*   **Platform:** .NET 10.0
---

### 🚀 How to Run

Follow these steps to build and execute the tests.

#### 1. Build the Solution
Open your terminal in the root directory of the project and run:
```bash
dotnet build
```

#### 2. Run the Tests
To execute tests, you need to run the `TestingSystem.Runner` project and provide the path to the compiled `TestingApp.Tests.dll` as an argument.

```bash
dotnet run --project TestingSystem.Runner -- ".\TestingApp.Tests\bin\Debug\net10.0\TestingApp.Tests.dll"
```

#### 3. View Results
The Runner will scan the assembly and output the results directly to the console:
*   **Green (PASSED):** The test met all assertions.
*   **Red (FAILED):** An assertion failed (includes the expected vs. actual values).
*   **Red (ERROR):** An unhandled exception occurred during test execution.
*   **Summary:** A final count of total, passed, and failed tests will be displayed at the end.
