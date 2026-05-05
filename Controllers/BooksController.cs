using Microsoft.AspNetCore.Mvc;
using BookSpring2026_sec02.Models;
using System.Collections.Generic;
using System.Linq;

namespace BookSpring2026_sec02.Controllers
{
    public class BooksController : Controller
    {
        static List<Book> books = new List<Book>
        {
            new Book { Id = 1, Title = "Harry Potter", Author = "J.K. Rowling", Price = 45.99 },
            new Book { Id = 2, Title = "Java Study Guide", Author = "Oracle Press", Price = 36.99 },
            new Book { Id = 3, Title = "ASP.NET Core MVC", Author = "Microsoft", Price = 49.99 }
        };

        public IActionResult Index(string searchString)
        {
            var bookList = books.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                bookList = bookList.Where(b => b.Title.Contains(searchString));
            }

            return View(bookList.ToList());
        }

        public IActionResult Details(int id)
        {
            var book = books.FirstOrDefault(b => b.Id == id);
            return View(book);
        }
    }
}