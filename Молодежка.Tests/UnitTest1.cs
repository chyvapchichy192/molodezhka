using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Data.OleDb;
using System.IO;

namespace Молодежка.Tests
{
    [TestClass]
    public class AccessDatabaseTests
    {
        private string connStr;

        [TestInitialize]
        public void Setup()
        {
            // Ищем базу данных в директории вывода тестов
            string dbPath = Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "МолодежныйЦентр.accdb");

            // Проверяем существование файла БД
            if (!File.Exists(dbPath))
            {
                // Если не найдена, попробуйте путь относительно основного проекта
                string projectPath = Path.GetFullPath(Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, @"..\..\.."));
                dbPath = Path.Combine(projectPath, "Молодежка", "bin", "Debug", "МолодежныйЦентр.accdb");
            }

            connStr = $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={dbPath};Persist Security Info=False;";
        }

        [TestMethod]
        public void TestConnectionToAccessDatabase()
        {
            using (var conn = new OleDbConnection(connStr))
            {
                conn.Open();
                Assert.AreEqual(System.Data.ConnectionState.Open, conn.State);
            }
        }

        [TestMethod]
        public void TestSelectEventsCount()
        {
            using (var conn = new OleDbConnection(connStr))
            {
                conn.Open();
                var cmd = new OleDbCommand("SELECT COUNT(*) FROM Мероприятия", conn);
                int count = (int)cmd.ExecuteScalar();
                Assert.IsTrue(count >= 0);
            }
        }
    }
}