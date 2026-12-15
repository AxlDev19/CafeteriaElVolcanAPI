namespace CafeteriaElVolcan.Api.Dtos;

public record CrearPedidoDto(
    string NombreCliente,
    List<CrearItemPedidoDto> Items
);