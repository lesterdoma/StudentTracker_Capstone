namespace StudentTracker;

class RegisterForm : Form
{
    readonly TextBox txtUser = new() { Width = 200 };
    readonly TextBox txtPass = new() { Width = 200, UseSystemPasswordChar = true };
    readonly TextBox txtPass2 = new() { Width = 200, UseSystemPasswordChar = true };

    public RegisterForm()
    {
        Text = "Create account";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false; ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(340, 190);

        string[] labels = { "Username", "Password", "Repeat" };
        TextBox[] boxes = { txtUser, txtPass, txtPass2 };
        for (int i = 0; i < 3; i++)
        {
            Controls.Add(new Label { Text = labels[i], Left = 20, Top = 22 + i * 40, AutoSize = true });
            boxes[i].Location = new Point(100, 18 + i * 40);
            Controls.Add(boxes[i]);
        }
        var btn = new Button { Text = "Create", Left = 100, Top = 145, Width = 90 };
        Controls.Add(btn);
        AcceptButton = btn;
        btn.Click += (s, e) =>
        {
            if (txtPass.Text != txtPass2.Text) { MessageBox.Show("The passwords do not match."); return; }
            var err = AuthService.Register(txtUser.Text, txtPass.Text);
            if (err != null) { MessageBox.Show(err); return; }
            MessageBox.Show("Account created. You can sign in now.");
            Close();
        };
    }
}
