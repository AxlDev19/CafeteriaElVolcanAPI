using CafeteriaElVolcan.Api.Enums;

namespace CafeteriaElVolcan.Api.Dtos;

public record ProductoDto(
    int Id,
    string Nombre,
    string? Descripcion,
    decimal Precio,
    TipoCategoria Categoria,
    bool Disponible = true
);