
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrueRoute_Logistics.Models;
using TrueRoute_Logistics.Data;

public class ShipmentsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ShipmentsController(ApplicationDbContext context)
    {
        _context = context;
    }

   
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Shipments.ToListAsync());
    }

    
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var shipment = await _context.Shipments
            .FirstOrDefaultAsync(m => m.Id == id);
        if (shipment == null)
        {
            return NotFound();
        }

        return View(shipment);
    }

    
    public IActionResult Create()
    {
        return View();
    }

   
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,TrackingNumber,Source,Destination,Weight,ShipmentDate,CustomerId,Customer")] Shipment shipment)
    {
        if (ModelState.IsValid)
        {
            _context.Add(shipment);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(shipment);
    }

    
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var shipment = await _context.Shipments.FindAsync(id);
        if (shipment == null)
        {
            return NotFound();
        }
        return View(shipment);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,TrackingNumber,Source,Destination,Weight,ShipmentDate,CustomerId,Customer")] Shipment shipment)
    {
        if (id != shipment.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(shipment);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ShipmentExists(shipment.Id))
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
        return View(shipment);
    }

  
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var shipment = await _context.Shipments
            .FirstOrDefaultAsync(m => m.Id == id);
        if (shipment == null)
        {
            return NotFound();
        }

        return View(shipment);
    }

    
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var shipment = await _context.Shipments.FindAsync(id);
        if (shipment != null)
        {
            _context.Shipments.Remove(shipment);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ShipmentExists(int? id)
    {
        return _context.Shipments.Any(e => e.Id == id);
    }
}
