using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CodeAFuture.Data;
using CodeAFuture.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CodeAFuture.Controllers
{
    public class ItemsController : Controller
    {
        private readonly Context _context;

        public ItemsController(Context context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            List<Item> items = await _context.Items.Include(serial => serial.SerialNumber)
                                                   .Include(category => category.Category)
                                                   .Include(ic => ic.ItemClients)
                                                   .ThenInclude(c => c.Client)
                                                   .ToListAsync();
            return View(items);
        }

        public IActionResult Create()
        {
          ViewData["Categories"] = new SelectList(_context.Categories, "Id", "Name");
          return View(); 
        }

        [HttpPost]
        public async Task<IActionResult> Create([Bind("ID, Name, Price, CategoryId")] Item item)
        {
          if (ModelState.IsValid)
          {
            _context.Items.Add(item);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
          }

          return View(item);
        }

        public async Task<IActionResult> Edit(int id)
        {
          ViewData["Categories"] = new SelectList(_context.Categories, "Id", "Name");
          var item = await _context.Items.FirstOrDefaultAsync(item => item.ID == id);
          if (item == null) return RedirectToAction("Index");
          else return View(item);
        }

        [HttpPost]
        public async Task<IActionResult> Edit([Bind("ID, Name, Price, CategoryId")] Item item)
        {
          if (ModelState.IsValid)
          {
            _context.Update(item);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
          }

          return View(item);
        }

        public async Task<IActionResult> Delete(int id)
    {
      var item = await _context.Items.FirstOrDefaultAsync(item =>  (item.ID == id));

      if (item != null) return View(item);
      else return RedirectToAction("Index");
    }

    [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
    {
      var item = await _context.Items.FindAsync(id);

      if (item != null)
      {
      _context.Remove(item);
        await _context.SaveChangesAsync();

      }
      

        return RedirectToAction("Index");
    }
    }
}
