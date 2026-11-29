using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PracticaWebApiNet10.Interfaces;
using PracticaWebApiNet10.Models;

namespace PracticaWebApiNet10.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProveedoresController : ControllerBase
{
    private readonly IProveedorService _service;

    public ProveedoresController(IProveedorService service)
    {
        _service = service;
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Agregar([FromBody] Proveedor proveedor)
    {
        var creado = await _service.CrearProveedorAsync(proveedor);

        return CreatedAtAction(nameof(Agregar), new { id = creado.Id }, creado);
    }
}
