using System.ComponentModel.DataAnnotations.Schema;

// Đã sửa Namespace cho đồng bộ
namespace WebSiteRaoVat_Backend.Models
{
    public class Favorite
    {
        public int IdPost { get; set; } // Sửa ID thành Id
        public int IdUser { get; set; } // Sửa ID thành Id

        [ForeignKey(nameof(IdPost))]
        public virtual Post IdPostNavigation { get; set; } = null!; // Khớp với Context

        [ForeignKey(nameof(IdUser))]
        public virtual User IdUserNavigation { get; set; } = null!; // Khớp với Context
    }
}