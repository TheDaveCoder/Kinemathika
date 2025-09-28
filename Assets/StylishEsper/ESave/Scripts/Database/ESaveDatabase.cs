//***************************************************************************************
// Writer: Stylish Esper
//***************************************************************************************

using SQLite;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace Esper.ESave.Database
{
    /// <summary>
    /// ESave's database handler. Executes all database queries.
    /// </summary>
    public static class ESaveDatabase
    {
        /// <summary>
        /// The database directory path at runtime.
        /// </summary>
        public static string DatabaseRuntimeDirectoryPath { get; private set; } = Application.persistentDataPath;

        /// <summary>
        /// The name of the database.
        /// </summary>
        public static string databaseName;

        /// <summary>
        /// The name of the active save state table.
        /// </summary>
        public readonly static string activeSaveTableName = "active";

        /// <summary>
        /// The name of the settings table.
        /// </summary>
        public readonly static string settingsTableName = "player_settings";

        /// <summary>
        /// The active connection to the database.
        /// </summary>
        private static SQLiteConnection connection;

        /// <summary>
        /// If there is an active connection to the database.
        /// </summary>
        public static bool IsConnected { get => connection != null; }

        /// <summary>
        /// Initializes the database connection.
        /// </summary>
        public static void Initialize()
        {
            if (IsConnected)
            {
                return;
            }

            databaseName = $"{ESave.Settings.databaseName}.db";

            string databaseFullPath = Path.Combine(DatabaseRuntimeDirectoryPath, databaseName);

            if (ESave.Settings.logRuntimePath)
            {
                Debug.Log(databaseFullPath);
            }

            // Create database directory if it does not exist
            if (!Directory.Exists(DatabaseRuntimeDirectoryPath))
            {
                Directory.CreateDirectory(DatabaseRuntimeDirectoryPath);
            }

            connection = new SQLiteConnection(databaseFullPath);

            // Create settings table if it doesn't exist
            CreateSaveTable(settingsTableName);

            // Create active save table if it doesn't exist
            CreateSaveTable(activeSaveTableName);
        }

        /// <summary>
        /// Disconnects from the database.
        /// </summary>
        public static void Disconnect()
        {
            if (!IsConnected)
            {
                return;
            }

            connection.Execute("VACUUM");
            connection.Close();
            connection.Dispose();
            connection = null;
        }

        /// <summary>
        /// Deletes the runtime database. This requires a disconnection first.
        /// </summary>
        public static void DeleteRuntimeDatabase()
        {
            string databaseFullPath = Path.Combine(DatabaseRuntimeDirectoryPath, databaseName);
            File.Delete(databaseFullPath);
        }

        /// <summary>
        /// Transfers all data from one table to another (table B is completely overwritten).
        /// </summary>
        /// <param name="tableA">The name of the table to transfer data from.</param>
        /// <param name="tableB">The name of the table to transfer data to.</param>
        public static void MigrateTable(string tableA, string tableB)
        {
            connection.Execute($"DELETE FROM {tableB}");
            connection.Execute($"INSERT INTO {tableB} (id, iv, data) SELECT id, iv, data FROM {tableA}");
        }

        /// <summary>
        /// Checks if a table exists.
        /// </summary>
        /// <param name="tableName">The name of the table.</param>
        /// <returns>Returns true if the table with the specific name exists. Otherwise, false.</returns>
        public static bool TableExists(string tableName)
        {
            var result = connection.ExecuteScalar<int>("SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = ?", tableName);
            return result > 0;
        }

        /// <summary>
        /// Creates a save table if it doesn't exist.
        /// </summary>
        /// <param name="tableName">The name of the table.</param>
        public static void CreateSaveTable(string tableName)
        {
            connection.Execute($"CREATE TABLE IF NOT EXISTS {tableName} (id VARCHAR(255) NOT NULL PRIMARY KEY, iv BLOB, data TEXT)");
        }

        /// <summary>
        /// Deletes a table if it exists.
        /// </summary>
        /// <param name="tableName">The table name.</param>
        public static void DeleteTable(string tableName)
        {
            connection.Execute($"DROP TABLE IF EXISTS {tableName}");
        }

        /// <summary>
        /// Removes all data from a table.
        /// </summary>
        /// <param name="tableName">The name name.</param>
        public static void TruncateTable(string tableName)
        {
            DeleteTable(tableName);
            CreateSaveTable(tableName);
        }

        /// <summary>
        /// Gets a list of all save tables.
        /// </summary>
        /// <returns>A list of all save tables.</returns>
        public static List<TableInfo> GetAllSaveTables()
        {
            var tables = connection.Query<TableInfo>("SELECT name FROM sqlite_master WHERE type = 'table' AND name LIKE ?", "%save%");
            return tables;
        }

        /// <summary>
        /// Gets a list of all save states.
        /// </summary>
        /// <returns>A list of all save states.</returns>
        public static List<SaveState> GetAllSaveStates()
        {
            var tables = GetAllSaveTables();
            List<SaveState> saveStates = new();

            foreach (var table in tables)
            {
                int id = int.Parse(table.Name.Replace("save", ""));
                var saveState = new SaveState(id);
                saveStates.Add(saveState);
            }

            return saveStates;
        }

        /// <summary>
        /// Deletes all save tables.
        /// </summary>
        public static void DeleteAllSaveTables()
        {
            var tables = connection.Query<TableInfo>("SELECT name FROM sqlite_master WHERE type = 'table' AND name LIKE ?", "%save%");

            foreach (var table in tables)
            {
                connection.Execute($"DROP TABLE IF EXISTS {table.Name};");
            }
        }

        /// <summary>
        /// Inserts a data record.
        /// </summary>
        /// <param name="tableName">The name of the table.</param>
        /// <param name="iv">The IV used to encrypt and decrypt the data.</param>
        /// <param name="id">The data ID.</param>
        /// <param name="data">The data.</param>
        public static void InsertData(string tableName, string id, byte[] iv, object data)
        {
            var cmd = connection.CreateCommand($"INSERT INTO {tableName} VALUES (@id, @iv, @data)");
            cmd.Bind("@id", id);
            cmd.Bind("@iv", iv);
            cmd.Bind("@data", data);
            cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// Updates an existing data record.
        /// </summary>
        /// <param name="tableName">The name of the table.</param>
        /// <param name="iv">The IV used to encrypt and decrypt the data.</param>
        /// <param name="id">The data ID.</param>
        /// <param name="data">The data.</param>
        public static void UpdateData(string tableName, string id, byte[] iv, object data)
        {
            var cmd = connection.CreateCommand($"UPDATE {tableName} SET data = @data, iv = @iv WHERE id = @id");
            cmd.Bind("@id", id);
            cmd.Bind("@iv", iv);
            cmd.Bind("@data", data);
            cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// Deletes an existing data record.
        /// </summary>
        /// <param name="tableName">The name of the table.</param>
        /// <param name="id">The data ID.</param>
        public static void DeleteData(string tableName, string id)
        {
            var cmd = connection.CreateCommand($"DELETE FROM {tableName} WHERE id = @id");
            cmd.Bind("@id", id);
            cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// Checks if a data record exists.
        /// </summary>
        /// <param name="tableName">The name of the table.</param>
        /// <param name="id">The data ID.</param>
        /// <returns>True if the record exists. Otherwise, false.</returns>
        public static bool HasData(string tableName, string id)
        {
            var cmd = connection.CreateCommand($"SELECT * FROM {tableName} WHERE id = @id");
            cmd.Bind("@id", id);

            var records = cmd.ExecuteQuery<DataRecord>();
            return records.Count > 0;
        }

        /// <summary>
        /// Checks if any data exists in the specified table.
        /// </summary>
        /// <param name="tableName">The name of the table.</param>
        /// <returns>True if at least one record exists. Otherwise, false.</returns>
        public static bool HasAnyData(string tableName)
        {
            var cmd = connection.CreateCommand($"SELECT 1 FROM {tableName} LIMIT 1");
            var records = cmd.ExecuteQuery<DataRecord>();
            return records.Count > 0;
        }

        /// <summary>
        /// Gets a data record.
        /// </summary>
        /// <param name="tableName">The name of the table.</param>
        /// <param name="id">The data ID.</param>
        /// <returns>A data record with the ID or null if it doesn't exist.</returns>
        public static DataRecord GetData(string tableName, string id)
        {
            var cmd = connection.CreateCommand($"SELECT * FROM {tableName} WHERE id = @id");
            cmd.Bind("@id", id);

            var records = cmd.ExecuteQuery<DataRecord>();

            if (records.Count > 0)
            {
                return records.First();
            }

            return null;
        }

        /// <summary>
        /// Gets all data records from a specified table.
        /// </summary>
        /// <param name="tableName">The name of the table.</param>
        /// <returns>A list of all data records in the table.</returns>
        public static List<DataRecord> GetAllData(string tableName)
        {
            var cmd = connection.CreateCommand($"SELECT * FROM {tableName}");
            var records = cmd.ExecuteQuery<DataRecord>();
            return records;
        }

        /// <summary>
        /// Helper class for table searching.
        /// </summary>
        public class TableInfo
        {
            /// <summary>
            /// The table name.
            /// </summary>
            public string Name { get; set; }
        }
    }
}