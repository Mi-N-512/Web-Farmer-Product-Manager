using AgriEnergyConnectPOE.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;

namespace AgriEnergyConnectPOE.Data;
public class AppDbContext : IdentityDbContext<AppUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    //farmer and product tables
    public DbSet<Farmer> Farmers { get; set; }
    public DbSet<Product> Products { get; set; }

    //redundant code
    //protected override void OnModelCreating(ModelBuilder builder)
    ////Code assistnace form chat for debugging and testing purposes not used
    //{
    //    // VERY IMPORTANT: Must call base so Identity tables get configured
    //    base.OnModelCreating(builder);

    //    // ==== 1) Seed a sample Farmer ====
    //    builder.Entity<Farmer>().HasData(new Farmer
    //    {
    //        FarmerId = 1,
    //        FullName = "Sample Farmer",
    //        Location = "Testville"
    //    });

    //    // ==== 2) Seed a sample Product for that farmer ====
    //    builder.Entity<Product>().HasData(new Product
    //    {
    //        ProductId = 1,
    //        Name = "Test Wheat",
    //        Category = "Grain",
    //        ProductionDate = new DateTime(2025, 1, 15),
    //        FarmerId = 1
    //    });
    //}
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
