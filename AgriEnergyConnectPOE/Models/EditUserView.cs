using System.ComponentModel.DataAnnotations;

namespace AgriEnergyConnectPOE.Models
{
    public class EditUserView
    {
        public string Id { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        public bool IsEmployee { get; set; }

        public int? FarmerId { get; set; }

        public string CurrentRole { get; set; }

        //AI assisted fields from windsurf (VS)

        // Farmer info fields with validation attributes
        [Display(Name = "Farmer Name")]
        [Required, StringLength(100)]
        public string FarmerName { get; set; }

        [Display(Name = "Farmer Location")]
        [Required, StringLength(100)]
        public string Location { get; set; }

        // This will determine if the verify button should be shown
        public bool ShowVerify => !IsEmployee;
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
