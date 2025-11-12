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
        public string TitleSort { get; set; }
        public string AuthorSort { get; set; }
        public string CurrentFilter { get; set; } 

        public async Task OnGetAsync(int? id, int? categoryID, string sortOrder, string searchString)
        {
            BookD = new BookData();

            TitleSort = String.IsNullOrEmpty(sortOrder) ? "title_desc" : "";

            AuthorSort = sortOrder == "author" ? "author_desc" : "author";
            CurrentFilter = searchString;
            // Include toate entitățile legate
            BookD.Books = await _context.Book
                .Include(b => b.Author) // de la lab 2
                .Include(b => b.Publisher)
                .Include(b => b.BookCategories)
                    .ThenInclude(bc => bc.Category)
                .AsNoTracking()
                .OrderBy(b => b.Title)
                .ToListAsync();
            if (!String.IsNullOrEmpty(searchString))
            {
                BookD.Books = BookD.Books.Where(s => s.Author.FirstName.Contains(searchString)

               || s.Author.LastName.Contains(searchString)
               || s.Title.Contains(searchString));
            }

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
            switch (sortOrder)
            {
                case "title_desc":
                    BookD.Books = BookD.Books.OrderByDescending(s =>
                   s.Title);
                    break;
                case "author_desc":
                    BookD.Books = BookD.Books.OrderByDescending(s =>
                   s.Author.FullName);
                    break;
                case "author":
                    BookD.Books = BookD.Books.OrderBy(s =>
                   s.Author.FullName);
                    break;
                default:
                    BookD.Books = BookD.Books.OrderBy(s => s.Title);
                    break;
            }
        }
    }
}
