using System;
using System.Configuration;
using System.Data.SqlClient;

namespace DryCleaningSystem.Data
{
    /// <summary>
    /// Вспомогательный класс для работы с подключением к базе данных.
    /// </summary>
    internal static class Db
    {
        public static string ConnectionString
        {
            get
            {
                var section = ConfigurationManager.ConnectionStrings["DryCleaningDB"];
                if (section == null)
                {
                    throw new InvalidOperationException(
                        "В файле App.config не найдена строка подключения DryCleaningDB.");
                }

                return section.ConnectionString;
            }
        }

        public static SqlConnection OpenConnection()
        {
            var connection = new SqlConnection(ConnectionString);
            connection.Open();
            return connection;
        }
    }
}
