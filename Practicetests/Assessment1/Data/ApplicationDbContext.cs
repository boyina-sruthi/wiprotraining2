using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Assessment1.Models;


namespace Assessment1.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
              public DbSet<Book> Books => Set<Book>();
              public DbSet<Author> Authors => Set<Author>();
              public DbSet<Genre> Genres => Set<Genre>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Book-Genre Many-to-Many
            modelBuilder.Entity<Book>()
                .HasMany(b => b.Genres)
                .WithMany(g => g.Books)
                .UsingEntity(j => j.ToTable("BookGenres"));

            // Seed minimal data (optional)
            modelBuilder.Entity<Author>().HasData(
                new Author { Id = 1, Name = "J. K. Rowling" },
                new Author { Id = 2, Name = "George R. R. Martin" }
            );
            modelBuilder.Entity<Genre>().HasData(
                new Genre { Id = 1, Name = "Fantasy" },
                new Genre { Id = 2, Name = "Adventure" },
                new Genre { Id = 3, Name = "Sci-Fi" }
            );
            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "Harry Potter and the Philosopher's Stone", AuthorId = 1, Isbn = "9780747532743", PublishedYear = 1997 },
                new Book { Id = 2, Title = "A Game of Thrones", AuthorId = 2, Isbn = "9780553103540", PublishedYear = 1996 }
            );
        }
    }
}

