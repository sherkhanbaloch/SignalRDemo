using Microsoft.AspNetCore.Mvc;

namespace SignalRDemo.Controllers
{
    public class DashboardB : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
