using CafeteriaElVolcan.Api.Enums;
using CafeteriaElVolcan.Api.Models;

namespace CafeteriaElVolcan.Api.Repositories;

public interface IPedidoRepository
{
    public List<Pedido> ObtenerTodos();
    public Pedido? ObtenerPorId(int id);
    public Pedido Agregar(string nombre_cliente, List<ItemPedido> items);
    public bool Actualizar(int id, string nombre_cliente, EstadoPedido estado, List<ItemPedido> items);
}