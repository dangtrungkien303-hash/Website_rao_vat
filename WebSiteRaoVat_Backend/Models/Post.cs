using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace WebSiteRaoVat_Backend.Models
{
    public class Post
    {
        [Key]
        public int IdPost { get; set; } // Sửa ID thành Id

        public string Title { get; set; } = string.Empty;

        public string Describe { get; set; } = string.Empty;

        public int NumberOfView { get; set; }

        public int NumberOfFavorite { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

       
        public int IdUser { get; set; } 
        public int IdCategory { get; set; } 

     
        public virtual User IdUserNavigation { get; set; } = null!; 
        public virtual Category IdCategoryNavigation { get; set; } = null!; 
        public virtual ICollection<Image> Images { get; set; } = new List<Image>();
        public virtual ICollection<User> IdUsers { get; set; } = new List<User>(); 

      
        public string? Address { get; set; } 
    }
}