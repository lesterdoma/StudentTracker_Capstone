namespace StudentTracker;

static class Logger
{
    static readonly object Gate = new();
    public static string Folder => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "StudentTracker");
    public static string LogPath => Path.Combine(Folder, "app.log");
    public static string Version => Application.ProductVersion;

    // Format: time | level | version | message. Never pass passwords or hashes here.
    public static void Log(string level, string message)
    {
        try
        {
            lock (Gate)
            {
                Directory.CreateDirectory(Folder);
                File.AppendAllText(LogPath,
                    $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}|{level}|{Version}|{message}{Environment.NewLine}");
            }
        }
        catch { /* logging must never crash the app */ }
    }
}
