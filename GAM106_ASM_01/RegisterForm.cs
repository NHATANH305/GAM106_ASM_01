using System.Data;
using Microsoft.Data.SqlClient;

namespace GAM106_ASM_01;

public partial class RegisterForm : Form
{
    private readonly TextBox txtUsername = new() { Location = new Point(130, 30), Size = new Size(220, 25) };
    private readonly TextBox txtPassword = new() { Location = new Point(130, 70), Size = new Size(220, 25), PasswordChar = '*' };
    private readonly TextBox txtConfirm = new() { Location = new Point(130, 110), Size = new Size(220, 25), PasswordChar = '*' };
    private readonly Label lblError = new() { Location = new Point(30, 150), Size = new Size(320, 40), ForeColor = Color.Red };
    private readonly Button btnRegister = new() { Location = new Point(130, 195), Size = new Size(120, 35), Text = "Đăng ký" };

    public RegisterForm()
    {
        Text = "Đăng ký tài khoản sinh viên";
        Size = new Size(390, 280);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;

        Controls.Add(new Label { Text = "Tên đăng nhập:", Location = new Point(30, 33), Size = new Size(95, 20) });
        Controls.Add(txtUsername);
        Controls.Add(new Label { Text = "Mật khẩu:", Location = new Point(30, 73), Size = new Size(95, 20) });
        Controls.Add(txtPassword);
        Controls.Add(new Label { Text = "Xác nhận:", Location = new Point(30, 113), Size = new Size(95, 20) });
        Controls.Add(txtConfirm);
        Controls.Add(lblError);
        Controls.Add(btnRegister);
        btnRegister.Click += BtnRegister_Click;
    }

    public static string? ValidateRegistration(string username, string password, string confirm)
    {
        if (string.IsNullOrEmpty(username)) return "Chưa nhập tên đăng nhập.";
        if (username.Length > 50) return "Tên đăng nhập không được quá 50 ký tự.";
        if (username.Trim().Length == 0) return "Tên đăng nhập không hợp lệ.";
        if (string.IsNullOrEmpty(password)) return "Chưa nhập mật khẩu.";
        if (password.Length < 6) return "Mật khẩu phải có ít nhất 6 ký tự.";
        if (password != confirm) return "Mật khẩu xác nhận không khớp.";
        return null;
    }

    public static bool TryRegister(string username, string password, string confirm, out string error)
    {
        string? validation = ValidateRegistration(username, password, confirm);
        if (validation is not null)
        {
            error = validation;
            return false;
        }

        try
        {
            using var connection = new SqlConnection(DatabaseInitializer.ConnectionString);
            connection.Open();

            using var check = new SqlCommand(
                "SELECT COUNT(*) FROM dbo.Accounts WHERE Username = @u", connection);
            check.Parameters.Add("@u", SqlDbType.VarChar, 50).Value = username;
            if ((int)check.ExecuteScalar()! > 0)
            {
                error = "Tên đăng nhập đã tồn tại.";
                return false;
            }

            using var insert = new SqlCommand(
                "INSERT INTO dbo.Accounts (Username, PasswordHash, CreatedAt) VALUES (@u, @p, GETDATE())", connection);
            insert.Parameters.Add("@u", SqlDbType.VarChar, 50).Value = username;
            insert.Parameters.Add("@p", SqlDbType.VarChar, 255).Value = PasswordHelper.Hash(password);
            insert.ExecuteNonQuery();

            error = string.Empty;
            return true;
        }
        catch (SqlException ex)
        {
            error = "Lỗi cơ sở dữ liệu: " + ex.Message;
            return false;
        }
    }

    private void BtnRegister_Click(object? sender, EventArgs e)
    {
        if (!TryRegister(txtUsername.Text, txtPassword.Text, txtConfirm.Text, out string error))
        {
            lblError.Text = error;
            return;
        }

        MessageBox.Show("Đăng ký tài khoản thành công.", "Thông báo",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
        DialogResult = DialogResult.OK;
        Close();
    }
}
