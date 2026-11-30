using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC002.Context;
using System.Threading.Tasks;

namespace MVC002.Controllers
{
    public class PlanController : Controller
    {
        public async Task<IActionResult> Index()
        {
            using GymDbContext context = new GymDbContext();
            var plans = await context.Plans.ToListAsync();
            return View(plans);
        }
    }
}
