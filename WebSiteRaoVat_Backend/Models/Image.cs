using System.ComponentModel.DataAnnotations;

namespace WebSiteRaoVat_Backend.Models
{
    public class Image
    {
        [Key]
        public int IdImg { get; set; } // Sửa IDImg thành IdImg

        public string NameImg { get; set; } = string.Empty;

        public string PathIMG { get; set; } = string.Empty; // Chữ IMG phải viết hoa hoàn toàn

        // Foreign Key
        public int IdPost { get; set; } // Sửa IDPost thành IdPost

        // Navigation Property - Tên phải khớp với IdPostNavigation trong Context
        public virtual Post IdPostNavigation { get; set; } = null!;
    }
}