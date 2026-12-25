using System.Text.Json;
using DomainModel;

namespace MyApplication;

/// <summary>The settings read from <c>appsettings.json</c>.</summary>
/// <param name="ConnectionString">The connection to the SQL Server database.</param>
/// <param name="Academic">The application-wide constants.</param>
public record ApplicationOptions(string ConnectionString, AcademicSettings Academic)
{
    /// <summary>The environment variable that replaces the connection string from the file.</summary>
    public const string ConnectionVariable = "EDUCATIONALSYSTEM_CONNECTION";

    /// <summary>Reads the settings.</summary>
    /// <param name="path">The path of the settings file.</param>
    /// <returns>The settings.</returns>
    public static ApplicationOptions Load(string path)
    {
        var options = JsonSerializer.Deserialize<ApplicationOptions>(File.ReadAllText(path))
            ?? throw new InvalidOperationException($"The file '{path}' contains no settings.");
        var connection = Environment.GetEnvironmentVariable(ConnectionVariable);
        return string.IsNullOrWhiteSpace(connection) ? options : options with { ConnectionString = connection };
    }
}
