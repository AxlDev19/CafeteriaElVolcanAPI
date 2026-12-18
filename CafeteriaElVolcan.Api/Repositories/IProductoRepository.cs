using CafeteriaElVolcan.Api.Enums;
using CafeteriaElVolcan.Api.Models;

namespace CafeteriaElVolcan.Api.Repositories;

public interface IProductoRepository
{
    public List<Producto> ObtenerTodos();
    public Producto? ObtenerPorId(int id);
    public Producto Agregar(string nombre, string descripcion, decimal precio, TipoCategoria categoria);
    public bool Actualizar(int id, string nombre, string descripcion, decimal precio, TipoCategoria categoria, bool disponible);
    public bool Eliminar(int id);
}