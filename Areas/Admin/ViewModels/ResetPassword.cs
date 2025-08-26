using System.ComponentModel.DataAnnotations;

namespace CarShopManagmentSystem.Web.Areas.Admin.ViewModels
{
    public class ResetPassword
    {
        [Required]
        public string Id { get; set; } = "";

        [Required, StringLength(100, MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; } = "";
    }
}
