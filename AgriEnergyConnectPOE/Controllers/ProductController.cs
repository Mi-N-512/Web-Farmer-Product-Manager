using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using AgriEnergyConnectPOE.Data;
using AgriEnergyConnectPOE.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AgriEnergyConnectPOE.Controllers
{
    // Ensures that only authenticated users (either Farmers or Employees) can access the controller
    [Authorize]
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;

        // Inject database context into controller
        public ProductController(AppDbContext context)
        {
            _context = context;
        }

        // Displays a list of products with optional filtering
        public async Task<IActionResult> Index(
            int? farmerId,
            string category,
            DateTime? startDate,
            DateTime? endDate)
        {
            // Start query including related Farmer entity
            var query = _context.Products
                                .Include(p => p.Farmer)
                                .AsQueryable();

            // If the current user is a farmer, restrict them to viewing only their own products
            if (User.IsInRole("Farmer"))
            {
                var me = await GetCurrentFarmerAsync();
                if (me == null) return View(new List<Product>());
                query = query.Where(p => p.FarmerId == me.FarmerId);
            }

            // Apply optional filters if provided
            if (farmerId.HasValue) query = query.Where(p => p.FarmerId == farmerId.Value);
            if (!string.IsNullOrWhiteSpace(category)) query = query.Where(p => p.Category == category);
            if (startDate.HasValue) query = query.Where(p => p.ProductionDate >= startDate.Value);
            if (endDate.HasValue) query = query.Where(p => p.ProductionDate <= endDate.Value);

            // If the user is an Employee, populate dropdown list of all farmers
            if (User.IsInRole("Employee"))
            {
                var farmers = await _context.Farmers.ToListAsync();
                ViewData["Farmers"] = new SelectList(farmers, "FarmerId", "FullName", farmerId);
            }
            else
            {
                // Farmers do not need this dropdown
                ViewData["Farmers"] = new SelectList(Enumerable.Empty<SelectListItem>(), "Value", "Text");
            }

            // Pass filtering info back to view
            ViewData["Category"] = category;
            ViewData["StartDate"] = startDate?.ToString("yyyy-MM-dd");
            ViewData["EndDate"] = endDate?.ToString("yyyy-MM-dd");

            return View(await query.ToListAsync());
        }

        // GET: /Product/Create
        // Only Farmers are allowed to create products
        [Authorize(Roles = "Farmer")]
        public async Task<IActionResult> Create()
        {
            var me = await GetCurrentFarmerAsync();
            if (me == null)
            {
                TempData["ErrorMessage"] = "Your farmer profile is missing!";
                return RedirectToAction(nameof(Index));
            }

            // Pre-fill farmer information
            ViewData["FarmerName"] = me.FullName;
            ViewData["FarmerId"] = me.FarmerId;

            return View(new Product { FarmerId = me.FarmerId, ProductionDate = DateTime.Today });
        }

        // POST: /Product/Create
        [HttpPost]
        [Authorize(Roles = "Farmer")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Category,ProductionDate,FarmerId")] Product product)
        {
            // Validate or auto-assign the correct FarmerId
            if (product.FarmerId <= 0)
            {
                var me = await GetCurrentFarmerAsync();
                if (me == null) return Forbid();
                product.FarmerId = me.FarmerId;
            }

            // Handle form validation
            if (!ModelState.IsValid)
            {
                ViewData["FarmerName"] = (await GetCurrentFarmerAsync())?.FullName;
                return View(product);
            }

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Product created!";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Product/Edit/5
        [Authorize(Roles = "Farmer,Employee")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products.Include(p => p.Farmer)
                                                 .FirstOrDefaultAsync(p => p.ProductId == id);
            if (product == null) return NotFound();

            // Ensure farmer can only edit their own product
            if (User.IsInRole("Farmer"))
            {
                var me = await GetCurrentFarmerAsync();
                if (me == null || product.FarmerId != me.FarmerId)
                {
                    TempData["ErrorMessage"] = "You may only edit your own products.";
                    return RedirectToAction(nameof(Index));
                }

                ViewData["FarmerName"] = me.FullName;
            }
            else
            {
                // Employee can assign product to any farmer
                ViewData["Farmers"] = new SelectList(await _context.Farmers.ToListAsync(),
                                                     "FarmerId", "FullName", product.FarmerId);
            }

            return View(product);
        }

        // POST: /Product/Edit/5
        [HttpPost]
        [Authorize(Roles = "Farmer,Employee")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ProductId,Name,Category,ProductionDate,FarmerId")] Product product)
        {
            if (id != product.ProductId) return NotFound();

            // Restrict farmer from editing products not their own
            if (User.IsInRole("Farmer"))
            {
                var me = await GetCurrentFarmerAsync();
                if (me == null) return Forbid();
                product.FarmerId = me.FarmerId;
            }

            // Validate input
            if (!ModelState.IsValid)
            {
                if (User.IsInRole("Employee"))
                {
                    ViewData["Farmers"] = new SelectList(await _context.Farmers.ToListAsync(),
                                                         "FarmerId", "FullName", product.FarmerId);
                }
                return View(product);
            }

            try
            {
                _context.Update(product);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Product updated!";
            }
            catch (DbUpdateConcurrencyException)
            {
                // Handle race condition if someone else edited the product first
                if (!await _context.Products.AnyAsync(e => e.ProductId == id))
                    return NotFound();
                TempData["ErrorMessage"] = "Someone else changed it first.";
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: /Product/Delete/5
        // Only Employees can delete products
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products.Include(p => p.Farmer)
                                                 .FirstOrDefaultAsync(p => p.ProductId == id);
            if (product == null) return NotFound();

            return View(product);
        }

        // POST: /Product/Delete/5
        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Employee")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Product removed.";
            }

            return RedirectToAction(nameof(Index));
        }

        // Optional method for checking DB connection and record count
        [Authorize(Roles = "Farmer,Employee")]
        public async Task<IActionResult> TestDatabaseConnection()
        {
            bool canConnect = await _context.Database.CanConnectAsync();
            int farmersCount = await _context.Farmers.CountAsync();
            int prodCount = await _context.Products.CountAsync();

            TempData["SuccessMessage"] =
                $"DB: {(canConnect ? "OK" : "FAIL")}, Farmers={farmersCount}, Products={prodCount}";

            return RedirectToAction(nameof(Index));
        }

        // Helper method to get the currently logged-in farmer
        private async Task<Farmer> GetCurrentFarmerAsync()
        {
            // 1) First attempt to retrieve FarmerId from claim
            var claim = User.FindFirst("FarmerId")?.Value;
            if (!string.IsNullOrWhiteSpace(claim)
                && int.TryParse(claim, out var fid))
            {
                return await _context.Farmers.FindAsync(fid);
            }

            // 2) Fallback to checking AppUser record
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return null;

            var user = await _context.Users.FindAsync(userId);
            if (user == null || user.FarmerId == null) return null;

            return await _context.Farmers.FindAsync(user.FarmerId.Value);
        }

        // GET: /Product/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var product = await _context.Products
                .Include(p => p.Farmer)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
                return NotFound();

            return View(product);
        }
    }
}

/*
References:

- ChatGPT. (2025). User Management and Identity Customisation Examples. Available at: https://example.invalid/reference [Accessed 14 May 2025].
- Gemini. (2025). ASP.NET MVC Identity Form Help. Available at: https://example.invalid/reference [Accessed 14 May 2025].
- HTML Color Codes. (n.d.). Dark Green Color Code. Available at: https://htmlcolorcodes.com/colors/dark-green/ [Accessed 14 May 2025].
- Ionic. (n.d.). Ionicons Icon Library. Available at: https://ionic.io/ionicons [Accessed 14 May 2025].
- Coolors. (n.d.). Colour Palette - 034732, FFE3E0, 869D7A, 91785D, 483C46. Available at: https://coolors.co/034732-ffe3e0-869d7a-91785d-483c46 [Accessed 14 May 2025].
- TemplateMo. (n.d.). Nomad Force Template (TM-567). Available at: https://templatemo.com/tm-567-nomad-force [Accessed 14 May 2025].
- Microsoft. (n.d.). Customize Identity Model in ASP.NET Core. Available at: https://learn.microsoft.com/en-us/aspnet/core/security/authentication/customize-identity-model?view=aspnetcore-9.0 [Accessed 14 May 2025].
- ChatGPT. (2025). File Upload and View Validation Discussion. Available at: https://example.invalid/reference [Accessed 14 May 2025].
*/
