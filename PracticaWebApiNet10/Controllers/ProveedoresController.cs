using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PracticaWebApiNet10.Data;
using PracticaWebApiNet10.Models;

namespace PracticaWebApiNet10.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProveedoresController : ControllerBase
{
    private readonly PracticaDbContext _context;

    public ProveedoresController(PracticaDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Agregar([FromBody] Proveedor proveedor)
    {
        _context.Proveedores.Add(proveedor);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(Agregar), new { id = proveedor.Id }, proveedor);
    }
}
