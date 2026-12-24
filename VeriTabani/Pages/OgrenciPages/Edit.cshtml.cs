using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using VeriTabani.Models;

namespace VeriTabani.Pages.OgrenciPages;

public class EditModel : PageModel
{
    private readonly OgrenciDbContext _context;

    public EditModel(OgrenciDbContext context)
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
        Ogrenci = ogrenci;
        return Page();
    }

    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Attach(Ogrenci).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!OgrenciExists(Ogrenci.Id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return RedirectToPage("./Index");
    }

    private bool OgrenciExists(int id)
    {
        return _context.Ogrencis.Any(e => e.Id == id);
    }
}
