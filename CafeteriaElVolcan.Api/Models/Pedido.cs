using CafeteriaElVolcan.Api.Enums;

namespace CafeteriaElVolcan.Api.Models;

public class Pedido
{
    public int Id { get; set; }
    public string NombreCliente { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public EstadoPedido Estado { get; set; }
    public List<ItemPedido> Items { get; set; } = new();
    public decimal Total { get; set; };
}