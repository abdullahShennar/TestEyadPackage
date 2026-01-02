using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics;
namespace Eyad;
public static class WebApplicationBuilderExtensions
{
    public static bool AddMySql<TContext>(this WebApplicationBuilder builder, string? connectionStringName)
        where TContext : DbContext
    {
        string? connectionString = builder.Configuration.GetConnectionString(connectionStringName ?? "");

        if (string.IsNullOrEmpty(connectionString))
        {
            LogDebug("MySQL", $"Connection string '{connectionStringName}' missing.", ConsoleColor.Yellow);
            return false;
        }

        try
        {
            LogDebug("MySQL", "Attempting connection/version detection...", ConsoleColor.Cyan);

            // This acts as our "Ping"
            var serverVersion = ServerVersion.AutoDetect(connectionString);

            builder.Services.AddDbContext<TContext>(options =>
                options.UseMySql(connectionString, serverVersion));

            LogDebug("MySQL", "✅ Success! Provider registered.", ConsoleColor.Green);
            return true;
        }
        catch (Exception ex)
        {
            LogDebug("MySQL", $"❌ Connection failed: {ex.Message}", ConsoleColor.Red);
            return false;
        }
    }

    public static bool AddSqlServer<TContext>(this WebApplicationBuilder builder, string? connectionStringName)
        where TContext : DbContext
    {
        string? connectionString = builder.Configuration.GetConnectionString(connectionStringName ?? "");

        if (string.IsNullOrEmpty(connectionString))
        {
            LogDebug("SQL Server", $"Connection string '{connectionStringName}' missing.", ConsoleColor.Yellow);
            return false;
        }

        try
        {
            // SQL Server doesn't have an 'AutoDetect' like Pomelo, 
            // but we can do a quick manual connection test if we want to be sure:
            using (var conn = new Microsoft.Data.SqlClient.SqlConnection(connectionString))
            {
                conn.Open(); // Throws exception if DB is down
            }

            builder.Services.AddDbContext<TContext>(options =>
                options.UseSqlServer(connectionString));

            LogDebug("SQL Server", "✅ Success! Provider registered.", ConsoleColor.Green);
            return true;
        }
        catch (Exception ex)
        {
            LogDebug("SQL Server", $"❌ Connection failed: {ex.Message}", ConsoleColor.Red);
            return false;
        }
    }

    private static void LogDebug(string provider, string message, ConsoleColor color)
    {
        var oldColor = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] [DEBUG-DB] {provider}: {message}");
        Console.ForegroundColor = oldColor;
    }
}