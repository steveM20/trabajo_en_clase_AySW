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
    public List<Usuario> ObtenerTodos()
    {
        return _usuarioRepositorio.ObtenerTodos();
    }

    [HttpGet("{id}")]
    public ActionResult<Usuario> ObtenerPorId(int id)
    {
        var producto = _usuarioRepositorio.ObtenerPorId(id);

        if (producto == null)
        {
            return NotFound();
        }

        return Ok(producto);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public ActionResult Agregar([FromBody] Usuario usuario)
    {
        _usuarioRepositorio.Agregar(usuario);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = usuario.Id }, usuario);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public IActionResult Actualizar(int id, [FromBody] Usuario usuario)
    {
        if (!_usuarioRepositorio.Actualizar(id, usuario))
        {
            return NotFound();
        }

        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public IActionResult Eliminar(int id)
    {
        if (!_usuarioRepositorio.Eliminar(id))
        {
            return NotFound();
        }

        return NoContent();
    }
}