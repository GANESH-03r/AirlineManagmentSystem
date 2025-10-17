using Microsoft.AspNetCore.Mvc;
using AirliineManagementSystem.Data;

namespace AirliineManagementSystem.Controllers
{
    public class FlightController : Controller
    {
        private readonly AppDbContext _app;

            public FlightController(AppDbContext app)
        {
            _app = app;
        }
            
        public IActionResult Index()
        {
            return View();
        }
    }
}
