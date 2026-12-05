using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Tech_Support_Library
{
    public class SupportSpecialistDB
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["TechSupportDB"]?.ConnectionString
            ?? throw new InvalidOperationException("Не найдена строка подключения TechSupportDB");

        private SupportSpecialist ReadSpecialist(SqlDataReader reader)
        {
            SupportSpecialist specialist = new SupportSpecialist(
                reader.GetString(reader.GetOrdinal("SpecialistName")),
                reader.GetString(reader.GetOrdinal("SpecialistEmail"))
            );

            specialist.ChangeSpecialistId(
                reader.GetInt32(reader.GetOrdinal("SpecialistId"))
            );

            return specialist;
        }

        public List<SupportSpecialist> GetSpecialists()
        {
            List<SupportSpecialist> specialists = new List<SupportSpecialist>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("dbo.GetAllSpecialists", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        specialists.Add(ReadSpecialist(reader));
                    }
                }
            }

            return specialists;
        }

        public SupportSpecialist? GetSpecialist(int specialistId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("dbo.GetSpecialist", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@SpecialistId", SqlDbType.Int).Value = specialistId;

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                        return ReadSpecialist(reader);
                }
            }

            return null;
        }

        public void InsertSpecialist(SupportSpecialist specialist)
        {
            if (specialist == null)
                throw new ArgumentNullException(nameof(specialist));

            if (specialist.SpecialistId != 0)
                throw new InvalidOperationException("Специалист уже имеет ID");

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("dbo.InsertSpecialist", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@SpecialistName", SqlDbType.NVarChar, 100).Value = specialist.SpecialistName;
                command.Parameters.Add("@SpecialistEmail", SqlDbType.NVarChar, 150).Value = specialist.SpecialistEmail;

                connection.Open();

                int newId = Convert.ToInt32(command.ExecuteScalar());
                specialist.ChangeSpecialistId(newId);
            }
        }
        public void UpdateSpecialist(SupportSpecialist specialist)
        {
            if (specialist == null)
                throw new ArgumentNullException(nameof(specialist));

            if (specialist.SpecialistId <= 0)
                throw new InvalidOperationException("Специалист не сохранён в базе");

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("dbo.UpdateSpecialist", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@SpecialistId", SqlDbType.Int).Value = specialist.SpecialistId;
                command.Parameters.Add("@SpecialistName", SqlDbType.NVarChar, 100).Value = specialist.SpecialistName;
                command.Parameters.Add("@SpecialistEmail", SqlDbType.NVarChar, 150).Value = specialist.SpecialistEmail;

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void DeleteSpecialist(int specialistId)
        {
            if (specialistId <= 0)
                throw new ArgumentOutOfRangeException(nameof(specialistId));

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("dbo.DeleteSpecialist", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@SpecialistId", SqlDbType.Int).Value = specialistId;

                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}

