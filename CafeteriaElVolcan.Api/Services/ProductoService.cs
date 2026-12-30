using CafeteriaElVolcan.Api.Dtos;
using CafeteriaElVolcan.Api.Enums;
using CafeteriaElVolcan.Api.Exceptions;
using CafeteriaElVolcan.Api.Models;
using CafeteriaElVolcan.Api.Repositories;

namespace CafeteriaElVolcan.Api.Services;

public class ProductoService : IProductoService
{
    private readonly IProductoRepository _productoRepository;
    private readonly IPedidoRepository _pedidoRepository;

    public ProductoService(IProductoRepository productoRepository, IPedidoRepository pedidoRepository)
    {
        _productoRepository = productoRepository;
        _pedidoRepository = pedidoRepository;
    }

    public List<ProductoDto> ObtenerTodos(TipoCategoria? categoria, bool? soloDisponibles)
    {
        var productos = _productoRepository.ObtenerTodos();
        if (categoria is not null)
        {
            productos = productos.Where(p => p.Categoria == categoria).ToList();            
        }
        if(soloDisponibles == true)
        {
            productos = productos.Where(p => p.Disponible).ToList();
        }
        return productos.Select(p => ADto(p)).ToList();
    }

    public ProductoDto ObtenerPorId(int id)
    {
        var producto = _productoRepository.ObtenerPorId(id);
        if(producto is null)
        {
            throw new RecursoNoEncontradoException("Error: El producto no fue encontrado o no existe");
        }
        return ADto(producto);
    }

    public ProductoDto Crear(CrearProductoDto dto)
    {
        if (!Enum.IsDefined(dto.Categoria))
        {
            throw new DatosInvalidosException("Error: No se ha podido crear el producto debido a que la categoría no es válida");
        }
        var producto = AEntidad(dto);
        _productoRepository.Agregar(producto);
        return ADto(producto);
    }

    public void Actualizar(int id, ActualizarProductoDto dto)
    {
        if (!Enum.IsDefined(dto.Categoria))
        {
            throw new DatosInvalidosException("Error: No se ha podido crear el producto debido a que la categoría no es válida");
        }
        var productoEncontrado = _productoRepository.ObtenerPorId(id);
        if (productoEncontrado is null)
        {
            throw new RecursoNoEncontradoException("Error: No se ha podido actualizar debido a que el producto no fue encontrado o no existe");
        }
        productoEncontrado.Nombre = dto.Nombre;
        productoEncontrado.Descripcion = dto.Descripcion;
        productoEncontrado.Precio = dto.Precio;
        productoEncontrado.Categoria = dto.Categoria;
        productoEncontrado.Disponible = dto.Disponible;
        _productoRepository.Actualizar(productoEncontrado);
    }

    public void Eliminar(int id)
    {
        if (_productoRepository.ObtenerPorId(id) is null)
        {
            throw new RecursoNoEncontradoException("Error: no se ha podido eliminar el producto porque no fue encontrado o no existe");
        }
        var pedidos = _pedidoRepository.ObtenerTodos();
        var enUso = pedidos.Where(p => p.Items.Any(producto => producto.ProductoId == id))
            .Any(p => p.Estado == EstadoPedido.Pendiente || p.Estado == EstadoPedido.EnPreparacion);
        if (enUso)
        {
            throw new ReglaDeNegocioException("Error: no se ha podido eliminar el producto debido a que se está usando en un pedido");
        }        
        _productoRepository.Eliminar(id);
    }

    private Producto AEntidad(CrearProductoDto dto)
    {
        var producto = new Producto
        {
            Nombre = dto.Nombre,
            Descripcion = dto.Descripcion,
            Precio = dto.Precio,
            Categoria = dto.Categoria,
            Disponible = dto.Disponible
        };
        return producto;
    }

    private ProductoDto ADto(Producto producto)
    {
        var dto = new ProductoDto(
            producto.Id,
            producto.Nombre,
            producto.Descripcion,
            producto.Precio,
            producto.Categoria,
            producto.Disponible
        );
        return dto;
    }
}