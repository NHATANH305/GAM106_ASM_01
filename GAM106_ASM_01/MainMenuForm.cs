namespace GAM106_ASM_01;

public partial class MainMenuForm : Form
{
    public MainMenuForm()
    {
        Text = "Quản lý tài khoản sinh viên";
        Size = new Size(320, 260);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;

        var btnRegister = new Button { Text = "Đăng ký tài khoản", Location = new Point(60, 30), Size = new Size(200, 40) };
        var btnLookup = new Button { Text = "Tra cứu tài khoản", Location = new Point(60, 85), Size = new Size(200, 40) };
        var btnCharacters = new Button { Text = "Quản lý nhân vật", Location = new Point(60, 140), Size = new Size(200, 40) };

        btnRegister.Click += (_, _) => OpenDialog(new RegisterForm());
        btnLookup.Click += (_, _) => OpenDialog(new LookupForm());
        btnCharacters.Click += (_, _) => OpenDialog(new CharacterForm());

        Controls.Add(btnRegister);
        Controls.Add(btnLookup);
        Controls.Add(btnCharacters);
    }

    private static void OpenDialog(Form? form)
    {
        if (form is null)
        {
            MessageBox.Show("Chưa sẵn sàng.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        using (form) form.ShowDialog();
    }
}
