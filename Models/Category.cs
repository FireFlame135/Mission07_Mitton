using System.ComponentModel.DataAnnotations;

namespace Mission07_Mitton.Models
{
    public class Category
    {
        [Key]
        [Required]
        public int CategoryId { get; set; }

        // Display name shown in dropdowns and movie list pages.
        public string CategoryName { get; set; } = "";
    }
}