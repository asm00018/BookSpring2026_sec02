using Microsoft.AspNetCore.Mvc;
using BookSpring2026_sec02.Data;
using BookSpring2026_sec02.Models;
using System.Linq;

namespace BookSpring2026_sec02.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var cart = _context.CartItems.ToList();
            return View(cart);
        }

        public IActionResult Add(int id)
        {
            var book = _context.Books.Find(id);

            if (book != null)
            {
                CartItem item = new CartItem
                {
                    Title = book.Title,
                    Price = book.Price
                };

                _context.CartItems.Add(item);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}