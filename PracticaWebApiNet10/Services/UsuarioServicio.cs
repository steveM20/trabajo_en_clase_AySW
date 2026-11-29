using PracticaWebApiNet10.Models;
using PracticaWebApiNet10.Repositories;

namespace PracticaWebApiNet10.Services;

public class UsuarioServicio : IUsuarioServicio
{
    private readonly IUsuarioRepositorio _usuarioRepositorio;

    public UsuarioServicio(IUsuarioRepositorio usuarioRepositorio)
    {
        _usuarioRepositorio = usuarioRepositorio;
    }

    public async Task<List<Usuario>> ObtenerTodosAsync()
    {
        return await _usuarioRepositorio.ObtenerTodosAsync();
    }

    public async Task<Usuario?> ObtenerPorIdAsync(int id)
    {
        return await _usuarioRepositorio.ObtenerPorIdAsync(id);
    }

    public async Task<Usuario> AgregarAsync(Usuario usuario)
    {
        return await _usuarioRepositorio.AgregarAsync(usuario);
    }

    public async Task<bool> ActualizarAsync(Usuario usuario)
    {
        return await _usuarioRepositorio.ActualizarAsync(usuario);
    }

    public async Task<bool> EliminarAsync(int id)
    {
        return await _usuarioRepositorio.EliminarAsync(id);
    }
}
