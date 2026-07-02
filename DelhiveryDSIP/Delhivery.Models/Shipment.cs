using System;
using System.ComponentModel.DataAnnotations;

namespace Delhivery.Models
{
    public class Shipment
    {
        public int ShipmentId { get; set; }

        [Required(ErrorMessage = "AWB Number is required.")]
        public string AWBNumber { get; set; }

        [Required(ErrorMessage = "Sender Name is required.")]
        public string SenderName { get; set; }

        [Required(ErrorMessage = "Receiver Name is required.")]
        public string ReceiverName { get; set; }

        [Required(ErrorMessage = "Origin is required.")]
        public string Origin { get; set; }

        [Required(ErrorMessage = "Destination is required.")]
        public string Destination { get; set; }

        [Required(ErrorMessage = "Weight is required.")]
        [Range(0.1, double.MaxValue,
            ErrorMessage = "Weight must be greater than zero.")]
        public double WeightKg { get; set; }

        [Required(ErrorMessage = "Status is required.")]
        public string Status { get; set; }

        public DateTime BookedAt { get; set; }
    }
}