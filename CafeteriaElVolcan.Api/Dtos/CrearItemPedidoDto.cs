using System.ComponentModel.DataAnnotations;

namespace CafeteriaElVolcan.Api.Dtos;

public record CrearItemPedidoDto(
    int ProductoId,

    [Range(1, 20, ErrorMessage = "La cantidad debe estar entre el rango 1 y 20")] 
    int Cantidad
);