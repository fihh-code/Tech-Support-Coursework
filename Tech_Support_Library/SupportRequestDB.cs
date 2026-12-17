
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Tech_Support_Library
{
    public class SupportRequestDB
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["TechSupportDB"]?.ConnectionString
            ?? throw new InvalidOperationException("Не найдена строка подключения TechSupportDB");

        private SupportRequest ReadRequest(SqlDataReader reader, Dictionary<int, Client> clients, Dictionary<int, SupportSpecialist> specialists)
        {
            int clientId = reader.GetInt32(reader.GetOrdinal("ClientId"));

            if (!clients.TryGetValue(clientId, out Client? client))
            {
                client = new Client(
                    reader.GetString(reader.GetOrdinal("ClientFullName")),
                    reader.GetString(reader.GetOrdinal("ClientEmail"))
                );

                client.ChangeClientId(clientId);
                clients.Add(clientId, client);
            }

            SupportSpecialist? specialist = null;
            int specialistColumn = reader.GetOrdinal("SpecialistId");

            if (!reader.IsDBNull(specialistColumn))
            {
                int specialistId = reader.GetInt32(specialistColumn);

                if (!specialists.TryGetValue(specialistId, out specialist))
                {
                    specialist = new SupportSpecialist(
                        reader.GetString(reader.GetOrdinal("SpecialistName")),
                        reader.GetString(reader.GetOrdinal("SpecialistEmail"))
                    );

                    specialist.ChangeSpecialistId(specialistId);
                    specialists.Add(specialistId, specialist);
                }
            }

            int number = reader.GetInt32(reader.GetOrdinal("RequestNumber"));
            string description = reader.GetString(reader.GetOrdinal("Description"));

            SupportRequest.RequestPriority priority =
                Enum.Parse<SupportRequest.RequestPriority>(
                    reader.GetString(reader.GetOrdinal("Priority"))
                );

            SupportRequest.RequestStatus status =
                Enum.Parse<SupportRequest.RequestStatus>(
                    reader.GetString(reader.GetOrdinal("Status"))
                );

            DateTime dateOfCreate =
                reader.GetDateTime(reader.GetOrdinal("DateOfCreate"));

            string requestType =
                reader.GetString(reader.GetOrdinal("RequestType"));

            SupportRequest request;

            if (requestType == "Equipment")
            {
                Equipment device = new Equipment(
                    reader.GetString(reader.GetOrdinal("InventoryNumber")),
                    reader.GetString(reader.GetOrdinal("EquipmentName")),
                    reader.GetString(reader.GetOrdinal("EquipmentLocation"))
                );

                request = new EquipmentRequest(description, priority, device);
            }
            else if (requestType == "Software")
            {
                SoftwareRequest.SoftwareAction action =
                    Enum.Parse<SoftwareRequest.SoftwareAction>(
                        reader.GetString(reader.GetOrdinal("SoftwareAction"))
                    );

                request = new SoftwareRequest(description, priority, reader.GetString(reader.GetOrdinal("SoftwareName")), action);
            }
            else
            {
                throw new InvalidOperationException("Неизвестный тип заявки");
            }

            request.ChangeRequestNumber(number);
            request.ChangeDateOfCreate(dateOfCreate);
            request.Client = client;
            if (specialist != null)
                request.AssignedSpecialist = specialist;

            int resultColumn = reader.GetOrdinal("WorkDescription");
            int closedAtColumn = reader.GetOrdinal("ClosedAt");
            string? workDescription = reader.IsDBNull(resultColumn) ? null : reader.GetString(resultColumn);
            DateTime? closedAt = reader.IsDBNull(closedAtColumn) ? null : reader.GetDateTime(closedAtColumn);

            if (status == SupportRequest.RequestStatus.Closed)
            {
                if (string.IsNullOrWhiteSpace(workDescription) || !closedAt.HasValue)
                    throw new InvalidOperationException("У закрытой заявки отсутствует результат работы");
                request.Result.WorkDescription = workDescription;
                request.Result.ClosedAt = closedAt.Value;
            }

            request.Status = status;
            return request;
        }



        private List<SupportRequest> LoadRequests(string procedureName, int? specialistId = null, int? clientId = null)
        {
            List<SupportRequest> requests = new List<SupportRequest>();
            Dictionary<int, Client> clients = new Dictionary<int, Client>();
            Dictionary<int, SupportSpecialist> specialists = new Dictionary<int, SupportSpecialist>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(procedureName, connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                if (specialistId.HasValue)
                    command.Parameters.Add("@SpecialistId", SqlDbType.Int).Value = specialistId.Value;

                if (clientId.HasValue)
                    command.Parameters.Add("@ClientId", SqlDbType.Int).Value = clientId.Value;

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                        requests.Add(ReadRequest(reader, clients, specialists));
                }
            }

            return requests;
        }


        public List<SupportRequest> GetRequests()
        {
            return LoadRequests("dbo.GetAllRequests");
        }

        public List<SupportRequest> GetRequestsByClient(int clientId)
        {
            if (clientId <= 0)
                throw new ArgumentOutOfRangeException(nameof(clientId));

            return LoadRequests("dbo.GetRequestsByClient", clientId: clientId);
        }

        public List<SupportRequest> GetRequests(int specialistId)
        {
            if (specialistId <= 0)
                throw new ArgumentOutOfRangeException(nameof(specialistId));

            return LoadRequests("dbo.GetRequestsBySpecialist", specialistId);
        }

        public SupportRequest? GetRequest(int requestNumber)
        {
            if (requestNumber <= 0)
                throw new ArgumentOutOfRangeException(nameof(requestNumber));

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("dbo.GetRequest", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@RequestNumber", SqlDbType.Int).Value =
                    requestNumber;

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return ReadRequest(
                            reader,
                            new Dictionary<int, Client>(),
                            new Dictionary<int, SupportSpecialist>()
                        );
                    }
                }
            }

            return null;
        }

        public void InsertRequest(SupportRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            if (request.RequestNumber != 0)
                throw new InvalidOperationException("Заявка уже имеет номер");

            Client client = request.Client
                ?? throw new InvalidOperationException("У заявки не указан клиент");

            if (client.ClientId <= 0)
                throw new InvalidOperationException("Сначала сохраните клиента");

            if (request.Status != SupportRequest.RequestStatus.New)
                throw new InvalidOperationException("Новая заявка должна иметь статус New");

            string requestType;
            object inventoryNumber = DBNull.Value;
            object softwareName = DBNull.Value;
            object softwareAction = DBNull.Value;

            if (request is EquipmentRequest equipmentRequest)
            {
                requestType = "Equipment";
                inventoryNumber = equipmentRequest.Device.InventoryNumber;
            }
            else if (request is SoftwareRequest softwareRequest)
            {
                requestType = "Software";
                softwareName = softwareRequest.SoftwareName;
                softwareAction = softwareRequest.Action.ToString();
            }
            else
            {
                throw new InvalidOperationException("Неизвестный тип заявки");
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("dbo.InsertRequest", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@ClientId", SqlDbType.Int).Value = client.ClientId;
                command.Parameters.Add("@Description", SqlDbType.NVarChar, 1000).Value = request.Description;
                command.Parameters.Add("@Priority", SqlDbType.NVarChar, 20).Value = request.Priority.ToString();
                command.Parameters.Add("@DateOfCreate", SqlDbType.DateTime2).Value = request.DateOfCreate;
                command.Parameters.Add("@RequestType", SqlDbType.NVarChar, 20).Value = requestType;
                command.Parameters.Add("@InventoryNumber", SqlDbType.NVarChar, 50).Value = inventoryNumber;
                command.Parameters.Add("@SoftwareName", SqlDbType.NVarChar, 150).Value = softwareName;
                command.Parameters.Add("@SoftwareAction", SqlDbType.NVarChar, 30).Value = softwareAction;

                connection.Open();

                int newNumber = Convert.ToInt32(command.ExecuteScalar());
                request.ChangeRequestNumber(newNumber);
            }
        }

        public void UpdateRequest(SupportRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            if (request.RequestNumber <= 0)
                throw new InvalidOperationException("Заявка не сохранена в базе");

            bool isClosed = request.Status == SupportRequest.RequestStatus.Closed;

            if (isClosed && string.IsNullOrWhiteSpace(request.Result.WorkDescription))
                throw new InvalidOperationException("Не указан результат закрытия");

            object specialistId =
                (object?)request.AssignedSpecialist?.SpecialistId ?? DBNull.Value;

            object workDescription = isClosed ? request.Result.WorkDescription : DBNull.Value;
            object closedAt = isClosed ? request.Result.ClosedAt : DBNull.Value;

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("dbo.UpdateRequest", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@RequestNumber", SqlDbType.Int).Value = request.RequestNumber;
                command.Parameters.Add("@Description", SqlDbType.NVarChar, 1000).Value = request.Description;
                command.Parameters.Add("@Priority", SqlDbType.NVarChar, 20).Value = request.Priority.ToString();
                command.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = request.Status.ToString();
                command.Parameters.Add("@SpecialistId", SqlDbType.Int).Value = specialistId;
                command.Parameters.Add("@WorkDescription", SqlDbType.NVarChar, 1000).Value = workDescription;
                command.Parameters.Add("@ClosedAt", SqlDbType.DateTime2).Value = closedAt;

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void DeleteRequest(int requestNumber)
        {
            if (requestNumber <= 0)
                throw new ArgumentOutOfRangeException(nameof(requestNumber));

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("dbo.DeleteRequest", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@RequestNumber", SqlDbType.Int).Value = requestNumber;

                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}

