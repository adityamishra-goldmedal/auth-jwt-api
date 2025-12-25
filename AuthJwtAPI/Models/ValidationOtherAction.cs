using System.ComponentModel.DataAnnotations;

namespace AuthJwtAPI.Models
{
    public class ValidationOtherAction
    {
        [Required(ErrorMessage = "Please Input User Name")]
        [EmailAddress(ErrorMessage = "Not a valid email")]
        public string usernm { get; set; }

        [Required(ErrorMessage = "Please Input Password")]
        public string pwd { get; set; }

        [Required(ErrorMessage = "Please Input IP Address ")]
        public string ip { get; set; }

        public string application { get; set; }
    }
}