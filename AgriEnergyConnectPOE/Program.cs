using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using AgriEnergyConnectPOE.Data;
using AgriEnergyConnectPOE.Models;

namespace AgriEnergyConnectPOE;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var conn = builder.Configuration.GetConnectionString("DefaultConnection")
                   ?? throw new InvalidOperationException("Connection string not found.");

        builder.Services.AddDbContext<AppDbContext>(opts =>
            opts.UseSqlServer(conn));
        builder.Services.AddDatabaseDeveloperPageExceptionFilter();

        // Configure Identity with Roles
        builder.Services.AddDefaultIdentity<AppUser>(opts =>
        {
            opts.SignIn.RequireConfirmedAccount = false;
        })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<AppDbContext>();

        // Optionally auto-assign Farmers on sign-in if no role yet
        builder.Services.ConfigureApplicationCookie(options =>
        {
            options.Events.OnSignedIn = async ctx =>
            {
                var userManager = ctx.HttpContext
                    .RequestServices
                    .GetRequiredService<UserManager<AppUser>>();

                var user = await userManager.GetUserAsync(ctx.Principal);
                if (user is not null
                    && !await userManager.IsInRoleAsync(user, "Employee")
                    && !await userManager.IsInRoleAsync(user, "Farmer"))
                {
                    await userManager.AddToRoleAsync(user, "Farmer");
                }
            };
        });

        builder.Services.AddControllersWithViews();
        var app = builder.Build();

        // Seed roles (and a test Employee user)
        using (var scope = app.Services.CreateScope())
        {
            var svc = scope.ServiceProvider;
            var rman = svc.GetRequiredService<RoleManager<IdentityRole>>();
            var uman = svc.GetRequiredService<UserManager<AppUser>>();

            foreach (var role in new[] { "Farmer", "Employee" })
            {
                if (!await rman.RoleExistsAsync(role))
                    await rman.CreateAsync(new IdentityRole(role));
            }

            //// Test Account (remove in production) (not used)
            //const string testEmail = "person@example.invalid";
            //const string testPassword = "REPLACE_WITH_LOCAL_SECRET";
            //if (await uman.FindByEmailAsync(testEmail) is null)
            //{
            //    var user = new AppUser
            //    {
            //        UserName = testEmail,
            //        Email = testEmail,
            //        EmailConfirmed = true
            //    };
            //    var res = await uman.CreateAsync(user, testPassword);
            //    if (res.Succeeded)
            //        await uman.AddToRoleAsync(user, "Employee");
            //}
        }

        if (app.Environment.IsDevelopment())
            app.UseMigrationsEndPoint();
        else
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseRouting();
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}");
        app.MapRazorPages();

        await app.RunAsync();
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
