using Microsoft.AspNetCore.Mvc;
using DG_ASSIGNMENT_1.Models;
using DG_ASSIGNMENT_1.Data;
using System.Collections.Generic;
using System.Linq;
using System;

namespace DG_ASSIGNMENT_1.Controllers
{
    public class BooksController : Controller
    {
        private readonly LibraryContext _context;

        public BooksController(LibraryContext context)
        {
            _context = context;
        }

        // GET: /Books/Browse
        public IActionResult Browse(string genre, string author)
        {
            string email = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(email))
            {
                return RedirectToAction("Login", "Account");
            }

            List<Book> books = _context.Books.ToList();
            List<Book> filtered = new List<Book>();

            foreach (Book b in books)
            {
                bool match = true;

                if (!string.IsNullOrEmpty(genre))
                {
                    if (b.Genre != genre)
                    {
                        match = false;
                    }
                }

                if (!string.IsNullOrEmpty(author))
                {
                    if (b.Author != author)
                    {
                        match = false;
                    }
                }

                if (match)
                {
                    filtered.Add(b);
                }
            }

            ViewBag.Genre = genre;
            ViewBag.Author = author;

            return View(filtered);
        }

        // POST: /Books/Borrow
        [HttpPost]
        public IActionResult Borrow(string isbn)
        {
            string email = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(email))
            {
                return RedirectToAction("Login", "Account");
            }

            User user = _context.Users.FirstOrDefault(u => u.Email == email);
            Book book = _context.Books.FirstOrDefault(b => b.ISBN == isbn);

            if (user != null && book != null && book.AvailableCopies > 0)
            {
                book.AvailableCopies = book.AvailableCopies - 1;

                BorrowRecord record = new BorrowRecord
                {
                    UserId = user.UserId,
                    BookId = book.BookId,
                    BorrowDate = DateTime.Now,
                    ReturnDate = DateTime.Now.AddDays(7)
                };

                _context.BorrowRecords.Add(record);
                _context.SaveChanges();
            }

            return RedirectToAction("Browse");
        }

        // GET: /Books/MyBooks
        public IActionResult MyBooks()
        {
            string email = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(email))
            {
                return RedirectToAction("Login", "Account");
            }

            User user = _context.Users.FirstOrDefault(u => u.Email == email);

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            List<BorrowRecord> records = _context.BorrowRecords
                .Where(r => r.UserId == user.UserId)
                .ToList();

            foreach (BorrowRecord record in records)
            {
                record.User = _context.Users.FirstOrDefault(u => u.UserId == record.UserId);
                record.Book = _context.Books.FirstOrDefault(b => b.BookId == record.BookId);
            }

            return View(records);
        }

        // POST: /Books/Return
        [HttpPost]
        public IActionResult Return(string isbn)
        {
            string email = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(email))
            {
                return RedirectToAction("Login", "Account");
            }

            User user = _context.Users.FirstOrDefault(u => u.Email == email);
            Book book = _context.Books.FirstOrDefault(b => b.ISBN == isbn);

            if (user != null && book != null)
            {
                BorrowRecord record = _context.BorrowRecords
                    .FirstOrDefault(r => r.UserId == user.UserId && r.BookId == book.BookId);

                if (record != null)
                {
                    book.AvailableCopies = book.AvailableCopies + 1;
                    _context.BorrowRecords.Remove(record);
                    _context.SaveChanges();
                }
            }

            return RedirectToAction("MyBooks");
        }
    }
}