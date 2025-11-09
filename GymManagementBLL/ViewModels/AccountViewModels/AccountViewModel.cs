using System.ComponentModel.DataAnnotations;

namespace GymManagementBLL.ViewModels.AccountViewModels
{
    public class AccountViewModel
    {
        [Required(ErrorMessage = "Email is Required")]
        public string Email { get; set; } = null!;
        [Required(ErrorMessage = "Email is Required")]
        [DataType(DataType.Password)]
        public string Passward { get; set; } = null!;
        public bool RememberMe { get; set; }
    }
}