using Microsoft.EntityFrameworkCore;
using PracticaWebApiNet10.Data;
using PracticaWebApiNet10.Models;

namespace PracticaWebApiNet10.Repositories;

public class UsuarioRepositorio
{
    private readonly PracticaDbContext _context;

    public UsuarioRepositorio(PracticaDbContext context)
    {
        _context = context;
    }

    public async Task<List<Usuario>> ObtenerTodosAsync()
    {
        return await _context.Usuarios.AsNoTracking().ToListAsync();
    }

    public async Task<Usuario?> ObtenerPorIdAsync(int id)
    {
        return await _context.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<Usuario> AgregarAsync(Usuario usuario)
    {
        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();
        return usuario;
    }

    public async Task<bool> ActualizarAsync(Usuario usuario)
    {
        var existente = await _context.Usuarios.FindAsync(usuario.Id);
        if (existente == null)
        {
            return false;
        }

        existente.Name = usuario.Name;
        existente.Email = usuario.Email;
        existente.Password = usuario.Password;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var existente = await _context.Usuarios.FindAsync(id);
        if (existente == null)
        {
            return false;
        }

        _context.Usuarios.Remove(existente);
        await _context.SaveChangesAsync();
        return true;
    }
}
