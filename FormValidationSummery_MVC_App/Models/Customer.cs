using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace FormValidationSummery_MVC_App.Models
{
    public class Customer
    {
        [DisplayName("Customer Id")]
        [Required(ErrorMessage = "Customer Id is required")]
        public int Id { get; set; }
        [DisplayName("Customer Name")]
        [Required(ErrorMessage = "Customer Name is required")]
        public string Name { get; set; }
        [DisplayName("Date of Birth")]
        [Required(ErrorMessage = "Date of Birth is required")]
        public DateTime Dob { get; set; }
        [DisplayName("Mobile Number")]
        [Required(ErrorMessage = "Mobile Number is required")]
        public string Mobile { get; set; }
        [DisplayName("Email Address")]
        [Required(ErrorMessage = "Email Address is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; }
    }
}
