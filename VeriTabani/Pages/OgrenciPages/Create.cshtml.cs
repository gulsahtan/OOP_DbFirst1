using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using VeriTabani.Models;

namespace VeriTabani.Pages.OgrenciPages;

public class CreateModel : PageModel
{
    private readonly OgrenciDbContext _context;

    public CreateModel(OgrenciDbContext context)
    {
        _context = context;
    }

    public IActionResult OnGet()
    {
        return Page();
    }

    [BindProperty]
    public Ogrenci Ogrenci { get; set; } = default!;

    // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Ogrencis.Add(Ogrenci);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
