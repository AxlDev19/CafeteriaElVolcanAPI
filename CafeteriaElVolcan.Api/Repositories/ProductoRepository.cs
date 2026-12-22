using CafeteriaElVolcan.Api.Models;

namespace CafeteriaElVolcan.Api.Repositories;

public class ProductoRepository : IProductoRepository
{
    private readonly List<Producto> _productos = new();
    private int _siguiente = 1;

    public List<Producto> ObtenerTodos()
    {
        return _productos.ToList();
    }

    public Producto? ObtenerPorId(int id)
    {
        var producto = _productos.FirstOrDefault(p => p.Id == id);
        return producto;
    }

    public Producto Agregar(Producto producto)
    {
        var id = _siguiente++;
        producto.Id = id;
        _productos.Add(producto);
        return producto;
    }

    public void Actualizar(Producto producto)
    {
        var productoEncontrado = ObtenerPorId(producto.Id);
        productoEncontrado.Nombre = producto.Nombre;
        productoEncontrado.Descripcion = producto.Descripcion;
        productoEncontrado.Precio = producto.Precio;
        productoEncontrado.Categoria = producto.Categoria;
        productoEncontrado.Disponible = producto.Disponible;        
    }

    public void Eliminar(int id)
    {
        var producto = ObtenerPorId(id);
        _productos.Remove(producto);        
    }
}