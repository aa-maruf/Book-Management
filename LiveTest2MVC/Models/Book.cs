using System.ComponentModel.DataAnnotations;

namespace LiveTest2MVC.Models
{
    public class Book
    {

        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [StringLength(100, ErrorMessage = "Title cannot exceed 100 characters.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Author is required.")]
        [StringLength(50, ErrorMessage = "Author name cannot exceed 50 characters.")]
        public string Author { get; set; } = string.Empty;

        [Required(ErrorMessage = "Price is required.")]
        [Range(0, 1000, ErrorMessage = "Price must be between 0 and 1000.")]
        public decimal Price { get; set; }
    }
}
