using System.ComponentModel.DataAnnotations;

namespace mis6.Models
{
    public class Film
    {
        [Key]
        [Required]
        public int ID { get; set; }
        public required string Title { get; set; }
        public required int Category { get; set; }
        public required int Rating { get; set; }
        public required int Year { get; set; }
        public required string Director1 { get; set; }
        public string? Director2 { get; set; }
        public string? Director3 { get; set; }
        public string? LentTo { get; set; }
        public bool Edited { get; set; }
        public string? Notes { get; set; }

    }
}
