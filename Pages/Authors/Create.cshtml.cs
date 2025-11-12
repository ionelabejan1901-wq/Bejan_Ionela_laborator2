using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Bejan_Ionela_lab2.Data;
using Bejan_Ionela_lab2.Models;

namespace Bejan_Ionela_lab2.Pages.Authors
{
    public class CreateModel : PageModel
    {
        private readonly Bejan_Ionela_lab2.Data.Bejan_Ionela_lab2Context _context;

        public CreateModel(Bejan_Ionela_lab2.Data.Bejan_Ionela_lab2Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Author Author { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Author.Add(Author);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
