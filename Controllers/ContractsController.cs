using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Lab1_SportsLeague.Models;

namespace Lab1_SportsLeague.Controllers
{
    public class ContractsController : Controller
    {
        private readonly SportsContext _context;

        public ContractsController(SportsContext context)
        {
            _context = context;
        }

        // GET: Contracts
        public async Task<IActionResult> Index()
        {
            var sportsContext = _context.Contracts.Include(c => c.Player).Include(c => c.Team);
            return View(await sportsContext.ToListAsync());
        }

        // GET: Contracts/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var contract = await _context.Contracts
                .Include(c => c.Player)
                .Include(c => c.Team)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (contract == null) return NotFound();

            return View(contract);
        }

        // GET: Contracts/Create
        public IActionResult Create()
        {
            // Використовуємо Name та FullName для списків при створенні
            ViewData["PlayerId"] = new SelectList(_context.Players, "Id", "FullName");
            ViewData["TeamId"] = new SelectList(_context.Teams, "Id", "Name");
            return View();
        }

        // POST: Contracts/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,TeamId,PlayerId,Season,Salary")] Contract contract)
        {
            if (ModelState.IsValid)
            {
                _context.Add(contract);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            // Якщо модель не валідна, повертаємо списки з іменами, а не ID
            ViewData["PlayerId"] = new SelectList(_context.Players, "Id", "FullName", contract.PlayerId);
            ViewData["TeamId"] = new SelectList(_context.Teams, "Id", "Name", contract.TeamId);
            return View(contract);
        }

        // GET: Contracts/Edit/5 (ЗАЛИШИЛИ ТІЛЬКИ ОДИН МЕТОД GET)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var contract = await _context.Contracts.FindAsync(id);
            if (contract == null) return NotFound();

            // Використовуємо Name для команд та FullName для гравців
            ViewData["TeamId"] = new SelectList(_context.Teams, "Id", "Name", contract.TeamId);
            ViewData["PlayerId"] = new SelectList(_context.Players, "Id", "FullName", contract.PlayerId);

            return View(contract);
        }

        // POST: Contracts/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,TeamId,PlayerId,Season,Salary")] Contract contract)
        {
            if (id != contract.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(contract);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ContractExists(contract.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            // У разі помилки також повертаємо гарні списки
            ViewData["PlayerId"] = new SelectList(_context.Players, "Id", "FullName", contract.PlayerId);
            ViewData["TeamId"] = new SelectList(_context.Teams, "Id", "Name", contract.TeamId);
            return View(contract);
        }

        // GET: Contracts/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var contract = await _context.Contracts
                .Include(c => c.Player)
                .Include(c => c.Team)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (contract == null) return NotFound();

            return View(contract);
        }

        // POST: Contracts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var contract = await _context.Contracts.FindAsync(id);
            if (contract != null)
            {
                _context.Contracts.Remove(contract);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ContractExists(int id)
        {
            return _context.Contracts.Any(e => e.Id == id);
        }
    }
}