using PracticaWebApiNet10.Interfaces;
using PracticaWebApiNet10.Models;

namespace PracticaWebApiNet10.Services;

public class ProveedorService : IProveedorService
{
    private readonly IProveedorRepository _repository;

    public ProveedorService(IProveedorRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Proveedor>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Proveedor?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<Proveedor> CrearProveedorAsync(Proveedor proveedor)
    {
        var creado = await _repository.AddAsync(proveedor);
        await _repository.SaveChangesAsync();
        return creado;
    }
}
