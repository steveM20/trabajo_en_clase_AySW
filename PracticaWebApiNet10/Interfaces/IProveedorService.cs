using PracticaWebApiNet10.Models;

namespace PracticaWebApiNet10.Interfaces;

public interface IProveedorService
{
    Task<IEnumerable<Proveedor>> GetAllAsync();
    Task<Proveedor?> GetByIdAsync(int id);
    Task<Proveedor> CrearProveedorAsync(Proveedor proveedor);
}
