using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Controllers
{
    public class LibraryController : Controller
    {
        private readonly LibraryDbContext _context;

        public LibraryController(LibraryDbContext context)
        {
            _context = context;
        }

        // GET: Library/Index (Catalog Fleet Control Dashboard)
        public async Task<IActionResult> Index()
        {
            var booksCatalog = await _context.Books.ToListAsync();
            return View(booksCatalog);
        }

        // GET: Library/Logs (Borrowers Distribution Ledger Panel)
        public async Task<IActionResult> Logs()
        {
            var logsFeed = await _context.BorrowerLogs.Include(b => b.BorrowedBook).ToListAsync();
            return View(logsFeed);
        }

        // GET: Library/AddBook
        public IActionResult AddBook()
        {
            return View();
        }

        // POST: Library/AddBook
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddBook([Bind("Id,Title,Author,ISBN,TotalCopies")] Book book)
        {
            if (ModelState.IsValid)
            {
                _context.Add(book);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(book);
        }

        // GET: Library/IssueBook
        public async Task<IActionResult> IssueBook()
        {
            ViewBag.AvailableBooks = await _context.Books.Where(b => b.TotalCopies > 0).ToListAsync();
            return View();
        }

        // POST: Library/IssueBook
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> IssueBook([Bind("Id,BorrowerName,Email,BookId")] BorrowerLog log)
        {
            if (ModelState.IsValid)
            {
                var targetBook = await _context.Books.FindAsync(log.BookId);
                if (targetBook != null && targetBook.TotalCopies > 0)
                {
                    targetBook.TotalCopies--; // Deduct volume availability capacity bounds
                    log.BorrowDate = DateTime.Now;

                    _context.Add(log);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Logs));
                }
            }
            ViewBag.AvailableBooks = await _context.Books.Where(b => b.TotalCopies > 0).ToListAsync();
            return View(log);
        }

        // POST: Library/ReturnBook/5
        [HttpPost]
        public async Task<IActionResult> ReturnBook(int id)
        {
            var logRow = await _context.BorrowerLogs.FindAsync(id);
            if (logRow != null && logRow.ReturnDate == null)
            {
                var bookAsset = await _context.Books.FindAsync(logRow.BookId);
                if (bookAsset != null)
                {
                    bookAsset.TotalCopies++; // Replenish tracking balances metrics
                }
                logRow.ReturnDate = DateTime.Now;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Logs));
        }
    }
}