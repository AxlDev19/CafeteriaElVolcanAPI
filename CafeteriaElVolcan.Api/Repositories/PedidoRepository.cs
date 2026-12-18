using CafeteriaElVolcan.Api.Enums;
using CafeteriaElVolcan.Api.Models;

namespace CafeteriaElVolcan.Api.Repositories;

public class PedidoRepository : IPedidoRepository
{
    private readonly List<Pedido> _pedidos = new();

    public List<Pedido> ObtenerTodos()
    {
        return _pedidos.ToList();
    }

    public Pedido? ObtenerPorId(int id)
    {
        var pedido = _pedidos.FirstOrDefault(p => p.Id == id);
        return pedido;
    }

    public Pedido Agregar(string nombre_cliente, List<ItemPedido> items)
    {
        var id = _pedidos.Capacity == 0 ? 1 : _pedidos.Max(p => p.Id);
        var pedido = new Pedido
        {
            Id = id,
            NombreCliente = nombre_cliente,
            Fecha = DateTime.Now,
            Estado = EstadoPedido.Pendiente,
            Items = items,
            Total = items.Capacity == 0 ? 0 : items.Sum(i => i.PrecioUnitario * i.Cantidad)
        };
        _pedidos.Add(pedido);
        return pedido;
    }

    public bool Actualizar(int id, string nombre_cliente, EstadoPedido estado, List<ItemPedido> items)
    {
        var pedido = ObtenerPorId(id);
        if(pedido is null)
        {
            return false;
        }
        pedido.NombreCliente = nombre_cliente;
        pedido.Estado = estado;
        pedido.Items = items;
        pedido.Total = items.Capacity == 0 ? 0 : items.Sum(i => i.PrecioUnitario * i.Cantidad);
        return true;
    }
}