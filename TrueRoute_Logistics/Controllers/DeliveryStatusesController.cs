
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrueRoute_Logistics.Models;
using TrueRoute_Logistics.Data;

public class DeliveryStatusesController : Controller
{
    private readonly ApplicationDbContext _context;

    public DeliveryStatusesController(ApplicationDbContext context)
    {
        _context = context;
    }

    
    public async Task<IActionResult> Index()    
    {
        return View(await _context.DeliveryStatuses.ToListAsync());
    }

    
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var deliverystatus = await _context.DeliveryStatuses
            .FirstOrDefaultAsync(m => m.Id == id);
        if (deliverystatus == null)
        {
            return NotFound();
        }

        return View(deliverystatus);
    }

   
    public IActionResult Create()
    {
        return View();
    }

 
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Status,DeliveryDate,ShipmentId,Shipment")] DeliveryStatus deliverystatus)
    {
        if (ModelState.IsValid)
        {
            _context.Add(deliverystatus);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(deliverystatus);
    }

  
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var deliverystatus = await _context.DeliveryStatuses.FindAsync(id);
        if (deliverystatus == null)
        {
            return NotFound();
        }
        return View(deliverystatus);
    }

    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Status,DeliveryDate,ShipmentId,Shipment")] DeliveryStatus deliverystatus)
    {
        if (id != deliverystatus.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(deliverystatus);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DeliveryStatusExists(deliverystatus.Id))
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
        return View(deliverystatus);
    }

    
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var deliverystatus = await _context.DeliveryStatuses
            .FirstOrDefaultAsync(m => m.Id == id);
        if (deliverystatus == null)
        {
            return NotFound();
        }

        return View(deliverystatus);
    }

  
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var deliverystatus = await _context.DeliveryStatuses.FindAsync(id);
        if (deliverystatus != null)
        {
            _context.DeliveryStatuses.Remove(deliverystatus);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool DeliveryStatusExists(int? id)
    {
        return _context.DeliveryStatuses.Any(e => e.Id == id);
    }
}
