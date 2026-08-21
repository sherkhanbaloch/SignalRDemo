using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using SignalRDemo.Models;

namespace SignalRDemo.Hubs
{
    public class NotificationHub : Hub
    {
        //public async Task SendMessage(string message)
        //{
        //    // Send Message To All Connected Browsers with ReceiveMessage event. This method will be called by Browser.
        //    await Clients.All.SendAsync("ReceiveMessage", message);
        //}

        public async Task SendMessage(ChatMessage model)
        {
            model.SentAt = DateTime.Now.ToString("hh:mm tt");
            // Send Message To All Connected Browsers with ReceiveMessage event. This method will be called by Browser.
            await Clients.All.SendAsync("ReceiveMessage", model);
        }

    }
}