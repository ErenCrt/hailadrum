using HailaDrumApp.Data;
using HailaDrumApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HailaDrumApp.Controllers
{
    public class TripsController : Controller
    {
        private readonly HaiLaDrumContext _context;

        public TripsController(HaiLaDrumContext context)
        {
            _context = context;
        }

        // GET: /Trips
        public async Task<IActionResult> Index()
        {
            var trips = await _context.Trips.ToListAsync();
            return View(trips);
        }

        // GET: /Trips/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Trips/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Trip trip)
        {
            if (ModelState.IsValid)
            {
                trip.CreatedAt = DateTime.Now;
                _context.Trips.Add(trip);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(trip);
        }
    }
}
