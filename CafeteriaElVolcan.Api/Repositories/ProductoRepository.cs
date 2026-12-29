using CafeteriaElVolcan.Api.Dtos;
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

    public void Actualizar(int id, ActualizarProductoDto dto)
    {
        var productoEncontrado = ObtenerPorId(id);
        if (productoEncontrado is null) return;        
        productoEncontrado.Nombre = dto.Nombre;
        productoEncontrado.Descripcion = dto.Descripcion;
        productoEncontrado.Precio = dto.Precio;
        productoEncontrado.Categoria = dto.Categoria;
        productoEncontrado.Disponible = dto.Disponible;        
    }

    public void Eliminar(int id)
    {
        var producto = ObtenerPorId(id);
        if (producto is null) return;       
        _productos.Remove(producto);        
    }
}