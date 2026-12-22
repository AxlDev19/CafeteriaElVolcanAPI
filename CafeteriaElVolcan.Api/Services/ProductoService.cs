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
        if (categoria is not null)
        {
            if(soloDisponibles is not null)
            {
                return _productoRepository.ObtenerTodos()
                    .Where(p => p.Categoria == categoria)
                    .Where(p => p.Disponible == soloDisponibles)
                    .Select(p => ADto(p))
                    .ToList();
            }
            else
            {
                return _productoRepository.ObtenerTodos()
                    .Where(p => p.Categoria == categoria)
                    .Select(p => ADto(p))
                    .ToList();
            }
        }
        else
        {
            if (soloDisponibles is not null)
            {
                return _productoRepository.ObtenerTodos()
                    .Where(p => p.Disponible == soloDisponibles)
                    .Select(p => ADto(p))
                    .ToList();
            }
            else
            {
                return _productoRepository.ObtenerTodos()
                    .Select(p => ADto(p))
                    .ToList();
            }
        }
    }

    public ProductoDto? ObtenerPorId(int id)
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
        var producto = AEntidad(dto);
        _productoRepository.Agregar(producto);
        return ADto(producto);
    }

    public void Actualizar(int id, ActualizarProductoDto dto)
    {
        var productoEncontrado = _productoRepository.ObtenerPorId(id);
        if (productoEncontrado is null)
        {
            throw new RecursoNoEncontradoException("Error: No se ha podido actualizar debido a que el producto no fue encontrado o no existe");
        }
        _productoRepository.Actualizar(productoEncontrado);
    }

    public void Eliminar(int id)
    {
        var pedidos = _pedidoRepository.ObtenerTodos();
        var enUso = pedidos.Where(p => p.Items.Any(producto => producto.ProductoId == id))
            .Any(p => p.Estado == EstadoPedido.Pendiente || p.Estado == EstadoPedido.EnPreparacion);
        if (enUso)
        {
            throw new ReglaDeNegocioException("Error: no se ha podido eliminar el producto debido a que se está usando en un pedido");
        }
        if (_productoRepository.ObtenerPorId(id) is null)
        {
            throw new RecursoNoEncontradoException("Error: no se ha podido eliminar el producto porque no fue encontrado o no existe");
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