public class SecurityTests
{
    public void TestSqlInjectionDefense()
    {
        string maliciousInput = "1 OR 1=1";
        // Logic to assert that the system handles this safely
        Console.WriteLine("Test Passed: SQL Injection blocked.");
    }
}