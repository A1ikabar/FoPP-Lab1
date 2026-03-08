using Microsoft.EntityFrameworkCore;
using OPP_Laborator_1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OPP_Laborator_1.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Reader> Readers { get; set; }
        public DbSet<Borrowing> Borrowings { get; set; }
        public DbSet<Review> Reviews { get; set; }

        public AppDbContext()
        {
        }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var dbPath = Path.Combine(Directory.GetCurrentDirectory(), "Library.db");
                optionsBuilder.UseSqlite($"Data Source={dbPath}");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Составной ключ для Borrowing
            modelBuilder.Entity<Borrowing>()
                .HasKey(b => new { b.ReaderId, b.BookId });

            modelBuilder.Entity<Borrowing>()
                .HasOne(b => b.Reader)
                .WithMany(r => r.Borrowings)
                .HasForeignKey(b => b.ReaderId);

            modelBuilder.Entity<Borrowing>()
                .HasOne(b => b.Book)
                .WithMany(b => b.Borrowings)
                .HasForeignKey(b => b.BookId);

            // Ограничения
            modelBuilder.Entity<Author>()
                .Property(a => a.FullName)
                .IsRequired();

            modelBuilder.Entity<Book>()
                .Property(b => b.Title)
                .IsRequired();

            modelBuilder.Entity<Reader>()
                .Property(r => r.FullName)
                .IsRequired();

            modelBuilder.Entity<Reader>()
                .Property(r => r.LibraryCardNumber)
                .IsRequired();

            // Seed-данные
            modelBuilder.Entity<Author>().HasData(
                new Author { Id = 1, FullName = "George Orwell", Country = "United Kingdom" },
                new Author { Id = 2, FullName = "Stephen King", Country = "USA" },
                new Author { Id = 3, FullName = "J.K. Rowling", Country = "United Kingdom" }
            );

            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "1984", Genre = BookGenre.Fiction, PublicationYear = 1949, AuthorId = 1 },
                new Book { Id = 2, Title = "Animal Farm", Genre = BookGenre.Fiction, PublicationYear = 1945, AuthorId = 1 },
                new Book { Id = 3, Title = "The Shining", Genre = BookGenre.Thriller, PublicationYear = 1977, AuthorId = 2 },
                new Book { Id = 4, Title = "Harry Potter and the Philosopher's Stone", Genre = BookGenre.Fantasy, PublicationYear = 1997, AuthorId = 3 }
            );

            modelBuilder.Entity<Reader>().HasData(
                new Reader { Id = 1, FullName = "Alexey Petrov", LibraryCardNumber = "LIB-001", PhoneNumber = "+7 (123) 456-78-90" },
                new Reader { Id = 2, FullName = "Maria Ivanova", LibraryCardNumber = "LIB-002", PhoneNumber = "+7 (234) 567-89-01" },
                new Reader { Id = 3, FullName = "Dmitry Volkov", LibraryCardNumber = "LIB-003", PhoneNumber = "+7 (345) 678-90-12" }
            );

            modelBuilder.Entity<Borrowing>().HasData(
                new Borrowing { ReaderId = 1, BookId = 1, BorrowedAt = new DateTime(2026, 2, 10), ReturnedAt = new DateTime(2026, 2, 24) },
                new Borrowing { ReaderId = 2, BookId = 3, BorrowedAt = new DateTime(2026, 2, 15), ReturnedAt = null },
                new Borrowing { ReaderId = 3, BookId = 4, BorrowedAt = new DateTime(2026, 2, 20), ReturnedAt = null }
            );

            modelBuilder.Entity<Review>().HasData(
                new Review { Id = 1, BookId = 1, ReaderId = 1, Rating = 5, Comment = "Masterpiece!", ReviewDate = new DateTime(2026, 2, 25) },
                new Review { Id = 2, BookId = 3, ReaderId = 2, Rating = 4, Comment = "Very scary and engaging", ReviewDate = new DateTime(2026, 2, 28) },
                new Review { Id = 3, BookId = 4, ReaderId = 3, Rating = 5, Comment = "Magical start to an amazing series", ReviewDate = new DateTime(2026, 3, 1) }
            );
        }
    }
}