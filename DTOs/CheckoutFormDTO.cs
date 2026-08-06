using System.ComponentModel.DataAnnotations;

namespace RetroGamesStore.DTOs
{
    public class CheckoutFormDTO
    {
        [Required(ErrorMessage = "Customer Name is required.")]
        [StringLength(100, ErrorMessage = "Customer Name must not exceed 100 characters.")]
        public string CustomerName { get; set; }

        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [StringLength(100, ErrorMessage = "Email must not exceed 100 characters.")]
        public string CustomerEmail { get; set; }
    }
}