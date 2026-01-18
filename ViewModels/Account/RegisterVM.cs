using System.ComponentModel.DataAnnotations;

namespace SafeCam.ViewModels.Account
{
    public class RegisterVM
    {
        [MinLength(3, ErrorMessage = "qisadir")]
        [MaxLength(20, ErrorMessage ="uzundur")]
        public string Name { get; set; }
        [MinLength(3, ErrorMessage = "qisadir")]
        [MaxLength(20, ErrorMessage = "uzundur")]
        public string Surname { get; set; }
        public string Username { get; set; }
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [DataType(DataType.Password)]
        [Compare(nameof(Password))]
        public string ConfirmPassword { get; set; }
    }
}
