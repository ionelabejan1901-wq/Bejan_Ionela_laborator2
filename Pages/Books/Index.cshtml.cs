using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Bejan_Ionela_lab2.Data;
using Bejan_Ionela_lab2.Models;

namespace Bejan_Ionela_lab2.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly Bejan_Ionela_lab2.Data.Bejan_Ionela_lab2Context _context;

        public IndexModel(Bejan_Ionela_lab2.Data.Bejan_Ionela_lab2Context context)
        {
            _context = context;
        }

        // listă simplă de Book (folosită de View)
        public IList<Book> Book { get; set; } = default!;

        // obiect compozit pentru cărți + categorii
        public BookData BookD { get; set; } = default!;

        // ID-ul cărții selectate (pentru highlight)
        public int BookID { get; set; }

        // ID-ul categoriei selectate (dacă vrei filtrare)
        public int CategoryID { get; set; }

        public async Task OnGetAsync(int? id, int? categoryID)
        {
            BookD = new BookData();

            // Include toate entitățile legate
            BookD.Books = await _context.Book
                .Include(b => b.Author) // de la lab 2
                .Include(b => b.Publisher)
                .Include(b => b.BookCategories)
                    .ThenInclude(bc => bc.Category)
                .AsNoTracking()
                .OrderBy(b => b.Title)
                .ToListAsync();

            if (id != null)
            {
                BookID = id.Value;
                Book book = BookD.Books
                    .Where(i => i.ID == id.Value)
                    .Single();
                // selectează categoriile pentru cartea curentă
                BookD.Categories = book.BookCategories
                    .Select(s => s.Category);
            }
        }
    }
}
