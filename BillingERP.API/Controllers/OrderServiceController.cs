using BillingERP.API.Hubs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using AutoMapper;
using BillingERP.Application.Interfaces;
using BillingERP.Application.DTOs;
using Microsoft.AspNetCore.Mvc;
using BillingERP.Domain.Entities;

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

        // 🔹 Get all orders
        //[HttpGet]
        //public async Task<IActionResult> GetAll()
        //{
        //    var orders = await _svc.GetAllAsync();
        //    var result = orders.Select(o => new OrderDto
        //    {
        //        OrderID = o.OrderID,
        //        OrderNo = o.OrderNo!,
        //        CustomerID = o.CustomerID,
        //        CustomerName = o.Customer?.CustomerName,
        //        PaymentMode = o.PaymentMode,
        //        TotalAmount = o.TotalAmount,
        //        Remarks = o.Remarks,
        //        Status = o.Status ?? "Pending",
        //        IsConverted = o.IsConverted,
        //        OrderDate = o.OrderDate,
        //        Items = o.Items.Select(i => new OrderItemDto
        //        {
        //            ProductID = i.ProductID,
        //            ProductName = i.Product?.Name,
        //            Quantity = i.Quantity,
        //            UnitPrice = i.UnitPrice,
        //            Discount = i.Discount,
        //            Tax = i.Tax,
        //            Total = i.Total
        //        }).ToList()
        //    });
        //    return Ok(result);
        //}

        //// 🔹 Get single order
        //[HttpGet("{id:int}")]
        //public async Task<IActionResult> Get(int id)
        //{
        //    var order = await _svc.GetByIdAsync(id);
        //    if (order == null)
        //        return NotFound();

        //    var dto = new OrderDto
        //    {
        //        OrderID = order.OrderID,
        //        OrderNo = order.OrderNo!,
        //        CustomerID = order.CustomerID,
        //        CustomerName = order.Customer?.CustomerName,
        //        PaymentMode = order.PaymentMode,
        //        TotalAmount = order.TotalAmount,
        //        Remarks = order.Remarks,
        //        Status = order.Status ?? "Pending",
        //        IsConverted = order.IsConverted,
        //        OrderDate = order.OrderDate,
        //        Items = order.Items.Select(i => new OrderItemDto
        //        {
        //            ProductID = i.ProductID,
        //            ProductName = i.Product?.Name,
        //            Quantity = i.Quantity,
        //            UnitPrice = i.UnitPrice,
        //            Discount = i.Discount,
        //            Tax = i.Tax,
        //            Total = i.Total
        //        }).ToList()
        //    };
        //    return Ok(dto);
        //}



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





        // 🔹 Create new order
        // 🔹 Create new order
        //[HttpPost]
        //public async Task<IActionResult> Create([FromBody] OrderDto dto)
        //{
        //    if (dto == null || dto.Items == null || !dto.Items.Any())
        //        return BadRequest(new { message = "Order must have at least one item." });

        //    // Map DTO → Entity
        //    var order = _mapper.Map<Order>(dto);

        //    // Call service to create order and update stock
        //    var created = await _svc.CreateAsync(order);

        //    // 🔔 Push real-time dashboard update
        //    await _svc.TriggerDashboardUpdateAsync();
        //    await _hub.Clients.All.SendAsync("DashboardUpdated", new
        //    {
        //        type = "order",
        //        message = $"🧾 New Order Created: {created.OrderNo}",
        //        total = created.TotalAmount
        //    });

        //    // Return minimal info
        //    return Ok(new
        //    {
        //        success = true,
        //        created.OrderID,
        //        created.OrderNo,
        //        created.TotalAmount
        //    });
        //}



        [HttpPost]
        public async Task<IActionResult> Create([FromBody] OrderDto dto)
        {
            if (dto == null || !dto.Items.Any())
                return BadRequest(new { message = "Order must have at least one item." });

            var order = new Order
            {
                CustomerID = dto.CustomerID,
                PaymentMode = dto.PaymentMode,
                TotalAmount = dto.TotalAmount,
                Remarks = dto.Remarks,
                Status = dto.Status ?? "Pending",
                IsOnline = dto.IsOnline,
                Items = dto.Items.Select(i => new OrderItem
                {
                    ProductID = i.ProductID,
                    Size = i.Size,   // 🔥 REQUIRED
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    Discount = i.Discount,
                    Tax = i.Tax,
                    Total = i.Total
                }).ToList()
            };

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

        // ✅ Quick Invoice (used for quick billing)
        //[HttpPost("quick")]
        //public async Task<IActionResult> CreateQuickInvoice([FromBody] QuickInvoiceRequest request)
        //{
        //    if (request == null || request.Items == null || !request.Items.Any())
        //        return BadRequest(new { success = false, message = "Invalid invoice data." });

        //    var orderItems = request.Items.Select(i => new OrderItem
        //    {
        //        ProductID = i.ProductID,
        //        Size = i.Size,   // 🔥 REQUIRED
        //        Quantity = i.Quantity,
        //        UnitPrice = i.UnitPrice,
        //        Discount = i.Discount,
        //        Tax = i.Tax,
        //        Total = i.Total
        //    }).ToList();


        //    var invoice = await _svc.CreateQuickInvoiceAsync(
        //        request.CustomerID,
        //        request.PaymentMode,
        //        request.Remarks,
        //        orderItems
        //    );

        //    // 🔔 Live update for dashboard
        //    await _svc.TriggerDashboardUpdateAsync();
        //    await _hub.Clients.All.SendAsync("DashboardUpdated", new
        //    {
        //        type = "quick-invoice",
        //        message = $"💨 Quick Invoice Created: {invoice.InvoiceNo}",
        //        total = invoice.GrandTotal
        //    });

        //    return Ok(new { success = true, invoice.InvoiceNo, invoice.OrderID });
        //}

        // ✅ Dashboard summary API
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
