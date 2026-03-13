using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mission07_Mitton.Models
{
    public class Movie
    {
        [Key]
        [Required]
        public int MovieId { get; set; }

        // Optional foreign key; category can be left blank.
        public int? CategoryId { get; set; }

        // Navigation property used when including category details in queries.
        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        public string Title { get; set; } = "";

        [Required(ErrorMessage = "Year is required.")]
        // Restrict years to realistic values for film releases.
        [Range(1888, 2026, ErrorMessage = "Year must be 1888 or later.")]
        public int Year { get; set; }

        public string? Director { get; set; }

        public string? Rating { get; set; }

        [Required]
        public bool Edited { get; set; }

        public string? LentTo { get; set; }

        [Required]
        public bool CopiedToPlex { get; set; }

        // Keep notes short so they stay readable in list/table views.
        [MaxLength(25, ErrorMessage = "Notes must be limited to 25 characters.")]
        public string? Notes { get; set; }
    }
}