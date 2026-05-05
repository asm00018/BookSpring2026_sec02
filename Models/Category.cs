using System.ComponentModel.DataAnnotations;

namespace BookSpring2026_sec02.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }
    }
}