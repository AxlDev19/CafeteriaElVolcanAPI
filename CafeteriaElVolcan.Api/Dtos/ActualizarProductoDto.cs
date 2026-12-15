using CafeteriaElVolcan.Api.Enums;
using System.ComponentModel.DataAnnotations;

namespace CafeteriaElVolcan.Api.Dtos;

public record ActualizarProductoDto(
    [Required(ErrorMessage = "El nombre del producto no puede quedar vacío")]
    [MaxLength(60, ErrorMessage = "El nombre no puede contener más de 60 caracteres")]
    string Nombre,

    string? Descripcion,

    [Range(0.01, 500, ErrorMessage = "El precio debe estar entre el rango 0.01 y 500")]
    decimal Precio,

    TipoCategoria Categoria,

    bool Disponible = true
);