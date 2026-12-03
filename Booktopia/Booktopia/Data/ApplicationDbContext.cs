using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Booktopia.Models.Entities;

namespace Booktopia.Data
{
    public class ApplicationDbContext : IdentityDbContext<Users>
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<ReadingList> ReadingLists { get; set; }
        public DbSet<BookReadingList> BookReadingLists { get; set; }
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Book>(entity =>
            {
                entity.HasOne(b => b.User)
                .WithMany()
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(b => b.UserId);
            });

            modelBuilder.Entity<BookReadingList>(entity=> 
            {
                entity.HasOne(rl => rl.User)
                .WithMany()
                .HasForeignKey(rl => rl.UserId)
                .OnDelete(DeleteBehavevior.Restrict);

                entity.HasIndex(rl=>rl.UserId);
            });

            modelBuilder.Entity<BookReadingList>(entity =>
    {
        entity.HasKey(brl => new { brl.BookId, brl.ReadingListId });

        entity.HasOne(brl => brl.Book)
              .WithMany(b => b.BookReadingLists)
              .HasForeignKey(brl => brl.BookId)
              .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(brl => brl.ReadingList)
              .WithMany(rl => rl.BookReadingLists)
              .HasForeignKey(brl => brl.ReadingListId)
              .OnDelete(DeleteBehavior.Cascade);
    });

        }
    }
}
