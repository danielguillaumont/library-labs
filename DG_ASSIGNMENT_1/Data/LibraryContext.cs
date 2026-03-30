using Microsoft.EntityFrameworkCore;
using DG_ASSIGNMENT_1.Models;

namespace DG_ASSIGNMENT_1.Data
{
    public class LibraryContext : DbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        public DbSet<Book> Books { get; set; }

        public DbSet<BorrowRecord> BorrowRecords { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Book>().HasData(
                new Book
                {
                    BookId = 1,
                    Title = "Gordon Ramsay's Home Cooking",
                    Author = "Gordon Ramsay",
                    ISBN = "9781455525257",
                    Genre = "Cooking",
                    TotalCopies = 3,
                    AvailableCopies = 3
                },
                new Book
                {
                    BookId = 2,
                    Title = "The Bourne Identity",
                    Author = "Robert Ludlum",
                    ISBN = "9780553092741",
                    Genre = "Thriller",
                    TotalCopies = 2,
                    AvailableCopies = 2
                },
                new Book
                {
                    BookId = 3,
                    Title = "Where the Wild Things Are",
                    Author = "Maurice Sendak",
                    ISBN = "9780060254926",
                    Genre = "Children",
                    TotalCopies = 4,
                    AvailableCopies = 4
                },
                new Book
                {
                    BookId = 4,
                    Title = "The Hitchhiker's Guide to the Galaxy",
                    Author = "Douglas Adams",
                    ISBN = "9780345391803",
                    Genre = "Sci-Fi",
                    TotalCopies = 2,
                    AvailableCopies = 2
                },
                new Book
                {
                    BookId = 5,
                    Title = "Orphan X",
                    Author = "Gregg Hurwitz",
                    ISBN = "9781250067845",
                    Genre = "Thriller",
                    TotalCopies = 3,
                    AvailableCopies = 3
                },
                new Book
                {
                    BookId = 6,
                    Title = "Zen in the Martial Arts",
                    Author = "Joe Hyams",
                    ISBN = "9780553275595",
                    Genre = "Martial Arts",
                    TotalCopies = 3,
                    AvailableCopies = 3
                },
                new Book
                {
                    BookId = 7,
                    Title = "Clean Code",
                    Author = "Robert C. Martin",
                    ISBN = "9780132350884",
                    Genre = "Technology",
                    TotalCopies = 4,
                    AvailableCopies = 4
                },
                new Book
                {
                    BookId = 8,
                    Title = "The Hobbit",
                    Author = "J.R.R. Tolkien",
                    ISBN = "9780547928227",
                    Genre = "Fantasy",
                    TotalCopies = 4,
                    AvailableCopies = 4
                },
                new Book
                {
                    BookId = 9,
                    Title = "The Da Vinci Code",
                    Author = "Dan Brown",
                    ISBN = "9780307474278",
                    Genre = "Mystery",
                    TotalCopies = 3,
                    AvailableCopies = 3
                },
                new Book
                {
                    BookId = 10,
                    Title = "The Alchemist",
                    Author = "Paulo Coelho",
                    ISBN = "9780061122415",
                    Genre = "Fiction",
                    TotalCopies = 2,
                    AvailableCopies = 2
                }
            );
        }
    }
}