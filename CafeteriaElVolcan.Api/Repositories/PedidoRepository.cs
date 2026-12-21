using CafeteriaElVolcan.Api.Enums;
using CafeteriaElVolcan.Api.Models;

namespace CafeteriaElVolcan.Api.Repositories;

public class PedidoRepository : IPedidoRepository
{
    private readonly List<Pedido> _pedidos = new();
    private int _siguiente = 1;

    public List<Pedido> ObtenerTodos()
    {
        return _pedidos.ToList();
    }

    public Pedido? ObtenerPorId(int id)
    {
        var pedido = _pedidos.FirstOrDefault(p => p.Id == id);
        return pedido;
    }

    public Pedido Agregar(Pedido pedido)
    {
        var id = _siguiente++;
        pedido.Id = id;
        _pedidos.Add(pedido);
        return pedido;
    }

    public bool Actualizar(Pedido pedido)
    {
        var pedidoEncontrado = ObtenerPorId(pedido.Id);
        if(pedidoEncontrado is null)
        {
            return false;
        }
        pedidoEncontrado.NombreCliente = pedido.NombreCliente;
        pedidoEncontrado.Fecha = pedido.Fecha;
        pedidoEncontrado.Estado = pedido.Estado;
        pedidoEncontrado.Items = pedido.Items;
        pedidoEncontrado.Total = pedido.Total;
        return true;
    }
}