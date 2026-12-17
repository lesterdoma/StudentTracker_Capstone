namespace StudentTracker;

static class Program
{
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.ThreadException += (s, e) =>
        {
            Logger.Log("ERROR", "Unhandled: " + e.Exception.Message);
            MessageBox.Show("Something went wrong. The problem was logged.", "Student Tracker");
        };
        Logger.Log("INFO", "App started");

        using (var login = new LoginForm())
        {
            // Closing the login form with X returns Cancel, so the program ends here.
            if (login.ShowDialog() != DialogResult.OK) return;
            Application.Run(new MainForm(login.UserName));
        }
    }
}
