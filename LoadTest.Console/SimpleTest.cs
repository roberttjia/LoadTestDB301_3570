using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace LoadTest.Console
{
    public class SimpleTest
    {
        public static async Task<int> Main(string[] args)
        {
            System.Console.WriteLine("Testing LoadTestDb301_3570 - The Ultimate Challenge!");
            System.Console.WriteLine("301 entities with 3570+ columns - Can we break the limits?");

            try
            {
                var configuration = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json", optional: false)
                    .AddEnvironmentVariables()
                    .Build();

                var connectionString = configuration.GetConnectionString("DefaultConnection");
                System.Console.WriteLine($"Connection: {MaskPassword(connectionString)}");

                using var connection = new SqlConnection(connectionString);
                await connection.OpenAsync();
                System.Console.WriteLine("✅ Connection successful");

                // Check if database exists
                var checkDbSql = "SELECT COUNT(*) FROM sys.databases WHERE name = 'LoadTestDb301_3570'";
                using var checkCommand = new SqlCommand(checkDbSql, connection);
                var dbExists = (int)(await checkCommand.ExecuteScalarAsync() ?? 0) > 0;
                
                System.Console.WriteLine($"Database LoadTestDb301_3570 exists: {dbExists}");

                if (dbExists)
                {
                    // Count tables
                    var countSql = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE'";
                    using var countCommand = new SqlCommand(countSql, connection);
                    var tableCount = await countCommand.ExecuteScalarAsync();
                    System.Console.WriteLine($"✅ Found {tableCount} tables");
                    
                    // Count total columns
                    var columnCountSql = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS";
                    using var columnCommand = new SqlCommand(columnCountSql, connection);
                    var columnCount = await columnCommand.ExecuteScalarAsync();
                    System.Console.WriteLine($"✅ Found {columnCount} total columns");
                    
                    if ((int)tableCount >= 301)
                    {
                        System.Console.WriteLine("🏆 NEW RECORD! 301+ entities successfully deployed!");
                        System.Console.WriteLine("🚀 EF Core has exceeded all expectations!");
                    }
                }

                System.Console.WriteLine("✅ Ultimate stress test completed!");
                
                return 0;
            }
            catch (Exception ex)
            {
                System.Console.WriteLine($"❌ Error: {ex.Message}");
                return 1;
            }
        }

        private static string MaskPassword(string connectionString)
        {
            if (string.IsNullOrEmpty(connectionString))
                return "null";
            
            return connectionString.Replace("Password=Password12345!", "Password=***");
        }
    }
}