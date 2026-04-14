using AutoMapper;
using BillingERP.API.Hubs;
using BillingERP.Application.DTOs;
using BillingERP.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace BillingERP.Presentation.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _svc;
        private readonly IHubContext<NotificationsHub> _hub;
        private readonly IMapper _mapper;


        public OrdersController(IOrderService svc, IHubContext<NotificationsHub> hub, IMapper mapper)
        {
            _svc = svc;
            _hub = hub;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderDto>>> GetAll()
        {
            var orders = await _svc.GetAllAsync();
            return Ok(orders);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<OrderDto>> Get(int id)
        {
            var order = await _svc.GetByIdAsync(id);
            if (order == null)
                return NotFound(new { message = "Order not found" });

            return Ok(order);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] OrderDto dto)
        {
            try
            {
                if (dto == null || dto.Items == null || !dto.Items.Any())
                    return BadRequest(new { message = "Order must have at least one item." });

                var created = await _svc.CreateAsync(dto);

                await _svc.TriggerDashboardUpdateAsync();

                await _hub.Clients.All.SendAsync("DashboardUpdated", new
                {
                    type = "order",
                    message = $"🧾 New Order Created: {created.OrderNo}",
                    total = created.TotalAmount
                });

                return Ok(new { success = true, created.OrderID, created.OrderNo });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    error = ex.Message,
                    stack = ex.InnerException?.Message
                });
            }
        }

        // 🔹 Delete order
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _svc.DeleteAsync(id);

            if (deleted)
            {
                await _svc.TriggerDashboardUpdateAsync();
                await _hub.Clients.All.SendAsync("DashboardUpdated", new
                {
                    type = "order-delete",
                    message = $"❌ Order #{id} deleted"
                });
            }

            return deleted
                ? Ok(new { success = true })
                : NotFound(new { success = false });
        }

        // ✅ Generate Invoice
        [HttpPost("{id:int}/invoice")]
        public async Task<IActionResult> GenerateInvoice(int id)
        {
            var invoice = await _svc.GenerateInvoiceAsync(id);

            // 🔔 Notify dashboard of new sale
            await _svc.TriggerDashboardUpdateAsync();
            await _hub.Clients.All.SendAsync("DashboardUpdated", new
            {
                type = "invoice",
                message = $"✅ Invoice Generated: {invoice.InvoiceNo}",
                total = invoice.GrandTotal
            });

            return Ok(new { success = true, invoice.InvoiceNo, invoice.OrderID });
        }

        // ✅ Get Invoice by OrderId
        [HttpGet("{id:int}/invoice")]
        public async Task<IActionResult> GetInvoice(int id)
        {
            var invoice = await _svc.GetInvoiceByOrderIdAsync(id);
            if (invoice == null)
                return NotFound(new { success = false, message = "Invoice not found." });

            var dto = _mapper.Map<InvoiceDto>(invoice);
            return Ok(dto);

        }

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboardSummary()
        {
            var todaySales = await _svc.GetTodaysSalesAsync();
            var todayOrders = await _svc.GetTodaysOrdersAsync();

            return Ok(new
            {
                success = true,
                date = DateTime.UtcNow.ToString("yyyy-MM-dd"),
                todaySales,
                todayOrdersCount = todayOrders.Count()
            });
        }
    }
}
