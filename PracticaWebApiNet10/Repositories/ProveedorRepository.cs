using Microsoft.EntityFrameworkCore;
using PracticaWebApiNet10.Data;
using PracticaWebApiNet10.Interfaces;
using PracticaWebApiNet10.Models;

namespace PracticaWebApiNet10.Repositories;

public class ProveedorRepository : IProveedorRepository
{
    private readonly PracticaDbContext _context;

    public ProveedorRepository(PracticaDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Proveedor>> GetAllAsync()
    {
        return await _context.Proveedores.AsNoTracking().ToListAsync();
    }

    public async Task<Proveedor?> GetByIdAsync(int id)
    {
        return await _context.Proveedores.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Proveedor> AddAsync(Proveedor proveedor)
    {
        await _context.Proveedores.AddAsync(proveedor);
        return proveedor;
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
