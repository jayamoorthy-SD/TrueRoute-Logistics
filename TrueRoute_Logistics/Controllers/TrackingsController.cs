
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrueRoute_Logistics.Models;
using TrueRoute_Logistics.Data;

public class TrackingsController : Controller
{
    private readonly ApplicationDbContext _context;

    public TrackingsController(ApplicationDbContext context)
    {
        _context = context;
    }

  
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Trackings.ToListAsync());
    }

   
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var tracking = await _context.Trackings
            .FirstOrDefaultAsync(m => m.Id == id);
        if (tracking == null)
        {
            return NotFound();
        }

        return View(tracking);
    }

   
    public IActionResult Create()
    {
        return View();
    }

   
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,CurrentLocation,UpdatedTime,ShipmentId,Shipment")] Tracking tracking)
    {
        if (ModelState.IsValid)
        {
            _context.Add(tracking);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(tracking);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var tracking = await _context.Trackings.FindAsync(id);
        if (tracking == null)
        {
            return NotFound();
        }
        return View(tracking);
    }

   
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,CurrentLocation,UpdatedTime,ShipmentId,Shipment")] Tracking tracking)
    {
        if (id != tracking.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(tracking);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TrackingExists(tracking.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(tracking);
    }

    
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var tracking = await _context.Trackings
            .FirstOrDefaultAsync(m => m.Id == id);
        if (tracking == null)
        {
            return NotFound();
        }

        return View(tracking);
    }

    
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var tracking = await _context.Trackings.FindAsync(id);
        if (tracking != null)
        {
            _context.Trackings.Remove(tracking);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool TrackingExists(int? id)
    {
        return _context.Trackings.Any(e => e.Id == id);
    }
}
