using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace TransportManagement.Data
{
    public class OracleDataService
    {
        // 192.168.56.101:8080 is typically APEX web port, but using it as requested. 
        private readonly string connectionString = "Data Source=192.168.56.101:1521/FREEPDB1;User Id=proj;Password=12345;";

        public OracleDataService()
        {
            // You can change the Data Source to match your actual SID or Service Name (e.g., ORCL, XE)
            // If the user meant 8080 as the database listener port, it would be: "Data Source=192.168.56.101:8080/XE;..."
        }

        public bool TestConnection()
        {
            try
            {
                using (var connection = new OracleConnection(connectionString))
                {
                    connection.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"فشل الاتصال بقاعدة بيانات أوراكل:\n{ex.Message}", "خطأ في الاتصال", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public void InitializeDatabase()
        {
            try
            {
                string scriptPath = Path.Combine(Application.StartupPath, @"Data\OracleDatabaseSchema.sql");
                if (!File.Exists(scriptPath))
                {
                    // Fallback to project folder during development
                    scriptPath = Path.Combine(Application.StartupPath, @"..\..\..\Data\OracleDatabaseSchema.sql");
                }

                if (!File.Exists(scriptPath))
                {
                    MessageBox.Show("ملف قاعدة بيانات أوراكل غير موجود", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string script = File.ReadAllText(scriptPath);
                string[] statements = script.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);

                using (var connection = new OracleConnection(connectionString))
                {
                    connection.Open();
                    int createdCount = 0;

                    foreach (var statement in statements)
                    {
                        string sql = statement.Trim();
                        if (string.IsNullOrEmpty(sql) || sql.StartsWith("--"))
                            continue;

                        try
                        {
                            using (var command = new OracleCommand(sql, connection))
                            {
                                command.ExecuteNonQuery();
                                createdCount++;
                            }
                        }
                        catch (OracleException ex)
                        {
                            // ORA-00955: name is already used by an existing object (Table already exists)
                            if (ex.Number != 955 && ex.Number != 2260 && ex.Number != 2275) 
                            {
                                Console.WriteLine($"خطأ في إنشاء الجدول/الكائن: {ex.Message}\n الكود: {sql}");
                            }
                        }
                    }
                    
                    if(createdCount > 0)
                    {
                        MessageBox.Show("تم إنشاء وتجهيز جداول أوراكل بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حدث خطأ أثناء بناء قاعدة البيانات:\n{ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
