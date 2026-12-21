using CafeteriaElVolcan.Api.Dtos;
using CafeteriaElVolcan.Api.Enums;
using CafeteriaElVolcan.Api.Exceptions;
using CafeteriaElVolcan.Api.Models;
using CafeteriaElVolcan.Api.Repositories;

namespace CafeteriaElVolcan.Api.Services;

public class PedidoService : IPedidoService
{
    private readonly IPedidoRepository _pedidos;
    private readonly IProductoRepository _productos;

    public PedidoService(IPedidoRepository pedidos, IProductoRepository productos)
    {
        _pedidos = pedidos;
        _productos = productos;
    }

    public Pedido Crear(CrearPedidoDto dto)
    {
        if(dto.Items.Count == 0)
        {
            throw new DatosInvalidosException("Error 400: no se ha podido crear el pedido debido a que no hay productos");
        }
        var pedido = AEntidad(dto);
        foreach(CrearItemPedidoDto producto in dto.Items){
            if(_productos.ObtenerPorId(producto.ProductoId) is null)
            {
                throw new RecursoNoEncontradoException("Error 404: no se ha podido crear el pedido debido a que el producto seleccionado no fue encontrado o no existe");
            }
            if (!_productos.ObtenerPorId(producto.ProductoId).Disponible)
            {
                throw new ReglaDeNegocioException("Error 409: no se ha podido crear el pedido debido a que el producto seleccionado no está disponible");
            }
            var itemPedido = new ItemPedido
            {
                ProductoId = producto.ProductoId,
                NombreProducto = _productos.ObtenerPorId(producto.ProductoId).Nombre,
                PrecioUnitario = _productos.ObtenerPorId(producto.ProductoId).Precio,
                Cantidad = producto.Cantidad
            };
            pedido.Items.Add(itemPedido);
        }
        decimal total = 0;
        foreach(ItemPedido item in pedido.Items)
        {
            total += item.Cantidad * item.PrecioUnitario;
        }
        pedido.Total = total;
        return pedido;
    }

    public void CambiarEstado(int id, EstadoPedido estado)
    {
        var pedido = _pedidos.ObtenerPorId(id);
        if (pedido is null)
        {
            throw new RecursoNoEncontradoException("Error 404: no se ha podido cambiar el estado porque el pedido no fue encontrado o no existe");
        }
        if (Enum.IsDefined(estado))
        {
            throw new DatosInvalidosException("Error 400: no se ha podido cambiar el estado porque el estado dado no existe");
        }
        pedido.Estado = (pedido.Estado, estado) switch
        {
            (EstadoPedido.Pendiente, EstadoPedido.EnPreparacion) => EstadoPedido.EnPreparacion,
            (EstadoPedido.EnPreparacion, EstadoPedido.Listo) => EstadoPedido.Listo,
            (EstadoPedido.Listo, EstadoPedido.Entregado) => EstadoPedido.Entregado,
            (EstadoPedido.Pendiente, EstadoPedido.Cancelado) => EstadoPedido.Cancelado,
            _ => throw new ReglaDeNegocioException("Error 409: no se ha podido cambiar el estado porque el estado actual no es combatible con el nuevo estado")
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
}