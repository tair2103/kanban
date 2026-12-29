using System;
using System.Data.SQLite;
using System.IO;
using Xunit;
using IntroSE.Kanban.Backend.ServiceLayer;
using IntroSE.Kanban.Backend.DataAccessLayer;

namespace BackendTests.Utilities
{
    /// <summary>
    /// xUnit fixture that sets up a clean test database and provides shared UserService and BoardService.
    /// </summary>
    public class TestDbFixture : IDisposable
    {
        public string DbPath { get; }
        public UserService UserService { get; }
        public BoardService BoardService { get; }

        public TestDbFixture()
        {
            DbPath = Path.Combine(Environment.CurrentDirectory, "kanban.db");
            EnsureDatabase();
            UserService = new UserService(new IntroSE.Kanban.Backend.BuisnessLayer.UserFacade());
            BoardService = new BoardService();
            CleanAll();
        }

        private void EnsureDatabase()
        {
            if (!File.Exists(DbPath))
            {
                SQLiteConnection.CreateFile(DbPath);
            }
            DatabaseInitializer.Initialize();
        }

        public void CleanAll()
        {
            UserService.DeleteData();
            BoardService.DeleteData();

            using var conn = DatabaseConnector.CreateConnection();
            conn.Open();
            foreach (var table in new[] { "Tasks", "BoardUsers", "Boards", "UserSessions", "Users" })
            {
                using var cmd = new SQLiteCommand($"DELETE FROM {table};", conn);
                cmd.ExecuteNonQuery();
            }
        }

        public void Dispose() => CleanAll();
    }

    /// <summary>
    /// Collection definition so that the fixture is shared across tests.
    /// </summary>
    [CollectionDefinition("KanbanCollection")]
    public class KanbanCollection : ICollectionFixture<TestDbFixture> { }
}
