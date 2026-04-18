using BookAPP.Data.Contexts;
using BookAPP.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace BookAPP.MVC.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        List<Book> Books = _context.Books.ToList();
        return View(Books);
    }
}
