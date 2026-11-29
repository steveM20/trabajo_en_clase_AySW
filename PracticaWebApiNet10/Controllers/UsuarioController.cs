using Microsoft.AspNetCore.Mvc;
using PracticaWebApiNet10.Models;
using PracticaWebApiNet10.Services;
using Microsoft.AspNetCore.Authorization;

namespace PracticaWebApiNet10.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class UsuarioController : ControllerBase
{
    /*
    Referencia de estudio: inyección directa del repositorio antes de agregar la capa de servicio.
    //private readonly UsuarioRepositorio _usuarioRepositorio;
    private readonly IUsuarioRepositorio _usuarioRepositorio; // Cambié el tipo de la variable a IUsuarioRepository, voy a utilizar una interfaz para que el controlador no dependa directamente
                                               // de la implementación concreta del repositorio, sino de una abstracción que define los métodos que se pueden utilizar
                                               // para acceder a los datos de los usuarios. Esto permite una mayor flexibilidad y facilita la realización de pruebas unitarias,
                                               // ya que se puede crear un mock del repositorio para simular su comportamiento en lugar de depender de una implementación
                                               // concreta. Así, el controlador ya no sabe ni le importa si el repositorio está utilizando una base de datos en memoria, una
                                               // base de datos SQL, un archivo o cualquier otra fuente de datos.

    //public UsuarioController(UsuarioRepositorio usuarioRepositorio)
    //{
    //    _usuarioRepositorio = usuarioRepositorio;
    //}

    public UsuarioController(IUsuarioRepositorio usuarioRepositorio) //por lo mismo, debo cambiar el constructor para que reciba una instancia de la interfaz IUsuarioRepository en
                                                      //lugar de una instancia concreta de UsuarioRepositorio.
    {
        _usuarioRepositorio = usuarioRepositorio;
    }
    */

    private readonly IUsuarioServicio _usuarioServicio;

    public UsuarioController(IUsuarioServicio usuarioServicio)
    {
        _usuarioServicio = usuarioServicio;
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
        var usuarios = await _usuarioServicio.ObtenerTodosAsync();
        return Ok(usuarios);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Usuario>> ObtenerPorId(int id)
    {
        var producto = await _usuarioServicio.ObtenerPorIdAsync(id);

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
        await _usuarioServicio.AgregarAsync(usuario);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = usuario.Id }, usuario);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Actualizar(int id, [FromBody] Usuario usuario)
    {
        usuario.Id = id;
        if (!await _usuarioServicio.ActualizarAsync(usuario))
        {
            return NotFound();
        }

        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        if (!await _usuarioServicio.EliminarAsync(id))
        {
            return NotFound();
        }

        return NoContent();
    }
}
