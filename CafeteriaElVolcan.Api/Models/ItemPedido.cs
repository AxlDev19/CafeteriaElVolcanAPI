using System.ComponentModel.DataAnnotations;

namespace CafeteriaElVolcan.Api.Models;
public class ItemPedido
{
    int ProductoId { get; set; }
    string NombreProducto { get; set; } = string.Empty;
    decimal PrecioUnitario { get; set; }    
    int Cantidad { get; set; }
}