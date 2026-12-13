using System;
using System.Collections.Generic;
using System.Data.SQLite;
using AutocadBomExport.Models;

namespace AutocadBomExport.Persistence
{
    public class SqlitePersistence : IDisposable
    {
        private readonly string _connectionString;
        private SQLiteConnection _connection;

        public SqlitePersistence(string dbPath = "bom_items.db")
        {
            _connectionString = $"Data Source={dbPath};Version=3;";
            _connection = new SQLiteConnection(_connectionString);
            _connection.Open();
            Initialize();
        }

        private void Initialize()
        {
            var create = @"
                CREATE TABLE IF NOT EXISTS PartItems (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Code TEXT,
                    Description TEXT,
                    Qty INTEGER,
                    Layer TEXT,
                    SpaceName TEXT,
                    CreatedAt TEXT
                );";
            using (var cmd = new SQLiteCommand(create, _connection))
            {
                cmd.ExecuteNonQuery();
            }
        }

        public void SaveItems(IEnumerable<PartItem> items)
        {
            using (var trans = _connection.BeginTransaction())
            {
                foreach (var it in items)
                {
                    using (var cmd = new SQLiteCommand(_connection))
                    {
                        cmd.CommandText = "INSERT INTO PartItems (Code, Description, Qty, Layer, SpaceName, CreatedAt) VALUES (@code,@desc,@qty,@layer,@space,@created)";
                        cmd.Parameters.AddWithValue("@code", it.Code ?? "");
                        cmd.Parameters.AddWithValue("@desc", it.Desc ?? "");
                        cmd.Parameters.AddWithValue("@qty", it.Qty);
                        cmd.Parameters.AddWithValue("@layer", it.Layer ?? "");
                        cmd.Parameters.AddWithValue("@space", it.Space ?? "");
                        cmd.Parameters.AddWithValue("@created", DateTime.UtcNow.ToString("o"));
                        cmd.ExecuteNonQuery();
                    }
                }
                trans.Commit();
            }
        }

        // Recupera agregados por Code/Desc/Layer/Space
        public List<PartItem> GetAggregatedItems(DateTime? since = null)
        {
            var list = new List<PartItem>();
            string q = @"
                SELECT Code, Description, SUM(Qty) as TotalQty, Layer, SpaceName
                FROM PartItems
                {0}
                GROUP BY Code, Description, Layer, SpaceName
                ORDER BY Code;
            ";
            string where = "";
            if (since.HasValue)
            {
                where = "WHERE CreatedAt >= @since";
            }
            q = string.Format(q, where);

            using (var cmd = new SQLiteCommand(q, _connection))
            {
                if (since.HasValue)
                    cmd.Parameters.AddWithValue("@since", since.Value.ToString("o"));

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new PartItem
                        {
                            Code = reader["Code"].ToString(),
                            Desc = reader["Description"].ToString(),
                            Qty = Convert.ToInt32(reader["TotalQty"]),
                            Layer = reader["Layer"].ToString(),
                            Space = reader["SpaceName"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        public void Dispose()
        {
            _connection?.Close();
            _connection = null;
        }
    }
}
