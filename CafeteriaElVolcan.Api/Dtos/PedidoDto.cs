using CafeteriaElVolcan.Api.Enums;

namespace CafeteriaElVolcan.Api.Dtos;

public record PedidoDto(
    int Id,
    string NombreCliente,
    DateTime Fecha,
    EstadoPedido Estado,
    decimal Total,
    List<ItemPedidoDto> Pedidos
);