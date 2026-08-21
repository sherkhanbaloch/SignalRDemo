using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using SignalRDemo.Hubs;
using System.Threading.Tasks;

namespace SignalRDemo.Controllers
{
    public class DashboardA : Controller
    {
        // Inject The DI into controller.
        IHubContext<NotificationHub> hubContext;

        public DashboardA(IHubContext<NotificationHub> hubContext)
        {
            this.hubContext = hubContext;
        }

        public async Task<IActionResult> Index()
        {
            // Send Message To All Connected Browsers.
            // await hubContext.Clients.All.SendAsync("ReceiveMessage", "Hello From Dashboard A");

            return View();
        }
    }
}
