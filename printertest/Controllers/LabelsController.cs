using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace YourProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LabelsController : ControllerBase
    {
        [HttpGet("{orderId}")]
        public IActionResult GetLabelData(string orderId)
        {
            // ✅ Mock data voor verschillende labeltypes
            var mockOrders = new[]
            {
                new { orderNumber = "ORD-1001", customer = "Jansen BV", address = "Industrieweg 14, 1234 AB Almere", barcode = "ORD-1001", labelType = "Verzending" },
                new { orderNumber = "RET-2002", customer = "Pietersen BV", address = "Hoofdstraat 7, 5678 CD Utrecht", barcode = "RET-2002", labelType = "Retour" },
                new { orderNumber = "INT-3003", customer = "Intern Opslag", address = "Magazijn 3, 1234 AB Almere", barcode = "INT-3003", labelType = "Intern" }
            };

            var data = mockOrders.FirstOrDefault(o => o.orderNumber == orderId)
                       ?? mockOrders[0];

            return Ok(data); // JSON teruggeven
        }
    }
}
