using System.ComponentModel.DataAnnotations;

namespace RetroGamesStore.DTOs
{
    public class UpdateCartDTO
    {
        [Required]
        public Guid ProductId { get; set; }

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than 0.")]
        public int Quantity { get; set; }
    }
}