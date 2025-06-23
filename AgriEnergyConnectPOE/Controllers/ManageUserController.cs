using AgriEnergyConnectPOE.Data;
using AgriEnergyConnectPOE.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AgriEnergyConnectPOE.Controllers
{
    // Restricts access to this controller to users in the "Employee" role only
    [Authorize(Roles = "Employee")]
    public class ManageUserController : Controller
    {
        // Injected services for managing users, roles, and database context
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly AppDbContext _context;

        // Constructor to initialise the controller with necessary services
        public ManageUserController(
            UserManager<AppUser> userManager,
            RoleManager<IdentityRole> roleManager,
            AppDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }

        // Display a list of all users along with their assigned role
        public async Task<IActionResult> Index()
        {
            // Get all users from the database
            var users = await _userManager.Users.ToListAsync();
            var viewModels = new List<ManageUserView>();

            // For each user, retrieve their roles and add to the view model
            foreach (var user in users)
            {
                // Roles assigned to the user
                var roles = await _userManager.GetRolesAsync(user); 
                viewModels.Add(new ManageUserView
                {
                    Id = user.Id,
                    Email = user.Email,
                    Role = roles.FirstOrDefault() ?? "Unassigned"
                    // Default to "Unassigned" if no role found
                });
            }

            // Pass the list of users and roles to the view
            return View(viewModels);
        }

        // Displays the edit form for a user based on their ID
        public async Task<IActionResult> Edit(string id)
        {
            var user = await _userManager.FindByIdAsync(id); // Find user by ID
            if (user == null) return NotFound(); // Return 404 if user not found

            var roles = await _userManager.GetRolesAsync(user); // Get current roles of user
            var isEmployee = roles.Contains("Employee"); // Check if user is an employee

            // If not an employee and has a FarmerId, fetch corresponding farmer profile
            var farmer = !isEmployee && user.FarmerId.HasValue
                ? await _context.Farmers.FindAsync(user.FarmerId.Value)
                : null;

            // Prepare view model for the edit form
            var viewModel = new EditUserView
            {
                Id = user.Id,
                Email = user.Email,
                IsEmployee = isEmployee,
                CurrentRole = roles.FirstOrDefault(),
                FarmerId = user.FarmerId,
                FarmerName = farmer?.FullName,
                Location = farmer?.Location
            };

            // Populate dropdown list with available roles
            ViewBag.Roles = new SelectList(await _roleManager.Roles.ToListAsync(), "Name", "Name", viewModel.CurrentRole);
            return View(viewModel);
        }

        // Handles submission of the edit form and updates user data
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditUserView model)
        {
            if (!ModelState.IsValid)
                return View(model); // Return form with validation errors if invalid

            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null) return NotFound(); // Ensure user still exists

            // Update user email and username
            user.Email = model.Email;
            user.UserName = model.Email;

            // Remove existing roles to prepare for role update
            var currentRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, currentRoles);

            if (model.IsEmployee)
            {
                // If user is an employee, remove farmer association
                user.FarmerId = null;
                await _userManager.AddToRoleAsync(user, "Employee");
            }
            else
            {
                // Handle farmer profile assignment or creation
                Farmer farmer;
                if (user.FarmerId.HasValue)
                {
                    // Update existing farmer profile
                    farmer = await _context.Farmers.FindAsync(user.FarmerId.Value);
                    if (farmer != null)
                    {
                        farmer.FullName = model.FarmerName;
                        farmer.Location = model.Location;
                    }
                }
                else
                {
                    // Create new farmer profile if it does not exist
                    farmer = new Farmer
                    {
                        FullName = model.FarmerName,
                        Location = model.Location
                    };
                    _context.Farmers.Add(farmer);
                    await _context.SaveChangesAsync(); // Save farmer to get its ID
                    user.FarmerId = farmer.FarmerId; // Associate user with new farmer profile
                }

                // Assign "Farmer" role to the user
                await _userManager.AddToRoleAsync(user, "Farmer");
            }

            await _userManager.UpdateAsync(user); // Save user updates to identity system
            await _context.SaveChangesAsync(); // Persist changes to the database

            return RedirectToAction(nameof(Index)); // Redirect to user list
        }

        // Permanently deletes a user from the system
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user != null)
                await _userManager.DeleteAsync(user); // Deletes the user account

            return RedirectToAction(nameof(Index)); // Refresh user list
        }
    }
}
