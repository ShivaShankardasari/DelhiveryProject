using Delhivery.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Delhivery.Data
{
    public class ShipmentService
    {
        private readonly ShipmentRepository _repo;
        private readonly bool _useInMemory;

        private List<Shipment> shipments = new List<Shipment>();
        private int shipmentId = 1;

        public ShipmentService(ShipmentRepository repo, bool useInMemory)
        {
            _repo = repo;
            _useInMemory = useInMemory;
        }

        string[] validStatus =
        {
            "Booked","In Transit","Out for Delivery","Delivered","RTO"
        };

        // ✅ COMMON TEXT VALIDATION
        private bool IsValidText(string value)
        {
            return !string.IsNullOrWhiteSpace(value)
                   && value.All(c => char.IsLetter(c) || char.IsWhiteSpace(c));
        }

        // ✅ BOOK
        public string BookShipment(Shipment shipment)
        {
            if (string.IsNullOrWhiteSpace(shipment.AWBNumber))
                return "AWB Number cannot be empty.";

            if (!IsValidText(shipment.SenderName))
                return "Sender name should contain only alphabets.";

            if (!IsValidText(shipment.ReceiverName))
                return "Receiver name should contain only alphabets.";

            if (!IsValidText(shipment.Origin))
                return "Origin should contain only alphabets.";

            if (!IsValidText(shipment.Destination))
                return "Destination should contain only alphabets.";

            if (shipment.WeightKg <= 0)
                return "Weight must be greater than zero.";

            if (!validStatus.Contains(shipment.Status))
                return "Invalid Status.";

            // ✅ IN-MEMORY MODE
            if (_useInMemory)
            {
                if (shipments.Any(s => s.AWBNumber == shipment.AWBNumber))
                    return "AWB Number already exists.";

                shipment.ShipmentId = shipmentId++;
                shipment.BookedAt = DateTime.Now;

                shipments.Add(shipment);
                return "Shipment Booked Successfully";
            }

            // ✅ DATABASE MODE
            try
            {
                _repo.Book(shipment);
                return "Shipment Booked Successfully";
            }
            catch
            {
                return "AWB Number already exists.";
            }
        }

        // ✅ GET ALL
        public List<Shipment> GetAll()
        {
            return _useInMemory ? shipments : _repo.GetAll();
        }

        // ✅ GET BY AWB
        public Shipment GetByAWB(string awb)
        {
            if (_useInMemory)
            {
                var s = shipments.FirstOrDefault(x => x.AWBNumber == awb);

                if (s == null)
                    throw new Exception("Shipment not found.");

                return s;
            }

            return _repo.GetByAWB(awb);
        }

        // ✅ UPDATE STATUS
        public string UpdateStatus(string awb, string status)
        {
            if (!validStatus.Contains(status))
                return "Invalid Status.";

            if (_useInMemory)
            {
                var s = shipments.FirstOrDefault(x => x.AWBNumber == awb);

                if (s == null)
                    return "Shipment not found.";

                s.Status = status;
                return "Status Updated Successfully";
            }

            try
            {
                _repo.UpdateStatus(awb, status);
                return "Status Updated Successfully";
            }
            catch
            {
                return "Shipment not found.";
            }
        }

        // ✅ DELETE
        public string Cancel(int id)
        {
            if (_useInMemory)
            {
                var s = shipments.FirstOrDefault(x => x.ShipmentId == id);

                if (s == null)
                    return "Shipment not found.";

                shipments.Remove(s);
                return "Shipment Deleted Successfully";
            }

            try
            {
                _repo.Cancel(id);
                return "Shipment Deleted Successfully";
            }
            catch
            {
                return "Shipment not found.";
            }
        }

        // ✅ STATS
        public ShipmentStats GetStats()
        {
            if (_useInMemory)
            {
                return new ShipmentStats
                {
                    Booked = shipments.Count(s => s.Status == "Booked"),
                    InTransit = shipments.Count(s => s.Status == "In Transit"),
                    OutForDelivery = shipments.Count(s => s.Status == "Out for Delivery"),
                    Delivered = shipments.Count(s => s.Status == "Delivered"),
                    RTO = shipments.Count(s => s.Status == "RTO"),
                    Total = shipments.Count
                };
            }

            return _repo.GetStats();
        }
    }
}