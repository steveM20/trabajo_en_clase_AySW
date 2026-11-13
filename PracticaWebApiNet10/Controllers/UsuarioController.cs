using Microsoft.AspNetCore.Mvc;
using PracticaWebApiNet10.Models;
using PracticaWebApiNet10.Repositories;
using Microsoft.AspNetCore.Authorization;

namespace PracticaWebApiNet10.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class UsuarioController : ControllerBase
{
    private readonly UsuarioRepositorio _usuarioRepositorio;

    public UsuarioController(UsuarioRepositorio usuarioRepositorio)
    {
        _usuarioRepositorio = usuarioRepositorio;
    }

    //[HttpGet]
    //public IActionResult ObtenerTodos()
    //{
    //    var usuarios = new[]
    //    {
    //        new { Id = 1, Name = "Ana", Email = "ana@example.com" }
    //    };

    //    return Ok(usuarios);
    //}

    [HttpGet]
    public async Task<ActionResult<List<Usuario>>> ObtenerTodos()
    {
        var usuarios = await _usuarioRepositorio.ObtenerTodosAsync();
        return Ok(usuarios);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Usuario>> ObtenerPorId(int id)
    {
        var producto = await _usuarioRepositorio.ObtenerPorIdAsync(id);

        if (producto == null)
        {
            return NotFound();
        }

        return Ok(producto);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult> Agregar([FromBody] Usuario usuario)
    {
        await _usuarioRepositorio.AgregarAsync(usuario);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = usuario.Id }, usuario);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Actualizar(int id, [FromBody] Usuario usuario)
    {
        usuario.Id = id;
        if (!await _usuarioRepositorio.ActualizarAsync(usuario))
        {
            return NotFound();
        }

        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        if (!await _usuarioRepositorio.EliminarAsync(id))
        {
            return NotFound();
        }

        return NoContent();
    }
}
