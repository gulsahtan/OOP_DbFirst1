using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using VeriTabani.Models;

namespace VeriTabani.Pages.OgrenciPages;

public class DeleteModel : PageModel
{
    private readonly OgrenciDbContext _context;

    public DeleteModel(OgrenciDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Ogrenci Ogrenci { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var ogrenci = await _context.Ogrencis.FirstOrDefaultAsync(m => m.Id == id);
        if (ogrenci is null)
        {
            return NotFound();
        }
        else
        {
            Ogrenci = ogrenci;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var ogrenci = await _context.Ogrencis.FindAsync(id);
        if (ogrenci != null)
        {
            Ogrenci = ogrenci;
            _context.Ogrencis.Remove(Ogrenci);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
