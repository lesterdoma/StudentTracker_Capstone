using System.Text.Json;

namespace StudentTracker;

static class Db
{
    // Connection string comes from appsettings.json (no password: Windows authentication).
    public static string ConnectionString
    {
        get
        {
            try
            {
                var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
                using var doc = JsonDocument.Parse(File.ReadAllText(path));
                return doc.RootElement.GetProperty("ConnectionString").GetString();
            }
            catch (Exception ex)
            {
                Logger.Log("ERROR", "Cannot read appsettings.json: " + ex.Message);
                throw new InvalidOperationException("Configuration file is missing or invalid.");
            }
        }
    }
}
