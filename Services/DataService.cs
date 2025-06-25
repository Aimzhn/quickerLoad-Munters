using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Data;
using System.Collections.ObjectModel;
using System.IO.Ports;
using QuickerLoad.Model;
using QuickerLoad.Converter;
using System.Windows;
using System.Collections;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using System.Security.Cryptography;
using Microsoft.Win32;

namespace QuickerLoad.Services
{
    public class DataService
    {
        /// <summary>
        /// 数据库路径
        /// </summary>
        private readonly string _dbPath = @"C:\MotorParameters\MotorParameters.sqlite3";

        private readonly byte[] _encryptionKey; // 32字节(256位)的密钥
        private readonly byte[] _iv; // 16字节(128位)的初始化向量

        public DataService()
        {
            // 这里应该从安全的地方获取密钥和IV，比如配置文件或安全存储
            // 示例密钥，实际应用中应该使用更安全的方式存储和管理密钥
            string key = "MySuperSecretKey12345678901234567890"; // 32字符=256位
            string iv = "MyInitVector12345"; // 16字符=128位
            _encryptionKey = Encoding.UTF8.GetBytes(key.PadRight(32).Substring(0, 32));
            _iv = Encoding.UTF8.GetBytes(iv.PadRight(16).Substring(0, 16));
        }

        public async Task InstallNewDatabaseAsync()
        {
            string directoryPath = @"C:\MotorParameters";
            string fileName = "MotorParameters.sqlite3"; // 原始数据库文件名称
            string backupSuffix = "Backup";

            try
            {
                // 创建文件夹（如不存在）
                if (!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }

                // 打开文件选择对话框
                OpenFileDialog openFileDialog = new OpenFileDialog
                {
                    Title = "选择要安装的数据库文件",
                    Filter = "SQLite 文件 (*.sqlite3;*.db)|*.sqlite3;*.db|所有文件 (*.*)|*.*"
                };

                if (openFileDialog.ShowDialog() == true)
                {
                    string selectedFilePath = openFileDialog.FileName;
                    string selectedFileName = Path.GetFileName(selectedFilePath);
                    string destinationPath = Path.Combine(directoryPath, fileName);

                    // 生成唯一备份文件名
                    string backupPath = GetUniqueBackupPath(directoryPath, fileName, backupSuffix);

                    // 备份原文件（如果存在）
                    if (File.Exists(destinationPath))
                    {
                        await Task.Run(() => File.Move(destinationPath, backupPath));
                        MessageBox.Show($"已将原文件重命名为: {backupPath}", "备份成功", MessageBoxButton.OK, MessageBoxImage.Information);
                    }

                    // 安装新文件（重命名为原文件名）
                    await Task.Run(() => File.Copy(selectedFilePath, destinationPath, true));
                    MessageBox.Show($"新数据已安装到: {destinationPath}", "安装成功", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"安装失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// 生成唯一的备份文件路径
        /// </summary>
        private string GetUniqueBackupPath(string directoryPath, string fileName, string backupSuffix)
        {
            string fileBaseName = Path.GetFileNameWithoutExtension(fileName);
            string fileExtension = Path.GetExtension(fileName);
            int counter = 0;

            string backupPath;
            do
            {
                string backupSuffixWithNumber = backupSuffix + (counter == 0 ? "" : counter.ToString());
                backupPath = Path.Combine(directoryPath, $"{fileBaseName}{backupSuffixWithNumber}{fileExtension}");
                counter++;
            } while (File.Exists(backupPath));

            return backupPath;
        }

        /// <summary>
        /// 加密字符串
        /// </summary>
        private string Encrypt(string plainText)
        {
            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = _encryptionKey;
                aesAlg.IV = _iv;

                ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

                using (MemoryStream msEncrypt = new MemoryStream())
                {
                    using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                        {
                            swEncrypt.Write(plainText);
                        }
                        return Convert.ToBase64String(msEncrypt.ToArray());
                    }
                }
            }
        }

        /// <summary>
        /// 解密字符串
        /// </summary>
        private string Decrypt(string cipherText)
        {
            byte[] buffer = Convert.FromBase64String(cipherText);

            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = _encryptionKey;
                aesAlg.IV = _iv;

                ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

                using (MemoryStream msDecrypt = new MemoryStream(buffer))
                {
                    using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                        {
                            return srDecrypt.ReadToEnd();
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Create a table with the given column names.
        /// </summary>
        /// <param name="columnNames">Column names of the table.</param>
        public void CreateTable()
        {
            if (!Directory.Exists(@"C:\MotorParameters"))
            {
                Directory.CreateDirectory(@"C:\MotorParameters"); //创建文件夹
            }
            if (!File.Exists(_dbPath))
            {
                SQLiteConnection.CreateFile(_dbPath);
            }
            //using var connection = new SQLiteConnection($"Data Source={_dbPath}");
            //connection.Open();

            //string tableCommand = @"
            //CREATE TABLE IF NOT EXISTS 缺省页 (
            //    Id INTEGER PRIMARY KEY AUTOINCREMENT,
            //    FunctionCode TEXT,
            //    Description TEXT,
            //    SetValue REAL,
            //    TransmissionFactor INTEGER,
            //    TransmissionValue REAL,
            //    Address TEXT
            //);";

            //using var command = new SQLiteCommand(tableCommand, connection);
            //command.ExecuteNonQuery();
        }

        public void CreateDefaultTable()
        {
            using var connection = new SQLiteConnection($"Data Source={_dbPath}");
            connection.Open();

            string tableCommand = @"
            CREATE TABLE IF NOT EXISTS 缺省页 (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                FunctionCode TEXT,
                Description TEXT,
                SetValue REAL,
                TransmissionFactor INTEGER,
                TransmissionValue REAL,
                Address TEXT
            );";

            using var command = new SQLiteCommand(tableCommand, connection);
            command.ExecuteNonQuery();
        }

        /// <summary>
        /// 创建数据库和表
        /// </summary>
        public void CreateSecretTable()
        {
            if (!Directory.Exists(@"C:\MotorParameters"))
            {
                Directory.CreateDirectory(@"C:\MotorParameters");
            }

            if (!File.Exists(_dbPath))
            {
                SQLiteConnection.CreateFile(_dbPath);

                // 设置数据库密码
                string password = Convert.ToBase64String(_encryptionKey);
                using var connection = new SQLiteConnection($"Data Source={_dbPath}");
                connection.Open();
                connection.ChangePassword(password);

                string tableCommand = @"
                CREATE TABLE IF NOT EXISTS 缺省页 (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    FunctionCode TEXT,
                    Description TEXT,
                    SetValue REAL,
                    TransmissionFactor INTEGER,
                    TransmissionValue REAL,
                    Address TEXT
                );";

                using var command = new SQLiteCommand(tableCommand, connection);
                command.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// 获取数据库连接（带密码）
        /// </summary>
        private SQLiteConnection GetConnection()
        {
            string password = Convert.ToBase64String(_encryptionKey);
            var connection = new SQLiteConnection($"Data Source={_dbPath};Password={password}");
            connection.Open();
            return connection;
        }

        /// <summary>
        /// 插入数据（敏感字段加密）
        /// </summary>
        public void InsertSecretData(string tableName, List<DataMapping> data)
        {
            using var conn = GetConnection();
            foreach (var item in data)
            {
                var cmd = conn.CreateCommand();
                cmd.CommandText = $"REPLACE INTO [{tableName}] (FunctionCode, FunctionName, Value) VALUES (@code, '', @val)";
                cmd.Parameters.AddWithValue("@code", Encrypt(item.FunctionCode)); // 加密敏感数据
                cmd.Parameters.AddWithValue("@val", item.Value);
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// 保存参数到数据库（敏感字段加密）
        /// </summary>
        public void SaveSecretParameters(List<CA210_4TXX_XXXModel> parameters, string tableName)
        {
            using var connection = GetConnection();
            using var transaction = connection.BeginTransaction();

            // 创建新数据表（如果不存在）
            string createTableCommand = $@"
            CREATE TABLE IF NOT EXISTS {tableName} (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                FunctionCode TEXT,
                Description TEXT,
                SetValue REAL,
                TransmissionFactor INTEGER,
                TransmissionValue REAL,
                Address TEXT
            );";
            using var createTable = new SQLiteCommand(createTableCommand, connection, transaction);
            createTable.ExecuteNonQuery();

            // 删除现有数据
            string deleteCommand = $"DELETE FROM {tableName};";
            using var deleteAll = new SQLiteCommand(deleteCommand, connection, transaction);
            deleteAll.ExecuteNonQuery();

            foreach (var item in parameters)
            {
                string insertCommand = $@"
                INSERT INTO {tableName}
                (FunctionCode, Description, SetValue, TransmissionFactor, TransmissionValue, Address)
                VALUES
                (@FunctionCode, @Description, @SetValue, @TransmissionFactor, @TransmissionValue, @Address);";

                using var insert = new SQLiteCommand(insertCommand, connection, transaction);
                insert.Parameters.AddWithValue("@FunctionCode", Encrypt(item.FunctionCode)); // 加密
                insert.Parameters.AddWithValue("@Description", Encrypt(item.Description));   // 加密
                insert.Parameters.AddWithValue("@SetValue", item.SetValue);
                insert.Parameters.AddWithValue("@TransmissionFactor", item.TransmissionFactor);
                insert.Parameters.AddWithValue("@TransmissionValue", item.TransmissionValue);
                insert.Parameters.AddWithValue("@Address", Encrypt(item.Address));          // 加密
                insert.ExecuteNonQuery();
            }

            transaction.Commit();
        }

        /// <summary>
        /// 获取数据（自动解密敏感字段）
        /// </summary>
        public List<DataMapping> GetSecretData(string tableName)
        {
            var list = new List<DataMapping>();
            using var conn = GetConnection();
            var cmd = conn.CreateCommand();
            cmd.CommandText = $"SELECT * FROM [{tableName}]";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new DataMapping
                {
                    FunctionCode = Decrypt(reader.GetString(0)), // 解密
                    FunctionName = Decrypt(reader.GetString(1)), // 解密
                    Value = reader.GetDouble(2)
                });
            }
            return list;
        }

        public void InsertData(string tableName, List<DataMapping> data)
        {
            using var conn = new SQLiteConnection($"Data Source={_dbPath}");
            conn.Open();
            foreach (var item in data)
            {
                var cmd = conn.CreateCommand();
                cmd.CommandText = $"REPLACE INTO [{tableName}] (FunctionCode, FunctionName, Value) VALUES (@code, '', @val)";
                cmd.Parameters.AddWithValue("@code", item.FunctionCode);
                cmd.Parameters.AddWithValue("@val", item.Value);
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// 保存参数到数据库
        /// </summary>
        /// <param name="parameters"></param>
        public void SaveParameters(List<CA210_4TXX_XXXModel> parameters, string tableName)
        {
            #region
            //using var connection = new SQLiteConnection($"Data Source={_dbPath}");
            //connection.Open();

            //using var transaction = connection.BeginTransaction();

            //foreach (var item in parameters)
            //{
            //    // 插入新数据
            //    string insertCommand = "INSERT INTO Parameters (FunctionCode, SetValue, Description, Address, TransmissionValue) VALUES (@FunctionCode, @SetValue, @Description, @Address, @TransmissionValue);";
            //    using var insert = new SQLiteCommand(insertCommand, connection, transaction);
            //    insert.Parameters.AddWithValue("@FunctionCode", item.FunctionCode);
            //    insert.Parameters.AddWithValue("@SetValue", item.SetValue);
            //    insert.Parameters.AddWithValue("@Description", item.Description);
            //    insert.Parameters.AddWithValue("@Address", item.Address);
            //    insert.Parameters.AddWithValue("@TransmissionValue", item.TransmissionFactor);
            //    insert.ExecuteNonQuery();
            //}

            //transaction.Commit();
            #endregion
            using var connection = new SQLiteConnection($"Data Source={_dbPath}");
            connection.Open();

            using var transaction = connection.BeginTransaction();

            // 创建新数据表（如果不存在）
            string createTableCommand = $@"
            CREATE TABLE IF NOT EXISTS {tableName} (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                FunctionCode TEXT,
                Description TEXT,
                SetValue REAL,
                TransmissionFactor INTEGER,
                TransmissionValue REAL,
                Address TEXT
            );";
            using var createTable = new SQLiteCommand(createTableCommand, connection, transaction);
            createTable.ExecuteNonQuery();

            // 删除现有数据
            string deleteCommand = $"DELETE FROM {tableName};";
            using var deleteAll = new SQLiteCommand(deleteCommand, connection, transaction);
            deleteAll.ExecuteNonQuery();

            foreach (var item in parameters)
            {
                // 插入新数据
                string insertCommand = $@"
                INSERT INTO {tableName}
                (FunctionCode, Description, SetValue, TransmissionFactor, TransmissionValue, Address)
                VALUES
                (@FunctionCode, @Description, @SetValue, @TransmissionFactor, @TransmissionValue, @Address);";

                using var insert = new SQLiteCommand(insertCommand, connection, transaction);
                insert.Parameters.AddWithValue("@FunctionCode", item.FunctionCode);
                insert.Parameters.AddWithValue("@Description", item.Description);
                insert.Parameters.AddWithValue("@SetValue", item.SetValue);
                insert.Parameters.AddWithValue("@TransmissionFactor", item.TransmissionFactor);
                insert.Parameters.AddWithValue("@TransmissionValue", item.TransmissionValue);
                insert.Parameters.AddWithValue("@Address", item.Address);
                insert.ExecuteNonQuery();
            }

            transaction.Commit();
        }

        public List<DataMapping> GetData(string tableName)
        {
            var list = new List<DataMapping>();
            using var conn = new SQLiteConnection($"Data Source={_dbPath}");
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = $"SELECT * FROM [{tableName}]";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new DataMapping
                {
                    FunctionCode = reader.GetString(0),
                    FunctionName = reader.GetString(1),
                    Value = reader.GetDouble(2)
                });
            }
            return list;
        }

        /// <summary>
        /// Get the data from the table as a DataTable.
        /// </summary>
        /// <param name="tableName">The name of the table.</param>
        /// <returns></returns>
        public DataTable GetDataTable(string tableName)
        {
            var sQLiteConnection = new SQLiteConnection("data source=" + _dbPath);
            sQLiteConnection.Open();
            using (var command = new SQLiteCommand("SELECT * FROM " + tableName, sQLiteConnection))
            {
                using (var adapter = new SQLiteDataAdapter(command))
                {
                    System.Data.DataTable dataTable = new();
                    adapter.Fill(dataTable);
                    return dataTable;
                }
            }
        }

        /// <summary>
        /// 获取数据表（解密敏感字段）
        /// </summary>
        public DataTable GetSecretDataTable(string tableName)
        {
            var dataTable = new DataTable();
            using (var connection = GetConnection())
            using (var command = new SQLiteCommand("SELECT * FROM " + tableName, connection))
            using (var adapter = new SQLiteDataAdapter(command))
            {
                adapter.Fill(dataTable);
            }

            // 解密敏感字段
            foreach (DataRow row in dataTable.Rows)
            {
                if (dataTable.Columns.Contains("FunctionCode"))
                    row["FunctionCode"] = Decrypt(row["FunctionCode"].ToString());

                if (dataTable.Columns.Contains("Description"))
                    row["Description"] = Decrypt(row["Description"].ToString());

                if (dataTable.Columns.Contains("Address"))
                    row["Address"] = Decrypt(row["Address"].ToString());
            }

            return dataTable;
        }

        /// <summary>
        /// 删除数据表，从重置自增序列
        /// </summary>
        /// <param name="tableName">表名</param>
        public void DeleteAllData(string tableName)
        {
            MessageBoxResult result = MessageBox.Show("您确定要删除全部数据吗？", "提示！", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                using (var connection = new SQLiteConnection("data source=" + _dbPath))
                {
                    connection.Open();

                    // 删除所有数据
                    string deleteSql = "DELETE FROM " + tableName;
                    using (var deleteCommand = new SQLiteCommand(deleteSql, connection))
                    {
                        deleteCommand.ExecuteNonQuery();
                    }

                    // 重置自增序列（如果表有自增主键）
                    string resetSql = "UPDATE sqlite_sequence SET seq = 0 WHERE name = @tableName";
                    using (var resetCommand = new SQLiteCommand(resetSql, connection))
                    {
                        resetCommand.Parameters.AddWithValue("@tableName", tableName);
                        resetCommand.ExecuteNonQuery();
                    }
                }
            }
            else if (result == MessageBoxResult.No)
            {
                // 用户选择了 "No"
            }
        }

        public List<string> GetAllTableNames()
        {
            List<string> tableNames = new List<string>();

            using (SQLiteConnection connection = new SQLiteConnection($"Data Source={_dbPath}"))
            {
                connection.Open();

                // 添加条件排除sqlite_sequence表
                string query = "SELECT name FROM sqlite_master WHERE type='table' AND name != 'sqlite_sequence';";
                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    using (SQLiteDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            tableNames.Add(reader["name"].ToString());
                        }
                    }
                }
            }

            return tableNames;
        }
    }
}