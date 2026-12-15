namespace CafeteriaElVolcan.Api.Dtos;

public record ItemPedidoDto(
    int ProductoId,
    string NombreProducto,
    decimal PrecioUnitario,
    int Cantidad
);