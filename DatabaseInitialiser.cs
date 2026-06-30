using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Corse_Project
{
    public class DatabaseInitializer
    {
        private const string ConnectionString =
            @"Server=(localdb)\mssqllocaldb;
              Database=UnDB;
              Integrated Security=True;
              TrustServerCertificate=True;";
        public void CreateTable(string sqlQuery, string TableName)
        {
            using var connection = new SqlConnection(ConnectionString);
            connection.Open();

            using var command = new SqlCommand(sqlQuery, connection);
            command.ExecuteNonQuery();

            Console.WriteLine($"Таблица {TableName} создана! (или уже есть)");
        }

        //помогла нейросеть
        public List<Clients> GetAllClients(string? searchText = null)
        {
            var result = new List<Clients>();

            using var connection = new SqlConnection(ConnectionString);

            string sql = @"select Id, FullName, PhoneNumber, BirthDay, RegistrationDate, Status, Note
                           from Clients
                           where (Status is null or Status <> N'Неактивен')";

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                sql += " and (FullName like @search or PhoneNumber like @search)";
            }

            sql += " order by FullName";

            using var command = new SqlCommand(sql, connection);

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                command.Parameters.AddWithValue("@search", "%" + searchText.Trim() + "%");
            }

            connection.Open();

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var c = new Clients()
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    FullName = reader.IsDBNull(reader.GetOrdinal("FullName")) ? string.Empty : reader.GetString(reader.GetOrdinal("FullName")),
                    PhoneNumber = reader.IsDBNull(reader.GetOrdinal("PhoneNumber")) ? string.Empty : reader.GetString(reader.GetOrdinal("PhoneNumber")),
                    BirthDay = reader.IsDBNull(reader.GetOrdinal("BirthDay")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("BirthDay")),
                    RegistrationDate = reader.IsDBNull(reader.GetOrdinal("RegistrationDate")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("RegistrationDate")),
                    Status = reader.IsDBNull(reader.GetOrdinal("Status")) ? null : reader.GetString(reader.GetOrdinal("Status")),
                    Note = reader.IsDBNull(reader.GetOrdinal("Note")) ? null : reader.GetString(reader.GetOrdinal("Note")),
                };
                result.Add(c);
            }
            return result;
        }

        public void AddClient(string fullName, string phoneNumber, DateTime? birthDay, DateTime? registrationDate, string? status, string? note)
        {
            using var connection = new SqlConnection(ConnectionString);
            connection.Open();

            string sql = @"insert into Clients(FullName, PhoneNumber, BirthDay, RegistrationDate, Status, Note)
                           values (@fullName, @phoneNumber, @birthDay, @registrationDate, @status, @note);";

            using var command = new SqlCommand(sql, connection);

            command.Parameters.AddWithValue("@fullName", fullName);
            command.Parameters.AddWithValue("@phoneNumber", phoneNumber);
            command.Parameters.AddWithValue("@birthDay", (object?)birthDay ?? DBNull.Value);
            command.Parameters.AddWithValue("@registrationDate", (object?)registrationDate ?? DBNull.Value);
            command.Parameters.AddWithValue("@status", (object?)status ?? DBNull.Value);
            command.Parameters.AddWithValue("@note", (object?)note ?? DBNull.Value);

            int rows = command.ExecuteNonQuery();
            Console.WriteLine("Добавлено строк: " + rows);
        }

        public void UpdateClient(int id, string fullName, string phoneNumber, DateTime? birthDay, DateTime? registrationDate, string? status, string? note)
        {
            using var connection = new SqlConnection(ConnectionString);
            connection.Open();

            string sql = @"update Clients
                           set FullName = @fullName,
                               PhoneNumber = @phoneNumber,
                               BirthDay = @birthDay,
                               RegistrationDate = @registrationDate,
                               Status = @status,
                               Note = @note
                           where Id = @id;";

            using var command = new SqlCommand(sql, connection);

            command.Parameters.AddWithValue("@id", id);
            command.Parameters.AddWithValue("@fullName", fullName);
            command.Parameters.AddWithValue("@phoneNumber", phoneNumber);
            command.Parameters.AddWithValue("@birthDay", (object?)birthDay ?? DBNull.Value);
            command.Parameters.AddWithValue("@registrationDate", (object?)registrationDate ?? DBNull.Value);
            command.Parameters.AddWithValue("@status", (object?)status ?? DBNull.Value);
            command.Parameters.AddWithValue("@note", (object?)note ?? DBNull.Value);

            int rows = command.ExecuteNonQuery();
            Console.WriteLine("Обновлено строк: " + rows);
        }

        public void DeleteClient(int id)
        {
            using var connection = new SqlConnection(ConnectionString);
            connection.Open();

            string sql = @"update Clients
                           set Status = N'Неактивен'
                           where Id = @id;";

            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@id", id);

            int rows = command.ExecuteNonQuery();
            Console.WriteLine("Удалено строк: " + rows);
        }

    }
}
