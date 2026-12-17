namespace StudentTracker;

class LoginForm : Form
{
    readonly TextBox txtUser = new() { Width = 200 };
    readonly TextBox txtPass = new() { Width = 200, UseSystemPasswordChar = true };
    public string UserName { get; private set; }

    public LoginForm()
    {
        Text = "Student Tracker - Sign in";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(320, 190);

        Controls.Add(new Label { Text = "Username", Left = 20, Top = 22, AutoSize = true });
        txtUser.Location = new Point(90, 18);
        Controls.Add(txtUser);
        Controls.Add(new Label { Text = "Password", Left = 20, Top = 62, AutoSize = true });
        txtPass.Location = new Point(90, 58);
        Controls.Add(txtPass);

        var btnLogin = new Button { Text = "Sign in", Left = 90, Top = 100, Width = 95 };
        var btnReg = new Button { Text = "Create account", Left = 195, Top = 100, Width = 105 };
        var lblVer = new Label { Text = "Version " + Application.ProductVersion, Left = 20, Top = 160, AutoSize = true, ForeColor = Color.Gray };
        Controls.AddRange(new Control[] { btnLogin, btnReg, lblVer });
        AcceptButton = btnLogin;

        btnLogin.Click += (s, e) =>
        {
            if (AuthService.Login(txtUser.Text, txtPass.Text, out var error))
            {
                UserName = txtUser.Text.Trim();
                DialogResult = DialogResult.OK;
            }
            else
            {
                // One generic message for wrong user AND wrong password.
                MessageBox.Show(error ?? "Invalid username or password", "Sign in failed");
                txtPass.Clear(); txtPass.Focus();
            }
        };
        btnReg.Click += (s, e) => { using var f = new RegisterForm(); f.ShowDialog(this); };
    }
}
