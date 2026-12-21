using CafeteriaElVolcan.Api.Dtos;
using CafeteriaElVolcan.Api.Enums;
using CafeteriaElVolcan.Api.Exceptions;
using CafeteriaElVolcan.Api.Models;
using CafeteriaElVolcan.Api.Repositories;

namespace CafeteriaElVolcan.Api.Services;

public class ProductoService : IProductoService
{
    private readonly IProductoRepository _repository;
    private readonly IPedidoRepository _pedidoRepository;

    public ProductoService(IProductoRepository repository, IPedidoRepository pedidoRepository)
    {
        _repository = repository;
        _pedidoRepository = pedidoRepository;
    }

    public List<Producto> ObtenerTodos(TipoCategoria? categoria, bool? soloDisponibles)
    {
        bool disponible = soloDisponibles ?? true;
        if (categoria is not null)
        {
            return _repository.ObtenerTodos()
                .Where(p => p.Categoria == categoria)
                .Where(p => p.Disponible == disponible)
                .ToList();
        }
        return _repository.ObtenerTodos()
            .Where(p => p.Disponible == disponible)
            .ToList();
    }

    public Producto? ObtenerPorId(int id)
    {
        var producto = _repository.ObtenerPorId(id);
        if(producto is null)
        {
            throw new RecursoNoEncontradoException("Error 404: El producto no fue encontrado o no existe");
        }
        return producto;
    }

    public Producto Crear(CrearProductoDto dto)
    {
        var producto = AEntidad(dto);
        _repository.Agregar(producto);
        return producto;
    }

    public void Actualizar(Producto producto)
    {
        if (string.IsNullOrEmpty(producto.Nombre.Trim()))
        {
            throw new DatosInvalidosException("Error 400: el nombre no puede quedar vacío");
        }
        if (producto.Nombre.Trim().Length > 60)
        {
            throw new DatosInvalidosException("Error 400: el nombre no puede contener más 60 caracteres");
        }
        if(producto.Precio < 0.01m || producto.Precio > 500m)
        {
            throw new DatosInvalidosException("Error 400: el precio debe estar en el rango 0.01 a 500");
        }
        _repository.Actualizar(producto);
    }

    public bool Eliminar(int id)
    {
        var pedidos = _pedidoRepository.ObtenerTodos();
        var enUso = pedidos.Where(p => p.Items.Any(producto => producto.ProductoId == id))
            .Any(p => p.Estado == EstadoPedido.Pendiente || p.Estado == EstadoPedido.EnPreparacion);
        if (enUso)
        {
            throw new ReglaDeNegocioException("Error 409: no se ha podido eliminar el producto debido a que se está siendo uso en un pedido");
        }
        return _repository.Eliminar(id);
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
}