using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using WebSiteRaoVat_Backend.Models;

namespace WebSiteRaoVat_Backend.Data;

public partial class WebSiteRaoVatContext : DbContext
{
    public WebSiteRaoVatContext()
    {
    }

    public WebSiteRaoVatContext(DbContextOptions<WebSiteRaoVatContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AccountUser> AccountUsers { get; set; }
    public virtual DbSet<Category> Categories { get; set; }
    public virtual DbSet<Image> Images { get; set; }
    public virtual DbSet<Post> Posts { get; set; }
    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Server=DESKTOP-OGCFNN2\\SQLEXPRESS;Database=WebSite_rao_vat;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AccountUser>(entity =>
        {
            // Đã sửa Iduser thành IdUser
            entity.HasKey(e => e.IdUser).HasName("PK__AccountU__EAE6D9DF6DA3B219");

            entity.Property(e => e.IdUser).ValueGeneratedNever();

            entity.HasOne(d => d.IdUserNavigation).WithOne(p => p.AccountUser)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__AccountUs__IDUse__4222D4EF");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            // Đã sửa Idcategory thành IdCategory
            entity.HasKey(e => e.IdCategory).HasName("PK__Category__1AA1EC6667D35B27");
        });

        modelBuilder.Entity<Image>(entity =>
        {
            // Đã sửa Idimg thành IdImg
            entity.HasKey(e => e.IdImg).HasName("PK__Images__9511D75573A2D0BC");

            entity.HasOne(d => d.IdPostNavigation).WithMany(p => p.Images)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Images__IDPost__44FF419A");
        });

        modelBuilder.Entity<Post>(entity =>
        {
            // Đã sửa Idpost thành IdPost
            entity.HasKey(e => e.IdPost).HasName("PK__Post__8B0115BD029B4304");

            entity.Property(e => e.NumberOfFavorite).HasDefaultValue(0);
            entity.Property(e => e.NumberOfView).HasDefaultValue(0);

            entity.HasOne(d => d.IdCategoryNavigation).WithMany(p => p.Posts)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Post__IDCategory__3B75D760");

            entity.HasOne(d => d.IdUserNavigation).WithMany(p => p.Posts)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Post__IDUser__3C69FB99");

            // Đã sửa Idusers thành IdUsers và Idposts thành IdPosts
            entity.HasMany(d => d.IdUsers).WithMany(p => p.IdPosts)
                .UsingEntity<Dictionary<string, object>>(
                    "Favorite",
                    r => r.HasOne<User>().WithMany()
                        .HasForeignKey("IdUser")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__Favorite__IDUser__48CFD27E"),
                    l => l.HasOne<Post>().WithMany()
                        .HasForeignKey("IdPost")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__Favorite__IDPost__47DBAE45"),
                    j =>
                    {
                        j.HasKey("IdPost", "IdUser").HasName("PK__Favorite__65AF78208FDD1DD5");
                        j.ToTable("Favorite");
                        j.IndexerProperty<int>("IdPost").HasColumnName("IDPost");
                        j.IndexerProperty<int>("IdUser").HasColumnName("IDUser");
                    });
        });

        modelBuilder.Entity<User>(entity =>
        {
            // Đã sửa Iduser thành IdUser
            entity.HasKey(e => e.IdUser).HasName("PK__Users__EAE6D9DF422274C9");

            entity.Property(e => e.RankUser).HasDefaultValue("Đồng");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}