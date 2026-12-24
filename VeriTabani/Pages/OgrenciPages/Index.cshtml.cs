using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using VeriTabani.Models;

namespace VeriTabani.Pages.OgrenciPages;

public class IndexModel : PageModel
{
    private readonly OgrenciDbContext _context;

    public IndexModel(OgrenciDbContext context)
    {
        _context = context;
    }

    public IList<Ogrenci> Ogrenci { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Ogrenci = await _context.Ogrencis.ToListAsync();
    }
}
