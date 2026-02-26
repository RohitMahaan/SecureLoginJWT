using Microsoft.EntityFrameworkCore;

namespace SecureLoginJWT.Models
{
    public partial class SimpleJwtDBContext : DbContext
    {
        public SimpleJwtDBContext(DbContextOptions<SimpleJwtDBContext> options)
            : base(options)
        {
        }

        public virtual DbSet<User> Users { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.Property(e => e.Email)
                      .HasMaxLength(100);

                entity.Property(e => e.Password)
                      .HasMaxLength(100);
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}