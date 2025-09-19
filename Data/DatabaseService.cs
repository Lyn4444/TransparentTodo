using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Data.Sqlite;
using TransparentTodo.Models;

namespace TransparentTodo.Data
{
    public class DatabaseService
    {
        private readonly string _connectionString;
        private readonly string _databasePath;

        public DatabaseService()
        {
            // 获取应用程序数据目录
            string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string appFolder = Path.Combine(appDataPath, "TransparentTodo");
            
            // 确保目录存在
            if (!Directory.Exists(appFolder))
            {
                Directory.CreateDirectory(appFolder);
            }
            
            _databasePath = Path.Combine(appFolder, "todos.db");
            _connectionString = $"Data Source={_databasePath}";
            
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var createTableCommand = connection.CreateCommand();
            createTableCommand.CommandText = @"
                CREATE TABLE IF NOT EXISTS TodoItems (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Content TEXT NOT NULL,
                    IsCompleted INTEGER NOT NULL DEFAULT 0,
                    CreatedDate TEXT NOT NULL,
                    CompletedDate TEXT,
                    StartDate TEXT,
                    DurationDays INTEGER,
                    IsDeleted INTEGER NOT NULL DEFAULT 0
                )";
            createTableCommand.ExecuteNonQuery();
            
            // 检查并添加新列（用于数据库迁移）
            AddColumnIfNotExists(connection, "StartDate", "TEXT");
            AddColumnIfNotExists(connection, "DurationDays", "INTEGER");
        }
        
        private void AddColumnIfNotExists(SqliteConnection connection, string columnName, string columnType)
        {
            var checkColumnCommand = connection.CreateCommand();
            checkColumnCommand.CommandText = $"PRAGMA table_info(TodoItems)";
            
            bool columnExists = false;
            using var reader = checkColumnCommand.ExecuteReader();
            while (reader.Read())
            {
                if (reader.GetString(1) == columnName)
                {
                    columnExists = true;
                    break;
                }
            }
            reader.Close();
            
            if (!columnExists)
            {
                var addColumnCommand = connection.CreateCommand();
                addColumnCommand.CommandText = $"ALTER TABLE TodoItems ADD COLUMN {columnName} {columnType}";
                addColumnCommand.ExecuteNonQuery();
            }
        }

        public void AddTodoItem(TodoItem item)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO TodoItems (Content, IsCompleted, CreatedDate, CompletedDate, StartDate, DurationDays, IsDeleted)
                VALUES (@content, @isCompleted, @createdDate, @completedDate, @startDate, @durationDays, @isDeleted)";
            
            command.Parameters.AddWithValue("@content", item.Content);
            command.Parameters.AddWithValue("@isCompleted", item.IsCompleted ? 1 : 0);
            command.Parameters.AddWithValue("@createdDate", item.CreatedDate.ToString("yyyy-MM-dd HH:mm:ss"));
            command.Parameters.AddWithValue("@completedDate", item.CompletedDate?.ToString("yyyy-MM-dd HH:mm:ss") ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@startDate", item.StartDate?.ToString("yyyy-MM-dd HH:mm:ss") ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@durationDays", item.DurationDays ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@isDeleted", item.IsDeleted ? 1 : 0);
            
            command.ExecuteNonQuery();
        }

        public List<TodoItem> GetTodayTodos()
        {
            var today = DateTime.Today;
            return GetTodosByDate(today);
        }

        public List<TodoItem> GetTodosByDate(DateTime date)
        {
            var todos = new List<TodoItem>();
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT Id, Content, IsCompleted, CreatedDate, CompletedDate, StartDate, DurationDays, IsDeleted
                FROM TodoItems
                WHERE DATE(CreatedDate) = @date AND IsDeleted = 0
                ORDER BY CreatedDate DESC";
            
            command.Parameters.AddWithValue("@date", date.ToString("yyyy-MM-dd"));

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var todo = new TodoItem
                {
                    Id = reader.GetInt32(0), // Id
                    Content = reader.GetString(1), // Content
                    IsCompleted = reader.GetInt32(2) == 1, // IsCompleted
                    CreatedDate = DateTime.Parse(reader.GetString(3)), // CreatedDate
                    IsDeleted = reader.GetInt32(7) == 1 // IsDeleted
                };

                if (!reader.IsDBNull(4)) // CompletedDate
                {
                    todo.CompletedDate = DateTime.Parse(reader.GetString(4));
                }
                
                if (!reader.IsDBNull(5)) // StartDate
                {
                    todo.StartDate = DateTime.Parse(reader.GetString(5));
                }
                
                if (!reader.IsDBNull(6)) // DurationDays
                {
                    todo.DurationDays = reader.GetInt32(6);
                }

                todos.Add(todo);
            }

            return todos;
        }

        public List<TodoItem> GetTodosByStartDate(DateTime date)
        {
            var todos = new List<TodoItem>();
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT Id, Content, IsCompleted, CreatedDate, CompletedDate, StartDate, DurationDays, IsDeleted
                FROM TodoItems
                WHERE DATE(StartDate) = @date AND IsDeleted = 0
                ORDER BY StartDate DESC, CreatedDate DESC";
            
            command.Parameters.AddWithValue("@date", date.ToString("yyyy-MM-dd"));

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var todo = new TodoItem
                {
                    Id = reader.GetInt32(0), // Id
                    Content = reader.GetString(1), // Content
                    IsCompleted = reader.GetInt32(2) == 1, // IsCompleted
                    CreatedDate = DateTime.Parse(reader.GetString(3)), // CreatedDate
                    IsDeleted = reader.GetInt32(7) == 1 // IsDeleted
                };

                if (!reader.IsDBNull(4)) // CompletedDate
                {
                    todo.CompletedDate = DateTime.Parse(reader.GetString(4));
                }
                
                if (!reader.IsDBNull(5)) // StartDate
                {
                    todo.StartDate = DateTime.Parse(reader.GetString(5));
                }
                
                if (!reader.IsDBNull(6)) // DurationDays
                {
                    todo.DurationDays = reader.GetInt32(6);
                }

                todos.Add(todo);
            }

            return todos;
        }

        public List<TodoItem> GetAllHistoryTodos()
        {
            var todos = new List<TodoItem>();
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT Id, Content, IsCompleted, CreatedDate, CompletedDate, StartDate, DurationDays, IsDeleted
                FROM TodoItems
                WHERE IsDeleted = 0
                ORDER BY CreatedDate DESC";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var todo = new TodoItem
                {
                    Id = reader.GetInt32(0), // Id
                    Content = reader.GetString(1), // Content
                    IsCompleted = reader.GetInt32(2) == 1, // IsCompleted
                    CreatedDate = DateTime.Parse(reader.GetString(3)), // CreatedDate
                    IsDeleted = reader.GetInt32(7) == 1 // IsDeleted
                };

                if (!reader.IsDBNull(4)) // CompletedDate
                {
                    todo.CompletedDate = DateTime.Parse(reader.GetString(4));
                }
                
                if (!reader.IsDBNull(5)) // StartDate
                {
                    todo.StartDate = DateTime.Parse(reader.GetString(5));
                }
                
                if (!reader.IsDBNull(6)) // DurationDays
                {
                    todo.DurationDays = reader.GetInt32(6);
                }

                todos.Add(todo);
            }

            return todos;
        }

        public void UpdateTodoItem(TodoItem item)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE TodoItems
                SET Content = @content, IsCompleted = @isCompleted, CompletedDate = @completedDate, IsDeleted = @isDeleted
                WHERE Id = @id";
            
            command.Parameters.AddWithValue("@content", item.Content);
            command.Parameters.AddWithValue("@isCompleted", item.IsCompleted ? 1 : 0);
            command.Parameters.AddWithValue("@completedDate", item.CompletedDate?.ToString("yyyy-MM-dd HH:mm:ss") ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@isDeleted", item.IsDeleted ? 1 : 0);
            command.Parameters.AddWithValue("@id", item.Id);
            
            command.ExecuteNonQuery();
        }

        public void DeleteTodoItem(int id)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "UPDATE TodoItems SET IsDeleted = 1 WHERE Id = @id";
            command.Parameters.AddWithValue("@id", id);
            command.ExecuteNonQuery();
        }

        public string GetDatabasePath()
        {
            return _databasePath;
        }
    }
}