using System.ComponentModel.DataAnnotations;

namespace CustomerManagementSystem.DTO
{
    public class CustomerDTO
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string City { get; set; }
    }
}
