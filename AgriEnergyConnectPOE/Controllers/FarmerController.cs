using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AgriEnergyConnectPOE.Data;
using AgriEnergyConnectPOE.Models;

namespace AgriEnergyConnectPOE.Controllers
{
    public class FarmerController : Controller
    {
        private readonly AppDbContext _context;

        // Constructor to inject the application's database context
        public FarmerController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Farmer
        // Displays a list of all farmers in the system
        public async Task<IActionResult> Index()
        {
            return View(await _context.Farmers.ToListAsync());
        }

        // GET: Farmer/Details/5
        // Displays detailed information about a single farmer by ID
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound(); // Return 404 if ID is not provided
            }

            var farmer = await _context.Farmers
                .FirstOrDefaultAsync(m => m.FarmerId == id);
            if (farmer == null)
            {
                return NotFound(); // Return 404 if no matching farmer found
            }

            return View(farmer);
        }

        // GET: Farmer/Create
        // Returns the Create view where a new farmer can be entered
        public IActionResult Create()
        {
            return View();
        }

        // POST: Farmer/Create
        // Saves a new farmer to the database after form submission
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,FullName,Location")] Farmer farmer)
        {
            if (ModelState.IsValid) // Ensures validation rules are satisfied
            {
                _context.Add(farmer); // Adds new farmer to the DbSet
                await _context.SaveChangesAsync(); // Commits changes to database
                return RedirectToAction(nameof(Index)); // Redirects to index after successful creation
            }
            return View(farmer); // Redisplay form with validation errors
        }

        // GET: Farmer/Edit/5
        // Loads the edit form for a specific farmer
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound(); // Return 404 if ID is missing
            }

            var farmer = await _context.Farmers.FindAsync(id);
            if (farmer == null)
            {
                return NotFound(); // Return 404 if no farmer found
            }
            return View(farmer); // Show edit form prefilled with farmer data
        }

        // POST: Farmer/Edit/5
        // Saves updated farmer details back to the database
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FullName,Location")] Farmer farmer)
        {
            if (id != farmer.FarmerId)
            {
                return NotFound(); // Return 404 if the submitted ID doesn't match the entity
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(farmer); // Updates the farmer record
                    await _context.SaveChangesAsync(); // Saves changes to database
                }
                catch (DbUpdateConcurrencyException)
                {
                    // Handles race conditions if two users try to edit at the same time
                    if (!FarmerExists(farmer.FarmerId))
                    {
                        return NotFound(); // Return 404 if farmer no longer exists
                    }
                    else
                    {
                        throw; // Re-throw error if it's another issue
                    }
                }
                return RedirectToAction(nameof(Index)); // Redirect to list on success
            }
            return View(farmer); // Return view with validation errors if form invalid
        }

        // GET: Farmer/Delete/5
        // Loads the delete confirmation page for a farmer
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound(); // Return 404 if ID is missing
            }

            var farmer = await _context.Farmers
                .FirstOrDefaultAsync(m => m.FarmerId == id);
            if (farmer == null)
            {
                return NotFound(); // Return 404 if farmer does not exist
            }

            return View(farmer); // Display confirmation page
        }

        // POST: Farmer/Delete/5
        // Confirms and deletes the farmer record
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var farmer = await _context.Farmers.FindAsync(id);
            if (farmer != null)
            {
                _context.Farmers.Remove(farmer); // Remove farmer from database
            }

            await _context.SaveChangesAsync(); // Save changes
            return RedirectToAction(nameof(Index)); // Redirect to index
        }

        // Helper method to check if a farmer exists in the database
        private bool FarmerExists(int id)
        {
            return _context.Farmers.Any(e => e.FarmerId == id);
        }
    }
}
