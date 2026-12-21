using CafeteriaElVolcan.Api.Enums;
using CafeteriaElVolcan.Api.Exceptions;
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
        if(productoEncontrado is null)
        {
            throw new RecursoNoEncontradoException("Error: No se ha podido actualizar debido a que el producto no fue encontrado o no existe");
        }
        productoEncontrado.Nombre = producto.Nombre;
        productoEncontrado.Descripcion = producto.Descripcion;
        productoEncontrado.Precio = producto.Precio;
        productoEncontrado.Categoria = producto.Categoria;
        productoEncontrado.Disponible = producto.Disponible;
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