using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using VeriTabani.Models;

namespace VeriTabani.Pages.OgrenciPages;

public class DetailsModel : PageModel
{
    private readonly OgrenciDbContext _context;
    public DetailsModel(OgrenciDbContext context)
    {
        _context = context;
    }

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
}
