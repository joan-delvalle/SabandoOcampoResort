using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SabandoOcampoResort.Models;

namespace SabandoOcampoResort.Data
{
    
    public static class DbSeeder
    {
        public static async Task SeedUsersAsync(ApplicationDbContext context)
        {
            var conn = context.Database.GetDbConnection();
            try
            {
                if (conn.State != System.Data.ConnectionState.Open)
                    await conn.OpenAsync();

                
                using (var createCmd = conn.CreateCommand())
                {
                    createCmd.CommandText = @"
                        IF NOT EXISTS (
                            SELECT 1 FROM INFORMATION_SCHEMA.TABLES
                            WHERE TABLE_NAME = 'Users'
                        )
                        CREATE TABLE Users (
                            UserID   INT IDENTITY(1,1) PRIMARY KEY,
                            Username NVARCHAR(50)  NOT NULL,
                            Password NVARCHAR(200) NOT NULL,
                            Role     NVARCHAR(20)  NOT NULL
                        )";
                    await createCmd.ExecuteNonQueryAsync();
                }

                
                using (var countCmd = conn.CreateCommand())
                {
                    countCmd.CommandText = "SELECT COUNT(*) FROM Users";
                    var count = Convert.ToInt32(await countCmd.ExecuteScalarAsync());
                    if (count > 0) return;
                }

                
                var adminHash = BCrypt.Net.BCrypt.HashPassword("Admin@123");
                var staffHash = BCrypt.Net.BCrypt.HashPassword("Staff@123");

                using (var insertCmd = conn.CreateCommand())
                {
                    insertCmd.CommandText = @"
                        INSERT INTO Users (Username, Password, Role)
                        VALUES (@u1, @p1, @r1);
                        INSERT INTO Users (Username, Password, Role)
                        VALUES (@u2, @p2, @r2)";

                    AddParam(insertCmd, "@u1", "admin");
                    AddParam(insertCmd, "@p1", adminHash);
                    AddParam(insertCmd, "@r1", "Admin");
                    AddParam(insertCmd, "@u2", "staff");
                    AddParam(insertCmd, "@p2", staffHash);
                    AddParam(insertCmd, "@r2", "Staff");

                    await insertCmd.ExecuteNonQueryAsync();
                }
            }
            finally
            {
                if (conn.State == System.Data.ConnectionState.Open)
                    conn.Close();
            }
        }

        private static void AddParam(System.Data.Common.DbCommand cmd, string name, string value)
        {
            var p = cmd.CreateParameter();
            p.ParameterName = name;
            p.Value = value;
            cmd.Parameters.Add(p);
        }
    }
}
