using CafeteriaElVolcan.Api.Enums;
using CafeteriaElVolcan.Api.Models;

namespace CafeteriaElVolcan.Api.Repositories;

public interface IProductoRepository
{
    public List<Producto> ObtenerTodos();
    public Producto? ObtenerPorId(int id);
    public Producto Agregar(Producto producto);
    public bool Actualizar(Producto producto);
    public bool Eliminar(int id);
}