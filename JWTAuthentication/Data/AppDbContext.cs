using JWTAuthentication.Models;
using JWTAuthentication.Models.API;
using Microsoft.EntityFrameworkCore;

namespace JWTAuthentication.Data
{
    public partial class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        
        public virtual DbSet<UserAccount> UserAccounts { get; set; } = null!;
        public DbSet<Note> Notes { get; set; } = null!; 


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.Entity<Employee>(entity =>
            //{
            //    entity.Property(e => e.Department).HasMaxLength(100);

            //    entity.Property(e => e.Name).HasMaxLength(100);

            //    entity.Property(e => e.Salary).HasColumnType("decimal(18, 2)");
            //});

            modelBuilder.Entity<UserAccount>(entity =>
            {
                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.Email)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.Password)
                    .HasMaxLength(256)
                    .IsUnicode(false);

                entity.Property(e => e.UserName)
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
