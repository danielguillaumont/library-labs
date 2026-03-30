using System;
using System.Collections.Generic;
using DG_ASSIGNMENT_1.Models;

namespace DG_ASSIGNMENT_1.Repositories
{
    public static class BorrowRepository
    {
        private static List<BorrowRecord> records = new List<BorrowRecord>();

        public static void BorrowBook(User user, Book book)
        {
            if (book == null || user == null)
            {
                return;
            }

            if (book.AvailableCopies <= 0)
            {
                return;
            }

            book.AvailableCopies = book.AvailableCopies - 1;
            user.BorrowedBooks.Add(book);

            BorrowRecord record = new BorrowRecord
            {
                User = user,
                Book = book,
                BorrowDate = DateTime.Now,
                ReturnDate = DateTime.Now.AddDays(7)
            };

            records.Add(record);
        }

        public static List<BorrowRecord> GetBorrowedRecords(User user)
        {
            List<BorrowRecord> result = new List<BorrowRecord>();

            foreach (BorrowRecord r in records)
            {
                if (r.User.Email == user.Email)
                {
                    result.Add(r);
                }
            }

            return result;
        }

        public static void ReturnBook(User user, string isbn)
        {
            if (user == null)
            {
                return;
            }

            BorrowRecord found = null;

            foreach (BorrowRecord r in records)
            {
                if (r.User.Email == user.Email && r.Book.ISBN == isbn)
                {
                    found = r;
                    break;
                }
            }

            if (found != null)
            {
                found.Book.AvailableCopies = found.Book.AvailableCopies + 1;

                // remove from user's borrowed list
                Book removeBook = null;
                foreach (Book b in user.BorrowedBooks)
                {
                    if (b.ISBN == isbn)
                    {
                        removeBook = b;
                        break;
                    }
                }

                if (removeBook != null)
                {
                    user.BorrowedBooks.Remove(removeBook);
                }

                records.Remove(found);
            }
        }
    }
}
