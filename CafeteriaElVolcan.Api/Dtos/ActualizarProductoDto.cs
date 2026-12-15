using CafeteriaElVolcan.Api.Enums;

namespace CafeteriaElVolcan.Api.Dtos;

public record ActualizarProductoDto(
    string Nombre,
    string? Descripcion,
    decimal Precio,
    TipoCategoria Categoria,
    bool Disponible = true
);