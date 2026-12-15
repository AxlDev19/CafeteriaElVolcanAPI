using CafeteriaElVolcan.Api.Enums;
using CafeteriaElVolcan.Api.Models;

namespace CafeteriaElVolcan.Api.Models;
public class Pedido
{
    int Id { get; set; }
    string NombreCliente { get; set; } = string.Empty;
    DateTime Fecha { get; set; }
    EstadoPedido Estado { get; set; }
    List<ItemPedido> Items { get; set; } = new();
    decimal Total { get; set; } = 0;
}