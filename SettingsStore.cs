namespace StudentTracker;

// Saves one setting (last selected course) under the user's own AppData folder, never the install folder.
static class SettingsStore
{
    static string FilePath => Path.Combine(Logger.Folder, "settings.txt");

    public static string LoadLastCourse()
    {
        try { return File.Exists(FilePath) ? File.ReadAllText(FilePath).Trim() : null; }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            Logger.Log("WARN", "Could not read settings: " + ex.Message);
            return null;
        }
    }

    public static void SaveLastCourse(string course)
    {
        try
        {
            Directory.CreateDirectory(Logger.Folder);
            File.WriteAllText(FilePath, course ?? "");
        }
        catch (UnauthorizedAccessException ex)
        {
            Logger.Log("ERROR", "Save setting failed (permission): " + ex.Message);
            MessageBox.Show("Your settings could not be saved (no permission to the folder).");
        }
        catch (IOException ex)
        {
            Logger.Log("ERROR", "Save setting failed (I/O): " + ex.Message);
            MessageBox.Show("Your settings could not be saved. Please try again.");
        }
    }
}
