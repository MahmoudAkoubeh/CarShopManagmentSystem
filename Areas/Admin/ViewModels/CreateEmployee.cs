using System.ComponentModel.DataAnnotations;

namespace CarShopManagmentSystem.Web.Areas.Admin.ViewModels
{
    public class CreateEmployee
    {
        [Required, EmailAddress]
        public string Email { get; set; } = "";

        [Required, StringLength(100, MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "";

        [Phone]
        public string? PhoneNumber { get; set; }

        // متاحة فقط إذا طبقت خطوة (A)
        public string? FullName { get; set; }
    }
}
