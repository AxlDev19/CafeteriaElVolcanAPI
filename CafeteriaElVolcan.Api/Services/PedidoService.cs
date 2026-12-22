using CafeteriaElVolcan.Api.Dtos;
using CafeteriaElVolcan.Api.Enums;
using CafeteriaElVolcan.Api.Exceptions;
using CafeteriaElVolcan.Api.Models;
using CafeteriaElVolcan.Api.Repositories;

namespace CafeteriaElVolcan.Api.Services;

public class PedidoService : IPedidoService
{
    private readonly IPedidoRepository _pedidosRepository;
    private readonly IProductoRepository _productosRepository;

    public PedidoService(IPedidoRepository pedidosRepository, IProductoRepository productosRepository)
    {
        _pedidosRepository = pedidosRepository;
        _productosRepository = productosRepository;
    }

    public List<PedidoDto> ObtenerTodos(EstadoPedido? estado)
    {
        if(estado is not null)
        {
            return _pedidosRepository.ObtenerTodos()
                .Where(p => p.Estado == estado)
                .OrderByDescending(p => p.Fecha)
                .Select(p => ADto(p))
                .ToList();
        }
        else
        {
            return _pedidosRepository.ObtenerTodos()
                .OrderByDescending(p => p.Fecha)
                .Select(p => ADto(p))
                .ToList();
        }
    }

    public PedidoDto ObtenerPorId(int id)
    {
        var pedido = _pedidosRepository.ObtenerPorId(id);
        if(pedido is null)
        {
            throw new RecursoNoEncontradoException("Error: el pedido no fue encontrado o no existe");
        }
        return ADto(pedido);
    }

    public PedidoDto Crear(CrearPedidoDto dto)
    {
        if(dto.Items.Count == 0)
        {
            throw new DatosInvalidosException("Error: no se ha podido crear el pedido debido a que no hay productos");
        }
        var pedido = AEntidad(dto);
        foreach(CrearItemPedidoDto item in dto.Items){
            var producto = _productosRepository.ObtenerPorId(item.ProductoId);
            if (producto is null)
            {
                throw new RecursoNoEncontradoException("Error: no se ha podido crear el pedido debido a que el producto seleccionado no fue encontrado o no existe");
            }
            if (!producto.Disponible)
            {
                throw new ReglaDeNegocioException("Error: no se ha podido crear el pedido debido a que el producto seleccionado no está disponible");
            }
            var itemPedido = new ItemPedido
            {
                ProductoId = item.ProductoId,
                NombreProducto = producto.Nombre,
                PrecioUnitario = producto.Precio,
                Cantidad = item.Cantidad
            };
            pedido.Items.Add(itemPedido);
        }
        decimal total = 0;
        foreach(ItemPedido item in pedido.Items)
        {
            total += item.Cantidad * item.PrecioUnitario;
        }
        pedido.Total = total;
        _pedidosRepository.Agregar(pedido);
        return ADto(pedido);
    }

    public void CambiarEstado(int id, EstadoPedido nuevoEstado)
    {
        var pedido = _pedidosRepository.ObtenerPorId(id);
        if (pedido is null)
        {
            throw new RecursoNoEncontradoException("Error: no se ha podido cambiar el estado porque el pedido no fue encontrado o no existe");
        }
        if (!Enum.IsDefined(nuevoEstado))
        {
            throw new DatosInvalidosException("Error: no se ha podido cambiar el estado porque el estado dado no existe");
        }
        pedido.Estado = (pedido.Estado, nuevoEstado) switch
        {
            (EstadoPedido.Pendiente, EstadoPedido.EnPreparacion) => EstadoPedido.EnPreparacion,
            (EstadoPedido.EnPreparacion, EstadoPedido.Listo) => EstadoPedido.Listo,
            (EstadoPedido.Listo, EstadoPedido.Entregado) => EstadoPedido.Entregado,
            (EstadoPedido.Pendiente, EstadoPedido.Cancelado) => EstadoPedido.Cancelado,
            _ => throw new ReglaDeNegocioException("Error: no se ha podido cambiar el estado porque el estado actual no es compatible con el nuevo estado")
        };        
    }

    private Pedido AEntidad(CrearPedidoDto dto)
    {
        var pedido = new Pedido
        {
            NombreCliente = dto.NombreCliente,
            Fecha = DateTime.UtcNow,
            Estado = EstadoPedido.Pendiente
        };
        return pedido;
    }

    private PedidoDto ADto(Pedido pedido)
    {
        var dto = new PedidoDto(
            pedido.Id,
            pedido.NombreCliente,
            pedido.Fecha,
            pedido.Estado,
            pedido.Total,
            pedido.Items.Select(i => new ItemPedidoDto(i.ProductoId, i.NombreProducto, i.PrecioUnitario, i.Cantidad)).ToList()
        );
        return dto;
    }
}