using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaApp.Data;
using TiendaApp.Models;

namespace TiendaApp.Controllers;

public class ProductosController : Controller
{
    private readonly ApplicationDbContext _context;

    // DIP (SOLID): Inyectamos ApplicationDbContext por constructor en vez de instanciarlo directamente.
    public ProductosController(ApplicationDbContext context)
    {
        _context = context;
    }

    // READ: Lista de productos usando AsNoTracking() para optimizar consultas de solo lectura
    public async Task<IActionResult> Index()
    {
        var productos = await _context.Productos
            .AsNoTracking()
            .OrderBy(p => p.Id)
            .ToListAsync();

        return View(productos);
    }

    // RUTA SEO-FRIENDLY (ODS 9): Usa Attribute Routing para definir una URL legible
    // y descriptiva para campañas locales, mejorando su difusión y visibilidad web.
    [Route("promociones-del-mes/barrio-norte")]
    public async Task<IActionResult> OfertasEspeciales()
    {
        ViewData["Message"] = "Ofertas exclusivas para los vecinos del barrio.";

        // Filtramos con LINQ ordenando por precio para mostrar opciones destacadas
        var productosOferta = await _context.Productos
            .AsNoTracking()
            .OrderBy(p => p.Precio)
            .ToListAsync();

        return View(productosOferta);
    }

    // CREATE (GET): Muestra el formulario de creación
    public IActionResult Create()
    {
        return View();
    }

    // CREATE (POST): Guarda un nuevo producto de forma asíncrona
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Producto producto)
    {
        if (ModelState.IsValid)
        {
            // Npgsql exige Kind=Utc para columnas timestamp with time zone
            producto.FechaVencimiento = DateTime.SpecifyKind(producto.FechaVencimiento, DateTimeKind.Utc);

            _context.Add(producto);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(producto);
    }

    // EDIT (GET): Busca el producto por Id y abre el formulario de edición
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var producto = await _context.Productos.FindAsync(id);
        if (producto == null)
        {
            return NotFound();
        }

        return View(producto);
    }

    // EDIT (POST): Actualiza el producto en PostgreSQL
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Producto producto)
    {
        if (id != producto.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                producto.FechaVencimiento = DateTime.SpecifyKind(producto.FechaVencimiento, DateTimeKind.Utc);

                _context.Update(producto);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                var existe = await _context.Productos.AnyAsync(e => e.Id == producto.Id);
                if (!existe)
                {
                    return NotFound();
                }
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(producto);
    }

    // DELETE (GET): Muestra confirmación antes de eliminar
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var producto = await _context.Productos
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);

        if (producto == null)
        {
            return NotFound();
        }

        return View(producto);
    }

    // DELETE (POST): Elimina el producto de forma asíncrona
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var producto = await _context.Productos.FindAsync(id);
        if (producto != null)
        {
            _context.Productos.Remove(producto);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}