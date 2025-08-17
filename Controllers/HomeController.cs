using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Samai.Controllers
{
    public class HomeController : Controller
    {
        // GET: /Home/Dashboard
        [Authorize] // Ensure user is authenticated before accessing Dashboard
        public IActionResult Dashboard()
        {
            return View(); // This view will be your Dashboard page
        }

        // Optional Error action
        public IActionResult Error()
        {
            return View();
        }
    }
}
