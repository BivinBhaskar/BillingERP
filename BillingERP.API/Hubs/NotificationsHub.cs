using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace BillingERP.API.Hubs
{
    // ✅ This hub broadcasts live updates (sales, low stock, invoice updates)
    public class NotificationsHub : Hub
    {
        // Called when a client connects to the hub
        public override async Task OnConnectedAsync()
        {
            await base.OnConnectedAsync();

            // Optional welcome message for testing
            await Clients.Caller.SendAsync("Connected", "✅ Connected to BillingERP Notifications Hub");
        }

        // Called when a client disconnects
        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            await base.OnDisconnectedAsync(exception);
        }

        // 🔔 Optional method — send a manual dashboard message from the server or client
        public async Task SendDashboardMessage(string message)
        {
            // This sends to all connected clients
            await Clients.All.SendAsync("ReceiveMessage", message);
        }
    }
}
