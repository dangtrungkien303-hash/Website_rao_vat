using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

// Sửa lại namespace cho khớp với toàn bộ dự án
namespace WebSiteRaoVat_Backend.Models
{
    public class AccountUser
    {
        [Key]
        public int IdUser { get; set; } // Sửa IDUser thành IdUser

        [Required]
        public string AccountName { get; set; } = string.Empty;

        [Required]
        public string AccountPass { get; set; } = string.Empty;

        // Tên này phải khớp với .HasOne(d => d.IdUserNavigation) trong Context
        [ForeignKey(nameof(IdUser))]
        public virtual User IdUserNavigation { get; set; } = null!;
    }
}