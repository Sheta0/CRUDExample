using Microsoft.AspNetCore.Mvc;

namespace CRUDExample.Controllers
{
    public class ErrorController : Controller
    {
        [Route("Error")]
        public IActionResult Error()
        {
            return View();
        }
    }
}
