using ClaseEF.Data;
using ClaseEF.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClaseEF.Controllers;

[Authorize(Roles = "Inventario")]
public class PacientesController : Controller
{
    private readonly ClaseEfContext _context;

    public PacientesController(ClaseEfContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Pacientes.OrderBy(p => p.Nombre).ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var paciente = await _context.Pacientes.FirstOrDefaultAsync(m => m.Id == id);
        if (paciente is null)
        {
            return NotFound();
        }

        return View(paciente);
    }

    public IActionResult Create()
    {
        var paciente = new Paciente { FechaDeRegistro = DateTime.Now };
        return View(paciente);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Paciente paciente)
    {
        if (!ModelState.IsValid)
        {
            return View(paciente);
        }

        paciente.FechaDeRegistro = DateTime.Now;
        _context.Add(paciente);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Paciente creado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var paciente = await _context.Pacientes.FindAsync(id);
        if (paciente is null)
        {
            return NotFound();
        }

        return View(paciente);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Paciente paciente)
    {
        if (id != paciente.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(paciente);
        }

        try
        {
            _context.Update(paciente);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Paciente actualizado correctamente.";
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Pacientes.AnyAsync(p => p.Id == paciente.Id))
            {
                return NotFound();
            }

            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var paciente = await _context.Pacientes.FirstOrDefaultAsync(m => m.Id == id);
        if (paciente is null)
        {
            return NotFound();
        }

        return View(paciente);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var paciente = await _context.Pacientes.FindAsync(id);
        if (paciente is not null)
        {
            _context.Pacientes.Remove(paciente);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Paciente eliminado correctamente.";
        }

        return RedirectToAction(nameof(Index));
    }
}
