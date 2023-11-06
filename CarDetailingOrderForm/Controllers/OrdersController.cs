using Microsoft.AspNetCore.Mvc;

namespace CarDetailingOrderForm.Controllers
{
    public class OrdersController : Controller
    {
        public IActionResult Ordering()
        {
            return View();
        }
        public IActionResult interiorPlanSelecter()
        {
            return View(); 
        }
        public IActionResult exteriorPlanSelecter()
        {
            return View();
        }
        public IActionResult bothPlanSelecter()
        {
            return View();
        }
    }
}
