using CafeteriaElVolcan.Api.Enums;
using CafeteriaElVolcan.Api.Models;

namespace CafeteriaElVolcan.Api.Repositories;

public interface IPedidoRepository
{
    public List<Pedido> ObtenerTodos();
    public Pedido? ObtenerPorId(int id);
    public Pedido Agregar(Pedido pedido);
    public bool Actualizar(Pedido pedido);
}