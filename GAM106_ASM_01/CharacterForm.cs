using System.Data;
using Microsoft.Data.SqlClient;

namespace GAM106_ASM_01;

public partial class CharacterForm : Form
{
    private readonly DataGridView dgvCharacters = new()
    {
        Location = new Point(25, 25),
        Size = new Size(640, 230),
        ReadOnly = true,
        AllowUserToAddRows = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };
    private readonly ComboBox cboAccount = new()
    {
        Location = new Point(120, 275), Size = new Size(180, 25), DropDownStyle = ComboBoxStyle.DropDownList
    };
    private readonly TextBox txtName = new() { Location = new Point(120, 310), Size = new Size(180, 25) };
    private readonly TextBox txtClass = new() { Location = new Point(120, 345), Size = new Size(180, 25) };
    private readonly TextBox txtLevel = new() { Location = new Point(120, 380), Size = new Size(80, 25), Text = "1" };
    private readonly TextBox txtHp = new() { Location = new Point(320, 380), Size = new Size(80, 25), Text = "100" };
    private readonly Label lblError = new() { Location = new Point(25, 420), Size = new Size(640, 30), ForeColor = Color.Red };
    private readonly Button btnAdd = new() { Location = new Point(520, 270), Size = new Size(70, 25), Text = "Thêm" };
    private readonly Button btnUpdate = new() { Location = new Point(520, 305), Size = new Size(70, 25), Text = "Sửa" };
    private readonly Button btnDelete = new() { Location = new Point(520, 340), Size = new Size(70, 25), Text = "Xóa" };
    private readonly Button btnRefresh = new() { Location = new Point(520, 375), Size = new Size(70, 25), Text = "Nạp lại" };

    public CharacterForm()
    {
        Text = "Quản lý nhân vật";
        Size = new Size(700, 490);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;

        Controls.Add(dgvCharacters);
        Controls.Add(new Label { Text = "Tài khoản:", Location = new Point(25, 278), Size = new Size(85, 20) });
        Controls.Add(cboAccount);
        Controls.Add(new Label { Text = "Tên:", Location = new Point(25, 313), Size = new Size(85, 20) });
        Controls.Add(txtName);
        Controls.Add(new Label { Text = "Lớp:", Location = new Point(25, 348), Size = new Size(85, 20) });
        Controls.Add(txtClass);
        Controls.Add(new Label { Text = "Level:", Location = new Point(25, 383), Size = new Size(85, 20) });
        Controls.Add(txtLevel);
        Controls.Add(new Label { Text = "Hp:", Location = new Point(255, 383), Size = new Size(55, 20) });
        Controls.Add(txtHp);
        Controls.Add(btnAdd);
        Controls.Add(btnUpdate);
        Controls.Add(btnDelete);
        Controls.Add(btnRefresh);
        Controls.Add(lblError);

        btnAdd.Click += (_, _) =>
        {
            if (!TryReadInput(out int accountId, out string name, out string className, out int level, out int hp, out string error)) return;
            if (AddCharacter(accountId, name, className, level, hp, out error)) LoadData();
            else lblError.Text = error;
        };
        btnUpdate.Click += (_, _) =>
        {
            int? id = SelectedId();
            if (id is null) { lblError.Text = "Chọn một nhân vật trong danh sách."; return; }
            if (!TryReadInput(out int accountId, out string name, out string className, out int level, out int hp, out string error)) return;
            if (UpdateCharacter(id.Value, accountId, name, className, level, hp, out error)) LoadData();
            else lblError.Text = error;
        };
        btnDelete.Click += (_, _) =>
        {
            int? id = SelectedId();
            if (id is null) { lblError.Text = "Chọn một nhân vật trong danh sách."; return; }
            if (DeleteCharacter(id.Value, out string error)) LoadData();
            else lblError.Text = error;
        };
        btnRefresh.Click += (_, _) => LoadData();
        dgvCharacters.SelectionChanged += (_, _) => FillFieldsFromSelection();

        LoadData();
    }

    private bool TryReadInput(out int accountId, out string name, out string className, out int level, out int hp, out string error)
    {
        bool hasAccount = cboAccount.SelectedValue is int selected && selected > 0;
        accountId = hasAccount ? (int)cboAccount.SelectedValue! : 0;
        name = txtName.Text;
        className = txtClass.Text;
        level = 0;
        hp = 0;
        string? validation = ValidateCharacter(name, className, txtLevel.Text, txtHp.Text, hasAccount);
        if (validation is not null)
        {
            error = validation;
            return false;
        }
        level = int.Parse(txtLevel.Text);
        hp = int.Parse(txtHp.Text);
        error = string.Empty;
        return true;
    }

    public static string? ValidateCharacter(string name, string className, string levelText, string hpText, bool hasAccount)
    {
        if (!hasAccount) return "Chưa chọn tài khoản.";
        if (string.IsNullOrEmpty(name)) return "Chưa nhập tên nhân vật.";
        if (name.Length > 50) return "Tên nhân vật không được quá 50 ký tự.";
        if (string.IsNullOrEmpty(className)) return "Chưa nhập lớp.";
        if (className.Length > 30) return "Lớp không được quá 30 ký tự.";
        if (!int.TryParse(levelText, out int level) || level < 1 || level > 100)
            return "Level phải là số từ 1 đến 100.";
        if (!int.TryParse(hpText, out int hp) || hp < 0 || hp > 100000)
            return "Hp phải là số từ 0 đến 100000.";
        return null;
    }

    public static DataTable LoadAccounts()
    {
        var table = new DataTable();
        using var connection = new SqlConnection(DatabaseInitializer.ConnectionString);
        connection.Open();
        using var command = new SqlCommand("SELECT Id, Username FROM dbo.Accounts ORDER BY Id", connection);
        using var adapter = new SqlDataAdapter(command);
        adapter.Fill(table);
        return table;
    }

    public static DataTable LoadCharacters()
    {
        var table = new DataTable();
        using var connection = new SqlConnection(DatabaseInitializer.ConnectionString);
        connection.Open();
        using var command = new SqlCommand(
            "SELECT c.Id, c.Name, c.Class, c.Level, c.Hp, c.CreatedAt, c.AccountId, a.Username " +
            "FROM dbo.Characters c JOIN dbo.Accounts a ON a.Id = c.AccountId ORDER BY c.Id", connection);
        using var adapter = new SqlDataAdapter(command);
        adapter.Fill(table);
        return table;
    }

    public static bool AddCharacter(int accountId, string name, string className, int level, int hp, out string error)
    {
        string? validation = ValidateCharacter(name, className, level.ToString(), hp.ToString(), true);
        if (validation is not null) { error = validation; return false; }
        try
        {
            using var connection = new SqlConnection(DatabaseInitializer.ConnectionString);
            connection.Open();
            using var command = new SqlCommand(
                "INSERT INTO dbo.Characters (Name, Class, Level, Hp, CreatedAt, AccountId) " +
                "VALUES (@n, @c, @l, @h, GETDATE(), @a)", connection);
            AddCharacterParameters(command, accountId, name, className, level, hp);
            command.ExecuteNonQuery();
            error = string.Empty;
            return true;
        }
        catch (SqlException ex)
        {
            error = "Lỗi cơ sở dữ liệu: " + ex.Message;
            return false;
        }
    }

    public static bool UpdateCharacter(int id, int accountId, string name, string className, int level, int hp, out string error)
    {
        string? validation = ValidateCharacter(name, className, level.ToString(), hp.ToString(), true);
        if (validation is not null) { error = validation; return false; }
        try
        {
            using var connection = new SqlConnection(DatabaseInitializer.ConnectionString);
            connection.Open();
            using var command = new SqlCommand(
                "UPDATE dbo.Characters SET Name = @n, Class = @c, Level = @l, Hp = @h, AccountId = @a WHERE Id = @id",
                connection);
            command.Parameters.Add("@id", SqlDbType.Int).Value = id;
            AddCharacterParameters(command, accountId, name, className, level, hp);
            if (command.ExecuteNonQuery() == 0) { error = "Không tìm thấy nhân vật."; return false; }
            error = string.Empty;
            return true;
        }
        catch (SqlException ex)
        {
            error = "Lỗi cơ sở dữ liệu: " + ex.Message;
            return false;
        }
    }

    public static bool DeleteCharacter(int id, out string error)
    {
        try
        {
            using var connection = new SqlConnection(DatabaseInitializer.ConnectionString);
            connection.Open();
            using var command = new SqlCommand("DELETE FROM dbo.Characters WHERE Id = @id", connection);
            command.Parameters.Add("@id", SqlDbType.Int).Value = id;
            if (command.ExecuteNonQuery() == 0) { error = "Không tìm thấy nhân vật."; return false; }
            error = string.Empty;
            return true;
        }
        catch (SqlException ex)
        {
            error = "Lỗi cơ sở dữ liệu: " + ex.Message;
            return false;
        }
    }

    private static void AddCharacterParameters(SqlCommand command, int accountId, string name, string className, int level, int hp)
    {
        command.Parameters.Add("@n", SqlDbType.VarChar, 50).Value = name;
        command.Parameters.Add("@c", SqlDbType.VarChar, 30).Value = className;
        command.Parameters.Add("@l", SqlDbType.Int).Value = level;
        command.Parameters.Add("@h", SqlDbType.Int).Value = hp;
        command.Parameters.Add("@a", SqlDbType.Int).Value = accountId;
    }

    private void LoadData()
    {
        try
        {
            var accounts = LoadAccounts();
            cboAccount.DataSource = accounts;
            cboAccount.DisplayMember = "Username";
            cboAccount.ValueMember = "Id";
            dgvCharacters.DataSource = LoadCharacters();
            lblError.Text = string.Empty;
        }
        catch (SqlException ex)
        {
            lblError.Text = "Lỗi cơ sở dữ liệu: " + ex.Message;
        }
    }

    private int? SelectedId()
    {
        if (dgvCharacters.CurrentRow?.DataBoundItem is not DataRowView row) return null;
        return (int)row["Id"];
    }

    private void FillFieldsFromSelection()
    {
        if (dgvCharacters.CurrentRow?.DataBoundItem is not DataRowView row) return;
        txtName.Text = (string)row["Name"];
        txtClass.Text = (string)row["Class"];
        txtLevel.Text = row["Level"].ToString();
        txtHp.Text = row["Hp"].ToString();
        cboAccount.SelectedValue = (int)row["AccountId"];
    }
}
