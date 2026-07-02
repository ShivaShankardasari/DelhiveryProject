using Delhivery.Data;
using Delhivery.Models;
using Microsoft.AspNetCore.Mvc;

namespace Delhivery.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShipmentController : ControllerBase
    {
        private readonly ShipmentService _service;

        public ShipmentController(ShipmentService service)
        {
            _service = service;
        }

        // ✅ GET ALL
        [HttpGet]
        public IActionResult GetAll()
        {
            var shipments = _service.GetAll();
            return Ok(shipments);
        }

        // ✅ GET BY AWB
        [HttpGet("{awb}")]
        public IActionResult GetByAWB(string awb)
        {
            try
            {
                var shipment = _service.GetByAWB(awb);
                return Ok(shipment);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        // ✅ BOOK SHIPMENT
        [HttpPost]
        public IActionResult BookShipment([FromBody] Shipment shipment)
        {
            var result = _service.BookShipment(shipment);

            if (result.Contains("Successfully"))
            {
                return Ok(new
                {
                    Success = true,
                    Message = result
                });
            }

            return BadRequest(new
            {
                Success = false,
                Message = result
            });
        }

        // ✅ UPDATE STATUS
        [HttpPut("{awb}")]
        public IActionResult UpdateStatus(string awb, [FromBody] string status)
        {
            var result = _service.UpdateStatus(awb, status);

            if (result.Contains("Successfully"))
                return Ok(new { Message = result });

            return BadRequest(result);
        }

        // ✅ DELETE
        [HttpDelete("{id}")]
        public IActionResult DeleteShipment(int id)
        {
            var result = _service.Cancel(id);

            if (result.Contains("Successfully"))
                return Ok(new { Message = result });

            return BadRequest(result);
        }

        // ✅ STATS
        [HttpGet("stats")]
        public IActionResult GetStats()
        {
            var stats = _service.GetStats();
            return Ok(stats);
        }
    }
}