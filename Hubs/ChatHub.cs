using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Webapi_CoreApis.Hubs
{
    public class ChatHub : Hub
    {
        public override async Task OnConnectedAsync()
        {
            var user = Context.User?.Identity?.Name;
            Console.WriteLine($"User Connected: {user}");

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var user = Context.User?.Identity?.Name;
            Console.WriteLine($"User Disconnected: {user}");

            await base.OnDisconnectedAsync(exception);
        }

        public async Task SendMessage(string message)
        {
            var user = Context.User?.Identity?.Name;

            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }
    }
}