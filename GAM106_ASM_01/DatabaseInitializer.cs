using Microsoft.Data.SqlClient;

namespace GAM106_ASM_01;

public static class DatabaseInitializer
{
    public const string ConnectionString =
        @"Server=.\SQLEXPRESS;Database=StudentRegistrationDB;User Id=sa;Password=123;TrustServerCertificate=True;Encrypt=False";

    private const string MasterConnectionString =
        @"Server=.\SQLEXPRESS;Database=master;User Id=sa;Password=123;TrustServerCertificate=True;Encrypt=False";

    public static void Initialize()
    {
        try
        {
            using (var master = new SqlConnection(MasterConnectionString))
            {
                master.Open();
                using var createDb = new SqlCommand(
                    "DECLARE @sql NVARCHAR(200); " +
                    "IF DB_ID(N'StudentRegistrationDB') IS NULL SET @sql = N'CREATE DATABASE [StudentRegistrationDB]'; " +
                    "IF @sql IS NOT NULL EXEC sp_executesql @sql;", master);
                createDb.ExecuteNonQuery();
            }

            using var connection = new SqlConnection(ConnectionString);
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandTimeout = 30;
            command.CommandText = """
                IF OBJECT_ID(N'dbo.Accounts', N'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.Accounts
                    (
                        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Accounts PRIMARY KEY,
                        Username VARCHAR(50) NOT NULL CONSTRAINT UQ_Accounts_Username UNIQUE,
                        PasswordHash VARCHAR(255) NOT NULL,
                        CreatedAt DATETIME NOT NULL CONSTRAINT DF_Accounts_CreatedAt DEFAULT GETDATE()
                    );
                END;

                IF OBJECT_ID(N'dbo.Characters', N'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.Characters
                    (
                        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Characters PRIMARY KEY,
                        Name VARCHAR(50) NOT NULL,
                        Class VARCHAR(30) NOT NULL,
                        Level INT NOT NULL CONSTRAINT DF_Characters_Level DEFAULT 1
                            CONSTRAINT CK_Characters_Level CHECK (Level BETWEEN 1 AND 100),
                        Hp INT NOT NULL CONSTRAINT DF_Characters_Hp DEFAULT 100
                            CONSTRAINT CK_Characters_Hp CHECK (Hp BETWEEN 0 AND 100000),
                        CreatedAt DATETIME NOT NULL CONSTRAINT DF_Characters_CreatedAt DEFAULT GETDATE(),
                        AccountId INT NOT NULL CONSTRAINT FK_Characters_Accounts
                            FOREIGN KEY REFERENCES dbo.Accounts(Id)
                    );
                END;
                """;
            command.ExecuteNonQuery();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(
                "Không thể khởi tạo cơ sở dữ liệu StudentRegistrationDB trên .\\SQLEXPRESS. " + ex.Message, ex);
        }
    }
}
