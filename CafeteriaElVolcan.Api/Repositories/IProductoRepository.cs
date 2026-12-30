using CafeteriaElVolcan.Api.Dtos;
using CafeteriaElVolcan.Api.Models;

namespace CafeteriaElVolcan.Api.Repositories;

public interface IProductoRepository
{
    public List<Producto> ObtenerTodos();
    public Producto? ObtenerPorId(int id);
    public Producto Agregar(Producto producto);
    public void Actualizar(Producto producto);
    public void Eliminar(int id);
}