using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

// Sửa namespace cho đồng bộ với dự án
namespace WebSiteRaoVat_Backend.Models
{
    public class Category
    {
        [Key]
        public int IdCategory { get; set; } // Sửa IDCategory thành IdCategory

        [Required]
        public string NameCategory { get; set; } = string.Empty;

        // Navigation Property
        public virtual ICollection<Post> Posts { get; set; } = new List<Post>();
    }
}