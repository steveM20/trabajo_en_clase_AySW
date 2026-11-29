using PracticaWebApiNet10.Models;

namespace PracticaWebApiNet10.Services;

public interface IUsuarioServicio
{
    Task<List<Usuario>> ObtenerTodosAsync();
    Task<Usuario?> ObtenerPorIdAsync(int id);
    Task<Usuario> AgregarAsync(Usuario usuario);
    Task<bool> ActualizarAsync(Usuario usuario);
    Task<bool> EliminarAsync(int id);
}
