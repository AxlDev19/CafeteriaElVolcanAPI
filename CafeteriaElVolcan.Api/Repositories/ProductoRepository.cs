using CafeteriaElVolcan.Api.Enums;
using CafeteriaElVolcan.Api.Models;

namespace CafeteriaElVolcan.Api.Repositories;

public class ProductoRepository : IProductoRepository
{
    private readonly List<Producto> _productos = new();

    public List<Producto> ObtenerTodos()
    {
        return _productos.ToList();
    }

    public Producto? ObtenerPorId(int id)
    {
        var producto = _productos.FirstOrDefault(p => p.Id == id);
        return producto;
    }

    public Producto Agregar(string nombre, string descripcion, decimal precio, TipoCategoria categoria)
    {
        var id = _productos.Capacity == 0 ? 1 : _productos.Max(p => p.Id) + 1;
        var producto = new Producto
        {
            Id = id,
            Nombre = nombre,
            Descripcion = descripcion,
            Precio = precio,
            Categoria = categoria
        };
        _productos.Add(producto);
        return producto;
    }

    public bool Actualizar(int id, string nombre, string descripcion, decimal precio, TipoCategoria categoria, bool disponible)
    {
        var producto = ObtenerPorId(id);
        if(producto is null)
        {
            return false;
        }
        producto.Nombre = nombre;
        producto.Descripcion = descripcion;
        producto.Precio = precio;
        producto.Categoria = categoria;
        producto.Disponible = disponible;
        return true;
    }

    public bool Eliminar(int id)
    {
        var producto = ObtenerPorId(id);
        if(producto is null)
        {
            return false;
        }
        _productos.Remove(producto);
        return true;
    }
}