using Delhivery.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Delhivery.Data
{
    public class ShipmentRepository
    {
        DbHelper db = new DbHelper();

        // GET ALL
        public List<Shipment> GetAll()
        {
            List<Shipment> shipments = new List<Shipment>();

            using (SqlConnection con = db.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("usp_GetAllShipments", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    shipments.Add(new Shipment
                    {
                        ShipmentId = Convert.ToInt32(reader["ShipmentId"]),
                        AWBNumber = reader["AWBNumber"].ToString(),
                        SenderName = reader["SenderName"].ToString(),
                        ReceiverName = reader["ReceiverName"].ToString(),
                        Origin = reader["Origin"].ToString(),
                        Destination = reader["Destination"].ToString(),
                        WeightKg = Convert.ToDouble(reader["WeightKg"]),
                        Status = reader["Status"].ToString(),
                        BookedAt = Convert.ToDateTime(reader["BookedAt"])
                    });
                }
            }
            return shipments;
        }

        // GET BY AWB
        public Shipment GetByAWB(string awb)
        {
            using (SqlConnection con = db.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("usp_GetShipmentByAWB", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@AWBNumber", awb);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new Shipment
                    {
                        ShipmentId = Convert.ToInt32(reader["ShipmentId"]),
                        AWBNumber = reader["AWBNumber"].ToString(),
                        SenderName = reader["SenderName"].ToString(),
                        ReceiverName = reader["ReceiverName"].ToString(),
                        Origin = reader["Origin"].ToString(),
                        Destination = reader["Destination"].ToString(),
                        WeightKg = Convert.ToDouble(reader["WeightKg"]),
                        Status = reader["Status"].ToString(),
                        BookedAt = Convert.ToDateTime(reader["BookedAt"])
                    };
                }
            }

            throw new Exception("Shipment not found.");
        }

        // INSERT (NO VALIDATION ❗)
        public void Book(Shipment shipment)
        {
            using (SqlConnection con = db.GetConnection())
            {
                string query = @"INSERT INTO Shipments
                (AWBNumber, SenderName, ReceiverName, Origin,
                 Destination, WeightKg, Status)
                VALUES
                (@AWB,@Sender,@Receiver,@Origin,@Destination,@Weight,@Status)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@AWB", shipment.AWBNumber);
                cmd.Parameters.AddWithValue("@Sender", shipment.SenderName);
                cmd.Parameters.AddWithValue("@Receiver", shipment.ReceiverName);
                cmd.Parameters.AddWithValue("@Origin", shipment.Origin);
                cmd.Parameters.AddWithValue("@Destination", shipment.Destination);
                cmd.Parameters.AddWithValue("@Weight", shipment.WeightKg);
                cmd.Parameters.AddWithValue("@Status", shipment.Status);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // UPDATE
        public void UpdateStatus(string awb, string status)
        {
            using (SqlConnection con = db.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("usp_UpdateShipmentStatus", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@AWBNumber", awb);
                cmd.Parameters.AddWithValue("@NewStatus", status);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // DELETE
        public void Cancel(int id)
        {
            using (SqlConnection con = db.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Shipments WHERE ShipmentId=@Id", con);

                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // STATS
        public ShipmentStats GetStats()
        {
            ShipmentStats stats = new ShipmentStats();

            using (SqlConnection con = db.GetConnection())
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(@"
                SELECT
                COUNT(CASE WHEN Status='Booked' THEN 1 END) AS Booked,
                COUNT(CASE WHEN Status='In Transit' THEN 1 END) AS InTransit,
                COUNT(CASE WHEN Status='Out for Delivery' THEN 1 END) AS OutForDelivery,
                COUNT(CASE WHEN Status='Delivered' THEN 1 END) AS Delivered,
                COUNT(CASE WHEN Status='RTO' THEN 1 END) AS RTO,
                COUNT(*) AS Total
                FROM Shipments", con);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    stats.Booked = Convert.ToInt32(reader["Booked"]);
                    stats.InTransit = Convert.ToInt32(reader["InTransit"]);
                    stats.OutForDelivery = Convert.ToInt32(reader["OutForDelivery"]);
                    stats.Delivered = Convert.ToInt32(reader["Delivered"]);
                    stats.RTO = Convert.ToInt32(reader["RTO"]);
                    stats.Total = Convert.ToInt32(reader["Total"]);
                }
            }

            return stats;
        }
    }
}
