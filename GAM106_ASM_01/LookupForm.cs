using System.Data;
using Microsoft.Data.SqlClient;

namespace GAM106_ASM_01;

public partial class LookupForm : Form
{
    private readonly TextBox txtSearch = new() { Location = new Point(80, 25), Size = new Size(200, 25) };
    private readonly Button btnSearch = new() { Location = new Point(295, 23), Size = new Size(80, 28), Text = "Tìm" };
    private readonly Button btnRefresh = new() { Location = new Point(385, 23), Size = new Size(80, 28), Text = "Nạp lại" };
    private readonly DataGridView dgvAccounts = new()
    {
        Location = new Point(25, 65),
        Size = new Size(440, 250),
        ReadOnly = true,
        AllowUserToAddRows = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };

    public LookupForm()
    {
        Text = "Tra cứu tài khoản";
        Size = new Size(500, 350);
        StartPosition = FormStartPosition.CenterScreen;

        Controls.Add(new Label { Text = "Tên đăng nhập:", Location = new Point(25, 29), Size = new Size(50, 20) });
        Controls.Add(txtSearch);
        Controls.Add(btnSearch);
        Controls.Add(btnRefresh);
        Controls.Add(dgvAccounts);

        btnSearch.Click += (_, _) => LoadData(txtSearch.Text);
        btnRefresh.Click += (_, _) =>
        {
            txtSearch.Clear();
            LoadData(string.Empty);
        };

        LoadData(string.Empty);
    }

    public static DataTable LoadAccounts(string keyword)
    {
        var table = new DataTable();
        using var connection = new SqlConnection(DatabaseInitializer.ConnectionString);
        connection.Open();
        using var command = new SqlCommand(
            "SELECT Id, Username, CreatedAt FROM dbo.Accounts WHERE Username LIKE '%' + @k + '%' ORDER BY Id",
            connection);
        command.Parameters.Add("@k", SqlDbType.VarChar, 50).Value = keyword;
        using var adapter = new SqlDataAdapter(command);
        adapter.Fill(table);
        return table;
    }

    private void LoadData(string keyword)
    {
        try
        {
            dgvAccounts.DataSource = LoadAccounts(keyword);
        }
        catch (SqlException ex)
        {
            MessageBox.Show("Lỗi cơ sở dữ liệu: " + ex.Message, "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
