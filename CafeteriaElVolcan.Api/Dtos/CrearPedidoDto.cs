using System.ComponentModel.DataAnnotations;

namespace CafeteriaElVolcan.Api.Dtos;

public record CrearPedidoDto(
    [Required(ErrorMessage = "El nombre del cliente no puede quedar vacío")]
    [MaxLength(80, ErrorMessage = "El nombre del cliente no puede contener más de 80 caracteres")]
    string NombreCliente,

    List<CrearItemPedidoDto> Items
);