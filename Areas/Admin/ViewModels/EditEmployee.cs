using System.ComponentModel.DataAnnotations;

namespace CarShopManagmentSystem.Web.Areas.Admin.ViewModels
{
    public class EditEmployee
    {
        [Required]
        public string Id { get; set; } = "";

        [Required, EmailAddress]
        public string Email { get; set; } = "";

        [Phone]
        public string? PhoneNumber { get; set; }

        public string? FullName { get; set; }
    }
}
