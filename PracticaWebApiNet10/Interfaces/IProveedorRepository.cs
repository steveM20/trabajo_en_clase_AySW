using PracticaWebApiNet10.Models;

namespace PracticaWebApiNet10.Interfaces;

public interface IProveedorRepository
{
    Task<IEnumerable<Proveedor>> GetAllAsync();
    Task<Proveedor?> GetByIdAsync(int id);
    Task<Proveedor> AddAsync(Proveedor proveedor);
    Task SaveChangesAsync();
}
