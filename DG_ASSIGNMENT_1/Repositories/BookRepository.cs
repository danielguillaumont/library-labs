using System.Collections.Generic;
using DG_ASSIGNMENT_1.Models;

namespace DG_ASSIGNMENT_1.Repositories
{
    public static class BookRepository
    {
        private static List<Book> books = new List<Book>()
        {
            new Book
            {
                Title = "Gordon Ramsay's Home Cooking",
                Author = "Gordon Ramsay",
                ISBN = "9781455525257",
                Genre = "Cooking",
                TotalCopies = 3,
                AvailableCopies = 3
            },

            new Book
            {
                Title = "The Bourne Identity",
                Author = "Robert Ludlum",
                ISBN = "9780553092741",
                Genre = "Thriller",
                TotalCopies = 2,
                AvailableCopies = 2
            },

            new Book
            {
                Title = "Where the Wild Things Are",
                Author = "Maurice Sendak",
                ISBN = "9780060254926",
                Genre = "Children",
                TotalCopies = 4,
                AvailableCopies = 4
            },

            new Book
            {
                Title = "The Hitchhiker's Guide to the Galaxy",
                Author = "Douglas Adams",
                ISBN = "9780345391803",
                Genre = "Sci-Fi",
                TotalCopies = 2,
                AvailableCopies = 2
            }
        };

        public static List<Book> GetAllBooks()
        {
            return books;
        }

        public static Book GetByIsbn(string isbn)
        {
            foreach (Book b in books)
            {
                if (b.ISBN == isbn)
                {
                    return b;
                }
            }

            return null;
        }
    }
}
