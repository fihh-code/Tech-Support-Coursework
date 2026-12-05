using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Tech_Support_Library
{
    public class ClientDB
    {
        private readonly string connectionString =ConfigurationManager.ConnectionStrings["TechSupportDB"]?.ConnectionString?? throw new InvalidOperationException("Не найдена строка подключения базе данных");

        private Client ReadClient(SqlDataReader reader)
        {
            Client client = new Client(
                reader.GetString(reader.GetOrdinal("FullName")),
                reader.GetString(reader.GetOrdinal("Email"))
            );

            client.ChangeClientId(reader.GetInt32(reader.GetOrdinal("ClientId")));

            return client;
        }

        public List<Client> GetClients()
        {
            List<Client> clients = new List<Client>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("dbo.GetAllClients", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        clients.Add(ReadClient(reader));
                    }
                }
            }

            return clients;
        }

        public Client? GetClient(int clientId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("dbo.GetClient", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@ClientId", SqlDbType.Int).Value = clientId;

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                        return ReadClient(reader);
                }
            }

            return null;
        }

        public void InsertClient(Client client)
        {
            if (client == null)
                throw new ArgumentNullException(nameof(client));

            if (client.ClientId != 0)
                throw new InvalidOperationException("Клиент уже имеет ID");

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("dbo.InsertClient", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = client.FullName;
                command.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = client.Email;

                connection.Open();

                int newId = Convert.ToInt32(command.ExecuteScalar());
                client.ChangeClientId(newId);
            }
        }
        public void UpdateClient(Client client)
        {
            if (client == null)
                throw new ArgumentNullException(nameof(client));

            if (client.ClientId <= 0)
                throw new InvalidOperationException("Клиент не сохранён в базе");

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("dbo.UpdateClient", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@ClientId", SqlDbType.Int).Value = client.ClientId;
                command.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = client.FullName;
                command.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = client.Email;

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void DeleteClient(int clientId)
        {
            if (clientId <= 0)
                throw new ArgumentOutOfRangeException(nameof(clientId));

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("dbo.DeleteClient", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@ClientId", SqlDbType.Int).Value = clientId;

                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }

}

