using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Tech_Support_Library
{
    public class EquipmentDB
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["TechSupportDB"]?.ConnectionString
            ?? throw new InvalidOperationException("Не найдена строка подключения TechSupportDB");

        private Equipment ReadEquipment(SqlDataReader reader)
        {
            Equipment equipment = new Equipment(
                reader.GetString(reader.GetOrdinal("InventoryNumber")),
                reader.GetString(reader.GetOrdinal("Name")),
                reader.GetString(reader.GetOrdinal("Location"))
            );

            return equipment;
        }

        public List<Equipment> GetEquipments()
        {
            List<Equipment> equipment = new List<Equipment>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("dbo.GetAllEquipment", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        equipment.Add(ReadEquipment(reader));
                    }
                }
            }

            return equipment;
        }

        public Equipment? GetEquipment(string inventoryNumber)
        {
            if (string.IsNullOrWhiteSpace(inventoryNumber))
                throw new ArgumentException("Укажите инвентарный номер");

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("dbo.GetEquipment", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@InventoryNumber", SqlDbType.NVarChar, 50).Value = inventoryNumber;

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                        return ReadEquipment(reader);
                }
            }

            return null;
        }

        public void InsertEquipment(Equipment equipment)
        {
            if (equipment == null)
                throw new ArgumentNullException(nameof(equipment));

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("dbo.InsertEquipment", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@InventoryNumber", SqlDbType.NVarChar, 50).Value = equipment.InventoryNumber;
                command.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = equipment.Name;
                command.Parameters.Add("@Location", SqlDbType.NVarChar, 100).Value = equipment.Location;

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void UpdateEquipment(Equipment equipment)
        {
            if (equipment == null)
                throw new ArgumentNullException(nameof(equipment));

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("dbo.UpdateEquipment", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@InventoryNumber", SqlDbType.NVarChar, 50).Value = equipment.InventoryNumber;
                command.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = equipment.Name;
                command.Parameters.Add("@Location", SqlDbType.NVarChar, 100).Value = equipment.Location;

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void DeleteEquipment(string inventoryNumber)
        {
            if (string.IsNullOrWhiteSpace(inventoryNumber))
                throw new ArgumentException("Укажите инвентарный номер");

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("dbo.DeleteEquipment", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@InventoryNumber", SqlDbType.NVarChar, 50).Value = inventoryNumber;

                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}
