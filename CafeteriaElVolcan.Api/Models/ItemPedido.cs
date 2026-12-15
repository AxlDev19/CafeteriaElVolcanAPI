using System.ComponentModel.DataAnnotations;

namespace CafeteriaElVolcan.Api.Models;
public class ItemPedido
{
    public int ProductoId { get; set; }
    public string NombreProducto { get; set; } = string.Empty;
    public decimal PrecioUnitario { get; set; }    
    public int Cantidad { get; set; }
}
