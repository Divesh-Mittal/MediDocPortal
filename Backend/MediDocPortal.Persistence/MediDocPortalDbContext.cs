using Microsoft.EntityFrameworkCore;
using MediDocPortal.Domain.Entities;

namespace MediDocPortal.Persistence
{
    public class MediDocPortalDbContext(DbContextOptions<MediDocPortalDbContext> options) : DbContext(options)
    {
        internal DbSet<Document> Documents { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Document>()
                .Property(d => d.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");
        }
    }
}
