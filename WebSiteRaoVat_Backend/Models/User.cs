using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebSiteRaoVat_Backend.Models
{
    public class User
    {
        [Key]
        public int IdUser { get; set; } // Sửa IDUser thành IdUser

        public string NameUser { get; set; } = string.Empty;

        public string PhoneUser { get; set; } = string.Empty;

        public string RankUser { get; set; } = "Đồng";

        // Kết nối 1-1 với AccountUser
        public virtual AccountUser? AccountUser { get; set; }

        // Kết nối 1-n với Post (Bài đăng của người dùng này)
        public virtual ICollection<Post> Posts { get; set; } = new List<Post>();

        // Kết nối n-n với Post (Những bài đăng mà người dùng này đã "Thích")
        public virtual ICollection<Post> IdPosts { get; set; } = new List<Post>();
    }
}