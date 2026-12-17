using System.Data;
using Microsoft.Data.SqlClient;

namespace StudentTracker;

class MainForm : Form
{
    readonly string _user;
    readonly DataGridView grid = new() { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
    readonly ComboBox cboCourse = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 120 };
    readonly TextBox txtName = new() { Width = 180 };
    readonly ComboBox cboNewCourse = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 90 };
    readonly NumericUpDown numYear = new() { Minimum = 1, Maximum = 6, Value = 1, Width = 50 };
    readonly string[] courses = { "BSIT", "BSCS", "BSIS" };
    DataTable _current = new();
    bool _loading;

    public MainForm(string userName)
    {
        _user = userName;
        Text = $"Student Tracker  -  signed in as {_user}  -  v{Application.ProductVersion}";
        Size = new Size(820, 500);
        StartPosition = FormStartPosition.CenterScreen;

        var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(6) };
        top.Controls.Add(new Label { Text = "Course filter:", AutoSize = true, Margin = new Padding(3, 7, 3, 0) });
        cboCourse.Items.Add("All"); cboCourse.Items.AddRange(courses);
        top.Controls.Add(cboCourse);
        var btnExport = new Button { Text = "Export CSV report", AutoSize = true };
        var btnAbout = new Button { Text = "About", AutoSize = true };
        top.Controls.Add(btnExport); top.Controls.Add(btnAbout);

        var bottom = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 44, Padding = new Padding(6) };
        bottom.Controls.Add(new Label { Text = "Name:", AutoSize = true, Margin = new Padding(3, 7, 3, 0) });
        bottom.Controls.Add(txtName);
        cboNewCourse.Items.AddRange(courses); cboNewCourse.SelectedIndex = 0;
        bottom.Controls.Add(cboNewCourse);
        bottom.Controls.Add(new Label { Text = "Year:", AutoSize = true, Margin = new Padding(3, 7, 3, 0) });
        bottom.Controls.Add(numYear);
        var btnAdd = new Button { Text = "Add student", AutoSize = true };
        bottom.Controls.Add(btnAdd);

        Controls.Add(grid); Controls.Add(top); Controls.Add(bottom);

        _loading = true;
        var last = SettingsStore.LoadLastCourse();
        cboCourse.SelectedItem = (last != null && cboCourse.Items.Contains(last)) ? last : "All";
        _loading = false;

        cboCourse.SelectedIndexChanged += (s, e) =>
        {
            if (_loading) return;
            SettingsStore.SaveLastCourse((string)cboCourse.SelectedItem);
            LoadStudents();
        };
        btnAdd.Click += (s, e) => AddStudent();
        btnExport.Click += (s, e) => ExportCsv();
        btnAbout.Click += (s, e) => MessageBox.Show(
            $"Student Tracker\nVersion {Application.ProductVersion}\nLog file: {Logger.LogPath}", "About");
        Shown += (s, e) => LoadStudents();
    }

    void LoadStudents()
    {
        try
        {
            var course = (string)cboCourse.SelectedItem;
            using var con = new SqlConnection(Db.ConnectionString);
            using var cmd = new SqlCommand(
                "SELECT FullName AS [Name], Course, YearLevel AS [Year] FROM Students " +
                "WHERE (@c IS NULL OR Course = @c) ORDER BY FullName", con);
            cmd.Parameters.AddWithValue("@c", course == "All" || course == null ? DBNull.Value : course);
            var dt = new DataTable();
            new SqlDataAdapter(cmd).Fill(dt);
            _current = dt;
            grid.DataSource = dt;
        }
        catch (Exception ex)
        {
            Logger.Log("ERROR", "Load students failed: " + ex.Message);
            MessageBox.Show("Could not load the students. Please try again.");
        }
    }

    void AddStudent()
    {
        var name = txtName.Text.Trim();
        if (name.Length == 0 || name.Length > 100) { MessageBox.Show("Enter a name (1 to 100 characters)."); return; }
        try
        {
            using var con = new SqlConnection(Db.ConnectionString);
            using var cmd = new SqlCommand(
                "INSERT INTO Students (FullName, Course, YearLevel) VALUES (@n, @c, @y)", con);
            cmd.Parameters.AddWithValue("@n", name);
            cmd.Parameters.AddWithValue("@c", (string)cboNewCourse.SelectedItem);
            cmd.Parameters.AddWithValue("@y", (int)numYear.Value);
            con.Open();
            cmd.ExecuteNonQuery();
            txtName.Clear();
            LoadStudents();
        }
        catch (Exception ex)
        {
            Logger.Log("ERROR", $"Save student failed (user {_user}): {ex.Message}");
            MessageBox.Show("The student could not be saved. Please try again.");
        }
    }

    void ExportCsv()
    {
        using var dlg = new SaveFileDialog { Filter = "CSV file (*.csv)|*.csv", FileName = $"students-{DateTime.Now:yyyyMMdd}.csv" };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            CsvExporter.Export(_current, dlg.FileName, "Student Report (" + cboCourse.SelectedItem + ")");
            MessageBox.Show("Report saved.");
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            Logger.Log("ERROR", "Export failed: " + ex.Message);
            MessageBox.Show("The report could not be saved. Is the file open in Excel?");
        }
    }
}
